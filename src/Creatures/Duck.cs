using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using SpiritOfMurin.Characters;
using SpiritOfMurin.Elements;
using SpiritOfMurin.Plains;

namespace SpiritOfMurin.Creatures;

/// <summary>
/// A flock of ducks on the bank of a lake (T08h). It lays its 3–6 ducks on its bank (fixed by the seed and the lake), drives
/// them through the <see cref="DuckFlockBrain"/> (rest → one hears you → the alarm → to the water, the nearest first → swimming
/// → back to the bank, or diving and the take-off) and keeps what it owns (ducks, carcasses, bubbles). Every way it moves
/// is a path over the lake's real tiles (<see cref="Lake"/>, <see cref="PlainsGenerator.DepthAt"/>): the bank to the
/// shallow entry (<see cref="Lake.ShallowEntry"/>), the water to the deep middle, the deep water to dive
/// (<see cref="Lake.CanDive"/>), so a curved inlet or a block's border is followed like any other tile.
/// The drawing is <c>src/Elements/Fauna/PatoArt.cs</c>; the numbers <c>assets/data/plains/plains_pato.json</c>.
/// </summary>
public partial class DuckFlock : Node2D
{
    /// <summary>The flock's id (<c>duckflock@x,y</c>, its home tile on its own lake): the unit of the rare draw.</summary>
    public string FlockId { get; set; } = "";
    /// <summary>The lake it is on now (its own, or the one it migrated to).</summary>
    public Lake Lake { get; set; } = null!;
    /// <summary>The bank tile it rests around on this lake.</summary>
    public Vector2I Home { get; set; }
    /// <summary>The world (seed, state, levels, hour).</summary>
    public PlainsWorld World { get; set; } = null!;
    /// <summary>Who scares it (the player).</summary>
    public Player? Target { get; set; }
    /// <summary>The depth under a world point (the game's cached reader, <c>PlainsGame.DepthUnder</c>).</summary>
    public Func<Vector2, WaterDepth> Depth { get; set; } = _ => WaterDepth.Land;
    /// <summary>Plays a sound (the alarm's quack).</summary>
    public Action<string>? Play { get; set; }
    /// <summary>The numbers.</summary>
    public DuckSettings Settings { get; set; } = DuckSettings.Current;
    /// <summary>Raised once when the flock flew away (the game sends it to another lake).</summary>
    public event Action<DuckFlock>? FlewAway;

    /// <summary>The flock's behaviour.</summary>
    public DuckFlockBrain Brain { get; private set; } = null!;
    /// <summary>The ducks still with the flock (alive).</summary>
    public List<Duck> Ducks { get; } = new();
    /// <summary>Index of the Pato-de-Jade in the flock, or −1.</summary>
    public int RareIndex { get; private set; } = -1;
    /// <summary>How many ducks the flock has (the dead included).</summary>
    public int Size { get; private set; }
    /// <summary>The shallow tile where the flock goes into the water.</summary>
    public Vector2I Entry { get; private set; }
    /// <summary>The bubbles alive (checks).</summary>
    public int Bubbles => _bubbles.Count;

    private readonly List<Node> _owned = new();
    private readonly List<(Vector2 P, float Life)> _bubbles = new();
    private readonly List<(Vector2I T, bool Deep, bool Dive)> _water = new();
    private readonly List<Vector2I> _bank = new();
    private Node2D _bubbleLayer = null!;
    private bool _gone, _launched;

    // Migration is recorded on schedule, but the visible birds must finish leaving the view.
    internal bool LeavingView
    {
        get
        {
            if (Brain.Phase is not (DuckPhase.Flight or DuckPhase.Gone)) return false;
            foreach (var bird in Ducks)
                if (IsInstanceValid(bird) && !bird.Dead && !bird.IsQueuedForDeletion()
                    && bird.RectOnScreen(new Rect2(-32, -bird.Height-32, 64, bird.Height+64), 48)) return true;
            return false;
        }
    }

