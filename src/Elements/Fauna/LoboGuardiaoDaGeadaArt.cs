using Godot;
using SpiritOfMurin.Creatures;
namespace SpiritOfMurin.Elements;

public partial class LoboGuardiaoDaGeadaArt : LoboDoAtlas
{
    internal static readonly Color[] Tintas = new Color[] { new("#293333"), new("#485955"), new("#708177"), new("#97a79a"), new("#b6bfab"), new("#d6d8be"), new("#c48580"), new("#e8ad56"), new("#efe2b9"), new("#faf6dc") };
    internal static readonly PixelForma Patas = new(-12, -12,
            "a...a.............a..a",
            "aaa.aaa...........aaaaaa",
            "accaabbaa.........accabbaa",
            "acccabbba.........accabbba",
            "accaabba..........accabba",
            "accaabba..........accabba",
            "accaabba..........accabba",
            "accaaba...........accaba",
            "accaba............acaba",
            "accaba............acaba",
            ".acaa.............acaa",
            ".aabbaa...........aabbaa",
            ".aaaaaa...........aaaaaa");
    internal static readonly PixelForma Corpo = new(-25, -27,
            "....................................f",
            "...................................ff",
            "..............................f...ffffa",
            "..............................ffffffffa",
            ".............................afffffffff",
            "................aaaaa......aaffffffffff",
            "................adcccaaaaaacdffffffffffa",
            "...............acddddddddddddfffffffffca",
            "...............adddddddddddddfffffffffca",
            "..............acddddddddddddddffffffffea",
            "..............adddddddddddddddfffefffeea",
            ".............acdddddddddddddddfdeffffeee",
            ".............adddddddddddddddddddfeeeeeea",
            "..........aaaccccccccddddddddddddeeeeeeca",
            ".........accaccccccccccccccdccccceeeeeeca",
            ".......aacccacccccccccccccccccccceeeeeeca",
            "......acccccaccccccccccccccccccceeceeeca",
            ".....accccccaccccccaaaaccccccaaaecceeea",
            "...aaccccccaaccccca....aaaaaa..accceea",
            "..accccccca.aaccaa..............accea",
            ".accccccca....aa................acaa",
            ".acccccaa........................a",
            "acffffa",
            ".affff",
            "...aa");
    internal static readonly PixelForma Cabeca = new(9, -31,
            "a",
            "aa",
            "abaa....a",
            ".bbda.aaa",
            ".abddadda",
            ".abbdddda",
            ".abbbddda",
            ".addddddda",
            ".adddddafa",
            "adddffffhaaa",
            "addddfffffddaaa",
            "adddddfffffddddaa",
            "addddddffffffffaa",
            "addddddfffffffda",
            ".addaaffdaaaaaaa",
            ".aaa.afaa",
            "......a");
    internal override ModeloAnimal Modelo => Desenho;
    internal static readonly ModeloAnimal Desenho = new(Tintas, Corpo, Cabeca, Patas);
}
