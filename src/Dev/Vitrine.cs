using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using SpiritOfMurin.Characters;
using SpiritOfMurin.Combat;
using SpiritOfMurin.Creatures;
using SpiritOfMurin.Elements;
using SpiritOfMurin.Game;
using SpiritOfMurin.Items;
using SpiritOfMurin.Plains;

namespace SpiritOfMurin.Dev;

/// <summary>
/// The showcase (vitrine): every character, creature and item of the game in one scrollable scene, in sections —
/// 1 the protagonist (eight directions, knife, empty hands, kneeling, lying, and one you control); 2 the prologue's
/// fighters in every pose; 3 the people of the Cais da Lanterna; 4 the dungeon guardians (the Estátua da Mestra, the
/// Vigias do Sol and da Lua); 5 the Planície's small fauna (rabbits and boars with every variant, the Atlas wolves, the
/// fox, the duck, the pheasant, the viper, the turtle, the insects); 6 the deer, the wolves and the hawks; 7 the cave
/// creatures; 8 every item's icon by bag tab. The drawings are the game's own classes, so a change shows here once the
/// code is rebuilt (the Painel de Testes rebuilds and reopens it on every save in "modo ao vivo").
/// PgDn/PgUp: next/previous section · Home: top · wheel: zoom · right or middle button: drag · R: put the controlled
/// protagonist back · Esc: quit.
/// </summary>
public partial class Vitrine : Node2D
{
    private const float Width = 640;
    private Camera2D _cam = null!;
    private Player _live = null!;
    private readonly Vector2 _liveHome = new(470, 165);
    private bool _drag;
    private readonly List<(string Name, float Y)> _sections = new();
    private int _section;
    private Label _hud = null!;

    private static readonly Vector2[] Dirs =
    {
        Vector2.Down, new Vector2(1, 1).Normalized(), Vector2.Right, new Vector2(1, -1).Normalized(),
        Vector2.Up, new Vector2(-1, -1).Normalized(), Vector2.Left, new Vector2(-1, 1).Normalized(),
    };
    private static readonly string[] DirNames = { "baixo", "baixo-dir.", "direita", "cima-dir.", "cima", "cima-esq.", "esquerda", "baixo-esq." };

    /// <inheritdoc />
    public override void _Ready()
    {
        RenderingServer.SetDefaultClearColor(new Color("#3d4a33"));
        _cam = new Camera2D { Position = new Vector2(320, 180), Zoom = new Vector2(1, 1) };
        AddChild(_cam);
        _cam.MakeCurrent();

        float y = Protagonist();
        y = Prologue(y);
        y = Village(y + 30);
        y = Guardians(y + 30);
        y = SmallFauna(y + 30);
        y = BigFauna(y + 30);
        y = Caves(y + 30);
        Items(y + 30);

        var layer = new CanvasLayer { Layer = 10 };
        AddChild(layer);
        _hud = new Label { Position = new Vector2(6, 344), ZIndex = 50 };
        Style(_hud, 8);
        layer.AddChild(_hud);
        ShowSection(0);
        GD.Print("Vitrine aberta.");
        // --shot=arquivo.png: saves one picture of the showcase and quits (checks)
        foreach (var a in OS.GetCmdlineUserArgs())
            if (a.StartsWith("--shot=")) _ = Shot(a["--shot=".Length..]);
    }

    // ------------------------------------------------------------------ sections

    private float Protagonist()
    {
        var scene = GD.Load<PackedScene>("res://src/Player/Player.tscn");
        Section(0, "1 · PROTAGONISTA — as 8 direções, com espada");
        for (int i = 0; i < 8; i++)
        {
            var p = Figure(scene, new Vector2(40 + i * 72, 78));
            p.Face(Dirs[i]);
            Label(new Vector2(16 + i * 72, 84), DirNames[i], 8);
        }
        Label(new Vector2(10, 100), "faca · mãos vazias · ajoelhado · deitado", 9);
        var knife = Figure(scene, new Vector2(40, 160)); knife.Equipped = Player.Weapon.Knife;
        var empty = Figure(scene, new Vector2(112, 160)); empty.Equipped = Player.Weapon.None;
        var kneel = Figure(scene, new Vector2(184, 160)); kneel.Lying = 0.5f;
        var lying = Figure(scene, new Vector2(270, 160)); lying.Lying = 1f;

        Label(new Vector2(330, 100), "Você controla este: andar, corte, passo, Ki (R volta)", 9);
        _live = scene.Instantiate<Player>();
        _live.GetNode<Camera2D>("Camera").Enabled = false;
        _live.Position = _liveHome; _live.CollisionMask = 0;
        AddChild(_live);
        Label(new Vector2(330, 112), "roupas, chapéus e armas peça por peça: Painel → Inspeção", 8);
        return 182;
    }

