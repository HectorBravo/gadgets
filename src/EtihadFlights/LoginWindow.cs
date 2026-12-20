using System.IO;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;

namespace HectorBravo.Gadgets.EtihadFlights;

/// <summary>
/// Hosts a real Edge WebView2 pointed at the Etihad login. The user signs in visually
/// (Okta: email → password → OTP), ticks "Stay signed in", opens their trips, then clicks
/// Capture: all cookies for the etihad domains are grabbed for the fast JSON refresh.
/// </summary>
public class LoginWindow : Window
{
    private readonly WebView2 _web = new();
    public List<StoredCookie> Captured { get; private set; } = new();

    private readonly GmailOtpProvider _otp;
    private long _loginStartEpoch;   // OTP emails that arrived after this count as "this login"
    private TextBlock _otpStatus;

    // pages that, once loaded, mark a successful login
    private static readonly string[] LoginUrls = { "https://www.etihad.com/en-ae/" };

    public LoginWindow(EtihadSettings cfg)
    {
        _otp = new GmailOtpProvider(cfg);
        Title = "Etihad sign in";
        Width = 920; Height = 760;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;
        ShowInTaskbar = true;
        Background = System.Windows.Media.Brushes.Black;
        try { Icon = (System.Windows.Media.ImageSource)new System.Windows.Media.Imaging.BitmapImage(
            new Uri("pack://application:,,,/app.png")); } catch { }

        var grid = new Grid();
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.RowDefinitions.Add(new RowDefinition());

        var bar = new DockPanel { LastChildFill = false, Margin = new Thickness(8, 6, 8, 6), Background = System.Windows.Media.Brushes.Black };
        var capture = new Button
        {
            Content = "I'm logged in — capture & close",
            Padding = new Thickness(12, 5, 12, 5), FontSize = 13, FontWeight = FontWeights.Bold,
            IsDefault = true,
        };
        DockPanel.SetDock(capture, Dock.Right);
        var fetchOtp = new Button
        {
            Content = "Fetch OTP from Gmail",
            Padding = new Thickness(12, 5, 12, 5), FontSize = 13,
            Margin = new Thickness(0, 0, 8, 0),
            Visibility = _otp.Enabled ? Visibility.Visible : Visibility.Collapsed,
        };
        DockPanel.SetDock(fetchOtp, Dock.Right);
        _otpStatus = new TextBlock
        {
            Foreground = System.Windows.Media.Brushes.White,
            VerticalAlignment = VerticalAlignment.Center,
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 0, 10, 0),
        };
        DockPanel.SetDock(_otpStatus, Dock.Right);
        var hint = new TextBlock
        {
            Text = "Click the account / login icon (top-right), log in via Okta, tick \u201CStay signed in\u201D, open your trips, then click Capture.",
            Foreground = System.Windows.Media.Brushes.White,
            VerticalAlignment = VerticalAlignment.Center,
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 0, 10, 0),
        };
        bar.Children.Add(capture);
        bar.Children.Add(fetchOtp);
        bar.Children.Add(_otpStatus);
        bar.Children.Add(hint);
        Grid.SetRow(bar, 0); grid.Children.Add(bar);

        Grid.SetRow(_web, 1); grid.Children.Add(_web);
        Content = grid;

        capture.Click += async (_, _) => await CaptureAsync();
        fetchOtp.Click += async (_, _) => await FetchOtpAsync(fetchOtp);

        Loaded += async (_, _) =>
        {
            _loginStartEpoch = DateTimeOffset.Now.ToUnixTimeSeconds();
            var env = await EtihadWeb.EnvAsync();
            await _web.EnsureCoreWebView2Async(env);
            _web.Source = new Uri(LoginUrls[0]);
        };
    }

    /// <summary>Read this login's Etihad OTP from Gmail and drop it into the OTP field(s).</summary>
    private async Task FetchOtpAsync(Button btn)
    {
        if (_web.CoreWebView2 == null) return;
        btn.IsEnabled = false;
        _otpStatus.Text = "Reading Gmail\u2026";
        // only accept an OTP that arrived after this login window opened (30 s clock slack)
        long since = _loginStartEpoch - 30;
        var (code, err) = await _otp.FetchAsync(since, 75);
        if (string.IsNullOrEmpty(code))
        {
            _otpStatus.Text = "Gmail: " + err;
            btn.IsEnabled = true;
            return;
        }
        var injected = await InjectOtpAsync(code);
        _otpStatus.Text = injected
            ? $"OTP {code} filled \u2014 press Verify/Continue."
            : $"Got OTP {code} but found no OTP field \u2014 type it in.";
        btn.IsEnabled = true;
    }

    /// <summary>Inject `code` into the OTP input(s) on the page (single box or six digit boxes).</summary>
    private async Task<bool> InjectOtpAsync(string code)
    {
        string esc = System.Text.Json.JsonSerializer.Serialize(code);
        string js =
            "(function(){" +
            "var code=" + esc + ";" +
            "function setVal(el,v){var d=Object.getOwnPropertyDescriptor(window.HTMLInputElement.prototype,'value').set;d.call(el,v);" +
            "el.dispatchEvent(new Event('input',{bubbles:true}));el.dispatchEvent(new Event('change',{bubbles:true}));el.focus();}" +
            "var sels='input[autocomplete=one-time-code],input[name*=otp i],input[id*=otp i],input[name*=code i],input[id*=code i],input[name*=pin i],input[placeholder*=code i]';" +
            "var ins=Array.prototype.slice.call(document.querySelectorAll(sels)).filter(function(e){return e.offsetParent!==null;});" +
            "if(!ins.length){var all=Array.prototype.slice.call(document.querySelectorAll('input')).filter(function(e){return e.offsetParent!==null&&e.type!=='email'&&e.type!=='hidden'&&e.type!=='checkbox';});if(all.length===1)ins=all;else if(all.length===6)ins=all;}" +
            "if(!ins.length)return 'NONE';" +
            "if(ins.length>=6){for(var i=0;i<ins.length&&i<code.length;i++)setVal(ins[i],code[i]);}else{setVal(ins[0],code);}" +
            "return ins.length;})()";
        string res = await _web.CoreWebView2.ExecuteScriptAsync(js);
        return res != null && !res.Contains("NONE");
    }

    private async Task CaptureAsync()
    {
        if (_web.CoreWebView2 == null) return;
        var cm = _web.CoreWebView2.CookieManager;
        var urls = new[] { "https://www.etihad.com", "https://digital.etihad.com" };
        var map = new Dictionary<string, StoredCookie>();
        foreach (var u in urls)
        {
            var cookies = await cm.GetCookiesAsync(u);
            foreach (var c in cookies)
            {
                var dom = c.Domain.TrimStart('.');
                var exp = c.Expires.Year > 1601 ? (DateTime?)c.Expires : null;   // session → null
                map[$"{c.Name}|{dom}|{c.Path}"] = new StoredCookie(c.Name, c.Value, dom, c.Path, c.IsSecure, exp);
            }
        }
        Captured = map.Values.ToList();
        if (Captured.Count == 0)
        {
            MessageBox.Show(this, "No cookies captured — are you logged in? Log in, open your trips, then Capture.",
                "Etihad sign in", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        DialogResult = true;
    }
}
