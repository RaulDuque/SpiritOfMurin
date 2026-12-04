using Godot;

namespace SpiritOfMurin.Elements;

/// <summary>
/// Maestria e travessias (atelier 04), drawn for reading in atelier 02 — the Planície's crossings, top-down 3/4: the ditch
/// between low supports, the escarpment's chasm, the rock walls that close its high ground, the stone steps (up on this
/// side, down behind), the Mestra's footprints worn in the rock and the Fragmento de Ki's glow. Every rectangle is in the
/// place's own pixels (its corner at 0, 0). The drawing never moves an edge: each gap's <b>real lips</b> (the collision's
/// rectangle) are drawn last, as bright lines exactly on its sides, over any shadow.
/// <b>The ditch:</b> a floor of earth between two inner walls, and on each bank the <b>low supports</b> — flat stones with a
/// lit top worn pale in the middle (where someone trained), a short side face, a contact shadow and a projected shadow
/// that follows the light. <b>The escarpment:</b> the high ground's <b>south face</b> (strata, darker toward its foot, a
/// shadow on the plain below) says how high it is; the chasm darkens toward its middle and the plateau's shadow falls into
/// it on the side away from the light; on the high ground a pale worn <b>landing</b> around the second footprint shows
/// where a full step comes down.
/// <b>Where to change it:</b> the colours below and the drawings in each method; the numbers (sizes, places) are in
/// <c>plains_travessias.json</c> and do not change here. The light comes from <c>Plains.SceneLight</c> (see <see cref="Luz"/>).
/// </summary>
public static class TravessiaArt
{
    /// <summary>Colours.</summary>
    public static readonly Color Fundo = new("#15130f"), Sombra = new("#2b2620"), Borda = new("#6d6658"), BordaClara = new("#8f8777"),
        Rocha = new("#59544b"), RochaClara = new("#77716a"), RochaEscura = new("#3c3833"), Relva = new("#5f7d44"), RelvaSeca = new("#7a8a4e"),
        Degrau = new("#857d6e"), DegrauSombra = new("#4f4a42"), Pegada = new("#3a352d"), Ki = new("#7ef2dc"), KiFundo = new("#2e6e64");
    /// <summary>Atelier 02: the lips' light, the ditch's earth floor, the strata, the landing's pale worn stone, the ink outline.</summary>
    public static readonly Color Labio = new("#b8b0a0"), Terra = new("#3e3426"), TerraClara = new("#54472f"), Estrato = new("#4a453d"),
        PousoPedra = new("#9a9282"), PousoGasto = new("#b4ac9a"), Contorno = new("#16140f");
    /// <summary>The projected shadow's colour (its alpha is the strength at full sun) and the contact shadow's.</summary>
    public static readonly Color SombraProjetada = new(.09f, .09f, .14f, .30f), SombraContato = new(8 / 255f, 10 / 255f, 8 / 255f, 0.45f);

    /// <summary>The light at a crossing: where a 1 px tall thing's shadow tip falls (px per px of height), how strong it is
    /// (0-1) and the lit side (−1 left, +1 right). <see cref="Neutra"/> is the preview's light from the top-left.</summary>
    public readonly record struct Luz(Vector2 Sombra, float Forca, int Lado)
    {
        /// <summary>The light from the top-left, at full strength.</summary>
        public static Luz Neutra => new(new Vector2(.55f, .28f), 1, -1);
    }

    private static Color Projetada(Luz l) => new(SombraProjetada, SombraProjetada.A * l.Forca);

