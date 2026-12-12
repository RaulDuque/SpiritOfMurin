using System;
using System.Collections.Generic;
using Godot;
using SpiritOfMurin.Combat;

namespace SpiritOfMurin.Characters;

/// <summary>
/// The swordsman: walks with the move actions, cuts (sword: chain of up to three; stone knife: a
/// short cut, chain of two) and steps. The cut follows the direction the character faces, which is
/// the last direction walked. With empty hands there is no cut. Drawn in code using pixel-run
/// matrices with Jade Green &amp; Imperial Gold palette, slimmed side profile, and dual-arm walk swing.
/// Input actions (Project Settings &gt; Input Map): move_left/right/up/down, cut, step, sneak.
/// </summary>
public partial class Player : CharacterBody2D
{
    /// <summary>What the body is doing right now.</summary>
    public enum ActionKind { None, Cut, Step, Thrust, Ki, Side, Dash, Recoil, Parry }

    // ---- the parry (T08c): a short window with the blade raised in front; a strike marked as parryable that meets it
    // from the front is held. Off (0) unless the region sets the numbers (the Planície, from plains_fauna.json → parry).
    /// <summary>Seconds the parry holds after the press (0 = no parry here).</summary>
    public float ParryWindow { get; set; }
    /// <summary>Seconds after the window before the body is free again.</summary>
    public float ParryRecovery { get; set; }
    /// <summary>Vigor the parry costs; given back when it holds a strike.</summary>
    public float ParryVigorCost { get; set; }
    /// <summary>Full width (degrees) in front of the facing a parry covers.</summary>
    public float ParryArcDegrees { get; set; } = 120;
    /// <summary>Raised when a parry held a strike coming from that point (world).</summary>
    public event Action<Vector2>? Parried;
    private float _parryFlash;

    /// <summary>True while the parry's window is open.</summary>
    public bool ParryOpen => _act is { Kind: ActionKind.Parry } p && p.T <= ParryWindow;

    /// <summary>
    /// A parryable strike from <paramref name="from"/> (world) reaches the body: true when the parry's window is open and
    /// the strike comes from the front (within <see cref="ParryArcDegrees"/>). Then it is held: the vigor comes back, a
    /// flash shows on the blade and <see cref="Parried"/> is raised.
    /// </summary>
    public bool TryParry(Vector2 from)
    {
        if (!ParryOpen || Health <= 0) return false;
        Vector2 v = from - GlobalPosition;
        if (v.LengthSquared() > 0.01f && Mathf.Abs(Mathf.RadToDeg(Facing.AngleTo(v))) > ParryArcDegrees / 2) return false;
        if (MaxVigor > 0) Vigor = Mathf.Min(MaxVigor, Vigor + ParryVigorCost);
        _parryFlash = 0.25f;
        Parried?.Invoke(from);
        return true;
    }

    /// <summary>A ki shot leaving the hand: where from, which way, how far and fast, its damage, and whether it is the Silent Blade Step.</summary>
    public readonly record struct KiShot(Vector2 Origin, Vector2 Dir, float Range, float Speed, int Damage, bool Lamina, float Stagger, bool Breaks = false, float Charge = 0);

    /// <summary>The prologue techniques and their state (full, sealed, weakened); null = none known (the plain body).</summary>
    public TechniqueSet? Tech { get; set; }

    /// <summary>The locked target (Space), or null. Provided by the scene (Vale: an enemy; Planície: the focused animal).</summary>
    public Func<Node2D?>? LockTarget { get; set; }

    /// <summary>Current Ki.</summary>
    public float Ki { get; set; }

    /// <summary>Maximum Ki.</summary>
    public float MaxKi { get; set; }

    /// <summary>Ki regained per second.</summary>
    public float KiRegen { get; set; }

    /// <summary>Raised when a ki shot (or the Silent Blade Step) leaves the hand.</summary>
    public event Action<KiShot>? KiFired;

    /// <summary>Raised when a technique is refused: technique id and the message (sealed, not enough Ki or vigor).</summary>
    public event Action<string, string>? TechniqueRefused;

    /// <summary>Raised when a hit passes through the side step's untouchable moment.</summary>
    public event Action? Evaded;

    /// <summary>Raised when a side step starts around a target (the scene makes it lose track).</summary>
    public event Action<Node2D>? SideStepped;

    /// <summary>Raised when a side step or a dash ends (the scene can move the body off a gap).</summary>
    public event Action<Vector2>? MoveEnded;

    /// <summary>Collision layer of gaps a side step or a dash may cross (bit value).</summary>
    public const uint GapLayer = 16;

    /// <summary>
    /// Maestria (atelier 04): collision layer of the Planície's crossings (a ditch, an escarpment's chasm). Walking and the
    /// Salto Leve stop at its edge; the side step and the long step glide over it like the Vale's gap. Its own bit, so the
    /// Planície's deep water (<c>PlainsWorld.WaterLayer</c>, the same value as <see cref="GapLayer"/>) never blocks the body.
    /// </summary>
    public const uint LedgeLayer = 64;

    /// <summary>True while a side step or a long step carries the body (it may be over a gap).</summary>
    public bool Gliding => _act is { Kind: ActionKind.Side or ActionKind.Dash };

    /// <summary>True while a long step carries the body.</summary>
    public bool Dashing => _act is { Kind: ActionKind.Dash };

    /// <summary>Half angle, degrees, of the blade's arc for the current action (the thrust is narrow).</summary>
    public float BladeArcDegrees => _act is { Kind: ActionKind.Thrust } ? 20f : CutArcDegrees;

    /// <summary>Half angle, degrees, of a cut now: the Meia-Lua's wide sweep on its last cut (T18), else the tuning's.</summary>
    public float CutArcDegrees => _act is { Kind: ActionKind.Cut, Wide: true } ? WideCutDegrees : HeldBlade is { Arc: > 0 } nb ? nb.Arc : Tuning.HitArcDegrees; // T18b: the spear's narrow thrust

    /// <summary>The Meia-Lua (T18, a technique of the sabre found by practice): the last cut's half angle (0 = not known), its extra Vigor and the trail's multiplier. Set by the region from <c>_tecnicas_armas.json</c>.</summary>
    public float WideCutDegrees { get; set; }
    /// <summary>The Meia-Lua's extra Vigor.</summary>
    public float WideCutVigor { get; set; }
    /// <summary>The Meia-Lua's trail multiplier.</summary>
    public float WideCutTrail { get; set; } = 1;

    /// <summary>True during a Meia-Lua sweep.</summary>
    public bool WideCut => _act is { Kind: ActionKind.Cut, Wide: true };

    /// <summary>Pixels a region adds to a cut's reach when it tests a hit (the prologue tests a little wider); the assist mode draws with it.</summary>
    public float CutSlack { get; set; }
    /// <summary>Pixels a region adds to a thrust's reach when it tests a hit.</summary>
    public float ThrustSlack { get; set; }

    /// <summary>
    /// The blade's area now, as the hit test sees it: (origin, facing, radius, half-angle in degrees, phase)
    /// with phase 0 = startup (warning), 1 = live, 2 = recovery; null when not cutting or thrusting.
    /// </summary>
    public (Vector2 Dir, float Radius, float HalfDeg, int Phase, float Progress)? BladeArea()
    {
        if (_act is not { Kind: ActionKind.Cut or ActionKind.Thrust } a) return null;
        bool knife = ShortTool, thrust = a.Kind == ActionKind.Thrust;
        float reach = thrust ? a.Reach : knife ? ShortReach : LongReach;
        float r = reach + (thrust ? ThrustSlack : CutSlack);
        int phase = a.T < a.Startup ? 0 : a.T < a.Startup + a.Active ? 1 : 2;
        float prog = phase == 0 ? a.T / Mathf.Max(0.001f, a.Startup) : phase == 2 ? 1 - (a.T - a.Startup - a.Active) / Mathf.Max(0.001f, a.Recovery) : 1;
        return (Facing, r, thrust ? 20f : CutArcDegrees, phase, Mathf.Clamp(prog, 0, 1));
    }

    /// <summary>True during the third cut of the chain (heavier hit).</summary>
    public bool HeavyCut => _act is { Kind: ActionKind.Cut, N: 3 };

    /// <summary>Starts a parry recoil: the body is thrown back along <paramref name="dir"/>.</summary>
    public void Recoil(Vector2 dir, float push)
    {
        _act = new Act { Kind = ActionKind.Recoil, Startup = 0.24f, CancelAt = 0.24f, StepVelocity = dir.Normalized() * push * 6f };
    }

    /// <summary>
    /// Lying on the ground (after the explosion, at the awakening). 1 = flat; values between 0 and 1 draw
    /// the getting up (kneeling). The body takes no input while lying.
    /// </summary>
    public float Lying { get; set; }

    /// <summary>Thrown through the air: rotation of the body in radians (0 = upright) and height above the ground, px.</summary>
    public float TumbleAngle { get; set; }

    /// <summary>Height above the ground while thrown, px.</summary>
    public float Airborne { get; set; }

    /// <summary>
    /// Ignores cut and step presses until the mouse buttons and the keys are released: the press that
    /// closed a panel never becomes an attack, a step or a use in the world.
    /// </summary>
    public void ReleaseGuard() { _guard = true; _buffer = null; }

    private bool _guard;

    /// <summary>Turns the body to face a direction (scenes and cutscenes).</summary>
    public void Face(Vector2 dir) { if (dir.LengthSquared() > 0.0001f) Facing = dir.Normalized(); }

    /// <summary>
    /// A reproducible pose for pictures and previews (T18): the action (<see cref="ActionKind.None"/> = standing or
    /// walking), the cut's number in the chain, how far through the action's live part it is (0..1), the walk phase
    /// (radians of the step cycle), whether the legs walk, the clock that moves the sash and the breath, and the
    /// Reforço de Ki's glow on the blade.
    /// </summary>
    public readonly record struct PoseShot(ActionKind Kind, int CutN, float Progress, float WalkPhase, bool Moving, float Time, bool Glow);

    /// <summary>True while a <see cref="PoseShot"/> holds the body still: nothing advances, the picture stays the same every frame.</summary>
    public bool PoseFrozen { get; private set; }

    /// <summary>The clock of the frozen pose (<see cref="PoseShot.Time"/>); the Ki palm's sparks read it.</summary>
    public float PoseClock { get; private set; }

    /// <summary>Holds the body in <paramref name="s"/> facing <paramref name="dir"/> (the Inspeção and the picture checks); <see cref="ReleasePose"/> lets it go.</summary>
    public void FreezePose(Vector2 dir, PoseShot s)
    {
        PoseFrozen = true; Face(dir);
        _slashes.Clear(); _ghosts.Clear(); _invulnerable = 0; _hurtFlash = 0; _reinforcing = false; _buffer = null;
        _walk = s.WalkPhase; _moving = s.Moving; _time = s.Time; PoseClock = s.Time;
        ReinforceCharges = s.Glow ? 1 : 0;
        _act = s.Kind == ActionKind.None ? null : new Act
        {
            Kind = s.Kind, N = Mathf.Max(1, s.CutN), Startup = 0.1f, Active = 0.1f, Recovery = 0.1f, CancelAt = 0.3f,
            T = s.Kind is ActionKind.Step or ActionKind.Side or ActionKind.Dash or ActionKind.Recoil or ActionKind.Parry ? 0.1f * Mathf.Clamp(s.Progress, 0, 0.99f) : 0.1f + 0.1f * Mathf.Clamp(s.Progress, 0, 1),
            Live = true, Fired = true,
        };
        QueueRedraw();
    }

    /// <summary>Lets a frozen body move again (standing, no action).</summary>
    public void ReleasePose() { PoseFrozen = false; _act = null; _moving = false; ReinforceCharges = 0; }

    // ---- free aim by the mouse (pedido 13, item 7) ----
    private Vector2 _mouseView;
    private bool _mouseSeen;

