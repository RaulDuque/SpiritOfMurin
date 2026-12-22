using System;
using System.Collections.Generic;
using Godot;

namespace SpiritOfMurin.Plains;

/// <summary>What a ground tile is.</summary>
public enum TileKind { Grass, Bank, Water, Ford, BushGrass, Mud }

/// <summary>The habitat a tile belongs to; decides which objects and animals it holds.</summary>
public enum Habitat { Grass, Bank, Water, Bushes, Mud }

/// <summary>The kinds of generated objects.</summary>
public enum FeatureKind { Flint, Branch, Pine, Boulder, Bush, Burrow, Rooted, Herb, Root, Boar, Track, Campfire, MeditationMat, CoinPouch, Bamboo, Bundle, PheasantFlock, ViperStone, Turtle, Grasshopper, Fox, AncientTree, DewFlowers, DeerHerd, WolfPack, Bones, ClawMarks, Hawk, DigSign, OldShovel, CaveMouth }

/// <summary>
/// One generated object. <see cref="Id"/> is stable for a seed: the same kind on the same tile
/// always has the same id, whatever order the chunks were generated in, so world state (what was
/// collected, which animal died) can key on it.
/// </summary>
/// <param name="Id">Stable id, "kind@tx,ty".</param>
/// <param name="Kind">What it is.</param>
/// <param name="Tile">The tile that owns it (decides its chunk).</param>
/// <param name="Position">World position in pixels (its foot).</param>
/// <param name="Variation">Seeded number for small visual variations.</param>
/// <param name="Dir">For a track: the direction it leads (toward the animal).</param>
/// <param name="Link">For a track: "trail id|creature id" (the trail it belongs to and the animal it leads to).</param>
public readonly record struct Feature(string Id, FeatureKind Kind, Vector2I Tile, Vector2 Position, int Variation, Vector2 Dir = default, string Link = "");

/// <summary>The ground and objects of one chunk.</summary>
public sealed class ChunkData
{
    /// <summary>Chunk coordinates.</summary>
    public Vector2I Coord { get; init; }
    /// <summary>Side in tiles.</summary>
    public int Size { get; init; }
    /// <summary>Tiles, row by row (index = y * Size + x, local coordinates).</summary>
    public TileKind[] Tiles { get; init; } = Array.Empty<TileKind>();
    /// <summary>Objects whose owning tile is inside this chunk.</summary>
    public List<Feature> Features { get; } = new();
    /// <summary>The tile at local coordinates.</summary>
    public TileKind this[int lx, int ly] => Tiles[ly * Size + lx];
}

/// <summary>
/// Generates the Planície Verdejante from a seed. Every query is a pure function of
/// (seed, world tile), never of what was generated before, so chunks match across their borders and
/// come out identical in any visiting order. The waking spot is tile (0, 0); a creek runs to its east
/// with flint and branches on the bank; a bush field with burrows and a mud flat with boars and
/// rooted earth are guaranteed within reach to the west. Handmade places (towns, tombs) can later be
/// stamped in through <see cref="AddStamp"/>, which claims tiles before the random rules run.
/// </summary>
public sealed partial class PlainsGenerator
{
    /// <summary>The world seed.</summary>
    public int Seed { get; }

    /// <summary>The rules in use.</summary>
    public PlainsGenSettings Settings { get; }

    /// <summary>Centre of the guaranteed bush field, in tiles.</summary>
    public Vector2 BushAnchor { get; }

    /// <summary>Centre of the guaranteed mud flat, in tiles.</summary>
    public Vector2 MudAnchor { get; }

    /// <summary>The waking spot in world pixels (centre of tile 0, 0).</summary>
    public Vector2 StartPixel => new(Settings.TileSize * 0.5f, Settings.TileSize * 0.5f);

    private readonly float _phase1, _phase2;
    private readonly int _fordPhase;
    private readonly Dictionary<Vector2I, List<(FeatureKind Kind, Vector2 Offset)>> _forced = new();
    private readonly Dictionary<Vector2I, Dictionary<FeatureKind, string>> _forcedIds = new();
    private readonly Dictionary<Vector2I, TileKind> _stampTiles = new();

    /// <summary>Creates a generator for a seed and a rule set.</summary>
    public PlainsGenerator(int seed, PlainsGenSettings settings, bool empty = false)
    {
        Seed = seed;
        Settings = settings;
        _phase1 = Rand01(0, 0, 101) * Mathf.Tau;
        _phase2 = Rand01(0, 0, 102) * Mathf.Tau;
        _fordPhase = (int)(Hash(seed, 0, 0, 103) % (uint)Math.Max(1, settings.FordSpacing));
        BushAnchor = Anchor(settings.BushAnchorAngle, 104);
        MudAnchor = Anchor(settings.MudAnchorAngle, 106);
        Empty = empty;
        if (!Empty) PlaceStartGuarantees();
    }

    public bool Empty { get; }

    // ------------------------------------------------------------------ hashing and noise

    /// <summary>Deterministic 32-bit hash of a seed, a tile and a salt.</summary>
    public static uint Hash(int seed, int x, int y, int salt)
    {
        unchecked
        {
            uint h = (uint)seed * 0x9E3779B1u ^ (uint)x * 0x85EBCA77u ^ (uint)y * 0xC2B2AE3Du ^ (uint)salt * 0x27D4EB2Fu;
            h ^= h >> 15; h *= 0x2C1B3C6Du; h ^= h >> 12; h *= 0x297A2D39u; h ^= h >> 15;
            return h;
        }
    }

    private float Rand01(int x, int y, int salt) => (Hash(Seed, x, y, salt) >> 8) / 16777216f;

