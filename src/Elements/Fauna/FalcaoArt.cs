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
/// and flatter the higher it flies, always crisp (you read where it is from the ground). In the <b>dive</b> the wings fold
/// back into a narrow arrow; <b>on the ground</b> after the dive it is seen from the side with its wings open and raised
/// (the opening); climbing, the wings beat. The <b>Falcão Asas-de-Nuvem</b> is white-blue and leaves a faint <b>wind
/// trail</b> behind it in flight and in the dive.
/// <b>Where to change it:</b>
/// <list type="bullet">
/// <item>body, wingspan soaring and in the dive, tail, beak, talons, the shadow's width: <c>plains_falcao.json</c> →
/// <c>shape</c> (or Inspeção F → 9); the flight in <see cref="Voo"/>, the dive in <see cref="Mergulho"/>, the ground pose
/// in <see cref="Pousado"/>, the shadow in <see cref="Sombra"/>;</item>
/// <item>the colours: <see cref="Vento"/> (the common one) and <see cref="Nuvem"/> (the rare one); the wind trail in
/// <see cref="Rastro"/> (<see cref="RastroCor"/>);</item>
/// <item>the behaviour: <c>src/Creatures/HawkBrain.cs</c>.</item>
/// </list>
/// </summary>
public static class FalcaoArt
{
    /// <summary>A plumage: back, wing, wing tips, belly, belly streaks, tail, tail bars, beak and talons.</summary>
    public readonly record struct Paleta(Color Dorso, Color Asa, Color Pontas, Color Ventre, Color Estrias, Color Cauda, Color Barras, Color Bico);

    /// <summary>The Falcão-de-Vento: brown back, dark tips, pale streaked belly, barred tail, yellow beak base and feet.</summary>
    public static readonly Paleta Vento = new(new("#6b4a32"), new("#5a3e2a"), new("#2e2018"), new("#e8dcc0"), new("#8a6a48"), new("#7a5a3c"), new("#c8b490"), new("#e8c040"));
    /// <summary>The Falcão Asas-de-Nuvem: white-blue, grey-blue tips, pale tail.</summary>
    public static readonly Paleta Nuvem = new(new("#dfe9f2"), new("#c8dcea"), new("#7f9fbe"), new("#f6f9fc"), new("#b4c8dc"), new("#d4e2ee"), new("#9fb8d0"), new("#e8c040"));

    /// <summary>Outline, eye, the wind trail's colour, the shadow.</summary>
    public static readonly Color Contorno = new("#16140f"), Olho = new("#16140f"), RastroCor = new(0.75f, 0.9f, 1f, 0.55f), SombraCor = new(8 / 255f, 10 / 255f, 8 / 255f, 0.4f);

    private readonly struct Px { public readonly Rect2 R; public readonly Color C; public readonly bool O; public Px(Rect2 r, Color c, bool o) { R = r; C = c; O = o; } }
    [ThreadStatic] private static List<Px>? _list;
    [ThreadStatic] private static int _side;
    [ThreadStatic] private static float _dy;

    private static void R(float x, float y, float w, float h, Color c, bool outline = true)
    {
        if (w <= 0 || h <= 0) return;
        float X = _side < 0 ? -x - w : x;
        _list!.Add(new Px(new Rect2(Mathf.Round(X), Mathf.Round(y + _dy), Mathf.Max(1, Mathf.Round(w)), Mathf.Max(1, Mathf.Round(h))), c, outline));
    }

    private static void Flush(CanvasItem c, float flash)
    {
        foreach (var px in _list!) if (px.O) c.DrawRect(px.R.Grow(1), Contorno);
        foreach (var px in _list!) c.DrawRect(px.R, flash > 0 ? px.C.Lerp(Colors.White, Mathf.Clamp(flash * 3, 0, 0.85f)) : px.C);
        _list.Clear();
    }

    /// <summary>Draws the hawk <paramref name="p"/> (its shadow at the origin, the bird <see cref="FalcaoPose.Altura"/> above).</summary>
    public static void Draw(CanvasItem c, FalcaoPose p)
    {
        Sombra(c, p);
        Ave(c, p);
    }

