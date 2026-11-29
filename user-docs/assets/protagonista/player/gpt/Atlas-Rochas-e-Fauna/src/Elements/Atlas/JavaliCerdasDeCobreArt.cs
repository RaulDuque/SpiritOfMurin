using Godot;
using SpiritOfMurin.Creatures;
namespace SpiritOfMurin.Elements;

public partial class JavaliCerdasDeCobreArt : Boar, IModeloDaFauna
{
    internal static readonly Color[] Tintas = new Color[] { new("#211c20"), new("#4c3030"), new("#804334"), new("#ac6342"), new("#d08d55"), new("#e3b375"), new("#c48580"), new("#e8ad56"), new("#efe2b9"), new("#faf6dc") };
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
    internal static readonly PixelForma Corpo = new(-18, -20,
            "...................aaaa",
            "...............aeadccccaa",
            "............aadeeddcdccccaa",
            "..........daeddeddddddddccca",
            "........addeededdedddddddddca",
            ".......acdeedeedddedddddddcccaa",
            ".....aacddeedededddedddddcccccca",
            "..bbaccdddddedddedddeddddccccccca",
            "..babbdddddddedddedddeddcccbcccca",
            ".b.accccdddddedddeddceccccbbbbba",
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
            "acccdddhhda",
            "accdddddddda.i",
            "accdddddddddiiaa",
            "accdcccccddiiibga",
            "accccccccciiiigga",
            ".aaccccciiiiiaaa",
            "...acccaaaciccaa",
            "....aaa...aaaa");
    internal static readonly ModeloAnimal Desenho = new(Tintas, Corpo, Cabeca, Patas);
    ModeloAnimal IModeloDaFauna.Modelo => Desenho;
}
