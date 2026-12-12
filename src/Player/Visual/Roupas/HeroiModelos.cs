using System;

namespace SpiritOfMurin.Characters.Visual.Roupas;

/// <summary>
/// The ten models of the swordsman of the character board (pranchas do pacote C), all drawn in code in the "Código" style, to be tried in the game's test
/// laboratory (<c>PlainsGame.TestMap.cs</c>: the button "Modelo do protagonista"). Model 01 is the creator's choice (<see cref="Heroi01Camada"/>); 02 to 10 are
/// <c>Heroi02Camada</c> … <c>Heroi10Camada</c> (<c>HeroiCamadas.cs</c>). A model is a base look (hair, ribbon, trousers, boots, cuff) and a clothing layer: the
/// layer is the base robe's drawing (<see cref="DollLooks.ForPlayer"/>), so equipped pieces still go over it as they do over model 01 and the real equipment
/// still decides the weapon and the combat: only the look changes.
/// <para>
/// The chosen model is a session choice, not a preference: it counts only while a laboratory is open (<see cref="EntrarLaboratorio"/>),
/// so the prologue, the Vale and the campaign always show model 01 as before. Pictures of models not in use are freed when the model changes
/// (<see cref="DollTexture.Descartar"/>), so ten models never sit in the cache together.
/// </para>
/// </summary>
public static class HeroiModelos
{
    /// <summary>How many models there are.</summary>
    public const int Total = 10;

    /// <summary>Name and one-line description of each model (index 0 = model 01), for the selector.</summary>
    private static readonly (string Nome, string Descricao)[] Lista =
    {
        ("Espadachim negro", "Casaco preto com bordas de bronze, gola alta, ombreiras e braçadeiras de bronze."),
        ("Andarilho cinzento", "Robe cinza de gola cruzada com gola creme, cinto largo de couro, xale de estopa com franja num ombro."),
        ("Discípulo jade", "Sobrerrobe verde sem mangas forrado de creme sobre saia longa creme, mangas bufantes, bolsa no cinto."),
        ("Guerreiro grená", "Túnica grená com peitoral laminar, ombreira de placa cinza, cachecol preto e tira rasgada no quadril."),
        ("Viajante mostarda", "Casaco longo mostarda, capuz marrom dobrado no pescoço, tiras cruzadas, cinto com bolsa, calça preta larga."),
        ("Sombra de prata", "Casaco longo preto com fios de prata, gola alta, ombreiras, ondas bordadas na barra; rabo de cavalo alto."),
        ("Sábio bege", "Robe bege de mangas largas e gola marrom cruzada, faixa marrom com pontas caídas, barra bordada."),
        ("Caçador de losangos", "Túnica verde acolchoada em losangos sobre mangas escuras, tira cruzada, bolsas grandes, luvas marrons."),
        ("Mestre roxo", "Robe roxo bordado com capa e capuz caindo dos ombros, gola creme, faixa dourada."),
        ("Mensageiro da estrada", "Túnica azul-acinzentada, cachecol bege enrolado com franja, tabardo ocre debruado, bolsas, faixas nos braços."),
    };

    private static int _atual = 1;
    private static Func<bool>? _labAberto;

    /// <summary>The model the player picked in the laboratory (1..10), whatever the screen.</summary>
    public static int Atual => _atual;

    /// <summary>The model drawn now: the picked one while a laboratory is open, else always 01.</summary>
    public static int Efetivo => Ativo ? _atual : 1;

    /// <summary>True while the laboratory that asked for the models is still on screen (it reports it itself, so leaving it any way turns the models off).</summary>
    public static bool Ativo => _labAberto != null && _labAberto();

    /// <summary>A laboratory opened: the picked model counts from now on, while <paramref name="aberto"/> says the laboratory is still on screen; after that the swordsman is model 01 again.</summary>
    public static void EntrarLaboratorio(Func<bool> aberto)
    {
        _labAberto = aberto;
        Escolher(1);
    }

    /// <summary>Picks model <paramref name="numero"/> (1..10; anything else is 1), frees the pictures of the others.</summary>
    public static void Escolher(int numero)
    {
        numero = Limitar(numero);
        if (numero == _atual) return;
        _atual = numero;
        DollTexture.Descartar(s => s.Look.Modelo != 0 && s.Look.Modelo != numero);
    }

    /// <summary>The next model (wraps from 10 to 01), or the previous one with <paramref name="passo"/> −1.</summary>
    public static void Passar(int passo) => Escolher((_atual - 1 + passo + Total) % Total + 1);

    /// <summary>A number into 1..10 (out of range is 1).</summary>
    public static int Limitar(int n) => n < 1 || n > Total ? 1 : n;

    /// <summary>The name of model <paramref name="n"/>.</summary>
    public static string Nome(int n) => Lista[Limitar(n) - 1].Nome;

    /// <summary>The description of model <paramref name="n"/>.</summary>
    public static string Descricao(int n) => Lista[Limitar(n) - 1].Descricao;

    /// <summary>"03 · Discípulo jade".</summary>
    public static string Rotulo(int n) => $"{Limitar(n):00} · {Nome(n)}";

    /// <summary>The base look of model <paramref name="n"/>: the swordsman's hair, ribbon, trousers, boots and boot cuff (its coat comes from <see cref="Camada"/>).</summary>
    public static DollLook Base(int n)
    {
        n = Limitar(n);
        var h = DollLooks.Hero with { Modelo = n };
        static uint C(int rgb) => Tone.Rgb(rgb);
        return n switch
        {
            2 => h with { Trousers = C(0x3E3F46), Boots = C(0x5A3F2A), Edge = C(0xA8864A) },
            3 => h with { Trousers = C(0xE4DCC4), Boots = C(0x5A432E), Edge = C(0xEADFC4) },
            4 => h with { Trousers = C(0x22212A), Boots = C(0x2A2420), Edge = C(0x6A6C76) },
            5 => h with { Trousers = C(0x24222A), Boots = C(0xB08A5A), Edge = C(0xD9BB86) },
            6 => h with { Trousers = C(0x1E1D24), Boots = C(0x1E1C22), Edge = 0, Ribbon = C(0xC9CED8), CaudaLonga = true },
            7 => h with { Trousers = C(0x5A4A38), Boots = C(0x4A3828), Edge = C(0x8A6A44) },
            8 => h with { Trousers = C(0x2C2A32), Boots = C(0x6B4A2E), Edge = C(0x8A6238) },
            9 => h with { Trousers = C(0x3A2A48), Boots = C(0x2E2430), Edge = C(0xC9A23A) },
            10 => h with { Trousers = C(0x3A3E48), Boots = C(0x4A3A2A), Edge = C(0xD8C8A0) },
            _ => h,
        };
    }

    /// <summary>The clothing layer of model <paramref name="n"/> (the base robe's drawing).</summary>
    public static ICamadaRoupa Camada(int n) => Limitar(n) switch
    {
        2 => Heroi02Camada.Instance,
        3 => Heroi03Camada.Instance,
        4 => Heroi04Camada.Instance,
        5 => Heroi05Camada.Instance,
        6 => Heroi06Camada.Instance,
        7 => Heroi07Camada.Instance,
        8 => Heroi08Camada.Instance,
        9 => Heroi09Camada.Instance,
        10 => Heroi10Camada.Instance,
        _ => Heroi01Camada.Instance,
    };
}
