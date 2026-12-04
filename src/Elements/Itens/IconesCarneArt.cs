using System.Collections.Generic;

namespace SpiritOfMurin.Elements;

/// <summary>
/// Atelier 02 — the hunt's cuts in the bag, raw and roasted, one silhouette per species so the shape tells the animal:
/// coelho = a loin (the fibre), javali = a thick chop (the bone ring and the fat rim), faisão = a drumstick (the bone),
/// tartaruga = a wedge under its scaled skin, raposa = a rack of ribs, cervo = a haunch with its joint, lobo = a torn
/// chunk crossed by sinew. <b>Raw:</b> the cut's outline, the fibre ('l' lines) and the white fat. <b>Roasted:</b> the
/// same piece shrunk and rounded (it lost water), more bone showing where the meat pulled back, a brown crust with
/// char and a glossy highlight, the fat turned gold.
/// <b>Where to change it:</b> the rows of each cut below (one entry per id) and the palettes (<see cref="Crua"/>,
/// <see cref="Assada"/> and the species' own). Colours: m flesh, M flesh in shade, l fibre, g fat, G fat in shade,
/// o bone, O bone in shade, k marrow, p skin, v/V scales; roasted: c crust, C dark crust, h gloss, x char, y golden fat.
/// </summary>
public static class IconesCarneArt
{
    /// <summary>Raw red meat (coelho, javali, raposa, cervo).</summary>
    public const string Crua = "m=#b8434b M=#7e2a36 l=#ec9a94 g=#f1e3c6 G=#cdb48e o=#ece0c0 O=#b9a882 k=#8a3a34";
    /// <summary>Roasted meat.</summary>
    public const string Assada = "c=#9a5a2a C=#5e3216 h=#d89a4e x=#3a200e y=#e2b25a o=#ece0c0 O=#b9a882 k=#6a3a1e";
    /// <summary>Raw poultry (pale, pimpled skin).</summary>
    public const string AveCrua = "m=#e0848a M=#b05a66 l=#f6c4bc p=#f2d0b0 o=#ece0c0 O=#b9a882";
    /// <summary>Roasted poultry (golden skin).</summary>
    public const string AveAssada = "c=#c07a38 C=#7a4418 h=#f0c070 x=#5a2e10 o=#ece0c0 O=#b9a882";
    /// <summary>Raw turtle (paler meat, olive scales).</summary>
    public const string TartarugaCrua = "m=#c07a6a M=#7a4440 l=#e8b0a0 g=#efe0c0 v=#7c8240 V=#4a4e26";
    /// <summary>Roasted turtle (the scales crisped dark).</summary>
    public const string TartarugaAssada = "c=#9a5a2a C=#5e3216 h=#d89a4e x=#2e1c0c y=#e2b25a V=#3e3a1c";
    /// <summary>Raw wolf (dark meat, pale sinew).</summary>
    public const string LoboCrua = "m=#8e2f38 M=#561c26 l=#b85a62 s=#e6d6c8";
    /// <summary>Roasted wolf (a darker crust, the sinew golden).</summary>
    public const string LoboAssada = "c=#6e3a1e C=#3e1e0e h=#a8703a x=#24120a s=#e2b25a";
    /// <summary>Raw deer (deep crimson, a white fat cap).</summary>
    public const string CervoCrua = "m=#9a2e36 M=#621c26 l=#d07a7c g=#f1e3c6 G=#cdb48e o=#ece0c0 O=#b9a882";
    /// <summary>Raw fox (a lighter, lean red).</summary>
    public const string RaposaCrua = "m=#c0504a M=#86302e l=#f0b0a0 o=#ece0c0 O=#b9a882";

