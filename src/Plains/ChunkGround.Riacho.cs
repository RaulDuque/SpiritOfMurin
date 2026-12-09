using Godot;

namespace SpiritOfMurin.Plains;

public partial class ChunkGround
{
    private void DrawWaterTile(TileKind k, int tx, int ty, float X, float Y, int ts)
    {
        uint h = PlainsGenerator.Hash(Gen.Seed, tx, ty, 900);
        int worldX = tx * ts, worldY = ty * ts;
        bool ford = k == TileKind.Ford;
        bool inCreek = Gen.InCreekChannel(tx, ty);
        bool crossing = inCreek && Gen.IsFordRow(ty);
        bool rocky = inCreek && Gen.HasCreekRock(tx, ty);
        var reach = inCreek ? Gen.CreekReachAt(ty) : default;
        bool cais = inCreek && HasCaisShoreDetail(tx, ty);
        var banks = ShoreNeighbors(tx, ty, ts, water: false);
        R(X, Y, ts, ts, ford ? Shallow : Deep);

        bool fordN1 = Gen.TileAt(tx, ty - 1) == TileKind.Ford;
        bool fordS1 = Gen.TileAt(tx, ty + 1) == TileKind.Ford;
        bool fordN2 = Gen.TileAt(tx, ty - 2) == TileKind.Ford;
        bool fordS2 = Gen.TileAt(tx, ty + 2) == TileKind.Ford;

        const int step = 4;
        for (int sy = 0; sy < ts; sy += step)
            for (int sx = 0; sx < ts; sx += step)
            {
                float px = sx + 2f;
                float py = sy + 2f;
                float wx = worldX + px;
                float wy = worldY + py;

                // Distância contínua em pixels até terra seca (raio de 2 tiles para degradê sem costura)
                float shoreDist = DistanceToShorePx(banks, px, py, ts);
                float n = FractalNoise(wx, wy, 56, 920);
                float wobble = (WorldNoise(wx, wy, 26, 923) - 0.5f) * 14f;

                if (ford)
                {
                    float edgeDeepen = 0f;
                    if (!fordN1 && py + wobble < 16f)
                        edgeDeepen = Mathf.Max(edgeDeepen, 1f - Mathf.Clamp((py + wobble) / 16f, 0f, 1f));
                    if (!fordS1 && (ts - py) + wobble < 16f)
                        edgeDeepen = Mathf.Max(edgeDeepen, 1f - Mathf.Clamp(((ts - py) + wobble) / 16f, 0f, 1f));

                    Color fCol = Water.Lerp(Shallow, 0.52f + n * 0.48f);
                    if (rocky) fCol = fCol.Lerp(WaterHi, 0.12f);
                    if (edgeDeepen > 0f)
                        fCol = fCol.Lerp(Deep, edgeDeepen * 0.48f);

                    if (cais)
                        fCol = CaisWaterTone(fCol, wx, wy, shoreDist, reach, shallow: true);
                    R(X + sx, Y + sy, step, step, fCol);
                    continue;
                }

                // Canal profundo -> leito médio
                Color wCol = n < 0.42f
                    ? DeepDark.Lerp(Deep, n / 0.42f)
                    : Deep.Lerp(Water, (n - 0.42f) / 0.58f);

                if (inCreek && reach.Pool > 0)
                {
                    float deepCore = Mathf.Clamp(shoreDist / (ts * 1.35f), 0f, 1f);
                    wCol = wCol.Lerp(DeepDark, reach.Pool * deepCore * 0.64f);
                }

                // Degradê suave de profundidade até a margem rasa (até 24 px da borda)
                float effectiveShore = shoreDist + wobble * 0.55f;
                if (effectiveShore < 24f)
                {
                    float rimT = 1f - Mathf.Clamp(effectiveShore / 24f, 0f, 1f);
                    rimT = rimT * rimT * (3f - 2f * rimT); // smoothstep
                    wCol = wCol.Lerp(Shallow, rimT * 0.88f);
                }

                // Transição contínua entre água profunda e vau raso (Ford)
                float fordBlend = 0f;
                if (fordN1)
                    fordBlend = Mathf.Max(fordBlend, 1f - Mathf.Clamp((py + wobble) / 36f, 0f, 1f));
                else if (fordN2)
                    fordBlend = Mathf.Max(fordBlend, 0.35f * (1f - Mathf.Clamp((py + wobble) / 28f, 0f, 1f)));

                if (fordS1)
                    fordBlend = Mathf.Max(fordBlend, 1f - Mathf.Clamp(((ts - py) + wobble) / 36f, 0f, 1f));
                else if (fordS2)
                    fordBlend = Mathf.Max(fordBlend, 0.35f * (1f - Mathf.Clamp(((ts - py) + wobble) / 28f, 0f, 1f)));

                if (fordBlend > 0f)
                    wCol = wCol.Lerp(Shallow, fordBlend * 0.85f);

                if (cais)
                    wCol = CaisWaterTone(wCol, wx, wy, shoreDist, reach, shallow: false);
                R(X + sx, Y + sy, step, step, wCol);
            }

        if (crossing || rocky)
        {
            int stones = rocky ? 2 : 3;
            for (int i = 0; i < stones; i++)
            {
                uint g = PlainsGenerator.Hash(Gen.Seed, tx * 3 + i, ty, 901);
                float sx = X + 5 + (g % 20);
                float sy = Y + 5 + ((g >> 8) % 20);
                int width = rocky ? 9 : 5;
                R(sx, sy + 1, width, 3, Deep);
                R(sx + 1, sy - (rocky ? 2 : 0), width - 2, rocky ? 5 : 3, Stone);
                R(sx + 2, sy - (rocky ? 2 : 0), width - 4, 1, Pebble);
            }
        }

        if (cais && !crossing)
        {
            DrawCaisWaterMarks(X, Y, worldX, worldY, ts, banks, h);
        }
        else if ((!IsWater(tx - 1, ty) || !IsWater(tx + 1, ty)) && (h % 4) == 0)
        {
            float rx = !IsWater(tx - 1, ty) ? X + 6 : X + ts - 9;
            float ry = Y + 8 + ((h >> 8) % 16);
            R(rx, ry - 5, 1, 6, TuftDark);
            R(rx + 2, ry - 7, 1, 8, TuftCool);
            R(rx + 4, ry - 4, 1, 5, TuftLight);
        }
    }

