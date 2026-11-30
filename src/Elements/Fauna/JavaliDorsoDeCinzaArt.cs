using Godot;
using SpiritOfMurin.Creatures;
namespace SpiritOfMurin.Elements;

public partial class JavaliDorsoDeCinzaArt : Boar, IModeloDaFauna
{
    internal static readonly Color[] Tintas = new Color[] { new("#212328"), new("#3b4245"), new("#545b59"), new("#72796e"), new("#99a094"), new("#c4c7af"), new("#c48580"), new("#e8ad56"), new("#efe2b9"), new("#faf6dc") };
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
    internal static readonly PixelForma Corpo = new(-18, -25,
            "...................aaaa",
            "...............aeadcecdae",
            ".............adeeddeeddeeaa",
            "..........d.eddecdcedddececa",
            ".........ddeededeeeeeeeededa",
            ".........d.edeceeeeeeeeeeddca",
            "........d.edceeeeeeeeeeeeecca",
            ".........acceeeeeeeeeeeeeeecca",
            ".........aeeeeeeeeeeeeeeeeeecca",
            "........aecdddddddddddeddccccca",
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
            "acccabaaa",
            "acccddddda",
            "acccdddddda",
            "acccdddhhda..i",
            "accddddddddaii",
            "accdddddddddiiaa",
            "accdcccccddiiibga",
            "accccccccciiiggga",
            ".aaccccciiiiiaaa",
            "...acccaaaciccaa",
            "....aaa...aaaa");
    internal static readonly ModeloAnimal Desenho = new(Tintas, Corpo, Cabeca, Patas);
    ModeloAnimal IModeloDaFauna.Modelo => Desenho;
}
