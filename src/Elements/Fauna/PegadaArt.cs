using Godot;
using SpiritOfMurin.Plains;

namespace SpiritOfMurin.Elements;

/// <summary>
/// A print's drawing (T07, element standard): two marks pointing the way the animal went — hoof (boar: two deep
/// slots and two lighter ones behind) or paw (rabbit: two dots and a small toe). A fresh print (left while the animal
/// walked, not generated with the world) fades out over its life. An examined trail shines.
/// <b>Where to change it:</b> colours below; the shapes in <see cref="Draw"/>. How long a fresh print lasts and how far
/// apart they are: <c>assets/data/plains/plains_fauna.json</c> (<c>track_seconds</c>, <c>track_spacing_*</c>).
/// </summary>
public static class PegadaArt
{
    /// <summary>Colours: the mark, its lighter half, the shine of an examined trail.</summary>
    public static readonly Color Mark = new("#2a2219"), MarkLight = new("#5e4a34"), Shine = new("#d4fbf6");

    private static void R(CanvasItem c, Vector2 p, float w, float h, Color col) => c.DrawRect(new Rect2(Mathf.Round(p.X), Mathf.Round(p.Y), w, h), col);

    /// <summary>Draws the print <paramref name="t"/> on itself.</summary>
    public static void Draw(TrackPrint t, float time)
    {
        float fade = t.Opacity;
        if (fade <= 0) return;
        Vector2 f = t.Dir * 3f, s = new Vector2(-t.Dir.Y, t.Dir.X) * 2f;
        bool glow = t.Glow != 0;
        if (glow) R(t, new Vector2(-6, -5), 12, 10, new Color(Shine, (0.35f + 0.25f * Mathf.Sin(time * 6)) * 0.5f));
        Color c = glow ? Shine : new Color(Mark, fade), light = glow ? Shine : new Color(MarkLight, fade);
        if (t.HawkMark)
        {
            // T08g: three claw scratches raked the way it dived, and a fallen feather beside them (a tuft of fur when it took the prey)
            Vector2 side = new Vector2(-t.Dir.Y, t.Dir.X);
            for (int i = -1; i <= 1; i++) for (int k = 0; k < 3; k++) R(t, side * (i * 2) + t.Dir * k - Vector2.One, 1, 1, c);
            Color feather = glow ? Shine : new Color(new Color("#7a5a3c"), fade), quill = glow ? Shine : new Color(new Color("#e8dcc0"), fade);
            R(t, side * 5 - t.Dir * 2, 3, 1, feather); R(t, side * 5 - t.Dir * 2 + new Vector2(0, 1), 3, 1, quill);
            if (t.Deep) R(t, -side * 4 + t.Dir, 2, 2, glow ? Shine : new Color(new Color("#9a8a6a"), fade));
        }
        else if (t.WolfPaw)
        {
            // T08f: the wolf — an oval pad and four toes with claw points, wider than the fox's; the alpha's bigger and darker
            float k = t.Big ? 1.5f : 1f;
            Color m = glow ? Shine : new Color(t.Big ? new Color("#1a140e") : Mark, fade);
            Vector2 side = new Vector2(-t.Dir.Y, t.Dir.X);
            R(t, -Vector2.One, t.Big ? 3 : 2, 2, m);
            Vector2 tip = t.Dir * 3f * k;
            R(t, tip + side * 1.6f * k, 1, 1, m); R(t, tip - side * 1.6f * k, 1, 1, m);
            R(t, tip + t.Dir + side * 0.6f, 1, 1, m); R(t, tip + t.Dir - side * 0.6f, 1, 1, m);
            R(t, tip + t.Dir * 2.2f + side * 0.6f, 1, 1, light); R(t, tip + t.Dir * 2.2f - side * 0.6f, 1, 1, light); // the claws
        }
        else if (t.DeerHoof)
        {
            // T08e: the deer — two slim teardrops side by side, pointed the way it went; a fawn's smaller; a stag holding its
            // post presses them deep and spread (a darker, wider pair)
            Vector2 side = new Vector2(-t.Dir.Y, t.Dir.X) * (t.Deep ? 1.6f : 1f);
            float len = t.Small ? 1 : 2;
            Color deep = glow ? Shine : new Color(t.Deep ? new Color("#1a140e") : Mark, fade);
            R(t, side - Vector2.One, 1, 1, deep); R(t, -side - Vector2.One, 1, 1, deep);
            R(t, side + t.Dir * len - Vector2.One, 1, 1, t.Small ? light : deep); R(t, -side + t.Dir * len - Vector2.One, 1, 1, t.Small ? light : deep);
            if (t.Deep) { R(t, side - t.Dir * 1.5f - Vector2.One, 1, 1, light); R(t, -side - t.Dir * 1.5f - Vector2.One, 1, 1, light); } // the dew claws dig in
        }
        else if (t.FoxPaw)
        {
            // T08d: the fox — an oval pad and four small toes ahead of it, the prints falling one after the other in a line
            R(t, -Vector2.One, 2, 2, c);
            Vector2 tip = t.Dir * 3f, side = new Vector2(-t.Dir.Y, t.Dir.X);
            R(t, tip + side * 1.2f, 1, 1, c); R(t, tip - side * 1.2f, 1, 1, c);
            R(t, tip * 1.2f + side * 0.4f + t.Dir, 1, 1, light); R(t, tip * 1.2f - side * 0.4f + t.Dir, 1, 1, light);
        }
        else if (t.Hoof)
        {
            R(t, -s + f - Vector2.One, 2, 3, c); R(t, s + f - Vector2.One, 2, 3, c);
            R(t, -s - f - Vector2.One, 2, 2, light); R(t, s - f - Vector2.One, 2, 2, light);
        }
        else
        {
            R(t, -s - Vector2.One, 2, 2, c); R(t, s + f - Vector2.One, 2, 2, c); R(t, f * 2, 1, 1, light);
        }
    }
}
