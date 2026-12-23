using System.Collections.Generic;
using Godot;
using SpiritOfMurin.Characters.Visual;

namespace SpiritOfMurin.Elements;

/// <summary>
/// The bush (arbusto): a PNG sprite (<c>assets/art/natureza/arbustos</c>, no painted shadow: the ground shadow is
/// <c>PlainsShadows</c>'), plain, with red berries or with small flowers by the variation. It sways with the wind and,
/// when a body (the swordsman, a rabbit, a boar) goes through it, it <b>leans</b> toward where the body goes and squashes
/// a little, then springs back (pedido 14, delivery 5): simple transforms of the sprite about its foot. The bend comes in
/// <see cref="ElementPose.Bend"/> (worked out by <see cref="WorldElement"/> from the bodies nearby).
/// <b>Where to change it:</b> which sprite in <see cref="Lisos"/>, how far it leans in <see cref="PartScale"/>.
/// Style "Código" (F4 + Shift): the volume drawing of <see cref="ArbustoVolume"/> (amostra de volume, 2026-12-12), in this same file.
/// Data: <c>assets/data/elements/arbustos/arbusto.json</c> (<c>contact_radius</c>).
/// </summary>
public sealed class ArbustoArt : ElementArt
{
    /// <summary>Leaf greens: dark, mid, light; berry; flower.</summary>
    public static readonly Color[] Leaf = { new("#2f4a2c"), new("#456a3a"), new("#5f8a4a"), new("#7a3a32"), new("#efe4c8") };
    /// <summary>How much the bush widens per px of bend.</summary>
    public const float PartScale = 0.8f;

    /// <summary>The sprites (folder <c>arbustos</c>): plain, with berries (red flowers), with small flowers (blue, pink).</summary>
    private static readonly string[] Lisos = { "bush_simple1_1", "bush_simple2_1", "bush_simple1_2", "bush_simple2_2" };
    private static readonly string[] Bagas = { "bush_red_flowers2", "bush_orange_flowers2" };
    /// <remarks>Sprint 3 (A, curadoria): the pink flowers are out of the plain's style; the coloured bushes are a rare accent (about 1 in 12 each); the flower bush keeps only the 32 px sprite, the size of the plain and berry bushes.</remarks>
    private static readonly string[] Flores = { "bush_blue_flowers2" };

    /// <inheritdoc />
    public override void Draw(CanvasItem c, ElementDef? def, in ElementPose p)
    {
        if (EstiloNatureza.Codigo) { ArbustoVolume.Draw(c, p); return; } // style "Código": the bush with volume (baked once, drawn as pictures)
        int hv = Hv(p.Variation);
        string[] grupo = hv % 12 == 0 ? Bagas : hv % 12 == 5 ? Flores : Lisos;
        var sprite = NaturezaRaster.Obter("arbustos", grupo[hv / 5 % grupo.Length]);
        if (sprite == null) { NaturezaRaster.Reserva(c, -2, 22, 18); return; }
        int sway = Mathf.RoundToInt(Mathf.Sin(p.Time * 1.1f + hv) * 0.6f + Mathf.Clamp(p.Wind, -1, 1.5f));
        // a passing body: the leaves lean along its way and the bush squashes and widens a little
        float lean = Mathf.Clamp(p.Bend.X, -6, 6), len = p.Bend.Length();
        float dip = Mathf.Clamp(len * 0.4f, 0, 3), part = Mathf.Clamp(len * PartScale, 0, 4);
        float top = Mathf.Round(lean * 0.8f) + sway; // px the top moves sideways
        NaturezaRaster.Desenhar(c, sprite, 0, -2, top / sprite.A, 1 + part * 0.04f, 1 - dip * 0.04f);
    }
}

