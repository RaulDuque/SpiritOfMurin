using System.Collections.Generic;
using System.Linq;
using Godot;
using SpiritOfMurin.Characters;
using SpiritOfMurin.Elements;
using SpiritOfMurin.Items;
using SpiritOfMurin.Game;
using SpiritOfMurin.Save;
using SpiritOfMurin.World;

namespace SpiritOfMurin.Plains;

/// <summary>
/// T10 — digging with the shovel in the game: the strike that opens a hole at a point within the shovel's reach (never in
/// water, on the clearing, on fixed places, on burrows, on a mouth or on a duck flock's bank), E on a sign (read with
/// Rastreamento and Erboristeria) and on a loose find, the vein a hole uncovers (mined with the pickaxe), the Pá Velha by
/// the boar's mud and its recipe, the veins on the map, and the save. Rules: <see cref="DigRules"/>; numbers:
/// <c>plains_escavacao.json</c>; drawings: <c>src/Elements/Solo/EscavacaoArt.cs</c>, <c>src/Elements/Tools/PaArt.cs</c>.
/// </summary>
public partial class PlainsGame
{
    /// <summary>T10: the digging numbers in use.</summary>
    public DigSettings DigData { get; private set; } = DigSettings.Current;

    /// <summary>T10: the underground places and their saved states (the T11 cave, the T12 dungeon).</summary>
    public Underground Below { get; private set; } = new();

    /// <summary>T10: the tile where the Pá Velha lies (null before the journey started).</summary>
    public Vector2I? OldShovelTile { get; private set; }

    /// <summary>T10: the id the Pá Velha's pickup keys on ("pavelha@tx,ty").</summary>
    public string OldShovelId => OldShovelTile is { } t ? $"pavelha@{t.X},{t.Y}" : "";

    /// <summary>What the last strike of the shovel did, in words (checks and the report).</summary>
    public string LastDig { get; private set; } = "";

    private int _dugSwing = -1;
    private ulong _digToastAt;
    private bool _shovelSeen;

    /// <summary>How far in front of the feet (px) the shovel bites, at most.</summary>
    public const float DigPointMax = 18f;
    /// <summary>A strike this close (px) to a sign or a hole works that spot.</summary>
    public const float DigSnap = 16f;

    // before the first block: the numbers, the tiles an older journey touched (no sign there), the holes, the Pá Velha and the places below
    private void PlaceDigs(SaveData? d)
    {
        DigData = DigSettings.Load();
        DigSettings.Current = DigData;
        Gen.Dig = DigData;
        World.Dig = DigData;
        World.DigClock = () => (WeatherTime, Ambient.DaySeconds);
        HashSet<Vector2I>? occupied = d != null && (d.DigBlocked == null || d.OldShovel == null) ? OccupiedTiles(d) : null;
        if (d?.DigBlocked != null) Gen.SetDigBlocked(d.DigBlocked.Where(c => c.Length == 2).Select(c => new Vector2I(c[0], c[1])));
        else Gen.SetDigBlocked(occupied ?? new HashSet<Vector2I>()); // a journey from before the shovel: no new sign over what it touched
        World.State.RestoreDigs(d?.Digs);
        OldShovelTile = Laboratory ? null : d?.OldShovel is { Length: 2 } o ? new Vector2I(o[0], o[1]) : Gen.OldShovelTile(occupied == null ? null : t => occupied.Contains(t));
        Below = Underground.Load();
        Below.Restore(d?.Places, d?.InsidePlace);
        ChooseSulcoEntrance(d); // T12b: the Masmorra do Sulco's entrance (kept, or chosen once among the caves not visited)
        Below.ResolveMouths(a => a == "encosta" ? Gen.DenAnchor : a == "primeira" ? Gen.FirstCave?.Tile : null); // T11: the Gruta do Eco
        Gen.DigProtected = Below.IsMouth; // no sign on a mouth of a place below
        SpawnOldShovel();
    }

