using System.Collections.Generic;
using System.Linq;
using Godot;
using SpiritOfMurin.Caves;
using SpiritOfMurin.Characters;
using SpiritOfMurin.Combat;
using SpiritOfMurin.Creatures;
using SpiritOfMurin.Dungeons;
using SpiritOfMurin.Elements;
using SpiritOfMurin.Game;
using SpiritOfMurin.Vale;
using SpiritOfMurin.World;

namespace SpiritOfMurin.Plains;

/// <summary>
/// T12 — the treasure dungeons in the game. The Gruta do Eco's slab answers to the groove (the blade carves its broken
/// stretch; [ki] by the cup sends the light along; the whole groove opens it, for good); its passage goes down to the
/// Masmorra do Eco (a <see cref="DungeonWorld"/> in place of the cave: same darkness, map frame and fainting rule). Inside:
/// the rooms found one by one (each says a word the first time; the map shows them), the traps (one contact per firing;
/// disarmable ones with [use] in their pause), the Estátua da Mestra (her fall lowers the gate), the chest (Moedas,
/// materials and the fragment as one reward), the detour's glint, and the shortcut's door unlocked from the inside. The
/// stairway goes back up to the Gruta do Eco, beside its slab, and from there out by the right mouth.
/// Rules: <c>design/gdd/masmorras.md</c>; numbers: <c>assets/data/masmorra/masmorra.json</c>.
/// </summary>
public partial class PlainsGame
{
    /// <summary>T12: the dungeons' numbers in use.</summary>
    public DungeonSettings DungeonData { get; private set; } = DungeonSettings.Current;

    /// <summary>T12: the dungeon the swordsman is in (null elsewhere).</summary>
    public DungeonWorld? Dungeon => Cave as DungeonWorld;

    /// <summary>T12: the name of the fragment's page in the Livro (the page stays, marked "Decifrado", once the technique is found).</summary>
    public const string FragmentPage = "Fragmento do Eco";

    // the mouth the swordsman went in by (the way back from a dungeon rebuilds its cave and leaves by this mouth)
    private CaveMouth? _caveMouth;
    private readonly HashSet<string> _toldOnce = new();

    // ------------------------------------------------------------------ the slab (inside the cave)

    /// <summary>T12: true when a place's deep passage leads to a dungeon this journey knows (its slab answers to the groove).</summary>
    public bool SealLeadsToDungeon(PlaceDef def) => def.Seal == "ki" && def.LeadsTo.Length > 0 && Below.Places.TryGetValue(def.LeadsTo, out var to) && to.KindNow == PlaceKind.Dungeon;

    /// <summary>T12: the groove's cup side for a place (fixed by the seed and the place).</summary>
    public int SealSide(string placeId) => (CaveLayout.Hash(SeedInUse, placeId + "|sulco") & 1) == 0 ? -1 : 1;

    // set on the cave before it is built: the guided slab, the gap carved, the slab open
    private void PrepareSeal(CaveWorld cave, PlaceDef def, PlaceState st)
    {
        if (!SealLeadsToDungeon(def)) return;
        cave.SealGuided = true;
        cave.SealSide = SealSide(def.Id);
        st.Worked.TryGetValue("sulco", out float carved);
        cave.SealCarved = Mathf.Clamp(carved / Mathf.Max(1, DungeonData.Seal.CarveStrikes), 0, 1);
        cave.SealOpen = st.Opened.Contains("passagem_funda");
    }

    private CaveSeal? GuidedSeal => Cave is { } c && c is not DungeonWorld ? c.Objects.GetNodeOrNull<CaveSeal>("Selo") is { Guided: true } s ? s : null : null;

    /// <summary>T12: the closed guided slab when the swordsman is close enough to give it Ki, or null.</summary>
    public CaveSeal? SlabNear() => GuidedSeal is { Opened: false } s && s.GlobalPosition.DistanceTo(Player.GlobalPosition) <= InteractRadius + 22 ? s : null;

    // the blade on the slab's gap: each cut carves it a little (Worked["sulco"]); closed, the groove is whole
    private void CarveSeal(Vector2 origin, Vector2 dir, float reach)
    {
        if (GuidedSeal is not { Opened: false } s || Cave == null || s.Riscado >= 1) return;
        var gap = s.GlobalPosition + new Vector2(0, -15);
        if (!Player.InBladeArc(origin, dir, reach + 6, Player.CutArcDegrees, gap, 6)) return;
        var st = Below.StateOf(Cave.PlaceId);
        int need = Mathf.Max(1, DungeonData.Seal.CarveStrikes);
        st.Worked.TryGetValue("sulco", out float n);
        n = Mathf.Min(need, n + 1);
        st.Worked["sulco"] = n;
        s.Riscado = n / need;
        Sfx?.Play("stone");
        Hud.Toast(n >= need ? "O fio da lâmina fecha a falha: o sulco da laje agora corre inteiro." : "A lâmina risca a pedra na falha do sulco. Lascas caem.");
    }

