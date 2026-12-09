using System.Collections.Generic;
using System.Linq;
using Godot;
using SpiritOfMurin.Elements;
using SpiritOfMurin.Characters;
using SpiritOfMurin.Caves;
using SpiritOfMurin.Creatures;
using SpiritOfMurin.Items;
using SpiritOfMurin.Progression;
using SpiritOfMurin.Save;
using SpiritOfMurin.Audio;
using SpiritOfMurin.Combat;
using SpiritOfMurin.Vale;
using SpiritOfMurin.Game;

namespace SpiritOfMurin.Plains;

public partial class PlainsGame
{
    /// <summary>Opens or closes the Livro de Técnicas.</summary>
    public void ToggleBook()
    {
        if (Hud.BookOpen) { Hud.ShowBook(null); Player.InputLocked = false; Player.ReleaseGuard(); return; }
        if (Hud.InventoryOpen) Hud.ShowInventory(false);
        if (Hud.SheetOpen) Hud.ShowSheet(false);
        Hud.ShowBook(BookRows()); Player.InputLocked = true;
    }

    /// <summary>The book's pages, with the state of each prologue technique and its command, cost and effect in force.</summary>
    public List<BookPage> BookRows()
    {
        var pages = BookPage.Build(Book, Tech, null, plains: true, ConductionBookLines);
        foreach (var page in pages) // atelier 04: the correct execution, the progress, the next effect, what changed
            if (Book.FirstOrDefault(b => b.Name == page.Id) is { Tech.Length: > 0 } entry) page.Numbers.AddRange(MasteryLines(entry.Tech));
        if (pages.Count == 0) pages.Add(new BookPage { Id = "", Name = "(vazio)", Text = "(vazio)", Kind = "fragmento", Enabled = false, Origin = "Esta jornada começou direto na Planície: o Livro não traz páginas do Vale." });
        return pages;
    }

    /// <summary>The state, cost and effect in force of a prologue technique (one line for the book).</summary>
    public string TechniqueLine(string id)
    {
        var st = Tech.State(id);
        if (st == TechniqueState.Sealed) return $"Selada: volta enfraquecida no nível {Tech.Data.UnlockLevel}.";
        var p = Tech.Params(id); if (p == null) return "";
        string cost = $"custo: {Player.KiCostOf(id, p.KiCost):0} Ki, {p.VigorCost:0} vigor"; // T18c: the Disparo with a conducting weapon
        return id switch
        {
            "ki_wave" => $"{(st == TechniqueState.Weakened ? "Enfraquecida" : "Plena")} · {cost} · alcance {p.Range:0} px · dano {p.Damage}",
            "side_step" => $"{(st == TechniqueState.Weakened ? "Enfraquecida" : "Plena")} · {cost} · contorna {p.Angle:0}° · raio até {p.RadiusMax:0} px",
            "dash" => $"{(st == TechniqueState.Weakened ? "Enfraquecida" : "Plena")} · {cost} · {p.Distance:0} px",
            "thrust" => $"{(st == TechniqueState.Weakened ? "Enfraquecida" : "Plena")} · {cost} · alcance {p.Reach:0} px · dano {p.Damage}",
            "lamina" => $"{(st == TechniqueState.Weakened ? "Enfraquecida" : "Plena")} · dano {p.Damage} · alcance {p.Range:0} px",
            _ => "",
        };
    }

    // T19: a lit fire (the clearing's or one built, in the place you are in) within acampamento.json → cook_radius
    private bool NearStation(string station) => station.Length == 0 || (station == "fogueira" && LitFireNear() != null);

    // ------------------------------------------------------------------ inventory

    /// <summary>Opens or closes the inventory (the body stops while it is open).</summary>
    public void ToggleInventory()
    {
        if (Hud.SheetOpen) Hud.ShowSheet(false);
        bool open = !Hud.InventoryOpen;
        _cookFire = null; // T19: the bag key opens the normal bag (the fire's list opens with E at a fire)
        _villageStation = null; // T15: and leaves the stall's or the workshop's list
        if (open) { Hud.Bag.ActiveTab = 0; Hud.SetRows(new()); } // the bag opens on "Tudo" (T06)
        RefreshRows();
        Hud.ShowInventory(open);
        Player.InputLocked = open;
        if (!open) Player.ReleaseGuard();
    }

    private void RefreshHands() => Hud.SetHands((EquippedItem.Length > 0 ? Catalog.Get(EquippedItem).Name : Player.Equipped == Player.Weapon.Sword ? "espada" : "vazias")
        + (HasPocket("erva") || HasPocket("comida") ? Bindings.F(" · Bolsa Simples ([heal] erva, [eat] comida)") : ""));

