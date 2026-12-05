using System.Collections.Generic;
using System.Linq;
using Godot;
using SpiritOfMurin.Caves;
using SpiritOfMurin.Combat;
using SpiritOfMurin.Creatures;
using SpiritOfMurin.Dungeons;
using SpiritOfMurin.Elements;
using SpiritOfMurin.Game;
using SpiritOfMurin.Save;
using SpiritOfMurin.Vale;
using SpiritOfMurin.World;

namespace SpiritOfMurin.Plains;

/// <summary>
/// T12b — the Masmorra do Sulco in the game: gate 1 (the directional slab in the generated cave the seed chose, in place of its
/// grate), gate 2 (the shadow clock under the light shaft), gate 3 (the Ki groove, answered by the real Disparo), the flags that
/// drop the swordsman into the pit, the channel's slower walk, the two watchers that take turns (each one's fall kept on its
/// own), the Sentido da Pedra (the fragment's technique) and the second realm's clue ("As Catorze Estrelas"). Each try's answer
/// says what the stone did, never what opens it; the solution lives only in the report's <c>*-SOLUCAO.md</c>.
/// Rules: <c>design/gdd/masmorras.md</c> §T12b; numbers and texts: <c>assets/data/masmorra/masmorra_do_sulco.json</c>.
/// </summary>
public partial class PlainsGame
{
    /// <summary>T12b: the Masmorra do Sulco's stable id.</summary>
    public const string SulcoPlace = "masmorra_do_sulco";

    private DungeonSettings? _sulcoData;
    /// <summary>T12b: the Masmorra do Sulco's numbers (read once; the gate in the cave needs them before going down).</summary>
    public DungeonSettings SulcoData => Dungeon?.PlaceId == SulcoPlace ? DungeonData : _sulcoData ??= DungeonSettings.Load(DungeonSettings.PathFor(SulcoPlace));

    // the rooms the Sentido da Pedra felt and not yet seen ("place|room"), for this session's map
    private readonly HashSet<string> _sensed = new();

    // ------------------------------------------------------------------ gate 1: the directional slab (in the cave)

    /// <summary>
    /// T12b: the entrance, before the first block. A journey that has one keeps it (id and tile from the save). A journey from
    /// the first T12b build that already began the Masmorra do Sulco keeps the cave of that build's rule. Any other chooses once
    /// (<see cref="PlainsGenerator.ChooseSulcoCave"/>) among the caves it never went into, so a grate already seen stays a
    /// grate; when none fits, a mouth is made. Nothing in the empty laboratory.
    /// </summary>
    private void ChooseSulcoEntrance(SaveData? d)
    {
        if (Gen.Empty || Laboratory || !Below.Places.ContainsKey(SulcoPlace)) return;
        if (d?.SulcoCaveId is { Length: > 0 } id && d.SulcoCaveTile is { Length: 2 } t)
        {
            Gen.SetSulcoCave(id, new Vector2I(t[0], t[1]), d.SulcoCaveSize ?? SulcoData.Entrance.FallbackSize);
            return;
        }
        if (d != null && SulcoBegun() && Gen.LegacySulcoCave() is { } old) { Gen.SetSulcoCave(old.Id, old.Tile, old.Size); return; }
        var e = SulcoData.Entrance;
        Gen.ChooseSulcoCave(new SulcoSearch(e.RingsStart, e.RingsMax, e.Sizes, e.Seal, e.FallbackSize, e.FallbackFromChunks, e.FallbackSpanChunks),
            m => !Below.States.ContainsKey(m.Id), OldShovelTile);
    }

    // a journey already went into the Masmorra do Sulco's gate (a clue about it, or anything in its memory)
    private bool SulcoBegun() =>
        Clues.Any(c => c.Id.StartsWith("sulco:")) || Below.States.TryGetValue(SulcoPlace, out var s)
        && s.Opened.Count + s.Seen.Count + s.Collected.Count + s.Dead.Count + s.Disarmed.Count + s.Worked.Count > 0;