    private void SnapshotDigs(SaveData d)
    {
        d.Digs = World.State.Digs.OrderBy(r => r.Id, System.StringComparer.Ordinal).ToList();
        d.DigBlocked = Gen.DigBlocked.OrderBy(c => c.X).ThenBy(c => c.Y).Select(c => new[] { c.X, c.Y }).ToList();
        if (OldShovelTile is { } t) d.OldShovel = new[] { t.X, t.Y };
        var (states, inside) = Below.Snapshot();
        d.Places = states;
        d.InsidePlace = inside;
    }

    // the Pá Velha, lying by the boar's mud until it is picked up (one node; it is not in a block)
    private void SpawnOldShovel()
    {
        if (OldShovelTile is not { } t || World.State.IsCollected(OldShovelId) || TestMap) return;
        var at = new Vector2((t.X + 0.5f) * Gen.Settings.TileSize, (t.Y + 0.7f) * Gen.Settings.TileSize);
        World.Objects.AddChild(new Pickup { FeatureId = OldShovelId, ItemId = "pa_velha", Kind = FeatureKind.OldShovel, Variation = t.X * 7 + t.Y, Position = at, Name = "PaVelha" });
    }

    // the first time the swordsman comes near the Pá Velha: a word and a clue on the map
    private void UpdateOldShovel()
    {
        if (_shovelSeen || OldShovelTile is not { } t || World.State.IsCollected(OldShovelId)) return;
        var at = new Vector2((t.X + 0.5f) * Gen.Settings.TileSize, (t.Y + 0.7f) * Gen.Settings.TileSize);
        if (Player.GlobalPosition.DistanceTo(at) > 5 * Gen.Settings.TileSize) return;
        _shovelSeen = true;
        if (Clues.Any(c => c.Id == "pa-velha")) return;
        Hud.Toast("Um cabo de madeira aparece entre o barro: uma pá velha, largada perto de onde o javali fuça.");
        AddClue("pa-velha", "Uma pá velha largada perto do lamaçal do javali.", at);
    }

    /// <summary>T10: true when a recipe shows (its <c>requires</c> was found by this journey, or it has none).</summary>
    public bool RecipeKnown(SpiritOfMurin.Items.RecipeDef r) =>
        r.Requires.Length == 0 || TestMap || Inventory.Count(r.Requires) > 0 || World.State.IsCollected("achado:" + r.Requires);

    // the Pá Velha picked up: the find is remembered (its recipe shows) and how to use it
    private void OnOldShovelTaken()
    {
        World.State.MarkCollected("achado:pa_velha");
        Hud.Toast(Bindings.F("Pá Velha: equipe na bolsa ([inventory]) e golpeie ([cut]) a terra. Procure terra fofa com raiz ou pedrinhas numa falha."), important: true);
        Hud.Toast("Olhando a pá, você entende como fazer uma: Pá Lapidada (aba Fabricação).");
        AddClue("pa-velha", "A pá velha: cava terra, lama e margem. Terra fofa com raiz e pedrinhas numa falha escondem algo.", Player.GlobalPosition);
    }

    // the Vigor of each strike: the tool's own (the shovel's 3) or the base cut cost; the worn pieces weigh on it (T18)
    private void UpdateCutCost() =>
        Player.CutVigorCost = EquipRules.VigorCost(ToolInHand is { Vigor: > 0 } t ? t.Vigor : Data.Base.CutVigorCost, WornWeight);

    // ------------------------------------------------------------------ the strike

    /// <summary>The point the shovel bites now (world px): in front of the feet, within its reach.</summary>
    public Vector2 DigPoint(Vector2 dir)
    {
        Vector2 d = dir.LengthSquared() > 0.01f ? dir.Normalized() : Player.Facing.LengthSquared() > 0.01f ? Player.Facing.Normalized() : Vector2.Down;
        float reach = Mathf.Min(DigPointMax, ToolInHand is { Reach: > 0 } t ? t.Reach : DigPointMax);
        return Player.GlobalPosition + d * reach + new Vector2(0, 2);
    }

