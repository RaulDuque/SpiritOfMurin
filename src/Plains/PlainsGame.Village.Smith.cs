using System.Collections.Generic;
using System.Linq;
using Godot;
using SpiritOfMurin.Game;
using SpiritOfMurin.Items;
using SpiritOfMurin.Save;

namespace SpiritOfMurin.Plains;

public partial class PlainsGame
{
    // Mestre Brasa's list: the orders ready, the repairs (each unit), the orders
    private List<PlainsHud.Row> SmithRows()
    {
        var smith = VillageData.Smith;
        var rows = new List<PlainsHud.Row>();
        bool open = SmithOpen;
        int coins = Wallet.Coins;
        string closed = open ? "" : "A forja dorme na brasa: volte às 6h.";
        bool first = true;
        foreach (var o in VillageOrders.Where(OrderIsReady).ToList())
        {
            rows.Add(new PlainsHud.Row(false, "vila:retirar:" + o.Model, $"Levar {ItemName(o.Model)} (paga)", Catalog.Get(o.Model).Description, open, first ? "Retirar" : "",
                Icon: o.Model, Count: 1, Action: "Levar", Name: $"Levar {ItemName(o.Model)}", Need: closed,
                Lines: new List<PlainsHud.BagLine> { new("Pronta. Já foi paga.", PlainsHud.BagLineKind.Ok), new("A grade é sorteada uma vez, ao levar.", PlainsHud.BagLineKind.Plain) }));
            first = false;
        }
        first = true;
        foreach (var u in Units.All.Where(u => Catalog.Get(u.Id).Durability is { Consumable: false, Repair.Item.Length: > 0 }).OrderBy(u => u.Fraction).ToList())
        {
            var d = Catalog.Get(u.Id);
            var r = d.Durability!.Repair!;
            var p = DurabilityRules.PreviewWithBonus(u, DurRules, r.Restores, smith.RepairBonus, whetstone: false);
            int fee = RepairFee(d);
            int have = Inventory.Count(r.Item);
            string where = u.Uid == HandUnit && d.Id == EquippedItem ? " (na mão)" : WornUnit(d.Wear?.Slot ?? "")?.Uid == u.Uid ? " (vestindo)" : "";
            var lines = new List<PlainsHud.BagLine> { new($"Consertar: {UnitName(u)}{where}", PlainsHud.BagLineKind.Head) };
            string need = closed;
            bool baseEnd = p.Destroys && d.Base;
            if (p.Full) { lines.Add(new("Inteira: nada a consertar (não cobra nada).", PlainsHud.BagLineKind.Plain)); need = "Inteira: nada a consertar."; }
            else
            {
                lines.Add(new($"{(have >= r.Count ? "✓" : "✗")} {r.Count} {ItemName(r.Item)}: tenho {have}", have >= r.Count ? PlainsHud.BagLineKind.Ok : PlainsHud.BagLineKind.Missing));
                lines.Add(new($"{(coins >= fee ? "✓" : "✗")} Mão de obra {VillageRules.Coins(fee)}: tenho {coins}{(coins >= fee ? "" : " (" + VillageRules.Short(fee - coins) + ")")}", coins >= fee ? PlainsHud.BagLineKind.Ok : PlainsHud.BagLineKind.Missing));
                if (p.Destroys)
                {
                    lines.Add(new($"✗ Aviso: o máximo desta unidade vai a 0 ({p.MaxBefore} − {p.Loss}). A peça se desfaz, e o material e a mão de obra se perdem.", PlainsHud.BagLineKind.Missing));
                    if (baseEnd) lines.Add(new($"{d.Name} fica com você: não aceita o conserto que a desfaria.", PlainsHud.BagLineKind.Missing));
                    else lines.Add(new(_smithArmed == u.Uid ? "Confirme de novo para consertar mesmo assim." : "Primeiro toque: aviso. Segundo: conserta mesmo assim.", PlainsHud.BagLineKind.Plain));
                }
                else
                {
                    int pct = (int)System.Math.Round((DurRules.RepairLossFirst + DurRules.RepairLossStep * u.Repairs) * 100);
                    lines.Add(new($"Durabilidade {p.DurBefore}/{p.MaxBefore} → {p.DurAfter}/{p.MaxAfter} (+{p.Gain})", PlainsHud.BagLineKind.Better));
                    lines.Add(new($"Máximo {p.MaxBefore} → {p.MaxAfter} (−{p.Loss}: {u.Repairs + 1}º conserto, {pct}% do original {u.Orig})", PlainsHud.BagLineKind.Worse));
                    lines.Add(new($"Mestre Brasa: o material rende +{smith.RepairBonus * 100:0}% ({r.Restores} → {System.Math.Round(r.Restores * (1 + smith.RepairBonus), System.MidpointRounding.AwayFromZero)}). Grade e propriedades ficam.", PlainsHud.BagLineKind.Plain));
                }
                lines.Add(new("Não dá prática de Fabricação.", PlainsHud.BagLineKind.Plain));
                need = need.Length > 0 ? need : baseEnd ? $"{d.Name} não aceita mais consertos." : have < r.Count ? $"Falta: {r.Count - have} {ItemName(r.Item)}" : coins < fee ? VillageRules.Short(fee - coins) + "." : "";
            }
            string result = p.Full ? "inteira" : p.Destroys ? "se desfaz" : $"{p.DurAfter}/{p.MaxAfter}";
            rows.Add(new PlainsHud.Row(false, $"vila:conserto:{u.Uid}", $"Consertar {UnitName(u)}: {p.DurBefore}/{p.MaxBefore} → {result} · {r.Count} {ItemName(r.Item)} + {VillageRules.Coins(fee)}",
                $"{d.Name}: {d.Description}", need.Length == 0, first ? "Consertar" : "", Icon: u.Id, Action: p.Destroys && _smithArmed == u.Uid ? $"Consertar mesmo assim · {fee}" : "Consertar",
                Name: $"Consertar {UnitName(u)}", Need: need, Lines: lines, Wear: u.Fraction, Broken: u.Broken));
            first = false;
        }
        if (first) rows.Add(new PlainsHud.Row(false, "vila:nada", "Nenhuma peça com durabilidade na bolsa.", "", false, "Consertar"));
        first = true;
        foreach (var od in smith.Orders)
        {
            var o = Catalog.Get(od.Id);
            var mine = VillageOrders.FirstOrDefault(x => x.Model == od.Id);
            string missing = VillageRules.Missing(od, Inventory.Count, ItemName);
            var lines = new List<PlainsHud.BagLine> { new($"Encomendar: {o.Name}", PlainsHud.BagLineKind.Head) };
            foreach (var (item, n) in od.Inputs)
                lines.Add(new($"{(Inventory.Count(item) >= n ? "✓" : "✗")} {n} {ItemName(item)}: tenho {Inventory.Count(item)}", Inventory.Count(item) >= n ? PlainsHud.BagLineKind.Ok : PlainsHud.BagLineKind.Missing));
            lines.Add(new($"{(coins >= od.Fee ? "✓" : "✗")} Mão de obra {VillageRules.Coins(od.Fee)}: tenho {coins}", coins >= od.Fee ? PlainsHud.BagLineKind.Ok : PlainsHud.BagLineKind.Missing));
            lines.Add(new("Paga uma vez, ao aceitar. Fica pronta no próximo amanhecer.", PlainsHud.BagLineKind.Plain));
            if (o.Durability is { } dur) lines.Add(new($"Sai com durabilidade {dur.Max}/{dur.Max}; a grade é sorteada ao levar. Não dá prática de Fabricação.", PlainsHud.BagLineKind.Plain));
            if (od.Hint.Length > 0) lines.Add(new(od.Hint, PlainsHud.BagLineKind.Plain));
            string need = mine != null ? (OrderIsReady(mine) ? "Pronta: leve na lista de cima." : "Já encomendada: fica pronta ao amanhecer.")
                : closed.Length > 0 ? closed : missing.Length > 0 ? "Falta: " + missing : coins < od.Fee ? VillageRules.Short(od.Fee - coins) + "." : "";
            string inputs = string.Join(", ", od.Inputs.Select(kv => $"{kv.Value} {ItemName(kv.Key)}"));
            rows.Add(new PlainsHud.Row(false, "vila:encomenda:" + od.Id, $"{o.Name} · {VillageRules.Coins(od.Fee)} + {inputs}", o.Description, need.Length == 0, first ? "Encomendar" : "",
                Icon: od.Id, Count: 1, Action: "Encomendar", Name: $"Encomendar {o.Name}", Need: need, Lines: lines));
            first = false;
        }
        return rows;
    }