    // the journey's entrance cave (chosen or kept), when the place is known
    private bool IsSulcoCave(CaveMouth m) => !m.First && Below.Places.ContainsKey(SulcoPlace) && Gen.SulcoCave?.Id == m.Id;

    // where the clues about the Masmorra do Sulco point (the chosen cave's mouth)
    private Vector2 SulcoClueAt => Gen.SulcoCave?.Threshold(Gen.Settings.TileSize) ?? Player.GlobalPosition;

    // the slab stands in the deep chamber, a little in from the passage's mouth, so the swordsman can walk round it
    private void AddDirectionalSlab(CaveWorld cave)
    {
        var L = cave.Layout; var d = SulcoData;
        var st = Below.StateOf(SulcoPlace);
        var at = L.Seal - L.SealDir * d.Gates.Laje.Offset;
        cave.Objects.AddChild(new DirectionalSlab { Opened = st.Opened.Contains(d.Ids.Laje), Read = st.Seen.Contains("laje_lida"), Viewer = Player, Position = at, Name = "LajeDirecional" });
    }

    /// <summary>T12b: the closed directional slab when the swordsman is close enough to give it Ki, or null.</summary>
    public DirectionalSlab? DirectionalSlabNear() =>
        Cave is { } c && c is not DungeonWorld && c.Objects.GetNodeOrNull<DirectionalSlab>("LajeDirecional") is { Opened: false } s
        && s.GlobalPosition.DistanceTo(Player.GlobalPosition) <= InteractRadius + 26 ? s : null;

    // E at the slab: read it (the riddle to the notebook), or, open, go down
    private bool UseDirectionalSlab(DirectionalSlab s)
    {
        if (s.Opened) return EnterDungeon(SulcoPlace);
        var d = SulcoData; var st = Below.StateOf(SulcoPlace);
        Hud.Toast(d.Gates.Laje.Inscription, important: true);
        s.Read = true;
        if (PlaceState.Mark(st.Seen, "laje_lida")) { Sfx?.Play("chime"); GainXp(Data.Xp.TrailExamined, "a laje de pé", quiet: true); }
        AddClue("sulco:laje", $"Na {Cave?.CaveName}, no lugar da grade, uma laje de pé com duas faces gravadas. {d.Gates.Laje.Inscription}", SulcoClueAt);
        return true;
    }

    // [ki] on the slab: a try; the stone answers with where the light goes (the solution is only in the SOLUCAO file)
    private void KiOnDirectionalSlab(DirectionalSlab s)
    {
        var d = SulcoData; var g = d.Gates.Laje;
        if (Player.Ki < g.KiCost) { Hud.Toast($"A laje pede Ki: falta Ki ({Mathf.FloorToInt(Player.Ki)}/{g.KiCost:0})."); return; }
        Player.Ki -= g.KiCost;
        Sfx?.Play("ki");
        bool behind = s.Behind(Player.GlobalPosition, g.SideMargin);
        bool low = InputMap.HasAction("sneak") && Input.IsActionPressed("sneak");
        if (!behind || !low)
        {
            string text = g.Answer(!behind ? "front" : "standing");
            s.Answer(!behind ? 0 : 1);
            Hud.Toast(text);
            AddClue("sulco:laje:resposta", "A laje de pé respondeu à última tentativa: " + text, SulcoClueAt);
            return;
        }
        var st = Below.StateOf(SulcoPlace);
        if (!PlaceState.Mark(st.Opened, d.Ids.Laje)) return;
        s.Answer(2);
        GetTree().CreateTimer(1.0f).Timeout += () =>
        {
            if (!IsInstanceValid(s)) return;
            s.OpenUp();
            Sfx?.Play("rumble");
            Hud.Banner("A laje se abre", 2.2f);
            Hud.Toast(Bindings.F(g.Answer("open") + " [use] para descer."), important: true);
        };
        GainXp(Data.Xp.TrailExamined * 3, "a laje se abriu");
        AddClue("sulco:laje:resposta", $"A laje de pé da {Cave?.CaveName} se abriu: degraus descem para a {Below.Places[SulcoPlace].Name}.", SulcoClueAt);
    }