    /// <summary>A carcass of one of its ducks: it goes with the flock when the flock leaves.</summary>
    public void Own(Node n) => _owned.Add(n);

    private int Ts => World.Gen.Settings.TileSize;
    /// <summary>The centre of a tile in world pixels.</summary>
    public Vector2 Px(Vector2I t) => new((t.X + 0.5f) * Ts, (t.Y + 0.5f) * Ts);
    /// <summary>The tile under a world point.</summary>
    public Vector2I TileOf(Vector2 p) => World.Gen.TileOfPixel(p);

    /// <inheritdoc />
    public override void _Ready()
    {
        Brain = new DuckFlockBrain(Settings);
        int seed = World.Gen.Seed;
        Size = DuckFlockBrain.Size(Settings, seed, FlockId);
        RareIndex = DuckFlockBrain.RareIndex(Settings, seed, FlockId);
        SleepRule = World.Hour == null ? null : FaunaSettings.Current.Sono.Of(SleepId(), "pato"); // T13
        // the lake's water and bank, read once from the generator (pure: the same on every load and across block borders)
        int r = Mathf.CeilToInt(Lake.Reach);
        int cx = Mathf.FloorToInt(Lake.Centre.X), cy = Mathf.FloorToInt(Lake.Centre.Y);
        // One bounded feeding sector per home, including visitors on the opposite bank.
        if (Lake.Generation == PlainsGenerator.BasinGeneration)
        {
            r = Mathf.Min(r,16);
            cx = Home.X;
            cy = Home.Y;
        }
        for (int dy = -r; dy <= r; dy++)
            for (int dx = -r; dx <= r; dx++)
            {
                var t = new Vector2I(cx + dx, cy + dy);
                if (World.Gen.LakeAt(t.X, t.Y)?.Id != Lake.Id) continue;
                var d = World.Gen.DepthAt(t.X, t.Y);
                if (d is WaterDepth.Shallow or WaterDepth.Deep) _water.Add((t, d == WaterDepth.Deep, Lake.CanDive(t.X, t.Y)));
                else if (d == WaterDepth.Bank) _bank.Add(t);
            }
        Entry = Lake.ShallowEntry(Home);
        if (!IsWater(Entry) && _water.Count > 0) Entry = _water.OrderBy(w => Px(w.T).DistanceSquaredTo(Px(Home))).First().T;
        _bubbleLayer = new Node2D { Name = "Bolhas", ZIndex = -3, ZAsRelative = false };
        _bubbleLayer.Draw += DrawBubbles;
        AddChild(_bubbleLayer);
        for (int i = 0; i < Size; i++)
        {
            string id = DuckFlockBrain.DuckIdOf(FlockId, i);
            if (World.State.CarcassAt(id) is { } dead)
            {
                var parts = PlainsWorld.PartsOf("duck").FindAll(p => !World.State.IsPartTaken(id, p));
                if (parts.Count > 0) { var c = new Carcass { CreatureId = id, Kind = "duck", Rare = i == RareIndex, Parts = parts, Position = dead, Name = $"{Safe(id)}_carcass" }; Own(c); World.Objects.CallDeferred(Node.MethodName.AddChild, c); }
                continue;
            }
            var spot = SpotFor(i);
            var b = new Duck
            {
                CreatureId = id, Flock = this, Index = i, Rare = i == RareIndex, Level = World.LevelOf("duck", id), Spot = spot, Position = spot,
                Name = Safe(id), Lado = Roll(i, 3) < 0.5f ? -1 : 1, Phase0 = Roll(i, 4) * 3, Forager = Lake.ReedAt(TileOf(spot).X, TileOf(spot).Y) || i % 2 == 0,
            };
            b.Died += World.Fell; // the carcass, the world state and the hunt's XP, as for the pheasant
            Ducks.Add(b); Own(b);
            World.Objects.CallDeferred(Node.MethodName.AddChild, b);
        }
    }

