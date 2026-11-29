using System;
using Godot;
using SpiritOfMurin.Characters;

namespace SpiritOfMurin.Elements;

/// <summary>What the Gafanhoto-Lâmina is doing, for its drawing (T08c).</summary>
public enum GafanhotoFase
{
    /// <summary>Still in its tuft of tall grass, antennae up.</summary>
    Repouso,
    /// <summary>It has seen you: the hind legs fold (<see cref="GafanhotoPose.Dobra"/> 0–1), the knees rise over the body.</summary>
    Preparando,
    /// <summary>In the air towards the spot it fixed (<see cref="GafanhotoPose.Altura"/> above its shadow).</summary>
    Saltando,
    /// <summary>The landing: the serrated legs kick out — the hit, once per landing.</summary>
    Pousando,
    /// <summary>It landed past you: tipped over, legs flailing while it regains balance — the opening.</summary>
    Desequilibrado,
    /// <summary>Hopping back to its tuft in short, low hops.</summary>
    Voltando,
    /// <summary>Dead (the carcass): on its back.</summary>
    Morto,
}

/// <summary>Everything the grasshopper's drawing needs at one moment (local pixels, origin at its feet on the ground).</summary>
public struct GafanhotoPose
{
    /// <summary>What it is doing.</summary>
    public GafanhotoFase Fase;
    /// <summary>+1 facing right, −1 facing left.</summary>
    public int Lado;
    /// <summary>Seconds running (antennae, flailing legs, the tuft).</summary>
    public float T;
    /// <summary>0–1: how folded the hind legs are while it prepares the jump.</summary>
    public float Dobra;
    /// <summary>True once it has fixed the landing spot: a glint runs along the blades.</summary>
    public bool Fixo;
    /// <summary>Height above the ground, px (the body rises, the shadow stays).</summary>
    public float Altura;
    /// <summary>0–1: a white flash right after a hit.</summary>
    public float Flash;
    /// <summary>The shape (editable, <c>plains_gafanhoto.json</c> → <c>shape</c>; 0 = the defaults).</summary>
    public GafanhotoForma Forma;
}

/// <summary>
/// The grasshopper's shape, in data (<c>assets/data/plains/plains_gafanhoto.json</c> → <c>shape</c>): the creator edits
/// it there or in the Inspeção, and the drawing follows.
/// </summary>
public struct GafanhotoForma
{
    /// <summary>Body length (abdomen to head), px.</summary>
    public float Comprimento;
    /// <summary>Hind femur (the thigh), px.</summary>
    public float Coxa;
    /// <summary>Hind tibia (the serrated blade), px.</summary>
    public float Lamina;
    /// <summary>How much higher the knees rise when the legs are folded, px.</summary>
    public float Joelho;
    /// <summary>Width of the shadow on the ground at rest, px (it shrinks with the height).</summary>
    public float Sombra;

    /// <summary>The values the board was drawn with.</summary>
    public static GafanhotoForma Padrao => new() { Comprimento = 12, Coxa = 5, Lamina = 5, Joelho = 3, Sombra = 10 };

    /// <summary>This shape, with any 0 value replaced by the default.</summary>
    public readonly GafanhotoForma OuPadrao()
    {
        var d = Padrao;
        return new GafanhotoForma
        {
            Comprimento = Comprimento > 0 ? Comprimento : d.Comprimento, Coxa = Coxa > 0 ? Coxa : d.Coxa, Lamina = Lamina > 0 ? Lamina : d.Lamina,
            Joelho = Joelho > 0 ? Joelho : d.Joelho, Sombra = Sombra > 0 ? Sombra : d.Sombra,
        };
    }
}

/// <summary>
/// The Gafanhoto-Lâmina's drawing (T08c, element standard): a grass-green grasshopper seen from the side, with two big hind
/// legs whose tibiae are pale serrated <b>blades</b>. Its silhouette carries the tells even when its green melts into the
/// grass: at rest the knees sit low over the body; <b>preparing</b>, they fold up into a tall, sharp Λ; when it has
/// <b>fixed the spot</b>, a glint runs along the blades; <b>in the air</b> the legs trail straight, the wings open and the
/// <b>shadow</b> stays on the ground, so its line reads; <b>landing</b>, the blades kick out; having <b>missed</b>, it is
/// tipped over with a leg in the air (the opening).
/// <b>Where to change it:</b>
/// <list type="bullet">
/// <item>the <b>legs and blades</b> (length of thigh and blade, how high the knees fold): <c>plains_gafanhoto.json</c> →
/// <c>shape</c>, or the Inspeção; the pose of each phase: <see cref="Pernas"/>; the blade's teeth and glint: <see cref="Lamina"/>;</item>
/// <item>the <b>jump's shadow</b>: <see cref="Sombra"/> (width in <c>shape.shadow</c>);</item>
/// <item>the body, head and antennae: <see cref="Draw"/>; the wings: <see cref="Asas"/>; its home tuft: <see cref="Touceira"/>;</item>
/// <item>the colours: the constants at the top; the times and distances: <c>plains_gafanhoto.json</c>; the behaviour:
/// <c>src/Creatures/GrasshopperBrain.cs</c>.</item>
/// </list>
/// </summary>
public static class GafanhotoArt
{
    /// <summary>Colours: outline, grass-green body, its dark, its light, belly, eye, antennae.</summary>
    public static readonly Color Contorno = new("#16140f"), Corpo = new("#7c9a46"), CorpoEscuro = new("#4f6630"), CorpoLuz = new("#a8be68"),
        Ventre = new("#c4c47c"), Olho = new("#3a2418"), Antena = new("#2e3a20");

