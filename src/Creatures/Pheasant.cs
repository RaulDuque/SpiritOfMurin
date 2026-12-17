using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using SpiritOfMurin.Characters;
using SpiritOfMurin.Elements;
using SpiritOfMurin.Plains;

namespace SpiritOfMurin.Creatures;

/// <summary>
/// A flock of pheasants on the open ground of the Campos das Tocas (T08a). It lays its birds around its place (3–5, fixed by
/// the seed), drives them through the <see cref="PheasantFlockBrain"/> (feeding → the sentinel's raised neck → the run →
/// the flight to the trees) and keeps what it owns (birds, carcasses) so leaving the block and coming back rebuilds it the
/// same: same size, same rare bird, the dead ones as carcasses. At night the flock sleeps in the trees (nothing shows).
/// The drawing is <c>src/Elements/Fauna/FaisaoArt.cs</c>; the numbers <c>assets/data/plains/plains_faisao.json</c>.
/// </summary>
public partial class PheasantFlock : Node2D
{
    /// <summary>The flock's place id (the generator's feature id, <c>pheasantflock@x,y</c>): the unit of the rare draw.</summary>
    public string FlockId { get; set; } = "";
    /// <summary>The world (seed, state, levels, hour).</summary>
    public PlainsWorld World { get; set; } = null!;
    /// <summary>Who scares it (the player).</summary>
    public Player? Target { get; set; }
    /// <summary>The numbers.</summary>
    public PheasantSettings Settings { get; set; } = PheasantSettings.Current;

    /// <summary>The flock's behaviour.</summary>
    public PheasantFlockBrain Brain { get; private set; } = null!;
    /// <summary>The birds still with the flock (alive).</summary>
    public List<Pheasant> Birds { get; } = new();
    /// <summary>Index of the Cauda-de-Fogo in the flock, or −1.</summary>
    public int RareIndex { get; private set; } = -1;
    /// <summary>How many birds the flock has (the dead included).</summary>
    public int Size { get; private set; }

    private readonly List<Node> _owned = new();
    private Vector2 _flee = Vector2.Right, _to = Vector2.Up;

    /// <summary>The bird's id: the flock's place and its index (<c>pheasant@x,y#2</c>).</summary>
    public string BirdId(int i) => FlockId.Replace("pheasantflock@", "pheasant@") + "#" + i;

    /// <summary>A carcass of one of its birds: it goes with the flock when the block unloads.</summary>
    public void Own(Node n) => _owned.Add(n);

    /// <inheritdoc />
    public override void _Ready()
    {
        Brain = new PheasantFlockBrain(Settings);
        int seed = World.Gen.Seed;
        Size = PheasantFlockBrain.Size(Settings, seed, FlockId);
        RareIndex = PheasantFlockBrain.RareIndex(Settings, seed, FlockId);
        for (int i = 0; i < Size; i++)
        {
            string id = BirdId(i);
            float a = Roll(i, 1) * Mathf.Tau, r = Settings.Spread * (0.3f + 0.7f * Roll(i, 2));
            Vector2 at = GlobalPosition + new Vector2(Mathf.Cos(a) * r, Mathf.Sin(a) * r * 0.6f);
            if (World.State.CarcassAt(id) is { } dead)
            {
                var parts = PlainsWorld.PartsOf("pheasant").FindAll(p => !World.State.IsPartTaken(id, p));
                if (parts.Count > 0) { var c = new Carcass { CreatureId = id, Kind = "pheasant", Rare = i == RareIndex, Parts = parts, Position = dead, Name = $"{Safe(id)}_carcass" }; Own(c); World.Objects.CallDeferred(Node.MethodName.AddChild, c); }
                continue;
            }
            var b = new Pheasant { CreatureId = id, Flock = this, Index = i, Rare = i == RareIndex, Level = World.LevelOf("pheasant", id), Position = at, Name = Safe(id), Lado = Roll(i, 3) < 0.5f ? -1 : 1, Phase0 = Roll(i, 4) * 3 };
            b.Died += World.Fell; // the carcass, the world state and the hunt's XP, as for the rabbit and the boar
            Birds.Add(b); Own(b);
            World.Objects.CallDeferred(Node.MethodName.AddChild, b);
        }
    }

    private static string Safe(string id) => id.Replace('@', '_').Replace(',', '_').Replace('#', '_');
    private float Roll(int i, int salt) => World.Gen.RollAt(new Vector2I(Mathf.RoundToInt(GlobalPosition.X), Mathf.RoundToInt(GlobalPosition.Y)), 70 + i * 7 + salt);

