using System.Collections.Generic;
using System.Linq;
using Godot;
using SpiritOfMurin.Characters;
using SpiritOfMurin.Characters.Visual;
using SpiritOfMurin.Characters.Visual.Roupas;
using SpiritOfMurin.Combat;
using SpiritOfMurin.Creatures;
using SpiritOfMurin.Elements;
using SpiritOfMurin.Items;
using SpiritOfMurin.Save;
using SpiritOfMurin.Vale;

namespace SpiritOfMurin.Plains;

/// <summary>
/// The test map (pedido do criador, 2026-11-28): the Planície with a fenced-off square of clean grass west of the clearing,
/// where everything of the game stands side by side with its name, to see manual edits at once. It opens from the title
/// ("Galeria de elementos", or the panel's button of that name: --galeria). The panel's "Laboratório de testes" and
/// --mapa-testes open the empty laboratory. Both use a fresh journey
/// (<see cref="TestMapSave"/>, never the creator's journey).
/// <list type="bullet">
/// <item><b>Itens:</b> every item of the catalogue on the ground, in rows by the bag's tab (E picks it up); all of them in the bag too;</item>
/// <item><b>Elementos:</b> every element file of <c>assets/data/elements</c> — also the ones marked <c>"so_teste": true</c>,
/// which the world never places — standing whole, half worked and used up;</item>
/// <item><b>Artes sem dados:</b> every element drawing (<c>&lt;Nome&gt;Art</c>) that no file uses yet, drawn with no data;</item>
/// <item><b>Animais:</b> a rabbit and a boar standing still; <b>Personagem:</b> the swordsman in each look.</item>
/// </list>
/// Everything comes from the files and classes themselves: a new item, element file or drawing appears here with no list
/// to update. The square's place and spacing are the constants below.
/// </summary>
public partial class PlainsGame
{
    /// <summary>The test map's own journey file.</summary>
    public const string TestMapSave = "user://teste_mapa.json";

    /// <summary>The test map's seed (the creator's reference seed).</summary>
    public const int TestMapSeed = 20261126;

    /// <summary>True when the Planície was opened as the test map.</summary>
    public bool TestMap { get; set; }
    public bool Gallery { get; set; }
    private bool Laboratory => TestMap && !Gallery;
    private FeatureKind? Exercise { get; set; }
    private MenuButton? _labMenu;

    private void SetupLabMenu()
    {
        var choices = new (string Name, FeatureKind? Feature)[]
        {
            ("Limpar laboratório", null), ("Pinheiro", FeatureKind.Pine), ("Rocha", FeatureKind.Boulder),
            ("Javali", FeatureKind.Boar), ("Manada de cervos", FeatureKind.DeerHerd),
            ("Alcateia", FeatureKind.WolfPack), ("Falcão", FeatureKind.Hawk),
        };
        _labMenu = new MenuButton { Text = "Cenário de teste ▾", AnchorLeft = 0.5f, AnchorRight = 0.5f,
            OffsetLeft = -68, OffsetRight = 68, OffsetTop = 4 };
        Hud.AddChild(_labMenu);
        var popup = _labMenu.GetPopup();
        for (int i = 0; i < choices.Length; i++) popup.AddItem(choices[i].Name, i);
        popup.AddItem("Travessias dos passos", choices.Length); // atelier 04: the crossings' demonstration
        popup.AddItem("Peças raras + pinheiro", choices.Length + 1); // T18c: the rare pieces at each rarity, a pine in front
        popup.IdPressed += id => Callable.From(() =>
        {
            var next = GD.Load<PackedScene>("res://src/Plains/Plains.tscn").Instantiate<PlainsGame>();
            next.TestMap = true;
            next.Exercise = id < choices.Length ? choices[(int)id].Feature : null;
            next.DemoCrossings = id == choices.Length;
            next.DemoRare = id == choices.Length + 1;
            if (next.DemoRare) next.Exercise = FeatureKind.Pine;
            var result = GetTree().ChangeSceneToNode(next);
            if (result != Error.Ok) { next.Free(); Hud.Toast("Falha ao trocar de cenário."); }
        }).CallDeferred();
    }

    private MenuButton? _modelMenu;

    /// <summary>
    /// The swordsman's ten models of the character board (pedido do criador, 2026-12-12), tried in the empty laboratory: a button at the top, under "Cenário de teste", with the ten
    /// models numbered (<see cref="HeroiModelos"/>), and an item to switch the characters' style (F4). Picking a model shows it at once, in the "Código" style (it turns that style on
    /// when the style was "Atual"; F4 goes back). The choice lives only while a laboratory is open: the prologue and the campaign keep model 01.
    /// </summary>
    private void SetupModelMenu()
    {
        // the models and the style are temporary while this laboratory is on screen (nothing written to the preferences); any way out of it (menu, scene change) turns them off
        bool emCena = true;
        TreeExiting += () => emCena = false;
        System.Func<bool> aberto = () => emCena;
        HeroiModelos.EntrarLaboratorio(aberto);
        EstiloPersonagens.EntrarTemporario(aberto);
        _modelMenu = new MenuButton { AnchorLeft = 0.5f, AnchorRight = 0.5f, OffsetLeft = -170, OffsetRight = 170, OffsetTop = 38, OffsetBottom = 70, Modulate = new Color(1f, 0.92f, 0.55f) };
        _modelMenu.AddThemeFontSizeOverride("font_size", 15);
        Hud.AddChild(_modelMenu);
        var popup = _modelMenu.GetPopup();
        const int StyleItem = 100;
        // the ten items and the style item are built once; a click or a reopen only updates the ticks and texts in place (the popup is never rebuilt while it handles its own click)
        for (int n = 1; n <= HeroiModelos.Total; n++) popup.AddRadioCheckItem(HeroiModelos.Rotulo(n), n);
        popup.AddSeparator();
        popup.AddItem("", StyleItem);
        void Fill()
        {
            for (int n = 1; n <= HeroiModelos.Total; n++) popup.SetItemChecked(popup.GetItemIndex(n), n == HeroiModelos.Atual);
            popup.SetItemText(popup.GetItemIndex(StyleItem), $"Estilo dos personagens: {EstiloPersonagens.Nome} (F4 troca)");
            _modelMenu.Text = $"Modelo do protagonista: {HeroiModelos.Rotulo(HeroiModelos.Atual)} ▾";
        }
        Fill();
        _modelMenu.AboutToPopup += Fill; // F4 may have changed the style since the last time it was open
        popup.IdPressed += id =>
        {
            if (id == StyleItem) EstiloPersonagens.Codigo = !EstiloPersonagens.Codigo;
            else
            {
                int n = (int)id;
                if (!EstiloPersonagens.Codigo) EstiloPersonagens.Codigo = true; // a model only exists in the "Código" style
                HeroiModelos.Escolher(n);
                Hud.Toast($"Modelo {HeroiModelos.Rotulo(n)}: {HeroiModelos.Descricao(n)}");
            }
            Fill();
        };
        Hud.Toast("Laboratório: o botão \"Modelo do protagonista\" (no topo) troca entre os 10 modelos; F4 liga ou desliga o estilo Código.");
    }

    /// <summary>How many of each kind the test map puts in the bag: pieces and tools, things to use, materials.</summary>
    private const int MapPieces = 1, MapUsables = 5, MapMaterials = 10, MapCoins = 100;

    /// <summary>The fenced-off square, in tiles: west and north corner, width and height (west of the clearing, away from the creek).</summary>
    private static readonly Rect2I TestArea = new(-48, -14, 39, 196); // T08e–T08i: taller, for the deer, the wolves, the hawk and the rare ones

    /// <summary>Spacing (px): items in a row, element columns (whole, half, used up), element rows, the gap between sections.</summary>
    private const float ItemStep = 82, ElementCol = 70, ElementRow = 160, SectionGap = 80;
    private const int ItemsPerRow = 12, ElementsPerRow = 4;

