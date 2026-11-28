using Godot;
using SpiritOfMurin.Characters;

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
}

/// <summary>
/// The pheasant's drawing (T08a, element standard): a ground bird bigger than the ambient birds, with the dark outline of
/// the other animals and its shadow under its feet. Pecking, the <b>sentinel</b> raises its neck straight up (the tell),
/// the others <b>run</b> leaning forward with the tail flat, then <b>take off</b> — wings open, the body leaves its shadow —
/// and <b>fly</b> to the trees. The rare <b>Cauda-de-Fogo</b> has the tail and the back in ember red.
/// <b>Where to change it:</b>
/// <list type="bullet">
/// <item>the <b>crest</b> (penacho) and the head: <see cref="Cabeca"/>; the neck's height for the sentinel: <c>pescoco</c> in <see cref="Draw"/>;</item>
/// <item>the <b>wings</b>: <see cref="Asas"/> (span, flap);</item>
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

    [System.ThreadStatic] private static PixelPainter? _paint;

    /// <summary>Draws the pheasant on <paramref name="c"/> in <paramref name="p"/>.</summary>
    public static void Draw(CanvasItem c, in FaisaoPose p)
    {
        var pp = _paint ??= new PixelPainter();
        int s = p.Lado < 0 ? -1 : 1;
        Sombra(c, p.Altura);
        float y0 = -Mathf.Round(p.Altura);
        bool ar = p.Fase is FaisaoFase.Decolando or FaisaoFase.Voando || p.Altura > 0.5f;
        bool corre = p.Fase == FaisaoFase.Correndo;
        // body: leaning forward when running, level otherwise
        float lean = corre ? 1 : 0;
        float bob = p.Fase == FaisaoFase.Andando ? Mathf.Round(Mathf.Abs(Mathf.Sin(p.T * 9f))) : 0;
        float bx = -6, by = -8 + y0 - bob + lean;
        // the long tail behind (flat when running and flying, raised a little when standing)
        Color cauda = p.CaudaDeFogo ? (p.FogoLaranja ? LaranjaCauda : FogoCauda) : Cauda, barra = p.CaudaDeFogo ? FogoBarra : CaudaBarra;
        float tailRise = corre || ar ? 0 : 3;
        pp.Line(X(s, bx + 1), by + 3, X(s, bx - 8), by + 3 - tailRise, cauda, 2);
        pp.Rect(X(s, bx - 4) - (s < 0 ? 0 : 0), by + 3 - tailRise * 0.5f - 1, 1, 1, barra);
        pp.Rect(X(s, bx - 7), by + 3 - tailRise * 0.9f - 1, 1, 1, barra);
        // legs (on the ground only)
        if (!ar)
        {
            float step = corre ? Mathf.Sin(p.T * 22f) * 2 : p.Fase == FaisaoFase.Andando ? Mathf.Sin(p.T * 9f) : 0;
            pp.Line(X(s, -1 + step), y0 - 3, X(s, -1 + step), y0, Pernas, 1);
            pp.Line(X(s, 2 - step), y0 - 3, X(s, 2 - step), y0, Pernas, 1);
        }
        // body, back and belly light
        pp.Rect(X(s, bx, 11), by, 11, 5, Corpo);
        pp.Rect(X(s, bx + 1, 7), by, 7, 2, p.CaudaDeFogo ? (p.FogoLaranja ? LaranjaDorso : FogoDorso) : Dorso);
        pp.Rect(X(s, bx + 2, 6), by + 3, 6, 1, CorpoLuz);
        pp.Rect(X(s, bx + 3, 1), by + 1, 1, 1, CorpoLuz); pp.Rect(X(s, bx + 6, 1), by, 1, 1, CorpoLuz); // speckles
        // neck and head: down to the ground when pecking, straight up for the sentinel, forward when running
        float pescoco = p.Fase switch { FaisaoFase.Sentinela => 7, FaisaoFase.Bicando => -3, FaisaoFase.Correndo => 2, _ => 4 };
        float peck = p.Fase == FaisaoFase.Bicando && Mathf.Sin(p.T * 5f) > 0.3f ? 2 : 0;
        float nx = bx + 9 + (corre ? 2 : 0), ny = by + 1;
        float hx = nx + (p.Fase == FaisaoFase.Bicando ? 2 : corre ? 2 : 0), hy = ny - pescoco + peck;
        pp.Line(X(s, nx), ny, X(s, hx), hy + 1, Cabeca_, 2);
        pp.Rect(X(s, nx - 1, 2), ny, 2, 1, Colar);
        Cabeca(pp, s, hx, hy, p.Fase == FaisaoFase.Sentinela);
        // wings: open while taking off and flying, folded on the body otherwise
        if (ar) Asas(pp, s, bx, by, p.T);
        pp.Flush(c, Contorno);
        if (p.Flash > 0) c.DrawRect(new Rect2(bx, by, 11, 5), new Color(1, 1, 1, Mathf.Min(1, p.Flash * 3)));
    }

    // x of a shape for the side the bird faces (mirrors around the feet); w = the shape's width
    private static float X(int s, float x, float w = 0) => s > 0 ? x : -x - w;

    /// <summary>The head with the beak, the eye, the red wattle and the crest (penacho; taller on the alert sentinel).</summary>
    private static void Cabeca(PixelPainter pp, int s, float hx, float hy, bool alerta)
    {
        pp.Rect(X(s, hx - 1, 3), hy - 1, 3, 3, Cabeca_);
        pp.Rect(X(s, hx + 2, 2), hy, 2, 1, Bico);
        pp.Rect(X(s, hx, 1), hy + 1, 1, 1, Barbela);
        pp.Rect(X(s, hx - 1, 2), hy - (alerta ? 3 : 2), 2, alerta ? 2 : 1, Penacho);
    }

    /// <summary>The wings, open: a broad span above and below the body by the flap.</summary>
    private static void Asas(PixelPainter pp, int s, float bx, float by, float t)
    {
        bool up = Mathf.Sin(t * 18f) > 0;
        if (up)
        {
            // raised: a broad wedge above the back, the tips higher and further out
            pp.Rect(X(s, bx + 2, 8), by - 2, 8, 2, Dorso);
            pp.Rect(X(s, bx, 9), by - 4, 9, 2, Dorso);
            pp.Rect(X(s, bx - 2, 6), by - 6, 6, 2, Dorso);
            pp.Rect(X(s, bx + 1, 7), by - 3, 7, 1, CorpoLuz);
        }
        else
        {
            // lowered: the wing under the body, the tips hanging below the belly
            pp.Rect(X(s, bx + 2, 9), by + 4, 9, 2, Dorso);
            pp.Rect(X(s, bx + 1, 6), by + 6, 6, 2, Dorso);
            pp.Rect(X(s, bx + 3, 6), by + 4, 6, 1, CorpoLuz);
        }
    }

    /// <summary>The shadow under the feet: full on the ground, smaller and lighter the higher the bird goes.</summary>
    public static void Sombra(CanvasItem c, float altura)
    {
        float k = Mathf.Clamp(1 - altura / 60f, 0.35f, 1);
        float w = Mathf.Round(12 * k);
        c.DrawRect(new Rect2(-w / 2, -1, w, 3), new Color(SombraCor, SombraCor.A * k));
    }
}
