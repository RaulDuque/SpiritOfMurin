using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using SpiritOfMurin.Plains;

namespace SpiritOfMurin.Items;

/// <summary>
/// T18c: what a rare material is (<c>assets/data/materiais/propriedades.json</c>): its property in words, the Ki conduction
/// it lends to a piece made of it, and which attributes the rarity roll favours on its pieces.
/// </summary>
public sealed class MaterialDef
{
    /// <summary>Id (the material item's id: <c>jade_bruta</c>), filled from the key.</summary>
    public string Id { get; set; } = "";
    /// <summary>Name shown in the bag.</summary>
    public string Name { get; set; } = "";
    /// <summary>Its identity in a few words ("conduz o Ki").</summary>
    public string Property { get; set; } = "";
    /// <summary>What it does in a piece, in words (the bag's line).</summary>
    public string Effect { get; set; } = "";
    /// <summary>Fraction of the Ki the Reforço and the Disparo cost less with a piece of it acting (0.15 = 15%).</summary>
    public float KiConduction { get; set; }
    /// <summary>Extra weight of each attribute in the rarity roll (every attribute has weight 1; these add to it).</summary>
    public Dictionary<string, float> Attributes { get; set; } = new();
    /// <summary>"jogavel" (a piece of it exists now) or "futuro" (kept for the smith, T15).</summary>
    public string State { get; set; } = "jogavel";
}

/// <summary>T18c: one rarity of a unit (<c>assets/data/materiais/raridade.json</c>), decided by the creator on 2026-12-04.</summary>
public sealed class RarityTier
{
    /// <summary>Id ("comum", "incomum", "raro", "epico", "lendario", "celestial").</summary>
    public string Id { get; set; } = "";
    /// <summary>Name shown beside the piece's name ("Raro").</summary>
    public string Name { get; set; } = "";
    /// <summary>Chance of a new unit coming out at this rarity (the tiers' chances add up to 1).</summary>
    public float Chance { get; set; }
    /// <summary>How many attributes are drawn: [min, max].</summary>
    public int[] Count { get; set; } = { 0, 0 };
    /// <summary>The value of each drawn attribute: [min, max].</summary>
    public int[] Value { get; set; } = { 0, 0 };
    /// <summary>The colour of the name in the bag.</summary>
    public string Color { get; set; } = "";
}

/// <summary>T18c: the rarity table.</summary>
public sealed class RarityTable
{
    /// <summary>The tiers, from the most common to the rarest.</summary>
    public List<RarityTier> Tiers { get; set; } = new();

    /// <summary>The tier with that id, or null.</summary>
    public RarityTier? Get(string id) => Tiers.FirstOrDefault(t => t.Id == id);
}

/// <summary>T18c: the bonus limits (<c>assets/data/equipamento/_regras.json</c> → <c>bonus</c>).</summary>
public sealed class BonusSettings
{
    /// <summary>The most the active pieces together add to one attribute (decision 2b: +5).</summary>
    public int AttrCap { get; set; } = 5;
    /// <summary>The most Ki conduction a piece gives (0.4 = 40%).</summary>
    public float ConductionCap { get; set; } = 0.4f;
}

/// <summary>One active piece: what it is and its unit (null for a piece that does not wear), and where it is.</summary>
/// <param name="Def">The item.</param>
/// <param name="Unit">Its unit (rarity, roll, wear), or null.</param>
/// <param name="Where">"mão", "corpo" or "cabeça".</param>
public readonly record struct ActivePiece(ItemDef Def, ItemUnit? Unit, string Where);

/// <summary>Where one attribute's bonus came from: the piece's name (with its rarity) and how much it gives.</summary>
/// <param name="Piece">"Machado de Jade (Raro)".</param>
/// <param name="Amount">What it gives.</param>
public readonly record struct BonusSource(string Piece, int Amount);

/// <summary>
/// The bonus of the active pieces, summed once: per attribute the raw sum, the value after the cap and the pieces it
/// came from, plus the broken pieces that give nothing. Never saved: it is worked out from the units each time.
/// </summary>
public sealed class BonusTotals
{
    /// <summary>The sum before the cap, per attribute.</summary>
    public Dictionary<string, int> Raw { get; } = new();
    /// <summary>The pieces each attribute came from.</summary>
    public Dictionary<string, List<BonusSource>> Sources { get; } = new();
    /// <summary>Broken pieces that would give something (the sheet says they give nothing).</summary>
    public List<string> BrokenPieces { get; } = new();
    /// <summary>The cap used.</summary>
    public int Cap { get; init; } = 5;

    /// <summary>What the pieces add to <paramref name="attr"/> after the cap.</summary>
    public int Of(string attr) => Math.Min(Cap, Raw.GetValueOrDefault(attr));

