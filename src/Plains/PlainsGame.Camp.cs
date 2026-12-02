using System.Collections.Generic;
using System.Linq;
using Godot;
using SpiritOfMurin.Caves;
using SpiritOfMurin.Creatures;
using SpiritOfMurin.Dungeons;
using SpiritOfMurin.Elements;
using SpiritOfMurin.Game;
using SpiritOfMurin.Items;
using SpiritOfMurin.Save;

namespace SpiritOfMurin.Plains;

/// <summary>
/// T19 — the campfire the player builds. Using the Fogueira de Pedras opens a preview on the ground ahead (green where it
/// may go, red with the reason where it may not); E confirms and only then spends the kit, Esc or the bag key cancels.
/// Each fire is kept in the journey (<see cref="SavedFire"/>: its id, place, fuel and shelter) and shows on the map and the
/// minimap. It burns for <c>burn_hours</c> of the journey's clock, even with its block unloaded, and is lit again with
/// firewood; the rain puts it out only without shelter (a standing tree near it; inside a cave or dungeon there is always
/// shelter). Taken down, it gives the stones back. Below ground its smoke keeps the bats away. E at any fire opens the list
/// of what can be cooked there ("tenho X de Y"), with each recipe's effect for the swordsman's numbers of now.
/// Building, lighting, refuelling and taking it down never give practice: only making the kit at the bench does
/// (Fabricação, in <see cref="Craft"/>), and each preparation cooked trains its own proficiency.
/// <b>Where to change it:</b> the numbers, grounds, reasons and limits in <c>assets/data/plains/acampamento.json</c>; the
/// checks in <see cref="PlaceProblem"/>; the fire's list in <see cref="FireRows"/>; the drawing in <c>Campfire</c>
/// (<c>src/Plains/Landmarks.cs</c>) and <see cref="CampPreview"/>.
/// </summary>
public partial class PlainsGame
{
    /// <summary>T19: the campfire rules (acampamento.json).</summary>
    public CampSettings Camp { get; private set; } = new();

    private readonly List<SavedFire> _fires = new();
    private readonly Dictionary<string, Campfire> _fireNodes = new();
    private int _fireSeq;
    private bool _placing;
    private CampPreview? _preview;
    private string? _cookFire; // the fire whose list the bag shows ("" the clearing's), null when the bag is the normal bag
    private float _campScan;

    /// <summary>T19: the fires built in the journey (read only for the checks and the map).</summary>
    public IReadOnlyList<SavedFire> Fires => _fires;

    /// <summary>T19: true while the preview of a new fire follows the swordsman.</summary>
    public bool PlacingFire => _placing;

    /// <summary>T19: the place the swordsman is in now ("" on the Planície).</summary>
    private string PlaceNow => Cave?.PlaceId ?? "";

    // a fire's seconds of burning (the journey clock runs in the weather's seconds; a day has day_seconds)
    private float BurnSeconds => Camp.BurnHours * Mathf.Max(10, Ambient.DaySeconds) / 24f;

    private bool IsLit(SavedFire f) => f.FuelUntil > WeatherTime;

    private float HoursLeft(SavedFire f) => Mathf.Max(0, f.FuelUntil - WeatherTime) * 24f / Mathf.Max(10, Ambient.DaySeconds);

    private void SetupCamp(SaveData? d)
    {
        Camp = CampSettings.Load();
        _fires.Clear();
        foreach (var n in _fireNodes.Values) if (IsInstanceValid(n)) n.QueueFree();
        _fireNodes.Clear();
        foreach (var f in d?.Fires ?? new()) if (f.Id.Length > 0) _fires.Add(f);
        _fireSeq = System.Math.Max(d?.FireSeq ?? 0, _fires.Count);
        _placing = false; _cookFire = null;
        CaveCreature.Smoke = SmokeNear; CaveCreature.SmokeFleeSpeed = Camp.Caves.FleeSpeed; // the bats keep away from a lit fire's smoke
        _campScan = 0;
    }

