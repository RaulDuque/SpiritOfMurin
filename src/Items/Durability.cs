using System;
using System.Collections.Generic;
using System.Linq;

namespace SpiritOfMurin.Items;

/// <summary>
/// How much a piece takes (T18b), in the item's <c>durability</c> block (<c>plains_items.json</c> for the tools, the
/// piece's own file in <c>assets/data/equipamento/</c> for weapons and clothes). Pieces without it never wear.
/// </summary>
public sealed class DurabilityDef
{
    /// <summary>Durability of a new piece (before the Fabricação grade).</summary>
    public int Max { get; set; }
    /// <summary>What one use that counts takes (a contact, a strike with real work, a hit the clothes held).</summary>
    public float PerUse { get; set; } = 1;
    /// <summary>What a strike the blade parried takes (decision: half).</summary>
    public float Parried { get; set; } = 0.5f;
    /// <summary>T05b: what a reinforced strike with real work takes (0 = per_use × <c>ki_reinforce.tool.reinforced_wear_mult</c>).</summary>
    public float PerUseReinforced { get; set; }
    /// <summary>The repair at the fire: material, how many, how much it gives back.</summary>
    public RepairDef? Repair { get; set; }
    /// <summary>True for a thing used up by its uses (the Pedra de Amolar): at 0 it is gone instead of broken.</summary>
    public bool Consumable { get; set; }
}

/// <summary>A piece's repair at the fire (T18b, decision 2 A): the material and what it gives back.</summary>
public sealed class RepairDef
{
    /// <summary>The material spent (item id).</summary>
    public string Item { get; set; } = "";
    /// <summary>How many of it.</summary>
    public int Count { get; set; } = 1;
    /// <summary>Durability given back (before the Fabricação grade's bonus).</summary>
    public int Restores { get; set; }
}

/// <summary>The rules of wear and repair (<c>assets/data/equipamento/_regras.json</c> → <c>durability</c>).</summary>
public sealed class DurabilitySettings
{
    /// <summary>At or below this fraction the piece is "Gasta" (mark on the icon, one line).</summary>
    public float WarnAt { get; set; } = 0.25f;
    /// <summary>At or below this fraction it is "Quase quebrando" (line and short sound).</summary>
    public float DangerAt { get; set; } = 0.10f;
    /// <summary>The damage of a broken weapon's strike (decision 1 B).</summary>
    public int BrokenDamage { get; set; } = 1;
    /// <summary>The creator's rule (2026-12-02): the first repair takes this fraction of the ORIGINAL maximum…</summary>
    public float RepairLossFirst { get; set; } = 0.10f;
    /// <summary>…and each one after it takes this much more (10%, 15%, 20%…).</summary>
    public float RepairLossStep { get; set; } = 0.05f;
    /// <summary>The Pedra de Amolar takes this fraction of what a repair at the fire would take (a third).</summary>
    public float WhetstoneLossFactor { get; set; } = 1f / 3f;
    /// <summary>What one use of the Pedra de Amolar gives back.</summary>
    public int WhetstoneRestores { get; set; } = 10;
    /// <summary>The item that sharpens (its uses are its own durability).</summary>
    public string WhetstoneItem { get; set; } = "pedra_amolar";
    /// <summary>Fabricação grade (0 Bruto … 3 Mestre) → extra fraction a repair gives back (Rule 1: 0, 25%, 25%, 50%).</summary>
    public float[] RepairBonusByGrade { get; set; } = { 0, 0.25f, 0.25f, 0.5f };
    /// <summary>Fabricação grade → extra fraction of the maximum of a piece made at that grade (Rule 1: 0, 0, 20%, 40%).</summary>
    public float[] MaxBonusByGrade { get; set; } = { 0, 0, 0.2f, 0.4f };
    /// <summary>Fabricação practice per material a repair spends (0 for none).</summary>
    public float PracticePerMaterial { get; set; } = 1;
    /// <summary>Which unit a shortcut takes (decision 5 A): "mais_gasta" (the hand's, else the most worn that works) or "menos_gasta".</summary>
    public string QuickSlotPick { get; set; } = "mais_gasta";
    /// <summary>Item ids that never wear (the prologue's sword).</summary>
    public List<string> NeverWear { get; set; } = new();

    /// <summary>The value for a grade, clamped to the table.</summary>
    public static float ByGrade(float[] table, int grade) => table.Length == 0 ? 0 : table[Math.Clamp(grade, 0, table.Length - 1)];
}

