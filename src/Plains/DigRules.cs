using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Godot;
using SpiritOfMurin.Elements;

namespace SpiritOfMurin.Plains;

/// <summary>T10: the soil of one habitat: how many shovel strikes (of power 1) open a hole there.</summary>
public sealed class SoilDef
{
    /// <summary>Strikes of power 1 to open the hole.</summary>
    public float Strikes { get; set; } = 2;
}

/// <summary>T10: how often a habitat's empty tiles show a sign, and how many of them are mineral.</summary>
public sealed class SignChanceDef
{
    /// <summary>Chance (0-1) that an empty tile shows a sign.</summary>
    public float Chance { get; set; }
    /// <summary>Share (0-1) of the signs that are mineral (pebbles at a crack); the rest are vegetal (soft earth with a root).</summary>
    public float Mineral { get; set; } = 0.5f;
}

/// <summary>T10: a loose find with its weight among the others and how many come.</summary>
public sealed class DigItemDef
{
    /// <summary>Item id (plains_items.json; "moedas" goes to the purse).</summary>
    public string Item { get; set; } = "";
    /// <summary>Fewest given.</summary>
    public int Min { get; set; } = 1;
    /// <summary>Most given.</summary>
    public int Max { get; set; } = 1;
    /// <summary>Weight among the table's choices.</summary>
    public float Weight { get; set; } = 1;
}

/// <summary>T10: what one kind of spot hides (a mineral sign, a vegetal sign, a spot with no sign).</summary>
public sealed class FindTableDef
{
    /// <summary>Weight of a buried vein (the habitat's table in <see cref="DigSettings.Veins"/> says which).</summary>
    public float Vein { get; set; }
    /// <summary>Weight of finding nothing but earth.</summary>
    public float Nothing { get; set; }
    /// <summary>The loose finds.</summary>
    public List<DigItemDef> Items { get; set; } = new();
    /// <summary>Extra finds: chance + per_sor × SOR, rolled once per spot (the T05 rule).</summary>
    public List<BonusDef> Bonus { get; set; } = new();
}

/// <summary>T10: the grades of Rastreamento and Erboristeria that read a sign better.</summary>
public sealed class DigReadDef
{
    /// <summary>Grade that tells a vegetal sign from a mineral one.</summary>
    public int KindGrade { get; set; } = 1;
    /// <summary>Rastreamento grade that names what waits below.</summary>
    public int FindGrade { get; set; } = 2;
}

/// <summary>T10: where the Pá Velha lies (near the boar's mud).</summary>
public sealed class OldShovelDef
{
    /// <summary>How far (tiles) from the mud's anchor a free tile is looked for.</summary>
    public int SearchTiles { get; set; } = 4;
    /// <summary>The first tile tried, relative to the mud's anchor.</summary>
    public int[] Offset { get; set; } = { 3, -2 };
}

/// <summary>
/// T10 — the numbers of digging with the shovel, from <c>res://assets/data/plains/plains_escavacao.json</c>: the soils, the
/// signs per habitat, what each spot hides (with the buried veins per habitat), how a sign is read, when an empty hole
/// closes and where the Pá Velha lies. Rules: <c>design/gdd/escavacao.md</c>.
/// </summary>
public sealed class DigSettings
{
    /// <summary>Default file.</summary>
    public const string DefaultPath = "res://assets/data/plains/plains_escavacao.json";

