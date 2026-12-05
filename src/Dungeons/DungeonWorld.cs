using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using SpiritOfMurin.Caves;
using SpiritOfMurin.Characters;
using SpiritOfMurin.Elements;
using SpiritOfMurin.Game;
using SpiritOfMurin.World;

namespace SpiritOfMurin.Dungeons;

/// <summary>
/// T12 — something E acts on below ground besides the T11 ones (a chest, the shortcut's door, a trap to disarm, the
/// detour's glint, the mark on the cave wall): its name in the target list, the hint at the foot of the screen and how close.
/// </summary>
public interface IPlaceUse
{
    /// <summary>Name in the target list.</summary>
    string UseName { get; }
    /// <summary>The hint ([use] tokens) for the swordsman at <paramref name="at"/>; empty when there is nothing to do.</summary>
    string UseHint(Vector2 at);
    /// <summary>Extra reach (px) beyond the usual interaction radius.</summary>
    float UseReach { get; }
    /// <summary>False when it is not usable now (an open chest, a trap mid-cycle).</summary>
    bool Usable { get; }
}

/// <summary>
/// T12 — the inside of a treasure dungeon (the Masmorra do Eco), built from its <see cref="DungeonLayout"/>: the built rooms
/// (each with its own floor), the walls, the braziers, the stairway back up, the traps, the Estátua da Mestra, the stone
/// gate that lowers when she falls, the chest, the shortcut's door (bolted on the treasure's side), the detour's glint and
/// large vein. It is a <see cref="CaveWorld"/> for the game (same darkness and light, same map frame, same fainting rule);
/// its memory is the place's <see cref="PlaceState"/>: <c>Seen</c> (rooms), <c>Disarmed</c> (traps disarmed or spent),
/// <c>Dead</c> ("sentinela"), <c>Opened</c> ("bau", "atalho"), <c>Collected</c> ("desvio"), <c>Worked</c> (the vein).
/// </summary>
public partial class DungeonWorld : CaveWorld
{
    /// <summary>The dungeon's plan.</summary>
    public DungeonLayout Plan { get; set; } = null!;
    /// <summary>The dungeon's numbers.</summary>
    public DungeonSettings Data { get; set; } = new();

    /// <summary>Raised when a trap's firing reaches the swordsman (one contact per firing).</summary>
    public event Action<DungeonTrap>? TrapHit;
    /// <summary>Raised when a trap starts its warning (the sound).</summary>
    public event Action<DungeonTrap>? TrapWarned;
    /// <summary>Raised when a trap fired its one time ("uma_vez": spent for good).</summary>
    public event Action<DungeonTrap>? TrapSpent;

    /// <summary>The sentinel (null once fallen before).</summary>
    public Sentinel? Guardian { get; private set; }
    /// <summary>The traps.</summary>
    public List<DungeonTrap> TrapNodes { get; } = new();
    /// <summary>The stone gate to the treasure.</summary>
    public DungeonGate Gate { get; private set; } = null!;
    /// <summary>The shortcut's door.</summary>
    public ShortcutDoor Door { get; private set; } = null!;
    /// <summary>T12b: the two watchers and their turns (null in the Masmorra do Eco).</summary>
    public WatcherPair? Watchers { get; private set; }
    /// <summary>T12b: the shadow clock's dial and door (null elsewhere).</summary>
    public ShadowDial? Dial { get; private set; }
    /// <summary>T12b: the shadow door.</summary>
    public ShadowDoor? SunDoor { get; private set; }
    /// <summary>T12b: the Ki groove and its round door.</summary>
    public GrooveFloor? Groove { get; private set; }
    /// <summary>T12b: the round door.</summary>
    public GrooveDoor? RoundDoor { get; private set; }
    /// <summary>T12b: the game's hour (the shadow clock, the light shaft).</summary>
    public Func<float> Hour { get; set; } = () => 12;
    private PointLight2D? _shaft;

