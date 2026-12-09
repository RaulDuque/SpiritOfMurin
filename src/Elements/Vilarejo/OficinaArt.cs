using Godot;
using static SpiritOfMurin.Elements.VilarejoArt;

namespace SpiritOfMurin.Elements;

public static class OficinaArt
{
    public static void Oficina(CanvasItem c, float x, float y)
    {
        Color soot = new("#362f27");
        Color stone = new("#7a6a55");
        Color mortar = new("#4a3f32");
        Color iron = new("#595e63");

        // Sombra projetada e piso de pedra da oficina
        R(c, x - 2, y + 58, 96, 9, SombraForte);
        R(c, x - 5, y + 55, 94, 8, Contorno);
        R(c, x - 4, y + 56, 92, 5, Pedra);
        R(c, x - 4, y + 60, 92, 2, Parede2);

        // Fundo interno escurecido pela fuligem e parede de pedra
        R(c, x, y + 21, 84, 35, Contorno);
        R(c, x + 2, y + 23, 80, 32, soot);

        for (int row = 0; row < 5; row++)
        for (int col = 0; col < 8; col++)
        {
            float sx = x + 6 + col * 9 + (row % 2) * 2;
            float sy = y + 25 + row * 6;
            float shade = ((row * 5 + col * 3) % 6) * 0.045f;
            R(c, sx, sy, 8, 5, stone.Darkened(shade));
            R(c, sx + 1, sy + 1, 5, 1, stone.Lightened(0.20f).Darkened(shade));
        }
        R(c, x + 5, y + 52, 74, 4, mortar);

        // Suporte de ferramentas e bancada interna à direita do forno
        R(c, x + 46, y + 28, 26, 3, Contorno);
        R(c, x + 47, y + 28, 24, 1, Tabua);
        for (int i = 0; i < 3; i++)
        {
            float tool = x + 50 + i * 7;
            c.DrawLine(new Vector2(tool, y + 30), new Vector2(tool + i - 1, y + 43), Contorno, 2);
            R(c, tool - 2, y + 30, 5, 3, iron);
            R(c, tool - 1, y + 30, 3, 1, FerroClaro);
        }
        R(c, x + 44, y + 45, 29, 5, Contorno);
        R(c, x + 45, y + 45, 27, 2, Tabua);
        R(c, x + 47, y + 49, 3, 6, MadeiraEscura);
        R(c, x + 68, y + 49, 3, 6, MadeiraEscura);

        // Barril aberto interno à esquerda
        BarrilArt.Barril(c, x + 6, y + 39, open: true);

        // Pilares frontais robustos apoiando a viga do beiral
        foreach (int post in new[] { -3, 78 })
        {
            R(c, x + post, y + 20, 9, 39, Contorno);
            R(c, x + post + 1, y + 21, 7, 37, MadeiraEscura);
            R(c, x + post + 2, y + 22, 4, 35, Madeira);
            R(c, x + post + 3, y + 24, 1, 31, Tabua);
            R(c, x + post - 1, y + 55, 11, 5, Contorno);
            R(c, x + post, y + 56, 9, 3, Pedra);
        }

        // Mãos-francesas de madeira nos cantos superiores
        c.DrawLine(new Vector2(x + 4, y + 38), new Vector2(x + 19, y + 22), Contorno, 5);
        c.DrawLine(new Vector2(x + 4, y + 38), new Vector2(x + 19, y + 22), Madeira, 3);
        c.DrawLine(new Vector2(x + 80, y + 38), new Vector2(x + 65, y + 22), Contorno, 5);
        c.DrawLine(new Vector2(x + 80, y + 38), new Vector2(x + 65, y + 22), Madeira, 3);

        // Viga horizontal principal acoplada ao telhado (sem vão flutuante)
        R(c, x - 8, y + 17, 100, 7, Contorno);
        R(c, x - 7, y + 18, 98, 4, MadeiraEscura);
        R(c, x - 6, y + 19, 96, 2, TabuaEscura);

        // Lanterna vermelha pendurada no pilar direito (como na referência)
        R(c, x + 82, y + 24, 6, 10, Contorno);
        R(c, x + 83, y + 25, 4, 8, LanternaClara);
        R(c, x + 84, y + 26, 2, 4, FogoClaro);

        // Barris externos encostados na lateral direita da oficina
        BarrilArt.Barril(c, x + 90, y + 33, open: false);
        BarrilArt.Barril(c, x + 91, y + 45, open: false);

        // Telhado Murim encostado diretamente sobre a viga principal
        TelhadoMurimArt.TelhadoMurim(c, x - 14, y - 14, 112, 34, true);
    }
}