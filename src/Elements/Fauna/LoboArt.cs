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

    private static void R(float x, float y, float w, float h, Color c, bool outline = true)
    {
        if (w <= 0 || h <= 0) return;
        float X = _side < 0 ? -x - w : x;
        _list!.Add(new Px(new Rect2(Mathf.Round(X), Mathf.Round(y), Mathf.Max(1, Mathf.Round(w)), Mathf.Max(1, Mathf.Round(h))), c, outline));
    }

    /// <summary>Draws the wolf <paramref name="p"/> on <paramref name="c"/> (origin at its feet).</summary>
    public static void Draw(CanvasItem c, LoboPose p)
    {
        var k = p.Forma.OuPadrao();
        _list = new List<Px>(); _side = p.Lado < 0 ? -1 : 1;
        bool alfa = p.Papel == LoboPapel.Alfa, pup = p.Papel == LoboPapel.Filhote;
        if (pup) k = k.DoFilhote(); // the lengths already scaled; the head keeps an adult's size × FilhoteCabeca
        float f = alfa ? k.Alfa : pup ? FilhoteCabeca : 1;
        var pal = pup ? Filhote : p.Carmesim ? Carmesim : alfa ? Alfa : p.Pelagem == LoboPelagem.Cinza ? Cinza : Negro;
        float L = Mathf.Round(k.Corpo * (pup ? 1 : f)), leg = Mathf.Round(k.Perna * (pup ? 1 : f)), bh = alfa ? 6 : pup ? FilhoteAltura : 5;
        c.DrawRect(new Rect2(-L / 2 - 3, -1, L + 6, 3), SombraCor);

        if (p.Fase == LoboFase.Morto) { Morto(p, k, L, bh, pal); Flush(c, p.Flash); return; }
        if (p.Fase == LoboFase.Deitado) { Deitado(p, k, L, bh, pal, f); Flush(c, p.Flash); return; }

        float low = p.Fase switch { LoboFase.Agachado => 3, LoboFase.Cercando => 1, LoboFase.Recuando => 1, _ => 0 };
        float bob = p.Fase is LoboFase.Correndo or LoboFase.Recuando ? (Mathf.Sin(p.T * 16) > 0 ? -1 : 0) : p.Fase == LoboFase.Bote ? -3 : 0;
        float top = -(leg + bh) + low + bob;
        Pernas(p, L, top + bh, pal);
        Cauda(p, k, L, top, pal, pup ? 1 : f);
        Corpo(p, L, top, bh, pal);
        if (alfa) Ombros(p, L, top, pal);
        Vector2 head = Cabeca(p, k, L, top, bh, pal, f);
        Flush(c, p.Flash);
        if (p.Marca && p.Fase == LoboFase.Agachado)
            AmeacaArt.Draw(c, new Vector2(_side * (head.X + 2) - (_side < 0 ? 1 : 0), head.Y - k.Orelha * f - 3), p.Aviso);
    }

    private static void Flush(CanvasItem c, float flash)
    {
        foreach (var px in _list!) if (px.O) c.DrawRect(px.R.Grow(1), Contorno);
        foreach (var px in _list!) c.DrawRect(px.R, flash > 0 ? px.C.Lerp(Colors.White, Mathf.Clamp(flash * 3, 0, 0.85f)) : px.C);
        _list.Clear();
    }

    /// <summary>The body: the dark back, the light belly; the hackles up when crouched; the Carmesim's stripes.</summary>
    public static void Corpo(in LoboPose p, float L, float top, float bh, Paleta pal)
    {
        float x = -L / 2;
        if (p.Fase == LoboFase.Bote) { x -= 2; L += 4; }
        R(x + 1, top, L - 2, bh - 2, pal.Pelo);
        R(x, top + 1, L * .34f, bh - 1, pal.Pelo);
        R(x + L * .53f, top + 1, L * .44f, bh + 1, pal.Pelo);
        R(x + L * .62f, top - 1, L * .27f, 2, pal.Claro);
        R(x + 1, top, L - 3, 1, pal.Escuro, false);
        R(x + L * .6f, top + bh, L * .25f, 1, pal.Escuro, false);
        if (p.Fase == LoboFase.Agachado) for (int i = 0; i < 4; i++) R(x + L * 0.35f + i * 2, top - 1, 1, 1, pal.Escuro); // hackles
        if (p.Carmesim)
            foreach (float s in Listras) { R(x + L * s, top, 1, bh - 1, ListraCor, false); R(x + L * s + 1, top, 1, 2, ListraLuz, false); }
    }

    /// <summary>The alpha's heavy shoulders and ruff (with the faint rust pigment; crimson on the Carmesim).</summary>
    public static void Ombros(in LoboPose p, float L, float top, Paleta pal)
    {
        R(L / 2 - 8, top - 2, 7, 6, pal.Pelo);
        R(L / 2 - 7, top - 3, 4, 2, pal.Claro);
        R(L / 2 - 5, top + 3, 4, 5, pal.Pelo);
        R(L / 2 - 7, top + 3, 2, 3, pal.Escuro);
        R(L / 2 - 5, top - 2, 4, 1, p.Carmesim ? ListraCor : PigmentoAlfa, false);
        R(L / 2 - 2, top + 1, 2, 3, pal.Claro, false); // the ruff at the chest
    }

    /// <summary>The legs for each pose (gait, the crouch, the leap).</summary>
    public static void Pernas(in LoboPose p, float L, float bodyBottom, Paleta pal)
    {
        float fx = L / 2 - 3, bx = -L / 2 + 2, h = -bodyBottom;
        void Leg(float x, float dx, float lift, Color col) { float knee = x < 0 ? 2 : 0;
            R(x + dx, bodyBottom, 2 + knee, Mathf.Max(1, (h - lift) * .5f), col);
            R(x + dx - knee * .5f, bodyBottom + (h - lift) * .5f, 2, Mathf.Max(1, (h - lift) * .5f), col); R(x + dx, -1 - lift, 2, 1, pal.Focinho_, false); }
        switch (p.Fase)
        {
            case LoboFase.Bote:
                R(fx, bodyBottom, 5, 1.6f, pal.Pelo); R(fx + 4, bodyBottom + 1, 2, 1, pal.Focinho_, false);
                R(bx - 5, bodyBottom, 5, 1.6f, pal.Pelo); R(bx - 6, bodyBottom + 1, 2, 1, pal.Focinho_, false);
                break;
            case LoboFase.Correndo:
            case LoboFase.Recuando:
            {
                bool gather = Mathf.Sin(p.T * 16) > 0;
                if (gather) { Leg(fx - 2, 0, 2, pal.Pelo); Leg(fx - 4, 0, 1, pal.Escuro); Leg(bx + 2, 0, 2, pal.Pelo); Leg(bx + 4, 0, 1, pal.Escuro); }
                else { R(fx, bodyBottom, 4, 1.6f, pal.Pelo); R(fx + 3, bodyBottom + 1, 1.6f, 2, pal.Escuro); R(bx - 4, bodyBottom, 4, 1.6f, pal.Pelo); R(bx - 5, bodyBottom + 1, 1.6f, 2, pal.Escuro); }
                break;
            }
            case LoboFase.Agachado:
                Leg(fx + 1, 0, 0, pal.Pelo); Leg(fx - 1, 0, 0, pal.Escuro); Leg(bx - 1, 0, 0, pal.Pelo); Leg(bx + 1, 0, 0, pal.Escuro); // bent, spread
                break;
            case LoboFase.Andando:
            case LoboFase.Cercando:
            {
                float s = Mathf.Sin(p.T * (p.Fase == LoboFase.Cercando ? 11 : 7)), a = s > 0 ? 1 : -1;
                Leg(fx, a, s > 0.3f ? 1 : 0, pal.Pelo); Leg(fx - 2, -a, s < -0.3f ? 1 : 0, pal.Escuro); Leg(bx, -a, s < -0.3f ? 1 : 0, pal.Pelo); Leg(bx + 2, a, s > 0.3f ? 1 : 0, pal.Escuro);
                break;
            }
            default:
                Leg(fx, 0, 0, pal.Pelo); Leg(fx - 2, 0, 0, pal.Escuro); Leg(bx, 0, 0, pal.Pelo); Leg(bx + 2, 0, 0, pal.Escuro);
                break;
        }
    }

    /// <summary>The bushy tail: hanging at rest, out on the alert and in the ring, streaming in the run, tucked in retreat.</summary>
    public static void Cauda(in LoboPose p, in LoboForma k, float L, float top, Paleta pal, float f)
    {
        float len = Mathf.Round(k.Cauda * f), x = -L / 2;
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
            {
                float lift = p.Fase == LoboFase.Alerta ? -1 : 0;
                R(x - len, top + 1 + lift, len, 3, pal.Pelo); R(x - len, top + 1 + lift, 2, 3, pal.Escuro, false);
                return;
            }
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

    /// <summary>The head, snout, eyes, ears and mouth for each pose; returns the head's top-left (for the !).</summary>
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
                hy = top + (p.Fase == LoboFase.Agachado ? 0 : -1);
                hx = L / 2;
                break;
            case LoboFase.Bote:
                hx = L / 2 + 1; hy = top;
                break;
            case LoboFase.Alerta:
                hy = top - 4; R(L / 2 - 3, top - 2, 3, 3, pal.Pelo);
                break;
            case LoboFase.Recuperando:
                hy = top - 1; hx = L / 2 - 2;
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
        // the head and the snout (open in the lunge, a snarl when crouched)
        R(hx, hy, hw, hh, pal.Pelo);
        R(hx + hw, hy + hh - 3, sn, 2, pal.Pelo);
        R(hx + hw + sn - 1, hy + hh - 3, 1, 1, pal.Focinho_, false); // the nose
        R(hx + hw, hy + hh - 1, sn, 1, p.Fase is LoboFase.Bote or LoboFase.Agachado ? Boca : pal.Claro, false);
        if (p.Fase == LoboFase.Bote) { R(hx + hw, hy + hh, sn - 1, 1, pal.Pelo); R(hx + hw + 1, hy + hh - 1, 1, 1, Dente, false); }
        if (p.Fase == LoboFase.Agachado) R(hx + hw + 1, hy + hh - 2, 1, 1, Dente, false);
        R(hx + hw - 2, hy + 1, 1, 1, p.Carmesim ? OlhoCarmesim : Olho, false);
        if (p.Carmesim) { R(hx + 1, hy, 1, hh - 1, ListraCor, false); R(hx + hw - 2, hy + 2, 2, 1, ListraCor, false); }
        R(hx, hy + hh - 1, 2, 2, pal.Claro, false); // the cheek
        Orelhas(p, k, hx, hy, pal, f, p.Fase is LoboFase.Agachado or LoboFase.Recuando);
        return new Vector2(hx, hy);
    }

    /// <summary>The ears: upright triangles; flat back when crouched or retreating.</summary>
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
        if (p.Papel == LoboPapel.Alfa) R(L / 2 - 6, top - 1, 6, 2, pal.Pelo);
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
