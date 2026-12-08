using Godot;
using static SpiritOfMurin.Elements.VilarejoArt;

namespace SpiritOfMurin.Elements;

public static class ForjaArt
{
    public static Vector2 Forja(CanvasItem c, float x, float y, int brasa)
    {
        R(c, x, y, 22, 16, Contorno); R(c, x + 1, y + 1, 20, 14, new Color("#6a665c")); R(c, x + 2, y + 2, 18, 3, Pedra); R(c, x + 6, y + 6, 10, 7, new Color("#1a1410"));
        if (brasa >= 2) { R(c, x + 7, y + 8, 8, 4, Fogo); R(c, x + 9, y + 9, 4, 2, FogoClaro); }
        else if (brasa == 1) { R(c, x + 8, y + 10, 6, 2, new Color("#a0401a")); R(c, x + 10, y + 10, 2, 1, Fogo); }
        R(c, x + 14, y - 14, 6, 14, new Color("#4a463c")); R(c, x + 15, y - 14, 4, 1, new Color("#6a665c"));
        R(c, x + 2, y + 13, 18, 1, MadeiraEscura);
        R(c, x + 3, y + 6, 3, 1, FerroClaro);
        R(c, x + 16, y + 6, 3, 1, FerroClaro);
        R(c, x + 6, y + 5, 2, 1, Pedra);
        R(c, x + 14, y + 5, 2, 1, Pedra);
        return new Vector2(x + 11, y + 9);
    }
}
