using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Godot;
using SpiritOfMurin.Plains;

namespace SpiritOfMurin.Creatures;

/// <summary>The ducks' numbers (T08h), from <c>assets/data/plains/plains_pato.json</c> (each key explained in its <c>_doc</c>).</summary>
public sealed class DuckSettings
{
    /// <summary>Default data path.</summary>
    public const string DefaultPath = "res://assets/data/plains/plains_pato.json";
    /// <summary>Ducks per flock (fewest).</summary>
    public int FlockMin { get; set; } = 3;
    /// <summary>Ducks per flock (most).</summary>
    public int FlockMax { get; set; } = 6;
    /// <summary>Chance that a lake has a flock (the test map's lake always has one).</summary>
    public float FlockChance { get; set; } = 0.8f;
    /// <summary>How far (px) the flock spreads on its bank.</summary>
    public float Spread { get; set; } = 40;
    /// <summary>Hours on the bank (from).</summary>
    public float DayFrom { get; set; } = 6;
    /// <summary>Hours on the bank (to); outside them the flock is away for the night.</summary>
    public float DayTo { get; set; } = 19;
    /// <summary>A duck HEARS you (raises its head) at this distance (px): standing still.</summary>
    public float HearStill { get; set; } = 30;
    /// <summary>Hears you sneaking (Shift).</summary>
    public float HearSneak { get; set; } = 55;
    /// <summary>Hears you walking.</summary>
    public float HearWalk { get; set; } = 120;
    /// <summary>Hears you fighting or running.</summary>
    public float HearLoud { get; set; } = 170;
    /// <summary>The flock gives the ALARM (goes to the water) at this distance (px): standing still.</summary>
    public float AlarmStill { get; set; } = 18;
    /// <summary>Alarm distance sneaking.</summary>
    public float AlarmSneak { get; set; } = 36;
    /// <summary>Alarm distance walking.</summary>
    public float AlarmWalk { get; set; } = 80;
    /// <summary>Alarm distance fighting.</summary>
    public float AlarmLoud { get; set; } = 125;
    /// <summary>Seconds of quiet (you out of hearing) before the duck that heard you lowers its head again.</summary>
    public float WaryCalmSeconds { get; set; } = 3;
    /// <summary>Seconds you can stand within hearing before it gives the alarm anyway.</summary>
    public float WaryMaxSeconds { get; set; } = 8;
    /// <summary>The sentinel's signal (s) before anyone moves.</summary>
    public float SignalSeconds { get; set; } = 0.6f;
    /// <summary>Seconds between one duck reacting and the next (the nearest to you first).</summary>
    public float ReactStagger { get; set; } = 0.22f;
    /// <summary>The waddle on the bank (px/s).</summary>
    public float WalkSpeed { get; set; } = 24;
    /// <summary>Swimming calmly (px/s).</summary>
    public float SwimSpeed { get; set; } = 22;
    /// <summary>Swimming away from you (px/s).</summary>
    public float FleeSwimSpeed { get; set; } = 40;
    /// <summary>How many px of the body go under in the shallows (the legs disappear).</summary>
    public float ShallowSinkPx { get; set; } = 3;
    /// <summary>How many px go under swimming (the breast down to the water line).</summary>
    public float DeepSinkPx { get; set; } = 6;
    /// <summary>The flock goes back to the bank when you are farther than this (px) …</summary>
    public float CalmDistance { get; set; } = 220;
    /// <summary>… for this long (s), out of the water.</summary>
    public float CalmSeconds { get; set; } = 12;
    /// <summary>You in the lake's water this close (px) to a duck is "insisting": it dives (or flees on the water).</summary>
    public float InsistRadius { get; set; } = 80;
    /// <summary>Seconds of insisting before the whole flock takes off (and migrates).</summary>
    public float InsistSeconds { get; set; } = 5;
    /// <summary>Seconds a duck stays under the water.</summary>
    public float DiveSeconds { get; set; } = 2.4f;
    /// <summary>Speed under the water (px/s).</summary>
    public float DiveSpeed { get; set; } = 46;
    /// <summary>Seconds after coming up before it can dive again.</summary>
    public float DiveCooldown { get; set; } = 2.5f;
    /// <summary>Seconds between the bubbles of a diving duck (the trail to follow).</summary>
    public float BubbleInterval { get; set; } = 0.14f;
    /// <summary>Seconds a bubble lasts.</summary>
    public float BubbleSeconds { get; set; } = 1.1f;
    /// <summary>The take-off (s to the flight height).</summary>
    public float TakeoffSeconds { get; set; } = 0.5f;
    /// <summary>Flight height (px).</summary>
    public float FlightHeight { get; set; } = 34;
    /// <summary>Flight speed (px/s).</summary>
    public float FlightSpeed { get; set; } = 95;
    /// <summary>Seconds in the air before they are gone to another lake.</summary>
    public float FlightSeconds { get; set; } = 2.6f;
    /// <summary>How far (tiles) they look for another lake when they migrate.</summary>
    public float MigrateRadiusTiles { get; set; } = 320;
    /// <summary>Above this height the duck leaves the focus.</summary>
    public float FocusMaxHeight { get; set; } = 4;
    /// <summary>Hits a duck takes.</summary>
    public int Health { get; set; } = 2;
    /// <summary>Body radius for the blade (px).</summary>
    public float BodyRadius { get; set; } = 6;
    /// <summary>Chance that a flock has a Pato-de-Jade (the unit of the draw is the flock).</summary>
    public float RareChance { get; set; } = 0.03f;
    /// <summary>Feathers per carcass (the common duck gives Penas de Faisão: the creator's decision of 2026-11-30).</summary>
    public int Feathers { get; set; } = 2;
    /// <summary>Penas de Jade per carcass of the rare one.</summary>
    public int RareFeathers { get; set; } = 2;
    /// <summary>Distance (px) at which seeing a Pato-de-Jade for the first time writes its page in the Livro.</summary>
    public float DiscoverRadius { get; set; } = 110;
    /// <summary>XP for that page (once per journey).</summary>
    public int DiscoverXp { get; set; } = 12;