    /// <summary>Where the aim starts: the chest, a little above the feet.</summary>
    public static readonly Vector2 AimOrigin = new(0, -14);

    /// <inheritdoc />
    public override void _Input(InputEvent e)
    {
        // the cursor as the game sees it (window → picture coordinates, already through the stretch)
        if (e is InputEventMouse m) { _mouseView = m.Position; _mouseSeen = true; }
    }

    /// <summary>The cursor in the world (through the camera and the zoom), or null when aiming by facing or before the mouse moved.</summary>
    public Vector2? AimWorld => !Game.Aim.ByMouse || !_mouseSeen ? null : GetCanvasTransform().AffineInverse() * _mouseView;

    /// <summary>The direction an attack would go now: the locked target, else the cursor, else the facing.</summary>
    public Vector2 AimDirection
    {
        get
        {
            if (LockTarget?.Invoke() is { } t && IsInstanceValid(t)) { Vector2 to = t.GlobalPosition - GlobalPosition; if (to.LengthSquared() > 1) return to.Normalized(); }
            if (AimWorld is { } w) { Vector2 d = w - (GlobalPosition + AimOrigin); if (d.LengthSquared() > 4) return d.Normalized(); }
            return Facing;
        }
    }

    // turns the body to where the attack goes (the pose, the blade, the shot and the hit area all read Facing)
    private void TurnToAim() => Facing = AimDirection;

    // ---- the secret charged Ki shot (pedido 13, item 8) ----
    private enum ChargeState { None, Pending, Charging }
    private ChargeState _charge;
    private float _chargeT;
    private bool _chargeVigorPaid;

    /// <summary>Ki already drawn into the palm by the charge in progress (0 when not charging).</summary>
    public float ChargeInvested { get; private set; }
    /// <summary>True while the Ki button is held past the tap and the palm gathers Ki.</summary>
    public bool Charging => _charge == ChargeState.Charging;
    /// <summary>The full charge's total cost (100), from the data.</summary>
    public float ChargeCost => ChargeParams()?.KiCost ?? 100;
    /// <summary>True when the charge has reached its full cost: it holds, ready, until the button is let go.</summary>
    public bool ChargeComplete => Charging && ChargeInvested >= ChargeCost - 0.01f;
    /// <summary>Raised the first time a secret technique is performed ("ki_charge"), so the region can record it.</summary>
    public event Action<string>? SecretFound;
    /// <summary>Raised when a charge is cancelled (inventory, pause, focus lost): the Ki invested goes back to the bar.</summary>
    public event Action<float>? ChargeCancelled;

    // the version in force: the charge follows the Ki shot's state (unknown counts as the shot's version, so it can be discovered)
    private TechniqueParams? ChargeParams()
    {
        if (Tech == null) return null;
        var cs = Tech.State("ki_charge");
        if (cs == TechniqueState.Sealed) return null;
        return Tech.State("ki_wave") switch
        {
            TechniqueState.Full => cs == TechniqueState.Weakened ? Tech.Data.KiCharge.Weak : Tech.Data.KiCharge.Full,
            TechniqueState.Weakened => Tech.Data.KiCharge.Weak,
            _ => null,
        };
    }

    /// <summary>
    /// The Ki button was pressed (any key bound to "ki"). A short press is the plain shot (fired when let go);
    /// held past <c>hold</c> seconds, the palm starts drawing Ki; letting go fires one charged shot.
    /// </summary>
    public void BeginKi()
    {
        if (_charge == ChargeState.None && !InputLocked && Health > 0 && Lying <= 0 && Offense()) return; // T15: inside the village, before any cost
        if (InputLocked || Health <= 0 || Lying > 0 || _charge != ChargeState.None || OnWater == Plains.WaterState.Swim) return;
        if (ChargeParams() == null || Tech?.Params("ki_wave") == null) { RequestKi(); return; } // sealed or unknown: the plain path (and its refusal)
        _charge = ChargeState.Pending; _chargeT = 0; ChargeInvested = 0; _chargeVigorPaid = false;
    }

    private void UpdateCharge(float dt, bool locked)
    {
        if (locked) { CancelCharge(); return; }
        var cp = ChargeParams();
        if (cp == null) { CancelCharge(); return; }
        bool held = InputMap.HasAction("ki") && Input.IsActionPressed("ki");
        if (_charge == ChargeState.Pending)
        {
            _chargeT += dt;
            if (!held) { _charge = ChargeState.None; RequestKiTap(); return; } // a tap: the plain shot
            if (_chargeT < cp.Hold || _act != null) return;
            // 2026-12-02: with less Ki than the floor the charge does not start; letting go is the plain shot (and its
            // "falta Ki" refusal). Before, the charge started with any Ki (even 0) and always fired, while the tap was
            // refused for want of its 45 Ki: in a low-Ki journey only the charged shot seemed to work.
            if (Ki < ChargeMinKi(cp)) return;
            if (MaxVigor > 0 && cp.VigorCost > 0)
            {
                if (Vigor < cp.VigorCost) { TechniqueRefused?.Invoke("ki_charge", $"{Tech!.Data.KiCharge.Name}: falta vigor ({Mathf.FloorToInt(Vigor)}/{cp.VigorCost:0})."); _charge = ChargeState.None; return; }
                Vigor -= cp.VigorCost; _vigorWait = VigorRegenDelay; _chargeVigorPaid = true;
            }
            _charge = ChargeState.Charging;
            // the floor goes into the palm at once (it is the plain shot's worth): any release from here fires
            float floor = Mathf.Min(ChargeMinKi(cp), cp.KiCost);
            Ki -= floor; ChargeInvested = floor;
            ActionStarted?.Invoke(ActionKind.Ki, -1);
        }
        // charging: aim follows the cursor; Ki flows from the bar into the palm up to the full cost, never more
        Facing = AimDirection;
        float take = Mathf.Min(cp.Drain * dt, Mathf.Min(cp.KiCost - ChargeInvested, Ki));
        if (take > 0) { Ki -= take; ChargeInvested += take; }
        if (!held) ReleaseCharge(cp);
    }

    // one shot, paid by what was invested (the shot's own cost is inside the 100: nothing else is charged)
    private void ReleaseCharge(TechniqueParams cp)
    {
        if (ChargeInvested < ChargeMinKi(cp) - 0.01f)
        {
            // too little in the palm (the bar ran dry while charging): the Ki goes back, no shot, a clear reason
            float back = ChargeInvested;
            Ki = Mathf.Min(MaxKi, Ki + back);
            ChargeInvested = 0; _charge = ChargeState.None;
            TechniqueRefused?.Invoke("ki_charge", $"{Tech?.Data.KiCharge.Name ?? "Disparo de Ki Concentrado"}: pouco Ki na palma ({Mathf.FloorToInt(back)}/{ChargeMinKi(cp):0}); o Ki volta à barra.");
            return;
        }
        float k =Mathf.Clamp(ChargeInvested / Mathf.Max(1, cp.KiCost), 0, 1);
        bool full = ChargeInvested >= cp.KiCost - 0.01f;
        int dmg = Mathf.Max(1, Mathf.RoundToInt(cp.Damage * k));
        _charge = ChargeState.None;
        TurnToAim();
        _act = new Act { Kind = ActionKind.Ki, Startup = 0.02f, Active = 0.02f, Recovery = 0.3f * RecoveryMultiplier, CancelAt = 0.2f, Fired = true };
        Vector2 o = GlobalPosition + new Vector2(Facing.X * 14, -12 + Facing.Y * 10);
        KiFired?.Invoke(new KiShot(o, Facing, cp.Range, cp.Speed, dmg, false, full ? cp.Stagger : 0, full, ChargeInvested));
        ActionStarted?.Invoke(ActionKind.Ki, full ? 100 : Mathf.RoundToInt(ChargeInvested));
        ChargeInvested = 0;
        if (Tech != null && Tech.State("ki_charge") == TechniqueState.Unknown) SecretFound?.Invoke("ki_charge");
    }

    // ---- the Reforço de Ki (pedido 13, item 9) ----
    private bool _reinforcing;
    private float _reinforceT;

    /// <summary>Reinforced melee strikes left (3, 2, 1, 0).</summary>
    public int ReinforceCharges { get; set; }
    /// <summary>True while the gesture (modifier + cut held) gathers Ki along the blade.</summary>
    public bool Reinforcing => _reinforcing;
    /// <summary>0-1 through the gesture.</summary>
    public float ReinforceProgress => _reinforcing ? Mathf.Clamp(_reinforceT / Mathf.Max(0.01f, ReinforceParams?.Hold ?? 0.35f), 0, 1) : 0;
    /// <summary>The damage factor of the strike in progress: 1 + bonus when it is reinforced, else 1. Regions multiply their damage by it.</summary>
    public float StrikeScale => _act is { Reinforced: true } ? 1 + (ReinforceParams?.Bonus ?? 0) : 1;
    /// <summary>True when the strike in progress is reinforced.</summary>
    public bool StrikeReinforced => _act is { Reinforced: true };
    /// <summary>The roll used for the break chance (0-1). Tests inject fixed values; the game uses a random draw.</summary>
    public Func<float> ReinforceRoll { get; set; } = () => (float)Random.Shared.NextDouble();
    /// <summary>Raised when the Reforço is activated (75 Ki spent, 3 charges) or refused (the message).</summary>
    public event Action<bool, string>? ReinforceResult;

    private TechniqueParams? ReinforceParams => Tech?.Data.KiReinforce.Full;

    // ---- T05b: the same gesture with a tool in hand (the Reforço da ferramenta; the region pays per productive strike)
    private bool _toolGesture;
    /// <summary>
    /// Asked when the gesture starts: true = with what is in hand now the gesture is the Reforço da ferramenta (the
    /// region decides: a tool, or the knife with no animal threatening). Null or false = the Reforço de Ki of combat.
    /// </summary>
    public Func<bool>? ToolGesture { get; set; }
    /// <summary>Raised when the tool gesture completes (nothing spent here: the region charges each productive strike).</summary>
    public event Action? ToolGestureDone;
    /// <summary>True while the region's Reforço da ferramenta is on: the blue glow goes to the tool's head.</summary>
    public bool ToolReinforced { get; set; }
    /// <summary>True with an axe, a pickaxe or a shovel in hand: their strikes never spend the combat charges (decision 2 A).</summary>
    public bool ToolHeld => Equipped is Weapon.Axe or Weapon.Pickaxe or Weapon.Shovel;

    // ---- the sheet's combat numbers (pedido 14). The region with a sheet (the Planície) sets them from
    // PlayerStats; without one (the prologue) they stay neutral: no FOR bonus, no critical, all damage taken.

    /// <summary>FOR: multiplier of melee damage (1 = none).</summary>
    public float MeleeMultiplier { get; set; } = 1;
    /// <summary>Chance (0-1) that a hit of the character is critical.</summary>
    public float CritChance { get; set; }
    /// <summary>Damage multiplier of a critical hit.</summary>
    public float CritMultiplier { get; set; } = 1.5f;
    /// <summary>CON: fraction of incoming damage still taken (1 = all).</summary>
    public float DamageTaken { get; set; } = 1;
    /// <summary>The critical roll (0-1). Tests inject fixed values; the game uses a random draw.</summary>
    public Func<float> CritRoll { get; set; } = () => (float)Random.Shared.NextDouble();

    /// <summary>
    /// Resolves one hit of the character on one target: the base damage × the Reforço (melee) × FOR (melee),
    /// then the critical roll. Regions call it once per target hit, never per frame of contact.
    /// </summary>
    public StrikeResult ResolveStrike(float baseDamage, bool melee) =>
        DamageRules.Outgoing(baseDamage, melee ? StrikeScale : 1, melee ? MeleeMultiplier : 1, CritChance, CritMultiplier, CritChance > 0 ? CritRoll() : 1);

