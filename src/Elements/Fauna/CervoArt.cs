using System;
using System.Collections.Generic;
using Godot;

namespace SpiritOfMurin.Elements;

/// <summary>Who the deer is, for its drawing (T08e).</summary>
public enum CervoPapel
{
    /// <summary>A doe: slender, no antlers, white rump.</summary>
    Femea,
    /// <summary>A fawn: small, rufous, white spots on the back, big ears.</summary>
    Filhote,
    /// <summary>An antlered stag: bigger, darker, a thick neck with a mane and the antlers.</summary>
    Macho,
}

/// <summary>What a deer is doing, for its drawing.</summary>
public enum CervoFase
{
    /// <summary>Head down to the grass.</summary>
    Pastando,
    /// <summary>Head up, looking about.</summary>
    Olhando,
    /// <summary>Walking a few steps.</summary>
    Andando,
    /// <summary>A light trot (a fawn catching up; a stag going to its post).</summary>
    Trotando,
    /// <summary>The alert: head high, ears forward, the white tail raised.</summary>
    Alerta,
    /// <summary>Running in bounds, the white tail up.</summary>
    Correndo,
    /// <summary>A stag at its post: hooves planted wide, antlers half lowered toward the player.</summary>
    Firme,
    /// <summary>A stag announcing the charge: a front hoof pawing, the head right down, the antlers pointed forward.</summary>
    Aviso,
    /// <summary>The charge: low and stretched, antlers forward.</summary>
    Investida,
    /// <summary>After the charge: head up, mouth open, a breath of steam (the opening).</summary>
    Recuperando,
    /// <summary>Lying down at night, legs folded.</summary>
    Deitado,
    /// <summary>Dead (the carcass): on its side.</summary>
    Morto,
}

/// <summary>Everything a deer's drawing needs at one moment (local pixels, origin at its feet on the ground).</summary>
public struct CervoPose
{
    /// <summary>Who it is.</summary>
    public CervoPapel Papel;
    /// <summary>What it is doing.</summary>
    public CervoFase Fase;
    /// <summary>+1 facing right, −1 facing left.</summary>
    public int Lado;
    /// <summary>Seconds running (the gait, breathing, the tail).</summary>
    public float T;
    /// <summary>True for the Cervo de Cristal (translucent antlers with Ki inside).</summary>
    public bool Cristal;
    /// <summary>0 … 1: the Ki inside the crystal antlers.</summary>
    public float Brilho;
    /// <summary>True at dusk: the Ki rises from the crystal in threads (the hint for whoever stops to watch).</summary>
    public bool Entardecer;
    /// <summary>0 … 1: how far into the warning (the pawing hoof).</summary>
    public float Aviso;
    /// <summary>0–1: a white flash right after a hit.</summary>
    public float Flash;
    /// <summary>0–0.3: a spark on the antlers (a blow turned aside).</summary>
    public float Faisca;
    /// <summary>The shape (editable, <c>plains_cervo.json</c> → <c>shape</c>; 0 = the defaults).</summary>
    public CervoForma Forma;
}

/// <summary>The deer's shape, in data (<c>assets/data/plains/plains_cervo.json</c> → <c>shape</c>).</summary>
public struct CervoForma
{
    /// <summary>Adult body length, px.</summary>
    public float Corpo;
    /// <summary>Adult leg length, px.</summary>
    public float Perna;
    /// <summary>Neck length, px.</summary>
    public float Pescoco;
    /// <summary>Head length, px.</summary>
    public float Cabeca;
    /// <summary>Height of the stag's antlers, px.</summary>
    public float Galhada;
    /// <summary>Tines on each antler beam.</summary>
    public float Pontas;
    /// <summary>The fawn's size as a fraction of an adult.</summary>
    public float Filhote;

    /// <summary>The values the board was drawn with.</summary>
    public static CervoForma Padrao => new() { Corpo = 16, Perna = 9, Pescoco = 7, Cabeca = 5, Galhada = 9, Pontas = 3, Filhote = 0.62f };

    /// <summary>This shape, with any 0 value replaced by the default.</summary>
    public readonly CervoForma OuPadrao()
    {
        var d = Padrao;
        return new CervoForma
        {
            Corpo = Corpo > 0 ? Corpo : d.Corpo, Perna = Perna > 0 ? Perna : d.Perna, Pescoco = Pescoco > 0 ? Pescoco : d.Pescoco, Cabeca = Cabeca > 0 ? Cabeca : d.Cabeca,
            Galhada = Galhada > 0 ? Galhada : d.Galhada, Pontas = Pontas > 0 ? Pontas : d.Pontas, Filhote = Filhote > 0 ? Filhote : d.Filhote,
        };
    }
}

