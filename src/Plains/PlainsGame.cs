using System.Collections.Generic;
using System.Linq;
using Godot;
using SpiritOfMurin.Elements;
using SpiritOfMurin.Characters;
using SpiritOfMurin.Caves;
using SpiritOfMurin.Creatures;
using SpiritOfMurin.Items;
using SpiritOfMurin.Progression;
using SpiritOfMurin.Save;
using SpiritOfMurin.Audio;
using SpiritOfMurin.Combat;
using SpiritOfMurin.Vale;
using SpiritOfMurin.Game;

namespace SpiritOfMurin.Plains;

/// <summary>
/// The Planície Verdejante (main scene, F5). A title menu offers Continuar (the last meditation) or
/// Novo jogo; a new journey wakes with empty hands at the clearing by the creek. The world is generated
/// by seed in chunks around the character. E picks up, examines tracks, skins and butchers (K skins with
/// Ki), cooks at the campfire and meditates on the mat (which writes the journey). I opens the inventory
/// (use, equip, craft), C the character sheet (level, XP, attributes, proficiencies), Space focuses the
/// nearest animal (name, level, temper), H uses a herb from the Bolsa Simples. In the campaign this
/// awakening follows the prologue's defeat; here it opens directly.
/// Command line (after <c>--</c>): <c>--seed=N</c>, <c>--new</c> / <c>--continue</c> (skip the title),
/// <c>--save=user://file.json</c> (another save file, for tests).
/// </summary>
public partial class PlainsGame : Node2D, IMapSource
{
    // ------------------------------------------------------------------ map (campaign delivery 3)

    /// <summary>Chunks the swordsman has entered (the map shows only these). Saved with the journey.</summary>
    public HashSet<Vector2I> Explored { get; } = new();
    /// <summary>Animals seen (within <c>seen_radius</c>) or whose trail was examined (T07): the map shows only these boars.</summary>
    public HashSet<string> SeenAnimals { get; } = new();
    /// <inheritdoc />
    public List<Vector2> MapMarkers { get; } = new();
    /// <inheritdoc />
    public Vector2 MapPlayer => Player.GlobalPosition;
    /// <inheritdoc />
    public Vector2 MapFacing => Player.Facing;
    /// <inheritdoc />
    public string MapTitle => InCave ? $"{Cave!.CaveName} · {(Cave is SpiritOfMurin.Dungeons.DungeonWorld ? "salas descobertas" : "câmaras descobertas")}" : $"Planície Verdejante · semente {SeedInUse}";
    /// <inheritdoc />
    public string MapLegend => "Chão: relva · areia: margem · azul: água e vau · marrom: lamaçal · verde-escuro: arbustos";
    /// <inheritdoc />
    public IReadOnlyList<MapIcon> LegendIcons => _legendIcons ??= new[] { MapIcon.Player, MapIcon.Campfire, MapIcon.Mat, MapIcon.Burrow, MapIcon.Boar, MapIcon.Herb, MapIcon.Coins, MapIcon.Vein, MapIcon.Cave, MapIcon.Village, MapIcon.Marker, MapIcon.Clue }
        .Where(i => i switch { MapIcon.Burrow => HudSettings.Current.MapIcons.Dens, MapIcon.Herb => HudSettings.Current.MapIcons.Herbs, _ => true }).ToArray(); // T13: no legend line for a picture the map does not draw
    private MapIcon[]? _legendIcons;
    /// <inheritdoc />
    public string MapWhere
    {
        get
        {
            if (Laboratory) return "Laboratório de testes";
            if (InCave) return CaveWhere(); // T11
            Vector2 p = Player.GlobalPosition, home = Gen.StartPixel;
            int steps = Mathf.RoundToInt(p.DistanceTo(home) / Gen.Settings.TileSize);
            string from = steps < 6 ? "Na clareira onde você acordou" : $"A {steps} passos a {Compass(p - home)} da clareira";
            string ground = TileUnder(p) switch { TileKind.Water => "na água", TileKind.Ford => "no vau do riacho", TileKind.Bank => "na margem do riacho", TileKind.Mud => "no lamaçal", TileKind.BushGrass => "entre arbustos", _ => "na relva" };
            return $"Planície Verdejante. {from}, {ground}, olhando para {Compass(Player.Facing)}.";
        }
    }
    /// <inheritdoc />
    public IReadOnlyList<MapNote> MapNotes => Clues.Select(c => new MapNote("Pista", c.Text, false,
        c.At.Length == 2 ? new Vector2(c.At[0], c.At[1]) : null, c.Toward.Length == 2 ? new Vector2(c.Toward[0], c.Toward[1]) : null, true)).ToList();
    // ------------------------------------------------------------------ ambience (pedido 13 = campaign delivery 4)

    /// <summary>The ambience numbers.</summary>
    public AmbientSettings Ambient { get; private set; } = new();
    /// <summary>Day and night (tints the world, not the HUD).</summary>
    public DayNight Sky { get; private set; } = null!;
    /// <summary>The leaves in the gusts.</summary>
    public LeafFx Leaves { get; private set; } = null!;
    /// <summary>The flocks of birds.</summary>
    public Birds Flocks { get; private set; } = null!;
    /// <summary>The ripples in shallow water.</summary>
    public Ripples Ripples { get; private set; } = null!;
    /// <summary>The faint light around the swordsman at night.</summary>
    public PointLight2D PlayerLight { get; private set; } = null!;

    private void SetupAmbience(SaveData? d, SaveData? awaken)
    {
        Sky = new DayNight { Settings = Ambient, Name = "DiaNoite", Hour = d != null && awaken == null && d.Hour >= 0 ? d.Hour : Ambient.StartHour };
        AddChild(Sky);
        GetNode<Node2D>("World").AddChild(new PlainsShadows { Game = this, ZIndex = -6 });
        Leaves = new LeafFx { Settings = Ambient, Around = Player, ZIndex = 15, Name = "Folhas" };
        Flocks = new Birds { Settings = Ambient, Around = Player, Sky = Sky, ZIndex = 30, Name = "Passaros" };
        Ripples = new Ripples { ZIndex = -4, Name = "Ondinhas" };
        foreach (var n in new Node[] { Leaves, Flocks, Ripples }) GetNode<Node2D>("World").AddChild(n);
        if (Laboratory)
        {
            Leaves.Hide();
            Leaves.SetProcess(false);
            Flocks.Hide();
            Flocks.SetProcess(false);
        }
        PlayerLight = SoftLight.Make(Ambient.NightLight.PlayerRadius, new Color("#e8ecff"));
        PlayerLight.Position = new Vector2(0, -14);
        Player.AddChild(PlayerLight);
        Sky.Advance(0);
        SetupWater(); // T09
    }

    // the hour, the lights by it, the wind's clock, the slow and rippling shallow water, the HUD's clock
    private void UpdateAmbience(float dt)
    {
        Sky.Advance(dt);
        Wind.T += dt;
        float dark = Sky.Darkness;
        PlayerLight.Energy = Ambient.NightLight.PlayerEnergy * dark;
        foreach (var f in World.Objects.GetChildren().OfType<Campfire>()) f.SetNight(dark, Ambient.NightLight.CampfireRadius, Ambient.NightLight.CampfireEnergy);
        UpdateWeather(dt); // T09: before the water, so the rain's dots and the wind are this frame's
        if (!InCave) UpdateWater(dt); // T09: the depth under the feet, the step's speed, the ripples, the plants' contacts, the fish (T11: not below)
        Hud.SetTime(Sky.Phase, Sky.Clock, Sky.Hour);
    }

    private bool _waterWalkTold, _swimTold;

    // pedido 14.3: Shift over deep water walks on it spending Ki; otherwise (or with no Ki) the character swims
    private void UpdateDeepWater(bool deep, float dt)
    {
        var before = Player.OnWater;
        bool shift = !Player.InputLocked && InputMap.HasAction("sneak") && Input.IsActionPressed("sneak");
        var (state, ki) = WaterRules.Step(deep, shift, Player.Ki, dt, before, Ambient.DeepWater);
        Player.Ki = ki; Player.OnWater = state;
        if (state == before) return;
        if (state == WaterState.Walk && !_waterWalkTold) { _waterWalkTold = true; Hud.Toast($"Andando sobre a água: o Ki se esvai ({Ambient.DeepWater.WalkKiPerSecond:0}/s). Solte Shift para nadar."); }
        else if (state == WaterState.Swim && before == WaterState.Walk && Player.Ki <= 0.01f) Hud.Toast("O Ki acabou: você afunda e nada devagar.");
        else if (state == WaterState.Swim && before == WaterState.None && !_swimTold) { _swimTold = true; Hud.Toast("Água funda: você nada devagar e não ataca. Segure Shift (com Ki) para andar sobre a água."); }
    }

    /// <summary>The journey's money (Moedas), saved with it.</summary>
    public Wallet Wallet { get; } = new();

    /// <summary>Receives coins (the base for merchants later); shows "+N moedas".</summary>
    public int ReceiveCoins(int amount, string why = "")
    {
        int total = Wallet.Receive(amount);
        if (amount > 0) { Feed?.Add("coins", "moedas", amount); Hud.Log($"+{amount} moedas{(why.Length > 0 ? " (" + why + ")" : "")}   (tem {total})"); }
        return total;
    }

    /// <summary>Spends coins; refuses (and says so) when the balance is short. Returns true when paid.</summary>
    public bool SpendCoins(int amount, string what = "")
    {
        if (Wallet.Spend(amount, out string why)) { Hud.Toast($"−{amount} moedas{(what.Length > 0 ? " (" + what + ")" : "")}   (tem {Wallet.Coins})"); return true; }
        Hud.Toast(why); return false;
    }

    /// <summary>Clues found in the Planície (saved with the journey).</summary>
    public List<Clue> Clues { get; } = new();

    /// <summary>Notes a clue in the map's notebook (one per id; an id seen again moves to the end with the new words).</summary>
    public void AddClue(string id, string text, Vector2 at, Vector2? toward = null)
    {
        Clues.RemoveAll(c => c.Id == id);
        Clues.Add(new Clue { Id = id, Text = text, At = new[] { at.X, at.Y }, Toward = toward is { } t ? new[] { t.X, t.Y } : System.Array.Empty<float>() });
    }

    private TileKind TileUnder(Vector2 p)
    {
        int n = Gen.Settings.ChunkTiles, ts = Gen.Settings.TileSize;
        var c = Gen.ChunkOfPixel(p);
        if (!_mapChunks.TryGetValue(c, out var data)) _mapChunks[c] = data = Gen.GenerateChunk(c);
        int lx = Mathf.Clamp(Mathf.FloorToInt(p.X / ts) - c.X * n, 0, n - 1), ly = Mathf.Clamp(Mathf.FloorToInt(p.Y / ts) - c.Y * n, 0, n - 1);
        return data[lx, ly];
    }

    private readonly Dictionary<Vector2I, ImageTexture> _mapTex = new();
    /// <summary>The pause menu and the map.</summary>
    public GamePanels Panels { get; private set; } = null!;
    private readonly Dictionary<Vector2I, ChunkData> _mapChunks = new();

    private static Color TileColor(TileKind k) => k switch
    {
        TileKind.Water => new Color("#5f8a8a"), TileKind.Ford => new Color("#86a8a0"), TileKind.Bank => new Color("#c4b48a"),
        TileKind.Mud => new Color("#8a6f4c"), TileKind.BushGrass => new Color("#6f8a55"), _ => new Color("#a8ae7e"),
    };

    /// <inheritdoc />
    public void DrawMap(MapView v)
    {
        if (InCave) { DrawCaveMap(v); return; } // T11: below, the cave's own map
        int n = Gen.Settings.ChunkTiles, ts = Gen.Settings.TileSize;
        foreach (var c in Explored)
        {
            if (!_mapTex.TryGetValue(c, out var tex))
            {
                if (!_mapChunks.TryGetValue(c, out var data)) _mapChunks[c] = data = Gen.GenerateChunk(c);
                var img = Image.CreateEmpty(n, n, false, Image.Format.Rgba8);
                for (int ly = 0; ly < n; ly++)
                    for (int lx = 0; lx < n; lx++)
                    {
                        var k = data[lx, ly];
                        var col = TileColor(k);
                        // T09: a lake has its own blue on the map and the minimap (plains_worldgen.json → lakes → map_deep / map_shallow)
                        if (k is TileKind.Water or TileKind.Ford && Gen.LakeAt(c.X * n + lx, c.Y * n + ly) is { } seen)
                        {
                            col = new Color(k == TileKind.Water ? Gen.Settings.Lakes.MapDeep : Gen.Settings.Lakes.MapShallow);
                            _mapLakes.Add(seen.Id); // T13: a lake whose water you have seen shows whole on the map
                        }
                        img.SetPixel(lx, ly, col);
                    }
                _mapTex[c] = tex = ImageTexture.CreateFromImage(img);
            }
            v.WorldTexture(new Vector2(c.X * n * ts, c.Y * n * ts), new Vector2(n * ts, n * ts), tex);
        }
        DrawSeenLakes(v, n, ts);
        var shown = HudSettings.Current.MapIcons; // T13: the dens and the herbs have no picture unless plains_hud.json → map_icons asks
        foreach (var c in Explored)
            foreach (var f in _mapChunks[c].Features)
                switch (f.Kind)
                {
                    // each kind of place has its own picture (pedido 14.2; drawn in Game/MapIcons.cs)
                    case FeatureKind.Campfire: v.WorldIcon(f.Position, MapIcon.Campfire); break;
                    case FeatureKind.MeditationMat: v.WorldIcon(f.Position, MapIcon.Mat); break;
                    case FeatureKind.Burrow: if (shown.Dens) v.WorldIcon(f.Position, MapIcon.Burrow); break;
                    case FeatureKind.Boar: if (BoarOnMap(f)) v.WorldIcon(f.Position, MapIcon.Boar); break;
                    case FeatureKind.Herb: if (shown.Herbs && !World.State.IsCollected(f.Id)) v.WorldIcon(f.Position, MapIcon.Herb); break;
                    case FeatureKind.CoinPouch: if (!World.State.IsCollected(f.Id)) v.WorldIcon(f.Position, MapIcon.Coins); break;
                }
        DrawDigMap(v); // T10: the veins uncovered (only the confirmed ones)
        DrawCaveMouths(v); // T11: the mouths found, with their names
        DrawPlacedFires(v); // T19: the fires you built
        DrawVillageMap(v); // T15: the Cais da Lanterna, once found
        v.WorldLabel(Gen.StartPixel + new Vector2(0, -40), Laboratory ? "origem" : "clareira", MapView.Ink);
        // T09: the lakes get their name; T13: once any of their water is on the map (a vast lake's middle is rarely walked),
        // over the north shore, with the size class's name ("lago grande", "lago vasto")
        foreach (var id in _mapLakes)
            if (Gen.LakeById(id) is { } lake)
                v.WorldLabel(lake.CentrePixel(ts) + new Vector2(0, -lake.EdgeAt(-Mathf.Pi / 2) * ts - 20), lake.MapLabel, MapView.Ink);
    }

    // T13: the lakes seen, in the chunks you never walked: only their water (the land stays blank), so a big lake you saw
    // from one shore shows its whole outline; built once per chunk, from the lake's own shape (no chunk is generated)
    private readonly HashSet<string> _mapLakes = new();
    private readonly Dictionary<Vector2I, ImageTexture?> _mapLakeTex = new();
    private void DrawSeenLakes(MapView v, int n, int ts)
    {
        var deep = new Color(Gen.Settings.Lakes.MapDeep);
        var shallow = new Color(Gen.Settings.Lakes.MapShallow);
        foreach (var id in _mapLakes)
        {
            if (Gen.LakeById(id) is not { } lake) continue;
            float r = lake.Reach;
            var c0 = Gen.ChunkOfTile(Mathf.FloorToInt(lake.Centre.X - r), Mathf.FloorToInt(lake.Centre.Y - r));
            var c1 = Gen.ChunkOfTile(Mathf.FloorToInt(lake.Centre.X + r), Mathf.FloorToInt(lake.Centre.Y + r));
            for (int cy = c0.Y; cy <= c1.Y; cy++)
                for (int cx = c0.X; cx <= c1.X; cx++)
                {
                    var c = new Vector2I(cx, cy);
                    if (Explored.Contains(c)) continue;
                    if (!_mapLakeTex.TryGetValue(c, out var tex))
                    {
                        Image? img = null;
                        for (int ly = 0; ly < n; ly++)
                            for (int lx = 0; lx < n; lx++)
                            {
                                var d = lake.DepthAt(c.X * n + lx, c.Y * n + ly);
                                if (d is not (WaterDepth.Deep or WaterDepth.Shallow)) continue;
                                img ??= Image.CreateEmpty(n, n, false, Image.Format.Rgba8);
                                img.SetPixel(lx, ly, d == WaterDepth.Deep ? deep : shallow);
                            }
                        _mapLakeTex[c] = tex = img == null ? null : ImageTexture.CreateFromImage(img);
                    }
                    if (tex != null) v.WorldTexture(new Vector2(c.X * n * ts, c.Y * n * ts), new Vector2(n * ts, n * ts), tex);
                }
        }
    }

    /// <summary>True when the boar of <paramref name="f"/> shows on the map (T07): seen or tracked, and still alive.</summary>
    public bool BoarOnMap(Feature f)
    {
        string id = PlainsGenerator.CreatureIdOf(f);
        return (SeenAnimals.Contains(id) || World.State.IsTrailExamined($"trail@{f.Tile.X},{f.Tile.Y}")) && World.State.CarcassAt(id) == null;
    }

    /// <summary>The map zoom when it opens.</summary>
    public const float MapZoomDefault = 0.12f;

    /// <summary>How the scene starts.</summary>
    public enum StartMode { Title, New, Continue, Awaken }

    /// <summary>For <see cref="StartMode.Awaken"/>: the prologue's journey the swordsman wakes from (its book; its items are lost).</summary>
    public SaveData? AwakenFrom { get; set; }

    /// <summary>For <see cref="StartMode.Continue"/> from the campaign: the journey already read.</summary>
    public SaveData? Preloaded { get; set; }

    /// <summary>The Livro de Técnicas (from the prologue; the techniques it learned are sealed after the awakening).</summary>
    public List<BookEntry> Book { get; private set; } = new();

    /// <summary>The prologue techniques in force (sealed until the unlock level, then weakened).</summary>
    public TechniqueSet Tech { get; private set; } = null!;

    /// <summary>Sound (optional: the scene may have none).</summary>
    public Sfx? Sfx { get; private set; }

    /// <summary>True when this journey came from the prologue (its equipment was lost once, at the awakening).</summary>
    public bool LossApplied { get; private set; }

    /// <summary>True once the weakened techniques came back.</summary>
    public bool TechniquesReturned { get; private set; }

    /// <summary>World seed for a new journey; 0 = a new random seed each time.</summary>
    [Export] public int Seed { get; set; }
    /// <summary>Rabbit tuning resource.</summary>
    [Export] public RabbitTuning? RabbitTuning { get; set; }
    /// <summary>Boar tuning resource.</summary>
    [Export] public BoarTuning? BoarTuning { get; set; }
    /// <summary>Pixels within which E reaches a thing on the ground.</summary>
    [Export] public float InteractRadius { get; set; } = 26f;
    /// <summary>Pixels within which Space focuses an animal.</summary>
    [Export] public float FocusRadius { get; set; } = 170f;
    /// <summary>Show the waking overlay (tests turn it off).</summary>
    [Export] public bool ShowIntro { get; set; } = true;
    /// <summary>Start with the title menu, or go straight to a new or a continued journey.</summary>
    [Export] public StartMode Start { get; set; } = StartMode.Title;
    /// <summary>The save file.</summary>
    [Export] public string SavePath { get; set; } = SaveGame.DefaultPath;

