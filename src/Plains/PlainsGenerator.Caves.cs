using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using SpiritOfMurin.Caves;

namespace SpiritOfMurin.Plains;

/// <summary>T11: a cave's mouth on the Planície (pure data, fixed by the seed): its id, name, the tile of its recess, size and seal.</summary>
public sealed class CaveMouth
{
    /// <summary>Stable id: "gruta_do_eco" for the first, "caverna@tx,ty" for the others.</summary>
    public string Id { get; init; } = "";
    /// <summary>The name shown and written on the map.</summary>
    public string Name { get; init; } = "";
    /// <summary>The recess's tile (the threshold is its bottom edge; the rock rises above it, the apron lies below).</summary>
    public Vector2I Tile { get; init; }
    /// <summary>"pequena", "media" or "grande".</summary>
    public string Size { get; init; } = "pequena";
    /// <summary>What seals its deep passage: "ki", "desmoronamento", "grade".</summary>
    public string Seal { get; init; } = "ki";
    /// <summary>True for the Gruta do Eco.</summary>
    public bool First { get; init; }

    /// <summary>The threshold's point (world px): the middle of the recess's bottom edge.</summary>
    public Vector2 Threshold(int tileSize) => new((Tile.X + 0.5f) * tileSize, (Tile.Y + 1) * tileSize);
}

/// <summary>
/// T11 — the cave mouths: the Gruta do Eco 3–5 blocks from the waking spot and, one per cell of blocks, the other caves,
/// each on a rocky rise that fits (no creek, lake, grove, wolves' slope, burrow, den, fixed place, or a block an older
/// journey knows). A mouth's footprint holds no other object, and the shovel and the signs leave it alone. Pure: seed +
/// tile, plus the blocked chunks and the first cave's tile kept in the save.
/// </summary>
public sealed partial class PlainsGenerator
{
    /// <summary>The caves' numbers.</summary>
    public CaveSettings Caves { get; set; } = CaveSettings.Current;

    private HashSet<Vector2I> _caveBlocked = new();
    private readonly Dictionary<Vector2I, CaveMouth?> _caveCells = new();
    private CaveMouth? _firstCave;
    private bool _firstResolved;
    private Vector2I? _firstSaved;

    /// <summary>The chunks where no cave may appear (an older journey's explored and touched chunks), kept in the save.</summary>
    public IReadOnlyCollection<Vector2I> CaveBlocked => _caveBlocked;

    /// <summary>Sets the blocked chunks and, when the journey already has it, the first cave's tile. Call before the first block.</summary>
    public void SetCaves(IEnumerable<Vector2I> blocked, Vector2I? firstTile)
    {
        _caveBlocked = new HashSet<Vector2I>(blocked);
        _firstSaved = firstTile;
        _caveCells.Clear(); _firstCave = null; _firstResolved = false;
        _sulcoCave = null; _sulcoResolved = false; // T12b
    }

    // the objects of a tile: a cave's mouth owns its footprint (the mouth on its recess tile, nothing else around it)
    private IEnumerable<Feature> BaseFeaturesAt(int tx, int ty)
    {
        if (CaveAt(tx, ty) is { } cave)
        {
            if (cave.Tile == new Vector2I(tx, ty))
                yield return new Feature($"cavemouth@{tx},{ty}", FeatureKind.CaveMouth, cave.Tile, cave.Threshold(Settings.TileSize), 0, Link: cave.Id);
            yield break;
        }
        foreach (var f in RawFeaturesAt(tx, ty)) yield return f;
    }

    /// <summary>The first cave (the Gruta do Eco), or null when no place fits.</summary>
    public CaveMouth? FirstCave
    {
        get
        {
            if (Empty) return null;
            if (_firstResolved) return _firstCave;
            _firstResolved = true;
            var t = _firstSaved ?? FindFirstCave();
            if (t is { } tile)
                _firstCave = new CaveMouth { Id = "gruta_do_eco", Name = "Gruta do Eco", Tile = tile, Size = Caves.FirstSize, Seal = Caves.FirstSeal, First = true };
            return _firstCave;
        }
    }

    // the first ring that fits: 3–5 blocks from the waking spot, then farther when an older journey knows all of it
    private Vector2I? FindFirstCave()
    {
        var p = Caves.Placement;
        float a0 = Rand01(0, 0, 90) * Mathf.Tau;
        foreach (var (lo, hi) in new[] { (p.FirstMinChunks, p.FirstMaxChunks), (p.FirstMaxChunks, p.FirstMaxChunks + 4) })
            for (float d = lo; d <= hi + 0.001f; d += 0.5f)
                for (int k = 0; k < 24; k++)
                {
                    float a = a0 + k * Mathf.Tau / 24;
                    var t = new Vector2I(Mathf.RoundToInt(Mathf.Cos(a) * d * Settings.ChunkTiles), Mathf.RoundToInt(Mathf.Sin(a) * d * Settings.ChunkTiles));
                    if (CaveFits(t, null)) return t;
                }
        return null;
    }

