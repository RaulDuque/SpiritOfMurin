using Godot;
using static SpiritOfMurin.Elements.VilarejoArt;

namespace SpiritOfMurin.Elements;

public static class OficinaArt
{
    public static void Oficina(CanvasItem c, float x, float y)
    {
        Color soot = new("#433b31");
        Color stone = new("#83725b");
        Color mortar = new("#514638");
        Color iron = new("#595e63");
        R(c, x + 1, y + 58, 94, 9, SombraForte);
        R(c, x - 4, y + 56, 91, 7, Contorno);
        R(c, x - 3, y + 56, 89, 3, Pedra);
        R(c, x + 1, y + 25, 82, 31, soot);

        // The soot-darkened recess keeps the working furnace and the apron
        // well separated when the whole village fits on screen.
        for (int row = 0; row < 5; row++)
        for (int col = 0; col < 8; col++)
        {
            float sx = x + 5 + col * 9 + (row % 2) * 2;
            float sy = y + 26 + row * 6;
            float shade = ((row * 5 + col * 3) % 6) * 0.041f;
            R(c, sx, sy, 8, 5, stone.Darkened(shade));
            R(c, sx + 1, sy + 1, 5, 1, stone.Lightened(0.21f).Darkened(shade));
        }
        R(c, x + 5, y + 53, 73, 4, mortar);

        foreach (int post in new[] { -3, 76 })
        {
            R(c, x + post, y + 22, 8, 38, Contorno);
            R(c, x + post + 1, y + 23, 5, 36, Madeira);
            R(c, x + post + 2, y + 25, 1, 30, Tabua);
            R(c, x + post - 1, y + 55, 10, 6, mortar);
            R(c, x + post, y + 55, 7, 2, Pedra);
        }
        c.DrawLine(new Vector2(x + 2, y + 41), new Vector2(x + 18, y + 23), MadeiraEscura, 4);
        c.DrawLine(new Vector2(x + 79, y + 41), new Vector2(x + 65, y + 23), MadeiraEscura, 4);
        c.DrawLine(new Vector2(x + 4, y + 34), new Vector2(x + 12, y + 25), Tabua, 1);
        c.DrawLine(new Vector2(x + 77, y + 34), new Vector2(x + 69, y + 25), Tabua, 1);

        R(c, x + 49, y + 30, 22, 3, Contorno);
        R(c, x + 50, y + 30, 20, 1, Tabua);
        for (int i = 0; i < 3; i++)
        {
            float tool = x + 52 + i * 7;
            c.DrawLine(new Vector2(tool, y + 32), new Vector2(tool + i - 1, y + 45), Contorno, 2);
            R(c, tool - 2, y + 32, 5, 3, iron);
            R(c, tool - 1, y + 32, 3, 1, FerroClaro);
        }
        R(c, x + 46, y + 47, 26, 5, Contorno);
        R(c, x + 47, y + 47, 23, 2, Tabua);
        R(c, x + 48, y + 51, 3, 5, MadeiraEscura);
        R(c, x + 67, y + 51, 3, 5, MadeiraEscura);
        BarrilArt.Barril(c, x + 7, y + 38, open: true);

        R(c, x - 8, y + 16, 100, 8, Contorno);
        R(c, x - 6, y + 19, 96, 3, TabuaEscura);
        TelhadoMurimArt.TelhadoMurim(c, x - 14, y - 16, 112, 34, true);
    }
}
