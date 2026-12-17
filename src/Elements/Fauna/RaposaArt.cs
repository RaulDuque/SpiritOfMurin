using System;
using Godot;


namespace SpiritOfMurin.Elements;

/// <summary>What the Raposa Ruiva is doing, for its drawing (T08d).</summary>
public enum RaposaFase
{
    /// <summary>Sitting, the tail curled round the front paws.</summary>
    Sentada,
    /// <summary>Sitting, the ears turned toward a noise (<see cref="RaposaPose.Orelhas"/>).</summary>
    Escutando,
    /// <summary>Curled up asleep, the tail over the nose (outside its hours).</summary>
    Deitada,
    /// <summary>Standing, looking (at the player, or at a rabbit before it moves).</summary>
    EmPe,
    /// <summary>Walking (back to its ground, sniffing about).</summary>
    Andando,
    /// <summary>Low, slow, head and ears forward, the tail straight back: stalking a rabbit.</summary>
    Espreitando,
    /// <summary>Stretched out at full run, the tail streaming (it flicks to mark a turn, <see cref="RaposaPose.Cauda"/>).</summary>
    Correndo,
    /// <summary>Braking: front legs braced forward, head up, dust — at a burrow's mouth.</summary>
    Freando,
    /// <summary>Head down to the ground, tail up: sniffing where the prey was last.</summary>
    Farejando,
    /// <summary>Running away, the tail low and the ears back.</summary>
    Fugindo,
    /// <summary>Head down over its catch.</summary>
    Comendo,
    /// <summary>Dead (the carcass): on its side.</summary>
    Morta,
}

/// <summary>Everything the fox's drawing needs at one moment (local pixels, origin at its feet on the ground).</summary>
public struct RaposaPose
{
    /// <summary>What it is doing.</summary>
    public RaposaFase Fase;
    /// <summary>+1 facing right, −1 facing left.</summary>
    public int Lado;
    /// <summary>Seconds running (the legs' stride, breathing, the tail's sway).</summary>
    public float T;
    /// <summary>−1 … +1: the tail's flick when it turns while running (which way the next turn goes).</summary>
    public float Cauda;
    /// <summary>−1 … +1: the ears turned toward a noise behind (−1) or ahead (+1); 0 straight up.</summary>
    public float Orelhas;
    /// <summary>How far it is hidden in tall grass (0 … 1): the body sinks, the ears and the tail stay up.</summary>
    public float Capim;
    /// <summary>0–1: a white flash right after a hit.</summary>
    public float Flash;
    /// <summary>True for the rare Raposa Prateada (silver coat).</summary>
    public bool Prateada;
    /// <summary>The shape (editable, <c>plains_raposa.json</c> → <c>shape</c>; 0 = the defaults).</summary>
    public RaposaForma Forma;
    // Absent for gallery poses, which keep their own preview clock.
    public float? Passada, Apoio, Freio, Meio, Ponta;
    public bool Seco;
}

/// <summary>The fox's shape, in data (<c>assets/data/plains/plains_raposa.json</c> → <c>shape</c>).</summary>
public struct RaposaForma
{
    /// <summary>Body length, px.</summary>
    public float Corpo;
    /// <summary>Snout length past the head, px (longer = a narrower, longer muzzle).</summary>
    public float Focinho;
    /// <summary>Ear height, px.</summary>
    public float Orelha;
    /// <summary>Tail length, px.</summary>
    public float Cauda;
    /// <summary>Tail thickness at its bushiest, px.</summary>
    public float CaudaGrossura;
    /// <summary>Leg length, px.</summary>
    public float Perna;

    /// <summary>The values the board was drawn with.</summary>
    public static RaposaForma Padrao => new() { Corpo = 14, Focinho = 4, Orelha = 4, Cauda = 11, CaudaGrossura = 4, Perna = 5 };