    /// <summary>Soil per habitat ("grass", "bank", "mud", "bushes", "encosta", "orvalho"); a habitat missing here is not dug.</summary>
    public Dictionary<string, SoilDef> Soil { get; set; } = new();
    /// <summary>Signs per habitat.</summary>
    public Dictionary<string, SignChanceDef> Signs { get; set; } = new();
    /// <summary>No sign closer than this (tiles) to the waking spot.</summary>
    public float MinStartTiles { get; set; } = 8;
    /// <summary>The clearing plus this margin (tiles) is never dug.</summary>
    public float ClearingMarginTiles { get; set; } = 1.5f;
    /// <summary>The find tables: "mineral", "vegetal", "free".</summary>
    public Dictionary<string, FindTableDef> Finds { get; set; } = new();
    /// <summary>The buried veins per habitat: element id → weight.</summary>
    public Dictionary<string, Dictionary<string, float>> Veins { get; set; } = new();
    /// <summary>How a sign is read.</summary>
    public DigReadDef Read { get; set; } = new();
    /// <summary>Game days until an emptied hole with no vein turns back into settled earth.</summary>
    public float CloseAfterDays { get; set; } = 3;
    /// <summary>Where the Pá Velha lies.</summary>
    public OldShovelDef OldShovel { get; set; } = new();
    /// <summary>XP when a spot gives something (a loose find, a vein uncovered).</summary>
    public int XpFound { get; set; } = 2;

    /// <summary>Parses the settings.</summary>
    public static DigSettings Parse(string json) => JsonSerializer.Deserialize<DigSettings>(json, PlainsGenSettings.Json) ?? new DigSettings();

    /// <summary>Loads the settings (defaults when the file is missing).</summary>
    public static DigSettings Load(string path = DefaultPath) => Godot.FileAccess.FileExists(path) ? Parse(Godot.FileAccess.GetFileAsString(path)) : new DigSettings();

    private static DigSettings? _current;
    /// <summary>The settings in use (loaded once).</summary>
    public static DigSettings Current { get => _current ??= Load(); set => _current = value; }

    /// <summary>Reads the file again.</summary>
    public static void Reload() => _current = Load();
}

/// <summary>T10: the kind of sign on the ground.</summary>
public enum DigSign
{
    /// <summary>No sign (a spot dug anywhere).</summary>
    None,
    /// <summary>Soft earth with a root showing: something of plants below.</summary>
    Vegetal,
    /// <summary>Coloured pebbles at the edge of a crack: stone or ore below.</summary>
    Mineral,
}

/// <summary>T10: the state of a dig spot.</summary>
public enum DigStage
{
    /// <summary>Untouched ground (a sign may show).</summary>
    Intact,
    /// <summary>Digging started: a scraped mark, the work kept.</summary>
    Started,
    /// <summary>The find is uncovered: a loose thing to pick up or a vein to mine.</summary>
    Revealed,
    /// <summary>Nothing left (picked up, mined out, or only earth).</summary>
    Exhausted,
}

/// <summary>
/// T10: what a spot hides, fixed by the seed and the spot's id: a vein (an element id), loose items, or nothing.
/// </summary>
public readonly record struct DigFind(string Vein, string Item, int Count)
{
    /// <summary>Nothing but earth.</summary>
    public static readonly DigFind Nothing = new("", "", 0);
    /// <summary>True for a buried vein.</summary>
    public bool IsVein => Vein.Length > 0;
    /// <summary>True when there is nothing.</summary>
    public bool IsNothing => Vein.Length == 0 && (Item.Length == 0 || Count <= 0);
    /// <summary>Saved form ("veio:id", "item:id:n" or "").</summary>
    public string Code => IsVein ? "veio:" + Vein : IsNothing ? "" : $"item:{Item}:{Count}";

    /// <summary>Reads the saved form.</summary>
    public static DigFind Parse(string code)
    {
        if (code.StartsWith("veio:")) return new DigFind(code[5..], "", 0);
        var p = code.Split(':');
        return p.Length == 3 && p[0] == "item" && int.TryParse(p[2], out int n) ? new DigFind("", p[1], n) : Nothing;
    }
}

/// <summary>
/// T10 — the pure rules of digging (no nodes): which ground the shovel opens and why it refuses, what a spot hides,
/// how a sign reads with Rastreamento and Erboristeria and when an emptied hole closes. Every roll is fixed by (seed,
/// spot id), so reopening the bag, changing tools, meditating or coming back to the block keeps the same find, and more
/// SOR can only add a bonus.
/// </summary>
public static class DigRules
{
    /// <summary>The id of the dig spot of a tile ("dig@tx,ty"): one spot per tile.</summary>
    public static string SpotId(Vector2I tile) => $"dig@{tile.X},{tile.Y}";

