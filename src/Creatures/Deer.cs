using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using SpiritOfMurin.Characters;
using SpiritOfMurin.Elements;
using SpiritOfMurin.Plains;

namespace SpiritOfMurin.Creatures;

/// <summary>
/// An animal with a guard the blade glances off (T07 boar, T08e stag): the game reads it to break the guard with the charged
/// Ki or a reinforced strike, to let the weakened Lâmina through at a fraction of its damage, and to show the bar near it
/// while it threatens.
/// </summary>
public interface IGuarded
{
    /// <summary>True while hits glance off (the warning and the charge).</summary>
    bool Guarding { get; }
    /// <summary>True while it warns, charges or recovers (a fight is on: the bar shows beside it).</summary>
    bool Threatening { get; }
    /// <summary>Breaks the guard for a while; true when there was one to break.</summary>
    bool BreakGuard(float seconds);
    /// <summary>A hit that goes through the guard.</summary>
    HitResult ReceiveHitThrough(float damage);
    /// <summary>Health left, exact.</summary>
    float HealthExact { get; }
}

/// <summary>
/// A herd of Cervos da Planície in the Bosque do Orvalho (T08e). It lays its deer round its pasture (7–13, the roles fixed
/// by the seed and the place), drives them with the <see cref="DeerHerdBrain"/> (grazing → the alert spreading → the flight
/// to a walkable way out while the stags hold → gathering → the stags rejoining), chooses the way out on the real ground
/// (deep water and mud from the generator, trunks and rocks from the physics), and keeps what it owns (deer, carcasses) so
/// leaving and coming back rebuilds it the same: same members, same Cervo de Cristal, the dead ones as carcasses.
/// The drawing is <c>src/Elements/Fauna/CervoArt.cs</c>; the numbers <c>assets/data/plains/plains_cervo.json</c>.
/// </summary>
public partial class DeerHerd : Node2D, IRoamingGroup
{
    /// <summary>The herd's place id (<c>deerherd@x,y</c>): the unit of the rare draw.</summary>
    public string HerdId { get; set; } = "";
    /// <summary>The world (seed, state, levels, hour).</summary>
    public PlainsWorld World { get; set; } = null!;
    /// <summary>Who it runs from (the player).</summary>
    public Player? Target { get; set; }
    /// <summary>The numbers.</summary>
    public DeerSettings Settings { get; set; } = DeerSettings.Current;
    /// <summary>The test map's herd: the Cervo de Cristal is always there (to edit its look).</summary>
    public bool ForceRare { get; set; }
    /// <summary>The test map: it ignores the hour (always day).</summary>
    public bool AlwaysDay { get; set; }

    /// <summary>The behaviour.</summary>
    public DeerHerdBrain Brain { get; private set; } = null!;
    /// <summary>The bodies by member index (null when the member is dead).</summary>
    public Deer?[] Bodies { get; private set; } = Array.Empty<Deer?>();
    /// <summary>The Ki glow of the Cervo de Cristal now (0 … 1): faint by day, brighter at dusk when you stand still.</summary>
    public float RareGlow { get; private set; }

    private readonly List<Node> _owned = new();
    private float _stillFor;

    /// <summary>T08f: the hunting wolf the herd is running from now (null: the player, or nobody); its stags charge at it.</summary>
    public Wolf? ThreatWolf { get; private set; }

    /// <summary>A member's id: the herd's place and its index (<c>deer@x,y#2</c>).</summary>
    public string MemberId(int i) => HerdId.Replace("deerherd@", "deer@") + "#" + i;

    /// <summary>A carcass of one of its deer: it goes with the herd when the block unloads.</summary>
    public void Own(Node n) => _owned.Add(n);

    /// <summary>The carcass kind of a role ("deer", "deer_fawn", "deer_stag"): what it gives and how it is drawn.</summary>
    public static string CarcassKind(DeerRole r) => r switch { DeerRole.Stag => "deer_stag", DeerRole.Fawn => "deer_fawn", _ => "deer" };

