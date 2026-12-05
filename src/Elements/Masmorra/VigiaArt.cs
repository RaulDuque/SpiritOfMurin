using Godot;

namespace SpiritOfMurin.Elements;

/// <summary>T12b: what a watcher's drawing shows now.</summary>
public struct VigiaPose
{
    /// <summary>0 the Vigia do Sol (amber glow), 1 the Vigia da Lua (blue glow).</summary>
    public int Tipo;
    /// <summary>0 lit and idle or walking, 1 warning, 2 striking, 3 the opening, 4 dark (recharging), 5 fallen, 6 waking.</summary>
    public int Fase;
    /// <summary>Progress in the phase (0 → 1); when dark, the recharge ring.</summary>
    public float Progresso;
    /// <summary>Where it faces (radians).</summary>
    public float Face;
    /// <summary>Time (s).</summary>
    public float T;
    /// <summary>Walk cycle.</summary>
    public float Passo;
    /// <summary>A hit's white flash.</summary>
    public bool Flash;
    /// <summary>Sparks of a blow the lit one turned aside.</summary>
    public float Faiscas;
    /// <summary>The glow's colour.</summary>
    public Color Brilho;
}

/// <summary>
/// T12b — the two watchers of the Masmorra do Sulco (the Vigia do Sol in bronze with an amber glow, the Vigia da Lua in green
/// bronze with a blue glow): squat bronze figures with a round shield-plate on the chest and a short blade. The lit one walks,
/// raises its blade with its eyes bright (warning), strikes in an arc and shows cracks of light (the opening); the dark one
/// stands on its plinth with its eyes out and a ring filling on the floor. Fallen, shards. Feet at (0, 0). The plinths and the
/// frieze are drawn by <see cref="Friso"/>. Numbers in <c>masmorra_do_sulco.json → watchers</c>.
/// </summary>
public static class VigiaArt
{
    /// <summary>Colours.</summary>
    public static readonly Color Bronze = new("#9a6b3a"), Bronze2 = new("#6e4a28"), BronzeHi = new("#d39a5a"), Verde = new("#5f8a72"), Verde2 = new("#3f5f4f"),
        VerdeHi = new("#8fbf9f"), Apagado = new("#2c2a26"), Pedra = new("#4a443a"), PedraTopo = new("#6c6252");

