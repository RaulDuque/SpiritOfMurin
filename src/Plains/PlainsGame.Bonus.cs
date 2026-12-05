using System.Collections.Generic;
using System.Linq;
using Godot;
using SpiritOfMurin.Elements;
using SpiritOfMurin.Items;
using SpiritOfMurin.Progression;

namespace SpiritOfMurin.Plains;

/// <summary>
/// T18c — the rare-material pieces in the Planície (decisions of 2026-12-04, board
/// <c>user-docs/relatorios/2026-12-04-t18c-prancha-materiais-raros.html</c>): each new unit of a piece made of a rare
/// material draws its rarity once (kept in the unit, saved with it); the attributes of the active pieces (the hand's and
/// the worn ones) are summed by <see cref="EquipBonus.Sum"/> and read by <see cref="PlayerStats"/> through
/// <see cref="PlayerStats.Pieces"/>, never saved; the material of the piece that acts conducts Ki. Rules in
/// <c>design/gdd/materiais-raros.md</c>.
/// </summary>
public partial class PlainsGame
{
    /// <summary>T18c: the materials' identity (<c>assets/data/materiais/propriedades.json</c>).</summary>
    public Dictionary<string, MaterialDef> Materials { get; private set; } = new();

    /// <summary>T18c: the rarity table (<c>assets/data/materiais/raridade.json</c>).</summary>
    public RarityTable Rarity { get; private set; } = new();

    private void LoadBonusData()
    {
        if (Godot.FileAccess.FileExists(EquipBonus.MaterialsPath)) Materials = EquipBonus.ParseMaterials(Godot.FileAccess.GetFileAsString(EquipBonus.MaterialsPath));
        if (Godot.FileAccess.FileExists(EquipBonus.RarityPath)) Rarity = EquipBonus.ParseRarity(Godot.FileAccess.GetFileAsString(EquipBonus.RarityPath));
    }

    // wired once the stats exist: every derived number reads the active pieces' capped sum
    private void WireBonus() => Stats.Pieces = a => PieceTotals().Of(a);

    /// <summary>The pieces that count now: the thing in the hand, the robe and the hat (a piece in the bag never counts).</summary>
    public List<ActivePiece> ActivePieces()
    {
        var list = new List<ActivePiece>();
        if (EquippedItem.Length > 0) list.Add(new ActivePiece(Catalog.Get(EquippedItem), HandUnitNow, "mão"));
        foreach (var slot in EquipRules.Slots)
            if (WornIn(slot) is { } d) list.Add(new ActivePiece(d, WornUnit(slot), slot == "cabeca" ? "cabeça" : "corpo"));
        return list;
    }

    /// <summary>The bonus of the active pieces now (worked out each time: nothing of it is saved).</summary>
    public BonusTotals PieceTotals() => EquipBonus.Sum(ActivePieces(), EquipData.Bonus, Rarity);

    // the units just made draw their rarity (a piece of a rare material only; units from a save keep theirs)
    private void RollNew(IEnumerable<ItemUnit> made)
    {
        foreach (var u in made) EquipBonus.Roll(u, Catalog.Get(u.Id), Rarity, Materials, SeedInUse, PlayerStats.AttributeIds);
    }

    /// <summary>T18c (laboratory): a new unit of <paramref name="itemId"/> at the rarity <paramref name="tierId"/> (in the bag, full).</summary>
    public ItemUnit? AddLabUnit(string itemId, string tierId)
    {
        int before = Units.Seq;
        AddItem(itemId);
        var u = Units.Of(itemId).LastOrDefault(x => x.Uid >= before);
        if (u == null || Rarity.Get(tierId) is not { } tier) return u;
        EquipBonus.Apply(u, tier, Materials.GetValueOrDefault(Catalog.Get(itemId).Material), SeedInUse, PlayerStats.AttributeIds);
        return u;
    }

    /// <summary>The conduction of the thing in hand now (the combat Reforço and the Disparo read it through the player).</summary>
    private float HandConduction => EquippedItem.Length > 0 ? EquipBonus.Conduction(Catalog.Get(EquippedItem), HandUnitNow, Materials, EquipData.Bonus) : 0;

    // ------------------------------------------------------------------ words

    /// <summary>"Raro · FOR +2 · VIT +1", "Comum" or "" (a unit that drew nothing: common pieces, journeys from before).</summary>
    public string RarityText(ItemUnit u)
    {
        if (u.Rarity.Length == 0 || Rarity.Get(u.Rarity) is not { } t) return "";
        string attrs = u.Bonus is { Count: > 0 } b ? " · " + string.Join(" · ", b.Select(kv => $"{PlayerStats.Names[kv.Key].Short} +{kv.Value}")) : "";
        return t.Name + attrs;
    }