    /// <summary>The seed in use.</summary>
    public int SeedInUse { get; private set; }
    /// <summary>The generator (null until the journey starts).</summary>
    public PlainsGenerator Gen { get; private set; } = null!;
    /// <summary>The streamed world.</summary>
    public PlainsWorld World { get; private set; } = null!;
    /// <summary>The character.</summary>
    public Player Player { get; private set; } = null!;
    /// <summary>What the character carries.</summary>
    public Inventory Inventory { get; } = new();
    /// <summary>Items and recipes.</summary>
    public ItemCatalog Catalog { get; private set; } = null!;
    /// <summary>Progression numbers.</summary>
    public ProgressionData Data { get; private set; } = null!;
    /// <summary>Level, XP, points, attributes.</summary>
    public PlayerStats Stats { get; private set; } = null!;
    /// <summary>The damage numbers of the assist mode.</summary>
    public CombatText Numbers { get; private set; } = null!;
    /// <summary>The world's elements (trees, rocks, bamboo, bushes) from assets/data/elements (pedido 14, Entrega 5).</summary>
    public ElementCatalog Elements { get; private set; } = new();
    /// <summary>What was just gained, over the head (T06).</summary>
    public GainFeed Feed { get; private set; } = null!;
    /// <summary>The ring and the list when several things are within reach of E (T06).</summary>
    public TargetMarker Target { get; private set; } = null!;
    /// <summary>Which of the things within reach E acts on (T06).</summary>
    public TargetChoice Choice { get; } = new();
    private readonly List<Node2D> _targets = new();
    private HashSet<string> _craftable = new();
    /// <summary>The item in the hand (its id), or "" with empty hands.</summary>
    public string EquippedItem { get; private set; } = "";
    /// <summary>Proficiencies.</summary>
    public Proficiencies Skills { get; private set; } = null!;
    /// <summary>The screen layer.</summary>
    public PlainsHud Hud { get; private set; } = null!;
    /// <summary>Current Ki.</summary>
    public float Ki { get => Player.Ki; private set => Player.Ki = value; }
    /// <summary>True once a journey (new or continued) is running.</summary>
    public bool Started { get; private set; }
    /// <summary>Where the last meditation was (Continuar and fainting wake here).</summary>
    public Vector2 Spot { get; private set; }
    /// <summary>The animal in focus, or null.</summary>
    public IHittable? Focused { get; private set; }

    private readonly HashSet<string> _crafted = new();
    private int _lastSwing = -1;
    private readonly HashSet<string> _hitThisSwing = new();
    private Vector2I _lastChunk = new(int.MinValue, 0);
    private float _faintTimer;
    private SaveData? _saved;
    private SaveStatus _saveStatus;
    private string _loadMessage = "";
    private bool _confirmNew;
    private float _riseHintAt, _riseClock;
    private bool _returnOnStart;
    private bool _rising;

    /// <summary>True while the swordsman still lies on the ground after the awakening.</summary>
    public bool LyingDown => Player.Lying > 0;

    // ------------------------------------------------------------------ start

    /// <summary>Picks the seed: command line, then the exported value, then a fresh one.</summary>
    public static int ResolveSeed(int exported)
    {
        foreach (string a in Args())
            if (a.StartsWith("--seed=") && int.TryParse(a["--seed=".Length..], out int s) && s != 0) return s;
        if (exported != 0) return exported;
        return (int)(PlainsGenerator.Hash((int)Time.GetTicksUsec(), (int)(Time.GetUnixTimeFromSystem() % 100000), 0, 1) % 999_999u) + 1;
    }

    private static IEnumerable<string> Args() => OS.GetCmdlineUserArgs().Concat(OS.GetCmdlineArgs());

    /// <inheritdoc />
    public override void _Ready()
    {
        foreach (string a in Args())
        {
            if (a == "--new") Start = StartMode.New;
            else if (a == "--continue") Start = StartMode.Continue;
            else if (a.StartsWith("--save=")) SavePath = a["--save=".Length..];
            else if (a == "--mapa-testes") TestMap = true;
            else if (a == "--galeria") { TestMap = true; Gallery = true; } // the Painel's "Galeria de elementos" (as from the title)
        }
        if (TestMap)
        {
            Start = StartMode.New;
            SavePath = TestMapSave;
            Seed = TestMapSeed;
            ShowIntro = false;
            SaveGame.Erase(TestMapSave);
        }
        Catalog = ItemCatalog.Load();
        LoadEquipmentData(); // T18
        LoadBonusData(); // T18c: the materials and the rarity
        Data = ProgressionData.Load();
        World = GetNode<PlainsWorld>("World");
        Player = GetNode<Player>("World/Objects/Player");
        Hud = GetNode<PlainsHud>("Hud");
        Stats = new PlayerStats(Data, Player.Tuning.MaxHealth);
        WireBonus(); // T18c: the derived numbers read the active pieces' bonus
        Skills = new Proficiencies(Data);
        Player.Equipped = Player.Weapon.None;
        Player.InputLocked = true;
        Player.Visible = false; // nothing of the world shows behind the title
        Sfx = GetNodeOrNull<Sfx>("Sfx");
        Tech = new TechniqueSet(TechniqueData.Load());
        Player.Tech = Tech;
        Player.LockTarget = () => Focused as Node2D;
        if (Preloaded != null) (_saveStatus, _saved) = (SaveStatus.Ok, Preloaded);
        else { var loaded = SaveGame.Load(SavePath); (_saveStatus, _saved, _loadMessage) = (loaded.Status, loaded.Data, loaded.Message); } // Atelier 06: main, else the previous copy
        Inventory.Changed += (id, _) => OnInventoryChanged(id); // T18b: the units follow the bag (before the rows are drawn)
        Inventory.Changed += (_, _) => { if (Started) RefreshRows(); };
        Player.Hurt += _ => { if (Started) WearClothes(); }; // T18b: a hit that landed wears what is worn
        Player.Parried += _ => { if (Started) WearParried(); }; // T18b: a parried strike wears the blade by half
        if (Start == StartMode.Awaken && AwakenFrom != null) Begin(null, AwakenFrom);
        else if (Start == StartMode.Continue && _saved != null) Begin(_saved);
        else if (Start == StartMode.New || (Start == StartMode.Continue && _saved == null)) Begin(null);
        else ShowTitle();
    }

    private void ShowTitle()
    {
        _confirmNew = false;
        var opts = new List<PlainsHud.Row>();
        string msg = _loadMessage; // Atelier 06
        if (_saved != null)
        {
            string when = System.DateTime.TryParse(_saved.SavedAt, out var t) ? t.ToString("dd/MM 'às' HH:mm") : _saved.SavedAt;
            opts.Add(new PlainsHud.Row(false, "continue", $"Continuar  (meditou em {when} · Nv {_saved.Level} · semente {_saved.Seed})", "", true));
        }
        opts.Add(new PlainsHud.Row(false, "new", "Novo jogo", "", true));
        Hud.ShowTitle(opts, msg);
    }

    private void TitleChoose()
    {
        var id = Hud.TitleRows[Hud.TitleSelected].Id;
        switch (id)
        {
            case "continue": Hud.ShowTitle(null); Begin(_saved); break;
            case "new" when (_saved != null || _saveStatus == SaveStatus.Damaged) && !_confirmNew:
                _confirmNew = true;
                Hud.ShowTitle(new() { new(false, "keep", "Não, manter a jornada", "", true), new(false, "erase", "Sim, começar de novo", "", true) },
                    "Começar uma nova jornada? A jornada salva e a cópia anterior serão apagadas.", "Novo jogo");
                break;
            case "new": Hud.ShowTitle(null); Begin(null); break;
            case "keep": ShowTitle(); break;
            case "erase": SaveGame.Erase(SavePath); _saved = null; _saveStatus = SaveStatus.None; _loadMessage = ""; Hud.ShowTitle(null); Begin(null); break;
        }
    }

    /// <summary>Starts the journey: a new one (null), the saved one, or the awakening after the prologue (<paramref name="awaken"/>).</summary>
    public void Begin(SaveData? d, SaveData? awaken = null)
    {
        if (Started) return;
        Started = true;
        SeedInUse = d?.Seed ?? ResolveSeed(Seed);
        Gen = new PlainsGenerator(SeedInUse, PlainsGenSettings.Load(), empty: Laboratory);
        if (Laboratory && Exercise is { } subject)
            Gen.AddStamp(new Vector2I(5, 0), TileKind.Grass, new[] { (subject, new Vector2(16, 16)) });
        if (Gallery) StampTestArea(); // the test map's square of clean grass, before any chunk is made
        var state = new WorldState();
        World.Objects = GetNode<Node2D>("World/Objects");
        World.Player = Player;
        World.RabbitTuning = RabbitTuning ?? new RabbitTuning();
        World.BoarTuning = BoarTuning ?? new BoarTuning();
        World.Progression = Data;
        World.Hour = () => Sky?.Hour ?? -1; // T08a: the pheasants feed by day
        Ambient = AmbientSettings.Load();
        Wind.Def = Ambient.Wind;
        World.Ambient = Ambient;
        Elements = ElementCatalog.Load();
        World.Elements = Elements;
        World.ElementSpawned += e => e.UsedUp += OnElementUsedUp;
        World.Setup(Gen, state);
        SetupAmbience(d, awaken);
        World.CreatureSpawned += OnCreatureSpawned;
        World.CreatureDied += OnCreatureDied;
        Player.BladeActive += OnBlade;
        Numbers = new CombatText { Name = "NumerosDeDano" }; GetNode<Node2D>("World").AddChild(Numbers);
        Player.Hurt += a => Numbers.Taken(Player.GlobalPosition + new Vector2(8, -44), a);
        Feed = new GainFeed { Name = "Ganhos", Around = Player }; GetNode<Node2D>("World").AddChild(Feed);
        Feed.Log.Window = HudSettings.Current.GainSeconds;
        Target = new TargetMarker { Name = "AlvoDoE", Around = Player }; GetNode<Node2D>("World").AddChild(Target);
        Near = new NearBar { Name = "BarraJunto" }; GetNode<Node2D>("World").AddChild(Near);
        Tracks = new FreshTracks { Name = "PegadasFrescas", Parent = World.Objects }; AddChild(Tracks);
        Player.EmptyHanded += () => Hud.Toast(Bindings.F("Mãos vazias: fabrique uma ferramenta no inventário ([inventory])."));
        Player.OutOfBreath += () => Hud.Toast("Sem fôlego: espere o vigor voltar ou coma carne assada.");
        Player.TechniqueRefused += (_, m) => { Hud.Toast(m); Sfx?.Play("fizzle"); };
        Player.SecretFound += OnSecret;
        Player.ReinforceResult += (ok, m) => { Hud.Toast(m); Sfx?.Play(ok ? "chime" : "fizzle"); };
        WireToolKi(); // T05b: the same gesture with a tool in hand
        WireMastery(); // atelier 04: the practice of the weakened steps
        Player.OffenseRefused += OnOffenseRefused; // T15: "Aqui não" inside the village's fence
        Player.ChargeCancelled += back => { if (back > 0.5f) Hud.Toast($"A concentração se desfaz: {back:0} de Ki voltam à barra."); };
        Player.KiFired += OnKiShot;
        Panels = new GamePanels(Hud, Player, this, MapZoomDefault);
        Hud.RowClicked += OnRowClicked;
        Player.DashNeedsShift = true;
        // T08c: the Aparo (only the Louva-a-Deus Jade's blades are parryable in this version)
        var fs = FaunaSettings.Current;
        Player.ParryWindow = fs.ParryWindow; Player.ParryRecovery = fs.ParryRecovery; Player.ParryVigorCost = fs.ParryVigorCost; Player.ParryArcDegrees = fs.ParryArcDegrees;
        Player.Parried += _ =>
        {
            Sfx?.Play("parry");
            ulong now = Time.GetTicksMsec();
            if (now - _parryToastAt > 2500 || _parryToastAt == 0) { _parryToastAt = now; Hud.Toast("Aparado! A lâmina segura o golpe."); }
        };
        Player.Leapt += OnLeapt; // T12: the first light leap names the technique
        Player.Fainted += () => { _faintTimer = 2.2f; Player.InputLocked = true; Hud.Overlay("Você desmaiou…", 1.4f); };
        Spot = Gen.StartPixel;
        Ki = Stats.MaxKi;
        if (d != null)
        {
            state.Restore(d.Collected, d.Dead.ToDictionary(kv => kv.Key, kv => new Vector2(kv.Value[0], kv.Value[1])), d.PartsTaken, d.Trails);
            state.RestoreWork(d.Worked); // trees cut, rocks broken (journeys from before: none)
            Stats.Restore(d.Level, d.Xp, d.Points, d.TotalXp, d.Attributes);
            if (d.SkillPractice != null) Skills.Restore(new Proficiencies.Saved(d.SkillPractice, d.PracticeKeys, d.SkillVariety ?? new(), d.SkillLast ?? new()));
            else Skills.RestoreLegacy(d.Practice, d.PracticeKeys); // T20: a journey from before: the old grade becomes the milestone's level
            Inventory.Restore(d.Inventory.Select(i => (i.Id, i.Count)));
            foreach (var c in d.Crafted) _crafted.Add(c);
            Spot = new Vector2(d.Spot[0], d.Spot[1]);
            Book = d.Book ?? new();
            foreach (var e in d.Explored) if (e.Length == 2) Explored.Add(new Vector2I(e[0], e[1]));
            foreach (var a in d.SeenAnimals ?? new()) SeenAnimals.Add(a);
            foreach (var mk in d.Markers) if (mk.Length == 2) MapMarkers.Add(new Vector2(mk[0], mk[1]));
            Clues.Clear(); Clues.AddRange(d.Clues);
            Wallet.Set(d.Coins);
            LossApplied = d.LossApplied; TechniquesReturned = d.TechniquesReturned;
        }
        RestoreUnits(d); // T18b: each piece's unit and wear (journeys from before: every piece full)
        RestoreRealm(d); // T13: the realm (journeys from before: the first realm, their level kept)
        RestorePockets(d); // T06b: which pockets the journey was told about
        PlaceLakes(d); // T09: where the lakes may go (an older journey keeps what it saw), before the grove looks for its place
        if (!Laboratory) PlaceGrove(d); // T08e: the Bosque do Orvalho, before the first block is made
        if (!Laboratory) PlaceWolfDen(d); // T08f: the Encosta Cinzenta, after the grove
        PlaceCaves(d); // T11: where the mouths may go (an older journey keeps what it knows), before the Pá Velha looks for its tile
        PlaceDigs(d); // T10: the holes, the signs an older journey keeps off its places, the Pá Velha, the places below
        PlaceCrossings(d); // atelier 04: the ditch and the escarpment (an older journey gets them away from what it touched), the practice
        PlaceVillage(d); // T15: the Cais da Lanterna (saved place, or the finite search away from what an older journey knows)
        BuildCrossings();
        BuildVillage();
        if (awaken != null)
        {
            // the prologue's equipment and items were lost in the explosion; the book survives, sealed
            Book = (awaken.Book.Count > 0 ? awaken.Book : awaken.Vale?.Book ?? new()).Select(b => new BookEntry { Name = b.Name, Kind = b.Kind, Key = b.Key, Where = b.Where, Tech = b.Tech, State = b.Tech.Length > 0 ? "Selada" : b.State }).ToList();
            LossApplied = true;
        }
        foreach (var b in Book.Where(b => b.Tech.Length > 0))
            Tech.Set(b.Tech, b.State switch { "Selada" => TechniqueState.Sealed, "Enfraquecida" => TechniqueState.Weakened, _ => TechniqueState.Full });
        _returnOnStart = d != null; // a journey saved at level 3 or more with the techniques still sealed gets them back once, now
        ApplyStats(fill: d == null);
        _craftable = Catalog.Recipes.Where(r => RecipeKnown(r) && Inventory.CanCraft(r)).Select(r => r.Id).ToHashSet(); // what is already possible is not announced again
        RefreshQuickBar();
        if (d != null)
        {
            // the item in hand; journeys from before only say "knife"
            string inHand = d.EquippedItem.Length > 0 ? d.EquippedItem : d.Equipped == "knife" ? "faca_pedra" : "";
            Equip(inHand.Length > 0 && Inventory.Count(inHand) > 0 ? inHand : "");
            Player.Revive();
            Player.Heal(-(Player.MaxHealth - Mathf.Clamp(d.Health, 1, Player.MaxHealth)));
            Player.Vigor = Mathf.Clamp(d.Vigor, 0, Player.MaxVigor);
            Ki = Mathf.Clamp(d.Ki, 0, Stats.MaxKi);
        }
        RestoreCreek(d); // T08b
        RestoreBleed(d);
        SetupWeather(d); // T09: the weather clock comes back with the journey
        SetupCamp(d); // T19: the fires built (after the weather: their fuel runs on its clock)
        RestoreFood(d); // T19: the tea's Ki still coming back, the infusion's protection
        RestoreDucks(d); // T08h: the flocks away from their lake
        RestoreEquipment(d); // T18: what is worn, the practice and the weapon techniques (older journeys: the green tunic, bare head)
        if (d != null)
        {
            // T18c: the saved Vida, Vigor and Ki again, now that the worn pieces' bonus is in the maxima (a robe of VIT kept on
            // must not cut the Vida it had)
            Player.Heal(-(Player.MaxHealth - Mathf.Clamp(d.Health, 1, Player.MaxHealth)));
            Player.Vigor = Mathf.Clamp(d.Vigor, 0, Player.MaxVigor);
            Ki = Mathf.Clamp(d.Ki, 0, Stats.MaxKi);
        }
        Player.GlobalPosition = Spot;
        Player.InputLocked = false;
        Player.Visible = true;
        Player.MaxKi = Stats.MaxKi; Player.KiRegen = FreeKiRegen; Player.Recovery = Data.Recovery;
        Hud.SetSeed(SeedInUse);
        Hud.SetMiniMap(this, 0.06f);
        World.UpdateAround(Player.GlobalPosition);
        _lastChunk = Gen.ChunkOfPixel(Player.GlobalPosition);
        Player.GetNode<Camera2D>("Camera").ResetSmoothing();
        RefreshHands(); RefreshRows(); RefreshSheet();
        if (_returnOnStart) ReturnTechniques();
        CheckAllMastery(); // atelier 04: a journey loaded with the practice complete and the realm reached
        CheckRealmCap(); // T13: a journey loaded at the limit gets the notice if it never had it
        AnnouncePockets(made: false); // T06b: a bag from before gets its food pocket, said once
        if (TestMap) SetupTestMap(); // every item in the bag and a showcase by the campfire
        if (awaken != null)
        {
            // from darkness into light: a pale glare that slowly clears, and the sounds of nature coming back
            Hud.Overlay("", 0.8f, new Color(1f, 0.97f, 0.9f), 3.2f);
            Sfx?.FadeMaster(0, 0); Sfx?.FadeMaster(1, 3.5f); Sfx?.Ambient(0.45f, 0.6f); Sfx?.Play("breath");
            Player.Lying = 1; _riseHintAt = 2.5f; // he wakes on the ground, where the blast threw him
            Hud.Toast("Você desperta na Planície Verdejante. A espada, a bolsa, tudo se perdeu na explosão.");
            Hud.Toast(Bindings.F("Só o Livro de Técnicas ficou: as páginas do Vale estão seladas ([book])."));
            AddClue("despertar", "Você acordou na clareira, de mãos vazias. Só o Livro ficou: as técnicas do Vale estão seladas até o nível " + Tech.Data.UnlockLevel + ".", Player.GlobalPosition);
            var w = SaveGame.Save(SavePath, Snapshot()); // the loss and the change of region happen once: from now on Continuar is here
            if (!w.Ok) Hud.Toast($"O despertar não foi gravado: {w.Message}. Medite numa esteira para gravar."); // Atelier 06
        }
        else
        {
            Sfx?.Ambient(0.35f, 0.5f);
            if (ShowIntro) Hud.Overlay(d == null ? "Você acorda sem nada. Planície Verdejante." : "Você desperta junto à esteira, onde meditou.", 1.6f);
        }
        GD.Print($"Planície: semente {SeedInUse} ({(d == null ? "nova jornada" : "continuação")})");
    }