    /// <inheritdoc />
    public override void Build()
    {
        var plan = Plan;
        AddChild(new DungeonGround { Plan = plan, ZIndex = -10, Name = "Chao" });
        AddChild(BuildWalls());
        var floor = new Node2D { Name = "Armadilhas", ZIndex = -6 };
        AddChild(floor);
        Objects = new Node2D { YSortEnabled = true, Name = "Objetos" };
        AddChild(Objects);
        // the detour's large vein (the "dungeon" habitat), its work from the place's memory
        foreach (var v in Layout.Veins)
        {
            if (Elements == null) break;
            var def = Underground.LargeVein(Elements, PlaceKind.Dungeon, CaveRoll(v.Id));
            if (def == null) continue;
            State.Worked.TryGetValue(v.Id, out float work);
            var e = new WorldElement { Def = def, PlaceId = $"{PlaceId}/{v.Id}", Variation = (int)(CaveLayout.Hash(Seed, PlaceId + v.Id) % 1000), Work = work, Position = v.At, Name = v.Id.Replace('#', '_') };
            Objects.AddChild(e);
            RaiseVein(e);
        }
        Objects.AddChild(new DungeonStairs { Position = Layout.Exit, Name = "Saida" });
        // the traps (a disarmed or spent one stays so)
        foreach (var t in plan.Traps)
        {
            var def = Data.Trap(t.Def);
            var cycle = new TrapCycle(def, t.At, t.Dir, t.Length, t.Offset);
            if (State.Disarmed.Contains(t.Id)) cycle.Disarm();
            bool flat = def.Kind is "placa" or "vapor" or "desaba"; // T12b: the round and square ones are not turned
            var node = new DungeonTrap { Spot = t, Cycle = cycle, Target = Target, Origin = this, Position = t.At, Rotation = flat ? 0 : t.Dir.Angle(), Name = t.Id.Replace('#', '_') };
            node.Hit += n => TrapHit?.Invoke(n);
            node.Warned += n => TrapWarned?.Invoke(n);
            node.Spent += n => TrapSpent?.Invoke(n);
            (def.Kind is "placa" or "desaba" or "correnteza" or "vapor" ? floor : Objects).AddChild(node);
            TrapNodes.Add(node);
        }
        // the guardians, the gate behind them, the chest, the shortcut's door, the glint (T12b: each dungeon its own ids)
        var ids = Data.Ids;
        bool fallen;
        if (plan.Kind == "sulco") fallen = BuildSulco(floor);
        else
        {
            fallen = State.Dead.Contains("sentinela");
            Guardian = new Sentinel { Def = Data.Sentinel, Target = Target, Position = plan.SentinelAt, HomeAt = GlobalPosition + plan.SentinelAt, CreatureId = $"{PlaceId}/sentinela", Fallen = fallen, Name = "Sentinela" };
            Objects.AddChild(Guardian);
        }
        Gate = new DungeonGate { Size = plan.Gate.Size, Position = plan.Gate.GetCenter(), Open = fallen, Name = "Portao" };
        Objects.AddChild(Gate);
        Objects.AddChild(new DungeonChest { Position = plan.ChestAt, Opened = State.Opened.Contains(ids.Chest), Name = "Bau" });
        Door = new ShortcutDoor { Size = plan.Door.Size, Position = plan.Door.GetCenter(), Inside = plan.DoorInside, Open = State.Opened.Contains(ids.Shortcut), Name = "Atalho" };
        Objects.AddChild(Door);
        if (!State.Collected.Contains(ids.Cache)) Objects.AddChild(new DungeonCache { Position = plan.CacheAt, Name = "Brilho" });
        // the braziers
        if (Data.Light.Braziers)
            foreach (var b in plan.Braziers)
            {
                Objects.AddChild(new Brazier { Position = b, Name = "Braseiro" });
                var l = Plains.SoftLight.Make(Data.Light.BrazierRadius, new Color("#ffb36a"));
                l.Position = b + new Vector2(0, -14); l.Energy = Data.Light.BrazierEnergy;
                AddChild(l);
            }
        EntranceLight = Plains.SoftLight.Make(Settings.Light.EntranceRadius * 0.6f, new Color("#cfe9e2"));
        EntranceLight.Position = Layout.Exit + new Vector2(0, -20);
        AddChild(EntranceLight);
    }

    /// <summary>The swordsman's feet in the dungeon's own coordinates.</summary>
    public Vector2 Local(Vector2 world) => world - GlobalPosition;

