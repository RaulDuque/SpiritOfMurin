using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using SpiritOfMurin.Characters;
using SpiritOfMurin.Elements;
using SpiritOfMurin.Plains;

namespace SpiritOfMurin.Creatures;

/// <summary>
/// The Falcão-de-Vento of a hunting territory (T08g): circles high by day with its shadow crisp on the ground, screeches
/// (the red !) and dives at a rabbit out of its burrow, an unguarded fawn or you in the open; takes the prey or strikes you
/// once; stays on the ground with its wings open (the opening: the blade and the Ki shot reach it) and climbs back. Leaves
/// claw marks and fallen feathers where it struck. Behaviour in <see cref="HawkBrain"/>; drawing in
/// <c>src/Elements/Fauna/FalcaoArt.cs</c>; numbers in <c>assets/data/plains/plains_falcao.json</c>. The node's position is
/// its shadow's (the ground point); the bird is drawn <see cref="HawkBrain.Altitude"/> above it, over everything.
/// </summary>
public partial class Hawk : Node2D, IHittable, IDirectionalHit, IGuarded
{
    /// <summary>Its territory's centre (world).</summary>
    public Vector2 HomeAt { get; set; }
    /// <summary>The world (rabbits, fawns, trees, the hour).</summary>
    public PlainsWorld World { get; set; } = null!;
    /// <summary>The player.</summary>
    public Player? Target { get; set; }
    /// <summary>True for the Falcão Asas-de-Nuvem.</summary>
    public bool Rare { get; set; }
    /// <summary>The test map's: always day.</summary>
    public bool AlwaysDay { get; set; }
    /// <summary>The behaviour.</summary>
    public HawkBrain Brain { get; private set; } = null!;
    /// <summary>Raised when its talons reach the player.</summary>
    public event Action<Hawk>? StruckPlayer;
    /// <summary>Raised when it takes a prey (the prey's kind).</summary>
    public event Action<Hawk, string>? TookPrey;

    private float _t, _flash;
    private int _marks;
    private readonly List<HawkPrey> _prey = new();
    private Shadow _shadow = null!;

    /// <inheritdoc />
    public string CreatureId { get; set; } = "";
    /// <inheritdoc />
    public float BodyRadius => HawkSettings.Current.BodyRadius;
    /// <inheritdoc />
    public bool CanBeHit => Brain.Low && Visible;
    /// <inheritdoc />
    public string Kind => "hawk";
    /// <inheritdoc />
    public int Level { get; set; } = 4;
    /// <inheritdoc />
    public int HealthLeft => Mathf.CeilToInt(Mathf.Max(0, Brain.Health) - 0.001f);
    /// <inheritdoc />
    public int HealthMax => Mathf.CeilToInt(HawkSettings.Current.Health);
    /// <inheritdoc />
    public float HealthExact => Mathf.Max(0, Brain.Health);
    /// <inheritdoc />
    public event Action<IHittable, Vector2>? Died;
    /// <inheritdoc />
    public bool Guarding => false;
    /// <inheritdoc />
    public bool Threatening => Brain.State is HawkState.Dive or HawkState.Ground;
    /// <inheritdoc />
    public bool BreakGuard(float seconds) => false;
    /// <inheritdoc />
    public HitResult ReceiveHitThrough(float damage) => ReceiveHit(damage);

    /// <summary>The name in the focus line.</summary>
    public string DisplayName => Rare ? "Falcão Asas-de-Nuvem" : "Falcão-de-Vento";

    /// <summary>Its shadow on the ground (drawn under the animals; the bird is drawn over everything).</summary>
    private sealed partial class Shadow : Node2D
    {
        public Hawk Owner_ = null!;
        public override void _Draw() { if (Owner_.Visible) FalcaoArt.Sombra(this, Owner_.Pose()); }
    }

    /// <inheritdoc />
    public override void _Ready()
    {
        float a = FaunaRoll.Roll01(World.Gen.Seed, CreatureId, 82) * Mathf.Tau;
        Brain = new HawkBrain(HawkSettings.Current, HomeAt, a);
        _shadow = new Shadow { Owner_ = this, ZAsRelative = false, ZIndex = -4, Name = "Sombra" };
        AddChild(_shadow);
        AddToGroup("creatures"); AddToGroup("hawks");
        GlobalPosition = HomeAt + Vector2.Right.Rotated(a) * HawkSettings.Current.CircleRadius;
    }

    /// <summary>True when the rabbit's burrow is one of the start's guaranteed ones (spared, like the fox's).</summary>
    private bool Spared(Rabbit r)
    {
        if (!HawkSettings.Current.SpareStartRabbits) return false;
        var tile = World.Gen.TileOfPixel(r.BurrowAt);
        return World.Gen.IsForced(tile) && tile != World.Gen.FoxBurrowTile;
    }

