using System.Collections.Generic;
using System.Linq;
using Godot;
using SpiritOfMurin.Items;
using SpiritOfMurin.Save;

namespace SpiritOfMurin.Plains;

/// <summary>
/// T18b — wear and repair in the Planície (the prologue never wears: the Vale has no units). Tools, weapons, clothes and
/// hats are units (<see cref="UnitStore"/>) that follow the bag's counts; each keeps its durability. A use that counts
/// takes from the unit in use: a strike with real work (tools), a swing that met a body (weapons; one per swing however
/// many it reached, a guard or a shell included, a parried strike half), a hit the clothes held. At 25% the piece is
/// "Gasta", at 10% "Quase quebrando", at 0 "Quebrada" (decision 1 B): the tool refuses work, the weapon deals
/// <see cref="DurabilitySettings.BrokenDamage"/>, the clothes lose their defense. Repairs (decision 2 A + B) at a lit fire
/// with the piece's material, or with the Pedra de Amolar on the thing in hand; each lowers the maximum (the creator's
/// rule: 10%, 15%, 20%… of the original; at 0 the piece is gone). The rules are in <see cref="DurabilityRules"/>.
/// </summary>
public partial class PlainsGame
{
    /// <summary>The units of the pieces that wear.</summary>
    public UnitStore Units { get; } = new();

    /// <summary>The unit in the hand (0: empty hands or a thing that does not wear).</summary>
    public int HandUnit { get; private set; }

    /// <summary>The unit worn in each slot (0: none; an empty body slot is the green tunic's unit).</summary>
    public Dictionary<string, int> WearingUnits { get; } = new() { ["corpo"] = 0, ["cabeca"] = 0 };

    private DurabilitySettings DurRules => EquipData.Durability;
    private int _craftGrade = -1; // while a recipe is made: the Fabricação grade the new units are made at
    private int _preferUnit;      // the unit a bag row asked for (Equip / ToggleWear take it when it fits)
    private int _woreSwing = -1;  // the swing that already took its wear (one contact per swing)

    /// <summary>True when the item wears (it has a durability and is not one of the pieces that never do).</summary>
    public bool Wears(string id) => Catalog.Get(id).Durability is { Max: > 0 } && !DurRules.NeverWear.Contains(id);

    /// <summary>The unit in the hand, or null.</summary>
    public ItemUnit? HandUnitNow => Units.Get(HandUnit) is { } u && u.Id == EquippedItem ? u : null;

    /// <summary>True when the thing in the hand is broken.</summary>
    public bool HandBroken => HandUnitNow?.Broken == true;

    /// <summary>The unit worn in a slot (the green tunic's for a bare body slot), or null.</summary>
    public ItemUnit? WornUnit(string slot)
    {
        var d = WornIn(slot);
        if (d == null || !Wears(d.Id)) return null;
        return Units.Get(WearingUnits.GetValueOrDefault(slot)) is { } u && u.Id == d.Id ? u : Units.Of(d.Id).FirstOrDefault();
    }

    private List<int> UnitsInUse() => new[] { HandUnit }.Concat(WearingUnits.Values).Where(u => u > 0).ToList();

    // ------------------------------------------------------------------ units follow the bag

    // the units of one item matched to the bag (the green tunic always has one: it never leaves the bag)
    private void SyncUnits(string id)
    {
        if (id.Length == 0 || !Wears(id)) return;
        var d = Catalog.Get(id).Durability!;
        int count = Inventory.Count(id) + (Catalog.Get(id).Base && Inventory.Count(id) == 0 ? 1 : 0);
        int max = _craftGrade >= 0 && !d.Consumable ? DurabilityRules.CraftedMax(d.Max, _craftGrade, DurRules) : d.Max;
        RollNew(Units.Sync(id, count, max, UnitsInUse())); // T18c: a new unit of a rare-material piece draws its rarity
    }

    private void SyncAllUnits()
    {
        foreach (var id in Catalog.Items.Keys) SyncUnits(id);
        foreach (var u in Units.All.Where(u => !Wears(u.Id)).Select(u => u.Uid).ToList()) Units.Remove(u); // an item that stopped wearing in the data
    }