    private void SnapshotCamp(SaveData d)
    {
        d.Fires = _fires.Select(f => new SavedFire { Id = f.Id, Place = f.Place, X = f.X, Y = f.Y, FuelUntil = f.FuelUntil, Sheltered = f.Sheltered }).ToList();
        d.FireSeq = _fireSeq;
    }

    // every frame: the preview follows the feet; twice a second the fires are drawn near you, burn down and meet the rain
    private void UpdateCamp(float dt)
    {
        if (_placing) UpdatePreview();
        _campScan -= dt;
        if (_campScan > 0) return;
        _campScan = 0.5f;
        SyncFireNodes();
        bool raining = WeatherNow.Rain >= Camp.Rain.PutsOutFrom;
        foreach (var f in _fires)
        {
            bool was = IsLit(f);
            // the rain (decision C): an unsheltered fire on the Planície goes out; below ground there is always a roof
            if (was && raining && f.Place.Length == 0 && Camp.RainPutsOut(f.Sheltered))
            {
                f.FuelUntil = WeatherTime;
                if (NearYou(f)) Hud.Toast("A chuva apagou a fogueira. Debaixo de uma árvore ela aguenta; ponha lenha quando a chuva passar.");
            }
            bool lit = IsLit(f);
            if (_fireNodes.TryGetValue(f.Id, out var node) && IsInstanceValid(node))
            {
                if (was && !lit && !raining && NearYou(f)) Hud.Toast("A fogueira se apagou: a lenha acabou. Ponha 1 Galho Rijo ou 1 Tora para reacender.");
                node.Lit = lit;
            }
        }
        if (InCave) foreach (var n in ActiveObjects.GetChildren().OfType<Campfire>()) n.SetNight(1, Ambient.NightLight.CampfireRadius, Ambient.NightLight.CampfireEnergy); // below, the fire lights the dark
    }

    private bool NearYou(SavedFire f) => f.Place == PlaceNow && new Vector2(f.X, f.Y).DistanceTo(Player.GlobalPosition) < 260;

    // the fires of the place you are in get their node (on the Planície, only those within the loaded blocks); the others lose it
    private void SyncFireNodes()
    {
        string here = PlaceNow;
        float keep = (Gen.Settings.LoadRadius + 0.5f) * Gen.Settings.ChunkTiles * Gen.Settings.TileSize;
        foreach (var f in _fires)
        {
            var at = new Vector2(f.X, f.Y);
            bool want = f.Place == here && (here.Length > 0 || at.DistanceTo(Player.GlobalPosition) <= keep);
            bool has = _fireNodes.TryGetValue(f.Id, out var node) && IsInstanceValid(node) && !node.IsQueuedForDeletion();
            if (want && !has)
            {
                node = new Campfire { FireId = f.Id, Lit = IsLit(f), Name = "Fogueira_" + f.Id.Replace('#', '_') };
                ActiveObjects.AddChild(node);
                node.GlobalPosition = at;
                _fireNodes[f.Id] = node;
                if (here.Length == 0) f.Sheltered = ShelterAt(at); // the trees around are loaded now: a cut tree no longer shelters
            }
            else if (!want && has) { node!.QueueFree(); _fireNodes.Remove(f.Id); }
        }
        foreach (var id in _fireNodes.Keys.Where(id => _fires.All(f => f.Id != id)).ToList()) { if (IsInstanceValid(_fireNodes[id])) _fireNodes[id].QueueFree(); _fireNodes.Remove(id); }
    }

    // a standing tree within the shelter radius (below ground: always)
    private bool ShelterAt(Vector2 at)
    {
        if (InCave) return true;
        foreach (var n in GetTree().Cached("elements"))
            if (n is WorldElement { State: ElementState.Standing } e && e.Def.Family == "arvore" && e.GlobalPosition.DistanceTo(at) - e.Def.BaseHalfWidth <= Camp.Rain.ShelterRadius) return true;
        return false;
    }

    // ------------------------------------------------------------------ placing

