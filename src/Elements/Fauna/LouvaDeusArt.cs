using System;
using Godot;
using SpiritOfMurin.Characters;

namespace SpiritOfMurin.Elements;

/// <summary>What the Louva-a-Deus Jade is doing, for its drawing (T08c).</summary>
public enum LouvaFase
{
    /// <summary>High guard: upright, both blades folded high in front of the head, the wings flared — its defensive posture.</summary>
    Guarda,
    /// <summary>The first strike: the near blade shoots forward (<see cref="LouvaPose.Golpe"/> 0–1).</summary>
    Golpe1,
    /// <summary>The pause between the strikes: the near blade is cocked back, high behind the head — another one is coming.</summary>
    Pausa,
    /// <summary>The second strike: both blades sweep forward and down (<see cref="LouvaPose.Golpe"/> 0–1).</summary>
    Golpe2,
    /// <summary>After the second strike: low, the blades resting on the ground, the head down — the opening.</summary>
    Aberta,
    /// <summary>Walking slowly back to its spot, blades folded low.</summary>
    Andando,
    /// <summary>Dead (the carcass): lying on its side.</summary>
    Morto,
}

/// <summary>Everything the mantis's drawing needs at one moment (local pixels, origin at its feet on the ground).</summary>
public struct LouvaPose
{
    /// <summary>What it is doing.</summary>
    public LouvaFase Fase;
    /// <summary>+1 facing right, −1 facing left.</summary>
    public int Lado;
    /// <summary>Seconds running (antennae, legs).</summary>
    public float T;
    /// <summary>0–1: how far the current strike has gone.</summary>
    public float Golpe;
    /// <summary>0–1: a white flash right after a hit.</summary>
    public float Flash;
    /// <summary>The shape (editable, <c>plains_gafanhoto.json</c> → <c>mantis_shape</c>; 0 = the defaults).</summary>
    public LouvaForma Forma;
}

/// <summary>The mantis's shape, in data (<c>plains_gafanhoto.json</c> → <c>mantis_shape</c>).</summary>
public struct LouvaForma
{
    /// <summary>Height of the raised neck (prothorax) over the body, px.</summary>
    public float Pescoco;
    /// <summary>Length of the blade's thigh (femur), px.</summary>
    public float Braco;
    /// <summary>Length of the blade (tibia), px.</summary>
    public float Lamina;
    /// <summary>Size of the flared wings in the guard, px.</summary>
    public float Asa;

    /// <summary>The values the board was drawn with.</summary>
    public static LouvaForma Padrao => new() { Pescoco = 8, Braco = 5, Lamina = 5, Asa = 7 };

    /// <summary>This shape, with any 0 value replaced by the default.</summary>
    public readonly LouvaForma OuPadrao()
    {
        var d = Padrao;
        return new LouvaForma
        {
            Pescoco = Pescoco > 0 ? Pescoco : d.Pescoco, Braco = Braco > 0 ? Braco : d.Braco, Lamina = Lamina > 0 ? Lamina : d.Lamina, Asa = Asa > 0 ? Asa : d.Asa,
        };
    }
}

/// <summary>
/// The Louva-a-Deus Jade's drawing (T08c, the rare of the Gafanhoto-Lâmina; element standard): a tall jade mantis, upright
/// on a long neck, with two raptorial blades. Each phase has its own silhouette: the <b>high guard</b> (blades folded in
/// front of the head, wings flared in a fan), the <b>first strike</b> (one blade out), the <b>pause</b> (that blade cocked
/// high <i>behind</i> the head — it is going to strike again), the <b>second strike</b> (both blades sweeping low) and the
/// <b>opening</b> (low, blades on the ground, head down).
/// <b>Where to change it:</b>
/// <list type="bullet">
/// <item>the <b>blades</b> (thigh and blade length) and the neck and wings: <c>plains_gafanhoto.json</c> → <c>mantis_shape</c>,
/// or the Inspeção; where each blade is in each phase: <see cref="Bracos"/>;</item>
/// <item>the body, head and legs: <see cref="Draw"/>; the wings: <see cref="Asas"/>;</item>
/// <item>the colours: the constants at the top; the strikes' reach and times, the pause and the recovery:
/// <c>plains_gafanhoto.json</c> → <c>mantis</c>; the behaviour: <c>src/Creatures/MantisBrain.cs</c>.</item>
/// </list>
/// </summary>
public static class LouvaDeusArt
{
    /// <summary>Colours: outline, jade body, its dark, its light, the eyes, antennae.</summary>
    public static readonly Color Contorno = new("#16140f"), Jade = new("#3fae7e"), JadeEscuro = new("#1f6e4c"), JadeLuz = new("#92e6be"),
        Olho = new("#f0eab0"), Antena = new("#1a3a2a");

