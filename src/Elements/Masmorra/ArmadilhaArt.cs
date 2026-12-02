using Godot;

namespace SpiritOfMurin.Elements;

/// <summary>T12: what a trap's drawing shows now.</summary>
public struct ArmadilhaPose
{
    /// <summary>0 armed/pause, 1 warning, 2 active, 3 spent or disarmed.</summary>
    public int Fase;
    /// <summary>Progress in the warning (0 → 1).</summary>
    public float Aviso;
    /// <summary>Progress in the active part (0 → 1).</summary>
    public float Ativo;
    /// <summary>Seconds into the pause (the spikes go back down, the blade back into its slot).</summary>
    public float Pausa;
    /// <summary>Time (s).</summary>
    public float T;
}

/// <summary>
/// T12 — the dungeon's traps, each with its own sign that works with the sound off: the <b>placa</b> sinks under the foot and
/// raises dust, then the spikes come up over its struck circle; the <b>lâmina</b> moves in its wall rail (the blade rises out
/// of the slot, then sweeps the strip); the <b>dardo</b> shows its opening (it glows and puffs), then the darts cross the
/// strip. Local coordinates of the trap node: a plate at (0, 0); a strip from (0, 0) along +X (the node is rotated). Edit
/// shapes and colours here; the times and reach are in <c>masmorra.json → traps</c>.
/// </summary>
public static class ArmadilhaArt
{
    /// <summary>Colours.</summary>
    public static readonly Color Laje = new("#6a655a"), LajeBorda = new("#8f887a"), LajeFunda = new("#4a463f"), Poeira = new("#c4bba9"),
        Ferro = new("#9aa3a8"), FerroEscuro = new("#4b5256"), Trilho = new("#2a2724"), Abertura = new("#0f0d0c"), Brilho = new("#ffb36a"), Gasta = new("#3d3a34");

    /// <summary>A pressure plate: slightly raised; sinking with dust (warning); spikes over the circle (active); spent: cracked and flat.</summary>
    public static void Placa(CanvasItem c, ArmadilhaPose p, float trigger, float reach)
    {
        float s = trigger;
        if (p.Fase == 3) { c.DrawRect(new Rect2(-s, -s * 0.6f, s * 2, s * 1.2f), Gasta); c.DrawLine(new Vector2(-s * 0.6f, -2), new Vector2(s * 0.5f, 3), LajeFunda, 1); return; }
        bool down = p.Fase is 1 or 2 || p.Pausa < 0.4f && p.Pausa > 0;
        c.DrawRect(new Rect2(-s - 1, -s * 0.6f - 1, s * 2 + 2, s * 1.2f + 2), LajeFunda);
        c.DrawRect(new Rect2(-s, -s * 0.6f + (down ? 1 : -1), s * 2, s * 1.2f), down ? LajeFunda.Lerp(Laje, 0.4f) : Laje);
        if (!down) c.DrawRect(new Rect2(-s, -s * 0.6f - 1, s * 2, 1), LajeBorda);
        if (p.Fase == 1)
            for (int i = 0; i < 10; i++)
            {
                float a = i * 0.63f, r = s + 2 + p.Aviso * 8, up = p.Aviso * 10 * ((i % 3) + 1) / 3f;
                c.DrawRect(new Rect2(Mathf.Cos(a) * r, Mathf.Sin(a) * r * 0.6f - up, 2, 1), new Color(Poeira, 0.85f * (1 - p.Aviso * 0.5f)));
            }
        float spike = p.Fase == 2 ? Mathf.Min(1, p.Ativo * 4) : p.Fase == 0 && p.Pausa > 0 && p.Pausa < 0.35f ? 1 - p.Pausa / 0.35f : 0;
        if (spike > 0)
            for (int i = 0; i < 14; i++)
            {
                float a = i * 2.4f, r = reach * ((i * 37 % 10) / 10f);
                var at = new Vector2(Mathf.Cos(a) * r, Mathf.Sin(a) * r * 0.6f);
                float h = 7 * spike;
                c.DrawLine(at, at + new Vector2(0, -h), Ferro, 1);
                c.DrawRect(new Rect2(at.X - 1, at.Y - h, 1, 1), Colors.White);
            }
    }

    /// <summary>The blade's rail along the strip (local +X), the blade rising out of its slot during the warning and sweeping across when active.</summary>
    public static void Lamina(CanvasItem c, ArmadilhaPose p, float length, float width)
    {
        c.DrawRect(new Rect2(0, -1, length, 2), Trilho);
        c.DrawRect(new Rect2(-3, -6, 4, 12), Abertura);
        if (p.Fase == 3) return;
        float x = p.Fase == 2 ? length * p.Ativo : 0;
        float rise = p.Fase == 1 ? p.Aviso : p.Fase == 2 ? 1 : 0;
        if (p.Fase == 1) c.DrawRect(new Rect2(0, -1, length * 0.15f * p.Aviso, 2), new Color(Brilho, 0.5f)); // the rail moves: a glint runs out of the slot
        if (rise <= 0) return;
        float r = width * 0.7f * rise;
        c.DrawArc(new Vector2(x, 0), r, -Mathf.Pi * 0.9f + p.T * 20, -Mathf.Pi * 0.1f + p.T * 20, 10, Ferro, 2);
        c.DrawArc(new Vector2(x, 0), r, Mathf.Pi * 0.1f + p.T * 20, Mathf.Pi * 0.9f + p.T * 20, 10, Ferro, 2);
        c.DrawCircle(new Vector2(x, 0), 2, FerroEscuro);
        if (p.Fase == 2) c.DrawLine(new Vector2(Mathf.Max(0, x - 18), 0), new Vector2(x, 0), new Color(Colors.White, 0.35f), width * 0.5f);
    }

    /// <summary>The dart opening in the wall (local (0, 0)), visible and glowing during the warning; the darts crossing the strip when active.</summary>
    public static void Dardo(CanvasItem c, ArmadilhaPose p, float length, float width)
    {
        c.DrawRect(new Rect2(-4, -width / 2, 5, width), Trilho);
        for (int i = 0; i < 3; i++) c.DrawRect(new Rect2(-3, -width / 2 + 2 + i * (width - 4) / 2.5f, 3, 2), Abertura);
        if (p.Fase == 3) { c.DrawRect(new Rect2(-3, -width / 2 + 1, 3, width - 2), Gasta); return; }
        if (p.Fase == 1)
        {
            for (int i = 0; i < 3; i++) c.DrawRect(new Rect2(-3, -width / 2 + 2 + i * (width - 4) / 2.5f, 3, 2), new Color(Brilho, 0.3f + 0.7f * p.Aviso));
            if (p.Aviso > 0.6f) for (int i = 0; i < 4; i++) c.DrawRect(new Rect2(2 + i * 2 * p.Aviso, -2 + i % 2 * 3, 2, 1), new Color(Poeira, 0.6f));
        }
        if (p.Fase != 2) return;
        for (int i = 0; i < 3; i++)
        {
            float x = Mathf.PosMod(p.Ativo * length * 1.6f + i * length / 3f, length);
            float y = -width / 2 + 3 + i * (width - 6) / 2f;
            c.DrawLine(new Vector2(x - 6, y), new Vector2(x, y), FerroEscuro, 1);
            c.DrawRect(new Rect2(x, y - 0.5f, 2, 1), Ferro);
            c.DrawRect(new Rect2(x - 7, y - 1, 2, 2), new Color("#7a5a3a"));
        }
    }
}
