using Godot;
using SpiritOfMurin.Creatures;
namespace SpiritOfMurin.Elements;

public partial class LoboBrasaDoPoenteArt : LoboDoAtlas
{
    internal static readonly Color[] Tintas = new Color[] { new("#30232b"), new("#663a38"), new("#94523e"), new("#b5754d"), new("#cf986c"), new("#e8c798"), new("#c48580"), new("#e8ad56"), new("#efe2b9"), new("#faf6dc") };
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
    internal static readonly PixelForma Corpo = new(-28, -19,
            "......................................aaaa",
            "..................................aaaaecca",
            "................................aacceeeeeca",
            "..................aaaaaa......aaceeeeeeeeee",
            "................addddcccaaaaaacddddeeeeeeee",
            ".............aaaccccccccddddddddddddeeeeeea",
            "...........aaccaccccccccccccccdccccceeeeeeca",
            ".........aaccccacccccccccccccccccccceeeeeeca",
            ".......aaccccccaccccccccccccccccccceeceeeca",
            ".....aaccccccccaccccccaaaaccccccaaaecceeea",
            "...aacccccccccaaccccca....aaaaaa..accceea",
            "..acccccccccaa.aaccaa..............accea",
            ".accccccccaa.....aa................acaa",
            ".accccccca..........................a",
            "acffffcaa",
            ".affffa",
            "...aa");
    internal static readonly PixelForma Cabeca = new(9, -25,
            "a",
            "aa",
            "abaa....a",
            ".bbda.aaa",
            ".abddadda",
            ".abbddbda",
            ".abbbddbb",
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