    /// <summary>T19: starts the preview of a new fire (from the bag or a shortcut). The kit is spent only on confirming.</summary>
    public bool StartPlacing()
    {
        if (_placing) return false;
        if (Inventory.Count(Camp.KitItem) <= 0) { Hud.Toast($"Sem {Catalog.Get(Camp.KitItem).Name} na bolsa."); return false; }
        if (_fires.Count >= Camp.MaxFires) { Hud.Toast($"Você já tem {_fires.Count} fogueiras montadas, o máximo. Recolha uma (E nela → Recolher) para montar outra."); return false; }
        if (Hud.InventoryOpen) ToggleInventory();
        if (Hud.SheetOpen) ToggleSheet();
        _placing = true;
        _preview = new CampPreview { Name = "PreviaFogueira", ZIndex = 5 };
        ActiveObjects.AddChild(_preview);
        UpdatePreview();
        Hud.Toast(Bindings.F("Escolha o chão: verde pode, vermelho não (o motivo aparece em cima). [use] monta aqui; Esc ou [inventory] desiste, sem gastar nada."), important: true);
        return true;
    }

    /// <summary>T19: leaves the preview without building (nothing is spent).</summary>
    public void CancelPlacing(string? why = null)
    {
        if (!_placing) return;
        _placing = false;
        if (_preview != null && IsInstanceValid(_preview)) _preview.QueueFree();
        _preview = null;
        Hud.Toast(why ?? "Você guardou a fogueira. Nada foi gasto.");
    }

    // where the preview sits: ahead of the feet, in the facing direction
    private Vector2 PreviewSpot() => (Player.GlobalPosition + Player.Facing.Normalized() * Camp.PreviewAhead).Round();

    private void UpdatePreview()
    {
        if (_preview == null || !IsInstanceValid(_preview)) { _placing = false; return; }
        if (_preview.GetParent() != ActiveObjects) _preview.Reparent(ActiveObjects); // went in or out of a cave
        var at = PreviewSpot();
        _preview.GlobalPosition = at;
        _preview.Problem = PlaceProblem(at);
    }

    // the prompt over the preview (UpdatePrompt hands over to this while placing)
    private void PlacingPrompt()
    {
        if (_preview == null) return;
        string text = _preview.Problem is { } why ? "✗ " + why : Bindings.F("✓ chão bom · [use] montar a fogueira aqui");
        Hud.SetPrompt(text, GetViewport().GetCanvasTransform() * (_preview.GlobalPosition + new Vector2(0, -22)));
        Hud.SetContext(Bindings.F($"[use] montar · Esc ou [inventory] desistir · fogueiras montadas: {_fires.Count}/{Camp.MaxFires}"));
    }

    // the keys while placing: E confirms, Esc / the bag key / the menu key cancel
    private bool PlacingInput(InputEvent e)
    {
        if (!_placing) return false;
        if (e.IsActionPressed("use")) { ConfirmPlacing(); return true; }
        if (e.IsActionPressed("ui_cancel") || e.IsActionPressed("menu") || e.IsActionPressed("inventory")) { CancelPlacing(); return true; }
        return false;
    }

    /// <summary>T19: builds the fire where the preview is, if the ground takes it; spends the kit. No practice (that came with making the kit).</summary>
    public bool ConfirmPlacing()
    {
        if (!_placing || _preview == null) return false;
        var at = PreviewSpot();
        if (PlaceProblem(at) is { } why) { Hud.Toast(why + " Nada foi gasto."); return false; }
        if (!Inventory.Remove(Camp.KitItem)) { CancelPlacing($"Sem {Catalog.Get(Camp.KitItem).Name} na bolsa."); return false; }
        _fireSeq++;
        var f = new SavedFire { Id = $"fogueira#{_fireSeq}", Place = PlaceNow, X = at.X, Y = at.Y, FuelUntil = WeatherTime + BurnSeconds, Sheltered = ShelterAt(at) };
        _fires.Add(f);
        _placing = false;
        if (IsInstanceValid(_preview)) _preview.QueueFree();
        _preview = null;
        SyncFireNodes();
        Sfx?.Play("pickup");
        string roof = f.Place.Length > 0 ? " A fumaça mantém os morcegos longe." : f.Sheltered ? " A árvore ao lado a protege da chuva." : " Sem abrigo, a chuva a apaga.";
        Hud.Toast(Bindings.F($"Fogueira montada ({_fires.Count}/{Camp.MaxFires}). Queima {Camp.BurnHours:0} h de jogo; reacenda com lenha.{roof} [use] nela: cozinhar."), important: true);
        RefreshQuickBar();
        return true;
    }

