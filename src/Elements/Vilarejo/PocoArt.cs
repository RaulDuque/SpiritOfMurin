using Godot;
using static SpiritOfMurin.Elements.VilarejoArt;

namespace SpiritOfMurin.Elements;

public static class PocoArt
{
    public static void Poco(CanvasItem c, float x, float y)
    {
        Polygon(c, SombraForte, new(x - 17, y + 5), new(x + 21, y + 5), new(x + 22, y + 13), new(x - 10, y + 14));
        Polygon(c, Contorno, new(x - 17, y - 7), new(x - 10, y - 12), new(x + 9, y - 12),
            new(x + 17, y - 7), new(x + 17, y + 7), new(x + 10, y + 11), new(x - 11, y + 11), new(x - 17, y + 6));
        R(c, x - 15, y - 7, 30, 13, Pedra);
        for (int i = -13; i < 14; i += 7)
        {
            R(c, x + i, y - 5, 1, 10, MadeiraEscura);
            R(c, x + i + 1, y, 5, 1, Parede2);
        }
        R(c, x - 11, y - 9, 22, 9, RiverDeep);
        R(c, x - 8, y - 8, 13, 1, Ripple);
        R(c, x - 13, y - 29, 3, 30, MadeiraEscura);
        R(c, x + 10, y - 29, 3, 30, MadeiraEscura);
        R(c, x, y - 26, 1, 24, Parede);
        R(c, x - 4, y - 28, 9, 4, Madeira);
        R(c, x + 19, y + 2, 7, 7, MadeiraEscura);
        R(c, x + 20, y + 2, 5, 4, Tabua);
        R(c, x - 10, y + 4, 20, 1, Parede2);
        R(c, x - 9, y - 6, 13, 1, Ripple);
        c.DrawArc(new Vector2(x + 22, y + 5), 3, 0, Mathf.Pi, 8, Palha, 1);
        R(c, x - 14, y - 29, 28, 3, TabuaEscura);
        R(c, x - 4, y - 6, 8, 5, MadeiraEscura);
        R(c, x - 3, y - 5, 6, 3, Tabua);
        R(c, x - 4, y - 3, 8, 1, Ferro);
        TelhadoMurimArt.TelhadoMurim(c, x - 20, y - 48, 40, 19, true);
    }
}
