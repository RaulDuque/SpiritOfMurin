using System;
using System.Collections.Generic;
using System.Text.Json;
using Godot;
using SpiritOfMurin.Characters;

namespace SpiritOfMurin.Plains;

/// <summary>The Planície's ambience numbers, from <c>res://assets/data/plains/plains_ambient.json</c> (snake_case).</summary>
public sealed class AmbientSettings
{
    /// <summary>Default path.</summary>
    public const string DefaultPath = "res://assets/data/plains/plains_ambient.json";
    /// <summary>A colour at an hour.</summary>
    public sealed class Key { /** <summary>Hour (0-24).</summary> */ public float Hour { get; set; } /** <summary>Colour (#rrggbb).</summary> */ public string Color { get; set; } = "#ffffff"; }
    /// <summary>The night lights.</summary>
    public sealed class Lights { /** <summary>px</summary> */ public float CampfireRadius { get; set; } = 150; /** <summary>energy</summary> */ public float CampfireEnergy { get; set; } = 1.2f; /** <summary>px</summary> */ public float PlayerRadius { get; set; } = 90; /** <summary>energy</summary> */ public float PlayerEnergy { get; set; } = 0.5f; }
    /// <summary>The wind.</summary>
    public sealed class WindDef { /** <summary>base strength</summary> */ public float Base { get; set; } = 0.25f; /** <summary>gust strength</summary> */ public float Gust { get; set; } = 1; /** <summary>s</summary> */ public float GustPeriod { get; set; } = 7; /** <summary>degrees</summary> */ public float Direction { get; set; } = 15; /** <summary>px</summary> */ public float Wavelength { get; set; } = 260; }
    /// <summary>The leaves.</summary>
    public sealed class LeavesDef { /** <summary>per second at the peak</summary> */ public float PerSecond { get; set; } = 9; /** <summary>s</summary> */ public float Life { get; set; } = 3.2f; }
    /// <summary>The birds.</summary>
    public sealed class BirdsDef { /** <summary>s</summary> */ public float Interval { get; set; } = 22; /** <summary>count</summary> */ public int Min { get; set; } = 3; /** <summary>count</summary> */ public int Max { get; set; } = 6; /** <summary>px/s</summary> */ public float Speed { get; set; } = 70; /** <summary>px</summary> */ public float Height { get; set; } = 70; }
    /// <summary>The tall grass.</summary>
    public sealed class GrassDef { /** <summary>tufts per grass tile</summary> */ public float PerGrassTile { get; set; } = 0.5f; /** <summary>tufts per bush tile</summary> */ public float PerBushTile { get; set; } = 2.5f; /** <summary>px</summary> */ public float PartRadius { get; set; } = 18; }

    /// <summary>Real seconds of a whole day.</summary>
    public float DaySeconds { get; set; } = 480;
    /// <summary>Hour a new journey (and the awakening) starts at.</summary>
    public float StartHour { get; set; } = 8;
    /// <summary>The tint through the day.</summary>
    public List<Key> Palette { get; set; } = new();
    /// <summary>The night lights.</summary>
    public Lights NightLight { get; set; } = new();
    /// <summary>The wind.</summary>
    public WindDef Wind { get; set; } = new();
    /// <summary>The leaves.</summary>
    public LeavesDef Leaves { get; set; } = new();
    /// <summary>The birds.</summary>
    public BirdsDef Birds { get; set; } = new();
    /// <summary>Speed factor in shallow water (fords).</summary>
    public float ShallowSpeed { get; set; } = 0.6f;
    /// <summary>Deep water: walking on it with Shift and Ki, or swimming (pedido 14.3).</summary>
    public DeepWaterDef DeepWater { get; set; } = new();
    /// <summary>The tall grass.</summary>
    public GrassDef TallGrass { get; set; } = new();
    /// <summary>T09: the water's effects (ripples, drops, the creek's current, the lake's swell).</summary>
    public WaterFxSettings WaterFx { get; set; } = new();
    /// <summary>T09: how the grass, the reeds, the bushes and the flowers answer contact.</summary>
    public VegetationSettings Vegetation { get; set; } = new();
    /// <summary>T09: the lakes' fish (ambience).</summary>
    public FishSettings Fish { get; set; } = new();

    /// <summary>Parses the data.</summary>
    public static AmbientSettings Parse(string json) => JsonSerializer.Deserialize<AmbientSettings>(json, PlainsGenSettings.Json) ?? new AmbientSettings();
    /// <summary>Loads the data.</summary>
    public static AmbientSettings Load(string path = DefaultPath) => Parse(Godot.FileAccess.GetFileAsString(path));