    private Vector2 TestAreaPixel(float tx, float ty) => new(tx * Gen.Settings.TileSize, ty * Gen.Settings.TileSize);

    // before the first chunk: the square becomes plain grass with nothing on it (tiles the generator already fixed are left alone)
    private void StampTestArea()
    {
        for (int ty = TestArea.Position.Y; ty < TestArea.End.Y; ty++)
            for (int tx = TestArea.Position.X; tx < TestArea.End.X; tx++)
                if (!Gen.IsForced(new Vector2I(tx, ty))) Gen.AddStamp(new Vector2I(tx, ty), TileKind.Grass);
        Gen.PinLake(TestLakeCentre, 7); // T09: a lake just west of the square (water, rim, inlets, reeds, fish)
    }

    /// <summary>T09: the test map's lake centre, in tiles: west of the square, beside the deer's section.</summary>
    public static readonly Vector2 TestLakeCentre = new(-70, 30);

    /// <summary>A pheasant frozen in a pose (the test map's showcase; the flocks in the world move on their own).</summary>
    public sealed partial class StillPheasant : Node2D
    {
        /// <summary>The pose shown.</summary>
        public FaisaoPose Pose;
        /// <inheritdoc />
        public override void _Draw() => FaisaoArt.Draw(this, Pose);
    }

    /// <summary>T08b: a viper (with its grass) or a turtle frozen in a pose (the test map's showcase).</summary>
    public sealed partial class StillCreek : Node2D
    {
        /// <summary>The viper's pose, or null.</summary>
        public ViboraPose? Viper;
        /// <summary>The turtle's pose, or null.</summary>
        public TartarugaPose? Turtle;
        /// <summary>True to draw the stirring grass with the viper.</summary>
        public bool Grass;
        /// <inheritdoc />
        public override void _Draw()
        {
            if (Viper is { } v) { ViboraArt.Draw(this, v); if (Grass) ViboraArt.Capim(this, 0.12f, true); }
            if (Turtle is { } t) TartarugaArt.Draw(this, t);
        }
    }

    /// <summary>T08c: a grasshopper (with its tuft when asked) or a mantis frozen in a pose (the test map's showcase).</summary>
    public sealed partial class StillInsect : Node2D
    {
        /// <summary>The grasshopper's pose, or null.</summary>
        public GafanhotoPose? Hopper;
        /// <summary>The mantis's pose, or null.</summary>
        public LouvaPose? Mantis;
        /// <summary>True to draw the grasshopper in its tuft.</summary>
        public bool Tuft;
        /// <inheritdoc />
        public override void _Draw()
        {
            if (Hopper is { } g)
            {
                if (Tuft) GafanhotoArt.Touceira(this, 0, false);
                GafanhotoArt.Draw(this, g);
                if (Tuft) GafanhotoArt.Touceira(this, 0, true);
            }
            if (Mantis is { } m) LouvaDeusArt.Draw(this, m);
        }
    }

    /// <summary>
    /// T08e: a deer frozen in a pose (the test map's showcase of the five looks), animated in place and redrawn from
    /// <c>plains_cervo.json</c> as soon as the file changes — edit the shape (or the colours in <c>FaunaPixel.cs</c>, after a build)
    /// and look here. The Cervo de Cristal's glow breathes so the Ki inside the antlers shows.
    /// </summary>
    public sealed partial class StillDeer : Node2D
    {
        /// <summary>Who and what.</summary>
        public CervoPose Pose;
        /// <summary>Atelier 05: true to keep the pose's instant (its time, warning and progress) instead of animating it.</summary>
        public bool Fixo;
        private float _t, _watch;
        private static ulong _stamp;
        /// <inheritdoc />
        public override void _Process(double delta)
        {
            _t += (float)delta; _watch += (float)delta;
            if (_watch > 0.5f)
            {
                _watch = 0;
                ulong m = Godot.FileAccess.GetModifiedTime(DeerSettings.DefaultPath);
                if (_stamp == 0) _stamp = m;
                else if (m != _stamp) { _stamp = m; DeerSettings.Reload(); }
            }
            QueueRedraw();
        }
        /// <inheritdoc />
        public override void _Draw()
        {
            var p = Pose; p.Forma = DeerSettings.Current.Shape.ToForma(); p.Trava = DeerSettings.Current.WarnTrackFraction;
            if (!Fixo) p.T = _t;
            if (p.Cristal) p.Brilho = p.Entardecer ? 0.6f + 0.4f * Mathf.Sin(_t * 1.2f) : 0.25f;
            if (p.Fase == CervoFase.Alerta && p.Cristal && p.Papel == CervoPapel.Femea && !Fixo)
            {
                // Presentation loop only. Ease back to pasture before the next lift.
                float cycle = Mathf.PosMod(_t, 4);
                p.AlertTime = Mathf.Min(cycle, 4 - cycle);
                p.Entardecer = true;
            }
            if (p.Fase == CervoFase.Aviso && !Fixo) p.Aviso = Mathf.PosMod(_t, 1);
            CervoArt.Draw(this, p);
        }
    }

    /// <summary>
    /// T08f: a wolf frozen in a pose (the test map's showcase), animated in place and redrawn from <c>plains_lobo.json</c> as
    /// soon as the file changes (the colours of <c>LoboArt.cs</c> after a build).
    /// </summary>
    public sealed partial class StillWolf : Node2D
    {
        /// <summary>Who and what.</summary>
        public LoboPose Pose;
        /// <summary>Atelier 05: true to keep the pose's instant (its time, warning and progress) instead of animating it.</summary>
        public bool Fixo;
        private float _t, _watch;
        private static ulong _stamp;
        /// <inheritdoc />
        public override void _Process(double delta)
        {
            _t += (float)delta; _watch += (float)delta;
            if (_watch > 0.5f)
            {
                _watch = 0;
                ulong m = Godot.FileAccess.GetModifiedTime(WolfSettings.DefaultPath);
                if (_stamp == 0) _stamp = m;
                else if (m != _stamp) { _stamp = m; WolfSettings.Reload(); }
            }
            QueueRedraw();
        }
        /// <inheritdoc />
        public override void _Draw()
        {
            var p = Pose; p.Forma = WolfSettings.Current.Shape.ToForma(); p.Trava = WolfSettings.Current.TellTrackFraction; p.Marca = true;
            if (!Fixo)
            {
                p.T = _t;
                p.Aviso = Mathf.PosMod(_t / Mathf.Max(.05f, WolfSettings.Current.TellSeconds), 1);
                if (p.Fase == LoboFase.Uivando) p.Progresso = Mathf.PosMod(_t / Mathf.Max(.05f, WolfSettings.Current.HowlSeconds), 1);
            }
            LoboArt.Draw(this, p);
        }
    }

    /// <summary>
    /// T08g: a hawk frozen in a pose with its shadow (the test map's showcase), animated in place and redrawn from
    /// <c>plains_falcao.json</c> as soon as the file changes (the colours of <c>FalcaoArt.cs</c> after a build).
    /// </summary>
    public sealed partial class StillHawk : Node2D
    {
        /// <summary>Who and what (the height too).</summary>
        public FalcaoPose Pose;
        /// <summary>Atelier 05: true to keep the pose's instant (its time, warning, progress and seconds on the ground).</summary>
        public bool Fixo;
        private float _t, _watch;
        private static ulong _stamp;
        /// <inheritdoc />
        public override void _Process(double delta)
        {
            _t += (float)delta; _watch += (float)delta;
            if (_watch > 0.5f)
            {
                _watch = 0;
                ulong m = Godot.FileAccess.GetModifiedTime(HawkSettings.DefaultPath);
                if (_stamp == 0) _stamp = m;
                else if (m != _stamp) { _stamp = m; HawkSettings.Reload(); }
            }
            QueueRedraw();
        }
        /// <inheritdoc />
        public override void _Draw()
        {
            var p = Pose; p.Forma = HawkSettings.Current.Shape.ToForma(); p.Teto = HawkSettings.Current.Altitude; p.Marca = true;
            if (!Fixo) { p.T = _t; p.Aviso = Mathf.PosMod(_t, 1); if (p.Fase == FalcaoFase.Pousado) p.NaFase = Mathf.PosMod(_t, 1.6f); }
            FalcaoArt.Draw(this, p);
        }
    }