    /// <summary>
    /// One break roll for a reinforced strike that meets a guard: true with the data's chance. Regions call it
    /// once per strike and guard (their per-swing hit set makes sure of it), never once per frame of contact.
    /// </summary>
    public bool RollReinforceBreak() => StrikeReinforced && ReinforceRoll() < (ReinforceParams?.Chance ?? 0);

    private void BeginReinforce()
    {
        if (ReinforceParams == null) return;
        if (ToolGesture?.Invoke() == true) { _toolGesture = true; _reinforcing = true; _reinforceT = 0; return; } // T05b
        _toolGesture = false;
        if (ReinforceCharges > 0) { ReinforceResult?.Invoke(false, $"O Reforço de Ki ainda está ativo: {ReinforceCharges} golpe(s) reforçado(s)."); _guard = true; return; }
        _reinforcing = true; _reinforceT = 0;
    }

    private void UpdateReinforce(float dt, bool locked)
    {
        var tech = Tech;
        var rp = tech?.Data.KiReinforce.Full;
        bool held = Input.IsActionPressed("cut") && InputMap.HasAction("reinforce") && Input.IsActionPressed("reinforce");
        if (locked || tech == null || rp == null || !held) { _reinforcing = false; _guard = true; return; } // let go early: nothing spent
        _reinforceT += dt;
        if (_reinforceT < rp.Hold) return;
        _reinforcing = false; _guard = true; // holding on never activates it again
        if (_toolGesture)
        {
            _toolGesture = false;
            ToolGestureDone?.Invoke(); // T05b: the region turns the tool's reinforcement on (no Ki up front)
            if (tech.State("ki_reinforce") == TechniqueState.Unknown) SecretFound?.Invoke("ki_reinforce"); // ReinforceParams came from Tech
            return;
        }
        float rk = KiCostOf("ki_reinforce", rp.KiCost); // T18c: a conducting weapon in hand
        if (Ki < rk) { ReinforceResult?.Invoke(false, $"{tech.Data.KiReinforce.Name}: falta Ki ({Mathf.FloorToInt(Ki)}/{rk:0})."); return; }
        Ki -= rk;
        ReinforceCharges = rp.Charges;
        ReinforceResult?.Invoke(true, $"{tech.Data.KiReinforce.Name}: os próximos {rp.Charges} golpes estão reforçados (+{rp.Bonus * 100:0}% de dano).");
        if (tech.State("ki_reinforce") == TechniqueState.Unknown) SecretFound?.Invoke("ki_reinforce");
    }

    // a strike that starts spends one charge, whether it lands or not
    private void SpendReinforce(Act a)
    {
        if (ReinforceCharges <= 0 || ToolHeld) return; // T05b: a tool's strike keeps the combat charges for the weapon
        ReinforceCharges--; a.Reinforced = true;
    }

    /// <summary>Stops a charge without a shot; the Ki already in the palm goes back to the bar (never charged twice).</summary>
    public void CancelCharge()
    {
        if (_charge == ChargeState.None) return;
        float back = ChargeInvested;
        Ki = Mathf.Min(MaxKi, Ki + back);
        ChargeInvested = 0; _charge = ChargeState.None;
        _guard = true; // the button still held when the game comes back is not a new press
        ChargeCancelled?.Invoke(back);
    }

    /// <inheritdoc />
    public override void _Notification(int what)
    {
        // focus lost or the tree paused: a charge (or a press still waiting to become tap or charge) is dropped, so the
        // unpaused frame never reads the released button as a tap (2026-12-02)
        if (what == (int)NotificationApplicationFocusOut || what == (int)NotificationPaused) CancelCharge();
    }

    /// <summary>Asks for a ki shot (K). It waits in the buffer like a cut or a step.</summary>
    public void RequestKi() { if (!InputLocked && Health > 0 && Lying <= 0 && !Offense()) _buffer = (ActionKind.Ki, Tuning.BufferTime); }

    /// <summary>
    /// T15: true where offensive actions are refused (inside the Cais da Lanterna's fence). Checked when the cut, the Reforço
    /// or the Ki is asked for, before any Ki, Vigor or durability is spent or a cooldown starts. Null: nowhere.
    /// </summary>
    public Func<bool>? OffenseBlocked { get; set; }
    /// <summary>T15: an offensive action was refused by <see cref="OffenseBlocked"/> (the game says "Aqui não").</summary>
    public event Action? OffenseRefused;

    // T15: true (and the refusal said) when an offensive action may not start here
    private bool Offense()
    {
        if (OffenseBlocked?.Invoke() != true) return false;
        OffenseRefused?.Invoke();
        return true;
    }

    // a tap let go while another action runs: the buffer lasts until that action can be cancelled, so a valid tap is
    // never lost to a cut's recovery (2026-12-02)
    private void RequestKiTap()
    {
        RequestKi();
        if (_buffer is { Kind: ActionKind.Ki } b && _act != null) _buffer = (b.Kind, b.Time + Mathf.Max(0, _act.CancelAt - _act.T));
    }

    // the floor of a charged release: the data's min_ki, or the plain shot's cost of the same version
    private float ChargeMinKi(TechniqueParams cp) => cp.MinKi > 0 ? cp.MinKi : Tech?.Params("ki_wave")?.KiCost ?? 0;

    /// <summary>Asks for a parry (T08c; the Aparo key). It waits in the buffer like a cut; empty hands cannot parry.</summary>
    public void RequestParry()
    {
        if (InputLocked || Health <= 0 || Lying > 0 || ParryWindow <= 0) return;
        if (Equipped == Weapon.None) { EmptyHanded?.Invoke(); return; }
        _buffer = (ActionKind.Parry, Tuning.BufferTime);
    }

    private readonly List<(ActionKind Kind, float T0)> _hist = new();
    private float _evade;

    /// <summary>What the hands hold.</summary>
    public enum Weapon { None, Knife, Sword, Axe, Pickaxe, Shovel }

    /// <summary>True for the short one-handed things (the stone knife and the tools): the knife's timing and short chain.</summary>
    public bool ShortTool => Equipped is Weapon.Knife or Weapon.Axe or Weapon.Pickaxe or Weapon.Shovel; // T10: the shovel too
    /// <summary>The tool in hand (axe, pickaxe): its reach (px); 0 = the knife's. Set by the region from the item's data.</summary>
    public float ToolReach { get; set; }
    /// <summary>The tool in hand: its damage on animals; 0 = the knife's.</summary>
    public int ToolDamage { get; set; }
    private float ShortReach => Equipped is Weapon.Axe or Weapon.Pickaxe or Weapon.Shovel && ToolReach > 0 ? ToolReach : HeldBlade?.Reach ?? Tuning.KnifeReach;
    private int ShortDamage => Equipped is Weapon.Axe or Weapon.Pickaxe or Weapon.Shovel && ToolDamage > 0 ? ToolDamage : HeldBlade?.Damage ?? Tuning.KnifeDamage;

    /// <summary>
    /// The numbers of a blade's strike (T18), from the weapon's data (<c>assets/data/equipamento/armas/&lt;id&gt;.json</c>):
    /// reach (px), damage, cuts in the chain, the cut's startup, live time, recovery and the moment it can be chained,
    /// the lunge; for the last cut of a long chain: the extra startup and live time, the extra recovery and cancel, its
    /// lunge and the damage multiplier.
    /// </summary>
    public sealed record BladeStats(float Reach, int Damage, int Chain, float Startup, float Active, float Recovery, float CancelAt, float Lunge,
        float ThirdExtra = 0, float ThirdRecovery = 0, float ThirdCancel = 0, float ThirdLunge = 0, int ThirdMult = 1, bool Short = false, float Arc = 0);

    /// <summary>The blade in hand's numbers; null = the tuning's sword (long blade) or knife (short), as before T18.</summary>
    public BladeStats? Blade { get; set; }

    /// <summary>The blade numbers that apply to what the hand holds now: the long blade's only with <see cref="Weapon.Sword"/>, the short one's only with <see cref="Weapon.Knife"/> (a scene that puts another thing in the hand falls back to the tuning).</summary>
    private BladeStats? HeldBlade => Blade is { } b && (b.Short ? Equipped == Weapon.Knife : Equipped == Weapon.Sword) ? b : null;

    /// <summary>The weapon's own technique id (T18, decision 2: weapons may bring one), or empty.</summary>
    public string WeaponTechnique { get; set; } = "";

    private float LongReach => HeldBlade?.Reach ?? Tuning.SwordReach;
    private int LongDamage(int n) => HeldBlade is { } b ? b.Damage * (n == Mathf.Max(1, b.Chain) && b.Chain >= 3 ? b.ThirdMult : 1) : Tuning.SwordDamage * (n == 3 ? 2 : 1);

    /// <summary>How loud the character is right now (animals hear by it).</summary>
    public enum NoiseLevel { Still, Sneak, Walk, Loud }

    /// <summary>Weapon held when the scene starts (the test field: sword; the Planície: empty hands).</summary>
    [Export] public Weapon StartWeapon { get; set; } = Weapon.Sword;

    /// <summary>Weapon held now.</summary>
    public Weapon Equipped { get; set; } = Weapon.Sword;

    /// <summary>Current Vida.</summary>
    public float Health { get; private set; }

    /// <summary>Maximum Vida (from the tuning).</summary>
    public int MaxHealth => _maxHealth > 0 ? _maxHealth : Tuning.MaxHealth;

    /// <summary>Sets the maximum Vida (VIT). Raising it adds the difference to the current Vida.</summary>
    public void SetMaxHealth(int max, int? heal = null)
    {
        int old = MaxHealth;
        _maxHealth = Mathf.Max(1, max);
        // a raised maximum fills the bar by the rise; T18c: the caller may say how much of the rise heals (the level's
        // part; a piece's part never heals, so putting it on and off is no repeatable cure)
        int rise = heal ?? (_maxHealth > old ? _maxHealth - old : 0);
        if (rise > 0) Health += Mathf.Min(rise, Mathf.Max(0, _maxHealth - old));
        Health = Mathf.Min(Health, _maxHealth);
    }

    private int _maxHealth;

    /// <summary>
    /// Over deep water (pedido 14.3; set every frame by the Planície): walking on it (Shift, spending Ki) or swimming
    /// (slow, no attacks). <see cref="Plains.WaterState.None"/> on land and in the prologue.
    /// </summary>
    public Plains.WaterState OnWater { get; set; }

    /// <summary>
    /// The walk's diagonal: a straight move stays as it is; a diagonal one goes <paramref name="axis"/> of the speed on
    /// each axis (0.707 would be the same distance as straight). Analog sticks blend by how diagonal they point.
    /// </summary>
    public static Vector2 DiagonalScale(Vector2 move, float axis)
    {
        float l2 = move.LengthSquared();
        if (l2 < 0.0001f) return move;
        float diag = 2 * Mathf.Abs(move.X * move.Y) / l2; // 0 straight … 1 exactly diagonal
        return move * (1 + (axis * Mathf.Sqrt2 - 1) * diag);
    }

    /// <summary>Walking speed multiplier (AGI). 1 = the tuning's speed.</summary>
    public float MoveSpeedMultiplier { get; set; } = 1f;

    /// <summary>Step distance multiplier (AGI).</summary>
    public float StepDistanceMultiplier { get; set; } = 1f;

    /// <summary>Recovery time multiplier of cuts and steps (AGI; below 1 is faster).</summary>
    public float RecoveryMultiplier { get; set; } = 1f;

    /// <summary>Current vigor (physical stamina; steps and cuts spend it).</summary>
    public float Vigor { get; set; } = 1f;

    /// <summary>Maximum vigor (CON). 0 disables the vigor rule (the sword test field).</summary>
    public float MaxVigor { get; set; }

    /// <summary>Vigor regained per second after <see cref="VigorRegenDelay"/>.</summary>
    public float VigorRegen { get; set; }

    /// <summary>Seconds after spending vigor before it comes back.</summary>
    public float VigorRegenDelay { get; set; }