/// <summary>
/// The Cervos da Planície (T08e, element standard), seen from the side like the other animals. The <b>doe</b> is slender and
/// warm brown, with a pale belly, a white rump and a short tail that flags white on the alert; the <b>fawn</b> is small and
/// rufous with white spots along its back and big ears; the <b>stag</b> is bigger and darker, with a thick maned neck and
/// branching antlers; the <b>Cervo de Cristal</b> has translucent antlers with a soft Ki inside (a doe chosen as the rare
/// one grows short crystal spikes). Each moment reads by its silhouette: head down grazing, head high and tail up on the
/// alert, bounding in flight; the stag planted with the antlers half down (Firme), pawing with the antlers pointed at you
/// (Aviso — the one about to charge), low and stretched in the charge, head up and steaming in the recovery.
/// <b>Where to change it:</b>
/// <list type="bullet">
/// <item><b>Doe's body and proportions</b>: <c>plains_cervo.json</c> → <c>shape</c> (corpo, perna, pescoco, cabeca) or the
/// Inspeção (F → 7); the body in <see cref="Corpo"/>, the legs in <see cref="Pernas"/>, the head and ears in <see cref="Cabeca"/>;</item>
/// <item><b>Fawn's proportions and spots</b>: <c>shape.filhote</c> (its size) and <see cref="Manchas"/> (where the spots go, their colour <see cref="Mancha"/>);</item>
/// <item><b>Stag's neck, legs and antlers</b>: <see cref="MachoEscala"/>, <see cref="Juba"/> (the maned neck), <see cref="Galhada"/>
/// (the beams and tines; <c>shape.galhada</c> and <c>shape.pontas</c>);</item>
/// <item><b>Cervo de Cristal's antlers and Ki colours</b>: <see cref="Cristal"/>, <see cref="CristalBorda"/>, <see cref="Ki"/>,
/// <see cref="KiNucleo"/>; the dusk threads in <see cref="FiosDeKi"/>;</item>
/// <item>the coats: the colours at the top; the behaviour: <c>src/Creatures/DeerHerdBrain.cs</c>.</item>
/// </list>
/// </summary>
public static class CervoArt
{
    /// <summary>Colours of the doe: outline, coat, its dark (back), belly, white rump and tail flag, muzzle and hooves, eye.</summary>
    public static readonly Color Contorno = new("#16140f"), Pelo = new("#9a6a3e"), PeloEscuro = new("#6e4a2a"), Barriga = new("#d8c09a"),
        Garupa = new("#efe6d2"), Focinho = new("#3a2a1e"), Olho = new("#16140f"), Cascos = new("#2a1e16");

    /// <summary>Colours of the stag: coat, its dark, the mane, the antlers and their shade.</summary>
    public static readonly Color PeloMacho = new("#7e5634"), PeloMachoEscuro = new("#54381f"), Juba = new("#4a321e"),
        GalhadaCor = new("#d9c9a3"), GalhadaSombra = new("#9c8862");

    /// <summary>Colours of the fawn: coat, its dark, the white spots.</summary>
    public static readonly Color PeloFilhote = new("#b47a44"), PeloFilhoteEscuro = new("#8a5a30"), Mancha = new("#f2e8d2");

    /// <summary>The Cervo de Cristal: the translucent antler, its edge, the Ki inside and the Ki's bright core.</summary>
    public static readonly Color Cristal = new(0.78f, 0.95f, 0.97f, 0.55f), CristalBorda = new("#7fd3da"), Ki = new("#8ff7e4"), KiNucleo = new("#ffffff");

    /// <summary>The ground shadow, the dust of the pawing and the breath of the recovery.</summary>
    public static readonly Color SombraCor = new(8 / 255f, 10 / 255f, 8 / 255f, 0.35f), Poeira = new(0.78f, 0.72f, 0.56f, 0.8f), Vapor = new(0.95f, 0.95f, 0.92f, 0.6f);

    /// <summary>The stag's size against a doe's (body length, legs).</summary>
    public const float MachoEscala = 1.12f;

