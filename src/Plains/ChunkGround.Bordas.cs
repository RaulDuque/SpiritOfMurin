using Godot;

namespace SpiritOfMurin.Plains;

public partial class ChunkGround
{
    private static int Rank(TileKind k) => k switch
    {
        TileKind.Water or TileKind.Ford => 0,
        TileKind.Bank => 1,
        TileKind.Mud => 2,
        TileKind.BushGrass => 3,
        _ => 4
    };

    private static Color BaseOf(TileKind k) => k switch
    {
        TileKind.Water => Deep,
        TileKind.Ford => Shallow,
        TileKind.Bank => Sand,
        TileKind.Mud => Mud,
        TileKind.BushGrass => BushGround,
        _ => GrassBase
    };

    public int FringePixels { get; private set; }
    public int CornerPixels { get; private set; }
    private int _fringeCount, _cornerCount; // counted while painting; the totals above are set when a whole drawing is done

    private void Fringe(TileKind k, int tx, int ty, float X, float Y, int ts)
    {
        int rk = Rank(k);
        int worldX = tx * ts;
        int worldY = ty * ts;
        bool hereIsWater = k is TileKind.Water or TileKind.Ford;
        bool bluff = k == TileKind.Bank && Gen.OnSteepCreekBank(tx, ty);

        bool hasDiff = false;
        TileKind dominantGrass = TileKind.Grass;
        TileKind dominantGround = k;
        for (int oy = -1; oy <= 1; oy++)
            for (int ox = -1; ox <= 1; ox++)
            {
                if (ox == 0 && oy == 0) continue;
                var nk = T(tx + ox, ty + oy);
                if (nk != k) hasDiff = true;
                if (nk is TileKind.Grass or TileKind.BushGrass) dominantGrass = nk;
                if (nk is TileKind.Bank or TileKind.Mud) dominantGround = nk;
            }

        if (!hasDiff) return;

        if (bluff)
        {
            bool west = Gen.CreekOffsetAt(tx, ty) < 0;
            var soilFace = new Color("#594334");
            for (int i = 0; i < ts; i += 2)
            {
                float wave = WorldNoise(worldX, worldY + i, 24, 1842);
                int width = 2 + Mathf.RoundToInt(wave * 3);
                float foot = west ? X + ts - 4 : X + 2;
                float top = west ? foot - width : foot + 1;
                R(top, Y + i, width, 2, soilFace.Lerp(Sand2, 0.35f));
            }
        }

        for (int py = 0; py < ts; py += 2)
            for (int px = 0; px < ts; px += 2)
            {
                float wx = worldX + px + 1f;
                float wy = worldY + py + 1f;

                float gx = wx / ts - 0.5f;
                float gy = wy / ts - 0.5f;

                float warpX = (FractalNoise(wx, wy, 64, 961) - 0.5f) * 0.42f;
                float warpY = (FractalNoise(wx + 137f, wy + 293f, 64, 962) - 0.5f) * 0.42f;
                float sx = gx + warpX;
                float sy = gy + warpY;

                int x0 = Mathf.FloorToInt(sx);
                int y0 = Mathf.FloorToInt(sy);
                float fx = sx - x0;
                float fy = sy - y0;
                fx = fx * fx * (3f - 2f * fx);
                fy = fy * fy * (3f - 2f * fy);

                // 1) Campo contínuo Água (-1) <-> Terra (+1)
                float w00 = IsWater(x0, y0) ? -1f : 1f;
                float w10 = IsWater(x0 + 1, y0) ? -1f : 1f;
                float w01 = IsWater(x0, y0 + 1) ? -1f : 1f;
                float w11 = IsWater(x0 + 1, y0 + 1) ? -1f : 1f;
                float waterField = Mathf.Lerp(Mathf.Lerp(w00, w10, fx), Mathf.Lerp(w01, w11, fx), fy);

                // 2) Campo contínuo Terra/Areia/Lama (-1) <-> Grama/Relva (+1)
                float g00 = IsGrassLike(T(x0, y0)) ? 1f : -1f;
                float g10 = IsGrassLike(T(x0 + 1, y0)) ? 1f : -1f;
                float g01 = IsGrassLike(T(x0, y0 + 1)) ? 1f : -1f;
                float g11 = IsGrassLike(T(x0 + 1, y0 + 1)) ? 1f : -1f;
                float grassField = Mathf.Lerp(Mathf.Lerp(g00, g10, fx), Mathf.Lerp(g01, g11, fx), fy);

                // 3) Campo contínuo Lama (-1) <-> Areia/Terra (+1)
                float m00 = T(x0, y0) == TileKind.Mud ? -1f : 1f;
                float m10 = T(x0 + 1, y0) == TileKind.Mud ? -1f : 1f;
                float m01 = T(x0, y0 + 1) == TileKind.Mud ? -1f : 1f;
                float m11 = T(x0 + 1, y0 + 1) == TileKind.Mud ? -1f : 1f;
                float mudField = Mathf.Lerp(Mathf.Lerp(m00, m10, fx), Mathf.Lerp(m01, m11, fx), fy);

                int bx = (int)(wx / 2f), by = (int)(wy / 2f);
                float dither = (Bayer2[bx & 1, by & 1] - 0.375f) * 0.14f;

                if (Mathf.Abs(waterField) < 0.58f && (hereIsWater || k is TileKind.Bank or TileKind.Mud))
                {
                    float t = Mathf.Clamp((0.58f - (waterField + dither)) / 1.16f, 0f, 1f);
                    R(X + px, Y + py, 2, 2, SampleTerraAguaContínua(t));
                    _fringeCount++;
                }
                else if (Mathf.Abs(grassField) < 0.58f && rk >= 1)
                {
                    float t = Mathf.Clamp((0.58f - (grassField + dither)) / 1.16f, 0f, 1f);
                    R(X + px, Y + py, 2, 2, SampleGramaTerraContinua(dominantGround, dominantGrass, t));
                    _cornerCount++;
                }
                else if (Mathf.Abs(mudField) < 0.65f && k is TileKind.Bank or TileKind.Mud)
                {
                    // t = 0 na lama -> t = 1 na areia (dissolve totalmente o degrau quadrado Mud <-> Bank)
                    float t = Mathf.Clamp(((mudField + dither) + 0.65f) / 1.30f, 0f, 1f);
                    R(X + px, Y + py, 2, 2, SampleLamaAreiaContinua(t));
                    _cornerCount++;
                }
            }
    }

