using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using System.Windows.Media;

namespace HectorBravo.Gadgets.Core;

/// <summary>
/// Light palette + styles for every popup (ContextMenu / MenuItem / submenus) and
/// for the Options windows: whitish background, black text everywhere. Applied
/// app-wide from GadgetApplication so nothing inherits a dark system theme.
/// </summary>
public static class MenuStyle
{
    public static readonly Brush Bg        = Frozen("#ffffff");   // menu / window background
    public static readonly Brush Fg        = Frozen("#000000");   // black text everywhere
    public static readonly Brush Hover     = Frozen("#e8f2fe");   // item highlight (light blue)
    public static readonly Brush Pressed   = Frozen("#d2e8fb");
    public static readonly Brush Disabled  = Frozen("#7a7a7a");
    public static readonly Brush Outline    = Frozen("#b9c3cf");
    public static readonly Brush InputBg   = Frozen("#ffffff");
    public static readonly Brush BgAlt     = Frozen("#eef2f6");   // button face
    public static readonly Brush BorderBrush = Frozen("#b9c3cf");  // control borders

    private static Color Hex(string s) => (Color)ColorConverter.ConvertFromString(s);
    private static Brush Frozen(string s) { var b = new SolidColorBrush(Hex(s)); b.Freeze(); return b; }

    /// <summary>MenuItem.Role value (MenuRole is internal in WPF — resolve it reflectively, cached).</summary>
    private static readonly Lazy<object[]> _roles = new(() =>
    {
        var t = typeof(MenuItem).GetProperty("Role")!.PropertyType;   // internal enum MenuRole
        var vals = Enum.GetValues(t);
        var arr = new object[vals.Length];
        for (int i = 0; i < vals.Length; i++) arr[i] = vals.GetValue(i)!;
        return arr;
    });

    private static object Role(string name) => Array.Find(_roles.Value, v => v.ToString() == name)!;

    /// <summary>Build the light-theme resource dictionary and merge it app-wide.</summary>
    public static void Apply(Application app)
    {
        var rd = new ResourceDictionary();
        rd[typeof(ContextMenu)] = ContextMenuStyle();
        rd[typeof(MenuItem)] = MenuItemStyle();
        // implicit Popup style: kill the fade/slide animation — on a WS_EX_LAYERED gadget
        // window the animated context popup stays invisible until the next mouse pass (r6a)
        rd[typeof(Popup)] = Style(typeof(Popup), (Popup.PopupAnimationProperty, PopupAnimation.None));
        rd[typeof(Separator)] = SeparatorStyle();
        rd[typeof(Window)] = Style(typeof(Window), (Window.BackgroundProperty, Frozen("#f6f8fa")));
        rd[typeof(TabControl)] = Style(typeof(TabControl), (TabControl.BackgroundProperty, Bg));
        rd[typeof(TabItem)] = Style(typeof(TabItem), (TabControl.ForegroundProperty, Fg));
        rd[typeof(CheckBox)] = Style(typeof(CheckBox), (CheckBox.ForegroundProperty, Fg));
        rd[typeof(RadioButton)] = Style(typeof(RadioButton), (RadioButton.ForegroundProperty, Fg));
        rd[typeof(GroupBox)] = Style(typeof(GroupBox), (GroupBox.ForegroundProperty, Fg));
        rd[typeof(Label)] = Style(typeof(Label), (Label.ForegroundProperty, Fg));
        rd[typeof(TextBlock)] = Style(typeof(TextBlock), (TextBlock.ForegroundProperty, Fg));
        rd[typeof(TextBox)] = TextBoxStyle();
        rd[typeof(Button)] = ButtonStyle();
        rd[typeof(Slider)] = SliderStyle();
        rd[typeof(ListBox)] = ListBoxStyle();
        rd[typeof(ListViewItem)] = ListViewItemStyle();
        app.Resources.MergedDictionaries.Add(rd);
    }

    private static Style Style(Type t, params (DependencyProperty, object)[] setters)
    {
        var s = new Style(t);
        foreach (var (p, v) in setters) s.Setters.Add(new Setter(p, v));
        return s;
    }

    private static Style ContextMenuStyle() =>
        Style(typeof(ContextMenu),
            (ContextMenu.BackgroundProperty, Bg),
            (TextBlock.ForegroundProperty, Fg),
            (ContextMenu.BorderBrushProperty, Outline),
            (ContextMenu.FontSizeProperty, 12.0),
            (Control.TemplateProperty, ContextMenuTemplate()));   // PART_Popup with PopupAnimation=None → shows instantly on the layered window (r7a)