    /// <summary>Vigor a step costs.</summary>
    public float StepVigorCost { get; set; }

    /// <summary>Vigor a cut costs.</summary>
    public float CutVigorCost { get; set; }

    /// <summary>Raised when a cut or a step was refused for lack of vigor.</summary>
    public event Action? OutOfBreath;

    private float _vigorWait;

    /// <summary>Restores vigor at once (up to the maximum).</summary>
    public void RestoreVigor(float amount) => Vigor = Mathf.Min(MaxVigor, Vigor + amount);

    private bool SpendVigor(float cost)
    {
        if (MaxVigor <= 0 || cost <= 0) return true;
        if (Vigor < cost) { OutOfBreath?.Invoke(); return false; }
        Vigor -= cost; _vigorWait = VigorRegenDelay;
        return true;
    }

    /// <summary>Vida still to be restored by herbs over time.</summary>
    public float PendingRegen => _regenLeft;

    /// <summary>
    /// Pedido 2026-12-02 (vitais): the body's own recovery — Vida and Ki come back while low, paying Vigor.
    /// Null turns it off (the Vale and the test fields); the Planície sets it from <c>plains_progression.json</c>.
    /// </summary>
    public Progression.RecoveryData? Recovery { get; set; }

    /// <summary>When true the Vigor-fueled Ki recovery is blocked (the venom, T08b).</summary>
    public bool KiRecoveryBlocked { get; set; }

    /// <summary>When true the Vigor-fueled Vida recovery waits (the bat's bleeding, 2026-12-02; <c>bleed.blocks_life_recovery</c>).</summary>
    public bool LifeRecoveryBlocked { get; set; }

    /// <summary>T13: the realm's multiplier on the Vida and Ki per second of the Vigor-fueled recovery (the Vigor per point stays).</summary>
    public float RecoveryRateMult { get; set; } = 1f;

    /// <summary>True while the Vida recovery is running (and paying Vigor) this frame.</summary>
    public bool RecoveringLife { get; private set; }

    /// <summary>True while the Ki recovery is running (and paying Vigor) this frame.</summary>
    public bool RecoveringKi { get; private set; }

    /// <summary>Vida the running recovery would still bring back with the Vigor at hand (0 when not running; the HUD preview).</summary>
    public float RecoveryPreview { get; private set; }

    private float _recoverWait;
    private bool _lifeRun, _kiRun;

    // the Vigor-fueled recovery of Vida and Ki (design/gdd/plains-progression.md §3.3.1): Vida first, then Ki with the Vigor left
    private void UpdateRecovery(float dt)
    {
        RecoveringLife = RecoveringKi = false; RecoveryPreview = 0;
        var r = Recovery;
        if (r == null || !r.Enabled || MaxVigor <= 0 || Health <= 0) { _lifeRun = _kiRun = false; return; }
        if (_recoverWait > 0) { _recoverWait -= dt; return; }
        float lifeStop = Progression.RecoveryRules.StopFraction(r.LifeLow, r.StopAt);
        _lifeRun = !LifeRecoveryBlocked && Progression.RecoveryRules.Runs(_lifeRun, Health, MaxHealth, r.LifeLow, r.StopAt);
        if (_lifeRun)
        {
            var st = Progression.RecoveryRules.Advance(Health, MaxHealth, lifeStop, r.LifePerSecond * RecoveryRateMult, r.VigorPerLife, Vigor, dt);
            if (st.Gain > 0) { Heal(st.Gain); Vigor = Mathf.Max(0, Vigor - st.VigorCost); RecoveringLife = true; }
            RecoveryPreview = Progression.RecoveryRules.Preview(Health, MaxHealth, lifeStop, r.VigorPerLife, Vigor);
        }
        bool kiFree = MaxKi > 0 && !KiRecoveryBlocked && _charge != ChargeState.Charging;
        _kiRun = kiFree && Progression.RecoveryRules.Runs(_kiRun, Ki, MaxKi, r.KiLow, r.StopAt);
        if (_kiRun)
        {
            var st = Progression.RecoveryRules.Advance(Ki, MaxKi, Progression.RecoveryRules.StopFraction(r.KiLow, r.StopAt), r.KiPerSecond * RecoveryRateMult, r.VigorPerKi, Vigor, dt);
            if (st.Gain > 0) { Ki = Mathf.Min(MaxKi, Ki + st.Gain); Vigor = Mathf.Max(0, Vigor - st.VigorCost); RecoveringKi = true; }
        }
    }

    /// <summary>When true the body ignores input (inventory open, fainted, intro).</summary>
    public bool InputLocked { get; set; }

    /// <summary>How loud the body is this frame.</summary>
    public NoiseLevel Noise { get; private set; } = NoiseLevel.Still;

    /// <summary>Raised every physics frame while a blade is live: feet position, direction, reach, damage, and a swing id (one per cut).</summary>
    public event Action<Vector2, Vector2, float, int, int>? BladeActive;

    /// <summary>Raised when the cut button is pressed with nothing in hand.</summary>
    public event Action? EmptyHanded;

    /// <summary>Raised when hurt: the damage actually taken (after CON).</summary>
    public event Action<float>? Hurt;

    /// <summary>Raised when the Vida reaches zero.</summary>
    public event Action? Fainted;

    private float _invulnerable, _regenLeft, _regenRate, _hurtFlash;
    private int _swingId;

    /// <summary>Raised when an action starts: the kind and, for cuts, its number in the chain (1-3).</summary>
    public event Action<ActionKind, int>? ActionStarted;

    /// <summary>Movement, cut and step values; set in the scene from PlayerTuning.tres.</summary>
    [Export] public PlayerTuning Tuning { get; set; } = new();

    /// <summary>Unit vector the character faces; cuts and the forward step follow it.</summary>
    public Vector2 Facing { get; private set; } = Vector2.Down;

    /// <summary>The action in progress (None when free to walk).</summary>
    public ActionKind Current => _act?.Kind ?? ActionKind.None;

    /// <summary>Number of the cut in progress in the chain (0 when not cutting).</summary>
    public int CutNumber => _act is { Kind: ActionKind.Cut } a ? a.N : 0;

    /// <summary>World angle (radians) of the last cut's swing centre; equals the facing angle when it started.</summary>
    public float LastCutAngle { get; private set; }

    private sealed class Act
    {
        public ActionKind Kind;
        public float T, Startup, Active, Recovery, CancelAt, Lunge;
        public int N, Damage;
        public Vector2 StepVelocity, From, Dir;
        public bool Live, Lamina, Fired, Reinforced, Wide;
        public float Reach, Radius, A0, A1;
        public Node2D? Orbit;
        public float Duration => Kind is ActionKind.Step or ActionKind.Side or ActionKind.Dash or ActionKind.Recoil or ActionKind.Parry ? Startup : Startup + Active + Recovery;
    }

    private sealed class Slash { public Vector2 World; public float Angle, Length, Life, Max; public bool Reinforced; }

    // ---- how the cut's trail and the Reforço's glow look (pedido 14.1). Pure look: the hit area is the tuning's reach.
    /// <summary>Trail length (px) of each strike: sword cut, third cut of the combo, knife cut, thrust.</summary>
    private const float SlashSword = 52f, SlashSwordThird = 66f, SlashKnife = 26f, SlashThrust = 18f;
    /// <summary>Trail thickness (px) and how long it stays (s).</summary>
    private const float SlashThick = 3f, SlashLife = 0.2f;
    /// <summary>The Reforço de Ki: the blue glow around the blade (outer halo, inner light) and the trail of a reinforced strike.</summary>
    private static readonly Color ReinforceHalo = new("#3d8bff"), ReinforceLight = new("#bfe3ff");

    private Act? _act;
    private (ActionKind Kind, float Time)? _buffer;
    private float _walk, _time;
    private bool _moving;
    private readonly List<Slash> _slashes = new();
    private readonly List<(Vector2 World, float Life)> _ghosts = new();
    private readonly PixelPainter _paint = new();

    // Paleta base: Verde Jade + Amarelo/Dourado Imperial e Marfim Quente.
    // T18: as camadas trocáveis têm as suas cores nos próprios arquivos — cabeça e cabelo em src/Elements/Corpo/CabecaArt.cs,
    // a túnica verde em src/Elements/Roupas/TunicaVerdeArt.cs, a espada e a faca em src/Elements/Armas/. Aqui ficam o corpo
    // (pele, calça, botas), o contorno, o Ki e as poses deitado e ajoelhado.
    private static readonly Color
        Robe = new("#f5eedc"),         // túnica marfim dourado claro (deitado/ajoelhado)
        Shade = new("#cbb37c"),        // sombra ocre quente (faixa da calça)
        Trim = new("#2f7a53"),         // debrum e detalhes verde jade (deitado)
        Sash = new("#1c4f35"),         // faixa principal verde esmeralda profundo (deitado/ajoelhado)
        Skin = new("#e2b58e"),         // pele
        SkinShade = new("#c48b6c"),    // sombra de pele (mão traseira)
        Hair = new("#1c181d"),         // cabelo escuro quente (deitado/ajoelhado)
        Pants = new("#3b352c"),        // calça marrom-carvão
        Boots = new("#1c1915"),        // botas escuras
        GoldDeep = new("#d49b27"),     // detalhes amarelo-dourado (bota)
        Outline = new("#17130e"),      // contorno marrom-preto quente
        Learn = new("#e6fff0"),        // centro do risco de Ki jade claro
        LearnGlow = new("#4eb87d");    // brilho de Ki verde esmeralda

    /// <inheritdoc />
    public override void _Ready()
    {
        Equipped = StartWeapon;
        Health = MaxHealth;
        AddChild(new KiPalm { Name = "KiPalm" });
    }

    /// <summary>Takes damage from a hit coming from <paramref name="from"/>, less what CON (<see cref="DamageTaken"/>) holds back. Ignored while invulnerable. Returns true when it landed.</summary>
    public bool TakeDamage(float amount, Vector2 from)
    {
        if (_evade > 0 && Health > 0) { Evaded?.Invoke(); return false; }
        if (_invulnerable > 0 || Health <= 0 || amount <= 0) return false;
        amount = DamageRules.Incoming(amount, DamageTaken); // CON
        Health = Mathf.Max(0, Health - amount);
        _invulnerable = Tuning.HurtInvulnerability;
        _hurtFlash = 0.3f;
        _recoverWait = Recovery?.DelayAfterHit ?? 0; // a hit pauses the body's recovery
        Vector2 away = GlobalPosition - from;
        if (away.LengthSquared() > 0.01f) MoveAndCollide(away.Normalized() * Tuning.HurtKnockback);
        Hurt?.Invoke(amount);
        if (Health <= 0) Fainted?.Invoke();
        return true;
    }

    /// <summary>True while hurt-invulnerable.</summary>
    public bool Invulnerable => _invulnerable > 0;

    /// <summary>Takes Vida with no hit (the venom, T08b): no flash, no push, no invulnerability; never below 0.</summary>
    public void DrainHealth(float amount) { if (amount > 0) Health = Mathf.Max(0, Health - amount); }

    /// <summary>Restores Vida at once (up to the maximum).</summary>
    public void Heal(float amount) => Health = Mathf.Min(MaxHealth, Health + amount);

    /// <summary>Restores <paramref name="amount"/> Vida gradually over <paramref name="seconds"/> (stacks with what is pending).</summary>
    public void AddRegen(float amount, float seconds)
    {
        _regenLeft += amount;
        _regenRate = Mathf.Max(_regenRate, amount / Mathf.Max(0.1f, seconds));
    }

    /// <summary>Back to full Vida, nothing pending (after fainting).</summary>
    public void Revive() { Health = MaxHealth; Vigor = MaxVigor; _regenLeft = 0; _recoverWait = 0; _lifeRun = _kiRun = false; _invulnerable = Tuning.HurtInvulnerability; _act = null; _buffer = null; }

