using Godot;
using SpiritOfMurin.Creatures;
namespace SpiritOfMurin.Elements;

public partial class CoelhoOrelhaDeChaArt : Rabbit, IModeloDaFauna
{
    internal static readonly Color[] Tintas = new Color[] { new("#31282b"), new("#644439"), new("#936b4f"), new("#b38c65"), new("#d0b08a"), new("#f0d8ae"), new("#c48580"), new("#e8ad56"), new("#efe2b9"), new("#faf6dc") };
    internal static readonly PixelForma Corpo = new(-10, -13,
            "...............aaa",
            ".............aaddda",
            "........aaaaaadddaaa",
            "......adddccaddddddda",
            ".....dddddddadddddddag",
            ".aaadddddddadddddddddga",
            "affaddddddddaaddddfffa",
            "affadddddddddcaaaaaaa",
            "affadddddddddccccca",
            ".aaaadddddddccccca",
            ".....acdddeecccca",
            "......eeeeccccaa",
            "........aaaaaeeee",
            "....bbbbb");
    internal static readonly PixelForma OrelhasAltas = new(0, -26,
            ".......a",
            ".aa...aea",
            "aca..aeea",
            "acca.aega",
            "acca.aega",
            ".aca.aega",
            ".accaaega",
            ".accaaega",
            ".accaagea",
            "..acaagea",
            "..accagea",
            "..accagea",
            "..accaga",
            "...acaea",
            "...aaaaa");
    internal static readonly PixelForma OrelhasBaixas = new(-12, -16,
            ".aaaaaaaaaaaaa",
            "adddddddddddddaa",
            "aaagggggggggggddaa",
            "...aaaaaadddddggdda",
            ".........aaaaadddda",
            "..............aaaa");
    internal static readonly ModeloAnimal Desenho = new(Tintas, Corpo, OrelhasAltas, OrelhasBaixas);
    ModeloAnimal IModeloDaFauna.Modelo => Desenho;
}