    /// <summary>Smooth value noise in [0, 1) at a world position (in noise units).</summary>
    public float Noise(float x, float y, int salt)
    {
        int ix = Mathf.FloorToInt(x), iy = Mathf.FloorToInt(y);
        float fx = x - ix, fy = y - iy;
        fx = fx * fx * (3 - 2 * fx); fy = fy * fy * (3 - 2 * fy);
        float a = Rand01(ix, iy, salt), b = Rand01(ix + 1, iy, salt), c = Rand01(ix, iy + 1, salt), d = Rand01(ix + 1, iy + 1, salt);
        return Mathf.Lerp(Mathf.Lerp(a, b, fx), Mathf.Lerp(c, d, fx), fy);
    }

    private Vector2 Anchor(float angleDeg, int salt)
    {
        float ang = Mathf.DegToRad(angleDeg + (Rand01(0, 0, salt) * 2 - 1) * Settings.AnchorAngleJitter);
        float dist = Mathf.Lerp(Settings.AnchorDistanceMin, Settings.AnchorDistanceMax, Rand01(0, 0, salt + 1));
        return new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * dist;
    }

    // ------------------------------------------------------------------ ground

    /// <summary>Centre line of the creek (in tiles, x) at a tile row. Passes <c>CreekOffset</c> at row 0.</summary>
    public float CreekX(int ty)
    {
        var s = Settings;
        // the meander is calmer near the waking spot, so the creek never swings into the start area
        float calm = 0.35f + 0.65f * Mathf.Clamp(Mathf.Abs(ty) / 30f, 0f, 1f);
        return s.CreekOffset + calm * (s.CreekMeander1 * (Mathf.Sin(ty * s.CreekFreq1 + _phase1) - Mathf.Sin(_phase1))
                                     + s.CreekMeander2 * (Mathf.Sin(ty * s.CreekFreq2 + _phase2) - Mathf.Sin(_phase2)))
               + (_village is { } village ? VillageCreekBend(ty, village.DockRow, village.Fence.End.Y, village.East, village.Fence.Size.X) : 0f);
    }

    /// <summary>True on the rows where the creek has a ford (shallow, walkable).</summary>
    public bool IsFordRow(int ty) => ((ty - _fordPhase) % Settings.FordSpacing + Settings.FordSpacing) % Settings.FordSpacing < Settings.FordLength;

    public readonly record struct CreekReach(float HalfWidth, float Pool, float Rapid, bool SteepWest, bool SteepEast);
    private readonly Dictionary<int, CreekReach> _creekReaches = new();

    /// <summary>A seeded cross-section shared by generation, drawing, the trail and the village.</summary>
    public CreekReach CreekReachAt(int row)
    {
        if (_creekReaches.TryGetValue(row, out var section)) return section;
        // Keep the authored starting margin intact and widen progressively downstream.
        float growth = Mathf.SmoothStep(0f, 1f, (Mathf.Abs(row) - 12f) / 32f);
        float cycle = row * Mathf.Tau / Mathf.Max(8f, Settings.CreekReachLength);
        float swell = Mathf.Sin(cycle + _phase1);
        float variation = Mathf.Max(0f, Settings.CreekWidthVariation);
        float multiplier = Mathf.Max(1f, Settings.CreekWidthMultiplier);
        float width = Settings.CreekHalfWidth * (1f + growth * (multiplier - 1f))
                      + growth * variation * (0.78f * swell + 0.22f * Mathf.Sin(cycle * 2f + _phase2));
        float bend = CreekX(row - 2) + CreekX(row + 2) - 2f * CreekX(row);
        bool ford = IsFordRow(row);
        var reach = new CreekReach(
            Mathf.Max(0.5f, width),
            ford ? 0f : growth * Mathf.SmoothStep(0.15f, 0.88f, swell),
            growth * Mathf.SmoothStep(0.2f, 0.88f, -swell) * (ford ? 0.2f : 1f),
            !ford && growth > 0.45f && bend > 0.075f && swell > -0.2f,
            !ford && growth > 0.45f && bend < -0.075f && swell > -0.2f);
        if (_creekReaches.Count >= 4096) _creekReaches.Clear();
        _creekReaches[row] = reach;
        return reach;
    }

    public float CreekOffsetAt(int column, int row) => column + 0.5f - CreekX(row);

    public bool InCreekChannel(int column, int row) =>
        Mathf.Abs(CreekOffsetAt(column, row)) < CreekReachAt(row).HalfWidth;

    public bool OnSteepCreekBank(int column, int row)
    {
        float offset = CreekOffsetAt(column, row);
        var reach = CreekReachAt(row);
        float shore = Mathf.Abs(offset) - reach.HalfWidth;
        return shore >= 0f && shore < 1.4f && (offset < 0f ? reach.SteepWest : reach.SteepEast);
    }

    public bool HasCreekRock(int column, int row)
    {
        var reach = CreekReachAt(row);
        return reach.Rapid > 0.42f && InCreekChannel(column, row) && Hash(Seed, column, row, 1871) % 7 < 2;
    }

    public Vector2 CreekFlowDirection(int row) =>
        new Vector2((CreekX(row + 1) - CreekX(row - 1)) * 0.5f, 1f).Normalized();

    private float StartDistance(int tx, int ty) => new Vector2(tx + 0.5f, ty + 0.5f).Length();

    private bool InStartMeadow(int tx, int ty) =>
        StartDistance(tx, ty) < Math.Max(Settings.ClearingRadius, Settings.StartMeadowRadius);

    private bool NearBank(int tx, int ty)
    {
        for (int dy = -1; dy <= 1; dy++)
            for (int dx = -1; dx <= 1; dx++)
                if (TileAt(tx + dx, ty + dy) == TileKind.Bank) return true;
        return false;
    }

    private IEnumerable<Feature> WithoutBankPines(IEnumerable<Feature> features, int tx, int ty)
    {
        bool? nearBank = null;
        foreach (var feature in features)
        {
            if (feature.Kind == FeatureKind.Pine)
            {
                nearBank ??= NearBank(tx, ty);
                if (nearBank.Value) continue;
            }
            yield return feature;
        }
    }

