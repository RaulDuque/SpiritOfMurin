using System.Collections.Generic;
using Godot;
using SpiritOfMurin.Characters;

namespace SpiritOfMurin.Elements;

/// <summary>
/// The fur cap (T19, item <c>gorro_pele</c>; option A of the board <c>user-docs/relatorios/2026-12-02-t19-prancha-roupas-pele.html</c>,
/// chosen by the creator on 2026-12-02): a round crown of brown rabbit fur with a seam sewn by the bone needle and a
/// turned-up band of cream fur. Like the bamboo hat it hides the bun and its band (<see cref="HairCover"/> =
/// <see cref="CabecaArt.BandRows"/>): no ribbon while it is worn; the fringe, the eyes and the side hair stay in sight.
/// <b>Where to change it:</b>
/// <list type="bullet">
/// <item>the crown: rows 0–3 (<c>k</c> shade, <c>m</c> fur, <c>l</c> light; the seam <c>x</c>);</item>
/// <item>the fur band: row 4 (<c>f</c>, <c>F</c> light, <c>g</c> ends) and row 5 (its shadow). To make the band wider,
/// copy row 4 once more under it (everything below moves down a pixel and covers one more row of the forehead);</item>
/// <item>ear flaps (option B of the board): rows like <c>"..gf........fg.."</c> added under row 5;</item>
/// <item>how much hair it hides: <see cref="HairCover"/>; the colours: <see cref="Colors"/>.</item>
/// </list>
/// The matrices are 16 wide and centred on the body (left −8), so the profile mirrors in place.
/// </summary>
public sealed class GorroPeleArt : CapaceteArt
{
    /// <summary>The fur colours: crown shade, fur, light, the seam; the band's shade, cream and light.</summary>
    public static readonly Dictionary<char, Color> Colors = new()
    {
        ['k'] = new("#4f3d2c"), // sombra da copa
        ['m'] = new("#7d6247"), // pelo pardo
        ['l'] = new("#a08263"), // luz do pelo
        ['x'] = new("#2e2219"), // costura (linha da agulha de osso)
        ['g'] = new("#a8977a"), // sombra da aba de pelo
        ['f'] = new("#cdbd9e"), // aba de pelo creme
        ['F'] = new("#e8dcc2"), // luz da aba
    };

    /// <summary>The cap from the front.</summary>
    public static readonly string[] Front =
    {
        "......kmmk......",
        ".....kmllmk.....",
        "....kmmllmmk....",
        "...kmmmxmmmmk...",
        "..gfFffFffFffg..",
        "..gggggggggggg..",
    };

    /// <summary>The cap from behind.</summary>
    public static readonly string[] BackRows =
    {
        "......kmmk......",
        ".....kmmmmk.....",
        "....kmmxmmmk....",
        "...kmmmxmmmmk...",
        "..gffffffffffg..",
        "..gggggggggggg..",
    };

    /// <summary>The cap in profile, looking right.</summary>
    public static readonly string[] Side =
    {
        ".....kmmk.......",
        "....kmllmk......",
        "...kmmllmmk.....",
        "...kmmmxmmmk....",
        "..gfFffFffFg....",
        "..ggggggggggg...",
    };

    /// <inheritdoc />
    public override int HairCover => CabecaArt.BandRows; // como o chapéu de bambu: cobre o coque e a faixa

    /// <inheritdoc />
    public override void Draw(PixelPainter p, FighterPose f) =>
        PixelRows.Paint(p, f.Back ? BackRows : f.Profile ? Side : Front, -8 + f.LeanX, f.HeadY, f.Mirror, Colors);
}
