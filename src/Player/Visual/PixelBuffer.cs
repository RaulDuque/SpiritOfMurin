using System;

namespace SpiritOfMurin.Characters.Visual;

/// <summary>
/// A small RGBA picture the "Código" style paints the figure into (figure pixels: (0, 0) at the feet, y grows down),
/// before it is turned into a texture and cached. Pure C# (no Godot types), so the same code also runs in the offline
/// board renderer. A pixel is <c>0xAARRGGBB</c>; 0 is empty.
/// </summary>
public sealed class PixelBuffer
{
    /// <summary>Size of the picture and where the figure's (0, 0) sits in it.</summary>
    public readonly int W, H, Ox, Oy;
    /// <summary>The pixels, row by row.</summary>
    public readonly uint[] Px;
    private uint[]? _copy;

    /// <summary>A buffer of <paramref name="w"/>×<paramref name="h"/> whose figure origin is at (<paramref name="ox"/>, <paramref name="oy"/>).</summary>
    public PixelBuffer(int w, int h, int ox, int oy) { W = w; H = h; Ox = ox; Oy = oy; Px = new uint[w * h]; }

    /// <summary>Empties the buffer.</summary>
    public void Clear() => Array.Clear(Px);

    /// <summary>The pixel at the figure's (x, y); 0 outside.</summary>
    public uint At(int x, int y)
    {
        int ix = x + Ox, iy = y + Oy;
        return (uint)ix < (uint)W && (uint)iy < (uint)H ? Px[iy * W + ix] : 0;
    }

    /// <summary>Sets one pixel (ignored outside the buffer).</summary>
    public void Set(int x, int y, uint c)
    {
        int ix = x + Ox, iy = y + Oy;
        if ((uint)ix < (uint)W && (uint)iy < (uint)H) Px[iy * W + ix] = c;
    }

    /// <summary>Fills a rectangle.</summary>
    public void Rect(int x, int y, int w, int h, uint c)
    {
        for (int j = 0; j < h; j++) for (int i = 0; i < w; i++) Set(x + i, y + j, c);
    }

    private bool[]? _mark;

    /// <summary>Paints <paramref name="layer"/> (same size) over this buffer; the pixels already here that touch the layer (and are not under it) get the rim colour <paramref name="edge"/> (0 = no rim).</summary>
    public void Compose(PixelBuffer layer, uint edge)
    {
        bool rim = edge != 0;
        if (rim)
        {
            _mark ??= new bool[Px.Length];
            Array.Clear(_mark);
            for (int y = -Oy; y < H - Oy; y++)
                for (int x = -Ox; x < W - Ox; x++)
                    if (layer.At(x, y) == 0 && At(x, y) != 0 && (layer.At(x - 1, y) != 0 || layer.At(x + 1, y) != 0 || layer.At(x, y - 1) != 0 || layer.At(x, y + 1) != 0))
                        _mark[(y + Oy) * W + x + Ox] = true;
        }
        for (int i = 0; i < Px.Length; i++)
        {
            if (layer.Px[i] != 0) Px[i] = layer.Px[i] | 0xFF000000u;
            else if (rim && _mark![i]) Px[i] = edge | 0xFF000000u;
        }
    }

    /// <summary>Flips the picture left–right around the figure's x = 0 (a pixel at x goes to −x−1).</summary>
    public void FlipX()
    {
        System.Diagnostics.Debug.Assert(W == 2 * Ox, "FlipX mirrors around x = 0: the buffer must be centred on the figure");
        for (int y = 0; y < H; y++)
            for (int x = 0; x < W; x++)
            {
                int fx = -(x - Ox) - 1 + Ox;
                if (fx <= x) continue;
                if (fx >= W) { Px[y * W + x] = 0; continue; }
                (Px[y * W + x], Px[y * W + fx]) = (Px[y * W + fx], Px[y * W + x]);
            }
    }