    /// <summary>A gap: the ditch's floor or the chasm's fall, its inner walls, and last its real lips on the two long sides.</summary>
    public static void Vao(CanvasItem c, Rect2 r, float t, bool fundo, Luz l)
    {
        bool tall = r.Size.Y >= r.Size.X;
        if (!fundo)
        {
            // the ditch: an earth floor, the inner walls (the one facing the light paler), the far end's face, pebbles
            c.DrawRect(r, Terra);
            if (tall)
            {
                var lit = l.Lado < 0 ? new Rect2(r.End.X - 6, r.Position.Y, 5, r.Size.Y) : new Rect2(r.Position.X + 1, r.Position.Y, 5, r.Size.Y);
                var dark = l.Lado < 0 ? new Rect2(r.Position.X + 1, r.Position.Y, 5, r.Size.Y) : new Rect2(r.End.X - 6, r.Position.Y, 5, r.Size.Y);
                c.DrawRect(lit, Borda); c.DrawRect(dark, Sombra);
                c.DrawRect(new Rect2(r.Position.X + 1, r.Position.Y, r.Size.X - 2, 7), Borda); // the far end's face, toward the camera
                c.DrawRect(new Rect2(r.Position.X + 1, r.Position.Y + 7, r.Size.X - 2, 2), Sombra);
            }
            for (int i = 0; i < 6; i++)
            {
                var p = r.Position + new Vector2(r.Size.X * (0.3f + 0.13f * (i % 3)), r.Size.Y * (0.12f + 0.15f * i));
                c.DrawRect(new Rect2(p, new Vector2(3, 2)), TerraClara);
                c.DrawRect(new Rect2(p + new Vector2(0, 2), new Vector2(3, 1)), Contorno);
            }
        }
        else
        {
            // the chasm: darker toward its middle, strata on the far wall going down, a faint draft of dust
            c.DrawRect(r, Sombra);
            if (tall)
            {
                float mid = r.Size.X * 0.5f;
                c.DrawRect(new Rect2(r.Position.X + mid * 0.35f, r.Position.Y, r.Size.X - mid * 0.7f, r.Size.Y), Fundo);
                for (float y = r.Position.Y + 9; y < r.End.Y - 4; y += 13)
                {
                    c.DrawRect(new Rect2(r.End.X - 7, y, 6, 1), Estrato);
                    c.DrawRect(new Rect2(r.Position.X + 1, y + 6, 4, 1), RochaEscura);
                }
            }
            float k = Mathf.PosMod(t * 0.35f, 1f);
            for (int i = 0; i < 3; i++)
            {
                float y = r.End.Y - (k + i / 3f) % 1f * r.Size.Y;
                c.DrawRect(new Rect2(r.Position.X + r.Size.X * (0.3f + 0.2f * i), y, 2, 2), new Color(Sombra, 0.8f));
            }
        }
    }

    /// <summary>The chasm's shadow from the high ground: on the side away from the light, a band whose width follows the
    /// light (<paramref name="altura"/> px tall), never closer than 6 px to the near lip.</summary>
    public static void SombraNoVao(CanvasItem c, Rect2 gap, float altura, Luz l, bool altoADireita)
    {
        float reach = Mathf.Clamp(Mathf.Abs(l.Sombra.X) * altura, 4, gap.Size.X - 6);
        bool intoGap = altoADireita ? l.Sombra.X < 0.02f : l.Sombra.X > -0.02f; // the light behind the high ground
        if (!intoGap) reach = 4;
        var band = altoADireita ? new Rect2(gap.End.X - reach, gap.Position.Y, reach, gap.Size.Y) : new Rect2(gap.Position.X, gap.Position.Y, reach, gap.Size.Y);
        c.DrawRect(band, new Color(0, 0, 0, 0.4f * l.Forca)); // darker than the pit, never lighter
    }

    /// <summary>The real lips of a gap: a bright line exactly on each long side of its rectangle and a dark seam just inside,
    /// drawn last so no shadow hides where the edge is.</summary>
    public static void Labios(CanvasItem c, Rect2 r)
    {
        bool tall = r.Size.Y >= r.Size.X;
        if (tall)
        {
            c.DrawRect(new Rect2(r.Position.X, r.Position.Y, 1, r.Size.Y), Labio);
            c.DrawRect(new Rect2(r.End.X - 1, r.Position.Y, 1, r.Size.Y), Labio);
            c.DrawRect(new Rect2(r.Position.X + 1, r.Position.Y, 1, r.Size.Y), Contorno);
            c.DrawRect(new Rect2(r.End.X - 2, r.Position.Y, 1, r.Size.Y), Contorno);
        }
        else
        {
            c.DrawRect(new Rect2(r.Position.X, r.Position.Y, r.Size.X, 1), Labio);
            c.DrawRect(new Rect2(r.Position.X, r.End.Y - 1, r.Size.X, 1), Labio);
            c.DrawRect(new Rect2(r.Position.X, r.Position.Y + 1, r.Size.X, 1), Contorno);
            c.DrawRect(new Rect2(r.Position.X, r.End.Y - 2, r.Size.X, 1), Contorno);
        }
    }

