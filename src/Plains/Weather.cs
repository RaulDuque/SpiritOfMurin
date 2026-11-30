using System;
using System.Collections.Generic;
using System.Text.Json;
using Godot;

namespace SpiritOfMurin.Plains;

/// <summary>T09: the five weathers of the Planície.</summary>
public enum WeatherKind { Calm, Wind, LightRain, HeavyRain, Storm }

/// <summary>
/// T09: the weather's numbers, read from <c>res://assets/data/plains/plains_clima.json</c> (snake_case). Durations are in
/// seconds of journey time; the weights decide how often each weather comes (70 % calm or wind, 25 % rain, 5 % storm).
/// </summary>
public sealed class WeatherSettings
{
    /// <summary>Default path of the data file.</summary>
    public const string DefaultPath = "res://assets/data/plains/plains_clima.json";

    /// <summary>What one weather looks and sounds like.</summary>
    public sealed class State
    {
        /// <summary>How often it is drawn (any scale; they are normalised).</summary>
        public float Weight { get; set; } = 1;
        /// <summary>Shortest stretch (s of journey).</summary>
        public float MinSeconds { get; set; } = 120;
        /// <summary>Longest stretch (s of journey).</summary>
        public float MaxSeconds { get; set; } = 300;
        /// <summary>× the wind (1 = the ambience's normal wind).</summary>
        public float Wind { get; set; } = 1;
        /// <summary>Rain, 0 (none) … 1 (the heaviest).</summary>
        public float Rain { get; set; }
        /// <summary>How much darker the world gets (0-1; at night only a part of it, see <see cref="WeatherSettings.NightDimShare"/>).</summary>
        public float Dim { get; set; }
        /// <summary>True: lightning and thunder.</summary>
        public bool Lightning { get; set; }
    }

    /// <summary>Lightning and thunder.</summary>
    public sealed class LightningDef
    {
        /// <summary>Shortest wait between strikes (s).</summary>
        public float MinGap { get; set; } = 7;
        /// <summary>Longest wait between strikes (s).</summary>
        public float MaxGap { get; set; } = 18;
        /// <summary>Nearest and farthest strike from the swordsman (px).</summary>
        public float NearPx { get; set; } = 300;
        /// <summary>Farthest strike (px).</summary>
        public float FarPx { get; set; } = 3400;
        /// <summary>How fast the thunder travels (px/s): the delay between the flash and the sound is distance ÷ this.</summary>
        public float SoundPxPerSecond { get; set; } = 1000;
        /// <summary>The flash's brightness at its nearest (0-1; it falls with distance).</summary>
        public float FlashAlpha { get; set; } = 0.5f;
        /// <summary>How long the flash lasts (s).</summary>
        public float FlashSeconds { get; set; } = 0.22f;
        /// <summary>The flash's colour (#rrggbb).</summary>
        public string FlashColor { get; set; } = "#eef4ff";
    }

    /// <summary>The rain on screen and on the ground.</summary>
    public sealed class RainDef
    {
        /// <summary>Streaks falling at full rain (on screen at once).</summary>
        public int Streaks { get; set; } = 220;
        /// <summary>The streaks' colour (#rrggbb).</summary>
        public string Color { get; set; } = "#b8c8d8";
        /// <summary>The streaks' opacity by day (0-1).</summary>
        public float Opacity { get; set; } = 0.45f;
        /// <summary>× the opacity at night (keeps the fight readable).</summary>
        public float NightOpacity { get; set; } = 0.55f;
        /// <summary>Dots per second on the water at full rain (in view).</summary>
        public float WaterDotsPerSecond { get; set; } = 40;
        /// <summary>Splashes per second on the ground at full rain (in view).</summary>
        public float GroundSplashesPerSecond { get; set; } = 30;
        /// <summary>From this much rain on, puddles grow on the ground (0-1).</summary>
        public float PuddleFrom { get; set; } = 0.6f;
        /// <summary>Seconds of heavy rain to fill the puddles.</summary>
        public float PuddleFillSeconds { get; set; } = 40;
        /// <summary>Seconds for them to dry after the rain.</summary>
        public float PuddleDrySeconds { get; set; } = 120;
    }

    /// <summary>What the weather does to the animals.</summary>
    public sealed class FaunaDef
    {
        /// <summary>× the rabbit's hearing in heavy rain (the noise hides the steps).</summary>
        public float RabbitHearing { get; set; } = 0.6f;
        /// <summary>× the time the rabbit stays in its burrow in heavy rain.</summary>
        public float RabbitBurrow { get; set; } = 2.2f;
        /// <summary>The ambient birds stop crossing this many seconds before a storm (and during it).</summary>
        public float BirdsLeaveBefore { get; set; } = 45;
        /// <summary>From this much rain on, new prints in the mud are deep.</summary>
        public float DeepTracksFrom { get; set; } = 0.6f;
        /// <summary>× how fast the old prints fade in the rain (at full rain).</summary>
        public float OldTracksFade { get; set; } = 3;
    }

