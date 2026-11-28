using System;
using Godot;
using SpiritOfMurin.Characters;

namespace SpiritOfMurin.Elements;

/// <summary>What the Víbora da Grama is doing, for its drawing (T08b).</summary>
public enum ViboraFase
{
    /// <summary>Lying on the hot stone, a loose curve, still.</summary>
    Aquecendo,
    /// <summary>Slithering (out to the grass or back home).</summary>
    Rastejando,
    /// <summary>The grass stirs around it: it has felt you and starts to gather.</summary>
    Alerta,
    /// <summary>Coiled in S with the head raised: the tell — the strike comes next.</summary>
    Enrolada,
    /// <summary>The strike: the head shoots forward and the body straightens (<see cref="ViboraPose.Bote"/> 0–1).</summary>
    Bote,
    /// <summary>Going back to the stone after the strike: stretched and slow — the opening.</summary>
    Voltando,
    /// <summary>Dead (the carcass).</summary>
    Morta,
}

/// <summary>Everything the viper's drawing needs at one moment (local pixels, origin at the middle of its body on the ground).</summary>
public struct ViboraPose
{
    /// <summary>What it is doing.</summary>
    public ViboraFase Fase;
    /// <summary>+1 facing right, −1 facing left.</summary>
    public int Lado;
    /// <summary>Seconds running (the slither's wave, the tongue, the grass).</summary>
    public float T;
    /// <summary>0–1 how far the strike has gone (0 coiled, 1 fully out).</summary>
    public float Bote;
    /// <summary>True for the rare Víbora Jade.</summary>
    public bool Jade;
    /// <summary>0–1: a white flash right after a hit.</summary>
    public float Flash;
    /// <summary>The curve (editable, <c>plains_vibora.json</c> → <c>curve</c>; 0 = the defaults).</summary>
    public ViboraCurva Curva;
}

/// <summary>
/// The viper's curve, in data (<c>assets/data/plains/plains_vibora.json</c> → <c>curve</c>): the creator edits it there or
/// in the Inspeção (keys), and the drawing follows.
/// </summary>
public struct ViboraCurva
{
    /// <summary>Body length, px (stretched).</summary>
    public float Comprimento;
    /// <summary>Height of the slither's wave, px.</summary>
    public float Onda;
    /// <summary>How many waves along the body when slithering.</summary>
    public float Ondas;
    /// <summary>Height of the S when coiled, px.</summary>
    public float AlturaS;
    /// <summary>How far the head rises when coiled, px.</summary>
    public float Cabeca;
    /// <summary>How far the head reaches in the strike, px.</summary>
    public float Alcance;
    /// <summary>Body thickness at the middle, px.</summary>
    public float Grossura;

    /// <summary>The values the board was approved with.</summary>
    public static ViboraCurva Padrao => new() { Comprimento = 22, Onda = 2, Ondas = 1.5f, AlturaS = 5, Cabeca = 6, Alcance = 16, Grossura = 3 };

    /// <summary>This curve, with any 0 value replaced by the default.</summary>
    public readonly ViboraCurva OuPadrao()
    {
        var d = Padrao;
        return new ViboraCurva
        {
            Comprimento = Comprimento > 0 ? Comprimento : d.Comprimento, Onda = Onda > 0 ? Onda : d.Onda, Ondas = Ondas > 0 ? Ondas : d.Ondas,
            AlturaS = AlturaS > 0 ? AlturaS : d.AlturaS, Cabeca = Cabeca > 0 ? Cabeca : d.Cabeca, Alcance = Alcance > 0 ? Alcance : d.Alcance,
            Grossura = Grossura > 0 ? Grossura : d.Grossura,
        };
    }
}

/// <summary>
/// The Víbora da Grama's drawing (T08b, element standard): a thin olive body with dark diamonds along the back, drawn as a
/// chain of points along a curve. Basking on the hot stone it lies in a loose wave; when it feels you the <b>grass stirs</b>
/// around it (<see cref="Capim"/>), then it <b>coils in S</b> with the head raised (the tell), <b>strikes</b> straight
/// forward and slithers <b>back to the stone</b> (the opening). The rare <b>Víbora Jade</b> has bright green scales.
/// <b>Where to change it:</b>
/// <list type="bullet">
/// <item>the <b>curve</b> (length, wave, the S, the head's rise, the strike's reach, thickness): <c>plains_vibora.json</c> →
/// <c>curve</c>, or the Inspeção (F, keys); the shape of each pose: <see cref="Espinha"/>;</item>
/// <item>the head and the tongue: <see cref="Cabeca"/>; the back's diamonds: in <see cref="Draw"/>;</item>
/// <item>the stirring grass: <see cref="Capim"/>; the hot stone: <see cref="PedraQuente"/>;</item>
/// <item>the colours: the constants (the Jade's in <see cref="JadeCorpo"/>, <see cref="JadeLosango"/>);</item>
/// <item>the strike's and the recovery's times: <c>plains_vibora.json</c>; the behaviour: <c>src/Creatures/ViperBrain.cs</c>.</item>
/// </list>
/// </summary>
public static class ViboraArt
{
    /// <summary>Colours: outline, olive body, its light, the back's diamonds, belly, head, eye, tongue.</summary>
    public static readonly Color Contorno = new("#16140f"), Corpo = new("#6e7438"), CorpoLuz = new("#98985a"), Losango = new("#3a3e1c"),
        Ventre = new("#c8bc80"), CabecaCor = new("#5e6430"), Olho = new("#e8d860"), Lingua = new("#c86a7a");

