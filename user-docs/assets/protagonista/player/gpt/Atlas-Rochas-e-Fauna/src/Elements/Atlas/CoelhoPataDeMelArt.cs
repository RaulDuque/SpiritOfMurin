using Godot;
using SpiritOfMurin.Creatures;
namespace SpiritOfMurin.Elements;

public partial class CoelhoPataDeMelArt : Rabbit, IModeloDaFauna
{
    internal static readonly Color[] Tintas = new Color[] { new("#362825"), new("#855d38"), new("#b78a4d"), new("#d1a963"), new("#e8c88c"), new("#f1ddaf"), new("#c48580"), new("#e8ad56"), new("#efe2b9"), new("#faf6dc") };
    internal static readonly PixelForma Corpo = new(-8, -13,
            ".............aaa",
            "...........aaddda",
            "...........adddaaa",
            "..........addddddda",
            "......aaaaadddddddag",
            ".....adddadddddddddga",
            "....adfdddaaddddfffa",
            ".aaadddffddcaaaaaaa",
            "affadddddddccca",
            "affacdddddcccca",
            "afffacddeeccca",
            ".aaa.aeecccca",
            "......aaaaaeeee",
            "....bbb");
    internal static readonly PixelForma OrelhasAltas = new(0, -21,
            ".......a",
            ".aa...aea",
            "acca.aeea",
            "acca.aega",
            ".accaaega",
            ".accaaega",
            "..accagea",
            "..accaga",
            "...acaea",
            "...aaaaa");
    internal static readonly PixelForma OrelhasBaixas = new(-7, -16,
            ".aaaaaaaa",
            "addddddddaa",
            "aadggggggddaa",
            "..aaaddddggdda",
            ".....aaaadddda",
            ".........aaaa");
    internal static readonly ModeloAnimal Desenho = new(Tintas, Corpo, OrelhasAltas, OrelhasBaixas);
    ModeloAnimal IModeloDaFauna.Modelo => Desenho;
}
