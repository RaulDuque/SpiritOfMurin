using System.Collections.Generic;
using System.Linq;
using Godot;
using SpiritOfMurin.Caves;
using SpiritOfMurin.Characters;
using SpiritOfMurin.Creatures;
using SpiritOfMurin.Dungeons;
using SpiritOfMurin.Elements;
using SpiritOfMurin.Game;
using SpiritOfMurin.Save;
using SpiritOfMurin.World;

namespace SpiritOfMurin.Plains;

/// <summary>
/// T11 — the caves in the game: the mouths on the Planície (found, named on the map), going in with E (the inside is laid
/// far from the surface in the same scene, so the bag, the hands, the shortcuts, Vida, Vigor, Ki and progress simply stay),
/// the cave's own darkness with the swordsman's light (a torch adds to it), the daylight at the entrance, the drips heard
/// before the pool is seen, the echo, the chambers found one by one (and the cave's map in M), the creatures, the large
/// veins, the dead end's reward, the seal of the deep passage and its clue, and going out by the same mouth (walking, or
/// waking at the mat after fainting). The place's memory is its <see cref="PlaceState"/>, saved with the journey.
/// Rules: <c>design/gdd/cavernas.md</c>; numbers: <c>assets/data/caverna/caverna.json</c>.
/// </summary>
public partial class PlainsGame
{
    /// <summary>T11: the caves' numbers in use.</summary>
    public CaveSettings CaveData { get; private set; } = CaveSettings.Current;

    /// <summary>T11: the cave the swordsman is in (null on the surface).</summary>
    public CaveWorld? Cave { get; private set; }

    /// <summary>T11: true inside a cave.</summary>
    public bool InCave => Cave != null;

    /// <summary>The scene a generated cave opens.</summary>
    public const string CaveScene = "res://src/Caves/Caverna.tscn";

    /// <summary>T11: seconds of torchlight left.</summary>
    public float TorchLeft { get; private set; }

    private readonly List<CanvasItem> _surfaceHidden = new();

    /// <summary>T11: the layer E looks in: the cave's inside, or the Planície's objects.</summary>
    public Node2D ActiveObjects => Cave?.Objects ?? (InVillageRoom ? (Node2D)Player.GetParent() : World.Objects);

    // the work on an element: a cave's vein in its place's memory ("veio#n"), anything else in the Planície's
    private void SaveWork(WorldElement e)
    {
        if (Cave != null && e.PlaceId.StartsWith(Cave.PlaceId + "/")) Below.StateOf(Cave.PlaceId).Worked[e.PlaceId[(Cave.PlaceId.Length + 1)..]] = e.Work;
        else World.State.SetWork(e.PlaceId, e.Work);
    }
    private bool _useLatch;
    private float _swingNoise, _growlT, _caveScan, _flutterToldAt;
    private int _lastChamber = -1;

    // before the first block (after the lakes, the grove and the slope): where the mouths may go — an older journey keeps
    // what it knows (its explored and touched blocks get no mouth); the first cave's tile is kept once found
    private void PlaceCaves(SaveData? d)
    {
        CaveData = CaveSettings.Load();
        CaveSettings.Current = CaveData;
        Gen.Caves = CaveData;
        HashSet<Vector2I> blocked;
        if (d?.CaveBlocked != null) blocked = d.CaveBlocked.Where(c => c.Length == 2).Select(c => new Vector2I(c[0], c[1])).ToHashSet();
        else if (d != null)
        {
            blocked = new HashSet<Vector2I>(Explored);
            foreach (var t in OccupiedTiles(d)) blocked.Add(Gen.ChunkOfTile(t.X, t.Y));
            foreach (var r in d.Digs ?? new()) if (DigRules.TileOf(r.Id) is { } t) blocked.Add(Gen.ChunkOfTile(t.X, t.Y));
        }
        else blocked = new HashSet<Vector2I>();
        Gen.SetCaves(blocked, d?.CaveFirst is { Length: 2 } f ? new Vector2I(f[0], f[1]) : null);
    }