    /// <summary>The Víbora Jade (rare): bright jade scales with pale diamonds.</summary>
    public static readonly Color JadeCorpo = new("#2fa878"), JadeLuz = new("#7ce0b0"), JadeLosango = new("#14583e"), JadeCabeca = new("#24906a");

    /// <summary>The hot stone: dark grey with a warm light on top and the heat shimmer.</summary>
    public static readonly Color Pedra = new("#6a645a"), PedraLuz = new("#9a8c74"), PedraSombra = new("#4a463e"), Calor = new(1f, 0.92f, 0.75f, 0.45f);

    /// <summary>The grass tufts around it (the same greens as the Planície's grass).</summary>
    public static readonly Color CapimCor = new("#6e8a48"), CapimLuz = new("#94ac5c");

    /// <summary>The ground shadow (the same as the other animals).</summary>
    public static readonly Color SombraCor = new(8 / 255f, 10 / 255f, 8 / 255f, 0.35f);

    private const int Pontos = 16;
    [System.ThreadStatic] private static PixelPainter? _paint;

    /// <summary>Draws the viper on <paramref name="c"/> in <paramref name="p"/>.</summary>
    public static void Draw(CanvasItem c, in ViboraPose p)
    {
        var pp = _paint ??= new PixelPainter();
        var k = p.Curva.OuPadrao();
        int s = p.Lado < 0 ? -1 : 1;
        Span<Vector2> pts = stackalloc Vector2[Pontos];
        Espinha(p, k, pts);
        // the shadow: a thin band under the body
        for (int i = 0; i < Pontos; i += 2)
        {
            var q = pts[i];
            c.DrawRect(new Rect2(s * q.X - 1, Mathf.Max(q.Y, 0) + 1, 2, 1), SombraCor);
        }
        Color corpo = p.Jade ? JadeCorpo : Corpo, luz = p.Jade ? JadeLuz : CorpoLuz, losango = p.Jade ? JadeLosango : Losango;
        // the body from the tail (0) to the neck, thin at both ends
        for (int i = 0; i < Pontos - 1; i++)
        {
            float t = i / (float)(Pontos - 1);
            int w = t < 0.2f ? 1 : t > 0.88f ? Mathf.Max(1, (int)k.Grossura - 1) : (int)k.Grossura;
            pp.Line(s * pts[i].X, pts[i].Y, s * pts[i + 1].X, pts[i + 1].Y, corpo, w);
        }
        // the light along the top and the dark diamonds on the back
        for (int i = 3; i < Pontos - 2; i++)
        {
            var q = pts[i];
            if (i % 3 == 0) pp.Rect(Mathf.Round(s * q.X) - 1, Mathf.Round(q.Y) - 1, 2, 2, losango);
            else if (i % 3 == 1) pp.Rect(Mathf.Round(s * q.X), Mathf.Round(q.Y) - 1, 1, 1, luz);
        }
        if (p.Fase != ViboraFase.Morta) pp.Rect(Mathf.Round(s * pts[6].X), Mathf.Round(pts[6].Y) + 1, 1, 1, Ventre);
        Cabeca(pp, s, pts[Pontos - 1], pts[Pontos - 2], p);
        pp.Flush(c, Contorno);
        if (p.Flash > 0)
            for (int i = 0; i < Pontos; i += 2) c.DrawRect(new Rect2(s * pts[i].X - 1, pts[i].Y - 1, 3, 3), new Color(1, 1, 1, Mathf.Min(1, p.Flash * 3)));
    }

