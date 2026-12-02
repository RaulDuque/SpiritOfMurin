using Godot;
using SpiritOfMurin.Characters;

namespace SpiritOfMurin.Elements;

/// <summary>
/// The Lança de Bambu (T18b, family <c>haste</c>): a long pale bamboo shaft with dark node rings, a flint point lashed on
/// with a strip, and the butt end showing behind the hand.
/// <b>Reach and drawing agree in the eight directions:</b> the pose puts the hand 11 px from the feet and the tip
/// 20 px × <see cref="Length"/> past it, on the same 3/4 ellipse in every direction, so the point is drawn at
/// 11 + 20 × 2.15 = 54 px, the <c>reach</c> of <c>assets/data/equipamento/armas/lanca_bambu.json</c>. If you change the
/// reach, set <see cref="Length"/> = (reach − 11) / 20.
/// <b>Where to change it:</b> the nodes (<see cref="Nodes"/>), the point (4 px, 2 thick), the lashing (2 px behind the
/// point), the butt (4 px behind the hand) in <see cref="InHand"/>; the colours in the constants.
/// </summary>
public sealed class LancaBambuArt : ArmaArt
{
    /// <summary>The shaft, its shade, the node rings, the flint point and its edge, the lashing strip.</summary>
    public static readonly Color Haste = new("#cdb56a"), HasteSombra = new("#9c8646"), No = new("#6b5a2c"), Ponta = new("#8c8a80"), Fio = new("#c9c6ba"), Tira = new("#e6dcc0");

    /// <summary>Where the node rings sit along the shaft (fractions from the hand to the tip).</summary>
    private static readonly float[] Nodes = { 0.25f, 0.5f, 0.72f };

    /// <inheritdoc />
    public override float Length => 2.15f;

    /// <inheritdoc />
    public override void InHand(PixelPainter p, FighterPose f)
    {
        Vector2 hand = f.Hand, tip = f.Tip;
        Vector2 d = (tip - hand).LengthSquared() > 0.01f ? (tip - hand).Normalized() : Vector2.Right;
        float len = (tip - hand).Length();
        Vector2 pointAt = tip - d * 4;
        // the butt behind the hand, then the shaft to the point, with a shade line under it
        p.Line(hand.X - d.X * 4, hand.Y - d.Y * 4, pointAt.X, pointAt.Y, Haste, 2);
        Vector2 under = Mathf.Abs(d.X) > Mathf.Abs(d.Y) ? new Vector2(0, 1) : new Vector2(1, 0);
        p.Line(hand.X + under.X, hand.Y + under.Y, pointAt.X + under.X, pointAt.Y + under.Y, HasteSombra, 1);
        foreach (float n in Nodes)
        {
            var q = hand.Lerp(pointAt, n);
            p.Rect(Mathf.Round(q.X), Mathf.Round(q.Y), 2, 2, No);
        }
        // the lashing just behind the point, and the flint point with its pale edge
        var lash = pointAt - d * 1;
        p.Rect(Mathf.Round(lash.X), Mathf.Round(lash.Y), 2, 2, Tira);
        p.Line(pointAt.X, pointAt.Y, tip.X, tip.Y, Ponta, 2);
        p.Rect(tip.X, tip.Y, 1, 1, Fio);
        if (len < 8) p.Rect(hand.X - 1, hand.Y - 1, 3, 3, Haste); // a very short pose: just the grip
    }
}
