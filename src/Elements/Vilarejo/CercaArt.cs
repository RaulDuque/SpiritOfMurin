using Godot;
using static SpiritOfMurin.Elements.VilarejoArt;

namespace SpiritOfMurin.Elements;

public static class CercaArt
{
    public static void CercaH(CanvasItem c, float x, float y, float len)
    {
        for (float i = 0; i < len; i += 6) { R(c, x + i, y - 14, 3, 16, Bambu); R(c, x + i + 2, y - 14, 1, 16, BambuEscuro); R(c, x + i, y - 9, 3, 1, BambuNo); }
        R(c, x, y - 11, len, 2, BambuEscuro); R(c, x, y - 5, len, 2, BambuEscuro); R(c, x, y + 1, len, 1, Sombra);
        for (float i = 12; i < len - 3; i += 24)
        {
            R(c, x + i, y - 13, 3, 13, BambuEscuro);
            R(c, x + i, y - 10, 3, 1, BambuNo);
        }
    }

    public static void CercaV(CanvasItem c, float x, float y, float len)
    {
        for (float i = 0; i < len; i += 5) { R(c, x - 2, y + i - 12, 4, 15, Bambu); R(c, x, y + i - 12, 1, 15, BambuEscuro); }
        R(c, x + 2, y, 1, len, Sombra);
        for (float i = 5; i < len - 2; i += 21)
        {
            R(c, x + 1, y + i - 9, 1, 5, BambuNo);
            R(c, x - 3, y + i - 3, 4, 2, BambuEscuro);
        }
    }
}
