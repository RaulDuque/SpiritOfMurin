using Godot;
using SpiritOfMurin.Plains;

namespace SpiritOfMurin.Elements;

/// <summary>
/// The "Código" nature style for the rocks: the stone, the carved special stones and the ore lodes as they were drawn in code
/// before the PNG sprites took over (commit ad77f4c; restored from <c>git show ad77f4c^:src/Elements/Rocks/*.cs</c> and
/// <c>Minerios/JazidaArt.cs</c>). <see cref="RochaArt"/>, <see cref="RochaTalhadaArt"/> and <see cref="JazidaArt"/> call these from
/// the top of their <c>Draw</c> when <c>EstiloNatureza.Codigo</c> is on; the PNG stays the default. Not <see cref="ElementArt"/>
/// classes on purpose (the registry would take them for new elements). The projected ground shadow is <c>PlainsShadows</c>', not
/// drawn here; the contact seam at the foot of the common rock is kept.
/// </summary>
internal static class RochasCodigo
{
    private static readonly Color Outline = ElementArt.Outline;
    private static readonly Color[] Greys = RochaArt.Greys, Solo = RochaArt.Solo;
    private static readonly Color Crack = RochaArt.Crack, Fogo = RochaArt.Fogo;
    private static void Fill(CanvasItem c, float x, float y, float w, float h, Color col) => c.DrawRect(new Rect2(Mathf.Round(x), Mathf.Round(y), w, h), col);

