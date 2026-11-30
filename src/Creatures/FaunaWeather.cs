using System;
using Godot;

namespace SpiritOfMurin.Creatures;

/// <summary>
/// T09: what the weather does to the animals right now. The Planície sets it every frame from the weather in force
/// (<c>plains_clima.json</c> → <c>fauna</c>); outside it (the Vale, the checks) everything stays at 1, so no animal changes.
/// </summary>
public static class FaunaWeather
{
    /// <summary>× the rabbit's hearing (heavy rain hides the steps).</summary>
    public static float RabbitHearing { get; set; } = 1;
    /// <summary>× the time the rabbit stays in its burrow.</summary>
    public static float RabbitBurrow { get; set; } = 1;
    /// <summary>True: new prints in the mud are deep (heavy rain).</summary>
    public static bool DeepTracks { get; set; }
    /// <summary>× how fast the old prints in the mud fade (rain washes them).</summary>
    public static float TrackFade { get; set; } = 1;
    /// <summary>True at a world point on mud (the game's ground reader); null = no mud anywhere.</summary>
    public static Func<Vector2, bool>? Muddy { get; set; }

    /// <summary>Back to fair weather (a new scene).</summary>
    public static void Reset() { RabbitHearing = 1; RabbitBurrow = 1; DeepTracks = false; TrackFade = 1; Muddy = null; }
}
