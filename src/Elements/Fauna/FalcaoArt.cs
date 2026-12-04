using System;
using System.Collections.Generic;
using Godot;

namespace SpiritOfMurin.Elements;

/// <summary>What the hawk is doing, for its drawing (T08g).</summary>
public enum FalcaoFase
{
    /// <summary>Soaring: seen from above, wings spread wide, the tail fanned.</summary>
    Planando,
    /// <summary>The screech before the dive: soaring, head turned, beak open (with the red !).</summary>
    Guinchando,
    /// <summary>The dive: wings folded back, narrow, the talons forward.</summary>
    Mergulho,
    /// <summary>On the ground after the dive, wings open and raised to climb (the opening).</summary>
    Pousado,
    /// <summary>Climbing: wings beating.</summary>
    Subindo,
    /// <summary>Dead (the carcass): on the ground, wings spread flat.</summary>
    Morto,
}

/// <summary>Everything a hawk's drawing needs at one moment (local px: origin at its shadow on the ground).</summary>
public struct FalcaoPose
{
    /// <summary>What it is doing.</summary>
    public FalcaoFase Fase;
    /// <summary>+1 heading right, −1 heading left.</summary>
    public int Lado;
    /// <summary>Seconds running (wing beats, the wind trail).</summary>
    public float T;
    /// <summary>Height above the shadow (px): the bird is drawn this far up.</summary>
    public float Altura;
    /// <summary>True for the Falcão Asas-de-Nuvem (white-blue, the wind trail).</summary>
    public bool AsasDeNuvem;
    /// <summary>0 … 1 through the warning (the red !).</summary>
    public float Aviso;
    /// <summary>True to draw the red ! during the screech.</summary>
    public bool Marca;
    /// <summary>0–1: a white flash after a hit.</summary>
    public float Flash;
    /// <summary>The shape (<c>plains_falcao.json</c> → <c>shape</c>; 0 = the defaults).</summary>
    public FalcaoForma Forma;
    /// <summary>Atelier 05: where it heads on the ground (seen from above the body lies along it: right, left, up or down
    /// the screen, whichever is nearest). Zero = <see cref="Lado"/>, left or right.</summary>
    public Vector2 Rumo;
    /// <summary>Atelier 05: 0 … 1 through the dive (the descent done) or the climb.</summary>
    public float Progresso;
    /// <summary>Atelier 05: seconds in the moment — on the ground, the feet touch first and the wings open after
    /// (<see cref="FalcaoArt.PousoContato"/>, <see cref="FalcaoArt.PousoAbrir"/>).</summary>
    public float NaFase;
    /// <summary>Atelier 05: its circling height (<c>altitude</c>; 0 = 72): the shadow's size and darkness are read against it.</summary>
    public float Teto;
}

/// <summary>The hawk's shape, in data (<c>assets/data/plains/plains_falcao.json</c> → <c>shape</c>).</summary>
public struct FalcaoForma
{
    /// <summary>Body length, px.</summary>
    public float Corpo;
    /// <summary>Half wingspan when soaring, px.</summary>
    public float Asa;
    /// <summary>How far the folded wings stick out in the dive, px.</summary>
    public float AsaMergulho;
    /// <summary>Tail length, px.</summary>
    public float Cauda;
    /// <summary>Beak length, px.</summary>
    public float Bico;
    /// <summary>Talon length, px.</summary>
    public float Garra;
    /// <summary>The shadow's width at full wingspan, px.</summary>
    public float Sombra;

    /// <summary>The values the board was drawn with.</summary>
    public static FalcaoForma Padrao => new() { Corpo = 8, Asa = 11, AsaMergulho = 4, Cauda = 5, Bico = 2, Garra = 2, Sombra = 14 };

    /// <summary>This shape, with any 0 value replaced by the default.</summary>
    public readonly FalcaoForma OuPadrao()
    {
        var d = Padrao;
        return new FalcaoForma
        {
            Corpo = Corpo > 0 ? Corpo : d.Corpo, Asa = Asa > 0 ? Asa : d.Asa, AsaMergulho = AsaMergulho > 0 ? AsaMergulho : d.AsaMergulho,
            Cauda = Cauda > 0 ? Cauda : d.Cauda, Bico = Bico > 0 ? Bico : d.Bico, Garra = Garra > 0 ? Garra : d.Garra, Sombra = Sombra > 0 ? Sombra : d.Sombra,
        };
    }
}


