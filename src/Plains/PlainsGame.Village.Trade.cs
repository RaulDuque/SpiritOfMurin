using System.Collections.Generic;
using System.Linq;
using Godot;
using SpiritOfMurin.Game;
using SpiritOfMurin.Items;
using SpiritOfMurin.Save;

namespace SpiritOfMurin.Plains;

public partial class PlainsGame
{
    // ------------------------------------------------------------------ the stall's and the workshop's lists (in the bag)

    private void OpenVillageStation(string station)
    {
        if (Hud.SheetOpen) ToggleSheet();
        _cookFire = null;
        _villageStation = station;
        _smithArmed = 0;
        Hud.Bag.ActiveTab = System.Math.Max(0, System.Array.FindIndex(BagRules.Tabs, t => t.Id == "fabricacao"));
        Hud.SetRows(new());
        RefreshRows();
        if (!Hud.InventoryOpen) { Hud.ShowInventory(true); Player.InputLocked = true; }
    }

    // the rows of the open station
    private List<PlainsHud.Row> VillageRows() => _villageStation == "oficina" ? SmithRows() : ShopRows();

    private string ItemName(string item) => Catalog.Get(item).Name;

    // Tia Lumi's list: what she buys from the bag, then what she sells, each with the balance before and after
    private List<PlainsHud.Row> ShopRows()
    {
        var shop = CurrentVillageShop;
        var rows = new List<PlainsHud.Row>();
        bool open = CurrentVillageShopOpen;
        int coins = Wallet.Coins;
        bool first = true;
        foreach (var (item, count) in Inventory.Entries.ToList())
        {
            if (!shop.Buys.TryGetValue(item, out int price) || price <= 0) continue;
            var lines = new List<PlainsHud.BagLine>
            {
                new($"Vender 1 {ItemName(item)}: recebe {VillageRules.Coins(price)}", PlainsHud.BagLineKind.Head),
                new($"Saldo {coins} → {coins + price}", PlainsHud.BagLineKind.Better),
                new($"Fica com {count - 1} na bolsa", PlainsHud.BagLineKind.Plain),
                new("A venda não abastece a barraca.", PlainsHud.BagLineKind.Plain),
            };
            rows.Add(new PlainsHud.Row(false, "vila:vender:" + item, $"{ItemName(item)} ×{count} → {VillageRules.Coins(price)} cada", Catalog.Get(item).Description, open, first ? "Vender" : "",
                Icon: item, Count: count, Action: "Vender 1", Name: $"Vender {ItemName(item)}", Need: open ? "" : "A barraca está fechada.", Lines: lines));
            first = false;
        }
        if (first && shop.Buys.Count > 0) rows.Add(new PlainsHud.Row(false, "vila:nada", "Nada que Tia Lumi compre: peles, couros, carne crua, presas, tendões, ervas e raízes.", "Ela compra só materiais comuns.", false, "Vender"));
        first = true;
        foreach (var s in shop.Sells)
        {
            int stock = VillageStock.GetValueOrDefault(s.Item);
            string refusal = VillageRules.BuyRefusal(s, stock, coins, open);
            var lines = new List<PlainsHud.BagLine>
            {
                new($"Comprar 1 {ItemName(s.Item)}: paga {VillageRules.Coins(s.Price)}", PlainsHud.BagLineKind.Head),
                coins >= s.Price ? new($"Saldo {coins} → {coins - s.Price}", PlainsHud.BagLineKind.Worse) : new(VillageRules.Short(s.Price - coins), PlainsHud.BagLineKind.Missing),
                new(stock > 0 ? $"Na barraca: {stock}" : "Acabou por hoje.", stock > 0 ? PlainsHud.BagLineKind.Ok : PlainsHud.BagLineKind.Missing),
                new($"Tem na bolsa: {Inventory.Count(s.Item)}", PlainsHud.BagLineKind.Plain),
            };
            if (s.RestockDawns > 0) lines.Add(new(VillageBackOn.TryGetValue(s.Item, out int due) ? $"Volta à barraca em {due - VillageDawns} amanhecer(es)." : $"Depois de comprada, volta no {s.RestockDawns}º amanhecer.", PlainsHud.BagLineKind.Plain));
            else lines.Add(new($"Reposta até {s.Stock} a cada amanhecer.", PlainsHud.BagLineKind.Plain));
            rows.Add(new PlainsHud.Row(false, "vila:comprar:" + s.Item, $"{ItemName(s.Item)} · {VillageRules.Coins(s.Price)} · estoque {stock}", Catalog.Get(s.Item).Description, refusal.Length == 0, first ? "Comprar" : "",
                Icon: s.Item, Count: stock, Action: "Comprar 1", Name: $"Comprar {ItemName(s.Item)}", Need: refusal, Lines: lines));
            first = false;
        }
        return rows;
    }