    /// <summary>
    /// Puts an item in the hand (its <c>equip</c>: knife, axe, pickaxe) or empties the hand (""). The tool's numbers
    /// (reach, damage) come from the item's <c>tool</c> data.
    /// </summary>
    public void Equip(string itemId)
    {
        var d = itemId.Length > 0 ? Catalog.Get(itemId) : null;
        EquippedItem = d == null || d.Equip.Length == 0 ? "" : itemId;
        TakeHandUnit(EquippedItem); // T18b: which unit of it
        Player.Equipped = d?.Equip switch { "knife" => Player.Weapon.Knife, "axe" => Player.Weapon.Axe, "pickaxe" => Player.Weapon.Pickaxe, "shovel" => Player.Weapon.Shovel, "weapon" => Player.Weapon.Sword, _ => Player.Weapon.None };
        ApplyWeapon(d); // T18: the weapon's drawing, numbers and techniques
        Player.ToolReach = d?.Tool?.Reach ?? 0; Player.ToolDamage = d?.Tool?.Damage ?? 0;
        UpdateCutCost(); // T10: the shovel's Vigor per strike
        ApplyStats(); // T18c: the bonus and the conduction of what is in hand now (the one before leaves with it)
        RefreshHands();
    }

    /// <summary>The tool in hand (null with empty hands or a weapon that is no tool).</summary>
    public ToolDef? ToolInHand => EquippedItem.Length > 0 ? Catalog.Get(EquippedItem).Tool : null;

    /// <summary>What using an item does now, in words (shown in the inventory).</summary>
    public string Effect(ItemDef d)
    {
        var parts = new List<string>();
        if (d.RegenAmount > 0) parts.Add($"+{d.RegenAmount * (d.Medicine ? Stats.MedicinePotency : 1):0.0} Vida em {d.RegenSeconds:0} s");
        if (d.HealNow > 0) parts.Add($"+{d.HealNow * (d.Medicine ? Stats.MedicinePotency : 1):0.0} Vida na hora");
        if (d.VigorNow > 0) parts.Add($"+{HarvestRules.CookedVigor(Data, d.VigorNow, Skills.Grade("preparo")):0} vigor");
        if (d.Antidote) parts.Add("neutraliza o veneno da víbora"); // T08b
        if (d.Passive.Length > 0) parts.Add(Bindings.F(d.Passive)); // T06b: the passive names keys with tokens ([heal], [eat]), so a remap shows
        return parts.Count == 0 ? "" : "Efeito: " + string.Join(", ", parts) + ".";
    }

    /// <summary>The bag's open tab id ("tudo", "ferramenta", …, "fabricacao").</summary>
    public string BagTab => BagRules.Tabs[Mathf.Clamp(Hud.Bag.ActiveTab, 0, BagRules.Tabs.Length - 1)].Id;

    /// <summary>Opens a tab of the bag (wrapping around).</summary>
    public void SetBagTab(int t)
    {
        int n = BagRules.Tabs.Length;
        Hud.Bag.ActiveTab = ((t % n) + n) % n;
        _cookFire = null; // T19: changing the tab leaves the fire's list
        _villageStation = null; // T15: and the stall's or the workshop's
        Hud.SetRows(new()); // the selection goes back to the first slot
        RefreshRows();
    }

    // the numbers of a thing held in hand: reach and damage on animals (FOR included); the knife's when it has none of its own
    private (float Reach, float Damage) HandNumbers(ItemDef? d)
    {
        if (d == null) return (0, 0);
        float reach = d.Tool is { Reach: > 0 } t ? t.Reach : Player.Tuning.KnifeReach;
        int dmg = d.Tool is { Damage: > 0 } t2 ? t2.Damage : Player.Tuning.KnifeDamage;
        return (reach, dmg * Stats.MeleeDamageMultiplier);
    }

