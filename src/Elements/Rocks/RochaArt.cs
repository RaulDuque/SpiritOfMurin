using Godot;

namespace SpiritOfMurin.Elements;

/// <summary>
/// The rock (rocha), drawn in three parts so it sits on the ground: a <b>top face</b> (the lightest, its front rim catching
/// the light), a <b>side face</b> facing the camera (one flank lit, the other in shade, by the light the game computes in
/// <see cref="Plains.SceneLight"/>: the sun's side by day, the campfire's side at night, warmer near a fire) and a
/// <b>base</b> (darker, with the contact shadow right at its foot). The profile follows the variation:
/// <b>exposta</b> (tall, the base a little undercut, strata on the face), <b>enterrada</b> (low and wide, the soil and
/// grass climbing over its foot) and <b>fraturada</b> (a fracture that runs from the top face down the side, the far part a
/// step lower, chips around it). A rock that can be mined shows its <b>vein</b> (pale lines with glints of quartz); a
/// decorative rock has none. The pickaxe opens <b>cracks</b> (dark with a lit lip, so they read on any face) that grow
/// with the work; used up, it leaves rubble. The projected shadow is not drawn here: it is <c>PlainsShadows</c>' (z −6).
/// <b>Where to change it:</b> the profiles in <see cref="Boulder"/> (<see cref="Perfil"/>), the greys in <see cref="Greys"/>,
/// the soil in <see cref="Solo"/>, the vein in <see cref="Vein"/> (colour <c>look.vein</c> in the data), the cracks in
/// <see cref="Cracks"/>, the rubble in <see cref="Rubble"/>, the rust stains in <see cref="Rust"/> (<c>look.rust</c>).
/// Data: <c>assets/data/elements/rochas/*.json</c>. The collision is the data's base, not this drawing.
/// </summary>
public sealed class RochaArt : ElementArt
{
    /// <summary>Greys of the stone: light top, top, face, dark side.</summary>
    public static readonly Color[] Greys = { new("#a3a091"), new("#8a877a"), new("#5d5b51"), new("#3b3a34") };
    /// <summary>The cracks' colour.</summary>
    public static readonly Color Crack = new("#24231f");
    /// <summary>The ground over a buried rock's foot: earth, dark earth, grass, dry grass.</summary>
    public static readonly Color[] Solo = { new("#6a5a3e"), new("#4a3e2a"), new("#5f7d44"), new("#7a8a4e") };
    /// <summary>The warm tint a campfire puts on the lit flank.</summary>
    public static readonly Color Fogo = new("#e09a50");

    /// <summary>The three profiles, chosen by the variation.</summary>
    public enum Perfil { Exposta, Enterrada, Fraturada }

    /// <summary>The profile of a variation.</summary>
    public static Perfil PerfilDe(int variation) => (Perfil)(Hv(variation) % 3);

    /// <inheritdoc />
    public override void Draw(CanvasItem c, ElementDef? def, in ElementPose p)
    {
        int hv = Hv(p.Variation);
        var (side, warm) = c is Node2D n && Plains.SceneLight.Live ? Plains.SceneLight.LitSide(n.GlobalPosition) : (-1, 0f);
        if (p.State == ElementState.Depleted) { Rubble(c, hv, 1); return; }
        if (p.State == ElementState.Falling)
        {
            // breaking: the stone sinks and splits, pieces spread
            Rubble(c, hv, p.FallT);
            if (p.FallT < 0.5f) Boulder(c, hv, 1 - p.FallT * 1.6f, side, warm);
            return;
        }
        var (top, hw) = Boulder(c, hv, 1, side, warm);
        if (def != null && def.Look.ContainsKey("rust")) Rust(c, hv, top, hw, def.LookC("rust", "#8a4a2a")); // stains of a rusty rock (look.rust)
        if (def is { Veined: true }) Vein(c, hv, top, hw, def.LookC("vein", "#e6efe8"), p.Time);
        if (p.Progress > 0) Cracks(c, hv, top, hw, p.Progress, side);
        if (p.Flash > 0) Fill(c, -hw, top, hw * 2, -top - 2, new Color(1, 1, 1, 0.35f * p.Flash));
    }

