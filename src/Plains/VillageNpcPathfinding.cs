using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

namespace SpiritOfMurin.Plains;

/// <summary>Finds routes that stay inside the village's existing path and avenue rectangles.</summary>
public sealed class VillageNpcPathfinding
{
    private const float JoinMargin = 8f;
    private const float PointEpsilonSquared = 0.01f;
    private readonly VillageGround _ground;
    private readonly Rect2[] _roads;
    private readonly List<Vector2> _points = new();
    private readonly List<List<Edge>> _edges = new();
    private readonly List<int>[] _roadPoints;

    private readonly record struct Edge(int To, float Cost);

    /// <summary>Builds the graph after both paths and avenues, including farm paths, have been laid out.</summary>
    public VillageNpcPathfinding(VillageGround ground)
    {
        _ground = ground;
        _roads = ground.Paths.Concat(ground.Avenues)
            .Where(road => road.Size.X > 0 && road.Size.Y > 0).ToArray();
        _roadPoints = new List<int>[_roads.Length];
        for (int i = 0; i < _roads.Length; i++) _roadPoints[i] = new List<int>();

        for (int i = 0; i < _roads.Length; i++)
        for (int j = i + 1; j < _roads.Length; j++)
        {
            if (!TryJoin(_roads[i], _roads[j], out var onFirst, out var onSecond)) continue;
            int a = AddPoint(onFirst), b = AddPoint(onSecond);
            AddRoadPoint(i, a);
            AddRoadPoint(j, b);
            AddEdge(_edges, a, b, onFirst.DistanceTo(onSecond));
        }

        // A rectangle is a walkable corridor: connecting its junctions stays inside it,
        // unlike connecting the centres of long, thin roads.
        for (int road = 0; road < _roads.Length; road++)
            ConnectInsideRoad(_roadPoints[road], _points, _edges);
    }

    /// <summary>Returns world-space waypoints; an unreachable route is empty rather than a straight-line shortcut.</summary>
    public Vector2[] FindPath(Vector2 from, Vector2 to)
    {
        Vector2 start = _ground.ToLocal(from), goal = _ground.ToLocal(to);
        if (_roads.Length == 0)
            return NoRoute(from, to, "the village has no walkable path rectangles");

        int[] startRoads = ContainingRoads(start), goalRoads = ContainingRoads(goal);
        if (startRoads.Length == 0 || goalRoads.Length == 0)
            return NoRoute(from, to, "an endpoint is outside every walkable path rectangle");

        var points = new List<Vector2>(_points);
        var edges = _edges.Select(list => new List<Edge>(list)).ToList();
        var roadPoints = _roadPoints.Select(list => new List<int>(list)).ToArray();
        int startNode = AddPoint(start, points, edges);
        int goalNode = AddPoint(goal, points, edges);
        foreach (int road in startRoads) AddRoadPoint(road, startNode, roadPoints);
        foreach (int road in goalRoads) AddRoadPoint(road, goalNode, roadPoints);
        foreach (var list in roadPoints) ConnectInsideRoad(list, points, edges);

        var route = FindRoute(startNode, goalNode, edges);
        if (route.Count == 0)
            return NoRoute(from, to, "the endpoint road components are disconnected");

        var result = new List<Vector2>(route.Count);
        foreach (int index in route)
        {
            Vector2 world = _ground.ToGlobal(points[index]);
            if (result.Count == 0 || result[^1].DistanceSquaredTo(world) > 4f)
                result.Add(world);
        }
        return result.ToArray();
    }

    private Vector2[] NoRoute(Vector2 from, Vector2 to, string reason)
    {
        GD.PushWarning($"Village NPC route unavailable ({reason}); staying put instead of crossing obstacles: {from} -> {to}");
        return Array.Empty<Vector2>();
    }

