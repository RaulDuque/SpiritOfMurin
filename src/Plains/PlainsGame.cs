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
using SpiritOfMurin.Dev;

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
        Player.CoatLight = InCave || InVillageRoom ? 0f
            : (1f - dark) * Mathf.Clamp(((float)Sky.Hour - 12f) / 4f, -1f, 1f);
        PlayerLight.Energy = Ambient.NightLight.PlayerEnergy * dark;
        var caveObjects = Cave?.Objects;
        foreach (var node in GetTree().Cached("shadow_campfires"))
            if (node is Campfire fire && IsInstanceValid(fire))
                fire.SetNight(caveObjects != null && fire.GetParent() == caveObjects ? 1 : dark, Ambient.NightLight.CampfireRadius, Ambient.NightLight.CampfireEnergy); // below ground the fire always lights the dark
        UpdateWeather(dt); // T09: before the water, so the rain's dots and the wind are this frame's
        if (!InCave && !InVillageRoom) UpdateWater(dt); // T09: the depth under the feet, the step's speed, the ripples, the plants' contacts, the fish (T11: not below)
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
        if (InspectingWater)
        {
            Start = StartMode.New;
            ShowIntro = TestMap = Gallery = false;
            Preloaded = AwakenFrom = null;
            SavePath = ""; // No file-backed journey in this scene.
        }
        else foreach (string a in Args())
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
        SpiritOfMurin.Characters.Visual.EstiloTeclas.Attach(this); // F4: character style Atual/Código; Shift+F4: nature style PNG/Código (src/Player/Visual/EstiloPersonagens.cs)
        FrameStatsOverlay.Attach(this); // debug: F3 liga o contador de FPS e frame time (src/Dev/FrameStatsOverlay.cs)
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
        if (InspectingWater) (_saveStatus, _saved) = (SaveStatus.None, null);
        else if (Preloaded != null) (_saveStatus, _saved) = (SaveStatus.Ok, Preloaded);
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
        if (InspectingWater) return;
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
        SeedInUse = InspectingWater ? InspectionSeed : d?.Seed ?? ResolveSeed(Seed);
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
        // Old prologue saves must not silently start the new generator on awakening.
        Gen.SelectHydrography(!TestMap && !Gallery &&
            ((d ?? awaken)?.LakeGeneration ?? PlainsGenerator.BasinGeneration) == PlainsGenerator.BasinGeneration);
        PlaceLakes(d); // T09: where the lakes may go (an older journey keeps what it saw), before the grove looks for its place
        if (!Laboratory) PlaceGrove(d); // T08e: the Bosque do Orvalho, before the first block is made
        if (!Laboratory) PlaceWolfDen(d); // T08f: the Encosta Cinzenta, after the grove
        PlaceCaves(d); // T11: where the mouths may go (an older journey keeps what it knows), before the Pá Velha looks for its tile
        PlaceDigs(d); // T10: the holes, the signs an older journey keeps off its places, the Pá Velha, the places below
        PlaceCrossings(d); // atelier 04: the ditch and the escarpment (an older journey gets them away from what it touched), the practice
        PlaceVillage(d); // T15: the Cais da Lanterna (saved place, or the finite search away from what an older journey knows)
        var trailHoles = state.Digs.Select(dig => Gen.TileOfPixel(dig.At)).ToHashSet();
        if (!Laboratory && (!TestMap || Gallery) && Gen.Village != null)
        {
            var route = Gen.ResolveTrail(d?.CreekTrail, trailHoles);
            state.SetCreekTrail(route);
        }
        if (!TestMap && state.CreekTrail.Count == 0 && d?.CreekTrail is { Count: > 0 })
            _suspendedTrail = d.CreekTrail;
        BuildCrossings();
        Gen.SetCreekTrail(state.CreekTrail);
        Gen.AddCreekTrailBranches(state.CreekTrail);
        BuildVillage();
        BuildCreekTrail(d?.JucaShift);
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
            // must not cut the Vida it had). Heal is relative: the first block above already brought the Vida to the saved value, so this one
            // only corrects the difference (applying the deficit again took it twice: a saved 11,4/12 came back as 10,9/12)
            Player.Heal(Mathf.Clamp(d.Health, 1, Player.MaxHealth) - Player.Health);
            Player.Vigor = Mathf.Clamp(d.Vigor, 0, Player.MaxVigor);
            Ki = Mathf.Clamp(d.Ki, 0, Stats.MaxKi);
        }
        if (InspectingWater) PrepareInspectionBank();
        Player.GlobalPosition = Spot;
        Player.InputLocked = false;
        Player.Visible = true;
        Player.MaxKi = Stats.MaxKi; Player.KiRegen = FreeKiRegen; Player.Recovery = Data.Recovery;
        Hud.SetSeed(SeedInUse);
        Hud.SetMiniMap(this, 0.06f);
        Creatures.FaunaSleep.WakeAll(); // P3: a new game or a load starts with no sleeper left over
        World.UpdateAround(Player.GlobalPosition);
        UpdateCreekTrail(0);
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
            Player.AwakeningCostume = true;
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
            // P3: walking streams the chunks (queued, nearest first, a little per frame) instead of building them all at once
            bool moved = c != _lastChunk;
            if (moved) { _lastChunk = c; World.StreamAround(Player.GlobalPosition); }
            World.PumpStreaming(Player.GlobalPosition);
            // P3: the animals far from the view sleep (no brain, no steering probes, no MoveAndSlide) until it comes near
            var vp = GetViewport();
            Creatures.FaunaSleep.Sweep(GetTree(), vp.GetCanvasTransform().AffineInverse() * vp.GetVisibleRect(), Engine.GetPhysicsFrames(), moved);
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
                if (InVillageRoom) LeaveVillageRoom(fainted: true);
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
            if (_rising)
            {
                Player.Lying = Mathf.Max(0, Player.Lying - dt / 0.9f);
                if (Player.Lying <= 0)
                {
                    Player.AwakeningCostume = false;
                    _rising = false;
                    Hud.Toast("Você se levanta. Mãos vazias.");
                }
            }
        }
        UpdateVenom(dt); // T08b
        UpdateBleed(dt); // 2026-12-02: the bat's bleeding
        UpdateFood(dt); // T19: the tea's Ki (paused by the venom), the infusion's protection
        UpdateCamp(dt); // T19: the preview, the built fires near you, their fuel and the rain
        UpdateCrossings(dt); // atelier 04: falls into a gap, the long step's practice, the way down, the Fragmento
        UpdateCreekTrail(dt);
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
        if (!InCave && !InVillageRoom) // T11: the surface's watchers wait while the swordsman is below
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
        string kiHint = KiKeyAction switch
        {
            "laje" => "[ki] dar Ki à laje", "esfolar" => "[ki] esfolar com Ki", "sulco" => "[ki] mão no sulco", "sentido" => "[ki] Sentido da Pedra", // T12b
            _ => $"[ki] disparo de Ki{KiShotHintState()}",
        };
        // P3: the footer is written again (key names through a Regex) only when the hint changed; a control rebind
        // rewrites it on its own (the HUD's RefreshTexts)
        if (kiHint != _lastKiHint) { _lastKiHint = kiHint; Hud.SetKiKeyHint(kiHint); }
    }

    private string? _lastKiHint;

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

}
