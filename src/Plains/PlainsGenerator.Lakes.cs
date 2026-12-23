using System;
using System.Collections.Generic;
using Godot;

namespace SpiritOfMurin.Plains;

/// <summary>How deep the ground is at a tile (T09): the one query that movement, the water effects, the map and the ducks use.</summary>
public enum WaterDepth
{
    /// <summary>Dry ground (grass, bushes, mud).</summary>
    Land,
    /// <summary>The bank of the creek or of a lake: dry, walkable, by the water.</summary>
    Bank,
    /// <summary>Shallow water (the creek's fords, a lake's rim and inlets): walkable, slower, ripples.</summary>
    Shallow,
    /// <summary>Deep water: the swordsman swims or walks on it with Ki; land animals cannot enter.</summary>
    Deep,
}

/// <summary>
/// T09 — a lake: an organic outline around a centre, a bank, a shallow band (wider in the inlets) and a deep middle. Pure
/// data, fixed by the seed and its cell, so the same tile is the same bank whichever way the swordsman comes.
/// </summary>
public sealed class Lake
{
    /// <summary>Stable id ("lago@cx,cy", the cell of lakes it belongs to).</summary>
    public string Id { get; init; } = "";
    /// <summary>The centre, in tiles (fractional).</summary>
    public Vector2 Centre { get; init; }
    /// <summary>The mean radius of the water, in tiles.</summary>
    public float Radius { get; init; }
    /// <summary>The shallow band's width (tiles), before the inlets.</summary>
    public float Shallow { get; init; }
    /// <summary>The bank's width around the water (tiles).</summary>
    public float Bank { get; init; }
    /// <summary>Extra shallow width in the inlets (tiles).</summary>
    public float InletExtra { get; init; }
    /// <summary>How far inside the deep water a diver needs to be (tiles) to go under.</summary>
    public float DiveMargin { get; init; }
    /// <summary>T13: the size class the lake was drawn from ("pequeno", "medio", "grande", "vasto"; "" for a lake of the first generation or the test map's).</summary>
    public string SizeClass { get; init; } = "";
    /// <summary>T13: the lake's name on the map (M): "lago", or the class's <c>map_label</c> ("lago grande", "lago vasto").</summary>
    public string MapLabel { get; init; } = "lago";
    /// <summary>T13: which generation of the rules drew it (1 = T09's radius_min/radius_max, kept for what older journeys saw; 2 = the size classes).</summary>
    public int Generation { get; init; } = 2;
    /// <summary>True for the test map's fixed lake (<see cref="PlainsGenerator.PinLake"/>): it always has its duck flock (T08h).</summary>
    public bool Pinned { get; init; }
    internal float A1, A2, A3, P1, P2, P3;
    internal float[] Inlets = Array.Empty<float>();
    internal float[] Reeds = Array.Empty<float>();
    internal float View;
    internal Vector2I Owner;
    internal int RegionCells = 1;
    internal Vector3[] Islands = Array.Empty<Vector3>();

    // Positive values are water. The island contour is another signed shoreline.
    private float Shore(Vector2 v, float outer)
    {
        foreach (var island in Islands)
        {
            var local = v - new Vector2(island.X,island.Y);
            float r = island.Z*(1+.13f*Mathf.Sin(3*local.Angle()+P2));
            outer = Mathf.Min(outer,local.Length()-r);
        }
        return outer;
    }

    /// <summary>The largest reach of the lake and its bank from the centre (tiles).</summary>
    public float Reach => Radius * (1 + Math.Abs(A1) + Math.Abs(A2) + Math.Abs(A3) + (Generation == 3 ? .06f : 0)) + InletExtra + Bank + 1;

    private static float AngleGap(float a, float b) => Mathf.Abs(Mathf.Wrap(a - b, -Mathf.Pi, Mathf.Pi));

    /// <summary>The water's edge (tiles from the centre) in a direction.</summary>
    public float EdgeAt(float angle) => Radius * (1 + A1 * Mathf.Sin(2 * angle + P1) + A2 * Mathf.Sin(3 * angle + P2) + A3 * Mathf.Sin(5 * angle + P3)) +
        (Generation == 3 ? Radius*(.04f*Mathf.Sin(7*angle+P1+P2)+.02f*Mathf.Cos(13*angle+P3)) : 0);

