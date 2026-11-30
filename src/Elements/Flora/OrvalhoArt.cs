using Godot;
using SpiritOfMurin.Plains;

namespace SpiritOfMurin.Elements;

/// <summary>
/// The look of the Bosque do Orvalho (T08e, element standard): the lusher, cooler grass of its ground and the dew flowers —
/// small white, pale-blue and pink clusters whose drops catch the light (more in the morning). What identifies the grove:
/// the ancient tree at the entrance (an element: <c>plains_worldgen.json</c> → <c>grove.ancient_tree</c>), these flowers, the
/// grove's trees (<c>habitats.orvalho</c> in each tree file of <c>assets/data/elements/arvores</c>) and the open pasture.
/// <b>Where to change it:</b> the colours below; the clusters in <see cref="Flores"/>; the ground in <see cref="Chao"/>;
/// how many flowers and trees: <c>plains_worldgen.json</c> → <c>grove</c>.
/// </summary>
public static class OrvalhoArt
{
    /// <summary>The grove's grass, its second shade, its tufts, its dark tufts.</summary>
    public static readonly Color Relva = new("#4f6a42"), Relva2 = new("#557249"), Tufo = new("#6f8a56"), TufoEscuro = new("#3c5236");
    /// <summary>The flowers: white, pale blue, pink; their stems; the dew's glint.</summary>
    public static readonly Color FlorBranca = new("#eef0e6"), FlorAzul = new("#a9c8e8"), FlorRosa = new("#e8b4c4"), Haste = new("#3f5a34"), Orvalho = new("#e8fbff");

    private static void R(CanvasItem c, float x, float y, float w, float h, Color col) => c.DrawRect(new Rect2(Mathf.Round(x), Mathf.Round(y), w, h), col);

    /// <summary>The grove's ground on one tile (<paramref name="edge"/> 0 … 1: how near the grove's rim, where it blends into the plain).</summary>
    public static void Chao(CanvasItem c, uint h, float X, float Y, int ts, float edge)
    {
        if (edge < 0.999f) R(c, X, Y, ts, ts, (h & 3) == 0 ? Relva2 : Relva);
        else
            for (int i = 0; i < 12; i++) { uint g = (h * 2654435761u) ^ (uint)i * 40503u; R(c, X + g % 30, Y + (g >> 8) % 30, 3, 2, Relva); } // the rim: patches only
        for (int i = 0; i < 4; i++)
        {
            uint g = (h >> (i * 3)) * 2246822519u + (uint)i;
            float gx = X + 2 + g % 26, gy = Y + (g >> 9) % 28;
            R(c, gx, gy, 1, 3, Tufo); R(c, gx + 2, gy + 1, 1, 2, TufoEscuro);
        }
        if (h % 7 == 0) R(c, X + h % 25 + 3, Y + (h >> 5) % 24 + 4, 1, 1, FlorBranca);
    }

    /// <summary>A cluster of dew flowers (<paramref name="v"/>: its seeded variation; <paramref name="t"/>: seconds; <paramref name="morning"/>: 0 … 1, the dew's glint).</summary>
    public static void Flores(CanvasItem c, int v, float t, float morning)
    {
        uint h = PlainsGenerator.Hash(v, 3, 7, 940);
        int n = 3 + (int)(h % 3);
        for (int i = 0; i < n; i++)
        {
            uint g = PlainsGenerator.Hash(v, i, 0, 941);
            float x = (int)(g % 13) - 6, y = (int)((g >> 6) % 7) - 3;
            Color petal = ((g >> 12) % 3) switch { 0 => FlorBranca, 1 => FlorAzul, _ => FlorRosa };
            R(c, x, y - 2, 1, 3, Haste);
            R(c, x - 1, y - 3, 3, 1, petal); R(c, x, y - 4, 1, 3, petal);
            R(c, x, y - 3, 1, 1, new Color("#f6e27a"));
            // the dew: a drop that glints now and then
            float glint = Mathf.Max(0, Mathf.Sin(t * 1.3f + i * 2.1f + v));
            if (glint > 0.85f) R(c, x + 1, y - 4, 1, 1, new Color(Orvalho, (0.4f + 0.6f * morning) * (glint - 0.85f) / 0.15f));
        }
    }
}