    /// <inheritdoc />
    public override void _PhysicsProcess(double delta)
    {
        if (PoseFrozen) { QueueRedraw(); return; } // a picture pose (T18): nothing advances
        float dt = (float)delta;
        _time += dt;
        _invulnerable = Mathf.Max(0, _invulnerable - dt);
        _evade = Mathf.Max(0, _evade - dt);
        _parryFlash = Mathf.Max(0, _parryFlash - dt);
        if (MaxKi > 0 && _charge != ChargeState.Charging) Ki = Mathf.Min(MaxKi, Ki + KiRegen * dt);
        _hurtFlash = Mathf.Max(0, _hurtFlash - dt);
        if (_regenLeft > 0 && Health > 0)
        {
            float r = Mathf.Min(_regenLeft, _regenRate * dt);
            _regenLeft -= r; Heal(r);
            if (Health >= MaxHealth) _regenLeft = 0;
        }
        if (_regenLeft <= 0) _regenRate = 0;
        if (MaxVigor > 0)
        {
            if (_vigorWait > 0) _vigorWait -= dt;
            else Vigor = Mathf.Min(MaxVigor, Vigor + VigorRegen * dt);
        }
        UpdateRecovery(dt);
        bool locked = InputLocked || Health <= 0 || Lying > 0;
        Vector2 move = locked ? Vector2.Zero : DiagonalScale(Input.GetVector("move_left", "move_right", "move_up", "move_down"), Tuning.DiagonalAxisSpeed);
        // Shift over deep water is the water walk, not sneaking (pedido 14.3)
        bool sneaking = !locked && OnWater == Plains.WaterState.None && InputMap.HasAction("sneak") && Input.IsActionPressed("sneak");

        if (_guard && !Input.IsActionPressed("cut") && !Input.IsActionPressed("step")) _guard = false;
        if (locked || _guard) { }
        else if (OnWater == Plains.WaterState.Swim) { _buffer = null; }
        else if (Input.IsActionJustPressed("cut") && InputMap.HasAction("reinforce") && Input.IsActionPressed("reinforce") && Equipped != Weapon.None)
        { if (!Offense()) BeginReinforce(); } // T15: refused inside the village before anything is spent
        else if (Input.IsActionJustPressed("cut"))
        {
            if (Equipped == Weapon.None) EmptyHanded?.Invoke();
            else if (!Offense()) _buffer = (ActionKind.Cut, Tuning.BufferTime);
        }
        else if (Input.IsActionJustPressed("step")) _buffer = (ActionKind.Step, Tuning.BufferTime);
        else if (ParryWindow > 0 && InputMap.HasAction("parry") && Input.IsActionJustPressed("parry")) RequestParry();
        if (_charge != ChargeState.None) UpdateCharge(dt, locked);
        if (_reinforcing) UpdateReinforce(dt, locked);
        if (_buffer is { } b) _buffer = b.Time - dt > 0 ? (b.Kind, b.Time - dt) : null;

        if (_act != null) Advance(dt);
        if (_buffer is { } buf && (_act == null || _act.T >= _act.CancelAt))
        {
            bool thirdEnds = _act is { Kind: ActionKind.Cut } c && c.N >= MaxChain && buf.Kind == ActionKind.Cut;
            if (!thirdEnds) { _buffer = null; Start(buf.Kind, move); }
        }

        _moving = false;
        if (_charge == ChargeState.Charging) { Velocity = Vector2.Zero; }
        else if (_act == null)
        {
            Velocity = move * Tuning.MoveSpeed * MoveSpeedMultiplier * TerrainSpeed * (sneaking ? Tuning.SneakFactor : 1f);
            if (move != Vector2.Zero) { Facing = move.Normalized(); _moving = true; _walk += dt * (sneaking ? 4.5f : 8f); }
        }
        else if (_act.Kind is ActionKind.Step or ActionKind.Recoil) Velocity = _act.StepVelocity;
        else Velocity = Vector2.Zero;
        if (_act is { Kind: ActionKind.Recoil } rc) rc.StepVelocity *= 0.86f;
        if (Leaping) { Velocity = LeapVelocity; _moving = false; } // T12: the light leap carries the body over the floor
        UpdateLeap(dt);
        if (_act == null || _act.Kind is not (ActionKind.Side or ActionKind.Dash)) MoveAndSlide();

        if (LockTarget?.Invoke() is { } lockedOn && IsInstanceValid(lockedOn) && _act is not { Kind: ActionKind.Side or ActionKind.Dash })
        {
            Vector2 to = lockedOn.GlobalPosition - GlobalPosition;
            if (to.LengthSquared() > 1) Facing = to.Normalized();
        }
        Noise = _act != null ? NoiseLevel.Loud : !_moving ? NoiseLevel.Still : sneaking ? NoiseLevel.Sneak : NoiseLevel.Walk;
        if (_act is { Kind: ActionKind.Cut or ActionKind.Thrust, Live: true } live && live.T < live.Startup + live.Active)
        {
            bool knife = ShortTool;
            float reach = live.Kind == ActionKind.Thrust ? live.Reach : knife ? ShortReach : LongReach;
            int dmg = live.Kind == ActionKind.Thrust ? live.Damage : knife ? ShortDamage : LongDamage(live.N);
            BladeActive?.Invoke(GlobalPosition, Facing, reach, dmg, _swingId);
        }

        for (int i = _slashes.Count - 1; i >= 0; i--) { _slashes[i].Life -= dt; if (_slashes[i].Life <= 0) _slashes.RemoveAt(i); }
        for (int i = _ghosts.Count - 1; i >= 0; i--) { var g = _ghosts[i]; g.Life -= dt; if (g.Life <= 0) _ghosts.RemoveAt(i); else _ghosts[i] = g; }
        QueueRedraw();
    }

    private (string Kind, int Side) Rel(Vector2 move)
    {
        if (move == Vector2.Zero) return ("none", 0);
        var tg = LockTarget?.Invoke();
        Vector2 f = tg != null && IsInstanceValid(tg) ? (tg.GlobalPosition - GlobalPosition).Normalized() : Facing;
        float fwd = move.Dot(f), lat = f.X * move.Y - f.Y * move.X;
        if (Mathf.Abs(lat) > Mathf.Abs(fwd) * 1.05f) return ("lat", Math.Sign(lat));
        return (fwd > 0 ? "fwd" : "back", 0);
    }

    private bool Pay(string id, TechniqueParams p)
    {
        string name = Tech?.Data.Get(id).Name ?? id;
        bool vigorRule = MaxVigor > 0 && p.VigorCost > 0;
        if (vigorRule && Vigor < p.VigorCost) { TechniqueRefused?.Invoke(id, $"{name}: falta vigor ({Mathf.FloorToInt(Vigor)}/{p.VigorCost:0})."); return false; }
        float ki = KiCostOf(id, p.KiCost); // T18c: the Disparo with a conducting weapon costs less
        if (ki > 0 && Ki < ki) { TechniqueRefused?.Invoke(id, $"{name}: falta Ki ({Mathf.FloorToInt(Ki)}/{ki:0})."); return false; }
        if (vigorRule) { Vigor -= p.VigorCost; _vigorWait = VigorRegenDelay; }
        Ki -= ki;
        return true;
    }

    /// <summary>
    /// T18c (decision 4 B): the Ki conduction of the weapon in hand (0..1; set by the region from the piece's material and
    /// unit, 0 when it is broken). Only the combat Reforço and the Disparo de Ki use it; walking on water never does.
    /// </summary>
    public float KiConduction { get; set; }

    /// <summary>T18c: the Ki a technique costs now: the Disparo (<c>ki_wave</c>) and the combat Reforço (<c>ki_reinforce</c>) with the conduction, the others as they are.</summary>
    public float KiCostOf(string id, float baseCost) => id is "ki_wave" or "ki_reinforce" ? Items.EquipBonus.KiCost(baseCost, KiConduction) : baseCost;

    private bool Sealed(string id) => Tech?.State(id) == TechniqueState.Sealed;

    private TechniqueParams? LaminaParams()
    {
        if (Tech == null || Sealed("lamina")) return null;
        if (Tech.Params("lamina") is { } p) return p;
        return Tech.State("side_step") switch { TechniqueState.Full => Tech.Data.Lamina.Full, TechniqueState.Weakened => Tech.Data.Lamina.Weak, _ => null };
    }

    private void Refuse(string id, string what)
    {
        string m = $"{Tech?.Data.Get(id).Name ?? id} está selada: {what}";
        if (m == _lastRefusal && _time - _lastRefusalAt < 2.5f) return;
        _lastRefusal = m; _lastRefusalAt = _time;
        TechniqueRefused?.Invoke(id, m);
    }

    private string _lastRefusal = "";
    private float _lastRefusalAt = -10;

    /// <summary>Speed factor of the ground under the feet (shallow water slows; set by the region every frame).</summary>
    public float TerrainSpeed { get; set; } = 1f;

    /// <summary>When true the long step needs Shift held (the Planície: L + direction stays the plain step).</summary>
    public bool DashNeedsShift { get; set; }