    /// <summary>The tint at an hour (0-24), between the palette's keys.</summary>
    public Color TintAt(float hour)
    {
        if (Palette.Count == 0) return Colors.White;
        hour = Mathf.PosMod(hour, 24f);
        for (int i = 0; i < Palette.Count - 1; i++)
        {
            var a = Palette[i]; var b = Palette[i + 1];
            if (hour >= a.Hour && hour <= b.Hour)
                return new Color(a.Color).Lerp(new Color(b.Color), b.Hour - a.Hour < 0.001f ? 0 : (hour - a.Hour) / (b.Hour - a.Hour));
        }
        return new Color(Palette[^1].Color);
    }
}

/// <summary>
/// The wind over the Planície: a steady breeze and gusts that travel along the ground as a wave (so the grass
/// bends in a running ripple, not all at once). Shared by the grass, the trees and the leaves. The clock is
/// advanced by the game (deterministic for checks).
/// </summary>
public static class Wind
{
    /// <summary>The wind's clock (s).</summary>
    public static float T { get; set; }
    /// <summary>The numbers in force.</summary>
    public static AmbientSettings.WindDef Def { get; set; } = new();
    /// <summary>T09: the weather's multiplier on the wind (1 = calm; strong wind and storms raise it).</summary>
    public static float Strength { get; set; } = 1;
    /// <summary>The wind's direction (unit).</summary>
    public static Vector2 Dir => Vector2.Right.Rotated(Mathf.DegToRad(Def.Direction));

    /// <summary>The gust envelope now (0 calm … 1 peak).</summary>
    public static float Gust => Envelope(T);
    private static float Envelope(float time)
    {
        float x = time / Mathf.Max(1, Def.GustPeriod);
        return Mathf.Clamp(Mathf.Sin(x * Mathf.Tau) * 0.6f + Mathf.Sin(x * Mathf.Tau * 2.3f + 1.7f) * 0.4f, 0, 1);
    }

    /// <summary>The push at a world point (base + the travelling gust), as a signed amount along <see cref="Dir"/>.</summary>
    public static float At(Vector2 p) => At(p, 0);
    internal static float At(Vector2 p, float delay) => Sample(p, T - delay);
    internal static float Sample(Vector2 p, float time)
    {
        float phase = p.Dot(Dir) / Mathf.Max(30, Def.Wavelength) * Mathf.Tau;
        float along = phase / Mathf.Tau;
        float across = p.Dot(Dir.Orthogonal()) / Mathf.Max(30, Def.Wavelength);
        float front = Envelope(time - along * 1.25f + .32f * Mathf.Sin(across * 2));
        float breath = Mathf.SmoothStep(-.65f,.5f,Mathf.Sin(time * .73f - along + across));
        return Strength * (Def.Base * breath * Mathf.Sin(time * 1.3f - phase * 0.5f) + Def.Gust * front * (0.6f + 0.4f * Mathf.Sin(time * 2.2f - phase)));
    }
}

/// <summary>
/// Day and night (a CanvasModulate over the world, not the HUD): the hour advances with the data's day
/// length, the world is tinted by the palette (a bluish but readable night), and <see cref="Darkness"/> drives
/// the campfire's light and the faint light around the swordsman. The hour is saved with the journey.
/// </summary>
public partial class DayNight : CanvasModulate
{
    /// <summary>The numbers.</summary>
    public AmbientSettings Settings { get; set; } = new();
    /// <summary>The hour (0-24).</summary>
    public float Hour { get; set; } = 8;
    /// <summary>True to stop the clock (checks set an hour and look).</summary>
    public bool Frozen { get; set; }

    /// <summary>0 at full day … 1 at deep night (from the tint's brightness).</summary>
    public float Darkness { get { var c = Settings.TintAt(Hour); float l = (c.R + c.G + c.B) / 3f; return Mathf.Clamp((0.95f - l) / 0.4f, 0, 1); } }

    /// <summary>The part of the day in words.</summary>
    public string Phase => Hour switch { < 5 => "Madrugada", < 7.5f => "Amanhecer", < 12 => "Manhã", < 17 => "Tarde", < 19.5f => "Entardecer", < 21 => "Anoitecer", _ => "Noite" };