    /// <summary>The generated cave of a cell (null when the cell has none).</summary>
    public CaveMouth? CaveOfCell(Vector2I cell)
    {
        if (Empty) return null;
        if (_caveCells.TryGetValue(cell, out var c)) return c;
        _caveCells[cell] = null; // no recursion while it is being placed
        c = PlaceCellCave(cell);
        _caveCells[cell] = c;
        return c;
    }

    private CaveMouth? PlaceCellCave(Vector2I cell)
    {
        var p = Caves.Placement;
        int size = Mathf.Max(2, p.CellChunks) * Settings.ChunkTiles;
        var centre = new Vector2((cell.X + 0.5f) * size, (cell.Y + 0.5f) * size);
        if (centre.Length() < p.MinStartChunks * Settings.ChunkTiles) return null;
        uint h = Hash(Seed, cell.X, cell.Y, 91);
        if ((h >> 8) / 16777216f >= p.Chance) return null;
        var first = FirstCave;
        for (int k = 0; k < 14; k++)
        {
            uint g = Hash(Seed, cell.X, cell.Y, 92 + k);
            var t = new Vector2I(cell.X * size + 6 + (int)(g % (uint)(size - 12)), cell.Y * size + 6 + (int)((g >> 12) % (uint)(size - 12)));
            if (first != null && (t - first.Tile).Length() < 24) continue;
            if (!CaveFits(t, cell)) continue;
            string sizeId = PickSize(Hash(Seed, t.X, t.Y, 93));
            string seal = PickSeal(Hash(Seed, t.X, t.Y, 94));
            return new CaveMouth { Id = $"caverna@{t.X},{t.Y}", Name = CaveName(t), Tile = t, Size = sizeId, Seal = seal };
        }
        return null;
    }

    private string PickSize(uint h)
    {
        var all = Caves.Sizes.OrderBy(kv => kv.Key, StringComparer.Ordinal).ToList();
        float total = all.Sum(kv => Mathf.Max(0, kv.Value.Weight)), r = (h >> 8) / 16777216f * total;
        foreach (var (id, s) in all) { r -= Mathf.Max(0, s.Weight); if (r < 0) return id; }
        return all.Count > 0 ? all[^1].Key : "pequena";
    }

    private string PickSeal(uint h)
    {
        var all = Caves.Seals.OrderBy(kv => kv.Key, StringComparer.Ordinal).ToList();
        float total = all.Sum(kv => Mathf.Max(0, kv.Value)), r = (h >> 8) / 16777216f * total;
        foreach (var (id, w) in all) { r -= Mathf.Max(0, w); if (r < 0) return id; }
        return "ki";
    }

    private CaveMouth? _sulcoCave;
    private bool _sulcoResolved;

    /// <summary>
    /// T12b: the generated cave whose deep passage leads to the Masmorra do Sulco: among the caves with a grate (<c>grade</c>),
    /// medium or large, the one nearest the clearing (searched over <c>cells</c> cells round it, nearest first). Fixed by the seed
    /// and the journey's blocked chunks; null when none fits. The others keep their seals and clues.
    /// </summary>
    public CaveMouth? SulcoCave
    {
        get
        {
            if (Empty) return null;
            if (_sulcoResolved) return _sulcoCave;
            _sulcoResolved = true;
            const int cells = 4;
            float best = float.MaxValue;
            for (int cy = -cells; cy < cells; cy++)
                for (int cx = -cells; cx < cells; cx++)
                {
                    if (CaveOfCell(new Vector2I(cx, cy)) is not { } c || c.Seal != "grade" || c.Size is not ("media" or "grande")) continue;
                    float d = c.Tile.LengthSquared();
                    if (d < best || d == best && string.CompareOrdinal(c.Id, _sulcoCave?.Id) < 0) { best = d; _sulcoCave = c; }
                }
            return _sulcoCave;
        }
    }

    /// <summary>A generated cave's name, fixed by its tile ("Toca do Gotejo").</summary>
    public string CaveName(Vector2I t)
    {
        var heads = Caves.NameHeads.Count > 0 ? Caves.NameHeads : new List<string> { "Gruta" };
        var tails = Caves.NameTails.Count > 0 ? Caves.NameTails : new List<string> { "da Pedra" };
        uint h = Hash(Seed, t.X, t.Y, 95);
        return $"{heads[(int)(h % (uint)heads.Count)]} {tails[(int)((h >> 10) % (uint)tails.Count)]}";
    }

