using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Godot;
using SpiritOfMurin.Elements;

namespace SpiritOfMurin.World;

/// <summary>T10: the kinds of place below the surface (the habitat their large veins name).</summary>
public enum PlaceKind
{
    /// <summary>A cave (T11): fauna of its own, large veins ("caverna").</summary>
    Caverna,
    /// <summary>A treasure dungeon (T12): rooms, traps, chests ("dungeon").</summary>
    Dungeon,
    /// <summary>A tomb ("tumulo"), like the prologue's master's.</summary>
    Tumulo,
}

/// <summary>
/// T10 — one underground place and its mouth on the surface: a stable id, the kind, the surface tile of its entrance, the
/// scene it opens, and where and facing which way the swordsman comes back out (the same mouth). Read from
/// <c>assets/data/lugares/lugares.json</c> (the T11 cave is the first one); the generator never moves it.
/// </summary>
public sealed class PlaceDef
{
    /// <summary>Stable id ("caverna_encosta"): the key of its saved state. Never changes once published.</summary>
    public string Id { get; set; } = "";
    /// <summary>Name shown to the player.</summary>
    public string Name { get; set; } = "";
    /// <summary>"caverna", "dungeon" or "tumulo".</summary>
    public string Kind { get; set; } = "caverna";
    /// <summary>The scene the place opens (res://…tscn).</summary>
    public string Scene { get; set; } = "";
    /// <summary>The entrance's surface tile [tx, ty] (the mouth), or the anchor the region resolves it from ("encosta": the wolves' slope).</summary>
    public int[] Tile { get; set; } = { 0, 0 };
    /// <summary>Where the entrance is placed when <see cref="Tile"/> is relative: "" (absolute), "encosta" (from the Encosta Cinzenta).</summary>
    public string Anchor { get; set; } = "";
    /// <summary>The direction the swordsman faces coming out [x, y] (e.g. [0, 1]: down the slope).</summary>
    public float[] Exit { get; set; } = { 0, 1 };
    /// <summary>How far (px) from the mouth's centre the swordsman stands when he comes out (along <see cref="Exit"/>).</summary>
    public float ExitDistance { get; set; } = 26;
    /// <summary>Another place this one leads to (the T11 cave's sealed passage to the T12 dungeon), or empty.</summary>
    public string LeadsTo { get; set; } = "";

    /// <summary>T11: the cave's size ("pequena", "media", "grande").</summary>
    public string Size { get; set; } = "pequena";
    /// <summary>T11: what seals its deep passage ("ki", "desmoronamento", "grade").</summary>
    public string Seal { get; set; } = "ki";
    /// <summary>T11: the id of its deep passage (the sealed way to <see cref="LeadsTo"/>): "&lt;id&gt;/passagem_funda".</summary>
    public string PassageId => Id + "/passagem_funda";

    /// <summary>The kind as an enum.</summary>
    public PlaceKind KindNow => Kind switch { "dungeon" => PlaceKind.Dungeon, "tumulo" => PlaceKind.Tumulo, _ => PlaceKind.Caverna };
    /// <summary>The habitat its large veins use ("caverna", "dungeon", "tumulo").</summary>
    public string VeinHabitat => KindNow switch { PlaceKind.Dungeon => "dungeon", PlaceKind.Tumulo => "tumulo", _ => "caverna" };
}

/// <summary>
/// T10 — what changed inside one underground place (its own memory, like the Planície's <c>WorldState</c>): what was
/// collected, which veins took how much pickaxe work, what was opened (chests, doors, shortcuts), what was disarmed, which
/// creatures died, which rooms were seen. Saved per place in the journey (<c>SaveData.Places</c>); a reward is given once.
/// </summary>
public sealed class PlaceState
{
    /// <summary>Ids of things collected.</summary>
    public List<string> Collected { get; set; } = new();
    /// <summary>Pickaxe work per vein id (a large vein half mined stays half mined).</summary>
    public Dictionary<string, float> Worked { get; set; } = new();
    /// <summary>Ids of chests, doors and shortcuts opened.</summary>
    public List<string> Opened { get; set; } = new();
    /// <summary>Ids of traps disarmed.</summary>
    public List<string> Disarmed { get; set; } = new();
    /// <summary>Ids of creatures killed.</summary>
    public List<string> Dead { get; set; } = new();
    /// <summary>Ids of rooms seen.</summary>
    public List<string> Seen { get; set; } = new();
    /// <summary>True once the swordsman went in.</summary>
    public bool Visited { get; set; }

    /// <summary>Marks an id in a list once; false when it already was there (no second reward).</summary>
    public static bool Mark(List<string> list, string id) { if (list.Contains(id)) return false; list.Add(id); return true; }
}

/// <summary>
/// T10 — the underground places of a journey: their data, their saved states, and the trip in and out. The surface keeps
/// the mouths protected (no digging, no lake, no sign on them). How to build an entrance and send the swordsman back out of
/// the same mouth: <c>design/gdd/escavacao.md</c> → "Lugares subterrâneos".
/// </summary>
public sealed class Underground
{
    /// <summary>Default file.</summary>
    public const string DefaultPath = "res://assets/data/lugares/lugares.json";

