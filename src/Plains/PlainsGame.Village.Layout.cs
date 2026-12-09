using System.Collections.Generic;
using System.Linq;
using Godot;
using SpiritOfMurin.Elements;
using SpiritOfMurin.Game;
using SpiritOfMurin.Items;
using SpiritOfMurin.Save;

namespace SpiritOfMurin.Plains;

public partial class PlainsGame
{
    // ------------------------------------------------------------------ the pieces

    /// <summary>T15: builds the village's nodes (after the world is set up) and wires the safety inside the fence.</summary>
    private void BuildVillage()
    {
        foreach (var n in _villageNodes) if (IsInstanceValid(n)) n.QueueFree();
        foreach (var node in _villageNodes)
            if (IsInstanceValid(node) && node.GetParent() is { } parent) parent.RemoveChild(node);
        _villageNodes.Clear(); _villageLights.Clear(); _villageNpcs.Clear();
        _caisHandles.Clear();
        _caisEditRoot = null;
        _jucaVillageRoute = System.Array.Empty<Vector2>();
        _villageDeck = default;
        Player.OffenseBlocked = () => InVillageRoom || (!InCave && IsInsideVillageFootprint(Player.GlobalPosition));
        if (Gen.Village is not { } v) return;
        bool compact = v.Fence.Size.Y <= 21 && VillageData.LegacyLayout != null;
        var L = VillageData.LayoutForHeight(v.Fence.Size.Y);
        var square = L.Square;
        bool useRaster = square != null && CaisRasterPreviewArt.Requested;
        int ts = Gen.Settings.TileSize;
        float W = v.Fence.Size.X * ts, H = v.Fence.Size.Y * ts;
        var corner = v.FencePixel(ts);
        var origin = v.East ? corner + new Vector2(W, 0) : corner;
        var scale = v.East ? new Vector2(-1, 1) : Vector2.One;
        Vector2 ToWorld(Vector2 local) => corner + new Vector2(v.East ? W - local.X : local.X, local.Y);
        Rect2 WorldFacing(Rect2 local) => v.East
            ? new Rect2(W - local.End.X, local.Position.Y, local.Size.X, local.Size.Y)
            : local;
        Vector2 P(float[] a, float dx = 0, float dy = 0) => new((a.Length > 0 ? a[0] : 0) + dx, (a.Length > 1 ? a[1] : 0) + dy);

        var pieces = new Node2D { Name = "CaisDaLanterna", YSortEnabled = true, Position = origin, Scale = scale };
        World.Objects.AddChild(pieces);
        _villageNodes.Add(pieces);
        if (square != null && CaisEditorAllowed)
        {
            _caisEditRoot = pieces;
            _caisEditBounds = new Rect2(12, 14, W - 24, H - 28);
        }
        var bodies = new Node2D { Name = "CaisDaLanterna_Cercas", Position = corner };
        GetNode<Node2D>("World").AddChild(bodies);
        _villageNodes.Add(bodies);
        var groundHolder = new Node2D { Name = "CaisDaLanterna_Chao", Position = origin, Scale = scale, ZIndex = -4 };
        GetNode<Node2D>("World").AddChild(groundHolder);
        _villageNodes.Add(groundHolder);

        int bi = 0;
        void Body(Rect2 r, bool walls)
        {
            if (r.Size.X <= 0 || r.Size.Y <= 0) return;
            var f = WorldFacing(r);
            // the fences and the pieces stop everything; the openings (gate, dock) only the animals (the water layer)
            var b = new StaticBody2D { Name = $"Corpo{bi++}", CollisionLayer = walls ? 1u | PlainsWorld.WaterLayer : PlainsWorld.WaterLayer, CollisionMask = 0 };
            b.AddChild(new CollisionShape2D { Shape = new RectangleShape2D { Size = f.Size }, Position = f.GetCenter() });
            bodies.AddChild(b);
        }
        VillagePiece Piece(VillagePiece.PieceKind k, Vector2 pos, Vector2 art, Vector2 size = default, bool rasterSample = false, bool fishStall = false)
        {
            var p = new VillagePiece
            {
                Kind = k, Position = pos, Art = art, Size = size, Look = _villageLook, Name = k.ToString(),
                FishStall = fishStall,
                RasterArtwork = useRaster && rasterSample ? CaisRasterPreviewArt.Load(k, fishStall) : null
            };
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
        Piece(VillagePiece.PieceKind.FenceH, new Vector2(side, fy), Vector2.Zero, new Vector2(gx - side, 0), rasterSample: true);
        Piece(VillagePiece.PieceKind.FenceH, new Vector2(gx + gw, fy), Vector2.Zero, new Vector2(W - side - gx - gw, 0), rasterSample: true);
        AddGate(gx, fy, gw);
        void AddGate(float left, float y, float width)
        {
            var piece = Piece(VillagePiece.PieceKind.Gate, new Vector2(left, y), Vector2.Zero, new Vector2(width, 0), rasterSample: true);
            if (piece.RasterArtwork == null) return;
            const float foldedLeaf = 17f;
            Body(new Rect2(left, y - 6, foldedLeaf, 8), true);
            Body(new Rect2(left + width - foldedLeaf, y - 6, foldedLeaf, 8), true);
        }
        float southGate = square?.SouthExit ?? 335f;
        float halfOpening = square != null ? gw / 2 : 17f;
        void AddSouthFence(float from, float to)
        {
            Piece(VillagePiece.PieceKind.FenceH, new Vector2(from, sy), Vector2.Zero, new Vector2(to - from, 0), rasterSample: true);
            Body(new Rect2(from, sy - 6, to - from, 8), true);
        }
        if (compact) AddSouthFence(side, W - side);
        else
        {
            AddSouthFence(side, southGate - halfOpening);
            AddSouthFence(southGate + halfOpening, W - side);
            Body(new Rect2(southGate - halfOpening, sy - 6, 2 * halfOpening, 8), false);
            if (square != null)
                AddGate(southGate - halfOpening, sy, 2 * halfOpening);
        }
        Body(new Rect2(side, fy - 6, gx - side, 8), true);
        Body(new Rect2(gx + gw, fy - 6, W - side - gx - gw, 8), true);
        Body(new Rect2(gx, fy - 6, gw, 8), false);
        Body(new Rect2(side - 4, fy, 8, sy - fy), true);
        float openTop = dockY - 10, openBottom = dockY + dockW + 10;
        Body(new Rect2(W - side - 4, fy, 8, openTop - fy), true);
        Body(new Rect2(W - side - 4, openTop, 8, openBottom - openTop), false);
        float animalRight = W - side;
        bool OnDryLand(Vector2 local) => Gen.DepthAtPixel(ToWorld(local)) is WaterDepth.Land or WaterDepth.Bank;
        if (square != null)
        {
            const float extension = 140f;
            for (float x = animalRight + 8; x <= W - side + extension; x += 8)
            {
                bool dry = true;
                for (float y = AnimalYardTop; y <= AnimalYardBottom + 6; y += 6)
                    dry &= OnDryLand(new Vector2(x + 6, Mathf.Min(y, AnimalYardBottom)));
                if (!dry) break;
                animalRight = x;
            }
        }
        bool extendedPens = animalRight > W - side;
        AddEastSide(openBottom, extendedPens ? AnimalYardTop : sy);
        if (extendedPens) AddEastSide(AnimalYardBottom, sy);
        void AddEastSide(float from, float to)
            => Body(new Rect2(W - side - 4, from, 8, to - from), true);

        // the ground: paths, the side fences, the dock and the boat
        float dockLen = (v.East ? v.Fence.Position.X - v.DockFrom : v.DockTo + 1 - v.Fence.End.X) * ts + side;
        var well = P(L.Well);
        var ground = new VillageGround
        {
            Name = "Chao", Dock = new Rect2(W - side, dockY, dockLen, dockW),
            Boat = new Vector2(W - side + dockLen - 40, dockY + dockW + 6),
            Plaza = square == null ? new Rect2(well.X - 78, well.Y - 46, 156, 96) : default
        };
        if (useRaster)
        {
            ground.RasterFences = true;
            ground.DockPlanks = CaisRasterPreviewArt.LoadFile("pier-tabuas-v2.png") ?? CaisRasterPreviewArt.LoadFile("pier-tabuas.png");
            ground.PlazaArtwork = CaisRasterPreviewArt.LoadFile("praca-lajes.png");
            ground.BoatArtwork = CaisRasterPreviewArt.LoadFile("barco-v2.png") ?? CaisRasterPreviewArt.LoadFile("barco.png");
        }
        var deck = WorldFacing(ground.Dock);
        _villageDeck = new Rect2(corner + deck.Position, deck.Size);
        // Moor the boat beside the deck using the waterline on the boat's own row.
        float mooringY = dockY + dockW + 9;
        int mooringRow = Gen.TileOfPixel(ToWorld(new Vector2(0, mooringY))).Y;
        float middle = Gen.CreekX(mooringRow) * ts - corner.X;
        if (v.East) middle = W - middle;
        float waterHalf = Gen.CreekReachAt(mooringRow).HalfWidth * ts;
        float minBoat = middle - waterHalf + 5;
        float maxBoat = middle + waterHalf - 35;
        if (minBoat <= maxBoat)
            ground.Boat = new Vector2(Mathf.Clamp(ground.Dock.End.X - 36, minBoat, maxBoat), mooringY);
        var originalStall = P(L.Stall);
        var st = square == null ? originalStall : CaisPosition("lumi", originalStall);
        var fishStall = square == null ? new Vector2(W - side - 140, dockY + 86) : CaisPosition("mei", new(553, 514));
        var gate = new Vector2(gx + gw / 2f, fy);
        float quay = ground.Dock.GetCenter().Y;
        _jucaVillageRoute = (square is { } walk
            ? new[] { gate, new(gate.X, quay), new(walk.WestStreet, quay),
                new(walk.WestStreet, walk.SouthAvenue), new(walk.EastStreet, walk.SouthAvenue), new(walk.EastStreet, quay) }
            : new[] { gate, new(gate.X, quay), new(ground.Dock.Position.X - 32, quay) })
            .Select(ToWorld).ToArray();
        var smithDoor = P(L.Workshop) + new Vector2(39, 66);
        Rect2? shoreWarehouse = useRaster ? FindCaisShoreWarehouse(ground,
            OnDryLand) : null;
        if (square != null)
            BuildVillageSquarePaths(ground, L, square, gate, sy, well, smithDoor, st, fishStall, shoreWarehouse.HasValue);
        else
            BuildVillagePaths(ground, L, gate, W - side, sy, dockY, well, smithDoor, P(L.Stall), compact);
        ground.SideFences.Add(new Vector3(side, fy, sy));
        ground.SideFences.Add(new Vector3(W - side, fy, openTop));
        ground.SideFences.Add(new Vector3(W - side, openBottom, extendedPens ? AnimalYardTop : sy));
        if (extendedPens) ground.SideFences.Add(new Vector3(W - side, AnimalYardBottom, sy));
        groundHolder.AddChild(ground);

        if (square != null)
            BuildLargerCais(pieces, ground, square, well, dockY, sy, useRaster, shoreWarehouse, rect => Body(rect, true));
        else if (!compact)
            BuildVillagePublicSpace(pieces, ground, dockY, rect => Body(rect, true));

        // the lanterns: the first sign on the bank (outside), the gate's and the dock's
        var shoulderPole = VillageShoulder(v.LanternPixel, ts) - corner;
        if (v.East) shoulderPole.X = W - shoulderPole.X;
        var lampSites = new List<Vector2> { shoulderPole, P(L.GateLantern), P(L.DockLantern) };
        if (square != null)
            lampSites.AddRange(new Vector2[]
            {
                new(498, 146), new(560, 146),
                new(277, 296), new(327, 258),
                new(371, 310), new(418, 308), new(614, 303), new(660, 303),
                new(889, 258), new(803, 490),
                new(91, 582), new(96, 624),
                new(369, 587), new(414, 590), new(614, 584), new(656, 622),
                new(southGate - 40, sy - 12), new(southGate + 37, sy - 12)
            });
        for (int i = 0; i < lampSites.Count; i++)
        {
            string id = $"poste-{i}";
            Vector2 at = square == null ? lampSites[i] : CaisPosition(id, lampSites[i]);
            MountDecoration(id, "poste", at);
        }
        if (square != null)
            foreach (var (id, placement) in CaisEdits)
                if (id.StartsWith("novo-", System.StringComparison.Ordinal))
                    MountDecoration(id, placement.Kind, new(placement.X, placement.Y));

        void MountDecoration(string id, string kind, Vector2 at) =>
            MountCaisDecoration(pieces, _villageLook, id, kind, at, useRaster, rect => Body(rect, true),
                pole => Light(pole, new(7.5f, -24), lights.LanternRadius, lights.LanternColor, "lanterna"));

        // Brasa's workshop (north-west): the shed sorts at its eaves so the forge, the anvil and Brasa draw over its inside
        var ws = P(L.Workshop);
        Piece(VillagePiece.PieceKind.Workshop, ws + new Vector2(0, 22), new Vector2(0, -22), rasterSample: true);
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

        // the houses (0 = front/south, 1 = back/north, 2 = side/west) and the well
        for (int i = 0; i < L.Houses.Count; i++)
        {
            var h = L.Houses[i];
            if (h.Length < 4) continue;
            int facing = h.Length > 5 ? (int)h[5] : 0;
            bool tiled = h.Length > 4 && h[4] >= 1;
            var house = Piece(VillagePiece.PieceKind.House,
                new Vector2(h[0], h[1] + h[3]), new Vector2(0, -h[3]), new Vector2(h[2], h[3]));
            if (useRaster) house.RasterArtwork = CaisRasterPreviewArt.LoadHouse(facing, tiled, i);
            house.Tiled = tiled;
            house.Facing = facing;
            house.LitWindow = L.LitWindows.Contains(i);

            Vector2 door = facing switch
            {
                1 => new Vector2(h[0] + h[2] / 2f, h[1] - 4f),             // porta virada para a avenida norte
                2 => new Vector2(h[0] - 4f, h[1] + h[3] * 0.62f),          // porta virada para a rua oeste (costas para o curral)
                _ => new Vector2(h[0] + h[2] / 2f, h[1] + h[3] + 2f)       // porta frontal padrÃ£o (sul)
            };

            Vector2 exitDirection = facing switch
            {
                1 => Vector2.Up,
                2 => v.East ? Vector2.Right : Vector2.Left,
                _ => Vector2.Down
            };
            string? resident = i < L.HouseResidents.Length ? L.HouseResidents[i] : null;
            _villageNodes.Add(AddVillageDoor(World.Objects, "Entrar na residÃªncia", ToWorld(door),
                () => EnterVillageRoom(ToWorld(door), forge: false, resident: resident, exitDirection: exitDirection)));
            if (house.LitWindow && facing != 1)
                Light(house, facing == 2 ? new Vector2(4, -h[3] * 0.4f + 2) : new Vector2(9, -h[3] * 0.4f + 2), lights.WindowRadius, lights.WindowColor, "janela");
            Body(new Rect2(h[0], h[1] + h[3] * 0.45f, h[2], h[3] * 0.55f), true);
        }
        Piece(VillagePiece.PieceKind.Well, well + new Vector2(0, 6), new Vector2(0, -6), rasterSample: true);
        Body(new Rect2(well.X - 17, well.Y - 12, 34, 23), true);

        // Tia Lumi's stall by the dock
        var lumiStand = Piece(VillagePiece.PieceKind.Stall, st + new Vector2(0, 24), new Vector2(0, -24), rasterSample: true);
        Body(new Rect2(st.X, st.Y + 10, 44, 14), true);

        // the people (direct children of the objects: E finds them)
        var people = VillageData.People;
        VillageNpc Npc(string who, string name, string away, Vector2 local)
        {
            var n = new VillageNpc { Who = who, PersonName = name, AwayName = away, Look = _villageLook, Mirrored = v.East, Position = ToWorld(local), Name = "Vila_" + who };
            World.Objects.AddChild(n); _villageNodes.Add(n); _villageNpcs.Add(n);
            return n;
        }
        void StallNpc(VillagePiece stand, string who, string name, string away, Vector2 at)
        {
            var npc = Npc(who, name, away, at);
            if (stand.RasterArtwork == null) return;
            if (CaisRasterPreviewArt.MerchantOffset(stand, at) is { } offset)
                npc.CounterArtworkOffset = offset;
            else
                stand.RasterArtwork = null;
        }

        StallNpc(lumiStand, "lumi", people.Lumi.Name, $"Barraca de {people.Lumi.Name} (fechada)", P(L.Lumi) + st - originalStall);
        CaisHandleAdd("lumi", "barraca", lumiStand, new(-10, -45, 64, 72), st);
        var fishStand = Piece(VillagePiece.PieceKind.Stall, fishStall + new Vector2(0, 24), new Vector2(0, -24), rasterSample: true, fishStall: true);
        fishStand.Look = _fishShopLook;
        Body(new Rect2(fishStall.X, fishStall.Y + 10, 44, 14), true);
        StallNpc(fishStand, "mei", "Mei", "Peixaria de Mei (fechada)", fishStall + new Vector2(22, 5));
        CaisHandleAdd("mei", "barraca", fishStand, new(-10, -45, 64, 72), fishStall);
        BuildVillagePens(ground, pieces, H, sy, W - side, compact, L.Pens, square, animalRight, _villageLook, rect => Body(rect, true));
        var npcPathfinding = new VillageNpcPathfinding(ground);
        if (square is { } farm)
        {
            Vector2 teaDoor = ToWorld(new(387, 186));
            _villageNodes.Add(AddVillageDoor(World.Objects, "Entrar na Casa de Chá", teaDoor,
                () => EnterVillageRoom(teaDoor, forge: false, teaHouse: true)));

            var keeper = Npc("tratador", "Nilo, tratador", "", new(farm.PenLane - 3, AnimalYardBottom + 8));
            keeper.DailyRoute = npcPathfinding.FindPath(keeper.GlobalPosition,
                ToWorld(new(ground.Dock.Position.X - 20, ground.Dock.GetCenter().Y)));
            MountCurralClue(pieces, new(farm.PenLeft + 5, AnimalYardTop + 38), ToWorld);
        }
        var brasa = P(L.Brasa);
        Npc("brasa", people.Brasa.Name, $"Oficina de {people.Brasa.Name} (brasa)", brasa);
        Body(new Rect2(brasa.X - 6, brasa.Y - 5, 12, 6), true);
        var workshopDoor = ToWorld(ws + new Vector2(39, 66));
        _villageNodes.Add(AddVillageDoor(World.Objects, "Entrar na oficina", workshopDoor,
            () => EnterVillageRoom(workshopDoor, forge: true)));
        var tomeAt = new Vector2(ground.Dock.End.X - 11, dockY + dockW - 5);
        Vector2? fishingTip = null;
        foreach (float castReach in new[] { 13f, 21f, 29f })
        {
            for (float x = tomeAt.X; x >= ground.Dock.Position.X + 14; x -= 4)
            {
                var seat = new Vector2(x, tomeAt.Y);
                var cast = new Vector2(castReach, 0);
                var hook = ToWorld(seat + cast + new Vector2(0, 22));
                if (_villageDeck.HasPoint(hook) || Gen.DepthAtPixel(hook) is not (WaterDepth.Deep or WaterDepth.Shallow)) continue;
                tomeAt = seat;
                fishingTip = cast;
                break;
            }
            if (fishingTip.HasValue) break;
        }
        var tome = Npc("tome", people.Tome.Name, "", tomeAt);
        tome.RodTip = fishingTip;
        if (useRaster) tome.FishingArtwork = CaisRasterPreviewArt.LoadFile("tome-perfil.png");
        Body(new Rect2(tomeAt.X - 5, tomeAt.Y - 5, 10, 6), true);

        _villagePrevHour = Sky.Hour;
        UpdateVillageLook();
    }

    private static Rect2? FindCaisShoreWarehouse(VillageGround ground,
        System.Func<Vector2, bool> isDry)
    {
        float quay = ground.Dock.GetCenter().Y;
        float fence = ground.Dock.Position.X;
        float lane = fence + 20f;
        foreach (float width in new[] { 92f, 76f, 64f, 54f })
        foreach (float backFromQuay in new[] { 46f, 68f, 88f })
        {
            var site = new Rect2(lane + 10f, quay - backFromQuay - width * 0.7f, width, width * 0.7f);
            float floor = site.End.Y;
            var footprint = new Rect2(site.Position.X, floor - 26f, width, 32f);
            var access = new Rect2(lane - 6, floor + 4, site.GetCenter().X - lane + 12, 12);
            var laneNorth = new Rect2(lane - 6, floor + 4, 12, quay - floor);
            if (!DryFootprint(footprint) || !DryFootprint(access) || !DryFootprint(laneNorth)) continue;
            ground.Paths.Add(access);
            ground.Paths.Add(laneNorth);
            return site;
        }

        return null;

        bool DryFootprint(Rect2 area)
        {
            int cols = Mathf.CeilToInt(area.Size.X / 8f);
            int rows = Mathf.CeilToInt(area.Size.Y / 8f);
            for (int iy = 0; iy <= rows; iy++)
            for (int ix = 0; ix <= cols; ix++)
                if (!isDry(area.Position + area.Size * new Vector2((float)ix / cols, (float)iy / rows))) return false;
            return true;
        }
    }

    private Vector2 VillageShoulder(Vector2 approach, int tileSize)
    {
        var poleAt = approach;
        float best = float.MaxValue;
        for (int attempt = 1; attempt <= 3; attempt++)
        {
            for (int side = -1; side <= 1; side += 2)
            {
                var tile = Gen.TileOfPixel(approach) + new Vector2I(side * attempt, 0);
                if (Gen.IsCreekTrail(tile) || Gen.TileAt(tile.X, tile.Y) is TileKind.Water or TileKind.Ford) continue;
                var candidate = new Vector2((tile.X + 0.5f) * tileSize, (tile.Y + 0.5f) * tileSize);
                float distance = candidate.DistanceSquaredTo(approach);
                if (distance >= best) continue;
                best = distance;
                poleAt = candidate;
            }
        }
        return poleAt;
    }

    // ------------------------------------------------------------------ the Galeria's shortcut

    /// <summary>T15: the Galeria de elementos' sign to the village (next to the Sulco's door). Nothing when this seed has no village.</summary>
    private void SetupTestVillage()
    {
        if (Gen.Village is null) return;
        var at = TestAreaPixel(TestArea.Position.X + 18, TestArea.Position.Y + 4);
        var sign = new VillageSign { Text = VillageData.Texts.GallerySign, Position = at, Name = "Mapa_vila" };
        World.Objects.AddChild(sign);
        Title("T15 â€” CAIS DA LANTERNA: E na placa leva ao portÃ£o norte da vila desta semente (a mesma da campanha) Â· dados: plains_vilarejo.json Â· desenho: src/Elements/Vilarejo/*Art.cs",
            at + new Vector2(-360, -70));
    }

    // E on the sign: to the north gate, outside, facing the village
    private bool UseVillageSign(VillageSign s)
    {
        if (Gen.Village is not { } v) return false;
        Player.GlobalPosition = v.GatePixel + new Vector2(0, -40);
        World.UpdateAround(Player.GlobalPosition);
        Player.GetNode<Camera2D>("Camera").ResetSmoothing();
        Hud.Toast($"PortÃ£o norte do {VillageData.Name}. A lanterna da margem fica atrÃ¡s, junto ao riacho.");
        return true;
    }
}