/// <summary>
/// The Falcão-de-Vento (T08g, element standard). In the air it is seen <b>from above</b> — the body along its heading, the
/// wings spread wide across it, the barred tail fanned — and its <b>shadow</b> on the ground repeats the silhouette, smaller
/// and fainter the higher it flies, always crisp, with a faint light rim so it still reads on dark ground. In the
/// <b>dive</b> the wings fold back into a narrow arrow; <b>on the ground</b> after the dive it is seen from the side with
/// its wings open and raised (the opening); climbing, the wings beat. The <b>Falcão Asas-de-Nuvem</b> is white-blue and
/// leaves a faint <b>wind trail</b> behind it in flight and in the dive.
/// Atelier 05, the encounter in three moments, each on the brain's instant:
/// <list type="bullet">
/// <item><b>circling</b> (<c>Soar</c>): the full wingspan, a light leading edge on each wing;</item>
/// <item><b>the warning</b> (<c>Spot</c>, the red !): the body turns along the approach (<see cref="FalcaoPose.Rumo"/>,
/// the dive's line), the wings go <b>rigid and straight</b> and draw in as the warning runs out;</item>
/// <item><b>the dive</b> (<c>Dive</c>): the <b>wrists tucked</b> into a narrow arrow; the feet thrown forward open in the last
/// stretch (<see cref="GarrasDesde"/>), where the talons land (<c>HitPlayer</c> on the dive's last frame);</item>
/// <item><b>on the ground</b> (<c>Ground</c>, the opening): first the <b>feet touch</b> with the wings still folded
/// (<see cref="PousoContato"/>), then the <b>wings open</b> to catch its balance (<see cref="PousoAbrir"/>) and stay up.</item>
/// </list>
/// <b>Where to change it:</b>
/// <list type="bullet">
/// <item>body, wingspan soaring and in the dive, tail, beak, talons, the shadow's width: <c>plains_falcao.json</c> →
/// <c>shape</c> (or Inspeção F → 9); the flight and the warning in <see cref="Voo"/>, the dive in <see cref="Mergulho"/>,
/// the ground pose in <see cref="Pousado"/>, the shadow in <see cref="Sombra"/> (<see cref="SombraCor"/>,
/// <see cref="SombraBorda"/>, <see cref="SombraMinima"/>);</item>
/// <item>the colours: <see cref="Vento"/> (the common one) and <see cref="Nuvem"/> (the rare one); the wind trail in
/// <see cref="Rastro"/> (<see cref="RastroCor"/>);</item>
/// <item>the behaviour: <c>src/Creatures/HawkBrain.cs</c>.</item>
/// </list>
/// </summary>
public static class FalcaoArt
{
    /// <summary>A plumage: back, wing, wing tips, belly, belly streaks, tail, tail bars (also the wings' light leading edge), beak and talons.</summary>
    public readonly record struct Paleta(Color Dorso, Color Asa, Color Pontas, Color Ventre, Color Estrias, Color Cauda, Color Barras, Color Bico);

    /// <summary>The Falcão-de-Vento: brown back, dark tips, pale streaked belly, barred tail, yellow beak base and feet.</summary>
    public static readonly Paleta Vento = new(new("#6b4a32"), new("#5a3e2a"), new("#2e2018"), new("#e8dcc0"), new("#8a6a48"), new("#7a5a3c"), new("#c8b490"), new("#e8c040"));
    /// <summary>The Falcão Asas-de-Nuvem: white-blue, grey-blue tips, pale tail.</summary>
    public static readonly Paleta Nuvem = new(new("#dfe9f2"), new("#c8dcea"), new("#7f9fbe"), new("#f6f9fc"), new("#b4c8dc"), new("#d4e2ee"), new("#9fb8d0"), new("#e8c040"));

    /// <summary>Outline, eye, the wind trail's colour, the shadow (its darkness at the ground; it fades with height), the
    /// shadow's light rim (it makes the shadow read on dark ground and mud).</summary>
    public static readonly Color Contorno = new("#16140f"), Olho = new("#16140f"), RastroCor = new(0.75f, 0.9f, 1f, 0.55f), SombraCor = new(8 / 255f, 10 / 255f, 8 / 255f, 0.5f),
        SombraBorda = new(0.86f, 0.9f, 0.8f, 0.16f);