    /// <summary>Where the fawn's spots sit along its back (fractions of the body length from the rump, and px below the back line).</summary>
    public static readonly (float X, float Y)[] Manchas = { (0.18f, 1), (0.34f, 2), (0.5f, 1), (0.64f, 2), (0.8f, 1), (0.42f, 3) };

    // ---- the painter: outlines first, then the fills, mirrored by the side the deer faces ----

    private readonly struct Px { public readonly Rect2 R; public readonly Color C; public readonly bool Outline; public Px(Rect2 r, Color c, bool o) { R = r; C = c; Outline = o; } }
    [ThreadStatic] private static List<Px>? _list;
    [ThreadStatic] private static int _side;
    [ThreadStatic] private static float _flash;

    private static void R(float x, float y, float w, float h, Color c, bool outline = true)
    {
        if (w <= 0 || h <= 0) return;
        float X = _side < 0 ? -x - w : x;
        _list!.Add(new Px(new Rect2(Mathf.Round(X), Mathf.Round(y), Mathf.Max(1, Mathf.Round(w)), Mathf.Max(1, Mathf.Round(h))), c, outline));
    }

    // a 1-px line in steps (antler beams), outlined
    private static void L(float x0, float y0, float x1, float y1, Color c, bool outline = true)
    {
        int n = Mathf.Max(1, Mathf.RoundToInt(Mathf.Max(Mathf.Abs(x1 - x0), Mathf.Abs(y1 - y0))));
        for (int i = 0; i <= n; i++) R(Mathf.Lerp(x0, x1, (float)i / n), Mathf.Lerp(y0, y1, (float)i / n), 1, 1, c, outline);
    }

    /// <summary>Draws the deer <paramref name="p"/> on <paramref name="c"/> (origin at its feet).</summary>
    public static void Draw(CanvasItem c, CervoPose p)
    {
        var k = p.Forma.OuPadrao();
        _list ??= new List<Px>(); _side = p.Lado < 0 ? -1 : 1; _flash = p.Flash; _kiHas = false;
        float f = p.Papel switch { CervoPapel.Filhote => k.Filhote, CervoPapel.Macho => MachoEscala, _ => 1 };
        float L_ = Mathf.Round(k.Corpo * f), leg = Mathf.Round(k.Perna * f), neck = Mathf.Max(3, Mathf.Round(k.Pescoco * (p.Papel == CervoPapel.Filhote ? 0.75f : f)));
        float head = Mathf.Max(3, Mathf.Round(k.Cabeca * (p.Papel == CervoPapel.Filhote ? 0.85f : 1)));
        float bh = p.Papel == CervoPapel.Filhote ? 4 : p.Papel == CervoPapel.Macho ? 7 : 6; // body height
        var (coat, dark) = p.Papel switch { CervoPapel.Macho => (PeloMacho, PeloMachoEscuro), CervoPapel.Filhote => (PeloFilhote, PeloFilhoteEscuro), _ => (Pelo, PeloEscuro) };

        // the shadow on the ground
        c.DrawRect(new Rect2(-L_ / 2 - 2, -1, L_ + 4, 3), SombraCor);

        if (p.Fase == CervoFase.Morto) { Morto(p, k, L_, leg, bh, coat, dark, head); Flush(c); return; }
        if (p.Fase == CervoFase.Deitado) { Deitado(p, k, L_, leg, bh, coat, dark, neck, head); Flush(c); Ki_(c, p); return; }

        bool run = p.Fase is CervoFase.Correndo or CervoFase.Investida;
        float bob = run ? (Mathf.Sin(p.T * 14) > 0 ? -2 : 0) : p.Fase == CervoFase.Trotando ? (Mathf.Sin(p.T * 10) > 0 ? -1 : 0) : 0;
        float low = p.Fase switch { CervoFase.Investida => 2, CervoFase.Aviso => 1, CervoFase.Firme => 0, _ => 0 };
        float top = -(leg + bh) + bob + low; // the body's top
        Pernas(p, L_, leg, top + bh, coat, dark);
        Corpo(p, L_, top, bh, coat, dark);
        if (p.Papel == CervoPapel.Filhote) ManchasNoDorso(L_, top);
        Cauda(p, L_, top);
        Cabeca(p, k, L_, top, bh, neck, head, coat, dark, f);
        Flush(c);
        Ki_(c, p);
        Extras(c, p, L_, top);
    }