    /// <inheritdoc />
    public override void _Ready()
    {
        AddToGroup("herds");
        var def = World.Progression != null && World.Progression.Creatures.TryGetValue("deer", out var d) ? d : null;
        int seed = World.Gen.Seed;
        Brain = new DeerHerdBrain(Settings, seed, HerdId, GlobalPosition, m =>
        {
            float hp = Settings.HealthOf(m.Role);
            if (def != null) hp += def.HealthPerLevel * Mathf.Max(0, World.LevelOf("deer", MemberId(m.Index)) - def.MinLevel);
            return hp;
        }, ForceRare);
        Bodies = new Deer?[Brain.Members.Count];
        foreach (var m in Brain.Members)
        {
            string id = MemberId(m.Index);
            bool rare = m.Index == Brain.RareIndex;
            if (World.State.CarcassAt(id) is { } dead)
            {
                Brain.SetDead(m.Index);
                string kind = CarcassKind(m.Role);
                var parts = PlainsWorld.PartsOf(kind, rare).FindAll(p => !World.State.IsPartTaken(id, p));
                if (parts.Count > 0) { var c = new Carcass { CreatureId = id, Kind = kind, Rare = rare, Parts = parts, Position = dead, Name = $"{Safe(id)}_carcass" }; Own(c); World.Objects.CallDeferred(Node.MethodName.AddChild, c); }
                continue;
            }
            Vector2 at = m.Role == DeerRole.Fawn && m.Mother >= 0 ? Brain.Members[m.Mother].Spot + new Vector2(-7, 4) : m.Spot;
            m.Pos = at;
            var b = new Deer { CreatureId = id, Herd = this, Index = m.Index, Role = m.Role, Rare = rare, Level = World.LevelOf("deer", id), Position = at, Name = Safe(id) };
            b.Died += World.Fell; // the carcass, the world state and the hunt's XP, as for any other animal
            Bodies[m.Index] = b; Own(b);
            World.Announce(b);
            World.Objects.CallDeferred(Node.MethodName.AddChild, b);
        }
    }

    private static string Safe(string id) => id.Replace('@', '_').Replace(',', '_').Replace('#', '_');

    /// <inheritdoc />
    public override void _ExitTree()
    {
        foreach (var n in _owned) if (IsInstanceValid(n) && !n.IsQueuedForDeletion()) n.QueueFree();
        _owned.Clear();
    }

    /// <summary>True while one of its living deer is within <paramref name="r"/> of <paramref name="p"/> (it stays loaded).</summary>
    public bool Near(Vector2 p, float r) => Bodies.Any(b => b != null && IsInstanceValid(b) && b.GlobalPosition.DistanceTo(p) <= r);

    /// <summary>Where the herd is now (its living deer's centre).</summary>
    public Vector2 Center => Brain?.GroupCenter() ?? GlobalPosition;

    /// <summary>A member was hit: the whole herd runs at once (no alert to wait for).</summary>
    public void Startle() { if (Target != null) Brain.Bolt(Target.GlobalPosition, ChooseExit); }

