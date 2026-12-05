using System.Collections.Generic;

namespace SpiritOfMurin.Elements;

/// <summary>
/// T18c — the bag icons of the rare-material pieces, as pixel grids (<see cref="IconeGrade"/>): the jade axe standing (the
/// stone axes' shape, the head in jade with a dark heel), the obsidian blade on the diagonal (grip down-left, violet glint,
/// the tip's light pixel) and the Casca-de-Ferro vest folded (iron-grey plates with seams, bristle collar, rivets, the
/// tunic's ivory between the panels). The rarity of a unit is not drawn here: the bag writes it beside the name.
/// <b>Where to change it:</b> the rows and palettes below; the board <c>tools/pranchas/prancha_t18c.py</c> reads this file.
/// </summary>
public static class IconesPecasRarasArt
{
    /// <summary>The icons by item id.</summary>
    public static readonly Dictionary<string, IconeGrade> Grades = new()
    {
        ["machado_jade"] = new(new[]
        {
            "..abb.....",
            ".abbbJtt..",
            "abbbbJhh..",
            "abbbbJhh..",
            "abbbbJhh..",
            ".abbbJtt..",
            "..abb.hh..",
            "......hh..",
            "......hh..",
            "......hh..",
            "......hH..",
            "......HH..",
        }, "a=#a6f2c8 b=#3fae7e J=#1f6e4c h=#7a5a3a H=#5a3e28 t=#c9b48a"),
        ["lamina_obsidiana"] = new(new[]
        {
            "...........w",
            "..........pg",
            ".........pgo",
            "........pgo.",
            ".......pgo..",
            "......pgo...",
            ".....pgo....",
            "....pgo.....",
            "...tgo......",
            "..ttt.......",
            ".ht.........",
            "hh..........",
        }, "g=#2a2430 o=#141018 p=#8a6ab8 w=#e0d0ff t=#c9b48a h=#5c3a1e"),
        ["colete_casca_ferro"] = new(new[]
        {
            "FfFfFfFfFfFf",
            "bfcccwwcccee",
            "bccckwwkceee",
            "bsssswwsssss",
            "bcccewwkceee",
            "bccckwwcceee",
            "bsssswwsssss",
            "bcccewwkceee",
            "bccckwwcceee",
            "bsssswwsssss",
            "bcccewwcceee",
            "dddddddddddd",
        }, "b=#24221f c=#5b5852 e=#8b867b s=#33302c k=#d8d2c2 f=#3e3a35 F=#a9a395 w=#f5eedc d=#16140f"),
    };
}