    /// <summary>Light ContextMenu template whose PART_Popup uses PopupAnimation=None —
    /// the default Slide fade is not composited on a WS_EX_LAYERED gadget window until the
    /// next mouse move, which is the "menu only appears after I jiggle the mouse" bug (r7a).</summary>
    private static ControlTemplate ContextMenuTemplate()
    {
        const string xaml =
            "<ControlTemplate TargetType=\"{x:Type ContextMenu}\"" +
            " xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\"" +
            " xmlns:x=\"http://schemas.microsoft.com/winfx/2006/xaml\">" +
            "<Popup x:Name=\"PART_Popup\" AllowsTransparency=\"True\" PopupAnimation=\"None\"" +
            " Placement=\"{TemplateBinding Placement}\" PlacementTarget=\"{TemplateBinding PlacementTarget}\"" +
            " HorizontalOffset=\"{TemplateBinding HorizontalOffset}\" VerticalOffset=\"{TemplateBinding VerticalOffset}\"" +
            " IsOpen=\"{TemplateBinding IsOpen}\">" +
            "<Border Background=\"#ffffff\" BorderBrush=\"#b9c3cf\" BorderThickness=\"1\"" +
            " TextElement.Foreground=\"#000000\" SnapsToDevicePixels=\"True\">" +
            "<ScrollViewer CanContentScroll=\"True\" VerticalScrollBarVisibility=\"Auto\" HorizontalScrollBarVisibility=\"Auto\">" +
            "<ItemsPresenter Margin=\"2\"/>" +
            "</ScrollViewer>" +
            "</Border>" +
            "</Popup>" +
            "</ControlTemplate>";
        return (ControlTemplate)XamlReader.Parse(xaml);
    }

    private static Style SeparatorStyle() =>
        Style(typeof(Separator),
            (Separator.BackgroundProperty, Frozen("#d7dde5")),
            (FrameworkElement.MarginProperty, new Thickness(2, 3, 2, 3)),
            (FrameworkElement.HeightProperty, 1.0));

    private static Style TextBoxStyle() =>
        Style(typeof(TextBox),
            (TextBox.BackgroundProperty, InputBg), (TextBox.ForegroundProperty, Fg),
            (TextBox.BorderBrushProperty, Outline), (Control.PaddingProperty, new Thickness(3, 2, 3, 2)));

    private static Style ButtonStyle() =>
        Style(typeof(Button),
            (Button.BackgroundProperty, Frozen("#eef2f6")), (Button.ForegroundProperty, Fg),
            (Button.BorderBrushProperty, Outline), (Control.PaddingProperty, new Thickness(8, 3, 8, 3)));

    private static Style SliderStyle() =>
        Style(typeof(Slider),
            (Slider.ForegroundProperty, Fg), (Slider.BackgroundProperty, Frozen("#d8dee6")));

    private static Style ListBoxStyle() =>
        Style(typeof(ListBox),
            (ListBox.BackgroundProperty, InputBg), (ListBox.ForegroundProperty, Fg),
            (ListBox.BorderBrushProperty, Outline));

    private static Style ListViewItemStyle() =>
        Style(typeof(ListViewItem), (ListViewItem.ForegroundProperty, Fg), (ListViewItem.BackgroundProperty, Bg));

    private static Style MenuItemStyle()
    {
        var s = new Style(typeof(MenuItem));
        s.Setters.Add(new Setter(MenuItem.ForegroundProperty, Fg));
        s.Setters.Add(new Setter(MenuItem.BackgroundProperty, Bg));
        s.Setters.Add(new Setter(MenuItem.FontFamilyProperty, Theme.Ui));
        s.Setters.Add(new Setter(Control.TemplateProperty, MenuItemTemplate()));
        return s;
    }

