using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using SpiritOfMurin.Characters;
using SpiritOfMurin.Creatures;
using SpiritOfMurin.Progression;
using SpiritOfMurin.World;

namespace SpiritOfMurin.Plains;

/// <summary>
/// Streams the Planície around a focus (the player): builds the chunks within
/// <see cref="PlainsGenSettings.LoadRadius"/> and frees those beyond <see cref="PlainsGenSettings.UnloadRadius"/>.
/// A built chunk is a ground drawing, a water collider and the nodes of its objects, which go into the
/// y-sorted <see cref="Objects"/> layer. Objects already collected and animals already killed (see
/// <see cref="WorldState"/>) are not rebuilt; a killed animal comes back as its carcass.
/// </summary>
public partial class PlainsWorld : Node2D
{
    /// <summary>The generator (set before the node enters the tree, or via <see cref="Setup"/>).</summary>
    public PlainsGenerator Gen { get; private set; } = null!;

    /// <summary>What changed this session.</summary>
    public WorldState State { get; private set; } = new();

    /// <summary>The y-sorted layer where objects, animals and the player live.</summary>
    public Node2D Objects { get; set; } = null!;

    /// <summary>The player animals react to.</summary>
    public Player? Player { get; set; }
    /// <summary>The ambience numbers (tall grass per chunk).</summary>
    public AmbientSettings Ambient { get; set; } = new();

    /// <summary>Rabbit tuning.</summary>
    public RabbitTuning RabbitTuning { get; set; } = new();

    /// <summary>Boar tuning (level-1 of the kind's range; each animal gets a copy scaled to its level).</summary>
    public BoarTuning BoarTuning { get; set; } = new();

    /// <summary>The elements (trees, rocks, bamboo, bushes) the generator's features become; null = the old decor only.</summary>
    public SpiritOfMurin.Elements.ElementCatalog? Elements { get; set; }

    /// <summary>Raised for every workable element created (so the game can hook its events).</summary>
    public event Action<SpiritOfMurin.Elements.WorldElement>? ElementSpawned;

    /// <summary>Progression data (creature levels); null keeps every animal at its base tuning.</summary>
    public ProgressionData? Progression { get; set; }

    /// <summary>Raised when an animal spawned by a chunk dies.</summary>
    public event Action<IHittable, Vector2>? CreatureDied;

    /// <summary>Raised for every creature node created (so the game can hook its events).</summary>
    public event Action<Node>? CreatureSpawned;

    private sealed class Chunk
    {
        public ChunkData Data = null!;
        public readonly List<Node> Nodes = new();
        /// <summary>P3: the next build step of a chunk built over several frames (see <see cref="BuildStep"/>); -1 = built.</summary>
        public int Step = -1;
        public ChunkGround? Ground;
    }

    // P3: the streaming queues (walking): chunks to build, nearest first, and chunks to free, one per frame
    private readonly List<Vector2I> _toBuild = new();
    private readonly List<Vector2I> _toFree = new();
    private Chunk? _building;
    private Vector2 _streamFocus;
    private Vector2I? _streamCenter;

    /// <summary>P3: build work a physics frame may spend on streamed chunks (µs); at least one step always runs.</summary>
    public const ulong StreamBudgetUsec = 2500;

    /// <summary>Chunks still waiting to be built or finished by the streaming (checks, F3).</summary>
    public int PendingChunks => _toBuild.Count + (_building != null ? 1 : 0);

    private readonly Dictionary<Vector2I, Chunk> _chunks = new();
    private Node2D _groundLayer = null!;

    /// <summary>Chunks currently built.</summary>
    public IEnumerable<Vector2I> LoadedChunks => _chunks.Keys;

    /// <summary>Times a chunk was built (for checks: re-entering builds it again).</summary>
    public int ChunkBuilds { get; private set; }

    /// <summary>Prepares the world for a seed. Call once, before the first <see cref="UpdateAround"/>.</summary>
    public void Setup(PlainsGenerator gen, WorldState state)
    {
        Gen = gen; State = state;
        _groundLayer = new Node2D { Name = "GroundLayer", ZIndex = -10 };
        AddChild(_groundLayer);
    }

    /// <summary>Builds and frees chunks around a world position. Returns true when something changed.</summary>
    public bool UpdateAround(Vector2 focus)
    {
        var s = Gen.Settings;
        Vector2I c = Gen.ChunkOfPixel(focus);
        _streamCenter = c;
        bool changed = false;
        for (int dy = -s.LoadRadius; dy <= s.LoadRadius; dy++)
            for (int dx = -s.LoadRadius; dx <= s.LoadRadius; dx++)
            {
                var k = new Vector2I(c.X + dx, c.Y + dy);
                // P3: the outer ring is off screen: its ground shows once baked (painted once); the near ones draw at once
                bool far = Chebyshev(k, c) > 1;
                if (!_chunks.TryGetValue(k, out var ch)) { Build(k, far); changed = true; }
                else if (ch.Step >= 0) { Finish(ch, far); changed = true; } // P3: a streamed chunk cut short is finished now
            }
        ShowNear(c);
        var drop = new List<Vector2I>();
        foreach (var k in _chunks.Keys)
            if (Math.Max(Math.Abs(k.X - c.X), Math.Abs(k.Y - c.Y)) > s.UnloadRadius) drop.Add(k);
        foreach (var k in drop) { Free(k); changed = true; }
        return changed;
    }

