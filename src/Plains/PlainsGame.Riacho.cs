using System.Linq;
using Godot;
using SpiritOfMurin.Combat;
using SpiritOfMurin.Creatures;
using SpiritOfMurin.Game;
using SpiritOfMurin.Save;

namespace SpiritOfMurin.Plains;

/// <summary>
/// T08b — the creek's encounters on the game's side: the Víbora da Grama's venom (drains Vida and Ki and stops the Ki from
/// coming back while it lasts, renews up to its cap,
/// neutralized by the Raiz Amarga, shown under the Vida bar), the turtle's closed shell (the glance) and the Musgo-Antigo's
/// herb picked alive with a calm approach. Numbers in <c>plains_vibora.json</c> and <c>plains_tartaruga.json</c>;
/// design in <c>design/gdd/fauna-vibora-tartaruga.md</c>.
/// </summary>
public partial class PlainsGame
{
    private Poison? _venom;
    private ulong _shellToastAt;
    private bool _venomExplained;

    /// <summary>The venom on the swordsman (T08b).</summary>
    public Poison Venom => _venom ??= new Poison(ViperSettings.Current.Venom);

    /// <summary>What the venom took so far this session (checks): Vida and Ki.</summary>
    public (float Health, float Ki) VenomTaken { get; private set; }

    // every frame: the venom drains Vida (never below its floor) and Ki, and its time shows under the Vida bar
    private void UpdateVenom(float dt)
    {
        Player.KiRegen = Venom.Active ? 0 : FreeKiRegen; // while the venom lasts the Ki does not come back
        Player.KiRecoveryBlocked = Venom.Active; // ... not even paying Vigor (pedido 2026-12-02)
        if (Venom.Active && Player.Health > 0)
        {
            var (hp, ki) = Venom.Tick(dt, Player.Health);
            Player.DrainHealth(hp);
            float k = Mathf.Min(ki, Ki);
            Ki -= k;
            VenomTaken = (VenomTaken.Health + hp, VenomTaken.Ki + k);
            if (!Venom.Active) Hud.Toast("O veneno passou.");
        }
        Hud.SetPoison(Venom.Seconds, Venom.Max);
    }

    // the strike bit (the damage landed): the venom, renewed up to its cap
    private void OnViperBit(Viper v)
    {
        Sfx?.Play("hurt");
        if (VenomWard > 0) { Hud.Toast("A mordida dói, mas a infusão protege: o veneno não pega."); return; } // T19: the infusion's protection
        float before = Venom.Seconds;
        float now = Venom.Bite();
        var s = ViperSettings.Current.Venom;
        if (!_venomExplained)
        {
            _venomExplained = true;
            Hud.Toast($"A víbora mordeu! Veneno: −Vida e −Ki por {now:0} s. A Raiz Amarga neutraliza (bolsa).", important: true);
        }
        else if (before > 0) Hud.Toast(now >= s.MaxSeconds - 0.01f ? $"Nova mordida: o veneno chegou ao teto ({s.MaxSeconds:0} s)." : $"Nova mordida: o veneno renova ({now:0} s).");
        else Hud.Toast($"A víbora mordeu! Veneno por {now:0} s.");
    }

    // the closed shell took a blade from the front: a dry sound, a nudge, and (now and then) the hint
    private void OnShellDeflected(Turtle t)
    {
        Sfx?.Play("parry");
        Vector2 away = Player.GlobalPosition - t.GlobalPosition;
        if (away.LengthSquared() > 0.01f) Player.MoveAndCollide(away.Normalized() * FaunaSettings.Current.ParryNudgePx * 0.5f);
        ulong now = Time.GetTicksMsec();
        if (now - _shellToastAt > 4000 || _shellToastAt == 0) { _shellToastAt = now; Hud.Toast("O casco fechado segura o golpe de frente. Espere ela espiar, ou golpeie de lado."); }
    }

    /// <summary>Neutralizes the venom (the Raiz Amarga). Returns true when there was venom.</summary>
    public bool CureVenom()
    {
        if (!Venom.Cure()) return false;
        Hud.SetPoison(0, Venom.Max);
        return true;
    }

    /// <summary>True when the turtle's herb is within reach to pick (a Musgo-Antigo with its herb, alive).</summary>
    private bool HerbInReach(Turtle t) => t.Rare && !t.HerbPicked && t.CanBeHit && t.GlobalPosition.DistanceTo(Player.GlobalPosition) <= TurtleSettings.Current.HerbReach;

    // the prompt over a Musgo-Antigo: pick it if it is out of its shell; withdrawn, wait (crouched)
    private string HerbPrompt(Turtle t) => t.HerbReady ? Bindings.F("[use] · colher a Erva de Água (com calma)") : "recolhida: espere agachado (Shift) ela sair do casco";

    /// <summary>Picks the Musgo-Antigo's herb alive (calm approach): once per turtle, kept in the journey. True when picked.</summary>
    public bool PickHerb(Turtle t)
    {
        if (!t.HerbReady) { Hud.Toast("Ela se recolheu. Espere agachado (Shift) ela sair do casco e chegue devagar."); return false; }
        if (!World.State.MarkPartTaken(t.CreatureId, "herb")) { t.HerbPicked = true; return false; }
        t.HerbPicked = true;
        AddItem("erva_agua");
        Practice("erboristeria", t.CreatureId + "#erva", "erva_agua");
        GainXp(Data.Xp.HerbHarvested, "erva espiritual");
        Hud.Toast("Você colhe a Erva de Água sem assustá-la. A tartaruga segue o seu caminho.", important: true);
        return true;
    }

    // the journey: the venom left (journeys from before: none)
    private void SnapshotCreek(SaveData d) => d.Poison = Venom.Seconds;
    private void RestoreCreek(SaveData? d) { Venom.Set(d?.Poison ?? 0); }

    /// <summary>The viper nearest the swordsman (checks and the test map).</summary>
    public Viper? NearestViper()
    {
        Viper? best = null; float bestD = float.MaxValue;
        foreach (var n in GetTree().Cached("creatures"))
        {
            if (n is not Viper v) continue;
            float d = v.GlobalPosition.DistanceTo(Player.GlobalPosition);
            if (d < bestD) { bestD = d; best = v; }
        }
        return best;
    }
}