    // the bag changed: the units follow, and the hand and the clothes keep a unit that exists
    private void OnInventoryChanged(string id)
    {
        if (id.Length == 0) return; // a whole restore: RestoreUnits does it
        SyncUnits(id);
        if (EquippedItem.Length > 0 && HandUnitNow == null && Wears(EquippedItem)) HandUnit = PickUnit(EquippedItem)?.Uid ?? 0;
    }

    // which unit of an item to take: the one asked for, the one in use, else the most worn that works (decision 5 A)
    private ItemUnit? PickUnit(string id, int inUse = 0)
    {
        var mine = Units.Of(id);
        if (_preferUnit > 0 && mine.FirstOrDefault(u => u.Uid == _preferUnit) is { } asked) return asked;
        return DurabilityRules.PickForShortcut(mine, inUse, DurRules.QuickSlotPick) ?? mine.FirstOrDefault();
    }

    /// <summary>
    /// The last unit held or worn of each item: taking a piece off and putting it back (by the bag or a shortcut), changing
    /// area, sleeping or continuing the journey keep the same unit while it works.
    /// </summary>
    public Dictionary<string, int> LastUnits { get; } = new();

    // the unit of an item in use now, or the last one used (when it still exists)
    private int Kept(string id, int now) =>
        Units.Get(now) is { } u && u.Id == id ? now : LastUnits.TryGetValue(id, out int last) && Units.Get(last) is { Broken: false } l && l.Id == id ? last : 0;

    // called by Equip: the hand takes a unit of the item
    private void TakeHandUnit(string id)
    {
        if (Units.Get(HandUnit) is { } was) LastUnits[was.Id] = was.Uid;
        HandUnit = id.Length > 0 && Wears(id) ? PickUnit(id, Kept(id, HandUnit))?.Uid ?? 0 : 0;
        if (HandUnit > 0) LastUnits[id] = HandUnit;
        _preferUnit = 0;
    }

    // called by ToggleWear / ApplyWear: the slot keeps a unit of what it wears
    private void TakeWearUnit(string slot)
    {
        var d = WornIn(slot);
        int now = WearingUnits.GetValueOrDefault(slot);
        if (Units.Get(now) is { } was) LastUnits[was.Id] = was.Uid;
        WearingUnits[slot] = d != null && Wears(d.Id) ? PickUnit(d.Id, Kept(d.Id, now))?.Uid ?? 0 : 0;
        if (WearingUnits[slot] > 0) LastUnits[d!.Id] = WearingUnits[slot];
    }

    // ------------------------------------------------------------------ wear

    // the hand's unit takes a use (a strike that worked, a swing that met a body, a carcass skinned, a hole dug)
    private void WearHand(float amount)
    {
        if (HandUnitNow is not { } u || amount <= 0) return;
        Announce(u, DurabilityRules.Wear(u, amount, DurRules), inHand: true);
    }

    // one contact per swing, however many bodies or things it reached
    private void WearHandOnce(int swing, float amount)
    {
        var u = HandUnitNow;
        if (swing == _woreSwing)
        {
            // T05b: one contact per swing. A reinforced strike after a plain contact in the same swing tops up to its own
            // cost (never both), and only on the unit that struck
            if (u == null || u.Uid != _woreUid || amount <= _woreAmount + 0.0001f) return;
            float extra = amount - _woreAmount; _woreAmount = amount;
            WearHand(extra);
            return;
        }
        _woreSwing = swing; _woreAmount = amount; _woreUid = u?.Uid ?? -1;
        WearHand(amount);
    }

    private float _woreAmount;
    private int _woreUid = -1;

    /// <summary>T05b: true when the unit in hand is not the one that took this swing's wear (a reserve that took the hand when the other broke).</summary>
    private bool SwappedThisSwing(int swing) => swing == _woreSwing && _woreUid > 0 && HandUnitNow?.Uid != _woreUid;