    // ------------------------------------------------------------------ inside: every frame

    // the groove's light as the shots fly, the channel's slower walk, the second realm's page when the realm allows it
    private void UpdateSulco()
    {
        SyncStarsPage();
        if (Dungeon is not { Plan.Kind: "sulco" } dw) return;
        if (dw.Groove is { } gf && dw.RoundDoor is { Open: false })
            foreach (var w in _waves)
            {
                if (!IsInstanceValid(w)) continue;
                var shot = GrooveShot(dw, w);
                float went = (w.GlobalPosition - w.Shot.Origin).Length();
                if (shot == 1) gf.Light(Mathf.Min(went, gf.Length), 0, true);
                else if (shot == 2) gf.Light(Mathf.Min(went, 40), Mathf.Clamp((dw.GlobalPosition + dw.Plan.GrooveMouth).Y - (w.Shot.Origin.Y + 12), 0, gf.Length - 1), false, 0.3f);
            }
        // the channel: shallow water slows the walk while the surge does not run
        float speed = 1;
        var me = dw.Local(Player.GlobalPosition);
        foreach (var t in dw.TrapNodes)
            if (t.Cycle.Def.Slow > 0 && t.Cycle.Phase != TrapPhase.Active && t.Cycle.Contains(me)) speed = Mathf.Min(speed, t.Cycle.Def.Slow);
        Player.TerrainSpeed = speed;
    }

    // 0: not the groove's; 1: came in by the mouth along the groove; 2: along the groove but not from the mouth (passes over it)
    private int GrooveShot(DungeonWorld dw, KiWave w)
    {
        if (w.Shot.Lamina) return 0;
        var g = DungeonData.Gates.Sulco;
        Vector2 mouth = dw.GlobalPosition + dw.Plan.GrooveMouth, end = dw.GlobalPosition + dw.Plan.GrooveEnd;
        var dir = (end - mouth).Normalized();
        if (w.Shot.Dir.Dot(dir) < Mathf.Cos(Mathf.DegToRad(g.AimDegrees))) return 0;
        var foot = w.Shot.Origin + new Vector2(0, 12);
        if (foot.DistanceTo(mouth) <= g.MouthRadius) return 1;
        var v = foot - mouth;
        float along = v.Dot(dir), across = Mathf.Abs(v.X * dir.Y - v.Y * dir.X);
        return along > 0 && along < mouth.DistanceTo(end) && across <= 10 ? 2 : 0;
    }

    // a shot ended: gate 3's answer (how far the light got, or that it passed over), and the door when it ran the whole groove
    private void OnGrooveShotEnded(KiWave w)
    {
        if (Dungeon is not { Plan.Kind: "sulco" } dw || dw.Groove is not { } gf || dw.RoundDoor is not { Open: false } door) return;
        int shot = GrooveShot(dw, w);
        if (shot == 0) return;
        var g = DungeonData.Gates.Sulco;
        if (shot == 2) { Hud.Toast(g.Answer("outside")); return; }
        float went = (w.GlobalPosition - w.Shot.Origin).Length();
        if (went + 0.5f < gf.Length)
        {
            int pct = Mathf.Clamp(Mathf.RoundToInt(went / gf.Length * 100), 0, 99);
            string text = g.Answer("short") + $" A luz parou a {pct}% do caminho.";
            Hud.Toast(text);
            AddClue("sulco:sulco:resposta", "O sulco de Ki respondeu à última tentativa: " + text, SulcoClueAt);
            return;
        }
        if (!PlaceState.Mark(Below.StateOf(dw.PlaceId).Opened, DungeonData.Ids.Sulco)) return;
        gf.Light(gf.Length, 0, true);
        gf.Done = true;
        door.Sink();
        Sfx?.Play("gate");
        Hud.Banner("A porta redonda se abre", 2.2f);
        Hud.Toast(g.Answer("open"), important: true);
        GainXp(Data.Xp.TrailExamined * 3, "o sulco de Ki");
        AddClue("sulco:sulco:resposta", "A porta redonda do sulco de Ki se abriu.", SulcoClueAt);
    }

