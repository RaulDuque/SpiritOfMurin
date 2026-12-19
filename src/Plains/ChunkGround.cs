using Godot;

namespace SpiritOfMurin.Plains;

/// <summary>
/// Draws one chunk's ground using continuous multi-octave world-space noise and smooth
/// color-ramp interpolation (Lerp + world-space grain) driven by physical moisture,
/// solar warmth, and canopy shade across tile and chunk boundaries.
/// </summary>
public partial class ChunkGround : Node2D
{
    public ChunkData Data { get; set; } = null!;
    public PlainsGenerator Gen { get; set; } = null!;

    // Paradas da rampa contínua da grama (0.0 = frio/sombreado -> 0.5 = temperado -> 1.0 = quente/seco)
    private static readonly Color
        GrassShade    = new("#203b37"), // 0.00 - Sombra densa de copa
        GrassCoolDark = new("#375940"), // 0.18 - Úmido profundo (beira de rio/lago)
        GrassCool     = new("#48734e"), // 0.34 - Úmido fresco
        GrassBase     = new("#628047"), // 0.50 - Campina temperada
        GrassWarm     = new("#82954e"), // 0.70 - Ensolarado (oliva quente)
        GrassDry      = new("#a5ad5a"), // 0.88 - Seco / dourado de sol pleno
        SoilWear      = new("#7f6a49"), // 1.00 - Desgaste de solo batido

        Tuft          = new("#91ac60"),
        TuftLight     = new("#c7bc69"),
        TuftDark      = new("#284439"),
        TuftCool      = new("#519065"),
        BloomWhite    = new("#ede8d5"),
        BloomYellow   = new("#e6c35c"),
        BloomBlue     = new("#8cb3c9"),

        // Rampa contínua do barranco/margem (molhado -> úmido -> seco -> areia clara)
        SandWet       = new("#63503c"),
        Sand2         = new("#82633e"),
        Sand          = new("#a58353"),
        SandLight     = new("#bc955f"),
        Pebble        = new("#8a8679"),
        PebbleDark    = new("#5c594f"),

        // Rampa contínua da água (profundo -> canal -> médio -> raso -> espuma)
        DeepDark      = new("#1b3e4c"),
        Deep          = new("#224e5c"),
        Water         = new("#295e6c"),
        Water2        = new("#468782"),
        WaterHi       = new("#a6cfd4"),
        WaterFoam     = new("#cce3e4"),
        Shallow       = new("#67a69a"),
        Stone         = new("#8a877a"),

        BushGround    = new("#3b6347"),
        BushGround2   = new("#284439"),
        Mud           = new("#624d39"),
        Mud2          = new("#473d32"),
        MudWet        = new("#806344"),
        Rooted        = new("#5e4630"),
        RootedDark    = new("#33271b"),
        Hole          = new("#16140f"),
        Mound         = new("#6b5a3e");

    // Grão sem período curto, contínuo entre blocos
    private static float Grao(int x, int y) => ((PlainsGenerator.Hash(0, x, y, 976) & 255) - 127.5f) / 340f;

    /// <summary>Tile rows per painted band (P3: the bake paints a chunk in parts, a few per frame).</summary>
    private const int BandRows = 2;

    private int Bands => (Data.Size + BandRows - 1) / BandRows;

    /// <summary>Parts of the drawing, in order: the tile bands, then the fringe bands, then trails and marks.</summary>
    private int PartCount => Gen.Empty ? 1 : 2 * Bands + 1;

    /// <summary>
    /// The chunk's ground, drawn rect by rect (the original art), all parts in order. The straight drawing; the bake
    /// (ChunkGround.Bake.cs) paints the same parts, one painter each, in the same order.
    /// </summary>
    private void PaintGround()
    {
        _fringeCount = _cornerCount = 0;
        for (int p = 0, count = PartCount; p < count; p++) PaintPart(p);
        FringePixels = _fringeCount;
        CornerPixels = _cornerCount;
    }

    /// <summary>One part of the ground (see <see cref="PartCount"/>). Every part draws after the ones before it.</summary>
    private void PaintPart(int part)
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

        _ = Near; // the tiles around, read once for every part
        int bands = Bands;
        if (part < bands)
        {
            // 1. Base e degradês físicos contínuos
            for (int ly = part * BandRows, end = Mathf.Min(n, ly + BandRows); ly < end; ly++)
                for (int lx = 0; lx < n; lx++)
                {
                    int tx = Data.Coord.X * n + lx, ty = Data.Coord.Y * n + ly;
                    DrawTile(Data[lx, ly], tx, ty, lx * ts, ly * ts, ts);
                }
            return;
        }
        if (part < 2 * bands)
        {
            // 2. Transições suaves e contínuas entre biomas
            for (int ly = (part - bands) * BandRows, end = Mathf.Min(n, ly + BandRows); ly < end; ly++)
                for (int lx = 0; lx < n; lx++)
                {
                    int tx = Data.Coord.X * n + lx, ty = Data.Coord.Y * n + ly;
                    Fringe(Data[lx, ly], tx, ty, lx * ts, ly * ts, ts);
                    Understory(Data[lx, ly], tx, ty, lx * ts, ly * ts, ts);
                }
            return;
        }

        // 3. Trilhas
        for (int ly = 0; ly < n; ly++)
            for (int lx = 0; lx < n; lx++)
            {
                var tile = Data.Coord * n + new Vector2I(lx, ly);
                if (!Gen.NearTrail(tile)) continue;
                var center = new Vector2((lx + 0.5f) * ts, (ly + 0.5f) * ts);
                int width = Gen.TrailWidth(tile);
                Elements.TrilhaArt.DrawGround(this, center, tile, ts, Data[lx, ly], Gen, width);
                if (Gen.IsTrailCairn(tile)) Elements.TrilhaArt.DrawCairn(this, center + Gen.MarkerOffset(tile));
            }

