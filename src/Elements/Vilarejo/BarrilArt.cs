using Godot;
using static SpiritOfMurin.Elements.VilarejoArt;

namespace SpiritOfMurin.Elements;

public static class BarrilArt
{
    internal static void Barril(CanvasItem c, float x, float y, bool open)
    {
        float cx = x + 8f;

        // Sombra oval no chão
        Polygon(c, SombraForte,
            new(cx - 6, y + 15), new(cx + 9, y + 15), new(cx + 12, y + 18), new(cx - 4, y + 18));

        // Silhueta bojuda (curva de barril: mais larga no meio, mais estreita em cima e embaixo)
        Polygon(c, Contorno,
            new(cx - 6, y + 1), new(cx + 6, y + 1),
            new(cx + 8.5f, y + 6), new(cx + 8.5f, y + 12),
            new(cx + 6, y + 17), new(cx - 6, y + 17),
            new(cx - 8.5f, y + 12), new(cx - 8.5f, y + 6));

        // Corpo de madeira com volume cilíndrico
        Polygon(c, Madeira,
            new(cx - 5, y + 2), new(cx + 5, y + 2),
            new(cx + 7.5f, y + 6), new(cx + 7.5f, y + 12),
            new(cx + 5, y + 16), new(cx - 5, y + 16),
            new(cx - 7.5f, y + 12), new(cx - 7.5f, y + 6));

        // Aduelas curvas (luz à esquerda, sombra à direita)
        c.DrawPolyline([new(cx - 4.5f, y + 3), new(cx - 6f, y + 9), new(cx - 4.5f, y + 15)], Tabua, 1.5f);
        c.DrawPolyline([new(cx - 1.5f, y + 3), new(cx - 2f, y + 9), new(cx - 1.5f, y + 15)], Tabua.Darkened(0.08f), 1f);
        c.DrawPolyline([new(cx + 2f, y + 3), new(cx + 2.5f, y + 9), new(cx + 2f, y + 15)], TabuaEscura, 1f);
        c.DrawPolyline([new(cx + 5f, y + 3), new(cx + 6.5f, y + 9), new(cx + 5f, y + 15)], MadeiraEscura, 1.5f);

        // Aros de ferro acompanhando a curvatura do bojo
        c.DrawPolyline([new(cx - 7.5f, y + 6), new(cx, y + 7), new(cx + 7.5f, y + 6)], Contorno, 2.5f);
        c.DrawPolyline([new(cx - 7f, y + 6), new(cx, y + 7), new(cx + 7f, y + 6)], FerroClaro, 1f);

        c.DrawPolyline([new(cx - 7.5f, y + 12.5f), new(cx, y + 13.5f), new(cx + 7.5f, y + 12.5f)], Contorno, 2.5f);
        c.DrawPolyline([new(cx - 7f, y + 12.5f), new(cx, y + 13.5f), new(cx + 7f, y + 12.5f)], Ferro, 1f);

        // Tampa superior elíptica
        Polygon(c, Contorno,
            new(cx - 6, y + 2), new(cx - 3, y), new(cx + 3, y),
            new(cx + 6, y + 2), new(cx + 3, y + 4), new(cx - 3, y + 4));
        Polygon(c, open ? RiverEdge : Tabua,
            new(cx - 4.5f, y + 2), new(cx - 2.5f, y + 1), new(cx + 2.5f, y + 1),
            new(cx + 4.5f, y + 2), new(cx + 2.5f, y + 3), new(cx - 2.5f, y + 3));
    }
}