    /// <summary>The clock ("08:30").</summary>
    public string Clock => $"{(int)Hour:00}:{(int)((Hour % 1) * 60):00}";

    /// <summary>Advances the hour and applies the tint.</summary>
    public void Advance(float dt)
    {
        if (!Frozen) Hour = Mathf.PosMod(Hour + dt * 24f / Mathf.Max(10, Settings.DaySeconds), 24f);
        var tint = Settings.TintAt(Hour);
        // T09: the weather darkens the day (only a share of it at night, which is dark enough already)
        float dim = Mathf.Clamp(WeatherDim * Mathf.Lerp(1, NightDimShare, Darkness), 0, 0.8f);
        Color = new Color(tint.R * (1 - dim), tint.G * (1 - dim), tint.B * (1 - dim * 0.7f), tint.A);
        if (Override is { } o) Color = o; // T11: inside a cave the dark is the cave's (the clock still runs)
    }

    /// <summary>T11: a tint that replaces the day's (a cave's darkness); null on the surface.</summary>
    public Color? Override { get; set; }

    /// <summary>T09: how much the weather darkens the world now (0-1, before the night share).</summary>
    public float WeatherDim { get; set; }
    /// <summary>T09: the share of <see cref="WeatherDim"/> applied at deep night.</summary>
    public float NightDimShare { get; set; } = 0.35f;
}

/// <summary>A soft round light (campfire, the swordsman at night): a PointLight2D with a radial gradient.</summary>
public static class SoftLight
{
    private static GradientTexture2D? _tex;

    /// <summary>Makes a light of a radius and colour (energy set later by the night).</summary>
    public static PointLight2D Make(float radius, Color color)
    {
        _tex ??= new GradientTexture2D
        {
            Width = 128, Height = 128, Fill = GradientTexture2D.FillEnum.Radial, FillFrom = new Vector2(0.5f, 0.5f), FillTo = new Vector2(1f, 0.5f),
            Gradient = new Gradient { Colors = new[] { Colors.White, new Color(1, 1, 1, 0) }, Offsets = new[] { 0f, 1f } },
        };
        return new PointLight2D { Texture = _tex, TextureScale = radius * 2 / 128f, Color = color, Energy = 0, BlendMode = Light2D.BlendModeEnum.Add, Name = "Luz" };
    }
}

/// <summary>
/// The tall grass of a chunk: tufts on grass and bush tiles, and (T09) reeds on a lake's reed patches, that bend with the wind
/// (a travelling gust moves the whole area) and lean the way a body, the Ki shot or the blade goes through them, then settle
/// back (<see cref="VegetationTouch"/>). A blade cut flattens the tufts in its arc and throws bits of grass the way it cut; they
/// grow back. Drawn over the ground, redrawn only while the chunk is near.
/// </summary>
public partial class GrassSway : Node2D
{
    /// <summary>The chunk.</summary>
    public ChunkData Data { get; set; } = null!;
    /// <summary>The generator (seed, tile size).</summary>
    public PlainsGenerator Gen { get; set; } = null!;
    /// <summary>The numbers.</summary>
    public AmbientSettings Settings { get; set; } = new();
    /// <summary>The swordsman (the chunk sleeps when he is far).</summary>
    public Node2D? Player { get; set; }

    private sealed class Tuft { public Vector2 P; public float H, Bend, Cut; public int V; public bool Reed; }
    private readonly List<Tuft> _tufts = new();
    private readonly HashSet<int> _swingsSeen = new();
    private float _redraw, _acc;
    private static readonly Color Blade = new("#628047"), BladeHi = new("#a2b664"), BladeDark = new("#375940"),
        Reed = new("#7a8a4a"), ReedDark = new("#4a5532"), ReedHead = new("#6a4a2c");

    /// <summary>The largest bend now (checks).</summary>
    public float MaxBend { get; private set; }
    /// <summary>The tufts (checks).</summary>
    public int Count => _tufts.Count;
    /// <summary>The reeds among them (checks).</summary>
    public int Reeds { get; private set; }
    /// <summary>Tufts cut and not grown back yet (checks).</summary>
    public int CutNow { get { int n = 0; foreach (var t in _tufts) if (t.Cut > 0) n++; return n; } }
    /// <summary>A tuft's world position (checks), or null when the chunk has none.</summary>
    public Vector2? FirstTuft => _tufts.Count == 0 ? null : GlobalPosition + _tufts[_tufts.Count / 2].P;