    /// <summary>T12: the Ki key at the guided slab: the light runs from the side the swordsman stands on, and dies where the groove fails.</summary>
    public bool GuideKi(CaveSeal s)
    {
        if (Cave == null || s.Opened) return false;
        var sd = DungeonData.Seal;
        if (Player.Ki < sd.KiCost) { Hud.Toast($"A laje pede Ki: falta Ki ({Mathf.FloorToInt(Player.Ki)}/{sd.KiCost:0})."); return false; }
        Player.Ki -= sd.KiCost;
        OnSlabGivenKi(); // T13: the echo understanding
        float dx = Player.GlobalPosition.X - s.GlobalPosition.X;
        bool fromCup = dx * s.Lado > sd.SideMargin;
        bool whole = s.Riscado >= 1;
        Sfx?.Play("ki");
        if (!fromCup)
        {
            s.Run(false, 0.3f);
            Hud.Toast("O Ki entra pela ponta do anel, corre um pouco e morre no caminho, em faíscas.");
            return true;
        }
        if (!whole)
        {
            s.Run(true, LajeArt.GapFrom);
            Hud.Toast("O Ki corre da concavidade pelo sulco e para na falha: faíscas e poeira. Falta algo para guiá-lo até o fim.");
            return true;
        }
        s.Run(true, 1);
        var st = Below.StateOf(Cave.PlaceId);
        if (!PlaceState.Mark(st.Opened, "passagem_funda")) return true;
        var at = s.GlobalPosition;
        GetTree().CreateTimer(0.9f).Timeout += () =>
        {
            if (!IsInstanceValid(s)) return;
            s.OpenUp();
            Sfx?.Play("rumble");
            Hud.Banner("A laje se abre", 2.2f);
            Hud.Toast(Bindings.F("O Ki corre o sulco inteiro, o anel acende, e a laje afunda no chão: degraus descem para o escuro. [use] para descer."), important: true);
        };
        GainXp(Data.Xp.TrailExamined * 3, "a laje se abriu");
        var def = Below.Places[Cave.PlaceId];
        string to = Below.Places.TryGetValue(def.LeadsTo, out var d) ? d.Name : def.LeadsTo;
        var mouth = Gen.CaveById(Cave.PlaceId)?.Threshold(Gen.Settings.TileSize) ?? at;
        AddClue("selo:" + Cave.PlaceId, $"A laje da passagem funda da {def.Name} se abriu: degraus descem para a {to}.", mouth);
        return true;
    }

    // E at the guided slab: the riddle (and the clue), or, open, the way down
    private bool UseGuidedSeal(CaveSeal s)
    {
        if (Cave == null) return false;
        var def = Below.Places[Cave.PlaceId];
        if (s.Opened) return EnterDungeon(def.LeadsTo);
        ExamineSeal(s);
        Hud.Toast(DungeonData.Seal.Inscription, important: true);
        return true;
    }

    // E at the whole mark on the lair's wall: a note in the notebook
    private bool LookAtMark(CaveWallMark m)
    {
        if (Cave == null) return false;
        string side = m.Lado < 0 ? "esquerda" : "direita";
        string text = $"Na parede da toca, um sulco entalhado: começa numa pequena concavidade, à {side}, e termina num anel. De tempos em tempos uma luz fraca corre por ele, sempre da concavidade para o anel.";
        Hud.Toast(text, important: true);
        if (PlaceState.Mark(Below.StateOf(Cave.PlaceId).Seen, "marca")) { Sfx?.Play("chime"); GainXp(Data.Xp.TrailExamined, "a marca na parede", quiet: true); }
        var mouth = Gen.CaveById(Cave.PlaceId)?.Threshold(Gen.Settings.TileSize) ?? Player.GlobalPosition;
        AddClue("marca:" + Cave.PlaceId, text, mouth);
        return true;
    }

    // ------------------------------------------------------------------ in and out

