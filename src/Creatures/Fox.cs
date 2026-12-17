using System;
using System.Collections.Generic;
using Godot;
using SpiritOfMurin.Characters;
using SpiritOfMurin.Elements;
using SpiritOfMurin.Plains;

namespace SpiritOfMurin.Creatures;

/// <summary>
/// The Raposa Ruiva (T08d): sits at its den at dawn and dusk, hunts the real Coelho de Campo nearby (the rabbit hears it
/// and runs for its burrow as it does from you), runs from the player in zigzag to a bush, sleeps outside its hours.
/// Behaviour in <see cref="FoxBrain"/>; drawing in <c>src/Elements/Fauna/RaposaArt.cs</c>; numbers in
/// <c>assets/data/plains/plains_raposa.json</c>. A body (CharacterBody2D): it goes round trunks and rocks and through
/// bushes, which part as it passes.
/// </summary>
public partial class Fox : CharacterBody2D, IHittable, IDirectionalHit
{
    /// <summary>The player it watches and runs from.</summary>
    public Player? Target { get; set; }
    /// <summary>Its den (world).</summary>
    public Vector2 HomeAt { get; set; }
    /// <summary>The world (rabbits, bushes, the hour, the start's spared burrows).</summary>
    public PlainsWorld? World { get; set; }
    /// <summary>True for the rare Raposa Prateada.</summary>
    public bool Rare { get; set; }
    /// <summary>Active at any hour (the test map's encounter), not only at dawn and dusk.</summary>
    public bool AlwaysActive { get; set; }
    /// <summary>The behaviour.</summary>
    public FoxBrain Brain { get; private set; } = null!;
    /// <summary>Raised when it catches a rabbit (the rabbit's id).</summary>
    public event Action<Fox, string>? Caught;

    private float _t, _flash, _tail, _middle, _tip, _stride, _support;
    private int _artSide = 1;
    private bool _advanced;
    private readonly List<FoxPrey> _prey = new();

    /// <inheritdoc />
    public string CreatureId { get; set; } = "";
    /// <inheritdoc />
    public float BodyRadius => FoxSettings.Current.BodyRadius;
    /// <inheritdoc />
    public bool CanBeHit => Brain.State != FoxState.Dead;
    /// <inheritdoc />
    public string Kind => "fox";
    /// <inheritdoc />
    public int Level { get; set; } = 2;
    /// <inheritdoc />
    public int HealthLeft => Mathf.CeilToInt(Mathf.Max(0, Brain.Health) - 0.001f);
    /// <inheritdoc />
    public int HealthMax => FoxSettings.Current.Health;
    /// <inheritdoc />
    public float HealthExact => Mathf.Max(0, Brain.Health);
    /// <inheritdoc />
    public event Action<IHittable, Vector2>? Died;

    /// <inheritdoc />
    public override void _Ready()
    {
        Brain = new FoxBrain(FoxSettings.Current, HomeAt, Rare);
        CollisionLayer = 4; CollisionMask = 1 | PlainsWorld.WaterLayer; // trunks and rocks block it; bushes do not
        AddChild(new CollisionShape2D { Shape = new CircleShape2D { Radius = 4 } });
        AddToGroup("creatures"); AddToGroup("foxes");
    }

    /// <summary>True when the rabbit's burrow is one of the start's guaranteed ones (spared, so they stay in the journey).</summary>
    public bool Spared(Rabbit r)
    {
        if (!FoxSettings.Current.SpareStartRabbits || World == null) return false;
        var tile = World.Gen.TileOfPixel(r.BurrowAt);
        return World.Gen.IsForced(tile) && tile != World.Gen.FoxBurrowTile;
    }

    private Rabbit? FindRabbit(string id)
    {
        foreach (var node in GetTree().Cached("creatures"))
            if (node is Rabbit r && IsInstanceValid(r) && !r.IsQueuedForDeletion() && r.CreatureId == id)
                return r;
        return null;
    }