    private static void Flush(CanvasItem c)
    {
        foreach (var px in _list!) if (px.Outline) c.DrawRect(px.R.Grow(1), Contorno);
        foreach (var px in _list!) c.DrawRect(px.R, _flash > 0 ? px.C.Lerp(Colors.White, Mathf.Clamp(_flash * 3, 0, 0.85f)) : px.C);
        _list.Clear();
    }

    /// <summary>The body: a long barrel, the dark back, the pale belly.</summary>
    public static void Corpo(in CervoPose p, float L, float top, float bh, Color coat, Color dark)
    {
        float x = -L / 2;
        if (p.Fase == CervoFase.Investida) { x -= 1; L += 2; }
        R(x, top + 1, L, bh - 2, coat);
        R(x + 2, top, L - 5, 2, coat);
        R(x + 1, top + 2, 3, bh - 2, dark);
        R(x + L - 5, top + 1, 4, bh, coat);
        R(x + 2, top, L * 0.35f, 1, Barriga, false);
        R(x + 4, top + bh - 2, L - 9, 1, Barriga, false);
        R(x, top + 2, 2, bh - 3, Garupa, false); // the white rump
    }

    /// <summary>The legs for each pose (stride, bounds, planted, the pawing hoof).</summary>
    public static void Pernas(in CervoPose p, float L, float leg, float bodyBottom, Color coat, Color dark)
    {
        float fx = L / 2 - 3, bx = -L / 2 + 2; // front and back legs' x
        void Leg(float x, float dx, float lift, Color col)
        {
            float hoof = x + dx, ankle = -1 - lift;
            float joint = x < 0 ? x - 2 : x + 1;
            float jointY = Mathf.Lerp(bodyBottom, ankle, 0.48f);
            CervoArt.L(x, bodyBottom, joint, jointY, col);
            CervoArt.L(joint, jointY, hoof, ankle, col);
            R(hoof, ankle, 2, 1, Cascos, false);
        }
        switch (p.Fase)
        {
            case CervoFase.Correndo:
            case CervoFase.Investida:
            {
                bool gather = Mathf.Sin(p.T * 14) > 0;
                if (gather) { Leg(fx - 2, 0, 2, coat); Leg(fx - 4, 0, 1, dark); Leg(bx + 2, 0, 2, coat); Leg(bx + 4, 0, 1, dark); }
                else
                {
                    // stretched: the front legs reaching forward, the back ones pushing behind
                    R(fx, bodyBottom, 4, 1.6f, coat); R(fx + 3, bodyBottom + 1, 1.6f, 2, dark); R(fx + 4, bodyBottom + 3, 2, 1, Cascos, false);
                    R(bx - 4, bodyBottom, 4, 1.6f, coat); R(bx - 5, bodyBottom + 1, 1.6f, 2, dark); R(bx - 6, bodyBottom + 3, 2, 1, Cascos, false);
                }
                break;
            }
            case CervoFase.Firme:
                Leg(fx + 1, 0, 0, coat); Leg(fx - 2, 0, 0, dark); Leg(bx - 1, 0, 0, coat); Leg(bx + 2, 0, 0, dark); // planted wide
                break;
            case CervoFase.Aviso:
            {
                float paw = Mathf.Sin(p.T * 12) > 0 ? 2 : 0; // the front hoof scraping the ground
                Leg(fx + 1, 0, paw, coat); Leg(fx - 2, 0, 0, dark); Leg(bx - 1, 0, 0, coat); Leg(bx + 2, 0, 0, dark);
                break;
            }
            case CervoFase.Andando:
            case CervoFase.Trotando:
            {
                float s = Mathf.Sin(p.T * (p.Fase == CervoFase.Trotando ? 12 : 7));
                float a = s > 0 ? 1 : -1;
                Leg(fx, a, s > 0.3f ? 1 : 0, coat); Leg(fx - 2, -a, s < -0.3f ? 1 : 0, dark); Leg(bx, -a, s < -0.3f ? 1 : 0, coat); Leg(bx + 2, a, s > 0.3f ? 1 : 0, dark);
                break;
            }
            default:
                Leg(fx, 0, 0, coat); Leg(fx - 2, 0, 0, dark); Leg(bx, 0, 0, coat); Leg(bx + 2, 0, 0, dark);
                break;
        }
    }

    /// <summary>The fawn's white spots along its back (<see cref="Manchas"/>).</summary>
    public static void ManchasNoDorso(float L, float top)
    {
        foreach (var (x, y) in Manchas) R(-L / 2 + L * x, top + y, 1, 1, Mancha, false);
    }