    /// <summary>Atelier 05: the shadow's size at the circling height, against its size on the ground (the darkness falls the same way, to <see cref="SombraFraca"/>).</summary>
    public const float SombraMinima = 0.7f;
    /// <summary>Atelier 05: the shadow's darkness at the circling height, against <see cref="SombraCor"/>'s.</summary>
    public const float SombraFraca = 0.75f;
    /// <summary>Atelier 05: the share of the dive after which the feet are thrown forward, open.</summary>
    public const float GarrasDesde = 0.8f;
    /// <summary>Atelier 05: seconds on the ground with only the feet down, wings still folded.</summary>
    public const float PousoContato = 0.18f;
    /// <summary>Atelier 05: seconds the wings take to open after the feet touch.</summary>
    public const float PousoAbrir = 0.27f;

    private readonly struct Px { public readonly Rect2 R; public readonly Color C; public readonly bool O; public Px(Rect2 r, Color c, bool o) { R = r; C = c; O = o; } }
    [ThreadStatic] private static List<Px>? _list;
    [ThreadStatic] private static int _side, _axis;
    [ThreadStatic] private static float _dy;

    /// <summary>Atelier 05: which way the body lies on the screen for a heading — 0 across (left/right, by the side),
    /// +1 down the screen, −1 up.</summary>
    public static int Eixo(Vector2 rumo) => rumo.LengthSquared() < 0.01f || Mathf.Abs(rumo.Y) <= Mathf.Abs(rumo.X) ? 0 : rumo.Y > 0 ? 1 : -1;

    // a rect in the bird's frame (x forward, y across) to the screen: mirrored by the side, or turned to head up/down;
    // the edges snapped (LoboArt.Encaixe), the altitude added on the screen's vertical
    private static Rect2 Tela(float x, float y, float w, float h, float dy) =>
        _axis == 0 ? LoboArt.Encaixe(_side < 0 ? -x - w : x, y + dy, w, h)
        : _axis > 0 ? LoboArt.Encaixe(-(y + h), x + dy, h, w)
        : LoboArt.Encaixe(y, -(x + w) + dy, h, w);

    private static void R(float x, float y, float w, float h, Color c, bool outline = true)
    {
        if (w <= 0 || h <= 0) return;
        _list!.Add(new Px(Tela(x, y, w, h, _dy), c, outline));
    }

    private static void Flush(CanvasItem c, float flash)
    {
        foreach (var px in _list!) if (px.O) c.DrawRect(px.R.Grow(1), Contorno);
        foreach (var px in _list!) c.DrawRect(px.R, flash > 0 ? px.C.Lerp(Colors.White, Mathf.Clamp(flash * 3, 0, 0.85f)) : px.C);
        _list.Clear();
    }

    private static void Frame(in FalcaoPose p, float dy)
    {
        _list ??= new List<Px>(); _list.Clear();
        bool side = p.Fase is FalcaoFase.Pousado or FalcaoFase.Morto; // seen from the side on the ground
        _axis = side ? 0 : Eixo(p.Rumo);
        _side = _axis == 0 && !side && p.Rumo.LengthSquared() >= 0.01f ? (p.Rumo.X < 0 ? -1 : 1) : p.Lado < 0 ? -1 : 1;
        _dy = dy;
    }

    /// <summary>Draws the hawk <paramref name="p"/> (its shadow at the origin, the bird <see cref="FalcaoPose.Altura"/> above).</summary>
    public static void Draw(CanvasItem c, FalcaoPose p)
    {
        Sombra(c, p);
        Ave(c, p);
    }

    // the bird as rects in _list
    private static void Montar(in FalcaoPose p, in FalcaoForma k, Paleta pal)
    {
        switch (p.Fase)
        {
            case FalcaoFase.Mergulho: Mergulho(p, k, pal); break;
            case FalcaoFase.Pousado: Pousado(p, k, pal, false); break;
            case FalcaoFase.Morto: Pousado(p, k, pal, true); break;
            default: Voo(p, k, pal); break;
        }
    }