    private void DrawBankTile(TileKind k, int tx, int ty, float X, float Y, int ts)
    {
        uint h = PlainsGenerator.Hash(Gen.Seed, tx, ty, 900);
        int worldX = tx * ts, worldY = ty * ts;

        var water = ShoreNeighbors(tx, ty, ts, water: true);
        bool cais = HasCaisShoreDetail(tx, ty) && Gen.NearCreek(tx, ty, 0.5f);
        const int step = 4;
        for (int sy = 0; sy < ts; sy += step)
            for (int sx = 0; sx < ts; sx += step)
            {
                float px = sx + 2f;
                float py = sy + 2f;
                float minDist = DistanceToShorePx(water, px, py, ts);
                float distFactor = Mathf.Clamp(minDist / 52f, 0f, 1f);
                distFactor = distFactor * distFactor * (3f - 2f * distFactor); // smoothstep

                float n = FractalNoise(worldX + px, worldY + py, 64, 930);
                float dryFactor = Mathf.Clamp(distFactor * 0.78f + n * 0.34f - 0.06f, 0f, 1f);

                Color sand = SampleBankGradient(dryFactor, (worldX + sx) / step, (worldY + sy) / step);
                if (cais)
                {
                    float sediment = WorldNoise(worldX + px, (worldY + py) * 2.4f, 36, 1253);
                    float wetLine = 1f - Mathf.SmoothStep(2f, 12f, minDist + (n - 0.5f) * 7f);
                    sand = sand.Lerp(SandWet, 0.35f * wetLine).Lerp(SandLight, 0.3f * sediment);
                }
                R(X + sx, Y + sy, step, step, sand);
            }

        if (cais)
            DrawCaisBankMarks(X, Y, ts, water, h);
        else if ((h % 2) == 0)
        {
            uint g = PlainsGenerator.Hash(Gen.Seed, tx, ty, 902);
            float px = X + 4 + (g % 22), py = Y + 4 + ((g >> 8) % 22);
            R(px, py, 3, 2, PebbleDark);
            R(px, py, 2, 1, Pebble);
        }
    }


    private bool HasCaisShoreDetail(int tx, int ty) =>
        Gen.Village is { } village && village.Fence.Size.X >= 22
        && village.Footprint.Grow(2).HasPoint(new Vector2I(tx, ty));

    private static readonly Color CaisBlueGreen = new("#67a294");

    private Color CaisWaterTone(Color water, float x, float y, float shoreDist,
        PlainsGenerator.CreekReach reach, bool shallow)
    {
        // A wide blue-green band at the shore, with thinner sandbars inside the shallows.
        float coast = 1f - Mathf.SmoothStep(3f, 38f, shoreDist);
        float dune = FractalNoise(x * 0.7f, y * 1.65f, 68, 1245);
        float shoal = coast * Mathf.SmoothStep(0.35f, 0.68f, dune);
        water = water.Lerp(CaisBlueGreen, shoal * (shallow ? 0.62f : 0.49f));
        float cloud = WorldNoise(x * 0.74f, y * 1.3f, 96, 1246);
        float openWater = 1f - coast;
        return water.Lerp(Water2, openWater * (0.15f + cloud * 0.26f) * (1f - reach.Pool * 0.54f));
    }