    private float Prologue(float y)
    {
        Section(y, "2 · PRÓLOGO — Discípulo · Sênior · Estátua: parado, andando, guarda, aviso, golpe, atordoado, ataque, caído");
        AddChild(new FighterRow { Position = new Vector2(0, y - 182) });
        return y + 3 * 58 + 50;
    }

    private float Village(float y)
    {
        y = Section(y, "3 · CAIS DA LANTERNA — os moradores · desenho: LumiArt, TomeArt e BrasaArt");
        var cells = new List<(string, Node2D)>
        {
            ("Tia Lumi", Paint((c, _) => LumiArt.Lumi(c, 0, 0, false))),
            ("Tia Lumi\ncom a balança", Paint((c, _) => LumiArt.Lumi(c, 0, 0, true))),
            ("Pescador Tomé\nsentado, com a vara", Paint((c, _) => TomeArt.Tome(c, 0, 0, true, new Vector2(26, -26)))),
            ("Pescador Tomé\nem pé", Paint((c, _) => TomeArt.Tome(c, 0, 0, false, null))),
            ("Mestre Brasa\nmartelando", Paint((c, t) => BrasaArt.Brasa(c, 0, 0, false, Mathf.PosMod(t, 1.2f) < 0.6f))),
            ("Mestre Brasa\nna forja à noite", Paint((c, _) => BrasaArt.Brasa(c, 0, 0, true, false))),
        };
        return Grid(y, cells, 96, 46);
    }

    private float Guardians(float y)
    {
        y = Section(y, "4 · GUARDIÕES DAS MASMORRAS — desenho: src/Elements/Masmorra/ (SentinelaArt, VigiaArt)");
        string[] sentinel = { "estátua", "despertando", "andando", "aviso", "golpe", "abertura", "caída" };
        var cells = new List<(string, Node2D)>();
        for (int f = 0; f < sentinel.Length; f++)
        {
            int fase = f;
            cells.Add(($"Estátua da Mestra\n{sentinel[f]}", Paint((c, t) => SentinelaArt.Draw(c, new SentinelaPose { Fase = fase, Progresso = Mathf.PosMod(t, 1), Face = Mathf.Pi / 2, T = t, Passo = t * 2.5f }))));
        }
        y = Grid(y, cells, 84, 52);
        string[] watcher = { "aceso", "aviso", "golpe", "abertura", "apagado", "caído", "despertando" };
        foreach (var (tipo, name, glow) in new[] { (0, "Vigia do Sol", new Color("#ffcf6a")), (1, "Vigia da Lua", new Color("#8fc6ff")) })
        {
            cells = new List<(string, Node2D)>();
            for (int f = 0; f < watcher.Length; f++)
            {
                int fase = f;
                cells.Add(($"{name}\n{watcher[f]}", Paint((c, t) => VigiaArt.Draw(c, new VigiaPose { Tipo = tipo, Fase = fase, Progresso = Mathf.PosMod(t, 1), Face = Mathf.Pi / 2, T = t, Passo = t * 2.5f, Brilho = glow }))));
            }
            y = Grid(y, cells, 84, 46);
        }
        return y;
    }

