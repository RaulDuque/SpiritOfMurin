using System.Collections.Generic;

namespace SpiritOfMurin.Elements;

/// <summary>
/// Atelier 02 — hides and pelts folded for the bag. Every one shows the <b>fold</b> (the bottom-left corner turned up, a
/// bright line on its edge) and the <b>reverse</b> under it (the pale leather side). Two shapes: <see cref="Pele"/>, a fur
/// with the paws' tabs at the corners (coelho, raposa, prateada, lobo), and <see cref="Couro"/>, a thick hide cut straight,
/// its thickness showing at the edge (javali, cervo, casca-de-ferro). The grade changes the drawing, not only the colour:
/// <b>rasgada</b> has holes, a bitten edge and a lost paw; <b>comum</b> is whole; <b>fina/intacta/grossa</b> has every tab
/// and a sheen on the fur.
/// <b>Where to change it:</b> the six templates below (rows) and the species' palettes. Colours: f fur, F fur in shade,
/// p the species' mark (speckles, bristles, spots, guard hairs, runes, iron plates), w belly, a reverse, A reverse in shade,
/// e the fold's edge, x a hole, h sheen, d the hide's thickness.
/// </summary>
public static class IconesPeleArt
{
    // ---- templates (shape and grade) ---------------------------------------------------------------------------------

    /// <summary>A fur, torn: a hole, a bitten edge, the top-right paw lost.</summary>
    public static readonly string[] PeleRasgada = {
        "..fffffff...",
        "fffxpffffp..",
        ".fpfwwwffff.",
        ".fffwxwwfp..",
        ".efffwwwfff.",
        ".aefffwwfpf.",
        ".aaeffffxf..",
        ".AaaefffffF.",
        "..AAae......",
    };
    /// <summary>A fur, whole.</summary>
    public static readonly string[] Pele = {
        "..fffffff...",
        "ffffpffffpf.",
        ".fpfwwwffff.",
        ".fffwwwwfpff",
        ".efffwwwfff.",
        ".aefffwwfpf.",
        ".aaeffffff..",
        ".AaaefffffF.",
        "..AAae..FF..",
    };
    /// <summary>A fur, fine: every paw, a sheen across the back.</summary>
    public static readonly string[] PeleFina = {
        "..fffffff...",
        "ffhhhfffhpf.",
        ".fphhwwffff.",
        ".fffwwwwfpff",
        ".efffwwwfff.",
        ".aefffwwfpf.",
        ".aaeffffff..",
        ".AaaefffffFf",
        "..AAae.FFF..",
    };
    /// <summary>A thick hide, torn: holes and a notch.</summary>
    public static readonly string[] CouroRasgado = {
        "....efffff..",
        "...eafpffp..",
        "..eaAffxpff.",
        ".eaaAfpff...",
        "eAAAAffpfpf.",
        "fpffxfffffF.",
        "ffpfffpffpF.",
        "fffpffffp...",
        "dddddddd....",
    };
    /// <summary>A thick hide, whole.</summary>
    public static readonly string[] Couro = {
        "....efffff..",
        "...eafpffpf.",
        "..eaAfffpff.",
        ".eaaAfpffff.",
        "eAAAAffpfpf.",
        "fpffpfffffF.",
        "ffpfffpffpF.",
        "fffpffffpFF.",
        "dddddddddd..",
    };
    /// <summary>A thick hide, the best: a sheen and a thicker edge.</summary>
    public static readonly string[] CouroGrosso = {
        "....efffff..",
        "...eafhhfp..",
        "..eaAfhhpff.",
        ".eaaAfpffff.",
        "eAAAAffpfpf.",
        "fpffpfffffF.",
        "ffpfffpffpF.",
        "fffpffffpFF.",
        "dddddddddd..",
        ".dddddddddd.",
    };

    // ---- palettes (species) -------------------------------------------------------------------------------------------