    /// <inheritdoc />
    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;
        foreach (var m in Brain.Members)
        {
            var b = Bodies[m.Index];
            if (b == null || !IsInstanceValid(b) || b.IsQueuedForDeletion()) { Bodies[m.Index] = null; continue; }
            if (!b.IsInsideTree()) return; // the bodies enter the tree one frame after the herd
            m.Pos = b.GlobalPosition;
        }
        Vector2 player = Target?.GlobalPosition ?? new Vector2(1e6f, 1e6f);
        var d = Target?.Noise switch { Player.NoiseLevel.Still => Disturbance.Still, Player.NoiseLevel.Sneak => Disturbance.Sneak, Player.NoiseLevel.Loud => Disturbance.Loud, _ => Disturbance.Walk };
        float hour = AlwaysDay ? 12 : World.Hour?.Invoke() ?? -1;
        bool canHit = Target != null && Target.Health > 0 && !Target.Invulnerable;
        // T08f: a hunting wolf nearer than you is the danger the herd sees (loud: a pack on the move); the stags defend against it
        Vector2 c = Brain.GroupCenter();
        // P3: one pass, no LINQ (the nearest; ties keep the first, as OrderBy did)
        ThreatWolf = null;
        float best = Settings.NoticeLoud * 1.6f;
        foreach (var n in GetTree().Cached("wolves"))
        {
            if (n is not Wolf w || !IsInstanceValid(w) || w.Pup || !w.CanBeHit || !w.Pack.Hunting) continue;
            float wd = w.GlobalPosition.DistanceTo(c);
            if (wd < best) { best = wd; ThreatWolf = w; }
        }
        if (ThreatWolf != null && ThreatWolf.GlobalPosition.DistanceTo(c) < player.DistanceTo(c)) { player = ThreatWolf.GlobalPosition; d = Disturbance.Loud; canHit = true; }
        else ThreatWolf = null;
        var steps = Brain.Update(dt, player, d, hour, canHit, ChooseExit);
        foreach (var m in Brain.Members) Bodies[m.Index]?.Drive(dt, steps[m.Index], m);
        UpdateRareGlow(dt, hour, player, d);
    }

    // the Cervo de Cristal's hint: a soft Ki always inside the antlers; at dusk, standing still with it in sight, it rises in threads
    private void UpdateRareGlow(float dt, float hour, Vector2 player, Disturbance d)
    {
        if (Brain.RareIndex < 0 || Bodies[Brain.RareIndex] is not { } rare) { RareGlow = 0; return; }
        bool dusk = hour >= Settings.DuskFrom && hour < Settings.DuskTo;
        bool sees = rare.GlobalPosition.DistanceTo(player) < 420;
        _stillFor = d == Disturbance.Still && sees ? _stillFor + dt : 0;
        float target = dusk ? 0.35f + 0.65f * Mathf.Clamp(_stillFor / Mathf.Max(0.1f, Settings.StillRevealSeconds), 0, 1) : 0.2f;
        RareGlow = Mathf.MoveToward(RareGlow, target, dt * 0.8f);
        rare.KiGlow = RareGlow; rare.Dusk = dusk;
    }

    /// <summary>
    /// The way out (T08e): from the group's centre, it tries <c>exit_directions</c> directions that lead away from the player
    /// and walks each over <c>exit_probe_tiles</c> of the real ground — deep water ends the way, mud and the bank slow it,
    /// trunks and rocks in the line count against it — and takes the freest; the meeting point is <c>retreat_distance</c>
    /// along it, short of any water.
    /// </summary>
    public Vector2 ChooseExit(Vector2 c, Vector2 away)
    {
        var s = Settings;
        int ts = World.Gen.Settings.TileSize, n = Math.Max(4, s.ExitDirections);
        float probe = Mathf.Max(64, s.ExitProbeTiles * ts);
        Vector2 bestDir = away; float best = float.NegativeInfinity, bestReach = probe;
        var space = GetWorld2D().DirectSpaceState;
        for (int k = 0; k < n; k++)
        {
            Vector2 dir = Vector2.Right.Rotated(Mathf.Tau * k / n);
            float dot = dir.Dot(away);
            if (dot < -0.05f) continue;
            float reach = 0, slow = 0;
            for (float t = 8; t <= probe; t += 8)
            {
                var tile = World.Gen.TileOfPixel(c + dir * t);
                var kind = World.Gen.TileAt(tile.X, tile.Y);
                if (kind == TileKind.Water) break;
                if (kind is TileKind.Mud) slow += 0.6f; else if (kind is TileKind.Bank or TileKind.Ford) slow += 0.25f;
                reach = t;
            }
            var hit = space.IntersectRay(PhysicsRayQueryParameters2D.Create(c, c + dir * reach, 1));
            float blocked = hit.Count > 0 ? 1 - ((Vector2)hit["position"]).DistanceTo(c) / Mathf.Max(1, reach) : 0;
            float score = dot * 1.6f + reach / probe * 1.2f - slow / (probe / 8) * 0.6f - blocked * 0.35f;
            if (score > best) { best = score; bestDir = dir; bestReach = reach; }
        }
        float go = Mathf.Min(s.RetreatDistance, Mathf.Max(48, bestReach >= probe ? s.RetreatDistance : bestReach - 20));
        // the meeting point on walkable ground (backs off along the way if it falls in water)
        Vector2 at = c + bestDir * go;
        for (int i = 0; i < 12 && !Walkable(at); i++) at -= bestDir * 16;
        return at;
    }

    /// <summary>True on ground a deer can stand on (everything but deep water), read from the generator (also in unloaded blocks).</summary>
    public bool Walkable(Vector2 p)
    {
        var t = World.Gen.TileOfPixel(p);
        return World.Gen.TileAt(t.X, t.Y) != TileKind.Water;
    }
}

