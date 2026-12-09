using System.Collections.Generic;
using System.Linq;
using Godot;
using SpiritOfMurin.Elements;
using SpiritOfMurin.Game;
using SpiritOfMurin.Items;
using SpiritOfMurin.Save;

namespace SpiritOfMurin.Plains;

public partial class PlainsGame
{
    // ------------------------------------------------------------------ every frame

    /// <summary>T15: the dawns (restock, orders), the hours' look, the first entry and the refusals' pace.</summary>
    private void UpdateVillage(float dt)
    {
        _notHereWait = Mathf.Max(0, _notHereWait - dt);
        var H = VillageData.Hours;
        float hour = Sky.Hour;
        if (_villagePrevHour >= 0)
        {
            float moved = Mathf.PosMod(hour - _villagePrevHour, 24f), toDawn = Mathf.PosMod(H.Dawn - _villagePrevHour, 24f);
            if (moved > 0 && toDawn > 0 && toDawn <= moved) OnVillageDawn();
        }
        _villagePrevHour = hour;
        if (Gen.Village is not { } v) return;
        _villageLook.Time += dt;
        UpdateVillageLook(dt);
        foreach (var npc in _villageNpcs)
            if (_talkWho != npc.Who) npc.WalkDaily(dt);
        if (!VillageFound && !InCave && !InVillageRoom && IsInsideVillageFootprint(Player.GlobalPosition))
        {
            VillageFound = true;
            Hud.Banner(VillageData.Texts.Banner, 2.4f);
            AddClue("cais-da-lanterna", VillageData.Texts.Found, v.GatePixel);
            Sfx?.Play("page");
        }
    }

    // a dawn passed: the stall restocked to its limits (the bag only on its due dawn); the orders count from it
    private void OnVillageDawn()
    {
        VillageDawns++;
        VillageRules.Restock(VillageData.Shop, VillageStock, VillageBackOn, VillageDawns);
        VillageRules.Restock(VillageData.FishShop, VillageStock, VillageBackOn, VillageDawns);
        if (_villageStation != null && Hud.InventoryOpen) RefreshRows();
    }

    private readonly VillageLook _fishShopLook = new();

    private void UpdateVillageLook(float dt = 0)
    {
        var H = VillageData.Hours; var Li = VillageData.Lights;
        float hour = Sky.Hour;
        _villageLook.Hour = hour;
        _villageLook.Lanterns = VillageRules.InHours(hour, H.LanternOn, H.LanternOff);
        _villageLook.ShopOpen = ShopOpen;
        _fishShopLook.ShopOpen = FishShopOpen;
        _villageLook.Forge = SmithOpen ? 2 : 1;
        _villageLook.Evening = !VillageRules.InHours(hour, H.ShopOpen, H.ShopClose);
        _villageLook.Darkness = Sky.Darkness;
        float dark = Mathf.Max(0.35f, Sky.Darkness), flick = 0.92f + 0.08f * Mathf.Sin(_villageLook.Time * 9);
        foreach (var (l, kind) in _villageLights)
            l.Energy = kind switch
            {
                "lanterna" => _villageLook.Lanterns ? Li.LanternEnergy * dark : 0,
                "forja" => (_villageLook.Forge >= 2 ? Li.ForgeEnergy : Li.EmbersEnergy) * Sky.Darkness * flick,
                "janela" => _villageLook.Evening ? Li.WindowEnergy * dark : 0,
                _ => 0,
            };
        foreach (var n in _villageNpcs)
        {
            bool restHours = VillageRules.InHours(hour, H.RestStart, H.RestEnd);
            if (n.Who == "tratador")
            {
                n.Present = true;
                if (restHours && !n.IsAtRouteStart) n.SetReturningHome(true);
                else if (n.IsAtRouteStart) n.SetReturningHome(false);
            }
            else
                n.Present = WorksNow(n.Who);

            GenteAtividade activity;
            if (_talkWho == n.Who)
                activity = GenteAtividade.Talk;
            else if (n.Who == "brasa" && SmithOpen)
                activity = GenteAtividade.Forge;
            else if (n.Who == "tratador" && (n.IsReturningHome
                || !restHours && VillageRules.InHours(hour, H.PatrolStart, H.PatrolEnd)))
                activity = GenteAtividade.Patrol;
            else
                activity = restHours ? GenteAtividade.Rest : GenteAtividade.Idle;

            Vector2? face = _talkWho == n.Who ? Player.GlobalPosition - n.GlobalPosition : null;
            n.UpdateActivity(activity, dt, face);
        }

        if (_roomResident is { } resident)
        {
            resident.Present = !WorksNow(resident.Who);
            var activity = _talkWho == resident.Who ? GenteAtividade.Talk
                : VillageRules.InHours(hour, H.RestStart, H.RestEnd) ? GenteAtividade.Rest : GenteAtividade.Idle;
            Vector2? face = _talkWho == resident.Who ? Player.GlobalPosition - resident.GlobalPosition : null;
            resident.UpdateActivity(activity, dt, face);
        }

        if (_teaHouseResident is { } teaKeeper)
        {
            var activity = _talkWho == teaKeeper.Who ? GenteAtividade.Talk
                : VillageRules.InHours(hour, H.RestStart, H.RestEnd) ? GenteAtividade.Rest
                : VillageRules.InHours(hour, H.TeaStart, H.TeaEnd) ? GenteAtividade.ServeTea : GenteAtividade.Idle;
            Vector2? face = _talkWho == teaKeeper.Who ? Player.GlobalPosition - teaKeeper.GlobalPosition : null;
            teaKeeper.UpdateActivity(activity, dt, face);
        }
    }

