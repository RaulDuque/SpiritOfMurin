using System.Collections.Generic;
using Godot;
using SpiritOfMurin.Characters.Visual;

namespace SpiritOfMurin.Elements;

/// <summary>
/// The pine (pinheiro): a PNG sprite (<c>assets/art/natureza/arvores/christmas_tree*</c>, no painted shadow: the ground
/// shadow is <c>PlainsShadows</c>'), swaying with the wind and turning about its foot when it falls (simple transforms in
/// <see cref="NaturezaRaster"/>). The axe's notches and the stump are still drawn here (<see cref="Notches"/>, <see cref="Stump"/>).
/// Style "Código" (F4 + Shift): NaturezaViva in the plains and PinheiroVolume for the legacy preview.
/// Data: <c>assets/data/elements/arvores/pinheiro.json</c> (collision, drops); <c>look</c> no longer changes the drawing.
/// </summary>
public sealed class PinheiroArt : ElementArt
{
    /// <summary>Trunk colours: bark, shade, cut wood (the notches and the stump), its ring.</summary>
    public static readonly Color Bark = new("#5a3e28"), BarkShade = new("#3e2a1a"), CutWood = new("#c9a26a"), CutRing = new("#8a6a3e");

    /// <inheritdoc />
    public override void Draw(CanvasItem c, ElementDef? def, in ElementPose p)
    {
        if (EstiloNatureza.Codigo && def == null) { PinheiroVolume.Draw(c, def, p); return; } // style "Código": the pine with volume (baked once, drawn as pictures)
        int hv = Hv(p.Variation);
        float by = -3;
        // a sombra no chão é do PlainsShadows: o sprite e o toco não pintam nenhuma
        if (p.State == ElementState.Depleted) { Stump(c, by); return; }
        if (p.State == ElementState.Falling) Stump(c, by);
        if (EstiloNatureza.Codigo) NaturezaViva.Desenhar(c, p, hv, false);
        else
        {
            var sprite = NaturezaRaster.Arvore(NaturezaRaster.Conifera, hv / 2);
            if (sprite == null) { NaturezaRaster.Reserva(c, by, 24, 60); return; }
            // balança com o vento em pé; caindo, gira em volta do pé até a copa bater no chão
            NaturezaRaster.Arvore(c, sprite, p, hv, by);
        }
        if (p.State == ElementState.Falling) return;
        if (p.Progress > 0)
        {
            c.DrawSetTransform(Vector2.Zero,0,new Vector2((c as WorldElement)?.LarguraTronco ?? 1,1));
            Notches(c, by, p.Progress);
            c.DrawSetTransform(Vector2.Zero);
        }
    }

    /// <summary>The axe's notches: up to four light chips in the trunk, more with the work done.</summary>
    private static void Notches(CanvasItem c, float by, float progress)
    {
        int n = Mathf.CeilToInt(progress * 4);
        for (int i = 0; i < n; i++)
        {
            float y = by - 4 - i * 2;
            Fill(c, -3, y, 3, 2, BarkShade); Fill(c, -2, y, 2, 1, CutWood);
        }
        if (progress > 0.6f) Fill(c, -1, by - 10, 1, 7, BarkShade); // the trunk is close to giving
    }

    /// <summary>What an axe leaves: a short trunk with the cut wood on top.</summary>
    private static void Stump(CanvasItem c, float by)
    {
        float width = (c as WorldElement)?.LarguraTronco ?? 1;
        c.DrawSetTransform(Vector2.Zero,0,new Vector2(width,1));
        Fill(c, -4, by - 6, 8, 7, Outline); Fill(c, -3, by - 5, 6, 5, Bark); Fill(c, 1, by - 5, 2, 5, BarkShade);
        Fill(c, -3, by - 6, 6, 1, CutWood); Fill(c, -1, by - 6, 2, 1, CutRing);
        c.DrawSetTransform(Vector2.Zero);
    }
}