    /// <summary>The place id of the vein a spot uncovers ("veio@tx,ty"): the key of its pickaxe work.</summary>
    public static string VeinId(Vector2I tile) => $"veio@{tile.X},{tile.Y}";

    /// <summary>The tile of a spot or vein id, or null.</summary>
    public static Vector2I? TileOf(string id)
    {
        int at = id.IndexOf('@'), comma = id.IndexOf(',');
        if (at < 0 || comma < at) return null;
        return int.TryParse(id[(at + 1)..comma], out int x) && int.TryParse(id[(comma + 1)..], out int y) ? new Vector2I(x, y) : null;
    }

    /// <summary>Strikes of a tool of <paramref name="power"/> to open the hole in <paramref name="habitat"/> (0 = not diggable).</summary>
    public static int StrikesFor(DigSettings s, string habitat, float power) =>
        s.Soil.TryGetValue(habitat, out var soil) ? Mathf.Max(1, Mathf.CeilToInt(soil.Strikes / Mathf.Max(0.01f, power) - 0.0001f)) : 0;

    /// <summary>The work (strikes of power 1) the soil of <paramref name="habitat"/> takes.</summary>
    public static float Toughness(DigSettings s, string habitat) => s.Soil.TryGetValue(habitat, out var soil) ? Mathf.Max(0.01f, soil.Strikes) : 0;

    /// <summary>The sign a tile shows, from two fixed rolls (0-1): whether there is one, and which kind.</summary>
    public static DigSign SignFor(DigSettings s, string habitat, float rollHas, float rollKind)
    {
        if (!s.Signs.TryGetValue(habitat, out var c) || rollHas >= c.Chance) return DigSign.None;
        return rollKind < c.Mineral ? DigSign.Mineral : DigSign.Vegetal;
    }

    /// <summary>The table for a sign ("mineral", "vegetal", "free").</summary>
    public static string TableOf(DigSign sign) => sign switch { DigSign.Mineral => "mineral", DigSign.Vegetal => "vegetal", _ => "free" };

    /// <summary>
    /// What the spot <paramref name="spotId"/> in <paramref name="habitat"/> hides under its <paramref name="sign"/>, fixed by
    /// the seed. A vein comes from the habitat's table (an element of <paramref name="catalog"/> that exists and is worked by
    /// the pickaxe); a habitat with no vein falls back to the loose finds.
    /// </summary>
    public static DigFind FindFor(DigSettings s, ElementCatalog? catalog, int seed, string spotId, string habitat, DigSign sign)
    {
        if (!s.Finds.TryGetValue(TableOf(sign), out var t)) return DigFind.Nothing;
        var veins = s.Veins.TryGetValue(habitat, out var v) ? v.Where(kv => kv.Value > 0 && (catalog == null || catalog.Get(kv.Key) is { Workable: true })).OrderBy(kv => kv.Key, System.StringComparer.Ordinal).ToList() : new();
        float vein = veins.Count > 0 ? t.Vein : 0;
        float total = vein + t.Nothing + t.Items.Sum(i => Mathf.Max(0, i.Weight));
        if (total <= 0) return DigFind.Nothing;
        float r = ResourceRules.Roll(seed, spotId, "find") * total;
        if (r < vein)
        {
            float vt = veins.Sum(kv => kv.Value), vr = ResourceRules.Roll(seed, spotId, "vein") * vt;
            foreach (var (id, w) in veins) { vr -= w; if (vr < 0) return new DigFind(id, "", 0); }
            return new DigFind(veins[^1].Key, "", 0);
        }
        r -= vein;
        if (r < t.Nothing) return DigFind.Nothing;
        r -= t.Nothing;
        foreach (var i in t.Items)
        {
            if (i.Weight <= 0) continue;
            if (r < i.Weight)
            {
                int span = Mathf.Max(0, i.Max - i.Min);
                return new DigFind("", i.Item, Mathf.Clamp(i.Min + Mathf.FloorToInt(ResourceRules.Roll(seed, spotId, "count") * (span + 1)), i.Min, Mathf.Max(i.Min, i.Max)));
            }
            r -= i.Weight;
        }
        return DigFind.Nothing;
    }

