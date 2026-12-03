using Godot;

namespace SpiritOfMurin.Elements;

/// <summary>
/// Maestria e travessias (atelier 04) — the drawing of the Planície's crossings, top-down 3/4: the ditch between low
/// supports, the escarpment's chasm, the rock walls that close its high ground, the stone steps (up on this side, down
/// behind), the Mestra's footprints worn in the rock and the Fragmento de Ki's glow. Every rectangle is in the place's own
/// pixels (its corner at 0, 0). Edit the shapes and colours here; the numbers are in <c>plains_travessias.json</c>.
/// </summary>
public static class TravessiaArt
{
    /// <summary>Colours.</summary>
    public static readonly Color Fundo = new("#15130f"), Sombra = new("#2b2620"), Borda = new("#6d6658"), BordaClara = new("#8f8777"),
        Rocha = new("#59544b"), RochaClara = new("#77716a"), RochaEscura = new("#3c3833"), Relva = new("#5f7d44"), RelvaSeca = new("#7a8a4e"),
        Degrau = new("#857d6e"), DegrauSombra = new("#4f4a42"), Pegada = new("#3a352d"), Ki = new("#7ef2dc"), KiFundo = new("#2e6e64");

    /// <summary>A gap: the dark fall with lit lips on both long sides and pebbles near the bottom.</summary>
    public static void Vao(CanvasItem c, Rect2 r, float t, bool fundo)
    {
        c.DrawRect(r, fundo ? Fundo : Sombra);
        bool tall = r.Size.Y >= r.Size.X;
        // the far wall's face catches a little light; the near lip is a bright edge
        if (tall)
        {
            c.DrawRect(new Rect2(r.Position.X, r.Position.Y, 3, r.Size.Y), Borda);
            c.DrawRect(new Rect2(r.End.X - 3, r.Position.Y, 3, r.Size.Y), BordaClara);
            c.DrawRect(new Rect2(r.Position.X + 3, r.Position.Y, r.Size.X - 6, 6), Sombra);
            for (float y = r.Position.Y + 10; y < r.End.Y - 6; y += 23)
            {
                c.DrawRect(new Rect2(r.Position.X + 3, y, 2, 6), RochaEscura);
                c.DrawRect(new Rect2(r.End.X - 6, y + 9, 3, 5), Rocha);
            }
        }
        else
        {
            c.DrawRect(new Rect2(r.Position.X, r.Position.Y, r.Size.X, 3), Borda);
            c.DrawRect(new Rect2(r.Position.X, r.End.Y - 3, r.Size.X, 3), BordaClara);
        }
        if (!fundo)
            for (int i = 0; i < 5; i++)
            {
                var p = r.Position + new Vector2(r.Size.X * (0.25f + 0.12f * (i % 3)), r.Size.Y * (0.15f + 0.17f * i));
                c.DrawRect(new Rect2(p, new Vector2(3, 2)), RochaEscura);
            }
        else
        {
            // a faint draft of dust rising in the chasm
            float k = Mathf.PosMod(t * 0.35f, 1f);
            for (int i = 0; i < 3; i++)
            {
                float y = r.End.Y - (k + i / 3f) % 1f * r.Size.Y;
                c.DrawRect(new Rect2(r.Position.X + r.Size.X * (0.3f + 0.2f * i), y, 2, 2), new Color(Sombra, 0.8f));
            }
        }
    }

    /// <summary>A low support: a flat stone sitting on the grass by the ditch.</summary>
    public static void Apoio(CanvasItem c, Vector2 p)
    {
        c.DrawRect(new Rect2(p + new Vector2(-9, -2), new Vector2(18, 7)), DegrauSombra);
        c.DrawRect(new Rect2(p + new Vector2(-9, -5), new Vector2(18, 6)), Degrau);
        c.DrawRect(new Rect2(p + new Vector2(-6, -5), new Vector2(10, 2)), BordaClara);
    }