    /// <summary>The shallow band's width (tiles) in a direction: wider in the inlets.</summary>
    public float ShallowAt(float angle)
    {
        float w = Shallow;
        foreach (var a in Inlets) w += InletExtra * Mathf.Max(0, 1 - AngleGap(angle, a) / 0.45f);
        return w;
    }

    /// <summary>The depth at a world tile (Land when outside the lake and its bank).</summary>
    public WaterDepth DepthAt(int tx, int ty)
    {
        var v = new Vector2(tx + 0.5f, ty + 0.5f) - Centre;
        float d = v.Length(), a = v.Angle(), e = EdgeAt(a);
        if (Generation == 3)
        {
            float depth = Shore(v,e-d);
            return depth > ShallowAt(a) ? WaterDepth.Deep : depth > 0 ? WaterDepth.Shallow :
                depth > -Bank ? WaterDepth.Bank : WaterDepth.Land;
        }
        if (d < e - ShallowAt(a)) return WaterDepth.Deep;
        if (d < e) return WaterDepth.Shallow;
        if (d < e + Bank) return WaterDepth.Bank;
        return WaterDepth.Land;
    }

    /// <summary>How far a tile is inside the water's edge (tiles; negative on the bank and beyond).</summary>
    public float InsideBy(int tx, int ty)
    {
        var v = new Vector2(tx + 0.5f, ty + 0.5f) - Centre;
        return Shore(v,EdgeAt(v.Angle()) - v.Length());
    }

    /// <summary>True where a diver can go under: deep water at least <see cref="DiveMargin"/> past the shallow band.</summary>
    public bool CanDive(int tx, int ty)
    {
        var v = new Vector2(tx + 0.5f, ty + 0.5f) - Centre;
        float a = v.Angle();
        return Generation == 3 ? Shore(v,EdgeAt(a)-v.Length()) >= DiveMargin+ShallowAt(a)
            : EdgeAt(a) - ShallowAt(a) - v.Length() >= DiveMargin;
    }

    /// <summary>True on the bank tiles of a reed patch (and the shallow water in front of them).</summary>
    public bool ReedAt(int tx, int ty)
    {
        var v = new Vector2(tx + 0.5f, ty + 0.5f) - Centre;
        float a = v.Angle();
        foreach (var r in Reeds) if (AngleGap(a, r) < 0.32f) return true;
        return false;
    }

    /// <summary>True on the bank of the clearing that looks into the deep water (no objects there).</summary>
    public bool ViewAt(int tx, int ty) => AngleGap((new Vector2(tx + 0.5f, ty + 0.5f) - Centre).Angle(), View) < 0.4f;

    /// <summary>The bank tiles a walker can stand on (for the ducks: where the group rests), clockwise from the east.</summary>
    public IEnumerable<Vector2I> BankTiles()
    {
        if (Generation == 3)
        {
            // Fixed angular probes for duck habitats. No full-lake raster or sort.
            var seen = new HashSet<Vector2I>();
            for (int i=0;i<96;i++)
            {
                float a = -Mathf.Pi+i*Mathf.Tau/96;
                Vector2 p = Centre + Vector2.Right.Rotated(a)*(EdgeAt(a)+Bank*.5f);
                Vector2I t = new(Mathf.FloorToInt(p.X),Mathf.FloorToInt(p.Y));
                if (DepthAt(t.X,t.Y)==WaterDepth.Bank && seen.Add(t)) yield return t;
            }
            yield break;
        }
        int r = Mathf.CeilToInt(Reach);
        int cx = Mathf.FloorToInt(Centre.X), cy = Mathf.FloorToInt(Centre.Y);
        var list = new List<(float A, Vector2I T)>();
        for (int dy = -r; dy <= r; dy++)
            for (int dx = -r; dx <= r; dx++)
                if (DepthAt(cx + dx, cy + dy) == WaterDepth.Bank)
                    list.Add((new Vector2(cx + dx + 0.5f - Centre.X, cy + dy + 0.5f - Centre.Y).Angle(), new Vector2I(cx + dx, cy + dy)));
        list.Sort((p, q) => p.A.CompareTo(q.A));
        foreach (var (_, t) in list) yield return t;
    }