    /// <summary>Draws one watcher.</summary>
    public static void Draw(CanvasItem c, VigiaPose p)
    {
        Color body = p.Tipo == 0 ? Bronze : Verde, shade = p.Tipo == 0 ? Bronze2 : Verde2, hi = p.Tipo == 0 ? BronzeHi : VerdeHi;
        if (p.Flash) { body = Colors.White; shade = new Color("#dddddd"); hi = Colors.White; }
        if (p.Fase == 5)
        {
            for (int i = 0; i < 8; i++) c.DrawRect(new Rect2(-12 + (i * 7) % 24, -8 + (i * 5) % 8, 4 + i % 3, 3), i % 2 == 1 ? body : shade);
            return;
        }
        bool dark = p.Fase == 4;
        c.DrawCircle(new Vector2(0, 1), 11, new Color(0, 0, 0, 0.3f));
        float bob = p.Fase == 0 ? Mathf.Abs(Mathf.Sin(p.Passo)) * 1 : 0;
        int side = Mathf.Cos(p.Face) >= 0 ? 1 : -1;
        // legs, body, the shield-plate, the head
        c.DrawRect(new Rect2(-6, -6, 4, 6), shade); c.DrawRect(new Rect2(2, -6, 4, 6), shade);
        c.DrawRect(new Rect2(-8, -22 - bob, 16, 16), body);
        c.DrawRect(new Rect2(-8, -22 - bob, 16, 2), hi);
        c.DrawRect(new Rect2(6, -22 - bob, 2, 16), shade);
        c.DrawCircle(new Vector2(0, -15 - bob), 4, dark ? Apagado : new Color(p.Brilho, p.Fase == 3 ? 0.35f : 0.9f));
        c.DrawCircle(new Vector2(0, -15 - bob), 4.5f, new Color(shade, 0.6f));
        c.DrawRect(new Rect2(-6, -32 - bob, 12, 10), body);
        c.DrawRect(new Rect2(-6, -32 - bob, 12, 2), hi);
        float eye = dark ? 0.1f : p.Fase == 1 ? 1 : p.Fase == 3 ? 0.3f : p.Fase == 6 ? p.Progresso : 0.75f;
        c.DrawRect(new Rect2(-4, -28 - bob, 2, 2), new Color(p.Brilho, eye)); c.DrawRect(new Rect2(2, -28 - bob, 2, 2), new Color(p.Brilho, eye));
        if (p.Fase == 1) c.DrawRect(new Rect2(-5, -29 - bob, 10, 3), new Color(p.Brilho, 0.18f));
        // the blade: raised in the warning, swept in the strike
        float up = p.Fase == 1 ? -8 * p.Progresso : p.Fase == 2 ? 0 : -2;
        c.DrawRect(new Rect2(side * 9 - 1, -22 + up - bob, 2, 14), new Color("#c9ccc8"));
        c.DrawRect(new Rect2(side * 9 - 2, -9 + up - bob, 4, 2), shade);
        if (p.Fase == 2)
        {
            float a = Mathf.DegToRad(60);
            c.DrawArc(new Vector2(0, -10), 36, p.Face - a + 2 * a * p.Progresso - 0.5f, p.Face - a + 2 * a * p.Progresso, 8, new Color(1, 1, 1, 0.7f), 2);
        }
        if (p.Fase == 3)
        {
            var cr = new Color("#ffe2a8", 0.9f * (1 - p.Progresso * 0.6f));
            c.DrawLine(new Vector2(-4, -21 - bob), new Vector2(-1, -15 - bob), cr, 1);
            c.DrawLine(new Vector2(3, -19 - bob), new Vector2(5, -13 - bob), cr, 1);
        }
        if (p.Faiscas > 0)
            for (int i = 0; i < 6; i++) c.DrawRect(new Rect2(side * 10 + Mathf.Cos(i * 1.1f) * 8 * (1 - p.Faiscas), -18 + Mathf.Sin(i * 1.7f) * 8 * (1 - p.Faiscas), 1, 1), new Color("#ffe9a8", p.Faiscas));
        if (dark)
            c.DrawArc(Vector2.Zero, 16, -Mathf.Pi / 2, -Mathf.Pi / 2 + Mathf.Tau * Mathf.Clamp(p.Progresso, 0, 1), 24, new Color(p.Brilho, 0.7f), 2);
    }

    /// <summary>
    /// The two plinths and the frieze between them (floor level, local to <paramref name="a"/>…<paramref name="b"/>): the swap's
    /// warning is a light running along the frieze from <paramref name="from"/> to the other plinth (<paramref name="swap"/> 0 → 1).
    /// </summary>
    public static void Friso(CanvasItem c, Vector2 a, Vector2 b, bool[] alive, int from, float swap, Color[] glow)
    {
        foreach (var (p, i) in new[] { (a, 0), (b, 1) })
        {
            c.DrawRect(new Rect2(p.X - 14, p.Y - 6, 28, 12), Pedra);
            c.DrawRect(new Rect2(p.X - 14, p.Y - 6, 28, 1), PedraTopo);
            if (!alive[i]) c.DrawRect(new Rect2(p.X - 10, p.Y - 2, 20, 1), Apagado);
        }
        c.DrawRect(new Rect2(Mathf.Min(a.X, b.X) + 14, a.Y + 4, Mathf.Abs(b.X - a.X) - 28, 3), Pedra);
        c.DrawRect(new Rect2(Mathf.Min(a.X, b.X) + 14, a.Y + 4, Mathf.Abs(b.X - a.X) - 28, 1), PedraTopo);
        if (swap <= 0) return;
        var s = from == 0 ? a : b; var e = from == 0 ? b : a;
        float x = Mathf.Lerp(s.X, e.X, swap);
        c.DrawRect(new Rect2(Mathf.Min(s.X, x), a.Y + 4, Mathf.Abs(x - s.X) + 2, 3), new Color(glow[from], 0.9f));
    }
}
