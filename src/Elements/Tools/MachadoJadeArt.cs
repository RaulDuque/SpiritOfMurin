using Godot;
using SpiritOfMurin.Characters;

namespace SpiritOfMurin.Elements;

/// <summary>
/// The jade axe (T18c, item <c>machado_jade</c>): a polished wedge of Jade da Carpa Celeste on a pine handle, bound with a
/// cream thong. The head is wider than the stone axe's (one pixel more across), green with a pale polished edge and a dark
/// heel, so it reads as jade from far. The numbers (power, reach, durability) are data in
/// <c>assets/data/equipamento/ferramentas/machado_jade.json</c>; the jade's conduction is in
/// <c>assets/data/materiais/propriedades.json</c>.
/// <b>Where to change it:</b>
/// <list type="bullet">
/// <item>the head's width: the <c>4</c> and <c>5</c> in <see cref="InHand"/> (px across the handle's line);</item>
/// <item>the binding: the 2×2 rectangle two pixels behind the head;</item>
/// <item>the colours: the constants (the handle is the stone tools' <see cref="ToolArt.Wood"/>).</item>
/// </list>
/// </summary>
public sealed class MachadoJadeArt : ArmaArt
{
    /// <summary>Jade body, its dark heel, the polished edge, the binding.</summary>
    public static readonly Color Jade = new("#3fae7e"), JadeShade = new("#1f6e4c"), JadeEdge = new("#a6f2c8"), Binding = new("#c9b48a");

    /// <inheritdoc />
    public override float Length => 0.55f;

    /// <inheritdoc />
    public override void InHand(PixelPainter p, FighterPose f)
    {
        Vector2 hand = f.Hand, h = f.Tip;
        Vector2 d = (h - hand).LengthSquared() > 0.01f ? (h - hand).Normalized() : Vector2.Right;
        Vector2 n = new Vector2(-d.Y, d.X) * (Characters.Visual.EstiloPersonagens.Codigo && f.S < 0 ? -1 : 1); // "Código": the head hangs the same way looking left or right; "Atual" is as it was
        p.Line(hand.X, hand.Y, h.X, h.Y, ToolArt.Wood, 2);
        p.Line(hand.X, hand.Y + 1, h.X, h.Y + 1, ToolArt.WoodShade, 1);
        // the wedge: the dark heel behind, the jade body, the polished edge at the far side
        p.Line(h.X - d.X - n.X, h.Y - d.Y - n.Y, h.X - d.X + n.X * 4, h.Y - d.Y + n.Y * 4, JadeShade, 1);
        p.Line(h.X - n.X, h.Y - n.Y, h.X + n.X * 4, h.Y + n.Y * 4, Jade, 3);
        p.Line(h.X + n.X * 5 - d.X, h.Y + n.Y * 5 - d.Y, h.X + n.X * 5 + d.X, h.Y + n.Y * 5 + d.Y, JadeEdge, 1);
        p.Rect(h.X - d.X * 2, h.Y - d.Y * 2, 2, 2, Binding);
    }
}