    private void Start(ActionKind kind, Vector2 move)
    {
        if (OnWater == Plains.WaterState.Swim) return; // swimming: no cut, no step, no Ki
        if (kind is ActionKind.Cut or ActionKind.Thrust or ActionKind.Ki && OffenseBlocked?.Invoke() == true) return; // T15: a buffered blow that reached the fence
        if (kind == ActionKind.Parry)
        {
            if (!SpendVigor(ParryVigorCost)) return;
            var tg = LockTarget?.Invoke();
            if (tg != null && IsInstanceValid(tg) && (tg.GlobalPosition - GlobalPosition).LengthSquared() > 1) Facing = (tg.GlobalPosition - GlobalPosition).Normalized();
            else if (move != Vector2.Zero) Facing = move.Normalized();
            _act = new Act { Kind = ActionKind.Parry, Startup = ParryWindow + ParryRecovery, CancelAt = ParryWindow + ParryRecovery };
            _hist.Add((ActionKind.Parry, _time)); if (_hist.Count > 6) _hist.RemoveAt(0);
            ActionStarted?.Invoke(kind, 0);
            return;
        }
        var rel = Rel(move);
        var target = LockTarget?.Invoke();
        if (target != null && !IsInstanceValid(target)) target = null;
        if (kind == ActionKind.Ki)
        {
            if (Tech?.Params("ki_wave") is not { } qp)
            {
                if (Sealed("ki_wave")) Refuse("ki_wave", "o Ki não responde.");
                return;
            }
            if (!Pay("ki_wave", qp)) return;
            TurnToAim();
            _act = new Act { Kind = ActionKind.Ki, Startup = 0.1f, Active = 0.02f, Recovery = 0.22f * RecoveryMultiplier, CancelAt = 0.16f };
            var lp = LaminaParams();
            if (lp != null && _hist.Count >= 2)
            {
                var p1 = _hist[^1]; var p2 = _hist[^2];
                float sideTime = Tech.Params("side_step")?.Time ?? 0.16f;
                _act.Lamina = p2.Kind == ActionKind.Side && p1.Kind is ActionKind.Cut or ActionKind.Thrust
                    && p1.T0 - p2.T0 <= sideTime + lp.ComboWindow && _time - p1.T0 <= lp.ComboWindow + 0.1f;
            }
            _hist.Add((ActionKind.Ki, _time)); if (_hist.Count > 6) _hist.RemoveAt(0);
            ActionStarted?.Invoke(kind, 0);
            return;
        }
        if (kind == ActionKind.Cut && target != null && rel.Kind == "fwd" && Equipped != Weapon.None && Tech?.State("thrust") is TechniqueState.Full or TechniqueState.Weakened)
        {
            var tp = Tech.Params("thrust")!;
            if (!Pay("thrust", tp)) return;
            _swingId++;
            _act = new Act { Kind = ActionKind.Thrust, Startup = 0.09f, Active = 0.1f, Recovery = 0.28f * RecoveryMultiplier, CancelAt = 0.17f * RecoveryMultiplier, Lunge = tp.Lunge, Reach = tp.Reach, Damage = tp.Damage };
            SpendReinforce(_act);
            _hist.Add((ActionKind.Thrust, _time)); if (_hist.Count > 6) _hist.RemoveAt(0);
            LastCutAngle = Facing.Angle();
            ActionStarted?.Invoke(ActionKind.Thrust, 0);
            return;
        }
        if (kind == ActionKind.Step && target != null && rel.Kind == "lat" && Tech?.State("side_step") is not (null or TechniqueState.Unknown))
        {
            if (Tech.Params("side_step") is not { } sp) Refuse("side_step", "fica o passo comum.");
            else if (Pay("side_step", sp))
            {
                Vector2 from = GlobalPosition - target.GlobalPosition;
                float r = Mathf.Clamp(from.Length(), sp.RadiusMin, sp.RadiusMax), a0 = from.Angle();
                _act = new Act { Kind = ActionKind.Side, Startup = sp.Time, CancelAt = sp.Time * 0.7f, Orbit = target, Radius = r, A0 = a0, A1 = a0 - rel.Side * Mathf.DegToRad(sp.Angle) };
                _evade = Mathf.Max(_evade, sp.Iframes);
                SideStepped?.Invoke(target);
                _hist.Add((ActionKind.Side, _time)); if (_hist.Count > 6) _hist.RemoveAt(0);
                ActionStarted?.Invoke(ActionKind.Side, 0);
                return;
            }
            else return;
        }
        bool dashKey = !DashNeedsShift || InputMap.HasAction("sneak") && Input.IsActionPressed("sneak");
        if (kind == ActionKind.Step && target == null && move != Vector2.Zero && dashKey && Tech?.State("dash") is not (null or TechniqueState.Unknown))
        {
            if (Tech.Params("dash") is not { } dp) { Refuse("dash", "fica o passo comum."); }
            else if (Pay("dash", dp))
            {
                Facing = move.Normalized();
                _act = new Act { Kind = ActionKind.Dash, Startup = dp.Time, CancelAt = dp.Time * 0.72f, From = GlobalPosition, Dir = move.Normalized(), Radius = dp.Distance };
                _evade = Mathf.Max(_evade, 0.12f);
                _hist.Add((ActionKind.Dash, _time)); if (_hist.Count > 6) _hist.RemoveAt(0);
                ActionStarted?.Invoke(ActionKind.Dash, 0);
                return;
            }
            else return;
        }
        if (kind == ActionKind.Cut)
        {
            if (Equipped == Weapon.None || !SpendVigor(CutVigorCost)) return;
            TurnToAim();
            int n = _act is { Kind: ActionKind.Cut } prev && prev.N < MaxChain ? prev.N + 1 : 1;
            _swingId++;
            if (HeldBlade is { } bs)
            {
                // the weapon's own numbers (T18); the last cut of a chain of 3 or more is the heavy one
                bool last = bs.Chain >= 3 && n == bs.Chain;
                float extra = last ? bs.ThirdExtra : 0f;
                _act = new Act
                {
                    Kind = ActionKind.Cut, N = n, Startup = bs.Startup + extra, Active = bs.Active + extra,
                    Recovery = (bs.Recovery + (last ? bs.ThirdRecovery : 0f)) * RecoveryMultiplier, CancelAt = (bs.CancelAt + (last ? bs.ThirdCancel : 0f)) * RecoveryMultiplier,
                    Lunge = last ? bs.ThirdLunge : bs.Lunge,
                };
                // the Meia-Lua (and T18b the spear's Varredura Baixa): the last cut of the chain sweeps wide when the technique is
                // known and the extra Vigor is there
                if (n == bs.Chain && WideCutDegrees > 0 && SpendVigor(WideCutVigor)) _act.Wide = true;
            }
            else if (ShortTool)
                _act = new Act
                {
                    Kind = ActionKind.Cut, N = n, Startup = Tuning.KnifeStartup, Active = Tuning.KnifeActive,
                    Recovery = Tuning.KnifeRecovery * RecoveryMultiplier, CancelAt = Tuning.KnifeCancelAt * RecoveryMultiplier, Lunge = Tuning.KnifeLunge,
                };
            else
            {
                float extra = n == 3 ? Tuning.ThirdCutExtra : 0f;
                _act = new Act
                {
                    Kind = ActionKind.Cut, N = n, Startup = Tuning.CutStartup + extra, Active = Tuning.CutActive + extra,
                    Recovery = (Tuning.CutRecovery + (n == 3 ? 0.1f : 0f)) * RecoveryMultiplier, CancelAt = (Tuning.CutCancelAt + (n == 3 ? 0.07f : 0f)) * RecoveryMultiplier,
                    Lunge = n == 3 ? Tuning.ThirdCutLunge : Tuning.CutLunge,
                };
            }
            LastCutAngle = Facing.Angle();
            SpendReinforce(_act);
            _hist.Add((ActionKind.Cut, _time)); if (_hist.Count > 6) _hist.RemoveAt(0);
            ActionStarted?.Invoke(kind, n);
        }
        else
        {
            if (TryLeap(move)) return; // T12: two steps in one breath — the second leaves the ground (once its fragment is found)
            if (!SpendVigor(StepVigorCost)) return;
            _lastStepAt = _time;
            Vector2 dir = move != Vector2.Zero ? move.Normalized() : -Facing;
            if (move != Vector2.Zero) Facing = dir;
            _act = new Act { Kind = ActionKind.Step, Startup = Tuning.StepTime, CancelAt = Tuning.StepTime * 0.85f * RecoveryMultiplier,
                StepVelocity = dir * Tuning.StepDistance * StepDistanceMultiplier / Tuning.StepTime };
            _hist.Add((ActionKind.Step, _time)); if (_hist.Count > 6) _hist.RemoveAt(0);
            ActionStarted?.Invoke(kind, 0);
        }
    }

    private int MaxChain => HeldBlade is { Chain: > 0 } bl ? bl.Chain : ShortTool ? Tuning.KnifeMaxChain : 3;

    public static bool InBladeArc(Vector2 origin, Vector2 dir, float reach, float arcDegrees, Vector2 target, float radius)
    {
        Vector2 v = target - origin;
        float d = v.Length();
        if (d > reach + radius) return false;
        if (d < radius + 4f) return true;
        return Mathf.Abs(Mathf.RadToDeg(dir.AngleTo(v))) <= arcDegrees;
    }

    private void Glide(Vector2 to)
    {
        uint mask = CollisionMask;
        CollisionMask = mask & ~(GapLayer | LedgeLayer);
        MoveAndCollide(to - GlobalPosition);
        CollisionMask = mask;
    }

    private void Advance(float dt)
    {
        var a = _act!;
        a.T += dt;
        if (a.Kind == ActionKind.Ki && !a.Fired && a.T >= a.Startup)
        {
            a.Fired = true;
            var qp = Tech?.Params("ki_wave");
            var lp = a.Lamina ? LaminaParams() : null;
            Vector2 o = GlobalPosition + new Vector2(Facing.X * 14, -12 + Facing.Y * 10);
            if (lp != null) KiFired?.Invoke(new KiShot(o, Facing, lp.Range, lp.Speed, lp.Damage, true, lp.Stagger));
            else if (qp != null) KiFired?.Invoke(new KiShot(o, Facing, qp.Range, qp.Speed, qp.Damage, false, 0));
        }
        if (a.Kind == ActionKind.Side)
        {
            float k = Mathf.Min(1, a.T / a.Startup), e = 1 - (1 - k) * (1 - k);
            Vector2 c = a.Orbit != null && IsInstanceValid(a.Orbit) ? a.Orbit.GlobalPosition : a.From;
            if (a.From == Vector2.Zero) a.From = c;
            float ang = Mathf.Lerp(a.A0, a.A1, e);
            Glide(c + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * a.Radius);
            _ghosts.Add((GlobalPosition, 0.22f));
            if (a.T >= a.Startup) { _act = null; MoveEnded?.Invoke(new Vector2(Mathf.Cos(a.A1 + Mathf.Pi / 2), Mathf.Sin(a.A1 + Mathf.Pi / 2))); }
            return;
        }
        if (a.Kind == ActionKind.Dash)
        {
            float k = Mathf.Min(1, a.T / a.Startup), e = 1 - (1 - k) * (1 - k);
            Glide(a.From + a.Dir * a.Radius * e);
            _ghosts.Add((GlobalPosition, 0.22f));
            if (a.T >= a.Startup) { _act = null; MoveEnded?.Invoke(a.Dir); }
            return;
        }
        if (a.Kind is ActionKind.Cut or ActionKind.Thrust && !a.Live && a.T >= a.Startup)
        {
            a.Live = true;
            MoveAndCollide(Facing * a.Lunge);
            // T18b: the spear's narrow thrust leaves a short streak along the line, out where its point reaches; the daggers' cut
            // sits close like the knife's
            bool narrow = a.Kind == ActionKind.Cut && !a.Wide && HeldBlade is { Arc: > 0 and < 40 };
            bool close = ShortTool || HeldBlade is { Reach: < 26 };
            float side = a.Kind == ActionKind.Thrust || narrow ? 0f : a.N % 2 == 1 ? 55f : -55f;
            float far = narrow ? Mathf.Max(22f, LongReach - 12f) : 22f;
            _slashes.Add(new Slash
            {
                World = GlobalPosition + (close ? new Vector2(Facing.X * 14f, -12f + Facing.Y * 10f) : new Vector2(Facing.X * far, -14f + Facing.Y * far * 0.73f)),
                Angle = Facing.Angle() + Mathf.DegToRad(side) + (narrow ? 0f : Mathf.Pi / 2f),
                Length = a.Kind == ActionKind.Thrust ? SlashThrust : narrow ? SlashThrust * 1.6f : close ? SlashKnife : a.Wide ? SlashSwordThird * WideCutTrail : a.N == 3 ? SlashSwordThird : SlashSword,
                Life = SlashLife, Max = SlashLife, Reinforced = a.Reinforced,
            });
        }
        if (a.Kind == ActionKind.Step) _ghosts.Add((GlobalPosition, 0.22f));
        if (a.Kind == ActionKind.Recoil && a.T >= a.Startup) { _act = null; return; }
        if (a.T >= a.Duration) _act = null;
    }