    /// <summary>The places, by id.</summary>
    public Dictionary<string, PlaceDef> Places { get; } = new();

    /// <summary>The saved state of each place visited (by id).</summary>
    public Dictionary<string, PlaceState> States { get; private set; } = new();

    /// <summary>The place the swordsman is inside now ("" on the surface).</summary>
    public string Inside { get; private set; } = "";

    /// <summary>The surface tile of each place's mouth, once the region resolved it (anchored places need the generator).</summary>
    public Dictionary<string, Vector2I> Mouths { get; } = new();

    private sealed class FileData { public List<PlaceDef> Places { get; set; } = new(); }

    /// <summary>Reads the places from JSON text.</summary>
    public static Underground Parse(string json)
    {
        var u = new Underground();
        var f = JsonSerializer.Deserialize<FileData>(json, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower }) ?? new FileData();
        foreach (var p in f.Places.Where(p => p.Id.Length > 0)) u.Places[p.Id] = p;
        return u;
    }

    /// <summary>Loads the places (none when the file is missing).</summary>
    public static Underground Load(string path = DefaultPath) => Godot.FileAccess.FileExists(path) ? Parse(Godot.FileAccess.GetFileAsString(path)) : new Underground();

    /// <summary>T11: registers a place the seed made (a generated cave) with its mouth; one already known is kept.</summary>
    public PlaceDef Ensure(PlaceDef p, Vector2I mouth)
    {
        if (!Places.TryGetValue(p.Id, out var known)) Places[p.Id] = known = p;
        Mouths[p.Id] = mouth;
        return known;
    }

    /// <summary>Resolves the mouths: an absolute tile as is, an anchored one from <paramref name="anchor"/> (null = not placed yet).</summary>
    public void ResolveMouths(System.Func<string, Vector2I?> anchor)
    {
        Mouths.Clear();
        foreach (var p in Places.Values)
        {
            var t = new Vector2I(p.Tile.Length > 0 ? p.Tile[0] : 0, p.Tile.Length > 1 ? p.Tile[1] : 0);
            if (p.Anchor.Length == 0) { Mouths[p.Id] = t; continue; }
            if (anchor(p.Anchor) is { } a) Mouths[p.Id] = a + t;
        }
    }

    /// <summary>True when a surface tile is (or touches) a mouth: the shovel, the signs and the lakes leave it alone.</summary>
    public bool IsMouth(Vector2I tile) => Mouths.Values.Any(m => System.Math.Abs(m.X - tile.X) <= 1 && System.Math.Abs(m.Y - tile.Y) <= 1);

    /// <summary>The state of a place (created on first use).</summary>
    public PlaceState StateOf(string placeId) => States.TryGetValue(placeId, out var s) ? s : States[placeId] = new PlaceState();

    /// <summary>
    /// Going in: records the place as visited and returns the scene to open (null for an unknown place). The surface's own
    /// state is saved by the region before the change of scene, as when meditating.
    /// </summary>
    public string? Enter(string placeId)
    {
        if (!Places.TryGetValue(placeId, out var p)) return null;
        StateOf(placeId).Visited = true;
        Inside = placeId;
        return p.Scene;
    }

    /// <summary>
    /// Coming out: where the swordsman stands (world px) and which way he faces, by the same mouth he went in, from the
    /// mouth's tile, the exit direction and distance. Null when the place or its mouth is unknown.
    /// </summary>
    public (Vector2 At, Vector2 Facing)? Leave(string placeId, int tileSize)
    {
        Inside = "";
        if (!Places.TryGetValue(placeId, out var p) || !Mouths.TryGetValue(placeId, out var m)) return null;
        var dir = new Vector2(p.Exit.Length > 0 ? p.Exit[0] : 0, p.Exit.Length > 1 ? p.Exit[1] : 1);
        dir = dir.LengthSquared() > 0.001f ? dir.Normalized() : Vector2.Down;
        var centre = new Vector2((m.X + 0.5f) * tileSize, (m.Y + 0.5f) * tileSize);
        return (centre + dir * p.ExitDistance, dir);
    }

    /// <summary>Saved form: the states by place, and where the swordsman is.</summary>
    public (Dictionary<string, PlaceState> States, string Inside) Snapshot() => (States.ToDictionary(kv => kv.Key, kv => kv.Value), Inside);

    /// <summary>Restores the states (older journeys: none, on the surface).</summary>
    public void Restore(Dictionary<string, PlaceState>? states, string? inside)
    {
        States = states != null ? new Dictionary<string, PlaceState>(states) : new();
        Inside = inside ?? "";
    }

    /// <summary>
    /// The large veins a place of <paramref name="kind"/> may hold (the elements whose habitats name "caverna", "dungeon" or
    /// "tumulo": the 12 materials' <c>minerio_*_grande.json</c>), picked with a roll in [0, 1) fixed by the seed and the spot.
    /// </summary>
    public static ElementDef? LargeVein(ElementCatalog catalog, PlaceKind kind, float roll)
    {
        string habitat = kind switch { PlaceKind.Dungeon => "dungeon", PlaceKind.Tumulo => "tumulo", _ => "caverna" };
        return catalog.Pick("rocha", habitat, roll, e => e.Veined);
    }
}