    private float HandPerUse => HandUnitNow is { } u ? Catalog.Get(u.Id).Durability?.PerUse ?? 1 : 0;

    // a hit landed on the body: each piece worn takes its use (the hat half, in its data); venom and drains never come here
    private void WearClothes()
    {
        foreach (var slot in EquipRules.Slots)
            if (WornUnit(slot) is { } u) Announce(u, DurabilityRules.Wear(u, Catalog.Get(u.Id).Durability?.PerUse ?? 1, DurRules), inHand: false);
    }

    // a parried strike: the blade takes half a use
    private void WearParried() { if (HandUnitNow is { } u) WearHand(Catalog.Get(u.Id).Durability?.Parried ?? 0.5f); }

    // says the change of state once: "Gasta", "Quase quebrando" (with a short sound), "Quebrada"; a used-up whetstone is gone
    private void Announce(ItemUnit u, (WearState Before, WearState After) s, bool inHand)
    {
        if (s.After == s.Before) { if (Hud.InventoryOpen) RefreshRows(); return; }
        var d = Catalog.Get(u.Id);
        string name = UnitName(u);
        switch (s.After)
        {
            case WearState.Worn: Hud.Toast($"{name} está gasta ({u.Shown}/{u.Max})."); break;
            case WearState.Danger: Hud.Toast($"{name} está quase quebrando ({u.Shown}/{u.Max})!", important: true); Sfx?.Play("fizzle"); break;
            case WearState.Broken when d.Durability?.Consumable == true:
                Units.Remove(u.Uid); Inventory.Remove(u.Id);
                Hud.Toast($"{d.Name}: acabou.");
                break;
            case WearState.Broken:
                Sfx?.Play("parry");
                string what = d.Wear != null ? "não protege mais" : d.Tool != null && d.Weapon == null ? "não trabalha mais" : $"só dá {DurRules.BrokenDamage} de dano";
                Hud.Toast($"{name} quebrou: {what} até ser consertada (fogueira acesa{(d.Wear == null ? " ou Pedra de Amolar" : "")}).", important: true);
                if (inHand && Units.Of(u.Id).FirstOrDefault(x => x.Uid != u.Uid && !x.Broken) is { } spare)
                {
                    // the spare of the same item goes to the hand (decision 5 A: the shortcut still points at the item)
                    _preferUnit = spare.Uid; Equip(u.Id);
                    Hud.Toast($"{UnitName(spare)} vai para a mão ({spare.Shown}/{spare.Max}).");
                }
                break;
        }
        ApplyStats(); // the defense of what is worn; T18c: a broken piece's bonus and conduction leave
        RefreshQuickBar();
        if (Hud.InventoryOpen) RefreshRows();
    }

    /// <summary>"Picareta de Pedra #2" when there are several, the plain name when there is one.</summary>
    public string UnitName(ItemUnit u) => (Units.Of(u.Id).Count > 1 ? $"{Catalog.Get(u.Id).Name} #{Units.NumberOf(u)}" : Catalog.Get(u.Id).Name) + RarityTag(u); // T18c: "(Raro)"

    // ------------------------------------------------------------------ the bag's lines

    // "Durabilidade 37/60 · Gasta" and the maximum lost to repairs
    private List<PlainsHud.BagLine> DurabilityLines(ItemUnit u)
    {
        var st = DurabilityRules.StateOf(u, DurRules);
        var kind = st switch { WearState.Broken or WearState.Danger => PlainsHud.BagLineKind.Missing, WearState.Worn => PlainsHud.BagLineKind.Worse, _ => PlainsHud.BagLineKind.Ok };
        var lines = new List<PlainsHud.BagLine> { new($"Durabilidade {u.Shown}/{u.Max}{(st == WearState.Fine ? "" : " · " + DurabilityRules.Word(st))}", kind) };
        if (u.Repairs > 0) lines.Add(new($"Consertada {u.Repairs}× · máximo {u.Max} (era {u.Orig})", PlainsHud.BagLineKind.Plain));
        if (st == WearState.Broken) lines.Add(new(Catalog.Get(u.Id).Wear != null ? "Quebrada: não protege até ser consertada na fogueira." : Catalog.Get(u.Id).Tool != null && Catalog.Get(u.Id).Weapon == null ? "Quebrada: recusa o trabalho até ser consertada." : $"Quebrada: só dá {DurRules.BrokenDamage} de dano até ser consertada.", PlainsHud.BagLineKind.Missing));
        return lines;
    }