    /// <inheritdoc />
    public override void _Ready()
    {
        int n = Data.Size, ts = Gen.Settings.TileSize;
        for (int ly = 0; ly < n; ly++)
            for (int lx = 0; lx < n; lx++)
            {
                var k = Data[lx, ly];
                int tx = Data.Coord.X * n + lx, ty = Data.Coord.Y * n + ly;
                // T09: the reed patches of a lake (bank and the shallow water in front)
                if (k is TileKind.Bank or TileKind.Ford && Gen.LakeAt(tx, ty) is { } lake && lake.ReedAt(tx, ty))
                {
                    float rp = VegetationTouch.Settings.ReedsPerTile;
                    for (int i = 0; i < Mathf.CeilToInt(rp); i++)
                    {
                        uint h = PlainsGenerator.Hash(Gen.Seed, tx * 7 + i, ty * 13, 951);
                        if ((h % 1000) / 1000f >= rp - i) continue;
                        _tufts.Add(new Tuft { P = new Vector2(lx * ts + 3 + h % (uint)(ts - 6), ly * ts + 8 + (h >> 8) % (uint)(ts - 10)), H = 8 + (h >> 16) % 3, V = (int)(h & 255), Reed = true });
                        Reeds++;
                    }
                    continue;
                }
                float per = k == TileKind.BushGrass ? Settings.TallGrass.PerBushTile : k == TileKind.Grass ? Settings.TallGrass.PerGrassTile : 0;
                for (int i = 0; i < Mathf.CeilToInt(per); i++)
                {
                    uint h = PlainsGenerator.Hash(Gen.Seed, tx * 5 + i, ty * 11, 950);
                    if ((h % 1000) / 1000f >= per - i) continue;
                    _tufts.Add(new Tuft { P = new Vector2(lx * ts + 3 + h % (uint)(ts - 6), ly * ts + 6 + (h >> 8) % (uint)(ts - 8)), H = Gen.IsCreekTrail(new Vector2I(tx, ty)) || Gen.InVillageFootprint(tx, ty) ? 3 : 4 + (h >> 16) % 4, V = (int)(h & 255) });
                }
            }
    }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        float dt = (float)delta;
        _redraw -= dt; _acc += dt;
        if (_redraw > 0) return;
        _redraw = 0.05f;
        float step = _acc; _acc = 0;
        if (Player != null && IsInstanceValid(Player) && Player.GlobalPosition.DistanceTo(GlobalPosition + Vector2.One * Data.Size * Gen.Settings.TileSize / 2) > 900) return;
        // desempenho (2026-12-01): um bloco fora da vista não balança nem se redesenha (volta ao entrar nela)
        float size = Data.Size * Gen.Settings.TileSize;
        if (!this.RectOnScreen(new Rect2(0, -24, size, size + 24), 24)) return;
        Settle(step);
        // desempenho (P1, 2026-12-09): only redraw when some blade would land on other pixels than last time
        ulong look = Look();
        if (look == _drawnLook) return;
        _drawnLook = look;
        QueueRedraw();
    }

    private ulong _drawnLook = ulong.MaxValue;

    // a fingerprint of what _Draw would put on screen now: every blade's height and its rounded lean, row by row
    // (the same sums as _Draw, without drawing); same fingerprint = same pixels, so no redraw is needed
    private ulong Look()
    {
        ulong hsh = 1469598103934665603UL;
        void Mix(float v) { hsh ^= (ulong)(long)Mathf.Round(v * 4); hsh *= 1099511628211UL; }
        foreach (var t in _tufts)
        {
            if (t.Reed)
            {
                float rh = t.Cut > 0 ? Mathf.Max(3, t.H * 0.35f) : t.H;
                Mix(rh); Mix(t.Cut > 0 ? 1 : 0); // a reed's height only changes when it is cut or grows back
                for (int s = 0; s < 2; s++)
                {
                    float sh = rh - s * 3;
                    Mix(-1000 - s);
                    Mix(Mathf.Round(t.Bend * (1 + s * 0.2f)));
                    for (int y = 0; y < sh; y++) { float k = y / sh; Mix(Mathf.Round(t.Bend * k * k * (1 + s * 0.2f))); }
                }
                continue;
            }
            float h = t.Cut > 0 ? Mathf.Max(2, t.H * (0.3f + 0.7f * (1 - t.Cut / Mathf.Max(1, VegetationTouch.Settings.CutRegrowSeconds)))) : t.H;
            if (t.V % 13 == 3 && h >= 5) Mix(Mathf.Round(t.Bend));
            for (int b = -1; b <= 1; b++)
            {
                float bh = h - Mathf.Abs(b) * 2;
                Mix(-1000 - b); // the blade's start (so a shorter blade never reads as the same rows)
                for (int y = 0; y < bh; y++)
                {
                    float k = y / bh;
                    int col = y > bh - 2 ? 1 : b == 1 ? 2 : 0;
                    Mix(Mathf.Round(t.Bend * k * k + b * k) * 4 + col);
                }
            }
        }
        return hsh;
    }

    // the lean of each tuft: the wind (the whole area), plus what touches it (the way it goes), with a spring back; the cuts
    private void Settle(float dt)
    {
        var vs = VegetationTouch.Settings;
        float size = Data.Size * Gen.Settings.TileSize, pad = 40;
        var box = new Rect2(GlobalPosition - Vector2.One * pad, Vector2.One * (size + 2 * pad));
        bool touched = false;
        foreach (var b in VegetationTouch.Bodies) if (box.HasPoint(b.P)) { touched = true; break; }
        if (!touched) foreach (var p in VegetationTouch.Pushes) if (box.HasPoint(p.P)) { touched = true; break; }
        int thrown = 0;
        foreach (var c in VegetationTouch.Cuts)
        {
            if (_swingsSeen.Contains(c.Swing) || !box.Grow(c.Reach).HasPoint(c.Origin)) continue;
            _swingsSeen.Add(c.Swing);
            foreach (var t in _tufts)
            {
                if (t.Cut > 0 || !VegetationTouch.InCut(c, GlobalPosition + t.P)) continue;
                t.Cut = vs.CutRegrowSeconds; t.Bend = 0;
                VegetationTouch.CutCount++;
                if (thrown < vs.CutLeavesMax) { int n = Mathf.Min(vs.CutLeaves, vs.CutLeavesMax - thrown); thrown += n; VegetationTouch.Thrown?.Invoke(GlobalPosition + t.P - new Vector2(0, t.H * 0.5f), c.Dir, n); }
            }
        }
        if (_swingsSeen.Count > 64) _swingsSeen.Clear();
        float back = Mathf.Min(1, dt * 3f / Mathf.Max(0.1f, vs.ReturnSeconds));
        float max = 0;
        foreach (var t in _tufts)
        {
            if (t.Cut > 0) t.Cut = Mathf.Max(0, t.Cut - dt);
            Vector2 world = GlobalPosition + t.P;
            float wind = Wind.At(world, (t.V % 9) * .017f) * 2.2f * Wind.Dir.X * (t.Reed ? 1.3f : 1f);
            float touch = touched ? VegetationTouch.Lean(world, t.Reed ? 1.2f : 1f).X : 0;
            float target = wind + touch;
            // pushed: it gives way at once; let go: it comes back over return_seconds
            bool pushed = Mathf.Abs(touch) > 0.2f && Mathf.Abs(target) > Mathf.Abs(t.Bend - wind);
            t.Bend += (target - t.Bend) * (pushed ? 0.8f : back);
            max = Mathf.Max(max, Mathf.Abs(t.Bend));
        }
        MaxBend = max;
    }

    /// <inheritdoc />
    public override void _Draw()
    {
        foreach (var t in _tufts)
        {
            if (t.Reed) { DrawReed(t); continue; }
            float h = t.Cut > 0 ? Mathf.Max(2, t.H * (0.3f + 0.7f * (1 - t.Cut / Mathf.Max(1, VegetationTouch.Settings.CutRegrowSeconds)))) : t.H;
            if (t.V % 13 == 3 && h >= 5)
            {
                float x = t.P.X + Mathf.Round(t.Bend), y = t.P.Y - h;
                DrawRect(new Rect2(x-1,y-1,3,2),t.V%2==0 ? new Color(.96f,.85f,.58f) : new Color(.83f,.87f,.98f));
                DrawRect(new Rect2(x,y-2,1,1), Colors.White);
            }
            for (int b = -1; b <= 1; b++)
            {
                float bh = h - Mathf.Abs(b) * 2, bx = t.P.X + b * 2;
                // desempenho (2026-12-01): os pixels seguidos da folha com o mesmo desvio e a mesma cor vão num só retângulo
                int y0 = 0; float off0 = 0; Color c0 = default;
                for (int y = 0; y < bh; y++)
                {
                    float k = y / bh, off = Mathf.Round(t.Bend * k * k + b * k);
                    Color col = y > bh - 2 ? BladeHi : b == 1 ? BladeDark : Blade;
                    if (y > 0 && (off != off0 || col != c0)) { DrawRect(new Rect2(bx + off0, t.P.Y - (y - 1), 1, y - y0), c0); y0 = y; }
                    else if (y == 0) y0 = 0;
                    off0 = off; c0 = col;
                }
                int last = Mathf.CeilToInt(bh) - 1;
                if (last >= y0) DrawRect(new Rect2(bx + off0, t.P.Y - last, 1, last - y0 + 1), c0);
            }
        }
    }

    // a reed: two thin stems and a brown head, taller than the grass
    private void DrawReed(Tuft t)
    {
        float h = t.Cut > 0 ? Mathf.Max(3, t.H * 0.35f) : t.H;
        for (int s = 0; s < 2; s++)
        {
            float sh = h - s * 3, sx = t.P.X + s * 3 - 1;
            Color col = s == 1 ? ReedDark : Reed;
            // desempenho (P1, 2026-12-09): the stem's pixels in a row with the same lean go in one rect (same pixels as one by one)
            int y0 = 0; float off0 = 0; int y = 0;
            for (; y < sh; y++)
            {
                float k = y / sh, off = Mathf.Round(t.Bend * k * k * (1 + s * 0.2f));
                if (y > 0 && off != off0) { DrawRect(new Rect2(sx + off0, t.P.Y - (y - 1), 1, y - y0), col); y0 = y; }
                off0 = off;
            }
            if (y > y0) DrawRect(new Rect2(sx + off0, t.P.Y - (y - 1), 1, y - y0), col);
            if (t.Cut <= 0) DrawRect(new Rect2(sx + Mathf.Round(t.Bend * (1 + s * 0.2f)), t.P.Y - sh - 2, 2, 3), ReedHead);
        }
    }
}