    /// <summary>The tail: short and dark at rest; raised, showing white, on the alert and in flight.</summary>
    public static void Cauda(in CervoPose p, float L, float top)
    {
        bool flag = p.Fase is CervoFase.Alerta or CervoFase.Correndo;
        if (flag) { R(-L / 2 - 2, top - 3, 2, 4, Garupa); R(-L / 2 - 2, top - 3, 2, 1, PeloEscuro, false); }
        else R(-L / 2 - 1, top + 1, 2, 3, p.Papel == CervoPapel.Macho ? PeloMachoEscuro : PeloEscuro);
    }

    /// <summary>The neck, head, ears and, for the stag, the mane and the antlers — placed for each pose.</summary>
    public static void Cabeca(in CervoPose p, in CervoForma k, float L, float top, float bh, float neck, float head, Color coat, Color dark, float f)
    {
        float nx = L / 2 - 3; // the neck's root at the front of the body
        float hx, hy; // the head's top-left
        bool macho = p.Papel == CervoPapel.Macho;
        float nw = macho ? 4 : 3;
        switch (p.Fase)
        {
            case CervoFase.Pastando:
                // the neck down to the grass, the muzzle on the ground
                R(nx + 1, top + 1, nw, -top - 3, coat); if (macho) R(nx + 1, top + 2, 1, -top - 5, Juba, false);
                hx = nx + 2; hy = -4;
                R(hx, hy, head, 3, coat); R(hx + head - 1, hy + 1, 1, 2, Focinho, false); R(hx + 1, hy, 1, 1, Olho, false);
                R(hx - 1, hy - 2, 1, 2, dark); // an ear
                if (macho || p.Cristal) Galhada(p, k, hx - 1, hy, f, 1); // the antlers lie back over the grass
                return;
            case CervoFase.Firme:
            case CervoFase.Aviso:
            case CervoFase.Investida:
                // the head lowered forward: the antlers pointed at the player (fully in the warning and the charge)
                R(nx + 1, top - 1, nw, 3, coat); if (macho) R(nx + 1, top - 1, nw, 1, Juba, false);
                hx = nx + nw; hy = p.Fase == CervoFase.Firme ? top - 2 : top + 1;
                R(hx, hy, head, 3, coat); R(hx + head - 1, hy + 1, 1, 2, Focinho, false); R(hx + 1, hy, 1, 1, Olho, false);
                R(hx, hy - 2, 1, 2, dark);
                if (macho || p.Cristal) Galhada(p, k, hx, hy, f, p.Fase == CervoFase.Firme ? 2 : 3);
                return;
            case CervoFase.Correndo:
                // stretched forward
                R(nx + 1, top - 3, nw, 4, coat); if (macho) R(nx + 1, top - 3, 1, 4, Juba, false);
                hx = nx + nw; hy = top - 4;
                R(hx, hy, head, 3, coat); R(hx + head - 1, hy + 1, 1, 2, Focinho, false); R(hx + 1, hy, 1, 1, Olho, false);
                R(hx - 1, hy - 2, 1, 2, dark); R(hx, hy - 2, 1, 1, dark);
                if (macho || p.Cristal) Galhada(p, k, hx, hy, f, 0);
                return;
            default:
            {
                // head up (looking, walking, the alert, the recovery): the neck nearly upright
                float lift = p.Fase == CervoFase.Alerta ? 1 : 0;
                R(nx, top - neck - lift, nw, neck + lift + 1, coat); if (macho) R(nx, top - neck + 1, 1, neck, Juba, false);
                R(nx + nw - 1, top - neck + 2, 1, neck - 2, Barriga, false); // the pale throat
                hx = nx + 1; hy = top - neck - lift - 2;
                R(hx, hy, head, 3, coat); R(hx + head - 1, hy + 1, 1, 2, Focinho, false); R(hx + 1, hy, 1, 1, Olho, false);
                // the ears: up and forward on the alert; big on a fawn
                float eh = p.Papel == CervoPapel.Filhote ? 3 : 2;
                if (p.Fase == CervoFase.Alerta) { R(hx, hy - eh, 1, eh, dark); R(hx + 1, hy - eh, 1, eh, coat); }
                else { R(hx - 1, hy - eh + 1, 1, eh, dark); R(hx - 2, hy - eh + 1, 1, 1, dark); }
                if (p.Fase == CervoFase.Recuperando) R(hx + head - 1, hy + 2, 1, 1, Contorno, false); // the open mouth
                if (macho || p.Cristal) Galhada(p, k, hx, hy, f, 0);
                return;
            }
        }
    }