    /// <summary>T08d: a burrow's mound and hole on the ground (the test map's fox encounter; the world draws its own in the ground).</summary>
    public sealed partial class StillBurrow : Node2D
    {
        private static readonly Color Mound = new("#6b5a3e"), Hole = new("#16140f");
        /// <inheritdoc />
        public override void _Draw()
        {
            DrawRect(new Rect2(-9, -5, 18, 7), Mound); DrawRect(new Rect2(-7, -7, 14, 3), Mound);
            DrawRect(new Rect2(-5, -4, 10, 5), Hole); DrawRect(new Rect2(-3, -5, 6, 1), Hole);
        }
    }

    private Node2D LabelAt(string text, Vector2 at, float width = 90)
    {
        var holder = new Node2D { Position = at, ZIndex = 20 };
        holder.AddChild(Tag(text, Vector2.Zero, 6, width));
        return holder;
    }

    /// <summary>
    /// Atelier 05: a grid of still poses spaced by what it holds — each column as wide as its widest drawing (the art's own
    /// <c>Caixa</c>, outline included) or its name in the label's font, whichever is wider; each row as tall as its tallest
    /// drawing plus the names under it. So no drawing or name overlaps its neighbour whatever the shape in the JSON.
    /// <paramref name="box"/> gives a cell's box (null: the cell is left empty), <paramref name="make"/> the node for it,
    /// <paramref name="label"/> its name (null: none). Returns the grid's height.
    /// </summary>
    private float PoseGrid(Vector2 origin, int rows, int cols, System.Func<int, int, Rect2?> box, System.Func<int, int, Node2D> make, System.Func<int, int, string?> label)
    {
        const float Gap = 12;
        var font = ThemeDB.FallbackFont;
        int px = Game.UiFont.Px(6);
        float TextW(string t) => t.Split('\n').Max(l => font.GetStringSize(l, HorizontalAlignment.Left, -1, px).X) + 6;
        var colW = new float[cols];
        float up = 0, down = 8; int lines = 1;
        for (int c = 0; c < cols; c++)
            for (int r = 0; r < rows; r++)
            {
                if (box(r, c) is { } b) { colW[c] = Mathf.Max(colW[c], b.Size.X); up = Mathf.Max(up, -b.Position.Y); down = Mathf.Max(down, b.End.Y + 4); }
                if (label(r, c) is { } t) { colW[c] = Mathf.Max(colW[c], TextW(t)); lines = Mathf.Max(lines, t.Split('\n').Length); }
            }
        float rowH = up + down + lines * (px + 2) + Gap;
        float x = origin.X;
        for (int c = 0; c < cols; c++)
        {
            float w = colW[c] + Gap, cx = x + w / 2;
            for (int r = 0; r < rows; r++)
            {
                if (box(r, c) is not { } b) continue;
                float y = origin.Y + up + r * rowH;
                var n = make(r, c);
                n.Position = new Vector2(Mathf.Round(cx - (b.Position.X + b.Size.X / 2)), y);
                World.Objects.AddChild(n);
                if (label(r, c) is { } t) World.Objects.AddChild(LabelAt(t, new Vector2(cx, y + down - 6), w));
            }
            x += w;
        }
        return rows * rowH;
    }

    /// <summary>A class name in words: <c>CoelhoMeiaLuaArt</c> → "Coelho Meia Lua"; the base classes keep the game's names.</summary>
    private static string AnimalName(string cls) => cls switch
    {
        "Rabbit" => "Coelho de Campo", "Boar" => "Javali da Mata",
        _ => string.Concat((cls.EndsWith("Art") ? cls[..^3] : cls).Select((c, i) => i > 0 && char.IsUpper(c) ? " " + c : c.ToString())),
    };

    /// <summary>A name split at the space nearest its middle, so two neighbours do not overlap.</summary>
    public static string TwoLines(string name)
    {
        int mid = name.Length / 2, best = -1;
        for (int i = 0; i < name.Length; i++) if (name[i] == ' ' && (best < 0 || System.Math.Abs(i - mid) < System.Math.Abs(best - mid))) best = i;
        return best < 0 ? name : name[..best] + "\n" + name[(best + 1)..];
    }

    /// <summary>A name drawn centred under (or over) a point of the showcase, with the dark outline the HUD uses.</summary>
    public sealed partial class MapLabel : Node2D
    {
        /// <summary>The text (one or more lines).</summary>
        public string Text = "";
        /// <summary>Font size (px) and colour.</summary>
        public int Size = 6;
        public float Width = 60;
        /// <summary>The text colour.</summary>
        public Color Ink = new("#ece5d0");

        /// <inheritdoc />
        public override void _Draw()
        {
            var font = ThemeDB.FallbackFont;
            int px = SpiritOfMurin.Game.UiFont.Px(Size);
            var lines = new List<string>();
            foreach (string paragraph in Text.Split('\n'))
            {
                string line = "";
                foreach (string word in paragraph.Split(' '))
                {
                    string next = line.Length == 0 ? word : line + " " + word;
                    if (line.Length > 0 && font.GetStringSize(next, fontSize: px).X > Width - 4)
                    {
                        lines.Add(line);
                        line = word;
                    }
                    else line = next;
                }
                lines.Add(line);
            }
            for (int i = 0; i < lines.Count; i++)
            {
                float w = font.GetStringSize(lines[i], HorizontalAlignment.Left, -1, SpiritOfMurin.Game.UiFont.Px(Size)).X;
                var at = new Vector2(-w / 2, (i + 1) * (px + 2));
                DrawStringOutline(font, at, lines[i], HorizontalAlignment.Left, -1, SpiritOfMurin.Game.UiFont.Px(Size), 3, new Color("#16140f"));
                DrawString(font, at, lines[i], HorizontalAlignment.Left, -1, SpiritOfMurin.Game.UiFont.Px(Size), Ink);
            }
        }
    }

    private static MapLabel Tag(string text, Vector2 at, int size = 6, float width = 60, string color = "#ece5d0") =>
        new() { Text = text, Position = at, Size = size, Width = width, Ink = new Color(color), ZIndex = 20 };

    private void Title(string text, Vector2 at)
    {
        var holder = new Node2D { Position = at, ZIndex = 20, Name = "Mapa_titulo_" + World.Objects.GetChildCount() };
        int cut = text.IndexOfAny(new[] { '—', '·', ':' });
        string shortTitle = cut > 0 ? text[..cut].TrimEnd() : text;
        if (shortTitle.StartsWith("T") && shortTitle.Length <= 8 && cut > 0)
            shortTitle += " — " + text[(cut + 1)..].Trim().Split(new[] { ':', '(', '·' })[0].Trim();
        if (shortTitle == "AO VIVO" || shortTitle == "ENCONTRO AO VIVO")
            shortTitle = text[(cut + 1)..].Trim().Split('—')[0].Trim();
        holder.AddChild(Tag(shortTitle, Vector2.Zero, 9, 520, "#ffd166"));
        World.Objects.AddChild(holder);
    }

    /// <summary>The test map's character level (pedido do criador, 2026-11-29: to try everything at once).</summary>
    public const int TestMapLevel = 100;