    /// <summary>T12: from the cave's open slab down to the dungeon <paramref name="placeId"/>. Returns true when it went down.</summary>
    public bool EnterDungeon(string placeId)
    {
        if (Cave is not { } cave || cave is DungeonWorld || _useLatch || !Below.Places.TryGetValue(placeId, out var def)) return false;
        Player.Reparent(World.Objects);
        cave.QueueFree();
        Cave = null;
        Below.Enter(placeId);
        var st = Below.StateOf(placeId);
        DungeonData = DungeonSettings.Load(DungeonSettings.PathFor(placeId)); // T12b: each dungeon its own file
        DungeonSettings.Current = DungeonData;
        var plan = DungeonLayout.For(SeedInUse, placeId, DungeonData);
        var dw = new DungeonWorld
        {
            PlaceId = placeId, CaveName = def.Name, Seal = "", Layout = plan.Map, Plan = plan, Data = DungeonData, Settings = CaveData, State = st,
            Elements = Elements, Seed = SeedInUse, Target = Player, Noise = () => CaveNoise, Name = "Masmorra", Hour = () => Sky.Hour,
            Position = new Vector2(CaveData.InteriorAt.Length > 0 ? CaveData.InteriorAt[0] : 0, (CaveData.InteriorAt.Length > 1 ? CaveData.InteriorAt[1] : 300000) + 40000),
        };
        GetNode<Node2D>("World").AddChild(dw);
        dw.VeinSpawned += e => e.UsedUp += OnElementUsedUp;
        dw.TrapHit += OnTrapHit;
        dw.TrapWarned += OnTrapWarned;
        dw.TrapSpent += t => PlaceState.Mark(Below.StateOf(dw.PlaceId).Disarmed, t.Spot.Id);
        dw.Build();
        if (dw.Guardian is { } g)
        {
            g.Died += OnSentinelDied;
            g.HitPlayer += _ => { Sfx?.Play("hurt"); Tell("sent-hit", "O corte em arco acertou! Quando a poeira cair dos ombros dela, saia do arco ou apare de frente."); };
            g.WasParried += _ => { Sfx?.Play("parry"); Hud.Toast("Aparado! A pedra trinca: golpeie agora."); };
            g.Woke += _ => { Sfx?.Play("rumble"); Tell("sent-wake", "A estátua estala. Poeira cai dos ombros, os olhos acendem: a guardiã acorda."); };
        }
        HookWatchers(dw); // T12b
        Player.Reparent(dw.Objects);
        Player.GlobalPosition = dw.SpawnAt;
        Player.Face(Vector2.Up);
        Player.TerrainSpeed = 1;
        Cave = dw;
        Creatures.FaunaSleep.WakeAll(); // P3: below, no sweeps: the surface fauna is left as it was (Objects is disabled)
        _lastChamber = -1;
        Focused = null;
        Sfx?.Play("cave");
        Hud.Banner(def.Name, 2.4f);
        if (PlaceState.Mark(st.Seen, "dica-subida"))
            Hud.Toast(Bindings.F($"Os degraus atrás de você sobem para a {_caveMouth?.Name ?? "caverna"}: [use] neles para voltar. Em [map], as salas que você achar."), important: true);
        _useLatch = true;
        return true;
    }

    /// <summary>T12: up the stairway: the dungeon's cave is built again and the swordsman stands by its open slab.</summary>
    public void LeaveDungeon()
    {
        if (Dungeon is not { } dw) return;
        if (_caveMouth is not { } mouth) { LeaveCave(); return; }
        Below.Leave(dw.PlaceId, Gen.Settings.TileSize);
        ResetDungeonData(); // T12b: back to the Masmorra do Eco's numbers (the Gruta do Eco's slab reads them)
        Player.Reparent(World.Objects);
        dw.QueueFree();
        Cave = null;
        HideSurface(false); // EnterCave hides it again (and keeps the list to show it on the way out)
        _useLatch = false;
        if (!EnterCave(mouth)) return;
        var c = Cave!;
        var L = c.Layout;
        if (c.Objects.GetNodeOrNull<DirectionalSlab>("LajeDirecional") is { } slab) { Player.GlobalPosition = slab.GlobalPosition + new Vector2(0, 26); Player.Face(Vector2.Down); } // T12b: beside the slab's steps
        else { Player.GlobalPosition = c.GlobalPosition + L.Seal + L.SealDir * 16 - L.SealDir * 40; Player.Face(-L.SealDir); }
        _useLatch = true;
    }