    /// <summary>The free Ki regen in force: <c>base.ki_regen</c> × <c>recovery.ki_free_regen_mult</c> (pedido 2026-12-02).</summary>
    private float FreeKiRegen => Data.Base.KiRegen * Data.Recovery.KiFreeRegenMult;

    /// <summary>Applies the attributes to the body. <paramref name="fill"/> fills Vida and vigor (a new journey).</summary>
    private int _bareMaxHealth;    // T18c: the maxima without the pieces at the last ApplyStats (only their rise fills a bar)
    private float _bareMaxVigor;

    private void ApplyStats(bool fill = false)
    {
        // T18c: a maximum raised by the level fills the bar by the rise; one raised by a piece never does (putting it on and
        // off is no repeatable cure), and taking it off only lowers the maximum (the value now is held to it)
        var bare = Stats.WithoutPieces();
        int heal = _bareMaxHealth > 0 ? Mathf.Max(0, bare.MaxHealth - _bareMaxHealth) : 0;
        _bareMaxHealth = bare.MaxHealth;
        Player.SetMaxHealth(Stats.MaxHealth, heal);
        Player.MoveSpeedMultiplier = Stats.MoveSpeedMultiplier;
        Player.StepDistanceMultiplier = Stats.StepDistanceMultiplier;
        Player.RecoveryMultiplier = Stats.RecoveryMultiplier;
        Player.MaxVigor = Stats.MaxVigor;
        Player.VigorRegen = Stats.VigorRegen;
        Player.VigorRegenDelay = Data.Base.VigorRegenDelay;
        // T18 (decision 1): the worn pieces weigh on the Vigor of a cut and a step
        Player.StepVigorCost = EquipRules.VigorCost(Data.Base.StepVigorCost, WornWeight);
        UpdateCutCost(); // T10: the tool's own Vigor per strike (the shovel's), else the base cut cost
        if (fill) Player.Vigor = Player.MaxVigor;
        else if (_bareMaxVigor > 0 && bare.MaxVigor > _bareMaxVigor) Player.Vigor += bare.MaxVigor - _bareMaxVigor;
        _bareMaxVigor = bare.MaxVigor;
        Player.Vigor = Mathf.Min(Player.Vigor, Player.MaxVigor);
        Player.MaxKi = Stats.MaxKi; Player.KiRegen = FreeKiRegen; Player.Recovery = Data.Recovery;
        if (fill) Ki = Stats.MaxKi;
        else if (Ki > Stats.MaxKi) Ki = Stats.MaxKi; // T18c: a piece of KI taken off
        Player.KiConduction = HandConduction; // T18c: the weapon in hand conducts the combat Reforço and the Disparo
        // FOR, CON and the critical (pedido 14)
        Player.MeleeMultiplier = Stats.MeleeDamageMultiplier;
        Player.DamageTaken = EquipRules.DamageTaken(Stats.DamageTakenMultiplier, WornDefense); // CON, then the clothes (T18)
        Player.CritChance = Stats.CritChance; Player.CritMultiplier = Stats.CritMultiplier;
    }

    // ------------------------------------------------------------------ loop and input

    /// <inheritdoc />
    public override void _PhysicsProcess(double delta)
    {
        if (_labMenu != null) _labMenu.Visible = !Hud.AnyPanelOpen;
        if (!Started) return;
        float dt = (float)delta;
        var c = Gen.ChunkOfPixel(Player.GlobalPosition);
        if (!InCave) // T11: below, the surface stays as it was around the mouth
        {
            if (c != _lastChunk) { _lastChunk = c; World.UpdateAround(Player.GlobalPosition); }
            Explored.Add(c);
        }
        Panels.Process(dt);
        UpdateAmbience(dt);
        UpdateCaves(dt); // T11: the light (the torch), the mouths found, and inside: the chambers, the drips, the growl
        if (_faintTimer > 0)
        {
            _faintTimer -= dt;
            if (_faintTimer <= 0)
            {
                CancelPlacing("A fogueira ficou guardada na bolsa."); // T19
                if (InCave) LeaveCave(fainted: true); // T11: fainting below wakes at the mat, like anywhere (what was done below stays in memory)
                Player.GlobalPosition = Spot;
                Player.Revive();
                CureVenom(); // T08b: waking at the mat, the venom is gone
                StopBleeding(); // ... and the bleeding stops
                Player.InputLocked = Hud.AnyPanelOpen;
                Hud.Toast("Você volta a si junto à esteira de meditação.");
            }
        }
        if (Player.Lying > 0)
        {
            _riseClock += dt;
            if (_riseHintAt > 0 && _riseClock >= _riseHintAt) { _riseHintAt = 0; Hud.Toast("Você está caído na relva. Mova-se (WASD) para se levantar."); }
            bool wants = Input.GetVector("move_left", "move_right", "move_up", "move_down") != Vector2.Zero || Input.IsActionPressed("use");
            if (!_rising && _riseClock > 1.2f && wants && !Hud.AnyPanelOpen) { _rising = true; Sfx?.Play("breath"); }
            if (_rising) { Player.Lying = Mathf.Max(0, Player.Lying - dt / 0.9f); if (Player.Lying <= 0) { _rising = false; Hud.Toast("Você se levanta. Mãos vazias."); } }
        }
        UpdateVenom(dt); // T08b
        UpdateBleed(dt); // 2026-12-02: the bat's bleeding
        UpdateFood(dt); // T19: the tea's Ki (paused by the venom), the infusion's protection
        UpdateCamp(dt); // T19: the preview, the built fires near you, their fuel and the rain
        UpdateCrossings(dt); // atelier 04: falls into a gap, the long step's practice, the way down, the Fragmento
        UpdateVillage(dt); // T15: the dawns (stall, orders), the lanterns and the hours, the first entry
        Hud.SetHealth(Player.Health, Player.MaxHealth, Player.PendingRegen + Player.RecoveryPreview); // herbs + the body's own recovery (pedido 2026-12-02)
        Hud.SetEnergy(Player.Vigor, Player.MaxVigor, Ki, Stats.MaxKi);
        Hud.SetCharge(Player.ChargeInvested, Player.ChargeCost);
        Hud.SetReinforce(Player.ReinforceCharges);
        UpdateToolKi(); // T05b
        Hud.SetLevel(Stats.Level, Stats.Xp, Stats.AtCap ? Stats.StoredXpMax : Stats.XpToNext(Stats.Level), Stats.Points, Stats.AtCap); // T13: the limit shows on the bar
        UpdateUnderstandings(dt); // T13: the stone by the mat and the understandings
        UpdateWaves(dt);
        UpdateNearBar(dt);
        if (!InCave) // T11: the surface's watchers wait while the swordsman is below
        {
            UpdateSeen();
            UpdateGrove(); // T08e
            UpdateOldShovel(); // T10: the Pá Velha by the boar's mud
            UpdateWolves(); // T08f
            UpdateQiSense(dt); // T08i
        }
        UpdateFocus();
        UpdatePrompt();
        UpdateDungeon(); // T12: the leap's knowledge
        Hud.SetKiKeyHint(KiKeyAction switch
        {
            "laje" => "[ki] dar Ki à laje", "esfolar" => "[ki] esfolar com Ki", "sulco" => "[ki] mão no sulco", "sentido" => "[ki] Sentido da Pedra", // T12b
            _ => $"[ki] disparo de Ki{KiShotHintState()}",
        });
    }

    // 2026-12-02: the hint tells the three reasons apart: sealed, too little Ki for the plain shot, or ready
    private string KiShotHintState()
    {
        if (Tech.State("ki_wave") == TechniqueState.Sealed) return " (selado)";
        if (Tech.Params("ki_wave") is { } p && Player.KiCostOf("ki_wave", p.KiCost) is var wk && wk > 0 && Ki < wk) return $" (falta Ki: {Mathf.FloorToInt(Ki)}/{wk:0})"; // T18c: with the conduction
        return "";
    }