        // 4. Marcas de objetos no chão
        Vector2 origin = new(Data.Coord.X * n * ts, Data.Coord.Y * n * ts);
        foreach (var f in Data.Features)
        {
            Vector2 p = f.Position - origin;
            if (f.Kind is FeatureKind.Pine or FeatureKind.AncientTree or FeatureKind.Boulder or FeatureKind.Bamboo
                && !Gen.IsCreekTrail(f.Tile) && !Gen.InVillageFootprint(f.Tile.X, f.Tile.Y)
                && p.X > 13 && p.Y > 10 && p.X < n * ts - 13 && p.Y < n * ts - 4)
                ValeFlora.Roots(this, p, f.Variation, f.Kind == FeatureKind.Boulder);
            if (f.Kind == FeatureKind.Burrow) DrawBurrow(p);
            else if (f.Kind == FeatureKind.Rooted) DrawRooted(p, f.Variation);
            else if (f.Kind == FeatureKind.Boar) DrawHoofPrints(p, f.Variation);
        }
    }

    private void R(float x, float y, float w, float h, Color c) => DrawRect(new Rect2(Mathf.Round(x), Mathf.Round(y), w, h), c);

    // ------------------------------------------------------------------ P3: the tiles around the chunk, read once

    /// <summary>Tiles of margin kept around the chunk: the widest look-up (moisture, 3 tiles) of a tile one step outside.</summary>
    private const int NearMargin = 4;

    /// <summary>
    /// The ground kinds of the chunk and a margin around it, read once from the generator, and the per-tile moisture and
    /// shade fields (one tile past the chunk, for the smooth interpolation). The drawing asked the generator the same tile
    /// hundreds of thousands of times per chunk; the answers are the same (TileAt is a function of the tile), now read once.
    /// </summary>
    private sealed class NearTiles
    {
        public int X0, Y0, W;                 // first tile and width of Tiles
        public TileKind[] Tiles = null!;
        public int FX0, FY0, FW;              // first tile and width of the fields (the chunk plus one tile)
        public float[] Moist = null!, Shade = null!;
    }

    private NearTiles? _near;

    private NearTiles Near
    {
        get
        {
            var host = _owner ?? this;
            return host._near ??= host.BuildNear();
        }
    }

    private NearTiles BuildNear()
    {
        int n = Data.Size;
        var near = new NearTiles { X0 = Data.Coord.X * n - NearMargin, Y0 = Data.Coord.Y * n - NearMargin, W = n + 2 * NearMargin };
        near.Tiles = new TileKind[near.W * near.W];
        for (int y = 0; y < near.W; y++)
            for (int x = 0; x < near.W; x++)
                near.Tiles[y * near.W + x] = Gen.TileAt(near.X0 + x, near.Y0 + y);
        _near = near; // the fields below read the tiles through T()
        near.FX0 = Data.Coord.X * n - 1; near.FY0 = Data.Coord.Y * n - 1; near.FW = n + 2;
        near.Moist = new float[near.FW * near.FW];
        near.Shade = new float[near.FW * near.FW];
        for (int y = 0; y < near.FW; y++)
            for (int x = 0; x < near.FW; x++)
            {
                near.Moist[y * near.FW + x] = ComputeTileMoisture(near.FX0 + x, near.FY0 + y);
                near.Shade[y * near.FW + x] = ComputeTileShade(near.FX0 + x, near.FY0 + y);
            }
        return near;
    }

    /// <summary>The ground at a world tile (the same answer as <c>Gen.TileAt</c>; read from the chunk's copy when near).</summary>
    private TileKind T(int tx, int ty)
    {
        var near = _owner?._near ?? _near;
        if (near != null)
        {
            int x = tx - near.X0, y = ty - near.Y0;
            if ((uint)x < (uint)near.W && (uint)y < (uint)near.W) return near.Tiles[y * near.W + x];
        }
        return Gen.TileAt(tx, ty);
    }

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
    /// quantizada em 32 degraus suaves com grão irregular para manter estética de pixel art.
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
                        float hollow = FractalNoise(worldX + sx + (n-.5f)*19, worldY + sy + 2, 26, 1809);
                        mCol = mCol.Lerp(Deep, .43f * Mathf.SmoothStep(.63f,.85f,hollow));
                        R(X + sx, Y + sy, step, step, mCol);
                        uint fleck = PlainsGenerator.Hash(Gen.Seed,worldX+sx,worldY+sy,1814);
                        if (hollow > .64f && n > .48f && fleck%5 == 0)
                            R(X+sx+(fleck>>5)%2,Y+sy+(fleck>>7)%4,1+(fleck>>10)%3,1,mCol.Lerp(WaterHi,.24f));
                    }
                return;
            }

            case TileKind.BushGrass:
            {
                if (Gen.InDen(tx, ty)) { SpiritOfMurin.Elements.EncostaArt.Chao(this, h, X, Y, ts, 0); return; }
                // P3: next to plain grass the bush floor fades into the grass (one shared field, see Relva), no tile step
                bool edge = BushEdge(tx, ty);
                const int step = 4;
                for (int sy = 0; sy < ts; sy += step)
                    for (int sx = 0; sx < ts; sx += step)
                        R(X + sx, Y + sy, step, step, GroundCell(worldX + sx + 2, worldY + sy + 2, true, edge));
                Tufts(tx, ty, X, Y, 4, false);
                return;
            }

            default:
                DrawGrassTile(k, tx, ty, X, Y, ts);
                return;
        }
    }

}