    /// <summary>The shallow tile where a walker coming from <paramref name="from"/> steps into the water (the nearest shallow tile beside the bank).</summary>
    public Vector2I ShallowEntry(Vector2I from)
    {
        var dir = new Vector2(from.X + 0.5f, from.Y + 0.5f) - Centre;
        float a = dir.LengthSquared() > 0.01f ? dir.Angle() : 0;
        float e = EdgeAt(a) - 0.6f;
        var p = Centre + Vector2.Right.Rotated(a) * e;
        return new Vector2I(Mathf.FloorToInt(p.X), Mathf.FloorToInt(p.Y));
    }

    /// <summary>The centre in world pixels.</summary>
    public bool RockyShore(int x,int y)
    {
        float a = new Vector2(x+.5f-Centre.X,y+.5f-Centre.Y).Angle();
        return Generation==3 && Mathf.Sin(3*a+P1)+.4f*Mathf.Sin(7*a+P2) > .74f;
    }

    public Vector2 CentrePixel(int tileSize) => Centre * tileSize;
}

/// <summary>
/// T13: one size class of the lakes (<c>plains_worldgen.json</c> → <c>lakes</c> → <c>size_classes</c>): how often it is
/// drawn and the shape of its lakes. Distances in tiles.
/// </summary>
public sealed class LakeSizeClass
{
    /// <summary>Stable id ("pequeno", "medio", "grande", "vasto").</summary>
    public string Id { get; set; } = "";
    /// <summary>The lake's name on the map (M).</summary>
    public string MapLabel { get; set; } = "lago";
    /// <summary>Relative weight of the draw (the classes need not add up to anything).</summary>
    public float Weight { get; set; } = 1;
    /// <summary>Smallest mean radius of the water (tiles).</summary>
    public float RadiusMin { get; set; } = 5;
    /// <summary>Largest mean radius of the water (tiles).</summary>
    public float RadiusMax { get; set; } = 9;
    /// <summary>How wavy the outline is (0-0.4); negative = the block's <c>wobble</c>.</summary>
    public float Wobble { get; set; } = -1;
    /// <summary>The shallow rim (tiles); negative = the block's <c>shallow_band</c>.</summary>
    public float ShallowBand { get; set; } = -1;
    /// <summary>How many shallow inlets (0-3); negative = the block's <c>inlets</c>.</summary>
    public int Inlets { get; set; } = -1;
    /// <summary>Extra shallow width in an inlet (tiles); negative = the block's <c>inlet_extra</c>.</summary>
    public float InletExtra { get; set; } = -1;
    /// <summary>How many reed patches on the bank (0-5); negative = the block's <c>reed_patches</c>.</summary>
    public int ReedPatches { get; set; } = -1;
}