    private float SmallFauna(float y)
    {
        y = Section(y, "5 · FAUNA DA PLANÍCIE — desenho: src/Elements/Fauna/ · números: assets/data/plains/plains_<animal>.json");
        // the rabbit and the boar with every drawing variant (any class derived from them, like the Atlas ones), and the rare ones
        var kinds = typeof(Rabbit).Assembly.GetTypes()
            .Where(t => !t.IsAbstract && (typeof(Rabbit).IsAssignableFrom(t) || typeof(Boar).IsAssignableFrom(t)) && t.GetConstructor(Type.EmptyTypes) != null)
            .OrderBy(t => typeof(Boar).IsAssignableFrom(t) ? 1 : 0).ThenBy(t => t == typeof(Rabbit) || t == typeof(Boar) ? 0 : 1).ThenBy(t => t.Name).ToList();
        var cells = new List<(string, Node2D)>();
        foreach (var k in kinds)
        {
            var n = (Node2D)Activator.CreateInstance(k)!;
            cells.Add((AnimalName(k.Name), Frozen(n)));
        }
        cells.Add(("Coelho Lunar\n(raro)", Frozen(new Rabbit { Lunar = true })));
        cells.Add(("Javali Casca-de-Ferro\n(raro)", Frozen(new Boar { IronHide = true })));
        y = Grid(y, cells, 80, 38);

        cells = new List<(string, Node2D)>();
        foreach (var k in typeof(LoboDoAtlas).Assembly.GetTypes().Where(t => !t.IsAbstract && typeof(LoboDoAtlas).IsAssignableFrom(t)).OrderBy(t => t.Name))
        {
            var w = (LoboDoAtlas)Activator.CreateInstance(k)!;
            w.Pose = (LoboDoAtlas.PoseLobo)(cells.Count % 5);
            cells.Add(($"{AnimalName(k.Name)}\n({w.Pose})", w));
        }
        y = Grid(y, cells, 90, 34);

        // the fox (red and silver) in every phase
        foreach (var silver in new[] { false, true })
        {
            cells = new List<(string, Node2D)>();
            foreach (var f in Enum.GetValues<RaposaFase>())
                cells.Add(($"{(silver ? "Raposa Prateada" : "Raposa Ruiva")}\n{f.ToString().ToLowerInvariant()}",
                    Paint((c, t) => RaposaArt.Draw(c, new RaposaPose { Fase = f, Lado = 1, T = t, Orelhas = f == RaposaFase.Escutando ? -1 : 0, Prateada = silver, Forma = FoxSettings.Current.Shape.ToForma() }))));
            y = Grid(y, cells, 70, 42);
        }
        // the duck (common and Pato-de-Jade)
        foreach (var jade in new[] { false, true })
        {
            cells = new List<(string, Node2D)>();
            foreach (var f in Enum.GetValues<PatoFase>().Where(f => f != PatoFase.Submerso))
            {
                float sink = f is PatoFase.Nadando or PatoFase.Mergulho ? DuckSettings.Current.DeepSinkPx : 0;
                cells.Add(($"{(jade ? "Pato-de-Jade" : "Pato")}\n{f.ToString().ToLowerInvariant()}",
                    Paint((c, t) => PatoArt.Draw(c, new PatoPose { Fase = f, Lado = 1, T = t, Afunda = sink, Altura = f == PatoFase.Voando ? 14 : 0, Esteira = f == PatoFase.Nadando, Jade = jade }))));
            }
            y = Grid(y, cells, 76, 58);
        }
        // the pheasant (common and Cauda-de-Fogo)
        var fases = new[] { FaisaoFase.Bicando, FaisaoFase.Andando, FaisaoFase.Sentinela, FaisaoFase.Correndo, FaisaoFase.Decolando, FaisaoFase.Voando };
        foreach (var fire in new[] { false, true })
        {
            cells = new List<(string, Node2D)>();
            foreach (var f in fases)
                cells.Add(($"{(fire ? "Cauda-de-Fogo" : "Faisão")}\n{f.ToString().ToLowerInvariant()}",
                    new PlainsGame.StillPheasant { Pose = new FaisaoPose { Fase = f, Lado = 1, Altura = f == FaisaoFase.Voando ? 14 : f == FaisaoFase.Decolando ? 5 : 0, CaudaDeFogo = fire } }));
            y = Grid(y, cells, 76, 58);
        }
        // the viper (common and Jade) and the turtle (common and Musgo-Antigo)
        var vfases = new[] { ViboraFase.Aquecendo, ViboraFase.Alerta, ViboraFase.Enrolada, ViboraFase.Bote, ViboraFase.Voltando };
        foreach (var jade in new[] { false, true })
        {
            cells = new List<(string, Node2D)>();
            foreach (var f in vfases)
                cells.Add(($"{(jade ? "Víbora Jade" : "Víbora")}\n{f.ToString().ToLowerInvariant()}",
                    new PlainsGame.StillCreek { Viper = new ViboraPose { Fase = f, Lado = 1, Bote = 1, T = 0.1f, Jade = jade, Curva = ViperSettings.Current.Curve.ToCurva() }, Grass = f == ViboraFase.Alerta }));
            y = Grid(y, cells, 70, 30);
        }
        var tfases = new[] { TartarugaFase.Andando, TartarugaFase.Parada, TartarugaFase.Recolhida, TartarugaFase.Espiando };
        foreach (var moss in new[] { false, true })
        {
            cells = new List<(string, Node2D)>();
            foreach (var f in tfases)
                cells.Add(($"{(moss ? "Musgo-Antigo" : "Tartaruga")}\n{f.ToString().ToLowerInvariant()}",
                    new PlainsGame.StillCreek { Turtle = new TartarugaPose { Fase = f, Lado = 1, Pescoco = 0.5f, MusgoAntigo = moss, Casco = TurtleSettings.Current.Shell.ToCasco() } }));
            y = Grid(y, cells, 70, 30);
        }
        // the Gafanhoto-Lâmina and the Louva-a-Deus Jade
        var gfases = new (GafanhotoFase F, string Name, float Dobra, bool Fixo, float H)[] { (GafanhotoFase.Repouso, "no tufo", 0, false, 0), (GafanhotoFase.Preparando, "dobra as patas", 0.5f, false, 0),
            (GafanhotoFase.Preparando, "ponto fixado", 1, true, 0), (GafanhotoFase.Saltando, "no ar", 1, false, 12), (GafanhotoFase.Pousando, "pousando", 0, false, 0), (GafanhotoFase.Desequilibrado, "errou", 0, false, 0) };
        cells = gfases.Select((g, i) => ($"Gafanhoto\n{g.Name}", (Node2D)new PlainsGame.StillInsect { Hopper = new GafanhotoPose { Fase = g.F, Lado = 1, Dobra = g.Dobra, Fixo = g.Fixo, Altura = g.H, T = 0.1f, Forma = GrasshopperSettings.Current.Shape.ToForma() }, Tuft = i == 0 })).ToList();
        y = Grid(y, cells, 80, 30);
        var lfases = new (LouvaFase F, string Name, float G)[] { (LouvaFase.Guarda, "guarda alta", 0), (LouvaFase.Golpe1, "1º golpe", 1), (LouvaFase.Pausa, "pausa", 0), (LouvaFase.Golpe2, "2º golpe", 1), (LouvaFase.Aberta, "abertura", 0) };
        cells = lfases.Select(l => ($"Louva-a-Deus Jade\n{l.Name}", (Node2D)new PlainsGame.StillInsect { Mantis = new LouvaPose { Fase = l.F, Lado = 1, Golpe = l.G, Forma = GrasshopperSettings.Current.MantisShape.ToForma() } })).ToList();
        return Grid(y, cells, 90, 36);
    }