    /// <summary>The cuts by item id.</summary>
    public static readonly Dictionary<string, IconeGrade> Grades = new()
    {
        // coelho: a loin, the fibre running across, a cap of fat on top
        ["carne_macia"] = new(new[] {
            "..gggggg....",
            ".gGmmmmmgg..",
            "gmmlmmmlmmg.",
            "mmlmmmlmmmlm",
            "mlmmmlmmmlmM",
            "MmmmlmmmlmM.",
            ".MMmmmmmMM..",
            "...MMMMM....",
        }, Crua),
        ["carne_macia_assada"] = new(new[] {
            "............",
            "...yyyyy....",
            "..ychhhcyy..",
            ".chcxcchcxc.",
            ".ccxcccxccC.",
            "..CccxcccC..",
            "...CCCCCC...",
        }, Assada),
        // javali: a thick chop, the bone ring with its marrow, the fat all around
        ["carne_rija"] = new(new[] {
            "..gggggg....",
            ".gGmmmmmgg..",
            "gGmmlmmmmmg.",
            "gmmlmooOmmmg",
            "gmlmmokkOmmg",
            "gmmmmoOOmmlg",
            "gMmlmmmmmlMg",
            ".gMmmmlmmMg.",
            "..gGMMMMGg..",
            "....gggg....",
        }, Crua),
        ["carne_rija_assada"] = new(new[] {
            "............",
            "...yyyyy....",
            "..ycchccyy..",
            ".ycxcccxccy.",
            ".ycccoOcchy.",
            ".ychcOkcccy.",
            ".yccxcccxCy.",
            "..yCCcCCCy..",
            "...yyyyyy...",
        }, Assada),
        // faisão: the drumstick, its knob up-left (the right corners stay free for the count and the shortcut)
        ["carne_ave"] = new(new[] {
            ".oo.........",
            "oOOo........",
            ".oOOo.......",
            "..oOpmmp....",
            "...pmmmmmp..",
            "..pmlmmmmmp.",
            "..mlmmpmmmm.",
            "..mmmmmmmmM.",
            "...MmmmmMM..",
            ".....MMM....",
        }, AveCrua),
        ["carne_ave_assada"] = new(new[] {
            ".oo.........",
            "oOOo........",
            ".oOOo.......",
            "..oOOo......",
            "....ochhc...",
            "...chhcccc..",
            "...chcccccC.",
            "...cccxcccC.",
            "....CccxCC..",
            "......CC....",
        }, AveAssada),
        // tartaruga: a wedge under a strip of scaled skin
        ["carne_tartaruga"] = new(new[] {
            "vVv.........",
            "VvVvmmm.....",
            "vVvmmlmmm...",
            "VvmlmmmlmM..",
            ".vmmmlmmmlM.",
            "..mlmmmlmmM.",
            "...MmmlmmM..",
            "....MMmmM...",
            "......MM....",
        }, TartarugaCrua),
        ["carne_tartaruga_assada"] = new(new[] {
            "............",
            "VxV.........",
            "xVxccc......",
            "Vxchhccc....",
            ".xcchcxcC...",
            "..ccxcccC...",
            "...CccCC....",
            ".....CC.....",
        }, TartarugaAssada),
        // raposa: a rack of thin ribs pointing left
        ["carne_raposa"] = new(new[] {
            "....mmmmmm..",
            "oo.mmlmmlmm.",
            "OOmmlmmlmmmM",
            "...mmlmmlmmM",
            "oo.mlmmlmmmM",
            "OOmmlmmlmmM.",
            "...mmlmmlmM.",
            "oo.MmMMmMM..",
            "OO..........",
        }, RaposaCrua),
        ["carne_raposa_assada"] = new(new[] {
            "............",
            "ooo.cccccc..",
            "OOOchcchccC.",
            "....chcchcC.",
            "ooochcchccC.",
            "OOOcxccxccC.",
            "....CccCcC..",
            "ooo.CCCCC...",
            "OOO.........",
        }, Assada),
        // cervo: the haunch lying down, the shank and the joint's double knob on the left, the fat cap on top
        ["carne_cervo"] = new(new[] {
            "............",
            ".....gggg...",
            "...ggmmmmgg.",
            "oo.gmmlmmlmg",
            "OOommmmlmmmM",
            "oOommlmmmlmM",
            "oo.MmmmlmmM.",
            "....MMmmmMM.",
            "......MMMM..",
        }, CervoCrua),
        ["carne_cervo_assada"] = new(new[] {
            "............",
            "............",
            "......yyyy..",
            "ooo..ychhcc.",
            "OOOoochcccC.",
            "oOOoocccxcC.",
            "ooo..CcxcC..",
            "......CCC...",
        }, Assada),
        // lobo: a torn chunk, dark, crossed by pale sinew
        ["carne_lobo"] = new(new[] {
            "..MmmM......",
            ".mmsmmmM....",
            "mmmsmmmmmM..",
            "Mmmmssmmmmm.",
            ".mmmmmsmmmmM",
            "..Mmmmmssmm.",
            "..mmlmmmmsM.",
            "...MmmMmmM..",
            "....M..MM...",
        }, LoboCrua),
        ["carne_lobo_assada"] = new(new[] {
            "............",
            "...cCc......",
            "..chscccC...",
            ".cccsscccc..",
            ".Ccxccsccc..",
            "..CcccccsC..",
            "...CcxCccC..",
            "....C..CC...",
        }, LoboAssada),
    };
}
