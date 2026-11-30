using Godot;
using SpiritOfMurin.Creatures;
namespace SpiritOfMurin.Elements;

public partial class LoboSombraDeEbanoArt : LoboDoAtlas
{
    internal static readonly Color[] Tintas = new Color[] { new("#171c24"), new("#282e3e"), new("#3d4559"), new("#596077"), new("#7c8092"), new("#b2b0ba"), new("#c48580"), new("#e8ad56"), new("#efe2b9"), new("#faf6dc") };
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
    internal static readonly PixelForma Corpo = new(-27, -21,
            ".....................................aaaa",
            ".................................aaaaecca",
            "...............................aacceeeeca",
            "..................aaaaa......aaceeeeeeeeca",
            "..aa.............acdeeeeaaaaacdddeeeeeeeea",
            ".accaaaa........aeeeddddeeeeddddddeeeeeeee",
            ".accccccaaa....addddddddddddeeddddeeeeeeee",
            "acffffcccccaaaaccccccccddddddddddddeeeeeeca",
            ".affffccccccccaccccccccccccccdccccceeeeeeca",
            "...aaaccccccccacccccccccccccccccccceeeeeeca",
            "......aaacccccaccccccccccccccccccceeceeeca",
            ".........aaaccaccccccaaaaccccccaaaecceeea",
            "............aaaccccca....aaaaaa..accceea",
            "..............aaccaa..............accea",
            "................aa................acaa",
            "...................................a");
    internal static readonly PixelForma Cabeca = new(9, -27,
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