    private float BigFauna(float y)
    {
        y = Section(y, "6 · CERVOS, LOBOS E FALCÕES — as formas em plains_cervo.json, plains_lobo.json, plains_falcao.json (redesenham ao salvar)");
        var deerLooks = new (CervoPapel P, bool Cristal, string Name)[] { (CervoPapel.Femea, false, "Fêmea"), (CervoPapel.Filhote, false, "Filhote"), (CervoPapel.Macho, false, "Macho"), (CervoPapel.Macho, true, "Cervo de Cristal"), (CervoPapel.Femea, true, "Fêmea de Cristal") };
        var deerPoses = new (CervoFase F, string Name)[] { (CervoFase.Pastando, "pasta"), (CervoFase.Alerta, "alerta"), (CervoFase.Correndo, "foge"), (CervoFase.Firme, "defesa"), (CervoFase.Aviso, "aviso"), (CervoFase.Investida, "investida"), (CervoFase.Deitado, "deitado") };
        foreach (var look in deerLooks)
        {
            var cells = deerPoses.Where(p => look.P == CervoPapel.Macho || p.F is not (CervoFase.Firme or CervoFase.Aviso or CervoFase.Investida))
                .Select(p => ($"{look.Name}\n{p.Name}", (Node2D)new PlainsGame.StillDeer { Pose = new CervoPose { Fase = p.F, Papel = look.P, Cristal = look.Cristal, Entardecer = look.Cristal && (p.F == CervoFase.Firme || p.F == CervoFase.Alerta), Lado = 1 } })).ToList();
            y = Grid(y, cells, 86, 74);
        }
        var wolfLooks = new (LoboPapel P, LoboPelagem C, bool Rare, string Name)[] { (LoboPapel.Comum, LoboPelagem.Negro, false, "Lobo Negro"), (LoboPapel.Comum, LoboPelagem.Cinza, false, "Lobo Cinzento"), (LoboPapel.Alfa, LoboPelagem.Negro, false, "Lobo Alfa"), (LoboPapel.Alfa, LoboPelagem.Negro, true, "Alfa Carmesim") };
        var wolfPoses = new (LoboFase F, string Name)[] { (LoboFase.Alerta, "alerta"), (LoboFase.Deitado, "descanso"), (LoboFase.Farejando, "fareja"), (LoboFase.Uivando, "uivo"), (LoboFase.Cercando, "cerco"), (LoboFase.Agachado, "! aviso"), (LoboFase.Bote, "bote"), (LoboFase.Recuando, "recuo") };
        foreach (var look in wolfLooks)
        {
            var cells = wolfPoses.Select(p => ($"{look.Name}\n{p.Name}", (Node2D)new PlainsGame.StillWolf { Pose = new LoboPose { Fase = p.F, Papel = look.P, Pelagem = look.C, Carmesim = look.Rare, Lado = 1, Progresso = 0.4f } })).ToList();
            y = Grid(y, cells, 86, 48);
        }
        var crias = new List<(string, Node2D)>();
        foreach (var fase in new[] { LoboFase.Deitado, LoboFase.Correndo, LoboFase.Andando })
            crias.Add(("Filhote\n" + fase, new PlainsGame.StillWolf { Pose = new LoboPose { Papel = LoboPapel.Filhote, Fase = fase, Lado = 1 } }));
        y = Grid(y, crias, 86, 32);
        var hawkPoses = new (FalcaoFase F, float H, string Name)[] { (FalcaoFase.Planando, 40, "voo circular"), (FalcaoFase.Guinchando, 40, "guincho (!)"), (FalcaoFase.Mergulho, 20, "mergulho"), (FalcaoFase.Pousado, 0, "no chão"), (FalcaoFase.Subindo, 14, "subindo") };
        foreach (var (rare, name) in new[] { (false, "Falcão-de-Vento"), (true, "Asas-de-Nuvem") })
        {
            var cells = hawkPoses.Select(p => ($"{name}\n{p.Name}", (Node2D)new PlainsGame.StillHawk { Pose = new FalcaoPose { Fase = p.F, Altura = p.H, AsasDeNuvem = rare, Lado = 1, Progresso = 0.5f } })).ToList();
            y = Grid(y, cells, 100, 102);
        }
        return y;
    }