/// <summary>One unit of a piece (T18b): its own number, its durability now, its maximum now, the maximum it was made with and the repairs it took.</summary>
public sealed class ItemUnit
{
    /// <summary>The unit's number (unique in the journey, never reused).</summary>
    public int Uid { get; set; }
    /// <summary>The item id.</summary>
    public string Id { get; set; } = "";
    /// <summary>Durability now (fractional: a parried strike takes half).</summary>
    public float Dur { get; set; }
    /// <summary>The maximum now (the repairs lower it).</summary>
    public int Max { get; set; }
    /// <summary>The maximum it was made with (the repairs' loss is a fraction of it).</summary>
    public int Orig { get; set; }
    /// <summary>Repairs taken so far (the whetstone's uses count too).</summary>
    public int Repairs { get; set; }
    /// <summary>T18c: the rarity drawn when the unit was made (<c>assets/data/materiais/raridade.json</c>); empty = none (a common piece, or a journey from before).</summary>
    public string Rarity { get; set; } = "";
    /// <summary>T18c: the attributes drawn with the rarity (attribute id → amount), or null. Kept with the unit; the sum of the active pieces is never saved.</summary>
    public Dictionary<string, int>? Bonus { get; set; }

    /// <summary>The number shown ("37"): rounded up, so a piece shows 0 only when it is really broken.</summary>
    public int Shown => (int)Math.Ceiling(Math.Max(0, Dur) - 0.0001f);
    /// <summary>True at zero.</summary>
    public bool Broken => Dur <= 0.0001f;
    /// <summary>Durability as a fraction of the maximum now.</summary>
    public float Fraction => Max <= 0 ? 0 : Math.Clamp(Dur / Max, 0, 1);
}

/// <summary>How worn a piece reads.</summary>
public enum WearState { Fine, Worn, Danger, Broken }

/// <summary>What a repair would do, before it is done (shown in the list) and what it did.</summary>
public readonly record struct RepairPreview(int DurBefore, int DurAfter, int MaxBefore, int MaxAfter, int Loss, int Gain, bool Destroys, bool Full);

/// <summary>
/// The units of the pieces that wear (T18b): tools, weapons, clothes and hats exist as units, each with its durability;
/// materials and food stay in stacks (<see cref="Inventory"/>). The store follows the inventory's counts: when an item
/// that wears is added, full units are made; when one is removed, the unit not in use and most worn goes. Pure logic:
/// no Godot nodes.
/// </summary>
public sealed class UnitStore
{
    private readonly List<ItemUnit> _units = new();

    /// <summary>The next unit number.</summary>
    public int Seq { get; set; } = 1;

    /// <summary>Every unit, in the order made.</summary>
    public IReadOnlyList<ItemUnit> All => _units;

    /// <summary>The units of an item, in the order made.</summary>
    public List<ItemUnit> Of(string id) => _units.Where(u => u.Id == id).ToList();

    /// <summary>The unit with that number, or null.</summary>
    public ItemUnit? Get(int uid) => uid <= 0 ? null : _units.FirstOrDefault(u => u.Uid == uid);

    /// <summary>The position of a unit among its item's (1-based: "#2").</summary>
    public int NumberOf(ItemUnit u) => Of(u.Id).FindIndex(x => x.Uid == u.Uid) + 1;

    /// <summary>Makes a full unit of <paramref name="id"/> with maximum <paramref name="max"/>.</summary>
    public ItemUnit Make(string id, int max)
    {
        var u = new ItemUnit { Uid = Seq++, Id = id, Dur = max, Max = max, Orig = max };
        _units.Add(u);
        return u;
    }

    /// <summary>Removes a unit (used up, destroyed).</summary>
    public bool Remove(int uid) => _units.RemoveAll(u => u.Uid == uid) > 0;

    /// <summary>
    /// Matches the units of <paramref name="id"/> to <paramref name="count"/>: new full units with
    /// <paramref name="newMax"/>, or the extra ones removed (never one of <paramref name="inUse"/>; the broken first,
    /// then the most worn). Returns the units made.
    /// </summary>
    public List<ItemUnit> Sync(string id, int count, int newMax, ICollection<int> inUse)
    {
        var made = new List<ItemUnit>();
        var mine = Of(id);
        for (int i = mine.Count; i < count; i++) made.Add(Make(id, newMax));
        if (mine.Count > count)
        {
            var drop = mine.OrderBy(u => inUse.Contains(u.Uid) ? 1 : 0).ThenBy(u => u.Fraction).ThenByDescending(u => u.Uid).Take(mine.Count - Math.Max(0, count)).ToList();
            foreach (var u in drop) Remove(u.Uid);
        }
        return made;
    }

    /// <summary>Replaces everything with saved units.</summary>
    public void Restore(IEnumerable<ItemUnit> units, int seq)
    {
        _units.Clear();
        foreach (var u in units) if (u.Uid > 0 && u.Id.Length > 0 && _units.All(x => x.Uid != u.Uid)) _units.Add(u);
        Seq = Math.Max(seq, _units.Count == 0 ? 1 : _units.Max(u => u.Uid) + 1);
    }

    /// <summary>Removes every unit.</summary>
    public void Clear() { _units.Clear(); Seq = 1; }
}