/// <summary>Leaves blown off in the gusts, drifting with the wind across the view (world space, above the objects).</summary>
public partial class LeafFx : Node2D
{
    /// <summary>The numbers.</summary>
    public AmbientSettings Settings { get; set; } = new();
    /// <summary>Where the view is (the swordsman).</summary>
    public Node2D? Around { get; set; }
    private sealed class Leaf { public Vector2 P, V; public float Life, Spin; public Color C; public bool Cut; }
    private readonly List<Leaf> _leaves = new();
    private float _acc;
    private uint _rng = 7;
    private float Rnd() { _rng ^= _rng << 13; _rng ^= _rng >> 17; _rng ^= _rng << 5; return (_rng & 0xFFFF) / 65536f; }
    /// <summary>Leaves in the air (checks).</summary>
    public int Count => _leaves.Count;

    /// <summary>T09: throws <paramref name="n"/> bits of grass from a point along a way (a blade's cut), falling close by.</summary>
    public void Burst(Vector2 at, Vector2 way, int n)
    {
        for (int i = 0; i < n && _leaves.Count < 220; i++)
            _leaves.Add(new Leaf { P = at + new Vector2(Rnd() * 4 - 2, Rnd() * 4 - 2), V = way.Rotated((Rnd() - 0.5f) * 0.9f) * (50 + Rnd() * 60) + new Vector2(0, -20), Life = 0.6f + Rnd() * 0.5f, Spin = Rnd() * 6,
                C = Rnd() < 0.5f ? new Color("#8ea660") : new Color("#6f8a4c"), Cut = true });
    }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        float dt = (float)delta;
        if (Around != null && IsInstanceValid(Around))
        {
            _acc += Settings.Leaves.PerSecond * Wind.Gust * Wind.Strength * dt;
            while (_acc >= 1)
            {
                _acc -= 1;
                Vector2 c = Around.GlobalPosition;
                _leaves.Add(new Leaf { P = c + new Vector2(-380 + Rnd() * 200, -220 + Rnd() * 420), V = Wind.Dir * (40 + Rnd() * 50) + new Vector2(0, 10 + Rnd() * 14), Life = Settings.Leaves.Life, Spin = Rnd() * 6,
                    C = Rnd() < 0.5f ? new Color("#7a9a4a") : Rnd() < 0.5f ? new Color("#a8a04a") : new Color("#5f8a3a") });
            }
        }
        for (int i = _leaves.Count - 1; i >= 0; i--)
        {
            var l = _leaves[i];
            l.Life -= dt; l.Spin += dt * 5;
            if (l.Cut) { l.V = l.V * Mathf.Max(0, 1 - dt * 3) + new Vector2(0, 60 * dt); l.P += l.V * dt; } // a cut bit: thrown, then it drops
            else l.P += (l.V + Wind.Dir * Wind.Gust * 60 * Wind.Strength) * dt + new Vector2(0, Mathf.Sin(l.Spin) * 12 * dt);
            if (l.Life <= 0) _leaves.RemoveAt(i);
        }
        QueueRedraw();
    }

    /// <inheritdoc />
    public override void _Draw()
    {
        foreach (var l in _leaves)
        {
            float a = Mathf.Min(1, l.Life);
            bool flat = Mathf.Sin(l.Spin) > 0;
            DrawRect(new Rect2(l.P.Round(), flat ? new Vector2(3, 1) : new Vector2(2, 2)), new Color(l.C, a));
        }
    }
}