    /// <summary>
    /// What a strike of the shovel toward <paramref name="dir"/> would work: an existing spot (a sign or a hole within reach
    /// of the point, or the tile's own), or a new hole at the point. <c>Why</c> is the refusal (null when it digs).
    /// </summary>
    public (DigSite? Site, Vector2I Tile, Vector2 At, string? Why) DigTarget(Vector2 dir)
    {
        Vector2 p = DigPoint(dir);
        DigSite? best = null; float bestD = DigSnap;
        foreach (var n in GetTree().GetNodesInGroup("digsites"))
            if (n is DigSite s && !s.IsQueuedForDeletion())
            {
                float dist = s.GlobalPosition.DistanceTo(p);
                if (dist < bestD) { bestD = dist; best = s; }
            }
        var tile = best?.Tile ?? Gen.TileOfPixel(p);
        best ??= GetTree().GetNodesInGroup("digsites").OfType<DigSite>().FirstOrDefault(s => s.Tile == tile && !s.IsQueuedForDeletion());
        if (best != null) return (best, best.Tile, best.GlobalPosition, null);
        bool square = Gallery && TestArea.HasPoint(tile);
        string? why = Gen.DigRefusal(tile, ExtraDigRefusal, ignoreFixed: square);
        if (why == null && World.Objects.GetChildren().OfType<Pickup>().Any(k => !k.IsQueuedForDeletion() && k.GlobalPosition.DistanceTo(p) < 10))
            why = Bindings.F("Há algo no chão aqui: pegue antes ([use]).");
        return (null, tile, p, why);
    }

    // the refusals only the game knows: a lake visited by a migrating flock, a mouth of a place below
    private string? ExtraDigRefusal(Vector2I t)
    {
        if (Below.IsMouth(t)) return "A boca fica como está: a pá não mexe aqui.";
        if (Gen.TileAt(t.X, t.Y) == TileKind.Bank && Gen.LakeAt(t.X, t.Y) is { } lake && DucksAway.Values.Any(a => a.Lake == lake.Id && WeatherTime < a.ReturnAt))
            return "Um bando de patos pousou neste lago: cavar a margem o espantaria.";
        return null;
    }

    // a frame of the shovel's strike (from the blade's live frames): one dig per swing, unless the blade hit something else
    private void TryDig(Vector2 dir, int swing)
    {
        if (Player.Equipped != Player.Weapon.Shovel || swing == _dugSwing || ToolInHand is not { } tool) return;
        _dugSwing = swing;
        if (_hitThisSwing.Count > 0) return; // a rock, a tree or an animal took the strike
        if (HandBroken) { if (Time.GetTicksMsec() - _digToastAt > 1500) { _digToastAt = Time.GetTicksMsec(); Hud.Toast($"{UnitName(HandUnitNow!)} está quebrada: não cava até ser consertada."); } return; } // T18b
        if (InCave) { if (Time.GetTicksMsec() - _digToastAt > 1500) { _digToastAt = Time.GetTicksMsec(); Hud.Toast("O chão da caverna é pedra: a pá não abre aqui. Os veios se mineram com a picareta."); } return; } // T11
        var (site, tile, at, why) = DigTarget(dir);
        if (why != null)
        {
            if (ToolKiOn) { ToolKiSaid(swing); why += HudSettings.Current.ToolKi.NothingSpent; } // T05b
            LastDig = why;
            Sfx?.Play("fizzle");
            if (Time.GetTicksMsec() - _digToastAt > 1500) { _digToastAt = Time.GetTicksMsec(); Hud.Toast(why); }
            return;
        }
        // T05b: the shovel's reinforcement — one decision for the strike, paid only when the ground really opens
        float power = tool.Power; ToolKiStrike? ks = null;
        if (DigLeft(site, tile) is { } left && left > 0) { var k = ToolKiForStrike(swing, "terra", left, tool); ks = k; power = k.Power; }
        var before = World.State.DigOf(DigRules.SpotId(site?.Tile ?? tile))?.Work ?? 0;
        DigAt(site, tile, at, power, ks?.Wear ?? -1);
        float after = World.State.DigOf(DigRules.SpotId(site?.Tile ?? tile))?.Work ?? 0;
        if (ks is { Reinforced: true } && after > before) PayToolKi(swing);
    }

