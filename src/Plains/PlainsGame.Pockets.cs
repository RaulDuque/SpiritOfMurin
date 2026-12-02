using System.Collections.Generic;
using System.Linq;
using SpiritOfMurin.Game;
using SpiritOfMurin.Items;
using SpiritOfMurin.Progression;
using SpiritOfMurin.Save;

namespace SpiritOfMurin.Plains;

/// <summary>
/// T06b: the Bolsa Simples' pockets (the creator's choice of 2026-12-02). An item's <c>pockets</c> (plains_items.json)
/// says what it keeps at hand: "erva" is the herb pocket (H, since T06) and "comida" the food pocket (the "eat" action,
/// G by default, remappable in Esc → Controles). Carrying more than one bag gives nothing more: each pocket is there or
/// not. Each pocket is announced once per journey, when the bag is made or, for a journey from before T06b that already
/// had the bag, when it is loaded.
/// </summary>
public partial class PlainsGame
{
    private readonly HashSet<string> _pocketsTold = new();

    /// <summary>True when an item carried has the pocket <paramref name="pocket"/> ("erva", "comida").</summary>
    public bool HasPocket(string pocket) => Inventory.Entries.Any(e => e.Count > 0 && Catalog.Get(e.Id).Pockets.Contains(pocket));

    /// <summary>The food the food pocket would eat now: the smallest one that fills the Vigor missing, or the biggest when none does.</summary>
    public ItemDef? BestFood()
    {
        var foods = Inventory.Entries.Where(e => e.Count > 0).Select(e => Catalog.Get(e.Id))
            .Where(d => d.VigorNow > 0 && !d.QuickSlot && d.Category == "consumivel").ToList();
        if (foods.Count == 0) return null;
        float missing = Player.MaxVigor - Player.Vigor;
        float Gives(ItemDef d) => HarvestRules.CookedVigor(Data, d.VigorNow, Skills.Grade("preparo"));
        return foods.Where(d => Gives(d) >= missing).OrderBy(Gives).FirstOrDefault() ?? foods.OrderByDescending(Gives).First();
    }

    /// <summary>The food pocket (G by default): eats the food that best fills the Vigor missing now, without opening the bag.</summary>
    public bool QuickEat()
    {
        if (!HasPocket("comida")) { Hud.Toast(Bindings.F("Sem bolsa, a comida fica no fundo do inventário ([inventory]). Fabrique uma Bolsa Simples.")); return false; }
        var food = BestFood();
        if (food == null) { Hud.Toast("A bolsa está sem comida pronta. Asse carne na fogueira."); return false; }
        bool ok = UseItem(food.Id);
        RefreshQuickBar();
        return ok;
    }

    /// <summary>Says once what each pocket does: after making the bag (<paramref name="made"/>) or on loading a journey that has it.</summary>
    private void AnnouncePockets(bool made)
    {
        var have = new[] { "erva", "comida" }.Where(HasPocket).ToList();
        if (have.Count == 0) return;
        if (made)
        {
            foreach (var p in have) _pocketsTold.Add(p);
            Hud.Toast(Bindings.F("A bolsa vai na cintura, com dois bolsos: [heal] usa a melhor erva e [eat] come a comida que mais falta, sem abrir o inventário."), important: true);
            return;
        }
        // a journey from before T06b already knew the herb pocket (H): only the food pocket is news
        if (_pocketsTold.Count == 0 && have.Contains("erva")) _pocketsTold.Add("erva");
        if (have.Contains("comida") && _pocketsTold.Add("comida"))
            Hud.Toast(Bindings.F("A Bolsa Simples ganhou um bolso de comida: [eat] come a comida que mais falta (Esc → Controles para trocar a tecla)."), important: true);
    }

    private void RestorePockets(SaveData? d)
    {
        _pocketsTold.Clear();
        foreach (var p in d?.PocketsTold ?? new()) _pocketsTold.Add(p);
    }

    private void SnapshotPockets(SaveData save) => save.PocketsTold = _pocketsTold.OrderBy(p => p).ToList();
}
