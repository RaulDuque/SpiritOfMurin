using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using SpiritOfMurin.Characters;
using SpiritOfMurin.Creatures;
using SpiritOfMurin.Elements;
using SpiritOfMurin.World;

namespace SpiritOfMurin.Caves;

/// <summary>
/// T11 — the inside of one cave (the scene a place opens, <c>res://src/Caves/Caverna.tscn</c>): built from its plan
/// (<see cref="CaveLayout"/>) when the swordsman goes in, laid far from the surface. The stone, the walls that collide,
/// the pools with their drips, the chips toward the vein, the daylight at the entrance, the exit, the seal of the deep
/// passage, the dead end's reward, the large veins (worked like any rock) and the creatures (the dead ones stay dead). Its
/// memory is the place's <see cref="PlaceState"/>: <c>Worked</c> (veins), <c>Collected</c> (the reward), <c>Dead</c>,
/// <c>Seen</c> (the chambers found, the seal examined).
/// </summary>
public partial class CaveWorld : Node2D
{
    /// <summary>The place's id ("gruta_do_eco", "caverna@tx,ty").</summary>
    public string PlaceId { get; set; } = "";
    /// <summary>The cave's name.</summary>
    public string CaveName { get; set; } = "";
    /// <summary>The seal of its deep passage ("ki", "desmoronamento", "grade").</summary>
    public string Seal { get; set; } = "ki";
    /// <summary>T12b: true when the deep passage's seal is replaced by the Masmorra do Sulco's directional slab (no grate).</summary>
    public bool SealReplaced { get; set; }
    /// <summary>The plan.</summary>
    public CaveLayout Layout { get; set; } = null!;
    /// <summary>The numbers.</summary>
    public CaveSettings Settings { get; set; } = new();
    /// <summary>The place's memory.</summary>
    public PlaceState State { get; set; } = new();
    /// <summary>The elements (the large veins).</summary>
    public ElementCatalog? Elements { get; set; }
    /// <summary>The journey's seed.</summary>
    public int Seed { get; set; }
    /// <summary>The swordsman.</summary>
    public Player? Target { get; set; }
    /// <summary>True when the swordsman makes noise (the bats).</summary>
    public Func<bool>? Noise { get; set; }
    /// <summary>T12: the slab of its deep passage answers to the groove (its passage leads to a dungeon); the lair's wall shows the whole mark.</summary>
    public bool SealGuided { get; set; }
    /// <summary>T12: the groove's cup side (−1 left, +1 right).</summary>
    public int SealSide { get; set; } = -1;
    /// <summary>T12: the gap carved so far (0 → 1).</summary>
    public float SealCarved { get; set; }
    /// <summary>T12: the slab already open.</summary>
    public bool SealOpen { get; set; }

    /// <summary>A drop just hit the water at this point (the game plays the drip, softer when far).</summary>
    public Action<Vector2>? DripLanded { get; set; }

    /// <summary>Raised for each large vein made (the game hooks its pickaxe work and its yield).</summary>
    public event Action<WorldElement>? VeinSpawned;
    /// <summary>Raised for each creature made (the game hooks its blows and its death).</summary>
    public event Action<CaveCreature>? CreatureSpawned;

    /// <summary>T12: raises <see cref="VeinSpawned"/> (a subclass's own veins).</summary>
    protected void RaiseVein(WorldElement e) => VeinSpawned?.Invoke(e);

    /// <summary>The y-sorted layer: the swordsman, the creatures, the veins, the seal.</summary>
    public Node2D Objects { get; protected set; } = null!;
    /// <summary>The daylight at the entrance.</summary>
    public PointLight2D EntranceLight { get; protected set; } = null!;
    /// <summary>The exit (world px).</summary>
    public Vector2 ExitAt => GlobalPosition + Layout.Exit;
    /// <summary>Where the swordsman appears (world px).</summary>
    public Vector2 SpawnAt => GlobalPosition + Layout.Spawn;

