using Godot;
using SpiritOfMurin.Characters.Visual;

namespace SpiritOfMurin.Elements;

/// <summary>
/// The riverbank willow (salgueiro): a PNG sprite (<c>assets/art/natureza/arvores/moss_tree*</c>, no painted shadow: the
/// ground shadow is <c>PlainsShadows</c>'), swaying a little more than the pine (it is a soft crown) and turning about
/// its foot when it falls (simple transforms in <see cref="NaturezaRaster"/>). It shares the pine's work: axe notches,
/// the fall and the stump (<see cref="Stump"/>). Data: <c>assets/data/elements/arvores/salgueiro.json</c> (collision,
/// drops); <c>look</c> (crown colours, strands) no longer changes the drawing.
/// </summary>
public sealed class SalgueiroArt : ElementArt
{
    /// <summary>Bark of the willow (greyer than the pine's), its shade, the cut wood.</summary>
    public static readonly Color Bark = new("#6a5a44"), BarkShade = new("#4a3e2e"), CutWood = new("#d8c08a");

    /// <inheritdoc />
    public override void Draw(CanvasItem c, ElementDef? def, in ElementPose p)
    {
        if (EstiloNatureza.Codigo && def == null) { FloraCodigo.Salgueiro(c, def, p); return; } // style "Código": the old drawing in code
        int hv = Hv(p.Variation);
        float by = -3;
        if (p.State == ElementState.Depleted) { Stump(c, by); return; }
        if (p.State == ElementState.Falling) Stump(c, by);
        if (EstiloNatureza.Codigo) NaturezaViva.Desenhar(c, p, hv, true);
        else
        {
            var sprite = NaturezaRaster.Arvore(NaturezaRaster.Musgo, hv / 2);
            if (sprite == null) { NaturezaRaster.Reserva(c, by, 24, 50); return; }
            NaturezaRaster.Arvore(c, sprite, p, hv, by, 1.3f);
        }
        if (p.State == ElementState.Falling) return;
        if (p.Progress > 0)
        {
            c.DrawSetTransform(Vector2.Zero,0,new Vector2((c as WorldElement)?.LarguraTronco ?? 1,1));
            int n = Mathf.CeilToInt(p.Progress * 4);
            for (int i = 0; i < n; i++) { Fill(c, -4, by - 4 - i * 2, 3, 2, BarkShade); Fill(c, -3, by - 4 - i * 2, 2, 1, CutWood); }
            c.DrawSetTransform(Vector2.Zero);
        }
    }

    private static void Stump(CanvasItem c, float by)
    {
        float width = (c as WorldElement)?.LarguraTronco ?? 1;
        c.DrawSetTransform(Vector2.Zero,0,new Vector2(width,1));
        Fill(c, -5, by - 6, 10, 7, Outline); Fill(c, -4, by - 5, 8, 5, Bark); Fill(c, 1, by - 5, 3, 5, BarkShade);
        Fill(c, -4, by - 6, 8, 1, CutWood);
        c.DrawSetTransform(Vector2.Zero);
    }
}
