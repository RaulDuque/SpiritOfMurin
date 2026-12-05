using Godot;

namespace SpiritOfMurin.Elements;

/// <summary>
/// T12b — a flag that gives way (reusable): a cracked flag among whole ones, told apart by its dark cracks. Stepped on, it
/// trembles and drops dust (warning), falls (active: the hole opens), the hole stays open through the pause, then the flag
/// rises back. A light leap does not press it. The flag's centre at (0, 0); <paramref name="half"/> is half its side (the same
/// square the fall uses). Numbers in <c>masmorra_do_sulco.json → traps.desaba</c>.
/// </summary>
public static class DesabaArt
{
    /// <summary>Colours.</summary>
    public static readonly Color Laje = new("#5b554a"), LajeBorda = new("#6f6858"), Junta = new("#2c2823"), Trinca = new("#24201c"), TrincaFunda = new("#0b0a09"),
        Buraco = new("#060505"), Poeira = new("#c4bba9");

    /// <summary>A whole flag (drawn by the room under the cracked ones): the same size, no cracks.</summary>
    public static void Inteira(CanvasItem c, Vector2 at, float half)
    {
        c.DrawRect(new Rect2(at.X - half, at.Y - half, half * 2, half * 2), Junta);
        c.DrawRect(new Rect2(at.X - half + 1, at.Y - half + 1, half * 2 - 2, half * 2 - 2), Laje);
        c.DrawRect(new Rect2(at.X - half + 1, at.Y - half + 1, half * 2 - 2, 1), LajeBorda);
    }

    /// <summary>
    /// The cracked flag. <paramref name="fase"/>: 0 armed, 1 warning, 2 falling, 3 the hole open (pause); <paramref name="k"/>
    /// the progress in the phase.
    /// </summary>
    public static void Draw(CanvasItem c, int fase, float k, float half, float t)
    {
        if (fase is 2 or 3)
        {
            c.DrawRect(new Rect2(-half, -half, half * 2, half * 2), Buraco);
            if (fase == 2) { float d = k * 10; c.DrawRect(new Rect2(-half + 2 + d * 0.3f, -half + 3 + d, half * 2 - 4 - d * 0.6f, Mathf.Max(0, half * 2 - 6 - d)), new Color(Laje, 1 - k)); }
            else if (k > 0.8f) c.DrawRect(new Rect2(-half + 1, -half + 1, half * 2 - 2, half * 2 - 2), new Color(Laje, (k - 0.8f) / 0.2f)); // rising back
            return;
        }
        float sh = fase == 1 ? Mathf.Round(Mathf.Sin(t * 50)) : 0;
        Inteira(c, new Vector2(sh, 0), half);
        var cr = fase == 1 ? TrincaFunda : Trinca;
        var o = new Vector2(sh, 0);
        c.DrawLine(o + new Vector2(-10, -9), o + new Vector2(-2, -1), cr, 1);
        c.DrawLine(o + new Vector2(-2, -1), o + new Vector2(9, 3), cr, 1);
        c.DrawLine(o + new Vector2(-2, -1), o + new Vector2(-4, 10), cr, 1);
        c.DrawLine(o + new Vector2(3, -12), o + new Vector2(1, -4), cr, 1);
        if (fase == 1)
            for (int i = 0; i < 8; i++)
            {
                uint x = (uint)(i * 7 + (int)(t * 12)) * 2654435761u; float hx = ((x >> 8) & 1023) / 1023f, hy = (((uint)i * 40503u) & 1023) / 1023f;
                c.DrawRect(new Rect2(-half + hx * half * 2, half - 2 - hy * k * 6, 1, 1), new Color(Poeira, 0.8f));
            }
    }
}