    /// <summary>The weathers by key: calm, wind, light_rain, heavy_rain, storm.</summary>
    public Dictionary<string, State> States { get; set; } = new();
    /// <summary>Seconds a change of weather takes (it blends).</summary>
    public float TransitionSeconds { get; set; } = 25;
    /// <summary>How long the first stretch of a new journey is calm (s).</summary>
    public float StartCalmSeconds { get; set; } = 180;
    /// <summary>The share of <see cref="State.Dim"/> applied at deep night (the night is dark enough already).</summary>
    public float NightDimShare { get; set; } = 0.35f;
    /// <summary>Lightning and thunder.</summary>
    public LightningDef Lightning { get; set; } = new();
    /// <summary>The rain.</summary>
    public RainDef Rain { get; set; } = new();
    /// <summary>The animals.</summary>
    public FaunaDef Fauna { get; set; } = new();

    /// <summary>The numbers of a weather (defaults when the file leaves it out).</summary>
    public State Of(WeatherKind k) => States.TryGetValue(Key(k), out var s) ? s : Default(k);

    /// <summary>The data key of a weather.</summary>
    public static string Key(WeatherKind k) => k switch { WeatherKind.Wind => "wind", WeatherKind.LightRain => "light_rain", WeatherKind.HeavyRain => "heavy_rain", WeatherKind.Storm => "storm", _ => "calm" };

    private static State Default(WeatherKind k) => k switch
    {
        WeatherKind.Wind => new State { Weight = 20, Wind = 2.4f },
        WeatherKind.LightRain => new State { Weight = 17, Wind = 1.2f, Rain = 0.35f, Dim = 0.12f },
        WeatherKind.HeavyRain => new State { Weight = 8, Wind = 1.6f, Rain = 0.85f, Dim = 0.25f },
        WeatherKind.Storm => new State { Weight = 5, Wind = 2.6f, Rain = 1, Dim = 0.35f, Lightning = true, MinSeconds = 90, MaxSeconds = 200 },
        _ => new State { Weight = 50 },
    };

    /// <summary>Parses the settings.</summary>
    public static WeatherSettings Parse(string json) => JsonSerializer.Deserialize<WeatherSettings>(json, PlainsGenSettings.Json) ?? new WeatherSettings();

    /// <summary>Loads the settings (defaults when the file is missing).</summary>
    public static WeatherSettings Load(string path = DefaultPath) => Godot.FileAccess.FileExists(path) ? Parse(Godot.FileAccess.GetFileAsString(path)) : new WeatherSettings();
}

/// <summary>The weather at one moment: what it is, what comes next, and the blended numbers in force.</summary>
public readonly record struct WeatherNow(WeatherKind Kind, WeatherKind Next, float Left, float Wind, float Rain, float Dim, bool Lightning, float StormIn);

/// <summary>
/// T09: the weather as a pure function of the seed and the journey's time — stretches of weather drawn one after another by
/// the seed (the first one calm), each blending into the next over <see cref="WeatherSettings.TransitionSeconds"/>. Saving the
/// journey's time keeps the weather and the time left of it across meditate, close and continue.
/// </summary>
public sealed class WeatherSchedule
{
    private readonly int _seed;
    private readonly WeatherSettings _s;
    private readonly List<(WeatherKind Kind, float Start, float End)> _stretches = new();

    /// <summary>A schedule for a seed.</summary>
    public WeatherSchedule(int seed, WeatherSettings s) { _seed = seed; _s = s; }

    private static readonly WeatherKind[] All = { WeatherKind.Calm, WeatherKind.Wind, WeatherKind.LightRain, WeatherKind.HeavyRain, WeatherKind.Storm };

    private float Rand(int i, int salt) => (PlainsGenerator.Hash(_seed, i, 0, salt) >> 8) / 16777216f;