    // T12b: the Masmorra do Sulco's own pieces: the landing and the flags, the two watchers and their frieze, the shadow clock
    // and its door, the groove and its round door, the light shaft. Returns true when both watchers fell (the gate is down).
    private bool BuildSulco(Node2D floor)
    {
        var plan = Plan; var ids = Data.Ids; var g = Data.Gates;
        floor.AddChild(new SulcoDecor { Plan = plan, FlagHalf = Data.Trap("desaba").Reach, ZIndex = -1, Name = "Decor" });
        // the watchers
        var defs = new[] { Data.Watchers.Sol, Data.Watchers.Lua };
        var keys = new[] { "vigia_sol", "vigia_lua" };
        var pair = new Watcher[2];
        for (int i = 0; i < 2; i++)
        {
            pair[i] = new Watcher
            {
                Def = defs[i], Index = i, Key = keys[i], Target = Target, Position = plan.WatcherAt[i], HomeAt = GlobalPosition + plan.WatcherAt[i],
                CreatureId = $"{PlaceId}/{keys[i]}", Fallen = State.Dead.Contains(keys[i]), Name = i == 0 ? "VigiaSol" : "VigiaLua",
            };
        }
        Watchers = new WatcherPair { Pair = pair, Def = Data.Watchers, A = plan.WatcherAt[0], B = plan.WatcherAt[1], Name = "Friso" };
        floor.AddChild(Watchers);
        foreach (var w in pair) Objects.AddChild(w);
        // the shadow clock
        bool sunOpen = State.Opened.Contains(ids.Sombra);
        Dial = new ShadowDial { Def = g.Sombra, Hour = Hour, Done = sunOpen, Position = plan.DialAt, ZIndex = -1, Name = "Disco" };
        Objects.AddChild(Dial);
        Objects.AddChild(new ShadowPillar { Position = plan.DialAt, Name = "Pilar" });
        SunDoor = new ShadowDoor { Size = plan.ShadowGate.Size, Position = plan.ShadowGate.GetCenter(), Mark = g.Sombra.DoorMark, Open = sunOpen, Name = "PortaSombra" };
        Objects.AddChild(SunDoor);
        _shaft = Plains.SoftLight.Make(Data.Light.ShaftRadius, new Color("#fff1c8"));
        _shaft.Position = plan.DialAt + new Vector2(0, -10);
        AddChild(_shaft);
        // the groove
        bool grooveOpen = State.Opened.Contains(ids.Sulco);
        Groove = new GrooveFloor { Length = plan.GrooveMouth.Y - plan.GrooveEnd.Y, Done = grooveOpen, Position = plan.GrooveMouth, ZIndex = -1, Name = "Sulco" };
        Objects.AddChild(Groove);
        RoundDoor = new GrooveDoor { Size = plan.GrooveGate.Size, Position = plan.GrooveGate.GetCenter(), Open = grooveOpen, Name = "PortaRedonda" };
        Objects.AddChild(RoundDoor);
        return pair[0].Fallen && pair[1].Fallen || State.Opened.Contains(ids.Gate);
    }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        base._Process(delta);
        if (_shaft == null || Dial == null) return;
        var s = Dial.Shadow();
        _shaft.Energy = Mathf.Lerp(Data.Light.ShaftNight, Data.Light.ShaftDay, s.Day);
        _shaft.Color = s.Day > 0.05f ? new Color("#fff1c8") : new Color("#8fc6ff");
    }
}

/// <summary>T12: the dungeon's floor and walls (each room its own floor; the sentinel's ring), drawn once.</summary>
public partial class DungeonGround : Node2D
{
    /// <summary>The plan.</summary>
    public DungeonLayout Plan { get; set; } = null!;