    /// <summary>
    /// The antlers on the head at (<paramref name="hx"/>, <paramref name="hy"/>): two beams with tines (<c>shape.galhada</c>,
    /// <c>shape.pontas</c>). <paramref name="tilt"/>: 0 upright, 1 lying back (grazing), 2 half forward (Firme), 3 straight
    /// forward (warning, charge). The Cervo de Cristal's are translucent, with the Ki inside; a doe chosen as the rare one
    /// grows two short crystal spikes.
    /// </summary>
    public static void Galhada(in CervoPose p, in CervoForma k, float hx, float hy, float f, int tilt)
    {
        bool macho = p.Papel == CervoPapel.Macho;
        float H = macho ? Mathf.Round(k.Galhada * f) : 4; // a crystal doe's spikes are short
        int tines = macho ? Mathf.Clamp(Mathf.RoundToInt(k.Pontas), 1, 5) : 1;
        Color beam = p.Cristal ? Cristal : GalhadaCor, shade = p.Cristal ? CristalBorda : GalhadaSombra;
        // the beam's direction for the tilt (x forward, y up = negative)
        var (dx, dy) = tilt switch { 1 => (-0.8f, -0.6f), 2 => (0.7f, -0.7f), 3 => (1f, -0.15f), _ => (-0.25f, -1f) };
        for (int b = 0; b < 2; b++)
        {
            float ox = hx + 1 + b * 2, oy = hy;
            float ex = ox + dx * H, ey = oy + dy * H;
            L(ox, oy, ex, ey, b == 0 ? shade : beam, !p.Cristal || b == 1);
            // tines: short spurs off the beam, forward of it
            for (int t = 1; t <= tines; t++)
            {
                float u = (float)t / (tines + 1);
                float tx = Mathf.Lerp(ox, ex, u), ty = Mathf.Lerp(oy, ey, u);
                float px = -dy, py = dx; // perpendicular, toward the front/top
                if (px < 0) { px = -px; py = -py; }
                L(tx, ty, tx + px * 2.5f, ty + py * 2.5f - 1, beam, !p.Cristal);
            }
        }
        if (p.Cristal)
        {
            // the Ki inside: a soft line of light along each beam, brighter with the glow
            float a = 0.35f + 0.65f * Mathf.Clamp(p.Brilho, 0, 1);
            for (int b = 0; b < 2; b++)
            {
                float ox = hx + 1 + b * 2, oy = hy;
                for (float u = 0.2f; u <= 0.8f; u += 0.3f) R(ox + dx * H * u, oy + dy * H * u, 1, 1, new Color(Ki, a), false);
            }
            _kiTip = new Vector2(hx + 2 + dx * H, hy + dy * H);
            _kiHas = true;
        }
    }

    [ThreadStatic] private static Vector2 _kiTip;
    [ThreadStatic] private static bool _kiHas;

    // the Cervo de Cristal's Ki: a soft halo at the antlers' tips; at dusk, threads rising (drawn over the outline)
    private static void Ki_(CanvasItem c, in CervoPose p)
    {
        if (!_kiHas || !p.Cristal) { _kiHas = false; return; }
        _kiHas = false;
        float x = _side < 0 ? -_kiTip.X - 1 : _kiTip.X, y = _kiTip.Y;
        float a = Mathf.Clamp(p.Brilho, 0, 1);
        c.DrawCircle(new Vector2(x, y + 2), 3 + 2 * a, new Color(Ki, 0.08f + 0.18f * a));
        c.DrawRect(new Rect2(Mathf.Round(x), Mathf.Round(y), 1, 1), new Color(KiNucleo, 0.4f + 0.6f * a));
        if (p.Entardecer) FiosDeKi(c, new Vector2(x, y), p.T, a);
    }

