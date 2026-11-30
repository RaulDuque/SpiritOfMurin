using System.Collections.Generic;
using Godot;

namespace SpiritOfMurin.Plains;

/// <summary>T09: how the vegetation answers contact, read from <c>plains_ambient.json</c> → <c>vegetation</c>.</summary>
public sealed class VegetationSettings
{
    /// <summary>The most a tuft or a reed leans from a body passing through (px at the tip).</summary>
    public float TiltPx { get; set; } = 5;
    /// <summary>Seconds the plant takes to settle back after the contact ends.</summary>
    public float ReturnSeconds { get; set; } = 0.7f;
    /// <summary>The swordsman's opening (px): the grass parts this far around him.</summary>
    public float PlayerRadius { get; set; } = 18;
    /// <summary>A rabbit opens only its path (px).</summary>
    public float RabbitRadius { get; set; } = 8;
    /// <summary>The other animals (deer, boar, wolves, fox), px.</summary>
    public float AnimalRadius { get; set; } = 15;
    /// <summary>The Ki shot pushes the grass this far around its path (px).</summary>
    public float KiRadius { get; set; } = 24;
    /// <summary>How strong the Ki shot's push is (× the tilt).</summary>
    public float KiStrength { get; set; } = 1.6f;
    /// <summary>Seconds a cut tuft takes to grow back.</summary>
    public float CutRegrowSeconds { get; set; } = 45;
    /// <summary>Leaves and blades of grass thrown per cut tuft (the most per swing is <see cref="CutLeavesMax"/>).</summary>
    public int CutLeaves { get; set; } = 2;
    /// <summary>The most bits thrown by one swing.</summary>
    public int CutLeavesMax { get; set; } = 14;
    /// <summary>Reeds per reed tile of a lake bank.</summary>
    public float ReedsPerTile { get; set; } = 3;
    /// <summary>Only bodies within this distance of the swordsman move the vegetation (px; the visible area).</summary>
    public float NearPx { get; set; } = 760;
}

/// <summary>
/// T09: the contacts the vegetation reads this frame — the bodies that walk through it (the swordsman and the animals, each
/// with its own opening), the Ki shots' paths and the blade's cuts. The game fills it once per frame
/// (<see cref="PlainsGame"/>); the grass, the reeds, the bushes and the grove's flowers read it, so each plant leans the way the
/// contact goes and settles back by itself. Kept as one shared list so a herd's passage costs one pass, not one per chunk.
/// </summary>
public static class VegetationTouch
{
    /// <summary>A body moving through the plants: where, how fast, how wide its opening is.</summary>
    public readonly record struct Body(Vector2 P, Vector2 V, float Radius);
    /// <summary>A push (the Ki shot): where, along which way, how wide, how strong (× tilt).</summary>
    public readonly record struct Push(Vector2 P, Vector2 Dir, float Radius, float Strength);
    /// <summary>A blade's cut: the feet, the way it faces, the blade's real reach and arc, the swing id (one per cut).</summary>
    public readonly record struct Cut(Vector2 Origin, Vector2 Dir, float Reach, float ArcDegrees, int Swing);

    /// <summary>The numbers in force.</summary>
    public static VegetationSettings Settings { get; set; } = new();
    /// <summary>The bodies this frame.</summary>
    public static List<Body> Bodies { get; } = new();
    /// <summary>The pushes this frame.</summary>
    public static List<Push> Pushes { get; } = new();
    /// <summary>The cuts still being read (each lives a few frames, so every chunk sees it once).</summary>
    public static List<Cut> Cuts { get; } = new();
    /// <summary>Called when a cut throws bits of grass: where, which way, how many.</summary>
    public static System.Action<Vector2, Vector2, int>? Thrown { get; set; }
    /// <summary>Tufts cut so far (checks).</summary>
    public static int CutCount { get; set; }

    /// <summary>Forgets everything (a new scene).</summary>
    public static void Clear() { Bodies.Clear(); Pushes.Clear(); Cuts.Clear(); CutCount = 0; }

    /// <summary>
    /// How a plant at <paramref name="at"/> is pushed now (px at the tip, signed vector): along the way a moving body goes and a
    /// little away from it; along the Ki shot's way. Zero when nothing touches it.
    /// </summary>
    public static Vector2 Lean(Vector2 at, float scale = 1)
    {
        Vector2 sum = Vector2.Zero;
        float tilt = Settings.TiltPx * scale;
        foreach (var b in Bodies)
        {
            Vector2 away = at - b.P;
            float d = away.Length();
            if (d >= b.Radius) continue;
            float k = 1 - d / b.Radius;
            Vector2 way = b.V.LengthSquared() > 25 ? b.V.Normalized() : Vector2.Zero;
            Vector2 side = d > 0.01f ? away / d : Vector2.Right;
            sum += (way * 0.65f + side * (way == Vector2.Zero ? 1f : 0.35f)) * tilt * k;
        }
        foreach (var p in Pushes)
        {
            float d = at.DistanceTo(p.P);
            if (d >= p.Radius) continue;
            sum += p.Dir * tilt * p.Strength * (1 - d / p.Radius);
        }
        return sum.LimitLength(tilt * 1.8f);
    }

    /// <summary>True when a point lies inside a cut's arc at the blade's real reach.</summary>
    public static bool InCut(Cut c, Vector2 at)
    {
        Vector2 v = at - c.Origin;
        float d = v.Length();
        if (d > c.Reach || d < 2) return false;
        return Mathf.RadToDeg(Mathf.Abs(c.Dir.AngleTo(v))) <= c.ArcDegrees * 0.5f;
    }
}
