using Godot;

namespace SpiritOfMurin.Plains;

public partial class ChunkGround
{
    private void DrawGrassTile(TileKind k, int tx, int ty, float X, float Y, int ts)
    {
        uint h = PlainsGenerator.Hash(Gen.Seed, tx, ty, 900);
        int worldX = tx * ts, worldY = ty * ts;
        bool den = Gen.InDen(tx,ty), grove = Gen.InGrove(tx,ty);
        float moisture = TileField(Near.Moist, tx, ty); // the tile's own value: tufts and blooms, as before
        bool edge = k == TileKind.Grass && BushEdge(tx, ty);

        // Degradê contínuo de cor para cor em células de 4x4 px
        const int step = 4;
        for (int sy = 0; sy < ts; sy += step)
            for (int sx = 0; sx < ts; sx += step)
                R(X + sx, Y + sy, step, step, GroundCell(worldX + sx + 2, worldY + sy + 2, false, edge));

        if (den) { Elements.EncostaArt.Chao(this,h,X,Y,ts,1); return; }
        if (grove) { Elements.OrvalhoArt.Chao(this,h,X,Y,ts,1); return; }
        Tufts(tx, ty, X, Y, moisture > 0.3f ? 6 : 5, moisture > 0.35f);

        if (!Gen.IsCreekTrail(new Vector2I(tx, ty)) && h % (moisture > 0.3f ? 9 : 14) == 0)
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

    // P3 (emendas): the grass colour at a 4 px cell. Moisture, canopy shade and the village's warmth used to be one value per
    // tile, so the tone stepped at every tile edge (the "staircase" by the woods and the strips at the borders); they are
    // now fields interpolated between tile centres, continuous across tiles and chunks (all in world coordinates).
    private Color GrassCell(float wx, float wy)
    {
        var near = Near;
        float moisture = Field(near.Moist, wx, wy);
        float shade = Field(near.Shade, wx, wy);
        float village = VillageWeight(wx, wy);

        float solar = FractalNoise(wx, wy, 112, 910);
        float micro = FractalNoise(wx, wy, 36, 912);

        // Índice térmico contínuo [0.0 .. 1.0]:
        // 0.0 = sombra/frio -> 0.5 = campina -> 1.0 = sol seco/desgaste
        float temp = 0.24f
                   + solar * 0.48f
                   + micro * 0.20f
                   - moisture * 0.34f
                   - shade * 0.26f
                   + village * 0.14f;

        const int step = 4;
        Color ground = SampleGrassGradient(temp, Mathf.FloorToInt((wx - 2) / step), Mathf.FloorToInt((wy - 2) / step), village > 0.5f && moisture < 0.2f);
        var pos = new Vector2(wx,wy)/Gen.Settings.TileSize - Vector2.One*.5f;
        ground = ground.Lerp(MeadowLight.Grass(wx, wy, shade + moisture*.24f, micro), .69f - .43f*village);
        float irregular = (solar-.5f)*1.45f+(micro-.5f)*.57f;
        if (Gen.GroveAnchor is { } grove)
        {
            float depth = Gen.Settings.Grove.Radius-pos.DistanceTo(grove)+irregular;
            ground = ground.Lerp(Elements.OrvalhoArt.Relva.Lerp(Elements.OrvalhoArt.Relva2,micro),
                .74f*Mathf.SmoothStep(-1,2,depth));
        }
        if (Gen.DenAnchor is { } den)
        {
            float depth = Gen.Settings.WolfDen.Radius-pos.DistanceTo(den)+irregular;
            ground = ground.Lerp(Elements.EncostaArt.Terra.Lerp(Elements.EncostaArt.Terra2,solar),
                .79f*Mathf.SmoothStep(-1,2,depth));
        }
        return ground;
    }

    private Color BushCell(float wx, float wy) => BushGround2.Lerp(BushGround, FractalNoise(wx, wy, 48, 950));

    // the ground at a cell of a grass or bush tile: next to the other kind, both tiles read the same bush field, so the
    // grass fades into the bush floor over a wavy edge instead of a square tile step
    private Color GroundCell(float wx, float wy, bool hereBush, bool edge)
    {
        if (!edge) return hereBush ? BushCell(wx, wy) : GrassCell(wx, wy);
        float b = BushField(wx, wy, hereBush);
        int bx = Mathf.FloorToInt(wx / 4f), by = Mathf.FloorToInt(wy / 4f);
        float w = Mathf.SmoothStep(0.25f, 0.75f, b + Grao(bx, by) * 0.12f);
        if (w <= 0f) return GrassCell(wx, wy);
        if (w >= 1f) return BushCell(wx, wy);
        return GrassCell(wx, wy).Lerp(BushCell(wx, wy), w);
    }

    // true when a grass tile touches bush floor, or a bush tile touches grass (only those draw the blend)
    private bool BushEdge(int tx, int ty)
    {
        var here = T(tx, ty);
        var other = here == TileKind.BushGrass ? TileKind.Grass : TileKind.BushGrass;
        for (int oy = -1; oy <= 1; oy++)
            for (int ox = -1; ox <= 1; ox++)
                if ((ox != 0 || oy != 0) && T(tx + ox, ty + oy) == other) return true;
        return false;
    }

    // 1 on bush floor, 0 on grass, bilinear between tile centres with the same wavy warp as the fringes. Other grounds
    // (water, bank, mud) count as the asking tile's own kind: their fringes draw that edge.
    private float BushField(float wx, float wy, bool hereBush)
    {
        int ts = Gen.Settings.TileSize;
        float warpX = (FractalNoise(wx, wy, 64, 961) - 0.5f) * 0.42f;
        float warpY = (FractalNoise(wx + 137f, wy + 293f, 64, 962) - 0.5f) * 0.42f;
        float sx = wx / ts - 0.5f + warpX, sy = wy / ts - 0.5f + warpY;
        int x0 = Mathf.FloorToInt(sx), y0 = Mathf.FloorToInt(sy);
        float fx = sx - x0, fy = sy - y0;
        fx = fx * fx * (3f - 2f * fx);
        fy = fy * fy * (3f - 2f * fy);
        float own = hereBush ? 1f : 0f;
        float B(int x, int y) => T(x, y) switch { TileKind.BushGrass => 1f, TileKind.Grass => 0f, _ => own };
        return Mathf.Lerp(Mathf.Lerp(B(x0, y0), B(x0 + 1, y0), fx), Mathf.Lerp(B(x0, y0 + 1), B(x0 + 1, y0 + 1), fx), fy);
    }

    // a per-tile field (moisture, shade) at a world pixel: bilinear between the centres of the four nearest tiles
    private float Field(float[] field, float wx, float wy)
    {
        int ts = Gen.Settings.TileSize;
        float gx = wx / ts - 0.5f, gy = wy / ts - 0.5f;
        int x0 = Mathf.FloorToInt(gx), y0 = Mathf.FloorToInt(gy);
        float fx = gx - x0, fy = gy - y0;
        float a = TileField(field, x0, y0), b = TileField(field, x0 + 1, y0);
        float c = TileField(field, x0, y0 + 1), d = TileField(field, x0 + 1, y0 + 1);
        return Mathf.Lerp(Mathf.Lerp(a, b, fx), Mathf.Lerp(c, d, fx), fy);
    }

    // a field's value at a tile (the chunk plus one tile around; clamped at that rim, which the cells never pass)
    private float TileField(float[] field, int tx, int ty)
    {
        var near = Near;
        int x = Mathf.Clamp(tx - near.FX0, 0, near.FW - 1), y = Mathf.Clamp(ty - near.FY0, 0, near.FW - 1);
        return field[y * near.FW + x];
    }

    // the village's warmth: 1 within a tile of the fence's ring (old rule: Fence.Grow(2)), fading to 0 two tiles further out
    private float VillageWeight(float wx, float wy)
    {
        if (Gen.Village is not { } v) return 0f;
        int ts = Gen.Settings.TileSize;
        float px = wx / ts, py = wy / ts;
        var f = v.Fence;
        float dx = Mathf.Max(Mathf.Max(f.Position.X - px, px - f.End.X), 0f);
        float dy = Mathf.Max(Mathf.Max(f.Position.Y - py, py - f.End.Y), 0f);
        float d = Mathf.Sqrt(dx * dx + dy * dy);
        return Mathf.Clamp((3f - d) / 2f, 0f, 1f);
    }

    private static Color SampleGrassGradient(float t, int bx, int by, bool allowWear)
    {
        // Grão em coordenadas globais para suavizar a transição entre tons vizinhos
        float dither = Grao(bx, by) * 0.045f;
        t = Mathf.Clamp(t + dither, 0f, 1f);

        // Quantiza em 32 níveis contínuos para manter o grão de pixel art sem bandas duras
        t = Mathf.Round(t * 32f) / 32f;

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
                var nk = T(tx + dx, ty + dy);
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
                if (T(tx + dx, ty + dy) == TileKind.BushGrass)
                    bushCount++;
        return Mathf.Clamp(bushCount / 14f, 0f, 1f);
    }

    private void Tufts(int tx, int ty, float X, float Y, int count, bool coolBiome)
    {
        int ts = Gen.Settings.TileSize;
        bool passagem = Gen.IsCreekTrail(new Vector2I(tx, ty)) || Gen.InVillageFootprint(tx, ty);
        for (int i = 0; i < (passagem ? 1 : count); i++)
        {
            uint g = PlainsGenerator.Hash(Gen.Seed, tx * 7 + i, ty * 7, 903);
            int x = 3 + (int)(g % (uint)(ts - 6)), y = 7 + (int)((g >> 8) % (uint)(ts - 8));
            float campo = FractalNoise(tx * ts + x, ty * ts + y, 51, 978);
            if (campo < 0.36f)
            {
                if (i == 0 && !coolBiome)
                {
                    R(X + x - 3, Y + y, 6, 1, GrassDry.Lerp(SoilWear, 0.45f));
                    R(X + x - 2, Y + y - 1, 3, 1, GrassDry);
                }
                continue;
            }
            int h = passagem ? 2 : 3 + (int)((g >> 16) % 8);
            h = Mathf.Min(y,h);
            float gx = X + x, gy = Y + y;
            Color blade = coolBiome ? TuftCool : Tuft;
            R(gx - 2, gy, 5, 1, TuftDark);
            R(gx, gy - h, 1, h, blade);
            R(gx + 1, gy - h, 1, 1, TuftLight);
            R(gx - 1, gy - h / 2, 1, h / 2, blade);
            R(gx - 2, gy - h / 2 - 1, 1, 2, TuftLight);
            if (!passagem && campo > .48f)
            {
                R(gx+2,gy-h+2,1,h-2,blade);
                R(gx+3,gy-h+1,1,2,TuftLight);
                if (g%23==1) R(gx-1,gy-h,3,1,coolBiome ? BloomBlue : BloomYellow);
            }
            if (campo > 0.55f) R(gx + 2, gy - h / 2, 1, h / 2, blade);
        }
    }
}