    // a resting place for a duck: a bank tile near the home (reeds first), with a small seeded offset inside it
    private Vector2 SpotFor(int i)
    {
        var near = _bank.Where(t => Mathf.Abs(t.X - Home.X) <= 3 && Mathf.Abs(t.Y - Home.Y) <= 3).OrderBy(t => Lake.ReedAt(t.X, t.Y) ? 0 : 1).ThenBy(t => (t - Home).LengthSquared()).ToList();
        var tile = near.Count > 0 ? near[(int)(Roll(i, 1) * Mathf.Min(near.Count, Size + 2)) % near.Count] : Home;
        return Px(tile) + new Vector2((Roll(i, 2) - 0.5f) * 14, (Roll(i, 5) - 0.5f) * 10);
    }

    // the sleep line's id: the Pato-de-Jade's own line if the creator writes one, else the duck's
    private string SleepId() => RareIndex >= 0 ? "pato_jade" : "pato";

    private static string Safe(string id) => id.Replace('@', '_').Replace(',', '_').Replace('#', '_');
    private float Roll(int i, int salt) => World.Gen.RollAt(Home, 90 + i * 7 + salt);

    /// <inheritdoc />
    public override void _ExitTree()
    {
        foreach (var n in _owned) if (IsInstanceValid(n) && !n.IsQueuedForDeletion()) n.QueueFree();
        _owned.Clear(); Ducks.Clear();
    }

    /// <summary>True while the flock is on its lake (the hours of <see cref="DuckSettings.DayFrom"/>–<see cref="DuckSettings.DayTo"/>).</summary>
    public bool Day => DuckFlockBrain.IsDay(Settings, World.Hour?.Invoke() ?? -1);

    /// <summary>T13: its sleep (<c>sono.especies.pato</c>); null = the old night (the flock not on the bank).</summary>
    public SpeciesSleep? SleepRule { get; private set; }
    /// <summary>T13: true at night while the flock rests: it sleeps among the reeds of its bank.</summary>
    public bool Sleeping => SleepRule != null && !Day && Brain.Phase == DuckPhase.Rest;

    /// <summary>The duck that heard you first (its head up), or null.</summary>
    public Duck? Spotter { get; private set; }

    /// <summary>A duck was hit: the flock takes off at once.</summary>
    public void Startle() => Brain.Startle();

    /// <summary>True when the player stands in this lake's water within <see cref="DuckSettings.InsistRadius"/> of a duck.</summary>
    public bool Insisting { get; private set; }