/// <summary>
/// One Cervo da Planície (T08e): a doe, a fawn or an antlered stag, driven by its herd. It can be focused (Space: name, level
/// and temper) and hit; a stag warning or charging takes frontal blows on the antlers. It goes round trunks and rocks and
/// through bushes (which part and shake as it passes) and never into deep water, also beyond the loaded blocks.
/// </summary>
public partial class Deer : CharacterBody2D, IHittable, IDirectionalHit, IGuarded
{
    /// <summary>The herd it belongs to.</summary>
    public DeerHerd Herd { get; set; } = null!;
    /// <summary>Its index in the herd.</summary>
    public int Index { get; set; }
    /// <summary>Its role.</summary>
    public DeerRole Role { get; set; }
    /// <summary>True for the Cervo de Cristal.</summary>
    public bool Rare { get; set; }
    /// <summary>The Ki inside the crystal antlers (0 … 1), set by the herd.</summary>
    public float KiGlow { get; set; }
    /// <summary>True in the dusk hours (the rare's hint rises in threads).</summary>
    public bool Dusk { get; set; }
    /// <summary>Raised when its charge reaches the player.</summary>
    public event Action<Deer>? HitPlayer;
    /// <summary>Raised when a hit glances off its antlers.</summary>
    public event Action<Deer>? Deflected;

    private float _t, _flash, _spark;
    private Vector2 _lastVel;

    /// <inheritdoc />
    public string CreatureId { get; set; } = "";
    /// <inheritdoc />
    public float BodyRadius => Herd.Settings.RadiusOf(Role);
    /// <inheritdoc />
    public bool CanBeHit => Member.Alive;
    /// <inheritdoc />
    public string Kind => "deer";
    /// <inheritdoc />
    public int Level { get; set; } = 4;
    /// <inheritdoc />
    public int HealthLeft => Mathf.CeilToInt(Mathf.Max(0, Member.Health) - 0.001f);
    /// <inheritdoc />
    public int HealthMax => Mathf.CeilToInt(Member.HealthMax);
    /// <inheritdoc />
    public float HealthExact => Mathf.Max(0, Member.Health);
    /// <inheritdoc />
    public event Action<IHittable, Vector2>? Died;

    /// <summary>Its member in the herd's brain.</summary>
    public DeerMember Member => Herd.Brain.Members[Index];
    /// <summary>The carcass kind it leaves ("deer", "deer_fawn", "deer_stag").</summary>
    public string CarcassKind => DeerHerd.CarcassKind(Role);
    /// <summary>The name in the focus line.</summary>
    public string DisplayName => Rare ? "Cervo de Cristal" : Role switch { DeerRole.Stag => "Cervo (macho)", DeerRole.Fawn => "Filhote de cervo", _ => "Cerva" };
    /// <summary>The temper in the focus line.</summary>
    public string Temper => Role == DeerRole.Stag ? "Defensor" : "Arisco";
    /// <summary>True while it holds a defender's post (prints sink deeper).</summary>
    public bool Holding => Member.State is DeerState.Hold or DeerState.Warn;
    /// <summary>The way it moved last (its prints follow it).</summary>
    public Vector2 LastVelocity => _lastVel;

    /// <inheritdoc />
    public bool Guarding => !Herd.Brain.Vulnerable(Index);
    /// <inheritdoc />
    public bool Threatening => Member.State is DeerState.Warn or DeerState.Charge or DeerState.Recover;

    /// <inheritdoc />
    public override void _Ready()
    {
        CollisionLayer = 4; CollisionMask = 1 | PlainsWorld.WaterLayer; // trunks, rocks and loaded deep water block it; bushes do not
        AddChild(new CollisionShape2D { Shape = new CircleShape2D { Radius = Role == DeerRole.Fawn ? 3 : 5 } });
        AddToGroup("creatures"); AddToGroup("deer");
        _t = Index * 0.37f;
    }

