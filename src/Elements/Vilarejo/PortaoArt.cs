using Godot;
using static SpiritOfMurin.Elements.VilarejoArt;

namespace SpiritOfMurin.Elements;

public static class PortaoArt
{
    private static readonly Color StoneFront = new("#8d8d80");
    private static readonly Color StoneSide = new("#55564e");
    private static readonly Color StoneEdge = new("#c0bba5");
    private static readonly Color Pavement = new("#8f826a");
    private static readonly Color TimberLight = new("#ba9161");
    private static readonly Color DoorPanel = new("#67482f");
    private static readonly Color LanternRim = new("#7d2e20");

    public static void Portao(CanvasItem c, float x, float y, float w)
    {
        float east = x + w;

        // The open passage has the same floor level as the road and is clear at its centre.
        Polygon(c, SombraForte, new(x - 10, y), new(east + 9, y), new(east + 13, y + 7), new(x - 7, y + 7));
        R(c, x + 6, y - 5, w - 12, 7, StoneSide);
        R(c, x + 7, y - 4, w - 14, 5, Pavement);
        R(c, x + 7, y, w - 14, 1, StoneEdge);
        for (float seam = x + 14; seam < east - 6; seam += 9)
            R(c, seam, y - 4, 1, 4, StoneSide);

        DoorLeaf(c, x + 4, y);
        DoorLeaf(c, east - 10, y);
        Column(c, x, y);
        Column(c, east, y);

        R(c, x - 7, y - 43, w + 14, 9, Contorno);
        R(c, x - 6, y - 42, w + 12, 6, MadeiraEscura);
        R(c, x - 5, y - 41, w + 10, 1, TimberLight);
        R(c, x + 6, y - 37, w - 12, 3, SombraForte);
        c.DrawLine(new(x + 3, y - 26), new(x + 11, y - 35), MadeiraEscura, 4);
        c.DrawLine(new(east - 3, y - 26), new(east - 11, y - 35), MadeiraEscura, 4);
        R(c, x + w * 0.5f - 8, y - 41, 16, 5, InkRoof);
        R(c, x + w * 0.5f - 4, y - 39, 8, 1, BambuNo);

        TelhadoMurimArt.TelhadoMurim(c, x - 13, y - 65, w + 26, 24, red: false);
        Lantern(c, x - 10, y - 35);
        Lantern(c, east + 10, y - 35);
    }

    private static void Column(CanvasItem c, float x, float y)
    {
        R(c, x - 4, y - 39, 8, 38, Contorno);
        R(c, x - 3, y - 38, 6, 36, Madeira);
        R(c, x - 3, y - 38, 1, 32, TimberLight);

        Polygon(c, Contorno, new(x - 7, y - 25), new(x + 5, y - 25), new(x + 8, y - 22),
            new(x + 8, y), new(x + 6, y + 2), new(x - 7, y + 2));
        R(c, x - 6, y - 23, 10, 23, StoneFront);
        R(c, x + 4, y - 22, 3, 22, StoneSide);
        Polygon(c, StoneEdge, new(x - 6, y - 23), new(x - 3, y - 25), new(x + 4, y - 25),
            new(x + 7, y - 22), new(x - 6, y - 22));
        for (int row = 0; row < 4; row++)
        {
            float stoneY = y - 21 + row * 5;
            R(c, x - 6, stoneY, 13, 1, StoneSide);
            R(c, x - 5, stoneY + 1, 8, 1, StoneEdge);
            R(c, x + (row % 2 == 0 ? 1 : -3), stoneY + 2, 1, 3, StoneSide);
        }

        R(c, x - 8, y - 2, 17, 4, Contorno);
        R(c, x - 7, y - 2, 14, 2, StoneEdge);
    }

    private static void DoorLeaf(CanvasItem c, float x, float y)
    {
        R(c, x, y - 30, 6, 26, Contorno);
        R(c, x + 1, y - 29, 4, 24, DoorPanel);
        R(c, x + 1, y - 29, 1, 24, TimberLight);
        R(c, x + 1, y - 22, 4, 2, MadeiraEscura);
        R(c, x + 1, y - 12, 4, 2, MadeiraEscura);
        R(c, x + 3, y - 16, 1, 2, BambuNo);
    }

    private static void Lantern(CanvasItem c, float x, float y)
    {
        R(c, x - 4, y, 8, 2, MadeiraEscura);
        R(c, x, y + 2, 1, 3, Contorno);
        R(c, x - 3, y + 4, 7, 8, Contorno);
        R(c, x - 2, y + 5, 5, 6, LanternRim);
        R(c, x - 1, y + 5, 3, 6, Lanterna);
        R(c, x, y + 6, 1, 4, LanternaClara);
        R(c, x - 2, y + 11, 5, 1, TimberLight);
    }
}