    /// <summary>
    /// The boulder: contact shadow, silhouette with its ink outline, top face, side face with a lit and a shaded flank,
    /// base, then what the profile adds (strata, soil, fracture). Returns the top y and the half width (vein, cracks).
    /// <paramref name="side"/> is the lit side (−1 left, +1 right); <paramref name="warm"/> the campfire's share.
    /// </summary>
    private static (float Top, float HalfWidth) Boulder(CanvasItem c, int hv, float size, int side = -1, float warm = 0)
    {
        var perfil = (Perfil)(hv % 3);
        if (perfil == Perfil.Fraturada && size >= 1) { Small(c, -14, 1, 8, 6); Small(c, 13, 2, 6, 5); }
        float by = -2;
        float ht = Mathf.Round((24 + hv % 6) * (perfil == Perfil.Enterrada ? 0.62f : perfil == Perfil.Fraturada ? 0.85f : 1f) * size);
        float hw = (13 + hv % 4) * (perfil == Perfil.Enterrada ? 1.3f : 1f) * Mathf.Max(0.6f, size);
        float capT = perfil == Perfil.Enterrada ? 0.5f : 0.4f; // the share of the height that is top face
        float aL = 1 + (hv % 5 - 2) * 0.05f, aR = 1 - (hv % 5 - 2) * 0.05f; // a little asymmetry
        // the contact shadow: a dark seam right under the foot, a little toward the shaded side
        var contact = Plains.SceneLight.ContactColor;
        Fill(c, -hw - 3 - side * 2, by - 2, hw * 2 + 6, 4, contact);
        Fill(c, -hw - 1 - side * 2, by - 3, hw * 2 + 2, 1, new Color(contact, contact.A * 0.6f));
        float top = Mathf.Round(by - ht);

        float tilt = ((hv / 3) % 3 - 1) * 0.3f; // one shoulder higher than the other
        float Half(float t, float a, int sd)
        {
            float cap = capT * (1 + tilt * sd);
            if (t < cap) { float k = (cap - t) / cap; return hw * a * Mathf.Sqrt(Mathf.Max(0.04f, 1 - k * k * 0.82f)); }
            float u = (t - capT) / (1 - capT);
            float w = hw * a * (1 - 0.14f * u * u);
            if (perfil == Perfil.Exposta && u > 0.85f) w -= 2; // the undercut base: it sits on a smaller foot
            return w;
        }
        float Rim(float x) { float k = Mathf.Clamp(x / hw, -1, 1); return top + ht * capT * (0.72f + 0.28f * (1 - k * k)); }

        for (int pass = 0; pass < 2; pass++)
            for (int r = 0; r < ht; r++)
            {
                float t = r / ht, yy = top + r;
                float left = Mathf.Round(-Half(t, aL, -1)), right = Mathf.Round(Half(t, aR, 1));
                if (pass == 0) { Fill(c, left - 1, yy - 1, right - left + 2, 3, Outline); continue; }
                float span = right - left, runX = left;
                Color run = Colors.Transparent;
                for (float x = left; x <= right; x++)
                {
                    if (x == right) { if (x > runX) Fill(c, runX, yy, x - runX, 1, run); break; }
                    float rim = Rim(x), u = (x - left) / Mathf.Max(1, span); // 0 at the left edge, 1 at the right
                    float lit = side < 0 ? 1 - u : u; // 1 on the lit edge
                    Color col;
                    if (yy < rim) col = lit * 0.7f + (1 - (yy - top) / Mathf.Max(1, rim - top)) * 0.5f > 0.62f ? Greys[0] : Greys[1]; // the top face, lit from the back and the light's side
                    else if (yy < rim + 1) col = lit > 0.3f ? Greys[0] : Greys[1];                      // its front rim
                    else if (r >= ht - 2) col = Greys[3];                                              // the base
                    else col = lit > 0.72f ? Greys[1] : lit < 0.33f ? Greys[3] : Greys[2];               // the side face
                    if (warm > 0 && yy >= rim && lit > 0.6f) col = col.Lerp(Fogo, 0.35f * warm);
                    if (x == left) run = col;
                    else if (col != run) { Fill(c, runX, yy, x - runX, 1, run); runX = x; run = col; } // one rectangle per run of a colour
                }
            }

        if (size >= 1)
        {
            float faceTop = Rim(0) + 2, faceBottom = by - 3;
            switch (perfil)
            {
                case Perfil.Exposta: // two strata across the face, following its curve
                    for (int k = 0; k < 2; k++)
                    {
                        float y = faceTop + (faceBottom - faceTop) * (0.35f + 0.35f * k);
                        for (float x = -hw * 0.75f; x < hw * 0.75f; x++)
                            if (((int)x + hv + k * 3) % 7 != 0) Fill(c, x, y + Mathf.Round((x / hw) * (x / hw) * -2), 1, 1, new Color(Greys[3], 0.55f));
                    }
                    break;
                case Perfil.Enterrada: // the soil climbs over the foot, grass on its edge
                    Solo1(c, hv, hw, by, ht);
                    break;
                case Perfil.Fraturada: // the fracture: from the top face down the side to the base, the far part a step lower
                    {
                        float x = (hv % 5 - 2) * 2;
                        for (float y = top + 1; y < by - 1; y++)
                        {
                            float step = ((int)y + hv) % 4 == 0 ? (hv % 2 == 0 ? 1 : -1) : 0;
                            x += step;
                            Fill(c, x, y, 1, 1, Crack);
                            Fill(c, x + (side < 0 ? -1 : 1), y, 1, 1, new Color(Greys[0], 0.8f)); // the lit lip
                            if (y < Rim(x)) Fill(c, x + (side < 0 ? 1 : -1), y, 1, 1, Greys[2]); // the lower part's top in shade
                        }
                        break;
                    }
            }
            Fill(c, -7 + side * 1, top + 3, 5, 1, Greys[0]); // the glint on the top face
            if (perfil == Perfil.Enterrada && hv % 2 == 0)
            {
                Color musgo = new("#5f693e"), musgoLuz = new("#7e8854");
                for (int patch = 0; patch < 4; patch++)
                {
                    float x = -hw * 0.43f + patch * hw * 0.22f;
                    float y = Rim(x) + 1 + (hv + patch * 3) % 3;
                    Fill(c, x, y, 3 + (hv + patch) % 3, 2, musgo);
                    Fill(c, x + 1, y, 2, 1, musgoLuz);
                }
            }
        }
        return (top, hw);
    }

