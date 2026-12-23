using Godot;

namespace SpiritOfMurin.Elements;

/// <summary>What a pheasant is doing, for its drawing (T08a): pecking the ground, walking, the sentinel's raised neck, the run, the take-off, the flight.</summary>
public enum FaisaoFase { Bicando, Andando, Sentinela, Correndo, Decolando, Voando }

/// <summary>Everything the pheasant's drawing needs at one moment (local pixels, origin at its feet on the ground).</summary>
public struct FaisaoPose
{
    /// <summary>What it is doing.</summary>
    public FaisaoFase Fase;
    /// <summary>+1 facing right, −1 facing left.</summary>
    public int Lado;
    /// <summary>Seconds running (pecking, legs, wings).</summary>
    public float T;
    /// <summary>Height above the ground (px): 0 on the ground; the shadow stays on the ground below it.</summary>
    public float Altura;
    /// <summary>True for the rare Faisão Cauda-de-Fogo.</summary>
    public bool CaudaDeFogo;
    /// <summary>0–1: a white flash right after a hit.</summary>
    public float Flash;
    /// <summary>Board only (the creator's choice of the Cauda-de-Fogo's colour): the orange-fire palette instead of the wine-ember one.</summary>
    public bool FogoLaranja;
    public Vector2 Rumo;
    internal float Bank;
    public float? Passo, Impulso;
    public float Carga;
}

/// <summary>
/// The pheasant's drawing (T08a, element standard): a ground bird bigger than the ambient birds, with the dark outline of
/// the other animals and its shadow under its feet. Pecking, the <b>sentinel</b> raises its neck straight up (the tell),
/// the others <b>run</b> leaning forward with the tail flat, then <b>take off</b> — wings open, the body leaves its shadow —
/// and <b>fly</b> to the trees. The rare <b>Cauda-de-Fogo</b> has the tail and the back in ember red.
/// <b>Where to change it:</b>
/// <list type="bullet">
/// <item>the <b>crest</b> (penacho) and the head: AveArt.Head; the neck's height for the sentinel: <c>pescoco</c> in <see cref="Draw"/>;</item>
/// <item>the <b>wings</b>: AveArt.Wing (span, flap);</item>
/// <item>the <b>shadow</b>: <see cref="Sombra"/> (size, how it shrinks with the height);</item>
/// <item>the colours: the constants (the Cauda-de-Fogo's in <see cref="FogoCauda"/>, <see cref="FogoDorso"/>);</item>
/// <item>how long the run and the flight last, the alert distance, the flock's size: <c>assets/data/plains/plains_faisao.json</c>;
/// the behaviour: <c>src/Creatures/PheasantBrain.cs</c>.</item>
/// </list>
/// </summary>
public static class FaisaoArt
{
    /// <summary>Colours: outline, copper body, its light, speckled back, dark green head, red wattle, white neck ring, tail, tail bars, legs, beak.</summary>
    public static readonly Color Contorno = new("#16140f"), Corpo = new("#8a5232"), CorpoLuz = new("#b07444"), Dorso = new("#6e4a30"),
        Cabeca_ = new("#2f5a44"), Barbela = new("#a8404a"), Colar = new("#e6dcc4"), Cauda = new("#9a7a4a"), CaudaBarra = new("#4e3c26"),
        Pernas = new("#5a4a3a"), Bico = new("#d8c08a"), Penacho = new("#3e6a50");

    /// <summary>The Cauda-de-Fogo (rare): tail and back in ember red (wine-ember, outside the enemies' red-ochre band).</summary>
    public static readonly Color FogoCauda = new("#b03a5a"), FogoDorso = new("#7a2e48"), FogoBarra = new("#f0c890");

    /// <summary>The other proposal for the Cauda-de-Fogo (board only): orange fire — inside the red-ochre band the art bible keeps for enemy intent.</summary>
    public static readonly Color LaranjaCauda = new("#d8642a"), LaranjaDorso = new("#9a3a1e");

    /// <summary>The ground shadow (the same as the other animals).</summary>
    public static readonly Color SombraCor = new(8 / 255f, 10 / 255f, 8 / 255f, 0.35f);

    public static void Draw(CanvasItem c, in FaisaoPose p)
    {
        bool air = p.Fase is FaisaoFase.Decolando or FaisaoFase.Voando;
        Sombra(c,p.Altura,air ? 1+.18f*Mathf.Sin(p.T*26) : 1);
        var art = new AveArt(1,p.CaudaDeFogo,p.Lado,air?p.Rumo:Vector2.Zero);
        art.Pheasant(p,false);
        art.Paint(c,p.Flash,p.Altura);
    }

    internal static void Carcaca(CanvasItem c,bool rare)
    {
        var art = new AveArt(1,rare,1,Vector2.Zero);
        art.Pheasant(new FaisaoPose { CaudaDeFogo=rare },true);
        art.Paint(c,0,0);
    }

    public static void Sombra(CanvasItem c, float altura, float spread=1)
    {
        float k = Mathf.Clamp(1 - altura / 60f, 0.35f, 1);
        float w = Mathf.Round(12 * k * spread);
        c.DrawRect(new Rect2(-w / 2, -1, w, 3), new Color(SombraCor, SombraCor.A * k));
    }
}