    // how this unit's durability compares with the one in the hand / worn in its slot
    private PlainsHud.BagLine? DurabilityCompare(ItemUnit u)
    {
        var d = Catalog.Get(u.Id);
        ItemUnit? now = d.Wear != null ? WornUnit(d.Wear.Slot) : d.Equip.Length > 0 ? HandUnitNow : null;
        if (now == null || now.Uid == u.Uid) return null;
        return new PlainsHud.BagLine($"Durabilidade: {UnitName(now)} {now.Shown}/{now.Max} → esta {u.Shown}/{u.Max}", u.Fraction > now.Fraction + 0.001f ? PlainsHud.BagLineKind.Better : u.Fraction < now.Fraction - 0.001f ? PlainsHud.BagLineKind.Worse : PlainsHud.BagLineKind.Plain);
    }

    // the bag's slots of a piece that wears: one per unit, each with its durability (decision: two equal pieces in
    // different states show apart), what using it does and how it compares with the one in use
    private List<PlainsHud.Row> UnitRows(ItemDef d, string slotKey)
    {
        var rows = new List<PlainsHud.Row>();
        foreach (var u in Units.Of(d.Id))
        {
            bool worn = d.Wear != null && IsWorn(d.Id) && WornUnit(d.Wear.Slot)?.Uid == u.Uid;
            bool inHand = d.Wear == null && d.Equip.Length > 0 && EquippedItem == d.Id && HandUnit == u.Uid;
            bool on = worn || inHand;
            string tag = d.Wear != null ? (worn ? (d.Wear.Slot == "cabeca" ? "  [na cabeça]" : "  [vestindo]") : Game.Bindings.F("  [[use]: vestir]"))
                : d.Sharpen ? Game.Bindings.F("  [[use]: afiar]") : inHand ? "  [na mão]" : Game.Bindings.F("  [[use]: equipar]");
            string action = d.Wear != null ? (worn ? (d.Base ? "Vestindo" : "Tirar") : "Vestir") : d.Sharpen ? "Afiar" : inHand ? "Na mão" : "Equipar";
            var st = DurabilityRules.StateOf(u, DurRules);
            string word = st == WearState.Fine ? "" : $" ({DurabilityRules.Word(st)})";
            var lines = DurabilityLines(u);
            if (DurabilityCompare(u) is { } dc) lines.Add(dc);
            lines.AddRange(BonusLines(d, u)); // T18c: rarity, material and the bonus compared with what is active
            lines.AddRange(FrontCompareLines(d, u)); // T18c: the tree or rock in front, the hand's tool and this one side by side
            lines.AddRange(ToolKiBagLines(d, u)); // T05b: plain × reinforced with this unit
            if (d.Sharpen) lines.AddRange(WhetstoneLines());
            bool sibling = !on && ((d.Wear != null && IsWorn(d.Id)) || (d.Wear == null && EquippedItem == d.Id));
            if (sibling) lines.Add(new(d.Wear != null ? "Outra unidade da peça que você veste: vestir troca por esta." : "Outra unidade da que está na mão: equipar troca por esta.", PlainsHud.BagLineKind.Plain));
            else { lines.AddRange(CompareLines(d)); lines.AddRange(EquipCompareLines(d)); }
            rows.Add(new PlainsHud.Row(false, $"{d.Id}@{u.Uid}", $"{UnitName(u)} {u.Shown}/{u.Max}{word}{tag}", $"{d.Description} Durabilidade {u.Shown}/{u.Max}{word}.".Trim(),
                d.Wear != null ? !(worn && d.Base) : !inHand, Icon: d.Id, Count: 1, Equipped: on, Action: action, Name: $"{UnitName(u)} · {u.Shown}/{u.Max}", Lines: lines, Slot: slotKey,
                Wear: u.Fraction, Broken: u.Broken));
        }
        return rows;
    }

