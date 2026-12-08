using Godot;
using static SpiritOfMurin.Elements.VilarejoArt;

namespace SpiritOfMurin.Elements;

public static class ForjaArt
{
    private static readonly Color Ash = new("#655f53");
    private static readonly Color Mortar = new("#4d4336");
    private static readonly Color HotStone = new("#a76844");

    public static Vector2 Forja(CanvasItem c, float x, float y, int brasa)
    {
        R(c, x + 14, y - 20, 8, 21, Contorno);
        R(c, x + 15, y - 19, 6, 20, Ash);
        R(c, x + 13, y - 20, 10, 3, Mortar);
        R(c, x + 14, y - 20, 8, 1, Pedra);
        for (int joint = -15; joint < 0; joint += 5)
        {
            R(c, x + 15, y + joint, 6, 1, Mortar);
            R(c, x + 16, y + joint + 1, 3, 1, Pedra);
        }

        Polygon(c, Contorno, new(x - 2, y + 16), new(x - 2, y + 5),
            new(x + 3, y - 3), new(x + 8, y - 6), new(x + 16, y - 6),
            new(x + 22, y - 2), new(x + 24, y + 5), new(x + 24, y + 16));
        Polygon(c, Ash, new(x, y + 14), new(x, y + 6), new(x + 4, y - 1),
            new(x + 9, y - 5), new(x + 16, y - 5), new(x + 21, y), new(x + 22, y + 14));
        Polygon(c, Pedra, new(x + 1, y + 13), new(x + 1, y + 6), new(x + 5, y),
            new(x + 9, y - 3), new(x + 15, y - 3), new(x + 20, y + 2),
            new(x + 21, y + 7), new(x + 20, y + 13));
        Polygon(c, Contorno, new(x + 4, y + 13), new(x + 4, y + 7),
            new(x + 8, y + 2), new(x + 14, y + 1), new(x + 18, y + 5),
            new(x + 19, y + 8), new(x + 19, y + 13));

        c.DrawLine(new(x + 1, y + 6), new(x + 4, y + 8), Mortar, 1);
        c.DrawLine(new(x + 4, y + 1), new(x + 7, y + 4), Mortar, 1);
        c.DrawLine(new(x + 10, y - 3), new(x + 11, y + 1), Mortar, 1);
        c.DrawLine(new(x + 15, y - 3), new(x + 14, y + 1), Mortar, 1);
        c.DrawLine(new(x + 20, y + 2), new(x + 17, y + 5), Mortar, 1);
        c.DrawLine(new(x + 20, y + 8), new(x + 22, y + 7), Mortar, 1);
        R(c, x + 1, y + 10, 3, 1, Mortar);
        R(c, x + 1, y + 11, 2, 1, Parede2);

        if (brasa > 0)
        {
            R(c, x + 5, y + 10, 13, 3, HotStone.Darkened(0.26f));
            R(c, x + 7, y + 11, 10, 2, new Color("#d14d26"));
            R(c, x + 10, y + 11, 5, 1, Fogo);
        }
        if (brasa >= 2)
        {
            Polygon(c, Fogo, new(x + 6, y + 12), new(x + 8, y + 7),
                new(x + 10, y + 9), new(x + 13, y + 4), new(x + 16, y + 8), new(x + 17, y + 12));
            Polygon(c, FogoClaro, new(x + 9, y + 12), new(x + 11, y + 10),
                new(x + 13, y + 7), new(x + 15, y + 12));
            R(c, x + 6, y + 7, 1, 1, Fogo);
            R(c, x + 15, y + 6, 1, 1, Fogo);
            R(c, x + 3, y + 12, 2, 1, HotStone);
            R(c, x + 19, y + 12, 2, 1, HotStone);
        }
        R(c, x - 2, y + 14, 27, 3, Mortar);
        R(c, x, y + 13, 23, 1, Pedra);
        return new Vector2(x + 11, y + 9);
    }
}
