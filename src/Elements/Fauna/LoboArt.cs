using System;
using System.Collections.Generic;
using Godot;

namespace SpiritOfMurin.Elements;

/// <summary>Which wolf, for its drawing (T08f).</summary>
public enum LoboPapel
{
    /// <summary>A common wolf.</summary>
    Comum,
    /// <summary>The pack's alpha: bigger, heavier shoulders and ruff, faint red pigments.</summary>
    Alfa,
    /// <summary>A pup (pedido 2026-12-02): small (<c>shape.filhote</c>), round, big head, short snout, soft brown-grey coat.</summary>
    Filhote,
}

/// <summary>A wolf's coat.</summary>
public enum LoboPelagem
{
    /// <summary>Black, charcoal.</summary>
    Negro,
    /// <summary>Silver-grey to white.</summary>
    Cinza,
}

/// <summary>What a wolf is doing, for its drawing.</summary>
public enum LoboFase
{
    /// <summary>Lying down, the tail curled.</summary>
    Deitado,
    /// <summary>Walking (patrolling, going home).</summary>
    Andando,
    /// <summary>Nose to the ground.</summary>
    Farejando,
    /// <summary>Up, ears forward, tail out: it noticed you.</summary>
    Alerta,
    /// <summary>The howl: the muzzle pointed up.</summary>
    Uivando,
    /// <summary>Running.</summary>
    Correndo,
    /// <summary>Circling in the ring: a low trot, head low, eyes on you.</summary>
    Cercando,
    /// <summary>The bite's warning: crouched, ears back, hackles up, the tail straight back (the red ! over it).</summary>
    Agachado,
    /// <summary>The bite: stretched in the leap, jaws open.</summary>
    Bote,
    /// <summary>After the bite: off balance, head turned — the opening.</summary>
    Recuperando,
    /// <summary>Running off: the tail tucked, the ears back.</summary>
    Recuando,
    /// <summary>Head down over a catch.</summary>
    Comendo,
    /// <summary>Dead (the carcass): on its side.</summary>
    Morto,
}

/// <summary>Everything a wolf's drawing needs at one moment (local pixels, origin at its feet).</summary>
public struct LoboPose
{
    /// <summary>Common or alpha.</summary>
    public LoboPapel Papel;
    /// <summary>The coat.</summary>
    public LoboPelagem Pelagem;
    /// <summary>What it is doing.</summary>
    public LoboFase Fase;
    /// <summary>+1 facing right, −1 facing left.</summary>
    public int Lado;
    /// <summary>Seconds running (the gait, the tail, the howl).</summary>
    public float T;
    /// <summary>True for the Alfa Carmesim.</summary>
    public bool Carmesim;
    /// <summary>0 … 1 through the bite's warning (the red ! pops in).</summary>
    public float Aviso;
    /// <summary>True to draw the red ! during the warning.</summary>
    public bool Marca;
    /// <summary>0–1: a white flash after a hit.</summary>
    public float Flash;
    /// <summary>The shape (<c>plains_lobo.json</c> → <c>shape</c>; 0 = the defaults).</summary>
    public LoboForma Forma;
    /// <summary>Atelier 05: 0 … 1 through the attack's moment — the leap travelled in the <see cref="LoboFase.Bote"/>
    /// (<see cref="LoboArt.ProgressoBote"/>), the recovery spent in <see cref="LoboFase.Recuperando"/>.</summary>
    public float Progresso;
    /// <summary>Atelier 05: the fraction of the warning at which the aim locks (<c>tell_track_fraction</c>; 0 = 0.7). The
    /// weight finishes sinking onto the hocks at that instant.</summary>
    public float Trava;
}

/// <summary>The wolf's shape, in data (<c>assets/data/plains/plains_lobo.json</c> → <c>shape</c>).</summary>
public struct LoboForma
{
    /// <summary>Body length, px.</summary>
    public float Corpo;
    /// <summary>Snout length past the head, px.</summary>
    public float Focinho;
    /// <summary>Ear height, px.</summary>
    public float Orelha;
    /// <summary>Tail length, px.</summary>
    public float Cauda;
    /// <summary>Leg length, px.</summary>
    public float Perna;
    /// <summary>The alpha's scale.</summary>
    public float Alfa;
    /// <summary>The pup's scale (pedido 2026-12-02).</summary>
    public float Filhote;

    /// <summary>The values the board was drawn with.</summary>
    public static LoboForma Padrao => new() { Corpo = 16, Focinho = 4, Orelha = 4, Cauda = 9, Perna = 7, Alfa = 1.25f, Filhote = 0.6f };