    /// <summary>Parses the data.</summary>
    public static DuckSettings Parse(string json) => JsonSerializer.Deserialize<DuckSettings>(json, PlainsGenSettings.Json) ?? new DuckSettings();
    /// <summary>Loads the data (defaults when the file is missing).</summary>
    public static DuckSettings Load(string path = DefaultPath) => Godot.FileAccess.FileExists(path) ? Parse(Godot.FileAccess.GetFileAsString(path)) : new DuckSettings();
    private static DuckSettings? _current;
    /// <summary>The loaded data (read once; <see cref="Reload"/> after an edit).</summary>
    public static DuckSettings Current => _current ??= Load();
    /// <summary>Reads the file again (the Inspeção).</summary>
    public static void Reload() => _current = Load();
}

/// <summary>What the whole flock is doing.</summary>
public enum DuckPhase { Rest, Wary, Alarm, ToWater, OnWater, Returning, Flight, Gone }

/// <summary>
/// The duck flock's behaviour (T08h), pure (no Godot nodes): <b>rest</b> on the bank (feeding at the reeds, resting) until
/// one duck <b>hears</b> you (<see cref="DuckPhase.Wary"/>: its head goes up, the others go on); come closer, or stay long,
/// and it gives the <b>alarm</b> (<see cref="DuckSettings.SignalSeconds"/>); then they waddle <b>to the water</b>, the nearest
/// first, and <b>swim</b>. Far from you for long, they <b>return</b> to the bank. Insist in the water and they dive one by
/// one; insist longer, or hit one, and the flock <b>takes off</b> and is <b>gone</b> (to another lake). Also the flock's
/// rules: its size, its rare duck, its place on the bank.
/// </summary>
public sealed class DuckFlockBrain
{
    private readonly DuckSettings _s;
    private float _quiet, _calm;

    /// <summary>A brain with these numbers.</summary>
    public DuckFlockBrain(DuckSettings s) { _s = s; }

    /// <summary>The phase now.</summary>
    public DuckPhase Phase { get; private set; } = DuckPhase.Rest;
    /// <summary>Seconds in the phase.</summary>
    public float T { get; private set; }
    /// <summary>Seconds of insisting so far (you in the water close to them).</summary>
    public float Insisted { get; private set; }
    /// <summary>
    /// T13: at night the flock sleeps among the reeds of its bank; within this distance (the flock sets it each frame from
    /// <c>sono.especies.pato</c> and how you move) it wakes straight into the alarm. 0 = it does not wake (the old night).
    /// </summary>
    public float NightWakeDistance { get; set; }

