using Godot;

namespace SpiritOfMurin.Plains;

public partial class ChunkGround
{
    private void DrawGrassTile(TileKind k, int tx, int ty, float X, float Y, int ts)
    {
        uint h = PlainsGenerator.Hash(Gen.Seed, tx, ty, 900);
        int worldX = tx * ts, worldY = ty * ts;
        if (Gen.InDen(tx, ty))
        {
            float denEdge = Mathf.Clamp((Gen.Settings.WolfDen.Radius - Gen.DenDistance(tx, ty)) / 1.5f, 0f, 1f);
            R(X, Y, ts, ts, GrassWarm.Lerp(GrassBase, denEdge));
            SpiritOfMurin.Elements.EncostaArt.Chao(this, h, X, Y, ts, Gen.DenDistance(tx, ty) > Gen.Settings.WolfDen.Radius - 1 ? 1 : 0);
            return;
        }
        if (Gen.InGrove(tx, ty))
        {
            float groveEdge = Mathf.Clamp((Gen.Settings.Grove.Radius - Gen.GroveDistance(tx, ty)) / 1.5f, 0f, 1f);
            R(X, Y, ts, ts, GrassCool.Lerp(GrassBase, groveEdge));
            SpiritOfMurin.Elements.OrvalhoArt.Chao(this, h, X, Y, ts, Gen.GroveDistance(tx, ty) > Gen.Settings.Grove.Radius - 1 ? 1 : 0);
            return;
        }

        float moisture = ComputeTileMoisture(tx, ty);
        float shade = ComputeTileShade(tx, ty);
        bool inVillage = Gen.Village != null && Gen.Village.Fence.Grow(2).HasPoint(new Vector2I(tx, ty));

        // Degradê contínuo de cor para cor em células de 4x4 px
        const int step = 4;
        for (int sy = 0; sy < ts; sy += step)
            for (int sx = 0; sx < ts; sx += step)
            {
                float wx = worldX + sx + 2;
                float wy = worldY + sy + 2;

                float solar = FractalNoise(wx, wy, 112, 910);
                float micro = FractalNoise(wx, wy, 36, 912);

                // Índice térmico contínuo [0.0 .. 1.0]:
                // 0.0 = sombra/frio -> 0.5 = campina -> 1.0 = sol seco/desgaste
                float temp = 0.24f
                           + solar * 0.48f
                           + micro * 0.20f
                           - moisture * 0.34f
                           - shade * 0.26f
                           + (inVillage ? 0.14f : 0f);

                Color col = SampleGrassGradient(temp, (worldX + sx) / step, (worldY + sy) / step, inVillage && moisture < 0.2f);
                R(X + sx, Y + sy, step, step, col);
            }

        Tufts(tx, ty, X, Y, moisture > 0.3f ? 4 : 3, moisture > 0.35f);

        if (h % (moisture > 0.3f ? 9 : 14) == 0)
        {
            float fx = X + 4 + (h % 24);
            float fy = Y + 4 + ((h >> 6) % 24);
            Color bloom = moisture > 0.4f && (h % 3) == 0
                ? BloomBlue
                : (h & 1) == 0 ? BloomWhite : BloomYellow;
            R(fx, fy, 2, 2, bloom);
            R(fx, fy + 2, 1, 1, TuftDark);
        }
        return;
    }

    private static Color SampleGrassGradient(float t, int bx, int by, bool allowWear)
    {
        // Micro-dither ordenado para suavizar a transição entre tons vizinhos
        float dither = (Bayer2[bx & 1, by & 1] - 0.375f) * 0.045f;
        t = Mathf.Clamp(t + dither, 0f, 1f);

        // Quantiza em 16 níveis contínuos para manter o grão de pixel art sem bandas duras
        t = Mathf.Round(t * 16f) / 16f;

        if (t < 0.18f)
            return GrassShade.Lerp(GrassCoolDark, t / 0.18f);
        if (t < 0.34f)
            return GrassCoolDark.Lerp(GrassCool, (t - 0.18f) / 0.16f);
        if (t < 0.52f)
            return GrassCool.Lerp(GrassBase, (t - 0.34f) / 0.18f);
        if (t < 0.72f)
            return GrassBase.Lerp(GrassWarm, (t - 0.52f) / 0.20f);
        if (t < 0.90f || !allowWear)
            return GrassWarm.Lerp(GrassDry, Mathf.Clamp((t - 0.72f) / 0.18f, 0f, 1f));

        return GrassDry.Lerp(SoilWear, (t - 0.90f) / 0.10f);
    }

    private float ComputeTileMoisture(int tx, int ty)
    {
        float moisture = 0f;
        for (int dy = -3; dy <= 3; dy++)
            for (int dx = -3; dx <= 3; dx++)
            {
                if (dx == 0 && dy == 0) continue;
                var nk = Gen.TileAt(tx + dx, ty + dy);
                float weight = nk switch
                {
                    TileKind.Water or TileKind.Ford => 1.0f,
                    TileKind.Bank => 0.65f,
                    TileKind.Mud => 0.80f,
                    TileKind.BushGrass => 0.25f,
                    _ => 0f
                };
                if (weight <= 0f) continue;

                float dist = Mathf.Sqrt(dx * dx + dy * dy);
                float contribution = weight * Mathf.Clamp(1f - (dist - 1f) / 3.2f, 0f, 1f);
                if (contribution > moisture) moisture = contribution;
            }
        return moisture;
    }

    private float ComputeTileShade(int tx, int ty)
    {
        int bushCount = 0;
        for (int dy = -2; dy <= 2; dy++)
            for (int dx = -2; dx <= 2; dx++)
                if (Gen.TileAt(tx + dx, ty + dy) == TileKind.BushGrass)
                    bushCount++;
        return Mathf.Clamp(bushCount / 14f, 0f, 1f);
    }

    private void Tufts(int tx, int ty, float X, float Y, int count, bool coolBiome)
    {
        for (int i = 0; i < count; i++)
        {
            uint g = PlainsGenerator.Hash(Gen.Seed, tx * 3 + i, ty * 7, 903);
            float gx = X + 2 + (g % 27);
            float gy = Y + 2 + ((g >> 8) % 27);

            Color blade = coolBiome ? TuftCool : Tuft;
            R(gx - 1, gy + 2, 3, 1, TuftDark);
            R(gx, gy - 1, 1, 3, TuftLight);
            R(gx + 2, gy, 1, 2, blade);
            if ((g & 1) == 0)
                R(gx - 2, gy, 1, 2, blade);
        }
    }
}