    /// <summary>The pup's shape: every length × <see cref="Filhote"/>, the snout shorter still (<see cref="LoboArt.FilhoteFocinho"/>).</summary>
    public readonly LoboForma DoFilhote() => new()
    {
        Corpo = Corpo * Filhote, Focinho = Mathf.Max(1, Focinho * Filhote * LoboArt.FilhoteFocinho), Orelha = Mathf.Max(2, Orelha * Filhote),
        Cauda = Cauda * Filhote, Perna = Mathf.Max(3, Perna * Filhote * LoboArt.FilhotePerna), Alfa = Alfa, Filhote = Filhote,
    };

    /// <summary>This shape, with any 0 value replaced by the default.</summary>
    public readonly LoboForma OuPadrao()
    {
        var d = Padrao;
        return new LoboForma
        {
            Corpo = Corpo > 0 ? Corpo : d.Corpo, Focinho = Focinho > 0 ? Focinho : d.Focinho, Orelha = Orelha > 0 ? Orelha : d.Orelha,
            Cauda = Cauda > 0 ? Cauda : d.Cauda, Perna = Perna > 0 ? Perna : d.Perna, Alfa = Alfa > 0 ? Alfa : d.Alfa,
            Filhote = Filhote > 0 ? Filhote : d.Filhote,
        };
    }
}

/// <summary>
/// The Lobos da Planície (T08f, element standard), seen from the side like the other animals: a long body on long legs,
/// a narrow snout, upright triangular ears, a bushy tail. The <b>common wolf</b> is black/charcoal or silver-grey/white
/// (<see cref="Negro"/>, <see cref="Cinza"/>); the <b>alpha</b> is bigger (<c>shape.alfa</c>), with heavy shoulders and a ruff
/// (<see cref="Ombros"/>) and faint rust pigments on the ruff (<see cref="PigmentoAlfa"/>); the <b>Alfa Carmesim</b> is
/// near-black with crimson stripes (<see cref="Listras"/>) and burning eyes. Each moment reads by its silhouette: lying
/// curled, nose down, ears up on the alert, the muzzle up in the howl, low in the ring, <b>crouched with the hackles up</b>
/// before the bite (with the red !), stretched in the lunge, off balance after it, the tail tucked in retreat.
/// <b>Where to change it:</b>
/// <list type="bullet">
/// <item>body, snout, ears, tail, legs: <c>plains_lobo.json</c> → <c>shape</c> (or Inspeção F → 8); the body in
/// <see cref="Corpo"/>, the head and snout in <see cref="Cabeca"/>, the ears in <see cref="Orelhas"/>, the tail in
/// <see cref="Cauda"/>, the legs in <see cref="Pernas"/>;</item>
/// <item>the coats: <see cref="Negro"/> and <see cref="Cinza"/>; the alpha's size: <c>shape.alfa</c>, shoulders and ruff in
/// <see cref="Ombros"/>, its colours in <see cref="Alfa"/>;</item>
/// <item>the Carmesim's marks and tones: <see cref="Carmesim"/> (coat), <see cref="ListraCor"/>, <see cref="OlhoCarmesim"/>,
/// where the stripes go in <see cref="Listras"/>;</item>
/// <item>the behaviour: <c>src/Creatures/WolfPackBrain.cs</c>.</item>
/// </list>
/// </summary>
public static class LoboArt
{
    // ---- the pup (pedido do criador 2026-12-02): its look in one place. Its size is plains_lobo.json → shape.filhote.
    /// <summary>The pup's snout against its scaled size (shorter: a round face).</summary>
    public const float FilhoteFocinho = 0.5f;
    /// <summary>The pup's legs against its scaled size (stubbier).</summary>
    public const float FilhotePerna = 0.85f;
    /// <summary>The pup's body height, px (the adults: 5, the alpha: 6).</summary>
    public const float FilhoteAltura = 4;
    /// <summary>The pup's head scale against an adult's: big for its body (a 4 px head on a ~10 px body).</summary>
    public const float FilhoteCabeca = 1f;
    /// <summary>The pups' soft coat: brown-grey, a lighter belly.</summary>
    public static readonly Paleta Filhote = new(new("#6a615a"), new("#463f3a"), new("#a89c90"), new("#24201d"));

    /// <summary>A coat: body, dark (back, tail tip), light (chest, belly), muzzle and paws.</summary>
    public readonly record struct Paleta(Color Pelo, Color Escuro, Color Claro, Color Focinho_);