    /// <summary>The chamber that holds a world point, or -1.</summary>
    public int ChamberAt(Vector2 world) => Layout.ChamberAt(world - GlobalPosition);

    /// <summary>The colour of the first vein's ore (the chips on its way).</summary>
    public Color VeinColor { get; private set; } = new("#b0a07a");

    /// <summary>Builds everything from the plan. Call once, after it entered the tree.</summary>
    public virtual void Build()
    {
        AddChild(new CaveGround { Layout = Layout, ZIndex = -10, Name = "Chao" });
        AddChild(BuildWalls());
        Objects = new Node2D { YSortEnabled = true, Name = "Objetos" };
        AddChild(Objects);
        // the large veins (the pack's large deposits of the "caverna" habitat), their work from the place's memory
        foreach (var v in Layout.Veins)
        {
            if (Elements == null) break;
            var def = Underground.LargeVein(Elements, PlaceKind.Caverna, CaveRoll(v.Id));
            if (def == null) continue;
            if (v.Id == "veio#0") VeinColor = def.LookC("vein", "#b0a07a");
            State.Worked.TryGetValue(v.Id, out float work);
            var e = new WorldElement { Def = def, PlaceId = $"{PlaceId}/{v.Id}", Variation = (int)(CaveLayout.Hash(Seed, PlaceId + v.Id) % 1000), Work = work, Position = v.At, Name = v.Id.Replace('#', '_') };
            Objects.AddChild(e);
            VeinSpawned?.Invoke(e);
        }
        AddChild(new CaveWater { Layout = Layout, Settings = Settings.Sound, Chips = VeinColor, Seed = Seed, Landed = p => DripLanded?.Invoke(GlobalPosition + p), ZIndex = -9, Name = "Agua" });
        Objects.AddChild(new CaveExit { Position = Layout.Exit, Name = "Saida" });
        if (!SealReplaced) // T12b: the cave the seed chose for the Masmorra do Sulco has the directional slab instead (added by the game)
        Objects.AddChild(new CaveSeal { Kind = Seal, Dir = Layout.SealDir, Examined = State.Seen.Contains("selo"), Position = Layout.Seal + Layout.SealDir * 16, Name = "Selo",
            Guided = SealGuided, Lado = SealSide, Riscado = SealCarved, Opened = SealOpen });
        if (SealGuided && WallMarkAt() is { } mark) Objects.AddChild(new CaveWallMark { Lado = SealSide, Position = mark, Name = "MarcaParede" });
        if (!State.Collected.Contains("beco")) Objects.AddChild(new CaveReward { Position = Layout.Reward, Name = "Beco" });
        foreach (var c in Layout.Creatures)
        {
            if (State.Dead.Contains(c.Id) || !Settings.Species.TryGetValue(c.Species, out var def)) continue;
            int span = Math.Max(0, def.LevelMax - def.LevelMin);
            var cc = new CaveCreature
            {
                Species = c.Species, Def = def, Target = Target, HomeAt = GlobalPosition + c.At, Position = c.At, Noise = Noise, Light = Settings.Light,
                CreatureId = $"{PlaceId}/{c.Id}", Level = def.LevelMin + (int)(CaveLayout.Hash(Seed, PlaceId + c.Id) % (uint)(span + 1)), Name = c.Id.Replace('#', '_'),
            };
            Objects.AddChild(cc);
            CreatureSpawned?.Invoke(cc);
        }
        EntranceLight = Plains.SoftLight.Make(Settings.Light.EntranceRadius, new Color("#ffe9c4"));
        EntranceLight.Position = Layout.Exit + new Vector2(0, -24);
        AddChild(EntranceLight);
    }