/// <summary>Flocks of birds crossing the sky by day, flapping, each with its shadow running on the ground below.</summary>
public partial class Birds : Node2D
{
    /// <summary>The numbers.</summary>
    public AmbientSettings Settings { get; set; } = new();
    /// <summary>Where the view is.</summary>
    public Node2D? Around { get; set; }
    /// <summary>The day/night (no birds at night).</summary>
    public DayNight? Sky { get; set; }
    private sealed class Bird { public Vector2 Ground, V; public float Flap, Height; }
    private readonly List<Bird> _birds = new();
    private float _next = 4;
    private uint _rng = 11;
    private float Rnd() { _rng ^= _rng << 13; _rng ^= _rng >> 17; _rng ^= _rng << 5; return (_rng & 0xFFFF) / 65536f; }
    /// <summary>Birds in the sky (checks).</summary>
    public int Count => _birds.Count;
    /// <summary>T09: true before and during a storm: no new flocks, and the ones in the sky hurry away.</summary>
    public bool Sheltering { get; set; }

    /// <summary>Sends a flock now (checks; the game does it on a timer).</summary>
    public void Flock()
    {
        if (Around == null || !IsInstanceValid(Around)) return;
        int n = Settings.Birds.Min + (int)(Rnd() * (Settings.Birds.Max - Settings.Birds.Min + 1));
        bool fromLeft = Rnd() < 0.5f;
        Vector2 c = Around.GlobalPosition, start = c + new Vector2(fromLeft ? -420 : 420, -120 + Rnd() * 160);
        Vector2 v = new Vector2(fromLeft ? 1 : -1, -0.15f + Rnd() * 0.3f).Normalized() * Settings.Birds.Speed;
        for (int i = 0; i < n; i++)
            _birds.Add(new Bird { Ground = start + new Vector2(-Mathf.Sign(v.X) * i * 14, (i % 2 == 0 ? 1 : -1) * i * 7), V = v, Flap = Rnd() * 6, Height = Settings.Birds.Height + Rnd() * 20 });
    }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        float dt = (float)delta;
        bool day = Sky == null || Sky.Darkness < 0.4f;
        _next -= dt;
        if (_next <= 0) { _next = Settings.Birds.Interval * (0.6f + Rnd() * 0.8f); if (day && !Sheltering) Flock(); }
        for (int i = _birds.Count - 1; i >= 0; i--)
        {
            var b = _birds[i];
            b.Ground += b.V * dt * (Sheltering ? 2.2f : 1f); b.Flap += dt * (Sheltering ? 14 : 9);
            if (Around == null || !IsInstanceValid(Around) || b.Ground.DistanceTo(Around.GlobalPosition) > 700) _birds.RemoveAt(i);
        }
        QueueRedraw();
    }

    /// <inheritdoc />
    public override void _Draw()
    {
        foreach (var b in _birds)
        {
            // the shadow on the ground (where the bird really is), then the bird up in the air
            DrawRect(new Rect2(b.Ground.Round() - new Vector2(3, 1), new Vector2(6, 2)), new Color(0.03f, 0.04f, 0.03f, 0.3f));
            Vector2 p = (b.Ground - new Vector2(0, b.Height)).Round();
            int wing = Mathf.Sin(b.Flap) > 0 ? -2 : 1;
            var ink = new Color("#2a2420");
            DrawRect(new Rect2(p.X - 1, p.Y, 2, 2), ink);
            DrawRect(new Rect2(p.X - 4, p.Y + wing, 3, 1), ink); DrawRect(new Rect2(p.X + 1, p.Y + wing, 3, 1), ink);
            DrawRect(new Rect2(p.X - 5, p.Y + wing + (wing < 0 ? 1 : -1), 1, 1), ink); DrawRect(new Rect2(p.X + 4, p.Y + wing + (wing < 0 ? 1 : -1), 1, 1), ink);
        }
    }
}