    private const string Avesso = "a=#ead2b4 A=#c4a27e e=#fff4e0 x=#2e2016 d=#4a3020";
    /// <summary>Coelho: grey-brown with speckles and a white belly.</summary>
    public const string Coelho = "f=#a89070 F=#6e5a44 p=#8a7458 w=#efe6d2 h=#d8c6a6 " + Avesso;
    /// <summary>Coelho, the fine pelt (softer and lighter).</summary>
    public const string CoelhoFino = "f=#bca07c F=#806848 p=#a08460 w=#f6f0e0 h=#ece0c4 " + Avesso;
    /// <summary>Coelho, the torn pelt (duller).</summary>
    public const string CoelhoGasto = "f=#8f7656 F=#5e4c38 p=#76604a w=#d8ccb4 h=#c0ac8c " + Avesso;
    /// <summary>Javali: coarse dark brown, black bristles.</summary>
    public const string Javali = "f=#5e402a F=#36241a p=#24160c w=#6a4a32 h=#8a6448 a=#d8b48a A=#a8845a e=#f0d8b0 x=#160e08 d=#2e1c10";
    /// <summary>Raposa: red, cream belly, lighter guard hairs.</summary>
    public const string Raposa = "f=#c8642a F=#8a3e18 p=#e07a3a w=#f6eedc h=#f0a060 " + Avesso;
    /// <summary>Raposa prateada: silver, white belly.</summary>
    public const string Prateada = "f=#9a9894 F=#5a5856 p=#c8c6c0 w=#f4f4f2 h=#e4e4e0 " + Avesso;
    /// <summary>Cervo: tan with pale spots.</summary>
    public const string Cervo = "f=#a8723e F=#6e4a2a p=#ecd8b0 w=#d8c09a h=#d6a878 a=#efdcc0 A=#c8aa86 e=#fff6e6 x=#2a1a10 d=#5a3a20";
    /// <summary>Lobo: grey, darker guard hairs, a pale belly.</summary>
    public const string Lobo = "f=#5d6370 F=#33373f p=#8a909c w=#a8aeb8 h=#9aa2b0 " + Avesso;
    /// <summary>Lobo, the whole hide (a lighter grey).</summary>
    public const string LoboIntacto = "f=#6a7080 F=#3a3e48 p=#9aa0ac w=#b8bec8 h=#c4cad4 " + Avesso;
    /// <summary>Lobo rúnico: near-black fur, crimson runes.</summary>
    public const string Runico = "f=#2a1f26 F=#140f13 p=#d0303a w=#4a3640 h=#e2463a " + Avesso;
    /// <summary>Casca-de-ferro: near-black hide with grey iron plates.</summary>
    public const string CascaFerro = "f=#2b2826 F=#151316 p=#9aa2ac w=#3a3634 h=#d4dae2 a=#cdb89a A=#9e8a6e e=#ece0c8 x=#0e0c0c d=#0e0c0c";

    /// <summary>The hides by item id.</summary>
    public static readonly Dictionary<string, IconeGrade> Grades = new()
    {
        ["pele_rasgada"] = new(PeleRasgada, CoelhoGasto),
        ["pele_comum"] = new(Pele, Coelho),
        ["pele_fina"] = new(PeleFina, CoelhoFino),
        ["couro_rasgado"] = new(CouroRasgado, Javali),
        ["couro_comum"] = new(Couro, Javali),
        ["couro_grosso"] = new(CouroGrosso, Javali),
        ["pele_raposa_rasgada"] = new(PeleRasgada, Raposa),
        ["pele_raposa"] = new(Pele, Raposa),
        ["pele_raposa_fina"] = new(PeleFina, Raposa),
        ["pele_prateada_rasgada"] = new(PeleRasgada, Prateada),
        ["pele_prateada"] = new(Pele, Prateada),
        ["couro_macio_rasgado"] = new(CouroRasgado, Cervo),
        ["couro_macio"] = new(Couro, Cervo),
        ["couro_macio_intacto"] = new(CouroGrosso, Cervo),
        ["couro_resistente_rasgado"] = new(PeleRasgada, Lobo),
        ["couro_resistente"] = new(Pele, Lobo),
        ["couro_resistente_intacto"] = new(PeleFina, LoboIntacto),
        ["couro_runico"] = new(PeleFina, Runico),
        ["couro_casca_ferro"] = new(CouroGrosso, CascaFerro),
    };
}