    // what it may dive at now: rabbits out of their burrows, fawns, you in the open
    private void GatherPrey()
    {
        _prey.Clear();
        var s = HawkSettings.Current;
        float reach = s.TerritoryRadius + 40;
        foreach (var n in GetTree().Cached("creatures"))
        {
            if (n is Rabbit r && IsInstanceValid(r) && r.Brain.Visible && r.Brain.State != RabbitState.Dead && r.GlobalPosition.DistanceTo(HomeAt) <= reach && !Spared(r))
                _prey.Add(new HawkPrey(r.CreatureId, r.GlobalPosition, "rabbit"));
            else if (n is Deer { Role: DeerRole.Fawn } f && IsInstanceValid(f) && f.CanBeHit && f.GlobalPosition.DistanceTo(HomeAt) <= reach)
                _prey.Add(new HawkPrey(f.CreatureId, f.GlobalPosition, "fawn"));
        }
        if (Target != null && s.TargetsPlayer && Target.Health > 0 && Target.GlobalPosition.DistanceTo(HomeAt) <= reach && InOpen(Target.GlobalPosition))
            _prey.Add(new HawkPrey("", Target.GlobalPosition, "player"));
    }

    // no standing tree close by: the hawk sees you
    private bool InOpen(Vector2 p)
    {
        float r = HawkSettings.Current.PlayerOpenRadius;
        foreach (var n in GetTree().Cached("elements"))
            if (n is WorldElement { Def.Family: "arvore", State: ElementState.Standing } e && e.Foot.DistanceSquaredTo(p) < r * r) return false; // P3: Foot (kept in C#), not GlobalPosition (an engine call per tree)
        return true;
    }