/// <summary>
/// Ripples in the water: rings that spread around the feet of whoever wades (the swordsman, a deer crossing, a wolf), drops
/// thrown ahead with each step, and (T09) the rain's dots on the surface. Capped (<see cref="WaterFxSettings.MaxRipples"/>), so
/// a herd's passage never floods the screen; a body standing still makes no new rings and the old ones fade.
/// </summary>
public partial class Ripples : Node2D
{
    /// <summary>The numbers (colours, life, caps).</summary>
    public WaterFxSettings Settings { get; set; } = new();
    private readonly List<(Vector2 P, float Life, float Max, float Size)> _rings = new();
    private sealed class Drop { public Vector2 P, V; public float Life; }
    private readonly List<Drop> _drops = new();
    private uint _rng = 23;
    private float Rnd() { _rng ^= _rng << 13; _rng ^= _rng >> 17; _rng ^= _rng << 5; return (_rng & 0xFFFF) / 65536f; }
    /// <summary>Rings spreading now (checks).</summary>
    public int Count => _rings.Count;
    /// <summary>Drops in the air now (checks).</summary>
    public int Drops => _drops.Count;
    /// <summary>All the ripples made so far (checks).</summary>
    public int Made { get; private set; }
    /// <summary>Ripples refused because the cap was full (checks).</summary>
    public int Refused { get; private set; }

