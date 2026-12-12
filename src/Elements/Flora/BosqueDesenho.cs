using System.Collections.Generic;
using Godot;

namespace SpiritOfMurin.Elements;

/// <summary>
/// Desenho compartilhado das árvores dos pacotes do criador (<see cref="ArvoreDoBosqueArt"/> e
/// <see cref="ArvoreDoBosqueDezArt"/>), com o vento (2026-12-01).
/// <para><b>Desempenho:</b> cada camada era pintada faixa por faixa a cada quadro (milhares de retângulos por árvore,
/// o lag dos bosques). Agora cada camada vira uma textura uma só vez, já com o alongamento do tronco e dos fios, e o
/// quadro só desenha tiras horizontais dela: as linhas vizinhas que o vento desloca igual vão numa tira só. O
/// resultado é pixel a pixel o mesmo desenho, com poucas dezenas de chamadas por árvore.</para>
/// <para><b>Vento:</b> um balanço lento por camada (cada árvore na sua fase), a rajada do clima da Planície e um tremor
/// que corre de cima para baixo pelas folhas e pelos fios do salgueiro. As camadas <c>Movimento = 1</c> (fios que pendem)
/// soltam mais embaixo; as <c>Movimento = 2</c> (copas) mexem mais no alto; <c>0</c> é o tronco, parado.
/// Em <c>look</c>, <c>"sway"</c> e <c>"flutter"</c> mudam a força do balanço e do tremor de cada árvore.</para>
/// </summary>
internal static class BosqueDesenho
{
    /// <summary>Força padrão do balanço lento (px no alto da copa; o dobro na ponta dos fios).</summary>
    public const float BalancoPadrao = 1.4f;
    /// <summary>Força padrão do tremor das folhas (px).</summary>
    public const float TremorPadrao = 0.7f;
    /// <summary>Velocidade do balanço e do tremor (rad/s) e quanto o tremor avança por linha (rad/px).</summary>
    public const float VelocidadeBalanco = 1.35f, VelocidadeTremor = 3.4f, OndaTremor = 0.42f;
    /// <summary>Quanto a rajada do clima empurra (multiplica o vento da Planície, já limitado entre −1,5 e 2,5).</summary>
    public const float ForcaRajada = 1.2f;

    private readonly record struct Chave(BosqueCamada[] Camadas, Color[] Paleta, Color Escuro, Color Mid, Color Claro, int Extra, float Comprimento, int Altura);

    private sealed class Pronta
    {
        public ImageTexture? Textura;
        public int X0, Y0, Largura;
        public int Movimento, Topo, AlturaParte;
        /// <summary>Por linha do modelo: a linha de origem, a primeira linha na textura e quantas linhas ocupa.</summary>
        public (int Fonte, int Destino, int Altura)[] Linhas = System.Array.Empty<(int, int, int)>();
    }

    private static readonly Dictionary<Chave, Pronta[]> _prontas = new();

    /// <summary>Quantas combinações de árvore já estão prontas em textura (conferência).</summary>
    public static int Prontas => _prontas.Count;

    /// <summary>
    /// Desenha as camadas no pé <paramref name="pe"/>, com a inclinação do tronco, o balanço e o tremor do vento.
    /// </summary>
    public static void Desenhar(CanvasItem c, BosqueCamada[] camadas, Color[] pal, Color escuro, Color mid, Color claro, int extra, float comprimento,
        int alturaArvore, float inclinacao, int pe, int hv, float tempo, float ventoClima, float balanco, float tremor)
    {
        var chave = new Chave(camadas, pal, escuro, mid, claro, extra, comprimento, alturaArvore);
        if (!_prontas.TryGetValue(chave, out var prontas)) _prontas[chave] = prontas = Preparar(camadas, pal, escuro, mid, claro, extra, comprimento, alturaArvore);
        float rajada = Mathf.Clamp(ventoClima, -1.5f, 2.5f) * ForcaRajada;
        float fase = hv % 37;
        for (int camada = 0; camada < prontas.Length; camada++)
        {
            var pr = prontas[camada];
            if (pr.Textura == null) continue;
            float impulso = Mathf.Sin(tempo * VelocidadeBalanco + fase + camada * 0.8f) * balanco + rajada;
            int i = 0, n = pr.Linhas.Length;
            while (i < n)
            {
                int dx = Deslocamento(pr, pr.Linhas[i].Fonte, impulso, inclinacao, alturaArvore, tempo, fase, tremor);
                int inicio = pr.Linhas[i].Destino, fim = inicio + pr.Linhas[i].Altura;
                int j = i + 1;
                while (j < n && pr.Linhas[j].Destino == fim && Deslocamento(pr, pr.Linhas[j].Fonte, impulso, inclinacao, alturaArvore, tempo, fase, tremor) == dx)
                {
                    fim += pr.Linhas[j].Altura;
                    j++;
                }
                c.DrawTextureRectRegion(pr.Textura, new Rect2(pr.X0 + dx, pe + pr.Y0 + inicio, pr.Largura, fim - inicio), new Rect2(0, inicio, pr.Largura, fim - inicio));
                i = j;
            }
        }
    }

