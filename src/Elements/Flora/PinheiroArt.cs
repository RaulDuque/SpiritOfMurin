using Godot;
using SpiritOfMurin.Characters.Visual;

namespace SpiritOfMurin.Elements;

/// <summary>
/// The pine (pinheiro): a PNG sprite (<c>assets/art/natureza/arvores/christmas_tree*</c>, no painted shadow: the ground
/// shadow is <c>PlainsShadows</c>'), swaying with the wind and turning about its foot when it falls (simple transforms in
/// <see cref="NaturezaRaster"/>). The axe's notches and the stump are still drawn here (<see cref="Notches"/>, <see cref="Stump"/>).
/// Data: <c>assets/data/elements/arvores/pinheiro.json</c> (collision, drops); <c>look</c> no longer changes the drawing.
/// </summary>
public sealed class PinheiroArt : ElementArt
{
    /// <summary>Trunk colours: bark, shade, cut wood (the notches and the stump), its ring.</summary>
    public static readonly Color Bark = new("#5a3e28"), BarkShade = new("#3e2a1a"), CutWood = new("#c9a26a"), CutRing = new("#8a6a3e");

    /// <inheritdoc />
    public override void Draw(CanvasItem c, ElementDef? def, in ElementPose p)
    {
        if (EstiloNatureza.Codigo) { FloraCodigo.Pinheiro(c, def, p); return; } // style "Código": the old drawing in code
        int hv = Hv(p.Variation);
        float by = -3;
        // a sombra no chão é do PlainsShadows: o sprite e o toco não pintam nenhuma
        if (p.State == ElementState.Depleted) { Stump(c, by); return; }
        if (p.State == ElementState.Falling) Stump(c, by);
        var sprite = NaturezaRaster.Arvore(NaturezaRaster.Conifera, hv / 2);
        if (sprite == null) { NaturezaRaster.Reserva(c, by, 24, 60); return; }
        // balança com o vento em pé; caindo, gira em volta do pé até a copa bater no chão
        NaturezaRaster.Arvore(c, sprite, p, hv, by);
        if (p.State == ElementState.Falling) return;
        if (p.Progress > 0) Notches(c, by, p.Progress);
    }

    /// <summary>The axe's notches: up to four light chips in the trunk, more with the work done.</summary>
    private static void Notches(CanvasItem c, float by, float progress)
    {
        int n = Mathf.CeilToInt(progress * 4);
        for (int i = 0; i < n; i++)
        {
            float y = by - 4 - i * 2;
            Fill(c, -3, y, 3, 2, BarkShade); Fill(c, -2, y, 2, 1, CutWood);
        }
        if (progress > 0.6f) Fill(c, -1, by - 10, 1, 7, BarkShade); // the trunk is close to giving
    }

    /// <summary>What an axe leaves: a short trunk with the cut wood on top.</summary>
    private static void Stump(CanvasItem c, float by)
    {
        Fill(c, -4, by - 6, 8, 7, Outline); Fill(c, -3, by - 5, 6, 5, Bark); Fill(c, 1, by - 5, 2, 5, BarkShade);
        Fill(c, -3, by - 6, 6, 1, CutWood); Fill(c, -1, by - 6, 2, 1, CutRing);
    }
}
