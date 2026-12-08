using Godot;
using static SpiritOfMurin.Elements.VilarejoArt;

namespace SpiritOfMurin.Elements;

public static class ForjaArt
{
    private static readonly Color Ash = new("#696256");
    private static readonly Color Mortar = new("#4a3f32");
    private static readonly Color HotStone = new("#b56d45");

    public static Vector2 Forja(CanvasItem c, float x, float y, int brasa)
    {
        // Chaminé larga de pedra atrás do arco da forja
        R(c, x + 8, y - 18, 12, 18, Contorno);
        R(c, x + 9, y - 17, 10, 17, Ash);
        R(c, x + 7, y - 18, 14, 3, Mortar);
        R(c, x + 8, y - 18, 12, 1, Pedra);
        for (int joint = -14; joint < -1; joint += 4)
        {
            R(c, x + 9, y + joint, 10, 1, Mortar);
            R(c, x + 10, y + joint + 1, 4, 1, Pedra);
        }

        // Arco robusto de pedra da fornalha (28 px de largura, centralizado no vão)
        Polygon(c, Contorno,
            new(x - 3, y + 16), new(x - 3, y + 4),
            new(x + 2, y - 4), new(x + 8, y - 8), new(x + 20, y - 8),
            new(x + 26, y - 4), new(x + 29, y + 4), new(x + 29, y + 16));
        Polygon(c, Ash,
            new(x - 1, y + 14), new(x - 1, y + 5),
            new(x + 4, y - 2), new(x + 9, y - 6), new(x + 19, y - 6),
            new(x + 24, y - 2), new(x + 27, y + 5), new(x + 27, y + 14));
        Polygon(c, Pedra,
            new(x + 1, y + 13), new(x + 1, y + 5),
            new(x + 5, y - 1), new(x + 10, y - 4), new(x + 18, y - 4),
            new(x + 23, y - 1), new(x + 25, y + 5), new(x + 25, y + 13));

        // Boca interna escura do forno
        Polygon(c, Contorno,
            new(x + 5, y + 13), new(x + 5, y + 6),
            new(x + 9, y + 1), new(x + 17, y + 1),
            new(x + 21, y + 6), new(x + 21, y + 13));

        // Juntas radiais das pedras do arco
        c.DrawLine(new(x + 1, y + 6), new(x + 5, y + 7), Mortar, 1);
        c.DrawLine(new(x + 4, y + 0), new(x + 8, y + 3), Mortar, 1);
        c.DrawLine(new(x + 11, y - 4), new(x + 12, y + 1), Mortar, 1);
        c.DrawLine(new(x + 17, y - 4), new(x + 16, y + 1), Mortar, 1);
        c.DrawLine(new(x + 23, y + 0), new(x + 19, y + 3), Mortar, 1);
        c.DrawLine(new(x + 25, y + 6), new(x + 21, y + 7), Mortar, 1);

        // Brasa e chamas vivas
        if (brasa > 0)
        {
            R(c, x + 6, y + 9, 14, 4, HotStone.Darkened(0.22f));
            R(c, x + 7, y + 10, 12, 3, new Color("#d95326"));
            R(c, x + 9, y + 10, 8, 2, Fogo);
        }
        if (brasa >= 2)
        {
            Polygon(c, Fogo,
                new(x + 7, y + 12), new(x + 9, y + 5),
                new(x + 12, y + 8), new(x + 14, y + 3),
                new(x + 17, y + 7), new(x + 19, y + 12));
            Polygon(c, FogoClaro,
                new(x + 9, y + 12), new(x + 11, y + 8),
                new(x + 14, y + 5), new(x + 17, y + 12));
            R(c, x + 7, y + 5, 1, 1, FogoClaro);
            R(c, x + 18, y + 4, 1, 1, FogoClaro);
            R(c, x + 3, y + 11, 2, 2, HotStone);
            R(c, x + 22, y + 11, 2, 2, HotStone);
        }

        // Laje frontal da fornalha
        R(c, x - 3, y + 14, 33, 3, Contorno);
        R(c, x - 2, y + 14, 31, 2, Pedra);
        return new Vector2(x + 13, y + 9);
    }
}