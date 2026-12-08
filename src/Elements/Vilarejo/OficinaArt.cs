using Godot;
using static SpiritOfMurin.Elements.VilarejoArt;

namespace SpiritOfMurin.Elements;

public static class OficinaArt
{
    public static void Oficina(CanvasItem c, float x, float y)
    {
        TelhadoMurimArt.TelhadoMurim(c, x - 12, y - 14, 108, 32, true);
        R(c, x - 8, y + 17, 100, 4, MadeiraEscura);
        R(c, x, y + 20, 3, 40, MadeiraEscura); R(c, x + 81, y + 20, 3, 40, MadeiraEscura); R(c, x, y + 20, 84, 6, new Color("#2a221a"));
        R(c, x + 3, y + 26, 78, 34, new Color("#514637"));
        R(c, x + 3, y + 56, 78, 4, MadeiraEscura);
        for (int i = 0; i < 4; i++)
        {
            R(c, x + 64 + i * 4, y + 29, 1, 21, FerroClaro);
            R(c, x + 64 + i * 4, y + 51, 2, 5, Madeira);
        }
        R(c, x + 2, y + 58, 78, 3, SombraForte);
        R(c, x + 1, y + 29, 1, 27, Tabua);
        R(c, x + 82, y + 29, 1, 27, Tabua);
        BarrilArt.Barril(c, x + 9, y + 37, open: true);
    }
}