    // "Machado de Jade (Raro)" in the names of a unit (Comum and units without a roll keep the plain name)
    private string RarityTag(ItemUnit u) => u.Rarity.Length > 0 && u.Rarity != "comum" && Rarity.Get(u.Rarity) is { } t ? $" ({t.Name})" : "";

    /// <summary>The bag's lines of a unit's rarity, its material and how its bonus compares with the piece active in its place.</summary>
    private List<PlainsHud.BagLine> BonusLines(ItemDef d, ItemUnit u)
    {
        var lines = new List<PlainsHud.BagLine>();
        if (d.Material.Length > 0 && Materials.TryGetValue(d.Material, out var m))
        {
            string cond = m.KiConduction > 0 ? $" (Reforço e Disparo −{EquipBonus.Conduction(d, null, Materials, EquipData.Bonus) * 100:0}% de Ki)" : "";
            lines.Add(new($"Material: {m.Name} — {m.Property}: {m.Effect}{cond}", PlainsHud.BagLineKind.Plain));
        }
        string r = RarityText(u);
        if (r.Length > 0) lines.Add(new($"Raridade: {r}" + (u.Broken ? " · quebrada: sem bônus até o conserto" : ""), u.Broken ? PlainsHud.BagLineKind.Missing : PlainsHud.BagLineKind.Plain));
        // the comparison: the active pieces now → with this unit in its place (the hand or the slot), after the cap
        string where = d.Wear != null ? (d.Wear.Slot == "cabeca" ? "cabeça" : "corpo") : d.Equip.Length > 0 ? "mão" : "";
        if (where.Length == 0) return lines;
        var now = ActivePieces();
        if (now.Any(p => p.Where == where && p.Unit?.Uid == u.Uid)) return lines; // it is the active one
        var after = now.Where(p => p.Where != where).Append(new ActivePiece(d, u, where)).ToList();
        var t0 = EquipBonus.Sum(now, EquipData.Bonus, Rarity); var t1 = EquipBonus.Sum(after, EquipData.Bonus, Rarity);
        var diffs = PlayerStats.AttributeIds.Where(a => t0.Of(a) != t1.Of(a)).Select(a => $"{PlayerStats.Names[a].Short} +{t0.Of(a)} → +{t1.Of(a)}").ToList();
        var activeHere = now.FirstOrDefault(p => p.Where == where);
        float c0 = where == "mão" ? EquipBonus.Conduction(activeHere.Def, activeHere.Unit, Materials, EquipData.Bonus) : 0;
        float c1 = where == "mão" ? EquipBonus.Conduction(d, u, Materials, EquipData.Bonus) : 0;
        if (!Mathf.IsEqualApprox(c0, c1)) diffs.Add($"Condução {c0 * 100:0}% → {c1 * 100:0}%");
        if (diffs.Count > 0)
        {
            bool better = PlayerStats.AttributeIds.All(a => t1.Of(a) >= t0.Of(a)) && c1 >= c0;
            bool worse = PlayerStats.AttributeIds.All(a => t1.Of(a) <= t0.Of(a)) && c1 <= c0;
            lines.Add(new("Bônus das peças: " + string.Join(" · ", diffs), better ? PlainsHud.BagLineKind.Better : worse ? PlainsHud.BagLineKind.Worse : PlainsHud.BagLineKind.Plain));
        }
        return lines;
    }

    /// <summary>
    /// The bag's comparison at the tree or rock in front (T18c, "o pinheiro à minha frente"): the tool in hand and this
    /// unit side by side — strikes, total Ki and wear, plain and reinforced, from the work left and each unit's durability,
    /// with the Ki this one saves. Null when nothing in front is worked by this tool.
    /// </summary>
    private List<PlainsHud.BagLine> FrontCompareLines(ItemDef d, ItemUnit u)
    {
        var lines = new List<PlainsHud.BagLine>();
        if (d.Tool is not { } tool || EquippedItem == d.Id && HandUnit == u.Uid) return lines;
        if (NearestWorkable() is not { } e || !e.Def.Tools.Contains(tool.Kind) || e.Work >= e.Def.Toughness) return lines;
        float left = e.Def.Toughness - e.Work;
        string done = e.Work > 0.001f ? $", {Num(e.Work)}/{Num(e.Def.Toughness)} feito" : "";
        lines.Add(new($"À sua frente: {e.Def.Name} (resta {Num(left)}{done}):", PlainsHud.BagLineKind.Head));
        var hand = ToolInHand;
        (ToolKiPlan Plain, ToolKiPlan Reinforced)? fh = null;
        if (hand != null && e.Def.Tools.Contains(hand.Kind))
        {
            fh = ToolKiForecast(hand, e.Def.Family, left);
            string hn = HandUnitNow is { } hu ? $"{UnitName(hu)} {hu.Shown}/{hu.Max}" : Catalog.Get(EquippedItem).Name;
            lines.Add(new($"Na mão, {hn}: {ToolKiLine(fh.Value)}", PlainsHud.BagLineKind.Plain));
        }
        else lines.Add(new(hand == null ? "Na mão: nada que trabalhe isto." : $"Na mão, {Catalog.Get(EquippedItem).Name}: não trabalha isto.", PlainsHud.BagLineKind.Plain));
        var fo = ToolKiForecast(tool, e.Def.Family, left, u, d.Id);
        lines.Add(new($"Esta, {UnitName(u)} {u.Shown}/{u.Max}: {ToolKiLine(fo)}", PlainsHud.BagLineKind.Plain));
        if (fh is { } h && fo.Reinforced.Finishes && h.Reinforced.Finishes)
        {
            float saved = h.Reinforced.Ki - fo.Reinforced.Ki; float wear = fo.Reinforced.Wear - h.Reinforced.Wear;
            string w = Mathf.IsEqualApprox(wear, 0) ? "o mesmo desgaste" : wear < 0 ? $"{Num(-wear)} de desgaste a menos" : $"{Num(wear)} de desgaste a mais";
            string k = Mathf.IsEqualApprox(saved, 0) ? "o mesmo Ki" : saved > 0 ? $"economiza {Num(saved)} de Ki" : $"gasta {Num(-saved)} de Ki a mais";
            lines.Add(new($"Reforçado, trocando: {k} e {w}.", saved > 0.001f && wear <= 0.001f ? PlainsHud.BagLineKind.Better : saved < -0.001f && wear >= -0.001f ? PlainsHud.BagLineKind.Worse : PlainsHud.BagLineKind.Plain));
        }
        return lines;
    }