    // how an item that goes in the hand compares with what is in the hand now, in strikes on the same tree or rock
    private List<PlainsHud.BagLine> CompareLines(ItemDef other)
    {
        var lines = new List<PlainsHud.BagLine>();
        if (other.Equip.Length == 0) return lines;
        if (other.Id == EquippedItem) { lines.Add(new("Está na sua mão.", PlainsHud.BagLineKind.Head)); return lines; }
        if (other.Wear != null || other.Tool == null) return lines; // T18: clothes and weapons without a tool compare in EquipCompareLines
        var hand = EquippedItem.Length > 0 ? Catalog.Get(EquippedItem) : null;
        var (hr, hd) = HandNumbers(hand); var (or, od) = HandNumbers(other);
        lines.Add(new(hand == null ? $"Mãos vazias → com {other.Name}:" : $"Na mão: {hand.Name} → se trocar:", PlainsHud.BagLineKind.Head));
        foreach (var c in BagRules.CompareTools(hand?.Tool, hr, hd, other.Tool, or, od, Elements.All.Values))
            lines.Add(new($"{c.What}: {c.Hand} → {c.Other}", c.Better ? PlainsHud.BagLineKind.Better : c.Worse ? PlainsHud.BagLineKind.Worse : PlainsHud.BagLineKind.Plain));
        return lines;
    }

    private void RefreshRows()
    {
        var rows = new List<PlainsHud.Row>();
        string tab = BagTab;
        var slots = QuickSlots();
        if (_cookFire != null) { Hud.SetRows(FireRows()); Hud.SetMoney(Wallet.Coins); RefreshHands(); return; } // T19: E at a fire
        if (_villageStation != null) { Hud.SetRows(VillageRows()); Hud.SetMoney(Wallet.Coins); RefreshHands(); return; } // T15: Tia Lumi's stall, Mestre Brasa's workshop
        if (tab != "fabricacao")
            foreach (var (id, count) in BagEntries())
            {
                var d = Catalog.Get(id);
                if (!BagRules.InTab(d, tab)) continue;
                bool worn = d.Wear != null && IsWorn(id); // T18: the robe and the hat on the body
                bool inHand = id == EquippedItem || worn;
                string tag = d.Wear != null ? (worn ? (d.Wear.Slot == "cabeca" ? "  [na cabeça]" : "  [vestindo]") : Bindings.F("  [[use]: vestir]"))
                    : d.Equip.Length > 0 ? (inHand ? "  [na mão]" : Bindings.F("  [[use]: equipar]")) : d.Place.Length > 0 ? Bindings.F("  [[use]: montar]") : d.Usable ? Bindings.F("  [[use]: usar]") : "";
                string action = d.Wear != null ? (worn ? (d.Base ? "Vestindo" : "Tirar") : "Vestir") : d.Equip.Length > 0 ? (inHand ? "Na mão" : "Equipar") : d.Place.Length > 0 ? "Montar"
                    : d.Usable ? (id.StartsWith("carne") || id.StartsWith("broto") || id.StartsWith("caldo") ? "Comer" : id.StartsWith("cha_") || id.StartsWith("infusao") ? "Beber" : "Usar") : "";
                string detail = (d.Description + " " + Effect(d)).Trim() + (action.Length > 0 ? "" : id.StartsWith("carne") ? " Crua: asse na fogueira (Fabricação) para poder comer." : " Material: serve para fabricar.");
                int slot = System.Array.IndexOf(slots, id);
                if (Wears(id)) { rows.AddRange(UnitRows(d, slot >= 0 ? QuickKey(slot) : "")); continue; } // T18b: one slot per unit
                rows.Add(new PlainsHud.Row(false, id, $"{d.Name} ×{count}{tag}", detail, d.Wear != null ? !(worn && d.Base) : !inHand, Icon: id, Count: count, Equipped: inHand, Action: action, Name: d.Name,
                    Lines: CompareLines(d).Concat(EquipCompareLines(d)).Concat(EffectNowLines(d)).ToList(), Slot: slot >= 0 ? QuickKey(slot) : ""));
            }
        else
        {
            bool first = true;
            foreach (var r in Catalog.Recipes.Where(RecipeKnown)) // T10: the Pá Lapidada shows once the Pá Velha was found
            {
                var o = Catalog.Get(r.Output);
                var needs = BagRules.Needs(r, Inventory.Count, Catalog);
                string where = r.Station == "fogueira" ? " · na fogueira" : "";
                bool can = Inventory.CanCraft(r) && NearStation(r.Station);
                string need = !Inventory.CanCraft(r) ? "Falta: " + string.Join(", ", needs.Where(n => !n.Ok).Select(n => $"{n.Needed - n.Have} {n.Name}").Concat(r.Needs.Where(kv => Inventory.Count(kv.Key) < kv.Value).Select(kv => $"{Catalog.Get(kv.Key).Name} (fica na bolsa)"))) : !NearStation(r.Station) ? "Só junto a uma fogueira acesa." : "";
                var lines = new List<PlainsHud.BagLine> { new("Ingredientes:", PlainsHud.BagLineKind.Head) };
                lines.AddRange(needs.Select(n => new PlainsHud.BagLine((n.Ok ? "✓ " : "✗ ") + n.Line, n.Ok ? PlainsHud.BagLineKind.Ok : PlainsHud.BagLineKind.Missing)));
                lines.AddRange(r.Needs.Select(kv => new PlainsHud.BagLine($"{(Inventory.Count(kv.Key) >= kv.Value ? "✓" : "✗")} {Catalog.Get(kv.Key).Name} na bolsa (não se gasta)", Inventory.Count(kv.Key) >= kv.Value ? PlainsHud.BagLineKind.Ok : PlainsHud.BagLineKind.Missing))); // T19
                if (r.Station == "fogueira") lines.Add(new(NearStation(r.Station) ? "✓ junto a uma fogueira acesa" : "✗ só junto a uma fogueira acesa", NearStation(r.Station) ? PlainsHud.BagLineKind.Ok : PlainsHud.BagLineKind.Missing));
                lines.AddRange(RecipeOutcomeLines(r)); // T19: what it makes, one portion's effect now, the practice
                lines.AddRange(CompareLines(o)); lines.AddRange(EquipCompareLines(o)); // T18: weapons and clothes compare too
                string inputs = string.Join(" + ", r.Inputs.Select(kv => $"{Catalog.Get(kv.Key).Name} {Inventory.Count(kv.Key)}/{kv.Value}"));
                rows.Add(new PlainsHud.Row(true, r.Id, $"{(r.Count > 1 ? r.Count + "× " : "")}{o.Name}  ({inputs}){where}", $"Resultado: {r.Count} {o.Name}. {o.Description} {Effect(o)}".Trim(), can, first ? "Fabricar" : "",
                    Icon: r.Output, Count: r.Count, Action: "Fabricar", Name: $"Fabricar {o.Name}", Need: need, Lines: lines));
                first = false;
            }
        }
        Hud.SetRows(rows);
        Hud.SetMoney(Wallet.Coins);
        RefreshHands();
    }