    /// <summary>One strike of a shovel of <paramref name="power"/> on a spot (new when <paramref name="site"/> is null). Returns the stage after it.</summary>
    public DigStage DigAt(DigSite? site, Vector2I tile, Vector2 at, float power, float wear = -1)
    {
        string id = DigRules.SpotId(tile);
        var r = World.State.DigOf(id);
        if (r == null)
        {
            var sign = site?.Sign ?? DigSign.None;
            var find = World.FindAt(id, tile, sign);
            r = new DigRecord
            {
                Id = id, X = at.X, Y = at.Y, Sign = sign switch { DigSign.Mineral => "mineral", DigSign.Vegetal => "vegetal", _ => "" },
                Toughness = Mathf.Max(0.01f, DigRules.Toughness(DigData, Gen.DigHabitat(tile.X, tile.Y))), Find = find.Code,
            };
        }
        switch (r.Stage)
        {
            case DigStage.Revealed:
                Sfx?.Play(r.FindNow.IsVein ? "stone" : "dig");
                Say(r.FindNow.IsVein ? "O veio está exposto. Use a picareta." + PickaxeHint() : Bindings.F("Há algo no fundo do buraco: [use] recolhe."));
                return r.Stage;
            case DigStage.Exhausted:
                Say(site?.Closed == true ? "A terra assentou aqui: o que havia já foi recolhido." : "Não há mais nada neste buraco.");
                return r.Stage;
        }
        float dugBefore = r.Work;
        r.Work = Mathf.Min(r.Toughness, r.Work + Mathf.Max(0.01f, power));
        if (r.Work > dugBefore) WearHand(wear >= 0 ? wear : HandPerUse); // T18b: a strike that really opened the ground wears the shovel (T05b: the reinforced wear when reinforced)
        r.Stage = DigRules.StageAfter(r.Work, r.Toughness, r.FindNow);
        World.State.SetDig(r);
        if (site == null) { site = World.NewDigSite(id, tile, r.At); World.AddToBlock(site, tile); }
        site.Refresh();
        Sfx?.Play("dig");
        if (r.Stage == DigStage.Started)
        {
            int left = Mathf.CeilToInt((r.Toughness - r.Work) / Mathf.Max(0.01f, power) - 0.0001f);
            LastDig = $"cavando: falta{(left == 1 ? "" : "m")} {left}";
            if (Time.GetTicksMsec() - _digToastAt > 1200) { _digToastAt = Time.GetTicksMsec(); Hud.Toast($"A pá abre a terra: mais {left} golpe{(left == 1 ? "" : "s")}."); }
        }
        else Reveal(r, site, tile);
        return r.Stage;
    }

    // the soil gave way: the find is uncovered (a vein to mine, a loose thing to pick up) or there is only earth; the SOR bonus comes now, once
    private void Reveal(DigRecord r, DigSite site, Vector2I tile)
    {
        var find = r.FindNow;
        var sign = r.Sign == "mineral" ? DigSign.Mineral : r.Sign == "vegetal" ? DigSign.Vegetal : DigSign.None;
        foreach (var (item, count) in DigRules.Bonus(DigData, SeedInUse, r.Id, sign, Stats.Total("sor")))
        {
            AddItem(item, count);
            Hud.Toast($"Sorte: +{count} {Catalog.Get(item).Name} (achado!)");
        }
        if (find.IsNothing)
        {
            r.EmptiedAt = WeatherTime;
            World.State.SetDig(r);
            Say(sign == DigSign.None ? "Só terra." : "Só terra: a pista enganava.");
            return;
        }
        GainXp(DigData.XpFound, "escavação", quiet: true);
        if (find.IsVein)
        {
            if (World.NewVein(r) is { } vein) World.AddToBlock(vein, tile);
            var def = Elements?.Get(find.Vein);
            Sfx?.Play("chime");
            Say($"Um veio exposto: {def?.Name ?? find.Vein}! A pá só limpa a pedra; a picareta minera." + PickaxeHint(), important: true);
            return;
        }
        Sfx?.Play("pickup");
        Say(Bindings.F($"No fundo do buraco: {FindName(find)}. [use] recolhe."));
        site.Refresh();
    }