    /// <summary>The black/charcoal wolf.</summary>
    public static readonly Paleta Negro = new(new("#414956"), new("#1a1e27"), new("#55607a"), new("#11141a"));
    /// <summary>The silver-grey/white wolf.</summary>
    public static readonly Paleta Cinza = new(new("#a2a7a6"), new("#6e7378"), new("#e6e8e0"), new("#3a3943"));
    /// <summary>The alpha: dark grey, lighter chest.</summary>
    public static readonly Paleta Alfa = new(new("#4a5163"), new("#262b36"), new("#8a91a2"), new("#14161c"));
    /// <summary>The Alfa Carmesim: near-black.</summary>
    public static readonly Paleta Carmesim = new(new("#2a1f26"), new("#140f13"), new("#4a3640"), new("#0c0809"));

    /// <summary>Outline, eyes (amber), the alpha's rust pigment, the Carmesim's stripes and eyes, the open mouth, the shadow.</summary>
    public static readonly Color Contorno = new("#0f0d0b"), Olho = new("#e8ad56"), PigmentoAlfa = new("#8a3a2c"),
        ListraCor = new("#b4202c"), ListraLuz = new("#e2463a"), OlhoCarmesim = new("#ff5a3a"), Boca = new("#7a2026"), Dente = new("#efe2b9"),
        SombraCor = new(8 / 255f, 10 / 255f, 8 / 255f, 0.35f);

    /// <summary>Where the Carmesim's stripes cross the back (fractions of the body length from the rump).</summary>
    public static readonly float[] Listras = { 0.15f, 0.32f, 0.5f, 0.68f };

    private readonly struct Px { public readonly Rect2 R; public readonly Color C; public readonly bool O; public Px(Rect2 r, Color c, bool o) { R = r; C = c; O = o; } }
    [ThreadStatic] private static List<Px>? _list;
    [ThreadStatic] private static int _side;

    // atelier 05: the rect's edges are snapped, not its size, so a row keeps the same pixels whichever way the wolf faces
    // and however it bobs (mirrored edges are the exact negatives: the rounding is symmetric about zero)
    private static void R(float x, float y, float w, float h, Color c, bool outline = true)
    {
        if (w <= 0 || h <= 0) return;
        float X = _side < 0 ? -x - w : x;
        _list!.Add(new Px(Encaixe(X, y, w, h), c, outline));
    }

    /// <summary>The pixel rect of a drawn rect: each edge rounded; a sliver under a pixel takes the pixel under its centre.</summary>
    internal static Rect2 Encaixe(float x, float y, float w, float h)
    {
        float x0 = Mathf.Round(x), x1 = Mathf.Round(x + w), y0 = Mathf.Round(y), y1 = Mathf.Round(y + h);
        if (x1 <= x0) { x0 = Mathf.Floor(x + w / 2); x1 = x0 + 1; }
        if (y1 <= y0) { y0 = Mathf.Floor(y + h / 2); y1 = y0 + 1; }
        return new Rect2(x0, y0, x1 - x0, y1 - y0);
    }

    /// <summary>Atelier 05: the share of the leap after which the forelegs reach down to land (the bite can still land
    /// on any frame of the leap; the landing is what opens the wolf).</summary>
    public const float AterrissagemBote = 0.75f;

    /// <summary>Atelier 05: how far through the leap a wolf is, from the seconds in it (<c>lunge_distance / lunge_speed</c>
    /// is how long <c>WolfPackBrain</c> keeps it in the lunge).</summary>
    public static float ProgressoBote(float seconds, float distance, float speed) => Mathf.Clamp(seconds * Mathf.Max(1, speed) / Mathf.Max(1, distance), 0, 1);

    /// <summary>
    /// Atelier 05: where the weight sits in a pose, px — the whole wolf lowered (<paramref name="Baixo"/>), lifted in the
    /// leap (<paramref name="Salto"/>), and the chest (<paramref name="Frente"/>) and the haunch (<paramref name="Tras"/>)
    /// below their usual line (negative: above). The ring keeps the chest low; the warning sinks the haunch onto the hocks
    /// until the aim locks; the landing drops the chest onto the forelegs and lifts the hips, easing back in the last 30 %.
    /// </summary>
    public readonly record struct Peso(float Baixo, float Salto, float Frente, float Tras);