    /// <summary>The rock: the old drawing in three parts (top face, side face, base), by the variation's profile.</summary>
    public static void Rocha(CanvasItem c, ElementDef? def, in ElementPose p)
    {
        int hv = ElementArt.Hv(p.Variation);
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
        var perfil = (RochaArt.Perfil)(hv % 3);
        if (perfil == RochaArt.Perfil.Fraturada && size >= 1) { Small(c, -14, 1, 8, 6); Small(c, 13, 2, 6, 5); }
        float by = -2;
        float ht = Mathf.Round((24 + hv % 6) * (perfil == RochaArt.Perfil.Enterrada ? 0.62f : perfil == RochaArt.Perfil.Fraturada ? 0.85f : 1f) * size);
        float hw = (13 + hv % 4) * (perfil == RochaArt.Perfil.Enterrada ? 1.3f : 1f) * Mathf.Max(0.6f, size);
        float capT = perfil == RochaArt.Perfil.Enterrada ? 0.5f : 0.4f; // the share of the height that is top face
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
            if (perfil == RochaArt.Perfil.Exposta && u > 0.85f) w -= 2; // the undercut base: it sits on a smaller foot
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
                case RochaArt.Perfil.Exposta: // two strata across the face, following its curve
                    for (int k = 0; k < 2; k++)
                    {
                        float y = faceTop + (faceBottom - faceTop) * (0.35f + 0.35f * k);
                        for (float x = -hw * 0.75f; x < hw * 0.75f; x++)
                            if (((int)x + hv + k * 3) % 7 != 0) Fill(c, x, y + Mathf.Round((x / hw) * (x / hw) * -2), 1, 1, new Color(Greys[3], 0.55f));
                    }
                    break;
                case RochaArt.Perfil.Enterrada: // the soil climbs over the foot, grass on its edge
                    Solo1(c, hv, hw, by, ht);
                    break;
                case RochaArt.Perfil.Fraturada: // the fracture: from the top face down the side to the base, the far part a step lower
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
            if (perfil == RochaArt.Perfil.Enterrada && hv % 2 == 0)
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

    /// <summary>The carved special stones: the old letter drawing (<paramref name="forma"/>, <paramref name="paleta"/>) with the rust and the vein, the cracks and the rubble.</summary>
    internal static void Talhada(CanvasItem c, ElementDef? def, in ElementPose p, PixelForma forma, Color[] paleta)
    {
        int seed = ElementArt.Hv(p.Variation);
        if (p.State != ElementState.Standing)
        {
            float k = p.State == ElementState.Depleted ? 1 : Mathf.Clamp(p.FallT, 0, 1);
            for (int i = 0; i < 6; i++)
            {
                int x = Mathf.RoundToInt((i - 2.5f) * (2 + k * forma.Largura / 7f));
                int y = (seed + i * 3) % 5 - 2, w = 3 + (i + seed) % 4;
                Fill(c, x, y - 2, w, 3, paleta[1]);
                Fill(c, x + 1, y - 3, w - 2, 2, paleta[4]);
            }
            if (k < 1) forma.Pintar(c, paleta, sy: 1 - k);
            return;
        }

        forma.Pintar(c, paleta);
        void Ponto(int x, int y, Color cor)
        {
            if (forma.Contem(x, y)) Fill(c, x, y, 1, 1, cor);
        }
        int raio = forma.Largura / 2;
        if (def != null && def.Look.ContainsKey("rust"))
        {
            Color rust = def.LookC("rust", "#915637");
            for (int j = 0; j < 5; j++)
            {
                int x = (seed + j * 11) % forma.Largura - raio, y = forma.Topo / 2 + (j * 3) % 7;
                Ponto(x, y, rust); Ponto(x + 1, y, rust); Ponto(x, y + 1, rust);
            }
        }
        if (def is { Veined: true })
        {
            Color veio = def.LookC("vein", "#e6efe8");
            for (int x = -raio; x <= raio; x++)
            {
                int y = forma.Topo / 2 + Mathf.RoundToInt(x * .19f + 2 * Mathf.Sin(x * .47f + seed));
                bool brilho = (x + raio) % 9 == 0 && Mathf.Sin(p.Time * 2.2f + x) > .55f;
                Ponto(x, y, brilho ? Colors.White : veio);
            }
        }
        float progresso = Mathf.Clamp(p.Progress, 0, 1);
        if (progresso > 0)
            for (int i = 0; i < Mathf.CeilToInt(progresso * 4); i++)
                for (int j = 0; j < 3 + progresso * (-forma.Topo * .72f); j++)
                {
                    int x = -raio / 2 + i * raio / 3 + (seed + i) % 3 + (j / 3 + i) % 3;
                    Ponto(x, forma.Topo + 3 + j, Crack);
                }
        if (p.Flash > 0)
        {
            // the light hits only the stone, also in the hollow drawings
            var luz = new Color(1, 1, 1, .35f * p.Flash);
            for (int y = forma.Topo; y <= 1; y++)
                for (int x = -forma.Largura; x <= forma.Largura; x++) Ponto(x, y, luz);
        }
    }

    /// <summary>The ore lode: the old letter drawing, one rectangle per run of a colour, breaking by shrinking, cracks and glints.</summary>
    internal static void Jazida(CanvasItem c, ElementDef? def, in ElementPose p, string[] forma, Color[] cores, int largura, (int X, int Y, int W, int Cor)[] trechos)
    {
        int seed = ElementArt.Hv(p.Variation), altura = forma.Length;
        bool inteira = p.State == ElementState.Standing;
        float quebra = inteira ? 0 : p.State == ElementState.Depleted ? 1 : Mathf.Clamp(p.FallT, 0, 1);
        if (!inteira)
        {
            for (int i = 0; i < 3 + largura / 12; i++)
            {
                int total = 3 + largura / 12;
                int x = Mathf.RoundToInt((i / (float)(total - 1) - .5f) * largura * (.35f + .65f * quebra));
                int y = (seed + 3 * i) % 4 - 1, w = 3 + (i + seed) % 4;
                Fill(c, x - w / 2, y - 2, w, 3, Outline);
                Fill(c, x - w / 2 + 1, y - 3, w - 2, 2, cores[3]);
            }
            if (quebra >= 1) return;
        }
        Color veio = def?.LookC("vein", "#" + cores[6].ToHtml(false)) ?? cores[6];
        Color ferrugem = def?.LookC("rust", "#" + cores[5].ToHtml(false)) ?? cores[5];
        foreach (var (x, y, w, cor) in trechos)
        {
            int topo = Mathf.RoundToInt((y - altura) * (1 - quebra));
            int baseY = Mathf.RoundToInt((y + 1 - altura) * (1 - quebra));
            if (baseY == topo) continue;
            Color tinta = cor switch { 5 => ferrugem, 6 => veio, _ => cores[cor] };
            if (inteira && p.Flash > 0) tinta = tinta.Lerp(Colors.White, .35f * Mathf.Clamp(p.Flash, 0, 1));
            Fill(c, x - largura / 2, topo, w, baseY - topo, tinta);
            if (inteira && cor == 7 && (x + y + seed) % 7 == 0 && Mathf.Sin(p.Time * 2.2f + x) > .72f)
                Fill(c, x - largura / 2, topo, 1, 1, Colors.White);
        }
        if (!inteira || p.Progress <= 0) return;
        float feito = Mathf.Clamp(p.Progress, 0, 1);
        for (int ramo = 0; ramo < Mathf.CeilToInt(feito * 4); ramo++)
            for (int j = 0; j < 2 + feito * altura * .72f; j++)
            {
                int x = largura * (ramo + 1) / 5 + ((j / 3 + ramo + seed) % 3) - 1;
                int y = altura / 5 + j;
                if (x >= 0 && x < largura && y < altura && forma[y][x] != '.')
                    Fill(c, x - largura / 2, y - altura, 1, 1, Crack);
            }
    }
}