    // a row of the stall's or the workshop's list
    private void VillageAction(string id)
    {
        if (_villageStation == "peixaria" && id.StartsWith("vila:vender:")) return;
        if (id.StartsWith("vila:vender:")) SellToLumi(id["vila:vender:".Length..]);
        else if (id.StartsWith("vila:comprar:")) BuyAtVillageShop(id["vila:comprar:".Length..], CurrentVillageShop, CurrentVillageShopOpen);
        else if (id.StartsWith("vila:conserto:") && int.TryParse(id["vila:conserto:".Length..], out int uid)) RepairAtSmith(uid);
        else if (id.StartsWith("vila:encomenda:")) PlaceOrder(id["vila:encomenda:".Length..]);
        else if (id.StartsWith("vila:retirar:")) PickUpOrder(id["vila:retirar:".Length..]);
        if (!id.StartsWith("vila:conserto:")) _smithArmed = 0;
        RefreshRows();
    }

    /// <summary>T15: sells one unit to Tia Lumi (checked: open, she buys it, it is in the bag). Returns true when sold.</summary>
    public bool SellToLumi(string item)
    {
        if (!ShopOpen) { Hud.Toast(VillageData.People.Lumi.Closed); return false; }
        if (!VillageData.Shop.Buys.TryGetValue(item, out int price) || price <= 0) { Hud.Toast("Tia Lumi não compra isso."); return false; }
        if (Inventory.Count(item) <= 0) { Hud.Toast($"Não há {ItemName(item)} na bolsa."); return false; }
        Inventory.Remove(item, 1);
        int total = Wallet.Receive(price);
        Sfx?.Play("pickup");
        Hud.Toast($"Vendeu 1 {ItemName(item)}: +{VillageRules.Coins(price)} (tem {total}).");
        return true;
    }

    /// <summary>T15: buys one unit from Tia Lumi (checked first: open, in stock, the balance). Returns true when bought.</summary>
    public bool BuyFromLumi(string item) => BuyAtVillageShop(item, VillageData.Shop, ShopOpen);

    private bool BuyAtVillageShop(string item, VillageShopDef shop, bool open)
    {
        var s = shop.Sells.FirstOrDefault(x => x.Item == item);
        if (s == null) return false;
        string refusal = VillageRules.BuyRefusal(s, VillageStock.GetValueOrDefault(item), Wallet.Coins, open);
        if (refusal.Length > 0) { Hud.Toast(refusal); return false; }
        if (!Wallet.Spend(s.Price, out string why)) { Hud.Toast(why); return false; }
        VillageStock[item] = VillageStock.GetValueOrDefault(item) - 1;
        if (s.RestockDawns > 0) VillageBackOn[item] = VillageDawns + s.RestockDawns;
        AddItem(item, 1);
        Sfx?.Play("pickup");
        Hud.Toast($"Comprou 1 {ItemName(item)}: −{VillageRules.Coins(s.Price)} (tem {Wallet.Coins}).");
        return true;
    }

    // the bag holds any number of things today (no capacity rule); the check stays for when it has one
    private static bool BagFits(string item) => item.Length > 0;

}