    /// <summary>T12b: the closed round door when the swordsman can put his hand on the groove, or null.</summary>
    public GrooveDoor? GrooveDoorNear() =>
        Dungeon?.RoundDoor is { Open: false } d && d.GlobalPosition.DistanceTo(Player.GlobalPosition) <= InteractRadius + 24 ? d : null;

    // [ki] with the hand on the groove: a palm of light by the door, then dark
    private void TouchGroove(GrooveDoor d)
    {
        if (Dungeon?.Groove is not { } gf) return;
        float palm = DungeonData.Gates.Sulco.Touch;
        gf.Light(palm, gf.Length - palm, false, 0.8f);
        Sfx?.Play("ki");
        Hud.Toast(DungeonData.Gates.Sulco.Answer("touch"));
    }

    // ------------------------------------------------------------------ gate 2: the shadow clock

    // E on the dial: a try (the hour of the game and where the swordsman stands); the door and the dial answer
    private bool TryShadow(ShadowDial d)
    {
        if (Dungeon is not { } dw || dw.SunDoor is not { Open: false } door) return false;
        var g = DungeonData.Gates.Sombra;
        Sfx?.Play("stone");
        if (d.Shadow().Day <= 0.05f) { Hud.Toast(g.Answer("night")); return true; }
        int mark = d.CoveredMark();
        if (mark < 0) { Hud.Toast(g.Answer("none")); return true; }
        bool right = mark == g.DoorMark;
        bool tip = Player.GlobalPosition.DistanceTo(d.TipWorld()) <= g.TipRadius;
        if (right && tip)
        {
            if (!PlaceState.Mark(Below.StateOf(dw.PlaceId).Opened, DungeonData.Ids.Sombra)) return false;
            d.Flash(mark, false);
            d.Done = true;
            door.Lift();
            Sfx?.Play("gate");
            Hud.Banner("A porta da sombra se abre", 2.2f);
            Hud.Toast(g.Answer("open"), important: true);
            GainXp(Data.Xp.TrailExamined * 3, "o relógio de sombra");
            AddClue("sulco:sombra:resposta", "A porta lisa do poço de luz se abriu.", SulcoClueAt);
            return true;
        }
        bool near = right || tip;
        d.Flash(mark, near);
        door.Flash(near);
        string text = g.Answer(near ? "near" : "wrong");
        Hud.Toast(text);
        AddClue("sulco:sombra:resposta", $"O relógio de sombra respondeu à última tentativa ({Sky.Clock}): " + text, SulcoClueAt);
        return true;
    }

    // E at a gate's door: its inscription, to the notebook
    private bool ReadGateText(string text, string key)
    {
        if (text.Length == 0) return false;
        Hud.Toast(text, important: true);
        if (Dungeon is { } dw && PlaceState.Mark(Below.StateOf(dw.PlaceId).Seen, "lida:" + key)) { Sfx?.Play("chime"); GainXp(Data.Xp.TrailExamined, key, quiet: true); }
        AddClue("sulco:" + key, text, SulcoClueAt);
        return true;
    }

    // ------------------------------------------------------------------ the flags and the pit

    // a cracked flag gave way: down into the pit, no damage; the narrow climb leads back up
    private void FallIntoPit()
    {
        if (Dungeon is not { Plan.Kind: "sulco" } dw) return;
        Player.GlobalPosition = dw.GlobalPosition + dw.Plan.PitLanding;
        Player.Face(Vector2.Down);
        Sfx?.Play("rumble");
        _lastChamber = -1;
        if (!_toldOnce.Contains("trap-desaba")) Tell("trap-desaba", "A laje rachada cedeu! Você cai no fosso, sem se machucar. Uma subida estreita leva de volta ao corredor. As lajes inteiras não cedem.");
        else Hud.Toast("A laje cede: de volta ao fosso.");
    }