    /// <summary>Moves it for its herd's step this frame.</summary>
    public void Drive(float dt, DeerHerdBrain.Step step, DeerMember m)
    {
        _t += dt; _flash = Mathf.Max(0, _flash - dt); _spark = Mathf.Max(0, _spark - dt);
        if (!m.Alive) return;
        if (m.State == DeerState.Charge)
        {
            Velocity = step.Velocity;
            var col = MoveAndCollide(Velocity * dt);
            if (col != null || !Herd.Walkable(GlobalPosition + Velocity.Normalized() * 8)) Herd.Brain.NotifyBlocked(Index);
        }
        else
        {
            Vector2 wish = step.Velocity;
            if (!Threatening && !Holding && m.State is not (DeerState.Rest or DeerState.Dead))
            {
                Vector2 repel = Vector2.Zero;
                foreach (var deer in Herd.Bodies)
                {
                    if (deer == null || deer == this || !IsInstanceValid(deer) || deer.IsQueuedForDeletion() || !deer.CanBeHit) continue;
                    var gap = GlobalPosition - deer.GlobalPosition;
                    float space = BodyRadius + deer.BodyRadius + 10;
                    if (gap.LengthSquared() >= space*space) continue;
                    var away = gap.LengthSquared() < .01f ? (Index < deer.Index ? Vector2.Left : Vector2.Right) : gap.Normalized();
                    repel += away * (space-gap.Length());
                }
                if (repel.LengthSquared() > 1)
                    wish = (wish+repel*3).LimitLength(Mathf.Max(16,wish.Length()));
            }
            Velocity = Steer(wish);
            MoveAndSlide();
        }
        _lastVel = Velocity;
        if (step.HitPlayer && Herd.ThreatWolf is { } wolf && IsInstanceValid(wolf))
        {
            // T08f: the stag's charge against a wolf of the pack
            wolf.ReceiveHitFrom(Herd.Settings.ContactDamage * 1.5f, GlobalPosition);
        }
        else if (step.HitPlayer && Herd.Target != null)
        {
            var def = Herd.World.Progression != null && Herd.World.Progression.Creatures.TryGetValue("deer", out var d) ? d : null;
            float dmg = Herd.Settings.ContactDamage + (def == null ? 0 : Mathf.Floor(def.DamagePerLevel * Mathf.Max(0, Level - def.MinLevel)));
            if (Herd.Target.TakeDamage(dmg, GlobalPosition - m.Facing * 10)) HitPlayer?.Invoke(this);
        }
        this.RedrawIfOnScreen();
    }

    /// <summary>
    /// Goes round a trunk, a rock or the water's edge: when the way ahead is blocked it tries the way turned 30°, 60°, 90° and
    /// 120° to either side (the side nearer its goal first) and takes the first one free; bushes have no body.
    /// </summary>
    private Vector2 Steer(Vector2 v)
    {
        if (v.LengthSquared() < 1) return v;
        var probe = v.Normalized() * 12;
        if (Free(probe)) return v;
        int side = (Index & 1) == 0 ? 1 : -1;
        for (int deg = 30; deg <= 120; deg += 30) // P3: no arrays per call (same angles, same order)
            for (int turn = 0; turn < 2; turn++)
            {
                var w = v.Rotated(Mathf.DegToRad(deg * (turn == 0 ? side : -side)));
                if (Free(w.Normalized() * 12)) return w;
            }
        return Vector2.Zero;
    }

    private bool Free(Vector2 probe) => !TestMove(GlobalTransform, probe) && Herd.Walkable(GlobalPosition + probe);

    /// <inheritdoc />
    public HitResult ReceiveHit(float damage) => ReceiveHitFrom(damage, GlobalPosition - Member.Facing * 10);

    /// <inheritdoc />
    public HitResult ReceiveHitFrom(float damage, Vector2 from) => Hit(damage, from, false);

    /// <inheritdoc />
    public HitResult ReceiveHitThrough(float damage) => Hit(damage, GlobalPosition - Member.Facing * 10, true);

