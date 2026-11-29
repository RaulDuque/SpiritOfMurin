using System;
using Godot;
using SpiritOfMurin.Characters;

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

/// <summary>
/// The Raposa Ruiva's drawing (T08d, element standard), seen from the side like the other animals: a red-orange body with
/// a cream chest and muzzle, a narrow snout, triangular ears with black backs, dark legs and a big bushy tail with a pale
/// tip. Each moment has its own silhouette — sitting with the tail round the paws, ears turned to a noise, stalking low
/// with the tail straight back, stretched at full run with the tail flicking, braced at a burrow, nose to the ground.
/// In tall grass the body sinks but the ears and the tail tip stay above it (<see cref="RaposaPose.Capim"/>).
/// <b>Where to change it:</b>
/// <list type="bullet">
/// <item>the <b>snout</b>, <b>ears</b>, <b>tail</b> (length, thickness), body and legs: <c>plains_raposa.json</c> → <c>shape</c>,
/// or the Inspeção (F → 6); the head and snout in <see cref="Cabeca"/>; the ears in <see cref="Orelhas"/>; the tail's curve in
/// <see cref="Cauda"/>; the legs of each pose in <see cref="Pernas"/>;</item>
/// <item>the <b>coat</b>, the <b>tail tip</b> and the <b>paws</b>: the colours at the top (<see cref="Pelo"/>, <see cref="PontaCauda"/>,
/// <see cref="Patas"/>);</item>
/// <item>where the body sits in each pose: <see cref="Postura"/>; the behaviour: <c>src/Creatures/FoxBrain.cs</c>.</item>
/// </list>
/// </summary>
public static class RaposaArt
{
    /// <summary>Colours: outline, the red coat, its dark (back and tail), its light, the cream chest and muzzle, the pale tail tip, the dark paws and ear backs, eye, nose.</summary>
    public static readonly Color Contorno = new("#16140f"), Pelo = new("#c8642a"), PeloEscuro = new("#94461e"), PeloLuz = new("#e08a48"),
        Peito = new("#f0e2c8"), PontaCauda = new("#f6f1e4"), Patas = new("#2a1a12"), Olho = new("#16140f"), Nariz = new("#1a1210");

    /// <summary>The ground shadow and the dust of a brake.</summary>
    public static readonly Color SombraCor = new(8 / 255f, 10 / 255f, 8 / 255f, 0.35f), Poeira = new(0.78f, 0.72f, 0.56f, 0.75f);

    /// <summary>A coat: the six colours a fox is painted with.</summary>
    public readonly record struct Paleta(Color Pelo, Color PeloEscuro, Color PeloLuz, Color Peito, Color PontaCauda, Color Patas);

    /// <summary>The Raposa Ruiva's coat (the constants above).</summary>
    public static Paleta Ruiva => new(Pelo, PeloEscuro, PeloLuz, Peito, PontaCauda, Patas);

    /// <summary>The rare Raposa Prateada's coat: silver-grey, a dark tail with a white tip, dark legs.</summary>
    public static readonly Paleta Prateada = new(new("#8e8c88"), new("#4e4c4a"), new("#bdbab4"), new("#ecebe6"), new("#ffffff"), new("#1e1c1a"));

    [ThreadStatic] private static Paleta _p;
    [ThreadStatic] private static PixelPainter? _paint;

    /// <summary>Where the body is in a pose (facing right): back x, length, top y, height; head anchor; tail root, angle (deg, 0 = straight back, + up) and droop.</summary>
    public readonly record struct Corpo(float X, float Len, float Top, float H, Vector2 Head, bool HeadDown, Vector2 TailRoot, float TailAngle);