    /// <inheritdoc />
    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;
        _t += dt; _flash = Mathf.Max(0, _flash - dt);
        if (Brain.State == HawkState.Dead) return;
        float hour = AlwaysDay ? 12 : World.Hour?.Invoke() ?? -1;
        GatherPrey();
        bool canHit = Target != null && Target.Health > 0 && !Target.Invulnerable;
        var step = Brain.Update(dt, GlobalPosition, hour, _prey, canHit);
        GlobalPosition += step.Velocity * dt;
        var direction = Brain.State == HawkState.Soar && step.Velocity.LengthSquared() > 1
            ? step.Velocity.Normalized() : Brain.Facing.Normalized();
        float turn = 0;
        if (direction != Vector2.Zero)
        {
            if (_heading == Vector2.Zero || Brain.State == HawkState.Dive) _heading = direction;
            float arc = _heading.AngleTo(direction);
            float rate = Brain.State == HawkState.Spot ? 10 : 5;
            _heading = _heading.Rotated(Mathf.Clamp(arc,-rate*dt,rate*dt));
            turn = Mathf.Clamp(arc*3,-1,1);
            if (Mathf.Abs(_heading.X) > .04f) _side = _heading.X < 0 ? -1 : 1;
        }
        _bank = Mathf.Lerp(_bank,turn,Mathf.Min(1,dt*6));
        Visible = Brain.State != HawkState.Roost;
        ZIndex = Brain.Altitude > 4 ? 20 : 0; // in the air it passes over everything; the shadow stays on the ground
        if (step.Caught is { } id) Take(id);
        if (step.HitPlayer && Target != null)
        {
            var s = HawkSettings.Current;
            var def = World.Progression != null && World.Progression.Creatures.TryGetValue("hawk", out var d) ? d : null;
            float dmg = s.DiveDamage + (def == null ? 0 : Mathf.Floor(def.DamagePerLevel * Mathf.Max(0, Level - def.MinLevel)));
            if (Target.TakeDamage(dmg, GlobalPosition - Brain.Facing * 10)) StruckPlayer?.Invoke(this);
        }
        if (step.Mark is { } at) Mark(at, step.Caught != null);
        QueueRedraw(); _shadow.QueueRedraw();
    }

    // the prey taken: a rabbit (its carcass stays, no XP for you, as with the fox) or a fawn's wound
    private void Take(string id)
    {
        var node = GetTree().Cached("creatures").OfType<IHittable>().FirstOrDefault(h => h.CreatureId == id);
        if (node is Rabbit r && r.CatchByFox()) TookPrey?.Invoke(this, "rabbit");
        else if (node is Deer f && f.BittenBy(HawkSettings.Current.FawnDamage, GlobalPosition) != HitResult.None) TookPrey?.Invoke(this, "fawn");
    }

    // the marks of the dive: claws in the earth and fallen feathers, read by the Rastreamento
    private void Mark(Vector2 at, bool caught)
    {
        _marks++;
        var p = new TrackPrint
        {
            FeatureId = $"dive@{CreatureId}#{_marks}", TrailId = $"dive@{CreatureId}#{_marks}", CreatureId = CreatureId, Index = 0,
            Dir = Brain.Facing, Fresh = true, Life = HawkSettings.Current.MarkSeconds, Deep = caught, ZIndex = -5,
            Name = new string($"dive_{CreatureId}_{_marks}".Select(c => char.IsLetterOrDigit(c) ? c : '_').ToArray()),
        };
        World.Objects.AddChild(p);
        p.GlobalPosition = at;
    }

    /// <inheritdoc />
    public HitResult ReceiveHit(float damage) => ReceiveHitFrom(damage, GlobalPosition - Brain.Facing * 10);

    /// <inheritdoc />
    public HitResult ReceiveHitFrom(float damage, Vector2 from)
    {
        var r = Brain.TakeHit(damage);
        if (r == HitResult.Killed) Died?.Invoke(this, GlobalPosition);
        else if (r == HitResult.Damaged)
        {
            _flash = 0.25f;
            Vector2 away = GlobalPosition - from; // the push of a blow that lands on the ground or in the dive
            if (away.LengthSquared() > 0.01f) GlobalPosition += away.Normalized() * HawkSettings.Current.HitPush;
        }
        return r;
    }

    /// <summary>The drawing's pose now.</summary>
    private Vector2 _heading;
    private int _side = 1;
    private float _bank;

    public FalcaoPose Pose() => PoseOf(Brain.State, _heading == Vector2.Zero ? Brain.Facing : _heading,
        _t, Brain.Altitude, Rare, _flash, Brain.StateTime, Brain.Progress) with { Lado = _side, Inclinacao = _bank };

    /// <summary>The drawing's pose for a state (also the Inspeção's and the test map's). Atelier 05: seen from above the body
    /// lies along <paramref name="facing"/> (in the warning that is the dive's line); the dive's and the climb's
    /// <paramref name="progress"/> and the seconds on the ground time the talons, the touch and the wings.</summary>
    public static FalcaoPose PoseOf(HawkState st, Vector2 facing, float t, float altitude, bool rare, float flash, float stateTime, float progress = 0) => new()
    {
        Fase = st switch
        {
            HawkState.Spot => FalcaoFase.Guinchando,
            HawkState.Dive => FalcaoFase.Mergulho,
            HawkState.Ground => FalcaoFase.Pousado,
            HawkState.Climb => FalcaoFase.Subindo,
            HawkState.Dead => FalcaoFase.Morto,
            _ => FalcaoFase.Planando,
        },
        Lado = facing.X < 0 ? -1 : 1, T = t, Altura = altitude, AsasDeNuvem = rare, Flash = flash, Marca = FaunaSettings.Current.ThreatMark,
        Aviso = st == HawkState.Spot ? Mathf.Clamp(stateTime / Mathf.Max(0.05f, HawkSettings.Current.TellSeconds), 0, 1) : 0,
        Rumo = facing, Progresso = st is HawkState.Dive or HawkState.Climb ? progress : 0, NaFase = stateTime, Teto = HawkSettings.Current.Altitude,
        Forma = HawkSettings.Current.Shape.ToForma(),
    };

    /// <inheritdoc />
    public override void _Draw()
    {
        if (SpiritOfMurin.Game.Assist.Areas && Brain.State is HawkState.Spot or HawkState.Dive)
        {
            // the assist mode: the dive's line from the bird to its point, dashed in the warning, solid in the dive; the point's ring
            Vector2 aim = Brain.Aim - GlobalPosition;
            bool dive = Brain.State == HawkState.Dive;
            SpiritOfMurin.Game.Assist.Line(this, new Vector2(0, -Brain.Altitude), aim, new Color(SpiritOfMurin.Game.Assist.ThreatC, dive ? 0.9f : 0.6f), dive ? 2 : 1, dive ? 0 : 4);
            DrawArc(aim, HawkSettings.Current.HitRadius, 0, Mathf.Tau, 20, new Color(SpiritOfMurin.Game.Assist.ThreatC, 0.7f), 1);
        }
        else if (SpiritOfMurin.Game.Assist.Areas && Brain.State == HawkState.Ground)
            SpiritOfMurin.Game.Assist.Arc(this, Vector2.Zero, 0, Mathf.Pi, 14 + 3 * Mathf.Sin(Brain.StateTime * 8), new Color(SpiritOfMurin.Game.Assist.OpenC, 0.9f), 2, 4);
        FalcaoArt.Ave(this, Pose());
    }

    /// <summary>The Falcão Asas-de-Nuvem: one draw per territory (its id) with the seed.</summary>
    public static bool IsRare(int seed, string id) => HawkBrain.IsRare(HawkSettings.Current, seed, id);
}