    private HitResult Hit(float damage, Vector2 from, bool through)
    {
        var r = Herd.Brain.TakeHit(Index, damage, from, through);
        if (r == HitResult.Killed) { Herd.Startle(); Died?.Invoke(this, GlobalPosition); }
        else if (r == HitResult.Damaged) { _flash = 0.25f; Herd.Startle(); }
        else if (r == HitResult.Deflected) { _spark = 0.3f; Deflected?.Invoke(this); }
        return r;
    }

    /// <summary>T08f: true once a wolf's bite killed it (no hunting XP for the player; the carcass stays for whoever comes).</summary>
    public bool ByPredator { get; private set; }

    /// <summary>T08f: a wolf's bite (the antlers do not turn it; the herd bolts).</summary>
    public HitResult BittenBy(float damage, Vector2 from)
    {
        ByPredator = true;
        var r = Hit(damage, from, true);
        if (r != HitResult.Killed) ByPredator = false;
        return r;
    }

    /// <inheritdoc />
    public bool BreakGuard(float seconds) { bool b = Herd.Brain.Break(Index, seconds); if (b) _spark = 0.3f; return b; }

    /// <summary>The drawing's pose now (also the Inspeção's and the test map's).</summary>
    public CervoPose Pose() => PoseOf(Role, Velocity.LengthSquared()>4 && Member.State is DeerState.Graze or DeerState.Look or DeerState.Gather ? DeerState.Step : Member.State, Member.Facing, _t, Velocity.LengthSquared() > 4, Rare, KiGlow, Dusk, _flash, _spark, Member.StateTime, Herd.Settings, Member.Travel, Member.ExtraRecover);

    /// <summary>The drawing's pose for a role and a state.</summary>
    /// <remarks>Atelier 05: the warning's head and hooves follow the aim's lock (<c>warn_track_fraction</c>), the antlers tilt
    /// with the facing's up/down part, the charge's progress is the distance run (<paramref name="travel"/>, or the seconds),
    /// and the recovery lasts <c>recover_seconds</c> plus what a hit or a broken guard added (<paramref name="extra"/>).</remarks>
    public static CervoPose PoseOf(DeerRole role, DeerState st, Vector2 facing, float t, bool moving, bool rare, float glow, bool dusk, float flash, float spark, float stateTime, DeerSettings s, float travel = -1, float extra = 0) => new()
    {
        Papel = role switch { DeerRole.Stag => CervoPapel.Macho, DeerRole.Fawn => CervoPapel.Filhote, _ => CervoPapel.Femea },
        Fase = st switch
        {
            DeerState.Graze => CervoFase.Pastando,
            DeerState.Look => CervoFase.Olhando,
            DeerState.Step or DeerState.Return => CervoFase.Andando,
            DeerState.CatchUp => CervoFase.Trotando,
            DeerState.Rest => CervoFase.Deitado,
            DeerState.Alert or DeerState.Gather => CervoFase.Alerta,
            DeerState.Flee or DeerState.Withdraw => moving ? CervoFase.Correndo : CervoFase.Alerta,
            DeerState.Hold => moving ? CervoFase.Trotando : CervoFase.Firme,
            DeerState.Warn => CervoFase.Aviso,
            DeerState.Charge => CervoFase.Investida,
            DeerState.Recover => CervoFase.Recuperando,
            DeerState.Dead => CervoFase.Morto,
            _ => CervoFase.Olhando,
        },
        Lado = facing.X < 0 ? -1 : 1,
        // A live charge starts with planted hooves, independently of the idle clock.
        T = t,
        ChargeTime = st == DeerState.Charge ? (travel >= 0 ? travel / Mathf.Max(1, s.ChargeSpeed) : stateTime) : null,
        Cristal = rare, Brilho = glow, Entardecer = dusk, Flash = flash, Faisca = spark,
        Aviso = st == DeerState.Warn ? Mathf.Clamp(stateTime / Mathf.Max(0.05f, s.WarnSeconds), 0, 1) : 0,
        Trava = s.WarnTrackFraction,
        AlertTime = st == DeerState.Alert ? stateTime : 1,
        Mira = facing.LengthSquared() > 0.01f ? facing.Normalized().Y : 0,
        Progresso = st switch
        {
            DeerState.Charge => travel >= 0 ? Mathf.Clamp(travel / Mathf.Max(1, s.ChargeDistance), 0, 1) : Mathf.Clamp(stateTime * s.ChargeSpeed / Mathf.Max(1, s.ChargeDistance), 0, 1),
            DeerState.Recover => Mathf.Clamp(stateTime / Mathf.Max(0.05f, s.RecoverSeconds + extra), 0, 1),
            _ => 0,
        },
        Forma = s.Shape.ToForma(),
    };