    /// <summary>The blades' pale edge and teeth, the strike's cut and the flared wings.</summary>
    public static readonly Color LaminaCor = new("#e6f4e4"), Dente = new("#163a28"), Corte = new(0.9f, 1f, 0.94f, 0.9f),
        AsaCor = new(0.7f, 0.95f, 0.82f, 0.72f), AsaVeia = new(0.12f, 0.4f, 0.28f, 0.75f);

    /// <summary>The ground shadow (the same as the other animals).</summary>
    public static readonly Color SombraCor = new(8 / 255f, 10 / 255f, 8 / 255f, 0.35f);

    [ThreadStatic] private static PixelPainter? _paint;

    /// <summary>Draws the mantis on <paramref name="c"/> in <paramref name="p"/>.</summary>
    public static void Draw(CanvasItem c, in LouvaPose p)
    {
        var pp = _paint ??= new PixelPainter();
        var k = p.Forma.OuPadrao();
        int s = p.Lado < 0 ? -1 : 1;
        c.DrawRect(new Rect2(-10, -1, 20, 2), SombraCor);
        if (p.Fase == LouvaFase.Morto) { Morto(c, pp, s); return; }
        if (p.Fase == LouvaFase.Guarda) Asas(c, s, k.Asa, 1f);
        else if (p.Fase == LouvaFase.Pausa) Asas(c, s, k.Asa, 0.5f);
        var (neck, head) = Pescoco(p, k);
        var arms = Bracos(p, k, neck);
        // the far legs and the far blade (dark), then the body, then the near blade
        pp.Line(s * -4, -4, s * -8, 0, JadeEscuro); pp.Line(s * -2, -4, s * 1, 0, JadeEscuro);
        pp.Line(s * arms.FarShoulder.X, arms.FarShoulder.Y, s * arms.FarElbow.X, arms.FarElbow.Y, JadeEscuro, 2);
        pp.Line(s * arms.FarElbow.X, arms.FarElbow.Y, s * arms.FarTip.X, arms.FarTip.Y, JadeEscuro, 1);
        // abdomen with the folded wings on top, the neck, the head
        R(pp, s, -11, -5, 8, 2, Jade);
        R(pp, s, -11, -6, 7, 1, JadeEscuro);
        R(pp, s, -9, -3, 5, 1, JadeLuz);
        pp.Line(s * -3, -5, s * neck.X, neck.Y, Jade, 2);
        R(pp, s, head.X - 1, head.Y - 2, 4, 2, Jade);
        R(pp, s, head.X, head.Y, 2, 1, Jade);
        pp.Line(s * -5, -4, s * -3, 0, Jade); // the near hind leg
        pp.Line(s * arms.Shoulder.X, arms.Shoulder.Y, s * arms.Elbow.X, arms.Elbow.Y, Jade, 2);
        pp.Line(s * arms.Elbow.X, arms.Elbow.Y, s * arms.Tip.X, arms.Tip.Y, LaminaCor, 1);
        pp.Flush(c, Contorno, p.Flash > 0.5f ? Colors.White : null);
        // details without outline: eyes, antennae, teeth along the thighs, the strike's cut
        D(c, s, head.X - 1, head.Y - 2, Olho); D(c, s, head.X + 2, head.Y - 2, Olho);
        var ant = p.Fase == LouvaFase.Aberta ? new Vector2(6, 3) : p.Fase == LouvaFase.Pausa ? new Vector2(2, -6) : new Vector2(4, -6);
        Fio(c, s, head + new Vector2(1, -2), head + ant, Antena);
        Fio(c, s, head + new Vector2(0, -2), head + ant + new Vector2(-2, 1), Antena);
        Dentes(c, s, arms.Shoulder, arms.Elbow);
        if (p.Fase is LouvaFase.Golpe1 or LouvaFase.Golpe2 && p.Golpe > 0.75f)
        {
            var tip = arms.Tip;
            for (int i = 0; i < 5; i++) D(c, s, tip.X - 2 + i, tip.Y + 2 - Mathf.Round(i * 0.6f) + (i == 0 ? 1 : 0), Corte);
            if (p.Fase == LouvaFase.Golpe2) for (int i = 0; i < 5; i++) D(c, s, tip.X - 4 + i, tip.Y + 4 - Mathf.Round(i * 0.4f), Corte);
        }
        if (p.Flash > 0 && p.Flash <= 0.5f) c.DrawRect(new Rect2(s > 0 ? -11 : -4, head.Y - 2, 15, -head.Y + 2), new Color(1, 1, 1, p.Flash * 1.6f));
    }

