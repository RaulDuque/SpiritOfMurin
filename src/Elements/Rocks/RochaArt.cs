using Godot;
using SpiritOfMurin.Characters.Visual;

namespace SpiritOfMurin.Elements;

/// <summary>
/// The rock (rocha): a PNG sprite (<c>assets/art/natureza/rochas/rockN_*</c>, no painted shadow: the projected shadow is
/// <c>PlainsShadows</c>' (z −6)). Every stone is rock 4 (mossy grey; the variation still
/// picks the profile and the size); a rusty rock (<c>look.rust</c>) is rock 2 and a rock that can be mined (<c>veined</c>)
/// is also rock 4, with white glints. The common rocks use the small sizes (3 and 4), so
/// they differ from the special rocks (<see cref="RochaTalhadaArt"/>), which use the big ones. The pickaxe opens 1 px
/// <b>cracks</b> that grow with the work; used up, it leaves rubble (small stones of the same family).
/// <b>Where to change it:</b> the choice of sprite in <see cref="Sprite"/>. Data: <c>assets/data/elements/rochas/*.json</c>.
/// The collision is the data's base, not this drawing.
/// </summary>
public sealed class RochaArt : ElementArt
{
    /// <summary>Greys of the stone: light top, top, face, dark side (kept for the tools that read them).</summary>
    public static readonly Color[] Greys = { new("#a3a091"), new("#8a877a"), new("#5d5b51"), new("#3b3a34") };
    /// <summary>The cracks' colour.</summary>
    public static readonly Color Crack = new("#24231f");
    /// <summary>The ground over a buried rock's foot: earth, dark earth, grass, dry grass.</summary>
    public static readonly Color[] Solo = { new("#6a5a3e"), new("#4a3e2a"), new("#5f7d44"), new("#7a8a4e") };
    /// <summary>The warm tint a campfire puts on the lit flank.</summary>
    public static readonly Color Fogo = new("#e09a50");

    /// <summary>The three profiles, chosen by the variation.</summary>
    public enum Perfil { Exposta, Enterrada, Fraturada }

    /// <summary>The profile of a variation.</summary>
    public static Perfil PerfilDe(int variation) => (Perfil)(Hv(variation) % 3);

    /// <summary>
    /// The family (1 to 8) of the sprite. Sprint 3 (A, curadoria): a single grey family, rock 4 (mossy grey), for every common
    /// and veined stone, so the plain does not mix beige, lavender and ice stones; only the rusty rock (<c>look.rust</c>) keeps
    /// rock 2. The PNGs of rocks 1, 3, 5, 6, 7 and 8 stay in the folder (other biomes, dungeons), they are just not used here.
    /// </summary>
    private static int Familia(ElementDef? def, int hv)
    {
        if (def != null && def.Look.ContainsKey("rust")) return 2;
        return 4;
    }

    /// <inheritdoc />
    public override void Draw(CanvasItem c, ElementDef? def, in ElementPose p)
    {
        if (EstiloNatureza.Codigo) { RochasCodigo.Rocha(c, def, p); return; } // style "Código": the old drawing in code
        int hv = Hv(p.Variation);
        const float pe = -2;
        int fam = Familia(def, hv);
        bool inteira = p.State == ElementState.Standing;
        float k = inteira ? 0 : p.State == ElementState.Depleted ? 1 : Mathf.Clamp(p.FallT, 0, 1);
        if (!inteira) NaturezaRaster.Entulho(c, "rochas", NaturezaRaster.Rocha(fam, 4), NaturezaRaster.Rocha(fam, 5), hv, k, pe); // breaking: the stone sinks and splits, pieces spread
        if (k >= 1) return;
        var sprite = NaturezaRaster.Obter("rochas", NaturezaRaster.Rocha(fam, hv / 3 % 4 == 0 ? 4 : 3));
        if (sprite == null) { NaturezaRaster.Reserva(c, pe, 22, 18); return; }
        NaturezaRaster.Desenhar(c, sprite, 0, pe, 0, 1, 1 - k, inteira ? p.Flash : 0);
        if (!inteira) return;
        if (def is { Veined: true }) NaturezaRaster.Brilho(c, sprite, pe, hv, p.Time);
        if (p.Progress > 0) NaturezaRaster.Rachaduras(c, sprite, pe, p.Progress, hv);
    }
}