/// <summary>The rules of wear, warning and repair (T18b), pure so they can be checked without the game.</summary>
public static class DurabilityRules
{
    /// <summary>How worn a unit reads.</summary>
    public static WearState StateOf(ItemUnit u, DurabilitySettings s) =>
        u.Broken ? WearState.Broken : u.Fraction <= s.DangerAt + 0.0001f ? WearState.Danger : u.Fraction <= s.WarnAt + 0.0001f ? WearState.Worn : WearState.Fine;

    /// <summary>The word for a state ("Gasta", "Quase quebrando", "Quebrada"; empty when fine).</summary>
    public static string Word(WearState w) => w switch { WearState.Worn => "Gasta", WearState.Danger => "Quase quebrando", WearState.Broken => "Quebrada", _ => "" };

    /// <summary>Takes <paramref name="amount"/> from a unit; returns its state before and after (a warning is said when it changes).</summary>
    public static (WearState Before, WearState After) Wear(ItemUnit u, float amount, DurabilitySettings s)
    {
        var before = StateOf(u, s);
        if (amount > 0 && !u.Broken) u.Dur = Math.Max(0, u.Dur - amount);
        return (before, StateOf(u, s));
    }

    /// <summary>
    /// The maximum a repair takes (the creator's rule): a fraction of the ORIGINAL maximum that grows with each repair
    /// (10%, 15%, 20%…), times <paramref name="factor"/> (1 at the fire, a third with the whetstone). At least 1.
    /// </summary>
    public static int Loss(ItemUnit u, DurabilitySettings s, float factor) =>
        Math.Max(1, (int)Math.Round(u.Orig * (s.RepairLossFirst + s.RepairLossStep * u.Repairs) * factor, MidpointRounding.AwayFromZero));

    /// <summary>
    /// What a repair would do: the maximum lowered first, then <paramref name="restores"/> × (1 + the Fabricação grade's
    /// bonus) given back, up to the new maximum. A full unit changes nothing (<see cref="RepairPreview.Full"/>); a repair
    /// that takes the maximum to 0 destroys the piece (<see cref="RepairPreview.Destroys"/>).
    /// </summary>
    public static RepairPreview Preview(ItemUnit u, DurabilitySettings s, int restores, int fabricacaoGrade, bool whetstone) =>
        PreviewWithBonus(u, s, restores, DurabilitySettings.ByGrade(s.RepairBonusByGrade, fabricacaoGrade), whetstone);

    /// <summary>
    /// The same repair as <see cref="Preview"/> with the restored points raised by an explicit share (<paramref name="bonus"/>
    /// 0.5 = +50%) instead of the Fabricação grade's: T15's Mestre Brasa restores 50% more than the material's base. The maximum
    /// lost, the repair count and the cap at the new maximum are the T18b rule's.
    /// </summary>
    public static RepairPreview PreviewWithBonus(ItemUnit u, DurabilitySettings s, int restores, float bonus, bool whetstone)
    {
        int before = u.Shown;
        if (u.Dur >= u.Max - 0.0001f) return new RepairPreview(before, before, u.Max, u.Max, 0, 0, false, true);
        int loss = Loss(u, s, whetstone ? s.WhetstoneLossFactor : 1f);
        int max = Math.Max(0, u.Max - loss);
        if (max <= 0) return new RepairPreview(before, 0, u.Max, 0, loss, 0, true, false);
        int gain = (int)Math.Round(restores * (1 + bonus), MidpointRounding.AwayFromZero);
        int after = (int)Math.Min(max, Math.Ceiling(u.Dur - 0.0001f) + gain);
        return new RepairPreview(before, after, u.Max, max, loss, after - before, false, false);
    }

    /// <summary>Applies a repair worked out by <see cref="Preview"/> (the caller removes a destroyed unit).</summary>
    public static void Apply(ItemUnit u, RepairPreview p)
    {
        if (p.Full) return;
        u.Repairs++;
        u.Max = p.MaxAfter;
        u.Dur = p.DurAfter;
    }

    /// <summary>The maximum of a new piece made at a Fabricação grade (Rule 1: +20% Adepto, +40% Mestre).</summary>
    public static int CraftedMax(int baseMax, int grade, DurabilitySettings s) =>
        (int)Math.Round(baseMax * (1 + DurabilitySettings.ByGrade(s.MaxBonusByGrade, grade)), MidpointRounding.AwayFromZero);

    /// <summary>
    /// Which unit a shortcut takes (decision 5 A): the one in the hand when it is this item; otherwise the most worn that
    /// still works ("menos_gasta": the least worn). The broken ones are never taken; null when none works.
    /// </summary>
    public static ItemUnit? PickForShortcut(IEnumerable<ItemUnit> units, int inHand, string rule)
    {
        var list = units.ToList();
        if (list.FirstOrDefault(u => u.Uid == inHand) is { } hand) return hand;
        var working = list.Where(u => !u.Broken);
        return (rule == "menos_gasta" ? working.OrderByDescending(u => u.Fraction) : working.OrderBy(u => u.Fraction)).ThenBy(u => u.Uid).FirstOrDefault();
    }
}
