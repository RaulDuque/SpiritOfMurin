using Godot;
using SpiritOfMurin.Characters;

namespace SpiritOfMurin.Elements;

/// <summary>
/// The Adagas de Osso (T18b, family <c>dupla</c>): two short ivory bone blades with grips wrapped in strips. One is in the
/// front hand (it strikes); the other rides in the back hand, point down, and shows on the body.
/// <b>Reach and drawing agree in the eight directions:</b> the tip is drawn at 11 + 20 × 0.45 = 20 px from the feet, the
/// <c>reach</c> of <c>assets/data/equipamento/armas/adagas_osso.json</c> (see <see cref="LancaBambuArt"/> for the rule).
/// <b>Where to change it:</b> the length in <see cref="Length"/>; the blade (2 px, a pale edge), the wrapped grip (3×2)
/// in <see cref="InHand"/>; the second dagger in <see cref="OnBody"/>; the colours in the constants.
/// </summary>
public sealed class AdagasOssoArt : ArmaArt
{
    /// <summary>The bone, its pale edge, the wrapped grip and its shade.</summary>
    public static readonly Color Osso = new("#ebe3cf"), OssoSombra = new("#bdb39b"), Cabo = new("#e6dcc0"), CaboSombra = new("#8a7a5a");

    /// <inheritdoc />
    public override float Length => 0.45f;

    /// <inheritdoc />
    public override void OnBody(PixelPainter p, FighterPose f)
    {
        // the second dagger in the back hand, point down by the hip (hidden behind the body from the back)
        if (f.Back) return;
        float x = f.LeanX + (f.Profile ? -f.S * 5 : -f.S * 7), y = f.ShoulderY + 13;
        p.Rect(x, y, 2, 2, Cabo);
        p.Rect(x, y + 1, 2, 1, CaboSombra);
        p.Line(x, y + 2, x, y + 7, Osso, 2);
        p.Rect(x + (f.S > 0 ? 1 : 0), y + 7, 1, 1, OssoSombra);
    }

    /// <inheritdoc />
    public override void InHand(PixelPainter p, FighterPose f)
    {
        Vector2 d = (f.Tip - f.Hand).LengthSquared() > 0.01f ? (f.Tip - f.Hand).Normalized() : Vector2.Right;
        Vector2 from = f.Hand + d * 2;
        p.Line(from.X, from.Y, f.Tip.X, f.Tip.Y, Osso, 2);
        Vector2 under = Mathf.Abs(d.X) > Mathf.Abs(d.Y) ? new Vector2(0, 1) : new Vector2(1, 0);
        p.Line(from.X + under.X, from.Y + under.Y, f.Tip.X + under.X, f.Tip.Y + under.Y, OssoSombra, 1);
        p.Rect(f.Hand.X - 1, f.Hand.Y - 1, 3, 2, Cabo);
        p.Rect(f.Hand.X - 1, f.Hand.Y + 1, 3, 1, CaboSombra);
    }
}
