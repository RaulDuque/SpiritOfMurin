using System.Text.Json;
using Godot;
using SpiritOfMurin.Plains;

namespace SpiritOfMurin.Creatures;

/// <summary>The pheasants' numbers (T08a), from <c>assets/data/plains/plains_faisao.json</c> (each key explained in its <c>_doc</c>).</summary>
public sealed class PheasantSettings
{
    /// <summary>Default data path.</summary>
    public const string DefaultPath = "res://assets/data/plains/plains_faisao.json";
    /// <summary>Birds per flock.</summary>
    public int FlockMin { get; set; } = 3;
    /// <summary>Birds per flock.</summary>
    public int FlockMax { get; set; } = 5;
    /// <summary>Spread of the flock (px).</summary>
    public float Spread { get; set; } = 26;
    /// <summary>Hours on the ground.</summary>
    public float DayFrom { get; set; } = 6;
    /// <summary>Hours on the ground.</summary>
    public float DayTo { get; set; } = 19;
    /// <summary>Alert distances (px) by how the player moves.</summary>
    public float AlertStill { get; set; } = 22;
    /// <summary>Alert distance sneaking.</summary>
    public float AlertSneak { get; set; } = 38;
    /// <summary>Alert distance walking.</summary>
    public float AlertWalk { get; set; } = 92;
    /// <summary>Alert distance fighting.</summary>
    public float AlertLoud { get; set; } = 130;
    /// <summary>The sentinel's raised neck (s) before the others run.</summary>
    public float SignalSeconds { get; set; } = 0.7f;
    /// <summary>The run (s) and its speed (px/s).</summary>
    public float RunSeconds { get; set; } = 0.45f;
    /// <summary>Run speed.</summary>
    public float RunSpeed { get; set; } = 62;
    /// <summary>The take-off (s to the flight height).</summary>
    public float TakeoffSeconds { get; set; } = 0.35f;
    /// <summary>Flight height (px).</summary>
    public float FlightHeight { get; set; } = 40;
    /// <summary>Flight speed (px/s).</summary>
    public float FlightSpeed { get; set; } = 95;
    /// <summary>Minimum flight before looking for a clear landing.</summary>
    public float FlightSeconds { get; set; } = 2.4f;
    /// <summary>Above this height the bird leaves the focus.</summary>
    public float FocusMaxHeight { get; set; } = 4;
    /// <summary>Hits a pheasant takes.</summary>
    public int Health { get; set; } = 2;
    /// <summary>Body radius for the blade.</summary>
    public float BodyRadius { get; set; } = 7;
    /// <summary>Chance of a Cauda-de-Fogo in a flock (the unit of the draw is the flock).</summary>
    public float RareChance { get; set; } = 0.25f;
    /// <summary>Feathers per carcass.</summary>
    public int Feathers { get; set; } = 2;
    /// <summary>Rare feathers per carcass.</summary>
    public int RareFeathers { get; set; } = 2;

    /// <summary>Parses the data.</summary>
    public static PheasantSettings Parse(string json) => JsonSerializer.Deserialize<PheasantSettings>(json, PlainsGenSettings.Json) ?? new PheasantSettings();
    /// <summary>Loads the data (defaults when the file is missing).</summary>
    public static PheasantSettings Load(string path = DefaultPath) => Godot.FileAccess.FileExists(path) ? Parse(Godot.FileAccess.GetFileAsString(path)) : new PheasantSettings();

    private static PheasantSettings? _current;
    /// <summary>The loaded data (read once).</summary>
    public static PheasantSettings Current => _current ??= Load();
}

/// <summary>What the whole flock is doing.</summary>
public enum FlockPhase { Feeding, Alert, Run, Flight, Gone, Search, Approach, Landing, Recover }

/// <summary>How the player moves, for the sentinel's hearing and sight.</summary>
public enum Disturbance { Still, Sneak, Walk, Loud }

/// <summary>
/// The pheasant flock's behaviour (T08a), pure (no Godot nodes; unit-tested): <b>feeding</b> until the sentinel notices the
/// player at the distance their way of moving allows; the <b>alert</b> (the sentinel's raised neck) lasts
/// <see cref="PheasantSettings.SignalSeconds"/>; then the others <b>run</b> two steps for <see cref="PheasantSettings.RunSeconds"/>;
/// then they all take to the <b>flight</b> and, after <see cref="PheasantSettings.FlightSeconds"/>, are <b>gone</b> to the trees.
/// A hit on any bird skips the signal (straight to the run). Also the rules of the flock: its size and the rare bird.
/// </summary>
public sealed class PheasantFlockBrain
{
    private readonly PheasantSettings _s;