    /// <summary>The distance at which a duck hears you, by how you move.</summary>
    public float HearDistance(Disturbance d) => d switch { Disturbance.Still => _s.HearStill, Disturbance.Sneak => _s.HearSneak, Disturbance.Loud => _s.HearLoud, _ => _s.HearWalk };
    /// <summary>The distance at which the flock gives the alarm, by how you move.</summary>
    public float AlarmDistance(Disturbance d) => d switch { Disturbance.Still => _s.AlarmStill, Disturbance.Sneak => _s.AlarmSneak, Disturbance.Loud => _s.AlarmLoud, _ => _s.AlarmWalk };

    /// <summary>
    /// Advances: <paramref name="dist"/> from you to the nearest duck, how you move, whether it is day, whether you are in
    /// the lake's water within <see cref="DuckSettings.InsistRadius"/> of a duck, and whether every duck is on the water / on the bank.
    /// </summary>
    public void Tick(float dt, float dist, Disturbance d, bool day, bool insisting, bool allOnWater, bool allOnBank)
    {
        T += dt;
        switch (Phase)
        {
            case DuckPhase.Rest:
                if (day && dist <= HearDistance(d)) Go(DuckPhase.Wary);
                else if (!day && NightWakeDistance > 0 && dist <= NightWakeDistance) Go(DuckPhase.Alarm); // T13: woken asleep: no wary pause
                break;
            case DuckPhase.Wary:
                if (dist <= AlarmDistance(d) || T >= _s.WaryMaxSeconds) { Go(DuckPhase.Alarm); break; }
                _quiet = dist > HearDistance(d) ? _quiet + dt : 0;
                if (_quiet >= _s.WaryCalmSeconds) Go(DuckPhase.Rest);
                break;
            case DuckPhase.Alarm:
                if (T >= _s.SignalSeconds) Go(DuckPhase.ToWater);
                break;
            case DuckPhase.ToWater:
                if (allOnWater || T >= 15) Go(DuckPhase.OnWater); // a duck that found no way waits where it is
                break;
            case DuckPhase.OnWater:
                if (insisting) { Insisted += dt; _calm = 0; if (Insisted >= _s.InsistSeconds) { Go(DuckPhase.Flight); break; } }
                else _calm = dist > _s.CalmDistance ? _calm + dt : 0;
                if (_calm >= _s.CalmSeconds) Go(DuckPhase.Returning);
                break;
            case DuckPhase.Returning:
                if (dist <= AlarmDistance(d)) Go(DuckPhase.ToWater);
                else if (allOnBank) Go(DuckPhase.Rest);
                break;
            case DuckPhase.Flight:
                if (T >= _s.FlightSeconds) Go(DuckPhase.Gone);
                break;
        }
    }

    /// <summary>T13: a predator came close to the sleeping flock: the alarm, then to the water (no take-off).</summary>
    public void Rouse() { if (Phase == DuckPhase.Rest) Go(DuckPhase.Alarm); }

    /// <summary>A duck was hit: the flock takes off at once.</summary>
    public void Startle() { if (Phase is not (DuckPhase.Flight or DuckPhase.Gone)) Go(DuckPhase.Flight); }

    private void Go(DuckPhase p)
    {
        if (p is DuckPhase.Rest or DuckPhase.Returning) Insisted = 0;
        Phase = p; T = 0; _quiet = 0; _calm = 0;
    }

    /// <summary>The height of a flying duck at <paramref name="t"/> seconds into the flight.</summary>
    public float HeightAt(float t) => _s.FlightHeight * Mathf.Clamp(t / Mathf.Max(0.01f, _s.TakeoffSeconds), 0, 1);

    /// <summary>The delay before a duck reacts to the alarm: the nearest to you first, one <see cref="DuckSettings.ReactStagger"/> apart.</summary>
    public float ReactDelay(int rankByDistance) => rankByDistance * _s.ReactStagger;

    /// <summary>True for the hours the flock spends on its lake.</summary>
    public static bool IsDay(DuckSettings s, float hour) => hour < 0 || (s.DayFrom <= s.DayTo ? hour >= s.DayFrom && hour < s.DayTo : hour >= s.DayFrom || hour < s.DayTo);

    /// <summary>True when a lake has a flock (fixed by the seed and the lake's id; the test map's lake always).</summary>
    public static bool LakeHasFlock(DuckSettings s, int seed, Lake lake) => lake.Pinned || Roll(seed, lake.Id, 1) < s.FlockChance;