    /// <summary>The blades (hind tibiae): pale bone edge, dark teeth, the glint when the spot is fixed.</summary>
    public static readonly Color LaminaCor = new("#e2dab0"), Dente = new("#3a3424"), Brilho = new(1f, 1f, 0.92f, 1f);

    /// <summary>The wings in the air (translucent) and the cut of the landing.</summary>
    public static readonly Color AsaCor = new(0.88f, 0.92f, 0.78f, 0.55f), AsaVeia = new(0.36f, 0.42f, 0.26f, 0.7f), Corte = new(1f, 0.95f, 0.8f, 0.9f),
        Poeira = new(0.78f, 0.74f, 0.6f, 0.7f);

    /// <summary>The home tuft (the same blades as the Planície's tall grass, <c>GrassSway</c>).</summary>
    public static readonly Color Folha = new("#6f8a4c"), FolhaLuz = new("#8ea660"), FolhaEscura = new("#3d4a33");

    /// <summary>The ground shadow (the same as the other animals).</summary>
    public static readonly Color SombraCor = new(8 / 255f, 10 / 255f, 8 / 255f, 0.35f);

    [ThreadStatic] private static PixelPainter? _paint;

    /// <summary>Draws the grasshopper on <paramref name="c"/> in <paramref name="p"/>.</summary>
    public static void Draw(CanvasItem c, in GafanhotoPose p)
    {
        var pp = _paint ??= new PixelPainter();
        var k = p.Forma.OuPadrao();
        int s = p.Lado < 0 ? -1 : 1;
        Sombra(c, p.Altura, k.Sombra);
        float y0 = -Mathf.Round(p.Altura);
        bool morto = p.Fase == GafanhotoFase.Morto, ar = p.Fase == GafanhotoFase.Saltando && p.Altura > 0.5f;
        // the body's underside: lower while folding and landing
        float yb = y0 - 2 + (p.Fase == GafanhotoFase.Preparando ? Mathf.Round(p.Dobra) : p.Fase == GafanhotoFase.Pousando ? 1 : p.Fase == GafanhotoFase.Desequilibrado ? 2 : 0);
        float xa = -Mathf.Round(k.Comprimento / 2);
        // the far hind leg first (dark), then the body, then the near hind leg over it
        var (hip, knee, foot) = Pernas(p, k, yb, y0);
        if (p.Fase == GafanhotoFase.Desequilibrado)
        {
            // the far leg sticks up and back: the two legs open in a V over a body lying on its side
            float w = Mathf.Round(Mathf.Cos(p.T * 18f));
            Vector2 fk = new(-3 - k.Coxa * 0.6f, yb - 2 - k.Coxa * 0.6f), ff = new(fk.X - 2 - w, fk.Y - k.Lamina * 0.7f);
            pp.Line(s * hip.X, hip.Y, s * fk.X, fk.Y, CorpoEscuro, 2);
            pp.Line(s * fk.X, fk.Y, s * ff.X, ff.Y, LaminaCor, 1);
        }
        else
        {
            pp.Line(s * (hip.X + 1), hip.Y, s * (knee.X + 1), knee.Y, CorpoEscuro, 2);
            pp.Line(s * (knee.X + 1), knee.Y, s * (foot.X + 1), foot.Y, CorpoEscuro, 1);
        }
        // abdomen, thorax, head
        R(pp, s, xa, yb - 2, -1 - xa, 2, Corpo);
        R(pp, s, xa + 1, yb - 1, -2 - xa, 1, morto ? CorpoEscuro : Ventre);
        R(pp, s, -1, yb - 3, 3, 3, Corpo);
        R(pp, s, -1, yb - 3, 3, 1, CorpoEscuro);
        R(pp, s, 2, yb - 3, 2, 3, Corpo);
        R(pp, s, 3, yb - 1, 1, 1, CorpoLuz);
        // the front legs: on the ground, tucked in the air, up when dead
        if (morto) { pp.Line(s * 0, yb - 3, s * 1, yb - 6, CorpoEscuro); pp.Line(s * 2, yb - 3, s * 3, yb - 6, CorpoEscuro); }
        else if (p.Fase == GafanhotoFase.Desequilibrado) { pp.Line(s * 1, yb - 2, s * 4, yb - 4, CorpoEscuro); pp.Line(s * 2, yb - 1, s * 5, yb - 2, CorpoEscuro); }
        else if (ar) pp.Line(s * 1, yb, s * -1, yb + 1, CorpoEscuro);
        else { pp.Line(s * 0, yb, s * 1, y0, CorpoEscuro); pp.Line(s * 2, yb, s * 3, y0, CorpoEscuro); }
        pp.Line(s * hip.X, hip.Y, s * knee.X, knee.Y, Corpo, 2);
        pp.Line(s * knee.X, knee.Y, s * foot.X, foot.Y, LaminaCor, 1);
        pp.Flush(c, Contorno, p.Flash > 0.5f ? Colors.White : null);
        // details without outline: the back's segments, the eye, the blade's teeth, antennae, wings, the cut
        for (float x = xa + 1; x < -1; x += 2) D(c, s, x, yb - 2, CorpoEscuro);
        if (!morto) D(c, s, 3, yb - 3, Olho);
        Lamina(c, s, knee, foot, p.Fixo && !morto, p.T);
        Antenas(c, s, p, yb);
        if (ar) Asas(c, s, yb);
        if (p.Fase == GafanhotoFase.Pousando)
        {
            // the kick's cut, low in front, and dust at both sides
            for (int i = 0; i < 5; i++) D(c, s, 4 + i, y0 - 4 + Mathf.Round(i * i * 0.25f), Corte);
            D(c, s, -9, y0, Poeira); D(c, s, -10, y0 - 1, Poeira); D(c, s, 7, y0, Poeira); D(c, s, 9, y0 - 1, Poeira);
        }
        if (p.Flash > 0 && p.Flash <= 0.5f) c.DrawRect(new Rect2(Mathf.Min(s * xa, s * 4), yb - 4, Mathf.Abs(4 - xa), 4), new Color(1, 1, 1, p.Flash * 1.6f));
    }