    /// <summary>This shape, with any 0 value replaced by the default.</summary>
    public readonly RaposaForma OuPadrao()
    {
        var d = Padrao;
        return new RaposaForma
        {
            Corpo = Corpo > 0 ? Corpo : d.Corpo, Focinho = Focinho > 0 ? Focinho : d.Focinho, Orelha = Orelha > 0 ? Orelha : d.Orelha,
            Cauda = Cauda > 0 ? Cauda : d.Cauda, CaudaGrossura = CaudaGrossura > 0 ? CaudaGrossura : d.CaudaGrossura, Perna = Perna > 0 ? Perna : d.Perna,
        };
    }
}

/// <summary>11C · Caçadora Silenciosa. The brain supplies the pose, the renderer only articulates it.</summary>
public static class RaposaArt
{
    private static readonly Color Shadow = new(8/255f, 10/255f, 8/255f, .35f);
    private static readonly Color Dust = new("#d6b887");

    public static void Draw(CanvasItem c, RaposaPose p)
    {
        var k = p.Forma.OuPadrao();
        int side = p.Lado < 0 ? -1 : 1;
        var g = FaunaPixel.Small(true, p.Prateada, side);
        var state = p.Fase;
        bool listen = state == RaposaFase.Escutando;
        bool sit = listen || state == RaposaFase.Sentada;
        bool dead = state == RaposaFase.Morta, rest = dead || state == RaposaFase.Deitada;
        bool flee = state == RaposaFase.Fugindo, run = flee || state == RaposaFase.Correndo;
        bool stalk = state == RaposaFase.Espreitando, walk = stalk || state == RaposaFase.Andando;
        bool feed = state == RaposaFase.Comendo, low = feed || state == RaposaFase.Farejando;
        bool brake = state == RaposaFase.Freando;
        float stop = brake ? p.Freio ?? Mathf.PosMod(p.T * 2, 1) : 0;
        float push = brake ? Mathf.Sin(Mathf.Pi * stop) : 0;
        float a = dead ? 0 : p.Passada ?? p.T * (run ? 22 : stalk ? 5 : walk ? 9 : 2.4f);
        float power = (run || walk) ? p.Apoio ?? 1 : 0;
        float extension = run ? Mathf.Cos(a) * 2.5f * power : 0;
        float bob = dead ? 0 : rest ? .5f * Mathf.Sin(a) : walk ? .6f * Mathf.Sin(2*a) * power : .55f * Mathf.Sin(a) * (run ? power : 1);
        float rise = run ? Mathf.Max(0, Mathf.Sin(a)) * 3 * power : 0;
        float hip = sit ? -4 : -k.Corpo * .5f - extension;
        float back = rest ? -4 + bob : sit ? -6 : stalk ? -8 : brake ? -12 - 2 * push : -11 - rise + bob;
        float shoulder = sit ? 2 : k.Corpo * .5f - 1 + extension;
        float front = rest ? -4 : sit ? -13 + bob : stalk ? -7 : brake ? -10 + 2 * push : -12 - rise + bob;
        if (!rest && !sit)
        {
            back += 5 - k.Perna;
            front += 5 - k.Perna;
        }
        float hx = shoulder + (sit ? 2 : low ? 5 : stalk ? 6 : 4);
        float hy = rest ? -4 : low ? -5 + Mathf.Sin(a * (feed ? 3 : 1)) : front - (state == RaposaFase.EmPe ? 6 : stalk ? 0 : 2);
        if (listen) { hx += 1; hy -= 2; }
        if (flee) hy += 1;
        if (feed) hx -= 2;
        if (!dead)
        {
            float radius = Mathf.Round((sit ? 8 : 12) - rise * .7f);
            c.DrawRect(new Rect2(-radius, -1, radius * 2, 3), Shadow);
        }

        void Pata(bool fore, bool near)
        {
            float x = (fore ? shoulder : hip) + (near ? 0 : 2), y = fore ? front : back;
            float t = a + (near ? 0 : run ? .65f : Mathf.Pi) + (fore ? 0 : Mathf.Pi);
            // Positive sine lifts the paw. During contact it must sweep backwards.
            float step = brake ? (fore ? 3 + push : -3) : -Mathf.Cos(t) * power * (run ? 6 : stalk ? 2 : 3);
            float foot = x + step + (fore ? 1 : -1);
            float ground = -1 - rise - power * Mathf.Max(0, Mathf.Sin(t)) * (run ? 4 : 2);
            float knee = x + (fore ? -1 : 3) + step * .3f, ky = y + (fore ? 5 : 4);
            float ankle = (foot + knee) * .5f + (fore ? .5f : -2), ay = (ky + ground) * .5f;
            if (rest || sit && !fore)
            {
                foot = x + (dead && !fore ? -4 : 5);
                ground = -1; ky = -3; ay = -2; ankle = x + 1;
            }
            g.Line(x-1, y, knee-1, ky, near ? 3 : 1, fore ? 2 : 3);
            g.Line(knee, ky, ankle, ay, near ? 2 : 1, 2);
            g.Line(ankle, ay, foot, ground, 0);
            g.Dot(foot, ground, 0, 3);
        }

        if (!sit && !rest || dead) Cauda(g, p, k, hip, back, a, power, push, false);
        Pata(false, false); Pata(true, false);
        int length = Mathf.Max(1, Mathf.RoundToInt(shoulder - hip));
        for (int i = 0; i <= length; i++)
        {
            float z = (float)i / length;
            float y = Mathf.Lerp(back, front, z) - (run ? 1 - Mathf.Cos(a) * power : 1) * Mathf.Sin(z * Mathf.Pi);
            float depth = rest ? 3 : 3 + Mathf.Round(z * z * 2);
            g.Dot(hip+i, y-depth, 3, 1, depth*2);
            g.Dot(hip+i, y-depth, 4, 1, 2);
            if (FaunaAmbiente.Rim && !dead && i % 6 < 4) g.Dot(hip+i, y-depth, 67);
            g.Dot(hip+i, y+depth-1, z > .6f ? 6 : 2);
        }
        Pata(false, true); Pata(true, true);
        g.Oval(hip, back, 3, 3, 3);
        g.Line(hip-2, back-2, hip+1, back-3, 4);
        g.Line(shoulder-2, front-1, hx-1, hy, 3, 4);
        g.Line(shoulder, front+3, hx+1, hy+2, 6, 2);
        if ((sit || rest) && !dead) Cauda(g, p, k, hip, back, a, power, push, true);
        Cabeca(g, p, k, hx, hy, a);
        g.Paint(c, p.Flash, 0, Mathf.Round(Mathf.Clamp(p.Capim, 0, 1) * 3));

        if (brake && p.Seco && stop < .8f)
            for (int j = 0; j < 3; j++)
                c.DrawRect(new Rect2(side * Mathf.Round(shoulder + 6 + stop * 5 + j), -1 - Mathf.Round(j * stop * 3), 1, 1),
                    new Color(Dust, .8f - stop));
    }