    // ------------------------------------------------------------------ the watchers

    private void HookWatchers(DungeonWorld dw)
    {
        if (dw.Watchers is not { } wp) return;
        foreach (var w in wp.Pair)
        {
            w.Died += OnWatcherDied;
            w.HitPlayer += _ => { Sfx?.Play("hurt"); Tell("vig-hit", "O golpe em arco acertou! Quando o vigia aceso erguer a lâmina com os olhos brilhando, saia do arco ou apare de frente."); };
            w.WasParried += _ => { Sfx?.Play("parry"); Hud.Toast("Aparado! O bronze trinca: golpeie agora."); };
            w.Deflected += _ => { Sfx?.Play("parry"); Tell("vig-defl", "Faíscas: o vigia aceso desvia o golpe. O apagado não se defende; o aceso só abre a guarda logo depois do golpe."); };
        }
        wp.SwapWarned += () => { Sfx?.PlayAt("warn", 0.6f); Tell("vig-swap", "Uma luz corre pelo friso de um pedestal ao outro: os vigias vão trocar."); };
        wp.BothFallen += () =>
        {
            if (Dungeon != dw) return;
            PlaceState.Mark(Below.StateOf(dw.PlaceId).Opened, DungeonData.Ids.Gate);
            dw.Gate.Lower();
            Sfx?.Play("gate");
            GetTree().CreateTimer(1.0f).Timeout += () => Hud.Toast("Um ronco de pedra: o portão do outro lado da câmara desce para dentro do chão.");
        };
    }

    // one watcher fell: kept on its own (the survivor fights alone when the swordsman comes back), its drops once
    private void OnWatcherDied(IHittable who, Vector2 at)
    {
        if (Dungeon is not { } dw || who is not Watcher w) return;
        if (Focused == who) Focused = null;
        if (!PlaceState.Mark(Below.StateOf(dw.PlaceId).Dead, w.Key)) return;
        var got = new List<string>();
        foreach (var (item, n) in w.Def.Drops) { AddItem(item, n); got.Add($"+{n} {Catalog.Get(item).Name}"); }
        Hud.Toast($"{w.Def.Name} se desfaz em cacos de bronze." + (got.Count > 0 ? " " + string.Join(" · ", got) : ""));
        if (w.Def.Xp > 0) GainXp(w.Def.Xp, "um vigia");
        if (dw.Watchers is { LitIndex: >= 0 }) Tell("vig-alone", "O outro vigia acende de vez. Sozinho, ele só abre a guarda depois do golpe.");
    }

    // ------------------------------------------------------------------ the Sentido da Pedra

    // crouched, with the fragment's page or the technique: [ki] is the Sentido da Pedra
    private bool StoneSenseReady()
    {
        if (!InputMap.HasAction("sneak") || !Input.IsActionPressed("sneak")) return false;
        string page = SulcoData.FragmentPage.Name;
        return Book.Any(b => b.Tech == "sentido_pedra" || page.Length > 0 && b.Name == page);
    }

