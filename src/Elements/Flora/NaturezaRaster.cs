using System.Collections.Generic;
using Godot;

namespace SpiritOfMurin.Elements;

/// <summary>
/// Um sprite da natureza já recortado: só a área não transparente, com o ponto de apoio (o pé) na base.
/// Guarda a transparência para posicionar rachaduras e brilhos só sobre a pedra, a árvore ou o cristal.
/// </summary>
internal sealed class NaturezaSprite
{
    internal Texture2D Textura = null!;
    /// <summary>Largura e altura do recorte, em px.</summary>
    internal int L, A;
    /// <summary>Coluna do recorte que fica sobre o pé do elemento (a origem x).</summary>
    internal int AncoraX;
    internal byte[] Alfa = System.Array.Empty<byte>();
    internal Image? Recorte;
    private Texture2D? _clarao, _tronco;

    // Máscara compartilhada pelo recorte. Mantém a raiz e a madeira da parte baixa.
    internal Texture2D Tronco()
    {
        if (_tronco != null) return _tronco;
        using var img = Image.CreateEmpty(L, A, false, Image.Format.Rgba8);
        img.Fill(Colors.Transparent);
        if (Recorte != null)
            for (int y = A / 2; y < A; y++)
                for (int x = 0; x < L; x++)
                {
                    if (!Opaco(x, y)) continue;
                    Color cor = Recorte.GetPixel(x, y);
                    if (y >= A - 5 || (Mathf.Abs(x - AncoraX) <= L / 6 && cor.R > cor.G * 1.06f))
                        img.SetPixel(x, y, cor);
                }
        return _tronco = ImageTexture.CreateFromImage(img);
    }

    internal bool Opaco(int x, int y) => x >= 0 && x < L && y >= 0 && y < A && Alfa[y * L + x] > 0;

    /// <summary>A mesma imagem puxada para o branco: serve de clarão quando o elemento leva um golpe (feito só na primeira vez).</summary>
    internal Texture2D Clarao()
    {
        if (_clarao != null) return _clarao;
        if (Recorte == null) return _clarao = Textura;
        using var img = new Image();
        img.CopyFrom(Recorte);
        for (int y = 0; y < A; y++)
            for (int x = 0; x < L; x++)
            {
                if (!Opaco(x, y)) continue;
                var cor = img.GetPixel(x, y);
                img.SetPixel(x, y, new Color(cor.Lerp(Colors.White, 0.7f), cor.A));
            }
        return _clarao = ImageTexture.CreateFromImage(img);
    }
}

/// <summary>
/// Os sprites PNG da natureza da Planície (<c>assets/art/natureza/{arvores,arbustos,rochas,cristais}</c>, sem sombra pintada:
/// a sombra no chão é do <c>PlainsShadows</c>). Carrega cada PNG uma vez e guarda o recorte; funciona sem o <c>.import</c>
/// (lê o arquivo direto quando o Godot ainda não importou). O balanço, a queda e o curvar dos arbustos são só transformações
/// simples do desenho (rotação em volta do pé e escala), sem animação própria.
/// </summary>
internal static class NaturezaRaster
{
    private const string Raiz = "res://assets/art/natureza/";
    private static readonly Dictionary<(string, string, bool), NaturezaSprite?> Cache = new();
    private static readonly string[] NomesRocha = MontarRochas();
    private static readonly Color CorRachadura = new("#24231f"), CorReserva = new("#5d5b51"), CorTinta = new("#16140f");

    private static string[] MontarRochas()
    {
        var nomes = new string[9 * 6];
        for (int f = 1; f <= 8; f++) for (int t = 1; t <= 5; t++) nomes[f * 6 + t] = "rock" + f + "_" + t;
        return nomes;
    }

    /// <summary>O nome do sprite de pedra da família <paramref name="familia"/> (1 a 8) e do tamanho <paramref name="tamanho"/> (1 grande a 5 minúsculo), sem criar texto novo a cada desenho.</summary>
    internal static string Rocha(int familia, int tamanho) => NomesRocha[familia * 6 + tamanho];

    /// <summary>Árvores: o sprite escolhido por índice dentro de um grupo (o índice dá a volta).</summary>
    /// <remarks>Sprint 3 (A, curadoria): as árvores verdes da planície (a Conifera não leva o christmas_tree3, um pinheiro jovem de 32 px, para não ter o tamanho diferente da colisão e da sombra do pinheiro grande). <see cref="Neve"/> é só para um futuro bioma de neve: nenhum elemento da planície a usa.</remarks>
    internal static readonly string[] Conifera = { "christmas_tree1", "christmas_tree2" };
    internal static readonly string[] Neve = { "snow_christmas_tree1", "snow_christmas_tree2" };
    internal static readonly string[] Musgo = { "moss_tree1", "moss_tree2" };
    internal static readonly string[] Folhosa = { "tree1", "tree2", "tree1", "tree3" };

