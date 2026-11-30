using Godot;
using SpiritOfMurin.Creatures;
namespace SpiritOfMurin.Elements;

public partial class CoelhoMeiaLuaArt : Rabbit, IModeloDaFauna
{
    internal static readonly Color[] Tintas = new Color[] { new("#292a33"), new("#404051"), new("#666378"), new("#8d8793"), new("#b1a7ac"), new("#e0d8cf"), new("#c48580"), new("#e8ad56"), new("#efe2b9"), new("#faf6dc") };
    internal static readonly PixelForma Corpo = new(-10, -13,
            "...............aaa",
            ".............aaddda",
            ".............adddaaa",
            "........aaaaaddddddda",
            ".....adddddcadddddddag",
            "....adffdddadddddddddga",
            ".aaaddfdddddaaddddfffa",
            "affadffddddddcaaaaaaa",
            "affaddfddddddccccca",
            "affacdffffddcccccca",
            ".aaaacffffeeccccca",
            ".....aeeeeccccaaa",
            "........aaaaaeeee",
            "....bbbbb");
    internal static readonly PixelForma OrelhasAltas = new(0, -23,
            ".......a",
            ".aa...aea",
            "aca..aeea",
            "acca.aega",
            ".aca.aega",
            ".accaaega",
            ".accaaega",
            "..accagea",
            "..accagea",
            "..accaga",
            "...acaea",
            "...aaaaa");
    internal static readonly PixelForma OrelhasBaixas = new(-9, -16,
            ".aaaaaaaaaa",
            "addddddddddaa",
            "aadggggggggddaa",
            "..aaaadddddggdda",
            "......aaaaadddda",
            "...........aaaa");
    internal static readonly ModeloAnimal Desenho = new(Tintas, Corpo, OrelhasAltas, OrelhasBaixas);
    ModeloAnimal IModeloDaFauna.Modelo => Desenho;
}