    /// <summary>The bird only (the node draws the shadow on the ground layer and the bird above everything).</summary>
    public static void Ave(CanvasItem c, FalcaoPose p)
    {
        var k = p.Forma.OuPadrao();
        var pal = p.AsasDeNuvem ? Nuvem : Vento;
        Frame(p, -Mathf.Round(p.Altura));
        if (p.AsasDeNuvem && p.Fase is FalcaoFase.Planando or FalcaoFase.Guinchando or FalcaoFase.Mergulho or FalcaoFase.Subindo) Rastro(c, p, k);
        Montar(p, k, pal);
        Flush(c, p.Flash);
        if (p.Marca && p.Fase == FalcaoFase.Guinchando)
        {
            float mx = _axis == 0 ? _side * (k.Corpo / 2 + 1) - (_side < 0 ? 1 : 0) : k.Asa * 0.6f + 2;
            AmeacaArt.Draw(c, new Vector2(mx, _dy - k.Asa * 0.6f - 2), p.Aviso);
        }
    }

    /// <summary>Atelier 05: the box the bird and its shadow fill, outline included (local px) — the Galeria spaces its columns by it.</summary>
    public static Rect2 Caixa(FalcaoPose p)
    {
        var k = p.Forma.OuPadrao();
        Frame(p, -Mathf.Round(p.Altura));
        Montar(p, k, p.AsasDeNuvem ? Nuvem : Vento);
        var box = new Rect2(-k.Sombra / 2 - 1, -k.Sombra / 2 - 1, k.Sombra + 2, k.Sombra + 2);
        foreach (var px in _list!) box = box.Merge(px.O ? px.R.Grow(1) : px.R);
        _list.Clear();
        return box;
    }

    /// <summary>How open the wings are in flight, 0 … 1 of the wingspan: full when circling, drawn in through the warning,
    /// beating when climbing.</summary>
    public static float Envergadura(in FalcaoPose p) => p.Fase switch
    {
        FalcaoFase.Guinchando => Mathf.Lerp(1, 0.6f, Mathf.SmoothStep(0, 1, p.Aviso)),
        FalcaoFase.Subindo => 0.75f + 0.25f * Mathf.Sin(p.T * 14),
        _ => 0.97f + 0.03f * Mathf.Sin(p.T * 2),
    };

    /// <summary>
    /// The flight, seen from above: the body along the heading, the head and beak in front, the wings spread across, the
    /// barred tail fanned behind. Circling, the full span with the light leading edge; in the warning the wings go rigid
    /// and straight, drawing in, and the beak opens (the screech); climbing, the wings beat.
    /// </summary>
    public static void Voo(in FalcaoPose p, in FalcaoForma k, Paleta pal)
    {
        float L = k.Corpo, half = L / 2;
        bool rigid = p.Fase == FalcaoFase.Guinchando;
        float open = Envergadura(p);
        float far = Mathf.Round(k.Asa * open), near = p.Fase == FalcaoFase.Subindo ? Mathf.Round(k.Asa * (1.5f - open)) : far;
        // the tail, fanned and barred (closed narrower when rigid)
        float tw = rigid ? 3 : 4;
        R(-half - k.Cauda, -tw / 2, k.Cauda, tw, pal.Cauda); R(-half - k.Cauda + 1, -tw / 2, 1, tw, pal.Barras, false); R(-half - k.Cauda + 3, -tw / 2, 1, tw, pal.Barras, false);
        for (int side = -1; side <= 1; side += 2)
        {
            float reach = Mathf.Max(2, side < 0 ? far : near);
            for (int row = 1; row <= reach; row++)
            {
                float t = row / reach;
                // soaring: swept and tapering, the dark tips spread like fingers; rigid: a straight, stiff blade
                float edge = rigid ? 1 - 2 * t : 2 - 6 * t * t;
                float chord = rigid ? 4 - 2 * t : 2 + 4 * (1 - t);
                R(edge - chord, side * row, chord, 1, t > .76f ? pal.Pontas : pal.Asa);
                if (t < .68f) R(edge - 1, side * row, 1, 1, pal.Barras, false); // the light leading edge
            }
        }
        // the body and the head
        R(-half, -2, L, 4, pal.Dorso); R(-half + 1, -1, L - 3, 2, pal.Ventre, false); R(-half + 2, 0, 1, 1, pal.Estrias, false); R(-half + 4, -1, 1, 1, pal.Estrias, false);
        R(half - 1, -2, 3, 4, pal.Dorso); R(half + 1, -1, 1, 1, Olho, false);
        R(half + 2, -1, k.Bico, 2, pal.Bico); if (rigid) R(half + 2, 0, k.Bico, 1, Contorno, false);
    }