    // E on a loose find in an open hole: given once, the hole emptied
    private bool TakeDigFind(DigSite s)
    {
        var r = s.Record;
        if (r is not { Stage: DigStage.Revealed, Taken: false }) return false;
        var find = r.FindNow;
        r.Taken = true;
        r.Stage = DigStage.Exhausted;
        r.EmptiedAt = WeatherTime;
        World.State.SetDig(r);
        if (find.Item == "moedas") ReceiveCoins(find.Count, "moedas antigas enterradas");
        else AddItem(find.Item, find.Count);
        if (find.Item is "raiz_amarga" or "grama_sangue") Practice("erboristeria", r.Id, find.Item);
        Sfx?.Play("pickup");
        s.Refresh();
        return true;
    }

    // E on a sign: what the ground says, better with practice (Rastreamento for the pebbles, Erboristeria for the root); once it practises
    private bool ExamineDig(DigSite s)
    {
        var find = World.FindAt(s.SpotId, s.Tile, s.Sign);
        string text = DigRules.Reading(DigData, s.Sign, find, FindName(find), Skills.Grade("rastreamento"), Skills.Grade("erboristeria"));
        Hud.Toast(text, important: true);
        LastDig = text;
        if (World.State.MarkTrailExamined(s.SpotId))
        {
            Practice(s.Sign == DigSign.Vegetal ? "erboristeria" : "rastreamento", s.SpotId);
            GainXp(Data.Xp.TrailExamined, "pista no chão", quiet: true);
        }
        Sfx?.Play("page");
        return true;
    }

    /// <summary>A find in words: the vein's name (its ore in brackets) or the item's, with the count.</summary>
    public string FindName(DigFind f)
    {
        if (f.IsVein && Elements?.Get(f.Vein) is { } def)
        {
            string ore = def.Drops.Select(d => d.Item).FirstOrDefault(i => i != "pedra_bruta") ?? "";
            return ore.Length > 0 ? $"{def.Name} ({Catalog.Get(ore).Name})" : def.Name;
        }
        if (f.IsNothing) return "nada";
        string name = f.Item == "moedas" ? "moedas antigas" : Catalog.Get(f.Item).Name;
        return f.Count > 1 ? $"{f.Count} {name}" : name;
    }

    // how to get the pickaxe in hand from here: its shortcut, the bag, or the recipe
    private string PickaxeHint()
    {
        var slots = QuickSlots();
        for (int i = 0; i < slots.Length; i++)
            if (slots[i].Length > 0 && Inventory.Count(slots[i]) > 0 && Catalog.Get(slots[i]).Tool?.Kind == "picareta") return $" Atalho {QuickKey(i)}: a picareta.";
        if (Inventory.Entries.Any(e => Catalog.Get(e.Id).Tool?.Kind == "picareta"))
            return Bindings.F(" Na bolsa ([inventory]), selecione a picareta e aperte uma tecla de atalho (1–6, Q, R) para trocar sem abrir a bolsa.");
        return " Fabrique uma Picareta de Pedra (3 sílex + 1 galho rijo).";
    }

    // the pickaxe's shortcut, short, for the prompt (" (atalho 3)"), or nothing
    private string PickaxeKey()
    {
        var slots = QuickSlots();
        for (int i = 0; i < slots.Length; i++)
            if (slots[i].Length > 0 && Inventory.Count(slots[i]) > 0 && Catalog.Get(slots[i]).Tool?.Kind == "picareta") return $" (atalho {QuickKey(i)})";
        return "";
    }

    private void Say(string text, bool important = false)
    {
        LastDig = text;
        if (Time.GetTicksMsec() - _digToastAt > 600 || important) { _digToastAt = Time.GetTicksMsec(); Hud.Toast(text, important: important); }
    }

    // a vein mined out: its hole is emptied (it never closes) and its reward was the pickaxe's, once
    private void OnVeinMinedOut(WorldElement e)
    {
        if (!e.PlaceId.StartsWith("veio@") || DigRules.TileOf(e.PlaceId) is not { } t || World.State.DigOf(DigRules.SpotId(t)) is not { } r) return;
        r.Taken = true;
        r.Stage = DigStage.Exhausted;
        r.EmptiedAt = WeatherTime;
        World.State.SetDig(r);
    }

    // ------------------------------------------------------------------ the prompt and the map

