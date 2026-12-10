using Godot;
using SpiritOfMurin.Characters;

namespace SpiritOfMurin.Elements;

/// <summary>
/// The tools in the swordsman's hand (pedido 14, Entrega 5): the axe and the pickaxe, drawn from the hand to the
/// tip the pose gives (the same line the knife and the sword use), with the prototype's outline.
/// <b>Where to change them:</b> the handle in <see cref="Handle"/>, the axe's head in the "machado" case, the
/// pickaxe's head in the "picareta" case, the colours in the constants below. The bag's icons are in
/// <c>src/Game/ItemIcons.cs</c> (cases <c>machado_*</c>, <c>picareta_*</c>).
/// </summary>
public static class ToolArt
{
    /// <summary>Colours: handle, its shade, the stone head, its light edge, the binding.</summary>
    public static readonly Color Wood = new("#7a5a3a"), WoodShade = new("#5a3e28"), Stone = new("#8c8a80"), StoneEdge = new("#d6d4ca"), Binding = new("#c8b48a");

    /// <summary>The lapidated tools' colours (as their bag icons): the polished stone, its light, the bamboo handle, its shade, its nodes.</summary>
    public static readonly Color Polished = new("#b8b6ac"), PolishedEdge = new("#e8e6dc"), Bamboo = new("#7fae5d"), BambooShade = new("#5a8a40"), BambooNode = new("#4e7a36");

    /// <summary>
    /// Draws the tool <paramref name="kind"/> ("machado", "picareta") from <paramref name="hand"/> to <paramref name="tip"/>. <paramref name="side"/> is
    /// the profile's side (the pose's S): the head goes on the same side of the handle looking left or right. <paramref name="lapidado"/> draws
    /// polished stone on bamboo (the lapidated tools).
    /// </summary>
    public static void Draw(PixelPainter p, string kind, Vector2 hand, Vector2 tip, int side = 1, bool lapidado = false)
    {
        Vector2 d = (tip - hand).LengthSquared() > 0.01f ? (tip - hand).Normalized() : Vector2.Right;
        Vector2 n = new Vector2(-d.Y, d.X) * (side < 0 ? -1 : 1);
        Color stone = lapidado ? Polished : Stone, edge = lapidado ? PolishedEdge : StoneEdge;
        Handle(p, hand, tip, lapidado);
        Vector2 h = tip; // the head sits at the far end
        switch (kind)
        {
            case "machado": // a wedge of stone on one side
                p.Line(h.X - n.X * 1, h.Y - n.Y * 1, h.X + n.X * 4, h.Y + n.Y * 4, stone, 3);
                p.Line(h.X + n.X * 4 - d.X, h.Y + n.Y * 4 - d.Y, h.X + n.X * 4 + d.X, h.Y + n.Y * 4 + d.Y, edge, 1);
                if (lapidado) p.Rect(h.X + n.X * 2 + d.X, h.Y + n.Y * 2 + d.Y, 1, 1, Colors.White);
                p.Rect(h.X - d.X * 2, h.Y - d.Y * 2, 2, 2, Binding);
                break;
            case "picareta": // a point on each side, the long one forward
                p.Line(h.X - n.X * 3, h.Y - n.Y * 3, h.X + n.X * 5, h.Y + n.Y * 5, stone, 2);
                p.Rect(h.X + n.X * 5, h.Y + n.Y * 5, 1, 1, edge);
                if (lapidado) p.Rect(h.X + n.X * 2, h.Y + n.Y * 2, 1, 1, Colors.White);
                p.Rect(h.X - d.X * 2, h.Y - d.Y * 2, 2, 2, Binding);
                break;
        }
    }

    /// <summary>The handle with its shaded side: pine, or bamboo with two nodes.</summary>
    private static void Handle(PixelPainter p, Vector2 hand, Vector2 tip, bool bamboo)
    {
        p.Line(hand.X, hand.Y, tip.X, tip.Y, bamboo ? Bamboo : Wood, 2);
        p.Line(hand.X, hand.Y + 1, tip.X, tip.Y + 1, bamboo ? BambooShade : WoodShade, 1);
        if (!bamboo) return;
        Vector2 q1 = hand.Lerp(tip, 0.4f), q2 = hand.Lerp(tip, 0.75f);
        p.Rect(q1.X - 1, q1.Y, 2, 1, BambooNode);
        p.Rect(q2.X - 1, q2.Y, 2, 1, BambooNode);
    }
}