    internal static NaturezaSprite? Arvore(string[] grupo, int indice) => Obter("arvores", grupo[Mathf.PosMod(indice, grupo.Length)], true);

    /// <summary>Carrega (uma vez) o sprite <c>pasta/nome.png</c>. <paramref name="pelaBase"/>: o apoio é o meio da linha mais baixa (tronco), não o meio do recorte.</summary>
    internal static NaturezaSprite? Obter(string pasta, string nome, bool pelaBase = false)
    {
        if (Cache.TryGetValue((pasta, nome, pelaBase), out var pronto)) return pronto;
        return Cache[(pasta, nome, pelaBase)] = Carregar(Raiz + pasta + "/" + nome + ".png", pelaBase);
    }

    private static NaturezaSprite? Carregar(string caminho, bool pelaBase)
    {
        using var importada = ResourceLoader.Exists(caminho, "Texture2D") ? GD.Load<Texture2D>(caminho)?.GetImage() : null;
        bool pronta = importada != null && !importada.IsEmpty()
            && (!importada.IsCompressed() || importada.Decompress() == Error.Ok);
        // No pacote exportado pode existir apenas a textura importada.
        using var original = !pronta && FileAccess.FileExists(caminho) ? Image.LoadFromFile(caminho) : null;
        var img = pronta ? importada : original;
        if (img == null || img.IsEmpty()) return null;
        img.Convert(Image.Format.Rgba8);
        Rect2I usado = img.GetUsedRect();
        if (usado.Size.X <= 0 || usado.Size.Y <= 0) return null;
        var corte = img.GetRegion(usado);
        int l = corte.GetWidth(), a = corte.GetHeight();
        var dados = corte.GetData();
        var alfa = new byte[l * a];
        for (int i = 0; i < alfa.Length; i++) alfa[i] = dados[i * 4 + 3];
        int ancora = l / 2;
        if (pelaBase)
        {
            int x0 = int.MaxValue, x1 = -1;
            for (int x = 0; x < l; x++)
                if (alfa[(a - 1) * l + x] > 0) { if (x < x0) x0 = x; x1 = x; }
            if (x1 >= 0) ancora = (x0 + x1 + 1) / 2;
        }
        return new NaturezaSprite { Textura = ImageTexture.CreateFromImage(corte), L = l, A = a, AncoraX = ancora, Alfa = alfa, Recorte = corte };
    }

    /// <summary>
    /// Desenha o sprite com o pé em (<paramref name="x"/>, <paramref name="pe"/>). <paramref name="rot"/> (rad, horário) e a escala
    /// giram/esticam em volta do pé; <paramref name="clarao"/> (0 a 1) é o brilho de um golpe. Deixa a transformação do desenho zerada.
    /// </summary>
    internal static void Desenhar(CanvasItem c, NaturezaSprite s, float x, float pe, float rot = 0, float escX = 1, float escY = 1, float clarao = 0)
    {
        var area = new Rect2(-s.AncoraX, -s.A, s.L, s.A);
        c.DrawSetTransform(new Vector2(x, pe), rot, new Vector2(escX, escY));
        c.DrawTextureRect(s.Textura, area, false);
        if (clarao > 0) c.DrawTextureRect(s.Clarao(), area, false, new Color(1, 1, 1, Mathf.Clamp(clarao, 0, 1) * 0.7f));
        c.DrawSetTransform(Vector2.Zero);
    }