/// <summary>
/// The bush with volume, in the "Código" style: the three lobes of the old drawing (same places and radii: (−6, −9, 7), (6, −9, 7),
/// (0, −14, 8)), each now a lit sphere of leaves: one light from the upper left (the sun's side in the game), five graded greens,
/// leaf clumps with a bright upper-left leaf and a shaded lower-right one (the dotted look), a darker underside, and a contact
/// shadow under the whole. Each lobe is baked once per variation into a texture; a frame draws the shadow and three pictures,
/// moved by the wind and by <see cref="ElementPose.Bend"/> exactly as the old drawing moved its lobes (the lean, the squash, the
/// side lobes parting). Contact: while it bends, a few lit leaves flick up along the bend. No collision, no redraw of its own.
/// </summary>
internal static class ArbustoVolume
{
    private static readonly uint Tinta = 0xFF10301F;
    // leaf tones, lit to deep; three hues by the variation
    private static readonly uint[][] Folha =
    {
        new uint[] { 0xFFB9E56F, 0xFF8CD05A, 0xFF62B24B, 0xFF46913F, 0xFF2F6E3A, 0xFF1F4A30 },
        new uint[] { 0xFFC4E566, 0xFF9AD150, 0xFF71B343, 0xFF55933C, 0xFF3C7036, 0xFF294C2B },
        new uint[] { 0xFFA2E285, 0xFF74CB6E, 0xFF4BAE5A, 0xFF35905A, 0xFF25704F, 0xFF184B3E },
    };
    private static readonly (int X, int Y, int R)[] Lobos = { (-6, -9, 7), (6, -9, 7), (0, -14, 8) };
    private static readonly int[] Ordem = { 2, 0, 1 };
    private static readonly (int X, int Y)[] Flores = { (-5, -12), (2, -16), (6, -8) };
    private static readonly Dictionary<ulong, VolumeImagem> Imagens = new(), Sombras = new();

    public static void Draw(CanvasItem c, in ElementPose p)
    {
        int hv = ElementArt.Hv(p.Variation);
        var (side, _) = VolumeKit.Luz(c);
        // the pictures not baked yet (the shadow and three lobes) are paid from the frame's quota; with it spent the bush shows the
        // other light's pictures if those are ready, else the plain drawing it had before, and draws again next frame
        int falta = Faltam(hv, side);
        if (falta > 0 && !VolumeKit.Pagar(falta))
        {
            VolumeKit.Retomar(c);
            if (Faltam(hv, -side) == 0) side = -side;
            else { FloraCodigo.Arbusto(c, null, p); return; }
        }
        int sway = Mathf.RoundToInt(Mathf.Sin(p.Time * 1.1f + hv) * 0.6f + Mathf.Clamp(p.Wind, -1, 1.5f));
        // a passing body: every lobe leans along its way, the side lobes part around it (as the old drawing did)
        float len = p.Bend.Length();
        float lean = Mathf.Clamp(p.Bend.X, -6, 6), dip = Mathf.Clamp(len * 0.4f, 0, 3), part = Mathf.Clamp(len * ArbustoArt.PartScale, 0, 4);
        VolumeKit.Pintar(c, Sombra(side), 0, 0);
        foreach (int i in Ordem) // the top lobe behind, the two lower ones in front of it
        {
            var (lx, ly, _) = Lobos[i];
            int profile = hv % 5;
            if (i == 2) { lx += profile == 2 ? 3 : -1; ly += profile == 0 ? 4 : profile == 1 ? -3 : 0; }
            else { lx += (i==0?-1:1)*(profile==0?3:profile==1?-2:0); ly -= (hv+i*3)%4; }
            float push = i == 0 ? -part : i == 1 ? part : 0;
            float x = lx + (i == 2 ? hv % 7 - 3 : 0) + push + Mathf.Round(lean * (i == 2 ? 1f : 0.6f)) + (i == 2 ? sway : 0), y = ly - (hv >> (i * 2) & 3) + (i == 2 ? dip : dip * 0.5f);
            VolumeKit.Pintar(c, Lobo(hv, i, side), x, y);
        }
        FloraCodigo.Ramos(c,hv,lean,dip,part);
        float bx = Mathf.Round(lean * 0.6f);
        if (hv % 3 == 0) { Baga(c, -3 + bx, -10, side); Baga(c, 4 + bx, -13, side); }
        else if (hv % 4 == 1)
        {
            foreach (var (fx, fy) in Flores)
            {
                VolumeKit.Pixel(c, fx + bx, fy, 0xFFEFE4C8, 1f);
                VolumeKit.Pixel(c, fx + bx + (side < 0 ? 1 : -1), fy + 1, 0xFFC9B58A, 1f);
            }
        }
        // contact: a few lit leaves flick up along the bend (only while it bends; the bush is redrawn then anyway)
        if (len > 0.4f)
        {
            float a = Mathf.Clamp(len / 3f, 0, 1);
            var ramp = Folha[hv / 3 % 3];
            for (int k = 0; k < 4; k++)
            {
                float x = (int)(VolumeKit.H(k, hv, 5) % 17) - 8 + p.Bend.X * 0.8f, y = -21 - (int)(VolumeKit.H(k, hv, 6) % 5) + Mathf.Min(0, p.Bend.Y) * 0.5f;
                VolumeKit.Pixel(c, x, y, ramp[k % 2], a, 2, 1);
            }
        }
    }

