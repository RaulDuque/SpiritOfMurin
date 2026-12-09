using Godot;

namespace SpiritOfMurin.Plains;

/// <summary>
/// Draws one chunk's ground using continuous multi-octave world-space noise and smooth
/// color-ramp interpolation (Lerp + Bayer pixel dithering) driven by physical moisture,
/// solar warmth, and canopy shade across tile and chunk boundaries.
/// </summary>
public partial class ChunkGround : Node2D
{
    public ChunkData Data { get; set; } = null!;
    public PlainsGenerator Gen { get; set; } = null!;

    // Paradas da rampa contínua da grama (0.0 = frio/sombreado -> 0.5 = temperado -> 1.0 = quente/seco)
    private static readonly Color
        GrassShade    = new("#364726"), // 0.00 - Sombra densa de copa
        GrassCoolDark = new("#3e5835"), // 0.18 - Úmido profundo (beira de rio/lago)
        GrassCool     = new("#4d6a3c"), // 0.34 - Úmido fresco
        GrassBase     = new("#5e733c"), // 0.50 - Campina temperada
        GrassWarm     = new("#738443"), // 0.70 - Ensolarado (oliva quente)
        GrassDry      = new("#8a934a"), // 0.88 - Seco / dourado de sol pleno
        SoilWear      = new("#7f6a49"), // 1.00 - Desgaste de solo batido

        Tuft          = new("#7b924e"),
        TuftLight     = new("#96ab60"),
        TuftDark      = new("#364522"),
        TuftCool      = new("#5b7d48"),
        BloomWhite    = new("#ede8d5"),
        BloomYellow   = new("#e6c35c"),
        BloomBlue     = new("#8cb3c9"),

        // Rampa contínua do barranco/margem (molhado -> úmido -> seco -> areia clara)
        SandWet       = new("#634a2e"),
        Sand2         = new("#82633e"),
        Sand          = new("#9c7b52"),
        SandLight     = new("#b8966a"),
        Pebble        = new("#8a8679"),
        PebbleDark    = new("#5c594f"),

        // Rampa contínua da água (profundo -> canal -> médio -> raso -> espuma)
        DeepDark      = new("#1a3845"),
        Deep          = new("#264d5c"),
        Water         = new("#356678"),
        Water2        = new("#4b8294"),
        WaterHi       = new("#a6cfd4"),
        WaterFoam     = new("#cce3e4"),
        Shallow       = new("#558996"),
        Stone         = new("#8a877a"),

        BushGround    = new("#445630"),
        BushGround2   = new("#364526"),
        Mud           = new("#594631"),
        Mud2          = new("#483725"),
        MudWet        = new("#6d573e"),
        Rooted        = new("#5e4630"),
        RootedDark    = new("#33271b"),
        Hole          = new("#16140f"),
        Mound         = new("#6b5a3e");

    // Matriz Bayer 2x2 para dithering sutil de pixel art nos degradês
    private static readonly float[,] Bayer2 = { { 0.00f, 0.50f }, { 0.75f, 0.25f } };

    /// <summary>
    /// The chunk's ground, drawn rect by rect (the original art). It runs once into the bake (ChunkGround.Bake.cs);
    /// the chunk then shows the baked picture.
    /// </summary>
    private void PaintGround()
    {
        int n = Data.Size, ts = Gen.Settings.TileSize;
        if (Gen.Empty)
        {
            DrawRect(new Rect2(0, 0, n * ts, n * ts), GrassBase);
            for (int y = 0; y < n; y += 2)
                for (int x = 0; x < n; x += 2)
                    DrawRect(new Rect2(x * ts, y * ts, 2, 1), Tuft);
            return;
        }

        // 1. Base e degradês físicos contínuos
        for (int ly = 0; ly < n; ly++)
            for (int lx = 0; lx < n; lx++)
            {
                int tx = Data.Coord.X * n + lx, ty = Data.Coord.Y * n + ly;
                DrawTile(Data[lx, ly], tx, ty, lx * ts, ly * ts, ts);
            }

        // 2. Transições suaves e contínuas entre biomas
        for (int ly = 0; ly < n; ly++)
            for (int lx = 0; lx < n; lx++)
                Fringe(Data[lx, ly], Data.Coord.X * n + lx, Data.Coord.Y * n + ly, lx * ts, ly * ts, ts);

        // 3. Trilhas
        for (int ly = 0; ly < n; ly++)
            for (int lx = 0; lx < n; lx++)
            {
                var tile = Data.Coord * n + new Vector2I(lx, ly);
                if (!Gen.IsCreekTrail(tile)) continue;
                var center = new Vector2((lx + 0.5f) * ts, (ly + 0.5f) * ts);
                int width = Mathf.Max(8, ts / 2);
                if (Gen.IsTrailBranch(tile)) width /= 2;
                Elements.TrilhaArt.DrawGround(this, center, tile, ts, Data[lx, ly], Gen, width);
                if (Gen.IsTrailCairn(tile)) Elements.TrilhaArt.DrawCairn(this, center + new Vector2(7, 4));
            }

        // 4. Marcas de objetos no chão
        Vector2 origin = new(Data.Coord.X * n * ts, Data.Coord.Y * n * ts);
        foreach (var f in Data.Features)
        {
            Vector2 p = f.Position - origin;
            if (f.Kind == FeatureKind.Burrow) DrawBurrow(p);
            else if (f.Kind == FeatureKind.Rooted) DrawRooted(p, f.Variation);
            else if (f.Kind == FeatureKind.Boar) DrawHoofPrints(p, f.Variation);
        }
    }

