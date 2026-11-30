using Godot;
using SpiritOfMurin.Creatures;
namespace SpiritOfMurin.Elements;

public partial class LoboMantoDaBrumaArt : LoboDoAtlas
{
    internal static readonly Color[] Tintas = new Color[] { new("#232a30"), new("#3b4951"), new("#566974"), new("#788b91"), new("#9baca6"), new("#c4cdc0"), new("#c48580"), new("#e8ad56"), new("#efe2b9"), new("#faf6dc") };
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
    internal static readonly PixelForma Corpo = new(-26, -21,
            "....................................aaaa",
            "................................aaaaecca",
            "..............................aacceeeeca",
            ".................aaaaa......aaceeeeeeeeca",
            "................acdcccaaaaaacdddeeeeeeeea",
            "...............acddddddddddddddddeeeeeeee",
            "..............addddddddddddddddddeeeeeeee",
            "..........aaaaccccccccddddddddddddeeeeeeca",
            ".......aaacccaccccccccccccccdccccceeeeeeca",
            "....aaaccccccacccccccccccccccccccceeeeeeca",
            "..aacccccccccaccccccccccccccccccceeceeeca",
            ".acccccccccccaccccccaaaaccccccaaaecceeea",
            ".acccccccccaaaccccca....aaaaaa..accceea",
            "acffffccaaa..aaccaa..............accea",
            ".affffaa.......aa................acaa",
            "...aaa............................a");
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
