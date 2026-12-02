using Godot;

namespace SpiritOfMurin.Elements;

/// <summary>What the slab is showing now (the groove's light, a try that failed, the opening).</summary>
public struct LajeEstado
{
    /// <summary>Which side the groove starts (the cup): −1 left, +1 right.</summary>
    public int Lado;
    /// <summary>The gap carved: 0 (broken) → 1 (closed by the blade).</summary>
    public float Riscado;
    /// <summary>The light running in the groove (0 = none; 0 → 1 along the way it runs).</summary>
    public float Luz;
    /// <summary>True when the light runs from the circle's end (the wrong side): it dies on the way.</summary>
    public bool Contrario;
    /// <summary>Where the light stops and sparks (0..1 along its way; 1 = it went all the way).</summary>
    public float Para;
    /// <summary>The slab sinking into the floor (0 closed → 1 open).</summary>
    public float Aberta;
    /// <summary>True once examined (the mark shines a little brighter).</summary>
    public bool Examinada;
    /// <summary>Time (s), for the flicker.</summary>
    public float T;
}

/// <summary>
/// T12 — the slab of the Gruta do Eco's deep passage and the complete mark carved on the lair's wall (the clue). The mark:
/// a groove that starts in a small cup and ends in a ring; now and then a faint light runs along it from the cup to the
/// ring. The slab: the same groove with a broken stretch (pebbles in it) — the blade carves it closed; [ki] by the cup sends
/// the light along. Feet at (0, 0). Edit the shapes and colours here.
/// </summary>
public static class LajeArt
{
    /// <summary>Colours.</summary>
    public static readonly Color Pedra = new("#5e5a52"), PedraClara = new("#77726a"), Fenda = new("#2c2a27"), Borda = new("#8a8478"),
        Marca = new("#7ef2dc"), MarcaApagada = new("#4b6d66"), Faisca = new("#fff3c4"), Poeira = new("#b9b1a2"), Escuro = new("#0d0c0e");

    /// <summary>The groove's points (left to right) when it starts on the left; mirrored for the right. The gap lies between points 2 and 3.</summary>
    private static readonly Vector2[] Sulco = { new(-12, -12), new(-6, -18), new(-2, -14), new(3, -15), new(8, -20), new(12, -20) };
    /// <summary>The broken stretch (fraction of the way from the cup) — between these the slab's groove is broken.</summary>
    public const float GapFrom = 0.38f, GapTo = 0.58f;

    // the groove's point i for a cup on side lado (the cup is the first point)
    private static Vector2 Pt(int i, int lado) => new(lado < 0 ? Sulco[i].X : -Sulco[i].X, Sulco[i].Y);

    // a point at fraction u along the groove (0 = the cup, 1 = the ring)
    private static Vector2 Along(float u, int lado)
    {
        int n = Sulco.Length - 1;
        float f = Mathf.Clamp(u, 0, 1) * n;
        int i = Mathf.Min(n - 1, (int)f);
        return Pt(i, lado).Lerp(Pt(i + 1, lado), f - i);
    }

    private static void Groove(CanvasItem c, int lado, float from, float to, Color col, int w = 1)
    {
        const int Steps = 24;
        for (int k = 0; k < Steps; k++)
        {
            float u0 = Mathf.Lerp(from, to, k / (float)Steps), u1 = Mathf.Lerp(from, to, (k + 1) / (float)Steps);
            c.DrawLine(Along(u0, lado), Along(u1, lado), col, w);
        }
    }

    private static void CupAndRing(CanvasItem c, int lado, Color col)
    {
        var cup = Pt(0, lado); var ring = Pt(Sulco.Length - 1, lado);
        c.DrawCircle(cup, 2.2f, Fenda); c.DrawArc(cup, 2.4f, 0, Mathf.Tau, 10, col, 1);
        c.DrawArc(ring, 3.2f, 0, Mathf.Tau, 14, col, 1); c.DrawCircle(ring, 1, col);
    }