/// <summary>
/// A picture baked once (a texture) with where its (0, 0) sits, so an element draws a handful of textures instead of hundreds
/// of rectangles. Pure data over <see cref="PixelBuffer"/>; the texture is made by <see cref="TexturaPoderes.Assar"/>.
/// </summary>
internal sealed class VolumeImagem
{
    /// <summary>The texture and where the foot (0, 0) sits in it.</summary>
    public readonly ImageTexture Tex;
    /// <summary>Foot position inside the picture.</summary>
    public readonly int Ox, Oy;
    /// <summary>Anything the drawing needs to know about what was baked (a rock's top and half width).</summary>
    public float Top, Hw;
    private readonly PixelBuffer? _src;
    private ImageTexture? _branca;

    public VolumeImagem(PixelBuffer b, bool keep = false) { Tex = TexturaPoderes.Assar(b); Ox = b.Ox; Oy = b.Oy; if (keep) _src = b; }

    /// <summary>The same silhouette all in white (made on the first strike only): the flash of an impact that does not spill out of the shape.</summary>
    public ImageTexture Branca
    {
        get
        {
            if (_branca != null) return _branca;
            var w = new PixelBuffer(_src!.W, _src.H, _src.Ox, _src.Oy);
            for (int i = 0; i < w.Px.Length; i++) w.Px[i] = (_src.Px[i] >> 24) == 0xFF ? 0xFFFFFFFFu : 0u;
            return _branca = TexturaPoderes.Assar(w);
        }
    }
}

/// <summary>
/// The small kit the three volume drawings (pine, bush, common rock) share: one light (from the upper left; the sun's side
/// when the game's light is live, as the projected shadow uses it), hash noise, tone ramps, and the contact shadow. Everything
/// here is run once per variation, when a picture is baked; nothing runs per frame.
/// </summary>
internal static class VolumeKit
{
    /// <summary>The lit side (−1 left, +1 right) and the campfire's share (0-1): the sun's, as <c>PlainsShadows</c> casts it; left and none outside the game.</summary>
    public static (int Side, float Warm) Luz(CanvasItem c)
        => (object)c is Node2D n && Plains.SceneLight.Live ? Plains.SceneLight.LitSide(n.GlobalPosition) : (-1, 0f);

    // ---- the bake quota: a frame never bakes more than a few pictures, so a forest coming into view, a sun that turns or Shift+F4 spreads
    // over a few frames instead of one hitch (each picture is a pixel loop plus an Image and an upload)
    /// <summary>How many pictures a frame may bake once it has baked for one element (the first element of a frame is always served in full, so progress never stops).</summary>
    public const int Cota = 8;
    private static ulong _quadro = ulong.MaxValue;
    private static int _gasto;

    /// <summary>
    /// Asks to bake <paramref name="n"/> pictures in this frame. True: go ahead (it counts against the quota). False: the quota is spent,
    /// draw something already baked and call <see cref="Retomar"/>. The worst frame is the quota or the biggest single element's need,
    /// whichever is larger (a pine: at most 11 pictures; a bush: 4; a rock: 2).
    /// </summary>
    public static bool Pagar(int n)
    {
        if (n <= 0) return true;
        ulong q = Engine.GetProcessFrames();
        if (q != _quadro) { _quadro = q; _gasto = 0; }
        if (_gasto > 0 && _gasto + n > Cota) return false;
        _gasto += n;
        return true;
    }

    /// <summary>Asks the element to draw itself again next frame (a timer of zero seconds fires at the start of the next one; <c>QueueRedraw</c> inside a draw would not).</summary>
    public static void Retomar(CanvasItem c)
    {
        if (!((object)c is Node2D n) || !n.IsInsideTree()) return;
        n.GetTree().CreateTimer(0.0).Timeout += () => { if (GodotObject.IsInstanceValid(n)) n.QueueRedraw(); }; // harness:omit
    }

    /// <summary>Whole-number hash noise.</summary>
    public static uint H(int x, int y, int seed)
    {
        uint h = (uint)x * 374761393u + (uint)y * 668265263u + (uint)seed * 2246822519u + 1013904223u;
        h = (h ^ (h >> 13)) * 1274126177u;
        return h ^ (h >> 16);
    }

