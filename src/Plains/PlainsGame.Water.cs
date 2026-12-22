using System.Collections.Generic;
using System.Linq;
using Godot;
using SpiritOfMurin.Creatures;
using SpiritOfMurin.Save;

namespace SpiritOfMurin.Plains;

/// <summary>
/// T09 — the water and the vegetation on the game's side: the one depth query for the swordsman's step (the ford's and the
/// lake rim's slowness applied once), the ripples and drops of whoever wades near the view (capped), the creek's current and
/// the lake's swell, the lakes' fish, the contacts the grass reads (bodies, Ki shots, blade cuts) and where the lakes may go
/// in an older journey. Design: <c>design/gdd/clima-e-agua.md</c>; numbers: <c>plains_ambient.json</c> (<c>water_fx</c>,
/// <c>vegetation</c>, <c>fish</c>) and <c>plains_worldgen.json</c> (<c>lakes</c>).
/// </summary>
public partial class PlainsGame
{
    /// <summary>The moving water surface (T09).</summary>
    public WaterSurface Surface { get; private set; } = null!;
    private readonly Dictionary<ulong, (Vector2 Last, float Timer)> _waders = new();
    private readonly Dictionary<string, FishShoal> _shoals = new();
    private readonly List<(VegetationTouch.Cut Cut, int Frames)> _cuts = new();
    private int _lastCutSwing = -1;
    private float _playerSplashT, _shoalCheck;
    private bool _wasSwimming;

    /// <summary>The depth under the swordsman's feet (T09).</summary>
    public WaterDepth PlayerDepth { get; private set; }

    /// <summary>The fish shoals alive now (checks).</summary>
    public IReadOnlyCollection<FishShoal> Shoals => _shoals.Values;

    /// <summary>The depth at a world pixel, read from the cached chunks (fast; the same answer as <see cref="PlainsGenerator.DepthAt"/>).</summary>
    public WaterDepth DepthUnder(Vector2 p) => _villageDeck.HasPoint(p)
        ? WaterDepth.Land
        : PlainsGenerator.DepthOf(TileUnder(p));

    // the ground at a tile through the cached chunks (the water surface and the weather read many tiles a frame)
    private TileKind CachedTile(int tx, int ty)
    {
        int ts = Gen.Settings.TileSize;
        return TileUnder(new Vector2((tx + 0.5f) * ts, (ty + 0.5f) * ts));
    }

    private void SetupWater()
    {
        VegetationTouch.Clear();
        VegetationTouch.Settings = Ambient.Vegetation;
        VegetationTouch.Thrown = (at, way, n) => Leaves.Burst(at, way, n);
        Ripples.Settings = Ambient.WaterFx;
        Surface = new WaterSurface { Settings = Ambient.WaterFx, Gen = Gen, Tile = CachedTile, Around = Player, ZIndex = -8, Name = "Superficie" };
        GetNode<Node2D>("World").AddChild(Surface);
    }

    // T09: where the lakes may go — a new journey anywhere the rules allow; an older journey (no record yet) never over the
    // chunks it explored or touched (what it saw and mined stays as it was); the record is kept in the save.
    // T13: the lakes grew (size classes, generation 2). A journey written with lakes but before the T13 may have seen T09
    // lakes: every cell of lakes near what it knows keeps the T09 lake, outline and all (see LegacyLakeCells); the rest of
    // the world draws the new sizes. A journey from before the lakes saw none, so it gets the new sizes away from its chunks
    private void PlaceLakes(SaveData? d)
    {
        if (d == null) { Gen.SetLakeLegacyCells(System.Array.Empty<Vector2I>()); Gen.SetLakeBlocked(System.Array.Empty<Vector2I>()); return; }
        if (d.LakeBlocked != null)
        {
            Gen.SetLakeLegacyCells(d.LakeGeneration >= PlainsGenerator.LakeGenerationCurrent
                ? (d.LakeLegacyCells ?? new()).Where(c => c.Length == 2).Select(c => new Vector2I(c[0], c[1]))
                : LegacyLakeCells(d));
            Gen.SetLakeBlocked(d.LakeBlocked.Where(c => c.Length == 2).Select(c => new Vector2I(c[0], c[1])));
            return;
        }
        Gen.SetLakeLegacyCells(System.Array.Empty<Vector2I>());
        var blocked = new HashSet<Vector2I>(Explored);
        foreach (var t in OccupiedTiles(d)) blocked.Add(Gen.ChunkOfTile(t.X, t.Y));
        Gen.SetLakeBlocked(blocked);
    }