    /// <summary>Uses, equips or crafts the selected inventory row.</summary>
    public void ActOnSelection()
    {
        if (Hud.Rows.Count == 0) return;
        var row = Hud.Rows[Hud.Selected];
        if (row.Id.StartsWith("fogueira:")) { FireAction(row.Id); return; } // T19: firewood, taking the fire down
        if (row.Id.StartsWith("vila:")) { VillageAction(row.Id); return; } // T15: buy, sell, repair, order, pick up
        if (row.Id.StartsWith("conserto:")) { if (int.TryParse(row.Id["conserto:".Length..], out int uid)) RepairAtFire(uid); return; } // T18b
        if (row.IsRecipe) Craft(row.Id);
        else UseItem(row.Id);
    }

    /// <summary>Crafts a recipe by id (consumes the inputs once). Returns true when it was made.</summary>
    public bool Craft(string recipeId)
    {
        var r = Catalog.Recipes.FirstOrDefault(x => x.Id == recipeId);
        if (r == null || !RecipeKnown(r)) return false;
        if (!NearStation(r.Station)) { Hud.Toast("Isso se faz junto a uma fogueira acesa (a da clareira ou uma que você montou)."); return false; }
        if (r.Station != "fogueira") _craftGrade = Skills.Grade("fabricacao"); // T18b: a piece made now gets the grade's maximum
        bool made = Inventory.Craft(r);
        _craftGrade = -1;
        if (!made)
        {
            var missing = r.Inputs.Where(kv => Inventory.Count(kv.Key) < kv.Value).Select(kv => Catalog.Get(kv.Key).Name);
            Hud.Toast("Falta: " + string.Join(", ", missing));
            return false;
        }
        var o = Catalog.Get(r.Output);
        string used = string.Join(", ", r.Inputs.Select(kv => $"{Catalog.Get(kv.Key).Name} −{kv.Value}"));
        bool meat = r.Output.StartsWith("carne");
        Hud.Toast($"{(r.Station == "fogueira" ? (meat ? "Assou" : "Preparou") : "Fabricou")} {r.Count} {o.Name} ({used}). {Effect(o)}".Trim());
        // T20/T19: the practice goes to the recipe's proficiency (recipes[].skill; empty: preparo at the fire, fabricacao at
        // the bench), once per recipe made; building, refuelling or taking down a fire and wearing a piece never come here
        var (skill, amount, variety, _) = RecipePractice(r);
        if (r.Station == "fogueira")
        {
            // every piece cooked is new: no key (T20), the first of each kind gives the variety bonus
            Train(skill, amount, null, variety, $"{(meat ? "assar" : "preparar")} {r.Count} {o.Name}");
            GainXp(Data.Xp.MeatCooked, meat ? "carne assada" : "preparo na fogueira");
        }
        else
        {
            // T20: Fabricação once per recipe made: the inputs used and the pieces finished, the discovery once per identity
            // (equipping the piece or using the pockets G and H never comes here)
            int inputs = r.Inputs.Values.Sum();
            Train(skill, amount, null, variety, $"fabricar {r.Count} {o.Name} ({inputs} ingrediente{(inputs == 1 ? "" : "s")})");
            if (_crafted.Add(r.Id)) GainXp(Data.Xp.FirstCraft, $"primeira {o.Name}");
        }
        if (Catalog.Get(r.Output).Pockets.Count > 0) AnnouncePockets(made: true); // T06b: the two pockets, said once
        RefreshRows();
        return true;
    }