    /// <summary>The sheet's lines of an attribute's bonus: where it came from, the cap, the broken pieces that give nothing.</summary>
    private List<string> SheetBonusLines(string attr)
    {
        var t = PieceTotals();
        var lines = new List<string>();
        if (t.Sources.TryGetValue(attr, out var src) && src.Count > 0)
        {
            lines.Add($"  Bônus das peças: +{t.Of(attr)}" + (t.Capped(attr) ? $" (teto +{t.Cap}; +{t.Raw[attr]} nas peças)" : "") + $" · permanente: {Stats.Get(attr)}");
            foreach (var s in src) lines.Add($"    +{s.Amount} de {s.Piece}");
        }
        foreach (var b in t.BrokenPieces) lines.Add($"  {b} quebrada: sem bônus até o conserto.");
        return lines;
    }

    // the Livro's lines of what the piece in hand changes in a technique's cost (decision 4 B)
    private List<string> ConductionBookLines(string tech)
    {
        var lines = new List<string>();
        if (tech != "ki_reinforce" && tech != "ki_wave") return lines;
        if (tech == "ki_reinforce" && ToolInHand is { } tool && ToolKiRules.AppliesToKind(ToolKiS, tool.Kind))
        {
            float now = ToolKiHand.KiPerHit, base0 = ToolKiS.KiPerHit;
            lines.Add(Mathf.IsEqualApprox(now, base0)
                ? $"{ToolKiS.Name} com {Catalog.Get(EquippedItem).Name}: {Num(now)} Ki por golpe reforçado."
                : $"{ToolKiS.Name} com {Catalog.Get(EquippedItem).Name}: {Num(base0)} → {Num(now)} Ki por golpe reforçado (o material conduz o Ki).");
        }
        float c = HandConduction;
        if (c > 0 && Tech.Params(tech) is { } p)
            lines.Add($"Com {Catalog.Get(EquippedItem).Name} na mão: {Num(p.KiCost)} → {Num(Player.KiCostOf(tech, p.KiCost))} Ki (condução {c * 100:0}%).");
        return lines;
    }
}

public partial class PlainsGame
{
    /// <summary>T18c: the laboratory's "Peças raras + pinheiro" (the rare pieces at chosen rarities and a pine in front).</summary>
    private bool DemoRare { get; set; }

    /// <summary>
    /// T18c (laboratory only, before the smith opens the recipes): the three pieces at chosen rarities beside the ones the
    /// bag already has, the Machado de Pedra 60/60 in hand for the comparison at the pine in front.
    /// </summary>
    private void SetupRareDemo()
    {
        foreach (var (id, tier) in new[] { ("machado_jade", "comum"), ("machado_jade", "raro"), ("machado_jade", "celestial"),
                     ("lamina_obsidiana", "comum"), ("lamina_obsidiana", "epico"), ("colete_casca_ferro", "comum"), ("colete_casca_ferro", "lendario") })
            AddLabUnit(id, tier);
        if (Inventory.Count("machado_pedra") > 0) Equip("machado_pedra");
        Hud.Toast(Game.Bindings.F("Peças raras: a bolsa ([inventory]) tem o Machado de Jade Comum, Raro e Celestial, a Lâmina de Obsidiana e o Colete Casca-de-Ferro. De frente para o pinheiro, selecione um machado na bolsa para comparar com o de pedra na mão."), important: true);
    }
}
