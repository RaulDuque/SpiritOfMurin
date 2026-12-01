using Godot;

namespace SpiritOfMurin.Elements;

/// <summary>
/// T11 — the inside of a cave: the stone floor, the rock walls (their face toward you and their lit rim), the shallow pools,
/// the stone chips that lead to a vein, a drop falling, the dead end's reward and the three seals of the deep passage (the Ki
/// mark, the rockfall, the rusty grate). The darkness itself is the light's (<c>caverna.json</c> → <c>light</c>).
/// <b>Where to change it:</b> the colours below; the floor in <see cref="Chao"/>; the wall in <see cref="Parede"/>; the pool in
/// <see cref="Poca"/>; the seals in <see cref="Selo"/>.
/// </summary>
public static class CavernaArt
{
    /// <summary>The floor: stone, its second tone, speckles, cracks.</summary>
    public static readonly Color Pedra = new("#4d4a44"), Pedra2 = new("#56524b"), Pinta = new("#6b665c"), Fenda = new("#2c2a27");
    /// <summary>The walls: the deep rock, the face toward you, the lit rim.</summary>
    public static readonly Color Rocha = new("#141317"), Face = new("#2f2c30"), Borda = new("#6a6460");
    /// <summary>The pools: water, its light edge, a glint.</summary>
    public static readonly Color Agua = new("#24404a"), AguaBorda = new("#5f8f96"), AguaBrilho = new("#cfe9f2");
    /// <summary>The seals: the Ki slab and its mark, the fallen rocks, the grate.</summary>
    public static readonly Color Laje = new("#5e5a52"), Marca = new("#7ef2dc"), Entulho = new("#6a655c"), Ferro = new("#6b4a3a"), Ferrugem = new("#a4643a");

    private static void R(CanvasItem c, float x, float y, float w, float h, Color col) => c.DrawRect(new Rect2(Mathf.Round(x), Mathf.Round(y), w, h), col);

    /// <summary>One floor cell at (x, y), size <paramref name="s"/>, with its hash <paramref name="h"/>.</summary>
    public static void Chao(CanvasItem c, float x, float y, int s, uint h)
    {
        R(c, x, y, s, s, (h & 3) == 0 ? Pedra2 : Pedra);
        if ((h >> 3) % 5 == 0) R(c, x + (h >> 5) % (uint)(s - 1), y + (h >> 9) % (uint)(s - 1), 1, 1, Pinta);
        if ((h >> 12) % 11 == 0) R(c, x + (h >> 14) % (uint)(s - 3), y + (h >> 17) % (uint)(s - 1), 3, 1, Fenda);
    }

    /// <summary>One wall cell; <paramref name="face"/> when the floor is right below it (its face toward you), <paramref name="rim"/> when floor touches it.</summary>
    public static void Parede(CanvasItem c, float x, float y, int s, uint h, bool face, bool rim)
    {
        R(c, x, y, s, s, Rocha);
        if (face) { R(c, x, y, s, s, Face); R(c, x, y + s - 1, s, 1, Fenda); if ((h & 7) == 0) R(c, x + (h >> 4) % (uint)s, y + 1, 1, s - 3, Rocha); }
        if (rim) R(c, x, y, s, 1, Borda);
    }

    /// <summary>One pool cell; a glint now and then.</summary>
    public static void Poca(CanvasItem c, float x, float y, int s, uint h, float time)
    {
        R(c, x, y, s, s, Agua);
        if ((h >> 4) % 6 == 0) R(c, x + 1, y + (h >> 7) % (uint)(s - 1), s - 2, 1, AguaBorda);
        if (Mathf.PosMod(time + (h % 97) * 0.13f, 4.2f) < 0.12f) R(c, x + (h >> 9) % (uint)s, y + 2, 1, 1, AguaBrilho);
    }