    /// <summary>The 1 px outline around the whole silhouette (8 neighbours), in <paramref name="c"/>.</summary>
    public void Outline(uint c)
    {
        var src = _copy ??= new uint[Px.Length]; // reused: an outline is made on every bake
        Array.Copy(Px, src, Px.Length);
        for (int y = 0; y < H; y++)
            for (int x = 0; x < W; x++)
            {
                if (src[y * W + x] != 0) continue;
                bool near = false;
                for (int dy = -1; dy <= 1 && !near; dy++)
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        int nx = x + dx, ny = y + dy;
                        if ((uint)nx < (uint)W && (uint)ny < (uint)H && src[ny * W + nx] != 0) { near = true; break; }
                    }
                if (near) Px[y * W + x] = c;
            }
    }
}

/// <summary>A material in four tones (light, base, shade, dark), made from one base colour.</summary>
public readonly record struct Tone(uint Light, uint Base, uint Shade, uint Dark)
{
    /// <summary>Opaque colour from 0xRRGGBB.</summary>
    public static uint Rgb(int hex) => 0xFF000000u | (uint)(hex & 0xFFFFFF);

    /// <summary>Mixes <paramref name="a"/> toward <paramref name="b"/> by <paramref name="t"/> (0..1).</summary>
    public static uint Mix(uint a, uint b, float t)
    {
        static uint Ch(uint x, uint y, float k, int sh)
        {
            int p = (int)((x >> sh) & 255), q = (int)((y >> sh) & 255);
            return (uint)Math.Clamp((int)MathF.Round(p + (q - p) * k), 0, 255) << sh;
        }
        return 0xFF000000u | Ch(a, b, t, 16) | Ch(a, b, t, 8) | Ch(a, b, t, 0);
    }

    /// <summary>The four tones of <paramref name="rgb"/>: a lighter, less saturated light; the colour; a darker, richer shade; a deep dark.</summary>
    public static Tone Of(uint rgb)
    {
        rgb |= 0xFF000000u;
        Hsv(rgb, out float h, out float s, out float v);
        return new Tone(FromHsv(h, s * 0.78f, MathF.Min(1f, v * 1.1f + 0.05f)), rgb, FromHsv(h - 0.015f, MathF.Min(1f, s * 1.25f + 0.05f), v * 0.76f), FromHsv(h - 0.03f, MathF.Min(1f, s * 1.1f + 0.04f), v * 0.42f));
    }

    private static void Hsv(uint c, out float h, out float s, out float v)
    {
        float r = ((c >> 16) & 255) / 255f, g = ((c >> 8) & 255) / 255f, b = (c & 255) / 255f;
        float max = MathF.Max(r, MathF.Max(g, b)), min = MathF.Min(r, MathF.Min(g, b)), d = max - min;
        v = max; s = max <= 0 ? 0 : d / max;
        if (d <= 0) h = 0;
        else if (max == r) h = ((g - b) / d + 6f) % 6f / 6f;
        else if (max == g) h = ((b - r) / d + 2f) / 6f;
        else h = ((r - g) / d + 4f) / 6f;
    }

    private static uint FromHsv(float h, float s, float v)
    {
        h -= MathF.Floor(h);
        float k = h * 6f; int i = (int)k; float f = k - i;
        float p = v * (1 - s), q = v * (1 - s * f), t = v * (1 - s * (1 - f));
        (float r, float g, float b) = (i % 6) switch { 0 => (v, t, p), 1 => (q, v, p), 2 => (p, v, t), 3 => (p, q, v), 4 => (t, p, v), _ => (v, p, q) };
        return 0xFF000000u | (uint)Math.Clamp((int)MathF.Round(r * 255), 0, 255) << 16 | (uint)Math.Clamp((int)MathF.Round(g * 255), 0, 255) << 8 | (uint)Math.Clamp((int)MathF.Round(b * 255), 0, 255);
    }

    /// <summary>The four tones of 0xRRGGBB.</summary>
    public static Tone Hex(int rgb) => Of(Rgb(rgb));
}