    /// <summary>The body's place in each pose (facing right; the head anchor is the top-left of the head).</summary>
    public static Corpo Postura(in RaposaPose p, in RaposaForma k)
    {
        float L = k.Corpo, leg = k.Perna;
        float top = -(leg + 4); // the body's top on standing legs
        switch (p.Fase)
        {
            case RaposaFase.Espreitando:
            {
                float t = top + 3;
                return new Corpo(-L / 2, L, t, 4, new(L / 2 - 1, t - 1), false, new(-L / 2, t + 1), 0);
            }
            case RaposaFase.Correndo or RaposaFase.Fugindo:
            {
                float t = top + 1, len = L + 3, bob = Mathf.Round(Mathf.Sin(p.T * 18f));
                return new Corpo(-len / 2, len, t + bob, 4, new(len / 2 - 1, t - 3 + bob), false, new(-len / 2, t + 1 + bob), p.Fase == RaposaFase.Fugindo ? -35 : 8 + 22 * Mathf.Clamp(p.Cauda, -1, 1));
            }
            case RaposaFase.Freando:
            {
                float t = top + 1;
                return new Corpo(-L / 2 - 1, L, t, 4, new(L / 2 - 2, t - 5), false, new(-L / 2 - 1, t + 2), 40);
            }
            case RaposaFase.Farejando or RaposaFase.Comendo:
                return new Corpo(-L / 2, L, top, 4, new(L / 2, top + 3), true, new(-L / 2, top + 1), 25);
            case RaposaFase.Morta:
                return new Corpo(-L / 2, L, -4, 4, new(L / 2 - 1, -5), false, new(-L / 2, -3), -5);
            default: // standing, walking
                return new Corpo(-L / 2, L, top, 4, new(L / 2 - 1, top - 4), false, new(-L / 2, top + 1), -25);
        }
    }

    /// <summary>Draws the fox on <paramref name="c"/> in <paramref name="p"/>.</summary>
    public static void Draw(CanvasItem c, in RaposaPose p)
    {
        var pp = _paint ??= new PixelPainter();
        var k = p.Forma.OuPadrao();
        int s = p.Lado < 0 ? -1 : 1;
        _p = p.Prateada ? Prateada : Ruiva;
        c.DrawRect(new Rect2(-12, -1, 24, 3), SombraCor);
        if (p.Fase is RaposaFase.Sentada or RaposaFase.Escutando) { Sentada(c, pp, p, k, s); return; }
        if (p.Fase == RaposaFase.Deitada) { Deitada(c, pp, p, k, s); return; }
        var b = Postura(p, k);
        float sink = Mathf.Round(Mathf.Clamp(p.Capim, 0, 1) * 3);
        // far legs (dark), the tail behind, the body, the head and the near legs
        Pernas(pp, p, k, b, s, far: true);
        Cauda(pp, b.TailRoot, b.TailAngle, k, s, p.T, p.Fase is RaposaFase.Correndo or RaposaFase.Fugindo);
        R(pp, s, b.X, b.Top + sink, b.Len, b.H - sink * 0.3f, _p.Pelo);
        R(pp, s, b.X, b.Top + sink, b.Len, 1, _p.PeloEscuro);
        R(pp, s, b.X + b.Len * 0.55f, b.Top + b.H - 1 + sink * 0.7f, b.Len * 0.45f, 1, _p.Peito);
        if (p.Fase != RaposaFase.Morta) Pernas(pp, p, k, b, s, far: false);
        Cabeca(pp, b, k, s, p);
        pp.Flush(c, Contorno, p.Flash > 0.5f ? Colors.White : null);
        Detalhes(c, b, k, s, p);
        if (p.Fase == RaposaFase.Freando)
            for (int i = 0; i < 4; i++) D(c, s, b.X + b.Len + 3 + i * 2, -1 - (i % 2), Poeira);
    }

    /// <summary>The head: skull, the narrow snout (<see cref="RaposaForma.Focinho"/>), the cream lower muzzle; ears on top.</summary>
    public static void Cabeca(PixelPainter pp, in Corpo b, in RaposaForma k, int s, in RaposaPose p)
    {
        Vector2 h = b.Head;
        if (b.HeadDown)
        {
            // nose to the ground: the neck slopes down from the shoulders, the snout points at the ground
            pp.Line(s * (b.X + b.Len - 2), b.Top + 1, s * (h.X + 1), h.Y, _p.Pelo, 3);
            R(pp, s, h.X, h.Y, 4, 3, _p.Pelo);
            R(pp, s, h.X + 2, h.Y + 3, 2, (int)Mathf.Max(1, k.Focinho - 1), _p.Pelo);
            Orelhas(pp, new Vector2(h.X, h.Y), k, s, p, down: true);
            return;
        }
        R(pp, s, h.X, h.Y, 5, 4, _p.Pelo);                       // the skull
        R(pp, s, h.X + 5, h.Y + 1, k.Focinho, 2, _p.Pelo);        // the narrow snout
        R(pp, s, h.X + 2, h.Y + 3, 3 + k.Focinho * 0.5f, 1, _p.Peito); // the cream lower muzzle
        R(pp, s, h.X - 1, h.Y + 2, 2, 4, _p.Pelo);                // the neck into the body
        Orelhas(pp, h, k, s, p, down: false);
    }