    /// <inheritdoc />
    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;
        for (int i = _bubbles.Count - 1; i >= 0; i--) { var b = _bubbles[i]; b.Life -= dt; if (b.Life <= 0) _bubbles.RemoveAt(i); else _bubbles[i] = b; }
        _bubbleLayer.QueueRedraw();
        Ducks.RemoveAll(b => !IsInstanceValid(b) || b.Dead);
        bool day = Day;
        foreach (var b in Ducks) b.Visible = day || Brain.Phase != DuckPhase.Rest || SleepRule != null; // T13: asleep on the bank, not gone
        if (Ducks.Count == 0 || Target == null || !IsInstanceValid(Target)) return;
        if (_gone)
        {
            foreach (var bird in Ducks) bird.Drive(dt, Brain, Target.GlobalPosition, false);
            return;
        }
        Vector2 me = Target.GlobalPosition;
        var nearest = Ducks.OrderBy(b => b.GlobalPosition.DistanceSquaredTo(me)).First();
        float dist = nearest.GlobalPosition.DistanceTo(me);
        var d = Target.Noise switch { Player.NoiseLevel.Still => Disturbance.Still, Player.NoiseLevel.Sneak => Disturbance.Sneak, Player.NoiseLevel.Loud => Disturbance.Loud, _ => Disturbance.Walk };
        var meTile = TileOf(me);
        bool meInWater = Depth(me) is WaterDepth.Shallow or WaterDepth.Deep && World.Gen.LakeAt(meTile.X, meTile.Y)?.Id == Lake.Id;
        Insisting = meInWater && Ducks.Any(b => !b.Flying && b.GlobalPosition.DistanceTo(me) <= Settings.InsistRadius);
        bool allOnWater = Ducks.All(b => b.OnWater || b.Submerged);
        bool allOnBank = Ducks.All(b => b.Act == DuckAct.Idle);
        // T13: asleep, you wake them only close (by how you move); a wolf close sends them to the water
        Brain.NightWakeDistance = SleepRule != null && !day ? SleepRules.WakeRadius(SleepRule, d) : 0;
        if (Sleeping)
            foreach (var n in GetTree().Cached("wolves"))
                if (n is Wolf w && IsInstanceValid(w) && w.CanBeHit && nearest.GlobalPosition.DistanceTo(w.GlobalPosition) <= SleepRule!.WakePredator) { Brain.Rouse(); break; }
        var before = Brain.Phase;
        Brain.Tick(dt, dist, d, day, Insisting, allOnWater, allOnBank);
        if (before != Brain.Phase || (!_launched && Brain.Phase == DuckPhase.Flight)) Enter(Brain.Phase, nearest);
        foreach (var b in Ducks) b.Drive(dt, Brain, me, meInWater);
        if (Brain.Phase == DuckPhase.Gone && !_gone)
        {
            _gone = true;

            FlewAway?.Invoke(this);
        }
    }

    // a new phase: who heard you, the order of the reaction (the nearest first), where to go
    private void Enter(DuckPhase p, Duck nearest)
    {
        switch (p)
        {
            case DuckPhase.Wary:
                Spotter = nearest; // the one that heard you: its head goes up
                break;
            case DuckPhase.Rest:
                Spotter = null;
                break;
            case DuckPhase.Alarm:
                Spotter ??= nearest;
                Play?.Invoke("quack");
                break;
            case DuckPhase.ToWater:
            {
                Vector2 me = Target!.GlobalPosition;
                int rank = 0;
                foreach (var b in Ducks.OrderBy(b => b == Spotter ? -1 : b.GlobalPosition.DistanceSquaredTo(me)))
                    b.GoToWater(Brain.ReactDelay(rank++));
                break;
            }
            case DuckPhase.Returning:
                Spotter = null;
                foreach (var b in Ducks) b.GoToBank();
                break;
            case DuckPhase.Flight:
            {
                _launched = true;
                Vector2 away = (Px(Home) - Target!.GlobalPosition);
                Vector2 dir = away.LengthSquared() > 1 ? away.Normalized() : Vector2.Up;
                Play?.Invoke("quack");
                foreach (var b in Ducks) b.TakeOff((dir + new Vector2(0, -0.4f)).Normalized());
                break;
            }
        }
    }

    // ---------------------------------------------------------------- the lake's ways, for the ducks

    /// <summary>True on this lake's water (shallow or deep).</summary>
    public bool IsWater(Vector2I t) => World.Gen.LakeAt(t.X, t.Y)?.Id == Lake.Id && World.Gen.DepthAt(t.X, t.Y) is WaterDepth.Shallow or WaterDepth.Deep;
    private bool IsDeep(Vector2I t) => World.Gen.LakeAt(t.X, t.Y)?.Id == Lake.Id && World.Gen.DepthAt(t.X, t.Y) == WaterDepth.Deep;
    private bool IsWalkable(Vector2I t) { var d = World.Gen.DepthAt(t.X, t.Y); return d is WaterDepth.Bank or WaterDepth.Land or WaterDepth.Shallow && (d != WaterDepth.Shallow || World.Gen.LakeAt(t.X, t.Y)?.Id == Lake.Id); }

    /// <summary>The way over the bank (and the shallow rim) from a tile to the entry, in world points.</summary>
    public List<Vector2I> WalkPath(Vector2I from, Vector2I to) => from == to ? new() : DuckFlockBrain.Path(from, to, IsWalkable);
    /// <summary>The way over this lake's water from a tile to another (it follows the inlets).</summary>
    public List<Vector2I> SwimPath(Vector2I from, Vector2I to) => from == to ? new() : DuckFlockBrain.Path(from, to, t => t == from || IsWater(t), 64);
    /// <summary>The way under the water (deep tiles only).</summary>
    public List<Vector2I> DivePath(Vector2I from, Vector2I to) => from == to ? new() : DuckFlockBrain.Path(from, to, t => t == from || IsDeep(t), 64);

    /// <summary>The water tile farthest from <paramref name="danger"/> (deep first: where they wait on the water).</summary>
    public Vector2I Refuge(Vector2 danger, int index)
    {
        if (_water.Count == 0) return Entry;
        var pool = _water.Where(w => w.Deep).ToList();
        if (pool.Count == 0) pool = _water;
        var best = pool.OrderByDescending(w => Px(w.T).DistanceSquaredTo(danger)).Take(Math.Max(1, Size)).ToList();
        return best[index % best.Count].T;
    }

    /// <summary>The deep tile to dive toward: the one where a diver can go under, farthest from <paramref name="danger"/>.</summary>
    public Vector2I DiveTarget(Vector2 danger)
    {
        var dive = _water.Where(w => w.Dive).ToList();
        if (dive.Count == 0) dive = _water.Where(w => w.Deep).ToList();
        if (dive.Count == 0) return Entry;
        return dive.OrderByDescending(w => Px(w.T).DistanceSquaredTo(danger)).First().T;
    }

    /// <summary>Leaves a bubble on the water (the trail of a diving duck).</summary>
    public void Bubble(Vector2 at) { if (_bubbles.Count < 60) _bubbles.Add((at, Settings.BubbleSeconds)); }

    private void DrawBubbles()
    {
        foreach (var (p, life) in _bubbles) PatoArt.Bolha(_bubbleLayer, p - _bubbleLayer.GlobalPosition, life / Mathf.Max(0.01f, Settings.BubbleSeconds));
    }
}

