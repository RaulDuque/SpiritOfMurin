using Godot;
using static SpiritOfMurin.Elements.VilarejoArt;

namespace SpiritOfMurin.Elements;

public static class BarcoArt
{
    public static void Barco(CanvasItem c, float x, float y)
    {
        R(c, x, y, 30, 8, Contorno); R(c, x + 1, y + 1, 28, 6, MadeiraEscura); R(c, x + 3, y + 2, 24, 3, Madeira); R(c, x - 2, y + 2, 3, 3, MadeiraEscura); R(c, x + 29, y + 2, 3, 3, MadeiraEscura);
        R(c, x + 3, y + 5, 24, 1, TabuaEscura);
        for (int k = 7; k <= 23; k += 8)
        {
            R(c, x + k, y + 2, 2, 4, Tabua);
            R(c, x + k + 2, y + 2, 1, 4, MadeiraEscura);
        }
        R(c, x + 3, y + 8, 23, 1, SombraForte);
    }
}
