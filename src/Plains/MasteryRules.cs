using System.Collections.Generic;
using Godot;

namespace SpiritOfMurin.Plains;

/// <summary>
/// Maestria e travessias (atelier 04) — the pure rules, free of nodes so they can be checked alone: whether a long step
/// went over a gap from one bank to the other and landed whole, whether a body is over a gap, the practice counts and the
/// rearming of each crossing's banks. The game side is <c>PlainsGame.Mastery.cs</c>.
/// </summary>
public static class MasteryRules
{
    /// <summary>
    /// The bank a step from <paramref name="from"/> to <paramref name="to"/> landed on after crossing <paramref name="gap"/>
    /// whole (−1 the low side: west or north; +1 the high side: east or south), or 0 when it did not cross: it started or
    /// ended over the gap, went round its end, or the body (radius <paramref name="foot"/>) is still touching it. The gap's
    /// short side is the way across.
    /// </summary>
    public static int CrossedTo(Rect2 gap, Vector2 from, Vector2 to, float foot)
    {
        if (gap.Size.X <= 0 || gap.Size.Y <= 0) return 0;
        bool across = gap.Size.X <= gap.Size.Y; // a tall gap is crossed along x
        float a0 = across ? from.X : from.Y, a1 = across ? to.X : to.Y;
        float lo = across ? gap.Position.X : gap.Position.Y, hi = across ? gap.End.X : gap.End.Y;
        float s0 = across ? gap.Position.Y : gap.Position.X, s1 = across ? gap.End.Y : gap.End.X;
        const float Slack = 1f; // the body stops a hair from the edge
        int side;
        if (a0 <= lo - foot + Slack && a1 >= hi + foot - Slack) side = 1;
        else if (a0 >= hi + foot - Slack && a1 <= lo - foot + Slack) side = -1;
        else return 0;
        // where the line meets both edges must lie along the gap (not round its end)
        float b0 = across ? from.Y : from.X, b1 = across ? to.Y : to.X;
        foreach (float edge in new[] { lo, hi })
        {
            float k = (edge - a0) / (a1 - a0);
            float b = Mathf.Lerp(b0, b1, k);
            if (b < s0 || b > s1) return 0;
        }
        return side;
    }

    /// <summary>True when the body's centre is over the gap (it would fall).</summary>
    public static bool Over(Rect2 gap, Vector2 p) => gap.Size.X > 0 && gap.HasPoint(p);

    /// <summary>
    /// The body touching the gap's edge without its centre over it is pushed out to rest against the edge (a step that ended
    /// half on the bank). Returns the place to rest, or null when it does not touch.
    /// </summary>
    public static Vector2? PushOut(Rect2 gap, Vector2 p, float foot)
    {
        if (gap.Size.X <= 0 || Over(gap, p)) return null;
        var near = new Vector2(Mathf.Clamp(p.X, gap.Position.X, gap.End.X), Mathf.Clamp(p.Y, gap.Position.Y, gap.End.Y));
        Vector2 d = p - near;
        float len = d.Length();
        if (len >= foot || len < 0.0001f) return null;
        return near + d / len * (foot + 0.5f);
    }

    /// <summary>The next count of a practice, held at the goal.</summary>
    public static int Add(int count, int goal) => goal <= 0 ? count : Mathf.Min(goal, count + 1);
}

/// <summary>
/// The practice of the weakened techniques and the crossings' banks, kept in the journey. A count only rises; a crossing's
/// bank rearms when the step lands on the other one (going back and forth trains, crossing the same way twice does not).
/// </summary>
public sealed class MasteryProgress
{
    /// <summary>Correct executions by technique id.</summary>
    public Dictionary<string, int> Counts { get; } = new();
    /// <summary>The bank the last counted crossing landed on, by crossing id (−1 / +1).</summary>
    public Dictionary<string, int> Banks { get; } = new();

    /// <summary>Practice of a technique so far.</summary>
    public int Of(string id) => Counts.TryGetValue(id, out var n) ? n : 0;

    /// <summary>One correct execution (held at the goal). Returns the new count.</summary>
    public int Add(string id, int goal) => Counts[id] = MasteryRules.Add(Of(id), goal);

    /// <summary>True when the crossing may count landing on <paramref name="side"/>: the last counted landing was the other bank (or none).</summary>
    public bool Armed(string crossing, int side) => side != 0 && (!Banks.TryGetValue(crossing, out var last) || last != side);

    /// <summary>Marks the bank a counted crossing landed on.</summary>
    public void Landed(string crossing, int side) => Banks[crossing] = side;

    /// <summary>Restores what a journey kept (older journeys: nothing).</summary>
    public void Restore(Dictionary<string, int>? counts, Dictionary<string, int>? banks)
    {
        Counts.Clear(); Banks.Clear();
        foreach (var kv in counts ?? new()) Counts[kv.Key] = System.Math.Max(0, kv.Value);
        foreach (var kv in banks ?? new()) Banks[kv.Key] = kv.Value;
    }
}
