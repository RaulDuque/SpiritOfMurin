using System.Collections.Generic;
using System.Linq;
using Godot;
using SpiritOfMurin.Game;
using SpiritOfMurin.Items;
using SpiritOfMurin.Save;

namespace SpiritOfMurin.Plains;

/// <summary>
/// T15 — the Cais da Lanterna in the game: where it stands (chosen once per journey, saved, reused), its pieces and people,
/// the hours (lanterns 18h30–6h, Tia Lumi 6h–19h, Mestre Brasa 6h–21h), the first entry (banner and the map's mark), the
/// safety inside the fence (offensive actions refused before any cost, the Ki shot stopped at the entrance, the animals kept
/// out by the fence's water-layer bodies), the conversations, Tia Lumi's stall (buy and sell, with the stock restocked at
/// each dawn) and Mestre Brasa's workshop (repairs by the T18b rule with +50%, and orders paid once, ready at the next dawn,
/// made at pickup with one rarity roll). Every value is data: <c>assets/data/plains/plains_vilarejo.json</c>
/// (<see cref="VillageSettings"/>); the drawing is <c>src/Elements/Vilarejo/</c>.
/// </summary>
public partial class PlainsGame
{
    private VillageSettings? _villageData;
    /// <summary>T15: the village's data.</summary>
    public VillageSettings VillageData => _villageData ??= VillageSettings.Load();

    private readonly VillageLook _villageLook = new();
    private readonly List<Node> _villageNodes = new();
    private readonly List<(PointLight2D Light, string Kind)> _villageLights = new();
    private readonly List<VillageNpc> _villageNpcs = new();
    private float _villagePrevHour = -1, _notHereWait;
    private string? _villageStation; // "loja" or "oficina" while the bag shows the stall's or the workshop's list
    private string? _talkWho; // the person whose conversation is open
    private int _smithArmed; // the unit whose repair would undo it, after the first press (the second confirms)

    /// <summary>T15: true once the swordsman walked into the village.</summary>
    public bool VillageFound { get; private set; }
    /// <summary>T15: the journey's dawns counted since the village was placed.</summary>
    public int VillageDawns { get; private set; }
    /// <summary>T15: Tia Lumi's stock now (item → units).</summary>
    public Dictionary<string, int> VillageStock { get; private set; } = new();
    /// <summary>T15: the items that come back on a later dawn (item → the dawn count).</summary>
    public Dictionary<string, int> VillageBackOn { get; private set; } = new();
    /// <summary>T15: Mestre Brasa's orders (paid; waiting or ready).</summary>
    public List<VillageOrder> VillageOrders { get; } = new();
    private readonly HashSet<string> _villageHeard = new();

    // ------------------------------------------------------------------ placing and saving

    /// <summary>
    /// T15: places the village (the saved place, or the finite search; an older journey keeps it off what it touched and
    /// explored) and restores its state. The empty laboratory has none.
    /// </summary>
    private void PlaceVillage(SaveData? d)
    {
        VillageFound = d?.VillageFound ?? false;
        VillageDawns = d?.VillageDawns ?? 0;
        VillageStock = d?.VillageStock != null ? new Dictionary<string, int>(d.VillageStock) : VillageRules.FullStock(VillageData.Shop);
        foreach (var s in VillageData.Shop.Sells) if (!VillageStock.ContainsKey(s.Item)) VillageStock[s.Item] = s.Stock; // an item added to the data later
        VillageBackOn = d?.VillageBackOn != null ? new Dictionary<string, int>(d.VillageBackOn) : new();
        VillageOrders.Clear();
        if (d?.VillageOrders != null) VillageOrders.AddRange(d.VillageOrders.Where(o => VillageData.Smith.Order(o.Model) != null));
        _villageHeard.Clear();
        foreach (var h in d?.VillageHeard ?? new()) _villageHeard.Add(h);
        if (Laboratory) return; // the empty laboratory stays empty
        (Vector2I, bool)? saved = d?.VillageAt is { Length: >= 2 } at ? (new Vector2I(at[0], at[1]), at.Length > 2 && at[2] == 1) : null;
        HashSet<Vector2I>? touched = null;
        int south = 0;
        if (saved == null && d != null)
        {
            touched = OccupiedTiles(d);
            foreach (var f in _fires) touched.Add(Gen.TileOfPixel(new Vector2(f.X, f.Y)));
            foreach (var g in d.Digs ?? new()) touched.Add(Gen.TileOfPixel(new Vector2(g.X, g.Y)));
            south = ProtectedSouth(d, touched);
        }
        var explored = Explored;
        int ct = Gen.Settings.ChunkTiles;
        Gen.PlaceVillage(VillageData, saved, south, touched == null && explored.Count == 0 ? null
            : t => explored.Contains(new Vector2I(Mathf.FloorToInt((float)t.X / ct), Mathf.FloorToInt((float)t.Y / ct))) || (touched?.Contains(t) ?? false));
    }

    // the southernmost row of what the save protects: the blocks walked, what was touched, the crossings, the grove, the
    // slope, the Sulco's entrance (the reserve is looked for beyond it)
    private int ProtectedSouth(SaveData d, HashSet<Vector2I> touched)
    {
        int ct = Gen.Settings.ChunkTiles, south = 0;
        foreach (var c in Explored) south = System.Math.Max(south, (c.Y + 1) * ct);
        foreach (var t in touched) south = System.Math.Max(south, t.Y + 1);
        foreach (var r in Gen.Crossings.Values) south = System.Math.Max(south, r.End.Y);
        if (Gen.GroveAnchor is { } g) south = System.Math.Max(south, g.Y + (int)Gen.Settings.Grove.Radius + 1);
        if (Gen.DenAnchor is { } dn) south = System.Math.Max(south, dn.Y + (int)Gen.Settings.WolfDen.Radius + 1);
        if (Gen.SulcoCave is { } sc) south = System.Math.Max(south, sc.Tile.Y + 3);
        foreach (var cb in d.CaveBlocked ?? new()) if (cb is { Length: 2 }) south = System.Math.Max(south, (cb[1] + 1) * ct);
        return south;
    }