    /// <summary>
    /// T19: why a fire may not go at <paramref name="at"/> (null: it may). The ground (water, the flooded bank, the reeds,
    /// among the tussocks), another fire too close, a tree or rock against it, a marked place; below ground the rock, the
    /// water, the threshold, the sealed passage and the place's own points.
    /// </summary>
    public string? PlaceProblem(Vector2 at)
    {
        string here = PlaceNow;
        if (InCave)
        {
            if (!Camp.Caves.Allowed) return "Aqui dentro não: a fumaça não tem saída.";
            var cave = Cave!;
            byte under = cave.Layout.Under(at - cave.GlobalPosition);
            if (under == CaveLayout.Wall) return "Na rocha não: não há chão aqui.";
            if (under == CaveLayout.Pool) return "Na água da caverna não: o fogo não pega.";
            if (at.DistanceTo(cave.ExitAt) < Camp.Caves.ExitClearance) return "Na soleira não: é a passagem de saída.";
            foreach (var n in cave.Objects.GetChildren())
            {
                if (n is not Node2D nd || nd.IsQueuedForDeletion()) continue;
                float d = nd.GlobalPosition.DistanceTo(at);
                if (n is CaveExit && d < Camp.Caves.ExitClearance) return "Na soleira não: é a passagem de saída.";
                if (n is CaveSeal && d < Camp.Caves.ExitClearance) return "Diante da passagem selada não: é um ponto deste lugar.";
                if (n is IPlaceUse pu && d < Camp.PlaceClearance) return $"Aqui é um ponto deste lugar ({pu.UseName}): monte um pouco mais longe.";
                if (n is CaveReward && d < Camp.PlaceClearance) return "Em cima do que brilha não: pegue antes.";
            }
        }
        else
        {
            var tile = Gen.TileOfPixel(at);
            string ground = TileUnder(at) switch { TileKind.Water => "water", TileKind.Ford => "ford", TileKind.Mud => "mud", TileKind.BushGrass => "bushgrass", TileKind.Bank => "bank", _ => "grass" };
            if (ground == "bank" && Gen.LakeAt(tile.X, tile.Y) is { } lake && lake.ReedAt(tile.X, tile.Y)) ground = "reed";
            if (!Camp.ValidGround.Contains(ground)) return Camp.GroundReasons.TryGetValue(ground, out var r) ? r : "Este chão não aceita fogo.";
            if (MarkedPlaceNear(at) is { } mark) return $"Aqui é um lugar marcado ({mark}): monte a fogueira um pouco mais longe.";
        }
        // another fire (the clearing's included)
        foreach (var f in _fires.Where(f => f.Place == here))
        {
            float d = new Vector2(f.X, f.Y).DistanceTo(at);
            if (d < Camp.MinDistanceBetween) return $"Perto demais de outra fogueira ({d:0} px; precisa de {Camp.MinDistanceBetween:0}).";
        }
        foreach (var c in ActiveObjects.GetChildren().OfType<Campfire>().Where(c => c.FireId.Length == 0))
        {
            float d = c.GlobalPosition.DistanceTo(at);
            if (d < Camp.MinDistanceBetween) return $"Perto demais da fogueira da clareira ({d:0} px; precisa de {Camp.MinDistanceBetween:0}).";
        }
        // a tree, a bamboo or a rock against it
        foreach (var n in GetTree().Cached("elements"))
            if (n is WorldElement { State: ElementState.Standing } e && e.IsInsideTree() && e.GlobalPosition.DistanceTo(at) - e.Def.BaseHalfWidth < Camp.TreeClearance)
                return e.Def.Family is "arvore" or "bambu" ? $"Rente a {e.Def.Name} não: o fogo pega na madeira." : $"Encostado em {e.Def.Name} não: falta espaço para a roda de pedras.";
        if (GetTree().Cached("creatures").OfType<Node2D>().Any(c => c.IsInsideTree() && c.GlobalPosition.DistanceTo(at) < 14)) return "Tem um bicho bem aí.";
        return null;
    }