    /// <summary>
    /// P3 (walking, the chunk under the player changed): the player's chunk and the ring around it are built at once if
    /// missing (a jump or a very fast run; walking finds them ready); the rest of the load area is queued, nearest
    /// first, and the chunks past the unload radius are queued to be freed. <see cref="PumpStreaming"/> works the queues
    /// a little each frame, so crossing into a new area no longer builds five chunks in one frame. Teleports and the
    /// start keep <see cref="UpdateAround"/> (everything at once). Same chunks, same content: only when they are built changes.
    /// </summary>
    public void StreamAround(Vector2 focus)
    {
        var s = Gen.Settings;
        Vector2I c = Gen.ChunkOfPixel(focus);
        _streamFocus = focus;
        bool step = _streamCenter is { } last && Chebyshev(last, c) <= 1;
        _streamCenter = c;
        if (!step)
        {
            // not a step into a neighbour (a teleport, a fall, the first call): everything at once, as before
            _toBuild.Clear();
            _toFree.Clear();
            UpdateAround(focus);
            return;
        }
        for (int dy = -1; dy <= 1; dy++)
            for (int dx = -1; dx <= 1; dx++)
            {
                var k = new Vector2I(c.X + dx, c.Y + dy);
                if (!_chunks.TryGetValue(k, out var ch)) Build(k, false);
                else if (ch.Step >= 0) Finish(ch, false);
            }
        ShowNear(c);
        _toBuild.Clear();
        for (int dy = -s.LoadRadius; dy <= s.LoadRadius; dy++)
            for (int dx = -s.LoadRadius; dx <= s.LoadRadius; dx++)
            {
                var k = new Vector2I(c.X + dx, c.Y + dy);
                if (!_chunks.ContainsKey(k)) _toBuild.Add(k);
            }
        _toBuild.Sort((a, b) => ChunkDistance(a).CompareTo(ChunkDistance(b)));
        foreach (var k in _chunks.Keys)
            if (Chebyshev(k, c) > s.UnloadRadius && !_toFree.Contains(k)) _toFree.Add(k);
    }

    /// <summary>P3: one frame of streaming work: frees one far chunk, then builds within <see cref="StreamBudgetUsec"/>.</summary>
    public void PumpStreaming(Vector2 focus)
    {
        if (_toBuild.Count == 0 && _toFree.Count == 0 && _building == null) return;
        var s = Gen.Settings;
        Vector2I c = Gen.ChunkOfPixel(focus);
        _streamFocus = focus;
        ShowNear(c);
        while (_toFree.Count > 0)
        {
            var k = _toFree[^1];
            _toFree.RemoveAt(_toFree.Count - 1);
            if (_chunks.ContainsKey(k) && Chebyshev(k, c) > s.UnloadRadius) { Free(k); break; } // came back near: it stays
        }
        ulong start = Time.GetTicksUsec();
        do
        {
            if (_building == null)
            {
                while (_toBuild.Count > 0 && (_chunks.ContainsKey(_toBuild[0]) || Chebyshev(_toBuild[0], c) > s.LoadRadius)) _toBuild.RemoveAt(0);
                if (_toBuild.Count == 0) break;
                var k = _toBuild[0];
                _toBuild.RemoveAt(0);
                _building = Begin(k);
                continue; // generating the data was one step
            }
            if (!BuildStep(_building, deferGround: true)) _building = null;
        } while (Time.GetTicksUsec() - start < StreamBudgetUsec);
    }

    private static int Chebyshev(Vector2I a, Vector2I b) => Math.Max(Math.Abs(a.X - b.X), Math.Abs(a.Y - b.Y));

    // distance from the streaming focus to a chunk's centre (the queue's order)
    private float ChunkDistance(Vector2I k)
    {
        float px = Gen.Settings.ChunkTiles * Gen.Settings.TileSize;
        return _streamFocus.DistanceSquaredTo(new Vector2((k.X + 0.5f) * px, (k.Y + 0.5f) * px));
    }

    // the ground of the player's chunk, its ring and every chunk the view (plus a margin) touches draws straight if its
    // picture is not ready yet (never a missing ground, also on very wide screens or zoomed out)
    private void ShowNear(Vector2I c)
    {
        Vector2I lo = c - Vector2I.One, hi = c + Vector2I.One;
        if (IsInsideTree())
        {
            var vp = GetViewport();
            var view = (vp.GetCanvasTransform().AffineInverse() * vp.GetVisibleRect()).Grow(ShowMargin);
            Vector2I a = Gen.ChunkOfPixel(view.Position), b = Gen.ChunkOfPixel(view.End);
            lo = new Vector2I(Math.Min(lo.X, a.X), Math.Min(lo.Y, a.Y));
            hi = new Vector2I(Math.Max(hi.X, b.X), Math.Max(hi.Y, b.Y));
        }
        for (int y = lo.Y; y <= hi.Y; y++)
            for (int x = lo.X; x <= hi.X; x++)
                if (_chunks.TryGetValue(new Vector2I(x, y), out var ch) && ch.Ground != null && IsInstanceValid(ch.Ground)) ch.Ground.ShowNow();
    }

    /// <summary>Room around the view whose chunks draw straight if not baked yet (px).</summary>
    private const float ShowMargin = 128f;

    /// <summary>The data of a built chunk, or null.</summary>
    public ChunkData? ChunkAt(Vector2I k) => _chunks.TryGetValue(k, out var ch) ? ch.Data : null;

    private void Free(Vector2I k)
    {
        var ch = _chunks[k];
        _chunks.Remove(k);
        if (_building == ch) _building = null; // P3: a chunk freed while it was still being built
        foreach (var n in ch.Nodes)
        {
            if (!IsInstanceValid(n)) continue;
            // T08e: a herd whose deer ran into another loaded block goes with that block instead (it is not cut off at the border)
            if (n is IRoamingGroup grp && _chunks.TryGetValue(Gen.ChunkOfPixel(grp.Center), out var other)) { other.Nodes.Add(n); continue; } // T08f: a pack too
            n.QueueFree();
        }
    }