/// <summary>T09: the lakes' rules, read from <c>plains_worldgen.json</c> → <c>lakes</c>. Distances in tiles.</summary>
public sealed class LakeSettings
{
    public HydrographySettings Hydrography { get; set; } = new();
    /// <summary>False: no lakes.</summary>
    public bool Enabled { get; set; } = true;
    /// <summary>The side of the square of chunks that holds at most one lake (6 → about one lake every 6×6 chunks).</summary>
    public int CellChunks { get; set; } = 6;
    /// <summary>Chance that a cell has a lake (before the checks that can still refuse it).</summary>
    public float Chance { get; set; } = 0.85f;
    /// <summary>The nearest a lake's bank comes to the waking spot, in chunks.</summary>
    public float MinStartChunks { get; set; } = 3;
    /// <summary>Smallest and largest mean radius of the water (tiles).</summary>
    public float RadiusMin { get; set; } = 5;
    /// <summary>Largest mean radius of the water (tiles).</summary>
    public float RadiusMax { get; set; } = 9;
    /// <summary>How wavy the outline is (0 = a circle; 0.25 = clearly organic).</summary>
    public float Wobble { get; set; } = 0.22f;
    /// <summary>The shallow rim (tiles).</summary>
    public float ShallowBand { get; set; } = 1.6f;
    /// <summary>The bank around the water (tiles).</summary>
    public float BankWidth { get; set; } = 2;
    /// <summary>How many shallow inlets (0-3) and how much wider they are (tiles).</summary>
    public int Inlets { get; set; } = 2;
    /// <summary>Extra shallow width in an inlet (tiles).</summary>
    public float InletExtra { get; set; } = 2.2f;
    /// <summary>How many reed patches on the bank.</summary>
    public int ReedPatches { get; set; } = 3;
    /// <summary>Tiles kept between a lake's bank and the creek's bank.</summary>
    public float CreekGap { get; set; } = 4;
    /// <summary>Tiles kept between a lake and the grove or the wolves' slope.</summary>
    public float PlaceGap { get; set; } = 3;
    /// <summary>How far inside the deep water (tiles) a diver must be to go under (the ducks).</summary>
    public float DiveMargin { get; set; } = 1;
    /// <summary>
    /// T13: the size classes of the lakes of a new journey (and of the cells an older journey never came near), smallest
    /// first. Empty: the first generation's <see cref="RadiusMin"/>/<see cref="RadiusMax"/> everywhere.
    /// </summary>
    public List<LakeSizeClass> SizeClasses { get; set; } = new();
    /// <summary>T13: tiles kept between a lake's reach and the border of its cell (the first generation keeps 2).</summary>
    public float CellMargin { get; set; } = 2;
    /// <summary>T13: when the class drawn does not fit (the creek, the grove, a fixed place), try the next smaller class before giving up the lake.</summary>
    public bool FallbackSmaller { get; set; } = true;
    /// <summary>The lake's deep water on the map and the minimap (#rrggbb): its own blue, not the creek's.</summary>
    public string MapDeep { get; set; } = "#4f7f96";
    /// <summary>The lake's shallow rim on the map (#rrggbb).</summary>
    public string MapShallow { get; set; } = "#80aab0";
}

public sealed partial class PlainsGenerator
{
    private readonly Dictionary<Vector2I, Lake?> _lakes = new();
    private readonly Dictionary<Vector2I, Lake> _pinned = new();
    private readonly object _lakeLock = new();
    private HashSet<Vector2I> _lakeBlocked = new();
    private HashSet<Vector2I> _lakeLegacy = new();

    /// <summary>T13: the generation of the lake rules a new journey uses (2 = the size classes).</summary>
    public const int LakeGenerationCurrent = 2;

    /// <summary>
    /// T13: the cells of lakes that keep the first generation's lake (an older journey's cells near what it explored, so a
    /// lake it saw keeps its exact outline). Every other cell draws its lake from the size classes. Kept in the save.
    /// </summary>
    public IReadOnlyCollection<Vector2I> LakeLegacyCells => _lakeLegacy;

    /// <summary>T13: sets the cells that keep the first generation's lake (see <see cref="LakeLegacyCells"/>).</summary>
    public void SetLakeLegacyCells(IEnumerable<Vector2I> cells) { _lakeLegacy = new HashSet<Vector2I>(cells); InvalidateLakes(); }

    /// <summary>T13: the cell of lakes that holds a world tile.</summary>
    public Vector2I LakeCellOfTile(int tx, int ty) { int cs = LakeCellTiles; return new Vector2I(Mathf.FloorToInt((float)tx / cs), Mathf.FloorToInt((float)ty / cs)); }

    /// <summary>T13: the side of a cell of lakes, in chunks.</summary>
    public int LakeCellChunks => Math.Max(1, Settings.Lakes.CellChunks);

    /// <summary>
    /// The chunks where no lake may appear (an older journey's explored chunks and the chunks it touched, so a lake never
    /// floods what the journey already saw or mined). Set before any chunk is made; kept in the save.
    /// </summary>
    public IReadOnlyCollection<Vector2I> LakeBlocked => _lakeBlocked;

    /// <summary>Sets the chunks where no lake may appear (see <see cref="LakeBlocked"/>).</summary>
    public void SetLakeBlocked(IEnumerable<Vector2I> chunks) { _lakeBlocked = new HashSet<Vector2I>(chunks); InvalidateLakes(); }

