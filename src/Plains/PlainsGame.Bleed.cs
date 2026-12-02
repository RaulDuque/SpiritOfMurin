using Godot;
using SpiritOfMurin.Caves;
using SpiritOfMurin.Combat;
using SpiritOfMurin.Creatures;
using SpiritOfMurin.Save;

namespace SpiritOfMurin.Plains;

/// <summary>
/// 2026-12-02 — the cave bat's bite on the game's side: a hurt bat regains Vida (exactly what the data says, up to its
/// maximum); a bat already at full Vida makes the swordsman bleed. The bleeding takes only Vida in ticks (never below its
/// floor), shows in red beside the Vida (the venom stays yellow-green), pauses the Vida recovery paid with Vigor when the
/// data says so, is not cured by the Raiz Amarga (that stays the venom's) and stops on waking at the mat. Numbers in
/// <c>assets/data/caverna/caverna.json</c> → <c>species.morcego</c> and <c>bleed</c>.
/// </summary>
public partial class PlainsGame
{
    private Bleed? _bleed;
    private bool _bleedExplained;

    /// <summary>The bleeding on the swordsman.</summary>
    public Bleed Bleeding => _bleed ??= new Bleed(CaveSettings.Current.Bleed);

    /// <summary>Vida the bleeding took so far this session (checks).</summary>
    public float BleedTaken { get; private set; }

    private void HookBite(CaveCreature c)
    {
        c.Healed += (cc, got) => Hud.Toast($"{cc.Def.Name} bebe do seu sangue e recupera {got:0.#} de Vida ({cc.HealthLeft}/{cc.HealthMax}).");
        c.Bled += OnBled;
    }

    private void OnBled(CaveCreature c)
    {
        float before = Bleeding.Seconds;
        float now = Bleeding.Apply();
        if (!_bleedExplained) { _bleedExplained = true; Hud.Toast($"{c.Def.Name} já estava inteiro: a mordida abre um corte. Sangramento por {now:0} s (−Vida em pulsos).", important: true); }
        else if (before > 0 && Mathf.IsEqualApprox(before, now)) Hud.Toast("Outra mordida: o sangramento continua.");
        else Hud.Toast($"Sangramento: {now:0} s.");
    }

    // every frame: the bleeding ticks Vida away, the recovery paid with Vigor waits (if the data says so), the HUD shows it
    private void UpdateBleed(float dt)
    {
        Player.LifeRecoveryBlocked = Bleeding.Active && Bleeding.Settings.BlocksLifeRecovery;
        if (Bleeding.Active && Player.Health > 0)
        {
            float hp = Bleeding.Tick(dt, Player.Health);
            if (hp > 0) { Player.DrainHealth(hp); BleedTaken += hp; }
            if (!Bleeding.Active) Hud.Toast("O sangramento estanca.");
        }
        Hud.SetBleed(Bleeding.Seconds, Bleeding.Max);
    }

    /// <summary>Stops the bleeding (waking at the mat). True when there was bleeding.</summary>
    public bool StopBleeding()
    {
        if (!Bleeding.Cure()) return false;
        Hud.SetBleed(0, Bleeding.Max);
        return true;
    }

    private void SnapshotBleed(SaveData d) => d.Bleed = Bleeding.Seconds;
    private void RestoreBleed(SaveData? d) => Bleeding.Set(d?.Bleed ?? 0);
}