    /// <summary>How many ducks a flock has (fixed by the seed and the flock's id).</summary>
    public static int Size(DuckSettings s, int seed, string flockId) => s.FlockMin + (int)(Hash(seed, flockId, 2) % (uint)(System.Math.Max(0, s.FlockMax - s.FlockMin) + 1));

    /// <summary>The Pato-de-Jade: the unit of the draw is the <b>flock</b> (decision of 2026-11-30). The index of the rare duck, or −1.</summary>
    public static int RareIndex(DuckSettings s, int seed, string flockId) => Roll(seed, flockId, 3) < s.RareChance ? (int)(Hash(seed, flockId, 4) % (uint)Size(s, seed, flockId)) : -1;

    /// <summary>
    /// The flock's place on its lake: a bank tile of a reed patch (they feed among the reeds), chosen by the seed; any bank
    /// tile when the lake has no reeds. <paramref name="bank"/> is <see cref="Lake.BankTiles"/>.
    /// </summary>
    public static Vector2I HomeTile(int seed, Lake lake, IReadOnlyList<Vector2I> bank)
    {
        if (bank.Count == 0) return new Vector2I(Mathf.FloorToInt(lake.Centre.X), Mathf.FloorToInt(lake.Centre.Y));
        var reeds = bank.Where(t => lake.ReedAt(t.X, t.Y)).ToList();
        var from = reeds.Count > 0 ? reeds : bank.ToList();
        return from[(int)(Hash(seed, lake.Id, 5) % (uint)from.Count)];
    }

    /// <summary>The flock's id from its home tile (<c>duckflock@x,y</c>) and a duck's id (<c>duck@x,y#i</c>).</summary>
    public static string FlockIdOf(Vector2I home) => $"duckflock@{home.X},{home.Y}";
    /// <summary>A duck's id: the flock's home tile and its index.</summary>
    public static string DuckIdOf(string flockId, int i) => flockId.Replace("duckflock@", "duck@") + "#" + i;

    /// <summary>
    /// A path over tiles (breadth-first, 8 neighbours without cutting corners) from <paramref name="from"/> to <paramref name="to"/>
    /// through the tiles <paramref name="ok"/> accepts, within <paramref name="limit"/> tiles of <paramref name="from"/>. The tiles
    /// come from the generator, so a path crosses a block's border like any other tile. Empty when there is no way.
    /// </summary>
    public static List<Vector2I> Path(Vector2I from, Vector2I to, System.Func<Vector2I, bool> ok, int limit = 48)
    {
        var came = new Dictionary<Vector2I, Vector2I> { [from] = from };
        var q = new Queue<Vector2I>();
        q.Enqueue(from);
        var dirs = new[] { new Vector2I(1, 0), new Vector2I(-1, 0), new Vector2I(0, 1), new Vector2I(0, -1), new Vector2I(1, 1), new Vector2I(1, -1), new Vector2I(-1, 1), new Vector2I(-1, -1) };
        while (q.Count > 0)
        {
            var c = q.Dequeue();
            if (c == to) break;
            foreach (var d in dirs)
            {
                var n = c + d;
                if (came.ContainsKey(n) || System.Math.Abs(n.X - from.X) > limit || System.Math.Abs(n.Y - from.Y) > limit || !ok(n)) continue;
                if (d.X != 0 && d.Y != 0 && (!ok(new Vector2I(c.X + d.X, c.Y)) || !ok(new Vector2I(c.X, c.Y + d.Y)))) continue; // no corner cutting
                came[n] = c; q.Enqueue(n);
            }
        }
        if (!came.ContainsKey(to)) return new List<Vector2I>();
        var path = new List<Vector2I>();
        for (var c = to; c != from; c = came[c]) path.Add(c);
        path.Reverse();
        return path;
    }

    private static float Roll(int seed, string id, int salt) => (Hash(seed, id, salt) & 0xFFFFFF) / (float)0x1000000;

    private static uint Hash(int seed, string id, int salt)
    {
        unchecked
        {
            uint h = 2166136261u ^ (uint)seed * 16777619u ^ (uint)(salt + 400) * 2654435761u;
            foreach (char c in id) h = (h ^ c) * 16777619u;
            h ^= h >> 15; h *= 2246822519u; h ^= h >> 13;
            return h;
        }
    }
}