    /// <summary>A stone chip on the way to the vein, in the vein's colour.</summary>
    public static void Lasca(CanvasItem c, Vector2 p, Color vein, int v)
    {
        R(c, p.X - 1, p.Y, 2, 1, (v & 1) == 0 ? vein : vein.Lerp(Colors.White, 0.3f));
        if ((v & 2) == 0) R(c, p.X + 1, p.Y - 1, 1, 1, Pinta);
    }

    /// <summary>A drop falling from the ceiling (<paramref name="k"/> 0 → 1) and its ring on the water after.</summary>
    public static void Gota(CanvasItem c, Vector2 p, float k)
    {
        if (k < 0.7f) { R(c, p.X, p.Y - 40 * (1 - k / 0.7f), 1, 2, AguaBrilho); return; }
        float r = (k - 0.7f) / 0.3f * 6;
        c.DrawArc(p, r, 0, Mathf.Tau, 12, new Color(AguaBrilho, 1 - (k - 0.7f) / 0.3f), 1);
    }

    /// <summary>
    /// The seal of the deep passage at the origin, the passage going <paramref name="dir"/> (up by default): "ki" a smooth
    /// slab with a mark that glows faintly, "desmoronamento" fallen rocks with a draught of dust, "grade" a rusty iron grate
    /// with a bronze lock. <paramref name="examined"/> makes the mark brighter.
    /// </summary>
    public static void Selo(CanvasItem c, string kind, float time, bool examined)
    {
        switch (kind)
        {
            case "desmoronamento":
                for (int i = 0; i < 9; i++)
                {
                    float x = -16 + (i * 7) % 30, y = -22 + (i * 5) % 14, w = 7 + i % 3 * 2;
                    R(c, x - 1, y - 1, w + 2, 7, Fenda); R(c, x, y, w, 5, i % 2 == 0 ? Entulho : Pinta); R(c, x, y, w, 1, Borda);
                }
                if (Mathf.PosMod(time, 2.6f) < 1.2f) R(c, -2 + Mathf.Sin(time * 3) * 6, -26 + Mathf.PosMod(time, 2.6f) * 10, 1, 1, new Color("#c8c0b0", 0.6f));
                break;
            case "grade":
                R(c, -16, -30, 32, 30, Rocha);
                for (int i = 0; i < 6; i++) R(c, -14 + i * 5, -30, 2, 30, Ferro);
                R(c, -16, -24, 32, 2, Ferro); R(c, -16, -8, 32, 2, Ferro);
                for (int i = 0; i < 5; i++) R(c, -13 + i * 6, -20 + i % 3 * 5, 1, 2, Ferrugem);
                R(c, -3, -18, 6, 6, new Color("#b08a4a")); R(c, -1, -16, 2, 2, Fenda);
                break;
            default: // "ki"
                R(c, -17, -32, 34, 32, Fenda); R(c, -16, -31, 32, 31, Laje); R(c, -16, -31, 32, 1, Borda);
                float glow = (examined ? 0.75f : 0.4f) + 0.2f * Mathf.Sin(time * 1.8f);
                var m = new Color(Marca, glow);
                // the mark: a circle with a stroke through it (a meridian's knot)
                c.DrawArc(new Vector2(0, -16), 7, 0, Mathf.Tau, 20, m, 1);
                R(c, -1, -25, 2, 18, m); R(c, -5, -17, 10, 1, m);
                break;
        }
    }

    /// <summary>The dead end's reward lying on the floor: a pale opaque crystal on wet stones, with a glint.</summary>
    public static void Recompensa(CanvasItem c, float time)
    {
        R(c, -7, -3, 14, 4, Fenda); R(c, -6, -3, 5, 3, Pinta); R(c, 2, -2, 4, 2, Pinta);
        R(c, -2, -10, 4, 8, new Color("#16140f")); R(c, -1, -9, 2, 7, new Color("#c8d8dc")); R(c, -1, -9, 1, 3, new Color("#f4fbff"));
        if (Mathf.PosMod(time, 1.8f) < 0.18f) R(c, 1, -10, 1, 1, Colors.White);
    }
}
