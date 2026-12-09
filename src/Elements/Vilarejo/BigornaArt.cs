using Godot;
using static SpiritOfMurin.Elements.VilarejoArt;

namespace SpiritOfMurin.Elements;

public static class BigornaArt
{
    public static void Bigorna(CanvasItem c, float x, float y, bool silhueta)
    {
        if (silhueta)
        {
            Polygon(c, Silhueta,
                new(x - 13, y - 9), new(x - 6, y - 11), new(x + 9, y - 11), new(x + 11, y - 7),
                new(x + 5, y - 6), new(x + 5, y - 2), new(x + 9, y + 1),
                new(x - 8, y + 1), new(x - 4, y - 2), new(x - 4, y - 6));
            return;
        }

        // Sombra projetada no chão
        Polygon(c, SombraForte,
            new(x - 10, y), new(x + 12, y), new(x + 14, y + 3), new(x - 8, y + 3));

        // Contorno externo com chifre cônico à esquerda, mesa superior, cintura curva e base
        Polygon(c, Contorno,
            new(x - 14, y - 9), new(x - 6, y - 12), new(x + 10, y - 12), new(x + 12, y - 7),
            new(x + 6, y - 6), new(x + 6, y - 2), new(x + 10, y + 1), new(x + 10, y + 2),
            new(x - 9, y + 2), new(x - 9, y + 1), new(x - 5, y - 2), new(x - 5, y - 6));

        // Corpo de ferro forjado escuro
        Polygon(c, Ferro.Darkened(0.18f),
            new(x - 12, y - 9), new(x - 6, y - 11), new(x + 9, y - 11), new(x + 11, y - 8),
            new(x + 5, y - 6), new(x + 5, y - 2), new(x + 9, y + 1),
            new(x - 8, y + 1), new(x - 4, y - 2), new(x - 4, y - 6));

        // Face superior polida (mesa e chifre)
        Polygon(c, FerroClaro,
            new(x - 12, y - 9), new(x - 6, y - 11), new(x + 9, y - 11),
            new(x + 10, y - 9.5f), new(x - 6, y - 9.5f));

        // Brilho metálico na cintura e na base
        c.DrawLine(new(x - 3, y - 6), new(x - 3, y - 2), FerroClaro, 1.5f);
        c.DrawLine(new(x - 7, y), new(x + 8, y), Ferro, 1f);
    }
}