    /// <summary>The weight of pose <paramref name="p"/> (see <see cref="Peso"/>).</summary>
    public static Peso PesoDe(in LoboPose p)
    {
        switch (p.Fase)
        {
            case LoboFase.Cercando: return new(2, 0, 1, 0);
            case LoboFase.Agachado:
            {
                float a = Mathf.Clamp(p.Aviso / (p.Trava > 0 ? p.Trava : 0.7f), 0, 1);
                return new(1, 0, 0, Mathf.Round(1 + 3 * a));
            }
            case LoboFase.Bote: return new(0, p.Progresso < AterrissagemBote ? 3 : 1, 0, 0);
            case LoboFase.Recuperando:
            {
                float d = p.Progresso < 0.7f ? 1 : Mathf.Clamp((1 - p.Progresso) / 0.3f, 0, 1);
                return new(0, 0, Mathf.Round(2 * d), -Mathf.Round(d));
            }
            case LoboFase.Recuando: return new(1, 0, 0, 0);
            default: return new(0, 0, 0, 0);
        }
    }

    private readonly record struct Medidas(LoboForma K, float F, float L, Vector2 Cabeca, bool Marca);

    // the wolf as rects in _list (nothing drawn yet)
    private static Medidas Montar(in LoboPose p)
    {
        var k = p.Forma.OuPadrao();
        _list ??= new List<Px>(); _list.Clear(); _side = p.Lado < 0 ? -1 : 1;
        bool alfa = p.Papel == LoboPapel.Alfa, pup = p.Papel == LoboPapel.Filhote;
        if (pup) k = k.DoFilhote(); // the lengths already scaled; the head keeps an adult's size × FilhoteCabeca
        float f = alfa ? k.Alfa : pup ? FilhoteCabeca : 1;
        var pal = pup ? Filhote : p.Carmesim ? Carmesim : alfa ? Alfa : p.Pelagem == LoboPelagem.Cinza ? Cinza : Negro;
        float L = Mathf.Round(k.Corpo * (pup ? 1 : f)), leg = Mathf.Round(k.Perna * (pup ? 1 : f)), bh = alfa ? 6 : pup ? FilhoteAltura : 5;

        if (p.Fase == LoboFase.Morto) { Morto(p, k, L, bh, pal); return new(k, f, L, Vector2.Zero, false); }
        if (p.Fase == LoboFase.Deitado) { Deitado(p, k, L, bh, pal, f); return new(k, f, L, Vector2.Zero, false); }

        var w = PesoDe(p);
        float bob = p.Fase is LoboFase.Correndo or LoboFase.Recuando ? (Mathf.Sin(p.T * 16) > 0 ? -1 : 0) : -w.Salto;
        float top = -(leg + bh) + w.Baixo + bob;
        Pernas(p, L, top, bh, pal, w);
        Cauda(p, k, L, top + w.Tras, pal, pup ? 1 : f);
        Corpo(p, L, top, bh, pal, w);
        if (alfa) Ombros(p, p.Fase == LoboFase.Bote ? L + 6 : L, top + w.Frente, pal); // the ruff moves with the chest drawn out in the leap
        Vector2 head = Cabeca(p, k, L, top + w.Frente, bh, pal, f);
        return new(k, f, L, head, true);
    }

    /// <summary>Draws the wolf <paramref name="p"/> on <paramref name="c"/> (origin at its feet).</summary>
    public static void Draw(CanvasItem c, LoboPose p)
    {
        var m = Montar(p);
        c.DrawRect(new Rect2(-m.L / 2 - 3, -1, m.L + 6, 3), SombraCor);
        Flush(c, p.Flash);
        if (m.Marca && p.Marca && p.Fase == LoboFase.Agachado)
            AmeacaArt.Draw(c, new Vector2(_side * (m.Cabeca.X + 2) - (_side < 0 ? 1 : 0), m.Cabeca.Y - m.K.Orelha * m.F - 3), p.Aviso);
    }

    /// <summary>Atelier 05: the box the drawing of <paramref name="p"/> fills, outline included (local px) — the Galeria
    /// spaces its columns by it.</summary>
    public static Rect2 Caixa(LoboPose p)
    {
        var m = Montar(p);
        var box = new Rect2(-m.L / 2 - 3, -1, m.L + 6, 3);
        foreach (var px in _list!) box = box.Merge(px.O ? px.R.Grow(1) : px.R);
        _list.Clear();
        return box;
    }

    private static void Flush(CanvasItem c, float flash)
    {
        foreach (var px in _list!) if (px.O) c.DrawRect(px.R.Grow(1), Contorno);
        foreach (var px in _list!) c.DrawRect(px.R, flash > 0 ? px.C.Lerp(Colors.White, Mathf.Clamp(flash * 3, 0, 0.85f)) : px.C);
        _list.Clear();
    }

    /// <summary>The red of effort on the alpha (the rust pigment; crimson on the Carmesim), none on the others.</summary>
    private static Color? Esforco(in LoboPose p) => p.Papel != LoboPapel.Alfa ? null : p.Carmesim ? ListraCor : PigmentoAlfa;