    /// <summary>T12b: the pulse through the stone: the veins and buried finds within reach outlined for a while; below, the rooms not yet seen within reach marked on the map. The first one names the technique.</summary>
    public bool StoneSense()
    {
        var p = Tech.Data.SentidoPedra.Full;
        string name = Tech.Data.SentidoPedra.Name.Length > 0 ? Tech.Data.SentidoPedra.Name : "Sentido da Pedra";
        if (Player.Ki < p.KiCost) { Hud.Toast($"{name}: falta Ki ({Mathf.FloorToInt(Player.Ki)}/{p.KiCost:0})."); return false; }
        Player.Ki -= p.KiCost;
        Sfx?.Play("ki");
        var me = Player.GlobalPosition;
        var marks = new List<Vector2>();
        foreach (var n in ActiveObjects.GetChildren())
        {
            if (n is WorldElement e && e.Def.Veined && e.State == ElementState.Standing && e.GlobalPosition.DistanceTo(me) <= p.Range) marks.Add(e.GlobalPosition);
            else if (n is DigSite ds && !ds.IsQueuedForDeletion() && ds.GlobalPosition.DistanceTo(me) <= p.Range) marks.Add(ds.GlobalPosition);
        }
        int rooms = 0;
        if (Cave is { } cave)
        {
            var st = Below.StateOf(cave.PlaceId);
            foreach (var c in cave.Layout.Chambers)
            {
                if (st.Seen.Contains(c.Id)) continue;
                var r = new Rect2(cave.GlobalPosition + c.Center - c.Half, c.Half * 2);
                var near = new Vector2(Mathf.Clamp(me.X, r.Position.X, r.End.X), Mathf.Clamp(me.Y, r.Position.Y, r.End.Y));
                if (near.DistanceTo(me) <= p.Range && _sensed.Add(cave.PlaceId + "|" + c.Id)) rooms++;
            }
        }
        var pulse = new StoneSensePulse { Radius = p.Range, Life = Mathf.Max(1, p.Time), Marks = marks.Select(m => m - me).ToList(), ZIndex = 9, Name = "SentidoDaPedra" };
        ActiveObjects.AddChild(pulse);
        pulse.GlobalPosition = me;
        Hud.Toast(marks.Count == 0 && rooms == 0 ? "O Ki desce pela pedra e volta quieto: nada por perto."
            : $"O Ki desce pela pedra e volta: {marks.Count} veio(s) ou achado(s) por perto" + (rooms > 0 ? $", e {rooms} sala(s) ainda não vista(s) no mapa." : "."));
        FirstStoneSense(name);
        return true;
    }

    // the first pulse: the technique gets its name, its key and its numbers; the fragment's page is deciphered
    private void FirstStoneSense(string name)
    {
        if (Book.Any(b => b.Tech == "sentido_pedra")) return;
        Book.Add(new BookEntry { Name = name, Kind = "técnica", Key = "agachado + [ki]", Where = "Descoberta por você na Masmorra do Sulco: abaixado, a mão na pedra, o Ki desce e volta contando o que há dentro dela.", Tech = "sentido_pedra", State = "Plena" });
        Tech.Set("sentido_pedra", TechniqueState.Full);
        string page = SulcoData.FragmentPage.Name;
        foreach (var b in Book.Where(b => b.Name == page)) b.State = "Decifrado";
        Hud.Banner(name, 2.6f);
        Hud.Toast(Bindings.F("Técnica descoberta: agachado, [ki] manda um pulso pela pedra. Veja o Livro ([book])."), important: true);
        Sfx?.Play("learn");
    }

    // ------------------------------------------------------------------ the second realm's clue

    // the page on the same silk strip: whole from the Refinamento de Ki, only its beginning before
    private void AddStarsPage()
    {
        var sp = DungeonData.StarsPage;
        if (sp.Name.Length == 0 || Book.Any(b => b.Name == sp.Name)) return;
        Book.Add(new BookEntry { Name = sp.Name, Kind = "fragmento", State = "Pista", Where = Realm.Index >= 1 ? sp.Full : sp.Partial });
    }

    // at the breakthrough (or loading a journey already past it) the page reads whole, once with a short notice
    private void SyncStarsPage()
    {
        if (Realm.Index < 1) return;
        var sp = SulcoData.StarsPage;
        if (sp.Name.Length == 0 || sp.Full.Length == 0) return;
        foreach (var b in Book)
        {
            if (b.Name != sp.Name || b.Where == sp.Full) continue;
            b.Where = sp.Full;
            if (sp.Notice.Length > 0) Hud.Toast(sp.Notice);
        }
    }