    private void Grow(float until)
    {
        if (_stretches.Count == 0) _stretches.Add((WeatherKind.Calm, 0, Math.Max(1, _s.StartCalmSeconds)));
        while (_stretches[^1].End <= until)
        {
            int i = _stretches.Count;
            var prev = _stretches[^1].Kind;
            float total = 0;
            foreach (var k in All) total += Math.Max(0, _s.Of(k).Weight);
            float r = Rand(i, 710) * Math.Max(0.0001f, total);
            var pick = WeatherKind.Calm;
            foreach (var k in All) { r -= Math.Max(0, _s.Of(k).Weight); if (r < 0) { pick = k; break; } }
            if (pick == prev && pick != WeatherKind.Calm) pick = WeatherKind.Calm; // the same weather twice in a row reads as one long stretch
            var st = _s.Of(pick);
            float len = Mathf.Lerp(st.MinSeconds, Math.Max(st.MinSeconds, st.MaxSeconds), Rand(i, 711));
            float start = _stretches[^1].End;
            _stretches.Add((pick, start, start + Math.Max(10, len)));
        }
    }

    private int IndexAt(float t)
    {
        Grow(t);
        int lo = 0, hi = _stretches.Count - 1;
        while (lo < hi) { int mid = (lo + hi) / 2; if (_stretches[mid].End <= t) lo = mid + 1; else hi = mid; }
        return lo;
    }

    /// <summary>The weather at a journey time (s), blended with the one before during the change.</summary>
    public WeatherNow At(float t)
    {
        t = Math.Max(0, t);
        int i = IndexAt(t);
        var (kind, start, end) = _stretches[i];
        Grow(end + 1);
        var next = _stretches[i + 1].Kind;
        var cur = _s.Of(kind);
        float k = 1;
        WeatherSettings.State prev = cur;
        if (i > 0 && _s.TransitionSeconds > 0)
        {
            prev = _s.Of(_stretches[i - 1].Kind);
            k = Mathf.SmoothStep(0, 1, Mathf.Clamp((t - start) / _s.TransitionSeconds, 0, 1));
        }
        float stormIn = float.PositiveInfinity;
        for (int j = i; j < Math.Min(_stretches.Count, i + 3); j++)
            if (_stretches[j].Kind == WeatherKind.Storm) { stormIn = Math.Max(0, _stretches[j].Start - t); break; }
        return new WeatherNow(kind, next, end - t,
            Mathf.Lerp(prev.Wind, cur.Wind, k), Mathf.Lerp(prev.Rain, cur.Rain, k), Mathf.Lerp(prev.Dim, cur.Dim, k), cur.Lightning && k > 0.6f, stormIn);
    }

    /// <summary>The start of the first stretch of a weather at or after a journey time (checks and the test map), or −1.</summary>
    public float FirstOf(WeatherKind kind, float from = 0, float within = 36000)
    {
        Grow(from + within);
        foreach (var s in _stretches) if (s.Kind == kind && s.End > from && s.Start <= from + within) return Math.Max(from, s.Start);
        return -1;
    }
}

/// <summary>
/// T09: the weather on screen — rain streaks over the view, dots on the water, splashes and puddles on the ground, the
/// lightning's flash (over the world, under the HUD's bars) and the thunder after a delay that matches the strike's
/// distance. Lightning is light and sound only (no damage, no fire): that needs the creator's decision.
/// </summary>
public partial class WeatherFx : Node2D
{
    /// <summary>The numbers.</summary>
    public WeatherSettings Settings { get; set; } = new();
    /// <summary>The weather in force (the game sets it every frame).</summary>
    public WeatherNow Now { get; set; }
    /// <summary>Where the view is.</summary>
    public Node2D? Around { get; set; }
    /// <summary>The ground at a tile (the game's cached reader).</summary>
    public Func<int, int, TileKind> Tile { get; set; } = (_, _) => TileKind.Grass;
    /// <summary>The tile size (px).</summary>
    public int TileSize { get; set; } = 32;
    /// <summary>0 at full day … 1 at deep night.</summary>
    public float Darkness { get; set; }
    /// <summary>The ripples (rain dots on the water).</summary>
    public Ripples? Ripples { get; set; }
    /// <summary>The flash (a full-screen rectangle under the HUD's bars).</summary>
    public ColorRect? Flash { get; set; }
    /// <summary>Plays a sound by name (the thunder).</summary>
    public Action<string>? Play { get; set; }
    /// <summary>The half size of the view (px).</summary>
    public Vector2 HalfView { get; set; } = new(680, 400);
    /// <summary>The world seed (where the puddles form).</summary>
    public int Seed { get; set; }

    private sealed class Streak { public Vector2 P; public float Len, Speed; }
    private readonly List<Streak> _streaks = new();
    private readonly List<(Vector2 P, float Life)> _splashes = new();
    private float _dotAcc, _splashAcc, _flash, _nextStrike = 6, _thunderIn = -1, _redraw;
    private string _thunder = "thunder";
    private uint _rng = 97;
    private float Rnd() { _rng ^= _rng << 13; _rng ^= _rng >> 17; _rng ^= _rng << 5; return (_rng & 0xFFFF) / 65536f; }