    // the real rabbits of its ground this frame
    private void GatherPrey()
    {
        _prey.Clear();
        float reach = FoxSettings.Current.TerritoryRadius + FoxSettings.Current.PreySense;
        foreach (var n in GetTree().Cached("creatures"))
        {
            if (n is not Rabbit r || !IsInstanceValid(r) || r.Brain.State == RabbitState.Dead || r.GlobalPosition.DistanceTo(HomeAt) > reach || Spared(r)) continue;
            bool running = r.Brain.State is RabbitState.Alert or RabbitState.Dash1 or RabbitState.Pause or RabbitState.Dash2;
            _prey.Add(new FoxPrey(r.CreatureId, r.GlobalPosition, r.Brain.Visible, r.BurrowAt, running));
        }
    }

    /// <summary>The nearest bush within <c>cover_search</c> of a point (where it runs to hide), or null.</summary>
    public Vector2? Cover(Vector2 from)
    {
        float best = FoxSettings.Current.CoverSearch; Vector2? at = null;
        foreach (var n in GetTree().Cached("elements"))
            if (n is WorldElement { Def.Family: "arbusto" } e && e.GlobalPosition.DistanceTo(from) is var d && d < best) { best = d; at = e.GlobalPosition; }
        return at;
    }

    /// <inheritdoc />
    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;
        _t += dt; _flash = Mathf.Max(0, _flash - dt);
        if (Brain.State == FoxState.Dead) return;
        float hour = AlwaysActive ? -1 : World?.Hour?.Invoke() ?? -1;
        Vector2 player = Target?.GlobalPosition ?? new Vector2(1e6f, 1e6f);
        var d = Target?.Noise switch { Player.NoiseLevel.Still => Disturbance.Still, Player.NoiseLevel.Sneak => Disturbance.Sneak, Player.NoiseLevel.Loud => Disturbance.Loud, _ => Disturbance.Walk };
        GatherPrey();
        var step = Brain.Update(dt, GlobalPosition, player, d, hour, _prey, Cover);
        Velocity = Steer(step.Velocity, dt);
        Vector2 before = GlobalPosition;
        MoveAndSlide();
        float distance = before.DistanceTo(GlobalPosition);
        bool fast = Brain.State is FoxState.Chase or FoxState.Flee;
        float period = fast ? 44 : Brain.State == FoxState.Stalk ? 25 : 28;
        _stride = Mathf.PosMod(_stride + distance * Mathf.Tau / period, Mathf.Tau);
        _advanced = distance > .001f;
        _support = Mathf.MoveToward(_support, _advanced ? 1 : 0, dt * 14);
        float facing = _advanced ? (GlobalPosition.X - before.X) / distance
            : fast || Brain.State is FoxState.Stalk or FoxState.Return ? 0 : Brain.Facing.X;
        if (Mathf.Abs(facing) > .05f) _artSide = facing < 0 ? -1 : 1;
        if (step.Caught is { } id)
        {
            var r = FindRabbit(id);
            if (r != null && r.CatchByFox()) Caught?.Invoke(this, id);
        }
        // Lag the two distal anchors without introducing a spring.
        _tip = Mathf.Lerp(_tip, _middle, Mathf.Min(1, dt * 8));
        _middle = Mathf.Lerp(_middle, _tail, Mathf.Min(1, dt * 13));
        _tail = Mathf.MoveToward(_tail, Brain.TailFlick, dt * 6);
        this.RedrawIfOnScreen();
    }

    /// <summary>
    /// Goes round a trunk or a rock: when the way ahead is blocked, it tries the way turned 35°, 70° and 105° to either
    /// side and takes the first one free (bushes have no body: it goes through them).
    /// </summary>
    private static readonly float[] SteerAngles = { 35f, -35f, 70f, -70f, 105f, -105f };

    private Vector2 Steer(Vector2 v, float dt)
    {
        if (v.LengthSquared() < 1) return v;
        var probe = v.Normalized() * 10;
        if (!TestMove(GlobalTransform, probe)) return v;
        foreach (float deg in SteerAngles) // P3: one array, not one per call
        {
            var w = v.Rotated(Mathf.DegToRad(deg));
            if (!TestMove(GlobalTransform, w.Normalized() * 10)) return w;
        }
        return v;
    }

    /// <inheritdoc />
    public HitResult ReceiveHit(float damage) => ReceiveHitFrom(damage, GlobalPosition - Brain.Facing * 10);

    /// <inheritdoc />
    public HitResult ReceiveHitFrom(float damage, Vector2 from)
    {
        var r = Brain.TakeHit(damage, from);
        if (r == HitResult.Killed) Died?.Invoke(this, GlobalPosition);
        else if (r == HitResult.Damaged) { _flash = 0.25f; Brain.Startle(GlobalPosition, from, Cover); }
        return r;
    }

    /// <summary>The drawing's pose now (also the Inspeção's and the test map's).</summary>
    public RaposaPose Pose() => PoseOf(Brain.State, Brain.Facing, _t, _tail, Brain.EarTurn, Velocity.LengthSquared() > 4, Rare, _flash);

    /// <summary>The drawing's pose for a state.</summary>
    public static RaposaPose PoseOf(FoxState st, Vector2 facing, float t, float tail, float ears, bool moving, bool rare, float flash = 0) => new()
    {
        Fase = st switch
        {
            FoxState.Sleep => RaposaFase.Deitada,
            FoxState.Rest => Mathf.Abs(ears) > 0.5f ? RaposaFase.Escutando : RaposaFase.Sentada,
            FoxState.Listen => RaposaFase.Escutando,
            FoxState.Orient or FoxState.Watch => RaposaFase.EmPe,
            FoxState.Stalk => RaposaFase.Espreitando,
            FoxState.Chase => RaposaFase.Correndo,
            FoxState.Brake => RaposaFase.Freando,
            FoxState.Sniff => moving ? RaposaFase.Andando : RaposaFase.Farejando,
            FoxState.Feed => RaposaFase.Comendo,
            FoxState.Return => RaposaFase.Andando,
            FoxState.Flee => RaposaFase.Fugindo,
            FoxState.Dead => RaposaFase.Morta,
            _ => RaposaFase.Sentada,
        },
        Lado = facing.X < 0 ? -1 : 1, T = t, Cauda = tail, Orelhas = ears, Prateada = rare, Flash = flash,
        Forma = FoxSettings.Current.Shape.ToForma(),
    };

    /// <inheritdoc />
    public override void _Draw()
    {
        if (SpiritOfMurin.Game.Assist.Areas && Brain.PreyId.Length > 0)
        {
            // the assist mode: a thin line from its nose to the rabbit it is after
            if (FindRabbit(Brain.PreyId) is { } r && r.Brain.Visible)
                SpiritOfMurin.Game.Assist.Line(this, Vector2.Zero, r.GlobalPosition - GlobalPosition,
                    new Color(SpiritOfMurin.Game.Assist.ThreatC, .6f), 1, 4);
        }
        var pose = Pose();
        pose.Lado = _artSide;
        if (Brain.State == FoxState.Sniff)
            pose.Fase = _advanced ? RaposaFase.Andando : RaposaFase.Farejando;
        pose.Meio = _middle;
        pose.Ponta = _tip;
        if (pose.Fase is RaposaFase.Andando or RaposaFase.Correndo or RaposaFase.Espreitando or RaposaFase.Fugindo)
        {
            pose.Passada = _stride;
            pose.Apoio = _support;
        }
        if (Brain.State == FoxState.Brake)
        {
            pose.Freio = Mathf.Clamp(Brain.StateTime / Mathf.Max(.01f, FoxSettings.Current.BrakeSeconds), 0, 1);
            pose.Seco = FaunaAmbiente.Dry(World?.Gen, GlobalPosition);
        }
        RaposaArt.Draw(this, pose);
    }
}