    /// <summary>The bird only (the node draws the shadow on the ground layer and the bird above everything).</summary>
    public static void Ave(CanvasItem c, FalcaoPose p)
    {
        var k = p.Forma.OuPadrao();
        var pal = p.AsasDeNuvem ? Nuvem : Vento;
        _list ??= new List<Px>(); _side = p.Lado < 0 ? -1 : 1; _dy = -Mathf.Round(p.Altura);
        if (p.AsasDeNuvem && p.Fase is FalcaoFase.Planando or FalcaoFase.Guinchando or FalcaoFase.Mergulho or FalcaoFase.Subindo) Rastro(c, p, k);
        switch (p.Fase)
        {
            case FalcaoFase.Mergulho: Mergulho(p, k, pal); break;
            case FalcaoFase.Pousado: Pousado(p, k, pal, false); break;
            case FalcaoFase.Morto: Pousado(p, k, pal, true); break;
            default: Voo(p, k, pal); break;
        }
        Flush(c, p.Flash);
        if (p.Marca && p.Fase == FalcaoFase.Guinchando)
            AmeacaArt.Draw(c, new Vector2(_side * (k.Corpo / 2 + 1) - (_side < 0 ? 1 : 0), _dy - k.Asa * 0.6f - 2), p.Aviso);
    }

    /// <summary>
    /// The flight, seen from above: the body along the heading, the head and beak in front, the wings spread across (the far
    /// wing above, the near one below), the barred tail fanned behind. Climbing, the wings beat; screeching, the beak opens.
    /// </summary>
    public static void Voo(in FalcaoPose p, in FalcaoForma k, Paleta pal)
    {
        float L = k.Corpo, half = L / 2, span = k.Asa;
        float beat = p.Fase == FalcaoFase.Subindo ? Mathf.Sin(p.T * 14) : Mathf.Sin(p.T * 2) * 0.15f;
        float far = Mathf.Round(span * (0.75f + 0.25f * beat)), near = Mathf.Round(span * (0.75f + 0.25f * -beat));
        // the tail, fanned and barred
        R(-half - k.Cauda, -2, k.Cauda, 4, pal.Cauda); R(-half - k.Cauda + 1, -2, 1, 4, pal.Barras, false); R(-half - k.Cauda + 3, -2, 1, 4, pal.Barras, false);
        // the wings: broad at the shoulder, the dark tips spread like fingers
        for (int side = -1; side <= 1; side += 2)
        {
            float reach = side < 0 ? far : near;
            for (int row = 1; row <= reach; row++)
            {
                float t = row / reach;
                float edge = 2 - 6 * t * t;
                float chord = 2 + 4 * (1 - t);
                R(edge - chord, side * row, chord, 1, t > .76f ? pal.Pontas : pal.Asa);
                if (t < .68f) R(edge - 1, side * row, 1, 1, pal.Dorso, false);
            }
        }
        // the body and the head
        R(-half, -2, L, 4, pal.Dorso); R(-half + 1, -1, L - 3, 2, pal.Ventre, false); R(-half + 2, 0, 1, 1, pal.Estrias, false); R(-half + 4, -1, 1, 1, pal.Estrias, false);
        R(half - 1, -2, 3, 4, pal.Dorso); R(half + 1, -1, 1, 1, Olho, false);
        R(half + 2, -1, k.Bico, 2, pal.Bico); if (p.Fase == FalcaoFase.Guinchando) R(half + 2, 0, k.Bico, 1, Contorno, false);
    }

    /// <summary>The dive: wings folded back into a narrow arrow, the talons forward under the head.</summary>
    public static void Mergulho(in FalcaoPose p, in FalcaoForma k, Paleta pal)
    {
        float L = k.Corpo + 2, half = L / 2, w = k.AsaMergulho;
        R(-half - k.Cauda + 2, -1, k.Cauda - 1, 2, pal.Cauda);
        for (int row = 1; row <= Mathf.RoundToInt(w); row++)
        {
            float fold = row / w;
            float front = half - 1 - fold * L;
            float back = -half - 1 - fold * k.Cauda;
            Color feather = row == Mathf.RoundToInt(w) ? pal.Pontas : pal.Asa;
            R(back, -row, front - back, 1, feather);
            R(back, row, front - back, 1, feather);
        }
        R(-half, -2, L, 4, pal.Dorso); R(-half + 1, -1, L - 2, 2, pal.Ventre, false);
        R(half, -1, 2, 3, pal.Dorso); R(half + 1, -1, 1, 1, Olho, false); R(half + 2, -1, k.Bico, 2, pal.Bico);
        R(half - 1, 2, 1, k.Garra + 1, pal.Bico); R(half + 1, 2, 1, k.Garra + 1, pal.Bico); // talons out
    }