    /// <summary>True when the cap cut <paramref name="attr"/>.</summary>
    public bool Capped(string attr) => Raw.GetValueOrDefault(attr) > Cap;

    /// <summary>An empty total (no pieces).</summary>
    public static BonusTotals None { get; } = new();
}

/// <summary>
/// T18c — the one place of the bonus rules (the creator's decisions of 2026-12-04):
/// <list type="number">
/// <item><b>Roll:</b> a new unit of a piece made of a rare material (<c>"material"</c> in its data) draws a rarity and its
/// attributes once, from the journey's seed and the unit's number (reproducible), and keeps them in the unit;</item>
/// <item><b>Sum:</b> the active pieces (the hand's and the worn ones; a broken one gives nothing, decision 1 B of the
/// T18b) add their fixed <c>bonus</c> and their unit's roll per attribute; the sum is capped at
/// <see cref="BonusSettings.AttrCap"/> per attribute; the derived numbers read invested + capped sum;</item>
/// <item><b>Conduction:</b> only the acting piece's material conducts (the tool in the Reforço da ferramenta, the weapon in
/// the combat Reforço and the Disparo), capped, and the cost is rounded here (<see cref="KiCost"/>).</item>
/// </list>
/// Pure: no Godot nodes.
/// </summary>
public static class EquipBonus
{
    /// <summary>Where the material table lives.</summary>
    public const string MaterialsPath = "res://assets/data/materiais/propriedades.json";
    /// <summary>Where the rarity table lives.</summary>
    public const string RarityPath = "res://assets/data/materiais/raridade.json";

    /// <summary>Parses the material table (keys starting with "_" are skipped).</summary>
    public static Dictionary<string, MaterialDef> ParseMaterials(string json)
    {
        var all = new Dictionary<string, MaterialDef>();
        using var doc = JsonDocument.Parse(json);
        foreach (var p in doc.RootElement.EnumerateObject())
        {
            if (p.Name.StartsWith("_") || p.Value.ValueKind != JsonValueKind.Object) continue;
            var m = p.Value.Deserialize<MaterialDef>(PlainsGenSettings.Json) ?? new MaterialDef();
            m.Id = p.Name;
            all[p.Name] = m;
        }
        return all;
    }

    /// <summary>Parses the rarity table.</summary>
    public static RarityTable ParseRarity(string json) => JsonSerializer.Deserialize<RarityTable>(json, PlainsGenSettings.Json) ?? new RarityTable();

    // ---- the roll ---------------------------------------------------------------------------------------------------

    /// <summary>True when units of <paramref name="d"/> draw a rarity (a piece made of a rare material).</summary>
    public static bool Rolls(ItemDef d) => d.Material.Length > 0;

    // SplitMix64: the same numbers on every machine and .NET version
    private static ulong Mix(ref ulong s)
    {
        ulong z = s += 0x9E3779B97F4A7C15UL;
        z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
        z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
        return z ^ (z >> 31);
    }

    private static double Next(ref ulong s) => (Mix(ref s) >> 11) * (1.0 / (1UL << 53));

    private static ulong Hash(string text)
    {
        ulong h = 1469598103934665603UL;
        foreach (char c in text) { h ^= c; h *= 1099511628211UL; }
        return h;
    }

    /// <summary>The rarity a unit draws (from the seed, the unit's number and the item id): a tier by its chance.</summary>
    public static RarityTier? DrawTier(RarityTable table, long seed, int uid, string itemId)
    {
        if (table.Tiers.Count == 0) return null;
        ulong s = (ulong)seed * 31UL + (ulong)uid * 1000003UL + Hash(itemId);
        double r = Next(ref s), acc = 0;
        foreach (var t in table.Tiers) { acc += t.Chance; if (r < acc) return t; }
        return table.Tiers[^1];
    }

