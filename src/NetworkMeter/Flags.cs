using System.Collections.Generic;
using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace HectorBravo.Gadgets.NetworkMeter;

/// <summary>
/// Country flag images (r22 net-a): real PNG flags embedded as WPF resources
/// (`Flags\*.png`, flagcdn.com w40 — ~54 KB total), looked up by the ISO 3166-1
/// alpha-2 code returned by ip-api.com. Rendered next to the country name on the
/// Network Meter's country line, which is a clickable link to a Google Maps view
/// of the country. Codes that flagcdn serves under a different key (gb-eng,
/// gb-sct, gb-nir, un) are mapped explicitly; anything unknown falls back to the
/// generic `un` flag.
/// </summary>
internal static class Flags
{
    private static Dictionary<string, ImageSource>? _cache;

    /// <summary>Flag image for an ISO 3166-1 alpha-2 code; null when no code is known
    /// (the country line then shows the name only). Null-safe on resource failures.</summary>
    public static ImageSource? For(string? code)
    {
        if (string.IsNullOrEmpty(code) || code.Length != 2) return null;
        if (_cache == null)
        {
            _cache = new Dictionary<string, ImageSource>(System.StringComparer.OrdinalIgnoreCase);
            try
            {
                var asm = typeof(Flags).Assembly;
                foreach (var res in asm.GetManifestResourceNames())
                {
                    // resource names are the FULL path: "HectorBravo.Gadgets.NetworkMeter.Flags.es.png"
                    // — the code is the segment between the LAST '.' and ".png" (eng/sct/un included)
                    if (!res.EndsWith(".png")) continue;
                    string stem = res[..^4];                          // strip ".png"
                    int dot = stem.LastIndexOf('.');
                    string file = dot >= 0 ? stem[(dot + 1)..] : stem;   // "es", "gb-eng", "un"
                    string key = file.Length switch
                    {
                        2 => file,
                        6 when file.StartsWith("gb-") => file[3..].ToUpperInvariant(),  // gb-eng → ENG
                        _ => file,
                    };
                    using var s = asm.GetManifestResourceStream(res);
                    if (s == null) continue;
                    var bmp = new BitmapImage();
                    bmp.BeginInit();
                    bmp.StreamSource = s;
                    bmp.CacheOption = BitmapCacheOption.OnLoad;
                    bmp.EndInit();
                    bmp.Freeze();
                    _cache[key] = bmp;
                }
            }
            catch { _cache = new Dictionary<string, ImageSource>(); }
        }
        // direct code first (es, un, eng…), then the gb-* variants, then the generic
        // UN flag as the last resort
        string c = code.ToUpperInvariant();
        if (_cache.TryGetValue(c, out var found)) return found;
        if (c == "GB" && _cache.TryGetValue("ENG", out found)) return found;
        return _cache.TryGetValue("UN", out found) ? found : null;
    }
}