    private bool WorksNow(string who) => who switch
    {
        "lumi" => ShopOpen,
        "brasa" => SmithOpen,
        "tome" => VillageRules.InHours(Sky.Hour, VillageData.Hours.TomeStart, VillageData.Hours.TomeEnd),
        "mei" => FishShopOpen,
        "tratador" => _villageNpcs.Exists(n => n.Who == "tratador")
            || !VillageRules.InHours(Sky.Hour, VillageData.Hours.RestStart, VillageData.Hours.RestEnd),
        _ => true
    };

    private bool FishShopOpen => VillageRules.InHours(Sky.Hour, VillageData.Hours.FishOpen, VillageData.Hours.FishClose);

    private VillageShopDef CurrentVillageShop => _villageStation == "peixaria" ? VillageData.FishShop : VillageData.Shop;
    private bool CurrentVillageShopOpen => _villageStation == "peixaria" ? FishShopOpen : ShopOpen;

    private void AddFishStock()
    {
        foreach (var item in VillageData.FishShop.Sells) VillageStock.TryAdd(item.Item, item.Stock);
    }

    /// <summary>T15: Tia Lumi is at her stall (6h to before 19h).</summary>
    public bool ShopOpen => VillageRules.InHours(Sky.Hour, VillageData.Hours.ShopOpen, VillageData.Hours.ShopClose);
    /// <summary>T15: Mestre Brasa works (6h to before 21h).</summary>
    public bool SmithOpen => VillageRules.InHours(Sky.Hour, VillageData.Hours.SmithOpen, VillageData.Hours.SmithClose);

    /// <summary>T15: true when a Ki shot at <paramref name="foot"/> is inside the fence (it stops there: also one fired from outside through an entrance).</summary>
    private bool WaveInVillage(Vector2 foot) => Cave == null && Gen.Village != null && Gen.InVillage(Gen.TileOfPixel(foot).X, Gen.TileOfPixel(foot).Y);

    // an offensive action refused inside the fence (said at most once a second)
    private void OnOffenseRefused()
    {
        if (_notHereWait > 0) return;
        _notHereWait = 1f;
        Hud.Toast(VillageData.Texts.NotHere);
    }

}