    // the whetstone's row: what sharpening would do now
    private List<PlainsHud.BagLine> WhetstoneLines()
    {
        var lines = new List<PlainsHud.BagLine>();
        if (HandUnitNow is not { } h || Catalog.Get(h.Id).Wear != null) { lines.Add(new("Na mão: nada a afiar (empunhe a lâmina ou a ferramenta).", PlainsHud.BagLineKind.Missing)); return lines; }
        var p = DurabilityRules.Preview(h, DurRules, DurRules.WhetstoneRestores, Skills.Grade("fabricacao"), whetstone: true);
        lines.Add(new($"Afiar o que está na mão: {UnitName(h)}", PlainsHud.BagLineKind.Head));
        lines.AddRange(RepairPreviewLines(p, h, whetstone: true));
        return lines;
    }

    private List<PlainsHud.BagLine> RepairPreviewLines(RepairPreview p, ItemUnit u, bool whetstone)
    {
        var lines = new List<PlainsHud.BagLine>();
        if (p.Full) { lines.Add(new("Inteira: nada a consertar (não gasta nada, não dá prática).", PlainsHud.BagLineKind.Plain)); return lines; }
        if (p.Destroys) { lines.Add(new($"✗ Este conserto leva o máximo a 0 ({p.MaxBefore} − {p.Loss}): a peça se desfaz e o material se perde.", PlainsHud.BagLineKind.Missing)); return lines; }
        int pct = (int)System.Math.Round((DurRules.RepairLossFirst + DurRules.RepairLossStep * u.Repairs) * (whetstone ? DurRules.WhetstoneLossFactor : 1) * 100);
        lines.Add(new($"Durabilidade {p.DurBefore}/{p.MaxBefore} → {p.DurAfter}/{p.MaxAfter} (+{p.Gain})", PlainsHud.BagLineKind.Better));
        lines.Add(new($"Máximo {p.MaxBefore} → {p.MaxAfter} (−{p.Loss}: {u.Repairs + 1}º conserto, {pct}% do original {u.Orig})", PlainsHud.BagLineKind.Worse));
        int g = Skills.Grade("fabricacao");
        float bonus = DurabilitySettings.ByGrade(DurRules.RepairBonusByGrade, g);
        if (bonus > 0) lines.Add(new($"Fabricação {Data.GradeNames.ElementAtOrDefault(g)}: o conserto rende +{bonus * 100:0}%", PlainsHud.BagLineKind.Plain));
        return lines;
    }

    // ------------------------------------------------------------------ repair at the fire (decision 2 A)

    private IEnumerable<ItemUnit> Repairable() =>
        Units.All.Where(u => u.Dur < u.Max - 0.0001f && Catalog.Get(u.Id).Durability?.Repair is { Item.Length: > 0 } && Catalog.Get(u.Id).Durability?.Consumable != true)
            .OrderBy(u => u.Fraction).ToList();