    /// <summary>The bonus finds of a spot with <paramref name="sor"/> points of SOR (each rolled once per spot; more SOR only adds).</summary>
    public static List<(string Item, int Count)> Bonus(DigSettings s, int seed, string spotId, DigSign sign, int sor)
    {
        var got = new List<(string, int)>();
        if (!s.Finds.TryGetValue(TableOf(sign), out var t)) return got;
        foreach (var b in t.Bonus)
            if (ResourceRules.Roll(seed, spotId, "bonus:" + b.Item) < ResourceRules.BonusChance(b, sor)) got.Add((b.Item, b.Count));
        return got;
    }

    /// <summary>The stage after <paramref name="work"/> (strikes of power 1) on a spot whose soil takes <paramref name="toughness"/>.</summary>
    public static DigStage StageAfter(float work, float toughness, DigFind find) =>
        work <= 0 ? DigStage.Intact : work < toughness - 0.0001f ? DigStage.Started : find.IsNothing ? DigStage.Exhausted : DigStage.Revealed;

    /// <summary>
    /// True when an emptied hole is settled earth again at <paramref name="now"/> (journey seconds): only a hole that never
    /// had a vein, <see cref="DigSettings.CloseAfterDays"/> days after it was emptied. The find stays taken either way.
    /// </summary>
    public static bool Closed(DigSettings s, DigStage stage, bool hadVein, float emptiedAt, float now, float daySeconds) =>
        stage == DigStage.Exhausted && !hadVein && s.CloseAfterDays > 0 && now - emptiedAt >= s.CloseAfterDays * Mathf.Max(10, daySeconds);

    /// <summary>
    /// What examining a sign says, by the grades of Rastreamento (<paramref name="tracking"/>) and Erboristeria
    /// (<paramref name="herbs"/>): a beginner sees the ground was moved; a practised eye tells a plant from a stone; a
    /// tracker names what waits below. <paramref name="findName"/> is the vein's or item's name.
    /// </summary>
    public static string Reading(DigSettings s, DigSign sign, DigFind find, string findName, int tracking, int herbs)
    {
        bool kind = sign == DigSign.Vegetal ? herbs >= s.Read.KindGrade || tracking >= s.Read.KindGrade : tracking >= s.Read.KindGrade;
        if (!kind) return sign == DigSign.Mineral
            ? "O chão está diferente aqui: uma falha fina e pedrinhas soltas na borda. Algo está enterrado. Uma pá abre."
            : "O chão está diferente aqui: terra fofa, revirada há pouco. Algo está enterrado. Uma pá abre.";
        if (sign == DigSign.Vegetal)
            return find.IsNothing ? "Terra fofa sobre uma raiz já seca: deve haver pouco embaixo." : $"Indício vegetal: a raiz aparece na terra fofa. Embaixo: {findName.ToLowerInvariant()}.";
        if (tracking >= s.Read.FindGrade)
            return find.IsVein ? $"Indício mineral: as pedrinhas da falha têm a cor do veio. Um veio raso de {findName} espera embaixo: a pá expõe, a picareta minera."
                : find.IsNothing ? "Indício mineral, mas fraco: a falha é rasa." : $"Indício mineral: pedra solta embaixo ({findName.ToLowerInvariant()}), sem veio.";
        return "Indício mineral: as pedrinhas vêm de pedra enterrada. Pode ser um veio ou pedra solta.";
    }
}