    /// <summary>Uses or equips an item by id. Returns true when something happened.</summary>
    public bool UseItem(string id)
    {
        // T18b: a bag row of one unit ("picareta_pedra@7") equips or wears that unit
        int at = id.IndexOf('@');
        if (at > 0) { int.TryParse(id[(at + 1)..], out _preferUnit); id = id[..at]; }
        else _preferUnit = 0;
        var d = Catalog.Get(id);
        if (d.Sharpen) { _preferUnit = 0; bool sharp = Sharpen(); RefreshRows(); return sharp; } // T18b: the Pedra de Amolar
        if (d.Wear != null) { bool changed = ToggleWear(id); RefreshRows(); return changed; } // T18: robe and hat
        if (Inventory.Count(id) <= 0) return false;
        if (d.Equip.Length > 0)
        {
            // T18b: the same unit again empties the hand; another unit of the item in hand changes to it; the shortcut (no
            // unit asked) takes the hand's, else the most worn that still works, and refuses when they are all broken
            bool sameUnit = EquippedItem == id && (_preferUnit == 0 || _preferUnit == HandUnit);
            if (!sameUnit && _preferUnit == 0 && Wears(id) && DurabilityRules.PickForShortcut(Units.Of(id), EquippedItem == id ? HandUnit : 0, DurRules.QuickSlotPick) == null)
            { Hud.Toast($"{d.Name}: {(Units.Of(id).Count > 1 ? "todas quebradas" : "quebrada")}. Conserte na fogueira acesa{(d.Wear == null ? " ou com a Pedra de Amolar" : "")}."); return false; }
            Equip(sameUnit ? "" : id);
            Hud.Toast(EquippedItem == id ? (HandUnitNow is { } hu ? $"{UnitName(hu)} na mão ({hu.Shown}/{hu.Max})." : $"{d.Name} na mão.") : "Mãos vazias.");
            RefreshRows();
            return true;
        }
        if (d.Torch) { Inventory.Remove(id); LightTorch(); RefreshQuickBar(); return true; } // T11: the torch
        if (d.Place == "campfire") return StartPlacing(); // T19: the kit is spent only when the place is confirmed
        if (!d.Usable) { Hud.Toast($"{d.Name}: {d.Description}"); return false; }
        bool heals = d.RegenAmount > 0 || d.HealNow > 0;
        bool cures = d.Antidote && Venom.Active; // T08b: the Raiz Amarga is worth using at full Vida when poisoned
        bool wards = d.VenomWardSeconds > 0; // T19: the infusion protects even with no venom now
        if (d.Antidote && !heals && !cures && !wards) { Hud.Toast("Não há veneno para neutralizar."); return false; }
        if (FoodRefusal(d) is { } no) { Hud.Toast(no); return false; } // T19: the tea with venom or with the Ki full
        if (heals && !cures && !wards && Player.Health + Player.PendingRegen >= Player.MaxHealth) { Hud.Toast("A Vida já está cheia."); return false; }
        if (!heals && d.VigorNow > 0 && Player.Vigor >= Player.MaxVigor - 0.5f) { Hud.Toast("O vigor já está cheio."); return false; }
        string before = string.Join(" · ", EffectNow(d)); // T19: the numbers of the moment, said in the toast
        Inventory.Remove(id);
        float pot = d.Medicine ? Stats.MedicinePotency : 1f;
        if (d.HealNow > 0) Player.Heal(d.HealNow * pot);
        if (d.RegenAmount > 0) Player.AddRegen(d.RegenAmount * pot, d.RegenSeconds);
        if (d.VigorNow > 0) Player.RestoreVigor(HarvestRules.CookedVigor(Data, d.VigorNow, Skills.Grade("preparo")));
        ApplyFoodEffects(d); // T19: Ki and the protection against the next bite
        if (cures && CureVenom()) Hud.Toast(d.Id == "raiz_amarga" ? "O amargor corta o veneno: neutralizado." : $"{d.Name}: o veneno foi neutralizado.", important: true);
        Hud.Toast($"Usou {d.Name}. {(before.Length > 0 ? before : Effect(d))}   (resta {Inventory.Count(id)})");
        return true;
    }