    /// <summary>
    /// A árvore em pé balança com o vento (a copa anda de 0 a 2 px, em passos inteiros, como as árvores de antes);
    /// caindo, gira em volta do pé cada vez mais rápido até a copa bater no chão.
    /// </summary>
    internal static void Arvore(CanvasItem c, NaturezaSprite s, in ElementPose p, int hv, float pe, float balanco = 1, VisibilidadeCopa? visibilidade = null)
    {
        if (p.State == ElementState.Falling)
        {
            Desenhar(c, s, 0, pe, p.FallSide * Mathf.Min(1, p.FallT * p.FallT) * 1.5f);
            return;
        }
        float desloca = Mathf.Round((Mathf.Sin(p.Time * 1.2f + hv) * 0.6f + Mathf.Clamp(p.Wind, -1.5f, 2.5f)) * balanco);
        var copa = visibilidade ?? (c as WorldElement)?.Copa ?? (c as SpiritOfMurin.World.Obstacle)?.Copa;
        if (copa != null && c is Node2D arvore)
        {
            if (copa.SobreHeroi(arvore, out var local))
            {
                int x = Mathf.RoundToInt(local.X - desloca) + s.AncoraX;
                int y = Mathf.RoundToInt(local.Y - pe) + s.A;
                for (int j = 8; j <= 48 && copa.Cobertura == 0; j += 4)
                    if (s.Opaco(x, y - j) || s.Opaco(x - 6, y - j) || s.Opaco(x + 6, y - j))
                        copa.Cobertura = 2;
            }
            if (copa.AlfaCopa < 1)
            {
                var area = new Rect2(-s.AncoraX, -s.A, s.L, s.A);
                c.DrawSetTransform(new Vector2(0, pe), desloca / s.A);
                c.DrawTextureRect(s.Tronco(), area, false);
                c.DrawTextureRect(s.Textura, area, false, new Color(1, 1, 1, copa.AlfaCopa));
                if (p.Flash > 0) c.DrawTextureRect(s.Clarao(), area, false, new Color(1, 1, 1, p.Flash * .3f));
                c.DrawSetTransform(Vector2.Zero);
                return;
            }
        }
        Desenhar(c, s, 0, pe, desloca / s.A, clarao: p.Flash);
    }

    /// <summary>Um placeholder discreto para o caso de faltar o PNG (o elemento nunca some).</summary>
    internal static void Reserva(CanvasItem c, float pe, float largura, float altura)
    {
        c.DrawRect(new Rect2(Mathf.Round(-largura / 2), Mathf.Round(pe - altura), largura, altura), CorReserva);
        c.DrawRect(new Rect2(Mathf.Round(-largura / 2), Mathf.Round(pe - altura), largura, 1), CorTinta);
    }

    /// <summary>As rachaduras da picareta (e do machado nas pedras): linhas de 1 px que só aparecem sobre a pedra, mais longas com o trabalho feito.</summary>
    internal static void Rachaduras(CanvasItem c, NaturezaSprite s, float pe, float progresso, int hv)
    {
        float prog = Mathf.Clamp(progresso, 0, 1);
        int n = Mathf.CeilToInt(prog * 4);
        var cor = CorRachadura;
        for (int k = 0; k < n; k++)
        {
            int x = s.L * (k switch { 0 => 5, 1 => 3, 2 => 7, _ => 4 }) / 10 + hv % 3 - 1, y = s.A / 5;
            int tam = 3 + (int)(prog * s.A * 0.5f);
            for (int j = 0; j < tam; j++, y++)
            {
                if (s.Opaco(x, y)) c.DrawRect(new Rect2(x - s.AncoraX, pe - s.A + y, 1, 1), cor);
                if (j % 3 == 2) x += (j / 3 + k + hv) % 3 - 1;
            }
        }
    }

    /// <summary>Faíscas brancas que piscam sobre o sprite: o sinal de uma pedra ou jazida que pode ser minerada.</summary>
    internal static void Brilho(CanvasItem c, NaturezaSprite s, float pe, int hv, float tempo)
    {
        for (int k = 0; k < 3; k++)
        {
            int x = (hv * 7 + k * 13) % s.L, y = s.A / 4 + (hv * 5 + k * 11) % Mathf.Max(1, s.A / 2);
            if (s.Opaco(x, y) && Mathf.Sin(tempo * 2.2f + k * 2.1f + hv) > 0.72f)
                c.DrawRect(new Rect2(x - s.AncoraX, pe - s.A + y, 1, 1), Colors.White);
        }
    }

    /// <summary>
    /// O que sobra de uma pedra ou cristal quebrado: lascas dos sprites pequenos (<paramref name="miudo"/>, <paramref name="minusculo"/>) no chão,
    /// espalhando-se com <paramref name="espalhar"/> (0 a 1) enquanto quebra.
    /// </summary>
    internal static void Entulho(CanvasItem c, string pasta, string miudo, string minusculo, int hv, float espalhar, float pe)
    {
        float e = Mathf.Clamp(espalhar, 0, 1);
        var a = Obter(pasta, miudo);
        var b = Obter(pasta, minusculo) ?? a;
        if (a == null || b == null) return;
        for (int i = 0; i < 4; i++)
        {
            var s = i % 2 == 0 ? a : b;
            float x = Mathf.Round((i - 1.5f) * (5 + e * 7));
            Desenhar(c, s, x, pe + 1 + (hv + i * 3) % 3 - 1);
        }
    }
}