    private void SnapshotCaves(SaveData d)
    {
        d.CaveBlocked = Gen.CaveBlocked.OrderBy(c => c.X).ThenBy(c => c.Y).Select(c => new[] { c.X, c.Y }).ToList();
        if (Gen.FirstCave is { } f) d.CaveFirst = new[] { f.Tile.X, f.Tile.Y };
        if (Gen.SulcoCave is { } s) { d.SulcoCaveId = s.Id; d.SulcoCaveTile = new[] { s.Tile.X, s.Tile.Y }; d.SulcoCaveSize = s.Size; } // T12b
    }

    // ------------------------------------------------------------------ the surface

    // a mouth within sight for the first time: its name on the screen and on the map
    private void UpdateCaveMouths(float dt)
    {
        _caveScan -= dt;
        if (_caveScan > 0) return;
        _caveScan = 0.5f;
        var me = Gen.TileOfPixel(Player.GlobalPosition);
        foreach (var m in Gen.CavesNear(me, 10))
        {
            string id = "caverna:" + m.Id;
            if (Clues.Any(c => c.Id == id)) continue;
            var at = m.Threshold(Gen.Settings.TileSize);
            if (Player.GlobalPosition.DistanceTo(at) > 8 * Gen.Settings.TileSize) continue;
            Hud.Banner(m.Name, 2.2f);
            Hud.Toast("Uma abertura escura na rocha, com uma pedra alta e clara ao lado: a boca de uma caverna.");
            AddClue(id, $"{m.Name}: a boca de uma caverna {CaveData.Size(m.Size).Name}.", at);
        }
    }

    // the mouths found, on the map: the opening and the name
    private void DrawCaveMouths(MapView v)
    {
        foreach (var c in Clues.Where(c => c.Id.StartsWith("caverna:")))
        {
            if (Gen.CaveById(c.Id[8..]) is not { } m) continue;
            var at = m.Threshold(Gen.Settings.TileSize);
            v.WorldIcon(at, MapIcon.Cave);
            v.WorldLabel(at + new Vector2(0, -26), m.Name, MapView.Ink);
        }
    }

    // ------------------------------------------------------------------ going in and out

    /// <summary>T11: goes into the cave of <paramref name="m"/> (E at its threshold). Returns true when it went in.</summary>
    public bool EnterCave(CaveMouth m)
    {
        if (InCave || _useLatch) return false;
        var def = Below.Places.TryGetValue(m.Id, out var known) ? known : new PlaceDef
        {
            Id = m.Id, Name = m.Name, Kind = "caverna", Scene = CaveScene, Tile = new[] { m.Tile.X, m.Tile.Y }, Exit = new[] { 0f, 1f }, ExitDistance = 40,
            Size = m.Size, Seal = m.Seal, LeadsTo = "masmorra@" + m.Id,
        };
        bool sulco = IsSulcoCave(m); // T12b: the cave the seed chose for the Masmorra do Sulco
        if (sulco) def.LeadsTo = SulcoPlace;
        Below.Ensure(def, m.Tile).LeadsTo = def.LeadsTo;
        string scene = Below.Enter(m.Id) ?? CaveScene;
        var state = Below.StateOf(m.Id);
        var species = CaveLayout.SpeciesFor(CaveData, SeedInUse, m.Id, def.Size, m.First);
        var layout = CaveLayout.Build(SeedInUse, m.Id, CaveData, def.Size, species);
        CaveWorld? cave = null;
        if (ResourceLoader.Exists(scene)) cave = GD.Load<PackedScene>(scene)?.Instantiate() as CaveWorld;
        cave ??= new CaveWorld();
        cave.PlaceId = m.Id; cave.CaveName = def.Name; cave.Seal = def.Seal; cave.Layout = layout; cave.Settings = CaveData; cave.State = state;
        cave.Elements = Elements; cave.Seed = SeedInUse; cave.Target = Player; cave.Noise = () => CaveNoise;
        cave.DripLanded = OnDrip;
        PrepareSeal(cave, def, state); // T12: the slab that answers to the groove, and the whole mark on the lair's wall
        cave.SealReplaced = sulco;
        _caveMouth = m;
        cave.Position = new Vector2(CaveData.InteriorAt.Length > 0 ? CaveData.InteriorAt[0] : 0, CaveData.InteriorAt.Length > 1 ? CaveData.InteriorAt[1] : 300000);
        cave.Name = "Caverna";
        GetNode<Node2D>("World").AddChild(cave);
        cave.VeinSpawned += e => e.UsedUp += OnElementUsedUp;
        cave.CreatureSpawned += HookCaveCreature;
        cave.Build();
        if (sulco) AddDirectionalSlab(cave); // T12b: gate 1 in place of the grate
        HideSurface(true);
        Player.Reparent(cave.Objects);
        Player.GlobalPosition = cave.SpawnAt;
        Player.Face(Vector2.Up);
        Player.TerrainSpeed = 1;
        Cave = cave;
        Creatures.FaunaSleep.WakeAll(); // P3: below, no sweeps: the surface fauna is left as it was (Objects is disabled)
        _lastChamber = -1;
        Focused = null;
        Sky.Override = new Color(CaveData.Light.Tint);
        if (Sfx != null) { Sfx.Echo = CaveData.Sound.Echo; Sfx.Ambient(0.06f, 0); Sfx.Play("cave"); }
        Hud.Banner(def.Name, 2.2f);
        if (PlaceState.Mark(state.Seen, "dica-saida"))
            Hud.Toast(Bindings.F("A luz de fora entra por aqui: é a saída. Volte até ela e aperte [use] para sair. Em [map], as câmaras que você achar."), important: true);
        _useLatch = true;
        return true;
    }