    /// <summary>A low support: a flat stone sitting on the grass by the ditch, worn pale in the middle, with its contact
    /// shadow and a short projected shadow that follows the light.</summary>
    public static void Apoio(CanvasItem c, Vector2 p, Luz l)
    {
        const float hw = 10, top = 9, face = 3; // half width, top face depth, side face height
        Vector2 off = l.Sombra * 5; // the stone stands about 5 px
        c.DrawColoredPolygon(new[] { p + new Vector2(-hw, 2), p + new Vector2(hw, 2), p + new Vector2(hw, 2) + off, p + new Vector2(-hw, 2) + off }, Projetada(l));
        c.DrawRect(new Rect2(p + new Vector2(-hw - 1, 1), new Vector2(hw * 2 + 2, 3)), SombraContato);
        c.DrawRect(new Rect2(p + new Vector2(-hw - 1, -top - face - 1), new Vector2(hw * 2 + 2, top + face + 3)), Contorno);
        c.DrawRect(new Rect2(p + new Vector2(-hw, -face + 1), new Vector2(hw * 2, face)), DegrauSombra); // the side face
        c.DrawRect(new Rect2(p + new Vector2(l.Lado < 0 ? -hw : hw - 4, -face + 1), new Vector2(4, face)), Rocha); // its lit end
        c.DrawRect(new Rect2(p + new Vector2(-hw, -top - face + 1), new Vector2(hw * 2, top)), Degrau); // the top face
        c.DrawRect(new Rect2(p + new Vector2(-hw, -top - face + 1), new Vector2(hw * 2, 1)), Labio); // its back edge in the light
        c.DrawRect(new Rect2(p + new Vector2(-4, -top - face + 3), new Vector2(8, top - 4)), PousoGasto); // worn pale in the middle
        c.DrawRect(new Rect2(p + new Vector2(-hw, -face), new Vector2(hw * 2, 1)), BordaClara); // the front rim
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

    /// <summary>The high ground's south face (the wall below the plateau): a lit rim on top, strata across, darker toward
    /// its foot, a contact seam and the projected shadow on the plain below. Its height is the wall's.</summary>
    public static void FaceSul(CanvasItem c, Rect2 r, Luz l)
    {
        float h = r.Size.Y;
        Vector2 off = l.Sombra * h;
        if (off.Y > 0.5f)
            c.DrawColoredPolygon(new[] { new Vector2(r.Position.X, r.End.Y), new Vector2(r.End.X, r.End.Y), new Vector2(r.End.X, r.End.Y) + off, new Vector2(r.Position.X, r.End.Y) + off }, Projetada(l));
        for (int i = 0; i < (int)h; i++)
        {
            float k = i / h;
            c.DrawRect(new Rect2(r.Position.X, r.Position.Y + i, r.Size.X, 1), RochaClara.Lerp(RochaEscura, Mathf.Min(1, k * 1.2f)));
        }
        c.DrawRect(new Rect2(r.Position.X, r.Position.Y, r.Size.X, 2), Labio); // the rim, where the high ground ends
        for (float y = r.Position.Y + 7; y < r.End.Y - 3; y += 7)
            for (float x = r.Position.X + 2; x < r.End.X - 2; x += 1)
                if (((int)x + (int)y) % 11 != 0) c.DrawRect(new Rect2(x, y + ((int)(x / 9) % 2), 1, 1), new Color(Estrato, 0.7f));
        // the lit and the shaded end of the face
        c.DrawRect(new Rect2(l.Lado < 0 ? r.Position.X : r.End.X - 3, r.Position.Y + 2, 3, h - 2), new Color(Labio, 0.35f));
        c.DrawRect(new Rect2(r.Position.X, r.End.Y - 2, r.Size.X, 2), SombraContato);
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

    /// <summary>The high ground's rim along the chasm: a strip of bare rock on the plateau's side of the lip (6 px, before the
    /// 7 px where a body can stand), with short strata, so the edge reads as the top of a rock face.</summary>
    public static void BordaAlta(CanvasItem c, Rect2 r)
    {
        c.DrawRect(r, RochaClara);
        c.DrawRect(new Rect2(r.End.X - 1, r.Position.Y, 1, r.Size.Y), Rocha);
        for (float y = r.Position.Y + 5; y < r.End.Y - 3; y += 9) c.DrawRect(new Rect2(r.Position.X + 1, y, r.Size.X - 2, 1), Estrato);
    }

    /// <summary>The takeoff ledge on this side: bare rock up to the lip, lit along the gap's edge.</summary>
    public static void Bordo(CanvasItem c, Rect2 r)
    {
        c.DrawRect(r, RochaClara);
        c.DrawRect(new Rect2(r.Position.X, r.Position.Y, 2, r.Size.Y), Rocha);
        c.DrawRect(new Rect2(r.Position.X, r.End.Y - 3, r.Size.X, 3), RochaEscura); // its south end, a short face
        for (float y = r.Position.Y + 8; y < r.End.Y - 6; y += 15) c.DrawRect(new Rect2(r.Position.X + 5, y, 9, 1), Rocha);
    }

    /// <summary>Where a full step comes down on the high ground: a pale worn patch of rock around the footprint, outlined, a
    /// little lighter where feet have landed. <paramref name="p"/> is the footprint; the patch keeps 7 px from the lip.</summary>
    public static void Pouso(CanvasItem c, Vector2 p, float lip)
    {
        float x0 = Mathf.Max(lip + 7, p.X - 14), x1 = p.X + 16;
        var r = new Rect2(x0, p.Y - 12, x1 - x0, 24);
        c.DrawRect(r.Grow(1), Contorno);
        c.DrawRect(r, PousoPedra);
        c.DrawRect(new Rect2(r.Position, new Vector2(r.Size.X, 1)), Labio);
        c.DrawRect(new Rect2(p.X - 7, p.Y - 7, 14, 14), PousoGasto);
        c.DrawRect(new Rect2(r.Position.X, r.End.Y - 1, r.Size.X, 1), DegrauSombra);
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