    /// <inheritdoc />
    public override void _Draw()
    {
        var L = Plan.Map; int c = CaveLayout.Cell;
        DrawRect(new Rect2(L.GridOrigin - new Vector2(600, 600), new Vector2(L.W * c + 1200, L.H * c + 1200)), MasmorraArt.Rocha);
        for (int y = 0; y < L.H; y++)
            for (int x = 0; x < L.W; x++)
            {
                byte v = L.At(x, y);
                float px = L.GridOrigin.X + x * c, py = L.GridOrigin.Y + y * c;
                uint h = (uint)(x * 73856093) ^ (uint)(y * 19349663);
                if (v != CaveLayout.Wall)
                {
                    int room = L.ChamberAt(new Vector2(px + c / 2f, py + c / 2f));
                    MasmorraArt.Piso(this, px, py, c, h, room >= 0 ? L.Chambers[room].Id : "");
                    continue;
                }
                bool face = L.At(x, y + 1) != CaveLayout.Wall;
                bool rim = face || L.At(x, y - 1) != CaveLayout.Wall || L.At(x - 1, y) != CaveLayout.Wall || L.At(x + 1, y) != CaveLayout.Wall;
                if (face || rim) MasmorraArt.Bloco(this, px, py, c, h, face, rim && !face);
            }
        int s = L.IndexOf(ChamberRole.Sentinela);
        if (s >= 0) MasmorraArt.Anel(this, L.Chambers[s].Center, Mathf.Min(L.Chambers[s].Half.X, L.Chambers[s].Half.Y) * 0.8f);
    }
}

/// <summary>T12: the stairway back up to the Gruta do Eco (E: up). A <see cref="CaveExit"/> for the game.</summary>
public partial class DungeonStairs : CaveExit
{
    private float _t;
    /// <inheritdoc />
    public override void _Process(double delta) { _t += (float)delta; QueueRedraw(); }
    /// <inheritdoc />
    public override void _Draw() => MasmorraArt.Escada(this, _t);
}

/// <summary>T12: a brazier (its light is a separate node).</summary>
public partial class Brazier : Node2D
{
    private float _t;
    /// <inheritdoc />
    public override void _Process(double delta) { _t += (float)delta; this.RedrawIfOnScreen(); }
    /// <inheritdoc />
    public override void _Draw() => MasmorraArt.Braseiro(this, _t);
}

/// <summary>
/// T12 — one trap in the dungeon: its <see cref="TrapCycle"/> (the timing and the area), its drawing (<see cref="ArmadilhaArt"/>),
/// its contact with the swordsman (one per firing; a light leap passes over plates) and, with the assist mode, its struck
/// area drawn with the same geometry and times. A disarmable one can be disarmed with [use] during its pause.
/// </summary>
public partial class DungeonTrap : Node2D, IPlaceUse
{
    /// <summary>Its place and kind.</summary>
    public TrapSpot Spot { get; set; } = null!;
    /// <summary>Its timing and area (dungeon-local).</summary>
    public TrapCycle Cycle { get; set; } = null!;
    /// <summary>The swordsman.</summary>
    public Player? Target { get; set; }
    /// <summary>The dungeon (its origin turns world points into the trap's coordinates).</summary>
    public Node2D Origin { get; set; } = null!;
    /// <summary>Raised when a firing reaches the swordsman.</summary>
    public event Action<DungeonTrap>? Hit;
    /// <summary>Raised when the warning starts.</summary>
    public event Action<DungeonTrap>? Warned;
    /// <summary>Raised when a one-time trap is spent.</summary>
    public event Action<DungeonTrap>? Spent;

    private float _t;
    private const float BodyRadius = 5;