    private static void Cabeca(FaunaPixel g, RaposaPose p, RaposaForma k, float x, float y, float a)
    {
        bool run = p.Fase is RaposaFase.Correndo or RaposaFase.Fugindo;
        bool rest = p.Fase is RaposaFase.Deitada or RaposaFase.Morta;
        bool feed = p.Fase == RaposaFase.Comendo, sniff = p.Fase == RaposaFase.Farejando;
        for (int j = 0; j < 2; j++)
        {
            float ex = x - 3 + j * 5, ey = y - 2;
            float lean = p.Fase switch
            {
                RaposaFase.Escutando => (j == 0 ? -3 : 2) + p.Orelhas,
                RaposaFase.Espreitando => 2,
                RaposaFase.Fugindo => -5,
                _ => run ? -3 : rest ? -3 : .65f * Mathf.Sin(a + j)
            };
            int height = rest ? 2 : Mathf.Max(2, Mathf.RoundToInt(k.Orelha) + 1 + j);
            for (int i = 0; i < height; i++)
            {
                float u = (float)i / height, left = ex - 2 + (lean + 2) * u;
                g.Dot(left, ey-i, 1, Mathf.Max(1, 5 - 4*u));
                if (i < height-2) g.Dot(left+1, ey-i, 4, Mathf.Max(1, 3 - 4*u));
            }
        }
        g.Oval(x, y, 4, 3, 3);
        g.Line(x-4, y+1, x, y+3, 6, 2);
        g.Line(x-5, y, x-1, y+1, 5);
        float tip = x + 4 + k.Focinho + (sniff ? 1.5f * Mathf.Sin(a) : 0);
        float ty = feed || sniff ? Mathf.Min(-2, y+4) : y+1;
        g.Line(x+1, y, tip, ty, 4, 2);
        g.Line(x+1, y+2, tip, ty+1, 6);
        if (feed) g.Line(x+1, y+2, tip-1, ty+1+Mathf.Sin(3*a), 2);
        g.Dot(tip, ty, 0, 2, 2);
        g.Dot(x+1, y-1, 0, 3);
        if (!rest) g.Dot(x+2, y-1, 57);
        g.Line(x-2, y-3, x+2, y-2, 4);
    }