    /// <inheritdoc />
    public override void _Draw()
    {
        // Step afterimages (silhouette-shaped trailing glow in Jade Ki)
        foreach (var (world, life) in _ghosts)
        {
            Vector2 o = world - GlobalPosition;
            float alpha = life / 0.22f * 0.30f;
            DrawRect(new Rect2(o.X - 5, o.Y - 26, 10, 24), new Color(LearnGlow, alpha));
            DrawRect(new Rect2(o.X - 4, o.Y - 37, 8, 11), new Color(LearnGlow, alpha));
            DrawRect(new Rect2(o.X - 2, o.Y - 40, 4, 3), new Color(Learn, alpha * 1.2f));
        }
        // Ground shadow (none over deep water: a ring of Ki under the feet when walking on it)
        var sh = new Color(10 / 255f, 8 / 255f, 6 / 255f, 0.38f);
        if (OnWater == Plains.WaterState.None) { DrawRect(new Rect2(-11, -2, 22, 4), sh); DrawRect(new Rect2(-8, -3, 16, 6), sh); }
        else if (OnWater == Plains.WaterState.Walk)
        {
            float r = 10 + 1.5f * Mathf.Sin(_time * 6f);
            DrawArc(new Vector2(0, -1), r, 0, Mathf.Tau, 20, new Color(WaterWalkRing, 0.75f), 1);
            DrawArc(new Vector2(0, -1), r * 0.6f, 0, Mathf.Tau, 14, new Color(WaterWalkRing, 0.35f), 1);
        }
        if (Game.Assist.Areas && BladeArea() is { } ba)
        {
            float half = Mathf.DegToRad(ba.HalfDeg), ang = ba.Dir.Angle();
            var c = Game.Assist.BladeC;
            if (ba.Phase == 0) { Game.Assist.SectorEdge(this, Vector2.Zero, ang, half, ba.Radius, new Color(c, 0.8f), 1, 4); Game.Assist.Sector(this, Vector2.Zero, ang, half, Mathf.Max(1, ba.Radius * ba.Progress), new Color(c, 0.15f)); }
            else if (ba.Phase == 1) { Game.Assist.Sector(this, Vector2.Zero, ang, half, ba.Radius, new Color(c, 0.4f)); Game.Assist.SectorEdge(this, Vector2.Zero, ang, half, ba.Radius, c, 3); }
            else Game.Assist.SectorEdge(this, Vector2.Zero, ang, half, ba.Radius * (0.35f + 0.65f * ba.Progress), new Color(c, 0.45f), 1, 2);
        }
        if (Lying >= 0.99f) { DrawLying(); return; }
        if (Lying > 0) { DrawKneeling(); return; }
        if (TumbleAngle != 0 || Airborne > 0)
        {
            var t = Transform2D.Identity.Translated(new Vector2(0, 20)).Rotated(TumbleAngle).Translated(new Vector2(0, -20 - Airborne));
            DrawSetTransformMatrix(t);
            DrawFighter();
            DrawSetTransformMatrix(Transform2D.Identity);
            return;
        }
        if (_invulnerable <= 0 || Mathf.PosMod(_time, 0.12f) < 0.08f) DrawFighter();
        if (OnWater == Plains.WaterState.Swim) DrawSwimWater();
        else _swimDrawn = false;
        if (_hurtFlash > 0) DrawRect(new Rect2(-8, -40, 16, 40), new Color(0.75f, 0.2f, 0.15f, _hurtFlash));
        // the parry (T08c): a short pale arc in front while the window is open; a bright flash when it holds a strike
        if (ParryOpen || _parryFlash > 0)
        {
            Vector2 c = new(0, -18);
            float ang = Facing.Angle(), half = Mathf.DegToRad(ParryArcDegrees / 2 * 0.6f);
            Color col = _parryFlash > 0 ? new Color(1, 1, 0.9f, Mathf.Min(1, _parryFlash * 5)) : new Color(Learn, 0.7f);
            DrawArc(c, 16, ang - half, ang + half, 10, col, _parryFlash > 0 ? 3 : 1);
        }
        foreach (var s in _slashes)
        {
            Vector2 c = s.World - GlobalPosition;
            float k = Mathf.Min(1f, s.Life / s.Max * 1.5f), dx = Mathf.Cos(s.Angle), dy = Mathf.Sin(s.Angle) * 0.7f;
            Color core = s.Reinforced ? ReinforceLight : Learn, glow = s.Reinforced ? ReinforceHalo : LearnGlow;
            for (float i = -s.Length / 2; i < s.Length / 2; i++)
            {
                // thicker in the middle, thinner at the ends: a crescent, not a stick
                float t = 1 - Mathf.Abs(i) / (s.Length / 2);
                float w = Mathf.Max(1, Mathf.Round(SlashThick * (0.5f + 0.5f * t)));
                DrawRect(new Rect2(Mathf.Round(c.X + dx * i - w / 2), Mathf.Round(c.Y + dy * i - w / 2), w, w), new Color(Mathf.Abs(i) < s.Length / 3 ? core : glow, k));
            }
        }
    }

    // swimming: the water covers the body up to the chest, with a light line where it meets the robe
    // 2026-12-01: the plunge (the body sinks and comes back up), a faster bob and arm strokes while moving, hands treading
    // water while still, a foam line that breathes and a V wake behind a swimmer on the move
    private void DrawSwimWater()
    {
        if (!_swimDrawn) { _swimDrawn = true; _swimStart = _time; }
        float since = _time - _swimStart;
        float dip = since < SwimPlungeSeconds ? Mathf.Round(Mathf.Sin(since / SwimPlungeSeconds * Mathf.Pi) * 4) : 0;
        bool moving = Velocity.LengthSquared() > 1;
        float bob = Mathf.Round(Mathf.Sin(_time * (moving ? 6f : 2.6f)) * (moving ? 1f : 1.5f));
        float top = -16 + bob - dip;
        Vector2 way = moving ? Velocity.Normalized() : Facing.LengthSquared() > 0.01f ? Facing.Normalized() : Vector2.Down;
        // the wake: two lines of foam opening behind, their dashes running back
        if (moving)
            for (int i = 1; i <= 5; i++)
            {
                float run = Mathf.PosMod(_time * 22 + i * 5, 25);
                Vector2 back = -way * (6 + run), side = new Vector2(-way.Y, way.X) * (2 + run * 0.45f);
                var col = new Color(SwimFoam, 0.55f * (1 - run / 25));
                DrawRect(new Rect2((back + side + new Vector2(0, -2)).Round(), new Vector2(2, 1)), col);
                DrawRect(new Rect2((back - side + new Vector2(0, -2)).Round(), new Vector2(2, 1)), col);
            }
        // the same colour as the deep water tiles, so only the foam ring shows where the body meets the water
        DrawRect(new Rect2(-12, top, 24, 2 - top), SwimWater);
        DrawRect(new Rect2(-9, top - 1, 18, 1), SwimWater);
        float breathe = Mathf.Round(Mathf.Sin(_time * 3f) * 2);
        DrawRect(new Rect2(-8 - breathe * 0.5f, top - 1, 16 + breathe, 1), SwimFoam);
        DrawRect(new Rect2(-10, top, 2, 1), new Color(SwimFoam, 0.7f)); DrawRect(new Rect2(8, top, 2, 1), new Color(SwimFoam, 0.7f));
        DrawRect(new Rect2(-14 + breathe, top + 1, 4, 1), new Color(SwimFoam, 0.6f));
        DrawRect(new Rect2(10 - breathe, top + 2, 4, 1), new Color(SwimFoam, 0.6f));
        if (dip > 0) DrawRect(new Rect2(-13, top - 2, 26, 1), new Color(SwimFoam, 0.5f)); // the plunge's foam
        if (moving)
        {
            // crawl: one arm comes out of the water ahead while the other is under it, then they swap
            for (int s = 0; s < 2; s++)
            {
                float ph = Mathf.Sin(_time * 7f + s * Mathf.Pi);
                if (ph <= 0) continue;
                float x = (s == 0 ? -1 : 1) * (5 + way.X * 3) + way.X * ph * 4;
                float y = top - 1 - ph * 3 + way.Y * 2;
                DrawRect(new Rect2(Mathf.Round(x) - 1, Mathf.Round(y), 3, 2), Skin);
                DrawRect(new Rect2(Mathf.Round(x) - 2, top - 1, 5, 1), new Color(SwimFoam, 0.8f * ph)); // where it cuts the water
            }
        }
        else
        {
            // treading water: the hands sweep to and fro just under the surface
            float sw = Mathf.Round(Mathf.Sin(_time * 3.2f) * 2);
            DrawRect(new Rect2(-9 + sw, top + 1, 2, 1), new Color(Skin, 0.55f));
            DrawRect(new Rect2(7 - sw, top + 1, 2, 1), new Color(Skin, 0.55f));
        }
    }

    private float _swimStart;
    private bool _swimDrawn;
    /// <summary>How long (s) the plunge into deep water lasts: the body sinks and comes back up.</summary>
    public const float SwimPlungeSeconds = 0.5f;

    /// <summary>Over deep water: the Ki ring under the feet, the water over a swimmer, its foam line.</summary>
    private static readonly Color WaterWalkRing = new("#9fd4ff"), SwimWater = new("#22434e"), SwimFoam = new("#cfe9f2");

    private void DrawLying()
    {
        if (Visual.EstiloPersonagens.Codigo) { DrawLyingCodigo(); return; }
        var p = _paint;
        p.Rect(-15, -7, 24, 7, Robe); p.Rect(-15, -7, 24, 2, Shade); p.Rect(-6, -7, 3, 7, Sash); p.Rect(-15, -2, 24, 1, Trim);
        p.Rect(-21, -6, 6, 3, Pants); p.Rect(-21, -3, 6, 3, Pants);
        p.Rect(9, -9, 9, 9, Skin); p.Rect(9, -9, 9, 3, Hair); p.Rect(17, -8, 3, 4, Hair);
        p.Rect(13, -5, 1, 1, Outline);
        float ph = Mathf.Sin(_time * 2);
        p.Line(18, -7, 23 + ph, -2, Trim, 1);
        p.Rect(-4, -10, 8, 3, Robe);
        p.Flush(this, Outline);
        if (Mathf.Sin(_time * 1.6f) > 0.4f) DrawRect(new Rect2(3, -10, 1, 1), new Color(LearnGlow, 0.4f));
    }

    private void DrawKneeling()
    {
        if (Visual.EstiloPersonagens.Codigo) { DrawKneelingCodigo(); return; }
        var p = _paint;
        float x = 0, y = 0, k = 1 - Lying;
        float top = y - 18 - k * 9;
        p.Rect(x - 7, y - 5, 6, 5, Pants); p.Rect(x + 1, y - 8, 4, 8, Pants);
        for (int r = 0; r < 14; r++) { float w = 12 + Mathf.Floor(r * 3f / 14) * 2; p.Rect(x - w / 2, top + r, w, 1, Robe); p.Rect(x - w / 2, top + r, 3, 1, Shade); }
        p.Rect(x - 6, top + 6, 12, 3, Sash);
        float hy = top - 11;
        p.Rect(x - 5, hy + 1, 10, 9, Skin); p.Rect(x - 5, hy, 10, 4, Hair); p.Rect(x - 2, hy - 3, 4, 3, Hair);
        p.Rect(x - 3, hy + 6, 1, 1, Outline); p.Rect(x + 2, hy + 6, 1, 1, Outline);
        p.Line(x + 5, top + 2, x + 11, y - 1, Robe, 3); p.Rect(x + 10, y - 2, 2, 2, Skin);
        p.Flush(this, Outline);
    }

    // ---- the equipment's look (T18): which drawing each layer uses. The numbers of the strike stay in the item's data.
    /// <summary>Art id of the thing in hand (<c>espada</c>, <c>faca_pedra</c>, <c>sabre_ferro</c>…; see <see cref="Elements.ArmaArts"/>); null = the drawing of <see cref="Equipped"/>.</summary>
    public string? WeaponArt { get; set; }

    /// <summary>Art id of the robe (see <see cref="Elements.RoupaArts"/>); the approved green tunic by default.</summary>
    public string Outfit { get; set; } = Elements.RoupaArts.Default;

    /// <summary>Art id of the hat (see <see cref="Elements.CapaceteArts"/>); null = bare head.</summary>
    public string? Hat { get; set; }

    /// <summary>The drawing of the thing in hand now (null with empty hands).</summary>
    public string? HeldArt => Equipped == Weapon.None ? null : WeaponArt != null && (Equipped is Weapon.Knife or Weapon.Sword && (Blade == null || HeldBlade != null) || Equipped is Weapon.Axe or Weapon.Pickaxe) ? WeaponArt : Equipped switch
    {
        Weapon.Knife => "faca_pedra", Weapon.Axe => "machado", Weapon.Pickaxe => "picareta", Weapon.Shovel => "pa", _ => "espada",
    };

    private readonly Elements.FighterPose _pose = new();

    /// <summary>Where the weapon hand and the tip were in the last frame drawn (figure pixels; the picture checks read them).</summary>
    public Vector2 HandPoint => _pose.Hand;
    /// <summary>The weapon's tip in the last frame drawn.</summary>
    public Vector2 TipPoint => _pose.Tip;