    private void SnapshotVillage(SaveData d)
    {
        d.VillageAt = Gen.Village is { } v && !Laboratory ? new[] { v.Fence.Position.X, v.Fence.Position.Y, v.East ? 1 : 0 } : null;
        d.VillageFound = VillageFound;
        d.VillageDawns = VillageDawns;
        d.VillageStock = new Dictionary<string, int>(VillageStock);
        d.VillageBackOn = VillageBackOn.Count > 0 ? new Dictionary<string, int>(VillageBackOn) : null;
        d.VillageOrders = VillageOrders.Count > 0 ? VillageOrders.Select(o => new VillageOrder { Model = o.Model, OrderedOn = o.OrderedOn, Paid = o.Paid }).ToList() : null;
        d.VillageHeard = _villageHeard.Count > 0 ? _villageHeard.OrderBy(h => h).ToList() : null;
    }

    // ------------------------------------------------------------------ the pieces

    /// <summary>T15: builds the village's nodes (after the world is set up) and wires the safety inside the fence.</summary>
    private void BuildVillage()
    {
        foreach (var n in _villageNodes) if (IsInstanceValid(n)) n.QueueFree();
        _villageNodes.Clear(); _villageLights.Clear(); _villageNpcs.Clear();
        Player.OffenseBlocked = () => Cave == null && Gen.Village != null && Gen.InVillage(Gen.TileOfPixel(Player.GlobalPosition).X, Gen.TileOfPixel(Player.GlobalPosition).Y);
        if (Gen.Village is not { } v) return;
        var L = VillageData.Layout;
        int ts = Gen.Settings.TileSize;
        float W = v.Fence.Size.X * ts, H = v.Fence.Size.Y * ts;
        var corner = v.FencePixel(ts);
        bool east = v.East;
        // the art in "west-bank" local pixels; on the east bank the containers mirror it around the fence's middle
        var origin = east ? corner + new Vector2(W, 0) : corner;
        var scale = east ? new Vector2(-1, 1) : Vector2.One;
        Vector2 ToWorld(Vector2 local) => corner + new Vector2(east ? W - local.X : local.X, local.Y);
        Rect2 Flip(Rect2 r) => east ? new Rect2(W - r.Position.X - r.Size.X, r.Position.Y, r.Size.X, r.Size.Y) : r;
        Vector2 P(float[] a, float dx = 0, float dy = 0) => new((a.Length > 0 ? a[0] : 0) + dx, (a.Length > 1 ? a[1] : 0) + dy);

        var pieces = new Node2D { Name = "CaisDaLanterna", YSortEnabled = true, Position = origin, Scale = scale };
        World.Objects.AddChild(pieces); _villageNodes.Add(pieces);
        var bodies = new Node2D { Name = "CaisDaLanterna_Cercas", Position = corner };
        GetNode<Node2D>("World").AddChild(bodies); _villageNodes.Add(bodies);
        var groundHolder = new Node2D { Name = "CaisDaLanterna_Chao", Position = origin, Scale = scale, ZIndex = -4 };
        GetNode<Node2D>("World").AddChild(groundHolder); _villageNodes.Add(groundHolder);

        int bi = 0;
        void Body(Rect2 r, bool walls)
        {
            if (r.Size.X <= 0 || r.Size.Y <= 0) return;
            var f = Flip(r);
            // the fences and the pieces stop everything; the openings (gate, dock) only the animals (the water layer)
            var b = new StaticBody2D { Name = $"Corpo{bi++}", CollisionLayer = walls ? 1u | PlainsWorld.WaterLayer : PlainsWorld.WaterLayer, CollisionMask = 0 };
            b.AddChild(new CollisionShape2D { Shape = new RectangleShape2D { Size = f.Size }, Position = f.GetCenter() });
            bodies.AddChild(b);
        }
        VillagePiece Piece(VillagePiece.PieceKind k, Vector2 pos, Vector2 art, Vector2 size = default)
        {
            var p = new VillagePiece { Kind = k, Position = pos, Art = art, Size = size, Look = _villageLook, Name = k.ToString() };
            pieces.AddChild(p);
            return p;
        }
        void Light(Node2D on, Vector2 at, float radius, string color, string kind)
        {
            var l = SoftLight.Make(radius, new Color(color)); l.Position = at; on.AddChild(l);
            _villageLights.Add((l, kind));
        }
        var lights = VillageData.Lights;

        // the fence: north with the gate, south, west, east with the dock's opening
        const float fy = 10, side = 6;
        float gx = L.Gate.Length > 0 ? L.Gate[0] : 250, gw = L.Gate.Length > 1 ? L.Gate[1] : 40;
        float sy = H - 4;
        float dockY = L.DockRow * ts + 6, dockW = 20;
        Piece(VillagePiece.PieceKind.FenceH, new Vector2(side, fy), Vector2.Zero, new Vector2(gx - side, 0));
        Piece(VillagePiece.PieceKind.FenceH, new Vector2(gx + gw, fy), Vector2.Zero, new Vector2(W - side - gx - gw, 0));
        Piece(VillagePiece.PieceKind.Gate, new Vector2(gx, fy), Vector2.Zero, new Vector2(gw, 0));
        Piece(VillagePiece.PieceKind.FenceH, new Vector2(side, sy), Vector2.Zero, new Vector2(W - 2 * side, 0));
        Body(new Rect2(side, fy - 6, gx - side, 8), true);
        Body(new Rect2(gx + gw, fy - 6, W - side - gx - gw, 8), true);
        Body(new Rect2(gx, fy - 6, gw, 8), false);
        Body(new Rect2(side, sy - 6, W - 2 * side, 8), true);
        Body(new Rect2(side - 4, fy, 8, sy - fy), true);
        float openTop = dockY - 10, openBottom = dockY + dockW + 10;
        Body(new Rect2(W - side - 4, fy, 8, openTop - fy), true);
        Body(new Rect2(W - side - 4, openTop, 8, openBottom - openTop), false);
        Body(new Rect2(W - side - 4, openBottom, 8, sy - openBottom), true);

        // the ground: paths, the side fences, the dock and the boat
        float dockLen = (east ? v.Fence.Position.X - v.DockFrom : v.DockTo + 1 - v.Fence.End.X) * ts + side;
        var ground = new VillageGround { Name = "Chao", Dock = new Rect2(W - side, dockY, dockLen, dockW), Boat = new Vector2(W - side + dockLen - 40, dockY + dockW + 6) };
        ground.Paths.Add(new Rect2(L.PathX - 7, fy, 14, dockY + 14 - fy));
        ground.Paths.Add(new Rect2(L.PathX - 7, dockY + 3, W - side - L.PathX + 7, 14));
        ground.Paths.Add(new Rect2(P(L.Anvil).X + 14, P(L.Anvil).Y + 18, L.PathX - P(L.Anvil).X - 14, 10));
        ground.SideFences.Add(new Vector3(side, fy, sy));
        ground.SideFences.Add(new Vector3(W - side, fy, openTop));
        ground.SideFences.Add(new Vector3(W - side, openBottom, sy));
        groundHolder.AddChild(ground);

        // the lanterns: the first sign on the bank (outside), the gate's and the dock's
        var poleLocal = v.LanternPixel - corner;
        if (east) poleLocal.X = W - poleLocal.X;
        foreach (var at in new[] { poleLocal, P(L.GateLantern), P(L.DockLantern) })
        {
            var pole = Piece(VillagePiece.PieceKind.Pole, at, Vector2.Zero);
            Light(pole, new Vector2(7.5f, -24), lights.LanternRadius, lights.LanternColor, "lanterna");
            Body(new Rect2(at.X - 2, at.Y - 3, 5, 4), true);
        }

        // Brasa's workshop (north-west): the shed sorts at its eaves so the forge, the anvil and Brasa draw over its inside
        var ws = P(L.Workshop);
        Piece(VillagePiece.PieceKind.Workshop, ws + new Vector2(0, 22), new Vector2(0, -22));
        Body(new Rect2(ws.X - 4, ws.Y - 4, 92, 30), true);
        Body(new Rect2(ws.X, ws.Y + 20, 3, 40), true);
        Body(new Rect2(ws.X + 81, ws.Y + 20, 3, 40), true);
        var fg = P(L.Forge);
        var forge = Piece(VillagePiece.PieceKind.Forge, fg + new Vector2(0, 16), new Vector2(0, -16));
        Light(forge, new Vector2(11, -7), lights.ForgeRadius, lights.ForgeColor, "forja");
        Body(new Rect2(fg.X, fg.Y, 22, 16), true);
        var an = P(L.Anvil);
        Piece(VillagePiece.PieceKind.Anvil, an, Vector2.Zero);
        Body(new Rect2(an.X - 10, an.Y - 8, 20, 9), true);

        // the houses and the well
        for (int i = 0; i < L.Houses.Count; i++)
        {
            var h = L.Houses[i];
            if (h.Length < 4) continue;
            var house = Piece(VillagePiece.PieceKind.House, new Vector2(h[0], h[1] + h[3]), new Vector2(0, -h[3]), new Vector2(h[2], h[3]));
            house.Tiled = h.Length > 4 && h[4] >= 1;
            house.LitWindow = L.LitWindows.Contains(i);
            if (house.LitWindow) Light(house, new Vector2(9, -h[3] * 0.4f + 2), lights.WindowRadius, lights.WindowColor, "janela");
            Body(new Rect2(h[0], h[1] + h[3] * 0.45f, h[2], h[3] * 0.55f), true);
        }
        var well = P(L.Well);
        Piece(VillagePiece.PieceKind.Well, well + new Vector2(0, 6), new Vector2(0, -6));
        Body(new Rect2(well.X - 9, well.Y - 6, 18, 12), true);

        // Tia Lumi's stall by the dock
        var st = P(L.Stall);
        Piece(VillagePiece.PieceKind.Stall, st + new Vector2(0, 24), new Vector2(0, -24));
        Body(new Rect2(st.X, st.Y + 10, 44, 14), true);

        // the people (direct children of the objects: E finds them)
        var people = VillageData.People;
        VillageNpc Npc(string who, string name, string away, Vector2 local)
        {
            var n = new VillageNpc { Who = who, PersonName = name, AwayName = away, Look = _villageLook, Mirrored = east, Position = ToWorld(local), Name = "Vila_" + who };
            World.Objects.AddChild(n); _villageNodes.Add(n); _villageNpcs.Add(n);
            return n;
        }
        Npc("lumi", people.Lumi.Name, $"Barraca de {people.Lumi.Name} (fechada)", P(L.Lumi));
        var brasa = P(L.Brasa);
        Npc("brasa", people.Brasa.Name, $"Oficina de {people.Brasa.Name} (brasa)", brasa);
        Body(new Rect2(brasa.X - 6, brasa.Y - 5, 12, 6), true);
        var tomeAt = new Vector2(W - side + dockLen - 12, dockY + dockW - 4);
        var tome = Npc("tome", people.Tome.Name, people.Tome.Name, tomeAt);
        tome.RodTip = new Vector2(30, -18);
        Body(new Rect2(tomeAt.X - 5, tomeAt.Y - 5, 10, 6), true);

        _villagePrevHour = Sky.Hour;
        UpdateVillageLook();
    }