    // the ground over a buried rock's foot: a mound of grass, higher at the sides, a wavy edge with a soft shade, earth
    // showing in places and tufts standing on it
    private static void Solo1(CanvasItem c, int hv, float hw, float by, float ht)
    {
        float band = Mathf.Max(3, Mathf.Round(ht * 0.3f));
        var edge = new Color(Outline, 0.35f);
        for (float x = -hw - 4; x < hw + 4; x++)
        {
            float e = Mathf.Abs(x) / (hw + 4);
            float h = Mathf.Max(1, Mathf.Round(band * (0.55f + 0.45f * e)) + Mathf.Round(Mathf.Sin(x * 0.7f + hv) * 1.2f));
            Fill(c, x, by - h, 1, h, Solo[2]);
            if ((int)(x + hv) % 4 == 0) Fill(c, x, by - h, 1, 1, Solo[3]);
            if ((int)(x * 3 + hv) % 5 == 0) Fill(c, x, by - h + 1, 1, 1, Solo[0]);
            Fill(c, x, by - h - 1, 1, 1, edge);
        }
        for (int k = 0; k < 6; k++)
        {
            float x = -hw + (k * 9 + hv) % (int)(hw * 2), h = Mathf.Round(band * (0.55f + 0.45f * Mathf.Abs(x) / (hw + 4)));
            Fill(c, x, by - h - 2, 1, 2, Solo[2]); Fill(c, x + 1, by - h - 3, 1, 3, Solo[k % 2 == 0 ? 2 : 3]);
        }
    }