    /// <summary>
    /// The near hind leg of each pose, facing right: the hip, the knee (thigh) and the foot (blade). The tells live here:
    /// the fold lifts the knee by <see cref="GafanhotoForma.Joelho"/> and pulls the blade tight under the thigh.
    /// </summary>
    public static (Vector2 Hip, Vector2 Knee, Vector2 Foot) Pernas(in GafanhotoPose p, in GafanhotoForma k, float yb, float y0)
    {
        Vector2 hip = new(-1, yb - 1);
        switch (p.Fase)
        {
            case GafanhotoFase.Saltando when p.Altura > 0.5f:
            {
                Vector2 kn = new(-1 - k.Coxa, yb - 2);
                return (hip, kn.Round(), new Vector2(kn.X - k.Lamina, yb).Round());
            }
            case GafanhotoFase.Pousando:
            {
                Vector2 kn = new(-1 - k.Coxa * 0.7f, yb - 4);
                return (hip, kn.Round(), new Vector2(kn.X - k.Lamina, y0).Round());
            }
            case GafanhotoFase.Desequilibrado:
            {
                // rolled on its side: the near leg kicks up and forward over the body, flailing
                float w = Mathf.Round(Mathf.Sin(p.T * 18f));
                Vector2 kn = new(1, yb - 2 - k.Coxa * 0.8f);
                return (hip, kn.Round(), new Vector2(kn.X + 2 + w, kn.Y - k.Lamina * 0.8f).Round());
            }
            case GafanhotoFase.Morto:
            {
                Vector2 kn = new(-2, yb - 2 - k.Coxa);
                return (hip, kn.Round(), new Vector2(kn.X + 3, kn.Y - k.Lamina * 0.5f).Round());
            }
            default:
            {
                float d = p.Fase == GafanhotoFase.Preparando ? Mathf.Clamp(p.Dobra, 0, 1) : p.Fase == GafanhotoFase.Saltando ? 1 : 0;
                Vector2 kn = new(-1 - k.Coxa * (1 - 0.2f * d), yb - 3 - k.Joelho * d);
                Vector2 ft = new(kn.X + 3 + d, y0);
                return (hip, kn.Round(), ft.Round());
            }
        }
    }

    /// <summary>The blade's teeth along the tibia and, once the spot is fixed, the glint running along it.</summary>
    private static void Lamina(CanvasItem c, int s, Vector2 knee, Vector2 foot, bool fixo, float t)
    {
        int n = Mathf.Max(2, (int)knee.DistanceTo(foot));
        for (int i = 1; i < n; i += 2)
        {
            var q = knee.Lerp(foot, i / (float)n).Round();
            D(c, s, q.X + (foot.X >= knee.X ? 1 : -1), q.Y, Dente);
        }
        if (!fixo) return;
        D(c, s, knee.X, knee.Y, Brilho);
        var g = knee.Lerp(foot, 0.5f + 0.5f * Mathf.Sin(t * 20f)).Round();
        D(c, s, g.X, g.Y, Brilho);
    }