    /// <summary>The body: the haunch half and the chest half each at its weight's height (<see cref="Peso"/>), the dark
    /// back, the light belly; stretched in the leap; the hackles up when crouched; the Carmesim's stripes.</summary>
    public static void Corpo(in LoboPose p, float L, float top, float bh, Paleta pal, Peso w)
    {
        float x = -L / 2;
        if (p.Fase == LoboFase.Bote) { x -= 3; L += 6; } // the whole body drawn out in the leap
        float tr = top + w.Tras, fr = top + w.Frente, hi = Mathf.Min(tr, fr), lo = Mathf.Max(tr, fr);
        R(x + 1, tr, L * .5f - 1, bh - 2, pal.Pelo);
        R(x + L * .5f, fr, L * .5f - 1, bh - 2, pal.Pelo);
        if (lo > hi) R(x + L * .4f, hi + 1, L * .2f, lo - hi + bh - 3, pal.Pelo); // the waist bridging the two heights
        R(x, tr + 1, L * .34f, bh - 1, pal.Pelo);
        R(x + L * .53f, fr + 1, L * .44f, bh + 1, pal.Pelo);
        R(x + L * .62f, fr - 1, L * .27f, 2, pal.Claro);
        R(x + 1, tr, L * .5f - 1, 1, pal.Escuro, false);
        R(x + L * .5f, fr, L * .5f - 2, 1, pal.Escuro, false);
        R(x + L * .6f, fr + bh, L * .25f, 1, pal.Escuro, false);
        if (p.Fase == LoboFase.Agachado) for (int i = 0; i < 4; i++) R(x + L * 0.35f + i * 2, (i < 2 ? tr : fr) - 1, 1, 1, pal.Escuro); // hackles
        if (p.Carmesim)
            foreach (float s in Listras) { float yy = s < .5f ? tr : fr; R(x + L * s, yy, 1, bh - 1, ListraCor, false); R(x + L * s + 1, yy, 1, 2, ListraLuz, false); }
    }

    /// <summary>
    /// The alpha's heavy shoulders, the <b>ruff</b> — tufts that break the outline above the neck — and the <b>deep chest</b>
    /// hanging below the belly line: both read by the silhouette alone, in any light. The faint rust pigment on the ruff
    /// (crimson on the Carmesim) turns to the effort's red on the chest in the leap. <paramref name="top"/> is the chest's line.
    /// </summary>
    public static void Ombros(in LoboPose p, float L, float top, Paleta pal)
    {
        R(L / 2 - 8, top - 2, 7, 6, pal.Pelo);
        R(L / 2 - 7, top - 3, 4, 2, pal.Claro);
        // the ruff's crest
        R(L / 2 - 8, top - 3, 1, 1, pal.Pelo); R(L / 2 - 6, top - 4, 1, 1, pal.Pelo); R(L / 2 - 4, top - 4, 1, 1, pal.Pelo); R(L / 2 - 2, top - 3, 1, 1, pal.Pelo);
        // the deep chest: a bib below the belly, its lowest tuft
        R(L / 2 - 5, top + 3, 4, 5, pal.Pelo);
        R(L / 2 - 4, top + 8, 2, 1, pal.Claro);
        R(L / 2 - 7, top + 3, 2, 3, pal.Escuro);
        R(L / 2 - 5, top - 2, 4, 1, p.Carmesim ? ListraCor : PigmentoAlfa, false);
        R(L / 2 - 2, top + 1, 2, 3, pal.Claro, false); // the ruff at the chest
        if (p.Fase == LoboFase.Bote && Esforco(p) is { } red) R(L / 2 - 4, top + 4, 3, 2, red, false); // the chest drives the leap
    }