    // builds a chunk at once (start, teleports, the player's own ring)
    private void Build(Vector2I k, bool deferGround) => Finish(Begin(k), deferGround);

    // P3: a chunk is built in steps: the data (Begin), then the ground, grass and water, then one feature per step, then
    // the dig spots. Built at once, the steps run back to back, in the same order as before.
    private Chunk Begin(Vector2I k)
    {
        ChunkBuilds++;
        var data = Gen.GenerateChunk(k);
        var ch = new Chunk { Data = data, Step = 0 };
        _chunks[k] = ch;
        return ch;
    }

    private void Finish(Chunk ch, bool deferGround)
    {
        if (_building == ch) _building = null;
        while (BuildStep(ch, deferGround)) { }
        if (!deferGround) ch.Ground?.ShowNow();
    }

    // runs the chunk's next build step; false when the chunk is complete
    private bool BuildStep(Chunk ch, bool deferGround)
    {
        if (ch.Step < 0) return false;
        var data = ch.Data;
        var k = data.Coord;
        if (ch.Step == 0)
        {
            int px = Gen.Settings.ChunkTiles * Gen.Settings.TileSize;
            // a streamed chunk is off screen: its ground shows once baked (painted once, not twice)
            var ground = new ChunkGround { Data = data, Gen = Gen, Deferred = deferGround, Position = new Vector2(k.X * px, k.Y * px), Name = $"Ground_{k.X}_{k.Y}" };
            _groundLayer.AddChild(ground);
            ch.Nodes.Add(ground);
            ch.Ground = ground;
            // T09: the grass and the reeds read the contacts (VegetationTouch) the game gathers each frame
            if (!Gen.Empty)
            {
                var grass = new GrassSway { Data = data, Gen = Gen, Settings = Ambient, Player = Player, Position = ground.Position, Name = $"Grass_{k.X}_{k.Y}" };
                _groundLayer.AddChild(grass);
                ch.Nodes.Add(grass);
                var water = BuildWater(data, k);
                if (water != null) { AddChild(water); ch.Nodes.Add(water); }
            }
            ch.Step = 1;
            return true;
        }
        int fi = ch.Step - 1;
        if (fi < data.Features.Count)
        {
            Node? n = MakeNode(data.Features[fi]);
            if (n != null) { Objects.AddChild(n); ch.Nodes.Add(n); }
            ch.Step++;
            return true;
        }
        // T10: the spots dug where there was no sign, and the veins uncovered in this block's holes
        foreach (var r in State.Digs)
        {
            if (DigRules.TileOf(r.Id) is not { } t || Gen.ChunkOfTile(t.X, t.Y) != k) continue;
            if (!data.Features.Exists(f => f.Id == r.Id) && !HasDigSite(r.Id)) { var site = MakeDigSite(r.Id, t, r.Sign == "mineral" ? DigSign.Mineral : r.Sign == "vegetal" ? DigSign.Vegetal : DigSign.None, r.At, (int)(PlainsGenerator.Hash(Gen.Seed, t.X, t.Y, 30) % 1000)); Objects.AddChild(site); ch.Nodes.Add(site); }
            if (MakeVein(r) is { } vein) { Objects.AddChild(vein); ch.Nodes.Add(vein); }
        }
        ch.Step = -1;
        return false;
    }

    /// <summary>T10: the digging numbers (soils, signs, finds); the game sets them, the default file otherwise.</summary>
    public DigSettings Dig { get; set; } = DigSettings.Current;

    /// <summary>T10: the journey's clock and a day's length, for the emptied holes that settle back; null = they never do.</summary>
    public System.Func<(float Now, float Day)>? DigClock { get; set; }

    /// <summary>T10: what a spot hides (its record's, or the seed's for an untouched one).</summary>
    public DigFind FindAt(string spotId, Vector2I tile, DigSign sign) =>
        State.DigOf(spotId) is { } r ? r.FindNow : DigRules.FindFor(Dig, Elements, Gen.Seed, spotId, Gen.DigHabitat(tile.X, tile.Y), sign);

    /// <summary>T10: the colour of a vein element's ore (its <c>look.vein</c>), or null.</summary>
    public Color? VeinColorOf(string elementId) => Elements?.Get(elementId) is { } d ? d.LookC("vein", "#b0a07a") : null;

    // a dig spot's node (the sign, then the hole)
    private DigSite MakeDigSite(string id, Vector2I tile, DigSign sign, Vector2 at, int variation)
    {
        var find = FindAt(id, tile, sign);
        return new DigSite
        {
            SpotId = id, Tile = tile, Sign = sign, Variation = variation, State = State, Clock = DigClock, Position = at, ZIndex = -4, Name = Safe(id),
            VeinColor = sign == DigSign.Mineral && find.IsVein ? VeinColorOf(find.Vein) : null,
        };
    }

    // the vein standing in an open hole (or its rubble once mined out): a rock like any other, its work kept under "veio@tx,ty"
    private SpiritOfMurin.Elements.WorldElement? MakeVein(DigRecord r)
    {
        var find = r.FindNow;
        if (!find.IsVein || r.Stage is not (DigStage.Revealed or DigStage.Exhausted) || Elements?.Get(find.Vein) is not { } def || DigRules.TileOf(r.Id) is not { } t) return null;
        string vid = DigRules.VeinId(t);
        var e = new SpiritOfMurin.Elements.WorldElement { Def = def, PlaceId = vid, Variation = (int)(PlainsGenerator.Hash(Gen.Seed, t.X, t.Y, 31) % 1000), Work = State.WorkOf(vid), Position = r.At, Name = Safe(vid) };
        if (def.Workable) ElementSpawned?.Invoke(e);
        return e;
    }