    /// <summary>Noise 0..1 for a cell.</summary>
    public static float N(int x, int y, int seed) => (H(x, y, seed) & 0xFFFF) / 65535f;

    /// <summary>The tone of <paramref name="v"/> (1 = lightest) in a ramp that goes from light to dark.</summary>
    public static uint Pick(uint[] ramp, float v) => ramp[Mathf.Clamp((int)((1f - v) * ramp.Length), 0, ramp.Length - 1)];

    /// <summary>A soft oval shadow under the empty pixels near a foot: two strengths, shifted away from the light.</summary>
    public static void Sombra(PixelBuffer b, float cx, float cy, float rx, float ry, int side, float strength = 1f)
    {
        cx -= side * 2;
        uint core = (uint)(0x74 * strength) << 24 | 0x0A0C08u, rim = (uint)(0x42 * strength) << 24 | 0x0A0C08u;
        for (int y = (int)(cy - ry) - 1; y <= (int)(cy + ry) + 1; y++)
            for (int x = (int)(cx - rx) - 1; x <= (int)(cx + rx) + 1; x++)
            {
                float d = (x - cx) * (x - cx) / (rx * rx) + (y - cy) * (y - cy) / (ry * ry);
                if (d > 1 || b.At(x, y) != 0) continue;
                b.Set(x, y, d < 0.55f ? core : rim);
            }
    }

    /// <summary>One small rectangle of a colour with an alpha (a dynamic detail: a chip, a speck).</summary>
    public static void Pixel(CanvasItem c, float x, float y, uint rgb, float alpha, int w = 1, int h = 1)
        => c.DrawRect(new Rect2(Mathf.Round(x), Mathf.Round(y), w, h), new Color(((rgb >> 16) & 255) / 255f, ((rgb >> 8) & 255) / 255f, (rgb & 255) / 255f, alpha));

    /// <summary>Draws a baked picture with its foot at (<paramref name="x"/>, <paramref name="y"/>).</summary>
    public static void Pintar(CanvasItem c, VolumeImagem i, float x, float y, Color? mod = null)
        => c.DrawTexture(i.Tex, new Vector2(Mathf.Round(x) - i.Ox, Mathf.Round(y) - i.Oy), mod);
}

/// <summary>
/// The pine with volume, in the "Código" style: the old silhouette (same scale: tiers of 15 rows, 17 px half width at the foot,
/// 11 px apart), now with one light from the upper left, graded greens inside every tier (lit upper-left needles, dark
/// underside, the shadow the tier above throws on the one below), a needle-spiked edge, a reddish root flare and the contact
/// shadow at the foot. Each tier is baked once per variation into a texture (<see cref="VolumeImagem"/>); a frame only draws
/// them, shifted by the wind's whole pixels. Impact: the crown shivers and drops needles while <c>Flash</c> lasts, the axe's
/// notches and chips grow with <c>Progress</c>. No collision, no redraw of its own.
/// </summary>
internal static class PinheiroVolume
{
    private static readonly uint Tinta = 0xFF0E2A22;
    // the crown's six tones, lit to deep; three hues by the variation
    private static readonly uint[][] Copa =
    {
        new uint[] { 0xFFA9DC5E, 0xFF6FBF4C, 0xFF45A04A, 0xFF2F7F45, 0xFF1F5D3D, 0xFF143F30 },
        new uint[] { 0xFFB4DB58, 0xFF7FBB46, 0xFF55A042, 0xFF3C7F3D, 0xFF2A5E36, 0xFF1B422C },
        new uint[] { 0xFF8FD27A, 0xFF55BA68, 0xFF35A06A, 0xFF26805C, 0xFF1A5E4D, 0xFF11403A },
    };
    // the bark: lit, base, shade, deep (the root flare leans red)
    private static readonly uint[] Casca = { 0xFFC9794C, 0xFF9E5B38, 0xFF75412B, 0xFF4F2A1E };
    private static readonly uint Madeira = 0xFFE3BE7C, MadeiraSombra = 0xFFA87C46, Anel = 0xFF8A6A3E;