    /// <inheritdoc />
    public override void _UnhandledInput(InputEvent e)
    {
        if (Hud.TitleOpen)
        {
            if (e.IsActionPressed("move_up")) Hud.MoveTitle(-1);
            else if (e.IsActionPressed("move_down")) Hud.MoveTitle(1);
            else if (e.IsActionPressed("use") || e.IsActionPressed("ui_accept")) TitleChoose();
            else if (e.IsActionPressed("ui_cancel") && _confirmNew) ShowTitle();
            else return;
            GetViewport().SetInputAsHandled();
            return;
        }
        if (!Started || _faintTimer > 0) return;
        if (PlacingInput(e)) { Handled(); return; } // T19: E builds the fire, Esc or the bag key cancels
        if (Hud.TalkOpen) // T15: a villager's conversation
        {
            if (e.IsActionPressed("move_up") || e.IsActionPressed("ui_up")) Hud.MoveTalk(-1);
            else if (e.IsActionPressed("move_down") || e.IsActionPressed("ui_down")) Hud.MoveTalk(1);
            else if (e.IsActionPressed("use") || e.IsActionPressed("ui_accept")) TalkChoose(Hud.TalkSelected);
            else if (e.IsActionPressed("ui_cancel") || e.IsActionPressed("inventory")) CloseTalk();
            else if (e is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Right }) CloseTalk();
            else return;
            Handled(); return;
        }
        if (Panels.Input(e)) { Handled(); return; }
        if (Hud.BookOpen)
        {
            if (e.IsActionPressed("move_up")) Hud.MoveBook(-1);
            else if (e.IsActionPressed("move_down")) Hud.MoveBook(1);
            else if (e.IsActionPressed("book") || e.IsActionPressed("ui_cancel")) { Hud.ShowBook(null); Player.InputLocked = false; Player.ReleaseGuard(); }
            else return;
            Handled(); return;
        }
        // Tab opens the bag and, inside it, changes the tab (Shift+Tab goes back)
        if (Hud.InventoryOpen && e.IsActionPressed("bag_tab")) { SetBagTab(Hud.Bag.ActiveTab + (Input.IsKeyPressed(Key.Shift) ? -1 : 1)); Handled(); return; }
        if (e.IsActionPressed("inventory") || (Hud.InventoryOpen && e.IsActionPressed("ui_cancel"))) { ToggleInventory(); Handled(); return; }
        if (e.IsActionPressed("sheet") || (Hud.SheetOpen && e.IsActionPressed("ui_cancel"))) { ToggleSheet(); Handled(); return; }
        if (Hud.InventoryOpen)
        {
            if (e.IsActionPressed("move_up") || e.IsActionPressed("ui_up")) Hud.MoveSelection(-1);
            else if (e.IsActionPressed("move_down") || e.IsActionPressed("ui_down")) Hud.MoveSelection(1);
            else if (e.IsActionPressed("move_left") || e.IsActionPressed("ui_left")) Hud.MoveSelectionSide(-1);
            else if (e.IsActionPressed("move_right") || e.IsActionPressed("ui_right")) Hud.MoveSelectionSide(1);
            else if (e.IsActionPressed("use") || e.IsActionPressed("ui_accept")) ActOnSelection();
            else if (QuickPressed(e) is int slot) AssignQuick(slot);
            else return;
            Handled(); return;
        }
        if (Hud.SheetOpen)
        {
            if (e.IsActionPressed("move_up")) { Hud.MoveSheet(-1); RefreshSheet(); }
            else if (e.IsActionPressed("move_down")) { Hud.MoveSheet(1); RefreshSheet(); }
            else if (e.IsActionPressed("use") || e.IsActionPressed("ui_accept")) { if (Hud.SheetSelected < PlayerStats.AttributeIds.Length) SpendPoint(PlayerStats.AttributeIds[Hud.SheetSelected]); } // T20: a proficiency line has no point to spend
            else return;
            Handled(); return;
        }
        if (e.IsActionPressed("use")) { TryInteract(false); Handled(); }
        else if (e.IsActionPressed("ki")) { KiKey(); Handled(); }
        else if (e.IsActionPressed("book")) { ToggleBook(); Handled(); }
        else if (e.IsActionPressed("lock")) { ToggleFocus(); Handled(); }
        else if (e.IsActionPressed("heal")) { QuickHeal(); Handled(); }
        else if (e.IsActionPressed("eat")) { QuickEat(); Handled(); } // T06b: the food pocket
        else if (e.IsActionPressed("target_next")) { Choice.Step(1); Handled(); }
        else if (e.IsActionPressed("target_prev")) { Choice.Step(-1); Handled(); }
        else if (QuickPressed(e) is int slot) { UseQuick(slot); Handled(); }
    }

    // which item shortcut an event presses (0-7), or null
    private static int? QuickPressed(InputEvent e)
    {
        for (int i = 0; i < Bindings.QuickActions.Length; i++) if (e.IsActionPressed(Bindings.QuickActions[i])) return i;
        return null;
    }

    private void Handled() => GetViewport().SetInputAsHandled();

    // a click on a row: the row under the cursor is selected and acted on
    private void OnRowClicked(string panel, int i)
    {
        switch (panel)
        {
            case "inv": ActOnSelection(); break;
            case "sheet": RefreshSheet(); if (i < PlayerStats.AttributeIds.Length) SpendPoint(PlayerStats.AttributeIds[i]); break;
            case "sheethover": RefreshSheet(); break;
            case "bagtab": SetBagTab(i); break;
            case "book": Hud.ShowBook(BookRows()); break;
            case "title": TitleChoose(); break;
            case "talk": TalkChoose(i); break; // T15
        }
    }

    /// <summary>What K will do here: "esfolar" next to a carcass (skin with Ki), otherwise "disparo" (the ki shot).</summary>
    public string KiKeyAction => SlabNear() != null || DirectionalSlabNear() != null ? "laje" : GrooveDoorNear() != null ? "sulco" : StoneSenseReady() ? "sentido" : NearestInteractable() is Carcass ? "esfolar" : "disparo";

    /// <summary>K: skins with Ki next to a carcass, otherwise asks for the ki shot. One press, one action.</summary>
    public void KiKey()
    {
        if (KiKeyAction == "esfolar") TryInteract(true);
        else if (KiKeyAction == "laje" && SlabNear() is { } s) GuideKi(s); // T12: the Ki given to the slab
        else if (KiKeyAction == "laje" && DirectionalSlabNear() is { } ds) KiOnDirectionalSlab(ds); // T12b: gate 1
        else if (KiKeyAction == "sulco" && GrooveDoorNear() is { } gd) TouchGroove(gd); // T12b: the hand on the groove
        else if (KiKeyAction == "sentido") StoneSense(); // T12b: the Sentido da Pedra
        else Player.BeginKi();
    }

    /// <summary>
    /// At the unlock level (3), the techniques sealed at the awakening come back weakened: the book shows
    /// "Enfraquecida" with the cost and effect in force, and a short message says so — once per journey
    /// (the flag is saved, so loading or levelling again never repeats it).
    /// </summary>
    public bool ReturnTechniques()
    {
        if (TechniquesReturned || Stats.Level < Tech.Data.UnlockLevel || !Book.Any(b => b.State == "Selada")) return false;
        TechniquesReturned = true;
        foreach (var b in Book.Where(b => b.State == "Selada")) { b.State = "Enfraquecida"; Tech.Set(b.Tech, TechniqueState.Weakened); }
        Hud.Banner("As técnicas do Vale voltam", 3.0f);
        Hud.Toast(Bindings.F($"Nível {Tech.Data.UnlockLevel}: as técnicas do Vale voltam, enfraquecidas. Custam Ki e vigor; veja o Livro ([book])."));
        AddClue("tecnicas", $"Nível {Tech.Data.UnlockLevel}: as técnicas do Vale voltaram, enfraquecidas. O Livro mostra o custo e o alcance.", Player.GlobalPosition);
        Sfx?.Play("learn");
        return true;
    }

    private readonly List<KiWave> _waves = new();

    /// <summary>Ki shots in flight (for checks).</summary>
    public IReadOnlyList<KiWave> Waves => _waves;

    /// <summary>Raised when a ki shot ends: how far it went and whether it hit something.</summary>
    public event System.Action<KiWave, bool>? KiShotEnded;

    // the first charged shot reveals the secret technique (also when it was not found in the Vale)
    private void OnSecret(string id)
    {
        if (id == "ki_reinforce")
        {
            if (Book.Any(b => b.Tech == "ki_reinforce")) return;
            Book.Add(new BookEntry { Name = Tech.Data.KiReinforce.Name, Kind = "técnica", Key = "modificador + corte", Where = "Descoberta por você na Planície Verdejante. O Ki percorre a lâmina.", Tech = "ki_reinforce", State = "Plena" });
            Tech.Set("ki_reinforce", TechniqueState.Full);
            Hud.Banner(Tech.Data.KiReinforce.Name, 2.6f);
            Sfx?.Play("learn");
            return;
        }
        if (id != "ki_charge" || Book.Any(b => b.Tech == "ki_charge")) return;
        Book.Add(new BookEntry { Name = Tech.Data.KiCharge.Name, Kind = "técnica", Key = "segurar Ki, soltar", Where = "Descoberta por você na Planície Verdejante. O Ki se junta na palma enquanto o botão fica preso.", Tech = "ki_charge",
            State = Tech.State("ki_wave") == TechniqueState.Weakened ? "Enfraquecida" : "Plena" });
        Tech.Set("ki_charge", Tech.State("ki_wave") == TechniqueState.Weakened ? TechniqueState.Weakened : TechniqueState.Full);
        Hud.Banner(Tech.Data.KiCharge.Name, 2.8f);
        Hud.Toast(Bindings.F("Técnica secreta descoberta: segurar [ki] concentra o Ki; soltar dispara. Veja o Livro ([book])."));
        Sfx?.Play("learn");
    }

    private void OnKiShot(Player.KiShot shot)
    {
        var w = new KiWave { Shot = shot, GlobalPosition = shot.Origin, ZIndex = 10 };
        ActiveObjects.AddChild(w); _waves.Add(w); // T12b: below, in the cave's layer (the surface's is hidden there)
        w.GlobalPosition = shot.Origin;
        Sfx?.Play(shot.Lamina ? "combo" : "ki");
        if (shot.Lamina) Hud.Banner("Passo da Lâmina Silenciosa", 1.6f);
    }

    private void UpdateWaves(float dt)
    {
        foreach (var w in _waves.ToList())
        {
            if (!IsInstanceValid(w)) { _waves.Remove(w); continue; } // T12b: freed with the cave it flew in
            w.Advance(dt);
            bool hit = false;
            if (WaveInVillage(w.Foot)) w.Stop(); // T15: the Ki shot stops at the village's fence (also one fired from outside through an entrance)
            else foreach (var n in GetTree().Cached("creatures"))
            {
                if (n is not IHittable h || !h.CanBeHit || w.HitSet.Contains(h.CreatureId)) continue;
                if (h.GlobalPosition.DistanceTo(w.Foot) > (w.Shot.Lamina ? 22 : 16) + h.BodyRadius) continue;
                w.HitSet.Add(h.CreatureId);
                if (w.Shot.Breaks && h is IGuarded bb && bb.BreakGuard(w.Shot.Stagger))
                {
                    Hud.Toast(h is Deer ? "O Ki concentrado rompe a investida: o cervo fica aberto!" : "O Ki concentrado rompe a investida: o javali fica aberto!");
                    Sfx?.Play("hit");
                }
                var r = Player.ResolveStrike(w.Shot.Damage, melee: false); // the Ki: critical, no FOR
                HitResult res;
                if (w.Shot.Lamina && h is IGuarded lb && lb.Guarding)
                {
                    // T07 decision B: the Lâmina goes through the hide at a fraction of its damage; the boar keeps charging
                    r = r with { Amount = r.Amount * FaunaSettings.Current.LaminaThroughFactor };
                    res = lb.ReceiveHitThrough(r.Amount);
                }
                else res = h.ReceiveHit(r.Amount);
                if (res is HitResult.Damaged or HitResult.Killed) { Numbers.Dealt(h.GlobalPosition + new Vector2(0, -h.BodyRadius - 14), r); NoteOpeningHit(h); }
                hit = true;
                if (!w.Shot.Lamina) { w.Stop(); break; }
            }
            if (w.Done)
            {
                // the shot gives out at the end of its range: it crumbles where it ends (T07)
                if (w.Went < float.MaxValue) ActiveObjects.AddChild(new KiFizzle { Dir = w.Shot.Dir, GlobalPosition = w.GlobalPosition, ZIndex = 10 });
                OnGrooveShotEnded(w); // T12b: gate 3 answers when the shot ends
                KiShotEnded?.Invoke(w, hit || w.HitSet.Count > 0);
                w.QueueFree(); _waves.Remove(w);
            }
        }
    }

    /// <summary>Opens or closes the Livro de Técnicas.</summary>
    public void ToggleBook()
    {
        if (Hud.BookOpen) { Hud.ShowBook(null); Player.InputLocked = false; Player.ReleaseGuard(); return; }
        if (Hud.InventoryOpen) Hud.ShowInventory(false);
        if (Hud.SheetOpen) Hud.ShowSheet(false);
        Hud.ShowBook(BookRows()); Player.InputLocked = true;
    }

    /// <summary>The book's pages, with the state of each prologue technique and its command, cost and effect in force.</summary>
    public List<BookPage> BookRows()
    {
        var pages = BookPage.Build(Book, Tech, null, plains: true, ConductionBookLines);
        foreach (var page in pages) // atelier 04: the correct execution, the progress, the next effect, what changed
            if (Book.FirstOrDefault(b => b.Name == page.Id) is { Tech.Length: > 0 } entry) page.Numbers.AddRange(MasteryLines(entry.Tech));
        if (pages.Count == 0) pages.Add(new BookPage { Id = "", Name = "(vazio)", Text = "(vazio)", Kind = "fragmento", Enabled = false, Origin = "Esta jornada começou direto na Planície: o Livro não traz páginas do Vale." });
        return pages;
    }

    /// <summary>The state, cost and effect in force of a prologue technique (one line for the book).</summary>
    public string TechniqueLine(string id)
    {
        var st = Tech.State(id);
        if (st == TechniqueState.Sealed) return $"Selada: volta enfraquecida no nível {Tech.Data.UnlockLevel}.";
        var p = Tech.Params(id); if (p == null) return "";
        string cost = $"custo: {Player.KiCostOf(id, p.KiCost):0} Ki, {p.VigorCost:0} vigor"; // T18c: the Disparo with a conducting weapon
        return id switch
        {
            "ki_wave" => $"{(st == TechniqueState.Weakened ? "Enfraquecida" : "Plena")} · {cost} · alcance {p.Range:0} px · dano {p.Damage}",
            "side_step" => $"{(st == TechniqueState.Weakened ? "Enfraquecida" : "Plena")} · {cost} · contorna {p.Angle:0}° · raio até {p.RadiusMax:0} px",
            "dash" => $"{(st == TechniqueState.Weakened ? "Enfraquecida" : "Plena")} · {cost} · {p.Distance:0} px",
            "thrust" => $"{(st == TechniqueState.Weakened ? "Enfraquecida" : "Plena")} · {cost} · alcance {p.Reach:0} px · dano {p.Damage}",
            "lamina" => $"{(st == TechniqueState.Weakened ? "Enfraquecida" : "Plena")} · dano {p.Damage} · alcance {p.Range:0} px",
            _ => "",
        };
    }

    // ------------------------------------------------------------------ XP and practice

    /// <summary>Gives XP with a reason (shown unless <paramref name="quiet"/>); always announces a level gained.</summary>
    public void GainXp(int amount, string reason, bool quiet = false)
    {
        if (amount <= 0) return;
        bool wasCapped = Stats.AtCap;
        int levels = Stats.AddXp(amount);
        Feed?.Add("xp", "XP", amount); // over the head, adding up (T06); the log keeps the reason
        Hud.Log($"+{amount} XP ({reason})");
        if (levels > 0)
        {
            Hud.Toast(Bindings.F($"Nível {Stats.Level}! +{levels * Data.PointsPerLevel} pontos de atributo: abra a ficha ([sheet])."), important: true);
            RefreshSheet();
            ReturnTechniques();
        }
        if (Stats.AtCap) { if (!wasCapped || !Realm.CapNoticeShown) CheckRealmCap(); if (wasCapped) RefreshSheet(); } // T13: the limit, said once
    }

    /// <summary>
    /// Practice in a skill for something new (a key that never counts twice): <see cref="SkillPractice.PerKey"/>, plus the
    /// variety bonus the first time of <paramref name="variety"/> (an animal kind, a plant). Returns true when it counted.
    /// </summary>
    public bool Practice(string skill, string key, string? variety = null) =>
        Train(skill, Data.SkillPractice.PerKey, key, variety, skill switch { "esfolar" => "peça esfolada", "preparo" => "parte aproveitada", "erboristeria" => "planta colhida", "rastreamento" => "pista nova", _ => "prática" }).Counted;

    /// <summary>
    /// T20: adds practice to a skill and tells it: a grade reached (a milestone) gives its XP through <see cref="GainXp"/>
    /// (so the realm's limit keeps it in reserve) and says the benefit; a level gained says the level; otherwise a short
    /// line unless <paramref name="quiet"/> (a strike of the axe adds a fraction quietly). The skill keeps growing at the
    /// realm's limit: only the character's XP follows the T13 rules. Returns what happened.
    /// </summary>
    public Proficiencies.Gain Train(string skill, float amount, string? key, string? variety, string reason, bool quiet = false)
    {
        var g = Skills.Add(skill, amount, key, variety);
        if (!g.Counted) return g;
        var def = Data.Skill(skill);
        float found = g.Discovery ? Data.SkillPractice.VarietyBonus : 0;
        string text = $"+{SkillNum(g.Amount)} de prática: {reason}" + (g.Discovery ? $" (inclui +{SkillNum(found)} pela primeira vez: {VarietyName(variety!)})" : "");
        Skills.SetLastGain(skill, text);
        if (g.GradeUp)
        {
            int xp = SkillDef.ByGrade(Data.Xp.SkillMilestone, g.GradeAfter);
            Hud.Toast(Bindings.F($"{def.Name}: {Data.GradeName(g.GradeAfter)} (nível {g.LevelAfter})!" + (xp > 0 ? $" +{xp} XP." : "") + $" {Data.SkillBenefit(skill, g.GradeAfter)}"), important: true);
            GainXp(xp, $"{def.Name} {Data.GradeName(g.GradeAfter)}", quiet: true);
        }
        else if (g.LevelUp) Hud.Toast($"{def.Name}: nível {g.LevelAfter} ({text}).");
        else if (!quiet) Hud.Toast($"{def.Name} {text}");
        RefreshSheet();
        return g;
    }

    /// <summary>A practice number as the sheet writes it: one decimal when it has one, with the chosen separator.</summary>
    public static string SkillNum(float v) => v.ToString("0.#", SpiritOfMurin.Game.UiFont.Culture);

    // the name of a variety identity: an animal kind, an item (a plant, a recipe's output) or a species of element
    private string VarietyName(string v) =>
        Data.Creatures.TryGetValue(v, out var c) ? c.Name : Catalog.Items.TryGetValue(v, out var it) ? it.Name : v.Replace('_', ' ');

    // the animal of a track (the Rastreamento variety)
    private static string TrackKind(TrackPrint t) => t.Hoof ? "boar" : t.FoxPaw ? "fox" : t.HawkMark ? "hawk" : t.WolfPaw ? "wolf" : t.DeerHoof ? "deer" : "rabbit";

    private void OnCreatureSpawned(Node n)
    {
        if (n is Boar b)
        {
            b.Deflected += OnDeflected;
            b.HitPlayer += _ => { Sfx?.Play("hurt"); Hud.Toast("A investida acertou!"); };
        }
        if (n is Viper v) v.Bit += OnViperBit; // T08b: the venom
        if (n is Turtle t) t.Deflected += OnShellDeflected; // T08b: the closed shell
        if (n is Grasshopper g) g.Landed += _ => { Sfx?.Play("hurt"); Hud.Toast("O gafanhoto pousou em cima de você! Saia da linha quando as lâminas brilharem."); }; // T08c
        if (n is Deer dr) HookDeer(dr); // T08e
        if (n is Wolf wl) HookWolf(wl); // T08f
        if (n is Hawk hk) HookHawk(hk); // T08g
        if (n is Fox fx) fx.Caught += (f, _) => { if (f.GlobalPosition.DistanceTo(Player.GlobalPosition) < 360) Hud.Toast("A raposa pegou o coelho."); }; // T08d
        if (n is Mantis m) m.Struck += (_, k) => { Sfx?.Play("hurt"); if (k == 1) Hud.Toast(Bindings.F("O louva-a-deus golpeou. Com a lâmina na mão, [parry] apara de frente.")); }; // T08c
    }

    private ulong _deflectToastAt, _parryToastAt;

    /// <summary>The fresh prints the animals leave (T07).</summary>
    public FreshTracks Tracks { get; private set; } = null!;

    /// <summary>The compact Vida bar over the animal in a fight (T07).</summary>
    public NearBar Near { get; private set; } = null!;
    private IHittable? _nearWho;
    private float _nearLeft;

    // T07: an animal counts as seen when it comes within seen_radius of the swordsman (a hidden rabbit does not)
    private void UpdateSeen()
    {
        float r = FaunaSettings.Current.SeenRadius;
        foreach (var n in GetTree().Cached("creatures"))
            if (n is IHittable h && n is Node2D b && b.Visible && !SeenAnimals.Contains(h.CreatureId) && b.GlobalPosition.DistanceTo(Player.GlobalPosition) <= r)
                SeenAnimals.Add(h.CreatureId);
    }

    // the bar near the animal: the focused one, or a boar that warns, charges or recovers close by; it lingers a few seconds
    private void UpdateNearBar(float dt)
    {
        var f = FaunaSettings.Current;
        IHittable? who = Focused != null && Focused.CanBeHit ? Focused : null;
        who ??= GetTree().Cached("creatures").OfType<IHittable>()
            .Where(b => b is IGuarded { Threatening: true } && b.CanBeHit && b.GlobalPosition.DistanceTo(Player.GlobalPosition) <= f.CombatRadius) // the boar, a defending stag (T08e)
            .OrderBy(b => b.GlobalPosition.DistanceTo(Player.GlobalPosition)).FirstOrDefault();
        if (who != null) { _nearWho = who; _nearLeft = f.NearBarSeconds; }
        else _nearLeft = Mathf.Max(0, _nearLeft - dt);
        if (_nearWho is not Node2D n || !IsInstanceValid(n) || !_nearWho.CanBeHit || _nearLeft <= 0) { _nearWho = null; Near.Show(null, 0, 1); return; }
        float hp = _nearWho is IGuarded bb ? bb.HealthExact : _nearWho.HealthLeft;
        Near.Show(n, hp, _nearWho.HealthMax);
    }

    // the parry (T07): the blade glances off the hide — a dry sound, the swordsman's arm is nudged back a little, no Vida lost
    private void OnDeflected(Boar b)
    {
        Sfx?.Play("parry");
        Vector2 away = Player.GlobalPosition - b.GlobalPosition;
        if (away.LengthSquared() > 0.01f) Player.MoveAndCollide(away.Normalized() * FaunaSettings.Current.ParryNudgePx);
        ulong now = Time.GetTicksMsec();
        if (now - _deflectToastAt > 4000 || _deflectToastAt == 0) { _deflectToastAt = now; Hud.Toast("O couro grosso desvia o golpe. Espere a investida passar."); }
    }

    private void OnCreatureDied(IHittable who, Vector2 at)
    {
        if (Focused == who) Focused = null;
        if (who is Rabbit { CaughtByFox: true }) return;
        if (who is Deer { ByPredator: true }) return;
        if (World.KilledByPredator(who.CreatureId)) return; // pedido 2026-12-02: the wolves' catch — no hunting XP; its carcass stays (until they eat it) // T08f: a deer the wolves brought down — no hunting XP; its carcass stays // T08d: a fox's catch — no hunting XP; its carcass stays for whoever comes
        int xp = HarvestRules.HuntXp(Data, who.Kind, who.Level, Stats.Level);
        string name = Data.Creatures.TryGetValue(who.Kind, out var c) ? c.Name : who.Kind;
        Hud.Toast(who.Kind switch
        {
            "pheasant" => Bindings.F($"{name} (Nv {who.Level}) abatido. [use] na carcaça: penas e carne."),
            "viper" => Bindings.F($"{name} (Nv {who.Level}) abatida. [use] na carcaça: pele e glândula de veneno."),
            "turtle" => Bindings.F($"{name} (Nv {who.Level}) abatida. [use] na carcaça: carne e casco."),
            "grasshopper" => Bindings.F($"{name} (Nv {who.Level}) abatido. [use] na carcaça: quitina (com lâmina) e a pata serrilhada (à mão)."),
            "mantis" => Bindings.F($"{name} (Nv {who.Level}) abatido! [use] na carcaça: quitina de jade e lâmina de jade."),
            "fox" => Bindings.F($"{(who is Fox { Rare: true } ? "Raposa Prateada" : name)} (Nv {who.Level}) abatida. [use] na carcaça: pele, carne, dentes e cauda."),
            "deer" => DeerFellText((Deer)who), // T08e
            "wolf" or "wolf_alpha" or "wolf_pup" => WolfFellText((Wolf)who), // T08f; the pup: pedido 2026-12-02
            "hawk" => HawkFellText((Hawk)who), // T08g
            "duck" => Bindings.F($"{(who is Duck { Rare: true } ? "Pato-de-Jade" : name)} (Nv {who.Level}) abatido. [use] na carcaça: penas e carne."), // T08h
            _ => Bindings.F($"{name} (Nv {who.Level}) abatido. [use] na carcaça: pele e carne ([ki] esfola com Ki)."),
        });
        GainXp(xp, $"caça Nv {who.Level}");
    }

    // ------------------------------------------------------------------ hits and focus

    private void OnBlade(Vector2 origin, Vector2 dir, float reach, int damage, int swing)
    {
        _swingNoise = 0.6f; // T11: a strike is a noise (the bats)
        if (HandBroken) damage = System.Math.Min(damage, DurRules.BrokenDamage); // T18b: a broken weapon
        if (swing != _lastSwing) { _lastSwing = swing; _hitThisSwing.Clear(); }
        CutGrass(origin, dir, reach, swing); // T09: the grass in the blade's arc
        foreach (var n in GetTree().Cached("creatures"))
        {
            if (n is not IHittable h || !h.CanBeHit || _hitThisSwing.Contains(h.CreatureId)) continue;
            if (!Player.InBladeArc(origin, dir, reach, Player.CutArcDegrees, h.GlobalPosition, h.BodyRadius)) continue;
            _hitThisSwing.Add(h.CreatureId);
            // the Reforço de Ki: +10% damage (fractional, no rounding) and one break roll against a boar's defence
            if (h is IGuarded bb && bb.Guarding && Player.RollReinforceBreak() && bb.BreakGuard(Tech.Data.KiReinforce.Full.Stagger))
                Hud.Toast(h is Deer ? "O golpe reforçado rompe a defesa do cervo!" : "O golpe reforçado rompe a defesa do javali!");
            var r = Player.ResolveStrike(damage, melee: true); // Reforço, FOR, critical
            var res = h is IDirectionalHit dh ? dh.ReceiveHitFrom(r.Amount, origin) : h.ReceiveHit(r.Amount); // the boar's hide, the turtle's shell (T08b)
            if (res is HitResult.Damaged or HitResult.Killed) { Numbers.Dealt(h.GlobalPosition + new Vector2(0, -h.BodyRadius - 14), r); Sfx?.Play("hit"); NoteOpeningHit(h); }
            if (res == HitResult.Damaged) Knockback(h, origin, WeaponPush); // T08f: the cut pushes it back a little (T18b: the weapon's and the sweep's push)
            if (res != HitResult.None) WearHandOnce(swing, HandPerUse); // T18b: a contact (a guard or a shell too), once per swing
        }
        // the world's elements (pedido 14, Entrega 5): a tree, a rock, a bamboo clump within the blade's arc
        foreach (var n in GetTree().Cached("elements"))
        {
            if (n is not WorldElement e || e.State != ElementState.Standing || e.Def.Family == "arbusto" || _hitThisSwing.Contains(e.PlaceId)) continue;
            if (!Player.InBladeArc(origin, dir, reach, Player.CutArcDegrees, e.GlobalPosition + new Vector2(0, -4), Mathf.Max(6, e.Def.BaseHalfWidth))) continue;
            _hitThisSwing.Add(e.PlaceId);
            StrikeElement(e);
        }
        if (InCave) CarveSeal(origin, dir, reach); // T12: the blade carves the slab's broken groove
        TryDig(dir, swing); // T10: the shovel opens the ground at a point within its reach (when nothing else took the strike)
        NoteToolKiSwing(swing, origin, dir, reach); // T05b: what a reinforced swing met (to say why it cost nothing)
        if (_hitThisSwing.Count > 0 && _practicedSwing != swing) { _practicedSwing = swing; PracticeWeapon(); } // T18: the sabre's techniques come with use
    }

    private int _practicedSwing = -1;
    private ulong _refusedAt;

    /// <summary>A strike of the tool in hand on an element: work, refusal or nothing (decor). Returns what happened.</summary>
    public WorkResult StrikeElement(WorldElement e)
    {
        var tool = ToolInHand;
        if (tool != null && HandBroken && e.Def.Tools.Contains(tool.Kind))
        {
            // T18b: a broken tool refuses the work (nothing is spent, the element is untouched)
            Sfx?.Play(e.Def.Family == "rocha" ? "stone" : "parry");
            if (Time.GetTicksMsec() - _refusedAt > 1500) { _refusedAt = Time.GetTicksMsec(); Hud.Toast($"{UnitName(HandUnitNow!)} está quebrada: conserte na fogueira acesa ou com a Pedra de Amolar."); }
            return WorkResult.WrongTool;
        }
        // T18b + T05b: the reserve unit that took the hand in the middle of a swing only strikes from the next swing on
        if (tool != null && SwappedThisSwing(_lastSwing)) return WorkResult.NotWorkable;
        float workBefore = e.Work;
        string kind = tool?.Kind ?? ""; float power = tool?.Power ?? 1;
        // T05b: cost, work and wear are one decision, taken only for a strike that will really work the target (pure probe first)
        ToolKiStrike? ks = null;
        var probe = ResourceRules.Strike(e.Def, e.Work, kind, power);
        if (tool != null && probe.Result is WorkResult.Worked or WorkResult.Depleted)
        {
            var k = ToolKiForStrike(_lastSwing, e.Def.Family, e.Def.Toughness - e.Work, tool);
            ks = k; power = k.Power;
        }
        var res = e.Strike(kind, power, Player.GlobalPosition);
        bool rock = e.Def.Family == "rocha";
        if (res is WorkResult.Worked or WorkResult.Depleted) TrainWork(e, e.Work - workBefore, res == WorkResult.Depleted); // T20: the work really taken off (the Ki finishes sooner, never adds practice)
        if (res is WorkResult.Worked or WorkResult.Depleted && e.Work > workBefore)
        {
            if (ks is { Reinforced: true }) PayToolKi(_lastSwing); // T05b: the Ki of a reinforced strike that worked
            WearHandOnce(_lastSwing, ks?.Wear ?? HandPerUse); // T18b: only a strike with real work wears the tool (T05b: the reinforced wear in place of the plain one)
        }
        switch (res)
        {
            case WorkResult.Worked:
                SaveWork(e); // T11: a cave's vein keeps its work in its place's memory
                Sfx?.Play(rock ? "stone" : "hit");
                break;
            case WorkResult.WrongTool:
                Sfx?.Play(rock ? "stone" : "parry");
                // T10: the shovel on a rock says what to do: a vein is the pickaxe's (and how to get it in hand); plain rock and wood are not for it
                string refusal = tool?.Kind == "pa" ? (rock && e.Def.Veined ? "O veio está exposto. Use a picareta." + PickaxeHint() : rock ? "Rocha dura demais para a pá." : "A pá não corta madeira.")
                    : e.Def.Refusal.Length > 0 ? e.Def.Refusal : $"{e.Def.Name}: essa ferramenta não serve.";
                if (ToolKiOn) { refusal += HudSettings.Current.ToolKi.NothingSpent; ToolKiSaid(_lastSwing); } // T05b
                if (Time.GetTicksMsec() - _refusedAt > 1500) { _refusedAt = Time.GetTicksMsec(); Hud.Toast(refusal); }
                break;
            case WorkResult.NotWorkable when rock && tool?.Kind == "picareta":
                Sfx?.Play("stone");
                if (ToolKiOn) ToolKiSaid(_lastSwing); // T05b
                if (Time.GetTicksMsec() - _refusedAt > 1500) { _refusedAt = Time.GetTicksMsec(); Hud.Toast("Esta pedra não tem veio: procure uma rocha com o veio claro à vista." + (ToolKiOn ? HudSettings.Current.ToolKi.NothingSpent : "")); }
                break;
        }
        return res;
    }

    /// <summary>
    /// T20: Lenhador / Minerador from a strike: the work it really removed (limited to what was left, so a vein half mined
    /// and finished later never counts twice; a better tool or the Ki only finishes it sooner), the finishing bonus when it
    /// fell and the variety bonus the first time of its species. A strike that did no work never gets here.
    /// </summary>
    private void TrainWork(WorldElement e, float work, bool finished)
    {
        if (Data.SkillOfFamily(e.Def.Family) is not { } skill) return;
        var sp = Data.SkillPractice;
        float done = Mathf.Max(0, work) * sp.PerWork;
        float amount = done + (finished ? sp.FinishBonus : 0);
        string reason = finished ? $"{e.Def.Name} {(e.Def.Family == "rocha" ? "esgotado" : "derrubado")} ({SkillNum(done)} do golpe + {SkillNum(sp.FinishBonus)} ao terminar)"
            : $"golpe em {e.Def.Name} ({SkillNum(e.Work)}/{SkillNum(e.Def.Toughness)} do trabalho)";
        Train(skill, amount, null, e.Def.Identity, reason, quiet: !finished);
    }

    // the strike that used an element up: its materials, once (the work is saved as full, so it never gives again)
    private void OnElementUsedUp(WorldElement e)
    {
        SaveWork(e);
        OnVeinMinedOut(e); // T10: a vein uncovered by the shovel empties its hole
        // T20: the Lenhador / Minerador grade adds to the yield (plains_progression.json → skills.<id>.extra_yield, bonus_chance)
        string? craft = Data.SkillOfFamily(e.Def.Family);
        int craftGrade = craft != null ? Skills.Grade(craft) : 0;
        var got = ResourceRules.Yield(e.Def, SeedInUse, e.PlaceId, Stats.Total("sor"), craft != null ? SkillDef.ByGrade(Data.Skill(craft).BonusChance, craftGrade) : 0);
        int extra = craft != null ? SkillDef.ByGrade(Data.Skill(craft).ExtraYield, craftGrade) : 0;
        if (extra > 0 && e.Def.Drops.Count > 0)
        {
            string main = e.Def.Drops[^1].Item; // the last drop is the main one: the log of a tree, the ore of a vein
            int at = got.FindIndex(x => x.Item == main);
            if (at >= 0) got[at] = (got[at].Item, got[at].Count + extra); else got.Add((main, extra));
        }
        var parts = new List<string>();
        foreach (var (item, count) in got)
        {
            Inventory.Add(item, count);
            Feed.Add("item:" + item, Catalog.Get(item).Name, count);
            bool bonus = e.Def.Bonus.Any(b => b.Item == item);
            parts.Add($"+{count} {Catalog.Get(item).Name}{(bonus ? " (achado!)" : "")}");
        }
        Sfx?.Play(e.Def.Family == "rocha" ? "stone" : e.Def.Family == "arvore" ? "gate" : "pickup");
        Hud.Toast($"{e.Def.Name}: " + (parts.Count > 0 ? string.Join(" · ", parts) : "nada aproveitável."));
        LastYield = got;
        if (e.Def.Xp > 0) GainXp(e.Def.Xp, e.Def.Name, quiet: true);
        CheckNewRecipes();
        RefreshRows();
    }

    /// <summary>What the last used-up element gave (checks).</summary>
    public List<(string Item, int Count)> LastYield { get; private set; } = new();

    /// <summary>Focuses the nearest visible animal within <see cref="FocusRadius"/>, or clears the focus.</summary>
    public void ToggleFocus()
    {
        if (Focused != null) { Focused = null; return; }
        Focused = GetTree().Cached("creatures").OfType<IHittable>().Where(h => h.CanBeHit && IsInstanceValid((Node)h))
            .OrderBy(h => h.GlobalPosition.DistanceTo(Player.GlobalPosition)).FirstOrDefault(h => h.GlobalPosition.DistanceTo(Player.GlobalPosition) < FocusRadius);
        if (Focused == null) Hud.Toast("Nenhum animal por perto para focar.");
    }

    /// <summary>The focus line for an animal: name, level, temper.</summary>
    public string Describe(IHittable h)
    {
        var c = Data.Creatures.TryGetValue(h.Kind, out var d) ? d : new CreatureDef { Name = h.Kind };
        if (h is Rabbit { Lunar: true } rl) return $"{rl.DisplayName} · Nv {h.Level} · Arisco"; // T08i
        if (h is Boar { IronHide: true } bi) return $"{bi.DisplayName} · Nv {h.Level} · {c.Temper}"; // T08i
        if (h is Deer dr) return $"{dr.DisplayName} · Nv {h.Level} · {dr.Temper}";
        if (h is Wolf wl) return $"{wl.DisplayName} · Nv {h.Level} · {wl.Temper}"; // T08f
        if (h is CaveCreature cc) return $"{cc.DisplayName} · Nv {h.Level} · {cc.Def.Temper}"; // T11
        if (h is SpiritOfMurin.Dungeons.Sentinel sn) return $"{sn.Def.Name} · Nv {h.Level} · {sn.Def.Temper}"; // T12
        if (h is SpiritOfMurin.Dungeons.Watcher wt) return $"{wt.Def.Name} · Nv {h.Level} · {(wt.Lit ? "aceso" : "apagado")}"; // T12b
        if (h is Hawk hk) return $"{hk.DisplayName} · Nv {h.Level} · {c.Temper}"; // T08g // T08e: the doe, the fawn, the stag, the Cervo de Cristal
        return $"{(h is Fox { Rare: true } ? "Raposa Prateada" : c.Name)} · Nv {h.Level} · {c.Temper}";
    }

    private void UpdateFocus()
    {
        if (Focused != null && (!IsInstanceValid((Node)Focused) || !Focused.CanBeHit || Focused.GlobalPosition.DistanceTo(Player.GlobalPosition) > FocusRadius * 1.4f)) Focused = null;
        if (Focused == null) Hud.SetFocus(null, 0);
        else Hud.SetFocus(Describe(Focused), Focused.HealthExact, Focused.HealthMax);
    }

    // ------------------------------------------------------------------ interaction

    /// <summary>The nearest thing E can act on, or null.</summary>
    /// <summary>Everything E can act on within reach now, nearest first (the trail's prints a little behind, as before).</summary>
    public List<Node2D> Interactables()
    {
        var found = new List<(Node2D N, float Score)>();
        foreach (var n in ActiveObjects.GetChildren())
        {
            if (n is SpiritOfMurin.Dungeons.IPlaceUse pu) // T12: a chest, the shortcut's door, a trap to disarm, the glint, the mark on the wall
            {
                var pn = (Node2D)n;
                float pd = pn.GlobalPosition.DistanceTo(Player.GlobalPosition);
                if (!pn.IsQueuedForDeletion() && (pu.Usable || n is SpiritOfMurin.Dungeons.ShortcutDoor) && pd <= InteractRadius + pu.UseReach) found.Add((pn, pd));
                continue;
            }
            if (n is CaveMouthNode or CaveExit or CaveSeal or CaveReward) // T11: a mouth, the exit, the seal, the dead end's reward
            {
                var cn = (Node2D)n;
                float cd = cn.GlobalPosition.DistanceTo(Player.GlobalPosition);
                if (!cn.IsQueuedForDeletion() && cd <= InteractRadius + (n is CaveSeal ? 22 : 10)) found.Add((cn, cd));
                continue;
            }
            if (n is Turtle tt) { if (!tt.IsQueuedForDeletion() && HerbInReach(tt)) found.Add((tt, tt.GlobalPosition.DistanceTo(Player.GlobalPosition))); continue; } // T08b: the Musgo-Antigo's herb
            if (n is DigSite ds) { if (!ds.IsQueuedForDeletion() && ds.Interactable && ds.GlobalPosition.DistanceTo(Player.GlobalPosition) <= InteractRadius) found.Add((ds, ds.GlobalPosition.DistanceTo(Player.GlobalPosition) + 6)); continue; } // T10: a sign to examine, a find to pick up (a herb or a print beside it keeps the T06 choice)
            if (n is not (Pickup or Carcass or TrackPrint or Campfire or MeditationMat) || n.IsQueuedForDeletion()) continue;
            var nd = (Node2D)n;
            float reach = n is Campfire or MeditationMat ? InteractRadius + 12 : InteractRadius;
            float d = nd.GlobalPosition.DistanceTo(Player.GlobalPosition);
            if (d <= reach) found.Add((nd, d + (n is TrackPrint ? 10 : 0)));
        }
        // one print per trail (the nearest): two prints of the same trail are one choice, not two "pegada" in the list
        var seen = new HashSet<string>();
        return found.OrderBy(f => f.Score).Where(f => f.N is not TrackPrint tp || seen.Add(tp.TrailId)).Select(f => f.N).ToList();
    }

    /// <summary>The target E acts on now: the chosen one among <see cref="Interactables"/> (the nearest unless the wheel chose another).</summary>
    public Node2D? ChosenTarget()
    {
        var list = Interactables();
        Choice.Update(list.Select(n => n.GetInstanceId().ToString()).ToList());
        return list.FirstOrDefault(n => n.GetInstanceId().ToString() == Choice.Chosen);
    }

    /// <summary>What a target is called in the list ("erva", "pegada", "carcaça de coelho"…).</summary>
    public string TargetName(Node2D n) => n switch
    {
        Pickup { ItemId: "moedas" } => "bolsinha de moedas",
        Pickup { ItemId: "grama_sangue" } => "erva",
        Pickup { ItemId: "raiz_amarga" } => "raiz",
        Pickup p => Catalog.Get(p.ItemId).Name.ToLowerInvariant(),
        Carcass c => c.Kind switch
        {
            "boar" => c.Rare ? "carcaça de Javali Casca-de-Ferro" : "carcaça de javali", "pheasant" => c.Rare ? "carcaça de Faisão Cauda-de-Fogo" : "carcaça de faisão",
            "viper" => c.Rare ? "carcaça de Víbora Jade" : "carcaça de víbora", "turtle" => c.Rare ? "carcaça de Tartaruga Musgo-Antigo" : "carcaça de tartaruga",
            "grasshopper" => "carcaça de gafanhoto", "mantis" => "carcaça de Louva-a-Deus Jade",
            "fox" => c.Rare ? "carcaça de Raposa Prateada" : "carcaça de raposa",
            "deer" => c.Rare ? "carcaça do Cervo de Cristal" : "carcaça de cerva", "deer_fawn" => "carcaça de filhote de cervo",
            "deer_stag" => c.Rare ? "carcaça do Cervo de Cristal" : "carcaça de cervo",
            "hawk" => c.Rare ? "carcaça de Falcão Asas-de-Nuvem" : "carcaça de falcão",
            "duck" => c.Rare ? "carcaça de Pato-de-Jade" : "carcaça de pato",
            "wolf" => "carcaça de lobo", "wolf_alpha" => c.Rare ? "carcaça do Alfa Carmesim" : "carcaça do Lobo Alfa",
            _ => c.Rare ? "carcaça de Coelho Lunar" : "carcaça de coelho",
        },
        Turtle => "erva no casco",
        DigSite ds => ds.CanExamine ? "pista no chão" : FindName(ds.Record?.FindNow ?? DigFind.Nothing).ToLowerInvariant(), // T10
        TrackPrint => "pegada",
        Campfire => "fogueira",
        MeditationMat => "esteira",
        SpiritOfMurin.Dungeons.DungeonStairs => "subida", // T12
        SpiritOfMurin.Dungeons.IPlaceUse pu => pu.UseName, // T12
        CaveSeal { Guided: true, Opened: true } => "descida",
        CaveMouthNode cm => $"entrada da {cm.Mouth.Name}", CaveExit => "saída", CaveSeal => "passagem fechada", CaveReward => "algo brilhando", // T11
        _ => n.Name,
    };

    public Node2D? NearestInteractable()
    {
        Node2D? best = null; float bestD = float.MaxValue;
        foreach (var n in ActiveObjects.GetChildren())
        {
            if (n is not (Pickup or Carcass or TrackPrint or Campfire or MeditationMat) || n.IsQueuedForDeletion()) continue;
            var nd = (Node2D)n;
            // a print only wins when it is clearly closer (10 px): a carcass, a plant or the fire beside a
            // trail's last prints must not be shadowed by them
            // the campfire and the mat are wider than a pebble, and the fire's base is solid: reach them from a bit farther
            float reach = n is Campfire or MeditationMat ? InteractRadius + 12 : InteractRadius;
            float d = nd.GlobalPosition.DistanceTo(Player.GlobalPosition), score = d + (n is TrackPrint ? 10 : 0);
            if (d <= reach && score <= bestD) { bestD = score; best = nd; }
        }
        return best;
    }

    private bool Blade => Player.Equipped != Player.Weapon.None;

    /// <summary>The nearest standing workable element within reach of the feet (≈ 30 px), or null.</summary>
    public WorldElement? NearestWorkable()
    {
        WorldElement? best = null; float bestD = 30;
        foreach (var n in GetTree().Cached("elements"))
            if (n is WorldElement { State: ElementState.Standing } e && e.Def.Workable)
            {
                float d = e.GlobalPosition.DistanceTo(Player.GlobalPosition) - e.Def.BaseHalfWidth;
                if (d < bestD) { bestD = d; best = e; }
            }
        return best;
    }

    private static string PartName(string part) => part switch { "hide" => "a pele", "meat" => "a carne", "feathers" => "as penas", "gland" => "a glândula de veneno", "shell" => "o casco", "herb" => "a erva", "chitin" => "a quitina", "leg" => "a pata serrilhada", "jadeblade" => "a lâmina de jade", "teeth" => "os dentes", "tail" => "a cauda", "antlers" => "a galhada", "crystal" => "o chifre de cristal", "fangs" => "as presas", "bloodfang" => "a presa sangrenta", "flight" => "as penas de voo", "talons" => "as garras", "plume" => "a pluma leve", _ => "as presas" };

    /// <summary>T08b: the parts that come off by hand (no blade needed): the pheasant's feathers, the turtle's shell and herb; T08c: the grasshopper's leg and the mantis's blade.</summary>
    public static bool ByHand(string part) => part is "feathers" or "shell" or "herb" or "leg" or "jadeblade" or "tail" or "plume";

    private void UpdatePrompt()
    {
        if (_placing && !Hud.AnyPanelOpen) { Target.Show(System.Array.Empty<string>(), 0, Vector2.Zero); PlacingPrompt(); return; } // T19: the preview's own prompt
        Node2D? t = null;
        if (!Hud.AnyPanelOpen)
        {
            t = ChosenTarget();
            var all = Interactables();
            if (t != null && all.Count > 1) Target.Show(all.Select(TargetName).ToList(), Mathf.Max(0, all.IndexOf(t)), t.GlobalPosition);
            else Target.Show(System.Array.Empty<string>(), 0, Vector2.Zero);
        }
        else Target.Show(System.Array.Empty<string>(), 0, Vector2.Zero);
        string? text = t switch
        {
            Pickup { ItemId: "moedas" } => Bindings.F("[use] · pegar a bolsinha de moedas"),
            Pickup p => Bindings.F("[use]") + $" · pegar {Catalog.Get(p.ItemId == "grama_sangue" ? HarvestRules.HerbItem(Data, Skills.Grade("erboristeria")) : p.ItemId).Name}",
            Carcass c => !Blade && !ByHand(c.Parts[0]) ? "precisa de uma lâmina na mão" : Bindings.F($"[use] · tirar {PartName(c.Parts[0])}" + (c.Parts[0] is "hide" or "tusks" or "crystal" ? " · [ki] com Ki" : "")),
            Turtle tu => HerbPrompt(tu),
            DigSite ds => ds.CanExamine ? Bindings.F("[use] · examinar o chão") : Bindings.F($"[use] · recolher {FindName(ds.Record?.FindNow ?? DigFind.Nothing)}"), // T10
            TrackPrint => Bindings.F("[use] · examinar a pegada"),
            Campfire cf => Bindings.F(cf.Lit ? "[use] · cozinhar" : "[use] · fogueira apagada: reacender ou recolher"), // T19
            MeditationMat => Bindings.F("[use] · meditar (grava a jornada)"),
            CaveMouthNode cm => Bindings.F($"[use] · entrar na {cm.Mouth.Name}"), // T11
            SpiritOfMurin.Dungeons.DungeonStairs => Bindings.F("[use] · subir para a Gruta do Eco"), // T12
            SpiritOfMurin.Dungeons.IPlaceUse pu => pu.UseHint(Player.GlobalPosition), // T12
            CaveSeal { Guided: true, Opened: true } => Bindings.F("[use] · descer"),
            CaveSeal { Guided: true } => Bindings.F("[use] · examinar a laje · [ki] dar Ki à laje"),
            CaveExit => Bindings.F("[use] · sair para a Planície"),
            CaveSeal => Bindings.F("[use] · examinar a passagem fechada"),
            CaveReward => Bindings.F("[use] · pegar"),
            _ => null,
        };
        if (t == null && !Hud.AnyPanelOpen && NearestWorkable() is { } we)
        {
            // a tree, a rock or a bamboo within reach: what the cut button does with what is in hand
            t = we;
            var tool = ToolInHand;
            text = tool != null && we.Def.Tools.Contains(tool.Kind)
                ? Bindings.F($"[cut] · {(we.Def.Family == "rocha" ? "quebrar" : "cortar")} {we.Def.Name.ToLowerInvariant()} ({WorkStrikesShort(we, tool)})") // T05b: the same count as the strike
                : tool?.Kind == "pa" && we.Def.Veined ? $"{we.Def.Name}: o veio está exposto. Use a picareta{PickaxeKey()}." // T10
                : $"{we.Def.Name}: precisa de {string.Join(" ou ", we.Def.Tools.Select(k => k switch { "machado" => "um machado", "picareta" => "uma picareta", "faca" => "uma faca", _ => k }))}";
        }
        Vector2 anchor = t?.GlobalPosition ?? Vector2.Zero;
        if (t == null && text == null && !Hud.AnyPanelOpen && DigPrompt() is { } dig) { text = dig.Text; anchor = dig.At; } // T10: the shovel in front of open ground
        Vector2 screen = t == null && text == null ? Vector2.Zero : GetViewport().GetCanvasTransform() * anchor;
        Hud.SetPrompt(text, screen);
        Hud.SetContext(ContextHints(t, text));
    }

    private int AddItem(string id, int n = 1)
    {
        int total = Inventory.Add(id, n);
        Feed.Add("item:" + id, Catalog.Get(id).Name, n); // over the head, adding up (T06)
        Hud.Log($"+{n} {Catalog.Get(id).Name}   (tem {total})");
        CheckNewRecipes();
        return total;
    }

    /// <summary>Acts on the nearest thing; <paramref name="withKi"/> is K (skin with Ki). Returns true when something happened.</summary>
    public bool TryInteract(bool withKi)
    {
        if (_useLatch) return false; // T11: the key that went in or out is spent until it is let go
        switch (withKi ? NearestInteractable() : ChosenTarget())
        {
            case CaveMouthNode cm when !withKi: return EnterCave(cm.Mouth); // T11
            case CaveExit when !withKi: if (Cave is SpiritOfMurin.Dungeons.DungeonWorld) LeaveDungeon(); else LeaveCave(); return true; // T12: the stairway goes back up to the cave
            case CaveSeal { Guided: true } gs when !withKi: return UseGuidedSeal(gs); // T12
            case CaveSeal cs when !withKi: return ExamineSeal(cs);
            case SpiritOfMurin.Dungeons.IPlaceUse pu when !withKi: return UsePlace(pu); // T12
            case CaveReward cr when !withKi: return TakeCaveReward(cr);
            case Pickup p: return withKi ? false : TakePickup(p);
            case Carcass c: return TakePart(c, withKi);
            case Turtle tu when !withKi: return PickHerb(tu); // T08b
            case TrackPrint t when !withKi: return Examine(t);
            case DigSite ds when !withKi: return ds.CanExamine ? ExamineDig(ds) : TakeDigFind(ds); // T10
            case Campfire cf when !withKi: return OpenFireMenu(cf); // T19: the list of what can be cooked here
            case MeditationMat m when !withKi: return Meditate(m);
        }
        if (withKi) Hud.Toast(Bindings.F("[ki]: aplique Ki ao esfolar, junto a uma carcaça."));
        return false;
    }

    private bool TakePickup(Pickup p)
    {
        if (!World.State.MarkCollected(p.FeatureId)) return false;
        World.Remove(p);
        if (p.ItemId == "moedas") { ReceiveCoins(Gen.Settings.CoinPouchAmount); Sfx?.Play("pickup"); return true; }
        if (p.ItemId == "trouxa_viajante") { OpenBundle(); return true; } // T18
        if (p.ItemId == "pa_velha") { AddItem("pa_velha"); OnOldShovelTaken(); Sfx?.Play("pickup"); return true; } // T10
        bool plant = p.ItemId is "grama_sangue" or "raiz_amarga";
        string item = p.ItemId == "grama_sangue" ? HarvestRules.HerbItem(Data, Skills.Grade("erboristeria")) : p.ItemId;
        AddItem(item);
        string source = plant ? "herb" : p.ItemId == "silex" ? "flint" : "";
        if (source.Length > 0 && Data.Secondary.ContainsKey(source) && HarvestRules.HasSecondary(SeedInUse, p.FeatureId, Stats.SecondaryChance))
        { Hud.Toast("Sorte: havia mais um."); AddItem(item); }
        if (plant)
        {
            Practice("erboristeria", p.FeatureId, p.ItemId);
            GainXp(Data.Xp.HerbHarvested, "planta nova");
        }
        return true;
    }

    private bool TakePart(Carcass c, bool withKi)
    {
        string part = c.Parts[0], kind = c.Kind;
        if (!Blade && !ByHand(part)) { Hud.Toast("Sem lâmina não dá para aproveitar a caça."); return false; } // T08a/T08b: feathers, shell and herb come off by hand
        if (part == "hide" && HandBroken) { Hud.Toast($"{UnitName(HandUnitNow!)} está quebrada: não esfola até ser consertada."); return false; } // T18b
        if (!World.State.MarkPartTaken(c.CreatureId, part)) { c.Parts.RemoveAt(0); return false; }
        c.Parts.RemoveAt(0);
        switch (part)
        {
            case "hide":
            {
                int g = Skills.Grade("esfolar");
                if (withKi && g < 1) Hud.Toast("Esfolar Bruto: ainda não sabe guiar o Ki pela lâmina (precisa de Iniciante).");
                else if (withKi && Ki < Data.Base.KiPreserveCost) Hud.Toast($"Ki insuficiente ({Data.Base.KiPreserveCost:0} para preservar).");
                var h = HarvestRules.Skin(Data, kind == "fox" && c.Rare ? "fox_silver" : kind == "wolf_alpha" && c.Rare ? "wolf_crimson" : kind == "boar" && c.Rare ? "boar_iron" : kind == "rabbit" && c.Rare ? "rabbit_lunar" : kind, g, withKi, Ki); // T08i: the Casca-de-Ferro's and the Lunar's // T08d: the Prateada's coat
                Ki -= h.KiSpent;
                if (h.KiSpent > 0) Hud.Toast($"Um fio de Ki guia a lâmina (−{h.KiSpent:0} Ki): o material sai um grau acima.");
                AddItem(h.Item);
                Practice("esfolar", c.CreatureId, kind);
                WearHand(HandPerUse); // T18b: each carcass skinned wears the blade
                break;
            }
            case "meat":
            {
                int n = HarvestRules.MeatCount(Data, Skills.Grade("preparo"));
                AddItem(kind switch { "boar" => "carne_rija", "pheasant" or "duck" => "carne_ave", "turtle" => "carne_tartaruga", "fox" => "carne_raposa", "deer" or "deer_fawn" or "deer_stag" => "carne_cervo", "wolf" or "wolf_alpha" or "wolf_pup" => "carne_lobo", "hawk" => "carne_ave", _ => "carne_macia" }, n);
                // T08f (decision of 2026-11-30): the bones of the bigger animals, from Preparo de Caça Iniciante
                if (Data.Bones.Kinds.Contains(kind) && Skills.Grade("preparo") >= Data.Bones.MinGrade) AddItem(Data.Bones.Item, Data.Bones.Count);
                if (Data.Secondary.TryGetValue(kind, out var sec) && HarvestRules.HasSecondary(SeedInUse, c.CreatureId, Stats.SecondaryChance))
                { Hud.Toast("Sorte: um tendão inteiro."); AddItem(sec); }
                Practice("preparo", c.CreatureId, kind);
                break;
            }
            case "feathers" when kind == "duck": // T08h: the duck's feathers (Penas de Faisão: the creator's decision), the Pato-de-Jade's Penas de Jade
            {
                var dks = DuckSettings.Current;
                AddItem(c.Rare ? "penas_jade" : "penas_faisao", c.Rare ? dks.RareFeathers : dks.Feathers);
                if (c.Rare) Hud.Toast("Penas de Jade: leves e frescas como a água do lago.", important: true);
                break;
            }
            case "feathers": // T08a: the pheasant's feathers, once per carcass (the Cauda-de-Fogo's are the rare ones)
            {
                var ps = PheasantSettings.Current;
                AddItem(c.Rare ? "penas_cauda_de_fogo" : "penas_faisao", c.Rare ? ps.RareFeathers : ps.Feathers);
                if (c.Rare) Hud.Toast("Penas de Cauda-de-Fogo: valem muito na primeira vila.", important: true);
                break;
            }
            case "gland": // T08b: the viper's venom gland (Preparo de Caça; Extração and Alquimia do not exist yet)
                AddItem(c.Rare ? "glandula_jade" : "glandula_veneno");
                Practice("preparo", c.CreatureId, kind);
                if (c.Rare) Hud.Toast("Glândula de Jade: base de antídotos e de revestir lâminas, mais adiante.", important: true);
                break;
            case "shell": // T08b: the turtle's shell, by hand
                AddItem(c.Rare ? "casco_espiritual" : "carapaca_rachada");
                if (c.Rare) Hud.Toast("Casco Espiritual: as ervas do musgo ainda vivem nele.", important: true);
                break;
            case "herb": // T08b: the Musgo-Antigo's herb, if it was not picked alive
                AddItem("erva_agua");
                Practice("erboristeria", c.CreatureId + "#erva", "erva_agua");
                break;
            case "chitin": // T08c: the chitin, with a blade (Esfolar; the Extração does not exist yet)
                AddItem(kind == "mantis" ? "quitina_jade" : "quitina_leve");
                Practice("esfolar", c.CreatureId, kind);
                if (kind == "mantis") Hud.Toast("Quitina de Jade: leve e dura, guardada para mais adiante.", important: true);
                break;
            case "leg": // T08c: the serrated leg comes off by hand — an improvised blade (equip it from the bag)
                AddItem("pata_serrilhada");
                Hud.Toast(Bindings.F("Pata Serrilhada: uma lâmina improvisada. Equipe pela bolsa ([inventory])."));
                break;
            case "flight": // T08g: the flight feathers, with a blade: more of them whole with a better Esfolar
            {
                var hs = HawkSettings.Current;
                AddItem("penas_voo", hs.FlightFeathers + hs.FlightFeathersPerGrade * Skills.Grade("esfolar"));
                Practice("esfolar", c.CreatureId, kind);
                break;
            }
            case "plume": // T08g: the Asas-de-Nuvem's Pluma Leve, by hand
                AddItem("pluma_leve");
                Hud.Toast("Pluma Leve: quase não pesa na mão, e o vento parece segui-la. Rara, para as técnicas de movimento mais adiante.", important: true);
                break;
            case "talons": // T08g: the talons, with a blade (Preparo de Caça)
                AddItem("garras_falcao");
                Practice("preparo", c.CreatureId + "#garras", kind);
                break;
            case "fangs": // T08f: the wolf's fangs, with a blade (Preparo de Caça); the alpha's two pairs
                AddItem("presas_lobo", kind == "wolf_alpha" ? 2 : 1);
                Practice("preparo", c.CreatureId + "#presas", kind);
                break;
            case "bloodfang": // T08f: the Alfa Carmesim's Presa Sangrenta
                AddItem("presa_sangrenta");
                Practice("preparo", c.CreatureId + "#presas", kind);
                Hud.Toast("Presa Sangrenta: o vermelho do Alfa Carmesim não sai dela. Rara.", important: true);
                break;
            case "antlers": // T08e: the stag's antlers, with a blade (Preparo de Caça)
                AddItem("chifre_cervo");
                Practice("preparo", c.CreatureId + "#galhada", kind);
                break;
            case "crystal": // T08e: the Cervo de Cristal's antlers: whole only with a steady hand (Esfolar), or a thread of Ki
            {
                int g = Skills.Grade("esfolar");
                if (withKi && g < 1) Hud.Toast("Esfolar Bruto: ainda não sabe guiar o Ki pela lâmina (precisa de Iniciante).");
                var h = HarvestRules.Skin(Data, "deer_crystal", g, withKi, Ki);
                Ki -= h.KiSpent;
                AddItem(h.Item);
                Practice("esfolar", c.CreatureId + "#cristal", kind);
                Hud.Toast(h.Item == "chifre_cristal" ? "Chifre de Cristal, inteiro: o Ki ainda corre dentro dele. Um catalisador espiritual, guardado para mais adiante."
                    : Bindings.F("O cristal trinca na lâmina: só lascas. Com Esfolar Adepto (ou guiando o Ki com [ki]) ele sai inteiro."), important: true);
                break;
            }
            case "teeth": // T08d: the fox's teeth, with a blade (Preparo de Caça)
                AddItem("dentes_raposa");
                Practice("preparo", c.CreatureId + "#dentes", kind);
                break;
            case "tail": // T08d: the fox's tail, by hand
                AddItem(c.Rare ? "cauda_raposa_prateada" : "cauda_raposa");
                if (c.Rare) Hud.Toast("Cauda de Raposa Prateada: escura, de ponta branca. Rara.", important: true);
                break;
            case "jadeblade": // T08c: the mantis's blade, by hand
                AddItem("lamina_jade");
                Hud.Toast("Lâmina de Jade: o braço do louva-a-deus, guardado para mais adiante.", important: true);
                break;
            default:
            {
                int g = Skills.Grade("esfolar");
                if (withKi && g < 3) Hud.Toast("Extração espiritual pede Esfolar Mestre.");
                var (item, spent) = HarvestRules.SpiritualPart(Data, kind, kind == "boar" && c.Rare ? "presa_pesada" : "presa_javali", g, withKi, Ki); // T08i: the Casca-de-Ferro's Presa Pesada
                Ki -= spent;
                AddItem(item);
                break;
            }
        }
        if (c.Parts.Count == 0) World.Remove(c);
        return true;
    }

    /// <summary>The hint of the last print examined (for checks): centre angle and half width.</summary>
    public (float Center, float Half) LastTrackSector { get; private set; }
    /// <summary>The last print examined (for checks).</summary>
    public TrackPrint? LastTrackPrint { get; private set; }

    private bool Examine(TrackPrint t)
    {
        int g = Skills.Grade("rastreamento");
        bool boar = t.Hoof;
        var target = World.Objects.GetChildren().OfType<IHittable>().FirstOrDefault(h => h.CreatureId == t.CreatureId);
        Vector2 at = target?.GlobalPosition ?? (World.State.CarcassAt(t.CreatureId) ?? t.GlobalPosition + t.Dir * 200);
        // T07: the hint points to where the animal (or its burrow) really is, as precise as the grade allows
        Vector2 real = at - t.GlobalPosition; if (real.LengthSquared() < 1) real = t.Dir;
        var sector = TrackingRules.Sector(real, g, t.FeatureId, FaunaSettings.Current);
        LastTrackSector = sector; LastTrackPrint = t;
        World.Objects.AddChild(new TrackHint { Sector = sector, Life = FaunaSettings.Current.TrackHintSeconds, GlobalPosition = t.GlobalPosition });
        string age = t.Fresh ? (t.Age < 20 ? " Frescas: o animal passou agora há pouco." : $" Deixadas há uns {Mathf.RoundToInt(t.Age / 10f) * 10} segundos.") : "";
        if (t.DeerHoof) return ExamineDeer(t, g, target, at, sector); // T08e
        if (t.WolfPaw) return ExamineWolf(t, g, target, at, sector); // T08f
        if (t.HawkMark) return ExamineHawk(t, g, target); // T08g
        bool fox = t.FoxPaw; // T08d
        string kindName = boar ? "javali" : fox ? "raposa" : "coelho", kindId = boar ? "boar" : fox ? "fox" : "rabbit";
        string first = boar ? "Pegadas de casco, fundas" : fox ? "Pegadas de raposa: quatro dedos e uma almofada, uma atrás da outra, em linha" : "Pegadas pequenas, de coelho";
        string text = $"{first}.{age} Levam {TrackingRules.Words(sector, g)}.";
        if (g >= 1) text += $" O rastro termina a uns {Mathf.RoundToInt(at.DistanceTo(t.GlobalPosition) / 32f)} passos.";
        if (g >= 2) text += $" Pela marca: {kindName} de Nv {World.LevelOf(kindId, t.CreatureId)}.";
        // T08i: Adepto reads the rare ones in the marks
        if (g >= 2 && target is Rabbit { Lunar: true }) text += " Fios de pelo prateado presos na relva: um Coelho Lunar.";
        if (g >= 2 && target is Boar { IronHide: true }) text += " Cascos fundos e riscos de cerdas duras como agulhas: um Javali Casca-de-Ferro.";
        // Adepto: a fox's trail that runs over a rabbit's says it was hunting; Mestre: and whether it got the rabbit
        if (fox && g >= 2 && target is Fox fx)
        {
            if (fx.Brain.PreyId.Length > 0) text += " Ela segue um coelho agora.";
            else if (g >= 3 && fx.Brain.Outcomes["caught"] > 0) text += " Ela já pegou um coelho por aqui.";
            else if (g >= 3 && fx.Brain.Outcomes["burrow"] > 0) text += " Um coelho escapou dela pela toca.";
        }
        if (World.State.CarcassAt(t.CreatureId) != null) text += " (O animal já foi caçado.)";
        Hud.Toast(text);
        AddClue("rastro-" + t.TrailId, text, t.GlobalPosition, t.GlobalPosition + t.Dir * 200);
        // the next prints shine along the trail (from Iniciante)
        if (g >= 1)
            foreach (var p in World.Objects.GetChildren().OfType<TrackPrint>().Where(p => p.TrailId == t.TrailId && p.Index > t.Index && (g >= 3 || p.Index <= t.Index + 3)))
                p.Glow = g >= 3 ? -1f : 4f; // Mestre: the whole trail ahead keeps shining
        if (t.CreatureId.Length > 0) SeenAnimals.Add(t.CreatureId); // tracked: it shows on the map
        if (World.State.MarkTrailExamined(t.TrailId))
        {
            Practice("rastreamento", t.TrailId, TrackKind(t));
            GainXp(Data.Xp.TrailExamined, "pista nova");
        }
        return true;
    }

    /// <summary>A direction in words (8 points, screen y down).</summary>
    public static string Compass(Vector2 d)
    {
        string[] names = { "o leste", "o sudeste", "o sul", "o sudoeste", "o oeste", "o noroeste", "o norte", "o nordeste" };
        int i = Mathf.PosMod(Mathf.RoundToInt(d.Angle() / (Mathf.Pi / 4)), 8);
        return names[i];
    }

    // T19: a lit fire (the clearing's or one built, in the place you are in) within acampamento.json → cook_radius
    private bool NearStation(string station) => station.Length == 0 || (station == "fogueira" && LitFireNear() != null);

    private bool Meditate(MeditationMat m)
    {
        var near = GetTree().Cached("creatures").OfType<IHittable>().FirstOrDefault(b => b is IGuarded { Guarding: true } && b.GlobalPosition.DistanceTo(Player.GlobalPosition) < 200);
        if (near != null) { Hud.Toast(near is Deer ? "Não dá para meditar com um cervo investindo." : "Não dá para meditar com um javali investindo."); return false; }
        Spot = m.GlobalPosition + new Vector2(0, 12);
        TryBreakthrough(); // T13: with the stone read and the understandings, the body breaks through (once), before the save
        Ki = Stats.MaxKi;
        Player.RestoreVigor(Player.MaxVigor);
        m.Shine = 1.6f;
        var w = SaveGame.Save(SavePath, Snapshot()); // Atelier 06: "gravada" only after the file was confirmed and in place
        bool ok = w.Ok;
        if (ok) { Hud.Toast("Meditação gravada. Ki e vigor cheios."); Hud.Toast("Se cair, volta a esta esteira. Se fechar o jogo, Continuar volta aqui."); }
        else Hud.Toast($"A meditação não foi gravada: {w.Message}. A jornada anterior continua salva.");
        return ok;
    }

    /// <summary>The journey as it would be written now.</summary>
    public SaveData Snapshot()
    {
        var (collected, dead, parts, trails) = World.State.Snapshot();
        var skills = Skills.Snapshot();
        var save = new SaveData
        {
            Seed = SeedInUse, Spot = new[] { Spot.X, Spot.Y }, Hour = Sky.Hour,
            Collected = collected, Dead = dead.ToDictionary(kv => kv.Key, kv => new[] { kv.Value.X, kv.Value.Y }), PartsTaken = parts, Trails = trails,
            Inventory = Inventory.Entries.Select(e => new SavedItem { Id = e.Id, Count = e.Count }).ToList(),
            Equipped = Player.Equipped switch { Player.Weapon.Knife => "knife", Player.Weapon.Sword => "sword", Player.Weapon.Axe => "axe", Player.Weapon.Pickaxe => "pickaxe", Player.Weapon.Shovel => "shovel", _ => "none" },
            EquippedItem = EquippedItem, Worked = World.State.WorkSnapshot(),
            Grove = Gen.GroveAnchor is { } grove ? new[] { grove.X, grove.Y } : null, // T08e
            WolfDen = Gen.DenAnchor is { } den ? new[] { den.X, den.Y } : null, // T08f
            Health = Player.Health, Vigor = Player.Vigor, Ki = Ki,
            Level = Stats.Level, Xp = Stats.Xp, Points = Stats.Points, TotalXp = Stats.TotalXp, Attributes = Stats.Attributes,
            Practice = skills.Practice.ToDictionary(kv => kv.Key, kv => (int)kv.Value), PracticeKeys = skills.Keys,
            SkillPractice = skills.Practice, SkillVariety = skills.Variety, SkillLast = skills.Last, Crafted = _crafted.ToList(),
            Region = "planicie", Phase = "planicie", Book = Book, LossApplied = LossApplied, TechniquesReturned = TechniquesReturned,
            Explored = Explored.Select(c => new[] { c.X, c.Y }).ToList(), SeenAnimals = SeenAnimals.OrderBy(a => a).ToList(), Markers = MapMarkers.Select(m => new[] { m.X, m.Y }).ToList(), Clues = Clues.ToList(), Coins = Wallet.Coins,
        };
        SnapshotEquipment(save); // T18
        SnapshotUnits(save); // T18b
        SnapshotCreek(save); // T08b: the venom left
        SnapshotBleed(save); // 2026-12-02: the bleeding left
        SnapshotRealm(save); // T13: the realm, the stone read, the understandings, the breakthroughs
        SnapshotPockets(save); // T06b
        SnapshotLakes(save); // T09: where the lakes may not go
        SnapshotWeather(save); // T09: the weather clock and the puddles
        SnapshotDucks(save); // T08h: the flocks away from their lake
        SnapshotCaves(save); // T11: the blocks a cave may not use, the Gruta do Eco's tile
        SnapshotDigs(save); // T10: the holes, the signs' blocked tiles, the Pá Velha, the places below
        SnapshotCamp(save); // T19: the fires built, with their fuel and shelter
        SnapshotFood(save); // T19: the tea's Ki and the infusion's protection
        SnapshotMastery(save); // atelier 04: the practice, the crossings' places and banks
        SnapshotVillage(save); // T15: the village's place, the stall's stock, the orders, the dawns
        return save;
    }

    // ------------------------------------------------------------------ inventory

    /// <summary>Opens or closes the inventory (the body stops while it is open).</summary>
    public void ToggleInventory()
    {
        if (Hud.SheetOpen) Hud.ShowSheet(false);
        bool open = !Hud.InventoryOpen;
        _cookFire = null; // T19: the bag key opens the normal bag (the fire's list opens with E at a fire)
        _villageStation = null; // T15: and leaves the stall's or the workshop's list
        if (open) { Hud.Bag.ActiveTab = 0; Hud.SetRows(new()); } // the bag opens on "Tudo" (T06)
        RefreshRows();
        Hud.ShowInventory(open);
        Player.InputLocked = open;
        if (!open) Player.ReleaseGuard();
    }

    private void RefreshHands() => Hud.SetHands((EquippedItem.Length > 0 ? Catalog.Get(EquippedItem).Name : Player.Equipped == Player.Weapon.Sword ? "espada" : "vazias")
        + (HasPocket("erva") || HasPocket("comida") ? Bindings.F(" · Bolsa Simples ([heal] erva, [eat] comida)") : ""));

    /// <summary>
    /// Puts an item in the hand (its <c>equip</c>: knife, axe, pickaxe) or empties the hand (""). The tool's numbers
    /// (reach, damage) come from the item's <c>tool</c> data.
    /// </summary>
    public void Equip(string itemId)
    {
        var d = itemId.Length > 0 ? Catalog.Get(itemId) : null;
        EquippedItem = d == null || d.Equip.Length == 0 ? "" : itemId;
        TakeHandUnit(EquippedItem); // T18b: which unit of it
        Player.Equipped = d?.Equip switch { "knife" => Player.Weapon.Knife, "axe" => Player.Weapon.Axe, "pickaxe" => Player.Weapon.Pickaxe, "shovel" => Player.Weapon.Shovel, "weapon" => Player.Weapon.Sword, _ => Player.Weapon.None };
        ApplyWeapon(d); // T18: the weapon's drawing, numbers and techniques
        Player.ToolReach = d?.Tool?.Reach ?? 0; Player.ToolDamage = d?.Tool?.Damage ?? 0;
        UpdateCutCost(); // T10: the shovel's Vigor per strike
        ApplyStats(); // T18c: the bonus and the conduction of what is in hand now (the one before leaves with it)
        RefreshHands();
    }

    /// <summary>The tool in hand (null with empty hands or a weapon that is no tool).</summary>
    public ToolDef? ToolInHand => EquippedItem.Length > 0 ? Catalog.Get(EquippedItem).Tool : null;

    /// <summary>What using an item does now, in words (shown in the inventory).</summary>
    public string Effect(ItemDef d)
    {
        var parts = new List<string>();
        if (d.RegenAmount > 0) parts.Add($"+{d.RegenAmount * (d.Medicine ? Stats.MedicinePotency : 1):0.0} Vida em {d.RegenSeconds:0} s");
        if (d.HealNow > 0) parts.Add($"+{d.HealNow * (d.Medicine ? Stats.MedicinePotency : 1):0.0} Vida na hora");
        if (d.VigorNow > 0) parts.Add($"+{HarvestRules.CookedVigor(Data, d.VigorNow, Skills.Grade("preparo")):0} vigor");
        if (d.Antidote) parts.Add("neutraliza o veneno da víbora"); // T08b
        if (d.Passive.Length > 0) parts.Add(Bindings.F(d.Passive)); // T06b: the passive names keys with tokens ([heal], [eat]), so a remap shows
        return parts.Count == 0 ? "" : "Efeito: " + string.Join(", ", parts) + ".";
    }

    /// <summary>The bag's open tab id ("tudo", "ferramenta", …, "fabricacao").</summary>
    public string BagTab => BagRules.Tabs[Mathf.Clamp(Hud.Bag.ActiveTab, 0, BagRules.Tabs.Length - 1)].Id;

    /// <summary>Opens a tab of the bag (wrapping around).</summary>
    public void SetBagTab(int t)
    {
        int n = BagRules.Tabs.Length;
        Hud.Bag.ActiveTab = ((t % n) + n) % n;
        _cookFire = null; // T19: changing the tab leaves the fire's list
        _villageStation = null; // T15: and the stall's or the workshop's
        Hud.SetRows(new()); // the selection goes back to the first slot
        RefreshRows();
    }

    // the numbers of a thing held in hand: reach and damage on animals (FOR included); the knife's when it has none of its own
    private (float Reach, float Damage) HandNumbers(ItemDef? d)
    {
        if (d == null) return (0, 0);
        float reach = d.Tool is { Reach: > 0 } t ? t.Reach : Player.Tuning.KnifeReach;
        int dmg = d.Tool is { Damage: > 0 } t2 ? t2.Damage : Player.Tuning.KnifeDamage;
        return (reach, dmg * Stats.MeleeDamageMultiplier);
    }

    // how an item that goes in the hand compares with what is in the hand now, in strikes on the same tree or rock
    private List<PlainsHud.BagLine> CompareLines(ItemDef other)
    {
        var lines = new List<PlainsHud.BagLine>();
        if (other.Equip.Length == 0) return lines;
        if (other.Id == EquippedItem) { lines.Add(new("Está na sua mão.", PlainsHud.BagLineKind.Head)); return lines; }
        if (other.Wear != null || other.Tool == null) return lines; // T18: clothes and weapons without a tool compare in EquipCompareLines
        var hand = EquippedItem.Length > 0 ? Catalog.Get(EquippedItem) : null;
        var (hr, hd) = HandNumbers(hand); var (or, od) = HandNumbers(other);
        lines.Add(new(hand == null ? $"Mãos vazias → com {other.Name}:" : $"Na mão: {hand.Name} → se trocar:", PlainsHud.BagLineKind.Head));
        foreach (var c in BagRules.CompareTools(hand?.Tool, hr, hd, other.Tool, or, od, Elements.All.Values))
            lines.Add(new($"{c.What}: {c.Hand} → {c.Other}", c.Better ? PlainsHud.BagLineKind.Better : c.Worse ? PlainsHud.BagLineKind.Worse : PlainsHud.BagLineKind.Plain));
        return lines;
    }

    private void RefreshRows()
    {
        var rows = new List<PlainsHud.Row>();
        string tab = BagTab;
        var slots = QuickSlots();
        if (_cookFire != null) { Hud.SetRows(FireRows()); Hud.SetMoney(Wallet.Coins); RefreshHands(); return; } // T19: E at a fire
        if (_villageStation != null) { Hud.SetRows(VillageRows()); Hud.SetMoney(Wallet.Coins); RefreshHands(); return; } // T15: Tia Lumi's stall, Mestre Brasa's workshop
        if (tab != "fabricacao")
            foreach (var (id, count) in BagEntries())
            {
                var d = Catalog.Get(id);
                if (!BagRules.InTab(d, tab)) continue;
                bool worn = d.Wear != null && IsWorn(id); // T18: the robe and the hat on the body
                bool inHand = id == EquippedItem || worn;
                string tag = d.Wear != null ? (worn ? (d.Wear.Slot == "cabeca" ? "  [na cabeça]" : "  [vestindo]") : Bindings.F("  [[use]: vestir]"))
                    : d.Equip.Length > 0 ? (inHand ? "  [na mão]" : Bindings.F("  [[use]: equipar]")) : d.Place.Length > 0 ? Bindings.F("  [[use]: montar]") : d.Usable ? Bindings.F("  [[use]: usar]") : "";
                string action = d.Wear != null ? (worn ? (d.Base ? "Vestindo" : "Tirar") : "Vestir") : d.Equip.Length > 0 ? (inHand ? "Na mão" : "Equipar") : d.Place.Length > 0 ? "Montar"
                    : d.Usable ? (id.StartsWith("carne") || id.StartsWith("broto") || id.StartsWith("caldo") ? "Comer" : id.StartsWith("cha_") || id.StartsWith("infusao") ? "Beber" : "Usar") : "";
                string detail = (d.Description + " " + Effect(d)).Trim() + (action.Length > 0 ? "" : id.StartsWith("carne") ? " Crua: asse na fogueira (Fabricação) para poder comer." : " Material: serve para fabricar.");
                int slot = System.Array.IndexOf(slots, id);
                if (Wears(id)) { rows.AddRange(UnitRows(d, slot >= 0 ? QuickKey(slot) : "")); continue; } // T18b: one slot per unit
                rows.Add(new PlainsHud.Row(false, id, $"{d.Name} ×{count}{tag}", detail, d.Wear != null ? !(worn && d.Base) : !inHand, Icon: id, Count: count, Equipped: inHand, Action: action, Name: d.Name,
                    Lines: CompareLines(d).Concat(EquipCompareLines(d)).Concat(EffectNowLines(d)).ToList(), Slot: slot >= 0 ? QuickKey(slot) : ""));
            }
        else
        {
            bool first = true;
            foreach (var r in Catalog.Recipes.Where(RecipeKnown)) // T10: the Pá Lapidada shows once the Pá Velha was found
            {
                var o = Catalog.Get(r.Output);
                var needs = BagRules.Needs(r, Inventory.Count, Catalog);
                string where = r.Station == "fogueira" ? " · na fogueira" : "";
                bool can = Inventory.CanCraft(r) && NearStation(r.Station);
                string need = !Inventory.CanCraft(r) ? "Falta: " + string.Join(", ", needs.Where(n => !n.Ok).Select(n => $"{n.Needed - n.Have} {n.Name}").Concat(r.Needs.Where(kv => Inventory.Count(kv.Key) < kv.Value).Select(kv => $"{Catalog.Get(kv.Key).Name} (fica na bolsa)"))) : !NearStation(r.Station) ? "Só junto a uma fogueira acesa." : "";
                var lines = new List<PlainsHud.BagLine> { new("Ingredientes:", PlainsHud.BagLineKind.Head) };
                lines.AddRange(needs.Select(n => new PlainsHud.BagLine((n.Ok ? "✓ " : "✗ ") + n.Line, n.Ok ? PlainsHud.BagLineKind.Ok : PlainsHud.BagLineKind.Missing)));
                lines.AddRange(r.Needs.Select(kv => new PlainsHud.BagLine($"{(Inventory.Count(kv.Key) >= kv.Value ? "✓" : "✗")} {Catalog.Get(kv.Key).Name} na bolsa (não se gasta)", Inventory.Count(kv.Key) >= kv.Value ? PlainsHud.BagLineKind.Ok : PlainsHud.BagLineKind.Missing))); // T19
                if (r.Station == "fogueira") lines.Add(new(NearStation(r.Station) ? "✓ junto a uma fogueira acesa" : "✗ só junto a uma fogueira acesa", NearStation(r.Station) ? PlainsHud.BagLineKind.Ok : PlainsHud.BagLineKind.Missing));
                lines.AddRange(RecipeOutcomeLines(r)); // T19: what it makes, one portion's effect now, the practice
                lines.AddRange(CompareLines(o)); lines.AddRange(EquipCompareLines(o)); // T18: weapons and clothes compare too
                string inputs = string.Join(" + ", r.Inputs.Select(kv => $"{Catalog.Get(kv.Key).Name} {Inventory.Count(kv.Key)}/{kv.Value}"));
                rows.Add(new PlainsHud.Row(true, r.Id, $"{(r.Count > 1 ? r.Count + "× " : "")}{o.Name}  ({inputs}){where}", $"Resultado: {r.Count} {o.Name}. {o.Description} {Effect(o)}".Trim(), can, first ? "Fabricar" : "",
                    Icon: r.Output, Count: r.Count, Action: "Fabricar", Name: $"Fabricar {o.Name}", Need: need, Lines: lines));
                first = false;
            }
        }
        Hud.SetRows(rows);
        Hud.SetMoney(Wallet.Coins);
        RefreshHands();
    }

    /// <summary>Uses, equips or crafts the selected inventory row.</summary>
    public void ActOnSelection()
    {
        if (Hud.Rows.Count == 0) return;
        var row = Hud.Rows[Hud.Selected];
        if (row.Id.StartsWith("fogueira:")) { FireAction(row.Id); return; } // T19: firewood, taking the fire down
        if (row.Id.StartsWith("vila:")) { VillageAction(row.Id); return; } // T15: buy, sell, repair, order, pick up
        if (row.Id.StartsWith("conserto:")) { if (int.TryParse(row.Id["conserto:".Length..], out int uid)) RepairAtFire(uid); return; } // T18b
        if (row.IsRecipe) Craft(row.Id);
        else UseItem(row.Id);
    }

    /// <summary>Crafts a recipe by id (consumes the inputs once). Returns true when it was made.</summary>
    public bool Craft(string recipeId)
    {
        var r = Catalog.Recipes.FirstOrDefault(x => x.Id == recipeId);
        if (r == null || !RecipeKnown(r)) return false;
        if (!NearStation(r.Station)) { Hud.Toast("Isso se faz junto a uma fogueira acesa (a da clareira ou uma que você montou)."); return false; }
        if (r.Station != "fogueira") _craftGrade = Skills.Grade("fabricacao"); // T18b: a piece made now gets the grade's maximum
        bool made = Inventory.Craft(r);
        _craftGrade = -1;
        if (!made)
        {
            var missing = r.Inputs.Where(kv => Inventory.Count(kv.Key) < kv.Value).Select(kv => Catalog.Get(kv.Key).Name);
            Hud.Toast("Falta: " + string.Join(", ", missing));
            return false;
        }
        var o = Catalog.Get(r.Output);
        string used = string.Join(", ", r.Inputs.Select(kv => $"{Catalog.Get(kv.Key).Name} −{kv.Value}"));
        bool meat = r.Output.StartsWith("carne");
        Hud.Toast($"{(r.Station == "fogueira" ? (meat ? "Assou" : "Preparou") : "Fabricou")} {r.Count} {o.Name} ({used}). {Effect(o)}".Trim());
        // T20/T19: the practice goes to the recipe's proficiency (recipes[].skill; empty: preparo at the fire, fabricacao at
        // the bench), once per recipe made; building, refuelling or taking down a fire and wearing a piece never come here
        var (skill, amount, variety, _) = RecipePractice(r);
        if (r.Station == "fogueira")
        {
            // every piece cooked is new: no key (T20), the first of each kind gives the variety bonus
            Train(skill, amount, null, variety, $"{(meat ? "assar" : "preparar")} {r.Count} {o.Name}");
            GainXp(Data.Xp.MeatCooked, meat ? "carne assada" : "preparo na fogueira");
        }
        else
        {
            // T20: Fabricação once per recipe made: the inputs used and the pieces finished, the discovery once per identity
            // (equipping the piece or using the pockets G and H never comes here)
            int inputs = r.Inputs.Values.Sum();
            Train(skill, amount, null, variety, $"fabricar {r.Count} {o.Name} ({inputs} ingrediente{(inputs == 1 ? "" : "s")})");
            if (_crafted.Add(r.Id)) GainXp(Data.Xp.FirstCraft, $"primeira {o.Name}");
        }
        if (Catalog.Get(r.Output).Pockets.Count > 0) AnnouncePockets(made: true); // T06b: the two pockets, said once
        RefreshRows();
        return true;
    }

    /// <summary>Uses or equips an item by id. Returns true when something happened.</summary>
    public bool UseItem(string id)
    {
        // T18b: a bag row of one unit ("picareta_pedra@7") equips or wears that unit
        int at = id.IndexOf('@');
        if (at > 0) { int.TryParse(id[(at + 1)..], out _preferUnit); id = id[..at]; }
        else _preferUnit = 0;
        var d = Catalog.Get(id);
        if (d.Sharpen) { _preferUnit = 0; bool sharp = Sharpen(); RefreshRows(); return sharp; } // T18b: the Pedra de Amolar
        if (d.Wear != null) { bool changed = ToggleWear(id); RefreshRows(); return changed; } // T18: robe and hat
        if (Inventory.Count(id) <= 0) return false;
        if (d.Equip.Length > 0)
        {
            // T18b: the same unit again empties the hand; another unit of the item in hand changes to it; the shortcut (no
            // unit asked) takes the hand's, else the most worn that still works, and refuses when they are all broken
            bool sameUnit = EquippedItem == id && (_preferUnit == 0 || _preferUnit == HandUnit);
            if (!sameUnit && _preferUnit == 0 && Wears(id) && DurabilityRules.PickForShortcut(Units.Of(id), EquippedItem == id ? HandUnit : 0, DurRules.QuickSlotPick) == null)
            { Hud.Toast($"{d.Name}: {(Units.Of(id).Count > 1 ? "todas quebradas" : "quebrada")}. Conserte na fogueira acesa{(d.Wear == null ? " ou com a Pedra de Amolar" : "")}."); return false; }
            Equip(sameUnit ? "" : id);
            Hud.Toast(EquippedItem == id ? (HandUnitNow is { } hu ? $"{UnitName(hu)} na mão ({hu.Shown}/{hu.Max})." : $"{d.Name} na mão.") : "Mãos vazias.");
            RefreshRows();
            return true;
        }
        if (d.Torch) { Inventory.Remove(id); LightTorch(); RefreshQuickBar(); return true; } // T11: the torch
        if (d.Place == "campfire") return StartPlacing(); // T19: the kit is spent only when the place is confirmed
        if (!d.Usable) { Hud.Toast($"{d.Name}: {d.Description}"); return false; }
        bool heals = d.RegenAmount > 0 || d.HealNow > 0;
        bool cures = d.Antidote && Venom.Active; // T08b: the Raiz Amarga is worth using at full Vida when poisoned
        bool wards = d.VenomWardSeconds > 0; // T19: the infusion protects even with no venom now
        if (d.Antidote && !heals && !cures && !wards) { Hud.Toast("Não há veneno para neutralizar."); return false; }
        if (FoodRefusal(d) is { } no) { Hud.Toast(no); return false; } // T19: the tea with venom or with the Ki full
        if (heals && !cures && !wards && Player.Health + Player.PendingRegen >= Player.MaxHealth) { Hud.Toast("A Vida já está cheia."); return false; }
        if (!heals && d.VigorNow > 0 && Player.Vigor >= Player.MaxVigor - 0.5f) { Hud.Toast("O vigor já está cheio."); return false; }
        string before = string.Join(" · ", EffectNow(d)); // T19: the numbers of the moment, said in the toast
        Inventory.Remove(id);
        float pot = d.Medicine ? Stats.MedicinePotency : 1f;
        if (d.HealNow > 0) Player.Heal(d.HealNow * pot);
        if (d.RegenAmount > 0) Player.AddRegen(d.RegenAmount * pot, d.RegenSeconds);
        if (d.VigorNow > 0) Player.RestoreVigor(HarvestRules.CookedVigor(Data, d.VigorNow, Skills.Grade("preparo")));
        ApplyFoodEffects(d); // T19: Ki and the protection against the next bite
        if (cures && CureVenom()) Hud.Toast(d.Id == "raiz_amarga" ? "O amargor corta o veneno: neutralizado." : $"{d.Name}: o veneno foi neutralizado.", important: true);
        Hud.Toast($"Usou {d.Name}. {(before.Length > 0 ? before : Effect(d))}   (resta {Inventory.Count(id)})");
        return true;
    }

    // ------------------------------------------------------------------ item shortcuts (T06)

    /// <summary>What each shortcut holds now (8 slots: keys 1-6, Q, R by default), from the preferences.</summary>
    public string[] QuickSlots()
    {
        var saved = Prefs.Load().QuickSlots;
        var slots = new string[Bindings.QuickActions.Length];
        for (int i = 0; i < slots.Length; i++) slots[i] = saved.TryGetValue((i + 1).ToString(), out var id) ? id : "";
        return slots;
    }

    /// <summary>The key shown for a shortcut ("1", "Q"…).</summary>
    public static string QuickKey(int slot) => Bindings.Key1(Bindings.QuickActions[slot]);

    /// <summary>Puts the selected item of the bag on a shortcut (again: takes it off). An item sits on one shortcut only.</summary>
    public void AssignQuick(int slot)
    {
        if (Hud.Rows.Count == 0 || Hud.Rows[Hud.Selected].IsRecipe) return;
        string id = Hud.Rows[Hud.Selected].Id;
        if (id.Contains('@')) id = id[..id.IndexOf('@')]; // T18b: the shortcut keeps the item; it picks the unit when used
        if (id.StartsWith("conserto:") || id.StartsWith("fogueira:")) return;
        var p = Prefs.Load();
        string key = (slot + 1).ToString();
        bool off = p.QuickSlots.TryGetValue(key, out var was) && was == id;
        foreach (var k in p.QuickSlots.Where(kv => kv.Value == id).Select(kv => kv.Key).ToList()) p.QuickSlots.Remove(k);
        if (!off) p.QuickSlots[key] = id;
        p.Save();
        Hud.Toast(off ? $"{Catalog.Get(id).Name} saiu do atalho {QuickKey(slot)}." : $"{Catalog.Get(id).Name} no atalho {QuickKey(slot)}.");
        RefreshRows(); RefreshQuickBar();
    }

    /// <summary>Uses (or equips) the item on a shortcut. An empty or used-up shortcut says so.</summary>
    public bool UseQuick(int slot)
    {
        string id = QuickSlots()[slot];
        if (id.Length == 0) { Hud.Toast(Bindings.F($"Atalho {QuickKey(slot)} vazio: na bolsa ([inventory]), escolha um item e aperte {QuickKey(slot)}.")); return false; }
        if (Inventory.Count(id) <= 0) { Hud.Toast($"Atalho {QuickKey(slot)}: {Catalog.Get(id).Name} acabou."); RefreshQuickBar(); return false; }
        bool ok = UseItem(id);
        RefreshQuickBar();
        return ok;
    }

    /// <summary>The shortcuts row on the HUD: H (the herb, with the Bolsa Simples) and every shortcut in use, with how many are left.</summary>
    public void RefreshQuickBar()
    {
        var list = new List<QuickBar.Slot>();
        if (HasPocket("erva"))
        {
            var herbs = Inventory.Entries.Where(e => Catalog.Get(e.Id).QuickSlot).ToList();
            string icon = herbs.Count > 0 ? herbs[0].Id : "grama_sangue_q1";
            list.Add(new QuickBar.Slot(Bindings.Key1("heal"), icon, herbs.Sum(h => h.Count), "erva"));
        }
        if (HasPocket("comida")) // T06b: the food pocket, showing the food it would eat now and how much food is in the bag
        {
            var foods = Inventory.Entries.Where(e => Catalog.Get(e.Id) is { VigorNow: > 0, QuickSlot: false, Category: "consumivel" }).ToList();
            string icon = BestFood()?.Id ?? "carne_macia_assada";
            list.Add(new QuickBar.Slot(Bindings.Key1("eat"), icon, foods.Sum(f => f.Count), "comida"));
        }
        var slots = QuickSlots();
        for (int i = 0; i < slots.Length; i++)
            if (slots[i].Length > 0)
            {
                // T18b: the bar under a piece's icon is the unit the shortcut would take now
                var pick = Wears(slots[i]) ? DurabilityRules.PickForShortcut(Units.Of(slots[i]), EquippedItem == slots[i] ? HandUnit : 0, DurRules.QuickSlotPick) ?? Units.Of(slots[i]).FirstOrDefault() : null;
                list.Add(new QuickBar.Slot(QuickKey(i), slots[i], Inventory.Count(slots[i]), Catalog.Get(slots[i]).Name, pick?.Fraction ?? -1, pick?.Broken ?? false));
            }
        Hud.Quick.Set(list);
    }

    // a recipe that just became possible is announced once (T06: "assim que eu conseguir o último ingrediente")
    private void CheckNewRecipes()
    {
        var now = Catalog.Recipes.Where(r => RecipeKnown(r) && Inventory.CanCraft(r)).Select(r => r.Id).ToHashSet();
        foreach (var id in now.Where(id => !_craftable.Contains(id)))
        {
            var r = Catalog.Recipes.First(x => x.Id == id);
            Hud.Toast(Bindings.F($"Agora dá para fabricar: {Catalog.Get(r.Output).Name}{(r.Station == "fogueira" ? " (na fogueira)" : "")} — [inventory], aba Fabricação."), important: true);
        }
        _craftable = now;
        RefreshQuickBar();
    }

    // the footer's useful actions now (T06): the target, the tool in front of a tree or rock, the water, an animal near
    private string ContextHints(Node2D? t, string? prompt)
    {
        var parts = new List<string>();
        if (t != null && prompt != null) parts.Add(prompt.Replace(" · ", "  "));
        if (Interactables().Count > 1) parts.Add("roda: trocar alvo");
        if (t == null && NearestWorkable() is { } we && ToolInHand is { } tool && we.Def.Tools.Contains(tool.Kind)) parts.Add($"[cut] {(we.Def.Family == "rocha" ? "quebrar" : "cortar")}");
        if (t is WorldElement fe && ElementForecast(fe) is { } fc) parts.Add(fc); // T05b: plain × reinforced, from what is left
        else if (t == null && prompt == null && Player.Equipped == Player.Weapon.Shovel) parts.Add("[cut] cavar"); // T10
        if (Player.OnWater != WaterState.None) parts.Add(Player.OnWater == WaterState.Walk ? "[sneak] segurado: sobre a água" : "[sneak] andar sobre a água");
        if (Focused == null && GetTree().Cached("creatures").OfType<IHittable>().Any(h => h.CanBeHit && h.GlobalPosition.DistanceTo(Player.GlobalPosition) < FocusRadius)) parts.Add("[lock] focar");
        else if (Focused != null) parts.Add("[cut] corte · [step] passo");
        if (HasPocket("erva") && Player.Health < Player.MaxHealth && Inventory.Entries.Any(e => Catalog.Get(e.Id).QuickSlot)) parts.Add("[heal] erva");
        if (HasPocket("comida") && Player.Vigor < Player.MaxVigor * 0.5f && BestFood() != null) parts.Add("[eat] comida"); // T06b
        if (t == null && ShortcutEffects() is { Length: > 0 } fx) parts.Add(fx); // T19: what the shortcuts' preparations would do now
        return string.Join(" · ", parts);
    }

    /// <summary>H: with the Bolsa Simples (its herb pocket, T06b), uses the best herb without opening the inventory.</summary>
    public bool QuickHeal()
    {
        if (!HasPocket("erva")) { Hud.Toast(Bindings.F("Sem bolsa, as ervas ficam no fundo do inventário ([inventory]). Fabrique uma Bolsa Simples.")); return false; }
        var best = Inventory.Entries.Select(e => Catalog.Get(e.Id)).Where(d => d.QuickSlot).OrderByDescending(d => d.RegenAmount + d.HealNow).FirstOrDefault();
        if (best == null) { Hud.Toast("A bolsa está sem ervas."); return false; }
        return UseItem(best.Id);
    }

    // ------------------------------------------------------------------ sheet

    /// <summary>Opens or closes the character sheet.</summary>
    public void ToggleSheet()
    {
        if (Hud.InventoryOpen) Hud.ShowInventory(false);
        bool open = !Hud.SheetOpen;
        RefreshSheet();
        Hud.ShowSheet(open);
        Player.InputLocked = open;
        if (!open) Player.ReleaseGuard();
    }

    private void RefreshSheet()
    {
        var shown = Skills.Shown.ToList();
        int attrs = PlayerStats.AttributeIds.Length;
        var rows = PlayerStats.AttributeIds.Select(a =>
            new PlainsHud.Row(false, a, $"{PlayerStats.Names[a].Short} {Stats.Get(a),2}{(Stats.PieceBonus(a) > 0 ? $" (+{Stats.PieceBonus(a)})" : "")}   {PlayerStats.Names[a].Long}", "", Stats.Points > 0)).ToList(); // T18c: "FOR 3 (+2)"
        rows.AddRange(shown.Select(s => new PlainsHud.Row(false, "oficio:" + s, Data.Skill(s).Name, "", false))); // T20: one line per proficiency
        int at = Mathf.Clamp(Hud.SheetSelected, 0, rows.Count - 1);
        var detail = new List<string>();
        if (at >= attrs) detail.AddRange(SkillDetail(shown[at - attrs])); // T20: the selected proficiency: next benefit, last gain
        else
        {
            string sel = PlayerStats.AttributeIds[at];
            float herb = Catalog.Get(HarvestRules.HerbItem(Data, 1)).RegenAmount;
            detail.Add(Stats.Points > 0 ? $"Ao gastar 1 ponto em {PlayerStats.Names[sel].Short}:" : $"Sem pontos. Com 1 ponto em {PlayerStats.Names[sel].Short}:");
            detail.AddRange(Stats.Preview(sel, herb).Select(l => "  " + l));
            detail.AddRange(SheetExtras(sel)); // the next point's effect on the hand and the ceiling of CON (T06)
            detail.AddRange(SheetBonusLines(sel)); // T18c: the pieces' bonus, its origin and the cap
        }
        detail.Add("");
        detail.AddRange(RealmSheetLines()); // T13: the realm, the limit, the kept XP, the clue
        string header = $"{PlainsHud.LifeFull(Player.Health, Player.MaxHealth)} · Vigor {Mathf.FloorToInt(Player.Vigor)}/{Stats.MaxVigor:0} · Ki {Mathf.FloorToInt(Player.Ki)}/{Stats.MaxKi:0} · XP {Stats.Xp}/{Stats.XpToNext(Stats.Level)} (faltam {Stats.XpMissing}) · Pontos: {Stats.Points}";
        Hud.Sheet.Points = Stats.Points;
        Hud.Sheet.Lines.Clear();
        foreach (var a in PlayerStats.AttributeIds) Hud.Sheet.Lines.Add(new SheetPanel.Line(PlayerStats.Names[a].Short, Stats.Get(a), a == "ki" ? "Reserva de energia" : PlayerStats.Names[a].Long, Stats.PieceBonus(a))); // T18c
        Hud.Sheet.Skills.Clear();
        foreach (var s in shown)
        {
            var (have, need, max) = Skills.Bar(s);
            Hud.Sheet.Skills.Add(new SheetPanel.SkillLine(Data.Skill(s).Name, Data.GradeName(Skills.Grade(s)), Skills.Level(s), have, need, max,
                max ? "máximo" : $"{SkillNum(have)}/{need}"));
        }
        Hud.SetSheet($"Ficha — Nível {Stats.Level} · {RealmNow.Name}", header, rows, string.Join("\n", detail));
    }

    // T20: the preview box of a selected proficiency: grade and level, what it gives now, the next milestone, the last gain
    private List<string> SkillDetail(string skill)
    {
        var def = Data.Skill(skill);
        int g = Skills.Grade(skill), level = Skills.Level(skill);
        var l = new List<string> { $"{def.Name} · {Data.GradeName(g)} · nível {level}" };
        string now = Data.SkillBenefit(skill, g);
        if (now.Length > 0) l.Add("Agora: " + now);
        if (Skills.NextGradeLevel(skill) is { } next)
            l.Add($"Nível {next} ({Data.GradeName(g + 1)}, faltam {SkillNum(Skills.MissingToNextGrade(skill))}): " + Data.SkillBenefit(skill, g + 1));
        else l.Add(level >= Data.SkillCurve.MaxLevel ? "Grau e nível máximos." : $"Grau máximo. O nível segue até {Data.SkillCurve.MaxLevel}.");
        string last = Skills.LastGain(skill);
        l.Add(last.Length > 0 ? "Último ganho: " + last : "Sobe com: " + def.How);
        return l;
    }

    // what one more point means for the thing in hand (FOR) and how far CON still goes (T06), with the real formulas
    private List<string> SheetExtras(string attr)
    {
        var lines = new List<string>();
        var hand = EquippedItem.Length > 0 ? Catalog.Get(EquippedItem) : null;
        if (attr == "for")
        {
            if (hand == null) { lines.Add("  Mãos vazias: equipe uma faca ou ferramenta para ver o dano."); return lines; }
            int dmg = hand.Tool is { Damage: > 0 } t ? t.Damage : Player.Tuning.KnifeDamage;
            float now = dmg * Stats.MeleeDamageMultiplier, after = dmg * (Stats.MeleeDamageMultiplier + Data.PerPoint.ForMeleeDamage);
            static string N2(float v) => v.ToString("0.00", SpiritOfMurin.Game.UiFont.Culture); // two decimals: FOR moves the damage in hundredths
            lines.Add($"  {hand.Name} (na mão): dano em animais {N2(now)} → {N2(after)}");
            lines.Add($"  Crítico (×{Stats.CritMultiplier:0.0#}): {N2(now * Stats.CritMultiplier)} → {N2(after * Stats.CritMultiplier)}");
            if (hand.Tool != null && hand.Tool.Kind != "faca") lines.Add("  Árvores e rochas não mudam: isso é a força da ferramenta, não o FOR.");
        }
        else if (attr == "con")
        {
            float red = 1 - Stats.DamageTakenMultiplier, cap = Data.PerPoint.ConReductionCap;
            int pointsLeft = Mathf.CeilToInt((cap - red) / Mathf.Max(0.0001f, Data.PerPoint.ConDamageReduction) - 0.0001f);
            lines.Add($"  Dano recebido hoje: {Stats.DamageTakenMultiplier * 100:0}% · teto: {(1 - cap) * 100:0}% · ainda reduz {(cap - red) * 100:0} pontos ({pointsLeft} pontos de CON)");
        }
        return lines;
    }

    /// <summary>Spends a point on an attribute and applies it. Returns true when spent.</summary>
    public bool SpendPoint(string attr)
    {
        var change = Stats.Preview(attr, Catalog.Get(HarvestRules.HerbItem(Data, 1)).RegenAmount);
        if (!Stats.Spend(attr)) { Hud.Toast("Sem pontos para gastar: suba de nível."); return false; }
        ApplyStats();
        Hud.Toast($"{PlayerStats.Names[attr].Short} {Stats.Get(attr)} — {string.Join("; ", change)}");
        RefreshSheet(); RefreshRows();
        return true;
    }
}