    /// <summary>A brain with these numbers.</summary>
    public PheasantFlockBrain(PheasantSettings s) { _s = s; }

    /// <summary>The phase now.</summary>
    public FlockPhase Phase { get; private set; } = FlockPhase.Feeding;
    /// <summary>Seconds in the phase.</summary>
    public float T { get; private set; }
    /// <summary>Seconds since the alert began (the signal → run → flight timeline; −1 before).</summary>
    public float SinceAlert { get; private set; } = -1;

    /// <summary>The alert distance for a way of moving.</summary>
    public float AlertDistance(Disturbance d) => d switch { Disturbance.Still => _s.AlertStill, Disturbance.Sneak => _s.AlertSneak, Disturbance.Loud => _s.AlertLoud, _ => _s.AlertWalk };

    /// <summary>Advances by <paramref name="dt"/>: <paramref name="playerDistance"/> from the sentinel, how the player moves, and whether it is day.</summary>
    public void Tick(float dt, float playerDistance, Disturbance d, bool day)
    {
        T += dt;
        if (SinceAlert >= 0) SinceAlert += dt;
        switch (Phase)
        {
            case FlockPhase.Feeding:
                if (day && playerDistance <= AlertDistance(d)) Go(FlockPhase.Alert);
                break;
            case FlockPhase.Alert:
                if (T >= _s.SignalSeconds) Go(FlockPhase.Run);
                break;
            case FlockPhase.Run:
                if (T >= _s.RunSeconds) Go(FlockPhase.Flight);
                break;
            case FlockPhase.Flight:
                if (T >= _s.FlightSeconds) Go(FlockPhase.Search);
                break;
            case FlockPhase.Recover:
                if (T >= .85f) Go(FlockPhase.Feeding);
                break;
        }
    }

    /// <summary>A bird was hit: no signal, the flock runs at once (and then flies).</summary>
    public void Startle() { if (Phase is FlockPhase.Feeding or FlockPhase.Alert) Go(FlockPhase.Run); }

    private float _approachSeconds = 1;
    internal float ApproachProgress => Mathf.Clamp(T / _approachSeconds, 0, 1);

    internal void Approach(float seconds)
    {
        _approachSeconds = Mathf.Max(.65f, seconds);
        Go(FlockPhase.Approach); // Reset the one clock shared by all birds, including retries.
    }
    internal void Land() => Go(FlockPhase.Landing);
    internal void Recover() => Go(FlockPhase.Recover);
    internal void Retry() => Go(FlockPhase.Search);

    private void Go(FlockPhase p)
    {
        if (p != FlockPhase.Feeding && SinceAlert < 0) SinceAlert = 0;
        if (p == FlockPhase.Feeding) SinceAlert = -1;
        Phase = p; T = 0;
    }

    /// <summary>The height of a flying bird at <paramref name="t"/> seconds into the flight (rises over the take-off).</summary>
    public float HeightAt(float t) => _s.FlightHeight * Mathf.Clamp(t / Mathf.Max(0.01f, _s.TakeoffSeconds), 0, 1);

    /// <summary>True for the hours the flock spends on the ground.</summary>
    public static bool IsDay(PheasantSettings s, float hour) => hour < 0 || (s.DayFrom <= s.DayTo ? hour >= s.DayFrom && hour < s.DayTo : hour >= s.DayFrom || hour < s.DayTo);

    /// <summary>How many birds a flock has (fixed by the seed and the flock's place).</summary>
    public static int Size(PheasantSettings s, int seed, string flockId) => s.FlockMin + (int)(Hash(seed, flockId, 1) % (uint)(System.Math.Max(0, s.FlockMax - s.FlockMin) + 1));

    /// <summary>
    /// The rare Faisão Cauda-de-Fogo: the unit of the draw is the <b>flock</b> (its place id) with the seed. Returns the index of
    /// the rare bird in the flock, or −1. The same flock always gives the same answer, so it survives leaving the block,
    /// meditating and continuing with nothing saved.
    /// </summary>
    public static int RareIndex(PheasantSettings s, int seed, string flockId)
    {
        float roll = (Hash(seed, flockId, 2) & 0xFFFFFF) / (float)0x1000000;
        return roll < s.RareChance ? (int)(Hash(seed, flockId, 3) % (uint)Size(s, seed, flockId)) : -1;
    }

    private static uint Hash(int seed, string id, int salt)
    {
        unchecked
        {
            uint h = 2166136261u ^ (uint)seed * 16777619u ^ (uint)salt * 2654435761u;
            foreach (char c in id) h = (h ^ c) * 16777619u;
            h ^= h >> 15; h *= 2246822519u; h ^= h >> 13;
            return h;
        }
    }
}