    // ------------------------------------------------------------------ item shortcuts (T06)

    /// <summary>What each shortcut holds now (8 slots: keys 1-6, Q, R by default), from the preferences.</summary>
    public string[] QuickSlots()
    {
        var saved = Prefs.Load().QuickSlots;
        var slots = new string[Bindings.QuickActions.Length];
        for (int i = 0; i < slots.Length; i++) slots[i] = saved.TryGetValue((i + 1).ToString(), out var id) ? id : "";
        return slots;
    }

    /// <summary>The key shown for a shortcut ("1", "Q"…).</summary>
    public static string QuickKey(int slot) => Bindings.Key1(Bindings.QuickActions[slot]);

    /// <summary>Puts the selected item of the bag on a shortcut (again: takes it off). An item sits on one shortcut only.</summary>
    public void AssignQuick(int slot)
    {
        if (Hud.Rows.Count == 0 || Hud.Rows[Hud.Selected].IsRecipe) return;
        string id = Hud.Rows[Hud.Selected].Id;
        if (id.Contains('@')) id = id[..id.IndexOf('@')]; // T18b: the shortcut keeps the item; it picks the unit when used
        if (id.StartsWith("conserto:") || id.StartsWith("fogueira:")) return;
        var p = Prefs.Load();
        string key = (slot + 1).ToString();
        bool off = p.QuickSlots.TryGetValue(key, out var was) && was == id;
        foreach (var k in p.QuickSlots.Where(kv => kv.Value == id).Select(kv => kv.Key).ToList()) p.QuickSlots.Remove(k);
        if (!off) p.QuickSlots[key] = id;
        p.Save();
        Hud.Toast(off ? $"{Catalog.Get(id).Name} saiu do atalho {QuickKey(slot)}." : $"{Catalog.Get(id).Name} no atalho {QuickKey(slot)}.");
        RefreshRows(); RefreshQuickBar();
    }

    /// <summary>Uses (or equips) the item on a shortcut. An empty or used-up shortcut says so.</summary>
    public bool UseQuick(int slot)
    {
        string id = QuickSlots()[slot];
        if (id.Length == 0) { Hud.Toast(Bindings.F($"Atalho {QuickKey(slot)} vazio: na bolsa ([inventory]), escolha um item e aperte {QuickKey(slot)}.")); return false; }
        if (Inventory.Count(id) <= 0) { Hud.Toast($"Atalho {QuickKey(slot)}: {Catalog.Get(id).Name} acabou."); RefreshQuickBar(); return false; }
        bool ok = UseItem(id);
        RefreshQuickBar();
        return ok;
    }

    /// <summary>The shortcuts row on the HUD: H (the herb, with the Bolsa Simples) and every shortcut in use, with how many are left.</summary>
    public void RefreshQuickBar()
    {
        var list = new List<QuickBar.Slot>();
        if (HasPocket("erva"))
        {
            var herbs = Inventory.Entries.Where(e => Catalog.Get(e.Id).QuickSlot).ToList();
            string icon = herbs.Count > 0 ? herbs[0].Id : "grama_sangue_q1";
            list.Add(new QuickBar.Slot(Bindings.Key1("heal"), icon, herbs.Sum(h => h.Count), "erva"));
        }
        if (HasPocket("comida")) // T06b: the food pocket, showing the food it would eat now and how much food is in the bag
        {
            var foods = Inventory.Entries.Where(e => Catalog.Get(e.Id) is { VigorNow: > 0, QuickSlot: false, Category: "consumivel" }).ToList();
            string icon = BestFood()?.Id ?? "carne_macia_assada";
            list.Add(new QuickBar.Slot(Bindings.Key1("eat"), icon, foods.Sum(f => f.Count), "comida"));
        }
        var slots = QuickSlots();
        for (int i = 0; i < slots.Length; i++)
            if (slots[i].Length > 0)
            {
                // T18b: the bar under a piece's icon is the unit the shortcut would take now
                var pick = Wears(slots[i]) ? DurabilityRules.PickForShortcut(Units.Of(slots[i]), EquippedItem == slots[i] ? HandUnit : 0, DurRules.QuickSlotPick) ?? Units.Of(slots[i]).FirstOrDefault() : null;
                list.Add(new QuickBar.Slot(QuickKey(i), slots[i], Inventory.Count(slots[i]), Catalog.Get(slots[i]).Name, pick?.Fraction ?? -1, pick?.Broken ?? false));
            }
        Hud.Quick.Set(list);
    }

