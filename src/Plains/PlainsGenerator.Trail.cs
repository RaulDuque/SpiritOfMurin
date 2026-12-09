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

    internal const int CreekTrailMaxTiles = 20;
    internal static IReadOnlyList<Vector2I> TrailDirections => TrailSteps;
    private readonly HashSet<Vector2I> _creekTrailTiles = new();

    public void SetCreekTrail(IReadOnlyList<Vector2I> tiles)
    {
        _creekTrailTiles.Clear();
        _creekTrailTiles.UnionWith(tiles);
    }

    public bool IsCreekTrail(Vector2I tile) => _creekTrailTiles.Contains(tile) || _creekTrailBranches.Contains(tile);
    public bool IsTrailBranch(Vector2I tile) => _creekTrailBranches.Contains(tile);
    public bool IsTrailCairn(Vector2I tile) => _creekTrailCairns.Contains(tile);

    private readonly HashSet<Vector2I> _creekTrailBranches = new();
    private readonly HashSet<Vector2I> _creekTrailCairns = new();

    /// <summary>Adds up to three short dry side paths and marks their junctions on the main route.</summary>
    public void AddCreekTrailBranches(IReadOnlyList<Vector2I> route, IReadOnlySet<Vector2I> dugGround)
    {
        _creekTrailBranches.Clear();
        _creekTrailCairns.Clear();
        if (route.Count < 24) return;

        for (int part = 1; part <= 3; part++)
        {
            int middle = route.Count * part / 4;
            for (int index = middle; index < Math.Min(route.Count - 4, middle + 8); index++)
            {
                var junction = route[index];
                var side = Vector2I.Left;
                if (TileAt(junction.X, junction.Y) == TileKind.Ford) continue;
                var spur = new List<Vector2I>();
                for (int step = 1; step <= 3; step++)
                {
                    var tile = junction + side * step;
                    if (IsCreekTrail(tile) || TileAt(tile.X, tile.Y) is TileKind.Ford or TileKind.Water
                        || !IsTrailGround(tile, dugGround)
                        || TrailSteps.Any(direction => tile + direction != junction && IsCreekTrail(tile + direction)))
                        break;
                    spur.Add(tile);
                }
                if (spur.Count < 2) continue;
                _creekTrailBranches.UnionWith(spur);
                _creekTrailCairns.Add(junction);
                break;
            }
        }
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

    /// <summary>Finds a walkable route along the creek without stamping terrain or removing features.</summary>
    public List<Vector2I> FindCreekTrail(IReadOnlySet<Vector2I> dugGround)
    {
        if (Empty || Village is not { } village) return new();

        var gate = TileOfPixel(village.GatePixel) + Vector2I.Up;
        int firstRow = TileOfPixel(StartPixel).Y + 1;
        int ford = NextFordEnd(firstRow, gate.Y);
        if (ford < 0) return new();

        int reach = Settings.ChunkTiles;
        var westBank = new Vector2I(Mathf.FloorToInt(CreekX(ford) - CreekReachAt(ford).HalfWidth - 1f), ford);
        var candidate = westBank;
        while (!IsTrailGround(candidate, dugGround))
        {
            candidate += Vector2I.Left;
            if (westBank.X - candidate.X >= reach) return new();
        }

        var frontier = new PriorityQueue<(Vector2I Tile, int Cost), (int Estimate, int Order)>();
        var cost = new Dictionary<Vector2I, int> { [candidate] = 0 };
        var cameFrom = new Dictionary<Vector2I, Vector2I>();
        int order = 0;
        frontier.Enqueue((candidate, 0), (0, order++));
        while (frontier.TryDequeue(out var entry, out _))
        {
            var (tile, costSoFar) = entry;
            if (costSoFar != cost[tile]) continue;
            if (tile == gate)
            {
                var route = new List<Vector2I> { gate };
                while (cameFrom.TryGetValue(tile, out tile)) route.Add(tile);
                route.Reverse();
                return route.Count <= CreekTrailMaxTiles
                    ? route : route.GetRange(route.Count - CreekTrailMaxTiles, CreekTrailMaxTiles);
            }

            foreach (var step in TrailSteps)
            {
                var next = tile + step;
                if (next.Y < ford || next.Y > gate.Y) continue;
                float bankOffset = next.X + 0.5f - CreekX(next.Y);
                if (Mathf.Abs(bankOffset) > reach && Mathf.Abs(next.X - gate.X) > reach) continue;
                if (!IsTrailGround(next, dugGround)) continue;

                // Prefer staying on the west bank and rejoining it at the first practical ford.
                int distanceFromCreek = Mathf.CeilToInt(Mathf.Abs(bankOffset));
                int eastBankCost = bankOffset >= CreekReachAt(next.Y).HalfWidth ? reach : 0;
                int nextCost = costSoFar + 1 + distanceFromCreek + eastBankCost;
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