    /// <summary>How wet the ground is (0 dry … 1 puddles full); saved with the journey.</summary>
    public float Wetness { get; set; }
    /// <summary>Strikes so far (checks).</summary>
    public int Strikes { get; private set; }
    /// <summary>The last strike: its distance (px) and the thunder's delay (s) (checks).</summary>
    public (float Distance, float Delay) LastStrike { get; private set; }
    /// <summary>Thunders heard so far (checks).</summary>
    public int Thunders { get; private set; }
    /// <summary>Rain streaks on screen now (checks).</summary>
    public int StreakCount => _streaks.Count;
    /// <summary>The flash's alpha now (checks).</summary>
    public float FlashNow => _flash;

    /// <summary>Strikes now, at a distance (px; checks and the test map). Returns the thunder's delay.</summary>
    public float Strike(float distance)
    {
        var l = Settings.Lightning;
        float near = Mathf.Clamp(1 - (distance - l.NearPx) / Mathf.Max(1, l.FarPx - l.NearPx), 0.15f, 1);
        _flash = l.FlashAlpha * near;
        float delay = distance / Mathf.Max(1, l.SoundPxPerSecond);
        _thunderIn = delay;
        _thunder = distance < (l.NearPx + l.FarPx) * 0.35f ? "thunder" : "thunder_far";
        Strikes++;
        LastStrike = (distance, delay);
        return delay;
    }

    private Node2D _ground = null!;

