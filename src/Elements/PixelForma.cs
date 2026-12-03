using System.Collections.Generic;
using Godot;

namespace SpiritOfMurin.Elements;

// Origem nos pés. Os intervalos de mesma cor são preparados uma vez por desenho.
internal sealed class PixelForma
{
    private readonly (int X, int Y, int W, int Cor)[] linhas;
    private readonly string[] mapa;
    private readonly int esquerda;
    public int Topo { get; }
    public int Largura { get; }

    public PixelForma(int x, int y, params string[] rows)
    {
        esquerda = x;
        Topo = y;
        mapa = rows;
        var intervalos = new List<(int, int, int, int)>();
        foreach (var row in rows) Largura = Mathf.Max(Largura, row.Length);
        for (int j = 0; j < rows.Length; j++)
        {
            string row = rows[j];
            for (int a = 0; a < row.Length;)
            {
                int b = a + 1;
                while (b < row.Length && row[b] == row[a]) b++;
                if (row[a] != '.') intervalos.Add((x + a, y + j, b-a, row[a]-'a'));
                a = b;
            }
        }
        linhas = intervalos.ToArray();
    }

    public bool Contem(int x, int y)
    {
        int j = y - Topo, i = x - esquerda;
        return j >= 0 && j < mapa.Length && i >= 0 && i < mapa[j].Length && mapa[j][i] != '.';
    }

    public void Pintar(CanvasItem c, Color[] pal, int lado = 1, float dx = 0, float dy = 0,
        float sx = 1, float sy = 1, float passo = 0, bool bravo = false, float flash = 0, float corte = float.MaxValue)
    {
        dy = Mathf.Round(dy); // snap the origin once so adjacent rows share a pixel boundary
        foreach (var (x,y,w,cor) in linhas)
        {
            float a = Mathf.Round(x*sx), b = Mathf.Round((x+w)*sx);
            float cima = Mathf.Round(y*sy), baixo = Mathf.Round((y+1)*sy);
            // T08h: corte = a linha (local, já com dy) abaixo da qual nada é desenhado (o pato na água)
            if (dy + cima >= corte) continue;
            if (dy + baixo > corte) baixo = corte - dy;
            if (b <= a || baixo <= cima) continue;
            float deslocamento = x < 0 ? passo : -passo;
            Color tinta = bravo && cor == 7 ? JavaliArt.EyeAngry : pal[cor];
            if (flash > 0) tinta = tinta.Lerp(Colors.White, Mathf.Clamp(flash, 0, 1));
            c.DrawRect(new Rect2(Mathf.Round(dx + deslocamento) + (lado > 0 ? a : -b), dy + cima, b-a, baixo-cima), tinta);
        }
    }
}
