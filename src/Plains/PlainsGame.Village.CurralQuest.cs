using System;
using System.Collections.Generic;
using Godot;
using SpiritOfMurin.Game;

namespace SpiritOfMurin.Plains;

public partial class PlainsGame
{
    private const string CurralQuest = "cais-marcas-curral";
    private const string CurralChoice = "curral:conversar";
    private Vector2 _curralCluePosition;
    private int CurralStage
    {
        get
        {
            for (int i = 6; i >= 1; i--)
                if (_villageHeard.Contains($"{CurralQuest}:{i}")) return i;
            return 0;
        }
    }

    private void MountCurralClue(Node2D pieces, Vector2 local, Func<Vector2, Vector2> toWorld)
    {
        _curralCluePosition = toWorld(local);
        var marks = new Polygon2D
        {
            Position = local,
            Color = new Color("#5e4630"),
            Polygon = new[] { new Vector2(-2, -4), new Vector2(2, -4), new Vector2(2, 0),
                new Vector2(6, 1), new Vector2(6, 4), new Vector2(2, 4), new Vector2(2, 0), new Vector2(-2, 0) }
        };
        pieces.AddChild(marks);
        _villageNodes.Add(AddVillageDoor(World.Objects, "Examinar as marcas", _curralCluePosition, ReadCurralMarks,
            () => CurralStage == 1));
    }

    private bool ReadCurralMarks()
    {
        if (CurralStage != 1) return false;
        AdvanceCurral(2, "As marcas parecem de uma corda arrastada. Pergunte a Mei na peixaria.");
        return true;
    }

    private void CurralTalkOption(string who, List<PlainsHud.Row> rows)
    {
        if (VillageData.LayoutForHeight(Gen.Village?.Fence.Size.Y ?? 0).Square == null) return;
        int step = CurralStage;
        string? label = (who, step) switch
        {
            ("tratador", 0) => "Perguntar sobre o curral",
            ("mei", 2) => "Mostrar as marcas",
            ("brasa", 3) => "Perguntar sobre o trinco",
            ("tome", 4) => "Perguntar sobre a corda",
            ("tratador", 5) => "Contar o que aconteceu",
            _ => null
        };
        if (label != null) rows.Add(new(false, CurralChoice, label, "", true));
    }

    private void TalkAboutCurral(string who)
    {
        int stage = CurralStage;
        string? note = (who, stage) switch
        {
            ("tratador", 0) => "Nilo viu marcas junto ao portão do curral. Examine o chão ao lado da entrada.",
            ("mei", 2) => "Mei viu uma corda molhada perto do curral. Brasa pode dizer se o trinco foi forçado.",
            ("brasa", 3) => "O trinco está inteiro. As fibras são de rede de pesca. Fale com Tomé.",
            ("tome", 4) => "Tomé arrastou sua rede pelo curral após a cheia e riscou a terra. Conte a Nilo.",
            ("tratador", 5) => "Mistério resolvido. Tomé vai usar o caminho da margem e Nilo já conferiu o trinco.",
            _ => null
        };
        if (note == null) return;
        AdvanceCurral(stage + 1, note);
        var menu = new List<PlainsHud.Row> { new(false, "sair", "Sair", "", true) };
        Hud.ShowTalk(who switch { "tratador" => "Nilo, tratador", "mei" => "Mei",
            "brasa" => VillageData.People.Brasa.Name, _ => VillageData.People.Tome.Name }, note, menu);
    }

    private void AdvanceCurral(int next, string note)
    {
        _villageHeard.Add($"{CurralQuest}:{next}");
        AddClue($"{CurralQuest}:nota:{next}", note, _curralCluePosition);
        Hud.Toast(next == 6 ? "Missão concluída · Marcas no curral" : "Marcas no curral · caderno atualizado.");
    }
}
