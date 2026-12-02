using Godot;
using SpiritOfMurin.Creatures;
using SpiritOfMurin.Game;

namespace SpiritOfMurin.Plains;

/// <summary>
/// T08g: the Falcão-de-Vento in the game — its strike on you, the prey it takes near you, the words for a fallen hawk and
/// for the marks of its dives (claws in the earth, fallen feathers), read better with Rastreamento.
/// </summary>
public partial class PlainsGame
{
    private ulong _hawkToastAt;

    private void HookHawk(Hawk h)
    {
        h.StruckPlayer += x =>
        {
            Sfx?.Play("hurt");
            ulong now = Time.GetTicksMsec();
            if (now - _hawkToastAt > 5000 || _hawkToastAt == 0) { _hawkToastAt = now; Hud.Toast(Bindings.F("As garras do falcão! Quando ele guinchar e a sombra vier, saia do ponto; no chão, de asas abertas, ele fica ao alcance (corte ou [ki]).")); }
        };
        h.TookPrey += (x, kind) => { if (x.GlobalPosition.DistanceTo(Player.GlobalPosition) < 360) Hud.Toast(kind == "fawn" ? "O falcão desceu sobre um filhote de cervo." : "O falcão levou um coelho."); };
    }

    private string HawkFellText(Hawk h) =>
        Bindings.F($"{h.DisplayName} (Nv {h.Level}) abatido{(h.Rare ? "!" : ".")} [use] na carcaça: penas de voo (com lâmina), {(h.Rare ? "a pluma leve, " : "")}garras e carne.");

    // T08g: the marks of a dive — three claw scratches and a fallen feather; Rastreamento reads the hawk and what it took
    private bool ExamineHawk(TrackPrint t, int g, IHittable? target)
    {
        var hawk = target as Hawk;
        string age = t.Age < 20 ? " Frescas: aconteceu agora há pouco." : $" De uns {Mathf.RoundToInt(t.Age / 10f) * 10} segundos atrás.";
        string text = $"Marcas de garra na terra e uma pena caída: uma ave de rapina desceu aqui.{age}";
        if (g >= 1) text += " Veio do alto, num mergulho reto: olhe para o céu e para a sombra no chão.";
        if (g >= 2) text += $" Pela pena: {(hawk?.Rare == true ? "um Falcão Asas-de-Nuvem, a pena branco-azulada" : "um Falcão-de-Vento")} de Nv {World.LevelOf("hawk", t.CreatureId)}.";
        if (g >= 3) text += t.Deep ? " Pelo amassado e o pelo na terra, ele levou a presa." : " As marcas param aqui sem sinal de presa: ele errou o mergulho.";
        if (World.State.CarcassAt(t.CreatureId) != null) text += " (O falcão já foi caçado.)";
        Hud.Toast(text);
        AddClue("rastro-" + t.TrailId, text, t.GlobalPosition, hawk?.HomeAt);
        if (t.CreatureId.Length > 0) SeenAnimals.Add(t.CreatureId);
        if (World.State.MarkTrailExamined(t.TrailId))
        {
            Practice("rastreamento", t.TrailId, TrackKind(t));
            GainXp(Data.Xp.TrailExamined, "pista nova");
        }
        return true;
    }
}