    private void R(float x, float y, float w, float h, Color c) => DrawRect(new Rect2(Mathf.Round(x), Mathf.Round(y), w, h), c);

    private float WorldNoise(float wx, float wy, int cellSize, int salt)
    {
        int gx = Mathf.FloorToInt(wx / cellSize);
        int gy = Mathf.FloorToInt(wy / cellSize);
        float fx = (wx - gx * cellSize) / cellSize;
        float fy = (wy - gy * cellSize) / cellSize;

        float u = fx * fx * (3f - 2f * fx);
        float v = fy * fy * (3f - 2f * fy);

        float n00 = (PlainsGenerator.Hash(Gen.Seed, gx, gy, salt) & 1023) / 1023f;
        float n10 = (PlainsGenerator.Hash(Gen.Seed, gx + 1, gy, salt) & 1023) / 1023f;
        float n01 = (PlainsGenerator.Hash(Gen.Seed, gx, gy + 1, salt) & 1023) / 1023f;
        float n11 = (PlainsGenerator.Hash(Gen.Seed, gx + 1, gy + 1, salt) & 1023) / 1023f;

        return Mathf.Lerp(Mathf.Lerp(n00, n10, u), Mathf.Lerp(n01, n11, u), v);
    }

    private float FractalNoise(float wx, float wy, int baseScale, int salt)
    {
        float macro = WorldNoise(wx, wy, baseScale, salt);
        float detail = WorldNoise(wx, wy, baseScale / 3, salt + 71);
        return macro * 0.72f + detail * 0.28f;
    }

    /// <summary>
    /// Interpolação contínua de cor ao longo da rampa térmica/hídrica da grama (t de 0.0 a 1.0),
    /// quantizada em 16 degraus suaves com micro-dithering Bayer para manter estética de pixel art.
    /// </summary>

    /// <summary>Rampa contínua da margem terrosa (0.0 = encharcado -> 1.0 = seco/arenoso).</summary>

    private void DrawTile(TileKind k, int tx, int ty, float X, float Y, int ts)
    {
        uint h = PlainsGenerator.Hash(Gen.Seed, tx, ty, 900);
        int worldX = tx * ts;
        int worldY = ty * ts;

        switch (k)
        {
            case TileKind.Water:
            case TileKind.Ford:
                DrawWaterTile(k, tx, ty, X, Y, ts);
                return;

            case TileKind.Bank:
                DrawBankTile(k, tx, ty, X, Y, ts);
                return;

            case TileKind.Mud:
            {
                const int step = 4;
                for (int sy = 0; sy < ts; sy += step)
                    for (int sx = 0; sx < ts; sx += step)
                    {
                        float n = FractalNoise(worldX + sx + 2, worldY + sy + 2, 36, 940);
                        Color mCol = n < 0.5f ? Mud2.Lerp(Mud, n * 2f) : Mud.Lerp(MudWet, (n - 0.5f) * 2f);
                        R(X + sx, Y + sy, step, step, mCol);
                    }
                return;
            }

            case TileKind.BushGrass:
            {
                if (Gen.InDen(tx, ty)) { SpiritOfMurin.Elements.EncostaArt.Chao(this, h, X, Y, ts, 0); return; }
                const int step = 4;
                for (int sy = 0; sy < ts; sy += step)
                    for (int sx = 0; sx < ts; sx += step)
                    {
                        float n = FractalNoise(worldX + sx + 2, worldY + sy + 2, 48, 950);
                        R(X + sx, Y + sy, step, step, BushGround2.Lerp(BushGround, n));
                    }
                Tufts(tx, ty, X, Y, 4, false);
                return;
            }

            default:
                DrawGrassTile(k, tx, ty, X, Y, ts);
                return;
        }
    }

}
