using Godot;
using SpiritOfMurin.Characters;

namespace SpiritOfMurin.Elements;

/// <summary>
/// The Pata Serrilhada (T08c): the Gafanhoto-Lâmina's hind leg used as an improvised blade — a pale, slightly longer edge
/// than the stone knife, with dark teeth along the cutting side and the green knee of the leg as the grip.
/// <b>Where to change it:</b> the length in <see cref="Length"/>; the edge (2 px), the teeth (every 2 px on the lower side)
/// and the knee grip (3×3) in <see cref="InHand"/>; the colours in the constants. The strike's numbers are data:
/// <c>assets/data/equipamento/armas/pata_serrilhada.json</c> → <c>weapon</c>.
/// </summary>
public sealed class PataSerrilhadaArt : ArmaArt
{
    /// <summary>The pale chitin edge, its teeth, the green knee (the grip) and its dark band.</summary>
    public static readonly Color Lamina = new("#e2dab0"), Dente = new("#3a3424"), Joelho = new("#7c9a46"), JoelhoEscuro = new("#4f6630");

    /// <inheritdoc />
    public override float Length => 0.5f;

    /// <inheritdoc />
    public override void InHand(PixelPainter p, FighterPose f)
    {
        p.Line(f.Hand.X, f.Hand.Y, f.Tip.X, f.Tip.Y, Lamina, 2);
        // the teeth: dark notches every other pixel on the side away from the back of the blade
        Vector2 d = f.Tip - f.Hand;
        int n = Mathf.Max(2, (int)d.Length());
        Vector2 side = new Vector2(-d.Y, d.X).Normalized();
        if (side.Y < 0) side = -side; // the cutting side faces down/out
        for (int i = 3; i < n - 1; i += 2)
        {
            var q = f.Hand.Lerp(f.Tip, i / (float)n) + side;
            p.Rect(Mathf.Round(q.X), Mathf.Round(q.Y), 1, 1, Dente);
        }
        p.Rect(f.Hand.X - 1, f.Hand.Y - 1, 3, 3, Joelho);
        p.Rect(f.Hand.X - 1, f.Hand.Y + 1, 3, 1, JoelhoEscuro);
    }
}
