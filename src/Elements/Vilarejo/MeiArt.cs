using Godot;
using static SpiritOfMurin.Elements.VilarejoPessoasArt;

namespace SpiritOfMurin.Elements;

public static class MeiArt
{
    private static readonly Roupa Clothes = new()
    {
        Manto = new("#426d79"), Sombra = new("#2c4855"), Avental = new("#bca988"),
        Cabelo = new("#302a28"), Lenco = new("#ca7658")
    };

    public static void Draw(CanvasItem canvas) => Pessoa(canvas, 0, 0, Clothes);
}
