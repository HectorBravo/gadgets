using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using HectorBravo.Gadgets.Core;

// Generates the embedded app.ico for each gadget from the same vector geometry the
// gadgets draw in their header, so taskbar / Explorer / window icon are always in sync.
// Usage: dotnet run --project tools/icon-gen -- <repo-root>
internal static class IconGen
{
    [STAThread]
    static int Main(string[] args)
    {
        string repo = args.Length > 0 ? args[0] : Directory.GetCurrentDirectory();
        Emit(Path.Combine(repo, "src", "CpuMeter", "app.ico"), Icons.Cpu);
        Emit(Path.Combine(repo, "src", "DrivesMeter", "app.ico"), Icons.Drive);
        Emit(Path.Combine(repo, "src", "NetworkMeter", "app.ico"), Icons.Network);
        Emit(Path.Combine(repo, "src", "DigitalClock", "app.ico"), Icons.Clock);
        Emit(Path.Combine(repo, "src", "EtihadFlights", "app.ico"), LoadPng(Path.Combine(repo, "src", "EtihadFlights", "app.png")));
        Console.WriteLine("icons written");
        return 0;
    }

    static ImageSource LoadPng(string path)
    {
        var bmp = new BitmapImage();
        bmp.BeginInit();
        bmp.UriSource = new Uri(path);
        bmp.CacheOption = BitmapCacheOption.OnLoad;
        bmp.EndInit();
        bmp.Freeze();
        return bmp;
    }


    static void Emit(string path, System.Windows.Media.ImageSource vector)
    {
        var parts = new List<(int size, byte[] data)>();
        foreach (int sz in new[] { 16, 32, 48 })
            parts.Add((sz, BmpEntry(RgbaTopDown(vector, sz), sz)));
        parts.Add((256, PngEntry(vector, 256)));

        using var f = File.Create(path);
        using var w = new BinaryWriter(f);
        w.Write((ushort)0); w.Write((ushort)1); w.Write((ushort)parts.Count);   // ICONDIR
        int offset = 6 + 16 * parts.Count;
        foreach (var (size, data) in parts)
        {
            w.Write((byte)(size >= 256 ? 0 : size));        // width  (0 = 256)
            w.Write((byte)(size >= 256 ? 0 : size));        // height (0 = 256)
            w.Write((byte)0);                               // palette colors
            w.Write((byte)0);                               // reserved
            w.Write((ushort)1);                             // planes
            w.Write((ushort)32);                            // bpp
            w.Write((uint)data.Length);
            w.Write((uint)offset);
            offset += data.Length;
        }
        foreach (var (_, data) in parts) w.Write(data);
    }

    static byte[] RgbaTopDown(System.Windows.Media.ImageSource vector, int size)
    {
        var dv = new DrawingVisual();
        using (var dc = dv.RenderOpen())
            dc.DrawImage(vector, new Rect(0, 0, size, size));
        var rtb = new RenderTargetBitmap(size, size, 96, 96, System.Windows.Media.PixelFormats.Pbgra32);
        rtb.Render(dv);
        var px = new byte[size * size * 4];
        rtb.CopyPixels(px, size * 4, 0);
        return px;
    }

    // BITMAPINFOHEADER (height doubled for the AND mask) + BGRA bottom-up + zero AND mask
    // (a 32bpp icon carries per-pixel alpha; a zero mask = fully transparent where alpha says so).
    static byte[] BmpEntry(byte[] topDown, int size)
    {
        int maskRow = ((size + 31) / 32) * 4;
        using var ms = new MemoryStream();
        using var w = new BinaryWriter(ms);
        w.Write(40); w.Write(size); w.Write(size * 2); w.Write((ushort)1); w.Write((ushort)32);
        w.Write(0); w.Write(0); w.Write(2835); w.Write(2835); w.Write(0); w.Write(0);
        for (int y = size - 1; y >= 0; y--)                      // bottom-up XOR
            w.Write(topDown, y * size * 4, size * 4);
        w.Write(new byte[maskRow * size]);                       // AND mask = 0
        return ms.ToArray();
    }

    static byte[] PngEntry(System.Windows.Media.ImageSource vector, int size)
    {
        var dv = new DrawingVisual();
        using (var dc = dv.RenderOpen())
            dc.DrawImage(vector, new Rect(0, 0, size, size));
        var rtb = new RenderTargetBitmap(size, size, 96, 96, System.Windows.Media.PixelFormats.Pbgra32);
        rtb.Render(dv);
        var enc = new PngBitmapEncoder();
        enc.Frames.Add(BitmapFrame.Create(rtb));
        using var ms = new MemoryStream();
        enc.Save(ms);
        return ms.ToArray();
    }
}