    /// <summary>The cave whose footprint holds the tile (the rock rows above the recess and the apron below it), or null.</summary>
    public CaveMouth? CaveAt(int tx, int ty)
    {
        if (FirstCave is { } f && InFootprint(f.Tile, tx, ty)) return f;
        int size = Mathf.Max(2, Caves.Placement.CellChunks) * Settings.ChunkTiles;
        int cx = Mathf.FloorToInt((float)tx / size), cy = Mathf.FloorToInt((float)ty / size);
        for (int dy = -1; dy <= 1; dy++)
            for (int dx = -1; dx <= 1; dx++)
            {
                var c = CaveOfCell(new Vector2I(cx + dx, cy + dy));
                if (c != null && InFootprint(c.Tile, tx, ty)) return c;
            }
        return null;
    }

    /// <summary>Every cave mouth within <paramref name="radiusTiles"/> of a tile (the first and the generated ones).</summary>
    public IEnumerable<CaveMouth> CavesNear(Vector2I tile, float radiusTiles)
    {
        if (FirstCave is { } f && (f.Tile - tile).Length() <= radiusTiles) yield return f;
        int size = Mathf.Max(2, Caves.Placement.CellChunks) * Settings.ChunkTiles;
        int r = Mathf.CeilToInt(radiusTiles / size) + 1, cx = Mathf.FloorToInt((float)tile.X / size), cy = Mathf.FloorToInt((float)tile.Y / size);
        for (int dy = -r; dy <= r; dy++)
            for (int dx = -r; dx <= r; dx++)
                if (CaveOfCell(new Vector2I(cx + dx, cy + dy)) is { } c && (c.Tile - tile).Length() <= radiusTiles) yield return c;
    }

    /// <summary>The cave with that id (the first, or "caverna@tx,ty"), or null.</summary>
    public CaveMouth? CaveById(string id)
    {
        if (FirstCave is { } f && f.Id == id) return f;
        if (!id.StartsWith("caverna@")) return null;
        var p = id[8..].Split(',');
        if (p.Length != 2 || !int.TryParse(p[0], out int x) || !int.TryParse(p[1], out int y)) return null;
        var c = CaveAt(x, y);
        return c != null && c.Id == id ? c : null;
    }

    private bool InFootprint(Vector2I a, int tx, int ty) => Math.Abs(tx - a.X) <= Caves.Placement.HalfWidth && ty >= a.Y - 3 && ty <= a.Y + 2;

    // a mouth fits when its footprint and a gap around it are open, dry, free ground nobody else claims
    private bool CaveFits(Vector2I a, Vector2I? ownCell)
    {
        var p = Caves.Placement;
        if (StartDistance(a.X, a.Y) < Settings.ClearingRadius + 6) return false;
        int hw = p.HalfWidth, gap = Mathf.CeilToInt(p.Gap);
        if (NearCreek(a.X, a.Y, hw + p.Gap)) return false;
        if (GroveDistance(a.X, a.Y) <= Settings.Grove.Radius + hw + p.Gap) return false;
        if (DenDistance(a.X, a.Y) <= Settings.WolfDen.Radius + hw + p.Gap) return false;
        for (int dy = -3 - gap; dy <= 2 + gap; dy++)
            for (int dx = -hw - gap; dx <= hw + gap; dx++)
                if (LakeAt(a.X + dx, a.Y + dy) != null) return false;
        for (int dy = -3; dy <= 2; dy++)
            for (int dx = -hw; dx <= hw; dx++)
            {
                var t = new Vector2I(a.X + dx, a.Y + dy);
                if (IsForced(t) || _caveBlocked.Contains(ChunkOfTile(t.X, t.Y)) || IsFoxDen(t.X, t.Y)) return false;
                if (TileAt(t.X, t.Y) is not (TileKind.Grass or TileKind.BushGrass or TileKind.Mud)) return false;
                foreach (var f in RawFeaturesAt(t.X, t.Y))
                    if (f.Kind is not (FeatureKind.Flint or FeatureKind.Branch or FeatureKind.Pine or FeatureKind.Boulder or FeatureKind.Bush or FeatureKind.Bamboo
                        or FeatureKind.Herb or FeatureKind.Root or FeatureKind.Rooted or FeatureKind.Hawk or FeatureKind.Track)) return false;
            }
        return true;
    }
}