    /// <summary>The slab: stone, the groove with its gap (or carved), the light, the sparks, the opening.</summary>
    public static void Laje(CanvasItem c, LajeEstado e)
    {
        if (e.Aberta >= 0.999f)
        {
            // open: a dark mouth with steps going down
            c.DrawRect(new Rect2(-17, -32, 34, 32), Escuro);
            for (int i = 0; i < 4; i++) c.DrawRect(new Rect2(-14 + i, -26 + i * 6, 28 - i * 2, 2), new Color(Borda, 0.45f - i * 0.08f));
            return;
        }
        float sink = e.Aberta * 30;
        c.DrawRect(new Rect2(-17, -32, 34, 32), Escuro);
        c.DrawSetTransform(new Vector2(0, sink));
        c.DrawRect(new Rect2(-17, -32, 34, 32 - sink), Fenda);
        c.DrawRect(new Rect2(-16, -31, 32, 31 - sink), Pedra);
        c.DrawRect(new Rect2(-16, -31, 32, 1), Borda);
        c.DrawRect(new Rect2(-15, -29, 5, 2), PedraClara); c.DrawRect(new Rect2(9, -8, 4, 2), PedraClara);
        float pulse = (e.Examinada ? 0.6f : 0.35f) + 0.15f * Mathf.Sin(e.T * 1.8f);
        var mark = new Color(Marca, pulse);
        // the groove: whole up to the gap and after it; the gap is pebbles until the blade carves it
        Groove(c, e.Lado, 0, GapFrom, mark);
        Groove(c, e.Lado, GapTo, 1, mark);
        if (e.Riscado > 0) Groove(c, e.Lado, GapFrom, Mathf.Lerp(GapFrom, GapTo, e.Riscado), new Color(MarcaApagada, 0.9f));
        if (e.Riscado < 1)
            for (int i = 0; i < 4; i++)
            {
                var q = Along(Mathf.Lerp(GapFrom, GapTo, (i + 0.5f) / 4f), e.Lado);
                if ((i + 0.5f) / 4f < e.Riscado) continue;
                c.DrawRect(new Rect2(q.X - 1, q.Y - 1 + (i % 2), 2, 2), Poeira);
            }
        CupAndRing(c, e.Lado, mark);
        // the light running: from the cup (or from the ring, the wrong way), up to where it stops
        if (e.Luz > 0)
        {
            float reach = Mathf.Min(e.Luz, e.Para);
            if (!e.Contrario) Groove(c, e.Lado, 0, reach, new Color(Marca, 1), 2);
            else Groove(c, e.Lado, 1 - reach, 1, new Color(Marca, 0.9f), 2);
            if (e.Luz >= e.Para && e.Para < 1)
            {
                // the light dies: sparks and dust where it stopped
                var at = Along(e.Contrario ? 1 - e.Para : e.Para, e.Lado);
                float k = Mathf.Clamp((e.Luz - e.Para) * 4, 0, 1);
                for (int i = 0; i < 6; i++)
                {
                    float a = i * 1.05f + e.T * 9;
                    c.DrawRect(new Rect2(at + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (2 + 6 * k), new Vector2(1, 1)), new Color(Faisca, 1 - k));
                    c.DrawRect(new Rect2(at + new Vector2(Mathf.Cos(a + 0.5f) * 5 * k, 2 + 7 * k), new Vector2(2, 1)), new Color(Poeira, 0.7f * (1 - k)));
                }
            }
            else if (e.Luz >= 1 && !e.Contrario) c.DrawArc(Pt(Sulco.Length - 1, e.Lado), 5, 0, Mathf.Tau, 16, new Color(Faisca, 0.9f), 1);
        }
        c.DrawSetTransform(Vector2.Zero);
        if (e.Aberta > 0) for (int i = 0; i < 8; i++) c.DrawRect(new Rect2(-16 + i * 4, -2 - (i * 7 + (int)(e.T * 30)) % 10, 2, 1), new Color(Poeira, 0.6f));
    }

    /// <summary>The complete mark on the lair's wall: the same groove, whole, starting in the cup; a faint light runs along it every few seconds.</summary>
    public static void MarcaParede(CanvasItem c, int lado, float t)
    {
        c.DrawRect(new Rect2(-15, -24, 30, 16), new Color(Fenda, 0.35f));
        var mark = new Color(Marca, 0.35f + 0.1f * Mathf.Sin(t * 1.3f));
        Groove(c, lado, 0, 1, mark);
        CupAndRing(c, lado, mark);
        float run = Mathf.PosMod(t, 4.5f) / 1.6f; // 1.6 s running, then rest
        if (run <= 1) { Groove(c, lado, Mathf.Max(0, run - 0.25f), run, new Color(Marca, 0.95f), 2); }
    }
}
