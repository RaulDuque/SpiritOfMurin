using Godot;
using SpiritOfMurin.Creatures;
namespace SpiritOfMurin.Elements;

public partial class JavaliPresaDeMarfimArt : Boar, IModeloDaFauna
{
    internal static readonly Color[] Tintas = new Color[] { new("#252126"), new("#48383a"), new("#695650"), new("#8c7562"), new("#b5a18a"), new("#d4c3a1"), new("#c48580"), new("#e8ad56"), new("#efe2b9"), new("#faf6dc") };
    internal static readonly PixelForma Patas = new(-12, -8,
            ".aa..aa..........aa..aa",
            ".abaaabaa........abaaabaa",
            ".abbaabba........abbaabba",
            ".abbaabba........abbaabba",
            ".abaabba.........abaabba",
            "abbaabba........abbaabba",
            "abbaabaa........abbaabaa",
            "abaacccc........abaacccc",
            "cccc............cccc");
    internal static readonly PixelForma Corpo = new(-18, -23,
            "...................aaaa",
            "...............aeaaccccaa",
            ".............adeecccdccccaa",
            "..........d.eddeceddddddccca",
            ".........ddeededdedddddddddca",
            ".........daedecddddddddddddca",
            "........daedceddddddddddddccca",
            "........accdddddddddddddddcccca",
            ".......accdddddddddddddddcccccca",
            ".....aaccddddddddddddddddcccccca",
            "..bbaccdddddddddddddddddcccccccca",
            "..babbddddddddddddddddddcccbcccca",
            ".b.accccddddddddddddccccccbbbbba",
            "bb.acccccddddddddccccccccbbbbbba",
            ".b.acccccccdcccccccccccbbbbbbbca",
            "....acccccccccccccccccbbbbbbbba",
            "....abbbcccccccccbbbbbbbbbbbbaa",
            "....aaccbbbbbbbbbbbbbbbbbbbbb",
            "......aaaabbbbbbbbbbbbbaa",
            "..........aaaaaaaa");
    internal static readonly PixelForma Cabeca = new(7, -21,
            "...a",
            ".a.aa",
            ".aagbaa",
            ".aabggba",
            "accabba",
            "acccabaaa..i.i",
            "acccddddda.i.i",
            "acccddddddaiii",
            "acccdddhhdaiii",
            "accdddddddiiii",
            "accddddddidiiaaa",
            "accdccccidiiibbga",
            "accccccccciiiggga",
            ".aaccccciiiicaaa",
            "...acccaaaciccaa",
            "....aaa...aaaa");
    internal static readonly ModeloAnimal Desenho = new(Tintas, Corpo, Cabeca, Patas);
    ModeloAnimal IModeloDaFauna.Modelo => Desenho;
}