    private void InvalidateLakes() { lock (_lakeLock) _lakes.Clear(); }
    internal int CachedLakeCells { get { lock (_lakeLock) return _lakes.Count; } }

    private int LakeCellTiles => Math.Max(1, Settings.Lakes.CellChunks) * Settings.ChunkTiles;

    /// <summary>The lake of a cell of lakes, or null (none drawn, or refused by a check).</summary>
    public Lake? LakeOfCell(Vector2I cell)
    {
        if (Empty) return null;
        lock (_lakeLock)
        {
            if (_pinned.TryGetValue(cell, out var pin)) return pin;
            if (_lakes.TryGetValue(cell, out var l)) return l;
            if (HasBasins && _lakes.Count >= Math.Max(64,Settings.Lakes.Hydrography.CacheCells)-1)
                _lakes.Clear();
            l = HasBasins ? BasinFor(cell) : MakeLake(cell);
            _lakes[cell] = l;
            return l;
        }
    }

    /// <summary>A lake by its id (<c>lago@cx,cy</c>, the cell of lakes), or null (T08h: where a migrated flock went).</summary>
    public Lake? LakeById(string id)
    {
        if (!id.StartsWith("lago@")) return null;
        var parts = id["lago@".Length..].Split(',');
        if (parts.Length != 2 || !int.TryParse(parts[0], out int cx) || !int.TryParse(parts[1], out int cy)) return null;
        var l = LakeOfCell(new Vector2I(cx, cy));
        return l != null && l.Id == id ? l : null;
    }

    /// <summary>The lake whose water or bank holds a tile, or null.</summary>
    public Lake? LakeAt(int tx, int ty)
    {
        if (!Settings.Lakes.Enabled) return null;
        int cs = LakeCellTiles;
        var cell = new Vector2I(Mathf.FloorToInt((float)tx / cs), Mathf.FloorToInt((float)ty / cs));
        var l = LakeOfCell(cell);
        if (l == null) return null;
        float dx = tx + 0.5f - l.Centre.X, dy = ty + 0.5f - l.Centre.Y;
        if (dx * dx + dy * dy > l.Reach * l.Reach) return null;
        return l.DepthAt(tx, ty) == WaterDepth.Land ? null : l;
    }

    /// <summary>True when the tile is part of a lake (water or bank).</summary>
    public bool IsLake(int tx, int ty) => LakeAt(tx, ty) != null;

    /// <summary>The lakes whose centre lies within <paramref name="radiusTiles"/> of a tile (the fish, the ducks, the map).</summary>
    public IEnumerable<Lake> LakesNear(Vector2I tile, float radiusTiles)
    {
        if (!Settings.Lakes.Enabled) yield break;
        int cs = LakeCellTiles, r = Mathf.CeilToInt(radiusTiles / cs) + (HasBasins ? 4 : 1);
        var c0 = new Vector2I(Mathf.FloorToInt((float)tile.X / cs), Mathf.FloorToInt((float)tile.Y / cs));
        for (int dy = -r; dy <= r; dy++)
            for (int dx = -r; dx <= r; dx++)
                if (LakeOfCell(new Vector2I(c0.X + dx, c0.Y + dy)) is { } l && (l.Generation != 3 || l.Owner == new Vector2I(c0.X+dx,c0.Y+dy)) && l.Centre.DistanceTo(new Vector2(tile.X + 0.5f, tile.Y + 0.5f)) <= radiusTiles + l.Reach)
                    yield return l;
    }

    /// <summary>The depth at a world tile: the one query for land, bank, shallow and deep water (T09).</summary>
    public WaterDepth DepthAt(int tx, int ty) => DepthOf(TileAt(tx, ty));

    /// <summary>The depth under a world pixel.</summary>
    public WaterDepth DepthAtPixel(Vector2 p) { var t = TileOfPixel(p); return DepthAt(t.X, t.Y); }

    /// <summary>The depth a ground kind means: the creek's ford and a lake's rim are shallow, open water is deep.</summary>
    public static WaterDepth DepthOf(TileKind k) => k switch
    {
        TileKind.Water => WaterDepth.Deep,
        TileKind.Ford => WaterDepth.Shallow,
        TileKind.Bank => WaterDepth.Bank,
        _ => WaterDepth.Land,
    };