    /// <summary>
    /// Fills a unit's rarity and attributes for <paramref name="tier"/>: how many attributes and each value in the tier's
    /// ranges, the attributes drawn without repetition weighted by the material (every attribute weight 1, plus the
    /// material's). A tier that gives all seven gives each the tier's top value (the Celestial: all +5).
    /// </summary>
    public static void Apply(ItemUnit u, RarityTier tier, MaterialDef? material, long seed, string[] attributeIds)
    {
        ulong s = (ulong)seed * 7919UL + (ulong)u.Uid * 104729UL + Hash(u.Id + "#" + tier.Id);
        int lo = Math.Max(0, tier.Count[0]), hi = Math.Max(lo, tier.Count.Length > 1 ? tier.Count[1] : lo);
        int n = Math.Min(attributeIds.Length, lo + (int)(Next(ref s) * (hi - lo + 1)));
        int vlo = tier.Value.Length > 0 ? tier.Value[0] : 0, vhi = tier.Value.Length > 1 ? tier.Value[1] : vlo;
        var pool = attributeIds.ToList();
        var bonus = new Dictionary<string, int>();
        for (int i = 0; i < n && pool.Count > 0; i++)
        {
            double total = pool.Sum(a => 1 + (material?.Attributes.GetValueOrDefault(a) ?? 0));
            double pick = Next(ref s) * total;
            string chosen = pool[^1];
            foreach (var a in pool) { pick -= 1 + (material?.Attributes.GetValueOrDefault(a) ?? 0); if (pick < 0) { chosen = a; break; } }
            pool.Remove(chosen);
            bonus[chosen] = n >= attributeIds.Length ? vhi : vlo + (int)(Next(ref s) * (vhi - vlo + 1));
        }
        u.Rarity = tier.Id;
        u.Bonus = bonus.Count > 0 ? attributeIds.Where(bonus.ContainsKey).ToDictionary(a => a, a => bonus[a]) : null;
    }

    /// <summary>Draws and keeps a new unit's rarity and attributes (nothing for a piece that does not roll or a unit already rolled).</summary>
    public static void Roll(ItemUnit u, ItemDef d, RarityTable table, IReadOnlyDictionary<string, MaterialDef> materials, long seed, string[] attributeIds)
    {
        if (!Rolls(d) || u.Rarity.Length > 0) return;
        var tier = DrawTier(table, seed, u.Uid, u.Id);
        if (tier != null) Apply(u, tier, materials.GetValueOrDefault(d.Material), seed, attributeIds);
    }

    // ---- the sum ----------------------------------------------------------------------------------------------------

    /// <summary>The piece's name with its rarity when it has one ("Machado de Jade (Raro)").</summary>
    public static string NameOf(ActivePiece p, RarityTable table) =>
        p.Unit is { Rarity.Length: > 0 } u && table.Get(u.Rarity) is { } t && t.Id != "comum" ? $"{p.Def.Name} ({t.Name})" : p.Def.Name;

    /// <summary>What one piece gives per attribute: its fixed <c>bonus</c> plus its unit's roll (whole or broken alike).</summary>
    public static Dictionary<string, int> Of(ItemDef d, ItemUnit? u)
    {
        var all = new Dictionary<string, int>();
        foreach (var (a, v) in d.Bonus) all[a] = all.GetValueOrDefault(a) + v;
        if (u?.Bonus != null) foreach (var (a, v) in u.Bonus) all[a] = all.GetValueOrDefault(a) + v;
        return all;
    }

    /// <summary>The bonus of the active pieces: a broken piece gives nothing (listed in <see cref="BonusTotals.BrokenPieces"/>).</summary>
    public static BonusTotals Sum(IEnumerable<ActivePiece> pieces, BonusSettings s, RarityTable table)
    {
        var t = new BonusTotals { Cap = Math.Max(0, s.AttrCap) };
        foreach (var p in pieces)
        {
            var give = Of(p.Def, p.Unit);
            if (give.Count == 0) continue;
            string name = NameOf(p, table);
            if (p.Unit?.Broken == true) { t.BrokenPieces.Add(name); continue; }
            foreach (var (a, v) in give)
            {
                if (v == 0) continue;
                t.Raw[a] = t.Raw.GetValueOrDefault(a) + v;
                if (!t.Sources.TryGetValue(a, out var list)) t.Sources[a] = list = new();
                list.Add(new BonusSource(name, v));
            }
        }
        return t;
    }

    // ---- the conduction ---------------------------------------------------------------------------------------------

    /// <summary>The Ki conduction of a piece acting now: its material's, capped; 0 when broken or without a material.</summary>
    public static float Conduction(ItemDef? d, ItemUnit? u, IReadOnlyDictionary<string, MaterialDef> materials, BonusSettings s)
    {
        if (d == null || d.Material.Length == 0 || u?.Broken == true) return 0;
        float c = materials.TryGetValue(d.Material, out var m) ? m.KiConduction : 0;
        return Math.Clamp(c, 0, Math.Max(0, s.ConductionCap));
    }

    /// <summary>
    /// The Ki a cost becomes with <paramref name="conduction"/> (the one rounding of the T18c): base × (1 − conduction),
    /// rounded to the nearest whole Ki (halves up), at least 1. A cost of 0 or no conduction stays as it is.
    /// </summary>
    public static float KiCost(float baseCost, float conduction)
    {
        if (baseCost <= 0 || conduction <= 0) return baseCost;
        return Math.Max(1, (float)Math.Round(baseCost * (1 - conduction), MidpointRounding.AwayFromZero));
    }
}
