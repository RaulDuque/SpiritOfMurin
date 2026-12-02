using System;
using Godot;
using SpiritOfMurin.Caves;
using SpiritOfMurin.Characters;
using SpiritOfMurin.Elements;
using SpiritOfMurin.Game;

namespace SpiritOfMurin.Creatures;

/// <summary>
/// T11 — a creature of the caves (badger, spider, bear, cave wolf, bats), driven by <see cref="CaveBrain"/> from its
/// numbers in <c>caverna.json</c>, drawn by its <see cref="CaveFaunaArt"/>. It joins the game's focus, damage, parry (from
/// the front, during its attack), combat assist (the threat strip during the warning, the jade ring of the opening) and the
/// life bar. During the warning its eyes shine and a small light shows its body and the way it will go.
/// </summary>
public partial class CaveCreature : CharacterBody2D, IHittable, IGuarded
{
    /// <summary>Species id ("texugo").</summary>
    public string Species { get; set; } = "";
    /// <summary>Its numbers.</summary>
    public CaveSpeciesDef Def { get; set; } = new();
    /// <summary>The swordsman.</summary>
    public Player? Target { get; set; }
    /// <summary>Its home (where it rests).</summary>
    public Vector2 HomeAt { get; set; }
    /// <summary>True when the swordsman makes noise (running, striking, mining) — the bats fly off.</summary>
    public Func<bool>? Noise { get; set; }
    /// <summary>The cave's light numbers (the warning's glow).</summary>
    public CaveLightDef Light { get; set; } = new();
    /// <summary>Raised when its attack reaches the swordsman (not parried).</summary>
    public event Action<CaveCreature>? HitPlayer;
    /// <summary>Raised when a bite that hurt healed this creature (the bat, 2026-12-02): the Vida regained.</summary>
    public event Action<CaveCreature, float>? Healed;
    /// <summary>Raised when a bite that hurt came from this creature at full Vida and should make the swordsman bleed.</summary>
    public event Action<CaveCreature>? Bled;
    /// <summary>Raised when its attack was parried.</summary>
    public event Action<CaveCreature>? WasParried;

    /// <summary>The behaviour.</summary>
    public CaveBrain Brain { get; private set; } = null!;

    /// <summary>
    /// T19: the smoke of the lit campfires (set by the region): given the bat's and its target's positions, the fire whose
    /// smoke reaches them, or null. A bat with smoke on it flies away from the fire instead of attacking.
    /// </summary>
    public static Func<Vector2, Vector2, Vector2?>? Smoke { get; set; }

    /// <summary>T19: how fast (px/s) a bat leaves the smoke (<c>acampamento.json → caves.flee_speed</c>).</summary>
    public static float SmokeFleeSpeed { get; set; } = 70;

    private float _t, _flash;
    private PointLight2D? _glow;

    /// <inheritdoc />
    public string CreatureId { get; set; } = "";
    /// <inheritdoc />
    public float BodyRadius => Def.BodyRadius;
    /// <inheritdoc />
    public bool CanBeHit => Brain != null && Brain.Health > 0;
    /// <inheritdoc />
    public string Kind => "cave_" + Species;
    /// <inheritdoc />
    public int Level { get; set; } = 1;
    /// <inheritdoc />
    public int HealthLeft => Mathf.CeilToInt(Brain.Health - 0.001f);
    /// <inheritdoc />
    public int HealthMax => Mathf.CeilToInt(Brain.HealthMax);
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

    /// <summary>The focus line's name.</summary>
    public string DisplayName => Def.Name;
    /// <summary>True for the bats (they fly).</summary>
    public bool Flies => Def.Attack == "revoada";

    /// <inheritdoc />
    public override void _Ready()
    {
        CollisionLayer = 4; CollisionMask = 1;
        AddChild(new CollisionShape2D { Shape = new CircleShape2D { Radius = Mathf.Max(3, Def.BodyRadius * 0.6f) } });
        if (Flies) CollisionMask = 0; // the bats fly over the floor's walls' feet
        AddToGroup("creatures"); AddToGroup("cavecreatures");
        Brain = new CaveBrain(Def, HomeAt, Def.Health + Def.HealthPerLevel * Mathf.Max(0, Level - Def.LevelMin), (float)(GD.Hash(CreatureId) % 1000) / 100f) { Position = GlobalPosition };
        _t = (GD.Hash(CreatureId) % 100) / 37f;
        _glow = SpiritOfMurin.Plains.SoftLight.Make(Light.WarnGlowRadius, new Color("#ffd9a0"));
        _glow.Position = new Vector2(0, -6);
        AddChild(_glow);
    }