    /// <summary>
    /// T11: comes out of the cave by the same mouth: outside it, facing the trail, with room to walk (Underground.Leave). After
    /// fainting (<paramref name="fainted"/>) the region puts the swordsman at the mat instead.
    /// </summary>
    public void LeaveCave(bool fainted = false)
    {
        var cave = Cave;
        if (cave == null) return;
        var back = Below.Leave(cave.PlaceId, Gen.Settings.TileSize);
        if (cave is DungeonWorld) ResetDungeonData(); // T12b: fainting in a dungeon
        Player.Reparent(World.Objects);
        HideSurface(false);
        Cave = null;
        cave.QueueFree();
        Sky.Override = null;
        if (Sfx != null) Sfx.Echo = 0;
        if (back is { } b && !fainted) { Player.GlobalPosition = b.At; Player.Face(b.Facing); }
        Focused = null;
        _lastChunk = new Vector2I(int.MinValue, int.MinValue);
        World.UpdateAround(Player.GlobalPosition);
        _useLatch = true;
    }

    // the surface goes dark and still while the swordsman is below (its creatures wait; nothing of it is drawn)
    private void HideSurface(bool hide)
    {
        if (hide)
        {
            _surfaceHidden.Clear();
            foreach (var n in new CanvasItem?[] { World.Objects, World.GetNodeOrNull<CanvasItem>("GroundLayer"),
                World.GetNodeOrNull<CanvasItem>("CaisDaLanterna_Chao"), Leaves, Flocks, Ripples, Surface, WeatherView })
                if (n != null && n.Visible) { n.Visible = false; _surfaceHidden.Add(n); }
            World.Objects.ProcessMode = ProcessModeEnum.Disabled;
        }
        else
        {
            foreach (var n in _surfaceHidden) if (IsInstanceValid(n)) n.Visible = true;
            _surfaceHidden.Clear();
            World.Objects.ProcessMode = ProcessModeEnum.Inherit;
        }
    }

    // ------------------------------------------------------------------ inside

    /// <summary>T11: true when the swordsman makes noise now (running without Shift, striking, mining): the bats fly off.</summary>
    public bool CaveNoise => _swingNoise > 0 || Player.Velocity.Length() > 95 && !(InputMap.HasAction("sneak") && Input.IsActionPressed("sneak"));