    // a recipe that just became possible is announced once (T06: "assim que eu conseguir o último ingrediente")
    private void CheckNewRecipes()
    {
        var now = Catalog.Recipes.Where(r => RecipeKnown(r) && Inventory.CanCraft(r)).Select(r => r.Id).ToHashSet();
        foreach (var id in now.Where(id => !_craftable.Contains(id)))
        {
            var r = Catalog.Recipes.First(x => x.Id == id);
            Hud.Toast(Bindings.F($"Agora dá para fabricar: {Catalog.Get(r.Output).Name}{(r.Station == "fogueira" ? " (na fogueira)" : "")} — [inventory], aba Fabricação."), important: true);
        }
        _craftable = now;
        RefreshQuickBar();
    }

    /// <summary>H: with the Bolsa Simples (its herb pocket, T06b), uses the best herb without opening the inventory.</summary>
    public bool QuickHeal()
    {
        if (!HasPocket("erva")) { Hud.Toast(Bindings.F("Sem bolsa, as ervas ficam no fundo do inventário ([inventory]). Fabrique uma Bolsa Simples.")); return false; }
        var best = Inventory.Entries.Select(e => Catalog.Get(e.Id)).Where(d => d.QuickSlot).OrderByDescending(d => d.RegenAmount + d.HealNow).FirstOrDefault();
        if (best == null) { Hud.Toast("A bolsa está sem ervas."); return false; }
        return UseItem(best.Id);
    }

    // ------------------------------------------------------------------ sheet

    /// <summary>Opens or closes the character sheet.</summary>
    public void ToggleSheet()
    {
        if (Hud.InventoryOpen) Hud.ShowInventory(false);
        bool open = !Hud.SheetOpen;
        RefreshSheet();
        Hud.ShowSheet(open);
        Player.InputLocked = open;
        if (!open) Player.ReleaseGuard();
    }

    private void RefreshSheet()
    {
        var shown = Skills.Shown.ToList();
        int attrs = PlayerStats.AttributeIds.Length;
        var rows = PlayerStats.AttributeIds.Select(a =>
            new PlainsHud.Row(false, a, $"{PlayerStats.Names[a].Short} {Stats.Get(a),2}{(Stats.PieceBonus(a) > 0 ? $" (+{Stats.PieceBonus(a)})" : "")}   {PlayerStats.Names[a].Long}", "", Stats.Points > 0)).ToList(); // T18c: "FOR 3 (+2)"
        rows.AddRange(shown.Select(s => new PlainsHud.Row(false, "oficio:" + s, Data.Skill(s).Name, "", false))); // T20: one line per proficiency
        int at = Mathf.Clamp(Hud.SheetSelected, 0, rows.Count - 1);
        var detail = new List<string>();
        if (at >= attrs) detail.AddRange(SkillDetail(shown[at - attrs])); // T20: the selected proficiency: next benefit, last gain
        else
        {
            string sel = PlayerStats.AttributeIds[at];
            float herb = Catalog.Get(HarvestRules.HerbItem(Data, 1)).RegenAmount;
            detail.Add(Stats.Points > 0 ? $"Ao gastar 1 ponto em {PlayerStats.Names[sel].Short}:" : $"Sem pontos. Com 1 ponto em {PlayerStats.Names[sel].Short}:");
            detail.AddRange(Stats.Preview(sel, herb).Select(l => "  " + l));
            detail.AddRange(SheetExtras(sel)); // the next point's effect on the hand and the ceiling of CON (T06)
            detail.AddRange(SheetBonusLines(sel)); // T18c: the pieces' bonus, its origin and the cap
        }
        detail.Add("");
        detail.AddRange(RealmSheetLines()); // T13: the realm, the limit, the kept XP, the clue
        string header = $"{PlainsHud.LifeFull(Player.Health, Player.MaxHealth)} · Vigor {Mathf.FloorToInt(Player.Vigor)}/{Stats.MaxVigor:0} · Ki {Mathf.FloorToInt(Player.Ki)}/{Stats.MaxKi:0} · XP {Stats.Xp}/{Stats.XpToNext(Stats.Level)} (faltam {Stats.XpMissing}) · Pontos: {Stats.Points}";
        Hud.Sheet.Points = Stats.Points;
        Hud.Sheet.Lines.Clear();
        foreach (var a in PlayerStats.AttributeIds) Hud.Sheet.Lines.Add(new SheetPanel.Line(PlayerStats.Names[a].Short, Stats.Get(a), a == "ki" ? "Reserva de energia" : PlayerStats.Names[a].Long, Stats.PieceBonus(a))); // T18c
        Hud.Sheet.Skills.Clear();
        foreach (var s in shown)
        {
            var (have, need, max) = Skills.Bar(s);
            Hud.Sheet.Skills.Add(new SheetPanel.SkillLine(Data.Skill(s).Name, Data.GradeName(Skills.Grade(s)), Skills.Level(s), have, need, max,
                max ? "máximo" : $"{SkillNum(have)}/{need}"));
        }
        Hud.SetSheet($"Ficha — Nível {Stats.Level} · {RealmNow.Name}", header, rows, string.Join("\n", detail));
    }