    private void DrawCaisWaterMarks(float x, float y, int worldX, int worldY, int size,
        System.Collections.Generic.List<Rect2> banks, uint seed)
    {
        for (int i = 0; i < 4; i++)
        {
            uint mark = PlainsGenerator.Hash((int)seed, worldX + i, worldY, 1249);
            float px = 3 + mark % (uint)(size - 15);
            float py = 3 + (mark >> 12) % (uint)(size - 6);
            float shore = DistanceToShorePx(banks, px + 4f, py, size);
            float length = 4 + (mark >> 6) % 8;
            if (shore > 3f && shore < 21f)
            {
                // Broken bright arcs leave air between the shoreline and the deeper water.
                Color foam = Shallow.Lerp(WaterHi, 0.32f + (mark % 4) * 0.12f);
                R(x + px, y + py, length - 2, 1, foam);
                R(x + px + length - 2, y + py - 1, 2, 1, foam);
            }
            else if (shore >= 21f && i < 2)
            {
                Color glint = Water2.Lerp(WaterHi, 0.15f);
                R(x + px, y + py, length, 1, new Color(glint, 0.45f));
            }
        }
    }

    private void DrawCaisBankMarks(float x, float y, int size, System.Collections.Generic.List<Rect2> water, uint seed)
    {
        for (int i = 0; i < 3; i++)
        {
            uint grain = PlainsGenerator.Hash((int)seed, i, 0, 1251);
            float px = 3 + grain % (uint)(size - 9);
            float py = 3 + (grain >> 12) % (uint)(size - 8);
            float distance = DistanceToShorePx(water, px, py, size);
            if (distance < 6f || distance > 48f) continue;
            int width = 2 + (int)((grain >> 8) % 4);
            R(x + px, y + py + 1, width, 2, SandWet);
            R(x + px, y + py, width - 1, 1, Pebble);
        }

        float reedsX = 5 + seed % (uint)(size - 12), reedsY = 10 + (seed >> 9) % (uint)(size - 15);
        float reedDistance = DistanceToShorePx(water, reedsX, reedsY, size);
        if (seed % 3 != 0 || reedDistance < 5f || reedDistance > 23f) return;
        R(x + reedsX - 2, y + reedsY, 10, 2, SandWet);
        for (int stem = 0; stem < 4; stem++)
        {
            float dx = stem * 2f, height = 5 + ((seed >> (stem * 3)) & 3);
            R(x + reedsX + dx, y + reedsY - height, 1, height, stem % 2 == 0 ? TuftCool : TuftLight);
            R(x + reedsX + dx + (stem < 2 ? -1 : 1), y + reedsY - height - 1, 1, 2, TuftDark);
        }
    }

    private System.Collections.Generic.List<Rect2> ShoreNeighbors(int tx, int ty, int size, bool water)
    {
        var neighbors = new System.Collections.Generic.List<Rect2>();
        for (int dy = -2; dy <= 2; dy++)
            for (int dx = -2; dx <= 2; dx++)
            {
                if ((dx == 0 && dy == 0) || IsWater(tx + dx, ty + dy) != water) continue;
                neighbors.Add(new Rect2(dx * size, dy * size, size, size));
            }
        return neighbors;
    }

    private static float DistanceToShorePx(System.Collections.Generic.List<Rect2> neighbors, float px, float py, int size)
    {
        float minSquared = size * size * 9f;
        foreach (var tile in neighbors)
        {
            float dx = px - Mathf.Clamp(px, tile.Position.X, tile.End.X);
            float dy = py - Mathf.Clamp(py, tile.Position.Y, tile.End.Y);
            minSquared = Mathf.Min(minSquared, dx * dx + dy * dy);
        }
        return Mathf.Sqrt(minSquared);
    }

    private static Color SampleBankGradient(float t, int bx, int by)
    {
        // Dithering sutil sem quantização dura (elimina os anéis concêntricos na areia)
        float dither = (Bayer2[bx & 1, by & 1] - 0.375f) * 0.03f;
        t = Mathf.Clamp(t + dither, 0f, 1f);

        if (t < 0.35f) return SandWet.Lerp(Sand2, t / 0.35f);
        if (t < 0.72f) return Sand2.Lerp(Sand, (t - 0.35f) / 0.37f);
        return Sand.Lerp(SandLight, (t - 0.72f) / 0.28f);
    }
}