    // ------------------------------------------------------------------ every frame

    /// <summary>T15: the dawns (restock, orders), the hours' look, the first entry and the refusals' pace.</summary>
    private void UpdateVillage(float dt)
    {
        _notHereWait = Mathf.Max(0, _notHereWait - dt);
        var H = VillageData.Hours;
        float hour = Sky.Hour;
        if (_villagePrevHour >= 0)
        {
            float moved = Mathf.PosMod(hour - _villagePrevHour, 24f), toDawn = Mathf.PosMod(H.Dawn - _villagePrevHour, 24f);
            if (moved > 0 && toDawn > 0 && toDawn <= moved) OnVillageDawn();
        }
        _villagePrevHour = hour;
        if (Gen.Village is not { } v) return;
        _villageLook.Time += dt;
        UpdateVillageLook();
        if (!VillageFound && Cave == null)
        {
            var t = Gen.TileOfPixel(Player.GlobalPosition);
            if (Gen.InVillage(t.X, t.Y))
            {
                VillageFound = true;
                Hud.Banner(VillageData.Texts.Banner, 2.4f);
                Sfx?.Play("page");
                AddClue("cais-da-lanterna", VillageData.Texts.Found, v.GatePixel + new Vector2(0, 160));
            }
        }
    }

    // a dawn passed: the stall restocked to its limits (the bag only on its due dawn); the orders count from it
    private void OnVillageDawn()
    {
        VillageDawns++;
        VillageRules.Restock(VillageData.Shop, VillageStock, VillageBackOn, VillageDawns);
        if (_villageStation != null && Hud.InventoryOpen) RefreshRows();
    }