    /// <summary>The legs for each pose: the gait, the low sideways step of the ring, the hind legs folded on the hocks in
    /// the warning, stretched in the leap and reaching down to land, the forelegs braced under the weight after it.</summary>
    public static void Pernas(in LoboPose p, float L, float top, float bh, Paleta pal, Peso w)
    {
        float fx = L / 2 - 3, bx = -L / 2 + 2;
        float fb = top + bh + w.Frente, bb = top + bh + w.Tras; // where the forelegs and the hind legs leave the body
        var red = Esforco(p);
        void Leg(float x, float bottom, float dx, float lift, Color col)
        {
            float h = -bottom, knee = x < 0 ? 2 : 0;
            R(x + dx, bottom, 2 + knee, Mathf.Max(1, (h - lift) * .5f), col);
            R(x + dx - knee * .5f, bottom + (h - lift) * .5f, 2, Mathf.Max(1, (h - lift) * .5f), col); R(x + dx, -1 - lift, 2, 1, pal.Focinho_, false);
        }
        switch (p.Fase)
        {
            case LoboFase.Bote:
                if (p.Progresso < AterrissagemBote)
                {
                    // in the air: the forelegs reaching ahead, the hind legs pushed out behind
                    R(fx, fb, 5, 2, pal.Pelo); R(fx + 4, fb + 1, 2, 1, pal.Focinho_, false);
                    R(bx - 5, bb, 5, 2, pal.Pelo); R(bx - 6, bb + 1, 2, 1, pal.Focinho_, false);
                }
                else
                {
                    // coming down: the forelegs reach for the ground, the hind legs still trailing
                    Leg(fx + 2, fb, 1, 0, pal.Pelo); Leg(fx, fb, 1, 1, pal.Escuro);
                    R(bx - 5, bb, 5, 2, pal.Pelo); R(bx - 6, bb + 1, 2, 1, pal.Focinho_, false);
                }
                break;
            case LoboFase.Correndo:
            case LoboFase.Recuando:
            {
                bool gather = Mathf.Sin(p.T * 16) > 0;
                if (gather) { Leg(fx - 2, fb, 0, 2, pal.Pelo); Leg(fx - 4, fb, 0, 1, pal.Escuro); Leg(bx + 2, bb, 0, 2, pal.Pelo); Leg(bx + 4, bb, 0, 1, pal.Escuro); }
                else { R(fx, fb, 4, 2, pal.Pelo); R(fx + 3, fb + 1, 2, 2, pal.Escuro); R(bx - 4, bb, 4, 2, pal.Pelo); R(bx - 5, bb + 1, 2, 2, pal.Escuro); }
                break;
            }
            case LoboFase.Agachado:
            {
                // the forelegs straight and planted ahead; the hind legs folded: thigh over the hock, the long foot flat
                Leg(fx + 1, fb, 0, 0, pal.Pelo); Leg(fx - 1, fb, 0, 0, pal.Escuro);
                for (int i = 0; i < 2; i++)
                {
                    float hx = bx + i * 2; Color col = i == 0 ? pal.Pelo : pal.Escuro;
                    R(hx - 1, bb - 1, 4, 3, col);
                    R(hx - 2, bb + 1, 2, Mathf.Max(1, -bb - 2), col);
                    R(hx - 2, -1, 4, 1, pal.Focinho_, false);
                }
                if (red is { } r) R(bx, bb, 2, 1, r, false); // the effort sits in the hocks
                break;
            }
            case LoboFase.Recuperando:
                // the forelegs braced under the dropped chest, the paws spread: the weight is on them
                Leg(fx + 1, fb, 1, 0, pal.Pelo); Leg(fx - 1, fb, 0, 0, pal.Escuro); R(fx + 1, -1, 4, 1, pal.Focinho_, false);
                Leg(bx, bb, -1, 0, pal.Pelo); Leg(bx + 2, bb, 0, 0, pal.Escuro);
                if (red is { } rr) R(fx + 2, fb, 2, 1, rr, false);
                break;
            case LoboFase.Cercando:
            {
                // the ring: a low, short sideways step, the near and far pairs crossing
                float s = Mathf.Sin(p.T * 9), a = s > 0 ? 1 : -1;
                Leg(fx, fb, a, s > 0.5f ? 1 : 0, pal.Pelo); Leg(fx - 2, fb, -a, s < -0.5f ? 1 : 0, pal.Escuro);
                Leg(bx, bb, -a, s < -0.5f ? 1 : 0, pal.Pelo); Leg(bx + 2, bb, a, s > 0.5f ? 1 : 0, pal.Escuro);
                break;
            }
            case LoboFase.Andando:
            {
                float s = Mathf.Sin(p.T * 7), a = s > 0 ? 1 : -1;
                Leg(fx, fb, a, s > 0.3f ? 1 : 0, pal.Pelo); Leg(fx - 2, fb, -a, s < -0.3f ? 1 : 0, pal.Escuro); Leg(bx, bb, -a, s < -0.3f ? 1 : 0, pal.Pelo); Leg(bx + 2, bb, a, s > 0.3f ? 1 : 0, pal.Escuro);
                break;
            }
            default:
                Leg(fx, fb, 0, 0, pal.Pelo); Leg(fx - 2, fb, 0, 0, pal.Escuro); Leg(bx, bb, 0, 0, pal.Pelo); Leg(bx + 2, bb, 0, 0, pal.Escuro);
                break;
        }
    }