    // quanto o vento (e a inclinação do tronco) desloca uma linha do modelo
    private static int Deslocamento(Pronta pr, int y, float impulso, float inclinacao, int alturaArvore, float tempo, float fase, float tremor)
    {
        float t = (y - pr.Topo) / (float)Mathf.Max(1, pr.AlturaParte - 1);
        float altura = -y / (float)alturaArvore;
        float onda = Mathf.Sin(tempo * VelocidadeTremor - y * OndaTremor + fase) * tremor;
        float vento = pr.Movimento switch
        {
            1 => impulso * t * t * 2 + onda * t,        // fios que pendem: soltos embaixo
            2 => impulso * altura + onda * altura * 0.7f, // copa: mais no alto
            _ => 0,
        };
        return Mathf.RoundToInt(inclinacao * altura + vento);
    }

    private static int Linha(int y, BosqueCamada parte, int extra, float comprimento, int altura)
    {
        int alongamento = parte.Movimento == 1 ? Mathf.RoundToInt(Mathf.Max(0, y - parte.Topo - parte.Altura / 2) * (comprimento - 1)) : 0;
        return y + alongamento + Mathf.RoundToInt(y * extra / (float)altura);
    }

    // pinta cada camada numa imagem uma vez (as mesmas faixas e o mesmo alongamento do desenho de antes)
    private static Pronta[] Preparar(BosqueCamada[] camadas, Color[] pal, Color escuro, Color mid, Color claro, int extra, float comprimento, int alturaArvore)
    {
        var saida = new Pronta[camadas.Length];
        for (int k = 0; k < camadas.Length; k++)
        {
            var parte = camadas[k];
            var pr = new Pronta { Movimento = parte.Movimento, Topo = parte.Topo, AlturaParte = parte.Altura };
            saida[k] = pr;
            if (parte.Faixas.Length == 0) continue;
            int x0 = int.MaxValue, x1 = int.MinValue, y0 = int.MaxValue, y1 = int.MinValue;
            var linhas = new List<(int Fonte, int Inicio, int Altura)>();
            int anterior = int.MinValue;
            foreach (var f in parte.Faixas)
            {
                x0 = Mathf.Min(x0, f.X); x1 = Mathf.Max(x1, f.X + f.Largura);
                if (f.Y == anterior) continue;
                anterior = f.Y;
                int a = Linha(f.Y, parte, extra, comprimento, alturaArvore), b = Linha(f.Y + 1, parte, extra, comprimento, alturaArvore);
                if (b - a <= 0) continue;
                linhas.Add((f.Y, a, b - a));
                y0 = Mathf.Min(y0, a); y1 = Mathf.Max(y1, b);
            }
            if (linhas.Count == 0 || x1 <= x0) continue;
            using var img = Image.CreateEmpty(x1 - x0, y1 - y0, false, Image.Format.Rgba8);
            var porLinha = new Dictionary<int, (int Inicio, int Altura)>();
            foreach (var l in linhas) porLinha[l.Fonte] = (l.Inicio, l.Altura);
            foreach (var f in parte.Faixas)
            {
                if (!porLinha.TryGetValue(f.Y, out var l)) continue;
                Color tinta = f.Cor switch { 5 => escuro, 6 => mid, 7 => claro, _ => pal[f.Cor] };
                img.FillRect(new Rect2I(f.X - x0, l.Inicio - y0, f.Largura, l.Altura), tinta);
            }
            pr.Textura = ImageTexture.CreateFromImage(img);
            pr.X0 = x0; pr.Y0 = y0; pr.Largura = x1 - x0;
            pr.Linhas = linhas.ConvertAll(l => (l.Fonte, l.Inicio - y0, l.Altura)).ToArray();
        }
        return saida;
    }
}