    private float Caves(float y)
    {
        y = Section(y, "7 · CAVERNAS — desenho: src/Elements/Fauna/<Bicho>Art.cs (CaveFaunaArts) · números: os dados das cavernas");
        string[] names = { "repouso", "percebe", "aviso", "ataque", "abertura" };
        foreach (var id in CaveFaunaArts.Ids)
        {
            var art = CaveFaunaArts.Get(id);
            var cells = new List<(string, Node2D)>();
            for (int f = 0; f < names.Length; f++)
            {
                var fase = (CaveFase)f;
                float alt = id == "morcego" ? MorcegoArt.Teto : 0;
                cells.Add(($"{AnimalName(id)}\n{names[f]}", Paint((c, t) => art.Draw(c, new CaveFaunaPose { Fase = fase, Lado = 1, T = t, Progresso = Mathf.PosMod(t, 1), Altura = alt }))));
            }
            y = Grid(y, cells, 84, id == "morcego" ? 40 : 34);
        }
        return y;
    }

    private void Items(float y)
    {
        y = Section(y, "8 · ITENS — dados: assets/data/plains/plains_items.json e assets/data/equipamento/ · ícones: src/Game/ItemIcons.cs, src/Elements/Itens/");
        ItemCatalog catalog;
        try { catalog = ItemCatalog.Load(); }
        catch (Exception e) { Label(new Vector2(10, y), "Catálogo de itens não carregou: " + e.Message, 8); return; }
        foreach (var tab in BagRules.Tabs.Where(t => t.Id is not ("tudo" or "fabricacao")))
        {
            var items = catalog.Items.Values.Where(d => !d.Base && BagRules.InTab(d, tab.Id)).OrderBy(d => d.Id, StringComparer.Ordinal).ToList();
            if (items.Count == 0) continue;
            Label(new Vector2(10, y), $"{tab.Name} ({items.Count})", 9, "#a6f2e2");
            y += 14;
            var cells = items.Select(d => (PlainsGame.TwoLines(d.Name), (Node2D)Paint((c, _) => ItemIcons.Draw(c, d.Id, new Vector2(0, -10), 2), live: false))).ToList();
            y = Grid(y, cells, 70, 22);
        }
    }