    private int _artSide = 1;

    /// <inheritdoc />
    public override void _Draw()
    {
        var m = Member;
        if (SpiritOfMurin.Game.Assist.Areas && Role == DeerRole.Stag) DrawAssist(m);
        var pose = Pose();
        if (Mathf.Abs(m.Facing.X) > .05f) _artSide = pose.Lado;
        pose.Lado = _artSide;
        pose.Rim = FaunaAmbiente.Rim;
        pose.Dry = m.State == DeerState.Warn && !CervoArt.Travado(pose) && FaunaAmbiente.Dry(Herd.World?.Gen, GlobalPosition);
        if (m.Mother >= 0 && m.Mother < Herd.Brain.Members.Count && Herd.Brain.Members[m.Mother] is { Alive: true } mother)
            pose.MotherBehind = (mother.Pos.X - m.Pos.X) * _artSide < 0;
        CervoArt.Draw(this, pose);
        if (m.State == DeerState.Warn && FaunaSettings.Current.ThreatMark) // T08f: the red ! over the stag about to charge
            AmeacaArt.Draw(this, new Vector2(_artSide * 12, -42), Mathf.Clamp(m.StateTime / Mathf.Max(0.05f, Herd.Settings.WarnSeconds), 0, 1));
    }

    // the assist mode (Esc → Modo de assistência): the charge's corridor from the brain's own numbers, as for the boar
    private void DrawAssist(DeerMember m)
    {
        var s = Herd.Settings;
        float half = s.ChargeHitRadius;
        if (m.State == DeerState.Warn)
        {
            float k = Mathf.Clamp(m.StateTime / Mathf.Max(0.01f, s.WarnSeconds), 0, 1);
            var pts = SpiritOfMurin.Game.Assist.Corridor(Vector2.Zero, m.Facing, s.ChargeDistance, half);
            for (int i = 0; i < 4; i++) SpiritOfMurin.Game.Assist.Line(this, pts[i], pts[(i + 1) % 4], new Color(SpiritOfMurin.Game.Assist.ThreatC, 0.9f), 1, 4);
            DrawColoredPolygon(SpiritOfMurin.Game.Assist.Corridor(Vector2.Zero, m.Facing, Mathf.Max(1, s.ChargeDistance * k), half), new Color(SpiritOfMurin.Game.Assist.ThreatC, 0.2f));
            DrawArc(Vector2.Zero, 18, 0, Mathf.Tau, 20, new Color(SpiritOfMurin.Game.Assist.GuardC, 0.8f), 2); // the antlers turn blows now
        }
        else if (m.State == DeerState.Charge)
        {
            var pts = SpiritOfMurin.Game.Assist.Corridor(Vector2.Zero, m.Facing, Mathf.Max(8, s.ChargeDistance - m.Travel), half);
            DrawColoredPolygon(pts, new Color(SpiritOfMurin.Game.Assist.ThreatC, 0.45f));
            for (int i = 0; i < 4; i++) DrawLine(pts[i], pts[(i + 1) % 4], SpiritOfMurin.Game.Assist.ThreatC, 3);
        }
        else if (m.State == DeerState.Recover)
            SpiritOfMurin.Game.Assist.Arc(this, Vector2.Zero, 0, Mathf.Pi, 18 + 4 * Mathf.Sin(m.StateTime * 8), new Color(SpiritOfMurin.Game.Assist.OpenC, 0.9f), 2, 4);
        else if (m.State == DeerState.Hold)
            SpiritOfMurin.Game.Assist.Arc(this, Vector2.Zero, m.Facing.Angle(), 0.7f, s.ThreatDistance, new Color(SpiritOfMurin.Game.Assist.GuardC, 0.35f), 1, 4); // how close it lets you come
    }
}
