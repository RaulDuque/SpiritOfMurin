using System.Collections.Generic;
using Godot;

namespace SpiritOfMurin.Characters.Visual;

/// <summary>
/// Keeps the doll's body as pictures, one per combination (view, mirror, walk frame, lean, bob, ribbon phase, look): the
/// picture is painted once (<see cref="DollBody"/>) and every later frame only draws it, so the "Código" style costs no more than
/// a sprite. The cache is cleared when it grows past <see cref="Cap"/> (a new equipment makes new combinations).
/// </summary>
public static class DollTexture
{
    /// <summary>The most pictures kept.</summary>
    public const int Cap = 600;

    private static readonly Dictionary<DollSpec, ImageTexture> Cache = new();
    private static readonly PixelBuffer Buffer = DollBody.NewBuffer();
    private static byte[]? _bytes;

    /// <summary>The picture of <paramref name="spec"/> (made once, then reused).</summary>
    public static ImageTexture Get(in DollSpec spec)
    {
        if (Cache.TryGetValue(spec, out var tex)) return tex;
        if (Cache.Count >= Cap) Clear();
        DollBody.Render(Buffer, spec);
        _bytes ??= new byte[DollBody.W * DollBody.H * 4];
        for (int i = 0; i < Buffer.Px.Length; i++)
        {
            uint c = Buffer.Px[i];
            _bytes[i * 4] = (byte)(c >> 16); _bytes[i * 4 + 1] = (byte)(c >> 8); _bytes[i * 4 + 2] = (byte)c; _bytes[i * 4 + 3] = (byte)(c >> 24);
        }
        var img = Image.CreateFromData(DollBody.W, DollBody.H, false, Image.Format.Rgba8, _bytes);
        tex = ImageTexture.CreateFromImage(img);
        Cache[spec] = tex;
        return tex;
    }

    /// <summary>Forgets every picture.</summary>
    public static void Clear()
    {
        foreach (var t in Cache.Values) t.Dispose();
        Cache.Clear();
    }

    /// <summary>Draws the body picture of <paramref name="spec"/> on <paramref name="item"/> with the figure's feet at (0, 0).</summary>
    public static void Draw(CanvasItem item, in DollSpec spec) => item.DrawTexture(Get(spec), new Vector2(-DollBody.Ox, -DollBody.Oy));
}
