using Godot;
using SpiritOfMurin.Characters;

namespace SpiritOfMurin.Elements;

/// <summary>
/// T10 — the shovel: in the swordsman's hand (a long handle with a T grip and a flat blade beyond the tip the pose gives,
/// in line with the handle, so it reads apart from the axe's wedge and the pickaxe's cross head) and its bag icons
/// (<c>pa_velha</c>, <c>pa_lapidada</c>).
/// <b>Where to change it:</b> the blade's size in <see cref="BladeLength"/> and <see cref="BladeWidth"/>, the colours in the
/// constants below, the hand drawing in <see cref="InHand"/>, the icons in <see cref="Icon"/>.
/// </summary>
public sealed class PaArt : ArmaArt
{
    /// <summary>Colours: handle, its shade, the old bronze blade, its verdigris, the blade's worn edge, the T grip.</summary>
    public static readonly Color Wood = new("#7a5a3a"), WoodShade = new("#5a3e28"), Bronze = new("#9a7448"), Verdigris = new("#5f8f72"), Edge = new("#d8c49a"), Grip = new("#4e3824");

    /// <summary>How far (px) the blade goes past the tip, and how wide it is.</summary>
    public const float BladeLength = 5;
    /// <summary>The blade's width (px).</summary>
    public const int BladeWidth = 5;

    private readonly bool _lapidada;

    /// <summary>The old bronze shovel; <paramref name="lapidada"/>: the lapidated one (polished stone on bamboo, as its icon).</summary>
    public PaArt(bool lapidada = false) { _lapidada = lapidada; }

    /// <inheritdoc />
    public override float Length => 0.6f;

    /// <inheritdoc />
    public override void InHand(PixelPainter p, FighterPose f)
    {
        Vector2 hand = f.Hand, tip = f.Tip;
        Vector2 d = (tip - hand).LengthSquared() > 0.01f ? (tip - hand).Normalized() : Vector2.Right;
        Vector2 n = new(-d.Y, d.X);
        // the handle and its T grip behind the hand
        p.Line(hand.X, hand.Y, tip.X, tip.Y, _lapidada ? ToolArt.Bamboo : Wood, 2);
        p.Line(hand.X, hand.Y + 1, tip.X, tip.Y + 1, _lapidada ? ToolArt.BambooShade : WoodShade, 1);
        Vector2 g = hand - d * 2;
        p.Line(g.X - n.X * 2, g.Y - n.Y * 2, g.X + n.X * 2, g.Y + n.Y * 2, Grip, 1);
        // the flat blade in line with the handle, a verdigris stain (or the polish's glint) and the worn edge at its end
        Vector2 end = tip + d * BladeLength;
        p.Line(tip.X, tip.Y, end.X, end.Y, _lapidada ? ToolArt.Polished : Bronze, BladeWidth);
        p.Rect(tip.X + d.X * 2 + n.X, tip.Y + d.Y * 2 + n.Y, 1, 1, _lapidada ? Colors.White : Verdigris);
        p.Line(end.X - n.X * 2, end.Y - n.Y * 2, end.X + n.X * 2, end.Y + n.Y * 2, _lapidada ? ToolArt.PolishedEdge : Edge, 1);
    }

    /// <summary>The bag icon of <paramref name="id"/> ("pa_velha": bronze and verdigris; "pa_lapidada": polished stone on bamboo), centred at <paramref name="c"/>.</summary>
    public static void Icon(CanvasItem ci, string id, Vector2 c, float s)
    {
        void R(float x, float y, float w, float h, string col) => ci.DrawRect(new Rect2(c.X + x * s, c.Y + y * s, w * s, h * s), new Color(col));
        void O(float x, float y, float w, float h) => ci.DrawRect(new Rect2(c.X + (x - 1) * s, c.Y + (y - 1) * s, (w + 2) * s, (h + 2) * s), new Color("#2a2118"));
        bool old = id == "pa_velha";
        string handle = old ? "#6a4e34" : "#7fae5d", blade = old ? "#9a7448" : "#b8b6ac", light = old ? "#d8c49a" : "#e6e4da";
        O(-3, -8, 6, 1); O(-1, -7, 2, 8); O(-3, 1, 6, 6);
        R(-3, -8, 6, 1, "#4e3824"); R(-1, -7, 2, 8, handle); R(0, -7, 1, 8, old ? "#5a3e28" : "#5f8f4a");
        R(-3, 1, 6, 5, blade); R(-2, 6, 4, 1, blade); R(-3, 1, 1, 5, light);
        if (old) { R(1, 3, 1, 1, "#5f8f72"); R(-1, 5, 1, 1, "#5f8f72"); R(0, -3, 1, 1, "#2a2118"); } // verdigris and a crack in the handle
        else R(1, 2, 1, 1, "#ffffff");
    }
}