    private float PineChance(int tx, int ty, Habitat habitat)
    {
        float chance = Settings.For(habitat).Pine;
        if (habitat != Habitat.Grass) return chance;
        bool openMeadow = StartDistance(tx, ty) < Settings.StartMeadowRadius
            || Noise(tx * Settings.MeadowMaskScale, ty * Settings.MeadowMaskScale, 81) >= Settings.MeadowMaskThreshold;
        return chance * (openMeadow ? Settings.MeadowTreeChanceMultiplier : Settings.WoodTreeChanceMultiplier);
    }

    private float PineRollChance(int tx, int ty, Habitat habitat)
    {
        var chances = Settings.For(habitat);
        return Math.Max(PineChance(tx, ty, habitat), chances.PineSuppressionSlot);
    }

    /// <summary>The ground at a world tile.</summary>
    public TileKind TileAt(int tx, int ty)
    {
        if (_stampTiles.TryGetValue(new Vector2I(tx, ty), out var stamped)) return stamped;
        if (Empty) return TileKind.Grass;
        var s = Settings;
        float creekOffset = CreekOffsetAt(tx, ty);
        float dx = Mathf.Abs(creekOffset);
        var reach = CreekReachAt(ty);
        if (dx < reach.HalfWidth)
        {
            bool steep = creekOffset < 0f ? reach.SteepWest : reach.SteepEast;
            float depthFactor = Mathf.Clamp(1f - reach.Pool * (steep ? 0.85f : 0.55f) + reach.Rapid * 0.25f, 0.1f, 1.25f);
            float shelf = s.CreekShallowShelf * (steep ? 0.2f : 1f) * depthFactor;
            int fordJitter = (int)(Hash(Seed, tx, 0, 1877) % 3) - 1;
            bool inFord = IsFordRow(ty) || (fordJitter != 0 && IsFordRow(ty + fordJitter) && dx > reach.HalfWidth * 0.35f);
            return inFord || reach.HalfWidth - dx <= shelf || HasCreekRock(tx, ty) ? TileKind.Ford : TileKind.Water;
        }
        if (dx < reach.HalfWidth + s.BankWidth) return TileKind.Bank;
        if (StartDistance(tx, ty) < Math.Max(s.ClearingRadius + 2f, s.StartMeadowRadius)) return TileKind.Grass;
        if (LakeTile(tx, ty) is { } lake) return lake; // T09: a lake's water, rim and bank
        var p = new Vector2(tx + 0.5f, ty + 0.5f);
        float edge = 0.8f + 0.4f * Noise(tx * 0.35f, ty * 0.35f, 7);
        if (p.DistanceTo(MudAnchor) < s.AnchorRadius * edge) return TileKind.Mud;
        if (p.DistanceTo(BushAnchor) < s.AnchorRadius * edge) return TileKind.BushGrass;
        // away from the start, the habitats follow the noise
        float far = Mathf.Clamp((StartDistance(tx, ty) - s.AnchorDistanceMax - s.AnchorRadius) / 6f, 0f, 1f);
        if (far > 0)
        {
            if (Noise(tx * s.HabitatScale, ty * s.HabitatScale, 1) * far > s.MudThreshold * far + (1 - far)) return TileKind.Mud;
            if (Noise(tx * s.HabitatScale, ty * s.HabitatScale, 2) * far > s.BushThreshold * far + (1 - far)) return TileKind.BushGrass;
        }
        return TileKind.Grass;
    }

    /// <summary>The habitat a tile kind belongs to.</summary>
    public static Habitat HabitatOf(TileKind k) => k switch
    {
        TileKind.Water or TileKind.Ford => Habitat.Water,
        TileKind.Bank => Habitat.Bank,
        TileKind.BushGrass => Habitat.Bushes,
        TileKind.Mud => Habitat.Mud,
        _ => Habitat.Grass,
    };

    /// <summary>The habitat at a world tile.</summary>
    public Habitat HabitatAt(int tx, int ty) => HabitatOf(TileAt(tx, ty));

    /// <summary>True for the ground a walker can stand on (everything but deep water).</summary>
    public static bool IsWalkableGround(TileKind k) => k != TileKind.Water;

    // ------------------------------------------------------------------ objects

    /// <summary>
    /// Claims a tile for a handmade place: its ground and, optionally, objects. Claimed tiles skip the
    /// random rules. Call before generating any chunk (the generator stays a pure function of its inputs).
    /// </summary>
    public void AddStamp(Vector2I tile, TileKind ground, IEnumerable<(FeatureKind Kind, Vector2 Offset)>? objects = null)
    {
        _stampTiles[tile] = ground;
        InvalidateLakes();
        _forced[tile] = new List<(FeatureKind, Vector2)>(objects ?? Array.Empty<(FeatureKind, Vector2)>());
    }

    private void Force(int tx, int ty, FeatureKind kind, Vector2 offset, string? stableId = null)
    {
        var key = new Vector2I(tx, ty);
        if (!_forced.TryGetValue(key, out var list)) _forced[key] = list = new List<(FeatureKind, Vector2)>();
        list.Add((kind, offset));
        if (stableId != null)
        {
            if (!_forcedIds.TryGetValue(key, out var ids)) _forcedIds[key] = ids = new Dictionary<FeatureKind, string>();
            ids[kind] = stableId;
        }
    }