    /// <summary>The top of the neck and the head of each phase, facing right: upright in the guard, leaning back in the pause, low in the opening.</summary>
    public static (Vector2 Neck, Vector2 Head) Pescoco(in LouvaPose p, in LouvaForma k)
    {
        float h = 5 + k.Pescoco;
        Vector2 neck = p.Fase switch
        {
            LouvaFase.Pausa => new(-1, -h),
            LouvaFase.Golpe1 or LouvaFase.Golpe2 => new(1 + Mathf.Round(p.Golpe), -h + Mathf.Round(2 * p.Golpe)),
            LouvaFase.Aberta => new(3, -h * 0.55f),
            LouvaFase.Andando => new(1, -h + 2),
            _ => new(0, -h),
        };
        neck = neck.Round();
        return (neck, neck + new Vector2(1, -1));
    }

    /// <summary>
    /// Where each blade is (shoulder, elbow, tip; near and far), facing right — the pose that tells the phase. The near
    /// blade strikes first and is the one cocked back in the pause; both sweep in the second strike.
    /// </summary>
    public static (Vector2 Shoulder, Vector2 Elbow, Vector2 Tip, Vector2 FarShoulder, Vector2 FarElbow, Vector2 FarTip) Bracos(in LouvaPose p, LouvaForma k, Vector2 neck)
    {
        Vector2 sh = neck + new Vector2(0, 3);
        (Vector2 E, Vector2 T) guarda = (sh + new Vector2(k.Braco * 0.6f, -k.Braco * 0.6f), sh + new Vector2(k.Braco * 0.6f - 1, -k.Braco * 0.6f + k.Lamina * 0.8f));
        (Vector2 E, Vector2 T) Fora(float g, float baixo)
        {
            var e = guarda.E.Lerp(sh + new Vector2(k.Braco, -1 + baixo), g);
            var t = guarda.T.Lerp(e + new Vector2(k.Lamina, k.Lamina * (0.5f + baixo * 0.2f)), g);
            return (e, t);
        }
        // cocked back: the elbow high behind the head, the blade raised like a scythe above it
        (Vector2 E, Vector2 T) recolhida = (sh + new Vector2(-3, -k.Braco - 3), sh + new Vector2(-3 + k.Lamina * 0.6f, -k.Braco - 3 - k.Lamina * 0.6f));
        (Vector2 E, Vector2 T) baixa = (sh + new Vector2(k.Braco * 0.6f, k.Braco * 0.5f), new Vector2(sh.X + k.Braco * 0.6f + 2, 0));
        (Vector2 E, Vector2 T) near, far;
        switch (p.Fase)
        {
            case LouvaFase.Golpe1: near = Fora(Mathf.Clamp(p.Golpe, 0, 1), 0); far = guarda; break;
            case LouvaFase.Pausa: near = recolhida; far = guarda; break;
            case LouvaFase.Golpe2:
            {
                float g = Mathf.Clamp(p.Golpe, 0, 1);
                var a = Fora(g, 2);
                near = (recolhida.E.Lerp(a.E, g), recolhida.T.Lerp(a.T, g));
                far = Fora(g, 3);
                break;
            }
            case LouvaFase.Aberta: near = baixa; far = (baixa.E + new Vector2(1, 0), baixa.T + new Vector2(2, 0)); break;
            case LouvaFase.Andando: near = (sh + new Vector2(2, 1), sh + new Vector2(3, 4)); far = (near.E + new Vector2(1, 0), near.T + new Vector2(1, 0)); break;
            default: near = guarda; far = (guarda.E + new Vector2(1, 0), guarda.T + new Vector2(1, 0)); break;
        }
        return (sh.Round(), near.E.Round(), near.T.Round(), (sh + new Vector2(1, 0)).Round(), far.E.Round(), far.T.Round());
    }