    // the ground a lake gives a tile, or null when it is not a lake's (called by TileAt, after the creek and the clearing)
    private TileKind? LakeTile(int tx, int ty)
    {
        if (!Settings.Lakes.Enabled) return null;
        var l = LakeAt(tx, ty);
        if (l == null) return null;
        return l.DepthAt(tx, ty) switch { WaterDepth.Deep => TileKind.Water, WaterDepth.Shallow => TileKind.Ford, _ => TileKind.Bank };
    }

    // one cell's lake: drawn by the seed, then checked against the waking clearing, the creek, the grove, the slope, the fixed
    // places and what an older journey saw (none of these reads TileAt, so this never recurses). Every lake stays inside its
    // own cell (its reach plus a margin), so a tile only ever asks its own cell, whatever the lake's size
    private Lake? MakeLake(Vector2I cell)
    {
        var s = Settings.Lakes;
        if (Rand01(cell.X, cell.Y, 700) >= s.Chance) return null;
        if (s.SizeClasses.Count == 0 || _lakeLegacy.Contains(cell)) return MakeLakeV1(cell);
        return MakeLakeV2(cell);
    }

    // T09's lake, unchanged (generation 1): an older journey's cells keep it, so what it saw keeps its exact outline
    private Lake? MakeLakeV1(Vector2I cell)
    {
        var s = Settings.Lakes;
        int salt = 700;
        float radius = Mathf.Lerp(s.RadiusMin, s.RadiusMax, Rand01(cell.X, cell.Y, salt + 1));
        float wob = Mathf.Clamp(s.Wobble, 0, 0.4f);
        float a1 = wob * (0.4f + 0.6f * Rand01(cell.X, cell.Y, salt + 2)), a2 = wob * 0.6f * Rand01(cell.X, cell.Y, salt + 3), a3 = wob * 0.35f * Rand01(cell.X, cell.Y, salt + 4);
        var probe = new Lake { Radius = radius, Bank = s.BankWidth, InletExtra = s.InletExtra, A1 = a1, A2 = a2, A3 = a3 };
        int cs = LakeCellTiles;
        float margin = probe.Reach + 2;
        float span = Math.Max(0, cs - 2 * margin);
        var centre = new Vector2(cell.X * cs + margin + Rand01(cell.X, cell.Y, salt + 8) * span, cell.Y * cs + margin + Rand01(cell.X, cell.Y, salt + 9) * span);
        var lake = new Lake
        {
            Id = $"lago@{cell.X},{cell.Y}", Generation = 1,
            Radius = radius, Shallow = s.ShallowBand, Bank = s.BankWidth, InletExtra = s.InletExtra, DiveMargin = s.DiveMargin,
            A1 = a1, A2 = a2, A3 = a3,
            P1 = Rand01(cell.X, cell.Y, salt + 5) * Mathf.Tau, P2 = Rand01(cell.X, cell.Y, salt + 6) * Mathf.Tau, P3 = Rand01(cell.X, cell.Y, salt + 7) * Mathf.Tau,
            Centre = centre,
            Inlets = Angles(cell, salt + 10, Math.Clamp(s.Inlets, 0, 3)), Reeds = Angles(cell, salt + 20, Math.Clamp(s.ReedPatches, 0, 5)),
            View = Rand01(cell.X, cell.Y, salt + 30) * Mathf.Tau,
        };
        return LakeFits(lake) ? lake : null;
    }

    // T13 (generation 2): a size class drawn by its weight (seed + cell), a radius inside the class, the outline, inlets and
    // reeds of the class; a lake too big for its cell shrinks to fit; one that is refused tries the smaller classes
    private Lake? MakeLakeV2(Vector2I cell)
    {
        var s = Settings.Lakes;
        var classes = s.SizeClasses;
        float total = 0;
        foreach (var c in classes) total += Math.Max(0, c.Weight);
        if (total <= 0) return MakeLakeV1(cell);
        float pick = Rand01(cell.X, cell.Y, 741) * total;
        int chosen = classes.Count - 1;
        for (int i = 0; i < classes.Count; i++) { pick -= Math.Max(0, classes[i].Weight); if (pick < 0) { chosen = i; break; } }
        for (int i = chosen; i >= 0; i--)
        {
            if (i != chosen && classes[i].Weight <= 0) continue;
            var lake = LakeOfClass(cell, classes[i]);
            if (lake != null && LakeFits(lake)) return lake;
            if (!s.FallbackSmaller) break;
        }
        return null;
    }