/// <summary>What one duck is doing on its own.</summary>
public enum DuckAct { Idle, Waiting, Moving, Floating, Diving, Flying }

/// <summary>
/// One duck (T08h): feeds among the reeds or rests on the bank; the one that hears you raises its head; it waddles to the
/// shallow entry, swims (the body sinks to the water line, a short wake behind), dives where the lake is deep enough (it
/// leaves the focus and the blade's reach under the water, with a trail of bubbles) and comes up farther away; it takes
/// off when the flock does. On the surface it can be focused (Space) and hit; two hits and it falls: a carcass with
/// feathers and bird meat.
/// </summary>
public partial class Duck : Node2D, IHittable
{
    /// <summary>The flock it belongs to.</summary>
    public DuckFlock? Flock { get; set; }
    /// <summary>Its index in the flock.</summary>
    public int Index { get; set; }
    /// <summary>True for the Pato-de-Jade.</summary>
    public bool Rare { get; set; }
    /// <summary>Facing: +1 right, −1 left.</summary>
    public int Lado { get; set; } = 1;
    /// <summary>A seeded offset of its rhythm.</summary>
    public float Phase0 { get; set; }
    /// <summary>Its resting place on the bank (world px).</summary>
    public Vector2 Spot { get; set; }
    /// <summary>True for a duck that feeds at the reeds (the others rest).</summary>
    public bool Forager { get; set; }
    /// <summary>What it is doing.</summary>
    public DuckAct Act { get; private set; } = DuckAct.Idle;
    /// <summary>True under the water (no focus, no blade).</summary>
    public bool Submerged { get; private set; }
    /// <summary>True in the air.</summary>
    public bool Flying => Act == DuckAct.Flying;
    /// <summary>True when its feet are in the lake's water (shallow or deep).</summary>
    public bool OnWater => Flock != null && Flock.Depth(GlobalPosition) is WaterDepth.Shallow or WaterDepth.Deep;
    private FlightProjection _projection;
    /// <summary>Height in the air (px).</summary>
    public float Height { get; private set; }
    /// <summary>What it is drawn doing.</summary>
    public PatoFase Fase { get; private set; } = PatoFase.Repouso;
    /// <summary>True once it fell.</summary>
    public bool Dead { get; private set; }
    /// <summary>Times it dived (checks).</summary>
    public int Dives { get; private set; }