    // The first materials, a herb by a stone, burrows and a boar with its rooted earth, always within reach.
    private void PlaceStartGuarantees()
    {
        int BankTile(int ty) => Mathf.FloorToInt(CreekX(ty) - CreekReachAt(ty).HalfWidth - 1f);
        Vector2I? StartPineTile()
        {
            for (int pass = 0; pass < 2; pass++)
                for (int rowOffset = 0; rowOffset <= 8; rowOffset++)
                    for (int side = 0; side < (rowOffset == 0 ? 1 : 2); side++)
                    {
                        int ty = -14 + (side == 0 ? -rowOffset : rowOffset);
                        int bankX = BankTile(ty);
                        for (int offset = 3; offset <= 20; offset++)
                        {
                            var candidate = new Vector2I(bankX - offset, ty);
                            if (_forced.ContainsKey(candidate) || NearBank(candidate.X, candidate.Y) || InStartMeadow(candidate.X, candidate.Y)) continue;
                            var ground = TileAt(candidate.X, candidate.Y);
                            if (pass == 0 ? ground == TileKind.Grass : ground is TileKind.Grass or TileKind.BushGrass or TileKind.Mud)
                                return candidate;
                        }
                    }
            return null;
        }
        Vector2I? StartBundleTile()
        {
            for (int rowOffset = 0; rowOffset <= 24; rowOffset++)
                for (int side = 0; side < (rowOffset == 0 ? 1 : 2); side++)
                {
                    int ty = -14 + (side == 0 ? -rowOffset : rowOffset);
                    int bankX = BankTile(ty);
                    for (int offset = 3; offset <= 48; offset++)
                    {
                        var candidate = new Vector2I(bankX - offset, ty);
                        if (_forced.ContainsKey(candidate) || NearBank(candidate.X, candidate.Y) || InStartMeadow(candidate.X, candidate.Y)) continue;
                        if (TileAt(candidate.X, candidate.Y) == TileKind.Grass) return candidate;
                    }
                }
            return null;
        }
        int originalBankX = BankTile(-14);
        Vector2 mid = new(16, 20);
        Force(2, 1, FeatureKind.Campfire, mid); // east side of the clearing: the guaranteed trails leave to the west
        Force(1, -2, FeatureKind.MeditationMat, mid);
        Force(3, -2, FeatureKind.CoinPouch, mid); // the coin pouch (pedido 13): two steps east of the meditation mat
        Force(BankTile(-1), -1, FeatureKind.Flint, mid);
        Force(BankTile(-4), -4, FeatureKind.Flint, mid);
        Force(BankTile(2), 2, FeatureKind.Branch, mid);
        Force(BankTile(-6) - 1, -6, FeatureKind.Branch, mid);
        Force(BankTile(5), 5, FeatureKind.Boulder, new Vector2(10, 26));
        Force(BankTile(5), 5, FeatureKind.Herb, new Vector2(26, 28));
        var b = new Vector2I(Mathf.RoundToInt(BushAnchor.X), Mathf.RoundToInt(BushAnchor.Y));
        Force(b.X, b.Y, FeatureKind.Burrow, mid);
        Force(b.X + 3, b.Y + 1, FeatureKind.Burrow, mid);
        Force(b.X + 3, b.Y + 1, FeatureKind.PheasantFlock, new Vector2(16, -6)); // T08a: a flock in the Campos das Tocas by the start (an already fixed tile)
        Force(b.X + 3, b.Y + 1, FeatureKind.Hawk, new Vector2(16, 0)); // T08g: the Falcão-de-Vento circling over the Campos das Tocas (the same fixed tile: nothing changes on the ground)
        GuaranteedHawk = new Vector2I(b.X + 3, b.Y + 1);
        // T08b: a hot stone with its viper on the creek's bank north of the start, and a turtle on the wet bank to the south
        // (one new fixed tile each: the old seeds lose whatever random object stood on those two tiles)
        Force(BankTile(-12) - 1, -12, FeatureKind.ViperStone, new Vector2(16, 20));
        Force(BankTile(9), 9, FeatureKind.Turtle, new Vector2(16, 20));
        Force(b.X - 2, b.Y - 2, FeatureKind.Bush, new Vector2(16, 26));
        Force(b.X + 1, b.Y - 2, FeatureKind.Bush, new Vector2(16, 26));
        Force(b.X - 3, b.Y + 2, FeatureKind.Boulder, new Vector2(10, 26));
        Force(b.X - 3, b.Y + 2, FeatureKind.Herb, new Vector2(26, 28));
        // T08c: a tuft with its Gafanhoto-Lâmina on the far side of the Campos das Tocas, away from the clearing (one new fixed tile)
        var gh = GrasshopperTile(b);
        Force(gh.X, gh.Y, FeatureKind.Grasshopper, new Vector2(16, 22));
        GuaranteedGrasshopper = gh;
        // T08d: a fox's den between the two bushes of the Campos das Tocas, and the burrow of the rabbit it hunts a few
        // tiles out (the start's own burrows are spared): new fixed tiles, free of the other guaranteed places
        var den = FirstFree(new Vector2I(b.X - 1, b.Y - 2), new Vector2I(b.X - 1, b.Y - 1), new Vector2I(b.X, b.Y - 3), new Vector2I(b.X - 2, b.Y - 3));
        Force(den.X, den.Y, FeatureKind.Fox, new Vector2(16, 22));
        GuaranteedFox = den;
        var prey = FirstFree(new Vector2I(den.X, den.Y - 4), new Vector2I(den.X + 3, den.Y - 4), new Vector2I(den.X - 3, den.Y - 4), new Vector2I(den.X - 4, den.Y));
        Force(prey.X, prey.Y, FeatureKind.Burrow, mid);
        FoxBurrowTile = prey;
        var m = new Vector2I(Mathf.RoundToInt(MudAnchor.X), Mathf.RoundToInt(MudAnchor.Y));
        Force(m.X, m.Y, FeatureKind.Boar, mid);
        Force(m.X + 2, m.Y + 1, FeatureKind.Rooted, mid);
        Force(m.X + 2, m.Y + 1, FeatureKind.Root, new Vector2(20, 18));
        Force(m.X - 2, m.Y + 2, FeatureKind.Rooted, mid);
        Force(m.X - 2, m.Y + 2, FeatureKind.Root, new Vector2(12, 22));
        Force(m.X + 1, m.Y - 2, FeatureKind.Rooted, mid);

        // Find this pair after the other guarantees so its tile cannot collide with an anchor or another forced feature.
        if (StartPineTile() is { } travellerPine)
        {
            Force(travellerPine.X, travellerPine.Y, FeatureKind.Pine, new Vector2(16, 26), $"pine@{originalBankX},-14");
            Force(travellerPine.X, travellerPine.Y, FeatureKind.Bundle, new Vector2(29, 30), $"bundle@{originalBankX},-14"); // keep T18 save IDs stable while moving it into grass
        }
        else
        {
            GD.PushWarning("Could not find safe grass for the traveller's pine; placing the T18 bundle alone on safe grass.");
            if (StartBundleTile() is { } travellerBundle)
                Force(travellerBundle.X, travellerBundle.Y, FeatureKind.Bundle, new Vector2(29, 30), $"bundle@{originalBankX},-14");
            else
                GD.PushWarning("Could not find safe grass for the T18 bundle; leaving it unplaced rather than putting it on the bank.");
        }
    }