    /// <inheritdoc />
    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;
        _t += dt; _flash = Mathf.Max(0, _flash - dt);
        if (Brain.Health <= 0 || Target == null) return;
        // T19: a lit campfire's smoke: a bat near it, or hunting someone beside it, keeps away from the fire
        if (Flies && Smoke?.Invoke(GlobalPosition, Target.GlobalPosition) is { } fire)
        {
            Vector2 away = GlobalPosition - fire;
            Velocity = (away.LengthSquared() > 0.01f ? away.Normalized() : Vector2.Up) * SmokeFleeSpeed;
            MoveAndSlide();
            Brain.Position = GlobalPosition;
            if (_glow != null) _glow.Energy = 0;
            this.RedrawIfOnScreen();
            return;
        }
        bool sneak = InputMap.HasAction("sneak") && Input.IsActionPressed("sneak");
        Brain.Position = GlobalPosition;
        var step = Brain.Tick(dt, Target.GlobalPosition, sneak, Noise?.Invoke() ?? false);
        Velocity = step.Velocity;
        if (Brain.State == CaveState.Attack && !Flies)
        {
            if (MoveAndCollide(Velocity * dt) != null) Brain.Blocked(); // the dash met the rock: off balance
        }
        else MoveAndSlide();
        Brain.Position = GlobalPosition;
        if (step.HitPlayer)
        {
            if (Target.TryParry(GlobalPosition)) { Brain.Parried(); WasParried?.Invoke(this); }
            else
            {
                // 2026-12-02 (the bat): the Vida is read before the contact; only a bite that really hurt counts
                float before = Brain.Health;
                bool full = before >= Brain.HealthMax - 0.001f;
                if (Def.Damage > 0 && Target.TakeDamage(Def.Damage, GlobalPosition - Brain.AttackDir * 10))
                {
                    HitPlayer?.Invoke(this);
                    if (Def.HealOnBite > 0 && !full) { float got = Brain.Heal(Def.HealOnBite); if (got > 0) { _flash = 0.15f; Healed?.Invoke(this, got); } }
                    else if (Def.BleedWhenFull && full) Bled?.Invoke(this);
                }
            }
        }
        if (_glow != null) _glow.Energy = Brain.State switch { CaveState.Warn => Light.WarnGlowEnergy * (0.4f + 0.6f * Brain.WarnProgress), CaveState.Attack => Light.WarnGlowEnergy, _ => 0 };
        this.RedrawIfOnScreen();
    }

    /// <inheritdoc />
    public HitResult ReceiveHit(float damage)
    {
        var r = Brain.TakeHit(damage);
        if (r == HitResult.Damaged) _flash = 0.25f;
        if (r == HitResult.Killed) Died?.Invoke(this, GlobalPosition);
        return r;
    }

    /// <summary>The drawing's pose now.</summary>
    public CaveFaunaPose Pose()
    {
        var st = Brain.State;
        var fase = st switch
        {
            CaveState.Rest => CaveFase.Repouso, CaveState.Alert or CaveState.Return => CaveFase.Percepcao, CaveState.Warn => CaveFase.Aviso,
            CaveState.Attack => CaveFase.Ataque, CaveState.Recover => CaveFase.Recuperacao, _ => CaveFase.Ataque, // the bats' flight
        };
        var face = st is CaveState.Warn or CaveState.Attack ? Brain.AttackDir : Brain.Facing;
        int lado = face.X < 0 ? -1 : 1;
        if (st == CaveState.Recover && Def.Attack != "bote") lado = -lado; // the dash skids on: it stands turned away
        return new CaveFaunaPose
        {
            Fase = fase, Lado = lado, T = _t, Flash = _flash > 0 ? 0.7f : 0, Andando = Velocity.LengthSquared() > 16 && st is CaveState.Alert or CaveState.Return,
            Progresso = st == CaveState.Warn ? Brain.WarnProgress : st == CaveState.Recover ? Brain.RecoverProgress : 0,
            Altura = Flies ? MorcegoArt.Teto : 0,
        };
    }

    /// <inheritdoc />
    public override void _Draw()
    {
        if (Brain == null) return;
        var st = Brain.State;
        // the threat strip (the T07 vocabulary): where the attack goes, growing through the warning (assist: full, short or off)
        if (st == CaveState.Warn && Assist.Strip < 2 && Def.Damage > 0)
        {
            float len = Def.AttackDistance * (Assist.Strip == 1 ? 0.5f : 1) * (0.35f + 0.65f * Brain.WarnProgress);
            DrawColoredPolygon(Assist.Corridor(Vector2.Zero, Brain.AttackDir, len, Def.BodyRadius), new Color(Assist.ThreatC, 0.22f + 0.18f * Brain.WarnProgress));
        }
        CaveFaunaArts.Get(Def.Art).Draw(this, Pose());
        if (st == CaveState.Warn && Def.Damage > 0) AmeacaArt.Draw(this, new Vector2(0, -BodyHeight - 4), Brain.WarnProgress);
        // the opening: a jade ring at its feet (combat assist on)
        if (st == CaveState.Recover && Assist.Areas) DrawArc(Vector2.Zero, Def.BodyRadius + 4, 0, Mathf.Tau, 20, new Color(Assist.OpenC, 0.75f * (1 - Brain.RecoverProgress)), 1);
    }

    /// <summary>How tall the drawing is (px), for the "!" above it.</summary>
    public float BodyHeight => Def.Art switch { "urso" => 20, "lobo_caverna" => 11, "texugo" => 9, "aranha" => 9, _ => MorcegoArt.Teto + 6 };
}