    /// <summary>
    /// T10: puts a node made during play (a spot dug where there was no sign, a vein just uncovered) into the block that owns
    /// <paramref name="tile"/>, so it goes and comes back with it; outside the loaded blocks it simply stays in the layer.
    /// </summary>
    public void AddToBlock(Node2D n, Vector2I tile)
    {
        Objects.AddChild(n);
        if (_chunks.TryGetValue(Gen.ChunkOfTile(tile.X, tile.Y), out var ch)) ch.Nodes.Add(n);
    }

    /// <summary>T10: true when the node of that spot already stands (a spot the test map laid out by hand).</summary>
    public bool HasDigSite(string spotId) => IsInsideTree() && GetTree().GetNodesInGroup("digsites").OfType<DigSite>().Any(d => d.SpotId == spotId && !d.IsQueuedForDeletion());

    /// <summary>T10: makes the node of a recorded spot, in its block, unless it already stands (the test map's spots).</summary>
    public void EnsureDigSite(DigRecord r)
    {
        if (HasDigSite(r.Id) || DigRules.TileOf(r.Id) is not { } t) return;
        var site = MakeDigSite(r.Id, t, r.Sign == "mineral" ? DigSign.Mineral : r.Sign == "vegetal" ? DigSign.Vegetal : DigSign.None, r.At, (int)(PlainsGenerator.Hash(Gen.Seed, t.X, t.Y, 30) % 1000));
        AddToBlock(site, t);
        if (MakeVein(r) is { } vein) AddToBlock(vein, t);
    }

    /// <summary>T10: a new dig spot's node for a tile dug where there was no sign.</summary>
    public DigSite NewDigSite(string id, Vector2I tile, Vector2 at) => MakeDigSite(id, tile, DigSign.None, at, (int)(PlainsGenerator.Hash(Gen.Seed, tile.X, tile.Y, 30) % 1000));

    /// <summary>T10: the vein node for a spot just revealed (null when it hides no vein).</summary>
    public SpiritOfMurin.Elements.WorldElement? NewVein(DigRecord r) => MakeVein(r);

    /// <summary>
    /// The physics layer of deep water (pedido 14.3): the animals collide with it (their mask has it), the character
    /// does not (walking on it or swimming, see <see cref="WaterRules"/>).
    /// </summary>
    public const uint WaterLayer = 16;

    // deep water blocks the animals; merges each row's run of water tiles into one rectangle
    private StaticBody2D? BuildWater(ChunkData data, Vector2I k)
    {
        int n = data.Size, ts = Gen.Settings.TileSize;
        StaticBody2D? body = null;
        for (int ly = 0; ly < n; ly++)
        {
            int start = -1;
            for (int lx = 0; lx <= n; lx++)
            {
                bool w = lx < n && data[lx, ly] == TileKind.Water;
                if (w && start < 0) start = lx;
                if (!w && start >= 0)
                {
                    body ??= new StaticBody2D { Name = $"Water_{k.X}_{k.Y}", CollisionLayer = WaterLayer, CollisionMask = 0 };
                    float x0 = (k.X * n + start) * ts, y0 = (k.Y * n + ly) * ts, wpx = (lx - start) * ts;
                    body.AddChild(new CollisionShape2D { Position = new Vector2(x0 + wpx / 2, y0 + ts / 2f), Shape = new RectangleShape2D { Size = new Vector2(wpx, ts) } });
                    start = -1;
                }
            }
        }
        return body;
    }

    // pedido 14, Entrega 5: which element a tree, rock, bamboo or bush feature becomes (data in assets/data/elements).
    // The clearing's guaranteed ones stay as they were (decor), so the waking place never changes.
    // 2026-12-12 (pedras da margem): a pedra comum fixa (a da margem com a erva e a dos Campos das Tocas) não é mais
    // decoração inquebrável: vira a mesma "pedra" da picareta, no mesmo lugar e com a mesma base 12×13, e guarda o
    // trabalho pelo id fixo "boulder@tx,ty". Pinheiro e bambu fixos continuam decoração.
    private Node MakeElement(Feature f)
    {
        string family = f.Kind switch { FeatureKind.Pine or FeatureKind.AncientTree => "arvore", FeatureKind.Boulder => "rocha", FeatureKind.Bamboo => "bambu", _ => "arbusto" };
        if (Elements != null && f.Kind == FeatureKind.Boulder && Gen.IsForced(f.Tile) && Elements.Get(ForcedBoulderElement) is { } stone)
            return MakeWorldElement(f, stone);
        if (Elements == null || (Gen.IsForced(f.Tile) && f.Kind != FeatureKind.Bush))
        {
            var kind = f.Kind switch { FeatureKind.Pine => Obstacle.Kind.Pine, FeatureKind.Boulder => Obstacle.Kind.Boulder, FeatureKind.Bamboo => Obstacle.Kind.Bamboo, _ => Obstacle.Kind.Bush };
            return new Obstacle { Type = kind, Copa = kind == Obstacle.Kind.Pine ? new SpiritOfMurin.Elements.VisibilidadeCopa(Player) : null, Variation = f.Variation, Position = f.Position, Name = Safe(f.Id) };
        }
        string habitat = Gen.InGrove(f.Tile.X, f.Tile.Y) ? "orvalho" : Gen.InDen(f.Tile.X, f.Tile.Y) ? "encosta" : Gen.HabitatAt(f.Tile.X, f.Tile.Y).ToString().ToLowerInvariant(); // T08e grove, T08f the wolves' slope
        var def = (f.Kind == FeatureKind.AncientTree ? Elements.Get(Gen.Settings.Grove.AncientTree) : null)
            ?? Elements.Pick(family, habitat, Gen.RollAt(f.Tile, 50))
            ?? (habitat is "orvalho" or "encosta" ? Elements.Pick(family, "grass", Gen.RollAt(f.Tile, 50)) : null)
            ?? Elements.Family(family).FirstOrDefault();
        if (def == null) return new Obstacle { Type = Obstacle.Kind.Pine, Variation = f.Variation, Position = f.Position, Name = Safe(f.Id) };
        return MakeWorldElement(f, def);
    }