    // the "Consertar" rows of the fire's list: the unit, the material, durability before → after, the maximum, the practice, the flame
    private List<PlainsHud.Row> RepairRows(bool lit, bool near)
    {
        var rows = new List<PlainsHud.Row>();
        int g = Skills.Grade("fabricacao");
        foreach (var u in Repairable())
        {
            var d = Catalog.Get(u.Id);
            var r = d.Durability!.Repair!;
            var p = DurabilityRules.Preview(u, DurRules, r.Restores, g, whetstone: false);
            int have = Inventory.Count(r.Item);
            bool hasMat = have >= r.Count;
            string where = u.Uid == HandUnit && d.Id == EquippedItem ? " (na mão)" : WearingUnits.ContainsValue(u.Uid) || WornUnit(d.Wear?.Slot ?? "")?.Uid == u.Uid ? " (vestindo)" : "";
            var lines = new List<PlainsHud.BagLine> { new($"Consertar: {UnitName(u)}{where}", PlainsHud.BagLineKind.Head) };
            lines.Add(new($"{(hasMat ? "✓" : "✗")} {r.Count} {Catalog.Get(r.Item).Name}: tenho {have}", hasMat ? PlainsHud.BagLineKind.Ok : PlainsHud.BagLineKind.Missing));
            lines.AddRange(RepairPreviewLines(p, u, whetstone: false));
            float practice = DurRules.PracticePerMaterial * r.Count;
            if (practice > 0 && !p.Destroys) lines.Add(new($"Prática: {Data.Skill("fabricacao").Name} +{SkillNum(practice)}", PlainsHud.BagLineKind.Plain));
            lines.Add(new(lit && near ? "✓ precisa de chama: a fogueira está acesa" : !lit ? "✗ precisa de chama: a fogueira está em brasa (ponha lenha)" : "✗ chegue mais perto da fogueira", lit && near ? PlainsHud.BagLineKind.Ok : PlainsHud.BagLineKind.Missing));
            bool baseEnd = p.Destroys && d.Base; // the green tunic never leaves: it does not take the repair that would undo it
            if (baseEnd) lines.Add(new($"{d.Name} fica com você: não aceita o conserto que a desfaria.", PlainsHud.BagLineKind.Missing));
            string need = baseEnd ? $"{d.Name} não aceita mais consertos." : !hasMat ? $"Falta: {r.Count - have} {Catalog.Get(r.Item).Name}" : !lit ? "A fogueira está apagada: ponha lenha." : !near ? "Chegue mais perto da fogueira." : "";
            string text = $"Consertar {UnitName(u)}: {p.DurBefore}/{p.MaxBefore} → {(p.Destroys ? "se desfaz" : $"{p.DurAfter}/{p.MaxAfter}")}  ({Catalog.Get(r.Item).Name} {have}/{r.Count})";
            rows.Add(new PlainsHud.Row(false, $"conserto:{u.Uid}", text, $"{d.Name}: {d.Description}", hasMat && lit && near && !baseEnd, "Consertar",
                Icon: u.Id, Action: "Consertar", Name: $"Consertar {UnitName(u)}", Need: need, Lines: lines, Wear: u.Fraction, Broken: u.Broken));
        }
        return rows;
    }

    /// <summary>Repairs a unit at the fire whose list is open (checked again at the moment of confirming). Returns true when it was repaired.</summary>
    public bool RepairAtFire(int uid)
    {
        var u = Units.Get(uid);
        if (u == null || Catalog.Get(u.Id).Durability?.Repair is not { } r) return false;
        var rec = CookFireRecord;
        bool lit = rec == null ? LitFireNear() != null : IsLit(rec);
        if (!lit) { Hud.Toast("A fogueira está em brasa: ponha lenha para consertar."); return false; }
        if (LitFireNear() == null) { Hud.Toast("Chegue mais perto da fogueira acesa para consertar."); return false; }
        var p = DurabilityRules.Preview(u, DurRules, r.Restores, Skills.Grade("fabricacao"), whetstone: false);
        if (p.Full) { Hud.Toast($"{UnitName(u)} está inteira: nada a consertar."); return false; }
        if (p.Destroys && Catalog.Get(u.Id).Base) { Hud.Toast($"{UnitName(u)} fica com você: não aceita o conserto que a desfaria."); return false; }
        if (Inventory.Count(r.Item) < r.Count) { Hud.Toast($"Falta: {r.Count - Inventory.Count(r.Item)} {Catalog.Get(r.Item).Name}. A peça e o material ficam como estão."); return false; }
        string name = UnitName(u);
        Inventory.Remove(r.Item, r.Count);
        FinishRepair(u, p, name, $"{Catalog.Get(r.Item).Name} −{r.Count}", r.Count);
        return true;
    }

