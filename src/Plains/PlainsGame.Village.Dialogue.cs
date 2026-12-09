using System.Collections.Generic;
using System.Linq;
using Godot;
using SpiritOfMurin.Game;
using SpiritOfMurin.Items;
using SpiritOfMurin.Save;

namespace SpiritOfMurin.Plains;

public partial class PlainsGame
{
    // ------------------------------------------------------------------ conversations

    /// <summary>T15: E on a villager: the line and the options (W/S, E or a click; Esc leaves).</summary>
    public bool TalkTo(VillageNpc n)
    {
        if (Hud.InventoryOpen) ToggleInventory();
        _talkWho = n.Who;
        if (n.AtHome)
        {
            var options = new List<PlainsHud.Row>();
            CurralTalkOption(n.Who, options);
            options.Add(new(false, "sair", "Sair", "", true));
            Hud.ShowTalk(n.PersonName, n.Who switch
            {
                "brasa" => "Por hoje o martelo descansa.",
                "tome" => "Amanhã cedo volto para o rio.",
                "mei" => "Deixei a próxima leva de peixe no sal.",
                _ => "A barraca abre de novo ao amanhecer."
            }, options);
        }
        else ShowTalkOf(n.Who, null);
        Player.InputLocked = true;
        return true;
    }

    // the conversation of a person (line: the line to show instead of the greeting)
    private void ShowTalkOf(string who, string? line)
    {
        var p = VillageData.People;
        var rows = new List<PlainsHud.Row>();
        CurralTalkOption(who, rows);
        switch (who)
        {
            case "dona-cha":
                rows.Add(new(false, "sair", "Sair", "", true));
                Hud.ShowTalk("Dona Hana", "Pode descansar. No fim da tarde, os vizinhos vêm tomar chá.", rows);
                return;
            case "tratador":
                rows.Add(new(false, "sair", "Sair", "", true));
                Hud.ShowTalk("Nilo, tratador", CurralStage == 6
                    ? "Os bichos sossegaram. Obrigado por falar com o pessoal."
                    : "De manhã e no fim da tarde eu encho os cochos.", rows);
                return;
            case "lumi":
                if (!ShopOpen) { rows.Add(new(false, "sair", "Sair", "", true)); Hud.ShowTalk(p.Lumi.Name, line ?? p.Lumi.Closed, rows); return; }
                rows.Add(new(false, "lumi:loja", "Vender e comprar", "A barraca: o que ela paga e o que vende, com o saldo antes e depois.", true));
                rows.Add(new(false, "sair", "Sair", "", true));
                Hud.ShowTalk(p.Lumi.Name, line ?? p.Lumi.Open, rows);
                return;
            case "mei":
                if (FishShopOpen)
                    rows.Add(new(false, "mei:loja", "Comprar peixe", "Peixe fresco do rio e peixe seco.", true));
                rows.Add(new(false, "sair", "Sair", "", true));
                Hud.ShowTalk("Mei", FishShopOpen ? "Chegou peixe do rio esta manhã." : "A peixaria reabre às sete.", rows);
                return;
            case "tome":
                rows.Add(new(false, "tome:perguntar", "Perguntar", "Algo rio acima.", true));
                rows.Add(new(false, "sair", "Sair", "", true));
                Hud.ShowTalk(p.Tome.Name, line ?? p.Tome.Line, rows);
                return;
            case "brasa":
                if (!SmithOpen) { rows.Add(new(false, "sair", "Sair", "", true)); Hud.ShowTalk(p.Brasa.Name, line ?? p.Brasa.Embers, rows); return; }
                var ready = VillageOrders.Where(o => OrderIsReady(o)).ToList();
                foreach (var o in ready) rows.Add(new(false, "brasa:retirar:" + o.Model, $"Levar a encomenda: {Catalog.Get(o.Model).Name}", "Já está paga. Sai com a grade sorteada agora.", true));
                rows.Add(new(false, "brasa:oficina", "Consertar ou encomendar", "Os consertos e as encomendas, com preço e materiais antes de aceitar.", true));
                foreach (var od in VillageData.Smith.Orders.Where(o => o.Hint.Length > 0))
                    rows.Add(new(false, "brasa:onde:" + od.Id, $"Onde acho o material para {Catalog.Get(od.Id).Name}?", "", true));
                rows.Add(new(false, "sair", "Sair", "", true));
                Hud.ShowTalk(p.Brasa.Name, line ?? (ready.Count > 0 ? p.Brasa.Ready : p.Brasa.Line), rows);
                return;
        }
        Hud.ShowTalk(null);
    }

    private void CloseTalk()
    {
        Hud.ShowTalk(null);
        _talkWho = null;
        if (!Hud.InventoryOpen) { Player.InputLocked = false; Player.ReleaseGuard(); }
    }

    // an option chosen
    private void TalkChoose(int index)
    {
        if (_talkWho is not { } who || index < 0 || index >= Hud.TalkRows.Count) return;
        string id = Hud.TalkRows[index].Id;
        if (id == "sair") { CloseTalk(); return; }
        if (id == CurralChoice) { TalkAboutCurral(who); return; }
        if (id == "mei:loja") { CloseTalk(); OpenVillageStation("peixaria"); return; }
        if (id == "lumi:loja") { CloseTalk(); OpenVillageStation("loja"); return; }
        if (id == "brasa:oficina") { CloseTalk(); OpenVillageStation("oficina"); return; }
        if (id == "tome:perguntar")
        {
            var t = VillageData.People.Tome;
            if (_villageHeard.Add("tome_pista"))
            {

                AddClue("cais-tome-vibora", VillageData.Texts.TomeClueNote, Gen.Village?.LanternPixel ?? Player.GlobalPosition);
                Hud.Toast("Anotado no caderno do mapa.");
            }
            ShowTalkOf(who, t.Clue);
            return;
        }
        if (id.StartsWith("brasa:onde:")) { ShowTalkOf(who, VillageData.Smith.Order(id["brasa:onde:".Length..])?.Hint ?? ""); return; }
        if (id.StartsWith("brasa:retirar:")) { PickUpOrder(id["brasa:retirar:".Length..]); ShowTalkOf(who, null); return; }
    }

}