    // a marked place of the Planície near the point: its name, or null
    private string? MarkedPlaceNear(Vector2 at)
    {
        float r = Camp.PlaceClearance;
        var c0 = Gen.ChunkOfPixel(at);
        for (int dy = -1; dy <= 1; dy++)
            for (int dx = -1; dx <= 1; dx++)
            {
                var c = new Vector2I(c0.X + dx, c0.Y + dy);
                if (!_mapChunks.TryGetValue(c, out var data)) _mapChunks[c] = data = Gen.GenerateChunk(c);
                foreach (var f in data.Features)
                {
                    string? name = f.Kind switch
                    {
                        FeatureKind.Campfire => "a fogueira da clareira", FeatureKind.MeditationMat => "a esteira de meditação", FeatureKind.Bundle => "a trouxa de viajante",
                        FeatureKind.ViperStone => "a pedra da víbora", FeatureKind.AncientTree => "a árvore antiga", FeatureKind.OldShovel => "a pá velha",
                        FeatureKind.DigSign => "um sinal no chão", FeatureKind.CaveMouth => "a boca de uma caverna", _ => null,
                    };
                    if (name != null && f.Position.DistanceTo(at) < r) return name;
                }
            }
        foreach (var m in Gen.CavesNear(Gen.TileOfPixel(at), 4))
            if (m.Threshold(Gen.Settings.TileSize).DistanceTo(at) < r + 16) return "a boca de uma caverna";
        foreach (var n in World.Objects.GetChildren())
            if (n is DigSite ds && !ds.IsQueuedForDeletion() && ds.GlobalPosition.DistanceTo(at) < r * 0.6f) return "uma escavação";
        return null;
    }

    // ------------------------------------------------------------------ the fire's list

    /// <summary>T19: E at a fire: the bag opens on the list of what can be cooked there (and, at a built fire, firewood and taking it down).</summary>
    public bool OpenFireMenu(Campfire fire)
    {
        if (Hud.SheetOpen) ToggleSheet();
        _cookFire = fire.FireId;
        Hud.Bag.ActiveTab = System.Math.Max(0, System.Array.FindIndex(BagRules.Tabs, t => t.Id == "fabricacao"));
        Hud.SetRows(new());
        RefreshRows();
        if (!Hud.InventoryOpen) { Hud.ShowInventory(true); Player.InputLocked = true; }
        return true;
    }

    private SavedFire? CookFireRecord => _cookFire is { Length: > 0 } id ? _fires.FirstOrDefault(f => f.Id == id) : null;

    // the fire near enough to cook at: lit, within cook_radius (the clearing's always burns)
    private Campfire? LitFireNear() => ActiveObjects.GetChildren().OfType<Campfire>()
        .Where(f => f.Lit && !f.IsQueuedForDeletion() && f.GlobalPosition.DistanceTo(Player.GlobalPosition) < Camp.CookRadius)
        .OrderBy(f => f.GlobalPosition.DistanceTo(Player.GlobalPosition)).FirstOrDefault();

    // a recipe's practice, as Craft gives it: the proficiency, the amount, the discovery identity and whether it would be new
    private (string Skill, float Amount, string Variety, bool New) RecipePractice(RecipeDef r)
    {
        var sp = Data.SkillPractice;
        string skill = r.SkillInUse;
        string variety = r.Discovery.Length > 0 ? r.Discovery : r.Output;
        float amount = skill == "fabricacao" ? sp.CraftPerInput * r.Inputs.Values.Sum() + sp.CraftPerPiece * r.Count : sp.CookPerPiece * r.Count;
        return (skill, amount, variety, !Skills.HasDiscovered(skill, variety));
    }

