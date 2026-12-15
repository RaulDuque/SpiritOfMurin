using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

namespace SpiritOfMurin.Plains;

public sealed partial class PlainsGenerator
{
    private static readonly Vector2I[] TrailSteps =
    {
        Vector2I.Down, Vector2I.Left, Vector2I.Right, Vector2I.Up
    };

    private readonly Dictionary<Vector2I, int> _trailWidths = new();
    private readonly Dictionary<Vector2I, Vector2> _trailMarkers = new();
    public int TrailWidth(Vector2I tile) => _trailWidths.GetValueOrDefault(tile);
    internal bool NearTrail(Vector2I tile)
    {
        if (IsCreekTrail(tile)) return true;
        for (int y = -1; y <= 1; y++)
        for (int x = -1; x <= 1; x++)
            if (TrailWidth(tile + new Vector2I(x, y)) > 0) return true;
        return false;
    }
    internal Vector2 MarkerOffset(Vector2I tile) => _trailMarkers[tile];
    internal static IReadOnlyList<Vector2I> TrailDirections => TrailSteps;
    private readonly HashSet<Vector2I> _creekTrailTiles = new();

    public void SetCreekTrail(IReadOnlyList<Vector2I> tiles)
    {
        _creekTrailTiles.Clear();
        _creekTrailBranches.Clear();
        _creekTrailCairns.Clear();
        _trailMarkers.Clear();
        _creekTrailTiles.UnionWith(tiles);
        _trailWidths.Clear();
        int last = tiles.Count - 1, arrival = Math.Max(last / 2, last - 3 * Settings.ChunkTiles);
        for (int i = 0; i <= last; i++)
        {
            float t = i <= arrival ? (float)i / Math.Max(1, arrival) : (float)(i - arrival) / (last - arrival);
            _trailWidths[tiles[i]] = (i <= arrival ? 32 : 48) + Mathf.RoundToInt(16 * t * t * (3 - 2 * t));
        }
    }

    public bool IsCreekTrail(Vector2I tile) => _creekTrailTiles.Contains(tile) || _creekTrailBranches.Contains(tile);
    internal HashSet<Vector2I> TrailBranches => _creekTrailBranches;
    public bool IsTrailBranch(Vector2I tile) => _creekTrailBranches.Contains(tile);
    public bool IsTrailCairn(Vector2I tile) => _creekTrailCairns.Contains(tile);

    private readonly HashSet<Vector2I> _creekTrailBranches = new();
    private readonly HashSet<Vector2I> _creekTrailCairns = new();

    /// <summary>Adds up to three short dry side paths and marks their junctions on the main route.</summary>
    public void AddCreekTrailBranches(IReadOnlyList<Vector2I> route)
    {
        // The same base terrain must give the same branches even after the player digs.
        foreach (var old in _creekTrailBranches)
            if (!_creekTrailTiles.Contains(old)) _trailWidths.Remove(old);
        _creekTrailBranches.Clear();
        _creekTrailCairns.Clear();
        _trailMarkers.Clear();
        if (route.Count < 24) return;

        var used = new List<int>(3);
        for (int part = 1; part <= 3; part++)
        {
            int middle = route.Count * part / 4;
            for (int delta = 0; delta < route.Count / 2; delta++)
            {
                int index = middle + (delta % 2 == 0 ? delta / 2 : -(delta + 1) / 2);
                if (index < 3 || index >= route.Count - 4 || TooClose(used, index, route)) continue;
                var junction = route[index];
                if (!IsFordRow(junction.Y) || TileAt(junction.X, junction.Y) is TileKind.Ford or TileKind.Water) continue;
                var forward = route[index + 1] - junction;
                bool placed = false;
                foreach (var side in TrailSteps)
                {
                    if (side == forward || side == route[index - 1] - junction) continue;
                    var spur = new List<Vector2I>(3);
                    for (int step = 1; step <= 3; step++)
                    {
                        var tile = junction + side * step;
                        if (IsCreekTrail(tile) || TileAt(tile.X, tile.Y) is TileKind.Ford or TileKind.Water
                            || !IsTrailGround(tile, NoHoles)
                            || TrailSteps.Any(d => tile + d != junction && IsCreekTrail(tile + d))) break;
                        spur.Add(tile);
                    }
                    if (spur.Count < 2 || !TrailSteps.Any(d => !spur.Contains(spur[^1] + d)
                        && IsTrailGround(spur[^1] + d, NoHoles))) continue;
                    var normal = new Vector2I(-forward.Y, forward.X);
                    if (normal == side || normal == route[index - 1] - junction) normal = -normal;
                    var shoulder = junction + normal;
                    if (IsCreekTrail(shoulder) || TileAt(shoulder.X, shoulder.Y) is TileKind.Ford or TileKind.Water
                        || !IsTrailGround(shoulder, NoHoles)) continue;
                    _creekTrailBranches.UnionWith(spur);
                    foreach (var t in spur) _trailWidths[t] = 24;
                    _creekTrailCairns.Add(junction);
                    _trailMarkers[junction] = (Vector2)forward * 12 + (Vector2)normal * 14;
                    used.Add(index);
                    placed = true;
                    break;
                }
                if (placed) break;
            }
        }
    }

