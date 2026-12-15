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
    /// <summary>What K will do here: "esfolar" next to a carcass (skin with Ki), otherwise "disparo" (the ki shot).</summary>
    public string KiKeyAction => SlabNear() != null || DirectionalSlabNear() != null ? "laje" : GrooveDoorNear() != null ? "sulco" : StoneSenseReady() ? "sentido" : NearestInteractable() is Carcass ? "esfolar" : "disparo";

    /// <summary>K: skins with Ki next to a carcass, otherwise asks for the ki shot. One press, one action.</summary>
    public void KiKey()
    {
        if (KiKeyAction == "esfolar") TryInteract(true);
        else if (KiKeyAction == "laje" && SlabNear() is { } s) GuideKi(s); // T12: the Ki given to the slab
        else if (KiKeyAction == "laje" && DirectionalSlabNear() is { } ds) KiOnDirectionalSlab(ds); // T12b: gate 1
        else if (KiKeyAction == "sulco" && GrooveDoorNear() is { } gd) TouchGroove(gd); // T12b: the hand on the groove
        else if (KiKeyAction == "sentido") StoneSense(); // T12b: the Sentido da Pedra
        else RequestDirectedOffense(Focused as Node2D, Player.BeginKi);
    }

    // Only the offensive command owns intent. The conversation wheel and aim direction do not.
    internal bool RequestDirectedOffense(Node2D? explicitTarget, System.Action begin)
    {
        if (explicitTarget is JucaViajante)
        {
            Hud.Toast("Ele só está trabalhando.");
            return false;
        }
        begin();
        return true;
    }

    /// <summary>
    /// At the unlock level (3), the techniques sealed at the awakening come back weakened: the book shows
    /// "Enfraquecida" with the cost and effect in force, and a short message says so — once per journey
    /// (the flag is saved, so loading or levelling again never repeats it).
    /// </summary>
    public bool ReturnTechniques()
    {
        if (TechniquesReturned || Stats.Level < Tech.Data.UnlockLevel || !Book.Any(b => b.State == "Selada")) return false;
        TechniquesReturned = true;
        foreach (var b in Book.Where(b => b.State == "Selada")) { b.State = "Enfraquecida"; Tech.Set(b.Tech, TechniqueState.Weakened); }
        Hud.Banner("As técnicas do Vale voltam", 3.0f);
        Hud.Toast(Bindings.F($"Nível {Tech.Data.UnlockLevel}: as técnicas do Vale voltam, enfraquecidas. Custam Ki e vigor; veja o Livro ([book])."));
        AddClue("tecnicas", $"Nível {Tech.Data.UnlockLevel}: as técnicas do Vale voltaram, enfraquecidas. O Livro mostra o custo e o alcance.", Player.GlobalPosition);
        Sfx?.Play("learn");
        return true;
    }

    private readonly List<KiWave> _waves = new();

    /// <summary>Ki shots in flight (for checks).</summary>
    public IReadOnlyList<KiWave> Waves => _waves;

    /// <summary>Raised when a ki shot ends: how far it went and whether it hit something.</summary>
    public event System.Action<KiWave, bool>? KiShotEnded;

    // the first charged shot reveals the secret technique (also when it was not found in the Vale)
    private void OnSecret(string id)
    {
        if (id == "ki_reinforce")
        {
            if (Book.Any(b => b.Tech == "ki_reinforce")) return;
            Book.Add(new BookEntry { Name = Tech.Data.KiReinforce.Name, Kind = "técnica", Key = "modificador + corte", Where = "Descoberta por você na Planície Verdejante. O Ki percorre a lâmina.", Tech = "ki_reinforce", State = "Plena" });
            Tech.Set("ki_reinforce", TechniqueState.Full);
            Hud.Banner(Tech.Data.KiReinforce.Name, 2.6f);
            Sfx?.Play("learn");
            return;
        }
        if (id != "ki_charge" || Book.Any(b => b.Tech == "ki_charge")) return;
        Book.Add(new BookEntry { Name = Tech.Data.KiCharge.Name, Kind = "técnica", Key = "segurar Ki, soltar", Where = "Descoberta por você na Planície Verdejante. O Ki se junta na palma enquanto o botão fica preso.", Tech = "ki_charge",
            State = Tech.State("ki_wave") == TechniqueState.Weakened ? "Enfraquecida" : "Plena" });
        Tech.Set("ki_charge", Tech.State("ki_wave") == TechniqueState.Weakened ? TechniqueState.Weakened : TechniqueState.Full);
        Hud.Banner(Tech.Data.KiCharge.Name, 2.8f);
        Hud.Toast(Bindings.F("Técnica secreta descoberta: segurar [ki] concentra o Ki; soltar dispara. Veja o Livro ([book])."));
        Sfx?.Play("learn");
    }

    private void OnKiShot(Player.KiShot shot)
    {
        var w = new KiWave { Shot = shot, GlobalPosition = shot.Origin, ZIndex = 10 };
        ActiveObjects.AddChild(w); _waves.Add(w); // T12b: below, in the cave's layer (the surface's is hidden there)
        w.GlobalPosition = shot.Origin;
        Sfx?.Play(shot.Lamina ? "combo" : "ki");
        if (shot.Lamina) Hud.Banner("Passo da Lâmina Silenciosa", 1.6f);
    }

    private void UpdateWaves(float dt)
    {
        foreach (var w in _waves.ToList())
        {
            if (!IsInstanceValid(w)) { _waves.Remove(w); continue; } // T12b: freed with the cave it flew in
            w.Advance(dt);
            bool hit = false;
            if (WaveInVillage(w.Foot)) w.Stop(); // T15: the Ki shot stops at the village's fence (also one fired from outside through an entrance)
            else foreach (var n in GetTree().Cached("creatures"))
            {
                if (n is not IHittable h || !IsInstanceValid(n) || !h.CanBeHit || w.HitSet.Contains(h.CreatureId)) continue;
                if (h.GlobalPosition.DistanceTo(w.Foot) > (w.Shot.Lamina ? 22 : 16) + h.BodyRadius) continue;
                w.HitSet.Add(h.CreatureId);
                if (w.Shot.Breaks && h is IGuarded bb && bb.BreakGuard(w.Shot.Stagger))
                {
                    Hud.Toast(h is Deer ? "O Ki concentrado rompe a investida: o cervo fica aberto!" : "O Ki concentrado rompe a investida: o javali fica aberto!");
                    Sfx?.Play("hit");
                }
                var r = Player.ResolveStrike(w.Shot.Damage, melee: false); // the Ki: critical, no FOR
                HitResult res;
                if (w.Shot.Lamina && h is IGuarded lb && lb.Guarding)
                {
                    // T07 decision B: the Lâmina goes through the hide at a fraction of its damage; the boar keeps charging
                    r = r with { Amount = r.Amount * FaunaSettings.Current.LaminaThroughFactor };
                    res = lb.ReceiveHitThrough(r.Amount);
                }
                else res = h.ReceiveHit(r.Amount);
                if (res is HitResult.Damaged or HitResult.Killed) { Numbers.Dealt(h.GlobalPosition + new Vector2(0, -h.BodyRadius - 14), r); NoteOpeningHit(h); }
                hit = true;
                if (!w.Shot.Lamina) { w.Stop(); break; }
            }
            if (w.Done)
            {
                // the shot gives out at the end of its range: it crumbles where it ends (T07)
                if (w.Went < float.MaxValue) ActiveObjects.AddChild(new KiFizzle { Dir = w.Shot.Dir, GlobalPosition = w.GlobalPosition, ZIndex = 10 });
                OnGrooveShotEnded(w); // T12b: gate 3 answers when the shot ends
                KiShotEnded?.Invoke(w, hit || w.HitSet.Count > 0);
                w.QueueFree(); _waves.Remove(w);
            }
        }
    }

    private void OnCreatureSpawned(Node n)
    {
        if (n is Boar or Wolf or Viper)
        {
            var animal = (Node2D)n;
            // Packs and nests announce deferred children before they enter the scene.
            if (animal.IsInsideTree()) _trailAnimals.Add(animal);
            animal.TreeEntered += () => _trailAnimals.Add(animal);
            animal.TreeExiting += () => _trailAnimals.Remove(animal);
        }
        if (n is Boar b)
        {
            b.Deflected += OnDeflected;
            b.HitPlayer += _ => { Sfx?.Play("hurt"); Hud.Toast("A investida acertou!"); };
        }
        if (n is Viper v) v.Bit += OnViperBit; // T08b: the venom
        if (n is Turtle t) t.Deflected += OnShellDeflected; // T08b: the closed shell
        if (n is Grasshopper g) g.Landed += _ => { Sfx?.Play("hurt"); Hud.Toast("O gafanhoto pousou em cima de você! Saia da linha quando as lâminas brilharem."); }; // T08c
        if (n is Deer dr) HookDeer(dr); // T08e
        if (n is Wolf wl) HookWolf(wl); // T08f
        if (n is Hawk hk) HookHawk(hk); // T08g
        if (n is Fox fx) fx.Caught += (f, _) => { if (f.GlobalPosition.DistanceTo(Player.GlobalPosition) < 360) Hud.Toast("A raposa pegou o coelho."); }; // T08d
        if (n is Mantis m) m.Struck += (_, k) => { Sfx?.Play("hurt"); if (k == 1) Hud.Toast(Bindings.F("O louva-a-deus golpeou. Com a lâmina na mão, [parry] apara de frente.")); }; // T08c
    }

    private ulong _deflectToastAt, _parryToastAt;

    /// <summary>The fresh prints the animals leave (T07).</summary>
    public FreshTracks Tracks { get; private set; } = null!;

    /// <summary>The compact Vida bar over the animal in a fight (T07).</summary>
    public NearBar Near { get; private set; } = null!;
    private IHittable? _nearWho;
    private float _nearLeft;

    // T07: an animal counts as seen when it comes within seen_radius of the swordsman (a hidden rabbit does not)
    private void UpdateSeen()
    {
        float r = FaunaSettings.Current.SeenRadius;
        foreach (var n in GetTree().Cached("creatures"))
            if (n is IHittable h && n is Node2D b && IsInstanceValid(b) && b.Visible && !SeenAnimals.Contains(h.CreatureId) && b.GlobalPosition.DistanceTo(Player.GlobalPosition) <= r)
                SeenAnimals.Add(h.CreatureId);
    }

    // the bar near the animal: the focused one, or a boar that warns, charges or recovers close by; it lingers a few seconds
    private void UpdateNearBar(float dt)
    {
        var f = FaunaSettings.Current;
        IHittable? who = Focused != null && Focused.CanBeHit ? Focused : null;
        if (who == null) // the boar, a defending stag (T08e): the nearest within reach (P3: one pass, no LINQ; ties keep the first)
        {
            float best = float.MaxValue;
            Vector2 me = Player.GlobalPosition;
            foreach (var n0 in GetTree().Cached("creatures"))
            {
                if (n0 is not IHittable b || !IsInstanceValid(n0) || b is not IGuarded { Threatening: true } || !b.CanBeHit) continue;
                float d = b.GlobalPosition.DistanceTo(me);
                if (d <= f.CombatRadius && d < best) { best = d; who = b; }
            }
        }
        if (who != null) { _nearWho = who; _nearLeft = f.NearBarSeconds; }
        else _nearLeft = Mathf.Max(0, _nearLeft - dt);
        if (_nearWho is not Node2D n || !IsInstanceValid(n) || !_nearWho.CanBeHit || _nearLeft <= 0) { _nearWho = null; Near.Show(null, 0, 1); return; }
        float hp = _nearWho is IGuarded bb ? bb.HealthExact : _nearWho.HealthLeft;
        Near.Show(n, hp, _nearWho.HealthMax);
    }

    // the parry (T07): the blade glances off the hide — a dry sound, the swordsman's arm is nudged back a little, no Vida lost
    private void OnDeflected(Boar b)
    {
        Sfx?.Play("parry");
        Vector2 away = Player.GlobalPosition - b.GlobalPosition;
        if (away.LengthSquared() > 0.01f) Player.MoveAndCollide(away.Normalized() * FaunaSettings.Current.ParryNudgePx);
        ulong now = Time.GetTicksMsec();
        if (now - _deflectToastAt > 4000 || _deflectToastAt == 0) { _deflectToastAt = now; Hud.Toast("O couro grosso desvia o golpe. Espere a investida passar."); }
    }

    private void OnCreatureDied(IHittable who, Vector2 at)
    {
        if (Focused == who) Focused = null;
        if (who is Rabbit { CaughtByFox: true }) return;
        if (who is Deer { ByPredator: true }) return;
        if (World.KilledByPredator(who.CreatureId)) return; // pedido 2026-12-02: the wolves' catch — no hunting XP; its carcass stays (until they eat it) // T08f: a deer the wolves brought down — no hunting XP; its carcass stays // T08d: a fox's catch — no hunting XP; its carcass stays for whoever comes
        int xp = HarvestRules.HuntXp(Data, who.Kind, who.Level, Stats.Level);
        string name = Data.Creatures.TryGetValue(who.Kind, out var c) ? c.Name : who.Kind;
        Hud.Toast(who.Kind switch
        {
            "pheasant" => Bindings.F($"{name} (Nv {who.Level}) abatido. [use] na carcaça: penas e carne."),
            "viper" => Bindings.F($"{name} (Nv {who.Level}) abatida. [use] na carcaça: pele e glândula de veneno."),
            "turtle" => Bindings.F($"{name} (Nv {who.Level}) abatida. [use] na carcaça: carne e casco."),
            "grasshopper" => Bindings.F($"{name} (Nv {who.Level}) abatido. [use] na carcaça: quitina (com lâmina) e a pata serrilhada (à mão)."),
            "mantis" => Bindings.F($"{name} (Nv {who.Level}) abatido! [use] na carcaça: quitina de jade e lâmina de jade."),
            "fox" => Bindings.F($"{(who is Fox { Rare: true } ? "Raposa Prateada" : name)} (Nv {who.Level}) abatida. [use] na carcaça: pele, carne, dentes e cauda."),
            "deer" => DeerFellText((Deer)who), // T08e
            "wolf" or "wolf_alpha" or "wolf_pup" => WolfFellText((Wolf)who), // T08f; the pup: pedido 2026-12-02
            "hawk" => HawkFellText((Hawk)who), // T08g
            "duck" => Bindings.F($"{(who is Duck { Rare: true } ? "Pato-de-Jade" : name)} (Nv {who.Level}) abatido. [use] na carcaça: penas e carne."), // T08h
            _ => Bindings.F($"{name} (Nv {who.Level}) abatido. [use] na carcaça: pele e carne ([ki] esfola com Ki)."),
        });
        GainXp(xp, $"caça Nv {who.Level}");
    }

    // ------------------------------------------------------------------ hits and focus

    private void OnBlade(Vector2 origin, Vector2 dir, float reach, int damage, int swing)
    {
        _swingNoise = 0.6f; // T11: a strike is a noise (the bats)
        if (HandBroken) damage = System.Math.Min(damage, DurRules.BrokenDamage); // T18b: a broken weapon
        if (swing != _lastSwing) { _lastSwing = swing; _hitThisSwing.Clear(); }
        CutGrass(origin, dir, reach, swing); // T09: the grass in the blade's arc
        foreach (var n in GetTree().Cached("creatures"))
        {
            if (n is not IHittable h || !IsInstanceValid(n) || !h.CanBeHit || _hitThisSwing.Contains(h.CreatureId)) continue;
            if (!Player.InBladeArc(origin, dir, reach, Player.CutArcDegrees, h.GlobalPosition, h.BodyRadius)) continue;
            _hitThisSwing.Add(h.CreatureId);
            // the Reforço de Ki: +10% damage (fractional, no rounding) and one break roll against a boar's defence
            if (h is IGuarded bb && bb.Guarding && Player.RollReinforceBreak() && bb.BreakGuard(Tech.Data.KiReinforce.Full.Stagger))
                Hud.Toast(h is Deer ? "O golpe reforçado rompe a defesa do cervo!" : "O golpe reforçado rompe a defesa do javali!");
            var r = Player.ResolveStrike(damage, melee: true); // Reforço, FOR, critical
            var res = h is IDirectionalHit dh ? dh.ReceiveHitFrom(r.Amount, origin) : h.ReceiveHit(r.Amount); // the boar's hide, the turtle's shell (T08b)
            if (res is HitResult.Damaged or HitResult.Killed) { Numbers.Dealt(h.GlobalPosition + new Vector2(0, -h.BodyRadius - 14), r); Sfx?.Play("hit"); NoteOpeningHit(h); }
            if (res == HitResult.Damaged) Knockback(h, origin, WeaponPush); // T08f: the cut pushes it back a little (T18b: the weapon's and the sweep's push)
            if (res != HitResult.None) WearHandOnce(swing, HandPerUse); // T18b: a contact (a guard or a shell too), once per swing
        }
        // the world's elements (pedido 14, Entrega 5): a tree, a rock, a bamboo clump within the blade's arc
        foreach (var n in GetTree().Cached("elements"))
        {
            if (n is not WorldElement e || !IsInstanceValid(e) || e.State != ElementState.Standing || e.Def.Family == "arbusto" || _hitThisSwing.Contains(e.PlaceId)) continue;
            if (!Player.InBladeArc(origin, dir, reach, Player.CutArcDegrees, e.GlobalPosition + new Vector2(0, -4), Mathf.Max(6, e.Def.BaseHalfWidth))) continue;
            _hitThisSwing.Add(e.PlaceId);
            StrikeElement(e);
        }
        if (InCave) CarveSeal(origin, dir, reach); // T12: the blade carves the slab's broken groove
        TryDig(dir, swing); // T10: the shovel opens the ground at a point within its reach (when nothing else took the strike)
        NoteToolKiSwing(swing, origin, dir, reach); // T05b: what a reinforced swing met (to say why it cost nothing)
        if (_hitThisSwing.Count > 0 && _practicedSwing != swing) { _practicedSwing = swing; PracticeWeapon(); } // T18: the sabre's techniques come with use
    }

    private int _practicedSwing = -1;
    private ulong _refusedAt;

    /// <summary>Focuses the nearest visible animal within <see cref="FocusRadius"/>, or clears the focus.</summary>
    public void ToggleFocus()
    {
        if (Focused != null) { Focused = null; return; }
        // the nearest that can be hit, if within the radius (the first in the list on a tie, as the sorted query gave)
        IHittable? nearest = null; float nearestD = float.MaxValue;
        foreach (var n in GetTree().Cached("creatures"))
        {
            if (n is not IHittable h || !IsInstanceValid(n) || !h.CanBeHit) continue;
            float d = h.GlobalPosition.DistanceTo(Player.GlobalPosition);
            if (d < nearestD) { nearestD = d; nearest = h; }
        }
        Focused = nearest != null && nearestD < FocusRadius ? nearest : null;
        if (Focused == null) Hud.Toast("Nenhum animal por perto para focar.");
    }

    /// <summary>The focus line for an animal: name, level, temper.</summary>
    public string Describe(IHittable h)
    {
        var c = Data.Creatures.TryGetValue(h.Kind, out var d) ? d : new CreatureDef { Name = h.Kind };
        if (h is Rabbit { Lunar: true } rl) return $"{rl.DisplayName} · Nv {h.Level} · Arisco"; // T08i
        if (h is Boar { IronHide: true } bi) return $"{bi.DisplayName} · Nv {h.Level} · {c.Temper}"; // T08i
        if (h is Deer dr) return $"{dr.DisplayName} · Nv {h.Level} · {dr.Temper}";
        if (h is Wolf wl) return $"{wl.DisplayName} · Nv {h.Level} · {wl.Temper}"; // T08f
        if (h is CaveCreature cc) return $"{cc.DisplayName} · Nv {h.Level} · {cc.Def.Temper}"; // T11
        if (h is SpiritOfMurin.Dungeons.Sentinel sn) return $"{sn.Def.Name} · Nv {h.Level} · {sn.Def.Temper}"; // T12
        if (h is SpiritOfMurin.Dungeons.Watcher wt) return $"{wt.Def.Name} · Nv {h.Level} · {(wt.Lit ? "aceso" : "apagado")}"; // T12b
        if (h is Hawk hk) return $"{hk.DisplayName} · Nv {h.Level} · {c.Temper}"; // T08g // T08e: the doe, the fawn, the stag, the Cervo de Cristal
        return $"{(h is Fox { Rare: true } ? "Raposa Prateada" : c.Name)} · Nv {h.Level} · {c.Temper}";
    }

    private void UpdateFocus()
    {
        if (Focused != null && (!IsInstanceValid((Node)Focused) || !Focused.CanBeHit || Focused.GlobalPosition.DistanceTo(Player.GlobalPosition) > FocusRadius * 1.4f)) Focused = null;
        if (Focused == null) Hud.SetFocus(null, 0);
        else Hud.SetFocus(Describe(Focused), Focused.HealthExact, Focused.HealthMax);
    }

}