    // a berry: dark red, with a lit pixel on the light's side and a shaded one opposite
    private static void Baga(CanvasItem c, float x, float y, int side)
    {
        VolumeKit.Pixel(c, x, y, 0xFF7A3A32, 1f, 2, 2);
        VolumeKit.Pixel(c, x + (side < 0 ? 0 : 1), y, 0xFFD2685A, 1f);
        VolumeKit.Pixel(c, x + (side < 0 ? 1 : 0), y + 1, 0xFF4A1F1C, 1f);
    }

    private static ulong KLobo(int hv, int idx, int side) => (ulong)(uint)hv | (ulong)idx << 8 | (ulong)(side < 0 ? 0 : 1) << 10;

    /// <summary>How many of the bush's four pictures (the shadow, three lobes) are not baked yet (lookups only).</summary>
    private static int Faltam(int hv, int side)
    {
        int n = Sombras.ContainsKey((ulong)(side < 0 ? 0 : 1)) ? 0 : 1;
        for (int i = 0; i < 3; i++) if (!Imagens.ContainsKey(KLobo(hv, i, side))) n++;
        return n;
    }

    private static VolumeImagem Sombra(int side)
    {
        ulong key = (ulong)(side < 0 ? 0 : 1);
        if (Sombras.TryGetValue(key, out var got)) return got;
        var b = new PixelBuffer(44, 14, 22, 7);
        VolumeKit.Sombra(b, 0, -1, 15, 3.6f, side);
        return Sombras[key] = new VolumeImagem(b);
    }

    private static VolumeImagem Lobo(int hv, int idx, int side)
    {
        ulong key = KLobo(hv, idx, side);
        if (Imagens.TryGetValue(key, out var got)) return got;
        return Imagens[key] = new VolumeImagem(Assar(hv, idx, side));
    }

    // one lobe: a sphere of leaves lit from the upper left, leaf clumps, a lighter bumpy edge and the ink ring
    private static PixelBuffer Assar(int hv, int idx, int side)
    {
        int r = Lobos[idx].R + (hv+idx*5)%3-1, size = r * 2 + 6;
        var b = new PixelBuffer(size, size, size / 2, size / 2);
        var ramp = Folha[(hv / 3 + (idx==2 && hv%2==0?1:0)) % 3];
        float lx = side * 0.5f, ly = -0.62f, lz = 0.6f;
        for (int y = -r - 1; y <= r; y++)
            for (int x = -r - 1; x <= r; x++)
            {
                float fx = (x + .5f)*(hv%5==1?1.22f:1), fy = (y + .5f)*(hv%5==0?1.32f:1), d = Mathf.Sqrt(fx * fx + fy * fy);
                int bin = (int)((Mathf.Atan2(fy, fx) + Mathf.Pi) * 3f);
                float edge = r + (VolumeKit.N(bin, idx, hv) - 0.5f) * 3.2f + (VolumeKit.N(x, y, hv) - 0.5f) * 1.1f; // a leafy, uneven rim
                if (d > edge) continue;
                float nx = fx / edge, ny = fy / edge, nz = Mathf.Sqrt(Mathf.Max(0.05f, 1 - nx * nx - ny * ny));
                float v = 0.10f + 0.95f * Mathf.Max(0, nx * lx + ny * ly + nz * lz);   // the sphere's light: bright upper-left, deep underside
                int yy = y + 60, xx = x + 60 + (yy / 3 % 2);                           // clumps of leaves, rows staggered
                int cx = xx % 3, cy = yy % 3;
                float h = VolumeKit.N(xx / 3, yy / 3, hv + idx * 7);
                if (h > 0.45f)
                {
                    if (cx == 0 && cy == 0) v += 0.20f;            // a bright leaf on the light's side
                    else if (cx == 2 && cy == 2) v -= 0.18f;       // its shade
                    else if (cx == 1 && cy == 1) v += 0.05f;
                }
                v += (h - 0.5f) * 0.12f;
                b.Set(x, y, VolumeKit.Pick(ramp, v));
            }
        // Brotos assimétricos quebram a linha das três massas sem separar as flores da moita.
        for (int j = 0; j < 3; j++)
        {
            int x = (int)(VolumeKit.H(idx, j, hv) % 9) - 4;
            int y = -r + Mathf.Abs(x) / 2;
            int s = (hv + j) % 2 == 0 ? 1 : -1;
            b.Rect(x, y - 1, 1, 4, ramp[3]);
            b.Rect(x + s, y - 1, 1, 2, ramp[1]);
            b.Set(x + s * 2, y - 2, ramp[0]);
        }
        b.Outline(Tinta);
        return b;
    }
}