    /// <summary>A rock wall seen from above: its top, a lit rim and a darker face at the bottom.</summary>
    public static void Parede(CanvasItem c, Rect2 r)
    {
        c.DrawRect(r, Rocha);
        c.DrawRect(new Rect2(r.Position, new Vector2(r.Size.X, 3)), RochaClara);
        c.DrawRect(new Rect2(r.Position.X, r.End.Y - 8, r.Size.X, 8), RochaEscura);
        for (float x = r.Position.X + 6; x < r.End.X - 4; x += 17)
            c.DrawRect(new Rect2(x, r.Position.Y + 6 + (int)x % 9, 5, 2), RochaEscura);
    }

    /// <summary>The high ground: dry grass on rock, a step higher than the plain.</summary>
    public static void Plato(CanvasItem c, Rect2 r)
    {
        c.DrawRect(r, RelvaSeca);
        c.DrawRect(new Rect2(r.Position.X, r.Position.Y, r.Size.X, 4), RochaClara);
        for (float y = r.Position.Y + 12; y < r.End.Y - 4; y += 19)
            for (float x = r.Position.X + 8 + (int)y % 11; x < r.End.X - 4; x += 23)
                c.DrawRect(new Rect2(x, y, 2, 3), Relva);
    }

    /// <summary>Stone steps: <paramref name="n"/> treads across the rectangle, lighter at the top.</summary>
    public static void Degraus(CanvasItem c, Rect2 r, int n, bool alongX)
    {
        for (int i = 0; i < n; i++)
        {
            float k = i / (float)n;
            var col = DegrauSombra.Lerp(Degrau, 1 - k * 0.6f);
            Rect2 s = alongX
                ? new Rect2(r.Position.X + r.Size.X * k, r.Position.Y, r.Size.X / n - 1, r.Size.Y)
                : new Rect2(r.Position.X, r.Position.Y + r.Size.Y * k, r.Size.X, r.Size.Y / n - 1);
            c.DrawRect(s, col);
            c.DrawRect(alongX ? new Rect2(s.Position, new Vector2(2, s.Size.Y)) : new Rect2(s.Position, new Vector2(s.Size.X, 2)), BordaClara);
        }
    }

    /// <summary>The Mestra's footprint worn into the rock (a long sole, toes ahead), pointing along <paramref name="dir"/>.</summary>
    public static void PegadaMestra(CanvasItem c, Vector2 p, Vector2 dir, bool lida)
    {
        Vector2 f = dir.Normalized(), s = new(-f.Y, f.X);
        var col = lida ? Pegada.Lerp(Ki, 0.25f) : Pegada;
        for (int i = -4; i <= 4; i++)
        {
            float w = i < -2 ? 2.2f : i > 2 ? 2.8f : 2.4f;
            c.DrawLine(p + f * i - s * w, p + f * i + s * w, col, 1.4f);
        }
        for (int k = -1; k <= 1; k++) c.DrawCircle(p + f * 6.5f + s * (k * 2.2f), 1.1f, col);
    }

    /// <summary>The Fragmento de Ki: a small stone with a pulsing green-blue light, visible from the other bank.</summary>
    public static void Fragmento(CanvasItem c, Vector2 p, float t)
    {
        float pulse = 0.55f + 0.45f * Mathf.Sin(t * 2.4f);
        c.DrawCircle(p + new Vector2(0, -6), 13 + 3 * pulse, new Color(Ki, 0.10f + 0.08f * pulse));
        c.DrawCircle(p + new Vector2(0, -6), 7, new Color(Ki, 0.18f + 0.1f * pulse));
        c.DrawRect(new Rect2(p + new Vector2(-6, -4), new Vector2(12, 6)), RochaEscura);
        c.DrawPolygon(new[] { p + new Vector2(0, -14), p + new Vector2(5, -6), p + new Vector2(0, -1), p + new Vector2(-5, -6) },
            new[] { KiFundo.Lerp(Ki, pulse) });
        c.DrawRect(new Rect2(p + new Vector2(-1, -12), new Vector2(2, 3)), new Color(1, 1, 1, 0.6f + 0.3f * pulse));
    }
}