    /// <summary>The words under the cursor with the shovel in hand and nothing else in front: dig here (and how many strikes), or nothing.</summary>
    private (string Text, Vector2 At)? DigPrompt()
    {
        if (InCave || Player.Equipped != Player.Weapon.Shovel || ToolInHand is not { } tool) return null; // T11: no digging in the cave's stone
        var (site, tile, at, why) = DigTarget(Player.Facing);
        if (why != null) return null;
        var r = site?.Record;
        if (r is { Stage: DigStage.Revealed } && r.FindNow.IsVein) return ("O veio está exposto: use a picareta.", at);
        if (r is { Stage: DigStage.Revealed or DigStage.Exhausted }) return null;
        float tough = r?.Toughness ?? DigRules.Toughness(DigData, Gen.DigHabitat(tile.X, tile.Y));
        // T05b: the same count as the strike, plain × reinforced (the footer has the Ki and the wear)
        var f = ToolKiForecast(tool, "terra", Mathf.Max(0, tough - (r?.Work ?? 0)));
        int left = Mathf.Max(1, f.Plain.Strikes);
        string reinf = ToolKiRules.Applies(ToolKiS, tool.Kind, "terra") && f.Reinforced.Strikes < f.Plain.Strikes ? $" · reforçado {f.Reinforced.Strikes}" : "";
        return (Bindings.F($"[cut] · cavar ({left} golpe{(left == 1 ? "" : "s")}{reinf})"), at);
    }

    // T10: the veins uncovered and not yet mined out, in their ore's colour (the decision: only the confirmed vein goes on the map)
    private void DrawDigMap(MapView v)
    {
        foreach (var r in World.State.Digs)
        {
            if (r.Stage != DigStage.Revealed || !r.FindNow.IsVein || DigRules.TileOf(r.Id) is not { } t) continue;
            v.WorldIcon(r.At, MapIcon.Vein);
            if (World.VeinColorOf(r.FindNow.Vein) is { } c) v.WorldDot(r.At, c, 1.5f);
        }
    }

    // ------------------------------------------------------------------ the test map

    /// <summary>T10: the test map's digging corner, along the square's north edge (tiles -46…-40, -12), above the items: two copper signs, a root and loose flint.</summary>
    private void SetupTestDigs()
    {
        var o = TestAreaPixel(TestArea.Position.X + 2, TestArea.Position.Y + 2);
        Title("T10 — ESCAVAÇÃO: equipe a pá (bolsa) e golpeie a terra · E examina a pista · a pedrinha verde é cobre · dados: plains_escavacao.json · desenho: src/Elements/Solo/EscavacaoArt.cs, src/Elements/Tools/PaArt.cs",
            o + new Vector2(60, -34));
        var spots = new (int Dx, DigSign Sign, string Find)[]
        {
            (0, DigSign.Mineral, "veio:minerio_cobre_pequena"),
            (2, DigSign.Mineral, "veio:minerio_cobre_media"),
            (4, DigSign.Vegetal, "item:raiz_amarga:2"),
            (6, DigSign.Mineral, "item:silex:2"),
        };
        foreach (var (dx, sign, find) in spots)
        {
            var tile = Gen.TileOfPixel(o) + new Vector2I(dx, 0);
            string id = DigRules.SpotId(tile);
            var at = new Vector2((tile.X + 0.5f) * Gen.Settings.TileSize, (tile.Y + 0.6f) * Gen.Settings.TileSize);
            if (World.State.DigOf(id) == null)
                World.State.SetDig(new DigRecord { Id = id, X = at.X, Y = at.Y, Sign = sign == DigSign.Mineral ? "mineral" : "vegetal", Toughness = DigRules.Toughness(DigData, "grass"), Find = find, Stage = DigStage.Intact });
            var f = DigFind.Parse(find);
            World.EnsureDigSite(World.State.DigOf(id)!); // in its block, made again from the record when the block comes back
            World.Objects.AddChild(LabelAt(sign == DigSign.Vegetal ? "terra fofa\n(raiz)" : f.IsVein ? "pedrinhas\n(veio)" : "pedrinhas\n(sílex)", at + new Vector2(0, 10)));
        }
    }
}