    // one lake of a size class in a cell (generation 2), before the checks
    private Lake? LakeOfClass(Vector2I cell, LakeSizeClass k)
    {
        var s = Settings.Lakes;
        int salt = 740;
        float wob = Mathf.Clamp(k.Wobble >= 0 ? k.Wobble : s.Wobble, 0, 0.4f);
        float shallow = k.ShallowBand >= 0 ? k.ShallowBand : s.ShallowBand;
        float inletExtra = k.InletExtra >= 0 ? k.InletExtra : s.InletExtra;
        int inlets = Math.Clamp(k.Inlets >= 0 ? k.Inlets : s.Inlets, 0, 3), reeds = Math.Clamp(k.ReedPatches >= 0 ? k.ReedPatches : s.ReedPatches, 0, 5);
        float a1 = wob * (0.4f + 0.6f * Rand01(cell.X, cell.Y, salt + 2)), a2 = wob * 0.6f * Rand01(cell.X, cell.Y, salt + 3), a3 = wob * 0.35f * Rand01(cell.X, cell.Y, salt + 4);
        float radius = Mathf.Lerp(Math.Min(k.RadiusMin, k.RadiusMax), Math.Max(k.RadiusMin, k.RadiusMax), Rand01(cell.X, cell.Y, salt + 1));
        int cs = LakeCellTiles;
        float cellMargin = Math.Max(0, s.CellMargin);
        // the biggest radius whose reach (outline, inlets, bank) still fits the cell with its margin on both sides
        float wavy = 1 + Math.Abs(a1) + Math.Abs(a2) + Math.Abs(a3);
        float fit = (cs / 2f - cellMargin - inletExtra - s.BankWidth - 1) / wavy;
        if (fit < 2) return null;
        radius = Math.Min(radius, fit);
        var probe = new Lake { Radius = radius, Bank = s.BankWidth, InletExtra = inletExtra, A1 = a1, A2 = a2, A3 = a3 };
        float margin = probe.Reach + cellMargin;
        float span = Math.Max(0, cs - 2 * margin);
        var centre = new Vector2(cell.X * cs + margin + Rand01(cell.X, cell.Y, salt + 8) * span, cell.Y * cs + margin + Rand01(cell.X, cell.Y, salt + 9) * span);
        return new Lake
        {
            Id = $"lago@{cell.X},{cell.Y}", Generation = 2, SizeClass = k.Id, MapLabel = string.IsNullOrEmpty(k.MapLabel) ? "lago" : k.MapLabel,
            Radius = radius, Shallow = shallow, Bank = s.BankWidth, InletExtra = inletExtra, DiveMargin = s.DiveMargin,
            A1 = a1, A2 = a2, A3 = a3,
            P1 = Rand01(cell.X, cell.Y, salt + 5) * Mathf.Tau, P2 = Rand01(cell.X, cell.Y, salt + 6) * Mathf.Tau, P3 = Rand01(cell.X, cell.Y, salt + 7) * Mathf.Tau,
            Centre = centre,
            Inlets = Angles(cell, salt + 10, inlets), Reeds = Angles(cell, salt + 20, reeds),
            View = Rand01(cell.X, cell.Y, salt + 30) * Mathf.Tau,
        };
    }

    private float[] Angles(Vector2I cell, int salt, int n)
    {
        var a = new float[n];
        float start = Rand01(cell.X, cell.Y, salt) * Mathf.Tau;
        for (int i = 0; i < n; i++) a[i] = Mathf.Wrap(start + i * Mathf.Tau / Math.Max(1, n) + (Rand01(cell.X, cell.Y, salt + 1 + i) - 0.5f) * 0.8f, -Mathf.Pi, Mathf.Pi);
        return a;
    }