    /// <inheritdoc />
    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;
        _t += dt;
        if (Target == null || !IsInstanceValid(Target)) return;
        var me = Target.GlobalPosition - Origin.GlobalPosition;
        bool airborne = Target.Airborne > 0.5f;
        var before = Cycle.Phase;
        bool stepped = Cycle.OnPlate(me) && !airborne;
        if (Cycle.Advance(dt, stepped)) Warned?.Invoke(this);
        if (before != TrapPhase.Spent && Cycle.Phase == TrapPhase.Spent && Spot != null && Cycle.Def.Mode == "uma_vez") Spent?.Invoke(this);
        if (Cycle.TryHit(me, BodyRadius, airborne)) Hit?.Invoke(this);
        // T12b: the surge pushes whoever stands in the channel while it runs
        if (Cycle.Def.Push > 0 && Cycle.Phase == TrapPhase.Active && Cycle.Contains(me, BodyRadius)) Target.MoveAndCollide(Cycle.Dir * Cycle.Def.Push * dt);
        this.RedrawIfOnScreen();
    }

    /// <summary>The drawing's pose now.</summary>
    public ArmadilhaPose Pose() => new()
    {
        Fase = Cycle.Phase switch { TrapPhase.Warn => 1, TrapPhase.Active => 2, TrapPhase.Spent => 3, _ => 0 },
        Aviso = Cycle.WarnProgress, Ativo = Cycle.ActiveProgress, Pausa = Cycle.Phase == TrapPhase.Pause ? Cycle.PhaseTime : 0, T = _t,
    };

    /// <inheritdoc />
    public override void _Draw()
    {
        var d = Cycle.Def;
        var p = Pose();
        // the assist mode: the struck area with the same geometry and times as the damage
        if (Assist.Areas && (Cycle.Phase is TrapPhase.Warn or TrapPhase.Active || Cycle.Hurts))
        {
            var col = new Color(Assist.ThreatC, Cycle.Hurts ? 0.45f : 0.12f + 0.25f * Cycle.WarnProgress);
            if (d.Kind == "desaba") // T12b: the flag's square (the same the fall uses)
            {
                var sq = new Rect2(-d.Reach, -d.Reach, d.Reach * 2, d.Reach * 2);
                DrawRect(sq, col);
                DrawRect(sq, new Color(Assist.ThreatC, 0.85f), false, 1);
            }
            else if (Cycle.Round)
            {
                DrawCircle(Vector2.Zero, d.Reach, col);
                DrawArc(Vector2.Zero, d.Reach, 0, Mathf.Tau, 28, new Color(Assist.ThreatC, 0.85f), 1);
            }
            else
            {
                var r = new Rect2(0, -d.Width / 2, Cycle.Length, d.Width);
                DrawRect(r, col);
                DrawRect(r, new Color(Assist.ThreatC, 0.85f), false, 1);
            }
        }
        switch (d.Kind)
        {
            case "placa": ArmadilhaArt.Placa(this, p, d.Trigger, d.Reach); break;
            case "lamina": ArmadilhaArt.Lamina(this, p, Cycle.Length, d.Width); break;
            case "vapor": VaporArt.Draw(this, p, d.Reach, Spot?.Id.GetHashCode() ?? 0); break; // T12b
            case "desaba": DesabaArt.Draw(this, Cycle.Phase switch { TrapPhase.Warn => 1, TrapPhase.Active => 2, TrapPhase.Pause => 3, _ => 0 },
                Cycle.Phase == TrapPhase.Pause ? Cycle.PhaseTime / Mathf.Max(0.01f, d.Pause) : Cycle.Phase == TrapPhase.Warn ? Cycle.WarnProgress : Cycle.ActiveProgress, d.Reach, _t); break;
            case "correnteza": CorrentezaArt.Draw(this, p, Cycle.Length, d.Width); break;
            default: ArmadilhaArt.Dardo(this, p, Cycle.Length, d.Width); break;
        }
    }

    /// <inheritdoc />
    public string UseName => Cycle.Def.Kind switch
    {
        "placa" => "placa de pressão", "lamina" => "trilho da lâmina", "vapor" => "fresta de vapor", "desaba" => "laje rachada", "correnteza" => "canal", _ => "abertura dos dardos",
    };
    /// <inheritdoc />
    public string UseHint(Vector2 at) => Usable ? Bindings.F("[use] · desarmar (na pausa)") : "";
    /// <inheritdoc />
    public float UseReach => 14;
    /// <inheritdoc />
    public bool Usable => Cycle.CanDisarm;
}

/// <summary>T12: the stone gate between the sentinel's chamber and the treasure: it lowers into the floor when she falls.</summary>
public partial class DungeonGate : StaticBody2D
{
    /// <summary>The gate's size (px).</summary>
    public Vector2 Size { get; set; } = new(14, 52);
    /// <summary>True once down.</summary>
    public bool Open { get; set; }
    private float _down;
    private CollisionShape2D? _shape;

    /// <inheritdoc />
    public override void _Ready()
    {
        CollisionLayer = 1; CollisionMask = 0;
        _shape = new CollisionShape2D { Shape = new RectangleShape2D { Size = Size } };
        AddChild(_shape);
        _down = Open ? 1 : 0;
        if (Open) _shape.SetDeferred(CollisionShape2D.PropertyName.Disabled, true);
    }