    /// <summary>A pedra comum que as rochas fixas do mapa viram (a mesma da picareta nas margens e no campo).</summary>
    public const string ForcedBoulderElement = "pedra";

    // the element node of a feature: its data, its place id (the key of its saved work) and, for bushes, who bends it
    private SpiritOfMurin.Elements.WorldElement MakeWorldElement(Feature f, SpiritOfMurin.Elements.ElementDef def)
    {
        var e = new SpiritOfMurin.Elements.WorldElement
        {
            Def = def, PlaceId = f.Id, Variation = f.Variation, Work = State.WorkOf(f.Id), Position = f.Position, Name = Safe(f.Id),
            Movers = def.ContactRadius > 0 ? MoversNear : null,
        };
        if (def.Id == ForcedBoulderElement)
            e.PerfilPedra = SpiritOfMurin.Elements.Afloramento.Escolher(Gen, f.Tile, f.Variation);
        if (def.Family == "arvore")
        {
            e.Copa = new SpiritOfMurin.Elements.VisibilidadeCopa(Player);
            var t = f.Tile;
            float interior = Gen.Settings.Grove.Radius - Gen.GroveDistance(t.X, t.Y);
            if (!Gen.IsCreekTrail(t) && Gen.Village?.Footprint.Grow(2).HasPoint(t) != true)
            {
                var solo = Gen.TileAt(t.X, t.Y);
                // Canal visual independente. Não altera definição, colisão ou trabalho.
                if (def.Id is "pinheiro" or "salgueiro")
                {
                    int v = (int)(PlainsGenerator.Hash(Gen.Seed, t.X, t.Y, 1808) % 18);
                    if (v < 5 || (v == 5 && def.Id == "pinheiro" && solo == TileKind.BushGrass))
                        e.Silhueta = v;
                }
                if (solo is not (TileKind.Bank or TileKind.Mud))
                {
                    e.Densidade = interior > 2 || Gen.InDen(t.X, t.Y) ? 2 : interior > 0 ? 1 : 0;
                    if (solo == TileKind.BushGrass)
                    {
                        bool fechado = Gen.TileAt(t.X - 1, t.Y) == solo && Gen.TileAt(t.X + 1, t.Y) == solo
                            && Gen.TileAt(t.X, t.Y - 1) == solo && Gen.TileAt(t.X, t.Y + 1) == solo;
                        e.Densidade = Mathf.Max(e.Densidade, fechado ? 2 : 1);
                    }
                }
            }
            if (def.Id is "pinheiro" or "salgueiro")
            {
                bool acesso = Gen.Village?.Footprint.Grow(2).HasPoint(t) == true
                    || Gen.IsCreekTrail(t) || Gen.IsCreekTrail(t+Vector2I.Up) || Gen.IsCreekTrail(t+Vector2I.Down)
                    || Gen.IsCreekTrail(t+Vector2I.Left) || Gen.IsCreekTrail(t+Vector2I.Right)
                    || Gen.CavesNear(t,3).Any();
                // Two-by-two neighbours share a seeded bias, but sample different parts of the distribution.
                e.PerfilCopa = (t.X + 2*t.Y) & 3;
                int bias = (int)(PlainsGenerator.Hash(Gen.Seed,t.X>>1,t.Y>>1,1817)%100);
                int jitter = (int)(PlainsGenerator.Hash(Gen.Seed,t.X,t.Y,1818)%13);
                int roll = (bias + 39*(t.X&1) + 62*(t.Y&1) + 20*(t.X&t.Y&1) + jitter)%100;
                e.Porte = acesso ? (roll < 25 ? 75 : roll < 70 ? 90 : 100)
                    : def.Id == "salgueiro" ? (roll < 12 ? 75 : roll < 27 ? 90 : roll < 55 ? 100 : roll < 86 ? 120 : 130)
                    : e.Densidade == 2 ? (roll < 6 ? 75 : roll < 15 ? 90 : roll < 30 ? 100 : roll < 55 ? 120 : roll < 80 ? 130 : 145)
                    : e.Densidade == 1 ? (roll < 14 ? 75 : roll < 30 ? 90 : roll < 54 ? 100 : roll < 83 ? 120 : 130)
                    : roll < 25 ? 75 : roll < 57 ? 90 : roll < 90 ? 100 : 120;
            }
        }
        if (def.Workable) ElementSpawned?.Invoke(e);
        return e;
    }

    // the bodies that bend the bushes: the swordsman and the animals
    private IEnumerable<CharacterBody2D> MoversNear()
    {
        if (Player != null) yield return Player;
        foreach (var n in GetTree().Cached("creatures")) if (n is CharacterBody2D b) yield return b;
    }

    /// <summary>Item id of a collectable feature, or null.</summary>
    public static string? ItemOf(FeatureKind k) => k switch
    {
        FeatureKind.Flint => "silex",
        FeatureKind.Branch => "galho_rijo",
        FeatureKind.Herb => "grama_sangue",
        FeatureKind.Root => "raiz_amarga",
        FeatureKind.CoinPouch => "moedas",
        FeatureKind.Bundle => "trouxa_viajante",
        _ => null,
    };

    /// <summary>Parts a carcass yields, by animal kind, each taken once: hide (Esfolar), meat (Preparo de Caça) and, for the boar, tusks.</summary>
    public static List<string> PartsOf(bool boar) => boar ? new() { "hide", "meat", "tusks" } : new() { "hide", "meat" };