    // a small stone of a group (or a piece of rubble)
    private static void Small(CanvasItem c, float ox, float by, float hw, float ht)
    {
        Fill(c, ox - hw - 1, by - 2, hw * 2 + 2, 3, Plains.SceneLight.ContactColor); // the contact shadow
        for (int pass = 0; pass < 2; pass++)
            for (int r = 0; r < ht; r++)
            {
                float k = (r - ht * 0.5f) / (ht * 0.5f), w = Mathf.Round(hw * Mathf.Sqrt(Mathf.Max(0, 1 - k * k * 0.6f)));
                float yy = Mathf.Round(by - ht) + r;
                if (pass == 0) { Fill(c, ox - w - 1, yy - 1, w * 2 + 2, 3, Outline); continue; }
                Fill(c, ox - w, yy, w * 2, 1, r < ht * 0.3f ? Greys[0] : r < ht * 0.7f ? Greys[1] : Greys[2]);
            }
    }

    /// <summary>The vein that tells a mineable rock: two pale lines across the face and glints that blink.</summary>
    private static void Vein(CanvasItem c, int hv, float top, float hw, Color vein, float time)
    {
        float y0 = top + 7 + hv % 4;
        for (int i = 0; i < (int)(hw * 1.4f); i++)
        {
            float x = -hw * 0.7f + i, y = y0 + Mathf.Round(Mathf.Sin(i * 0.45f + hv) * 1.5f) + i * 0.25f;
            Fill(c, x, y, 1, 1, vein);
            if (i % 3 == 0) Fill(c, x, y + 1, 1, 1, new Color(vein, 0.55f));
        }
        for (int g = 0; g < 3; g++)
        {
            float on = Mathf.Sin(time * 2.2f + g * 2.1f + hv);
            if (on > 0.55f) Fill(c, -hw * 0.5f + g * hw * 0.5f, y0 + 2 + g, 1, 1, Colors.White);
        }
    }

    /// <summary>Rust stains on the face (<c>look.rust</c> in the data): a few blotches, lower and darker than the vein.</summary>
    private static void Rust(CanvasItem c, int hv, float top, float hw, Color rust)
    {
        for (int k = 0; k < 4; k++)
        {
            float x = -hw * 0.6f + (k * 7 + hv) % (int)(hw * 1.2f), y = top + 10 + (k * 5 + hv) % 9;
            Fill(c, x, y, 3, 2, rust); Fill(c, x + 1, y + 2, 2, 1, new Color(rust, 0.7f));
        }
    }

    /// <summary>The pickaxe's cracks: zigzags from the top, longer and more of them with the work done; each one dark with a
    /// lit lip on the light's side, so it reads on the light top face and on the shaded flank alike.</summary>
    private static void Cracks(CanvasItem c, int hv, float top, float hw, float progress, int side = -1)
    {
        int n = 1 + Mathf.FloorToInt(progress * 3);
        var lip = new Color(Greys[0], 0.9f);
        for (int k = 0; k < n; k++)
        {
            float x = -hw * 0.5f + k * hw * 0.45f + hv % 3, y = top + 3;
            int len = (int)(4 + progress * 14);
            for (int s = 0; s < len; s++)
            {
                Fill(c, x + (side < 0 ? -1 : 1), y, 1, 1, lip);
                Fill(c, x, y, 1, 1, Crack);
                if (progress > 0.5f) Fill(c, x - side, y, 1, 1, Crack); // wider once the stone is about to give
                y += 1; if (s % 2 == 1) x += (s / 2 + k + hv) % 3 - 1; // a step every other row: a crack, not a seam
            }
        }
    }

    /// <summary>What is left of a broken rock: low stones on the ground (<paramref name="spread"/> 0-1 while it breaks).</summary>
    private static void Rubble(CanvasItem c, int hv, float spread)
    {
        float s = Mathf.Clamp(spread, 0, 1);
        Small(c, -9 - 4 * s, 2, 5, 4); Small(c, 6 + 5 * s, 3, 4, 3); Small(c, -1, 4, 6, 4);
        if (hv % 2 == 0) Small(c, 12 + 3 * s, -1, 3, 3);
    }
}