    // every frame: the latch of E, the light (the swordsman's, the torch, the entrance), and, inside, the chambers, the growl, the pools
    private void UpdateCaves(float dt)
    {
        if (_useLatch && !Input.IsActionPressed("use")) _useLatch = false;
        _swingNoise = Mathf.Max(0, _swingNoise - dt);
        TorchLeft = Mathf.Max(0, TorchLeft - dt);
        var t = CaveData.Torch;
        bool torch = TorchLeft > 0;
        float flicker = torch ? 0.06f * Mathf.Sin(Time.GetTicksMsec() * 0.013f) : 0;
        if (!InCave)
        {
            UpdateCaveMouths(dt);
            if (torch) { PlayerLight.Energy += (t.Energy + flicker) * Mathf.Max(Sky.Darkness, 0.15f); PlayerLight.TextureScale = (Ambient.NightLight.PlayerRadius + t.Radius) * 2 / 128f; }
            else PlayerLight.TextureScale = Ambient.NightLight.PlayerRadius * 2 / 128f;
            return;
        }
        var L = CaveData.Light;
        PlayerLight.Energy = L.PlayerEnergy + (torch ? t.Energy + flicker : 0);
        PlayerLight.TextureScale = (L.PlayerRadius + (torch ? t.Radius : 0)) * 2 / 128f;
        Cave!.EntranceLight.Energy = Mathf.Lerp(L.EntranceDay, L.EntranceNight, Sky.Darkness);
        Sfx?.Ambient(0.06f, 0);
        var lay = Cave.Layout;
        Vector2 local = Player.GlobalPosition - Cave.GlobalPosition;
        Player.TerrainSpeed = lay.Under(local) == CaveLayout.Pool ? Ambient.ShallowSpeed : 1f;
        int idx = lay.ChamberAt(local);
        if (idx >= 0 && idx != _lastChamber) { _lastChamber = idx; EnterChamber(idx); }
        // the lair growls now and then while its owner lives and the swordsman is not there
        _growlT -= dt;
        int lair = lay.IndexOf(ChamberRole.Toca);
        if (_growlT <= 0 && lair >= 0)
        {
            _growlT = CaveData.Sound.GrowlEvery;
            var owner = Cave.Objects.GetChildren().OfType<CaveCreature>().FirstOrDefault(c => !c.Flies && c.CanBeHit && lay.ChamberAt(c.GlobalPosition - Cave.GlobalPosition) == lair);
            if (owner != null && idx != lair)
            {
                float d = owner.GlobalPosition.DistanceTo(Player.GlobalPosition);
                if (d < 520) Sfx?.PlayAt("growl", Mathf.Clamp(1 - d / 520, 0.15f, 1));
            }
        }
        foreach (var bat in Cave.Objects.GetChildren().OfType<CaveCreature>())
            if (bat.Flies && bat.Brain.State == CaveState.Flutter && bat.Brain.StateTime < 0.05f && Time.GetTicksMsec() - _flutterToldAt > 800)
            {
                _flutterToldAt = Time.GetTicksMsec();
                Sfx?.Play("flutter");
            }
    }

    // a chamber found: it goes on the cave's map; the ones that guide say a word the first time
    private void EnterChamber(int idx)
    {
        var cave = Cave!;
        var lay = cave.Layout;
        var ch = lay.Chambers[idx];
        var st = Below.StateOf(cave.PlaceId);
        if (!PlaceState.Mark(st.Seen, ch.Id)) return;
        if (cave is DungeonWorld) { if (DungeonData.RoomWords.TryGetValue(ch.Id, out var w)) Hud.Toast(w); return; } // T12: each room its word
        string? say = ch.Role switch
        {
            ChamberRole.Bifurcacao => ForkWords(lay, idx),
            ChamberRole.Mineracao => "Um veio grande na parede, e espaço para a picareta.",
            ChamberRole.Beco => "Um beco sem saída… algo claro brilha no chão.",
            ChamberRole.Toca => "Ossos roídos e o chão revirado: a toca de alguém. Observe o aviso antes de entrar.",
            ChamberRole.Funda => "O caminho desce e termina numa passagem fechada.",
            _ => null,
        };
        if (say != null) Hud.Toast(say);
    }