    /// <summary>
    /// T08c: the guaranteed grasshopper's tile: 4 tiles past the bushes' anchor, on the line from the waking spot (the far
    /// side of the Campos das Tocas), moved one tile along until it is free of the start's other fixed places.
    /// </summary>
    public Vector2I GrasshopperTile(Vector2I bushAnchor) => FreeTileAlong(bushAnchor);

    /// <summary>T08c: the tile of the guaranteed grasshopper's tuft (the campaign's natural way to meet one).</summary>
    public Vector2I GuaranteedGrasshopper { get; private set; }

    /// <summary>T08g: the tile of the guaranteed hawk's territory (over the Campos das Tocas).</summary>
    public Vector2I GuaranteedHawk { get; private set; }

    /// <summary>
    /// T08g: the centre of a hawk's hunting territory on this tile? Open grass, far enough from the start, out of the grove and
    /// the wolves' slope, its own roll (<c>hawk_chance</c>), the strongest within <c>hawk_spacing_tiles</c> (few and apart). It
    /// adds the hawk to the tile and takes nothing from it, so no seed loses what it had.
    /// </summary>
    public bool IsHawkTerritory(int tx, int ty)
    {
        if (!HawkCandidate(tx, ty)) return false;
        int r = Mathf.Max(1, Mathf.RoundToInt(Settings.HawkSpacingTiles));
        float mine = Rand01(tx, ty, 171);
        for (int dy = -r; dy <= r; dy++)
            for (int dx = -r; dx <= r; dx++)
            {
                if (dx == 0 && dy == 0 || !HawkCandidate(tx + dx, ty + dy)) continue;
                float theirs = Rand01(tx + dx, ty + dy, 171);
                if (theirs > mine || theirs == mine && (dx > 0 || dx == 0 && dy > 0)) return false;
            }
        return new Vector2(tx - GuaranteedHawk.X, ty - GuaranteedHawk.Y).Length() > r; // the guaranteed one counts too
    }

    private bool HawkCandidate(int tx, int ty) =>
        Rand01(tx, ty, 170) < Settings.HawkChance && !_forced.ContainsKey(new Vector2I(tx, ty)) && TileAt(tx, ty) == TileKind.Grass
        && StartDistance(tx, ty) >= Settings.HawkMinStartTiles && !InGrove(tx, ty) && !InDen(tx, ty);

    /// <summary>T08d: the guaranteed fox's den (between the two bushes of the Campos das Tocas).</summary>
    public Vector2I GuaranteedFox { get; private set; }

    /// <summary>T08d: the burrow placed for the guaranteed fox to hunt (the start's other burrows are spared).</summary>
    public Vector2I FoxBurrowTile { get; private set; }

    // the first tile of the list not taken by another fixed place
    private Vector2I FirstFree(params Vector2I[] tiles)
    {
        foreach (var t in tiles) if (!_forced.ContainsKey(t) && !_stampTiles.ContainsKey(t)) return t;
        return tiles[^1] + new Vector2I(0, -1);
    }

    /// <summary>
    /// T08d: a fox's den on this tile? Open grass beside the bushes (the edge of the Campos das Tocas), far enough from the
    /// start, its own roll (<c>fox_chance</c>) — and the strongest such tile within <c>fox_spacing_tiles</c>, so foxes stay
    /// few and apart (the same answer from any block: it only reads the seed).
    /// </summary>
    public bool IsFoxDen(int tx, int ty)
    {
        if (!FoxCandidate(tx, ty)) return false;
        int r = Mathf.Max(1, Mathf.RoundToInt(Settings.FoxSpacingTiles));
        float mine = Rand01(tx, ty, 66);
        for (int dy = -r; dy <= r; dy++)
            for (int dx = -r; dx <= r; dx++)
            {
                if (dx == 0 && dy == 0 || !FoxCandidate(tx + dx, ty + dy)) continue;
                float theirs = Rand01(tx + dx, ty + dy, 66);
                if (theirs > mine || theirs == mine && (dx > 0 || dx == 0 && dy > 0)) return false;
            }
        return true;
    }

    private bool FoxCandidate(int tx, int ty) =>
        Rand01(tx, ty, 65) < Settings.FoxChance && !_forced.ContainsKey(new Vector2I(tx, ty)) && TileAt(tx, ty) == TileKind.Grass
        && StartDistance(tx, ty) >= Settings.FoxMinStartTiles && NearBushes(tx, ty) && !InGrove(tx, ty) && !InDen(tx, ty);