    /// <summary>
    /// The test map's swordsman (pedido do criador, 2026-11-29): level <see cref="TestMapLevel"/> with the points of every
    /// level to spend, full Vida, vigor and Ki, and every technique known and full, listed in the Livro — the prologue's,
    /// the secret ones and the weapons' playable ones. Only in the test map's own journey.
    /// </summary>
    private void MasterEverything()
    {
        Stats.Restore(TestMapLevel, 0, (TestMapLevel - 1) * Data.PointsPerLevel, 0, Stats.Attributes);
        FreeRealmForTestMap(); // T13: the level-100 swordsman is never held by the realm's ceiling
        TechniquesReturned = true; // nothing to give back: everything is full already
        (string Id, string Kind, string Key)[] techs =
        {
            ("thrust", "técnica", "corte após um passo à frente"), ("ki_wave", "técnica", "K"), ("side_step", "técnica", "L + lado do alvo (com alvo travado)"),
            ("dash", "técnica", "Shift + direção + L"), ("lamina", "combinação", "passo lateral → corte → Ki"), ("ki_charge", "técnica", "segurar Ki, soltar"),
            ("ki_reinforce", "técnica", "modificador + corte"),
        };
        foreach (var (id, kind, key) in techs)
        {
            Tech.Set(id, TechniqueState.Full);
            var had = Book.FirstOrDefault(b => b.Tech == id);
            if (had != null) { had.State = "Plena"; continue; }
            Book.Add(new BookEntry { Name = Tech.Data.Get(id).Name, Kind = kind, Key = key, Where = "Mapa de testes: conhecida desde o começo.", Tech = id, State = "Plena" });
        }
        foreach (var t in WeaponTechs.Values.Where(t => t.Playable && !Book.Any(b => b.Name == t.Name)))
            Book.Add(new BookEntry { Name = t.Name, Kind = "técnica da arma", Key = "o 3º corte do combo, com a arma dela", Where = $"Mapa de testes: conhecida desde o começo. {t.Description}", State = "Plena" });
        ApplyStats(fill: true);
        Ki = Stats.MaxKi;
    }