    private void UpdateVillageLook()
    {
        var H = VillageData.Hours; var Li = VillageData.Lights;
        float hour = Sky.Hour;
        _villageLook.Lanterns = VillageRules.InHours(hour, H.LanternOn, H.LanternOff);
        _villageLook.ShopOpen = ShopOpen;
        _villageLook.Forge = SmithOpen ? 2 : 1;
        _villageLook.Evening = !VillageRules.InHours(hour, H.ShopOpen, H.ShopClose);
        _villageLook.Darkness = Sky.Darkness;
        float dark = Mathf.Max(0.35f, Sky.Darkness), flick = 0.92f + 0.08f * Mathf.Sin(_villageLook.Time * 9);
        foreach (var (l, kind) in _villageLights)
            l.Energy = kind switch
            {
                "lanterna" => _villageLook.Lanterns ? Li.LanternEnergy * dark : 0,
                "forja" => (_villageLook.Forge >= 2 ? Li.ForgeEnergy : Li.EmbersEnergy) * Sky.Darkness * flick,
                "janela" => _villageLook.Evening ? Li.WindowEnergy * dark : 0,
                _ => 0,
            };
        foreach (var n in _villageNpcs)
            n.Present = n.Who switch { "lumi" => ShopOpen, "brasa" => SmithOpen, _ => true };
    }

    /// <summary>T15: Tia Lumi is at her stall (6h to before 19h).</summary>
    public bool ShopOpen => VillageRules.InHours(Sky.Hour, VillageData.Hours.ShopOpen, VillageData.Hours.ShopClose);
    /// <summary>T15: Mestre Brasa works (6h to before 21h).</summary>
    public bool SmithOpen => VillageRules.InHours(Sky.Hour, VillageData.Hours.SmithOpen, VillageData.Hours.SmithClose);

    /// <summary>T15: true when a Ki shot at <paramref name="foot"/> is inside the fence (it stops there: also one fired from outside through an entrance).</summary>
    private bool WaveInVillage(Vector2 foot) => Cave == null && Gen.Village != null && Gen.InVillage(Gen.TileOfPixel(foot).X, Gen.TileOfPixel(foot).Y);

    // an offensive action refused inside the fence (said at most once a second)
    private void OnOffenseRefused()
    {
        if (_notHereWait > 0) return;
        _notHereWait = 1f;
        Hud.Toast(VillageData.Texts.NotHere);
    }

    // the village on the map and the minimap, once found
    private void DrawVillageMap(MapView v)
    {
        if (!VillageFound || Gen.Village is not { } vp || Laboratory) return;
        int ts = Gen.Settings.TileSize;
        var centre = vp.FencePixel(ts) + new Vector2(vp.Fence.Size.X * ts / 2f, vp.Fence.Size.Y * ts / 2f);
        v.WorldIcon(centre, MapIcon.Village);
        v.WorldLabel(centre + new Vector2(0, -40), VillageData.Name, MapView.Ink);
    }

    // ------------------------------------------------------------------ conversations

    /// <summary>T15: E on a villager: the line and the options (W/S, E or a click; Esc leaves).</summary>
    public bool TalkTo(VillageNpc n)
    {
        if (Hud.InventoryOpen) ToggleInventory();
        _talkWho = n.Who;
        ShowTalkOf(n.Who, null);
        Player.InputLocked = true;
        return true;
    }

    // the conversation of a person (line: the line to show instead of the greeting)
    private void ShowTalkOf(string who, string? line)
    {
        var p = VillageData.People;
        var rows = new List<PlainsHud.Row>();
        switch (who)
        {
            case "lumi":
                if (!ShopOpen) { rows.Add(new(false, "sair", "Sair", "", true)); Hud.ShowTalk(p.Lumi.Name, line ?? p.Lumi.Closed, rows); return; }
                rows.Add(new(false, "lumi:loja", "Vender e comprar", "A barraca: o que ela paga e o que vende, com o saldo antes e depois.", true));
                rows.Add(new(false, "sair", "Sair", "", true));
                Hud.ShowTalk(p.Lumi.Name, line ?? p.Lumi.Open, rows);
                return;
            case "tome":
                rows.Add(new(false, "tome:perguntar", "Perguntar", "Algo rio acima.", true));
                rows.Add(new(false, "sair", "Sair", "", true));
                Hud.ShowTalk(p.Tome.Name, line ?? p.Tome.Line, rows);
                return;
            case "brasa":
                if (!SmithOpen) { rows.Add(new(false, "sair", "Sair", "", true)); Hud.ShowTalk(p.Brasa.Name, line ?? p.Brasa.Embers, rows); return; }
                var ready = VillageOrders.Where(o => OrderIsReady(o)).ToList();
                foreach (var o in ready) rows.Add(new(false, "brasa:retirar:" + o.Model, $"Levar a encomenda: {Catalog.Get(o.Model).Name}", "Já está paga. Sai com a grade sorteada agora.", true));
                rows.Add(new(false, "brasa:oficina", "Consertar ou encomendar", "Os consertos e as encomendas, com preço e materiais antes de aceitar.", true));
                foreach (var od in VillageData.Smith.Orders.Where(o => o.Hint.Length > 0))
                    rows.Add(new(false, "brasa:onde:" + od.Id, $"Onde acho o material para {Catalog.Get(od.Id).Name}?", "", true));
                rows.Add(new(false, "sair", "Sair", "", true));
                Hud.ShowTalk(p.Brasa.Name, line ?? (ready.Count > 0 ? p.Brasa.Ready : p.Brasa.Line), rows);
                return;
        }
        Hud.ShowTalk(null);
    }