    // ------------------------------------------------------------------ the map

    // the gates' doors in the rooms seen, and the rooms the Sentido da Pedra felt (dashed)
    private void DrawSulcoMap(MapView v, DungeonWorld dw)
    {
        var o = dw.GlobalPosition; var st = Below.StateOf(dw.PlaceId); var L = dw.Layout; var ids = DungeonData.Ids;
        bool Seen(ChamberRole r) => L.IndexOf(r) is var i && i >= 0 && st.Seen.Contains(L.Chambers[i].Id);
        if (dw.Plan.Kind == "sulco")
        {
            var sun = new Color("#c99a3a"); var ki = new Color("#3fae9e");
            if (Seen(ChamberRole.Poco)) v.WorldLabel(o + dw.Plan.ShadowGate.GetCenter() + new Vector2(0, -16), st.Opened.Contains(ids.Sombra) ? "porta da sombra (aberta)" : "porta da sombra", sun);
            if (Seen(ChamberRole.SalaSulco)) v.WorldLabel(o + dw.Plan.GrooveGate.GetCenter() + new Vector2(0, -16), st.Opened.Contains(ids.Sulco) ? "porta do sulco (aberta)" : "porta do sulco", ki);
        }
        DrawSensedRooms(v, dw);
    }

    // the rooms felt through the stone and not yet seen: a dashed outline
    private void DrawSensedRooms(MapView v, CaveWorld cave)
    {
        var st = Below.StateOf(cave.PlaceId); var o = cave.GlobalPosition;
        var col = new Color("#6fd8d2", 0.8f);
        foreach (var c in cave.Layout.Chambers)
        {
            if (st.Seen.Contains(c.Id) || !_sensed.Contains(cave.PlaceId + "|" + c.Id)) continue;
            Vector2 a = v.ToScreen(o + c.Center - c.Half), b = v.ToScreen(o + c.Center + c.Half);
            v.DrawDashedLine(a, new Vector2(b.X, a.Y), col, 1, 3); v.DrawDashedLine(new Vector2(b.X, a.Y), b, col, 1, 3);
            v.DrawDashedLine(b, new Vector2(a.X, b.Y), col, 1, 3); v.DrawDashedLine(new Vector2(a.X, b.Y), a, col, 1, 3);
        }
    }
}

/// <summary>
/// T12b — the Sentido da Pedra's pulse: a jade ring that opens through the stone to its radius, and the veins and buried finds
/// it reached outlined for its seconds (fading at the end). Stays where it was cast.
/// </summary>
public partial class StoneSensePulse : Node2D
{
    /// <summary>The pulse's radius (px).</summary>
    public float Radius { get; set; } = 220;
    /// <summary>How long the outlines stay (s).</summary>
    public float Life { get; set; } = 8;
    /// <summary>What it reached (local px).</summary>
    public List<Vector2> Marks { get; set; } = new();
    private float _t;
    private static readonly Color Jade = new("#6fd8d2");

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        _t += (float)delta;
        if (_t >= Life) { QueueFree(); return; }
        QueueRedraw();
    }

    /// <inheritdoc />
    public override void _Draw()
    {
        float ring = Mathf.Clamp(_t / 0.9f, 0, 1);
        if (ring < 1) DrawArc(Vector2.Zero, 12 + ring * (Radius - 12), 0, Mathf.Tau, 48, new Color(Jade, 0.7f * (1 - ring)), 2);
        float fade = Mathf.Clamp((Life - _t) / 1.5f, 0, 1);
        foreach (var m in Marks)
        {
            if (m.Length() > 12 + ring * (Radius - 12)) continue;
            var r = new Rect2(m + new Vector2(-9, -16), new Vector2(18, 18));
            DrawRect(r, new Color(Jade, 0.9f * fade), false, 1);
            DrawRect(new Rect2(r.Position + new Vector2(2, 2), r.Size - new Vector2(4, 4)), new Color(Jade, 0.12f * fade));
        }
    }
}
