using Godot;
using static SpiritOfMurin.Elements.VilarejoArt;

namespace SpiritOfMurin.Elements;

public static class BarrilArt
{
    internal static void Barril(CanvasItem c, float x, float y, bool open)
    {
        R(c, x + 3, y + 12, 15, 5, SombraForte);
        R(c, x, y + 2, 15, 15, Contorno);
        R(c, x + 2, y + 3, 11, 12, Madeira);
        R(c, x + 3, y + 3, 2, 12, Tabua);
        R(c, x + 10, y + 3, 2, 12, TabuaEscura);
        R(c, x + 1, y + 7, 13, 2, Ferro);
        R(c, x + 1, y + 13, 13, 2, Ferro);
        R(c, x + 2, y, 11, 4, MadeiraEscura);
        R(c, x + 3, y + 1, 9, 2, open ? RiverEdge : Tabua);
    }
}
