using System.Collections.Generic;

namespace SpiritOfMurin.Elements;

/// <summary>
/// Atelier 02 — roots, barks and the campfire's preparations, one silhouette each: the bitter root stands up like a forked
/// ginseng with its leaves on top and the yellow core showing at a cut; the willow bark is a rolled scroll; the bamboo shoot
/// a cone of sheaths. The preparations: the broth is a <b>wide bowl</b> (the cracked shell) with a bone across, the tea a
/// <b>small cup</b> of jade with a leaf, the bitter infusion a <b>sealed flask</b> with its red wax. Steam is drawn without
/// an outline (the '*' colours).
/// <b>Where to change it:</b> the rows and the palette of each id below.
/// </summary>
public static class IconesErvaArt
{
    /// <summary>The roots, barks and preparations by item id.</summary>
    public static readonly Dictionary<string, IconeGrade> Grades = new()
    {
        // Raiz Amarga: a forked root standing, leaves on top, a cut showing the bitter yellow core
        ["raiz_amarga"] = new(new[] {
            "...l.l......",
            "....lL.l....",
            "....lll.....",
            "...bbbb.....",
            "..bbBbbb....",
            "..bEEbBb....",
            "..bEWbbb....",
            "..bbbBbb....",
            ".b.bb.bb.b..",
            "b..b...b..b.",
        }, "l=#6a9a4a L=#3f6a2c b=#a87a4a B=#6e4a2a E=#e8d040 W=#fff6a8"),
        // Casca de Salgueiro: a rolled scroll of grey bark, its pale inside curling at the end
        ["casca_salgueiro"] = new(new[] {
            "............",
            "..gggggggiI.",
            ".gGgGgGgiIci",
            "gGgGgGgGiccI",
            "ggggggggiIci",
            "GGGGGGGGGiI.",
            ".GGGGGGGGG..",
        }, "g=#8a7a5e G=#6a5a44 i=#e2cc9a I=#b89e6e c=#7a6446"),
        // Broto de Bambu: a cone of green sheaths, the pale tip, the cut base
        ["broto_bambu"] = new(new[] {
            ".....y......",
            "....yYy.....",
            "....gyg.....",
            "...gGygg....",
            "...GgggG....",
            "..ggGggGg...",
            "..GgggggG...",
            ".ggGgggGgg..",
            ".tttttttt...",
        }, "y=#eee6b0 Y=#cfc488 g=#7fae5d G=#4d7a3c t=#e8dcb0"),
        // Caldo de Ossos: the broth in the cracked shell, a bone across, steam
        ["caldo_ossos"] = new(new[] {
            "...s..s.....",
            "..s..s......",
            "...s..s.....",
            "oo..........",
            "OoBBBBBBBB..",
            ".bYyYYYYYYb.",
            "bkbkbkbkbkbk",
            ".kbkbkbkbkb.",
            "..kkkkkkkk..",
        }, "s=*#e8e4dc o=#ece0c0 O=#b9a882 B=#c99a5a Y=#e0b878 y=#fff0c0 b=#86804a k=#5e5a34"),
        // Chá de Erva de Água: a small cup without handle, jade tea, a floating leaf, steam
        ["cha_erva_agua"] = new(new[] {
            "....s.s.....",
            "...s.s......",
            "....s.s.....",
            "..cccccccc..",
            "..cjjljjjc..",
            "..CccccccC..",
            "...cccccc...",
            "....CCCC....",
            "...cccccc...",
        }, "s=*#e8e4dc c=#a86a44 C=#7a4a2c j=#8fe8c8 l=#3f8f5a"),
        // Infusão Amarga: a sealed flask, red wax on the cork, the bitter brown inside
        ["infusao_amarga"] = new(new[] {
            "....rr......",
            "....RR......",
            "....kk......",
            "....gg......",
            "...gGGg.....",
            "..gbbbbg....",
            ".gbbbbbbg...",
            ".gbhbbbbg...",
            ".gbbbbbbg...",
            "..gggggg....",
        }, "r=#c0302a R=#8a1e1a k=#a8845a g=#b8c8c0 G=#8aa098 b=#7a4a2a h=#e8f0ec"),
    };
}
