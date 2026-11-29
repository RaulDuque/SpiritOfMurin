using Godot;
using SpiritOfMurin.Creatures;
namespace SpiritOfMurin.Elements;

public partial class CoelhoPingoDeNeveArt : Rabbit, IModeloDaFauna
{
    internal static readonly Color[] Tintas = new Color[] { new("#35343d"), new("#8b8d91"), new("#b6b9b4"), new("#d8d9cd"), new("#eff0df"), new("#faf6e7"), new("#c48580"), new("#e8ad56"), new("#efe2b9"), new("#faf6dc") };
    internal static readonly PixelForma Corpo = new(-9, -13,
            "..............aaa",
            "............aaddda",
            "............adddaaa",
            ".......aaaaaddddddda",
            ".....addddcadddddddag",
            "....adddddadddddddddga",
            ".aaadddddddaaddddfffa",
            "affaddddddddcaaaaaaa",
            "affaddddddddcccca",
            "affacddddddccccca",
            ".aaaacdddeecccca",
            ".....aeeeccccaa",
            ".......aaaaaeeee",
            "....bbbb");
    internal static readonly PixelForma OrelhasAltas = new(0, -22,
            ".......a",
            ".aa...aea",
            "acca.aeea",
            "acca.aega",
            ".accaaega",
            ".accaaega",
            ".acccagea",
            "..accagea",
            "..accaga",
            "...acaea",
            "...aaaaa");
    internal static readonly PixelForma OrelhasBaixas = new(-8, -16,
            ".aaaaaaaaa",
            "adddddddddaa",
            "aadgggggggddaa",
            "..aaaaddddggdda",
            "......aaaadddda",
            "..........aaaa");
    internal static readonly ModeloAnimal Desenho = new(Tintas, Corpo, OrelhasAltas, OrelhasBaixas);
    ModeloAnimal IModeloDaFauna.Modelo => Desenho;
}
