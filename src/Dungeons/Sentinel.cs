using System;
using Godot;
using SpiritOfMurin.Characters;
using SpiritOfMurin.Creatures;
using SpiritOfMurin.Elements;
using SpiritOfMurin.Game;

namespace SpiritOfMurin.Dungeons;

/// <summary>
/// T12 — the Estátua da Mestra in the dungeon, driven by <see cref="SentinelBrain"/> from <c>masmorra.json → sentinel</c>,
/// drawn by <see cref="SentinelaArt"/>. She joins the game's focus, blade, parry (from the front, during her strike), near
/// bar and assist mode (the strike's arc during the warning, with the same area the damage uses; the jade ring of the
/// opening). Fallen, she stays fallen (<c>PlaceState.Dead["sentinela"]</c>).
/// </summary>
public partial class Sentinel : CharacterBody2D, IHittable, IGuarded
{
    /// <summary>The numbers.</summary>
    public SentinelDef Def { get; set; } = new();
    /// <summary>The swordsman.</summary>
    public Player? Target { get; set; }
    /// <summary>Her plinth (world px).</summary>
    public Vector2 HomeAt { get; set; }
    /// <summary>True when she fell before (saved).</summary>
    public bool Fallen { get; set; }
    /// <summary>Raised when her strike reaches the swordsman.</summary>
    public event Action<Sentinel>? HitPlayer;
    /// <summary>Raised when her strike was parried.</summary>
    public event Action<Sentinel>? WasParried;
    /// <summary>Raised when she wakes.</summary>
    public event Action<Sentinel>? Woke;

    /// <summary>The behaviour.</summary>
    public SentinelBrain Brain { get; private set; } = null!;
    private float _t, _flash, _walk;

    /// <inheritdoc />
    public string CreatureId { get; set; } = "";
    /// <inheritdoc />
    public float BodyRadius => Def.BodyRadius;
    /// <inheritdoc />
    public bool CanBeHit => Brain != null && Brain.State != SentinelState.Fallen;
    /// <inheritdoc />
    public string Kind => "sentinela";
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
    /// <inheritdoc />
    public bool Guarding => false;
    /// <inheritdoc />
    public bool Threatening => Brain.Threatening;
    /// <inheritdoc />
    public bool BreakGuard(float seconds) => false;
    /// <inheritdoc />
    public HitResult ReceiveHitThrough(float damage) => ReceiveHit(damage);

    /// <inheritdoc />
    public override void _Ready()
    {
        CollisionLayer = 4; CollisionMask = 1;
        AddChild(new CollisionShape2D { Shape = new CircleShape2D { Radius = Mathf.Max(4, Def.BodyRadius * 0.7f) } });
        Brain = new SentinelBrain(Def, HomeAt) { Position = GlobalPosition };
        if (Fallen) { Brain.SetFallen(); CollisionLayer = 0; }
        else AddToGroup("creatures");
    }

    /// <inheritdoc />
    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;
        _t += dt; _flash = Mathf.Max(0, _flash - dt);
        if (Target == null || Brain.State == SentinelState.Fallen) { this.RedrawIfOnScreen(); return; }
        var before = Brain.State;
        Brain.Position = GlobalPosition;
        var step = Brain.Tick(dt, Target.GlobalPosition, 5);
        if (before == SentinelState.Still && Brain.State == SentinelState.Wake) Woke?.Invoke(this);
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
        var r = Brain.TakeHit(damage);
        if (r == HitResult.Damaged) _flash = 0.2f;
        if (r == HitResult.Killed)
        {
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
        // the strike's arc during the warning and the strike: the same area the damage uses (assist: full, short or off)
        if (st is SentinelState.Warn or SentinelState.Strike && Assist.Strip < 2)
        {
            float r = Def.Reach * (Assist.Strip == 1 ? 0.6f : 1) * (st == SentinelState.Strike ? 1 : 0.4f + 0.6f * Brain.Progress);
            Assist.Sector(this, Vector2.Zero, face, Brain.HalfArc, r, new Color(Assist.ThreatC, st == SentinelState.Strike ? 0.4f : 0.15f + 0.2f * Brain.Progress));
            if (Assist.Areas) Assist.SectorEdge(this, Vector2.Zero, face, Brain.HalfArc, Def.Reach, new Color(Assist.ThreatC, 0.8f), 1, 4);
        }
        SentinelaArt.Draw(this, new SentinelaPose
        {
            Fase = st switch
            {
                SentinelState.Still => 0, SentinelState.Wake => 1, SentinelState.Approach or SentinelState.Return => 2, SentinelState.Warn => 3,
                SentinelState.Strike => 4, SentinelState.Recover => 5, _ => 6,
            },
            Progresso = Brain.Progress, Face = st == SentinelState.Still ? Mathf.Pi / 2 : face, T = _t, Passo = _walk, Flash = _flash > 0,
        });
        if (st == SentinelState.Warn) AmeacaArt.Draw(this, new Vector2(0, -48), Brain.Progress);
        if (st == SentinelState.Recover && Assist.Areas) DrawArc(Vector2.Zero, Def.BodyRadius + 5, 0, Mathf.Tau, 22, new Color(Assist.OpenC, 0.75f * (1 - Brain.Progress)), 1);
    }
}