    /// <summary>The bushy tail (<paramref name="top"/>: the haunch's line): hanging at rest, out on the alert and in the
    /// ring, straight back and stiff in the warning and the leap, low after it, tucked in retreat.</summary>
    public static void Cauda(in LoboPose p, in LoboForma k, float L, float top, Paleta pal, float f)
    {
        float len = Mathf.Round(k.Cauda * f), x = -L / 2;
        if (p.Fase == LoboFase.Bote) x -= 3;
        switch (p.Fase)
        {
            case LoboFase.Recuando:
                R(x - 1, top + 2, 2, len * 0.6f, pal.Escuro); // tucked under
                return;
            case LoboFase.Alerta:
            case LoboFase.Cercando:
                R(x - len * .45f, top + 1, len * .6f, 3, pal.Pelo);
                R(x - len * .8f, top + 3, len * .55f, 4, pal.Pelo);
                R(x - len, top + 5, len * .35f, 2, p.Carmesim ? ListraCor : pal.Claro);
                return;
            case LoboFase.Agachado:
            case LoboFase.Bote:
            case LoboFase.Correndo:
                R(x - len, top + 1, len, 3, pal.Pelo); R(x - len, top + 1, 2, 3, pal.Escuro, false);
                return;
            case LoboFase.Recuperando:
                R(x - len * .7f, top + 2, len * .7f, 2, pal.Pelo); R(x - len * .7f - 1, top + 3, 2, 3, pal.Escuro); // low, dragging
                return;
            case LoboFase.Uivando:
                R(x - 2, top + 2, 2, len * 0.8f, pal.Pelo); R(x - 3, top + 1 + len * 0.8f, 3, 2, pal.Escuro, false);
                return;
            default:
            {
                // hanging, a gentle sway
                float sway = Mathf.Round(Mathf.Sin(p.T * 2) * 0.6f);
                R(x - 2 + sway, top + 1, 3, len * 0.75f, pal.Pelo); R(x - 2 + sway, top + 1 + len * 0.75f - 2, 3, 2, pal.Escuro, false);
                return;
            }
        }
    }

    /// <summary>The head, snout, eyes, ears and mouth for each pose (<paramref name="top"/>: the chest's line); returns the
    /// head's top-left (for the !).</summary>
    public static Vector2 Cabeca(in LoboPose p, in LoboForma k, float L, float top, float bh, Paleta pal, float f)
    {
        float hw = Mathf.Round(4 * f), hh = Mathf.Round(4 * f), sn = Mathf.Round(k.Focinho * f);
        float hx = L / 2 - 1, hy = top - 2;
        switch (p.Fase)
        {
            case LoboFase.Farejando:
            case LoboFase.Comendo:
                hx = L / 2; hy = -hh - 1;
                R(L / 2 - 3, top + 1, 4, -top - hh, pal.Pelo); // the neck down
                break;
            case LoboFase.Agachado:
            case LoboFase.Cercando:
                hy = top; // the head at the chest's height, eyes on the prey
                hx = L / 2;
                break;
            case LoboFase.Bote:
                hx = L / 2 + 2; hy = top;
                break;
            case LoboFase.Alerta:
                hy = top - 4; R(L / 2 - 3, top - 2, 3, 3, pal.Pelo);
                break;
            case LoboFase.Recuperando:
                hy = top + 1; hx = L / 2 - 1; // the head down past the braced forelegs: the opening
                break;
            case LoboFase.Uivando:
            {
                // the muzzle pointed up: the head turned on its back
                hy = top - hh - sn - 1; hx = L / 2 - 2;
                R(L / 2 - 4, top - 3, 4, 4, pal.Pelo);
                R(hx, hy + sn, hw, hh, pal.Pelo);
                for (int i = 0; i < sn; i++)
                    R(hx + hw - 2 + i, hy + sn - i, 3, 2, pal.Pelo);
                R(hx + hw + sn - 3, hy + 1, 2, 1, pal.Focinho_, false);
                R(hx + hw, hy + sn + 2, 3, 1, pal.Claro);
                R(hx + hw - 1, hy + sn + 1, 1, 1, p.Carmesim ? OlhoCarmesim : Olho, false);
                Orelhas(p, k, hx - 1, hy + sn, pal, f, true);
                if (p.Carmesim) R(hx, hy + sn + hh - 1, hw, 1, ListraCor, false);
                return new Vector2(hx, hy);
            }
        }
        // the head and the snout (open in the lunge and panting after it, a snarl when crouched)
        bool open = p.Fase is LoboFase.Bote or LoboFase.Agachado or LoboFase.Recuperando;
        R(hx, hy, hw, hh, pal.Pelo);
        R(hx + hw, hy + hh - 3, sn, 2, pal.Pelo);
        R(hx + hw + sn - 1, hy + hh - 3, 1, 1, pal.Focinho_, false); // the nose
        R(hx + hw, hy + hh - 1, sn, 1, open ? Boca : pal.Claro, false);
        if (p.Fase == LoboFase.Bote) { R(hx + hw, hy + hh, sn - 1, 1, pal.Pelo); R(hx + hw + 1, hy + hh - 1, 1, 1, Dente, false); }
        if (p.Fase == LoboFase.Agachado) R(hx + hw + 1, hy + hh - 2, 1, 1, Dente, false);
        R(hx + hw - 2, hy + 1, 1, 1, p.Carmesim ? OlhoCarmesim : Olho, false);
        if (p.Carmesim) { R(hx + 1, hy, 1, hh - 1, ListraCor, false); R(hx + hw - 2, hy + 2, 2, 1, ListraCor, false); }
        R(hx, hy + hh - 1, 2, 2, pal.Claro, false); // the cheek
        Orelhas(p, k, hx, hy, pal, f, p.Fase is LoboFase.Agachado or LoboFase.Recuando or LoboFase.Bote);
        return new Vector2(hx, hy);
    }