    private bool TooClose(List<int> used, int index, IReadOnlyList<Vector2I> route)
    {
        foreach (int i in used)
            if (Math.Abs(i - index) < 8 || Math.Abs(route[i].Y - route[index].Y) < Settings.FordLength) return true;
        return false;
    }

    public List<Vector2I> FindTrailDetour(Vector2I start, Vector2I end, Vector2I obstacle, IReadOnlySet<Vector2I> blocked)
    {
        var frontier = new Queue<Vector2I>();
        var previous = new Dictionary<Vector2I, Vector2I> { [start] = start };
        frontier.Enqueue(start);
        while (frontier.TryDequeue(out var tile))
        {
            if (tile == end)
            {
                var route = new List<Vector2I>();
                for (; tile != start; tile = previous[tile]) route.Add(tile);
                route.Reverse();
                return route;
            }

            foreach (var step in TrailSteps)
            {
                var next = tile + step;
                int distance = Mathf.Abs(next.X - obstacle.X) + Mathf.Abs(next.Y - obstacle.Y);
                if (distance > 3 || previous.ContainsKey(next) || !IsTrailGround(next, blocked)) continue;
                previous.Add(next, tile);
                frontier.Enqueue(next);
            }
        }
        return new();
    }

    public List<Vector2I> FindCreekTrail(IReadOnlySet<Vector2I> dugGround)
        => ResolveTrail(null, dugGround);

    // A short list is not evidence of loss. Replay the historical search before accepting a suffix.
    internal List<Vector2I> ResolveTrail(List<int[]>? saved, IReadOnlySet<Vector2I> dugGround)
    {
        if (Empty || Village is not { } village || saved is { Count: > 65536 }) return new();
        var gate = TileOfPixel(village.GatePixel) + Vector2I.Up;
        int first = TileOfPixel(StartPixel).Y + 1;
        if (gate.Y <= first || (long)gate.Y - first > 65536) return new();
        var original = new List<Vector2I>();
        if (saved is { Count: > 0 })
        {
            var seen = new HashSet<Vector2I>();
            foreach (var pair in saved)
            {
                if (pair is not { Length: 2 } || Math.Abs((long)pair[0]) > 1000000 || pair[1] < first || pair[1] > gate.Y) return new();
                var t = new Vector2I(pair[0], pair[1]);
                if (!seen.Add(t) || (original.Count > 0 &&
                    Math.Abs((long)t.X - original[^1].X) + Math.Abs((long)t.Y - original[^1].Y) != 1)
                    || !IsTrailGround(t, NoHoles)) return new();
                original.Add(t);
            }
            if (original[^1] != gate || original.Count < 2) return new();
            var start = original[0];
            if (IsFordRow(start.Y) && !IsFordRow(start.Y + 1) && start.X < CreekX(start.Y)
                && CreekX(start.Y) - start.X <= Settings.ChunkTiles + CreekReachAt(start.Y).HalfWidth + 1)
                return original;
            if (original.Count != 20) return new();
        }

        int budget = 65536;
        if (original.Count == 0) return PlanTrail(first, gate, dugGround, ref budget, false);

        // Old generation used the first ford only. Try the two reproducible states:
        // current excavations, then pre-excavation terrain. Never guess a connector.
        var path = PlanTrail(first, gate, dugGround, ref budget, true);
        if (!HasSuffix(path, original) && dugGround.Count != 0 && budget > 0)
            path = PlanTrail(first, gate, NoHoles, ref budget, true);
        if (!HasSuffix(path, original)) return new();
        path.RemoveRange(path.Count - original.Count, original.Count);
        path.AddRange(original);
        return path;
    }

    private static bool HasSuffix(List<Vector2I> path, List<Vector2I> suffix)
    {
        int offset = path.Count - suffix.Count;
        if (offset <= 0) return false;
        for (int i = 0; i < suffix.Count; i++)
            if (path[offset + i] != suffix[i]) return false;
        return true;
    }