    // T13: the cells of lakes an older journey (lakes, but no size classes) may have seen or relies on: every cell within one
    // chunk of an explored or touched chunk (the view reaches past the chunk you stand in), the cells of the Pá Velha, of the
    // first cave and of the holes dug, and the lakes of the duck flocks that are away (their home and where they went)
    private HashSet<Vector2I> LegacyLakeCells(SaveData d)
    {
        int cc = Gen.LakeCellChunks;
        var cells = new HashSet<Vector2I>();
        void Chunk(Vector2I c)
        {
            for (int dy = -1; dy <= 1; dy++)
                for (int dx = -1; dx <= 1; dx++)
                    cells.Add(new Vector2I(Mathf.FloorToInt((float)(c.X + dx) / cc), Mathf.FloorToInt((float)(c.Y + dy) / cc)));
        }
        void Tile(int tx, int ty) => Chunk(Gen.ChunkOfTile(tx, ty));
        foreach (var c in Explored) Chunk(c);
        foreach (var c in d.LakeBlocked ?? new()) if (c.Length == 2) Chunk(new Vector2I(c[0], c[1]));
        foreach (var t in OccupiedTiles(d)) Tile(t.X, t.Y);
        if (d.OldShovel is { Length: 2 } o) Tile(o[0], o[1]);
        if (d.CaveFirst is { Length: 2 } f) Tile(f[0], f[1]);
        foreach (var r in d.Digs ?? new()) if (DigRules.TileOf(r.Id) is { } t) Tile(t.X, t.Y);
        foreach (var (flock, away) in d.DucksAway ?? new())
        {
            if (flock.StartsWith("duckflock@") && flock["duckflock@".Length..].Split(',') is { Length: 2 } p && int.TryParse(p[0], out int hx) && int.TryParse(p[1], out int hy))
                cells.Add(Gen.LakeCellOfTile(hx, hy));
            if (away.Lake.StartsWith("lago@") && away.Lake["lago@".Length..].Split(',') is { Length: 2 } q && int.TryParse(q[0], out int lx) && int.TryParse(q[1], out int ly))
                cells.Add(new Vector2I(lx, ly));
        }
        return cells;
    }

    private Vector2? _lastWetFoot;

    // every frame (from the ambience): the step's depth and speed, the ripples, the contacts for the plants, the fish
    private void UpdateWater(float dt)
    {
        var foot = Player.GlobalPosition;
        PlayerDepth = DepthUnder(foot);
        if (PlayerDepth == WaterDepth.Bank && _lastWetFoot is { } previous
            && foot.DistanceSquaredTo(previous) < Gen.Settings.TileSize * Gen.Settings.TileSize)
        {
            var tile = Gen.TileOfPixel(foot);
            if (Gen.OnSteepCreekBank(tile.X, tile.Y))
            {
                Player.GlobalPosition = previous;
                PlayerDepth = DepthUnder(previous);
            }
        }
        _lastWetFoot = PlayerDepth is WaterDepth.Shallow or WaterDepth.Deep ? Player.GlobalPosition : null;
        UpdateDeepWater(PlayerDepth == WaterDepth.Deep, dt);
        // the one place the terrain slows the step: swimming, or wading in shallow water (ford or lake rim) — never both
        Player.TerrainSpeed = Player.OnWater == WaterState.Swim ? Ambient.DeepWater.SwimSpeed : PlayerDepth == WaterDepth.Shallow ? Ambient.ShallowSpeed : 1f;
        if (PlayerDepth is WaterDepth.Shallow or WaterDepth.Deep && !Player.InputLocked)
        {
            var tile = Gen.TileOfPixel(Player.GlobalPosition);
            if (Gen.InCreekChannel(tile.X, tile.Y))
            {
                float rapid = Gen.CreekReachAt(tile.Y).Rapid;
                float drift = rapid * Gen.Settings.CreekRapidSpeed * (PlayerDepth == WaterDepth.Deep ? 1 : 0.38f);
                if (drift > 0.1f && Player.OnWater != WaterState.Walk)
                    Player.MoveAndCollide(Gen.CreekFlowDirection(tile.Y) * (dt * drift));
            }
        }
        var fx = Ambient.WaterFx;
        bool moving = Player.Velocity.LengthSquared() > 1;
        // 2026-12-01: jumping into deep water (or climbing out) splashes; a swimmer strokes and, floating still, rings softly
        bool swimming = Player.OnWater == WaterState.Swim;
        if (swimming != _wasSwimming)
        {
            _wasSwimming = swimming;
            Ripples.Add(Player.GlobalPosition, fx.EnterRippleSize);
            Ripples.Add(Player.GlobalPosition + new Vector2(0, 2), fx.EnterRippleSize * 0.6f);
            Ripples.Splash(Player.GlobalPosition, swimming ? Player.Velocity : -Player.Velocity, swimming ? fx.EnterSplashDrops : fx.EnterSplashDrops / 2);
            _playerSplashT = fx.SwimStroke;
        }
        if (swimming)
        {
            _playerSplashT -= dt;
            if (_playerSplashT <= 0)
            {
                _playerSplashT = moving ? fx.SwimStroke : fx.SwimIdleRipple;
                Ripples.Add(Player.GlobalPosition + new Vector2(0, -2), moving ? 1.1f : 0.7f);
                if (moving) Ripples.Splash(Player.GlobalPosition + Player.Velocity.Normalized() * 6, Player.Velocity, 2);
            }
        }
        else if ((PlayerDepth == WaterDepth.Shallow || Player.OnWater != WaterState.None) && moving)
        {
            _playerSplashT -= dt;
            if (_playerSplashT <= 0)
            {
                _playerSplashT = fx.SplashInterval;
                Ripples.Add(Player.GlobalPosition, 1f);
                if (PlayerDepth == WaterDepth.Shallow) Ripples.Splash(Player.GlobalPosition, Player.Velocity, fx.DropsPerStep);
            }
        }
        else if (!moving) _playerSplashT = 0; // standing still: no new rings, the old ones fade; the next step splashes at once
        UpdateWaders(dt);
        UpdateTouch();
        _shoalCheck -= dt;
        if (_shoalCheck <= 0) { _shoalCheck = 0.5f; UpdateShoals(); UpdateDucks(); } // T08h: the ducks of the lakes near
        bool inLake = PlayerDepth is WaterDepth.Shallow or WaterDepth.Deep;
        foreach (var s in _shoals.Values) s.PlayerInWater = inLake && Gen.LakeAt(Gen.TileOfPixel(Player.GlobalPosition).X, Gen.TileOfPixel(Player.GlobalPosition).Y)?.Id == s.Lake.Id;
    }