    // the repair is done: the maximum lowered, the points back (or the piece gone), the practice, the toast
    private void FinishRepair(ItemUnit u, RepairPreview p, string name, string spent, int materials)
    {
        if (p.Destroys)
        {
            bool wasHand = u.Uid == HandUnit;
            Units.Remove(u.Uid);
            Inventory.Remove(u.Id);
            if (wasHand && Inventory.Count(u.Id) <= 0) Equip("");
            ApplyWear();
            Sfx?.Play("parry");
            Hud.Toast($"{name} não aguentou mais um conserto e se desfez ({spent}).", important: true);
        }
        else
        {
            DurabilityRules.Apply(u, p);
            Sfx?.Play("pickup");
            Hud.Toast($"Consertou {name}: {p.DurBefore} → {p.DurAfter}/{p.MaxAfter} (máximo −{p.Loss}; {spent}).");
            float practice = DurRules.PracticePerMaterial * materials;
            if (practice > 0 && p.Gain > 0) Train("fabricacao", practice, null, null, $"consertar {name} ({materials} material{(materials == 1 ? "" : "is")})");
            ApplyStats(); // T18c: a repaired piece gives its bonus again
        }
        RefreshQuickBar();
        RefreshRows();
    }

    // ------------------------------------------------------------------ the whetstone (decision 2 B)

    /// <summary>Sharpens the blade or tool in the hand with a Pedra de Amolar (in any place). Returns true when it did.</summary>
    public bool Sharpen()
    {
        var stones = Units.Of(DurRules.WhetstoneItem);
        if (stones.Count == 0) { Hud.Toast("Sem Pedra de Amolar."); return false; }
        if (HandUnitNow is not { } h || Catalog.Get(h.Id).Wear != null) { Hud.Toast("Empunhe a lâmina ou a ferramenta que quer afiar. Roupas só na fogueira."); return false; }
        var p = DurabilityRules.Preview(h, DurRules, DurRules.WhetstoneRestores, Skills.Grade("fabricacao"), whetstone: true);
        if (p.Full) { Hud.Toast($"{UnitName(h)} está inteira: nada a afiar."); return false; }
        var stone = DurabilityRules.PickForShortcut(stones, 0, "mais_gasta") ?? stones[0];
        string name = UnitName(h);
        FinishRepair(h, p, name, "1 uso da Pedra de Amolar", 1);
        Announce(stone, DurabilityRules.Wear(stone, 1, DurRules), inHand: false);
        return true;
    }

    // ------------------------------------------------------------------ the journey

    // T18b: the units, the one in the hand and the ones worn
    private void SnapshotUnits(SaveData d)
    {
        d.Units = Units.All.Select(u => new ItemUnit { Uid = u.Uid, Id = u.Id, Dur = u.Dur, Max = u.Max, Orig = u.Orig, Repairs = u.Repairs,
            Rarity = u.Rarity, Bonus = u.Bonus == null ? null : new Dictionary<string, int>(u.Bonus) }).ToList(); // T18c: the roll stays with the unit
        d.UnitSeq = Units.Seq;
        d.HandUnit = HandUnit;
        d.WearingUnits = new Dictionary<string, int>(WearingUnits);
        d.LastUnits = new Dictionary<string, int>(LastUnits);
    }

    /// <summary>
    /// The units of a journey. A journey from before the T18b (format 2, no units) gets every piece as a full unit: the
    /// bag's counts make them, so loading it again never makes more; the hand and the clothes then take the first unit
    /// of what they held (the colete worn and another in the bag: two units, the worn one is #1).
    /// </summary>
    private void RestoreUnits(SaveData? d)
    {
        if (d?.Units != null) Units.Restore(d.Units, d.UnitSeq); else Units.Clear();
        SyncAllUnits();
        HandUnit = d?.HandUnit ?? 0;
        foreach (var slot in EquipRules.Slots) WearingUnits[slot] = d?.WearingUnits != null && d.WearingUnits.TryGetValue(slot, out var w) ? w : 0;
        LastUnits.Clear();
        if (d?.LastUnits != null) foreach (var (k, v) in d.LastUnits) LastUnits[k] = v;
    }
}
