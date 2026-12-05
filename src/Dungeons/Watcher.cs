using System;
using System.Linq;
using Godot;
using SpiritOfMurin.Characters;
using SpiritOfMurin.Creatures;
using SpiritOfMurin.Elements;
using SpiritOfMurin.Game;

namespace SpiritOfMurin.Dungeons;

/// <summary>
/// T12b — one of the two watchers of the Masmorra do Sulco (the Vigia do Sol, the Vigia da Lua), driven by a
/// <see cref="SentinelBrain"/> with its own numbers (<c>masmorra_do_sulco.json → watchers.sol / lua</c>) and drawn by
/// <see cref="VigiaArt"/>. Only the <see cref="Lit"/> one acts: it walks, warns, strikes in an arc and opens its guard after
/// the strike; outside that opening it turns blows aside with sparks (<see cref="HitResult.Deflected"/>). The dark one stands
/// recharging and takes every blow in full: it is the opening. <see cref="WatcherPair"/> decides whose turn it is. Fallen,
/// it stays fallen (<c>PlaceState.Dead</c> "vigia_sol" / "vigia_lua").
/// </summary>
public partial class Watcher : CharacterBody2D, IHittable, IGuarded
{
    /// <summary>The numbers.</summary>
    public SentinelDef Def { get; set; } = new();
    /// <summary>0 Sol, 1 Lua.</summary>
    public int Index { get; set; }
    /// <summary>The id in the place's memory ("vigia_sol").</summary>
    public string Key { get; set; } = "";
    /// <summary>The swordsman.</summary>
    public Player? Target { get; set; }
    /// <summary>Its plinth (world px).</summary>
    public Vector2 HomeAt { get; set; }
    /// <summary>True when it fell before (saved).</summary>
    public bool Fallen { get; set; }
    /// <summary>True while it is its turn.</summary>
    public bool Lit { get; private set; }
    /// <summary>The dark one's recharge ring (0 → 1), set by the pair.</summary>
    public float Recharge { get; set; }
    /// <summary>Raised when its strike reaches the swordsman.</summary>
    public event Action<Watcher>? HitPlayer;
    /// <summary>Raised when its strike was parried.</summary>
    public event Action<Watcher>? WasParried;
    /// <summary>Raised when it turned a blow aside (lit, outside its opening).</summary>
    public event Action<Watcher>? Deflected;

    /// <summary>The behaviour.</summary>
    public SentinelBrain Brain { get; private set; } = null!;
    private float _t, _flash, _walk, _sparks;

    /// <inheritdoc />
    public string CreatureId { get; set; } = "";
    /// <inheritdoc />
    public float BodyRadius => Def.BodyRadius;
    /// <inheritdoc />
    public bool CanBeHit => Brain != null && Brain.State != SentinelState.Fallen;
    /// <inheritdoc />
    public string Kind => "vigia";
    /// <inheritdoc />
    public int Level => Def.Level;
    /// <inheritdoc />
    public int HealthLeft => Mathf.CeilToInt(Brain.Health - 0.001f);
    /// <inheritdoc />
    public int HealthMax => Mathf.CeilToInt(Def.Health);
    /// <inheritdoc />
    public float HealthExact => Mathf.Max(0, Brain.Health);
    /// <inheritdoc />
    public event Action<IHittable, Vector2>? Died;
    /// <summary>True while blows glance off (lit and not in its opening).</summary>
    public bool Guarding => Lit && Brain.State != SentinelState.Recover && Brain.State != SentinelState.Fallen;
    /// <inheritdoc />
    public bool Threatening => Lit && Brain.Threatening;
    /// <inheritdoc />
    public bool BreakGuard(float seconds) => false;
    /// <inheritdoc />
    public HitResult ReceiveHitThrough(float damage) => ReceiveHit(damage);
    /// <summary>True once fallen.</summary>
    public bool Down => Brain != null && Brain.State == SentinelState.Fallen;