    private int[] ContainingRoads(Vector2 point)
    {
        var matches = new List<int>();
        for (int i = 0; i < _roads.Length; i++)
        {
            Rect2 road = _roads[i];
            if (point.X < road.Position.X - 0.01f || point.X > road.End.X + 0.01f
                || point.Y < road.Position.Y - 0.01f || point.Y > road.End.Y + 0.01f) continue;
            matches.Add(i);
        }
        return matches.ToArray();
    }

    private bool TryJoin(Rect2 a, Rect2 b, out Vector2 onA, out Vector2 onB)
    {
        float left = Mathf.Max(a.Position.X, b.Position.X);
        float right = Mathf.Min(a.End.X, b.End.X);
        float top = Mathf.Max(a.Position.Y, b.Position.Y);
        float bottom = Mathf.Min(a.End.Y, b.End.Y);
        if (left <= right && top <= bottom)
        {
            onA = onB = new Vector2((left + right) * 0.5f, (top + bottom) * 0.5f);
            return true;
        }

        onA = ClosestPoint(a, b.GetCenter());
        onB = ClosestPoint(b, a.GetCenter());
        return onA.DistanceTo(onB) <= JoinMargin;
    }

    private static Vector2 ClosestPoint(Rect2 rect, Vector2 point) => new(
        Mathf.Clamp(point.X, rect.Position.X, rect.End.X),
        Mathf.Clamp(point.Y, rect.Position.Y, rect.End.Y));

    private int AddPoint(Vector2 point) => AddPoint(point, _points, _edges);

    private static int AddPoint(Vector2 point, List<Vector2> points, List<List<Edge>> edges)
    {
        for (int i = 0; i < points.Count; i++)
            if (points[i].DistanceSquaredTo(point) <= PointEpsilonSquared) return i;
        points.Add(point);
        edges.Add(new List<Edge>());
        return points.Count - 1;
    }

    private void AddRoadPoint(int road, int point) => AddRoadPoint(road, point, _roadPoints);

    private static void AddRoadPoint(int road, int point, List<int>[] roadPoints)
    {
        if (!roadPoints[road].Contains(point)) roadPoints[road].Add(point);
    }

    private static void ConnectInsideRoad(List<int> points, List<Vector2> positions, List<List<Edge>> edges)
    {
        for (int i = 0; i < points.Count; i++)
        for (int j = i + 1; j < points.Count; j++)
        {
            int a = points[i], b = points[j];
            AddEdge(edges, a, b, positions[a].DistanceTo(positions[b]));
        }
    }

    private static void AddEdge(List<List<Edge>> edges, int a, int b, float cost)
    {
        if (a == b) return;
        edges[a].Add(new Edge(b, cost));
        edges[b].Add(new Edge(a, cost));
    }

    private static List<int> FindRoute(int start, int goal, List<List<Edge>> edges)
    {
        var open = new bool[edges.Count];
        var closed = new bool[edges.Count];
        var previous = new int[edges.Count];
        var cost = new float[edges.Count];
        Array.Fill(previous, -1);
        Array.Fill(cost, float.PositiveInfinity);
        cost[start] = 0;
        open[start] = true;

        while (true)
        {
            int current = -1;
            float best = float.PositiveInfinity;
            for (int i = 0; i < open.Length; i++)
            {
                if (!open[i] || cost[i] >= best) continue;
                current = i;
                best = cost[i];
            }
            if (current < 0) return new List<int>();
            if (current == goal) return Rebuild(previous, goal);
            open[current] = false;
            closed[current] = true;

            foreach (var edge in edges[current])
            {
                if (closed[edge.To]) continue;
                float nextCost = cost[current] + edge.Cost;
                if (nextCost >= cost[edge.To]) continue;
                cost[edge.To] = nextCost;
                previous[edge.To] = current;
                open[edge.To] = true;
            }
        }
    }

    private static List<int> Rebuild(int[] previous, int goal)
    {
        var route = new List<int>();
        for (int at = goal; at >= 0; at = previous[at]) route.Add(at);
        route.Reverse();
        return route;
    }
}