    // the animals that wade near the view: a ring each step in shallow water (a deer crossing leaves a line of them); the hawk
    // only when it touches the water (in the air its shadow is all it leaves); capped by the ripples' own limit
    private readonly HashSet<ulong> _wadersSeen = new();

    private void UpdateWaders(float dt)
    {
        var fx = Ambient.WaterFx;
        Vector2 me = Player.GlobalPosition;
        var seen = _wadersSeen; // P3: one set, cleared each step (not a new one)
        seen.Clear();
        foreach (var n in GetTree().Cached("creatures"))
        {
            if (n is not Node2D body || !IsInstanceValid(body)) continue;
            if (body.GlobalPosition.DistanceSquaredTo(me) > fx.NearPx * fx.NearPx) continue;
            ulong id = body.GetInstanceId();
            seen.Add(id);
            var p = body.GlobalPosition;
            if (!_waders.TryGetValue(id, out var w)) { _waders[id] = (p, 0); continue; }
            float moved = p.DistanceTo(w.Last);
            float timer = w.Timer - dt;
            if (n is Hawk hk && hk.Brain.Altitude > 3) { _waders[id] = (p, timer); continue; }
            if (n is Duck { Submerged: true } or Duck { Height: > 3 }) { _waders[id] = (p, timer); continue; } // T08h: under the water or in the air: no ring
            if (n is Rabbit rb && !rb.Brain.Visible) { _waders[id] = (p, timer); continue; }
            var depth = DepthUnder(p);
            if (depth is WaterDepth.Shallow or WaterDepth.Deep && moved > 8 * dt && timer <= 0)
            {
                timer = fx.SplashInterval * (n is Deer or Boar or Wolf ? 1.1f : 1.4f);
                float size = n is Deer or Boar ? 1.1f : n is Hawk ? 1.3f : n is Rabbit or Duck ? 0.6f : 0.9f;
                if (Ripples.Add(p, size) && depth == WaterDepth.Shallow) Ripples.Splash(p, p - w.Last, n is Hawk ? fx.DropsPerStep + 2 : fx.DropsPerStep - 1);
            }
            _waders[id] = (p, timer);
        }
        if (_waders.Count > seen.Count + 32) foreach (var k in _waders.Keys.Where(k => !seen.Contains(k)).ToList()) _waders.Remove(k);
    }