    // T20: the preview box of a selected proficiency: grade and level, what it gives now, the next milestone, the last gain
    private List<string> SkillDetail(string skill)
    {
        var def = Data.Skill(skill);
        int g = Skills.Grade(skill), level = Skills.Level(skill);
        var l = new List<string> { $"{def.Name} · {Data.GradeName(g)} · nível {level}" };
        string now = Data.SkillBenefit(skill, g);
        if (now.Length > 0) l.Add("Agora: " + now);
        if (Skills.NextGradeLevel(skill) is { } next)
            l.Add($"Nível {next} ({Data.GradeName(g + 1)}, faltam {SkillNum(Skills.MissingToNextGrade(skill))}): " + Data.SkillBenefit(skill, g + 1));
        else l.Add(level >= Data.SkillCurve.MaxLevel ? "Grau e nível máximos." : $"Grau máximo. O nível segue até {Data.SkillCurve.MaxLevel}.");
        string last = Skills.LastGain(skill);
        l.Add(last.Length > 0 ? "Último ganho: " + last : "Sobe com: " + def.How);
        return l;
    }

    // what one more point means for the thing in hand (FOR) and how far CON still goes (T06), with the real formulas
    private List<string> SheetExtras(string attr)
    {
        var lines = new List<string>();
        var hand = EquippedItem.Length > 0 ? Catalog.Get(EquippedItem) : null;
        if (attr == "for")
        {
            if (hand == null) { lines.Add("  Mãos vazias: equipe uma faca ou ferramenta para ver o dano."); return lines; }
            int dmg = hand.Tool is { Damage: > 0 } t ? t.Damage : Player.Tuning.KnifeDamage;
            float now = dmg * Stats.MeleeDamageMultiplier, after = dmg * (Stats.MeleeDamageMultiplier + Data.PerPoint.ForMeleeDamage);
            static string N2(float v) => v.ToString("0.00", SpiritOfMurin.Game.UiFont.Culture); // two decimals: FOR moves the damage in hundredths
            lines.Add($"  {hand.Name} (na mão): dano em animais {N2(now)} → {N2(after)}");
            lines.Add($"  Crítico (×{Stats.CritMultiplier:0.0#}): {N2(now * Stats.CritMultiplier)} → {N2(after * Stats.CritMultiplier)}");
            if (hand.Tool != null && hand.Tool.Kind != "faca") lines.Add("  Árvores e rochas não mudam: isso é a força da ferramenta, não o FOR.");
        }
        else if (attr == "con")
        {
            float red = 1 - Stats.DamageTakenMultiplier, cap = Data.PerPoint.ConReductionCap;
            int pointsLeft = Mathf.CeilToInt((cap - red) / Mathf.Max(0.0001f, Data.PerPoint.ConDamageReduction) - 0.0001f);
            lines.Add($"  Dano recebido hoje: {Stats.DamageTakenMultiplier * 100:0}% · teto: {(1 - cap) * 100:0}% · ainda reduz {(cap - red) * 100:0} pontos ({pointsLeft} pontos de CON)");
        }
        return lines;
    }

    /// <summary>Spends a point on an attribute and applies it. Returns true when spent.</summary>
    public bool SpendPoint(string attr)
    {
        var change = Stats.Preview(attr, Catalog.Get(HarvestRules.HerbItem(Data, 1)).RegenAmount);
        if (!Stats.Spend(attr)) { Hud.Toast("Sem pontos para gastar: suba de nível."); return false; }
        ApplyStats();
        Hud.Toast($"{PlayerStats.Names[attr].Short} {Stats.Get(attr)} — {string.Join("; ", change)}");
        RefreshSheet(); RefreshRows();
        return true;
    }
}