    private readonly Queue<Vector2> _way = new();
    private float _sink = -1, _stride, _surface;
    private float _t, _flash, _health = -1, _wait, _dive, _cool, _bubbleT, _flyT, _idleT, _sleepT;
    private bool _fast, _wantFly, _moving;
    private Vector2 _flyDir = Vector2.Up, _last;
    private WaterDepth _depth;

    /// <inheritdoc />
    public string CreatureId { get; set; } = "";
    /// <inheritdoc />
    public float BodyRadius => Settings.BodyRadius;
    /// <inheritdoc />
    public bool CanBeHit => !Dead && Visible && !Submerged && Height <= Settings.FocusMaxHeight && Flock?.Brain.Phase != DuckPhase.Gone;
    /// <inheritdoc />
    public string Kind => "duck";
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

    private DuckSettings Settings => Flock?.Settings ?? DuckSettings.Current;
    private float Health { get => _health < 0 ? Settings.Health : _health; set => _health = value; }

    /// <inheritdoc />
    public override void _Ready() { AddToGroup("creatures"); _t = Phase0; _last = GlobalPosition; }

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

    /// <summary>The alarm reached it: after <paramref name="delay"/> s it waddles to the entry and swims to the open water.</summary>
    public void GoToWater(float delay) { if (Act is DuckAct.Idle or DuckAct.Moving) { Act = DuckAct.Waiting; _wait = delay; _fast = true; } }

    /// <summary>Calm again: it swims to the entry and waddles back to its place.</summary>
    public void GoToBank()
    {
        if (Flock == null || Act is DuckAct.Flying or DuckAct.Diving) return;
        _way.Clear(); _fast = false;
        var here = Flock.TileOf(GlobalPosition);
        foreach (var t in Flock.SwimPath(here, Flock.Entry)) _way.Enqueue(Flock.Px(t) + Jitter());
        foreach (var t in Flock.WalkPath(Flock.Entry, Flock.TileOf(Spot))) _way.Enqueue(Flock.Px(t) + Jitter());
        _way.Enqueue(Spot);
        Act = DuckAct.Moving;
    }

    /// <summary>The flock takes off: it flies that way (a diving duck comes up first).</summary>
    public void TakeOff(Vector2 dir) { _flyDir = dir; _wantFly = true; if (!Submerged) StartFlight(); }

    private void StartFlight() { Act = DuckAct.Flying; _flyT = 0; _way.Clear(); _wantFly = false; }

    private Vector2 Jitter() => new(((Index * 37) % 11 - 5), ((Index * 53) % 9 - 4));

    // after the reaction delay: the way to the entry over the bank, then over the water to the open water
    private void PlanToWater(Vector2 danger)
    {
        if (Flock == null) return;
        _way.Clear();
        var here = Flock.TileOf(GlobalPosition);
        var entry = Flock.Entry;
        if (!Flock.IsWater(here)) foreach (var t in Flock.WalkPath(here, entry)) _way.Enqueue(Flock.Px(t) + Jitter());
        var from = Flock.IsWater(here) ? here : entry;
        foreach (var t in Flock.SwimPath(from, Flock.Refuge(danger, Index))) _way.Enqueue(Flock.Px(t) + Jitter());
        if (_way.Count == 0) _way.Enqueue(Flock.Px(Flock.Refuge(danger, Index))); // no way found: straight to the open water
        Act = DuckAct.Moving;
    }