    // the fork: which way the chips go and which way the water and the noise come from
    private static string ForkWords(CaveLayout lay, int fork)
    {
        var f = lay.Chambers[fork].Center;
        var a = lay.Neighbours(fork).Select(i => lay.Chambers[i]).FirstOrDefault(c => c.Branch == 1 || c.Role == ChamberRole.Mineracao);
        if (a == null) return "Uma bifurcação.";
        string chips = a.Center.X < f.X ? "à esquerda" : "à direita", water = a.Center.X < f.X ? "da direita" : "da esquerda";
        return $"Bifurcação: lascas de pedra brilhando no chão {chips}; {water} vem o som de água pingando.";
    }

    // a drop fell in a pool: the drip, softer when far (heard before the pool is seen)
    private void OnDrip(Vector2 at)
    {
        float d = at.DistanceTo(Player.GlobalPosition), hear = Mathf.Max(1, CaveData.Sound.DripHear);
        if (d < hear) Sfx?.PlayAt("drip", Mathf.Clamp(1 - d / hear, 0.08f, 1) * 0.8f);
    }

    // ------------------------------------------------------------------ the creatures

    private void HookCaveCreature(CaveCreature c)
    {
        c.Died += OnCaveCreatureDied;
        HookBite(c); // 2026-12-02: the bat's bite heals it or makes you bleed
        c.HitPlayer += cc => { Sfx?.Play("hurt"); Hud.Toast(cc.Def.Attack == "bote" ? "O bote acertou! Quando ela erguer as patas, saia do alcance." : cc.Def.Attack == "revoada" ? "Uma mordida de morcego!" : "A arrancada acertou! Quando ele firmar o corpo, saia da linha."); };
        c.WasParried += cc => { Sfx?.Play("parry"); Hud.Toast($"Aparado! {cc.Def.Name} perde o equilíbrio: golpeie agora."); };
    }

    // one falls: it stays dead (PlaceState.Dead), gives its parts once, and its XP
    private void OnCaveCreatureDied(IHittable who, Vector2 at)
    {
        if (who is not CaveCreature c || Cave == null) return;
        var st = Below.StateOf(Cave.PlaceId);
        string key = c.CreatureId[(Cave.PlaceId.Length + 1)..];
        if (Focused == who) Focused = null;
        if (!PlaceState.Mark(st.Dead, key)) return;
        var got = new List<string>();
        foreach (var (item, n) in c.Def.Drops) { AddItem(item, n); got.Add($"+{n} {Catalog.Get(item).Name}"); }
        Hud.Toast($"{c.Def.Name} (Nv {c.Level}) abatido." + (got.Count > 0 ? " " + string.Join(" · ", got) : ""));
        if (c.Def.Xp > 0) GainXp(c.Def.Xp, $"caça Nv {c.Level}");
        c.QueueFree();
    }

    // ------------------------------------------------------------------ E inside

    // the seal: a clue (in the notebook and on the surface map, at the cave's mouth), once its practice and XP
    private bool ExamineSeal(CaveSeal s)
    {
        if (Cave == null) return false;
        var def = Below.Places[Cave.PlaceId];
        string text = (CaveData.SealClues.TryGetValue(s.Kind, out var t) ? t : "Uma passagem fechada.").Replace("{cave}", def.Name);
        Hud.Toast(text, important: true);
        s.Examined = true;
        var st = Below.StateOf(Cave.PlaceId);
        if (PlaceState.Mark(st.Seen, "selo"))
        {
            GainXp(Data.Xp.TrailExamined, "passagem funda", quiet: true);
            Sfx?.Play("chime");
        }
        var mouth = Gen.CaveById(Cave.PlaceId)?.Threshold(Gen.Settings.TileSize) ?? Player.GlobalPosition;
        AddClue("selo:" + Cave.PlaceId, text + $" (passagem {def.PassageId} → {def.LeadsTo})", mouth);
        return true;
    }