    /// <summary>
    /// The frame's pose for the layers: view, side, lean, the hands and the tip (from the action, the walk or the rest),
    /// the hem and the head's height. The weapon's <see cref="Elements.ArmaArt.Length"/> sets how far the tip is.
    /// </summary>
    private Elements.FighterPose Pose(Elements.ArmaArt? weapon) => Pose(weapon?.Length ?? 1f);

    /// <summary>The pose for a weapon whose tip is <paramref name="len"/> times the sword's reach (the "Código" style reads it from its layer).</summary>
    private Elements.FighterPose Pose(float len)
    {
        var f = _pose;
        float face = Facing.Angle(), fx = Mathf.Cos(face), fy = Mathf.Sin(face);
        f.View = Mathf.Abs(fy) > Mathf.Abs(fx) * 0.8f ? (fy > 0 ? Elements.FighterView.Down : Elements.FighterView.Up) : Elements.FighterView.Side;
        f.S = fx < 0 ? -1 : 1; f.Fx = fx; f.Fy = fy; f.Nx = -fy;
        f.Dashing = _act is { Kind: ActionKind.Step or ActionKind.Side or ActionKind.Dash };
        f.Moving = _moving; f.Time = _time;
        f.WalkCycle = _moving ? Mathf.Sin(_walk) : 0f;
        f.LeanX = f.Dashing ? Mathf.RoundToInt(fx * 2f) : 0;
        f.ShoulderY = -25;
        float x = 0, sy = f.ShoulderY, nx = f.Nx;
        int s = f.S, leanX = f.LeanX;
        bool side = f.View == Elements.FighterView.Side;
        if (_act is { Kind: ActionKind.Cut } cut)
        {
            // T18b: a narrow weapon (the spear) swings only across its own arc, so the drawn point stays where it hits
            float sweep = !cut.Wide && HeldBlade is { Arc: > 0 } nb ? Mathf.Min(75f, nb.Arc) : 75f;
            float k = Mathf.Clamp((cut.T - cut.Startup) / cut.Active, 0f, 1f), from = cut.N % 2 == 1 ? -sweep : sweep;
            float a = face + Mathf.DegToRad(from + (-from * 2f) * k);
            f.Hand = new Vector2(x + leanX + Mathf.Cos(a) * 11, sy + 4 + Mathf.Sin(a) * 8);
            f.Tip = f.Hand + new Vector2(Mathf.Cos(a) * 20, Mathf.Sin(a) * 14) * len;
        }
        else if (_act is { Kind: ActionKind.Thrust })
        {
            f.Hand = new Vector2(x + fx * 12, sy + 3 + fy * 8);
            f.Tip = f.Hand + new Vector2(fx * 22, fy * 15) * len;
        }
        else if (_act is { Kind: ActionKind.Parry })
        {
            // the blade raised across the body, in front: upright in profile, level from the front and the back (T08c)
            f.Hand = new Vector2(x + fx * 9, sy + 5 + fy * 3);
            f.Tip = f.Hand + new Vector2(nx * 14 + fx * 2, -12 * Mathf.Abs(fx) - 4 * Mathf.Abs(fy)) * len;
        }
        else if (_act is { Kind: ActionKind.Ki })
        {
            f.Hand = new Vector2(x - nx * 7 * s, sy + 9);
            f.Tip = f.Hand + new Vector2(fx * 6, 12) * len;
        }
        else if (f.Dashing)
        {
            f.Hand = new Vector2(x + leanX - fx * 6 + nx * 6 * (side ? -s : 1), sy + 8);
            f.Tip = f.Hand + new Vector2(-fx * 13, 8) * len;
        }
        else if (side)
        {
            float armSwing = f.WalkCycle * 2.5f;
            f.Hand = new Vector2(x + leanX - s * 1 + armSwing, sy + 9);
            f.Tip = f.Hand + new Vector2(s * 14, 7) * len;
        }
        else
        {
            float armSwing = f.WalkCycle * 1.5f;
            f.Hand = new Vector2(x + leanX + nx * 7 + fx * 3, sy + 9 + armSwing);
            f.Tip = f.Hand + new Vector2(fx * 14, 9 + fy * 4 + armSwing * 0.5f) * len;
        }
        f.Hem = _moving ? Mathf.RoundToInt(Mathf.Sin(_walk * 2)) : (f.Dashing ? -Mathf.RoundToInt(fx) : 0);
        int breath = _act == null && !_moving && Mathf.Sin(_time * 2.4f) > 0.55f ? 1 : 0;
        f.HeadY = -41 + breath;
        return f;
    }

    /// <summary>
    /// The swordsman in layers (T18), back to front: what the weapon shows on the body (scabbard), the arm behind, the
    /// legs, the robe (<see cref="Elements.RoupaArt"/>), the head with the hair (<see cref="Elements.CabecaArt"/>), the hat
    /// (<see cref="Elements.CapaceteArt"/>), then the arm in front with the weapon (<see cref="Elements.ArmaArt"/>). Seen
    /// from behind the arms go first, under the robe.
    /// </summary>
    private void DrawFighter()
    {
        if (Visual.EstiloPersonagens.Codigo) { DrawFighterCodigo(); return; }
        var p = _paint;
        var weapon = Elements.ArmaArts.GetAtual(HeldArt); // the lapidated tools keep the plain drawing here (their own look is the "Código" style's)
        var robe = Elements.RoupaArts.Get(Outfit);
        var hat = Elements.CapaceteArts.Get(Hat);
        var f = Pose(weapon);
        float x = 0, sy = f.ShoulderY, nx = f.Nx, fx = f.Fx, fy = f.Fy, walkCycle = f.WalkCycle;
        int s = f.S, leanX = f.LeanX;
        bool side = f.Profile, back = f.Back;

        if (_act is { Kind: ActionKind.Ki })
        {
            p.Rect(x + fx * 11 + nx * 3, sy + 3 + fy * 8, 3, 3, LearnGlow);
            p.Rect(x + fx * 12 + nx * 3, sy + 4 + fy * 8, 1, 1, Learn);
        }

        weapon?.OnBody(p, f);

        // the second arm (the free one): swings against the steps
        void BackArm()
        {
            if (side)
            {
                float backShX = x + leanX + s * 2f, backShY = sy + 2f;
                float oppSwing = -walkCycle * 5.5f;
                var hand = new Vector2(backShX + oppSwing + (_moving ? s * 1.5f : s * 2.5f), sy + 8.5f - Mathf.Abs(walkCycle) * 1.2f);
                robe.BackSleeve(p, f, new Vector2(backShX, backShY), hand);
                p.Rect(hand.X, hand.Y, 2, 2, SkinShade);
            }
            else
            {
                float oppShX = x + leanX - nx * 6, oppShY = sy + 2;
                float oppSwing = -walkCycle * 2.2f;
                var hand = new Vector2(oppShX - nx * 1f - fx * 1f, sy + 9f + oppSwing);
                robe.BackSleeve(p, f, new Vector2(oppShX, oppShY), hand);
                p.Rect(hand.X, hand.Y, 2, 2, Skin);
            }
        }

        void FrontArm()
        {
            Vector2 hand = f.Hand, tip = f.Tip;
            robe.FrontSleeve(p, f, new Vector2(x + leanX + (side ? -s * 1f : nx * 6), sy + 2), hand);

            // the Reforço de Ki: a blue glow around the blade while strikes are reinforced (and growing during the gesture)
            // T05b: the combat charges kept while a tool is in hand do not light it; the tool's own reinforcement does
            float glow = (ReinforceCharges > 0 && !ToolHeld) || StrikeReinforced || ToolReinforced ? 1f : _reinforcing ? ReinforceProgress : 0f;
            if (glow > 0 && weapon != null)
            {
                float pulse = 0.75f + 0.25f * Mathf.Sin(_time * 9f);
                Vector2 d = (tip - hand).Normalized();
                // soft light (no outline): a wide faint halo, a narrower brighter one, then sparks along the edge
                if (weapon.Curved)
                {
                    // a curved blade (T18): the halo follows the blade's back in two runs, meeting at the bend
                    Vector2 mid = weapon.Spine(f, 0.55f);
                    p.GlowLine(hand.X - d.X * 2, hand.Y - d.Y * 2, mid.X, mid.Y, new Color(ReinforceHalo, 0.22f * glow * pulse), 5);
                    p.GlowLine(mid.X, mid.Y, tip.X + d.X * 3, tip.Y + d.Y * 3, new Color(ReinforceHalo, 0.22f * glow * pulse), 5);
                    p.GlowLine(hand.X - d.X, hand.Y - d.Y, mid.X, mid.Y, new Color(ReinforceHalo, 0.45f * glow * pulse), 3);
                    p.GlowLine(mid.X, mid.Y, tip.X + d.X * 2, tip.Y + d.Y * 2, new Color(ReinforceHalo, 0.45f * glow * pulse), 3);
                }
                else
                {
                    p.GlowLine(hand.X - d.X * 2, hand.Y - d.Y * 2, tip.X + d.X * 3, tip.Y + d.Y * 3, new Color(ReinforceHalo, 0.22f * glow * pulse), 5);
                    p.GlowLine(hand.X - d.X, hand.Y - d.Y, tip.X + d.X * 2, tip.Y + d.Y * 2, new Color(ReinforceHalo, 0.45f * glow * pulse), 3);
                }
                Vector2 n = new(-d.Y, d.X);
                if (ToolReinforced)
                {
                    // T05b: the tool's head (the end of the haft) glows brighter: a round halo where the stone bites
                    float r = 3.5f + 0.8f * pulse;
                    for (int k = 0; k < 6; k++)
                    {
                        float a = k * Mathf.Pi / 3 + _time * 2f;
                        Vector2 q = tip + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r;
                        p.GlowLine(tip.X, tip.Y, q.X, q.Y, new Color(ReinforceHalo, 0.35f * glow * pulse), 3);
                    }
                    p.GlowLine(tip.X, tip.Y, tip.X, tip.Y, new Color(ReinforceLight, 0.9f * glow), 2);
                }
                for (int k = 0; k < 3; k++)
                {
                    float t = Mathf.PosMod(_time * 1.6f + k / 3f, 1f);
                    Vector2 sp = weapon.Spine(f, t) + n * (k % 2 == 0 ? 2 : -2);
                    p.GlowLine(sp.X, sp.Y, sp.X, sp.Y, new Color(ReinforceLight, glow * (1 - t * 0.6f)), 1);
                }
            }

            weapon?.InHand(p, f); // the drawings: src/Elements/Armas/ (sword, knife, sabre…) and src/Elements/Tools/ToolArt.cs
            p.Rect(hand.X, hand.Y, 2, 2, Skin);
        }

        if (side || back) BackArm();
        if (back) FrontArm();

        float stride = walkCycle;
        int legSpread = f.Dashing ? 2 : 0;
        int legShift = side ? Mathf.RoundToInt(stride * 2f) : 0;
        void Boot(int left, float lift)
        {
            int top = -8 - Mathf.RoundToInt(lift * 2);
            p.Rect(left, top, 4, 7, Pants);
            p.Rect(left, top + 3, 4, 1, Shade);
            p.Rect(left - 1, top + 6, 6, 2, Boots);
            p.Rect(left + 1, top + 6, 2, 1, GoldDeep);
        }
        if (side)
        {
            Boot(-4 - legSpread - legShift, Mathf.Max(0, stride));
            Boot(-2 + legSpread + legShift, Mathf.Max(0, -stride));
        }
        else
        {
            Boot(-6 - legSpread, Mathf.Max(0, stride));
            Boot(2 + legSpread, Mathf.Max(0, -stride));
        }

        robe.Body(p, f);                                   // src/Elements/Roupas/
        Elements.CabecaArt.Draw(p, f, hat?.HairCover ?? 0); // src/Elements/Corpo/CabecaArt.cs
        hat?.Draw(p, f);                                   // src/Elements/Capacetes/

        if (!back)
        {
            if (!side) BackArm();
            FrontArm();
        }
        p.Flush(this, Outline);
    }
}