    /// <summary>Lowers the gate (the sentinel fell).</summary>
    public void Lower() { Open = true; _shape?.SetDeferred(CollisionShape2D.PropertyName.Disabled, true); }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        if (Open && _down < 1) { _down = Mathf.Min(1, _down + (float)delta / 1.4f); QueueRedraw(); }
    }

    /// <inheritdoc />
    public override void _Draw() => MasmorraArt.Portao(this, Size, _down);
}

/// <summary>
/// T12: the shortcut's door: a stone slab across the tunnel from the treasure down to the anteroom. Its bolt is on the
/// treasure's side (<see cref="Inside"/>): from there [use] unlocks it and it slides into the wall for good; from the
/// anteroom's side it is a smooth slab with nothing to hold.
/// </summary>
public partial class ShortcutDoor : StaticBody2D, IPlaceUse
{
    /// <summary>The door's size (px).</summary>
    public Vector2 Size { get; set; } = new(14, 52);
    /// <summary>The way from the door to its inside (the bolt's side).</summary>
    public Vector2 Inside { get; set; } = Vector2.Right;
    /// <summary>True once unlocked.</summary>
    public bool Open { get; set; }
    private float _open;
    private CollisionShape2D? _shape;

    /// <inheritdoc />
    public override void _Ready()
    {
        CollisionLayer = 1; CollisionMask = 0;
        _shape = new CollisionShape2D { Shape = new RectangleShape2D { Size = Size } };
        AddChild(_shape);
        _open = Open ? 1 : 0;
        if (Open) _shape.SetDeferred(CollisionShape2D.PropertyName.Disabled, true);
    }

    /// <summary>True when a world point is on the bolt's side.</summary>
    public bool OnInside(Vector2 world) => (world - GlobalPosition).Dot(Inside) > 0;

    /// <summary>Unlocks it (it slides into the wall).</summary>
    public void Unlock() { Open = true; _shape?.SetDeferred(CollisionShape2D.PropertyName.Disabled, true); }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        if (Open && _open < 1) { _open = Mathf.Min(1, _open + (float)delta / 1.2f); QueueRedraw(); }
    }

    /// <inheritdoc />
    public override void _Draw() => MasmorraArt.Porta(this, Size, Inside.X >= 0 ? 1 : -1, _open);

    /// <inheritdoc />
    public string UseName => "porta de pedra";
    /// <inheritdoc />
    public string UseHint(Vector2 at) => Open ? "" : OnInside(at) ? Bindings.F("[use] · destrancar a porta") : Bindings.F("[use] · examinar a porta");
    /// <inheritdoc />
    public float UseReach => 16;
    /// <inheritdoc />
    public bool Usable => !Open;
}

/// <summary>T12: the chest in the treasure room (E opens it once: the Moedas, the materials and the fragment together).</summary>
public partial class DungeonChest : Node2D, IPlaceUse
{
    /// <summary>True once opened.</summary>
    public bool Opened { get; set; }
    private float _t;
    /// <inheritdoc />
    public override void _Process(double delta) { _t += (float)delta; this.RedrawIfOnScreen(); }
    /// <inheritdoc />
    public override void _Draw() => MasmorraArt.Bau(this, Opened, _t);
    /// <inheritdoc />
    public string UseName => Opened ? "baú aberto" : "baú";
    /// <inheritdoc />
    public string UseHint(Vector2 at) => Opened ? "" : Bindings.F("[use] · abrir o baú");
    /// <inheritdoc />
    public float UseReach => 10;
    /// <inheritdoc />
    public bool Usable => !Opened;
}

/// <summary>T12: the glint in the detour (E takes it once).</summary>
public partial class DungeonCache : Node2D, IPlaceUse
{
    private float _t;
    /// <inheritdoc />
    public override void _Process(double delta) { _t += (float)delta; this.RedrawIfOnScreen(); }
    /// <inheritdoc />
    public override void _Draw() => MasmorraArt.Brilho(this, _t);
    /// <inheritdoc />
    public string UseName => "algo brilhando";
    /// <inheritdoc />
    public string UseHint(Vector2 at) => Bindings.F("[use] · pegar");
    /// <inheritdoc />
    public float UseReach => 6;
    /// <inheritdoc />
    public bool Usable => true;
}