    // the dead end's reward: once
    private bool TakeCaveReward(CaveReward r)
    {
        if (Cave == null || !PlaceState.Mark(Below.StateOf(Cave.PlaceId).Collected, "beco")) return false;
        foreach (var (item, n) in CaveData.DeadEndReward) AddItem(item, n);
        Sfx?.Play("pickup");
        Hud.Toast("No fundo do beco: " + string.Join(", ", CaveData.DeadEndReward.Select(kv => $"{kv.Value} {Catalog.Get(kv.Key).Name}")) + ".");
        r.QueueFree();
        return true;
    }

    // ------------------------------------------------------------------ the map

    /// <summary>T11: the map's title and "Onde estou?" inside a cave.</summary>
    private string CaveWhere()
    {
        var cave = Cave!;
        int idx = cave.ChamberAt(Player.GlobalPosition);
        string where = idx >= 0 ? cave.Layout.Chambers[idx].RoleName : cave is DungeonWorld ? "num corredor" : "num túnel";
        if (cave is DungeonWorld) return $"{cave.CaveName}: {where}. A subida para a gruta fica na antessala.";
        return $"{cave.CaveName}: {where}. A saída é onde entra a luz de fora.";
    }

    // the cave's map: the chambers found, the tunnels between them, the ways not yet taken ("?"), the exit, the seal once seen
    private void DrawCaveMap(MapView v)
    {
        DrawPlacedFires(v); // T19: the fires built in this place
        if (Cave is DungeonWorld dw) { DrawDungeonMap(v, dw); return; } // T12
        var cave = Cave!;
        var L = cave.Layout;
        var st = Below.StateOf(cave.PlaceId);
        var o = cave.GlobalPosition;
        bool Seen(int i) => st.Seen.Contains(L.Chambers[i].Id);
        var stone = new Color("#8a7a5e"); var dark = new Color("#5a4a36");
        foreach (var (a, b) in L.Links)
        {
            bool sa = Seen(a), sb = Seen(b);
            Vector2 pa = v.ToScreen(o + L.Chambers[a].Center), pb = v.ToScreen(o + L.Chambers[b].Center);
            float w = Mathf.Max(2, CaveData.TunnelHalf * 2 * v.Zoom);
            if (sa && sb) v.DrawLine(pa, pb, stone, w);
            else if (sa || sb)
            {
                Vector2 from = sa ? pa : pb, to = sa ? pb : pa, mid = from.Lerp(to, 0.55f);
                v.DrawDashedLine(from, mid, dark, Mathf.Max(1, w * 0.6f), 4);
                v.DrawString(ThemeDB.FallbackFont, mid + new Vector2(-3, 4), "?", HorizontalAlignment.Left, -1, SpiritOfMurin.Game.UiFont.Px(11), MapView.Ink);
            }
        }
        for (int i = 0; i < L.Chambers.Count; i++)
        {
            if (!Seen(i)) continue;
            var c = L.Chambers[i];
            v.DrawCircle(v.ToScreen(o + c.Center), Mathf.Max(3, c.Radius * v.Zoom), stone);
            if (c.PoolRadius > 0) v.DrawCircle(v.ToScreen(o + c.PoolAt), Mathf.Max(1.5f, c.PoolRadius * v.Zoom), new Color("#4f7f96"));
            if (c.Role is not (ChamberRole.Passagem or ChamberRole.Lateral)) v.WorldLabel(o + c.Center + new Vector2(0, -c.Radius * 0.6f), c.RoleName, MapView.Ink);
        }
        v.WorldIcon(o + L.Exit, MapIcon.Cave);
        v.WorldLabel(o + L.Exit + new Vector2(0, 30), "saída", MapView.Ink);
        if (st.Seen.Contains("selo")) v.WorldIcon(o + L.Seal, MapIcon.Clue);
        if (st.Opened.Contains("passagem_funda")) v.WorldLabel(o + L.Seal + new Vector2(0, -26), "descida", MapView.Ink); // T12: the slab open
        if (st.Seen.Contains("marca") && cave.WallMarkAt() is { } mk) v.WorldIcon(o + mk, MapIcon.Clue); // T12: the whole mark
        foreach (var vn in L.Veins)
        {
            if (!Seen(vn.Chamber)) continue;
            var e = cave.Objects.GetChildren().OfType<WorldElement>().FirstOrDefault(x => x.PlaceId == $"{cave.PlaceId}/{vn.Id}");
            if (e != null && e.State == ElementState.Standing) v.WorldIcon(o + vn.At, MapIcon.Vein); // a vein still there
        }
        DrawSensedRooms(v, cave); // T12b: the chambers the Sentido da Pedra felt
        if (cave.Objects.GetNodeOrNull<DirectionalSlab>("LajeDirecional") is { } slab && Below.StateOf(SulcoPlace).Seen.Contains("laje_lida"))
            v.WorldLabel(slab.GlobalPosition + new Vector2(0, -26), slab.Opened ? "descida" : "laje de pé", MapView.Ink); // T12b
    }