    private Vector2I FreeTileAlong(Vector2I bushAnchor)
    {
        Vector2 dir = new Vector2(bushAnchor.X, bushAnchor.Y).Normalized();
        for (int k = 4; k < 9; k++)
        {
            var t = new Vector2I(bushAnchor.X + Mathf.RoundToInt(dir.X * k), bushAnchor.Y + Mathf.RoundToInt(dir.Y * k));
            if (!_forced.ContainsKey(t) && !_stampTiles.ContainsKey(t)) return t;
        }
        return new Vector2I(bushAnchor.X + Mathf.RoundToInt(dir.X * 9), bushAnchor.Y + Mathf.RoundToInt(dir.Y * 9));
    }

    private static string Short(FeatureKind k) => k.ToString().ToLowerInvariant();

    // the objects of a tile before the T10 dig signs and the T11 cave mouths (see BaseFeaturesAt in PlainsGenerator.Caves.cs)
    private IEnumerable<Feature> RawFeaturesAt(int tx, int ty)
    {
        int ts = Settings.TileSize;
        var origin = new Vector2(tx * ts, ty * ts);
        int variation = (int)(Hash(Seed, tx, ty, 30) % 1000);
        var tileKey = new Vector2I(tx, ty);
        if (_forced.TryGetValue(tileKey, out var forced))
        {
            bool? nearBank = null;
            foreach (var (kind, off) in forced)
            {
                if (kind == FeatureKind.Pine)
                {
                    nearBank ??= NearBank(tx, ty);
                    if (nearBank.Value) continue;
                }
                string id = _forcedIds.TryGetValue(tileKey, out var ids) && ids.TryGetValue(kind, out var stableId)
                    ? stableId
                    : $"{Short(kind)}@{tx},{ty}";
                var f = new Feature(id, kind, tileKey, origin + off, variation);
                yield return f;
                foreach (var t in Trail(f)) yield return t;
            }
            yield break;
        }
        // T08e: the Bosque do Orvalho has its own rules (the ancient tree, the spaced trees, the dew flowers, the pasture and its herd)
        if (InGrove(tx, ty))
        {
            foreach (var g in WithoutBankPines(GroveFeatures(tx, ty, origin, variation), tx, ty)) yield return g;
            yield break;
        }
        // T08f: the Encosta Cinzenta (the wolves' territory) has its own rules too
        if (InDen(tx, ty))
        {
            foreach (var g in WithoutBankPines(DenFeatures(tx, ty, origin, variation), tx, ty)) yield return g;
            yield break;
        }
        // T08g: a hawk's territory is added on top of whatever the tile has (it lives in the air)
        if (IsHawkTerritory(tx, ty)) yield return new Feature($"hawk@{tx},{ty}", FeatureKind.Hawk, new Vector2I(tx, ty), origin + new Vector2(16, 16), variation);
        var tile = TileAt(tx, ty);
        if (!IsWalkableGround(tile) || tile == TileKind.Ford || InStartMeadow(tx, ty) || IslandLanding(tx,ty)) yield break;
        // T09: a lake's reed patches and its clearing with a view of the deep water stay free of objects
        if (tile == TileKind.Bank && LakeAt(tx, ty) is { } lake && (lake.ReedAt(tx, ty) || lake.ViewAt(tx, ty))) yield break;
        var ch = Settings.For(HabitatOf(tile));
        float r = Rand01(tx, ty, 10);
        FeatureKind? pick = null;
        foreach (var (kind, chance) in new[] {
            (FeatureKind.Flint, ch.Flint), (FeatureKind.Branch, ch.Branch), (FeatureKind.Pine, PineRollChance(tx, ty, HabitatOf(tile))), (FeatureKind.Boulder, ch.Boulder),
            (FeatureKind.Bush, ch.Bush), (FeatureKind.Burrow, ch.Burrow), (FeatureKind.Rooted, ch.Rooted), (FeatureKind.Boar, ch.Boar) })
        {
            if (r < chance) { pick = kind; break; }
            r -= chance;
        }
        // 2026-12-01: an animal too close to a stronger one (within its own drawn spacing) does not spawn: the tile stays empty
        if (AnimalRollAt(tx, ty) is not null && !AnimalSpaced(tx, ty)) yield break;
        if (pick == FeatureKind.Pine && NearBank(tx, ty)) yield break;
        if (pick is not { } k)
        {
            // bamboo: its own roll, only where nothing else stands (the seeds keep everything they had)
            if (Rand01(tx, ty, 40) < ch.Bamboo)
                yield return new Feature($"bamboo@{tx},{ty}", FeatureKind.Bamboo, new Vector2I(tx, ty), origin + new Vector2(10 + Rand01(tx, ty, 41) * 12, 18 + Rand01(tx, ty, 42) * 10), variation);
            // T08a: a flock of pheasants, its own roll, only on open grass beside the bushy ground (the Campos das Tocas)
            else if (tile == TileKind.Grass && Rand01(tx, ty, 61) < Settings.PheasantFlockChance && NearBushes(tx, ty))
                yield return new Feature($"pheasantflock@{tx},{ty}", FeatureKind.PheasantFlock, new Vector2I(tx, ty), origin + new Vector2(16, 18), variation);
            // T08b: a hot stone with a viper by the creek (the Pedras do Riacho: the bank and the grass right beside it)
            else if (tile is TileKind.Bank or TileKind.Grass && NearCreek(tx, ty, 2.5f) && StartDistance(tx, ty) >= Settings.ViperMinStartTiles && Rand01(tx, ty, 62) < Settings.ViperStoneChance)
                yield return new Feature($"viperstone@{tx},{ty}", FeatureKind.ViperStone, new Vector2I(tx, ty), origin + new Vector2(16, 20), variation);
            // T08b: a turtle on the wet bank
            else if (tile == TileKind.Bank && Rand01(tx, ty, 63) < Settings.TurtleChance)
                yield return new Feature($"turtle@{tx},{ty}", FeatureKind.Turtle, new Vector2I(tx, ty), origin + new Vector2(16, 20), variation);
            // T08c: a tuft of tall grass with its Gafanhoto-Lâmina, in the bushes' tall grass, away from the waking spot
            else if (tile == TileKind.BushGrass && StartDistance(tx, ty) >= Settings.GrasshopperMinStartTiles && Rand01(tx, ty, 64) < Settings.GrasshopperChance)
                yield return new Feature($"grasshopper@{tx},{ty}", FeatureKind.Grasshopper, new Vector2I(tx, ty), origin + new Vector2(16, 22), variation);
            // T08d: a fox's den on the edge between the open grass, the burrows and the bushes (few and apart)
            else if (IsFoxDen(tx, ty))
                yield return new Feature($"fox@{tx},{ty}", FeatureKind.Fox, new Vector2I(tx, ty), origin + new Vector2(16, 22), variation);
            yield break;
        }
        var pos = origin + new Vector2(6 + Rand01(tx, ty, 11) * 14, 14 + Rand01(tx, ty, 12) * 14);
        var main = new Feature($"{Short(k)}@{tx},{ty}", k, new Vector2I(tx, ty), pos, variation);
        yield return main;
        foreach (var t in Trail(main)) yield return t;
        if (k == FeatureKind.Boulder && Rand01(tx, ty, 13) < Settings.HerbNearBoulder)
            yield return new Feature($"herb@{tx},{ty}", FeatureKind.Herb, new Vector2I(tx, ty), pos + new Vector2(15, 3), variation);
        if (k == FeatureKind.Rooted && Rand01(tx, ty, 14) < Settings.RootInRooted)
            yield return new Feature($"root@{tx},{ty}", FeatureKind.Root, new Vector2I(tx, ty), pos + new Vector2(3, -2), variation);
    }