    /// <summary>T12b: the numbers in use go back to <c>masmorra.json</c> (the Gruta do Eco's slab and the default dungeon) after leaving a dungeon.</summary>
    private void ResetDungeonData()
    {
        if (DungeonData.Plan == "eco") return; // already the Eco's (masmorra.json)
        DungeonData = DungeonSettings.Load();
        DungeonSettings.Current = DungeonData;
    }

    // ------------------------------------------------------------------ inside

    // every frame inside a dungeon (and the leap's knowledge everywhere)
    private void UpdateDungeon()
    {
        Player.CanLeap = Book.Any(b => b.Name == FragmentPage || b.Tech == "salto_leve");
        UpdateSulco(); // T12b
    }

    // a trap's warning starts: its sound, softer when far (the drawing already shows it)
    private void OnTrapWarned(DungeonTrap t)
    {
        float d = t.GlobalPosition.DistanceTo(Player.GlobalPosition);
        if (d > 420) return;
        Sfx?.PlayAt(t.Cycle.Def.Kind == "placa" ? "stone" : "warn", Mathf.Clamp(1 - d / 420, 0.15f, 1));
    }

    // a firing reached the swordsman: one contact (normal damage: it may make him faint, T12 decision)
    private void OnTrapHit(DungeonTrap t)
    {
        var d = t.Cycle.Def;
        if (d.Effect == "queda") { FallIntoPit(); return; } // T12b: the flag gave way
        if (!Player.TakeDamage(d.Damage, t.GlobalPosition)) return;
        Sfx?.Play("hurt");
        switch (d.Kind)
        {
            case "placa": Tell("trap-placa", "A placa afundou e as pontas subiram! Quando ela afundar e levantar poeira, saia de cima."); break;
            case "vapor": Tell("trap-vapor", "O vapor queimou! Quando a fresta brilhar e soltar fios brancos, saia do círculo. Na pausa, o chão fica escuro e molhado."); break;
            case "correnteza": Tell("trap-correnteza", "A onda desceu o canal e empurrou você! A espuma se junta no alto antes da onda: atravesse na água calma."); break;
            case "lamina": Tell("trap-lamina", "A lâmina varreu a faixa! Olhe o trilho: ela sai da fenda, corre e volta. Atravesse na pausa."); break;
            default: Tell("trap-dardo", "Dardos! A abertura acende antes de disparar: espere a pausa e atravesse."); break;
        }
    }

    // a message once per journey's session
    private void Tell(string key, string text) { if (_toldOnce.Add(key)) Hud.Toast(text); }

    // the Estátua da Mestra fell: stays fallen, her drops once, the gate lowers
    private void OnSentinelDied(IHittable who, Vector2 at)
    {
        if (Dungeon is not { } dw) return;
        if (Focused == who) Focused = null;
        if (!PlaceState.Mark(Below.StateOf(dw.PlaceId).Dead, "sentinela")) return;
        var s = DungeonData.Sentinel;
        var got = new List<string>();
        foreach (var (item, n) in s.Drops) { AddItem(item, n); got.Add($"+{n} {Catalog.Get(item).Name}"); }
        Hud.Toast($"{s.Name} se parte em pedaços." + (got.Count > 0 ? " " + string.Join(" · ", got) : ""));
        if (s.Xp > 0) GainXp(s.Xp, "a sentinela");
        dw.Gate.Lower();
        Sfx?.Play("gate");
        GetTree().CreateTimer(1.0f).Timeout += () => Hud.Toast("Um ronco de pedra: o portão atrás da estátua desce para dentro do chão.");
    }

    // E on something of a dungeon (or the mark on the cave wall)
    private bool UsePlace(IPlaceUse u) => u switch
    {
        DungeonChest c => OpenChest(c),
        ShortcutDoor d => UseDoor(d),
        DungeonTrap t => Disarm(t),
        DungeonCache g => TakeCache(g),
        DirectionalSlab ls => UseDirectionalSlab(ls), // T12b
        ShadowDial sd => TryShadow(sd),
        ShadowDoor sdo => ReadGateText(DungeonData.Gates.Sombra.Inscription, "porta da sombra"),
        GrooveDoor gd => ReadGateText(DungeonData.Gates.Sulco.Inscription, "porta do sulco"),
        CaveWallMark m => LookAtMark(m),
        InscriptionStone s => ReadInscription(s), // T13
        VillageNpc vn => TalkTo(vn), // T15: Tia Lumi, Pescador Tomé, Mestre Brasa
        VillageSign vs => UseVillageSign(vs), // T15: the Galeria's shortcut
        _ => false,
    };