    /// <summary>T12: where the whole mark is carved: on the lair's upper wall (the first wall straight above its centre), or null.</summary>
    public Vector2? WallMarkAt()
    {
        int lair = Layout.IndexOf(ChamberRole.Toca);
        if (lair < 0) return null;
        var c = Layout.Chambers[lair].Center;
        for (float y = 0; y < Layout.Chambers[lair].Radius * 2; y += CaveLayout.Cell)
        {
            var p = c + new Vector2(0, -y);
            if (Layout.Under(p) == CaveLayout.Wall) return p + new Vector2(0, CaveLayout.Cell + 14);
        }
        return null;
    }

    /// <summary>A fixed number in [0, 1) for this cave and a salt.</summary>
    public float CaveRoll(string salt) => (CaveLayout.Hash(Seed, PlaceId + "|" + salt) & 0xFFFFFF) / 16777216f;

    // the walls that touch the floor collide (rows of them merged into rectangles); the rock beyond is only dark
    protected StaticBody2D BuildWalls()
    {
        var body = new StaticBody2D { Name = "Paredes", CollisionLayer = 1, CollisionMask = 0 };
        var L = Layout;
        int c = CaveLayout.Cell;
        bool Edge(int x, int y)
        {
            if (L.At(x, y) != CaveLayout.Wall) return false;
            for (int dy = -1; dy <= 1; dy++) for (int dx = -1; dx <= 1; dx++) if (L.At(x + dx, y + dy) != CaveLayout.Wall) return true;
            return false;
        }
        for (int y = -1; y <= L.H; y++)
        {
            int start = int.MinValue;
            for (int x = -1; x <= L.W + 1; x++)
            {
                bool e = x <= L.W && Edge(x, y);
                if (e && start == int.MinValue) start = x;
                if (!e && start != int.MinValue)
                {
                    float x0 = L.GridOrigin.X + start * c, w = (x - start) * c;
                    body.AddChild(new CollisionShape2D { Position = new Vector2(x0 + w / 2, L.GridOrigin.Y + y * c + c / 2f), Shape = new RectangleShape2D { Size = new Vector2(w, c) } });
                    start = int.MinValue;
                }
            }
        }
        return body;
    }
}

/// <summary>T11: the cave's stone and walls, drawn once (the light and the darkness do the rest).</summary>
public partial class CaveGround : Node2D
{
    /// <summary>The plan.</summary>
    public CaveLayout Layout { get; set; } = null!;

    /// <inheritdoc />
    public override void _Draw()
    {
        var L = Layout; int c = CaveLayout.Cell;
        DrawRect(new Rect2(L.GridOrigin - new Vector2(600, 600), new Vector2(L.W * c + 1200, L.H * c + 1200)), CavernaArt.Rocha);
        for (int y = 0; y < L.H; y++)
            for (int x = 0; x < L.W; x++)
            {
                byte v = L.At(x, y);
                float px = L.GridOrigin.X + x * c, py = L.GridOrigin.Y + y * c;
                uint h = (uint)(x * 73856093) ^ (uint)(y * 19349663);
                if (v != CaveLayout.Wall) { CavernaArt.Chao(this, px, py, c, h); continue; }
                bool face = L.At(x, y + 1) != CaveLayout.Wall;
                bool rim = face || L.At(x, y - 1) != CaveLayout.Wall || L.At(x - 1, y) != CaveLayout.Wall || L.At(x + 1, y) != CaveLayout.Wall;
                if (face || rim) CavernaArt.Parede(this, px, py, c, h, face, rim && !face);
            }
    }
}

/// <summary>T11: the pools (glints), the drips falling into them, and the stone chips toward the vein.</summary>
public partial class CaveWater : Node2D
{
    /// <summary>The plan.</summary>
    public CaveLayout Layout { get; set; } = null!;
    /// <summary>The drips' timing.</summary>
    public CaveSoundDef Settings { get; set; } = new();
    /// <summary>The chips' colour (the vein's).</summary>
    public Color Chips { get; set; }
    /// <summary>The seed (the drips' rhythm).</summary>
    public int Seed { get; set; }
    /// <summary>A drop landed at this local point.</summary>
    public Action<Vector2>? Landed { get; set; }

