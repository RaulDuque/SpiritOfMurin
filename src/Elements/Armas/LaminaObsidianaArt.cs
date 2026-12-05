using Godot;
using SpiritOfMurin.Characters;

namespace SpiritOfMurin.Elements;

/// <summary>
/// The obsidian blade (T18c, item <c>lamina_obsidiana</c>): a long knapped flake of Obsidiana do Portão Sombrio, black
/// with a violet glint along the edge, on a short wooden grip wrapped in thong. Longer than the stone knife, shorter than
/// the sword. The numbers (reach, damage, durability) are data in <c>assets/data/equipamento/armas/lamina_obsidiana.json</c>.
/// <b>Where to change it:</b>
/// <list type="bullet">
/// <item>the length: <see cref="Length"/> (1 = the sword; 0.65 now, from the reach 24: (24 − 11) / 20). The strike's reach is data (<c>reach</c>);</item>
/// <item>the glint: the 1 px line one pixel off the core in <see cref="InHand"/>; the lightest pixel is the tip;</item>
/// <item>the grip and its wrap: the two rectangles at the hand;</item>
/// <item>the colours: the constants.</item>
/// </list>
/// </summary>
public sealed class LaminaObsidianaArt : ArmaArt
{
    /// <summary>The glass core, its glint, the tip's light, the grip, the wrap.</summary>
    public static readonly Color Glass = new("#2a2430"), Glint = new("#8a6ab8"), TipLight = new("#e0d0ff"), Grip = new("#5c3a1e"), Wrap = new("#c9b48a");

    /// <inheritdoc />
    public override float Length => 0.65f;

    /// <inheritdoc />
    public override void InHand(PixelPainter p, FighterPose f)
    {
        Vector2 hand = f.Hand, tip = f.Tip;
        Vector2 d = (tip - hand).LengthSquared() > 0.01f ? (tip - hand).Normalized() : Vector2.Right;
        Vector2 n = new(-d.Y, d.X);
        Vector2 off = Mathf.Abs(n.X) > Mathf.Abs(n.Y) ? new Vector2(Mathf.Sign(n.X), 0) : new Vector2(0, Mathf.Sign(n.Y));
        p.Line(hand.X + d.X * 2, hand.Y + d.Y * 2, tip.X, tip.Y, Glass, 2);
        p.Line(hand.X + d.X * 4 + off.X, hand.Y + d.Y * 4 + off.Y, tip.X - d.X * 2 + off.X, tip.Y - d.Y * 2 + off.Y, Glint, 1);
        p.Rect(tip.X, tip.Y, 1, 1, TipLight);
        p.Rect(hand.X - 1, hand.Y - 1, 3, 3, Grip);
        p.Rect(hand.X + d.X * 1.5f, hand.Y + d.Y * 1.5f, 1, 1, Wrap);
    }
}