    /// <summary>
    /// T12: the chest, once: the Moedas (wallet), the materials and the fragment as one reward — marked opened first, then
    /// all given in the same step (pressing again, leaving, fainting or meditating later cannot repeat or split it).
    /// </summary>
    public bool OpenChest(DungeonChest c)
    {
        if (Dungeon is not { } dw || !PlaceState.Mark(Below.StateOf(dw.PlaceId).Opened, DungeonData.Ids.Chest)) return false;
        var tr = DungeonData.Treasure;
        var parts = new List<string>();
        if (tr.Coins > 0) { ReceiveCoins(tr.Coins); parts.Add($"{tr.Coins} Moedas"); }
        foreach (var (item, n) in tr.Items) { AddItem(item, n); parts.Add($"{n} {Catalog.Get(item).Name}"); }
        bool page = tr.Fragment.Length > 0 && AddFragment(tr.Fragment);
        c.Opened = true;
        Sfx?.Play("win");
        Hud.Banner("Tesouro", 2.0f);
        Hud.Toast("No baú: " + string.Join(", ", parts) + (page ? Bindings.F(". E uma tira de seda com traços de pés: uma página nova no Livro ([book]).") : "."), important: true);
        GainXp(Data.Xp.TrailExamined * 2, "o tesouro", quiet: true);
        return true;
    }

    // the fragment's page in the Livro: a clue to try (the technique has no name, key or numbers until it is done once)
    private bool AddFragment(string tech)
    {
        var fp = DungeonData.FragmentPage; // T12b: each dungeon its own page (the Eco's, when the file has none)
        string name = fp.Name.Length > 0 ? fp.Name : FragmentPage;
        if (Book.Any(b => b.Name == name || b.Tech == tech)) return false;
        Book.Add(new BookEntry
        {
            Name = name, Kind = "fragmento", State = "Pista",
            Where = fp.Where.Length > 0 ? fp.Where : "Uma tira de seda achada no baú da Masmorra do Eco, com traços de pés. Embaixo, uma linha: “Dois passos num só fôlego: o segundo não toca o chão. A pedra que espera o pé não sente quem passa por cima.”",
        });
        AddStarsPage(); // T12b: the second realm's clue on the same strip (when the dungeon has one)
        Sfx?.Play("page");
        return true;
    }

    // the first leap: the technique gets its name, its key and its numbers; the fragment's page is deciphered
    private void OnLeapt()
    {
        if (Book.Any(b => b.Tech == "salto_leve")) return;
        if (!Book.Any(b => b.Name == FragmentPage)) return;
        var def = Tech.Data.SaltoLeve;
        Book.Add(new BookEntry { Name = def.Name, Kind = "técnica", Key = "passo, passo", Where = "Descoberta por você na Masmorra do Eco: o segundo passo não toca o chão.", Tech = "salto_leve", State = "Plena" });
        Tech.Set("salto_leve", TechniqueState.Full);
        foreach (var b in Book.Where(b => b.Name == FragmentPage)) b.State = "Decifrado";
        Hud.Banner(def.Name, 2.6f);
        Hud.Toast(Bindings.F("Técnica descoberta: dois toques em [step] tiram os pés do chão. Veja o Livro ([book])."), important: true);
        Sfx?.Play("learn");
    }

    // the shortcut's door: from the bolt's side it opens for good; from the other, a smooth slab
    private bool UseDoor(ShortcutDoor d)
    {
        if (Dungeon is not { } dw || d.Open) return false;
        if (!d.OnInside(Player.GlobalPosition)) { Hud.Toast("Uma porta de pedra lisa. Deste lado não há tranca nem argola: ela abre do outro lado."); return true; }
        if (!PlaceState.Mark(Below.StateOf(dw.PlaceId).Opened, DungeonData.Ids.Shortcut)) return false;
        d.Unlock();
        Sfx?.Play("gate");
        Hud.Toast("Você puxa a tranca: a porta desliza para dentro da parede. Do outro lado, a antessala e os degraus da subida. O atalho fica aberto.", important: true);
        GainXp(Data.Xp.TrailExamined, "o atalho", quiet: true);
        return true;
    }

    // a disarmable trap in its pause: jammed for good
    private bool Disarm(DungeonTrap t)
    {
        if (Dungeon is not { } dw || !t.Cycle.CanDisarm) { Hud.Toast("Agora não: espere a pausa."); return false; }
        t.Cycle.Disarm();
        PlaceState.Mark(Below.StateOf(dw.PlaceId).Disarmed, t.Spot.Id);
        Sfx?.Play("stone");
        Hud.Toast("Você calça a abertura com uma lasca de pedra: a armadilha fica desarmada.");
        GainXp(Data.Xp.TrailExamined, "armadilha desarmada", quiet: true);
        return true;
    }