    // the contacts the grass, the reeds, the bushes and the flowers read this frame
    private void UpdateTouch()
    {
        var vs = Ambient.Vegetation;
        VegetationTouch.Bodies.Clear();
        VegetationTouch.Pushes.Clear();
        Vector2 me = Player.GlobalPosition;
        VegetationTouch.Bodies.Add(new VegetationTouch.Body(me, Player.Velocity, vs.PlayerRadius));
        foreach (var n in GetTree().Cached("creatures"))
        {
            if (n is not Node2D body || !IsInstanceValid(body) || body.GlobalPosition.DistanceSquaredTo(me) > vs.NearPx * vs.NearPx) continue;
            if (n is Hawk hk && hk.Brain.Altitude > 3) continue; // in the air it does not touch the grass
            if (n is Rabbit rb && !rb.Brain.Visible) continue;
            if (n is Duck { Submerged: true } or Duck { Height: > 3 }) continue; // T08h
            Vector2 v = body is CharacterBody2D cb ? cb.Velocity : n is Duck ? (body.GlobalPosition - (_waders.TryGetValue(body.GetInstanceId(), out var wd) ? wd.Last : body.GlobalPosition)) * 60 : Vector2.Zero;
            float r = n is Rabbit or Grasshopper or Duck ? vs.RabbitRadius : vs.AnimalRadius; // a rabbit (and a duck) opens only its path
            VegetationTouch.Bodies.Add(new VegetationTouch.Body(body.GlobalPosition, v, r));
        }
        foreach (var w in Waves)
            if (IsInstanceValid(w) && !w.Done && w.Foot.DistanceSquaredTo(me) < vs.NearPx * vs.NearPx)
                VegetationTouch.Pushes.Add(new VegetationTouch.Push(w.Foot, w.Shot.Dir, vs.KiRadius, vs.KiStrength));
        // the cuts live a few frames, so every chunk that holds a part of the arc reads them once
        VegetationTouch.Cuts.Clear();
        for (int i = _cuts.Count - 1; i >= 0; i--)
        {
            var (c, f) = _cuts[i];
            if (f <= 0) { _cuts.RemoveAt(i); continue; }
            _cuts[i] = (c, f - 1);
            VegetationTouch.Cuts.Add(c);
        }
    }

    // T09: the blade passing over cuttable grass (tufts and reeds, not the herbs to pick nor the trees and bamboo, which keep
    // their own rules) flattens it at the blade's real reach and arc, and throws bits the way it cut
    private void CutGrass(Vector2 origin, Vector2 dir, float reach, int swing)
    {
        if (swing == _lastCutSwing) return;
        _lastCutSwing = swing;
        _cuts.Add((new VegetationTouch.Cut(origin, dir, reach, Player.BladeArcDegrees, swing), 3));
    }

    // a shoal for each lake near the view; freed when it is far
    private void UpdateShoals()
    {
        var fs = Ambient.Fish;
        int ts = Gen.Settings.TileSize;
        var here = Gen.TileOfPixel(Player.GlobalPosition);
        var keep = new HashSet<string>();
        foreach (var lake in Gen.LakesNear(here, fs.NearPx / ts))
        {
            if (lake.CentrePixel(ts).DistanceTo(Player.GlobalPosition) > fs.NearPx + (lake.Generation == 3 ? lake.Reach : lake.Radius) * ts) continue;
            keep.Add(lake.Id);
            if (_shoals.ContainsKey(lake.Id)) continue;
            var s = new FishShoal { Lake = lake, Gen = Gen, Settings = fs, Player = Player, ZIndex = -9, Name = "Peixes_" + lake.Id.Replace('@', '_').Replace(',', '_') };
            GetNode<Node2D>("World").AddChild(s);
            _shoals[lake.Id] = s;
        }
        foreach (var id in _shoals.Keys.Where(k => !keep.Contains(k)).ToList()) { _shoals[id].QueueFree(); _shoals.Remove(id); }
    }

    private void SnapshotLakes(SaveData d)
    {
        d.LakeBlocked = Gen.LakeBlocked.OrderBy(c => c.X).ThenBy(c => c.Y).Select(c => new[] { c.X, c.Y }).ToList();
        d.LakeGeneration = Gen.HasBasins ? PlainsGenerator.BasinGeneration : PlainsGenerator.LakeGenerationCurrent;
        d.LakeLegacyCells = Gen.LakeLegacyCells.OrderBy(c => c.X).ThenBy(c => c.Y).Select(c => new[] { c.X, c.Y }).ToList();
    }
}