    private readonly Dictionary<Vector2I, FeatureKind?> _animalRolls = new();
    private readonly Dictionary<Vector2I, bool> _animalSpaced = new();

    /// <summary>
    /// The animal this tile's own rolls give, before the spacing (2026-12-01): a burrow or a boar from the habitat roll, or
    /// a pheasant flock, a viper's stone, a turtle or a grasshopper from their own rolls — the same order and conditions as
    /// <see cref="RawFeaturesAt"/>; null for no animal, the guaranteed places, the grove, the wolves' slope and the foxes
    /// and hawks (they keep their own spacing).
    /// </summary>
    public FeatureKind? AnimalRollAt(int tx, int ty)
    {
        var key = new Vector2I(tx, ty);
        if (_animalRolls.TryGetValue(key, out var known)) return known;
        FeatureKind? kind = null;
        var tile = TileAt(tx, ty);
        if (!_forced.ContainsKey(key) && !InGrove(tx, ty) && !InDen(tx, ty) && IsWalkableGround(tile) && tile != TileKind.Ford && !IslandLanding(tx,ty)
            && !InStartMeadow(tx, ty) && !(tile == TileKind.Bank && LakeAt(tx, ty) is { } lake && (lake.ReedAt(tx, ty) || lake.ViewAt(tx, ty))))
        {
            var ch = Settings.For(HabitatOf(tile));
            float r = Rand01(tx, ty, 10);
            FeatureKind? pick = null;
            foreach (var (k, chance) in new[] {
                (FeatureKind.Flint, ch.Flint), (FeatureKind.Branch, ch.Branch), (FeatureKind.Pine, PineRollChance(tx, ty, HabitatOf(tile))), (FeatureKind.Boulder, ch.Boulder),
                (FeatureKind.Bush, ch.Bush), (FeatureKind.Burrow, ch.Burrow), (FeatureKind.Rooted, ch.Rooted), (FeatureKind.Boar, ch.Boar) })
            {
                if (r < chance) { pick = k; break; }
                r -= chance;
            }
            if (pick is FeatureKind.Burrow or FeatureKind.Boar) kind = pick;
            else if (pick == null && !(Rand01(tx, ty, 40) < ch.Bamboo))
            {
                if (tile == TileKind.Grass && Rand01(tx, ty, 61) < Settings.PheasantFlockChance && NearBushes(tx, ty)) kind = FeatureKind.PheasantFlock;
                else if (tile is TileKind.Bank or TileKind.Grass && NearCreek(tx, ty, 2.5f) && StartDistance(tx, ty) >= Settings.ViperMinStartTiles && Rand01(tx, ty, 62) < Settings.ViperStoneChance) kind = FeatureKind.ViperStone;
                else if (tile == TileKind.Bank && Rand01(tx, ty, 63) < Settings.TurtleChance) kind = FeatureKind.Turtle;
                else if (tile == TileKind.BushGrass && StartDistance(tx, ty) >= Settings.GrasshopperMinStartTiles && Rand01(tx, ty, 64) < Settings.GrasshopperChance) kind = FeatureKind.Grasshopper;
            }
        }
        _animalRolls[key] = kind;
        return kind;
    }

    /// <summary>This animal's spacing radius (tiles): its own fixed draw between the minimum and the maximum.</summary>
    public float AnimalSpacingAt(int tx, int ty)
    {
        float lo = Mathf.Max(0, Settings.AnimalSpacingMinTiles), hi = Mathf.Max(lo, Settings.AnimalSpacingMaxTiles);
        return Mathf.Lerp(lo, hi, Rand01(tx, ty, 180));
    }