    private static void Antenas(CanvasItem c, int s, in GafanhotoPose p, float yb)
    {
        // up and forward at rest, flat forward when it fixes you, swept back in the air, limp when dead
        Vector2 a = new(3, yb - 4);
        Vector2 tip = p.Fase switch
        {
            GafanhotoFase.Preparando when p.Fixo => new(9, yb - 5),
            GafanhotoFase.Preparando => new(7, yb - 8),
            GafanhotoFase.Saltando => new(-1, yb - 7),
            GafanhotoFase.Morto => new(7, yb + 1),
            GafanhotoFase.Desequilibrado => new(6, yb - 2 + Mathf.Round(Mathf.Sin(p.T * 9f))),
            _ => new(6 + Mathf.Round(Mathf.Sin(p.T * 3f) * 0.6f), yb - 9),
        };
        Fio(c, s, a, tip, Antena);
        Fio(c, s, a + new Vector2(-1, 0), tip + new Vector2(-2, 1), Antena);
    }

    /// <summary>The open wings in the air: a translucent fan over the back, with two veins.</summary>
    public static void Asas(CanvasItem c, int s, float yb)
    {
        for (int i = 0; i <= 4; i++) Fio(c, s, new Vector2(-1, yb - 3), new Vector2(-7 + i, yb - 9 + i * 0.4f), AsaCor);
        Fio(c, s, new Vector2(-1, yb - 3), new Vector2(-7, yb - 9), AsaVeia);
        Fio(c, s, new Vector2(-1, yb - 3), new Vector2(-3, yb - 8), AsaVeia);
    }

    /// <summary>
    /// The shadow on the ground: an oval that shrinks and fades as the body rises — in the air it stays on the ground,
    /// under the line of the jump, so you can read where it is going to land.
    /// </summary>
    public static void Sombra(CanvasItem c, float altura, float largura)
    {
        float k = 1 - Mathf.Clamp(altura / 40f, 0, 0.55f);
        float w = Mathf.Round(largura * k);
        c.DrawRect(new Rect2(-w / 2, -1, w, 2), new Color(SombraCor, SombraCor.A * (0.6f + 0.4f * k)));
        c.DrawRect(new Rect2(-w / 2 + 1, 1, w - 2, 1), new Color(SombraCor, SombraCor.A * 0.6f * k));
    }

    /// <summary>
    /// The home tuft of tall grass it defends: taller than the ground's tufts, the same blades. <paramref name="frente"/>
    /// draws only the two blades in front of the insect (call it after <see cref="Draw"/>); <paramref name="bend"/> bends
    /// it (it stirs when the grasshopper leaves or lands back in it).
    /// </summary>
    public static void Touceira(CanvasItem c, float bend, bool frente)
    {
        ReadOnlySpan<Vector3> blades = frente
            ? stackalloc Vector3[] { new(-3, 3, 8), new(4, 3, 7) }
            : stackalloc Vector3[] { new(-8, 1, 11), new(-5, 0, 14), new(-1, 0, 13), new(2, 0, 15), new(6, 1, 12), new(9, 1, 10) };
        foreach (var b in blades)
            for (int w = -1; w <= 1; w++)
            {
                float bh = b.Z - Mathf.Abs(w) * 2, bx = b.X + w * 2;
                for (int y = 0; y < bh; y++)
                {
                    float q = y / bh, off = Mathf.Round(bend * q * q + w * q);
                    c.DrawRect(new Rect2(bx + off, b.Y - y, 1, 1), y > bh - 2 ? FolhaLuz : w == 1 ? FolhaEscura : Folha);
                }
            }
    }

    private static void R(PixelPainter pp, int s, float x, float y, float w, float h, Color col) => pp.Rect(s > 0 ? x : -x - w, y, w, h, col);
    private static void D(CanvasItem c, int s, float x, float y, Color col) => c.DrawRect(new Rect2(s > 0 ? Mathf.Round(x) : -Mathf.Round(x) - 1, Mathf.Round(y), 1, 1), col);

    /// <summary>A 1 px line without outline (antennae, wing veins).</summary>
    private static void Fio(CanvasItem c, int s, Vector2 a, Vector2 b, Color col)
    {
        int n = Mathf.Max(1, (int)Mathf.Max(Mathf.Abs(b.X - a.X), Mathf.Abs(b.Y - a.Y)));
        for (int i = 0; i <= n; i++) { var q = a.Lerp(b, i / (float)n); D(c, s, q.X, q.Y, col); }
    }
}
