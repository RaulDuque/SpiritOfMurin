using Godot;
using static SpiritOfMurin.Elements.VilarejoArt;

namespace SpiritOfMurin.Elements;

public static class PortaoArt
{
    private static readonly Color StoneFront = new("#8e8e81");
    private static readonly Color StoneSide = new("#54554d");
    private static readonly Color StoneEdge = new("#c4bfa9");
    private static readonly Color Pavement = new("#8f826a");
    private static readonly Color TimberLight = new("#ba9161");
    private static readonly Color DoorPanel = new("#67482f");
    private static readonly Color LanternRim = new("#7d2e20");

    public static void Portao(CanvasItem c, float x, float y, float w)
    {
        float east = x + w;

        // Sombra projetada e soleira de pedra
        Polygon(c, SombraForte, new(x - 12, y), new(east + 11, y), new(east + 15, y + 8), new(x - 9, y + 8));
        R(c, x + 6, y - 5, w - 12, 7, StoneSide);
        R(c, x + 7, y - 4, w - 14, 5, Pavement);
        R(c, x + 7, y, w - 14, 1, StoneEdge);
        for (float seam = x + 14; seam < east - 6; seam += 9)
            R(c, seam, y - 4, 1, 4, StoneSide);

        DoorLeaf(c, x + 4, y);
        DoorLeaf(c, east - 10, y);
        Column(c, x, y, leftSide: true);
        Column(c, east, y, leftSide: false);

        // Viga superior com mãos-francesas diagonais
        R(c, x - 8, y - 43, w + 16, 9, Contorno);
        R(c, x - 7, y - 42, w + 14, 6, MadeiraEscura);
        R(c, x - 6, y - 41, w + 12, 1, TimberLight);
        R(c, x + 6, y - 37, w - 12, 3, SombraForte);
        c.DrawLine(new(x + 3, y - 25), new(x + 12, y - 35), Contorno, 5);
        c.DrawLine(new(x + 3, y - 25), new(x + 12, y - 35), Madeira, 3);
        c.DrawLine(new(east - 3, y - 25), new(east - 12, y - 35), Contorno, 5);
        c.DrawLine(new(east - 3, y - 25), new(east - 12, y - 35), Madeira, 3);

        // Placa central do portão
        R(c, x + w * 0.5f - 9, y - 41, 18, 6, InkRoof);
        R(c, x + w * 0.5f - 5, y - 39, 10, 1.5f, BambuNo);

        TelhadoMurimArt.TelhadoMurim(c, x - 14, y - 66, w + 28, 25, red: false);

        // Poste auxiliar e lanternas bojudas nos dois lados
        LanternPost(c, x - 13, y);
        Lantern(c, x - 11, y - 35);
        Lantern(c, east + 11, y - 35);
    }

    private static void Column(CanvasItem c, float x, float y, bool leftSide)
    {
        // Pilar principal de madeira
        R(c, x - 4, y - 39, 8, 38, Contorno);
        R(c, x - 3, y - 38, 6, 36, Madeira);
        R(c, x - 3, y - 38, 1.5f, 33, TimberLight);

        // Blocos de pedra arredondados/chanfrados empilhados
        for (int row = 0; row < 4; row++)
        {
            float by = y - 25 + row * 6;
            float bh = 6.5f;
            Polygon(c, Contorno,
                new(x - 7, by + 1.5f), new(x - 5, by), new(x + 5, by), new(x + 7, by + 1.5f),
                new(x + 7, by + bh - 1.5f), new(x + 5, by + bh), new(x - 5, by + bh), new(x - 7, by + bh - 1.5f));
            Polygon(c, StoneFront,
                new(x - 6, by + 1.5f), new(x - 4.5f, by + 0.8f), new(x + 4.5f, by + 0.8f), new(x + 6, by + 1.5f),
                new(x + 6, by + bh - 1.5f), new(x + 4.5f, by + bh - 0.8f), new(x - 4.5f, by + bh - 0.8f), new(x - 6, by + bh - 1.5f));
            c.DrawLine(new(x - 4.5f, by + 1.2f), new(x + 4.5f, by + 1.2f), StoneEdge, 1.2f);
            R(c, x + 3, by + 1.5f, 3, bh - 3f, StoneSide);
        }

        // Pedra arredondada externa na base (como na referência)
        float rockX = leftSide ? x - 11f : x + 11f;
        Polygon(c, Contorno,
            new(rockX - 4.5f, y + 1), new(rockX - 4.5f, y - 2.5f), new(rockX - 2f, y - 4.5f),
            new(rockX + 2f, y - 4.5f), new(rockX + 4.5f, y - 2.5f), new(rockX + 4.5f, y + 1));
        Polygon(c, StoneFront,
            new(rockX - 3.5f, y), new(rockX - 3.5f, y - 2f), new(rockX - 1.5f, y - 3.5f),
            new(rockX + 1.5f, y - 3.5f), new(rockX + 3.5f, y - 2f), new(rockX + 3.5f, y));
        c.DrawLine(new(rockX - 2f, y - 3f), new(rockX + 2f, y - 3f), StoneEdge, 1f);
    }

    private static void LanternPost(CanvasItem c, float x, float y)
    {
        R(c, x - 2, y - 39, 4, 39, Contorno);
        R(c, x - 1, y - 38, 2, 37, Madeira);
        c.DrawCircle(new Vector2(x, y), 3.5f, Contorno);
        c.DrawCircle(new Vector2(x, y - 0.5f), 2.5f, StoneFront);
    }

    private static void DoorLeaf(CanvasItem c, float x, float y)
    {
        R(c, x, y - 30, 6, 26, Contorno);
        R(c, x + 1, y - 29, 4, 24, DoorPanel);
        R(c, x + 1, y - 29, 1, 24, TimberLight);
        R(c, x + 1, y - 22, 4, 2, MadeiraEscura);
        R(c, x + 1, y - 12, 4, 2, MadeiraEscura);
        c.DrawCircle(new Vector2(x + 3, y - 16), 1.3f, BambuNo);
    }

    private static void Lantern(CanvasItem c, float x, float y)
    {
        R(c, x - 4, y, 9, 2, Contorno);
        R(c, x - 3, y, 7, 1.5f, Madeira);
        R(c, x, y + 2, 1, 2, Contorno);

        // Bojo octogonal/arredondado da lanterna
        Polygon(c, Contorno,
            new(x - 3, y + 4), new(x + 4, y + 4), new(x + 5, y + 7),
            new(x + 5, y + 11), new(x + 4, y + 14), new(x - 3, y + 14),
            new(x - 4, y + 11), new(x - 4, y + 7));
        Polygon(c, LanternRim,
            new(x - 2, y + 5), new(x + 3, y + 5), new(x + 4, y + 7),
            new(x + 4, y + 11), new(x + 3, y + 13), new(x - 2, y + 13),
            new(x - 3, y + 11), new(x - 3, y + 7));
        Polygon(c, Lanterna,
            new(x - 1.5f, y + 5.5f), new(x + 2.5f, y + 5.5f), new(x + 3, y + 9),
            new(x + 2.5f, y + 12.5f), new(x - 1.5f, y + 12.5f), new(x - 2, y + 9));
        R(c, x - 0.5f, y + 6.5f, 2, 5, LanternaClara);
    }
}