    private void CloseTalk()
    {
        Hud.ShowTalk(null);
        _talkWho = null;
        if (!Hud.InventoryOpen) { Player.InputLocked = false; Player.ReleaseGuard(); }
    }

    // an option chosen
    private void TalkChoose(int index)
    {
        if (_talkWho is not { } who || index < 0 || index >= Hud.TalkRows.Count) return;
        string id = Hud.TalkRows[index].Id;
        if (id == "sair") { CloseTalk(); return; }
        if (id == "lumi:loja") { CloseTalk(); OpenVillageStation("loja"); return; }
        if (id == "brasa:oficina") { CloseTalk(); OpenVillageStation("oficina"); return; }
        if (id == "tome:perguntar")
        {
            var t = VillageData.People.Tome;
            if (_villageHeard.Add("tome_pista"))
            {
                var tn = _villageNpcs.FirstOrDefault(n => n.Who == "tome");
                AddClue("cais-tome-vibora", VillageData.Texts.TomeClueNote, tn?.GlobalPosition ?? Player.GlobalPosition);
                Hud.Toast("Anotado no caderno do mapa.");
            }
            ShowTalkOf(who, t.Clue);
            return;
        }
        if (id.StartsWith("brasa:onde:")) { ShowTalkOf(who, VillageData.Smith.Order(id["brasa:onde:".Length..])?.Hint ?? ""); return; }
        if (id.StartsWith("brasa:retirar:")) { PickUpOrder(id["brasa:retirar:".Length..]); ShowTalkOf(who, null); return; }
    }

    // ------------------------------------------------------------------ the stall's and the workshop's lists (in the bag)

    private void OpenVillageStation(string station)
    {
        if (Hud.SheetOpen) ToggleSheet();
        _cookFire = null;
        _villageStation = station;
        _smithArmed = 0;
        Hud.Bag.ActiveTab = System.Math.Max(0, System.Array.FindIndex(BagRules.Tabs, t => t.Id == "fabricacao"));
        Hud.SetRows(new());
        RefreshRows();
        if (!Hud.InventoryOpen) { Hud.ShowInventory(true); Player.InputLocked = true; }
    }

    // the rows of the open station
    private List<PlainsHud.Row> VillageRows() => _villageStation == "oficina" ? SmithRows() : ShopRows();

    private string ItemName(string item) => Catalog.Get(item).Name;

    // Tia Lumi's list: what she buys from the bag, then what she sells, each with the balance before and after
    private List<PlainsHud.Row> ShopRows()
    {
        var shop = VillageData.Shop;
        var rows = new List<PlainsHud.Row>();
        bool open = ShopOpen;
        int coins = Wallet.Coins;
        bool first = true;
        foreach (var (item, count) in Inventory.Entries.ToList())
        {
            if (!shop.Buys.TryGetValue(item, out int price) || price <= 0) continue;
            var lines = new List<PlainsHud.BagLine>
            {
                new($"Vender 1 {ItemName(item)}: recebe {VillageRules.Coins(price)}", PlainsHud.BagLineKind.Head),
                new($"Saldo {coins} → {coins + price}", PlainsHud.BagLineKind.Better),
                new($"Fica com {count - 1} na bolsa", PlainsHud.BagLineKind.Plain),
                new("A venda não abastece a barraca.", PlainsHud.BagLineKind.Plain),
            };
            rows.Add(new PlainsHud.Row(false, "vila:vender:" + item, $"{ItemName(item)} ×{count} → {VillageRules.Coins(price)} cada", Catalog.Get(item).Description, open, first ? "Vender" : "",
                Icon: item, Count: count, Action: "Vender 1", Name: $"Vender {ItemName(item)}", Need: open ? "" : "A barraca está fechada.", Lines: lines));
            first = false;
        }
        if (first) rows.Add(new PlainsHud.Row(false, "vila:nada", "Nada que Tia Lumi compre: peles, couros, carne crua, presas, tendões, ervas e raízes.", "Ela compra só materiais comuns.", false, "Vender"));
        first = true;
        foreach (var s in shop.Sells)
        {
            int stock = VillageStock.GetValueOrDefault(s.Item);
            string refusal = VillageRules.BuyRefusal(s, stock, coins, open);
            var lines = new List<PlainsHud.BagLine>
            {
                new($"Comprar 1 {ItemName(s.Item)}: paga {VillageRules.Coins(s.Price)}", PlainsHud.BagLineKind.Head),
                coins >= s.Price ? new($"Saldo {coins} → {coins - s.Price}", PlainsHud.BagLineKind.Worse) : new(VillageRules.Short(s.Price - coins), PlainsHud.BagLineKind.Missing),
                new(stock > 0 ? $"Na barraca: {stock}" : "Acabou por hoje.", stock > 0 ? PlainsHud.BagLineKind.Ok : PlainsHud.BagLineKind.Missing),
                new($"Tem na bolsa: {Inventory.Count(s.Item)}", PlainsHud.BagLineKind.Plain),
            };
            if (s.RestockDawns > 0) lines.Add(new(VillageBackOn.TryGetValue(s.Item, out int due) ? $"Volta à barraca em {due - VillageDawns} amanhecer(es)." : $"Depois de comprada, volta no {s.RestockDawns}º amanhecer.", PlainsHud.BagLineKind.Plain));
            else lines.Add(new($"Reposta até {s.Stock} a cada amanhecer.", PlainsHud.BagLineKind.Plain));
            rows.Add(new PlainsHud.Row(false, "vila:comprar:" + s.Item, $"{ItemName(s.Item)} · {VillageRules.Coins(s.Price)} · estoque {stock}", Catalog.Get(s.Item).Description, refusal.Length == 0, first ? "Comprar" : "",
                Icon: s.Item, Count: stock, Action: "Comprar 1", Name: $"Comprar {ItemName(s.Item)}", Need: refusal, Lines: lines));
            first = false;
        }
        return rows;
    }