    // the repair's labour: by the piece's material (rare: jade, obsidian, Casca-de-Ferro leather), not by its grade
    private int RepairFee(ItemDef d) => VillageData.Smith.RareMaterials.Contains(d.Material) ? VillageData.Smith.RepairFeeRare : VillageData.Smith.RepairFeeCommon;

    private bool OrderIsReady(VillageOrder o) => VillageRules.OrderReady(o.OrderedOn, VillageData.Smith.Order(o.Model)?.ReadyDawns ?? 1, VillageDawns);

    /// <summary>
    /// T15: Mestre Brasa repairs a unit by the T18b rule (the maximum lowered first; the material restores 50% more than its
    /// base, up to the new maximum; grade and properties kept; the repair count shared with the fire). Everything is checked
    /// before anything is spent; a full unit is refused without charge; a repair that would undo the piece is warned on the
    /// first press and done on the second. No Fabricação practice. Returns true when it was repaired (or undone).
    /// </summary>
    public bool RepairAtSmith(int uid)
    {
        var u = Units.Get(uid);
        if (u == null || Catalog.Get(u.Id).Durability is not { Repair: { Item.Length: > 0 } r }) return false;
        var d = Catalog.Get(u.Id);
        if (!SmithOpen) { Hud.Toast(VillageData.People.Brasa.Embers); return false; }
        var p = DurabilityRules.PreviewWithBonus(u, DurRules, r.Restores, VillageData.Smith.RepairBonus, whetstone: false);
        if (p.Full) { Hud.Toast($"{UnitName(u)} está inteira: nada a consertar. Não cobrei nada."); return false; }
        if (p.Destroys && d.Base) { Hud.Toast($"{UnitName(u)} fica com você: não aceita o conserto que a desfaria."); return false; }
        int fee = RepairFee(d);
        if (Inventory.Count(r.Item) < r.Count) { Hud.Toast($"Falta: {r.Count - Inventory.Count(r.Item)} {ItemName(r.Item)}. A peça, o material e o saldo ficam como estão."); return false; }
        if (Wallet.Coins < fee) { Hud.Toast($"{VillageRules.Short(fee - Wallet.Coins)}. A peça, o material e o saldo ficam como estão."); return false; }
        if (p.Destroys && _smithArmed != uid)
        {
            _smithArmed = uid;
            Hud.Toast($"Aviso: {UnitName(u)} chegou ao fim. O conserto leva o máximo a 0, e a peça se desfaz. Confirme de novo para consertar mesmo assim.", important: true);
            return false;
        }
        _smithArmed = 0;
        string name = UnitName(u);
        Inventory.Remove(r.Item, r.Count);
        Wallet.Spend(fee, out _);
        string spent = $"{r.Count} {ItemName(r.Item)} + {VillageRules.Coins(fee)}";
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
            Hud.Toast($"Mestre Brasa consertou {name}: {p.DurBefore} → {p.DurAfter}/{p.MaxAfter} (máximo −{p.Loss}; {spent}).");
            ApplyStats(); // T18c: a repaired piece gives its bonus again
        }
        RefreshQuickBar();
        return true;
    }

    /// <summary>
    /// T15: orders a piece from Mestre Brasa: at most one per model (counting one ready and not taken), the materials and the
    /// labour checked before anything is taken, then charged once. Ready at the next dawn. Returns true when accepted.
    /// </summary>
    public bool PlaceOrder(string model)
    {
        var od = VillageData.Smith.Order(model);
        if (od == null) return false;
        if (!SmithOpen) { Hud.Toast(VillageData.People.Brasa.Embers); return false; }
        if (VillageOrders.Any(o => o.Model == model)) { Hud.Toast($"{ItemName(model)} já está encomendada."); return false; }
        string missing = VillageRules.Missing(od, Inventory.Count, ItemName);
        if (missing.Length > 0) { Hud.Toast($"Falta: {missing}. Saldo e materiais ficam como estão."); return false; }
        if (Wallet.Coins < od.Fee) { Hud.Toast($"{VillageRules.Short(od.Fee - Wallet.Coins)}. Saldo e materiais ficam como estão."); return false; }
        if (!Wallet.Spend(od.Fee, out string why)) { Hud.Toast(why); return false; }
        foreach (var (item, n) in od.Inputs) Inventory.Remove(item, n);
        VillageOrders.Add(new VillageOrder { Model = model, OrderedOn = VillageDawns, Paid = od.Fee });
        Sfx?.Play("pickup");
        Hud.Toast($"Encomendou {ItemName(model)} (−{VillageRules.Coins(od.Fee)}, tem {Wallet.Coins}). Fica pronta no próximo amanhecer.");
        return true;
    }

    /// <summary>
    /// T15: takes a ready order: one unit made now (its rarity rolled once, as any piece born), the order removed. The bag has
    /// no limit today; were it full, the order would stay ready with Brasa. Returns true when taken.
    /// </summary>
    public bool PickUpOrder(string model)
    {
        var o = VillageOrders.FirstOrDefault(x => x.Model == model);
        if (o == null || !OrderIsReady(o)) { Hud.Toast("Ainda não está pronta: volte depois do amanhecer."); return false; }
        if (!SmithOpen) { Hud.Toast(VillageData.People.Brasa.Embers); return false; }
        if (!BagFits(model)) { Hud.Toast("A bolsa não tem lugar: a encomenda fica pronta com Brasa."); return false; }
        VillageOrders.Remove(o);
        int before = Units.Of(model).Select(u => u.Uid).DefaultIfEmpty(0).Max();
        AddItem(model, 1);
        var made = Units.Of(model).Where(u => u.Uid > before).OrderBy(u => u.Uid).LastOrDefault();
        Sfx?.Play("win");
        Hud.Toast($"Levou {(made != null ? UnitName(made) : ItemName(model))}{(made != null ? $" ({made.Shown}/{made.Max})" : "")}.", important: true);
        RefreshQuickBar();
        return true;
    }

}