    /// <inheritdoc />
    public override void _Ready()
    {
        CollisionLayer = 4; CollisionMask = 1;
        AddChild(new CollisionShape2D { Shape = new CircleShape2D { Radius = Mathf.Max(4, Def.BodyRadius * 0.7f) } });
        Brain = new SentinelBrain(Def, HomeAt) { Position = GlobalPosition };
        if (Fallen) { Brain.SetFallen(); CollisionLayer = 0; }
        else AddToGroup("creatures");
    }

    /// <summary>Its turn begins (it wakes) or ends (it goes dark where it stands).</summary>
    public void SetLit(bool lit)
    {
        if (Down || lit == Lit) return;
        Lit = lit;
        if (lit) Brain.Rouse(); else Brain.Rest();
    }

    /// <inheritdoc />
    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;
        _t += dt; _flash = Mathf.Max(0, _flash - dt); _sparks = Mathf.Max(0, _sparks - dt * 2.5f);
        if (Target == null || Down || !Lit) { this.RedrawIfOnScreen(); return; }
        Brain.Position = GlobalPosition;
        var step = Brain.Tick(dt, Target.GlobalPosition, 5);
        Velocity = step.Velocity;
        if (Velocity != Vector2.Zero) { MoveAndSlide(); _walk += dt * 5; }
        Brain.Position = GlobalPosition;
        if (step.HitPlayer)
        {
            if (Target.TryParry(GlobalPosition)) { Brain.Parried(); WasParried?.Invoke(this); }
            else if (Def.Damage > 0 && Target.TakeDamage(Def.Damage, GlobalPosition)) HitPlayer?.Invoke(this);
        }
        QueueRedraw();
    }

    /// <inheritdoc />
    public HitResult ReceiveHit(float damage)
    {
        if (Down) return HitResult.None;
        if (Guarding) { _sparks = 1; Deflected?.Invoke(this); return HitResult.Deflected; }
        var r = Brain.TakeHit(damage, wake: false);
        if (r == HitResult.Damaged) _flash = 0.2f;
        if (r == HitResult.Killed)
        {
            Lit = false;
            CollisionLayer = 0;
            RemoveFromGroup("creatures");
            Died?.Invoke(this, GlobalPosition);
        }
        return r;
    }

    /// <inheritdoc />
    public override void _Draw()
    {
        if (Brain == null) return;
        var st = Brain.State;
        float face = Brain.Facing.Angle();
        if (Lit && st is SentinelState.Warn or SentinelState.Strike && Assist.Strip < 2)
        {
            float r = Def.Reach * (Assist.Strip == 1 ? 0.6f : 1) * (st == SentinelState.Strike ? 1 : 0.4f + 0.6f * Brain.Progress);
            Assist.Sector(this, Vector2.Zero, face, Brain.HalfArc, r, new Color(Assist.ThreatC, st == SentinelState.Strike ? 0.4f : 0.15f + 0.2f * Brain.Progress));
            if (Assist.Areas) Assist.SectorEdge(this, Vector2.Zero, face, Brain.HalfArc, Def.Reach, new Color(Assist.ThreatC, 0.8f), 1, 4);
        }
        int fase = Down ? 5 : !Lit ? 4 : st switch
        {
            SentinelState.Wake => 6, SentinelState.Warn => 1, SentinelState.Strike => 2, SentinelState.Recover => 3, _ => 0,
        };
        VigiaArt.Draw(this, new VigiaPose
        {
            Tipo = Index, Fase = fase, Progresso = fase == 4 ? Recharge : Brain.Progress, Face = Lit ? face : Mathf.Pi / 2, T = _t, Passo = _walk,
            Flash = _flash > 0, Faiscas = _sparks, Brilho = new Color(Def.Glow),
        });
        if (Lit && st == SentinelState.Warn) AmeacaArt.Draw(this, new Vector2(0, -44), Brain.Progress);
        if (!Assist.Areas || Down) return;
        if (Lit && st == SentinelState.Recover) DrawArc(Vector2.Zero, Def.BodyRadius + 6, 0, Mathf.Tau, 22, new Color(Assist.OpenC, 0.75f * (1 - Brain.Progress)), 1);
        if (!Lit) Assist.Arc(this, Vector2.Zero, 0, Mathf.Pi, Def.BodyRadius + 8, new Color(Assist.OpenC, 0.7f), 1, 2);
    }
}