    /// <summary>The dive: the wrists tucked, the wings folded back into a narrow arrow; in the last stretch
    /// (<see cref="GarrasDesde"/>) the feet thrown forward, talons open.</summary>
    public static void Mergulho(in FalcaoPose p, in FalcaoForma k, Paleta pal)
    {
        float L = k.Corpo + 2, half = L / 2, w = k.AsaMergulho;
        int rows = Mathf.Max(1, Mathf.RoundToInt(w));
        R(-half - k.Cauda + 2, -1, k.Cauda - 1, 2, pal.Cauda);
        for (int row = 1; row <= rows; row++)
        {
            float fold = row / w;
            float front = half - 1 - fold * L;
            float back = -half - 1 - fold * k.Cauda;
            Color feather = row == rows ? pal.Pontas : pal.Asa;
            R(back, -row, front - back, 1, feather);
            R(back, row, front - back, 1, feather);
        }
        // the wrists: the folded wing's foremost knuckle, a pixel out at the shoulder
        int wr = Mathf.Max(1, rows / 2);
        R(half - 1 - wr / w * L, -wr - 1, 2, 1, pal.Asa); R(half - 1 - wr / w * L, wr + 1, 2, 1, pal.Asa);
        R(-half, -2, L, 4, pal.Dorso); R(-half + 1, -1, L - 2, 2, pal.Ventre, false);
        R(half, -1, 2, 3, pal.Dorso); R(half + 1, -1, 1, 1, Olho, false); R(half + 2, -1, k.Bico, 2, pal.Bico);
        if (p.Progresso >= GarrasDesde)
        {
            // the feet forward and open: a talon each side of the head, spread
            float g = k.Garra + 1;
            R(half + 1, -3, g, 1, pal.Bico); R(half + 1, 2, g, 1, pal.Bico);
            R(half + g, -4, 1, 1, pal.Bico); R(half + g, 3, 1, 1, pal.Bico);
        }
        else R(half - 2, -1, 1, 2, pal.Bico, false); // the feet tucked under the body
    }

    /// <summary>
    /// On the ground (side view), the opening: in the first <see cref="PousoContato"/> s the feet touch, talons spread, the
    /// wings still folded down; over <see cref="PousoAbrir"/> s the wings open and rise to catch its balance, then stay
    /// raised, beating a little. Dead: on its side, wings flat.
    /// </summary>
    public static void Pousado(in FalcaoPose p, in FalcaoForma k, Paleta pal, bool morto)
    {
        if (morto)
        {
            R(-k.Asa, -2, k.Asa * 2, 2, pal.Asa); R(-k.Asa, -2, 2, 2, pal.Pontas, false); R(k.Asa - 2, -2, 2, 2, pal.Pontas, false);
            R(-k.Corpo / 2, -4, k.Corpo, 3, pal.Dorso); R(-k.Corpo / 2 - k.Cauda + 1, -3, k.Cauda, 2, pal.Cauda);
            R(k.Corpo / 2, -4, 2, 2, pal.Dorso); R(k.Corpo / 2 + 2, -3, k.Bico, 1, pal.Bico);
            return;
        }
        float open = Mathf.Clamp((p.NaFase - PousoContato) / PousoAbrir, 0, 1); // 0 just landed … 1 wings up
        bool contact = p.NaFase < PousoContato;
        float flap = open >= 1 && Mathf.Sin(p.T * 9) > 0 ? 1 : 0;
        float bodyTop = contact ? -10 : -9; // on landing the legs are still straight under it
        if (open <= 0)
        {
            // just landed: the wings folded down along the body, tips past the tail
            R(-6, bodyTop + 1, 8, 3, pal.Asa); R(-8, bodyTop + 3, 3, 2, pal.Pontas);
        }
        else
        {
            // the wings open level out to the sides first (catching its balance), then rise behind the body, the dark tips up
            for (int row = 0; row < 7; row++)
            {
                float spread = row * k.Asa / 14 * (0.7f + 0.3f * open);
                float chord = 4 - row / 3;
                float yy = bodyTop - row * open + 3 * (1 - open);
                R(-3 - spread, yy + flap, chord, 2, row > 4 ? pal.Pontas : pal.Asa);
                R(2 + spread, yy - flap, chord, 2, row > 4 ? pal.Pontas : pal.Asa);
            }
        }
        // the body, upright, the streaked belly, the tail down behind
        R(-3, bodyTop, 6, 7, pal.Dorso); R(-1, bodyTop + 2, 3, 5, pal.Ventre, false); R(0, bodyTop + 3, 1, 1, pal.Estrias, false); R(1, bodyTop + 5, 1, 1, pal.Estrias, false);
        R(-4, bodyTop + 6, 2, k.Cauda - 1, pal.Cauda); R(-4, bodyTop + 7, 2, 1, pal.Barras, false);
        R(1, bodyTop - 3, 4, 3, pal.Dorso); R(3, bodyTop - 2, 1, 1, Olho, false); R(5, bodyTop - 2, k.Bico, 2, pal.Bico);
        // the legs and talons on the ground: wide open at the touch, gripping after
        float legH = -(bodyTop + 7);
        R(-1, bodyTop + 7, 1, legH, pal.Bico, false); R(1, bodyTop + 7, 1, legH, pal.Bico, false);
        if (contact) { R(-3, -1, 3, 1, pal.Bico); R(1, -1, k.Garra + 2, 1, pal.Bico); }
        else { R(-2, -1, k.Garra + 1, 1, pal.Bico, false); R(1, -1, k.Garra + 1, 1, pal.Bico, false); }
    }