    private List<Vector2I> PlanTrail(int first, Vector2I gate, IReadOnlySet<Vector2I> dugGround,
        ref int budget, bool historical)
    {
        var blocked = new Dictionary<Vector2I, bool>();
        for (int attempt = 0; attempt < (historical ? 1 : 32) && first < gate.Y && budget > 0; attempt++)
        {
            int ford = NextFordEnd(first, gate.Y);
            if (ford < 0) break;
            first = ford + 1;
            var bank = new Vector2I(Mathf.FloorToInt(CreekX(ford) - CreekReachAt(ford).HalfWidth - 1f), ford);
            var candidate = bank;
            while (bank.X - candidate.X < Settings.ChunkTiles && !IsTrailGround(candidate, dugGround))
                candidate += Vector2I.Left;
            if (bank.X - candidate.X >= Settings.ChunkTiles) continue;
            var path = SearchTrail(candidate, gate, dugGround, blocked, ref budget, historical);
            if (path.Count != 0) return path;
        }
        return new();
    }

    private static readonly HashSet<Vector2I> NoHoles = new();
    internal bool TrailClear(Vector2I tile) => IsTrailGround(tile, NoHoles);

    private List<Vector2I> SearchTrail(Vector2I candidate, Vector2I gate, IReadOnlySet<Vector2I> dugGround,
        Dictionary<Vector2I, bool> blocked, ref int budget, bool historical)
    {
        int ford = candidate.Y, reach = Settings.ChunkTiles;
        var frontier = new PriorityQueue<(Vector2I Tile, int Cost), (int Estimate, int Order)>();
        var cost = new Dictionary<Vector2I, int> { [candidate] = 0 };
        var cameFrom = new Dictionary<Vector2I, Vector2I>();
        int order = 0;
        frontier.Enqueue((candidate, 0), (0, order++));
        while (budget-- > 0 && frontier.TryDequeue(out var entry, out _))
        {
            var (tile, costSoFar) = entry;
            if (costSoFar != cost[tile]) continue;
            if (tile == gate)
            {
                var route = new List<Vector2I> { gate };
                while (cameFrom.TryGetValue(tile, out tile)) route.Add(tile);
                route.Reverse();
                return route;
            }

            foreach (var step in TrailSteps)
            {
                var next = tile + step;
                if (next.Y < ford || next.Y > gate.Y) continue;
                float bankOffset = next.X + 0.5f - CreekX(next.Y);
                if (Mathf.Abs(bankOffset) > reach && Mathf.Abs(next.X - gate.X) > reach) continue;
                if (!blocked.TryGetValue(next, out bool invalid))
                    blocked[next] = invalid = !IsTrailGround(next, dugGround);
                if (invalid) continue;

                // Prefer staying on the west bank and rejoining it at the first practical ford.
                int distanceFromCreek = Mathf.CeilToInt(Mathf.Abs(bankOffset));
                int eastBankCost = bankOffset >= CreekReachAt(next.Y).HalfWidth ? reach : 0;
                // A crossing must connect to the gate. Prefer fewer rows spent east of the creek.
                int nextCost = costSoFar + 1 + distanceFromCreek + eastBankCost;
                if (!historical && eastBankCost > 0 && next.Y > tile.Y) nextCost += 256;
                if (cost.TryGetValue(next, out int knownCost) && knownCost <= nextCost) continue;
                cost[next] = nextCost;
                cameFrom[next] = tile;
                int remaining = Mathf.Abs(gate.X - next.X) + Mathf.Abs(gate.Y - next.Y);
                frontier.Enqueue((next, nextCost), (nextCost + remaining, order++));
            }
        }

        return new();
    }

    private bool IsTrailGround(Vector2I tile, IReadOnlySet<Vector2I> dugGround)
    {
        if (dugGround.Contains(tile) || InVillage(tile.X, tile.Y) || !IsWalkableGround(TileAt(tile.X, tile.Y)))
            return false;
        if (InCreekChannel(tile.X, tile.Y) && !IsFordRow(tile.Y)
            && CreekReachAt(tile.Y).HalfWidth - Mathf.Abs(CreekOffsetAt(tile.X, tile.Y)) > Settings.CreekShallowShelf)
            return false;
        if (_crossings.Values.Any(area => area.Grow(1).HasPoint(tile))) return false;
        if (GroveAnchor is { } grove && tile.DistanceTo(grove) <= Settings.Grove.Radius) return false;
        if (DenAnchor is { } den && tile.DistanceTo(den) <= Settings.WolfDen.Radius) return false;
        return !BaseFeaturesAt(tile.X, tile.Y).Any(feature => feature.Kind is
            FeatureKind.Pine or FeatureKind.Boulder or FeatureKind.Bush or FeatureKind.Bamboo
            or FeatureKind.CaveMouth or FeatureKind.AncientTree or FeatureKind.Burrow
            or FeatureKind.Campfire or FeatureKind.MeditationMat);
    }
}