    // fills the bag and lays everything out in the square (called once the journey has started)
    private void SetupTestMap()
    {
        // the bag: everything
        foreach (var d in Catalog.Items.Values.OrderBy(d => d.Id, System.StringComparer.Ordinal))
        {
            if (d.Base || d.Id is "trouxa_viajante" or "moedas") continue;
            bool piece = d.Weapon != null || d.Wear != null || d.Tool != null || d.Equip.Length > 0;
            Inventory.Add(d.Id, piece ? MapPieces : d.Usable ? MapUsables : MapMaterials);
        }
        ReceiveCoins(MapCoins);
        foreach (var t in WeaponTechs.Values.Where(t => t.Playable)) KnownWeaponTechs.Add(t.Id);
        MasterEverything();
        if (Laboratory)
        {
            if (DemoCrossings) SetupMasteryDemo(); // atelier 04: apart from the campaign
            if (DemoRare) SetupRareDemo(); // T18c: the rare pieces at each rarity
            SetupLabMenu();
            SetupModelMenu(); // the ten models of the swordsman
            RefreshRows(); RefreshQuickBar(); RefreshHands();
            return;
        }

        Vector2 o = TestAreaPixel(TestArea.Position.X + 3, TestArea.Position.Y + 4);
        float y = o.Y;

        // T09: the lake beside the square, and how to see the weather
        Title("T09 — LAGO a oeste daqui (raso, fundo, enseadas, juncos, peixes) e T08h — o BANDO DE PATOS na margem (de dia; Shift para chegar perto) · dados: plains_worldgen.json → lakes, plains_ambient.json, plains_pato.json",
            TestAreaPixel(TestArea.Position.X + 1, TestLakeCentre.Y - 12));
        Title("T09 — CLIMA: abra com -- --clima=calm|wind|light_rain|heavy_rain|storm (fixa o clima) · dados: plains_clima.json",
            TestAreaPixel(TestArea.Position.X + 1, TestLakeCentre.Y - 11));

        SetupTestCave(); // T11: the door to the Gruta do Eco
        SetupTestSulco(); // T12b: the door to the cave of the directional slab
        SetupTestCreekTrail();
        SetupTestVillage(); // T15: the sign to the Cais da Lanterna's north gate
        SetupTestDigs(); // T10: the digging corner (a copper sign, a plant sign, loose flint)

        // 1. the items, by the bag's tab
        Title("ITENS (E pega) — dados: assets/data/plains/plains_items.json e assets/data/equipamento/ · ícones: src/Game/ItemIcons.cs", new Vector2(o.X + 240, y - 20));
        foreach (var tab in BagRules.Tabs.Where(t => t.Id is not ("tudo" or "fabricacao")))
        {
            var items = Catalog.Items.Values.Where(d => !d.Base && d.Id is not ("trouxa_viajante" or "moedas") && BagRules.InTab(d, tab.Id)).OrderBy(d => d.Id, System.StringComparer.Ordinal).ToList();
            if (items.Count == 0) continue;
            y += 18;
            var head = new Node2D { Position = new Vector2(o.X - 6, y), Name = $"Mapa_aba_{tab.Id}" };
            head.AddChild(Tag(tab.Name, new Vector2(30, -14), 7, 80, "#a6f2e2"));
            World.Objects.AddChild(head);
            for (int i = 0; i < items.Count; i++)
            {
                var d = items[i];
                var at = new Vector2(o.X + 80 + i % ItemsPerRow * ItemStep, y + i / ItemsPerRow * 52);
                var p = new Pickup { FeatureId = $"mapa#{d.Id}", ItemId = d.Id, Kind = FeatureKind.Bundle, IconItem = d.Id, Position = at, Name = $"Mapa_{d.Id}" };
                p.AddChild(Tag(TwoLines(d.Name), new Vector2(0, -36), 5, ItemStep));
                World.Objects.AddChild(p);
            }
            y += Mathf.Ceil(items.Count / (float)ItemsPerRow) * 52;
        }

        // 2. the elements: every file (also "so_teste"), whole, half worked, used up
        y += SectionGap;
        Title("ELEMENTOS (inteiro · meio · esgotado) — dados: assets/data/elements/<família>/<id>.json · desenho: src/Elements/", new Vector2(o.X + 240, y - 40));
        var defs = Elements?.All.Values.OrderBy(d => d.Family).ThenBy(d => d.SoTeste).ThenBy(d => d.Id, System.StringComparer.Ordinal).ToList() ?? new List<ElementDef>();
        var used = new HashSet<string>(defs.Select(d => d.Art));
        // the drawings no file uses yet, with no data (decorative)
        foreach (var art in ElementArts.Ids.Where(a => !used.Contains(a)).OrderBy(a => a, System.StringComparer.Ordinal))
            defs.Add(new ElementDef { Id = art, Name = $"{art} (sem dados)", Family = "sem dados", Art = art });
        for (int i = 0; i < defs.Count; i++)
        {
            var d = defs[i];
            float cx = o.X + 40 + i % ElementsPerRow * (ElementCol * 3 + 70), cy = y + 60 + i / ElementsPerRow * ElementRow;
            var states = d.Workable ? new[] { (0f, "inteiro"), (d.Toughness * 0.5f, "meio"), (d.Toughness, "esgotado") } : new[] { (0f, "") };
            for (int k = 0; k < states.Length; k++)
            {
                var e = new WorldElement { Def = d, PlaceId = $"mapa#{d.Id}#{k}", Variation = 101 + i * 37, Work = states[k].Item1, Position = new Vector2(cx + k * ElementCol, cy + 70), Name = $"Mapa_el_{d.Id}_{k}" };
                World.Objects.AddChild(e);
            }
            var label = new Node2D { Position = new Vector2(cx + ElementCol, cy + 80), ZIndex = 20, Name = $"Mapa_el_nome_{d.Id}" };
            label.AddChild(Tag(d.Name, Vector2.Zero, 6, 190, d.SoTeste ? "#ffd166" : "#ece5d0"));
            World.Objects.AddChild(label);
        }
        y += Mathf.Ceil(defs.Count / (float)ElementsPerRow) * ElementRow + 40;

        // 3. the animals, standing still: the rabbit and the boar, every drawing variant (any class derived from them,
        // like the creator's Atlas), the Atlas wolves in each pose, and the pheasant (common and Cauda-de-Fogo) in each state
        y += SectionGap;
        Title("ANIMAIS (parados) — desenho: src/Elements/Fauna/ (os do Atlas também) · números: RabbitTuning.tres, BoarTuning.tres, plains_faisao.json, plains_vibora.json, plains_tartaruga.json, plains_gafanhoto.json", new Vector2(o.X + 240, y - 40));
        var kinds = typeof(Rabbit).Assembly.GetTypes()
            .Where(t => !t.IsAbstract && (typeof(Rabbit).IsAssignableFrom(t) || typeof(Boar).IsAssignableFrom(t)) && t.GetConstructor(System.Type.EmptyTypes) != null)
            .OrderBy(t => typeof(Boar).IsAssignableFrom(t) ? 1 : 0).ThenBy(t => t == typeof(Rabbit) || t == typeof(Boar) ? 0 : 1).ThenBy(t => t.Name).ToList();
        for (int i = 0; i < kinds.Count; i++)
        {
            var at = new Vector2(o.X + 40 + i * 90, y + 10);
            var n = (Node2D)System.Activator.CreateInstance(kinds[i])!;
            if (n is Rabbit r) { r.CreatureId = $"mapa#{kinds[i].Name}"; r.Level = 1; r.Tuning = World.RabbitTuning; r.Target = Player; r.BurrowAt = at; }
            if (n is Boar bo) { bo.CreatureId = $"mapa#{kinds[i].Name}"; bo.Level = 3; bo.Tuning = World.BoarTuning; bo.Target = Player; bo.HomeAt = at; }
            n.Position = at; n.Name = $"Mapa_{kinds[i].Name}"; n.ProcessMode = ProcessModeEnum.Disabled; // drawn, but it neither moves nor attacks
            World.Objects.AddChild(n);
            World.Objects.AddChild(LabelAt(TwoLines(AnimalName(kinds[i].Name)), at + new Vector2(0, 14)));
        }
        var wolves = typeof(LoboDoAtlas).Assembly.GetTypes().Where(t => !t.IsAbstract && typeof(LoboDoAtlas).IsAssignableFrom(t)).OrderBy(t => t.Name).ToList();
        y += 60;
        for (int i = 0; i < wolves.Count; i++)
        {
            var at = new Vector2(o.X + 40 + i * 90, y + 10);
            var w = (LoboDoAtlas)System.Activator.CreateInstance(wolves[i])!;
            w.Position = at; w.Pose = (LoboDoAtlas.PoseLobo)(i % 5); w.Name = $"Mapa_{wolves[i].Name}";
            World.Objects.AddChild(w);
            World.Objects.AddChild(LabelAt(TwoLines(AnimalName(wolves[i].Name)) + $"\n({w.Pose})", at + new Vector2(0, 14)));
        }
        y += 60;
        var fases = new[] { FaisaoFase.Bicando, FaisaoFase.Andando, FaisaoFase.Sentinela, FaisaoFase.Correndo, FaisaoFase.Decolando, FaisaoFase.Voando };
        for (int row = 0; row < 2; row++)
            for (int i = 0; i < fases.Length; i++)
            {
                var at = new Vector2(o.X + 40 + i * 82, y + 10 + row * 50);
                World.Objects.AddChild(new StillPheasant { Pose = new FaisaoPose { Fase = fases[i], Lado = 1, Altura = fases[i] == FaisaoFase.Voando ? 14 : fases[i] == FaisaoFase.Decolando ? 5 : 0, CaudaDeFogo = row == 1 }, Position = at, Name = $"Mapa_faisao_{row}_{i}" });
                World.Objects.AddChild(LabelAt((row == 1 ? "Cauda-de-Fogo\n" : "Faisão\n") + fases[i].ToString().ToLowerInvariant(), at + new Vector2(0, 8)));
            }
        y += 60;
        // T08b: the viper (common and Jade) and the turtle (common and Musgo-Antigo) in each state
        var vfases = new[] { ViboraFase.Aquecendo, ViboraFase.Alerta, ViboraFase.Enrolada, ViboraFase.Bote, ViboraFase.Voltando };
        for (int row = 0; row < 2; row++)
            for (int i = 0; i < vfases.Length; i++)
            {
                var at = new Vector2(o.X + 40 + i * 82, y + 60 + row * 50);
                World.Objects.AddChild(new StillCreek { Viper = new ViboraPose { Fase = vfases[i], Lado = 1, Bote = 1, T = 0.1f, Jade = row == 1, Curva = ViperSettings.Current.Curve.ToCurva() }, Grass = vfases[i] == ViboraFase.Alerta, Position = at, Name = $"Mapa_vibora_{row}_{i}" });
                World.Objects.AddChild(LabelAt((row == 1 ? "Víbora Jade\n" : "Víbora\n") + vfases[i].ToString().ToLowerInvariant(), at + new Vector2(0, 8)));
            }
        var tfases = new[] { TartarugaFase.Andando, TartarugaFase.Parada, TartarugaFase.Recolhida, TartarugaFase.Espiando };
        for (int row = 0; row < 2; row++)
            for (int i = 0; i < tfases.Length; i++)
            {
                var at = new Vector2(o.X + 490 + i * 82, y + 60 + row * 50);
                World.Objects.AddChild(new StillCreek { Turtle = new TartarugaPose { Fase = tfases[i], Lado = 1, Pescoco = 0.5f, MusgoAntigo = row == 1, Casco = TurtleSettings.Current.Shell.ToCasco() }, Position = at, Name = $"Mapa_tartaruga_{row}_{i}" });
                World.Objects.AddChild(LabelAt((row == 1 ? "Musgo-Antigo\n" : "Tartaruga\n") + tfases[i].ToString().ToLowerInvariant(), at + new Vector2(0, 8)));
            }
        y += 110;
        // T08c: the Gafanhoto-Lâmina (in its tuft, folding, the spot fixed, in the air, landing, tipped over) and the
        // Louva-a-Deus Jade (guard, 1st strike, the pause, 2nd strike, the opening), side by side to compare
        var gfases = new (GafanhotoFase F, string Name, float Dobra, bool Fixo, float H)[] { (GafanhotoFase.Repouso, "no tufo", 0, false, 0), (GafanhotoFase.Preparando, "dobra as patas", 0.5f, false, 0),
            (GafanhotoFase.Preparando, "ponto fixado", 1, true, 0), (GafanhotoFase.Saltando, "no ar", 1, false, 12), (GafanhotoFase.Pousando, "pousando", 0, false, 0), (GafanhotoFase.Desequilibrado, "errou", 0, false, 0) };
        for (int i = 0; i < gfases.Length; i++)
        {
            var at = new Vector2(o.X + 40 + i * 82, y + 60);
            World.Objects.AddChild(new StillInsect { Hopper = new GafanhotoPose { Fase = gfases[i].F, Lado = 1, Dobra = gfases[i].Dobra, Fixo = gfases[i].Fixo, Altura = gfases[i].H, T = 0.1f, Forma = GrasshopperSettings.Current.Shape.ToForma() }, Tuft = i == 0, Position = at, Name = $"Mapa_gafanhoto_{i}" });
            World.Objects.AddChild(LabelAt("Gafanhoto\n" + gfases[i].Name, at + new Vector2(0, 8)));
        }
        var lfases = new (LouvaFase F, string Name, float G)[] { (LouvaFase.Guarda, "guarda alta", 0), (LouvaFase.Golpe1, "1º golpe", 1), (LouvaFase.Pausa, "pausa", 0), (LouvaFase.Golpe2, "2º golpe", 1), (LouvaFase.Aberta, "abertura", 0) };
        for (int i = 0; i < lfases.Length; i++)
        {
            var at = new Vector2(o.X + 40 + i * 82, y + 120);
            World.Objects.AddChild(new StillInsect { Mantis = new LouvaPose { Fase = lfases[i].F, Lado = 1, Golpe = lfases[i].G, Forma = GrasshopperSettings.Current.MantisShape.ToForma() }, Position = at, Name = $"Mapa_louva_{i}" });
            World.Objects.AddChild(LabelAt("Louva-a-Deus Jade\n" + lfases[i].Name, at + new Vector2(0, 8)));
        }
        y += 170;
        // T08d: the fox's hunt, live — a burrow with its rabbit, the fox's den across open grass, bushes between them, room
        // to watch from afar or to walk in and break it up (the fox is active at any hour here)
        y += 40;
        Title("ENCONTRO AO VIVO: raposa e coelho — fique parado para ver a caça, chegue com Shift ou corra até ela · plains_raposa.json", new Vector2(o.X + 240, y - 10));
        Vector2 den = new(o.X + 60, y + 130), hole = new(o.X + 400, y + 120);
        World.Objects.AddChild(new StillBurrow { Position = hole, ZIndex = -4, Name = "Mapa_toca_raposa" });
        var bush = Elements?.Family("arbusto").FirstOrDefault();
        if (bush != null)
            foreach (var (bp, k) in new[] { (new Vector2(o.X + 200, y + 95), 0), (new Vector2(o.X + 250, y + 165), 1), (new Vector2(o.X + 130, y + 70), 2), (new Vector2(o.X + 320, y + 60), 3) })
                World.Objects.AddChild(new WorldElement { Def = bush, PlaceId = $"mapa#arbusto_raposa#{k}", Variation = 11 + k * 29, Position = bp, Name = $"Mapa_arbusto_raposa_{k}", Movers = () => GetTree().Cached("creatures").OfType<CharacterBody2D>().Append(Player) });
        var rabbit = new Rabbit { ArtTerrain = Gen, CreatureId = "mapa#coelho_da_raposa", Level = 1, Tuning = World.RabbitTuning, Target = Player, BurrowAt = hole, Variation = 7, Position = hole + new Vector2(-40, -10), Name = "Mapa_coelho_raposa" };
        rabbit.Died += World.Fell;
        World.Objects.AddChild(rabbit);
        var foxNode = new Fox { CreatureId = "mapa#raposa", World = World, Target = Player, HomeAt = den, Level = 3, AlwaysActive = true, Position = den, Name = "Mapa_raposa" };
        foxNode.Died += World.Fell;
        World.Objects.AddChild(foxNode);
        World.Objects.AddChild(LabelAt("toca da raposa", den + new Vector2(0, 12)));
        World.Objects.AddChild(LabelAt("toca do coelho", hole + new Vector2(0, 10)));
        y += 230;

        // T08e: the five deer looks, frozen in their poses (the Cervo de Cristal to edit its look: plains_cervo.json → shape
        // redraws at once; the colours in FaunaPixel.cs after a build), then a live herd in a small grove
        y += 40;
        Title("CERVOS — fêmea, filhote, macho e o Cervo de Cristal · desenho: src/Elements/Fauna/CervoArt.cs · forma: plains_cervo.json → shape (redesenha ao salvar)", new Vector2(o.X + 240, y - 10));
        // atelier 05: the encounter's instants side by side — the bound's push-off and its moment in the air, the warning
        // while aiming and once locked, the charge, the opening and its end; columns spaced by the drawings and the names
        var deerLooks = new (CervoPapel P, bool Cristal, string Name)[] { (CervoPapel.Femea, false, "Fêmea"), (CervoPapel.Filhote, false, "Filhote"), (CervoPapel.Macho, false, "Macho"), (CervoPapel.Macho, true, "Cervo de Cristal"), (CervoPapel.Femea, true, "Fêmea de Cristal") };
        float tImpulso = 0.44f / CervoArt.SaltosPorSegundo, tAr = 0.8f / CervoArt.SaltosPorSegundo;
        var deerPoses = new (CervoPose P, bool Fixo, string Name)[]
        {
            (new() { Fase = CervoFase.Pastando }, false, "pasta"), (new() { Fase = CervoFase.Olhando }, false, "olha"), (new() { Fase = CervoFase.Alerta }, false, "alerta"),
            (new() { Fase = CervoFase.Correndo, T = tImpulso }, true, "foge: impulso"), (new() { Fase = CervoFase.Correndo, T = tAr }, true, "foge: no ar"),
            (new() { Fase = CervoFase.Firme }, false, "defesa"), (new() { Fase = CervoFase.Aviso, Aviso = 0.3f, T = 0.05f }, true, "aviso: mira"),
            (new() { Fase = CervoFase.Aviso, Aviso = 0.85f }, true, "aviso: travado"), (new() { Fase = CervoFase.Investida, T = tAr }, true, "investida"),
            (new() { Fase = CervoFase.Recuperando, Progresso = 0.3f }, true, "abertura"), (new() { Fase = CervoFase.Recuperando, Progresso = 0.85f }, true, "abertura: fim"),
            (new() { Fase = CervoFase.Deitado }, false, "deitado"),
        };
        CervoPose DeerCell(int r, int i) { var q = deerPoses[i].P; q.Papel = deerLooks[r].P; q.Cristal = deerLooks[r].Cristal; q.Lado = 1; q.Entardecer = deerLooks[r].Cristal && i == 1; q.Trava = DeerSettings.Current.WarnTrackFraction; q.Forma = DeerSettings.Current.Shape.ToForma(); return q; }
        bool DeerSkip(int r, int i) => deerLooks[r].P != CervoPapel.Macho && deerPoses[i].P.Fase is CervoFase.Firme or CervoFase.Aviso or CervoFase.Investida or CervoFase.Recuperando;
        y += 30 + PoseGrid(new Vector2(o.X + 10, y + 10), deerLooks.Length, deerPoses.Length,
            (r, i) => DeerSkip(r, i) ? null : CervoArt.Caixa(DeerCell(r, i)),
            (r, i) => new StillDeer { Pose = DeerCell(r, i), Fixo = deerPoses[i].Fixo, Name = $"Mapa_cervo_{r}_{i}" },
            (r, i) => i == 0 ? deerLooks[r].Name + "\n" + deerPoses[i].Name : r == 0 ? deerPoses[i].Name : null);
        // the live herd: a pasture with a few trees, a rock and bushes between it and you, room to watch it run and regroup
        Title("ENCONTRO AO VIVO: manada de cervos (com o Cervo de Cristal) — observe parado, chegue com Shift, depois corra até ela · plains_cervo.json", new Vector2(o.X + 240, y - 10));
        Vector2 pasture = new(o.X + 520, y + 200);
        var groveTree = Elements?.Get("salgueiro_arco_verde") ?? Elements?.Family("arvore").FirstOrDefault();
        if (groveTree != null)
            foreach (var (tp, k) in new[] { (pasture + new Vector2(-150, -110), 0), (pasture + new Vector2(130, -120), 1), (pasture + new Vector2(170, 90), 2), (pasture + new Vector2(-120, 120), 3) })
                World.Objects.AddChild(new WorldElement { Def = groveTree, PlaceId = $"mapa#arvore_cervo#{k}", Variation = 13 + k * 31, Position = tp, Name = $"Mapa_arvore_cervo_{k}" });
        var rock = Elements?.Family("rocha").FirstOrDefault();
        if (rock != null) World.Objects.AddChild(new WorldElement { Def = rock, PlaceId = "mapa#rocha_cervo", Variation = 5, Position = pasture + new Vector2(60, -40), Name = "Mapa_rocha_cervo" });
        if (bush != null)
            foreach (var (bp, k) in new[] { (pasture + new Vector2(-60, 70), 0), (pasture + new Vector2(90, 40), 1) })
                World.Objects.AddChild(new WorldElement { Def = bush, PlaceId = $"mapa#arbusto_cervo#{k}", Variation = 17 + k * 23, Position = bp, Name = $"Mapa_arbusto_cervo_{k}", Movers = () => GetTree().Cached("creatures").OfType<CharacterBody2D>().Append(Player) });
        for (int k = 0; k < 7; k++) World.Objects.AddChild(new DewFlowers { Variation = 40 + k * 13, Hour = World.Hour, Position = pasture + new Vector2(-180 + k * 55, 150 + (k % 2) * 14), ZIndex = -3, Name = $"Mapa_flores_{k}" });
        var herd = new DeerHerd { HerdId = "deerherd@mapa", World = World, Target = Player, ForceRare = true, AlwaysDay = true, Position = pasture, Name = "Mapa_manada" };
        World.Objects.AddChild(herd);
        World.Objects.AddChild(LabelAt("pastagem da manada", pasture + new Vector2(0, 60)));
        y += 420;

        // T08f: the four wolves in their poses (redrawn when plains_lobo.json is saved), then a live pack with the Alfa
        // Carmesim on a stony slope south of the herd (within its hunting range: at dusk and night it goes after the deer)
        y += 40;
        Title("LOBOS — negro, cinzento, o Alfa e o Alfa Carmesim · desenho: src/Elements/Fauna/LoboArt.cs · forma: plains_lobo.json → shape (redesenha ao salvar)", new Vector2(o.X + 240, y - 10));
        // atelier 05: the ring, the warning while aiming and locked, the leap in the air and landing, the opening and its
        // end; a last row mirrored to check the rows of pixels facing left
        var wolfLooks = new (LoboPapel P, LoboPelagem C, bool Rare, int Lado, string Name)[] { (LoboPapel.Comum, LoboPelagem.Negro, false, 1, "Lobo Negro"), (LoboPapel.Comum, LoboPelagem.Cinza, false, 1, "Lobo Cinzento"), (LoboPapel.Alfa, LoboPelagem.Negro, false, 1, "Lobo Alfa"), (LoboPapel.Alfa, LoboPelagem.Negro, true, 1, "Alfa Carmesim"), (LoboPapel.Alfa, LoboPelagem.Negro, false, -1, "Alfa (espelhado)") };
        var wolfPoses = new (LoboPose P, bool Fixo, string Name)[]
        {
            (new() { Fase = LoboFase.Deitado }, false, "descanso"), (new() { Fase = LoboFase.Farejando }, false, "fareja"), (new() { Fase = LoboFase.Alerta }, false, "alerta"),
            (new() { Fase = LoboFase.Uivando, Progresso = .5f }, false, "uivo"), (new() { Fase = LoboFase.Cercando }, false, "cerco"),
            (new() { Fase = LoboFase.Agachado, Aviso = 0.25f }, true, "! mira"), (new() { Fase = LoboFase.Agachado, Aviso = 0.85f }, true, "! travado"),
            (new() { Fase = LoboFase.Bote, Progresso = 0.4f }, true, "bote: no ar"), (new() { Fase = LoboFase.Bote, Progresso = 0.85f }, true, "bote: pousa"),
            (new() { Fase = LoboFase.Recuperando, Progresso = 0.3f }, true, "abertura"), (new() { Fase = LoboFase.Recuperando, Progresso = 0.85f }, true, "abertura: fim"),
            (new() { Fase = LoboFase.Recuando }, false, "recuo"),
        };
        LoboPose WolfCell(int r, int i) { var q = wolfPoses[i].P; q.Papel = wolfLooks[r].P; q.Pelagem = wolfLooks[r].C; q.Carmesim = wolfLooks[r].Rare; q.Lado = wolfLooks[r].Lado; q.Trava = WolfSettings.Current.TellTrackFraction; q.Forma = WolfSettings.Current.Shape.ToForma(); q.Marca = true; return q; }
        y += 30 + PoseGrid(new Vector2(o.X + 10, y + 10), wolfLooks.Length, wolfPoses.Length,
            (r, i) => LoboArt.Caixa(WolfCell(r, i)),
            (r, i) => new StillWolf { Pose = WolfCell(r, i), Fixo = wolfPoses[i].Fixo, Name = $"Mapa_lobo_{r}_{i}" },
            (r, i) => i == 0 ? wolfLooks[r].Name + "\n" + wolfPoses[i].Name : r == 0 ? wolfPoses[i].Name : null);
        Title("ENCONTRO AO VIVO: alcateia com o Alfa Carmesim — observe de longe com Shift; perto demais eles cercam · ao entardecer caçam a manada acima · plains_lobo.json", new Vector2(o.X + 240, y - 10));
        Vector2 denAt = new(o.X + 520, y + 220);
        if (rock != null)
            foreach (var (rp, k) in new[] { (denAt + new Vector2(-140, -80), 0), (denAt + new Vector2(150, -60), 1), (denAt + new Vector2(110, 110), 2) })
                World.Objects.AddChild(new WorldElement { Def = rock, PlaceId = $"mapa#rocha_lobo#{k}", Variation = 7 + k * 19, Position = rp, Name = $"Mapa_rocha_lobo_{k}" });
        World.Objects.AddChild(new DenSign { Claws = true, Variation = 2, Position = denAt + new Vector2(-140, -79), Name = "Mapa_garras" });
        for (int k = 0; k < 3; k++) World.Objects.AddChild(new DenSign { Variation = k, Position = denAt + new Vector2(-180 + k * 40, -140 + k * 9), ZIndex = -3, Name = $"Mapa_ossada_{k}" });
        var pack = new WolfPack { PackId = "wolfpack@mapa", World = World, Target = Player, ForceRare = true, Position = denAt, Name = "Mapa_alcateia" };
        World.Objects.AddChild(pack);
        World.Objects.AddChild(LabelAt("toca da alcateia", denAt + new Vector2(0, 60)));
        y += 460;

        // T08g: the two hawks in their poses (each with its shadow), then a live Falcão Asas-de-Nuvem circling over open grass,
        // day at any hour: stand in the open and it dives at you; wait for it on the ground after the dive
        y += 40;
        Title("FALCÕES — Falcão-de-Vento e Asas-de-Nuvem · desenho: src/Elements/Fauna/FalcaoArt.cs · forma: plains_falcao.json → shape (redesenha ao salvar)", new Vector2(o.X + 240, y - 10));
        // atelier 05: the circling span, the warning's start and its rigid wings, the dive and its open feet, the touch,
        // the wings opening, the opening; a last row heading down the screen (the body along the approach)
        var hawkPoses = new (FalcaoPose P, bool Fixo, string Name)[]
        {
            (new() { Fase = FalcaoFase.Planando, Altura = 40 }, false, "voo circular"), (new() { Fase = FalcaoFase.Guinchando, Altura = 40, Aviso = 0.1f }, true, "guincho (!)"),
            (new() { Fase = FalcaoFase.Guinchando, Altura = 40, Aviso = 0.9f }, true, "asas rígidas"), (new() { Fase = FalcaoFase.Mergulho, Altura = 26, Progresso = 0.4f }, true, "mergulho"),
            (new() { Fase = FalcaoFase.Mergulho, Altura = 6, Progresso = 0.9f }, true, "garras abertas"), (new() { Fase = FalcaoFase.Pousado, NaFase = 0.05f }, true, "pouso: contato"),
            (new() { Fase = FalcaoFase.Pousado, NaFase = FalcaoArt.PousoContato + FalcaoArt.PousoAbrir * 0.5f }, true, "pouso: asas abrem"),
            (new() { Fase = FalcaoFase.Pousado, NaFase = 1 }, false, "no chão (abertura)"), (new() { Fase = FalcaoFase.Subindo, Altura = 14 }, false, "subindo"),
        };
        var hawkRows = new (bool Rare, Vector2 Rumo, string Name)[] { (false, Vector2.Zero, "Falcão-de-Vento"), (true, Vector2.Zero, "Asas-de-Nuvem"), (false, Vector2.Down, "rumo para baixo") };
        FalcaoPose HawkCell(int r, int i) { var q = hawkPoses[i].P; q.AsasDeNuvem = hawkRows[r].Rare; q.Rumo = hawkRows[r].Rumo; q.Lado = 1; q.Teto = HawkSettings.Current.Altitude; q.Forma = HawkSettings.Current.Shape.ToForma(); q.Marca = true; return q; }
        y += 40 + PoseGrid(new Vector2(o.X + 10, y + 10), hawkRows.Length, hawkPoses.Length,
            (r, i) => FalcaoArt.Caixa(HawkCell(r, i)),
            (r, i) => new StillHawk { Pose = HawkCell(r, i), Fixo = hawkPoses[i].Fixo, Name = $"Mapa_falcao_{r}_{i}" },
            (r, i) => i == 0 ? hawkRows[r].Name + "\n" + hawkPoses[i].Name : r == 0 ? hawkPoses[i].Name : null);
        Title("AO VIVO: Falcão Asas-de-Nuvem — fique em campo aberto: ele guincha (!) e mergulha; saia do ponto e acerte-o no chão · plains_falcao.json", new Vector2(o.X + 240, y - 10));
        Vector2 sky = new(o.X + 520, y + 200);
        var hawkNode = new Hawk { CreatureId = "hawk@mapa", World = World, Target = Player, HomeAt = sky, Rare = true, AlwaysDay = true, Level = 5, Name = "Mapa_falcao" };
        hawkNode.Died += World.Fell;
        World.Objects.AddChild(hawkNode);
        World.Objects.AddChild(LabelAt("centro do território do falcão", sky + new Vector2(0, 14)));
        y += 420;

        // T08i: the Coelho Lunar and the Javali Casca-de-Ferro without waiting for the 2% — live, side by side with a common
        // one each; and the Rastreamento at grade 3 here, so the Ki pulse toward the rare ones can be seen at once
        y += 40;
        Title("RAROS: Coelho Lunar e Javali Casca-de-Ferro (ao lado dos comuns) · plains_coelho.json, plains_javali.json · Rastreamento grau 3: o pulso de Ki aponta os raros vivos", new Vector2(o.X + 240, y - 10));
        var defR = Data.Creatures.TryGetValue("rabbit", out var dr) ? dr : null; var defB = Data.Creatures.TryGetValue("boar", out var db) ? db : null;
        foreach (var (lunar, k) in new[] { (false, 0), (true, 1) })
        {
            Vector2 rareHole = new(o.X + 80 + k * 160, y + 90);
            World.Objects.AddChild(new StillBurrow { Position = rareHole, ZIndex = -4, Name = $"Mapa_toca_raro_{k}" });
            var tune = defR == null ? World.RabbitTuning : CreatureLevels.Rabbit(World.RabbitTuning, defR, 2);
            var rab = new Rabbit { ArtTerrain = Gen, CreatureId = $"mapa#coelho_raro#{k}", Level = 2, Tuning = lunar ? LunarRabbitSettings.Current.Apply(tune) : tune, Lunar = lunar, Hour = World.Hour, Target = Player, BurrowAt = rareHole, Variation = 3 + k, Position = rareHole + new Vector2(14, 6), Name = $"Mapa_coelho_raro_{k}" };
            rab.Died += World.Fell;
            World.Objects.AddChild(rab);
            World.Objects.AddChild(LabelAt(lunar ? "Coelho Lunar" : "coelho comum", rareHole + new Vector2(0, 12)));
        }
        foreach (var (iron, k) in new[] { (false, 0), (true, 1) })
        {
            Vector2 rareMud = new(o.X + 520 + k * 260, y + 130);
            var tune = defB == null ? World.BoarTuning : CreatureLevels.Boar(World.BoarTuning, defB, 4);
            var boarNode = new Boar { ArtTerrain = Gen, CreatureId = $"mapa#javali_raro#{k}", Level = 4, Tuning = iron ? IronBoarSettings.Current.Apply(tune) : tune, IronHide = iron, Target = Player, HomeAt = rareMud, Variation = 9 + k, Position = rareMud, Name = $"Mapa_javali_raro_{k}" };
            boarNode.Died += World.Fell;
            World.Objects.AddChild(boarNode);
            World.Objects.AddChild(LabelAt(iron ? "Javali Casca-de-Ferro (frente blindada: acerte pelos flancos)" : "javali comum", rareMud + new Vector2(0, 16)));
        }
        for (int i = 0; i < 400 && Skills.Grade("rastreamento") < FaunaSettings.Current.QiSense.MinGrade; i++) Skills.AddPractice("rastreamento", $"mapa#rastreamento#{i}");
        y += 300;

        // 4. the swordsman in each look
        y += 90;
        Title("PERSONAGEM — desenho: src/Elements/Corpo, Roupas, Armas, Capacetes · Painel → Inspeção gira e anima", new Vector2(o.X + 240, y - 40));
        List<(string Name, Player.Weapon W, string? Art, string Robe, string? Hat)> looks = new (string Name, Player.Weapon W, string? Art, string Robe, string? Hat)[]
        {
            ("padrão", Player.Weapon.Sword, "espada", RoupaArts.Default, null),
            ("conjunto", Player.Weapon.Sword, "sabre_ferro", "tunica_viajante", "chapeu_bambu"),
            ("pata serrilhada", Player.Weapon.Knife, "pata_serrilhada", RoupaArts.Default, null), // T08c
            ("lança de bambu", Player.Weapon.Sword, "lanca_bambu", RoupaArts.Default, null), // T18b
            ("adagas de osso", Player.Weapon.Sword, "adagas_osso", RoupaArts.Default, null), // T18b
        }.Concat(RoupaArts.Ids.Where(r => r != RoupaArts.Default && r != "tunica_viajante").Select(r => (r, Player.Weapon.Sword, (string?)"espada", r, (string?)null)))
         .Concat(CapaceteArts.Ids.Where(h => h != "chapeu_bambu" && !h.StartsWith("prancha_")).Select(h => (h, Player.Weapon.Sword, (string?)"espada", RoupaArts.Default, (string?)h))).ToList();
        var scene = GD.Load<PackedScene>("res://src/Player/Player.tscn");
        for (int i = 0; i < looks.Count; i++)
            foreach (var (dir, k) in new[] { (Vector2.Down, 0), (Vector2.Up, 1), (Vector2.Right, 2) })
            {
                var m = scene.Instantiate<Player>();
                m.GetNode<Camera2D>("Camera").Enabled = false;
                m.Position = new Vector2(o.X + 40 + i * 150 + k * 40, y + 30); m.InputLocked = true; m.CollisionLayer = 0; m.CollisionMask = 0; m.StartWeapon = looks[i].W;
                m.Name = $"Mapa_manequim_{i}_{k}";
                World.Objects.AddChild(m);
                m.Equipped = looks[i].W; m.WeaponArt = looks[i].Art; m.Outfit = looks[i].Robe; m.Hat = looks[i].Hat;
                m.FreezePose(dir, new Player.PoseShot(Player.ActionKind.None, 0, 0, 0, false, 0.9f, false));
                if (k == 1) { var l = new Node2D { Position = m.Position + new Vector2(0, 14), ZIndex = 20 }; l.AddChild(Tag(looks[i].Name, Vector2.Zero, 7, 120)); World.Objects.AddChild(l); }
            }

        // the player starts at the square's entrance, facing the items
        Spot = o + new Vector2(-20, -10);
        Player.GlobalPosition = Spot;
        World.UpdateAround(Player.GlobalPosition);
        Player.GetNode<Camera2D>("Camera").ResetSmoothing();
        RefreshRows(); RefreshQuickBar(); RefreshHands();
        Hud.Toast(Game.Bindings.F("Mapa de testes: tudo lado a lado com o nome — itens (E pega), elementos em 3 estados, artes sem dados, animais e o personagem. Tudo também na bolsa ([inventory]). Arquivo próprio: a sua jornada não muda."), important: true);
    }
}