    private static readonly Dictionary<ulong, VolumeImagem> Camadas = new(), Bases = new(), Tocos = new(), Sombras = new();

    public static void Draw(CanvasItem c, ElementDef? def, in ElementPose p)
    {
        int hv = ElementArt.Hv(p.Variation);
        var (side, _) = VolumeKit.Luz(c);
        float by = -3;
        int extra = def == null ? 0 : Mathf.Clamp((int)(hv % 5 * def.LookF("trunk_extra", 0) / 4), 0, 15);
        float lean = def == null ? 0 : (hv / 7 % 3 - 1) * def.LookF("lean", 0);
        var st = p.State;
        // the pictures this state needs and are not baked yet are paid from the frame's quota; with the quota spent the pine shows the
        // other light's pictures if those are ready, else the plain drawing it had before, and draws again next frame
        int falta = Faltam(hv, extra, side, st);
        if (falta > 0 && !VolumeKit.Pagar(falta))
        {
            VolumeKit.Retomar(c);
            if (Faltam(hv, extra, -side, st) == 0) side = -side;
            else { FloraCodigo.Pinheiro(c, def, p); return; }
        }
        if (st == ElementState.Depleted) { Sombra(c, 2, 0, by, side); Toco(c, by, side); return; }
        // the contact shadow lies on the ground, under everything and never turns: it is its own picture, not part of the trunk's
        Sombras3(c, hv, by, side);
        if (st == ElementState.Falling)
        {
            Toco(c, by, side);
            // the tree turns about its foot, faster and faster, and the canopy hits the ground
            c.DrawSetTransform(new Vector2(0, by), p.FallSide * Mathf.Min(1, p.FallT * p.FallT) * 1.5f);
            Arvore(c, p, hv, 0, extra, lean, side, false);
            c.DrawSetTransform(Vector2.Zero);
            return;
        }
        Arvore(c, p, hv, by, extra, lean, side, true);
        if (p.Flash > 0) Impacto(c, p, hv, by);
        if (p.Progress > 0) Cortes(c, by, p.Progress, hv);
    }

    // the ground shadow of a standing (or falling) tree: its own oval and, for the group with a young one beside it, that one's
    private static void Sombras3(CanvasItem c, int hv, float by, int side)
    {
        Sombra(c, 0, 0, by, side);
        if (hv % 7 == 0) Sombra(c, 1, -14, by + 2, side);
    }

    private static void Arvore(CanvasItem c, in ElementPose p, int hv, float by, int extra, float lean, int side, bool inteira)
    {
        int tiers = 3 + hv % 3;
        if (hv % 7 == 0) Copas(c, p, -14, by + 2, 3, 0.7f, hv + 3, 0, 0, side, false);
        Copas(c, p, 0, by, tiers, 1f, hv, extra, lean, side, inteira);
    }

    // ---- what a state still needs baked (dictionary lookups only: no allocation, nothing baked), and the keys

    private static ulong KCamada(int hv, int i, int tiers, float scale, int side)
        => (ulong)(uint)hv | (ulong)i << 8 | (ulong)(side < 0 ? 0 : 1) << 12 | (ulong)(scale < 1 ? 1 : 0) << 13 | (ulong)tiers << 14;
    private static ulong KBase(int hv, int extra, int side, float scale)
        => (ulong)(uint)hv | (ulong)extra << 8 | (ulong)(side < 0 ? 0 : 1) << 12 | (ulong)(scale < 1 ? 1 : 0) << 13;
    private static ulong KLado(int side) => (ulong)(side < 0 ? 0 : 1);
    private static ulong KSombra(int kind, int side) => (ulong)kind << 1 | KLado(side);