    /// <inheritdoc />
    public override void _ExitTree()
    {
        foreach (var n in _owned) if (IsInstanceValid(n) && !n.IsQueuedForDeletion()) n.QueueFree();
        _owned.Clear(); Birds.Clear();
    }

    /// <summary>True while the flock is on the ground (the hours of <see cref="PheasantSettings.DayFrom"/>–<see cref="PheasantSettings.DayTo"/>).</summary>
    public bool Day => PheasantFlockBrain.IsDay(Settings, World.Hour?.Invoke() ?? -1);

    /// <summary>The bird that watches: the first one still on the ground.</summary>
    public Pheasant? Sentinel => Birds.FirstOrDefault(b => IsInstanceValid(b) && !b.Dead);

    /// <summary>A bird was hit: the flock runs at once.</summary>
    public void Startle() => Brain.Startle();

    /// <inheritdoc />
    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;
        Birds.RemoveAll(b => !IsInstanceValid(b) || b.Dead);
        bool day = Day;
        foreach (var b in Birds) b.Visible = day || Brain.Phase != FlockPhase.Feeding;
        if (Birds.Count == 0 || Target == null) return;
        var sentinel = Sentinel!;
        float dist = sentinel.GlobalPosition.DistanceTo(Target.GlobalPosition);
        var d = Target.Noise switch { Player.NoiseLevel.Still => Disturbance.Still, Player.NoiseLevel.Sneak => Disturbance.Sneak, Player.NoiseLevel.Loud => Disturbance.Loud, _ => Disturbance.Walk };
        var before = Brain.Phase;
        Brain.Tick(dt, dist, d, day);
        if (before != Brain.Phase) Enter(Brain.Phase);
        foreach (var b in Birds) b.Drive(dt, Brain, b == sentinel);
        if (Brain.Phase == FlockPhase.Gone) { foreach (var b in Birds) b.QueueFree(); Birds.Clear(); }
    }

    // a new phase: which way to run (away from the player) and where to fly (the nearest tree, else away)
    private void Enter(FlockPhase p)
    {
        if (Target == null) return;
        Vector2 away = GlobalPosition - Target.GlobalPosition;
        _flee = away.LengthSquared() > 1 ? away.Normalized() : Vector2.Right;
        if (p == FlockPhase.Flight)
        {
            var tree = GetTree().Cached("elements").OfType<WorldElement>().Where(e => e.Def.Family == "arvore" && e.State == ElementState.Standing)
                .OrderBy(e => e.GlobalPosition.DistanceTo(GlobalPosition + _flee * 60)).FirstOrDefault();
            _to = tree != null && tree.GlobalPosition.DistanceTo(Target.GlobalPosition) > GlobalPosition.DistanceTo(Target.GlobalPosition) ? (tree.GlobalPosition - GlobalPosition).Normalized() : _flee;
        }
        foreach (var b in Birds) { b.Flee = _flee; b.FlyTo = _to; }
    }
}

/// <summary>
/// One pheasant (T08a): pecks around the flock, the sentinel raises its neck, runs, takes off and flies to the trees.
/// On the ground it can be focused (Space: name and level) and hit; flying it leaves the focus. Two hits and it falls:
/// a carcass with feathers and bird meat, taken once each.
/// </summary>
public partial class Pheasant : Node2D, IHittable
{
    /// <summary>The flock it belongs to.</summary>
    public PheasantFlock? Flock { get; set; }
    /// <summary>Its index in the flock.</summary>
    public int Index { get; set; }
    /// <summary>True for the Faisão Cauda-de-Fogo.</summary>
    public bool Rare { get; set; }
    /// <summary>Facing: +1 right, −1 left.</summary>
    public int Lado { get; set; } = 1;
    /// <summary>A seeded offset of its pecking rhythm.</summary>
    public float Phase0 { get; set; }
    /// <summary>The way it runs and the way it flies (set by the flock).</summary>
    public Vector2 Flee = Vector2.Right, FlyTo = Vector2.Up;
    /// <summary>Height above the ground (px).</summary>
    public float Height { get; private set; }
    /// <summary>What it is drawn doing.</summary>
    public FaisaoFase Fase { get; private set; } = FaisaoFase.Bicando;
    /// <summary>True once it fell.</summary>
    public bool Dead { get; private set; }

    private float _t, _flash, _health = -1, _wanderLeft;
    private Vector2 _wander;