    private Color SampleTerraAguaContínua(float t)
    {
        if (t < 0.25f) return Sand.Lerp(Sand2, t / 0.25f);
        if (t < 0.50f) return Sand2.Lerp(SandWet, (t - 0.25f) / 0.25f);
        if (t < 0.75f) return SandWet.Lerp(Shallow, (t - 0.50f) / 0.25f);
        return Shallow.Lerp(Water, (t - 0.75f) / 0.25f * 0.55f);
    }

    private Color SampleGramaTerraContinua(TileKind terra, TileKind grama, float t)
    {
        Color grassOuter = grama == TileKind.BushGrass ? BushGround : GrassCool;
        Color grassDark = GrassCoolDark;
        Color groundBase = BaseOf(terra);

        if (t < 0.38f) return grassOuter;
        if (t < 0.72f) return grassDark;
        return grassDark.Lerp(groundBase, (t - 0.72f) / 0.28f);
    }

    private Color SampleLamaAreiaContinua(float t)
    {
        // Lama -> Lama Úmida -> Areia Molhada -> Areia Média -> Areia Seca
        if (t < 0.28f) return Mud.Lerp(MudWet, t / 0.28f);
        if (t < 0.55f) return MudWet.Lerp(SandWet, (t - 0.28f) / 0.27f);
        if (t < 0.80f) return SandWet.Lerp(Sand2, (t - 0.55f) / 0.25f);
        return Sand2.Lerp(Sand, (t - 0.80f) / 0.20f);
    }

    private static bool IsGrassLike(TileKind k) => k is TileKind.Grass or TileKind.BushGrass;

    private bool IsWater(int tx, int ty) { var k = T(tx, ty); return k is TileKind.Water or TileKind.Ford; }
}