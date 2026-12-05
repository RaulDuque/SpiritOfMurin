using Godot;

namespace SpiritOfMurin.Elements;

/// <summary>T12b: what the directional slab shows now.</summary>
public struct LajeDirecionalEstado
{
    /// <summary>True when the swordsman is behind it (the far face is drawn).</summary>
    public bool Verso;
    /// <summary>The answer's progress (−1 none, 0 → 1.1 the light running).</summary>
    public float Resposta;
    /// <summary>Which answer: 0 the light runs round the rim to the other side; 1 it climbs over the top and is lost; 2 it goes down (opening).</summary>
    public int Tipo;
    /// <summary>Sinking (0 closed → 1 gone, the steps left).</summary>
    public float Aberta;
    /// <summary>Time (s).</summary>
    public float T;
}

/// <summary>
/// T12b — gate 1 of the Masmorra do Sulco: a free-standing slab in the deep chamber of a generated cave (the swordsman can
/// walk round it). Unlike the Gruta do Eco's slab it has no groove: two carved faces — the near face three falling lines, the
/// far face a single open circle (drawn when he stands behind it). Ki on it lights the face touched, and the stone answers
/// with where the light goes; open, it sinks and leaves steps. Feet at (0, 0), 34 px wide, 30 tall.
/// </summary>
public static class LajeDirecionalArt
{
    /// <summary>Colours.</summary>
    public static readonly Color Pedra = new("#7d7465"), Luz = new("#91877a"), Sombra = new("#5f574c"), Topo = new("#a39886"), Base = new("#4f483f"),
        Entalhe = new("#4a443a"), Ki = new("#a6f2e2"), Degrau = new("#3a352d"), Degrau2 = new("#2c2823");

    /// <summary>Draws the slab.</summary>
    public static void Draw(CanvasItem c, LajeDirecionalEstado e)
    {
        c.DrawCircle(new Vector2(0, 2), 20, new Color(0, 0, 0, 0.35f));
        if (e.Aberta > 0)
            for (int i = 0; i < 4; i++) c.DrawRect(new Rect2(-14 + i, -6 + i * 3, 28 - i * 2, 3), i % 2 == 1 ? Degrau2 : Degrau);
        float sink = e.Aberta * 30;
        if (sink >= 30) return;
        float top = -30 + sink, hgt = 30 - sink;
        c.DrawRect(new Rect2(-17, top, 34, hgt), Pedra);
        c.DrawRect(new Rect2(-17, top, 34, 2), Topo);
        c.DrawRect(new Rect2(-17, top, 2, hgt), Luz);
        c.DrawRect(new Rect2(15, top, 2, hgt), Sombra);
        c.DrawRect(new Rect2(-17, top + hgt - 2, 34, 2), Base);
        float lit = e.Resposta >= 0 ? Mathf.Max(0, 1 - Mathf.Abs(e.Resposta - 0.25f) * 3) : 0;
        if (e.Tipo == 2 && e.Resposta >= 0) lit = Mathf.Max(lit, Mathf.Clamp(e.Resposta, 0, 1));
        var carve = lit > 0 ? new Color(Ki, 0.4f + 0.6f * lit) : Entalhe;
        if (hgt > 22)
        {
            if (!e.Verso) for (int i = 0; i < 3; i++) c.DrawRect(new Rect2(-9 + i * 8, top + 7 + i * 2, 2, 12 - i * 2), carve);
            else c.DrawArc(new Vector2(0, top + 14), 7, 0, Mathf.Tau, 18, carve, 2);
        }
        if (e.Resposta <= 0.25f || e.Resposta >= 1.1f) return;
        float u = Mathf.Min(1, (e.Resposta - 0.25f) / 0.6f), fade = e.Resposta > 0.85f ? 1 - (e.Resposta - 0.85f) / 0.25f : 1;
        switch (e.Tipo)
        {
            case 0: // round the rim, from the bottom centre up the right side and over, to die on the other side
            {
                float run = u * 64;
                for (float k = 0; k < run; k += 1)
                {
                    Vector2 q = k < 17 ? new Vector2(k, top + hgt - 1) : k < 47 ? new Vector2(16, top + hgt - 1 - (k - 17)) : new Vector2(16 - (k - 47), top);
                    c.DrawRect(new Rect2(q, Vector2.One), new Color(Ki, fade * (0.3f + 0.7f * k / Mathf.Max(1, run))));
                }
                if (u >= 1) for (int i = 0; i < 5; i++) c.DrawRect(new Rect2(-2 + (i * 37 + (int)(e.T * 9) * 13) % 7, top - 2 - (i * 3) % 4, 1, 1), new Color(Ki, fade));
                break;
            }
            case 1: // up both edges, over the top and lost in the air
            {
                float run = u * 40;
                for (float k = 0; k < Mathf.Min(run, 30); k += 1)
                {
                    c.DrawRect(new Rect2(-16, top + hgt - 1 - k * hgt / 30, 1, 1), new Color(Ki, fade));
                    c.DrawRect(new Rect2(15, top + hgt - 1 - k * hgt / 30, 1, 1), new Color(Ki, fade));
                }
                if (run > 30) for (int i = 0; i < 6; i++) c.DrawRect(new Rect2(-12 + i * 5, top - 2 - (run - 30) * (0.6f + 0.1f * i), 1, 1), new Color(Ki, fade * 0.8f));
                break;
            }
            default: // down the face to the floor
                c.DrawRect(new Rect2(-1, top + 14, 2, (hgt - 14) * u), new Color(Ki, 0.9f));
                c.DrawRect(new Rect2(-14 * u, top + hgt - 1, 28 * u, 1), new Color(Ki, 0.8f));
                break;
        }
    }
}