    /// <summary>Moves and poses the duck for the flock's phase.</summary>
    public void Drive(float dt, DuckFlockBrain brain, Vector2 player, bool playerInWater)
    {
        _t += dt; _flash = Mathf.Max(0, _flash - dt); _cool = Mathf.Max(0, _cool - dt);
        var s = Settings;
        if (Flock == null) return;
        _depth = Flock.Depth(GlobalPosition);
        switch (Act)
        {
            case DuckAct.Idle:
                _idleT += dt;
                // feeding at the reeds or resting; a slow turn now and then (not while it sleeps)
                if (_idleT > 4 + Index && !Flock.Sleeping) { _idleT = 0; Lado = -Lado; }
                if (GlobalPosition.DistanceTo(Spot) > 2) GlobalPosition = GlobalPosition.MoveToward(Spot, s.WalkSpeed * 0.5f * dt);
                break;
            case DuckAct.Waiting:
                _wait -= dt;
                if (_wait <= 0) PlanToWater(player);
                break;
            case DuckAct.Moving:
                Follow(dt, _depth is WaterDepth.Shallow or WaterDepth.Deep ? (_fast ? s.FleeSwimSpeed : s.SwimSpeed) : s.WalkSpeed);
                if (_way.Count == 0) Act = brain.Phase is DuckPhase.Returning or DuckPhase.Rest || !OnWater ? DuckAct.Idle : DuckAct.Floating;
                break;
            case DuckAct.Floating:
                // a slow drift on the water; you in the water close by: dive where it is deep enough, else swim away
                GlobalPosition += new Vector2(Mathf.Sin(_t * 0.7f + Index), Mathf.Cos(_t * 0.5f + Index) * 0.5f) * 3 * dt;
                if (playerInWater && _cool <= 0 && GlobalPosition.DistanceTo(player) <= s.InsistRadius)
                {
                    var here = Flock.TileOf(GlobalPosition);
                    _way.Clear();
                    if (Flock.Lake.CanDive(here.X, here.Y))
                    {
                        foreach (var t in Flock.DivePath(here, Flock.DiveTarget(player))) _way.Enqueue(Flock.Px(t) + Jitter());
                        Act = DuckAct.Diving; _dive = 0; Dives++;
                    }
                    else
                    {
                        foreach (var t in Flock.SwimPath(here, Flock.Refuge(player, Index))) _way.Enqueue(Flock.Px(t) + Jitter());
                        _fast = true; Act = DuckAct.Moving; _cool = 1;
                    }
                }
                if (Mathf.Abs(player.X - GlobalPosition.X) > 2 && playerInWater) Lado = player.X < GlobalPosition.X ? 1 : -1; // it keeps its back to you
                break;
            case DuckAct.Diving:
                _dive += dt;
                Submerged = _dive > 0.25f && _dive < s.DiveSeconds;
                if (_dive > 0.25f) Follow(dt, s.DiveSpeed, turn: false);
                if (Submerged) { _bubbleT -= dt; if (_bubbleT <= 0) { _bubbleT = s.BubbleInterval; Flock.Bubble(GlobalPosition + new Vector2(0, -1)); } }
                if (_dive >= s.DiveSeconds) { Submerged = false; _cool = s.DiveCooldown; Act = DuckAct.Floating; _way.Clear(); if (_wantFly) StartFlight(); }
                break;
            case DuckAct.Flying:
                _flyT += dt;
                Height = brain.HeightAt(_flyT);
                GlobalPosition += _flyDir * s.FlightSpeed * dt * Mathf.Clamp(_flyT / Mathf.Max(0.05f, s.TakeoffSeconds), 0.3f, 1);
                if (Mathf.Abs(_flyDir.X) > 0.1f) Lado = _flyDir.X < 0 ? -1 : 1;
                break;
        }
        // the alarm before it moves: the head up, facing you (the one that heard you shows it first)
        bool spotting = Flock.Spotter == this && brain.Phase is DuckPhase.Wary or DuckPhase.Alarm && Act == DuckAct.Idle;
        if (spotting && Mathf.Abs(player.X - GlobalPosition.X) > 2) Lado = player.X < GlobalPosition.X ? -1 : 1;
        float distance = GlobalPosition.DistanceTo(_last);
        _moving = GlobalPosition.DistanceSquaredTo(_last) > 0.01f;
        if (_moving) _stride = Mathf.PosMod(_stride + distance*Mathf.Tau/12,Mathf.Tau);
        float depth = _depth == WaterDepth.Deep ? s.DeepSinkPx : _depth == WaterDepth.Shallow ? s.ShallowSinkPx : 0;
        _sink = _sink < 0 || Submerged ? depth : Mathf.MoveToward(_sink, depth, dt*28);
        _last = GlobalPosition;
        // Surface on the existing return to Floating. This does not delay focus or movement.
        _surface = Fase == PatoFase.Submerso && !Submerged ? 1 : Mathf.MoveToward(_surface,0,dt*6);
        Fase = PoseNow(brain, spotting);
        _sleepT = Fase == PatoFase.Repouso && Flock.Sleeping ? _sleepT + dt : 0; // T13: lying, then asleep
        if (_sleepT > 0 && SonoArt.Dormindo(_sleepT)) Fase = PatoFase.Dormindo;
        _projection.Update(Act == DuckAct.Flying, _flyDir,dt);
        ZIndex = Height > 1 ? 5 : 0;
        this.RedrawIfOnScreen();
    }

