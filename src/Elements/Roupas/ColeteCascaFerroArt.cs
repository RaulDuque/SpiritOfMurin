using System.Collections.Generic;
using Godot;

namespace SpiritOfMurin.Elements;

/// <summary>
/// The Casca-de-Ferro vest (T18c, item <c>colete_casca_ferro</c>): the Javali Casca-de-Ferro's leather, cut in overlapping
/// iron-grey plates over the green tunic, open in front like the wolf-leather vest (the approved silhouette stays), with
/// the boar's needle bristles standing on the collar and pale rivets where the plates are laced. The body slot holds one
/// piece, so the drawing brings the tunic under it (sleeves, skirt and jade sash are the tunic's).
/// <b>Where to change it:</b>
/// <list type="bullet">
/// <item>the bristle collar: rows 0–1 (<c>F</c> light tips, <c>f</c> dark roots, alternated);</item>
/// <item>the plates: rows 1–7 (<c>c</c> plate, <c>e</c> its light side, <c>b</c> deep shade) and the seams between them:
/// rows 3 and 6 (<c>s</c>); the flaps under the sash: rows 11–12;</item>
/// <item>the rivets: the <c>k</c> on the inner edge (front) and the front edge (profile);</item>
/// <item>the colours: <see cref="Colors"/> (the tunic's are copied from <see cref="TunicaVerdeArt"/>).</item>
/// </list>
/// The numbers (defense, weight, durability) are data in <c>assets/data/equipamento/roupas/colete_casca_ferro.json</c>.
/// The board is made from these rows by <c>tools/pranchas/prancha_t18c.py</c>.
/// </summary>
public sealed class ColeteCascaFerroArt : MatrixRoupaArt
{
    /// <summary>The colours by letter: the green tunic's, then the plates, the seams, the rivets and the bristles.</summary>
    public static readonly Dictionary<char, Color> Colors = new(TunicaVerdeArt.Colors)
    {
        ['b'] = new("#24221f"), // sombra funda das placas
        ['c'] = new("#5b5852"), // placa de couro casca-de-ferro
        ['e'] = new("#8b867b"), // luz da placa
        ['s'] = new("#33302c"), // junta entre as placas
        ['k'] = new("#d8d2c2"), // rebite / ponta de cerda
        ['f'] = new("#3e3a35"), // raiz das cerdas de agulha
        ['F'] = new("#a9a395"), // ponta clara das cerdas
    };

    private static readonly string[] FrontRows =
    {
        "....FfFfrrrrFfFf....",
        "...bFfccrrrrccFfe...",
        "...bcccerrrrkceee...",
        "...bssskrrrrssssss..",
        "...bcccetrrtkceee...",
        "...bcccktrrtccceee..",
        "...bssssrttrkssss...",
        "....bcccrttrccee....",
        "....ttttttttggtt....",
        "....ttttttttggtt....",
        "....dddddddddddd....",
        "....bcccmrrrccee....",
        "...bbcscmrrrsceee...",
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
        "....FfFfFfFfFfFf....",
        "...bFfccccccccFfe...",
        "...bccccccccccceee..",
        "...bsssssbbssssss...",
        "...bcccccbbccccee...",
        "...bccccccccccceee..",
        "...bsssssssssssss...",
        "....bccccccccccc....",
        "....tttttttttttt....",
        "....tttttttttttt....",
        "....dddddddddddd....",
        "....bcccccccccce....",
        "...bbcsccsccscce....",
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
        "....FfFfFfrw....",
        "...bFfcccertw...",
        "...bcccccertw...",
        "...bssssssktw...",
        "...bcccccertr...",
        "...bccccccktr...",
        "...bssssssrtr...",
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
