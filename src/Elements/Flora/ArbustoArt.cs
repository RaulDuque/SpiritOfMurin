using Godot;
using SpiritOfMurin.Characters.Visual;

namespace SpiritOfMurin.Elements;

/// <summary>
/// The bush (arbusto): a PNG sprite (<c>assets/art/natureza/arbustos</c>, no painted shadow: the ground shadow is
/// <c>PlainsShadows</c>'), plain, with red berries or with small flowers by the variation. It sways with the wind and,
/// when a body (the swordsman, a rabbit, a boar) goes through it, it <b>leans</b> toward where the body goes and squashes
/// a little, then springs back (pedido 14, delivery 5): simple transforms of the sprite about its foot. The bend comes in
/// <see cref="ElementPose.Bend"/> (worked out by <see cref="WorldElement"/> from the bodies nearby).
/// <b>Where to change it:</b> which sprite in <see cref="Lisos"/>, how far it leans in <see cref="PartScale"/>.
/// Data: <c>assets/data/elements/arbustos/arbusto.json</c> (<c>contact_radius</c>).
/// </summary>
public sealed class ArbustoArt : ElementArt
{
    /// <summary>Leaf greens: dark, mid, light; berry; flower.</summary>
    public static readonly Color[] Leaf = { new("#2f4a2c"), new("#456a3a"), new("#5f8a4a"), new("#7a3a32"), new("#efe4c8") };
    /// <summary>How much the bush widens per px of bend.</summary>
    public const float PartScale = 0.8f;

    /// <summary>The sprites (folder <c>arbustos</c>): plain, with berries (red flowers), with small flowers (blue, pink).</summary>
    private static readonly string[] Lisos = { "bush_simple1_1", "bush_simple2_1", "bush_simple1_2", "bush_simple2_2" };
    private static readonly string[] Bagas = { "bush_red_flowers2", "bush_orange_flowers2" };
    /// <remarks>Sprint 3 (A, curadoria): the pink flowers are out of the plain's style; the coloured bushes are a rare accent (about 1 in 12 each); the flower bush keeps only the 32 px sprite, the size of the plain and berry bushes.</remarks>
    private static readonly string[] Flores = { "bush_blue_flowers2" };

    /// <inheritdoc />
    public override void Draw(CanvasItem c, ElementDef? def, in ElementPose p)
    {
        if (EstiloNatureza.Codigo) { FloraCodigo.Arbusto(c, def, p); return; } // style "Código": the old drawing in code
        int hv = Hv(p.Variation);
        string[] grupo = hv % 12 == 0 ? Bagas : hv % 12 == 5 ? Flores : Lisos;
        var sprite = NaturezaRaster.Obter("arbustos", grupo[hv / 5 % grupo.Length]);
        if (sprite == null) { NaturezaRaster.Reserva(c, -2, 22, 18); return; }
        int sway = Mathf.RoundToInt(Mathf.Sin(p.Time * 1.1f + hv) * 0.6f + Mathf.Clamp(p.Wind, -1, 1.5f));
        // a passing body: the leaves lean along its way and the bush squashes and widens a little
        float lean = Mathf.Clamp(p.Bend.X, -6, 6), len = p.Bend.Length();
        float dip = Mathf.Clamp(len * 0.4f, 0, 3), part = Mathf.Clamp(len * PartScale, 0, 4);
        float top = Mathf.Round(lean * 0.8f) + sway; // px the top moves sideways
        NaturezaRaster.Desenhar(c, sprite, 0, -2, top / sprite.A, 1 + part * 0.04f, 1 - dip * 0.04f);
    }
}