    private static int Faltam(int hv, int extra, int side, ElementState st)
    {
        int n = 0;
        if (st == ElementState.Depleted) return (Tocos.ContainsKey(KLado(side)) ? 0 : 1) + (Sombras.ContainsKey(KSombra(2, side)) ? 0 : 1);
        if (st == ElementState.Falling && !Tocos.ContainsKey(KLado(side))) n++;
        if (!Sombras.ContainsKey(KSombra(0, side))) n++;
        int tiers = 3 + hv % 3;
        if (!Bases.ContainsKey(KBase(hv, extra, side, 1f))) n++;
        for (int i = 0; i < tiers; i++) if (!Camadas.ContainsKey(KCamada(hv, i, tiers, 1f, side))) n++;
        if (hv % 7 == 0)
        {
            if (!Sombras.ContainsKey(KSombra(1, side))) n++;
            if (!Bases.ContainsKey(KBase(hv + 3, 0, side, 0.7f))) n++;
            for (int i = 0; i < 3; i++) if (!Camadas.ContainsKey(KCamada(hv + 3, i, 3, 0.7f, side))) n++;
        }
        return n;
    }

    // the ground shadow, baked as a picture of its own (three kinds: the tree, the young one beside it, the stump)
    private static void Sombra(CanvasItem c, int kind, float x, float y, int side)
    {
        ulong key = KSombra(kind, side);
        if (!Sombras.TryGetValue(key, out var img))
        {
            var b = new PixelBuffer(36, 12, 18, 5);
            VolumeKit.Sombra(b, 0, 1, kind == 0 ? 11f : kind == 1 ? 8.25f : 8f, kind == 2 ? 2.6f : 3.2f, side);
            img = Sombras[key] = new VolumeImagem(b);
        }
        VolumeKit.Pintar(c, img, x, y);
    }

    // one crown: the foot (trunk, flare, roots) and its tiers, from the lowest up
    private static void Copas(CanvasItem c, in ElementPose p, float ox, float by, int tiers, float scale, int hv, int extra, float lean, int side, bool shake)
    {
        VolumeKit.Pintar(c, Base(hv, extra, side, scale), ox, by);
        float wind = Mathf.Clamp(p.Wind, -1.5f, 2.5f);
        for (int i = 0; i < tiers; i++)
        {
            int sway = Mathf.RoundToInt(Mathf.Sin(p.Time * 1.2f + hv) * 0.6f + wind * (i + 1) / tiers + lean * i);
            // a strike: the crown shivers, the upper tiers more (only while the flash lasts)
            int tremor = shake && p.Flash > 0 && i > 0 ? ((int)(p.Flash * 14) % 2 == 0 ? 1 : -1) * Mathf.Min(2, i) : 0;
            float top = Mathf.Round(by - extra - (24 + i * 11) * scale);
            VolumeKit.Pintar(c, Camada(hv, i, tiers, scale, side), ox + (i > 0 ? sway : 0) + tremor, top);
        }
    }

    private static VolumeImagem Camada(int hv, int i, int tiers, float scale, int side)
    {
        ulong key = KCamada(hv, i, tiers, scale, side);
        if (Camadas.TryGetValue(key, out var got)) return got;
        return Camadas[key] = new VolumeImagem(AssarCamada(hv, i, tiers, scale, side));
    }