    // the lines a recipe shows: what it makes, the effect of one portion now, the practice
    private List<PlainsHud.BagLine> RecipeOutcomeLines(RecipeDef r)
    {
        var o = Catalog.Get(r.Output);
        var lines = new List<PlainsHud.BagLine> { new($"Produz: {r.Count} {o.Name}", PlainsHud.BagLineKind.Head) };
        var fx = EffectNow(o);
        if (fx.Count > 0)
        {
            lines.Add(new(r.Count > 1 ? "Cada porção, agora:" : "Ao comer, agora:", PlainsHud.BagLineKind.Head));
            lines.AddRange(fx.Select(t => new PlainsHud.BagLine(t, t.Contains("não") || t.Contains("já") ? PlainsHud.BagLineKind.Missing : PlainsHud.BagLineKind.Better)));
        }
        // T18b: a piece that wears comes out with the maximum of the Fabricação grade (Rule 1: Adepto +20%, Mestre +40%)
        if (r.Station != "fogueira" && Wears(r.Output) && o.Durability is { Consumable: false } od)
        {
            int g = Skills.Grade("fabricacao"), made = DurabilityRules.CraftedMax(od.Max, g, DurRules);
            lines.Add(new(made > od.Max ? $"Sai com durabilidade {made}/{made} (Fabricação {Data.GradeName(g)}: base {od.Max})" : $"Sai com durabilidade {made}/{made}", PlainsHud.BagLineKind.Plain));
        }
        var (skill, amount, variety, isNew) = RecipePractice(r);
        float bonus = isNew ? Data.SkillPractice.VarietyBonus : 0;
        lines.Add(new($"Prática: {Data.Skill(skill).Name} +{SkillNum(amount + bonus)}" + (isNew ? $" (inclui +{SkillNum(bonus)} pela primeira vez: {VarietyName(variety)})" : ""), PlainsHud.BagLineKind.Plain));
        return lines;
    }