    /// <summary>
    /// The ears: two triangles <see cref="RaposaForma.Orelha"/> high. Forward and up when stalking, flat back when fleeing,
    /// tilted toward a noise (<see cref="RaposaPose.Orelhas"/>) when listening.
    /// </summary>
    public static void Orelhas(PixelPainter pp, Vector2 h, in RaposaForma k, int s, in RaposaPose p, bool down)
    {
        float lean = p.Fase switch { RaposaFase.Fugindo => -3, RaposaFase.Espreitando => 1, RaposaFase.Correndo => -1, _ => Mathf.Round(Mathf.Clamp(p.Orelhas, -1, 1) * 2) };
        float hgt = p.Fase == RaposaFase.Fugindo ? Mathf.Max(2, k.Orelha - 2) : k.Orelha;
        for (int e = 0; e < 2; e++)
        {
            float ex = h.X + (e == 0 ? 0.5f : 3), ey = down ? h.Y : h.Y;
            Color col = e == 0 ? _p.PeloEscuro : _p.Pelo;
            for (int i = 0; i < hgt; i++)
            {
                float w = Mathf.Max(1, 2 - Mathf.Floor(i * 2 / hgt));
                float x = ex + Mathf.Round(lean * i / Mathf.Max(1, hgt));
                R(pp, s, x, ey - 1 - i, w, 1, i >= hgt - 1 ? _p.Patas : col);
            }
        }
    }

    /// <summary>
    /// The tail: a bushy curve from the rump, thickest in the middle (<see cref="RaposaForma.CaudaGrossura"/>), with the pale
    /// tip. <paramref name="angle"/> is degrees above straight back; running, it streams and sways.
    /// </summary>
    public static void Cauda(PixelPainter pp, Vector2 root, float angle, in RaposaForma k, int s, float t, bool running)
    {
        int n = (int)k.Cauda;
        float a0 = Mathf.DegToRad(angle);
        for (int i = 0; i <= n; i++)
        {
            float q = i / (float)n;
            float a = a0 + (running ? 0.15f * Mathf.Sin(t * 12f + q * 2) : -0.25f * q); // at rest it curves down a little
            Vector2 at = root + new Vector2(-Mathf.Cos(a), -Mathf.Sin(a)) * i;
            float w = Mathf.Round(1 + (k.CaudaGrossura - 1) * Mathf.Sin(Mathf.Pi * Mathf.Min(1, q * 1.25f)));
            Color col = q > 0.78f ? _p.PontaCauda : q < 0.2f ? _p.PeloEscuro : _p.Pelo;
            R(pp, s, at.X, at.Y - w / 2, 1, Mathf.Max(1, w), col);
        }
    }

    /// <summary>The legs of each pose (dark paws): the stride while walking or running, braced forward when braking, folded low when stalking.</summary>
    public static void Pernas(PixelPainter pp, in RaposaPose p, in RaposaForma k, in Corpo b, int s, bool far)
    {
        float y0 = b.Top + b.H - 1, front = b.X + b.Len - 3, back = b.X + 2, off = far ? 1 : 0;
        Color col = far ? _p.Patas : _p.PeloEscuro;
        switch (p.Fase)
        {
            case RaposaFase.Correndo or RaposaFase.Fugindo:
            {
                float g = Mathf.Sin(p.T * 18f + (far ? 1.2f : 0));
                // the gallop: front legs reach forward as the back ones push back, and gather
                pp.Line(s * (front + off), y0, s * (front + off + 3 * g + 1), 0, col);
                pp.Line(s * (back + off), y0, s * (back + off - 3 * g - 1), 0, col);
                break;
            }
            case RaposaFase.Freando:
                pp.Line(s * (front + off), y0, s * (front + off + 4), 0, col); // braced forward
                pp.Line(s * (back + off), y0, s * (back + off + 1), 0, col);
                break;
            case RaposaFase.Espreitando:
            {
                float g = Mathf.Sin(p.T * 5f + (far ? Mathf.Pi : 0));
                pp.Line(s * (front + off), y0, s * (front + off + Mathf.Round(g)), 0, col);
                pp.Line(s * (back + off), y0, s * (back + off - Mathf.Round(g)), 0, col);
                break;
            }
            case RaposaFase.Morta:
                pp.Line(s * front, y0, s * (front + 3), y0 - 2, col); pp.Line(s * back, y0, s * (back - 3), y0 - 2, col);
                break;
            default:
            {
                float g = p.Fase == RaposaFase.Andando ? Mathf.Round(1.5f * Mathf.Sin(p.T * 9f + (far ? Mathf.Pi : 0))) : 0;
                pp.Line(s * (front + off), y0, s * (front + off + g), 0, col);
                pp.Line(s * (back + off), y0, s * (back + off - g), 0, col);
                break;
            }
        }
    }