    /// <summary>Parts by animal kind (T08a): the pheasant gives feathers and bird meat.</summary>
    public static List<string> PartsOf(string kind) => kind switch
    {
        "pheasant" => new() { "feathers", "meat" },
        "duck" => new() { "feathers", "meat" }, // T08h: only feathers and bird meat (the creator's decision)
        "viper" => new() { "hide", "gland" }, // T08b: Pele de Cobra (Esfolar) and the venom gland (Preparo de Caça)
        "turtle" => new() { "meat", "shell" }, // T08b: Carne de Tartaruga and the shell (by hand)
        "grasshopper" => new() { "chitin", "leg" }, // T08c: Quitina Leve (Esfolar) and the Pata Serrilhada (by hand)
        "mantis" => new() { "chitin", "jadeblade" }, // T08c: Quitina de Jade (Esfolar) and the Lâmina de Jade (by hand)
        "fox" => new() { "hide", "meat", "teeth", "tail" }, // T08d: Pele de Raposa (Esfolar, by grade), Carne de Raposa (Preparo), Dentes and Cauda
        "deer" or "deer_fawn" => new() { "hide", "meat" }, // T08e: Couro Macio (Esfolar, by grade; the fawn's a grade lower) and Carne de Cervo
        "deer_stag" => new() { "hide", "meat", "antlers" }, // T08e: and the antlers (Preparo de Caça)
        "hawk" => new() { "flight", "talons", "meat" }, // T08g: Penas de Voo (Esfolar), Garras (Preparo de Caça), Carne de Ave
        "wolf" or "wolf_alpha" => new() { "hide", "meat", "fangs" }, // T08f: Couro Resistente (Esfolar, by grade), Carne de Lobo, Presas de Lobo
        "wolf_pup" => new() { "meat" }, // pedido 2026-12-02: a pup leaves only a little Carne de Lobo
        "boar" => PartsOf(true),
        _ => PartsOf(false),
    };

    /// <summary>Parts by kind and variant (T08b): the Musgo-Antigo also gives its herb, unless it was picked alive.</summary>
    public static List<string> PartsOf(string kind, bool rare)
    {
        var parts = PartsOf(kind);
        if (kind == "turtle" && rare) parts.Add("herb");
        if (kind is "deer" or "deer_stag" && rare) { parts.Remove("antlers"); parts.Add("crystal"); } // T08e: the Cervo de Cristal's antlers (Esfolar)
        if (kind == "hawk" && rare) parts.Insert(1, "plume"); // T08g: the Asas-de-Nuvem's Pluma Leve
        if (kind == "wolf_alpha" && rare) { parts.Remove("fangs"); parts.Add("bloodfang"); } // T08f: the Alfa Carmesim's Presa Sangrenta (its hide is the Couro Rúnico)
        return parts;
    }

    /// <summary>Lets the game hook a creature this world did not spawn itself (a flock's bird, a stone's viper).</summary>
    public void Announce(Node n) => CreatureSpawned?.Invoke(n);

    /// <summary>The hour of the day (the pheasants feed by day); null = always day (checks without a sky).</summary>
    public System.Func<float>? Hour { get; set; }

    /// <summary>The level of the animal with that id (fixed for the seed).</summary>
    public int LevelOf(string kind, string creatureId) => Progression == null ? (kind == "boar" ? 3 : 1) : HarvestRules.CreatureLevel(Progression, Gen.Seed, kind, creatureId);

