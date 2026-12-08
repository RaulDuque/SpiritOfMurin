using Godot;
using static SpiritOfMurin.Elements.VilarejoArt;

namespace SpiritOfMurin.Elements;

public static class PortaoArt
{
    public static void Portao(CanvasItem c, float x, float y, float w)
    {
        R(c, x - 5, y - 6, 10, 8, Pedra);
        R(c, x + w - 5, y - 6, 10, 8, Pedra);
        R(c, x - 3, y - 31, 6, 29, MadeiraEscura);
        R(c, x + w - 3, y - 31, 6, 29, MadeiraEscura);
        R(c, x - 1, y - 31, 2, 29, Madeira);
        R(c, x + w - 1, y - 31, 2, 29, Madeira);
        TelhadoMurimArt.TelhadoMurim(c, x - 9, y - 46, w + 18, 19, true);
        R(c, x - 5, y - 3, 10, 2, SombraForte);
        R(c, x + w - 5, y - 3, 10, 2, SombraForte);
        R(c, x + 4, y - 28, w - 8, 3, TabuaEscura);
        R(c, x - 4, y - 14, 8, 2, Tabua);
        R(c, x + w - 4, y - 14, 8, 2, Tabua);
    }
}