    /// <summary>
    /// True when the animal of this tile spawns (2026-12-01): no other animal with a higher priority (its own fixed roll)
    /// lies within this one's drawn radius. The strongest of any crowd always stays; the radii differ, so the gaps do too.
    /// </summary>
    public bool AnimalSpaced(int tx, int ty)
    {
        var key = new Vector2I(tx, ty);
        if (_animalSpaced.TryGetValue(key, out var known)) return known;
        bool ok = true;
        float rad = AnimalSpacingAt(tx, ty);
        if (Settings.AnimalSpacingMaxTiles > 0 && rad > 0 && AnimalRollAt(tx, ty) != null)
        {
            int r = Mathf.CeilToInt(rad);
            float mine = Rand01(tx, ty, 181);
            for (int dy = -r; dy <= r && ok; dy++)
                for (int dx = -r; dx <= r; dx++)
                {
                    if (dx == 0 && dy == 0 || dx * dx + dy * dy > rad * rad || AnimalRollAt(tx + dx, ty + dy) == null) continue;
                    float theirs = Rand01(tx + dx, ty + dy, 181);
                    if (theirs > mine || theirs == mine && (dx > 0 || dx == 0 && dy > 0)) { ok = false; break; }
                }
        }
        _animalSpaced[key] = ok;
        return ok;
    }

    /// <summary>True when the tile lies within <paramref name="beyondBank"/> tiles past the creek's bank (T08b: the viper's stones).</summary>
    public bool NearCreek(int tx, int ty, float beyondBank) => Mathf.Abs(tx + 0.5f - CreekX(ty)) < CreekReachAt(ty).HalfWidth + Settings.BankWidth + beyondBank;

    /// <summary>True when a bushy tile (the burrows' ground) lies within 2 tiles: the Campos das Tocas (T08a).</summary>
    public bool NearBushes(int tx, int ty)
    {
        for (int dy = -2; dy <= 2; dy++)
            for (int dx = -2; dx <= 2; dx++)
                if (TileAt(tx + dx, ty + dy) == TileKind.BushGrass) return true;
        return false;
    }

    /// <summary>True for the tiles of the guaranteed places (the clearing's pines, bushes, campfire…): they stay as they are.</summary>
    public bool IsForced(Vector2I tile) => _forced.ContainsKey(tile);

    /// <summary>A fixed number in [0, 1) for a tile and a salt (the generator's own rolls; salts 50+ are free for the world).</summary>
    public float RollAt(Vector2I tile, int salt) => Rand01(tile.X, tile.Y, salt);

    /// <summary>The creature id an animal feature (burrow or boar spot) spawns.</summary>
    public static string CreatureIdOf(Feature f) => (f.Kind == FeatureKind.Boar ? "boar" : "rabbit") + $"@{f.Tile.X},{f.Tile.Y}";

    // A trail of prints leading to a burrow or a boar's spot. The guaranteed burrow and boar get one that
    // starts at the edge of the clearing; other animals get one with trail_chance, from a seeded direction.
    // The prints belong to the animal's tile (and chunk), so they come and go with it.
    private IEnumerable<Feature> Trail(Feature animal)
    {
        if (animal.Kind is not (FeatureKind.Burrow or FeatureKind.Boar)) yield break;
        var s = Settings;
        Vector2 target = animal.Position, start;
        var anchor = animal.Kind == FeatureKind.Burrow ? BushAnchor : MudAnchor;
        bool guaranteed = animal.Tile == new Vector2I(Mathf.RoundToInt(anchor.X), Mathf.RoundToInt(anchor.Y));
        if (guaranteed)
            start = StartPixel + (target - StartPixel).Normalized() * (s.ClearingRadius - 0.6f) * s.TileSize; // inside the empty clearing
        else
        {
            if (Rand01(animal.Tile.X, animal.Tile.Y, 40) >= s.TrailChance) yield break;
            float ang = Rand01(animal.Tile.X, animal.Tile.Y, 41) * Mathf.Tau;
            float len = Mathf.Lerp(s.TrailMinTiles, s.TrailMaxTiles, Rand01(animal.Tile.X, animal.Tile.Y, 42)) * s.TileSize;
            start = target + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * len;
        }
        Vector2 dir = (target - start).Normalized();
        Vector2 end = target - dir * 20f;
        int n = Mathf.Max(2, Mathf.FloorToInt(start.DistanceTo(end) / s.TrailSpacing));
        string trail = $"trail@{animal.Tile.X},{animal.Tile.Y}", link = trail + "|" + CreatureIdOf(animal);
        for (int i = 0; i <= n; i++)
        {
            Vector2 side = new Vector2(-dir.Y, dir.X) * (i % 2 == 0 ? 3f : -3f);
            yield return new Feature($"track@{animal.Tile.X},{animal.Tile.Y}#{i}", FeatureKind.Track, animal.Tile, start.Lerp(end, (float)i / n) + side, animal.Variation + i, dir, link);
        }
    }

    // ------------------------------------------------------------------ chunks

    /// <summary>The chunk that owns a world tile.</summary>
    public Vector2I ChunkOfTile(int tx, int ty) => new(Mathf.FloorToInt((float)tx / Settings.ChunkTiles), Mathf.FloorToInt((float)ty / Settings.ChunkTiles));

    /// <summary>The chunk under a world pixel.</summary>
    public Vector2I ChunkOfPixel(Vector2 p) => ChunkOfTile(Mathf.FloorToInt(p.X / Settings.TileSize), Mathf.FloorToInt(p.Y / Settings.TileSize));

    /// <summary>The world tile under a world pixel.</summary>
    public Vector2I TileOfPixel(Vector2 p) => new(Mathf.FloorToInt(p.X / Settings.TileSize), Mathf.FloorToInt(p.Y / Settings.TileSize));

    /// <summary>Generates one chunk: its tiles and the objects its tiles own.</summary>
    public ChunkData GenerateChunk(Vector2I chunk)
    {
        int n = Settings.ChunkTiles;
        var data = new ChunkData { Coord = chunk, Size = n, Tiles = new TileKind[n * n] };
        for (int ly = 0; ly < n; ly++)
            for (int lx = 0; lx < n; lx++)
            {
                int tx = chunk.X * n + lx, ty = chunk.Y * n + ly;
                data.Tiles[ly * n + lx] = TileAt(tx, ty);
                data.Features.AddRange(FeaturesAt(tx, ty));
            }
        return data;
    }
}