    // sitting: haunch on the ground, the chest upright, front legs straight, the tail wrapped round the paws
    private static void Sentada(CanvasItem c, PixelPainter pp, in RaposaPose p, in RaposaForma k, int s)
    {
        float leg = k.Perna;
        R(pp, s, -5, -6, 8, 6, _p.Pelo);                  // the haunch
        R(pp, s, -5, -6, 8, 1, _p.PeloEscuro);
        R(pp, s, 1, -leg - 8, 5, leg + 4, _p.Pelo);       // the chest, upright
        R(pp, s, 3, -leg - 7, 3, leg + 2, _p.Peito);      // the cream chest
        pp.Line(s * 4, -4, s * 4, 0, _p.PeloEscuro); pp.Line(s * 6, -4, s * 6, 0, _p.Patas); // front legs
        // the tail along the ground, round the paws, the pale tip in front
        for (int i = 0; i <= (int)k.Cauda; i++)
        {
            float q = i / k.Cauda, x = -6 + i * 1.2f, w = Mathf.Round(1 + (k.CaudaGrossura - 2) * Mathf.Sin(Mathf.Pi * q));
            R(pp, s, x, -1 - w, 1, w + 1, q > 0.78f ? _p.PontaCauda : _p.Pelo);
        }
        var b = new Corpo(-5, 8, -leg - 8, 4, new Vector2(2, -leg - 12), false, Vector2.Zero, 0);
        Cabeca(pp, b, k, s, p);
        pp.Flush(c, Contorno, p.Flash > 0.5f ? Colors.White : null);
        Detalhes(c, b, k, s, p);
    }

    // asleep: curled into a ball, the tail over the nose
    private static void Deitada(CanvasItem c, PixelPainter pp, in RaposaPose p, in RaposaForma k, int s)
    {
        float breath = Mathf.Round(Mathf.Max(0, Mathf.Sin(p.T * 1.6f)));
        for (int y = 0; y < 6; y++)
        {
            float w = 7 - Mathf.Abs(y - 3) * (y < 3 ? 0.9f : 0.5f);
            R(pp, s, -w, -6 - breath + y, w * 2, 1, y == 0 ? _p.PeloEscuro : _p.Pelo);
        }
        R(pp, s, 2, -5, 4, 3, _p.Pelo);                   // the head tucked in
        R(pp, s, 3, -8, 1, 2, _p.Patas); R(pp, s, 5, -8, 1, 2, _p.Patas); // ear tips over the ball
        for (int i = 0; i < 9; i++) R(pp, s, -6 + i * 1.4f, -2 - (i > 5 ? 1 : 0), 1, 2, i > 6 ? _p.PontaCauda : _p.PeloLuz); // the tail over the front
        pp.Flush(c, Contorno);
    }

    // eye, nose, the stride's light on the back; the coat's light pixels
    private static void Detalhes(CanvasItem c, in Corpo b, in RaposaForma k, int s, in RaposaPose p)
    {
        Vector2 h = b.Head;
        if (p.Fase == RaposaFase.Morta) { D(c, s, h.X + 2, h.Y + 1, _p.Patas); return; }
        if (b.HeadDown) { D(c, s, h.X + 2, h.Y + 2 + k.Focinho, Nariz); D(c, s, h.X + 2, h.Y + 1, Olho); return; }
        D(c, s, h.X + 3, h.Y + 1, Olho);
        D(c, s, h.X + 4 + k.Focinho, h.Y + 1, Nariz);
        D(c, s, b.X + 2, b.Top + 1, _p.PeloLuz); D(c, s, b.X + b.Len * 0.5f, b.Top + 1, _p.PeloLuz);
    }

    private static void R(PixelPainter pp, int s, float x, float y, float w, float h, Color col)
    {
        w = Mathf.Max(1, Mathf.Round(w)); h = Mathf.Max(1, Mathf.Round(h));
        pp.Rect(s > 0 ? x : -Mathf.Round(x) - w, y, w, h, col);
    }
    private static void D(CanvasItem c, int s, float x, float y, Color col) => c.DrawRect(new Rect2(s > 0 ? Mathf.Round(x) : -Mathf.Round(x) - 1, Mathf.Round(y), 1, 1), col);
}