/// <summary>
/// T12b — the watchers' turns: only one is lit at a time; after <c>strikes_per_turn</c> strikes (and its last opening) a light
/// runs along the frieze from the dark one to the lit one for <c>swap_warn</c> seconds (the swap's warning), then they swap.
/// When one falls the other stays lit for good, opening its guard only after its strike, like the Estátua da Mestra. When both
/// fall, <see cref="BothFallen"/> is raised (the stone gate lowers). Draws the plinths and the frieze (floor level).
/// </summary>
public partial class WatcherPair : Node2D
{
    /// <summary>The two watchers (0 Sol, 1 Lua).</summary>
    public Watcher[] Pair { get; set; } = Array.Empty<Watcher>();
    /// <summary>The numbers.</summary>
    public WatchersDef Def { get; set; } = new();
    /// <summary>The plinths (local to the dungeon).</summary>
    public Vector2 A { get; set; }
    /// <summary>The second plinth.</summary>
    public Vector2 B { get; set; }
    /// <summary>Raised once when the second one falls.</summary>
    public event Action? BothFallen;
    /// <summary>Raised when the swap's warning starts (the sound).</summary>
    public event Action? SwapWarned;

    private int _lit, _startStrikes;
    private float _swap = -1;
    private bool _told;

    /// <summary>Which one is lit (−1 when both fell).</summary>
    public int LitIndex => Pair.Length == 2 && !Pair[_lit].Down ? _lit : Pair.Length == 2 && !Pair[1 - _lit].Down ? 1 - _lit : -1;

    /// <inheritdoc />
    public override void _Ready()
    {
        if (Pair.Length != 2) return;
        _lit = Pair[0].Fallen ? 1 : 0;
        foreach (var w in Pair) w.Died += (_, _) => OnDied();
        CallDeferred(MethodName.Start);
    }

    private void Start()
    {
        if (Pair.Length != 2 || Pair[_lit].Down) return;
        Pair[_lit].SetLit(true);
        _startStrikes = Pair[_lit].Brain.Strikes;
        _told = Pair.All(w => w.Down);
    }

    private void OnDied()
    {
        _swap = -1;
        int alive = LitIndex;
        if (alive < 0) { if (!_told) { _told = true; BothFallen?.Invoke(); } QueueRedraw(); return; }
        _lit = alive;
        Pair[_lit].SetLit(true);
        _startStrikes = Pair[_lit].Brain.Strikes;
        QueueRedraw();
    }

    /// <inheritdoc />
    public override void _PhysicsProcess(double delta)
    {
        if (Pair.Length != 2) return;
        float dt = (float)delta;
        var lit = Pair[_lit]; var dark = Pair[1 - _lit];
        if (lit.Down || dark.Down) { QueueRedraw(); return; }
        int done = lit.Brain.Strikes - _startStrikes;
        int per = Math.Max(1, Def.StrikesPerTurn);
        dark.Recharge = _swap >= 0 ? 1 : Mathf.Clamp(done / (float)per, 0, 1);
        if (_swap < 0)
        {
            bool resting = lit.Brain.State is not (SentinelState.Warn or SentinelState.Strike or SentinelState.Recover);
            if (done >= per && resting) { _swap = 0; SwapWarned?.Invoke(); }
        }
        else
        {
            _swap += dt / Mathf.Max(0.05f, Def.SwapWarn);
            if (_swap >= 1)
            {
                _swap = -1;
                lit.SetLit(false);
                _lit = 1 - _lit;
                Pair[_lit].SetLit(true);
                _startStrikes = Pair[_lit].Brain.Strikes;
            }
        }
        QueueRedraw();
    }

    /// <inheritdoc />
    public override void _Draw()
    {
        if (Pair.Length != 2) return;
        VigiaArt.Friso(this, A, B, new[] { !Pair[0].Down, !Pair[1].Down }, 1 - _lit, Mathf.Max(0, _swap), new[] { new Color(Pair[0].Def.Glow), new Color(Pair[1].Def.Glow) });
    }
}