    // ------------------------------------------------------------------ layout helpers

    // a section's title; PgDn/PgUp jump between them
    private float Section(float y, string title)
    {
        _sections.Add((title, y));
        Label(new Vector2(10, y + 6), title, 10, "#ffd166");
        return y + 24;
    }

    /// <summary>Lays <paramref name="cells"/> out in rows across the showcase: each drawing's feet at the row's baseline
    /// (<paramref name="above"/> px under the row's top), its name under it. Returns the y below the last row.</summary>
    private float Grid(float y, IReadOnlyList<(string Name, Node2D Node)> cells, float step, float above)
    {
        if (cells.Count == 0) return y;
        int perRow = Mathf.Max(1, (int)((Width - 20) / step));
        float rowH = above + 30;
        for (int i = 0; i < cells.Count; i++)
        {
            var at = new Vector2(10 + step / 2 + i % perRow * step, y + above + i / perRow * rowH);
            var (name, node) = cells[i];
            node.Position = at;
            AddChild(node);
            Caption(at + new Vector2(0, 4), name, step);
        }
        return y + Mathf.Ceil(cells.Count / (float)perRow) * rowH + 6;
    }

    // a creature node drawn but frozen (it neither moves nor attacks)
    private static Node2D Frozen(Node2D n) { n.ProcessMode = ProcessModeEnum.Disabled; return n; }

    private static Still Paint(Action<CanvasItem, float> paint, bool live = true) => new() { Painter = paint, Live = live };

    /// <summary>A class or id in words: <c>CoelhoMeiaLuaArt</c> → "Coelho Meia Lua", <c>lobo_caverna</c> → "Lobo caverna".</summary>
    private static string AnimalName(string cls) => cls switch
    {
        "Rabbit" => "Coelho de Campo", "Boar" => "Javali da Mata",
        _ when cls.Contains('_') || char.IsLower(cls[0]) => char.ToUpper(cls[0]) + cls[1..].Replace('_', ' '),
        _ => PlainsGame.TwoLines(string.Concat((cls.EndsWith("Art") ? cls[..^3] : cls).Select((c, i) => i > 0 && char.IsUpper(c) ? " " + c : c.ToString()))),
    };

    private void ShowSection(int i)
    {
        if (_sections.Count == 0) return;
        _section = Mathf.PosMod(i, _sections.Count);
        _cam.Zoom = Vector2.One;
        _cam.Position = new Vector2(320, _sections[_section].Y + 180);
        _hud.Text = $"[{_section + 1}/{_sections.Count}] PgDn/PgUp: seção · Home: topo · roda: zoom · botão direito: arrastar · R: volta o boneco · Esc: sair";
    }

