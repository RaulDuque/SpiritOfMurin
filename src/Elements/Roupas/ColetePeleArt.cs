using System.Collections.Generic;
using Godot;

namespace SpiritOfMurin.Elements;

/// <summary>
/// The wolf-leather vest (T19, item <c>colete_pele</c>; option A of the board
/// <c>user-docs/relatorios/2026-12-02-t19-prancha-roupas-pele.html</c>, chosen by the creator on 2026-12-02): sleeveless
/// grey-brown leather over the green tunic, open in front with a cord of thongs, a collar of grey wolf fur. The body slot
/// holds one piece, so the drawing brings the tunic under it: the sleeves, the skirt and the jade sash stay the tunic's
/// (the sash is over the vest: it is belted).
/// <b>Where to change it:</b>
/// <list type="bullet">
/// <item>the fur collar: row 0 (<c>f</c> grey, <c>F</c> light) of the three views; the leather panels: rows 1–7
/// (<c>b</c> deep shade, <c>c</c> leather, <c>e</c> light); the cord: the <c>x</c> on the inner edge of the right panel (front)
/// and the front edge (profile); the flaps under the sash: rows 11–12;</item>
/// <item>to <b>close the vest in front</b>, turn the tunic letters between the two panels (rows 1–7, columns 8–11 of the
/// front) into <c>c</c>;</item>
/// <item>the colours: <see cref="Colors"/> (the tunic's are copied from <see cref="TunicaVerdeArt"/>).</item>
/// </list>
/// The board is made from these rows by <c>tools/pranchas/prancha_roupas_pele.py</c>.
/// </summary>
public sealed class ColetePeleArt : MatrixRoupaArt
{
    /// <summary>The colours by letter: the green tunic's, then the vest's leather, the wolf fur and the cord.</summary>
    public static readonly Dictionary<char, Color> Colors = new(TunicaVerdeArt.Colors)
    {
        ['b'] = new("#3b2f26"), // sombra funda do couro
        ['c'] = new("#5f4c3d"), // couro de lobo
        ['e'] = new("#7d6752"), // luz do couro
        ['f'] = new("#8a857b"), // pelo cinza do lobo
        ['F'] = new("#b4ae9f"), // luz do pelo
        ['x'] = new("#c9b48a"), // tira de amarração (cordão)
    };

    private static readonly string[] FrontRows =
    {
        "....fFFfrrrrfFFf....",
        "...bffccrrrrccffe...",
        "...bcccerrrrxceee...",
        "...bcccxrrrrccceee..",
        "...bcccetrrtxceee...",
        "...bcccxtrrtccceee..",
        "...bcccerttrxceee...",
        "....bcccrttrccee....",
        "....ttttttttggtt....",
        "....ttttttttggtt....",
        "....dddddddddddd....",
        "....bcccmrrrccee....",
        "...bbcccmrrrcceee...",
        "...mmmmrmrrrwrttw...",
        "..mmmmrrmrrrwrttww..",
        "..mmmmrmrrrrrwrttw..",
        "..mmmmrmrrrrrwrttw..",
        ".mmmmrrmrrrrrwrjjww.",
        ".mmmmrrmrrrrrwrjjww.",
        ".tttttttttttttttttt.",
        ".dddddddddmmmmmmmmm.",
    };

    private static readonly string[] BackRowsM =
    {
        "....fFFFFFFFFFFf....",
        "...bffccccccccffe...",
        "...bccccccccccceee..",
        "...bcccccbbccccee...",
        "...bcccccbbccccee...",
        "...bccccccccccceee..",
        "...bcccccccccccee...",
        "....bccccccccccc....",
        "....tttttttttttt....",
        "....tttttttttttt....",
        "....dddddddddddd....",
        "....bcccccccccce....",
        "...bbcccccccccce....",
        "...mmmmrmrrrwrrww...",
        "..mmmmrrmrrrwrrrww..",
        "..mmmmrmrrrrrwrrww..",
        "..mmmmrmrrrrrwrrww..",
        ".mmmmrrmrrrrrwrrrww.",
        ".mmmmrrmrrrrrwrrrww.",
        ".tttttttttttttttttt.",
        ".dddddddddmmmmmmmmm.",
    };

    private static readonly string[] SideRows =
    {
        "....fFFFFfrw....",
        "...bffcccertw...",
        "...bcccccertw...",
        "...bccccccxtw...",
        "...bcccccertr...",
        "...bccccccxtr...",
        "...bcccccertr...",
        "....ttttttgt....",
        "....ttttttgt....",
        "....dddddddd....",
        "....bccccetw....",
        "...bbcccccejw...",
        "...mmmmmmrtjw...",
        "..mmmmmmmrtjww..",
        "..mmmmmmmrtjww..",
        "..mmmmmmmrtjww..",
        ".mmmmmmmmrrtjww.",
        ".mmmmmmmmrrtjww.",
        ".mmmmmmmmrrddww.",
        ".tttttttttttttt.",
        ".dddddddmmmmmmm.",
    };

    /// <inheritdoc />
    protected override string[] Front => FrontRows;
    /// <inheritdoc />
    protected override string[] BackRows => BackRowsM;
    /// <inheritdoc />
    protected override string[] Side => SideRows;
    /// <inheritdoc />
    protected override IReadOnlyDictionary<char, Color> Palette => Colors;
    /// <inheritdoc />
    protected override Color Cloth => Colors['r'];
    /// <inheritdoc />
    protected override Color ClothShade => Colors['m'];
    /// <inheritdoc />
    protected override Color Cuff => Colors['t'];
    /// <inheritdoc />
    protected override Color CuffSide => Colors['d'];
    /// <inheritdoc />
    protected override Color CuffLine => new("#d49b27");
}