    // Mestre Brasa's list: the orders ready, the repairs (each unit), the orders
    private List<PlainsHud.Row> SmithRows()
    {
        var smith = VillageData.Smith;
        var rows = new List<PlainsHud.Row>();
        bool open = SmithOpen;
        int coins = Wallet.Coins;
        string closed = open ? "" : "A forja dorme na brasa: volte às 6h.";
        bool first = true;
        foreach (var o in VillageOrders.Where(OrderIsReady).ToList())
        {
            rows.Add(new PlainsHud.Row(false, "vila:retirar:" + o.Model, $"Levar {ItemName(o.Model)} (paga)", Catalog.Get(o.Model).Description, open, first ? "Retirar" : "",
                Icon: o.Model, Count: 1, Action: "Levar", Name: $"Levar {ItemName(o.Model)}", Need: closed,
                Lines: new List<PlainsHud.BagLine> { new("Pronta. Já foi paga.", PlainsHud.BagLineKind.Ok), new("A grade é sorteada uma vez, ao levar.", PlainsHud.BagLineKind.Plain) }));
            first = false;
        }
        first = true;
        foreach (var u in Units.All.Where(u => Catalog.Get(u.Id).Durability is { Consumable: false, Repair.Item.Length: > 0 }).OrderBy(u => u.Fraction).ToList())
        {
            var d = Catalog.Get(u.Id);
            var r = d.Durability!.Repair!;
            var p = DurabilityRules.PreviewWithBonus(u, DurRules, r.Restores, smith.RepairBonus, whetstone: false);
            int fee = RepairFee(d);
            int have = Inventory.Count(r.Item);
            string where = u.Uid == HandUnit && d.Id == EquippedItem ? " (na mão)" : WornUnit(d.Wear?.Slot ?? "")?.Uid == u.Uid ? " (vestindo)" : "";
            var lines = new List<PlainsHud.BagLine> { new($"Consertar: {UnitName(u)}{where}", PlainsHud.BagLineKind.Head) };
            string need = closed;
            bool baseEnd = p.Destroys && d.Base;
            if (p.Full) { lines.Add(new("Inteira: nada a consertar (não cobra nada).", PlainsHud.BagLineKind.Plain)); need = "Inteira: nada a consertar."; }
            else
            {
                lines.Add(new($"{(have >= r.Count ? "✓" : "✗")} {r.Count} {ItemName(r.Item)}: tenho {have}", have >= r.Count ? PlainsHud.BagLineKind.Ok : PlainsHud.BagLineKind.Missing));
                lines.Add(new($"{(coins >= fee ? "✓" : "✗")} Mão de obra {VillageRules.Coins(fee)}: tenho {coins}{(coins >= fee ? "" : " (" + VillageRules.Short(fee - coins) + ")")}", coins >= fee ? PlainsHud.BagLineKind.Ok : PlainsHud.BagLineKind.Missing));
                if (p.Destroys)
                {
                    lines.Add(new($"✗ Aviso: o máximo desta unidade vai a 0 ({p.MaxBefore} − {p.Loss}). A peça se desfaz, e o material e a mão de obra se perdem.", PlainsHud.BagLineKind.Missing));
                    if (baseEnd) lines.Add(new($"{d.Name} fica com você: não aceita o conserto que a desfaria.", PlainsHud.BagLineKind.Missing));
                    else lines.Add(new(_smithArmed == u.Uid ? "Confirme de novo para consertar mesmo assim." : "Primeiro toque: aviso. Segundo: conserta mesmo assim.", PlainsHud.BagLineKind.Plain));
                }
                else
                {
                    int pct = (int)System.Math.Round((DurRules.RepairLossFirst + DurRules.RepairLossStep * u.Repairs) * 100);
                    lines.Add(new($"Durabilidade {p.DurBefore}/{p.MaxBefore} → {p.DurAfter}/{p.MaxAfter} (+{p.Gain})", PlainsHud.BagLineKind.Better));
                    lines.Add(new($"Máximo {p.MaxBefore} → {p.MaxAfter} (−{p.Loss}: {u.Repairs + 1}º conserto, {pct}% do original {u.Orig})", PlainsHud.BagLineKind.Worse));
                    lines.Add(new($"Mestre Brasa: o material rende +{smith.RepairBonus * 100:0}% ({r.Restores} → {System.Math.Round(r.Restores * (1 + smith.RepairBonus), System.MidpointRounding.AwayFromZero)}). Grade e propriedades ficam.", PlainsHud.BagLineKind.Plain));
                }
                lines.Add(new("Não dá prática de Fabricação.", PlainsHud.BagLineKind.Plain));
                need = need.Length > 0 ? need : baseEnd ? $"{d.Name} não aceita mais consertos." : have < r.Count ? $"Falta: {r.Count - have} {ItemName(r.Item)}" : coins < fee ? VillageRules.Short(fee - coins) + "." : "";
            }
            string result = p.Full ? "inteira" : p.Destroys ? "se desfaz" : $"{p.DurAfter}/{p.MaxAfter}";
            rows.Add(new PlainsHud.Row(false, $"vila:conserto:{u.Uid}", $"Consertar {UnitName(u)}: {p.DurBefore}/{p.MaxBefore} → {result} · {r.Count} {ItemName(r.Item)} + {VillageRules.Coins(fee)}",
                $"{d.Name}: {d.Description}", need.Length == 0, first ? "Consertar" : "", Icon: u.Id, Action: p.Destroys && _smithArmed == u.Uid ? $"Consertar mesmo assim · {fee}" : "Consertar",
                Name: $"Consertar {UnitName(u)}", Need: need, Lines: lines, Wear: u.Fraction, Broken: u.Broken));
            first = false;
        }
        if (first) rows.Add(new PlainsHud.Row(false, "vila:nada", "Nenhuma peça com durabilidade na bolsa.", "", false, "Consertar"));
        first = true;
        foreach (var od in smith.Orders)
        {
            var o = Catalog.Get(od.Id);
            var mine = VillageOrders.FirstOrDefault(x => x.Model == od.Id);
            string missing = VillageRules.Missing(od, Inventory.Count, ItemName);
            var lines = new List<PlainsHud.BagLine> { new($"Encomendar: {o.Name}", PlainsHud.BagLineKind.Head) };
            foreach (var (item, n) in od.Inputs)
                lines.Add(new($"{(Inventory.Count(item) >= n ? "✓" : "✗")} {n} {ItemName(item)}: tenho {Inventory.Count(item)}", Inventory.Count(item) >= n ? PlainsHud.BagLineKind.Ok : PlainsHud.BagLineKind.Missing));
            lines.Add(new($"{(coins >= od.Fee ? "✓" : "✗")} Mão de obra {VillageRules.Coins(od.Fee)}: tenho {coins}", coins >= od.Fee ? PlainsHud.BagLineKind.Ok : PlainsHud.BagLineKind.Missing));
            lines.Add(new("Paga uma vez, ao aceitar. Fica pronta no próximo amanhecer.", PlainsHud.BagLineKind.Plain));
            if (o.Durability is { } dur) lines.Add(new($"Sai com durabilidade {dur.Max}/{dur.Max}; a grade é sorteada ao levar. Não dá prática de Fabricação.", PlainsHud.BagLineKind.Plain));
            if (od.Hint.Length > 0) lines.Add(new(od.Hint, PlainsHud.BagLineKind.Plain));
            string need = mine != null ? (OrderIsReady(mine) ? "Pronta: leve na lista de cima." : "Já encomendada: fica pronta ao amanhecer.")
                : closed.Length > 0 ? closed : missing.Length > 0 ? "Falta: " + missing : coins < od.Fee ? VillageRules.Short(od.Fee - coins) + "." : "";
            string inputs = string.Join(", ", od.Inputs.Select(kv => $"{kv.Value} {ItemName(kv.Key)}"));
            rows.Add(new PlainsHud.Row(false, "vila:encomenda:" + od.Id, $"{o.Name} · {VillageRules.Coins(od.Fee)} + {inputs}", o.Description, need.Length == 0, first ? "Encomendar" : "",
                Icon: od.Id, Count: 1, Action: "Encomendar", Name: $"Encomendar {o.Name}", Need: need, Lines: lines));
            first = false;
        }
        return rows;
    }