    /// <summary>
    /// The shadow on the ground, at the origin: the bird's silhouette (the wings as open as the bird's, an arrow in the dive,
    /// a spot under it on the ground), always crisp, <b>smaller and fainter the higher it flies</b> — at the circling height
    /// <see cref="SombraMinima"/> of its size and <see cref="SombraFraca"/> of its darkness; the gap between bird and shadow
    /// is the height. A faint light rim (<see cref="SombraBorda"/>) keeps it readable on mud and dark ground.
    /// </summary>
    public static void Sombra(CanvasItem c, FalcaoPose p)
    {
        var k = p.Forma.OuPadrao();
        Frame(p, 0);
        float teto = p.Teto > 0 ? p.Teto : 72;
        float h = Mathf.Clamp(p.Altura / teto, 0, 1.2f);
        float s = Mathf.Lerp(1, SombraMinima, h), a = SombraCor.A * Mathf.Lerp(1, SombraFraca, h);
        var col = new Color(SombraCor, a);
        var marks = new List<Rect2>(3);
        if (p.Fase is FalcaoFase.Pousado or FalcaoFase.Morto) marks.Add(Tela(-k.Sombra / 2, -1, k.Sombra, 3, 0));
        else
        {
            float body = Mathf.Round((k.Corpo + k.Cauda) * s);
            marks.Add(Tela(-body / 2, -1, body, 2, 0));
            if (p.Fase == FalcaoFase.Mergulho) marks.Add(Tela(-2, -2, 3, 4, 0));
            else
            {
                float span = Mathf.Max(3, Mathf.Round(k.Sombra * s * Envergadura(p)));
                marks.Add(Tela(-1, -span / 2, 3, span, 0)); // the wings across the heading
            }
        }
        foreach (var r in marks) c.DrawRect(r.Grow(1), SombraBorda);
        foreach (var r in marks) c.DrawRect(r, col);
    }

    /// <summary>The Asas-de-Nuvem's wind trail: three faint streaks behind it, longer in the dive.</summary>
    public static void Rastro(CanvasItem c, in FalcaoPose p, in FalcaoForma k)
    {
        float len = p.Fase == FalcaoFase.Mergulho ? 16 : 9;
        for (int i = 0; i < 3; i++)
        {
            float y = (i - 1) * 3 + Mathf.Sin(p.T * 3 + i) * 0.6f;
            float x0 = -k.Corpo / 2 - k.Cauda - 2 - i * 2, a = 0.5f - i * 0.12f;
            c.DrawRect(Tela(x0 - len, y, len, 1, _dy), new Color(RastroCor, RastroCor.A * a * 2));
        }
    }
}