    private Node? MakeNode(Feature f)
    {
        switch (f.Kind)
        {
            case FeatureKind.Flint or FeatureKind.Branch or FeatureKind.Herb or FeatureKind.Root or FeatureKind.CoinPouch or FeatureKind.Bundle:
                if (State.IsCollected(f.Id)) return null;
                return new Pickup { FeatureId = f.Id, ItemId = ItemOf(f.Kind)!, Kind = f.Kind, Variation = f.Variation, Position = f.Position, Name = f.Id.Replace('@', '_').Replace(',', '_') };
            case FeatureKind.Pine or FeatureKind.Boulder or FeatureKind.Bush or FeatureKind.Bamboo or FeatureKind.AncientTree:
                return MakeElement(f);
            case FeatureKind.DigSign: // T10: a sign on the ground (soft earth with a root, pebbles at a crack), or the hole dug there
                return MakeDigSite(f.Id, f.Tile, f.Link == "mineral" ? DigSign.Mineral : DigSign.Vegetal, State.DigOf(f.Id)?.At ?? f.Position, f.Variation);
            case FeatureKind.CaveMouth: // T11: a cave's mouth on its rise (the generator keeps its footprint free)
                return Gen.CaveById(f.Link) is { } cave ? new SpiritOfMurin.Caves.CaveMouthNode { Mouth = cave, Position = f.Position, Name = Safe(f.Id) } : null;
            case FeatureKind.DewFlowers: // T08e: the Bosque do Orvalho's flowers (decor)
                return new DewFlowers { Variation = f.Variation, Hour = Hour, Position = f.Position, ZIndex = -3, Name = Safe(f.Id) };
            case FeatureKind.Hawk: // T08g: a Falcão-de-Vento's hunting territory (or its carcass)
                return MakeHawk(f);
            case FeatureKind.Bones or FeatureKind.ClawMarks: // T08f: the signs of the wolves' territory (decor)
                return new DenSign { Claws = f.Kind == FeatureKind.ClawMarks, Variation = f.Variation, Position = f.Position, ZIndex = f.Kind == FeatureKind.Bones ? -3 : 0, Name = Safe(f.Id) };
            case FeatureKind.WolfPack: // T08f: the pack of the Encosta Cinzenta (one node, like the herd)
                if (GetTree().GetNodesInGroup("packs").OfType<WolfPack>().Any(p => p.PackId == f.Id && !p.IsQueuedForDeletion())) return null;
                return new WolfPack { PackId = f.Id, World = this, Target = Player, Position = f.Position, Name = Safe(f.Id) };
            case FeatureKind.DeerHerd: // T08e: the herd of the Bosque do Orvalho (one node: it keeps its deer when they cross a block)
                if (GetTree().GetNodesInGroup("herds").OfType<DeerHerd>().Any(h => h.HerdId == f.Id && !h.IsQueuedForDeletion())) return null;
                return new DeerHerd { HerdId = f.Id, World = this, Target = Player, Position = f.Position, Name = Safe(f.Id) };
            case FeatureKind.Track:
            {
                var parts = f.Link.Split('|');
                int idx = int.Parse(f.Id[(f.Id.IndexOf('#') + 1)..]);
                return new TrackPrint { FeatureId = f.Id, TrailId = parts[0], CreatureId = parts.Length > 1 ? parts[1] : "", Index = idx, Dir = f.Dir, Position = f.Position, ZIndex = -5, Name = Safe(f.Id).Replace('#', '_') };
            }
            case FeatureKind.Campfire:
                return new Campfire { Position = f.Position, Name = "Campfire" };
            case FeatureKind.MeditationMat:
                return new MeditationMat { Position = f.Position, Name = "MeditationMat", ZIndex = -4 };
            case FeatureKind.PheasantFlock: // T08a: a flock of pheasants on the open ground
                foreach (var node in GetTree().GetNodesInGroup("pheasant_flocks"))
                    if (node is PheasantFlock flock && flock.World == this && flock.FlockId == f.Id && !flock.IsQueuedForDeletion()) return null;
                return new PheasantFlock { FlockId = f.Id, World = this, Target = Player, Position = f.Position, Name = Safe(f.Id) };
            case FeatureKind.ViperStone: // T08b: a hot stone by the creek with its viper
                return new ViperNest { PlaceId = f.Id, World = this, Target = Player, Position = f.Position, Name = Safe(f.Id) };
            case FeatureKind.Turtle: // T08b: a turtle on the wet bank
                return MakeTurtle(f);
            case FeatureKind.Fox: // T08d: a Raposa Ruiva's den on the edge of the bushes
                return MakeFox(f);
            case FeatureKind.Grasshopper: // T08c: a tuft of tall grass with its Gafanhoto-Lâmina (or, rarely, a Louva-a-Deus Jade)
                return new GrasshopperTuft { PlaceId = f.Id, World = this, Target = Player, Position = f.Position, Name = Safe(f.Id) };
            case FeatureKind.Burrow:
                return Creature($"rabbit@{f.Tile.X},{f.Tile.Y}", false, f);
            case FeatureKind.Boar:
                return Creature($"boar@{f.Tile.X},{f.Tile.Y}", true, f);
            default:
                return null; // rooted earth is a ground mark
        }
    }

    private static string Safe(string id) => id.Replace('@', '_').Replace(',', '_');

    private Node? Creature(string id, bool boar, Feature f)
    {
        // T08i: the Coelho Lunar and the Javali Casca-de-Ferro — one fixed draw per animal; the start's guaranteed ones never are
        bool rare = !Gen.IsForced(f.Tile) && (boar ? IronBoarSettings.IsIron(Gen.Seed, id) : LunarRabbitSettings.IsLunar(Gen.Seed, id));
        if (State.CarcassAt(id) is { } at)
        {
            var parts = PartsOf(boar).FindAll(p => !State.IsPartTaken(id, p));
            if (parts.Count == 0) return null;
            return new Carcass { CreatureId = id, IsBoar = boar, Rare = rare, Parts = parts, Position = at, Name = Safe(id) + "_carcass" };
        }
        int level = LevelOf(boar ? "boar" : "rabbit", id);
        CreatureDef? def = null;
        Progression?.Creatures.TryGetValue(boar ? "boar" : "rabbit", out def);
        var boarTuning = def == null ? BoarTuning : CreatureLevels.Boar(BoarTuning, def, level);
        var rabbitTuning = def == null ? RabbitTuning : CreatureLevels.Rabbit(RabbitTuning, def, level);
        Node2D n = boar
            ? new Boar { ArtTerrain = Gen, CreatureId = id, Level = level, Tuning = rare ? IronBoarSettings.Current.Apply(boarTuning) : boarTuning, IronHide = rare, Hour = Hour, Target = Player, HomeAt = f.Position, Variation = f.Variation, Position = f.Position, Name = Safe(id) }
            : new Rabbit { ArtTerrain = Gen, CreatureId = id, Level = level, Tuning = rare ? LunarRabbitSettings.Current.Apply(rabbitTuning) : rabbitTuning, Lunar = rare, Hour = Hour, Target = Player, BurrowAt = f.Position, Variation = f.Variation, Position = f.Position + new Vector2(14, 6), Name = Safe(id) };
        ((IHittable)n).Died += OnDied;
        CreatureSpawned?.Invoke(n);
        return n;
    }

    // T08b: the turtle (or its carcass): the Musgo-Antigo is drawn per individual; a herb picked alive is a part already taken
    private Node? MakeTurtle(Feature f)
    {
        string id = $"turtle@{f.Tile.X},{f.Tile.Y}";
        bool rare = TurtleBrain.IsRare(TurtleSettings.Current, Gen.Seed, id);
        if (State.CarcassAt(id) is { } at)
        {
            var parts = PartsOf("turtle", rare).FindAll(p => !State.IsPartTaken(id, p));
            return parts.Count == 0 ? null : new Carcass { CreatureId = id, Kind = "turtle", Rare = rare, Parts = parts, Position = at, Name = Safe(id) + "_carcass" };
        }
        var t = new Turtle { CreatureId = id, World = this, Target = Player, HomeAt = f.Position, Variation = f.Variation, Rare = rare, HerbPicked = State.IsPartTaken(id, "herb"), Level = LevelOf("turtle", id), Position = f.Position, Name = Safe(id) };
        t.Died += OnDied;
        CreatureSpawned?.Invoke(t);
        return t;
    }