    // the repair's labour: by the piece's material (rare: jade, obsidian, Casca-de-Ferro leather), not by its grade
    private int RepairFee(ItemDef d) => VillageData.Smith.RareMaterials.Contains(d.Material) ? VillageData.Smith.RepairFeeRare : VillageData.Smith.RepairFeeCommon;

    private bool OrderIsReady(VillageOrder o) => VillageRules.OrderReady(o.OrderedOn, VillageData.Smith.Order(o.Model)?.ReadyDawns ?? 1, VillageDawns);

    // a row of the stall's or the workshop's list
    private void VillageAction(string id)
    {
        if (id.StartsWith("vila:vender:")) SellToLumi(id["vila:vender:".Length..]);
        else if (id.StartsWith("vila:comprar:")) BuyFromLumi(id["vila:comprar:".Length..]);
        else if (id.StartsWith("vila:conserto:") && int.TryParse(id["vila:conserto:".Length..], out int uid)) RepairAtSmith(uid);
        else if (id.StartsWith("vila:encomenda:")) PlaceOrder(id["vila:encomenda:".Length..]);
        else if (id.StartsWith("vila:retirar:")) PickUpOrder(id["vila:retirar:".Length..]);
        if (!id.StartsWith("vila:conserto:")) _smithArmed = 0;
        RefreshRows();
    }

    /// <summary>T15: sells one unit to Tia Lumi (checked: open, she buys it, it is in the bag). Returns true when sold.</summary>
    public bool SellToLumi(string item)
    {
        if (!ShopOpen) { Hud.Toast(VillageData.People.Lumi.Closed); return false; }
        if (!VillageData.Shop.Buys.TryGetValue(item, out int price) || price <= 0) { Hud.Toast("Tia Lumi não compra isso."); return false; }
        if (Inventory.Count(item) <= 0) { Hud.Toast($"Não há {ItemName(item)} na bolsa."); return false; }
        Inventory.Remove(item, 1);
        int total = Wallet.Receive(price);
        Sfx?.Play("pickup");
        Hud.Toast($"Vendeu 1 {ItemName(item)}: +{VillageRules.Coins(price)} (tem {total}).");
        return true;
    }

    /// <summary>T15: buys one unit from Tia Lumi (checked first: open, in stock, the balance). Returns true when bought.</summary>
    public bool BuyFromLumi(string item)
    {
        var s = VillageData.Shop.Sells.FirstOrDefault(x => x.Item == item);
        if (s == null) return false;
        string refusal = VillageRules.BuyRefusal(s, VillageStock.GetValueOrDefault(item), Wallet.Coins, ShopOpen);
        if (refusal.Length > 0) { Hud.Toast(refusal); return false; }
        if (!Wallet.Spend(s.Price, out string why)) { Hud.Toast(why); return false; }
        VillageStock[item] = VillageStock.GetValueOrDefault(item) - 1;
        if (s.RestockDawns > 0) VillageBackOn[item] = VillageDawns + s.RestockDawns;
        AddItem(item, 1);
        Sfx?.Play("pickup");
        Hud.Toast($"Comprou 1 {ItemName(item)}: −{VillageRules.Coins(s.Price)} (tem {Wallet.Coins}).");
        return true;
    }

