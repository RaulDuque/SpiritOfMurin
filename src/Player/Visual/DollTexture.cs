using System.Collections.Generic;
using Godot;

namespace SpiritOfMurin.Characters.Visual;

/// <summary>
/// Keeps the doll's body as pictures, one per combination (view, mirror, walk frame, lean, bob, ribbon phase, look): the
/// picture is painted once (<see cref="DollBody"/>) and every later frame only draws it, so the "Código" style costs no more than
/// a sprite. The cache is cleared when it grows past <see cref="Cap"/> (a new equipment makes new combinations); the pictures
/// of a cleared cache are freed one frame later, so nothing already drawn in the current frame points to a freed picture.
/// The lean is not painted: it only moves where the picture is drawn, and the ribbon phase only counts for a knot (so fewer copies are kept).
/// </summary>
public static class DollTexture
{
    /// <summary>The most pictures kept.</summary>
    public const int Cap = 600;

    private static readonly Dictionary<DollSpec, ImageTexture> Cache = new();
    private static readonly PixelBuffer Buffer = DollBody.NewBuffer();
    private static byte[]? _bytes;

    private static readonly Dictionary<DollSpec, ImageTexture> SilhouetteCache = new();
    private static readonly List<ImageTexture> Pending = new();
    private static ulong _frame;

    /// <summary>The key of the picture: the lean is only a draw offset, and the ribbon phase is painted only on a knot.</summary>
    private static DollSpec Key(in DollSpec s) => s with { Lean = 0, Tail = s.Look.HairStyle == HairStyle.Knot ? s.Tail : 0 };

    /// <summary>Frees the pictures dropped in an earlier frame (once per frame).</summary>
    private static void Sweep()
    {
        ulong f = Engine.GetProcessFrames();
        if (f == _frame) return;
        _frame = f;
        foreach (var t in Pending) t.Dispose();
        Pending.Clear();
    }

    /// <summary>The picture of <paramref name="spec"/> (made once, then reused).</summary>
    public static ImageTexture Get(in DollSpec spec)
    {
        Sweep();
        var key = Key(spec);
        if (Cache.TryGetValue(key, out var tex)) return tex;
        if (Cache.Count >= Cap) Clear();
        tex = Bake(key, false);
        Cache[key] = tex;
        return tex;
    }

    /// <summary>
    /// The light silhouette of <paramref name="spec"/>: the same body picture (same view, step, lean, bob and equipment), every pixel of it opaque white,
    /// ready to be drawn in any colour (an afterimage, a glow, a flash). Made once per combination, from the same painting.
    /// </summary>
    public static ImageTexture GetSilhouette(in DollSpec spec)
    {
        Sweep();
        var key = Key(spec);
        if (SilhouetteCache.TryGetValue(key, out var tex)) return tex;
        if (SilhouetteCache.Count >= Cap) ClearSilhouettes();
        tex = Bake(key, true);
        SilhouetteCache[key] = tex;
        return tex;
    }

    private static ImageTexture Bake(in DollSpec spec, bool silhouette)
    {
        DollBody.Render(Buffer, spec);
        _bytes ??= new byte[DollBody.W * DollBody.H * 4];
        for (int i = 0; i < Buffer.Px.Length; i++)
        {
            uint c = Buffer.Px[i];
            if (silhouette) c = (c >> 24) == 0 ? 0u : 0xFFFFFFFFu;
            _bytes[i * 4] = (byte)(c >> 16); _bytes[i * 4 + 1] = (byte)(c >> 8); _bytes[i * 4 + 2] = (byte)c; _bytes[i * 4 + 3] = (byte)(c >> 24);
        }
        using var img = Image.CreateFromData(DollBody.W, DollBody.H, false, Image.Format.Rgba8, _bytes);
        return ImageTexture.CreateFromImage(img);
    }

    private static void ClearSilhouettes()
    {
        Pending.AddRange(SilhouetteCache.Values);
        SilhouetteCache.Clear();
    }

    /// <summary>
    /// Forgets the pictures (and silhouettes) whose spec matches <paramref name="quais"/>: they are freed one frame later like a cleared cache, so nothing already drawn in the
    /// current frame points to a freed picture. Used when the swordsman's model changes (the ten models never sit in the cache together).
    /// </summary>
    public static void Descartar(System.Predicate<DollSpec> quais)
    {
        Sweep();
        Mover(Cache, quais);
        Mover(SilhouetteCache, quais);
    }

    private static void Mover(Dictionary<DollSpec, ImageTexture> from, System.Predicate<DollSpec> quais)
    {
        List<DollSpec>? gone = null;
        foreach (var kv in from) if (quais(kv.Key)) (gone ??= new()).Add(kv.Key);
        if (gone == null) return;
        foreach (var k in gone) { Pending.Add(from[k]); from.Remove(k); }
    }

    /// <summary>Forgets every picture.</summary>
    public static void Clear()
    {
        Pending.AddRange(Cache.Values);
        Cache.Clear();
        ClearSilhouettes();
    }

    /// <summary>Draws the body picture of <paramref name="spec"/> on <paramref name="item"/> with the figure's feet at (0, 0), in <paramref name="modulate"/> when given (a silhouette).</summary>
    public static void Draw(CanvasItem item, in DollSpec spec, Color? modulate = null)
    {
        item.DrawTexture(Get(spec), new Vector2(-DollBody.Ox + spec.Lean, -DollBody.Oy), modulate);
    }

    /// <summary>Draws the light silhouette of <paramref name="spec"/> in <paramref name="color"/>, feet at (0, 0), offset by <paramref name="offset"/> (an afterimage trails behind).</summary>
    public static void DrawSilhouette(CanvasItem item, in DollSpec spec, Color color, Vector2 offset = default)
    {
        item.DrawTexture(GetSilhouette(spec), new Vector2(-DollBody.Ox + spec.Lean, -DollBody.Oy) + offset, color);
    }
}