    /// <summary>The ears: upright triangles; flat back when crouched, in the leap or retreating.</summary>
    public static void Orelhas(in LoboPose p, in LoboForma k, float hx, float hy, Paleta pal, float f, bool back)
    {
        float eh = Mathf.Round(k.Orelha * f);
        if (back) { R(hx - 2, hy, 3, 1, pal.Escuro); return; }
        R(hx, hy - eh, 2, eh, pal.Pelo); R(hx, hy - eh, 1, 1, pal.Escuro, false);
        R(hx + 2, hy - eh + 1, 1, eh - 1, pal.Escuro);
    }

    private static void Deitado(in LoboPose p, in LoboForma k, float L, float bh, Paleta pal, float f)
    {
        float top = -bh - 1;
        float len = Mathf.Round(k.Cauda * f);
        R(-L / 2 - len * 0.5f, -3, len * 0.6f, 2, pal.Pelo); // the tail curled along the ground
        R(-L / 2, top, L, bh, pal.Pelo); R(-L / 2 + 1, top, L - 3, 1, pal.Escuro, false); R(L / 2 - 3, -2, 5, 1, pal.Escuro, false);
        if (p.Carmesim) foreach (float s in Listras) R(-L / 2 + L * s, top, 1, bh - 1, ListraCor, false);
        if (p.Papel == LoboPapel.Alfa) { R(L / 2 - 6, top - 1, 6, 2, pal.Pelo); R(L / 2 - 5, top - 2, 1, 1, pal.Pelo); R(L / 2 - 3, top - 2, 1, 1, pal.Pelo); } // the ruff, lying
        float hw = Mathf.Round(4 * f), sn = Mathf.Round(k.Focinho * f);
        float hx = L / 2 - 1, hy = top - 1;
        R(hx, hy, hw, 3, pal.Pelo); R(hx + hw, hy + 1, sn, 2, pal.Pelo); R(hx + hw + sn - 1, hy + 1, 1, 1, pal.Focinho_, false);
        R(hx + hw - 2, hy + 1, 1, 1, p.Carmesim ? OlhoCarmesim : Olho, false);
        R(hx, hy - 2, 2, 2, pal.Pelo);
    }

    private static void Morto(in LoboPose p, in LoboForma k, float L, float bh, Paleta pal)
    {
        R(-L / 2, -bh, L, bh - 1, pal.Pelo); R(-L / 2 + 1, -2, L - 2, 1, pal.Claro, false);
        if (p.Carmesim) foreach (float s in Listras) R(-L / 2 + L * s, -bh, 1, bh - 2, ListraCor, false);
        R(L / 2 - 4, 0, 1, 3, pal.Pelo); R(L / 2 - 2, 0, 1, 3, pal.Escuro); R(-L / 2 + 2, 0, 1, 3, pal.Pelo); R(-L / 2 + 4, 0, 1, 3, pal.Escuro);
        R(L / 2, -bh + 1, 4, 3, pal.Pelo); R(L / 2 + 4, -bh + 2, Mathf.Round(k.Focinho), 2, pal.Pelo);
        R(-L / 2 - Mathf.Round(k.Cauda * 0.7f), -3, Mathf.Round(k.Cauda * 0.7f), 2, pal.Pelo);
    }
}