    // the rows of the fire's list
    private List<PlainsHud.Row> FireRows()
    {
        var rows = new List<PlainsHud.Row>();
        var rec = CookFireRecord;
        bool lit = rec == null || IsLit(rec);
        bool near = LitFireNear() != null;
        var recipes = Catalog.Recipes.Where(r => r.Station == "fogueira" && RecipeKnown(r)).OrderByDescending(r => Inventory.CanCraft(r)).ToList();
        bool first = true;
        foreach (var r in recipes)
        {
            var o = Catalog.Get(r.Output);
            var needs = BagRules.Needs(r, Inventory.Count, Catalog);
            bool has = Inventory.CanCraft(r);
            string inputs = string.Join(" + ", r.Inputs.Select(kv => $"{Catalog.Get(kv.Key).Name} {Inventory.Count(kv.Key)}/{kv.Value}"))
                + string.Concat(r.Needs.Select(kv => $" · {Catalog.Get(kv.Key).Name} {System.Math.Min(Inventory.Count(kv.Key), kv.Value)}/{kv.Value} (fica)"));
            var lines = new List<PlainsHud.BagLine> { new("Tenho / preciso:", PlainsHud.BagLineKind.Head) };
            lines.AddRange(needs.Select(n => new PlainsHud.BagLine((n.Ok ? "✓ " : "✗ ") + n.Line, n.Ok ? PlainsHud.BagLineKind.Ok : PlainsHud.BagLineKind.Missing)));
            lines.AddRange(r.Needs.Select(kv => new PlainsHud.BagLine($"{(Inventory.Count(kv.Key) >= kv.Value ? "✓" : "✗")} {Catalog.Get(kv.Key).Name} na bolsa (não se gasta)", Inventory.Count(kv.Key) >= kv.Value ? PlainsHud.BagLineKind.Ok : PlainsHud.BagLineKind.Missing)));
            lines.AddRange(RecipeOutcomeLines(r));
            string need = !has ? "Falta: " + string.Join(", ", needs.Where(n => !n.Ok).Select(n => $"{n.Needed - n.Have} {n.Name}").Concat(r.Needs.Where(kv => Inventory.Count(kv.Key) < kv.Value).Select(kv => $"{Catalog.Get(kv.Key).Name} (fica na bolsa)")))
                : !lit ? "A fogueira está apagada: ponha lenha." : !near ? "Chegue mais perto da fogueira." : "";
            rows.Add(new PlainsHud.Row(true, r.Id, $"{(r.Count > 1 ? r.Count + "× " : "")}{o.Name}  ({inputs})", $"{o.Description} {Effect(o)}".Trim(), has && lit && near, first ? "Cozinhar" : "",
                Icon: r.Output, Count: r.Count, Action: "Cozinhar", Name: $"Cozinhar {o.Name}", Need: need, Lines: lines));
            first = false;
        }
        rows.AddRange(RepairRows(lit, near)); // T18b: repairs at the fire (decision 2 A), each unit with what it spends and gets back
        if (rec != null)
        {
            var wood = Camp.RefuelItems.FirstOrDefault(i => Inventory.Count(i) >= Camp.RefuelCount);
            bool wet = WeatherNow.Rain >= Camp.Rain.PutsOutFrom && Camp.RainPutsOut(rec.Sheltered);
            string state = lit ? $"Acesa: queima mais {HoursLeft(rec):0} h de jogo." : "Apagada (brasa): ponha lenha para reacender.";
            string woodNames = string.Join(" ou ", Camp.RefuelItems.Select(i => $"{Camp.RefuelCount} {Catalog.Get(i).Name} (tem {Inventory.Count(i)})"));
            rows.Add(new PlainsHud.Row(false, "fogueira:lenha", $"{(lit ? "Pôr lenha" : "Reacender")}: {woodNames}", $"{state} A lenha faz queimar {Camp.BurnHours:0} h a partir de agora.", wood != null && !wet, "Fogo",
                Icon: wood ?? Camp.RefuelItems.FirstOrDefault() ?? "galho_rijo", Action: lit ? "Pôr lenha" : "Reacender", Name: lit ? "Pôr lenha" : "Reacender a fogueira",
                Need: wet ? "Com esta chuva e sem abrigo ela não pega: espere passar." : wood == null ? "Falta lenha: " + woodNames : "",
                Lines: new List<PlainsHud.BagLine> { new(state, lit ? PlainsHud.BagLineKind.Ok : PlainsHud.BagLineKind.Missing), new(rec.Place.Length > 0 ? "Abrigo: o teto de pedra (a chuva não chega; a fumaça espanta os morcegos)." : rec.Sheltered ? "Abrigo: a árvore ao lado (a chuva não a apaga)." : "Sem abrigo: a chuva a apaga.", PlainsHud.BagLineKind.Plain) }));
            string back = string.Join(" + ", Camp.PickupReturns.Select(kv => $"{kv.Value} {Catalog.Get(kv.Key).Name}"));
            rows.Add(new PlainsHud.Row(false, "fogueira:recolher", $"Recolher a fogueira: devolve {back}", $"Apaga e desmonta. Volta: {back}; a lenha queimada se perde. Libera uma das {Camp.MaxFires} fogueiras.", true, "Fogo",
                Icon: Camp.PickupReturns.Keys.FirstOrDefault() ?? "pedra_bruta", Action: "Recolher", Name: "Recolher a fogueira",
                Lines: new List<PlainsHud.BagLine> { new($"Volta para a bolsa: {back}", PlainsHud.BagLineKind.Ok), new("A lenha queimada se perde. Não dá prática.", PlainsHud.BagLineKind.Plain) }));
        }
        if (rows.Count == 0) rows.Add(new PlainsHud.Row(false, "fogueira:nada", "Nada para cozinhar nem consertar: traga carne crua, ervas, ossos ou uma peça gasta.", "", false));
        return rows;
    }