    /// <summary>
    /// T15: Mestre Brasa repairs a unit by the T18b rule (the maximum lowered first; the material restores 50% more than its
    /// base, up to the new maximum; grade and properties kept; the repair count shared with the fire). Everything is checked
    /// before anything is spent; a full unit is refused without charge; a repair that would undo the piece is warned on the
    /// first press and done on the second. No Fabricação practice. Returns true when it was repaired (or undone).
    /// </summary>
    public bool RepairAtSmith(int uid)
    {
        var u = Units.Get(uid);
        if (u == null || Catalog.Get(u.Id).Durability is not { Repair: { Item.Length: > 0 } r }) return false;
        var d = Catalog.Get(u.Id);
        if (!SmithOpen) { Hud.Toast(VillageData.People.Brasa.Embers); return false; }
        var p = DurabilityRules.PreviewWithBonus(u, DurRules, r.Restores, VillageData.Smith.RepairBonus, whetstone: false);
        if (p.Full) { Hud.Toast($"{UnitName(u)} está inteira: nada a consertar. Não cobrei nada."); return false; }
        if (p.Destroys && d.Base) { Hud.Toast($"{UnitName(u)} fica com você: não aceita o conserto que a desfaria."); return false; }
        int fee = RepairFee(d);
        if (Inventory.Count(r.Item) < r.Count) { Hud.Toast($"Falta: {r.Count - Inventory.Count(r.Item)} {ItemName(r.Item)}. A peça, o material e o saldo ficam como estão."); return false; }
        if (Wallet.Coins < fee) { Hud.Toast($"{VillageRules.Short(fee - Wallet.Coins)}. A peça, o material e o saldo ficam como estão."); return false; }
        if (p.Destroys && _smithArmed != uid)
        {
            _smithArmed = uid;
            Hud.Toast($"Aviso: {UnitName(u)} chegou ao fim. O conserto leva o máximo a 0, e a peça se desfaz. Confirme de novo para consertar mesmo assim.", important: true);
            return false;
        }
        _smithArmed = 0;
        string name = UnitName(u);
        Inventory.Remove(r.Item, r.Count);
        Wallet.Spend(fee, out _);
        string spent = $"{r.Count} {ItemName(r.Item)} + {VillageRules.Coins(fee)}";
        if (p.Destroys)
        {
            bool wasHand = u.Uid == HandUnit;
            Units.Remove(u.Uid);
            Inventory.Remove(u.Id);
            if (wasHand && Inventory.Count(u.Id) <= 0) Equip("");
            ApplyWear();
            Sfx?.Play("parry");
            Hud.Toast($"{name} não aguentou mais um conserto e se desfez ({spent}).", important: true);
        }
        else
        {
            DurabilityRules.Apply(u, p);
            Sfx?.Play("pickup");
            Hud.Toast($"Mestre Brasa consertou {name}: {p.DurBefore} → {p.DurAfter}/{p.MaxAfter} (máximo −{p.Loss}; {spent}).");
            ApplyStats(); // T18c: a repaired piece gives its bonus again
        }
        RefreshQuickBar();
        return true;
    }

    /// <summary>
    /// T15: orders a piece from Mestre Brasa: at most one per model (counting one ready and not taken), the materials and the
    /// labour checked before anything is taken, then charged once. Ready at the next dawn. Returns true when accepted.
    /// </summary>
    public bool PlaceOrder(string model)
    {
        var od = VillageData.Smith.Order(model);
        if (od == null) return false;
        if (!SmithOpen) { Hud.Toast(VillageData.People.Brasa.Embers); return false; }
        if (VillageOrders.Any(o => o.Model == model)) { Hud.Toast($"{ItemName(model)} já está encomendada."); return false; }
        string missing = VillageRules.Missing(od, Inventory.Count, ItemName);
        if (missing.Length > 0) { Hud.Toast($"Falta: {missing}. Saldo e materiais ficam como estão."); return false; }
        if (Wallet.Coins < od.Fee) { Hud.Toast($"{VillageRules.Short(od.Fee - Wallet.Coins)}. Saldo e materiais ficam como estão."); return false; }
        if (!Wallet.Spend(od.Fee, out string why)) { Hud.Toast(why); return false; }
        foreach (var (item, n) in od.Inputs) Inventory.Remove(item, n);
        VillageOrders.Add(new VillageOrder { Model = model, OrderedOn = VillageDawns, Paid = od.Fee });
        Sfx?.Play("pickup");
        Hud.Toast($"Encomendou {ItemName(model)} (−{VillageRules.Coins(od.Fee)}, tem {Wallet.Coins}). Fica pronta no próximo amanhecer.");
        return true;
    }

    /// <summary>
    /// T15: takes a ready order: one unit made now (its rarity rolled once, as any piece born), the order removed. The bag has
    /// no limit today; were it full, the order would stay ready with Brasa. Returns true when taken.
    /// </summary>
    public bool PickUpOrder(string model)
    {
        var o = VillageOrders.FirstOrDefault(x => x.Model == model);
        if (o == null || !OrderIsReady(o)) { Hud.Toast("Ainda não está pronta: volte depois do amanhecer."); return false; }
        if (!SmithOpen) { Hud.Toast(VillageData.People.Brasa.Embers); return false; }
        if (!BagFits(model)) { Hud.Toast("A bolsa não tem lugar: a encomenda fica pronta com Brasa."); return false; }
        VillageOrders.Remove(o);
        int before = Units.Of(model).Select(u => u.Uid).DefaultIfEmpty(0).Max();
        AddItem(model, 1);
        var made = Units.Of(model).Where(u => u.Uid > before).OrderBy(u => u.Uid).LastOrDefault();
        Sfx?.Play("win");
        Hud.Toast($"Levou {(made != null ? UnitName(made) : ItemName(model))}{(made != null ? $" ({made.Shown}/{made.Max})" : "")}.", important: true);
        RefreshQuickBar();
        return true;
    }

    // the bag holds any number of things today (no capacity rule); the check stays for when it has one
    private static bool BagFits(string item) => item.Length > 0;

    // ------------------------------------------------------------------ the Galeria's shortcut

    /// <summary>T15: the Galeria de elementos' sign to the village (next to the Sulco's door). Nothing when this seed has no village.</summary>
    private void SetupTestVillage()
    {
        if (Gen.Village is null) return;
        var at = TestAreaPixel(TestArea.Position.X + 18, TestArea.Position.Y + 4);
        var sign = new VillageSign { Text = VillageData.Texts.GallerySign, Position = at, Name = "Mapa_vila" };
        World.Objects.AddChild(sign);
        Title("T15 — CAIS DA LANTERNA: E na placa leva ao portão norte da vila desta semente (a mesma da campanha) · dados: plains_vilarejo.json · desenho: src/Elements/Vilarejo/*Art.cs",
            at + new Vector2(-360, -70));
    }

    // E on the sign: to the north gate, outside, facing the village
    private bool UseVillageSign(VillageSign s)
    {
        if (Gen.Village is not { } v) return false;
        Player.GlobalPosition = v.GatePixel + new Vector2(0, -40);
        World.UpdateAround(Player.GlobalPosition);
        Player.GetNode<Camera2D>("Camera").ResetSmoothing();
        Hud.Toast($"Portão norte do {VillageData.Name}. A lanterna da margem fica atrás, junto ao riacho.");
        return true;
    }
}