    /// <inheritdoc />
    public string CreatureId { get; set; } = "";
    /// <inheritdoc />
    public float BodyRadius => Settings.BodyRadius;
    /// <inheritdoc />
    public bool CanBeHit => !Dead && Visible && Height <= Settings.FocusMaxHeight && Flock?.Brain.Phase != FlockPhase.Gone;
    /// <inheritdoc />
    public string Kind => "pheasant";
    /// <inheritdoc />
    public int Level { get; set; } = 1;
    /// <inheritdoc />
    public int HealthLeft => Mathf.CeilToInt(Mathf.Max(0, Health));
    /// <inheritdoc />
    public int HealthMax => Settings.Health;
    /// <inheritdoc />
    public float HealthExact => Mathf.Max(0, Health);
    /// <inheritdoc />
    public event Action<IHittable, Vector2>? Died;

    private PheasantSettings Settings => Flock?.Settings ?? PheasantSettings.Current;
    private float Health { get => _health < 0 ? Settings.Health : _health; set => _health = value; }

    /// <inheritdoc />
    public override void _Ready() { AddToGroup("creatures"); _t = Phase0; }

    /// <inheritdoc />
    public HitResult ReceiveHit(float damage)
    {
        if (!CanBeHit) return HitResult.None;
        Health -= damage; _flash = 0.25f;
        Flock?.Startle();
        if (Health > 0.001f) return HitResult.Damaged;
        Dead = true;
        Died?.Invoke(this, GlobalPosition);
        return HitResult.Killed;
    }

    private float _stride, _load, _lift;

    /// <summary>Moves and poses the bird for the flock's phase (the sentinel raises its neck during the alert).</summary>
    public void Drive(float dt, PheasantFlockBrain brain, bool sentinel)
    {
        _t += dt; _flash = Mathf.Max(0, _flash - dt);
        var s = Settings;
        var before = Position;
        switch (brain.Phase)
        {
            case FlockPhase.Feeding:
            case FlockPhase.Alert when !sentinel:
                // pecking, now and then a few steps
                _wanderLeft -= dt;
                if (_wanderLeft <= 0) { float a = Mathf.PosMod(_t * 2.3f + Index, Mathf.Tau); _wander = new Vector2(Mathf.Cos(a), Mathf.Sin(a) * 0.5f) * 8; _wanderLeft = 1.5f + Mathf.PosMod(Index * 0.7f, 1.5f); }
                bool walking = _wanderLeft > 1.0f;
                if (walking) { Position += _wander * dt; if (Mathf.Abs(_wander.X) > 0.1f) Lado = _wander.X < 0 ? -1 : 1; }
                Fase = walking ? FaisaoFase.Andando : FaisaoFase.Bicando;
                break;
            case FlockPhase.Alert:
                Fase = FaisaoFase.Sentinela; // the tell: the neck straight up
                break;
            case FlockPhase.Run:
                Position += Flee * s.RunSpeed * dt; if (Mathf.Abs(Flee.X) > 0.1f) Lado = Flee.X < 0 ? -1 : 1;
                Fase = FaisaoFase.Correndo;
                break;
            case FlockPhase.Flight:
                Height = brain.HeightAt(brain.T);
                Position += FlyTo * s.FlightSpeed * dt; if (Mathf.Abs(FlyTo.X) > 0.1f) Lado = FlyTo.X < 0 ? -1 : 1;
                Fase = Height < s.FlightHeight * 0.6f ? FaisaoFase.Decolando : FaisaoFase.Voando;
                break;
        }
        ZIndex = Height > 1 ? 5 : 0; // in the air it passes over the grass and the bushes
        bool running = Fase == FaisaoFase.Correndo;
        _load = running ? Mathf.SmoothStep(.65f,1,brain.T / Mathf.Max(.01f,s.RunSeconds)) : 0;
        _lift = Mathf.Clamp(Height / Mathf.Max(1,s.FlightHeight*.6f),0,1);
        if (running || Fase == FaisaoFase.Andando)
            _stride = Mathf.PosMod(_stride + before.DistanceTo(Position)*Mathf.Tau/(running?18:12),Mathf.Tau);
        this.RedrawIfOnScreen();
    }

    /// <inheritdoc />
    public override void _Draw() => FaisaoArt.Draw(this, new FaisaoPose { Fase = Fase, Lado = Lado, T = _t, Altura = Height, CaudaDeFogo = Rare, Flash = _flash,
        Passo = _stride, Carga = _load, Impulso = _lift, Rumo = FlyTo.Normalized() });
}