    private readonly List<Vector2I> _pool = new();
    private float[] _next = Array.Empty<float>(), _fall = Array.Empty<float>();
    private float _time;
    private readonly Random _rnd = new();

    /// <inheritdoc />
    public override void _Ready()
    {
        for (int y = 0; y < Layout.H; y++) for (int x = 0; x < Layout.W; x++) if (Layout.At(x, y) == CaveLayout.Pool) _pool.Add(new Vector2I(x, y));
        _next = Layout.Drips.Select((_, i) => 0.5f + i * 0.7f + (Seed % 7) * 0.1f).ToArray();
        _fall = new float[Layout.Drips.Count];
        for (int i = 0; i < _fall.Length; i++) _fall[i] = -1;
    }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        float dt = (float)delta;
        _time += dt;
        for (int i = 0; i < _next.Length; i++)
        {
            if (_fall[i] >= 0)
            {
                float before = _fall[i];
                _fall[i] += dt / 0.6f;
                if (before < 0.7f && _fall[i] >= 0.7f) Landed?.Invoke(Layout.Drips[i]);
                if (_fall[i] >= 1) _fall[i] = -1;
                continue;
            }
            _next[i] -= dt;
            if (_next[i] <= 0) { _fall[i] = 0; _next[i] = Settings.DripMin + (float)_rnd.NextDouble() * Mathf.Max(0, Settings.DripMax - Settings.DripMin); }
        }
        QueueRedraw();
    }

    /// <inheritdoc />
    public override void _Draw()
    {
        int c = CaveLayout.Cell;
        foreach (var p in _pool)
            CavernaArt.Poca(this, Layout.GridOrigin.X + p.X * c, Layout.GridOrigin.Y + p.Y * c, c, (uint)(p.X * 73856093) ^ (uint)(p.Y * 19349663), _time);
        for (int i = 0; i < Layout.Chips.Count; i++) CavernaArt.Lasca(this, Layout.Chips[i], Chips, i);
        for (int i = 0; i < _fall.Length; i++) if (_fall[i] >= 0) CavernaArt.Gota(this, Layout.Drips[i], _fall[i]);
    }
}

/// <summary>T11: the exit inside (E: back to the Planície by the same mouth); the daylight comes in here.</summary>
public partial class CaveExit : Node2D
{
    private float _t;
    /// <inheritdoc />
    public override void _Process(double delta) { _t += (float)delta; QueueRedraw(); }
    /// <inheritdoc />
    public override void _Draw()
    {
        // a pale slab of daylight on the floor, brighter at the opening, and two arrows pointing out
        for (int i = 0; i < 5; i++) DrawRect(new Rect2(-14 + i, -18 + i * 5, 28 - i * 2, 5), new Color("#ffe9c4", 0.10f + 0.05f * i));
        float k = 0.5f + 0.5f * Mathf.Sin(_t * 2.4f);
        var a = new Color("#ffe9c4", 0.45f + 0.35f * k);
        for (int j = 0; j < 2; j++) { float y = -6 + j * 6; DrawRect(new Rect2(-3, y, 6, 1), a); DrawRect(new Rect2(-2, y + 1, 4, 1), a); DrawRect(new Rect2(-1, y + 2, 2, 1), a); }
    }
}

