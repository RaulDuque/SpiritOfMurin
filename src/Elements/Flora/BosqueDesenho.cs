using System.Collections.Generic;
using Godot;

namespace SpiritOfMurin.Elements;

internal sealed class VisibilidadeCopa
{
    private readonly Node2D? _ator;
    internal VisibilidadeCopa(Node2D? ator) => _ator = ator;
    internal int Cobertura;
    internal float AlfaCopa = 1, AlfaFios = 1;

    internal void Atualizar(float dt)
    {
        AlfaCopa = Mathf.MoveToward(AlfaCopa, (Cobertura & 2) != 0 ? 0.43f : 1, dt * 3);
        AlfaFios = Mathf.MoveToward(AlfaFios, (Cobertura & 1) != 0 ? 0.43f : 1, dt * 3);
    }

    internal bool SobreHeroi(Node2D arvore, out Vector2 local)
    {
        local = default;
        if (_ator == null || !GodotObject.IsInstanceValid(_ator) || !_ator.IsInsideTree()
            || _ator.GetParent() != arvore.GetParent() || !_ator.IsVisibleInTree()) return false;
        local = arvore.ToLocal(_ator.GlobalPosition);
        return local.Y <= 0 && local.Y > -190 && Mathf.Abs(local.X) < 90;
    }
}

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
    // Ganho contínuo entre a brisa de base e o pico da rajada.
    internal static float Flexao(float vento, float ganho)
        => vento * Mathf.Lerp(1, ganho, Mathf.SmoothStep(0.25f, 0.75f, Mathf.Abs(vento)));

    private readonly record struct Chave(BosqueCamada[] Camadas, Color[] Paleta, Color Escuro, Color Mid, Color Claro, int Extra, float Comprimento, int Altura);

    private sealed class Pronta
    {
        public ImageTexture? Textura;
        public byte[] Mascara = System.Array.Empty<byte>();

        public bool Encobre(Vector2 pe, int inicio, int fim)
        {
            int x = Mathf.RoundToInt(pe.X), y = Mathf.RoundToInt(pe.Y);
            int a = Mathf.Max(0, x - 6), b = Mathf.Min(Largura, x + 7);
            for (int v = Mathf.Max(inicio, y - 47); v < Mathf.Min(fim, y - 8); v++)
                for (int u = a; u < b; u++)
                    if (Mascara[v * Largura + u] != 0) return true;
            return false;
        }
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
        int alturaArvore, float inclinacao, int pe, int hv, float tempo, float ventoClima, float balanco, float tremor, VisibilidadeCopa? copa = null)
    {
        var chave = new Chave(camadas, pal, escuro, mid, claro, extra, comprimento, alturaArvore);
        if (!_prontas.TryGetValue(chave, out var prontas)) _prontas[chave] = prontas = Preparar(camadas, pal, escuro, mid, claro, extra, comprimento, alturaArvore);
        var elemento = c as WorldElement;
        Vector2 heroi = default;
        if (elemento?.State == ElementState.Standing) copa = elemento.Copa;
        bool perto = copa != null && c is Node2D arvore && copa.SobreHeroi(arvore, out heroi);
        if (perto && elemento is { Silhueta: >= 0 })
            heroi = (heroi + new Vector2(0,3)) / new Vector2(elemento.LarguraTronco,elemento.EscalaArvore) - new Vector2(0,3);
        float atraso = 0.32f + hv % 9 * 0.02f;
        float tardio = ventoClima;
        float fase = hv % 37;
        for (int camada = 0; camada < prontas.Length; camada++)
        {
            var pr = prontas[camada];
            if (pr.Textura == null) continue;
            if (pr.Movimento == 0 && inclinacao == 0)
            {
                c.DrawTexture(pr.Textura, new Vector2(pr.X0, pe + pr.Y0));
                continue;
            }
            float brisa = Mathf.Sin(tempo * VelocidadeBalanco + fase + camada * 0.8f) * balanco * 0.28f;
            float impulso = brisa + Flexao(ventoClima, 2.45f) * Mathf.Sqrt(elemento?.EscalaArvore ?? 1);
            if (pr.Movimento == 1 && elemento != null)
                tardio = Plains.Wind.At(elemento.GlobalPosition, atraso) * Plains.Wind.Dir.X;
            float ponta = brisa * 0.5f + Flexao(tardio, 2.95f);
            float alfa = copa == null ? 1 : pr.Movimento switch { 1 => copa.AlfaFios, 2 => copa.AlfaCopa, _ => 1 };
            var cor = new Color(1, 1, 1, alfa);
            int i = 0, n = pr.Linhas.Length;
            while (i < n)
            {
                int dx = Deslocamento(pr, pr.Linhas[i].Fonte, impulso, ponta, inclinacao, alturaArvore, tempo, fase, tremor);
                int inicio = pr.Linhas[i].Destino, fim = inicio + pr.Linhas[i].Altura;
                int j = i + 1;
                while (j < n && pr.Linhas[j].Destino == fim && Deslocamento(pr, pr.Linhas[j].Fonte, impulso, ponta, inclinacao, alturaArvore, tempo, fase, tremor) == dx)
                {
                    fim += pr.Linhas[j].Altura;
                    j++;
                }
                if (perto && pr.Movimento != 0 && (copa!.Cobertura & pr.Movimento) == 0
                    && pr.Encobre(heroi - new Vector2(pr.X0 + dx, pe + pr.Y0), inicio, fim))
                    copa.Cobertura |= pr.Movimento;
                c.DrawTextureRectRegion(pr.Textura, new Rect2(pr.X0 + dx, pe + pr.Y0 + inicio, pr.Largura, fim - inicio), new Rect2(0, inicio, pr.Largura, fim - inicio), cor);
                i = j;
            }
        }
    }

    // quanto o vento (e a inclinação do tronco) desloca uma linha do modelo
    private static int Deslocamento(Pronta pr, int y, float impulso, float ponta, float inclinacao, int alturaArvore, float tempo, float fase, float tremor)
    {
        float t = (y - pr.Topo) / (float)Mathf.Max(1, pr.AlturaParte - 1);
        float altura = -y / (float)alturaArvore;
        float onda = Mathf.Sin(tempo * VelocidadeTremor - y * OndaTremor * 0.4f + fase) * tremor * 0.38f;
        float vento = pr.Movimento switch
        {
            1 => Mathf.Clamp(Mathf.Lerp(impulso * altura, ponta * 2, t * t) + onda * t, -6, 6),        // fios que pendem: soltos embaixo
            2 => Mathf.Clamp((impulso + onda) * altura, -3, 3), // copa: mais no alto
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
            if (parte.Movimento != 0) pr.Mascara = new byte[(x1 - x0) * (y1 - y0)];
            var porLinha = new Dictionary<int, (int Inicio, int Altura)>();
            foreach (var l in linhas) porLinha[l.Fonte] = (l.Inicio, l.Altura);
            foreach (var f in parte.Faixas)
            {
                if (!porLinha.TryGetValue(f.Y, out var l)) continue;
                Color tinta = f.Cor switch { 5 => escuro, 6 => mid, 7 => claro, _ => pal[f.Cor] };
                if (parte.Movimento != 0 && tinta.A > 0)
                    for (int r = 0; r < l.Altura; r++)
                        System.Array.Fill(pr.Mascara, (byte)1, (l.Inicio - y0 + r) * (x1 - x0) + f.X - x0, f.Largura);
                img.FillRect(new Rect2I(f.X - x0, l.Inicio - y0, f.Largura, l.Altura), tinta);
            }
            pr.Textura = ImageTexture.CreateFromImage(img);
            pr.X0 = x0; pr.Y0 = y0; pr.Largura = x1 - x0;
            pr.Linhas = linhas.ConvertAll(l => (l.Fonte, l.Inicio - y0, l.Altura)).ToArray();
        }
        return saida;
    }
}