    // the detour's glint: once
    private bool TakeCache(DungeonCache g)
    {
        if (Dungeon is not { } dw || !PlaceState.Mark(Below.StateOf(dw.PlaceId).Collected, DungeonData.Ids.Cache)) return false;
        var r = DungeonData.DetourCache;
        var parts = new List<string>();
        if (r.Coins > 0) { ReceiveCoins(r.Coins); parts.Add($"{r.Coins} Moedas"); }
        foreach (var (item, n) in r.Items) { AddItem(item, n); parts.Add($"{n} {Catalog.Get(item).Name}"); }
        Sfx?.Play("pickup");
        Hud.Toast("Entre o entulho: " + string.Join(", ", parts) + ".");
        g.QueueFree();
        return true;
    }

    // ------------------------------------------------------------------ the map

    // the dungeon's map: the rooms seen, the tunnels between them, the ways not yet taken ("?"), the stairway, the shortcut once open
    private void DrawDungeonMap(MapView v, DungeonWorld dw)
    {
        var L = dw.Layout;
        var st = Below.StateOf(dw.PlaceId);
        var o = dw.GlobalPosition;
        bool Seen(int i) => st.Seen.Contains(L.Chambers[i].Id);
        var stone = new Color("#8a7a5e"); var dark = new Color("#5a4a36"); var jade = new Color("#6fd8d2");
        float w = Mathf.Max(2, DungeonData.CorridorHalf * 2 * v.Zoom);
        void Link(int a, int b, Color col, bool dashed)
        {
            Vector2 pa = v.ToScreen(o + L.Chambers[a].Center), pb = v.ToScreen(o + L.Chambers[b].Center);
            if (!dashed) { v.DrawLine(pa, pb, col, w); return; }
            var mid = pa.Lerp(pb, 0.55f);
            v.DrawDashedLine(pa, mid, col, Mathf.Max(1, w * 0.6f), 4);
            v.DrawString(ThemeDB.FallbackFont, mid + new Vector2(-3, 4), "?", HorizontalAlignment.Left, -1, SpiritOfMurin.Game.UiFont.Px(11), MapView.Ink);
        }
        foreach (var (a, b) in L.Links)
        {
            bool sa = Seen(a), sb = Seen(b);
            if (sa && sb) Link(a, b, stone, false);
            else if (sa) Link(a, b, dark, true);
            else if (sb) Link(b, a, dark, true);
        }
        if (st.Opened.Contains(DungeonData.Ids.Shortcut)) Link(dw.Plan.Shortcut.A, dw.Plan.Shortcut.B, jade, false);
        for (int i = 0; i < L.Chambers.Count; i++)
        {
            if (!Seen(i)) continue;
            var c = L.Chambers[i];
            var a = v.ToScreen(o + c.Center - c.Half); var b = v.ToScreen(o + c.Center + c.Half);
            v.DrawRect(new Rect2(a, b - a), stone);
            v.WorldLabel(o + c.Center + new Vector2(0, -c.Half.Y * 0.5f), c.RoleName, MapView.Ink);
        }
        v.WorldIcon(o + L.Exit, MapIcon.Cave);
        v.WorldLabel(o + L.Exit + new Vector2(0, 30), "subida", MapView.Ink);
        if (st.Opened.Contains(DungeonData.Ids.Shortcut)) v.WorldLabel(o + dw.Plan.Door.GetCenter() + new Vector2(0, -24), "atalho", jade);
        int t = L.IndexOf(ChamberRole.Tesouro);
        if (t >= 0 && Seen(t) && !st.Opened.Contains(DungeonData.Ids.Chest)) v.WorldIcon(o + dw.Plan.ChestAt, MapIcon.Coins);
        DrawSulcoMap(v, dw); // T12b: the gates seen, and the rooms the Sentido da Pedra felt
        foreach (var vn in L.Veins)
        {
            if (!Seen(vn.Chamber)) continue;
            var e = dw.Objects.GetChildren().OfType<WorldElement>().FirstOrDefault(x => x.PlaceId == $"{dw.PlaceId}/{vn.Id}");
            if (e != null && e.State == ElementState.Standing) v.WorldIcon(o + vn.At, MapIcon.Vein);
        }
    }
}
