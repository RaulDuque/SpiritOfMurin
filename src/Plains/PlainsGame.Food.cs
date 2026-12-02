using System.Collections.Generic;
using System.Linq;
using Godot;
using SpiritOfMurin.Game;
using SpiritOfMurin.Items;
using SpiritOfMurin.Progression;
using SpiritOfMurin.Save;

namespace SpiritOfMurin.Plains;

/// <summary>
/// T19 — the fire's preparations and what they do: the Ki that comes back slowly (the tea), the protection against the
/// viper's next bite (the infusion), and the effect of any consumable written with the numbers of now ("Vida 6/12 →
/// 12/12 em 10 s", "Ki 40/100 → 70/100 em 8 s"), shown in the bag, in the fire's list and on the shortcut line.
/// <b>Where to change it:</b> the numbers are in <c>assets/data/plains/plains_items.json</c> (<c>ki_now</c>,
/// <c>ki_regen_amount</c>, <c>ki_regen_seconds</c>, <c>venom_ward_seconds</c>, <c>regen_amount</c>, <c>vigor_now</c>…);
/// the words in <see cref="EffectNow"/>.
/// </summary>
public partial class PlainsGame
{
    private float _kiRegenLeft, _kiRegenRate, _venomWard;

    /// <summary>T19: Ki still to come back from a tea.</summary>
    public float PendingKi => _kiRegenLeft;

    /// <summary>T19: seconds left of the infusion's protection (the next bite does not poison).</summary>
    public float VenomWard => _venomWard;

    // every frame: the tea's Ki (paused while the venom lasts) and the infusion's protection running out
    private void UpdateFood(float dt)
    {
        if (_kiRegenLeft > 0 && !Venom.Active)
        {
            float give = Mathf.Min(_kiRegenLeft, _kiRegenRate * dt);
            _kiRegenLeft -= give;
            Ki = Mathf.Min(Stats.MaxKi, Ki + give);
            if (_kiRegenLeft <= 0.001f) { _kiRegenLeft = 0; _kiRegenRate = 0; }
        }
        if (_venomWard > 0)
        {
            _venomWard = Mathf.Max(0, _venomWard - dt);
            if (_venomWard <= 0) Hud.Toast("A proteção da infusão passou.");
        }
    }

    // the T19 effects of an item, applied by UseItem after the old ones (the same eating routine)
    private void ApplyFoodEffects(ItemDef d)
    {
        if (d.KiNow > 0) Ki = Mathf.Min(Stats.MaxKi, Ki + d.KiNow);
        if (d.KiRegenAmount > 0)
        {
            _kiRegenLeft += d.KiRegenAmount;
            _kiRegenRate = Mathf.Max(_kiRegenRate, d.KiRegenAmount / Mathf.Max(0.1f, d.KiRegenSeconds));
        }
        if (d.VenomWardSeconds > 0) _venomWard = Mathf.Max(_venomWard, d.VenomWardSeconds);
    }

    // why a T19 item cannot be used now (null: it can): the tea with venom or with the Ki full
    private string? FoodRefusal(ItemDef d)
    {
        bool ki = d.KiNow > 0 || d.KiRegenAmount > 0;
        if (!ki) return null;
        bool other = d.RegenAmount > 0 || d.HealNow > 0 || d.VigorNow > 0 || d.Antidote || d.VenomWardSeconds > 0;
        if (Venom.Active && !other) return "Com veneno o Ki não volta: neutralize o veneno antes (Infusão Amarga ou Raiz Amarga).";
        if (!other && Ki + _kiRegenLeft >= Stats.MaxKi - 0.5f) return "O Ki já está cheio.";
        return null;
    }