    private void Follow(float dt, float speed, bool turn = true)
    {
        if (_way.Count == 0) return;
        var to = _way.Peek();
        var v = to - GlobalPosition;
        float step = speed * dt;
        if (v.Length() <= step) { GlobalPosition = to; _way.Dequeue(); }
        else GlobalPosition += v.Normalized() * step;
        if (turn && Mathf.Abs(v.X) > 0.5f) Lado = v.X < 0 ? -1 : 1;
    }

    private PatoFase PoseNow(DuckFlockBrain brain, bool spotting)
    {
        if (Act == DuckAct.Flying && Height > 0.5f) return PatoFase.Voando;
        if (Submerged) return PatoFase.Submerso;
        if (Act == DuckAct.Diving) return PatoFase.Mergulho;
        bool water = _depth is WaterDepth.Shallow or WaterDepth.Deep;
        if (spotting || Act == DuckAct.Waiting) return PatoFase.Alerta;
        if (water) return _depth == WaterDepth.Shallow && _moving ? PatoFase.Andando : PatoFase.Nadando;
        if (_moving) return PatoFase.Andando;
        if (Flock!.Sleeping && Act == DuckAct.Idle) return PatoFase.Repouso; // T13: settling down for the night
        if (brain.Phase == DuckPhase.Wary) return Forager && Mathf.Sin(_t * 1.3f + Index) > 0.6f ? PatoFase.Comendo : PatoFase.Repouso; // the others go on
        return Forager && Mathf.Sin(_t * 0.9f + Phase0) > -0.3f ? PatoFase.Comendo : PatoFase.Repouso;
    }

    /// <summary>The pose to draw now (the board, the Inspeção and the checks read it).</summary>
    public PatoPose Pose() => new()
    {
        Fase = Fase, Lado = _projection.Side(Lado), T = _t, Altura = Height, Jade = Rare, Flash = _flash,
        Afunda = Fase == PatoFase.Voando ? 0 : Mathf.Max(0,_sink),
        Rumo = _projection.Direction, Bank = _projection.Bank, Passo = _stride, Imersao = Mathf.Clamp(_dive/.25f,0,1), Retorno = _surface,
        Esteira = _depth == WaterDepth.Deep && _moving,
        Sono = Flock?.SleepRule, Fase0 = Phase0,
    };

    /// <inheritdoc />
    public override void _Draw() => PatoArt.Draw(this, Pose());
}
