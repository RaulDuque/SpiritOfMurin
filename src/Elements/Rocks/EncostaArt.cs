using Godot;

namespace SpiritOfMurin.Elements;

/// <summary>
/// The look of the Encosta Cinzenta, the wolves' territory (T08f, element standard): a stony grey ground with sparse dry
/// grass, old bones (a skull and ribs bleached by the sun) and claw marks — three long scratches on a rock or a trunk at the
/// entrance. What identifies the territory: these signs, the rocks and pines of the slope (<c>habitats.encosta</c> in the
/// element files), and a trail of wolf prints going in.
/// <b>Where to change it:</b> the colours below; the ground in <see cref="Chao"/>; the bones in <see cref="Ossada"/>; the
/// scratches in <see cref="Garras"/>; how many of each: <c>plains_worldgen.json</c> → <c>wolf_den</c>.
/// </summary>
public static class EncostaArt
{
    /// <summary>The slope's ground: grey earth, its shade, the stones, the dry grass.</summary>
    public static readonly Color Terra = new("#4f5148"), Terra2 = new("#5a5c52"), Pedrinha = new("#7d7f76"), PedrinhaEscura = new("#34362f"), CapimSeco = new("#7a7650");
    /// <summary>The bones and their shade.</summary>
    public static readonly Color Osso = new("#e2dcc4"), OssoSombra = new("#a8a28a"), Contorno = new("#16140f");
    /// <summary>The claw marks: the bare cut and its dark edge.</summary>
    public static readonly Color Risco = new("#d9cfb2"), RiscoBorda = new("#2a241c");

    private static void R(CanvasItem c, float x, float y, float w, float h, Color col) => c.DrawRect(new Rect2(Mathf.Round(x), Mathf.Round(y), w, h), col);

    /// <summary>The slope's ground on one tile (<paramref name="edge"/> 1 at the rim: patches only, blending into the plain).</summary>
    public static void Chao(CanvasItem c, uint h, float X, float Y, int ts, float edge)
    {
        if (edge < 0.999f) R(c, X, Y, ts, ts, (h & 3) == 0 ? Terra2 : Terra);
        else for (int i = 0; i < 10; i++) { uint g = (h * 2654435761u) ^ (uint)i * 40503u; R(c, X + g % 29, Y + (g >> 8) % 29, 4, 3, Terra); }
        for (int i = 0; i < 5; i++)
        {
            uint g = (h >> (i * 3)) * 2246822519u + (uint)i * 77u;
            R(c, X + g % 29, Y + (g >> 9) % 29, 2 + g % 2, 2, (g & 4) == 0 ? Pedrinha : PedrinhaEscura);
        }
        if (h % 3 == 0) { R(c, X + h % 24 + 3, Y + (h >> 6) % 22 + 6, 1, 3, CapimSeco); R(c, X + h % 24 + 5, Y + (h >> 6) % 22 + 7, 1, 2, CapimSeco); }
    }

    /// <summary>Old bones on the ground: a small skull and a few ribs (<paramref name="v"/> turns them).</summary>
    public static void Ossada(CanvasItem c, int v)
    {
        bool flip = (v & 1) == 1;
        float s = flip ? -1 : 1;
        // the skull
        R(c, s * 2 - (flip ? 5 : 0), -5, 5, 4, Contorno); R(c, s * 2 - (flip ? 4 : -1), -4, 3, 2, Osso);
        R(c, s * 2 - (flip ? 3 : -1), -3, 1, 1, Contorno);
        R(c, s * 6 - (flip ? 3 : 0), -3, 3, 1, OssoSombra);
        // the ribs
        for (int i = 0; i < 3; i++) { R(c, -7 + i * 3, -2 + (i % 2), 1, 3, Osso); R(c, -7 + i * 3, 1 + (i % 2), 1, 1, OssoSombra); }
        R(c, -8, -2, 9, 1, OssoSombra);
    }

    /// <summary>Three long claw scratches on a rock or a trunk (drawn over its base, at its height).</summary>
    public static void Garras(CanvasItem c, int v)
    {
        float y0 = -14 - v % 4;
        for (int i = 0; i < 3; i++)
        {
            float x = -3 + i * 2;
            for (int k = 0; k < 6; k++) { R(c, x + k * 0.35f, y0 + k, 1, 1, Risco); R(c, x + 1 + k * 0.35f, y0 + k, 1, 1, RiscoBorda); }
        }
    }
}