    // a tier: the cone of the old drawing (15 rows, half width 17 − 3 i + hv%3), lit from the lit side, darker toward the rim
    private static PixelBuffer AssarCamada(int hv, int i, int tiers, float scale, int side)
    {
        int rows = Mathf.Max(6, (int)(15 * scale));
        float w = (17 - i * 3 + hv % 3) * scale;
        int half = Mathf.CeilToInt(w) + 5;
        var b = new PixelBuffer(half * 2 + 2, rows + 9, half + 1, 3);
        var ramp = Copa[hv / 3 % 3];
        bool above = i < tiers - 1; // a tier above throws its shadow on this one, just under its own base
        for (int r = 0; r <= rows; r++)
        {
            float rw = r == rows ? w : Mathf.Max(1.5f, w * (r + 1) / rows);
            int eL = Mathf.RoundToInt(rw) + Jag(r, i, hv, 0), eR = Mathf.RoundToInt(rw) + Jag(r, i, hv, 5);
            if (r == rows)
            {
                // the fringe under the base: needles hanging in a few places, in the deep tone
                for (int x = -eL + 2; x < eR - 2; x++)
                    if (VolumeKit.H(x, i, hv) % 3 == 0) b.Set(x, r, ramp[4]);
                continue;
            }
            float t = r / (float)rows;
            for (int x = -eL; x < eR; x++)
            {
                if (r == rows - 1 && (x + hv + i + 64) % 4 == 0) continue; // scalloped base
                float u = x < 0 ? x / (float)eL : x / (float)eR;
                float lit = side < 0 ? -u : u;                                  // 1 at the lit edge, −1 at the shaded one
                float v = 0.52f + 0.30f * lit - 0.34f * t * t;                   // lit upper-left needles, dark underside
                int dLit = side < 0 ? x + eL : eR - 1 - x, dDark = side < 0 ? eR - 1 - x : x + eL;
                if (dLit <= 1) v += 0.12f;                                      // the lit edge catches the sun
                if (dDark <= 1) v -= 0.14f;                                     // the far edge turns away
                if (above && r >= 4 && r < 11) v -= 0.38f * (1 - (r - 4) / 7f);  // the shadow of the tier above
                v += (VolumeKit.N(x >> 1, r, hv + i * 17) - 0.5f) * 0.26f;       // needle clusters
                int s = ((x * 3 - r * 2 + hv) % 11 + 11) % 11;
                if (s <= 1) v += 0.14f; else if (s == 5) v -= 0.10f;             // diagonal needle strokes
                b.Set(x, r, VolumeKit.Pick(ramp, v));
            }
        }
        b.Outline(Tinta);
        return b;
    }

    // the needle tips that stick out of the edge
    private static int Jag(int r, int i, int hv, int k)
        => r < 2 ? 0 : ((r + i * 2 + hv + k) % 3 == 0 ? 1 : 0) + ((r * 7 + hv * 3 + i + k) % 5 == 2 ? 1 : 0);

    private static VolumeImagem Base(int hv, int extra, int side, float scale)
    {
        ulong key = KBase(hv, extra, side, scale);
        if (Bases.TryGetValue(key, out var got)) return got;
        return Bases[key] = new VolumeImagem(AssarBase(hv, extra, side, scale));
    }

    // the foot: the trunk with a lit side, the reddish root flare and short roots on the ground
    private static PixelBuffer AssarBase(int hv, int extra, int side, float scale)
    {
        int tall = (int)((12 + extra) * scale) + 2;
        var b = new PixelBuffer(36, tall + 11, 18, tall + 2);
        int fw = scale < 1 ? 1 : 2;
        for (int y = -tall; y <= 0; y++)
        {
            int d = -y;
            int flare = d < 4 ? 3 - d : 0; // the flare opens near the ground
            for (int x = -fw - flare; x < fw + flare; x++)
            {
                float lit = side < 0 ? (-x - 0.5f) / (fw + flare) : (x + 0.5f) / (fw + flare);
                float v = 0.5f + 0.32f * lit + (VolumeKit.N(x, y >> 1, hv) - 0.5f) * 0.3f;
                uint col = VolumeKit.Pick(Casca, v);
                if (d < 4) col = Tone.Mix(col, 0xFFB04E30, 0.45f - d * 0.08f); // red at the root
                b.Set(x, y, col);
            }
        }
        // short roots on the ground, left and right
        for (int k = 0; k < 2; k++)
        {
            int ex = fw + 3;
            b.Set(-ex - k, 0, Casca[2]); b.Set(ex - 1 + k, 0, Casca[2]);
            b.Set(-ex - 1 - k, 1, Casca[3]); b.Set(ex + k, 1, Casca[3]);
        }
        b.Outline(Tinta); // the ground shadow is not baked in here: it is its own picture (Sombra), so it never turns with a falling trunk
        return b;
    }