    /// <summary>On the ground (side view): wings open and raised to climb — the opening; dead: on its side, wings flat.</summary>
    public static void Pousado(in FalcaoPose p, in FalcaoForma k, Paleta pal, bool morto)
    {
        if (morto)
        {
            R(-k.Asa, -2, k.Asa * 2, 2, pal.Asa); R(-k.Asa, -2, 2, 2, pal.Pontas, false); R(k.Asa - 2, -2, 2, 2, pal.Pontas, false);
            R(-k.Corpo / 2, -4, k.Corpo, 3, pal.Dorso); R(-k.Corpo / 2 - k.Cauda + 1, -3, k.Cauda, 2, pal.Cauda);
            R(k.Corpo / 2, -4, 2, 2, pal.Dorso); R(k.Corpo / 2 + 2, -3, k.Bico, 1, pal.Bico);
            return;
        }
        float flap = Mathf.Sin(p.T * 9) > 0 ? 1 : 0;
        float bodyTop = -9;
        // the raised wings (behind the body), the dark tips up
        for (int row = 0; row < 7; row++)
        {
            float spread = row * k.Asa / 14;
            float chord = 4 - row / 3;
            R(-3 - spread, bodyTop - row + flap, chord, 2, row > 4 ? pal.Pontas : pal.Asa);
            R(2 + spread, bodyTop - row - flap, chord, 2, row > 4 ? pal.Pontas : pal.Asa);
        }
        // the body, upright, the streaked belly, the tail down behind
        R(-3, bodyTop, 6, 7, pal.Dorso); R(-1, bodyTop + 2, 3, 5, pal.Ventre, false); R(0, bodyTop + 3, 1, 1, pal.Estrias, false); R(1, bodyTop + 5, 1, 1, pal.Estrias, false);
        R(-4, bodyTop + 6, 2, k.Cauda - 1, pal.Cauda); R(-4, bodyTop + 7, 2, 1, pal.Barras, false);
        R(1, bodyTop - 3, 4, 3, pal.Dorso); R(3, bodyTop - 2, 1, 1, Olho, false); R(5, bodyTop - 2, k.Bico, 2, pal.Bico);
        // the legs and talons gripping the ground
        R(-1, -2, 1, 2, pal.Bico, false); R(1, -2, 1, 2, pal.Bico, false); R(-2, -1, k.Garra + 1, 1, pal.Bico, false); R(1, -1, k.Garra + 1, 1, pal.Bico, false);
    }

    /// <summary>
    /// The shadow on the ground, at the origin: the bird's silhouette (wings spread in flight, an arrow in the dive), always
    /// crisp, smaller and flatter the higher it flies.
    /// </summary>
    public static void Sombra(CanvasItem c, FalcaoPose p)
    {
        var k = p.Forma.OuPadrao();
        if (p.Fase is FalcaoFase.Pousado or FalcaoFase.Morto) { c.DrawRect(new Rect2(-k.Sombra / 2, -1, k.Sombra, 3), SombraCor); return; }
        float s = Mathf.Clamp(1 - p.Altura / 260f, 0.55f, 1);
        float w = Mathf.Round(k.Sombra * s), body = Mathf.Round((k.Corpo + k.Cauda) * s);
        if (p.Fase == FalcaoFase.Mergulho) { c.DrawRect(new Rect2(-body / 2, -1, body, 2), SombraCor); c.DrawRect(new Rect2(-2, -2, 3, 4), SombraCor); return; }
        c.DrawRect(new Rect2(-body / 2, -1, body, 2), SombraCor);
        c.DrawRect(new Rect2(-1, -Mathf.Round(w * 0.35f), 3, Mathf.Round(w * 0.7f)), SombraCor); // the wings, flattened by the slant
    }

    /// <summary>The Asas-de-Nuvem's wind trail: three faint streaks behind it, longer in the dive.</summary>
    public static void Rastro(CanvasItem c, in FalcaoPose p, in FalcaoForma k)
    {
        float len = p.Fase == FalcaoFase.Mergulho ? 16 : 9;
        for (int i = 0; i < 3; i++)
        {
            float y = _dy + (i - 1) * 3 + Mathf.Sin(p.T * 3 + i) * 0.6f;
            float x0 = -k.Corpo / 2 - k.Cauda - 2 - i * 2, a = 0.5f - i * 0.12f;
            float X = _side < 0 ? -x0 : x0 - len;
            c.DrawRect(new Rect2(Mathf.Round(X), Mathf.Round(y), len, 1), new Color(RastroCor, RastroCor.A * a * 2));
        }
    }
}