    /// <summary>
    /// T19: what using <paramref name="d"/> would do now, one line per effect, with the swordsman's numbers of this moment
    /// (Vida, Ki and Vigor before → after, the venom left, the protection). Empty for an item with no effect.
    /// </summary>
    public List<string> EffectNow(ItemDef d)
    {
        var lines = new List<string>();
        float pot = d.Medicine ? Stats.MedicinePotency : 1f;
        float heal = (d.RegenAmount + d.HealNow) * pot;
        if (heal > 0)
        {
            float now = Player.Health + Player.PendingRegen, max = Player.MaxHealth;
            string when = d.RegenAmount > 0 ? $" em {d.RegenSeconds:0} s" : " na hora";
            lines.Add(now >= max - 0.01f ? $"Vida {Num(Player.Health)}/{Num(max)}: já está cheia" : $"Vida {Num(now)}/{Num(max)} → {Num(Mathf.Min(max, now + heal))}/{Num(max)}{when}");
        }
        float ki = d.KiNow + d.KiRegenAmount;
        if (ki > 0)
        {
            float now = Ki + _kiRegenLeft, max = Stats.MaxKi;
            string when = d.KiRegenAmount > 0 ? $" em {d.KiRegenSeconds:0} s" : " na hora";
            lines.Add(Venom.Active ? $"Ki {Num(Ki)}/{Num(max)}: com veneno não volta (neutralize antes)"
                : now >= max - 0.5f ? $"Ki {Num(Ki)}/{Num(max)}: já está cheio" : $"Ki {Num(now)}/{Num(max)} → {Num(Mathf.Min(max, now + ki))}/{Num(max)}{when}");
        }
        if (d.VigorNow > 0)
        {
            float give = HarvestRules.CookedVigor(Data, d.VigorNow, Skills.Grade("preparo"));
            lines.Add($"Vigor {Num(Player.Vigor)}/{Num(Player.MaxVigor)} → {Num(Mathf.Min(Player.MaxVigor, Player.Vigor + give))}/{Num(Player.MaxVigor)}");
        }
        if (d.Antidote) lines.Add(Venom.Active ? $"Neutraliza o veneno (faltavam {Venom.Seconds:0} s)" : "Neutraliza o veneno (agora você não está envenenado)");
        if (d.VenomWardSeconds > 0) lines.Add($"Protege {d.VenomWardSeconds:0} s: o próximo bote da víbora não envenena");
        if ((d.Antidote || d.VenomWardSeconds > 0) && Bleeding.Active) lines.Add("Não estanca o sangramento do morcego");
        return lines;

        static string Num(float v) => SkillNum(Mathf.Round(v * 10) / 10);
    }

    // the bag's lines for a consumable: "Agora:" and what it would do with the numbers of now
    private List<PlainsHud.BagLine> EffectNowLines(ItemDef d)
    {
        var lines = new List<PlainsHud.BagLine>();
        if (d.Category != "consumivel" || !d.Usable) return lines;
        var fx = EffectNow(d);
        if (fx.Count == 0) return lines;
        lines.Add(new("Agora, se usar:", PlainsHud.BagLineKind.Head));
        lines.AddRange(fx.Select(t => new PlainsHud.BagLine(t, t.Contains(": já") || t.Contains("não volta") || t.Contains("Não estanca") || t.Contains("não está") ? PlainsHud.BagLineKind.Missing : PlainsHud.BagLineKind.Better)));
        if (d.Remedy && HasPocket("comida")) lines.Add(new(Bindings.F("O bolso de comida ([eat]) não pega este preparo: use pela bolsa ou por um atalho."), PlainsHud.BagLineKind.Plain));
        return lines;
    }

    // the shortcut line (T19): what each shortcut with a consumable would do now, the first two
    private string ShortcutEffects()
    {
        var parts = new List<string>();
        var slots = QuickSlots();
        for (int i = 0; i < slots.Length && parts.Count < 2; i++)
        {
            if (slots[i].Length == 0 || Inventory.Count(slots[i]) <= 0) continue;
            var d = Catalog.Get(slots[i]);
            if (d.Category != "consumivel" || !d.Usable) continue;
            var fx = EffectNow(d);
            if (fx.Count > 0) parts.Add($"{QuickKey(i)} {d.Name}: {fx[0]}");
        }
        return string.Join(" · ", parts);
    }

    private void SnapshotFood(SaveData d) { d.KiRegenLeft = _kiRegenLeft; d.KiRegenRate = _kiRegenRate; d.VenomWard = _venomWard; }

    private void RestoreFood(SaveData? d)
    {
        _kiRegenLeft = Mathf.Max(0, d?.KiRegenLeft ?? 0);
        _kiRegenRate = Mathf.Max(0, d?.KiRegenRate ?? 0);
        _venomWard = Mathf.Max(0, d?.VenomWard ?? 0);
    }
}