    // the stump an axe leaves: cut top with its rings, lit side, flare, contact shadow
    private static void Toco(CanvasItem c, float by, int side)
    {
        ulong key = (ulong)(side < 0 ? 0 : 1);
        if (!Tocos.TryGetValue(key, out var img))
        {
            var b = new PixelBuffer(32, 22, 16, 16);
            for (int y = -6; y <= 0; y++)
            {
                int flare = y > -2 ? 1 : 0;
                for (int x = -4 - flare; x < 4 + flare; x++)
                {
                    float lit = side < 0 ? (-x - 0.5f) / 5 : (x + 0.5f) / 5;
                    float v = 0.48f + 0.30f * lit + (VolumeKit.N(x, y, 7) - 0.5f) * 0.3f;
                    b.Set(x, y, y > -2 ? Tone.Mix(VolumeKit.Pick(Casca, v), 0xFFB04E30, 0.4f) : VolumeKit.Pick(Casca, v));
                }
            }
            for (int y = -8; y <= -6; y++)                                   // the cut top
                for (int x = -4; x < 4; x++)
                {
                    float e = (x + 0.5f) * (x + 0.5f) / 20f + (y + 7f) * (y + 7f) / 1.7f;
                    if (e <= 1) b.Set(x, y, y == -8 ? Madeira : (side < 0 ? x < 0 : x >= 0) ? Madeira : MadeiraSombra);
                }
            b.Set(0, -7, Anel); b.Set(-1, -7, Anel); b.Set(-2, -6, Anel); b.Set(1, -8, Anel);
            b.Outline(Tinta); // no shadow in the picture: the stump's (Depleted) or the tree's (Falling) is drawn apart, one at a time
            img = Tocos[key] = new VolumeImagem(b);
        }
        VolumeKit.Pintar(c, img, 0, by);
    }

    // the axe's work, from Progress: wedges cut on the trunk, a crack up it near the end, chips on the ground (all small rectangles)
    private static void Cortes(CanvasItem c, float by, float progress, int hv)
    {
        int n = Mathf.CeilToInt(progress * 4);
        for (int i = 0; i < n; i++)
        {
            float y = by - 4 - i * 2;
            int dir = (i + hv) % 2 == 0 ? -1 : 1; // the cuts alternate the trunk's sides
            float x = dir < 0 ? -3 : 1;
            VolumeKit.Pixel(c, x, y, 0xFF2A140C, 1f, 3, 2);                // the notch
            VolumeKit.Pixel(c, x + (dir < 0 ? 1 : 0), y, Madeira, 1f, 2, 1); // the cut wood
            VolumeKit.Pixel(c, x + (dir < 0 ? 0 : 1), y + 1, MadeiraSombra, 1f, 2, 1);
        }
        if (progress > 0.6f) VolumeKit.Pixel(c, -1, by - 11, 0xFF1C0E08, 1f, 1, 8); // the trunk is close to giving
        for (int k = 0; k < n; k++)                                                  // chips on the ground
            VolumeKit.Pixel(c, (int)(VolumeKit.H(k, hv, 3) % 13) - 6, by + 1 + k % 2, k % 2 == 0 ? Madeira : MadeiraSombra, 1f, 2, 1);
    }

    // a strike's reaction while Flash lasts: the trunk blinks white, a few needles fall from the crown
    private static void Impacto(CanvasItem c, in ElementPose p, int hv, float by)
    {
        VolumeKit.Pixel(c, -3, by - 9, 0xFFFFFFFF, 0.5f * p.Flash, 6, 9);
        var ramp = Copa[hv / 3 % 3];
        float fall = (1 - p.Flash) * 12;
        for (int k = 0; k < 6; k++)
        {
            float x = (int)(VolumeKit.H(k, hv, 9) % 25) - 12, y = by - 22 - (int)(VolumeKit.H(k, hv, 4) % 24);
            VolumeKit.Pixel(c, x + (k % 2 == 0 ? 1 : -1) * (1 - p.Flash) * 2, y + fall * (0.6f + k * 0.1f), ramp[1 + k % 3], p.Flash, 1, 2);
        }
    }
}