    // a row of the fire's list that is not a recipe
    private bool FireAction(string id)
    {
        var rec = CookFireRecord;
        if (rec == null) return false;
        if (id == "fogueira:lenha")
        {
            if (WeatherNow.Rain >= Camp.Rain.PutsOutFrom && Camp.RainPutsOut(rec.Sheltered)) { Hud.Toast("Com esta chuva e sem abrigo ela não pega: espere passar."); return false; }
            var wood = Camp.RefuelItems.FirstOrDefault(i => Inventory.Count(i) >= Camp.RefuelCount);
            if (wood == null) { Hud.Toast("Falta lenha: " + string.Join(" ou ", Camp.RefuelItems.Select(i => Catalog.Get(i).Name)) + "."); return false; }
            bool was = IsLit(rec);
            Inventory.Remove(wood, Camp.RefuelCount);
            rec.FuelUntil = WeatherTime + BurnSeconds;
            if (_fireNodes.TryGetValue(rec.Id, out var n) && IsInstanceValid(n)) n.Lit = true;
            Hud.Toast($"{(was ? "Pôs lenha" : "Reacendeu a fogueira")} ({Catalog.Get(wood).Name} −{Camp.RefuelCount}). Queima {Camp.BurnHours:0} h de jogo.");
            RefreshRows();
            return true;
        }
        if (id == "fogueira:recolher")
        {
            _fires.Remove(rec);
            if (_fireNodes.TryGetValue(rec.Id, out var n) && IsInstanceValid(n)) n.QueueFree();
            _fireNodes.Remove(rec.Id);
            foreach (var (item, count) in Camp.PickupReturns) AddItem(item, count);
            Hud.Toast($"Fogueira recolhida ({_fires.Count}/{Camp.MaxFires} montadas). As pedras voltaram para a bolsa.");
            ToggleInventory();
            return true;
        }
        return false;
    }

    // ------------------------------------------------------------------ the map and the bats

    // the built fires on the map and the minimap: on the Planície those outside, below ground those of the place
    private void DrawPlacedFires(MapView v)
    {
        string here = PlaceNow;
        foreach (var f in _fires.Where(f => f.Place == here)) v.WorldIcon(new Vector2(f.X, f.Y), MapIcon.Campfire);
    }

    // a lit fire whose smoke reaches the bat or the swordsman it hunts (the bat then keeps away): the fire's position
    private Vector2? SmokeNear(Vector2 bat, Vector2 target)
    {
        if (!InCave) return null;
        float r = Camp.Caves.SmokeRadius;
        string here = PlaceNow;
        foreach (var f in _fires)
        {
            if (f.Place != here || !IsLit(f)) continue;
            var at = new Vector2(f.X, f.Y);
            float db = at.DistanceTo(bat);
            if (db < r || (at.DistanceTo(target) < r && db < r * 2)) return at;
        }
        return null;
    }
}

/// <summary>
/// T19: the ghost of a fire on the ground while placing: the ring of stones and the logs, green where it may go and red
/// where it may not (the reason is the prompt over it). <b>Where to change it:</b> the colours and sizes in <see cref="_Draw"/>.
/// </summary>
public partial class CampPreview : Node2D
{
    /// <summary>Why it may not go here (null: it may).</summary>
    public string? Problem { get; set; }
    private float _t;
    private static readonly Color Ok = new("#6fdc8c"), No = new("#e0503a");

    /// <inheritdoc />
    public override void _Process(double delta) { _t += (float)delta; QueueRedraw(); }

    /// <inheritdoc />
    public override void _Draw()
    {
        var c = Problem == null ? Ok : No;
        float a = 0.55f + 0.2f * Mathf.Sin(_t * 5);
        DrawSetTransform(Vector2.Zero, 0, new Vector2(1, 0.45f));
        DrawArc(new Vector2(0, -8), 14, 0, Mathf.Tau, 24, new Color(c, a * 0.8f), 1.5f);
        DrawSetTransform(Vector2.Zero, 0, Vector2.One);
        for (int i = 0; i < 7; i++) { float ang = i * Mathf.Tau / 7; DrawRect(new Rect2(Mathf.Round(Mathf.Cos(ang) * 9 - 2), Mathf.Round(Mathf.Sin(ang) * 4 - 4), 4, 3), new Color(c, a)); }
        DrawRect(new Rect2(-6, -5, 12, 1), new Color(c, a * 0.8f));
        DrawRect(new Rect2(-2, -7, 4, 3), new Color(c, a * 0.8f));
        if (Problem != null) { DrawLine(new Vector2(-5, -14), new Vector2(5, -6), new Color(No, 0.9f), 2); DrawLine(new Vector2(5, -14), new Vector2(-5, -6), new Color(No, 0.9f), 2); }
    }
}