    /// <summary>The wings flared over the back (the guard's defensive display): a translucent fan, <paramref name="open"/> 0–1.</summary>
    public static void Asas(CanvasItem c, int s, float size, float open)
    {
        Vector2 root = new(-5, -6);
        for (int i = 0; i <= 5; i++)
        {
            float a = Mathf.DegToRad(-160 + i * 16 * open);
            Fio(c, s, root, root + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * size, AsaCor);
        }
        Fio(c, s, root, root + new Vector2(Mathf.Cos(Mathf.DegToRad(-150)), Mathf.Sin(Mathf.DegToRad(-150))) * size, AsaVeia);
        Fio(c, s, root, root + new Vector2(Mathf.Cos(Mathf.DegToRad(-160 + 64 * open)), Mathf.Sin(Mathf.DegToRad(-160 + 64 * open))) * size, AsaVeia);
    }

    private static void Morto(CanvasItem c, PixelPainter pp, int s)
    {
        R(pp, s, -10, -3, 14, 2, JadeEscuro);
        R(pp, s, -9, -2, 7, 1, JadeLuz);
        R(pp, s, 4, -4, 3, 2, Jade);
        pp.Line(s * 2, -2, s * 6, 0, LaminaCor); pp.Line(s * -3, -2, s * -5, 0, JadeEscuro); pp.Line(s * -6, -2, s * -9, 0, JadeEscuro);
        pp.Flush(c, Contorno);
    }

    private static void Dentes(CanvasItem c, int s, Vector2 a, Vector2 b)
    {
        int n = Mathf.Max(2, (int)a.DistanceTo(b));
        for (int i = 1; i < n; i += 2) { var q = a.Lerp(b, i / (float)n).Round(); D(c, s, q.X, q.Y + 1, Dente); }
    }

    private static void R(PixelPainter pp, int s, float x, float y, float w, float h, Color col) => pp.Rect(s > 0 ? x : -x - w, y, w, h, col);
    private static void D(CanvasItem c, int s, float x, float y, Color col) => c.DrawRect(new Rect2(s > 0 ? Mathf.Round(x) : -Mathf.Round(x) - 1, Mathf.Round(y), 1, 1), col);

    private static void Fio(CanvasItem c, int s, Vector2 a, Vector2 b, Color col)
    {
        int n = Mathf.Max(1, (int)Mathf.Max(Mathf.Abs(b.X - a.X), Mathf.Abs(b.Y - a.Y)));
        for (int i = 0; i <= n; i++) { var q = a.Lerp(b, i / (float)n); D(c, s, q.X, q.Y, col); }
    }
}