    /// <summary>
    /// The body's points from the tail (0) to the head (last), facing right, in local pixels: the shape of each pose.
    /// Stretched for basking, slithering and the way back; bunched in an S with the head raised when coiled; the strike
    /// blends the S into a straight line reaching <see cref="ViboraCurva.Alcance"/> ahead.
    /// </summary>
    public static void Espinha(in ViboraPose p, in ViboraCurva k, Span<Vector2> pts)
    {
        int n = pts.Length;
        float L = k.Comprimento;
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)(n - 1);
            Vector2 solta = new(-L / 2 + t * L, k.Onda * Mathf.Sin(Mathf.Tau * k.Ondas * t + Fase(p) ));
            // the S: the body bunched into a third of its length, the front third rising to hold the head up
            float rise = Mathf.SmoothStep(0.62f, 1f, t) * k.Cabeca;
            // one full S (two bends) over two thirds of the length, the head end lifted and pulled back over the body
            Vector2 s = new(-L * 0.36f + t * L * 0.62f - Mathf.SmoothStep(0.75f, 1f, t) * 3, k.AlturaS * Mathf.Sin(Mathf.Tau * t + Mathf.Pi) * (1 - 0.5f * Mathf.SmoothStep(0.75f, 1f, t)) - rise);
            Vector2 bote = new(-L * 0.36f + t * (L * 0.62f + k.Alcance), 0.8f * Mathf.Sin(Mathf.Tau * t) * (1 - t) - Mathf.SmoothStep(0.8f, 1f, t) * 2);
            pts[i] = p.Fase switch
            {
                ViboraFase.Enrolada => s,
                ViboraFase.Alerta => solta.Lerp(s, 0.45f),
                ViboraFase.Bote => s.Lerp(bote, Mathf.Clamp(p.Bote, 0, 1)),
                ViboraFase.Morta => new Vector2(-L / 2 + t * L, 1.2f * Mathf.Sin(Mathf.Tau * 0.8f * t)),
                _ => solta,
            };
            pts[i] = pts[i].Round();
        }
    }

    // the slither's wave travels along the body while moving; still on the stone
    private static float Fase(in ViboraPose p) => p.Fase is ViboraFase.Rastejando or ViboraFase.Voltando ? -p.T * 9f : 0.6f;

    /// <summary>The head: a wedge wider than the neck, the yellow eye, and the tongue flicking when it is alert or coiled.</summary>
    private static void Cabeca(PixelPainter pp, int s, Vector2 head, Vector2 neck, in ViboraPose p)
    {
        Color cor = p.Jade ? JadeCabeca : CabecaCor;
        float hx = Mathf.Round(s * head.X), hy = Mathf.Round(head.Y);
        float x0 = s > 0 ? hx - 1 : hx - 3;
        pp.Rect(x0, hy - 1, 4, 3, cor);
        pp.Rect(s > 0 ? hx + 3 : hx - 4, hy, 1, 1, cor); // the snout
        if (p.Fase != ViboraFase.Morta) pp.Rect(s > 0 ? hx + 1 : hx - 2, hy - 1, 1, 1, Olho);
        bool lingua = p.Fase is ViboraFase.Alerta or ViboraFase.Enrolada && Mathf.Sin(p.T * 14f) > 0;
        if (lingua) pp.Rect(s > 0 ? hx + 4 : hx - 6, hy, 2, 1, Lingua);
    }

    /// <summary>
    /// The grass tufts around the viper: still while it basks, <b>stirring</b> (<paramref name="mexendo"/>) the instant it
    /// feels you — the first thing you see. <paramref name="t"/> runs the sway.
    /// </summary>
    public static void Capim(CanvasItem c, float t, bool mexendo)
    {
        var pp = _paint ??= new PixelPainter();
        ReadOnlySpan<Vector2> tufos = stackalloc Vector2[] { new(-13, 3), new(-6, 5), new(4, 4), new(11, 2), new(15, 5) };
        for (int i = 0; i < tufos.Length; i++)
        {
            float sway = mexendo ? Mathf.Round(2 * Mathf.Sin(t * 16f + i * 1.7f)) : 0;
            var b = tufos[i];
            pp.Line(b.X, b.Y, b.X - 1 + sway, b.Y - 6, CapimCor, 1);
            pp.Line(b.X + 1, b.Y, b.X + 2 + sway, b.Y - 5, CapimLuz, 1);
            pp.Line(b.X + 2, b.Y, b.X + 4 + sway * 0.5f, b.Y - 4, CapimCor, 1);
        }
        pp.Flush(c, new Color(CapimCor.Darkened(0.55f), 0.9f));
    }

    /// <summary>The hot stone (Pedras do Riacho): a flat warm slab, with a heat shimmer rising from it at midday.</summary>
    public static void PedraQuente(CanvasItem c, float t, bool calor)
    {
        var pp = _paint ??= new PixelPainter();
        c.DrawRect(new Rect2(-12, 2, 24, 3), SombraCor);
        pp.Rect(-11, -3, 22, 6, Pedra);
        pp.Rect(-9, -5, 17, 3, Pedra);
        pp.Rect(-8, -5, 13, 2, PedraLuz);
        pp.Rect(-10, -2, 6, 1, PedraLuz);
        pp.Rect(-11, 2, 22, 1, PedraSombra);
        pp.Flush(c, Contorno);
        if (!calor) return;
        for (int i = 0; i < 3; i++)
        {
            float x = -6 + i * 6, y = -9 - ((t * 6 + i * 3) % 6);
            float w = Mathf.Round(Mathf.Sin(t * 5 + i));
            c.DrawRect(new Rect2(x + w, y, 1, 2), Calor);
            c.DrawRect(new Rect2(x + 1 - w, y - 2, 1, 1), Calor);
        }
    }
}