    /// <inheritdoc />
    public override void _Ready()
    {
        // the puddles and the splashes lie on the ground, under the feet and the objects; the streaks fall over everything
        _ground = new Node2D { Name = "ChaoMolhado", ZIndex = -7, ZAsRelative = false };
        _ground.Draw += DrawGround;
        AddChild(_ground);
    }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        float dt = (float)delta;
        var r = Settings.Rain;
        // puddles fill in heavy rain and dry after it
        if (Now.Rain >= r.PuddleFrom) Wetness = Mathf.Min(1, Wetness + dt / Mathf.Max(1, r.PuddleFillSeconds));
        else Wetness = Mathf.Max(0, Wetness - dt / Mathf.Max(1, r.PuddleDrySeconds) * (Now.Rain > 0.05f ? 0.3f : 1));
        // lightning: the flash at once, the thunder after the distance's delay
        if (Now.Lightning)
        {
            _nextStrike -= dt;
            if (_nextStrike <= 0)
            {
                var l = Settings.Lightning;
                _nextStrike = Mathf.Lerp(l.MinGap, Math.Max(l.MinGap, l.MaxGap), Rnd());
                Strike(Mathf.Lerp(l.NearPx, l.FarPx, Rnd() * Rnd()));
            }
        }
        if (_thunderIn >= 0) { _thunderIn -= dt; if (_thunderIn < 0) { Play?.Invoke(_thunder); Thunders++; } }
        _flash = Mathf.Max(0, _flash - dt * Settings.Lightning.FlashAlpha / Mathf.Max(0.05f, Settings.Lightning.FlashSeconds));
        if (Flash != null) { Flash.Color = new Color(new Color(Settings.Lightning.FlashColor), _flash); Flash.Visible = _flash > 0.01f; }
        UpdateRain(dt);
        _redraw -= dt;
        if (_redraw <= 0 || Now.Rain > 0.01f) { _redraw = 0.25f; QueueRedraw(); _ground.QueueRedraw(); }
    }

    private void UpdateRain(float dt)
    {
        if (Around == null || !IsInstanceValid(Around)) return;
        var r = Settings.Rain;
        Vector2 c = Around.GlobalPosition;
        int want = Mathf.RoundToInt(r.Streaks * Mathf.Clamp(Now.Rain, 0, 1));
        while (_streaks.Count < want) _streaks.Add(new Streak { P = c + new Vector2((Rnd() * 2 - 1) * HalfView.X, (Rnd() * 2 - 1) * HalfView.Y), Len = 5 + Rnd() * 6, Speed = 380 + Rnd() * 160 });
        if (_streaks.Count > want) _streaks.RemoveRange(want, _streaks.Count - want);
        Vector2 fall = new Vector2(Wind.Dir.X * Wind.Strength * 0.25f, 1).Normalized();
        foreach (var s in _streaks)
        {
            s.P += fall * s.Speed * dt;
            Vector2 rel = s.P - c;
            if (rel.Y > HalfView.Y) s.P = c + new Vector2((Rnd() * 2 - 1) * HalfView.X, -HalfView.Y);
            if (Mathf.Abs(rel.X) > HalfView.X) s.P = new Vector2(c.X - Mathf.Sign(rel.X) * HalfView.X, s.P.Y);
        }
        // the dots on the water (lake and creek) and the splashes on the ground, only in view
        _dotAcc += r.WaterDotsPerSecond * Now.Rain * dt;
        _splashAcc += r.GroundSplashesPerSecond * Now.Rain * dt;
        for (int tries = 0; (_dotAcc >= 1 || _splashAcc >= 1) && tries < 40; tries++)
        {
            Vector2 p = c + new Vector2((Rnd() * 2 - 1) * HalfView.X, (Rnd() * 2 - 1) * HalfView.Y);
            var k = Tile(Mathf.FloorToInt(p.X / TileSize), Mathf.FloorToInt(p.Y / TileSize));
            bool water = k is TileKind.Water or TileKind.Ford;
            if (water && _dotAcc >= 1) { _dotAcc -= 1; Ripples?.Add(p, Now.Rain >= r.PuddleFrom ? 0.55f : 0.35f); }
            else if (!water && _splashAcc >= 1) { _splashAcc -= 1; if (_splashes.Count < 60) _splashes.Add((p, 0.25f)); }
        }
        _dotAcc = Mathf.Min(_dotAcc, 3); _splashAcc = Mathf.Min(_splashAcc, 3);
        for (int i = _splashes.Count - 1; i >= 0; i--) { var s = _splashes[i]; s.Life -= dt; if (s.Life <= 0) _splashes.RemoveAt(i); else _splashes[i] = s; }
    }

    // the ground's layer: puddles and splashes
    private void DrawGround()
    {
        if (Around == null || !IsInstanceValid(Around)) return;
        var r = Settings.Rain;
        // puddles: dark, glossy patches on mud and grass, fixed to the tile so they stay put as you walk
        if (Wetness > 0.02f)
        {
            Vector2 c = Around.GlobalPosition;
            int x0 = Mathf.FloorToInt((c.X - HalfView.X) / TileSize), x1 = Mathf.CeilToInt((c.X + HalfView.X) / TileSize);
            int y0 = Mathf.FloorToInt((c.Y - HalfView.Y) / TileSize), y1 = Mathf.CeilToInt((c.Y + HalfView.Y) / TileSize);
            for (int ty = y0; ty <= y1; ty++)
                for (int tx = x0; tx <= x1; tx++)
                {
                    var k = Tile(tx, ty);
                    if (k is TileKind.Water or TileKind.Ford) continue;
                    uint h = PlainsGenerator.Hash(Seed, tx, ty, 995);
                    float chance = k == TileKind.Mud ? 0.7f : k == TileKind.Bank ? 0.35f : 0.12f;
                    if ((h % 1000) / 1000f > chance * Wetness) continue;
                    float w = 6 + (h >> 10) % 10 * Wetness, hgt = 2 + (h >> 14) % 3;
                    Vector2 p = new(tx * TileSize + 4 + (h >> 4) % 20, ty * TileSize + 6 + (h >> 18) % 20);
                    _ground.DrawRect(new Rect2(p, new Vector2(w, hgt)), new Color(0.12f, 0.16f, 0.2f, 0.35f));
                    _ground.DrawRect(new Rect2(p + new Vector2(1, 0), new Vector2(Mathf.Max(1, w * 0.4f), 1)), new Color(0.75f, 0.82f, 0.88f, 0.25f));
                }
        }
        if (Now.Rain <= 0.01f) return;
        var col = RainColor();
        foreach (var (p, life) in _splashes)
        {
            float k = 1 - life / 0.25f;
            _ground.DrawRect(new Rect2(p + new Vector2(-1 - k * 2, -k * 2), Vector2.One), col);
            _ground.DrawRect(new Rect2(p + new Vector2(1 + k * 2, -k * 2), Vector2.One), col);
        }
    }

    private Color RainColor()
    {
        var r = Settings.Rain;
        float alpha = r.Opacity * Mathf.Lerp(1, r.NightOpacity, Darkness) * Mathf.Clamp(Now.Rain * 1.4f, 0, 1);
        return new Color(new Color(r.Color), alpha);
    }

    /// <inheritdoc />
    public override void _Draw()
    {
        if (Around == null || !IsInstanceValid(Around) || Now.Rain <= 0.01f) return;
        var col = RainColor();
        Vector2 fall = new Vector2(Wind.Dir.X * Wind.Strength * 0.25f, 1).Normalized();
        foreach (var s in _streaks) DrawLine(s.P.Round(), (s.P - fall * s.Len).Round(), col, 1);
    }
}
