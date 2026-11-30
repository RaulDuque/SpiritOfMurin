using Godot;
using SpiritOfMurin.Creatures;
namespace SpiritOfMurin.Elements;

public partial class LoboLuarBrancoArt : LoboDoAtlas
{
    internal static readonly Color[] Tintas = new Color[] { new("#3a3943"), new("#777b81"), new("#a2a7a6"), new("#c7cbc5"), new("#daded8"), new("#f4f1dd"), new("#c48580"), new("#e8ad56"), new("#efe2b9"), new("#faf6dc") };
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
    internal static readonly PixelForma Corpo = new(-25, -22,
            "...................................aaaa",
            "...............................aaaaecca",
            ".............................aacceeeeca",
            "................aaaaa......aaceeeeeeeeca",
            "..aa...........acdcccaaaaaacdddeeeeeeeca",
            ".accaa........acdddddddddddddddeeeeeeeea",
            ".accccaa......adddddddddddddddddeeeeeeee",
            "acffffccaa...addddddddddddddddddeeeeeeee",
            ".affffccccaaaccccccccddddddddddddeeeeeeca",
            "...aacccccccaccccccccccccccdccccceeeeeeca",
            ".....aacccccacccccccccccccccccccceeeeeeca",
            ".......aacccaccccccccccccccccccceeceeeca",
            ".........aacaccccccaaaaccccccaaaecceeea",
            "...........aaccccca....aaaaaa..accceea",
            "............aaccaa..............accea",
            "..............aa................acaa",
            ".................................a");
    internal static readonly PixelForma Cabeca = new(9, -28,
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