    /// <summary>Starts a ripple at a world point.</summary>
    public void Add(Vector2 at) => Add(at, 1f);

    /// <summary>Starts a ripple of a size (1 = a step; smaller for a rain dot, larger for a splash). False when the cap is full.</summary>
    public bool Add(Vector2 at, float size)
    {
        if (_rings.Count >= Math.Max(1, Settings.MaxRipples)) { Refused++; return false; }
        float life = Settings.RippleSeconds * Mathf.Clamp(0.5f + size * 0.5f, 0.3f, 2f);
        _rings.Add((at, life, life, size)); Made++;
        return true;
    }

    /// <summary>Throws drops from a point along a way (a step in the water, a splash).</summary>
    public void Splash(Vector2 at, Vector2 way, int n)
    {
        for (int i = 0; i < n && _drops.Count < Settings.MaxDrops; i++)
            _drops.Add(new Drop { P = at + new Vector2(0, -2), V = (way.LengthSquared() > 0.01f ? way.Normalized() : Vector2.Up).Rotated((Rnd() - 0.5f) * 1.6f) * (25 + Rnd() * 35) + new Vector2(0, -30 - Rnd() * 20), Life = 0.35f + Rnd() * 0.2f });
    }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        float dt = (float)delta;
        for (int i = _rings.Count - 1; i >= 0; i--) { var r = _rings[i]; r.Life -= dt; if (r.Life <= 0) _rings.RemoveAt(i); else _rings[i] = r; }
        for (int i = _drops.Count - 1; i >= 0; i--) { var d = _drops[i]; d.Life -= dt; d.V += new Vector2(0, 260 * dt); d.P += d.V * dt; if (d.Life <= 0) _drops.RemoveAt(i); }
        QueueRedraw();
    }

    /// <inheritdoc />
    public override void _Draw()
    {
        var ring = new Color(Settings.RippleColor);
        var drop = new Color(Settings.DropColor);
        foreach (var (p, life, max, size) in _rings)
        {
            float k = 1 - life / Mathf.Max(0.01f, max), rad = (4 + k * 12) * size;
            var c = new Color(ring, 0.7f * (1 - k));
            int dots = size < 0.6f ? 8 : 14;
            for (int i = 0; i < dots; i++) { float a = i * Mathf.Tau / dots; DrawRect(new Rect2(p + new Vector2(Mathf.Cos(a) * rad, Mathf.Sin(a) * rad * 0.45f), Vector2.One), c); }
        }
        foreach (var d in _drops) DrawRect(new Rect2(d.P.Round(), Vector2.One), new Color(drop, Mathf.Clamp(d.Life * 3, 0, 1)));
    }
}