    /// <summary>The dusk hint: three threads of Ki rising from the crystal antlers and fading, stronger the longer you stand still.</summary>
    public static void FiosDeKi(CanvasItem c, Vector2 tip, float t, float glow)
    {
        for (int i = 0; i < 3; i++)
        {
            float u = Mathf.PosMod(t * 0.45f + i / 3f, 1);
            float x = tip.X - 2 + i * 2 + Mathf.Sin(t * 2 + i) * 1.5f, y = tip.Y - 2 - u * 14;
            c.DrawRect(new Rect2(Mathf.Round(x), Mathf.Round(y), 1, 2), new Color(Ki, (1 - u) * glow * 0.9f));
        }
    }

    // the pawing dust, the recovery's breath, the spark of a turned blow
    private static void Extras(CanvasItem c, in CervoPose p, float L, float top)
    {
        float s = _side;
        if (p.Fase == CervoFase.Aviso)
        {
            float k = Mathf.PosMod(p.T * 3, 1);
            for (int i = 0; i < 3; i++) c.DrawRect(new Rect2(s * (L / 2 + 1 + i * 2 + k * 3) - (s < 0 ? 1 : 0), -2 - i - k * 2, 1, 1), new Color(Poeira, 1 - k));
        }
        if (p.Fase == CervoFase.Recuperando)
        {
            float k = Mathf.PosMod(p.T * 1.5f, 1);
            c.DrawRect(new Rect2(s * (L / 2 + 6 + k * 4) - (s < 0 ? 2 : 0), top - 9 - k * 3, 2, 1), new Color(Vapor, 1 - k));
        }
        if (p.Faisca > 0)
        {
            float x = s * (L / 2 + 8), y = top - 2;
            c.DrawRect(new Rect2(x - 2, y, 5, 1), new Color(1, 1, 0.85f, p.Faisca * 3)); c.DrawRect(new Rect2(x, y - 2, 1, 5), new Color(1, 1, 0.85f, p.Faisca * 3));
        }
    }

    // lying down at night: the legs folded under, the neck up (a fawn curled with its head down)
    private static void Deitado(in CervoPose p, in CervoForma k, float L, float leg, float bh, Color coat, Color dark, float neck, float head)
    {
        float top = -bh - 1;
        R(-L / 2, top, L, bh, coat); R(-L / 2 + 1, top, L - 2, 1, dark, false); R(-L / 2 + 2, -2, 4, 1, dark, false); R(L / 2 - 5, -2, 3, 1, dark, false);
        if (p.Papel == CervoPapel.Filhote) { ManchasNoDorso(L, top); R(L / 2 - 2, top + 1, head, 3, coat); R(L / 2 - 2 + head - 1, top + 2, 1, 1, Focinho, false); return; }
        R(L / 2 - 3, top - neck + 2, 3, neck - 1, coat);
        float hx = L / 2 - 2, hy = top - neck;
        R(hx, hy, head, 3, coat); R(hx + head - 1, hy + 1, 1, 2, Focinho, false); R(hx + 1, hy, 1, 1, Olho, false); R(hx - 1, hy - 1, 1, 2, dark);
        if (p.Papel == CervoPapel.Macho || p.Cristal) Galhada(p, k, hx, hy, p.Papel == CervoPapel.Macho ? MachoEscala : 1, 0);
    }

    // the carcass: on its side, the legs out
    private static void Morto(in CervoPose p, in CervoForma k, float L, float leg, float bh, Color coat, Color dark, float head)
    {
        R(-L / 2, -bh, L, bh - 1, coat); R(-L / 2 + 1, -2, L - 2, 1, Barriga, false);
        R(-L / 2 + 2, -bh - 1, 1, 1, dark); R(L / 2 - 4, -bh - 1, 1, 1, dark);
        R(-L / 2 + 1, -bh + 1, 1, 2, Garupa, false);
        // legs out to the side
        R(L / 2 - 4, 0, 1, Mathf.Max(2, leg * 0.5f), coat); R(L / 2 - 2, 0, 1, Mathf.Max(2, leg * 0.5f), dark);
        R(-L / 2 + 2, 0, 1, Mathf.Max(2, leg * 0.5f), coat); R(-L / 2 + 4, 0, 1, Mathf.Max(2, leg * 0.5f), dark);
        R(L / 2, -bh + 1, head, 3, coat); R(L / 2 + head - 1, -bh + 2, 1, 1, Focinho, false);
        if (p.Papel == CervoPapel.Filhote) ManchasNoDorso(L, -bh);
        if (p.Papel == CervoPapel.Macho || p.Cristal) Galhada(p, k, L / 2, -bh + 1, p.Papel == CervoPapel.Macho ? MachoEscala : 1, 1);
    }
}