    private static void Cauda(FaunaPixel g, RaposaPose p, RaposaForma k, float hip, float back,
        float a, float power, float push, bool curl)
    {
        int count = Mathf.Clamp(Mathf.RoundToInt(k.Cauda + 6), 6, 32);
        float x = hip, y = back;
        bool dead = p.Fase == RaposaFase.Morta;
        float arc = p.Fase switch
        {
            RaposaFase.Freando => -.62f - .63f * push,
            RaposaFase.Fugindo => .34f,
            RaposaFase.Espreitando => .04f,
            RaposaFase.Correndo => -.18f,
            RaposaFase.Farejando or RaposaFase.Comendo => .17f,
            _ => .48f
        };
        for (int i = 1; i <= count; i++)
        {
            float z = (float)i / count;
            if (dead) { x = hip - z * count; y = -3 + Mathf.Sin(z * Mathf.Pi); }
            else if (curl)
            {
                x = hip - 7 * Mathf.Sin(z * Mathf.Pi) + z * 13;
                y = Mathf.Lerp(back, -2, Mathf.Sin(z * Mathf.Pi / 2));
            }
            else
            {
                float mid = p.Meio ?? p.Cauda, end = p.Ponta ?? mid;
                float turn = z < .5f ? Mathf.Lerp(p.Cauda, mid, z*2) : Mathf.Lerp(mid, end, z*2-1);
                float bend = p.Fase switch
                {
                    RaposaFase.Correndo or RaposaFase.Fugindo => .25f * power * Mathf.Sin(a - z*2.6f),
                    RaposaFase.Andando => .12f * power * Mathf.Sin(a - z*2.6f),
                    RaposaFase.Espreitando => -.22f * z,
                    RaposaFase.EmPe or RaposaFase.Farejando or RaposaFase.Comendo => -.98f * z*z,
                    _ => 0
                };
                float angle = arc + bend - .28f * turn;
                x -= Mathf.Cos(angle);
                y = Mathf.Min(-3, y + Mathf.Sin(angle));
            }
            int radius = Mathf.Max(1, Mathf.RoundToInt((k.CaudaGrossura * .75f + .05f) * Mathf.Pow(Mathf.Max(0, Mathf.Sin(Mathf.Pi*z)), .65f) + .5f));
            bool tip = z > .72f;
            g.Oval(x, y, Mathf.Max(1, Mathf.RoundToInt(radius*.6f)), radius, tip ? 5 : p.Prateada ? 1 : 2);
            g.Dot(x, y-radius, tip ? 6 : p.Prateada ? 2 : 3, 2, radius+1);
            g.Dot(x, y-radius, tip ? 6 : 4, 2);
        }
    }
}
