using System.Collections.Generic;
using Godot;

namespace SpiritOfMurin.Elements;

internal sealed class BosqueCamada
{
    internal readonly int Movimento;
    internal readonly int Altura;
    internal readonly int Topo;
    internal readonly (int X, int Y, int Largura, int Cor)[] Faixas;

    internal BosqueCamada(int x, int y, int movimento, params string[] linhas)
    {
        Movimento = movimento;
        Altura = linhas.Length;
        Topo = y;
        const string pigmentos = "obwcrdmhlfeg";
        var faixas = new List<(int, int, int, int)>();
        for (int i = 0; i < linhas.Length; i++)
        {
            string linha = linhas[i];
            for (int inicio = 0; inicio < linha.Length;)
            {
                char cor = linha[inicio];
                int fim = inicio + 1;
                while (fim < linha.Length && linha[fim] == cor) fim++;
                if (cor != '.') faixas.Add((x + inicio, y + i, fim - inicio, pigmentos.IndexOf(cor)));
                inicio = fim;
            }
        }
        Faixas = faixas.ToArray();
    }
}

public abstract class ArvoreDoBosqueArt : ElementArt
{
    internal abstract BosqueCamada[] Camadas { get; }
    internal abstract Color[] Cores { get; }
    protected abstract int Raio { get; }
    protected abstract int Altura { get; }
    protected abstract bool Salgueiro { get; }

    public override void Draw(CanvasItem c, ElementDef? def, in ElementPose p)
    {
        int hv = Hv(p.Variation) & int.MaxValue;
        bool salgueiro = Salgueiro;
        int pe = -3;
        int raio = p.State == ElementState.Depleted ? 8 : Raio * 2 / 3;
        Fill(c, -raio, pe - 2, raio * 2, 4, Shadow);
        if (p.State == ElementState.Depleted || p.State == ElementState.Falling)
        {
            Toco(c, pe);
            if (p.State == ElementState.Depleted) return;
        }
        bool caindo = p.State == ElementState.Falling;
        if (caindo)
        {
            c.DrawSetTransform(new Vector2(0, pe), p.FallSide * Mathf.Min(1, p.FallT * p.FallT) * 1.5f);
            pe = 0;
        }

        var pal = Cores;
        Color mid = pal[6], claro = pal[7], escuro = pal[5];
        if (salgueiro && def != null)
        {
            mid = def.LookC("crown", mid.ToHtml(false).Insert(0, "#"));
            claro = def.LookC("crown_light", claro.ToHtml(false).Insert(0, "#"));
            escuro = def.LookC("crown_dark", escuro.ToHtml(false).Insert(0, "#"));
        }
        int extra = salgueiro ? 0 : Mathf.Clamp((int)((hv % 5) * (def?.LookF("trunk_extra", 0) ?? 0) / 4), 0, 8);
        float inclinacao = salgueiro ? 0 : (hv / 7 % 3 - 1) * (def?.LookF("lean", 0) ?? 0);
        float comprimento = salgueiro ? Mathf.Clamp((def?.LookF("strand_length", 18) ?? 18) / 18f, 0.5f, 1.6f) : 1;
        float vento = Mathf.Clamp(p.Wind, -1.5f, 2.5f);
        int camada = 0;
        foreach (var parte in Camadas)
        {
            float impulso = Mathf.Sin(p.Time * 1.35f + hv % 37 + camada * 0.8f) * 0.85f + vento;
            int anterior = int.MinValue, dx = 0, dy = 0, h = 1;
            foreach (var faixa in parte.Faixas)
            {
                if (anterior != faixa.Y)
                {
                    anterior = faixa.Y;
                    float t = (faixa.Y - parte.Topo) / (float)Mathf.Max(1, parte.Altura - 1);
                    float altura = -faixa.Y / (float)Altura;
                    dx = Mathf.RoundToInt(inclinacao * altura + (parte.Movimento == 1 ? impulso * t * t * 2 : parte.Movimento == 2 ? impulso * altura : 0));
                    int linha = Linha(faixa.Y, parte, extra, comprimento, Altura);
                    int seguinte = Linha(faixa.Y + 1, parte, extra, comprimento, Altura);
                    dy = pe + linha;
                    h = seguinte - linha;
                }
                if (h <= 0) continue;
                Color tinta = faixa.Cor switch { 5 => escuro, 6 => mid, 7 => claro, _ => pal[faixa.Cor] };
                Fill(c, faixa.X + dx, dy, faixa.Largura, h, tinta);
            }
            camada++;
        }
        if (caindo) { c.DrawSetTransform(Vector2.Zero); return; }
        int cortes = Mathf.Clamp(Mathf.CeilToInt(p.Progress * 4), 0, 4);
        for (int i = 0; i < cortes; i++)
        {
            Fill(c, -2, pe - 3 - 2 * i, 3, 2, pal[4]);
            Fill(c, -2, pe - 3 - 2 * i, 2, 1, pal[3]);
        }
        if (p.Flash > 0) Fill(c, -3, pe - 10, 6, 10, new Color(1, 1, 1, 0.5f * p.Flash));
    }

    private static int Linha(int y, BosqueCamada parte, int extra, float comprimento, int altura)
    {
        int alongamento = parte.Movimento == 1 ? Mathf.RoundToInt(Mathf.Max(0, y - parte.Topo - parte.Altura / 2) * (comprimento - 1)) : 0;
        return y + alongamento + Mathf.RoundToInt(y * extra / (float)altura);
    }

    private void Toco(CanvasItem c, int pe)
    {
        var pal = Cores;
        int r = 3 + Altura / 24;
        Fill(c, -r, pe - 5, 2 * r, 6, pal[0]);
        Fill(c, 1-r, pe - 4, 2 * r-2, 4, pal[1]);
        Fill(c, 1-r, pe - 5, 2 * r-2, 2, pal[3]);
        Fill(c, -2, pe - 5, 3, 1, pal[2]);
    }
}