    /// <summary>
    /// Light MenuItem template (parsed XAML — far more reliable than FrameworkElementFactory).
    /// Key fix: the submenu Popup opens ONLY on IsSubmenuOpen (hover on the parent item).
    /// The previous template opened PART_Popup via a Role trigger, which made the Scale and
    /// Opacity submenus appear pre-opened and overlapping right after the right-click.
    /// Role=SubmenuHeader only shows the ▶ arrow; checkable+checked items show a black ✓ tick.
    /// </summary>
    private static ControlTemplate MenuItemTemplate()
    {
        const string xaml =
            "<ControlTemplate TargetType=\"{x:Type MenuItem}\"" +
            " xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\"" +
            " xmlns:x=\"http://schemas.microsoft.com/winfx/2006/xaml\">" +
            "<Border x:Name=\"bd\" Background=\"{TemplateBinding Background}\"" +
            " BorderBrush=\"#cfe4fa\" BorderThickness=\"0\" SnapsToDevicePixels=\"True\">" +
            "<DockPanel>" +
            "<Popup x:Name=\"PART_Popup\" AllowsTransparency=\"False\" Placement=\"Right\"" +
            " VerticalOffset=\"-3\" IsOpen=\"{TemplateBinding IsSubmenuOpen}\" PopupAnimation=\"None\">" +
            "<Border Background=\"#ffffff\" BorderBrush=\"#b9c3cf\" BorderThickness=\"1\"" +
            " TextElement.Foreground=\"#000000\">" +
            "<ScrollViewer x:Name=\"SubMenuScrollViewer\" CanContentScroll=\"True\"" +
            " VerticalScrollBarVisibility=\"Auto\" HorizontalScrollBarVisibility=\"Auto\">" +
            "<ItemsPresenter Margin=\"2\"/>" +
            "</ScrollViewer>" +
            "</Border>" +
            "</Popup>" +
            "<Grid>" +
            "<Grid.ColumnDefinitions>" +
            "<ColumnDefinition Width=\"Auto\" MinWidth=\"20\"/>" +
            "<ColumnDefinition Width=\"*\"/>" +
            "<ColumnDefinition Width=\"Auto\"/>" +
            "</Grid.ColumnDefinitions>" +
            "<TextBlock x:Name=\"checkMark\" Grid.Column=\"0\" Text=\"&#x2713;\" FontWeight=\"Bold\"" +
            " Foreground=\"#000000\" HorizontalAlignment=\"Center\" Margin=\"4,0,2,0\"" +
            " Visibility=\"Collapsed\"/>" +
            "<ContentPresenter x:Name=\"headerHost\" Grid.Column=\"1\" ContentSource=\"Header\"" +
            " VerticalAlignment=\"Center\" Margin=\"4,3,10,3\"" +
            " TextBlock.Foreground=\"#000000\" RecognizesAccessKey=\"True\"/>" +
            "<TextBlock x:Name=\"subArrow\" Grid.Column=\"2\" Text=\"&#x25BA;\" Foreground=\"#000000\"" +
            " VerticalAlignment=\"Center\" Margin=\"6,0,4,0\" Visibility=\"Collapsed\"/>" +
            "</Grid>" +
            "</DockPanel>" +
            "</Border>" +
            "<ControlTemplate.Triggers>" +
            "<Trigger Property=\"IsHighlighted\" Value=\"True\">" +
            "<Setter TargetName=\"bd\" Property=\"Background\" Value=\"#e8f2fe\"/></Trigger>" +
            "<Trigger Property=\"IsPressed\" Value=\"True\">" +
            "<Setter TargetName=\"bd\" Property=\"Background\" Value=\"#d2e8fb\"/></Trigger>" +
            "<Trigger Property=\"IsEnabled\" Value=\"False\">" +
            "<Setter Property=\"Foreground\" Value=\"#7a7a7a\"/>" +
            "<Setter TargetName=\"headerHost\" Property=\"TextElement.Foreground\" Value=\"#7a7a7a\"/></Trigger>" +
            "<MultiTrigger>" +
            "<MultiTrigger.Conditions>" +
            "<Condition Property=\"IsCheckable\" Value=\"True\"/>" +
            "<Condition Property=\"IsChecked\" Value=\"True\"/>" +
            "</MultiTrigger.Conditions>" +
            "<Setter TargetName=\"checkMark\" Property=\"Visibility\" Value=\"Visible\"/></MultiTrigger>" +
            "<Trigger Property=\"Role\" Value=\"SubmenuHeader\">" +
            "<Setter TargetName=\"subArrow\" Property=\"Visibility\" Value=\"Visible\"/></Trigger>" +
            "</ControlTemplate.Triggers>" +
            "</ControlTemplate>";
        return (ControlTemplate)XamlReader.Parse(xaml);
    }
}