    // T08d: the fox of a den (or its carcass): the Raposa Prateada is drawn per individual (the den's id)
    private Node? MakeFox(Feature f)
    {
        string id = $"fox@{f.Tile.X},{f.Tile.Y}";
        bool rare = FoxBrain.IsRare(FoxSettings.Current, Gen.Seed, id);
        if (State.CarcassAt(id) is { } at)
        {
            var parts = PartsOf("fox").FindAll(p => !State.IsPartTaken(id, p));
            return parts.Count == 0 ? null : new Carcass { CreatureId = id, Kind = "fox", Rare = rare, Parts = parts, Position = at, Name = Safe(id) + "_carcass" };
        }
        var fox = new Fox { CreatureId = id, World = this, Target = Player, HomeAt = f.Position, Rare = rare, Level = LevelOf("fox", id), Position = f.Position, Name = Safe(id) };
        fox.Died += OnDied;
        CreatureSpawned?.Invoke(fox);
        return fox;
    }

    // T08g: the hawk of a territory (or its carcass): the Asas-de-Nuvem is drawn per territory
    private Node? MakeHawk(Feature f)
    {
        string id = $"hawk@{f.Tile.X},{f.Tile.Y}";
        bool rare = Hawk.IsRare(Gen.Seed, id);
        if (State.CarcassAt(id) is { } at)
        {
            var parts = PartsOf("hawk", rare).FindAll(p => !State.IsPartTaken(id, p));
            return parts.Count == 0 ? null : new Carcass { CreatureId = id, Kind = "hawk", Rare = rare, Parts = parts, Position = at, Name = Safe(id) + "_carcass" };
        }
        var h = new Hawk { CreatureId = id, World = this, Target = Player, HomeAt = f.Position, Rare = rare, Level = LevelOf("hawk", id), Name = Safe(id) };
        h.Died += OnDied;
        CreatureSpawned?.Invoke(h);
        return h;
    }

    private readonly System.Collections.Generic.HashSet<string> _predatorKills = new();

    /// <summary>Pedido 2026-12-02: a wolf is biting this animal — if it dies now it was the pack's kill (no hunting XP for the player).</summary>
    public void MarkPredatorKill(string creatureId) => _predatorKills.Add(creatureId);

    /// <summary>The bite did not kill it: a later death is the player's again.</summary>
    public void ClearPredatorKill(string creatureId) => _predatorKills.Remove(creatureId);

    /// <summary>True when the animal was brought down by a predator (the wolves): its carcass stays, but it gives no hunting XP.</summary>
    public bool KilledByPredator(string creatureId) => _predatorKills.Contains(creatureId);

    /// <summary>An animal the world did not spawn itself fell (a pheasant of a flock, T08a): the same carcass, state and event as any other.</summary>
    public void Fell(IHittable who, Vector2 at) => OnDied(who, at);

    private void OnDied(IHittable who, Vector2 at)
    {
        State.MarkDead(who.CreatureId, at);
        var node = (Node2D)who;
        bool boar = who is Boar;
        bool rare = who is Pheasant { Rare: true } or Viper { Rare: true } or Turtle { Rare: true } or Mantis or Fox { Rare: true } or Deer { Rare: true } or Wolf { Rare: true } or Hawk { Rare: true } or Rabbit { Lunar: true } or Boar { IronHide: true } or Duck { Rare: true };
        string kind = who is Deer deer ? deer.CarcassKind : who.Kind; // T08e: the doe, the fawn and the stag leave different parts
        var parts = PartsOf(kind, rare).FindAll(p => !State.IsPartTaken(who.CreatureId, p)); // T08b: a herb picked alive stays picked
        var carcass = new Carcass { CreatureId = who.CreatureId, IsBoar = boar, Kind = kind, Rare = rare, Parts = parts, Position = at, Name = Safe(who.CreatureId).Replace('#', '_') + "_carcass" };
        if (who is Deer { Herd: { } herd }) herd.Own(carcass); // T08e: with its herd
        if (who is Wolf { Pack: { } pack } wolfBody) { pack.Own(carcass); carcass.Variant = (int)wolfBody.Coat; } // T08f: with its pack, in its coat
        if (who is Pheasant { Flock: { } flock }) flock.Own(carcass); // it goes with its flock when the block unloads
        if (who is Duck { Flock: { } ducks }) ducks.Own(carcass); // T08h: with its flock (made by the game, not by a block)
        if (who is Viper { Nest: { } nest }) nest.Own(carcass); // T08b: with its stone
        if (who is Grasshopper { Tuft: { } gt }) gt.Own(carcass); // T08c: with its tuft
        if (who is Mantis { Tuft: { } mt }) mt.Own(carcass);
        // the carcass belongs to the same chunk as the animal did
        foreach (var ch in _chunks.Values)
            if (ch.Nodes.Remove(node)) { ch.Nodes.Add(carcass); break; }
        Objects.CallDeferred(Node.MethodName.AddChild, carcass);
        node.QueueFree();
        CreatureDied?.Invoke(who, at);
    }

    /// <summary>Removes a node from its chunk's bookkeeping and frees it (a pickup taken, an emptied carcass).</summary>
    public void Remove(Node n)
    {
        foreach (var ch in _chunks.Values) if (ch.Nodes.Remove(n)) break;
        n.QueueFree();
    }
}