    // ------------------------------------------------------------------ the torch

    /// <summary>T11: lights a torch (the item "tocha"): the swordsman's light grows for its seconds.</summary>
    private bool LightTorch()
    {
        TorchLeft = CaveData.Torch.Seconds;
        Hud.Toast($"A tocha acende: mais luz por {CaveData.Torch.Seconds:0} s.");
        return true;
    }

    // ------------------------------------------------------------------ the test map

    /// <summary>T11: the test map's door to the Gruta do Eco (the same cave, its same memory), at the square's north-east corner.</summary>
    private void SetupTestCave()
    {
        if (Gen.FirstCave is not { } first) return;
        var tile = new Vector2I(TestArea.Position.X + 34, TestArea.Position.Y + 3);
        var m = new CaveMouth { Id = first.Id, Name = first.Name, Tile = tile, Size = first.Size, Seal = first.Seal, First = true };
        World.Objects.AddChild(new CaveMouthNode { Mouth = m, Position = m.Threshold(Gen.Settings.TileSize), Name = "Mapa_caverna" });
        Title("T11/T12 — CAVERNA e MASMORRA: E na boca entra na Gruta do Eco (a mesma da campanha); no fundo, a laje leva à Masmorra do Eco (a mesma memória) · sair: E na luz da entrada · dados: caverna.json, masmorra.json, lugares.json · desenho: src/Elements/Rocks/BocaCavernaArt.cs, src/Elements/Masmorra/*Art.cs",
            m.Threshold(Gen.Settings.TileSize) + new Vector2(-360, -110));
    }

    /// <summary>
    /// T12b: the test map's door to the cave the seed chose for the Masmorra do Sulco (the same cave and memory), a little west
    /// of the Gruta do Eco's door. Nothing when this seed has no such cave.
    /// </summary>
    private void SetupTestSulco()
    {
        if (Gen.SulcoCave is not { } sc || !Below.Places.ContainsKey(SulcoPlace)) return;
        var tile = new Vector2I(TestArea.Position.X + 26, TestArea.Position.Y + 3);
        var m = new CaveMouth { Id = sc.Id, Name = sc.Name, Tile = tile, Size = sc.Size, Seal = sc.Seal };
        World.Objects.AddChild(new CaveMouthNode { Mouth = m, Position = m.Threshold(Gen.Settings.TileSize), Name = "Mapa_sulco" });
        Title($"T12b — MASMORRA DO SULCO: E na boca entra na {sc.Name} (a mesma da campanha); no fundo, a laje de pé leva à Masmorra do Sulco · dados: masmorra_do_sulco.json, lugares.json · desenho: src/Elements/Masmorra/*Art.cs",
            m.Threshold(Gen.Settings.TileSize) + new Vector2(-360, -150));
    }
}
