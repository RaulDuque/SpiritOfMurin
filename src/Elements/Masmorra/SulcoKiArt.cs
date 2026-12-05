using Godot;

namespace SpiritOfMurin.Elements;

/// <summary>
/// T12b — gate 3 of the Masmorra do Sulco: a straight groove in the floor from a carved ring (the mouth) to a round door in
/// the wall. Ki that comes in by the mouth lights the groove as far as it got, then it fades; the rest stays dark. A hand on it
/// lights a palm. The light that runs it all lights the door's ring and the door sinks into the wall. Local coordinates: the
/// mouth at (0, 0), the groove going up (−Y) for <c>length</c> px to the door. Numbers in
/// <c>masmorra_do_sulco.json → gates.sulco</c>.
/// </summary>
public static class SulcoKiArt
{
    /// <summary>Colours.</summary>
    public static readonly Color Sulco = new("#2b2621"), Borda = new("#4a443a"), Ki = new("#3fae9e"), KiHi = new("#a6f2e2");

    /// <summary>
    /// The groove: <paramref name="lit"/> px lit from the mouth (or from <paramref name="from"/> px up when the light did not
    /// come in by the mouth), <paramref name="alpha"/> the light's strength, <paramref name="mouth"/> true when the mouth's ring shines.
    /// </summary>
    public static void Draw(CanvasItem c, float length, float from, float lit, float alpha, bool mouth, float t)
    {
        c.DrawRect(new Rect2(-2, -length, 4, length), Borda);
        c.DrawRect(new Rect2(-1, -length, 2, length), Sulco);
        c.DrawArc(Vector2.Zero, 9, 0, Mathf.Tau, 20, Sulco, 2);
        c.DrawArc(Vector2.Zero, 11, 0, Mathf.Tau, 20, new Color(Borda, 0.7f), 1);
        if (lit > 0 && alpha > 0)
        {
            float l = Mathf.Min(lit, length - from);
            c.DrawRect(new Rect2(-1, -from - l, 2, l), new Color(KiHi, alpha));
            c.DrawRect(new Rect2(-2, -from - l, 4, l), new Color(Ki, alpha * 0.4f));
            c.DrawRect(new Rect2(-2, -from - l - 1, 4, 2), new Color(KiHi, alpha));
        }
        if (mouth) c.DrawArc(Vector2.Zero, 9, 0, Mathf.Tau, 20, new Color(KiHi, 0.8f * Mathf.Max(alpha, 0.3f)), 2);
    }

    /// <summary>The round door (centre at (0, 0)), its ring lit by <paramref name="ring"/> (0 → 1), sinking when open (0 → 1).</summary>
    public static void Porta(CanvasItem c, Vector2 size, float ring, float aberta)
    {
        var r = new Rect2(-size / 2, size);
        c.DrawRect(r, MasmorraArt.Junta);
        float s = 1 - aberta, rad = Mathf.Min(size.X / 2 - 4, 13);
        if (s <= 0.01f) { c.DrawCircle(Vector2.Zero, rad, new Color("#0c0b0a")); return; }
        c.DrawRect(new Rect2(r.Position.X, r.Position.Y, r.Size.X, r.Size.Y), MasmorraArt.PortaPedra.Darkened(0.2f));
        c.DrawCircle(Vector2.Zero, rad * s, new Color("#6d665a"));
        c.DrawArc(Vector2.Zero, rad * s, 0, Mathf.Tau, 24, new Color("#93897a"), 1);
        c.DrawArc(Vector2.Zero, 5 * s, 0, Mathf.Tau, 14, ring > 0 ? new Color(KiHi, ring) : Borda, 1);
    }
}