    /// <summary>
    /// The test map's lake: a lake of the seed's shape with a fixed centre and radius, placed without the checks (it replaces
    /// whatever lake its cell had). Call before any chunk is made. Returns it.
    /// </summary>
    public Lake PinLake(Vector2 centre, float radius)
    {
        var s = Settings.Lakes;
        int cs = LakeCellTiles;
        var cell = new Vector2I(Mathf.FloorToInt(centre.X / cs), Mathf.FloorToInt(centre.Y / cs));
        float wob = Mathf.Clamp(s.Wobble, 0, 0.4f);
        var lake = new Lake
        {
            Id = $"lago@{cell.X},{cell.Y}", Centre = centre, Radius = radius, Shallow = s.ShallowBand, Bank = s.BankWidth, InletExtra = s.InletExtra, DiveMargin = s.DiveMargin,
            A1 = wob * 0.8f, A2 = wob * 0.4f, A3 = wob * 0.2f, P1 = 0.7f, P2 = 2.1f, P3 = 4.0f,
            Inlets = new[] { 0.3f, -2.4f }, Reeds = new[] { 1.6f, -0.9f, 2.9f }, View = -Mathf.Pi / 2, Pinned = true,
        };
        lock (_lakeLock) { _pinned[cell] = lake; _lakes.Clear(); }
        return lake;
    }

    private bool LakeFits(Lake l)
    {
        var s = Settings.Lakes;
        float reach = l.Reach;
        // far from the waking spot
        if (l.Centre.Length() - reach < s.MinStartChunks * Settings.ChunkTiles) return false;
        // clear of the creek and its bank, on every row the lake spans
        for (int ty = Mathf.FloorToInt(l.Centre.Y - reach); ty <= Mathf.CeilToInt(l.Centre.Y + reach); ty++)
        {
            float creek = CreekX(ty);
            float dy = Mathf.Abs(ty + 0.5f - l.Centre.Y);
            if (dy > reach) continue;
            float half = Mathf.Sqrt(reach * reach - dy * dy);
            float gap = Mathf.Abs(creek - l.Centre.X) - half;
            if (l.Generation == 3 && gap >= Settings.BankWidth + Math.Max(s.CreekGap,s.Hydrography.CreekReserve)
                + Settings.CreekHalfWidth*Math.Max(1,Settings.CreekWidthMultiplier) + Math.Abs(Settings.CreekWidthVariation) + 1) continue;
            if (gap < CreekReachAt(ty).HalfWidth + Settings.BankWidth + (l.Generation == 3 ? Math.Max(s.CreekGap,s.Hydrography.CreekReserve) : s.CreekGap)) return false;
        }
        // clear of the grove and of the wolves' slope (when they are placed)
        if (GroveAnchor is { } g && new Vector2(g.X + 0.5f, g.Y + 0.5f).DistanceTo(l.Centre) < reach + Settings.Grove.Radius + Settings.Grove.ClearMargin + s.PlaceGap) return false;
        if (DenAnchor is { } d && new Vector2(d.X + 0.5f, d.Y + 0.5f).DistanceTo(l.Centre) < reach + Settings.WolfDen.Radius + Settings.WolfDen.ClearMargin + s.PlaceGap) return false;
        // clear of fixed places, stamped ground (the test map) and the chunks an older journey already knows
        if (l.Generation == 3) return BasinClear(l);
        int r = Mathf.CeilToInt(reach);
        int cx = Mathf.FloorToInt(l.Centre.X), cy = Mathf.FloorToInt(l.Centre.Y);
        for (int dy = -r; dy <= r; dy++)
            for (int dx = -r; dx <= r; dx++)
            {
                if (dx * dx + dy * dy > (reach + 1) * (reach + 1)) continue;
                var t = new Vector2I(cx + dx, cy + dy);
                if (_forced.ContainsKey(t) || _stampTiles.ContainsKey(t)) return false;
                if (_lakeBlocked.Count > 0 && _lakeBlocked.Contains(ChunkOfTile(t.X, t.Y))) return false;
            }
        return true;
    }
}