    private async System.Threading.Tasks.Task Shot(string path)
    {
        for (int i = 0; i < 40; i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
        GetViewport().GetTexture().GetImage().SavePng(path);
        GetTree().Quit();
    }

    private Player Figure(PackedScene scene, Vector2 at)
    {
        var p = scene.Instantiate<Player>();
        p.GetNode<Camera2D>("Camera").Enabled = false;
        p.Position = at; p.InputLocked = true; p.CollisionLayer = 0; p.CollisionMask = 0;
        AddChild(p);
        return p;
    }

    private void Label(Vector2 at, string text, int size, string color = "#ece5d0")
    {
        var l = new Label { Text = text, Position = at, ZIndex = 50 };
        Style(l, size, color);
        AddChild(l);
    }

    // a name centred under a drawing
    private void Caption(Vector2 at, string text, float width)
    {
        var l = new Label { Text = text, Position = new Vector2(at.X - width / 2, at.Y), Size = new Vector2(width, 0), HorizontalAlignment = HorizontalAlignment.Center, ZIndex = 50 };
        Style(l, 7);
        AddChild(l);
    }

    private static void Style(Label l, int size, string color = "#ece5d0")
    {
        l.AddThemeFontSizeOverride("font_size", size);
        l.AddThemeColorOverride("font_color", new Color(color));
        l.AddThemeColorOverride("font_outline_color", new Color("#16140f"));
        l.AddThemeConstantOverride("outline_size", 3);
    }

    /// <inheritdoc />
    public override void _UnhandledInput(InputEvent e)
    {
        if (e is InputEventKey { Pressed: true, PhysicalKeycode: Key.Escape }) GetTree().Quit();
        else if (e is InputEventKey { Pressed: true, PhysicalKeycode: Key.R }) { _live.Position = _liveHome; _live.Revive(); }
        else if (e is InputEventKey { Pressed: true, PhysicalKeycode: Key.Pagedown }) ShowSection(_section + 1);
        else if (e is InputEventKey { Pressed: true, PhysicalKeycode: Key.Pageup }) ShowSection(_section - 1);
        else if (e is InputEventKey { Pressed: true, PhysicalKeycode: Key.Home }) ShowSection(0);
        else if (e is InputEventMouseButton mb)
        {
            if (mb.Pressed && mb.ButtonIndex == MouseButton.WheelUp) _cam.Zoom = (_cam.Zoom * 1.25f).Clamp(Vector2.One * 0.25f, Vector2.One * 8);
            else if (mb.Pressed && mb.ButtonIndex == MouseButton.WheelDown) _cam.Zoom = (_cam.Zoom * 0.8f).Clamp(Vector2.One * 0.25f, Vector2.One * 8);
            else if (mb.ButtonIndex is MouseButton.Right or MouseButton.Middle) _drag = mb.Pressed;
        }
        else if (e is InputEventMouseMotion mm && _drag) _cam.Position -= mm.Relative / _cam.Zoom;
    }

    /// <summary>A drawing made by a function of the time (the showcase's villagers, guardians, fox, duck, cave creatures, icons).</summary>
    private partial class Still : Node2D
    {
        /// <summary>Draws the figure at the node's origin, given the seconds since it appeared.</summary>
        public Action<CanvasItem, float>? Painter;
        /// <summary>True to animate (redraw every frame).</summary>
        public bool Live = true;
        private float _t;

        public override void _Process(double delta) { if (!Live) return; _t += (float)delta; QueueRedraw(); }
        public override void _Draw() => Painter?.Invoke(this, _t);
    }

    /// <summary>The prologue's fighters in every pose, drawn with FighterArt (the same code the game uses).</summary>
    private partial class FighterRow : Node2D
    {
        private readonly PixelPainter _paint = new();
        private float _t, _walk;

        public override void _Process(double delta) { _t += (float)delta; _walk += (float)delta * 2.5f; QueueRedraw(); }

        public override void _Draw()
        {
            var looks = new[] { (FighterArt.Disciple, false), (FighterArt.Senior, true), (FighterArt.Statue, false) };
            var poses = new[] { FighterArt.Pose.Idle, FighterArt.Pose.Walk, FighterArt.Pose.Guard, FighterArt.Pose.Windup, FighterArt.Pose.Strike, FighterArt.Pose.Stagger, FighterArt.Pose.Attack };
            for (int r = 0; r < looks.Length; r++)
            {
                var (look, senior) = looks[r];
                float y = 250 + r * 58;
                for (int c = 0; c < poses.Length; c++)
                {
                    var at = new Vector2(40 + c * 70, y);
                    DrawSetTransform(at);
                    DrawRect(new Rect2(-11, -2, 22, 4), new Color(0.03f, 0.04f, 0.03f, 0.38f));
                    FighterArt.Draw(this, _paint, look, Mathf.Pi / 2, poses[c], _t, _walk, poses[c] == FighterArt.Pose.Windup, senior && poses[c] == FighterArt.Pose.Attack, false, senior);
                }
                DrawSetTransform(new Vector2(40 + poses.Length * 70 + 10, y));
                FighterArt.DrawDead(this, _paint, look, senior, false, _t);
            }
            DrawSetTransform(Vector2.Zero);
        }
    }
}
