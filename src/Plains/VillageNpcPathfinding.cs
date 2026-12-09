using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

namespace SpiritOfMurin.Plains;

/// <summary>Finds a short route through the village's existing road rectangles.</summary>
public sealed class VillageNpcPathfinding
{
    private const float JoinMargin = 8f;
    private readonly VillageGround _ground;
    private readonly Rect2[] _roads;
    private readonly Vector2[] _centres;
    private readonly List<int>[] _links;

    /// <summary>Builds a route graph from the ground paths after the village layout is complete.</summary>
    public VillageNpcPathfinding(VillageGround ground)
    {
        _ground = ground;
        _roads = ground.Paths.FindAll(path => path.Size.X > 0 && path.Size.Y > 0).ToArray();
        _centres = new Vector2[_roads.Length];
        _links = new List<int>[_roads.Length];
        for (int i = 0; i < _roads.Length; i++)
        {
            _centres[i] = _roads[i].GetCenter();
            _links[i] = new List<int>();
        }

        for (int i = 0; i < _roads.Length; i++)
        for (int j = i + 1; j < _roads.Length; j++)
        {
            if (!Touches(_roads[i], _roads[j])) continue;
            _links[i].Add(j);
            _links[j].Add(i);
        }
    }

    /// <summary>Returns world-space points from <paramref name="from"/> to <paramref name="to"/>.</summary>
    public Vector2[] FindPath(Vector2 from, Vector2 to)
    {
        if (_roads.Length == 0) return new[] { from, to };

        Vector2 start = _ground.ToLocal(from), goal = _ground.ToLocal(to);
        int first = NearestRoad(start), last = NearestRoad(goal);
        var chain = FindRoadChain(first, last);
        if (chain.Count == 0) return new[] { from, to };

        var points = new List<Vector2>(chain.Count + 2) { from };
        foreach (int i in chain)
        {
            Vector2 point = _ground.ToGlobal(_centres[i]);
            if (points[^1].DistanceSquaredTo(point) > 4f) points.Add(point);
        }
        if (points[^1].DistanceSquaredTo(to) > 4f) points.Add(to);
        return points.ToArray();
    }

    private List<int> FindRoadChain(int start, int goal)
    {
        if (start == goal) return new List<int> { start };

        var open = new List<int> { start };
        var closed = new bool[_roads.Length];
        var previous = new int[_roads.Length];
        var cost = new float[_roads.Length];
        Array.Fill(previous, -1);
        Array.Fill(cost, float.PositiveInfinity);
        cost[start] = 0;

        while (open.Count > 0)
        {
            int best = 0;
            float bestScore = float.PositiveInfinity;
            for (int i = 0; i < open.Count; i++)
            {
                int candidate = open[i];
                float score = cost[candidate] + _centres[candidate].DistanceTo(_centres[goal]);
                if (score >= bestScore) continue;
                best = i;
                bestScore = score;
            }

            int current = open[best];
            open.RemoveAt(best);
            if (current == goal) return Rebuild(previous, goal);
            if (closed[current]) continue;
            closed[current] = true;

            foreach (int next in _links[current])
            {
                if (closed[next]) continue;
                float nextCost = cost[current] + _centres[current].DistanceTo(_centres[next]);
                if (nextCost >= cost[next]) continue;
                cost[next] = nextCost;
                previous[next] = current;
                if (!open.Contains(next)) open.Add(next);
            }
        }

        return new List<int>();
    }

    private int NearestRoad(Vector2 point)
    {
        int nearest = 0;
        float distance = float.PositiveInfinity;
        for (int i = 0; i < _roads.Length; i++)
        {
            Vector2 closest = new(
                Mathf.Clamp(point.X, _roads[i].Position.X, _roads[i].End.X),
                Mathf.Clamp(point.Y, _roads[i].Position.Y, _roads[i].End.Y));
            float candidate = point.DistanceSquaredTo(closest);
            if (candidate >= distance) continue;
            distance = candidate;
            nearest = i;
        }
        return nearest;
    }

    private static List<int> Rebuild(int[] previous, int goal)
    {
        var route = new List<int>();
        for (int at = goal; at >= 0; at = previous[at]) route.Add(at);
        route.Reverse();
        return route;
    }

    private static bool Touches(Rect2 a, Rect2 b)
        => a.Position.X <= b.End.X + JoinMargin && a.End.X + JoinMargin >= b.Position.X
        && a.Position.Y <= b.End.Y + JoinMargin && a.End.Y + JoinMargin >= b.Position.Y;
}