/// <summary>
/// T11: the seal of the deep passage (E examines it: a clue, on the map too). It blocks the way. T12: when the passage leads
/// to a known dungeon (the Gruta do Eco's slab), the slab is <see cref="Guided"/>: its groove has a broken stretch the blade
/// carves closed, and Ki given by the cup's side runs along it; the whole groove opens the slab (it sinks into the floor).
/// </summary>
public partial class CaveSeal : StaticBody2D
{
    /// <summary>"ki", "desmoronamento" or "grade".</summary>
    public string Kind { get; set; } = "ki";
    /// <summary>The way the passage goes.</summary>
    public Vector2 Dir { get; set; } = Vector2.Up;
    /// <summary>True once examined (the mark shines brighter).</summary>
    public bool Examined { get; set; }
    /// <summary>T12: true when this slab answers to the groove (its passage leads to a dungeon of this journey).</summary>
    public bool Guided { get; set; }
    /// <summary>T12: the side the groove starts (the cup): −1 left, +1 right.</summary>
    public int Lado { get; set; } = -1;
    /// <summary>T12: the gap carved (0 → 1).</summary>
    public float Riscado { get; set; }
    /// <summary>T12: true once open (it lets the swordsman down).</summary>
    public bool Opened { get; set; }
    private float _t, _light = -1, _stop = 1, _open;
    private bool _reverse;
    private CollisionShape2D? _shape;
    /// <inheritdoc />
    public override void _Ready()
    {
        CollisionLayer = 1; CollisionMask = 0;
        _shape = new CollisionShape2D { Shape = new CircleShape2D { Radius = 18 }, Position = new Vector2(0, -6) };
        AddChild(_shape);
        if (Opened) { _open = 1; _shape.SetDeferred(CollisionShape2D.PropertyName.Disabled, true); }
    }

    /// <summary>T12: the light runs in the groove from the cup (or from the ring, <paramref name="fromCup"/> false) and stops at <paramref name="stopAt"/> (1 = all the way).</summary>
    public void Run(bool fromCup, float stopAt) { _light = 0; _reverse = !fromCup; _stop = Mathf.Clamp(stopAt, 0, 1); }

    /// <summary>T12: the slab opens (sinks into the floor) and lets the swordsman pass.</summary>
    public void OpenUp() { Opened = true; _shape?.SetDeferred(CollisionShape2D.PropertyName.Disabled, true); }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        float dt = (float)delta;
        _t += dt;
        if (_light >= 0) { _light += dt / 0.9f; if (_light > _stop + 0.6f) _light = -1; }
        if (Opened && _open < 1) _open = Mathf.Min(1, _open + dt / 1.6f);
        QueueRedraw();
    }

    /// <inheritdoc />
    public override void _Draw()
    {
        if (!Guided) { CavernaArt.Selo(this, Kind, _t, Examined); return; }
        LajeArt.Laje(this, new LajeEstado { Lado = Lado, Riscado = Riscado, Luz = Mathf.Max(0, _light), Contrario = _reverse, Para = _stop, Aberta = _open, Examinada = Examined, T = _t });
    }
}

/// <summary>
/// T12: the mark carved on the lair's wall in a cave whose slab answers to the groove: the same groove, whole, starting in a
/// small cup; now and then a faint light runs along it from the cup to the ring. E looks at it closely (a note).
/// </summary>
public partial class CaveWallMark : Node2D, SpiritOfMurin.Dungeons.IPlaceUse
{
    /// <summary>The cup's side: −1 left, +1 right.</summary>
    public int Lado { get; set; } = -1;
    private float _t;
    /// <inheritdoc />
    public override void _Process(double delta) { _t += (float)delta; this.RedrawIfOnScreen(); }
    /// <inheritdoc />
    public override void _Draw() => LajeArt.MarcaParede(this, Lado, _t);
    /// <inheritdoc />
    public string UseName => "marca na parede";
    /// <inheritdoc />
    public string UseHint(Vector2 at) => Game.Bindings.F("[use] · olhar a marca de perto");
    /// <inheritdoc />
    public float UseReach => 18;
    /// <inheritdoc />
    public bool Usable => true;
}

/// <summary>T11: the dead end's reward (E takes it, once: <c>PlaceState.Collected</c> "beco").</summary>
public partial class CaveReward : Node2D
{
    private float _t;
    /// <inheritdoc />
    public override void _Process(double delta) { _t += (float)delta; QueueRedraw(); }
    /// <inheritdoc />
    public override void _Draw() => CavernaArt.Recompensa(this, _t);
}
