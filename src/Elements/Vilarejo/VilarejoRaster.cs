using System.Collections.Generic;
using Godot;

namespace SpiritOfMurin.Elements;

/// <summary>
/// 2B (vilarejo): carrega os PNG do Cais (sem sombra pintada; a do chão ainda não existe para as peças do vilarejo, pois o <c>PlainsShadows</c> só projeta elementos, jogador e criaturas: backlog) e os entrega na resolução
/// em que são desenhados (640×360). Os PNG de <c>assets/art/vilarejo/</c> já vêm com a borda limpa (sem a névoa semitransparente
/// que o recorte deixava); o que não está lá cai na pasta de prova antiga. Funciona sem o <c>.import</c> (a prévia local pega um
/// PNG novo antes de o Godot importar). A redução é feita uma vez por tamanho e guardada: desenhar o sprite grande com
/// <c>nearest</c> pulava metade dos pixels e serrilhava, aqui ele é reduzido com filtro e a borda volta a ser dura (pixel art).
/// </summary>
internal static class VilarejoRaster
{
    internal const string Raiz = "res://assets/art/vilarejo/";
    internal const string Reserva = "res://assets/art/cais-prova/";

    /// <summary>Corte do alfa: abaixo disso o pixel some, daí para cima fica opaco.</summary>
    private const byte CorteAlfa = 128;

    private static readonly Dictionary<string, Texture2D> Carregadas = new();
    private static readonly Dictionary<(ulong, int, int), Texture2D> Reduzidas = new();

    // peças que o chão da vila desenha direto (sem passar pelo ajuste): entram já no tamanho de tela (largura, altura; 0 = proporcional)
    private static readonly Dictionary<string, (int Largura, int Altura)> TamanhoDireto = new()
    {
        ["praca-lajes.png"] = (166, 108),
        ["barco-v2.png"] = (36, 0),
        ["barco.png"] = (36, 0)
    };

    /// <summary>O sprite de <paramref name="arquivo"/> (ex.: "poco.png") ou null se não existir.</summary>
    public static Texture2D? Carregar(string arquivo)
    {
        if (Carregadas.TryGetValue(arquivo, out var pronta)) return pronta;
        var textura = Ler(Raiz + arquivo);
        if (textura != null && TamanhoDireto.TryGetValue(arquivo, out var alvo))
        {
            var tamanho = textura.GetSize();
            int altura = alvo.Altura > 0 ? alvo.Altura : Mathf.Max(1, Mathf.RoundToInt(alvo.Largura * tamanho.Y / tamanho.X));
            textura = Reduzir(textura, alvo.Largura, altura);
        }
        textura ??= Ler(Reserva + arquivo);
        if (textura != null) Carregadas[arquivo] = textura; // o que falta não fica guardado: um PNG novo entra sem reiniciar
        return textura;
    }

    /// <summary>
    /// O sprite e o retângulo onde desenhá-lo para ocupar <paramref name="area"/>: tamanho e canto em pixels inteiros, e o sprite
    /// já reduzido a esse tamanho (1:1 na tela) quando o original é maior.
    /// </summary>
    public static (Texture2D Textura, Rect2 Retangulo) Ajustar(Texture2D textura, Rect2 area)
    {
        int largura = Mathf.Max(1, Mathf.RoundToInt(area.Size.X)), altura = Mathf.Max(1, Mathf.RoundToInt(area.Size.Y));
        var canto = new Vector2(Mathf.Round(area.Position.X), Mathf.Round(area.Position.Y));
        return (Reduzir(textura, largura, altura), new Rect2(canto, new Vector2(largura, altura)));
    }

    /// <summary>O sprite reduzido a <paramref name="largura"/>×<paramref name="altura"/> (o próprio sprite se já não for maior).</summary>
    public static Texture2D Reduzir(Texture2D origem, int largura, int altura)
    {
        largura = Mathf.Max(1, largura);
        altura = Mathf.Max(1, altura);
        var tamanho = origem.GetSize();
        if (largura >= (int)tamanho.X && altura >= (int)tamanho.Y) return origem;
        var chave = (origem.GetInstanceId(), largura, altura);
        if (Reduzidas.TryGetValue(chave, out var guardada)) return guardada;

        using var imagem = origem.GetImage();
        if (imagem == null || imagem.IsEmpty()) return origem;
        if (imagem.IsCompressed() && imagem.Decompress() != Error.Ok) return origem;
        imagem.ClearMipmaps();
        imagem.Convert(Image.Format.Rgba8);
        imagem.Resize(largura, altura, Image.Interpolation.Lanczos);
        Endurecer(imagem);
        var reduzida = ImageTexture.CreateFromImage(imagem);
        Reduzidas[chave] = reduzida;
        return reduzida;
    }

    private static Texture2D? Ler(string caminho)
    {
        if (ResourceLoader.Exists(caminho, "Texture2D")) return GD.Load<Texture2D>(caminho);

        // um PNG novo pode aparecer antes de o Godot importá-lo
        if (!FileAccess.FileExists(caminho)) return null;
        using var png = Image.LoadFromFile(caminho);
        return png is { } && !png.IsEmpty() ? ImageTexture.CreateFromImage(png) : null;
    }

    // alfa só 0 ou 255: o filtro de redução deixa uma franja semitransparente que o pixel art não tem
    private static void Endurecer(Image imagem)
    {
        var dados = imagem.GetData();
        for (int i = 3; i < dados.Length; i += 4)
            dados[i] = dados[i] >= CorteAlfa ? (byte)255 : (byte)0;
        imagem.SetData(imagem.GetWidth(), imagem.GetHeight(), false, Image.Format.Rgba8, dados);
    }
}
