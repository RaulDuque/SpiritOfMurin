using Godot;
using SpiritOfMurin.Creatures;
using SpiritOfMurin.Save;

namespace SpiritOfMurin.Plains;

/// <summary>
/// T09 — the weather on the game's side: the journey's weather clock (saved, so meditating, closing and continuing keep the
/// weather and the time left of it), the blend into the wind, the light and the rain, the lightning and the thunder, and what
/// it does to the animals. Lightning is light and sound only and the campfire stays lit: damage, fire and a doused campfire
/// wait for the creator's decision. Numbers: <c>plains_clima.json</c>; design: <c>design/gdd/clima-e-agua.md</c>.
/// </summary>
public partial class PlainsGame
{
    /// <summary>The weather's numbers.</summary>
    public WeatherSettings WeatherData { get; private set; } = new();
    /// <summary>The weather's schedule (seed + journey time).</summary>
    public WeatherSchedule Weather { get; private set; } = null!;
    /// <summary>The weather on screen.</summary>
    public WeatherFx WeatherView { get; private set; } = null!;
    /// <summary>The journey's weather clock (s).</summary>
    public float WeatherTime { get; set; }
    /// <summary>The weather in force now.</summary>
    public WeatherNow WeatherNow { get; private set; }
    /// <summary>True to stop the weather's clock (checks and the test map pick a weather and look).</summary>
    public bool WeatherFrozen { get; set; }

    private WeatherKind _toldWeather = WeatherKind.Calm;

    private void SetupWeather(SaveData? d)
    {
        WeatherData = WeatherSettings.Load();
        Weather = new WeatherSchedule(SeedInUse, WeatherData);
        WeatherTime = d?.WeatherTime ?? 0;
        FaunaWeather.Reset();
        FaunaWeather.Muddy = p => TileUnder(p) == TileKind.Mud;
        var flash = new ColorRect { Name = "Relampago", Visible = false, MouseFilter = Control.MouseFilterEnum.Ignore, Color = new Color(1, 1, 1, 0) };
        flash.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        Hud.AddChild(flash);
        Hud.MoveChild(flash, 0); // under the HUD's bars: the flash lights the world, the numbers stay readable
        WeatherView = new WeatherFx
        {
            Settings = WeatherData, Seed = SeedInUse, Around = Player, Tile = CachedTile, TileSize = Gen.Settings.TileSize, Ripples = Ripples, Flash = flash,
            Play = n => Sfx?.Play(n), Wetness = d?.Wetness ?? 0, ZIndex = 35, Name = "Clima",
        };
        GetNode<Node2D>("World").AddChild(WeatherView);
        Sky.NightDimShare = WeatherData.NightDimShare;
        WeatherNow = Weather.At(WeatherTime);
        _toldWeather = WeatherNow.Kind;
        ApplyWeather();
        // -- --clima=<key>: jump to that weather and hold it (the test map and the creator's checks)
        foreach (var a in OS.GetCmdlineUserArgs())
            if (a.StartsWith("--clima="))
                foreach (WeatherKind k in System.Enum.GetValues(typeof(WeatherKind)))
                    if (WeatherSettings.Key(k) == a["--clima=".Length..] && JumpToWeather(k)) { WeatherFrozen = true; _toldWeather = k; }
    }

    // every frame (from the ambience)
    private void UpdateWeather(float dt)
    {
        if (!WeatherFrozen) WeatherTime += dt;
        WeatherNow = Weather.At(WeatherTime);
        ApplyWeather();
        if (WeatherNow.Kind != _toldWeather)
        {
            _toldWeather = WeatherNow.Kind;
            string? say = WeatherNow.Kind switch
            {
                WeatherKind.Wind => "O vento aperta: o capim deita e as folhas voam.",
                WeatherKind.LightRain => "Começa a chuviscar.",
                WeatherKind.HeavyRain => "A chuva engrossa: o barulho cobre os passos.",
                WeatherKind.Storm => "Trovoada: o céu escurece e os relâmpagos riscam o horizonte.",
                _ => null,
            };
            if (say != null) Hud.Toast(say);
        }
    }

    private void ApplyWeather()
    {
        var w = WeatherNow;
        Wind.Strength = Mathf.Max(0, w.Wind);
        Sky.WeatherDim = w.Dim;
        WeatherView.Now = w;
        WeatherView.Darkness = Sky.Darkness;
        // the animals: heavy rain hides the steps from the rabbit and keeps it longer in its burrow; soft mud takes deeper
        // prints and the rain washes the old ones; the ambient birds keep away before and during a storm (the boar is untouched)
        var f = WeatherData.Fauna;
        float heavy = Mathf.Clamp((w.Rain - 0.5f) / 0.35f, 0, 1);
        FaunaWeather.RabbitHearing = Mathf.Lerp(1, f.RabbitHearing, heavy);
        FaunaWeather.RabbitBurrow = Mathf.Lerp(1, f.RabbitBurrow, heavy);
        FaunaWeather.DeepTracks = w.Rain >= f.DeepTracksFrom;
        FaunaWeather.TrackFade = Mathf.Lerp(1, f.OldTracksFade, Mathf.Clamp(w.Rain, 0, 1));
        Flocks.Sheltering = w.Kind == WeatherKind.Storm || w.StormIn <= f.BirdsLeaveBefore;
        // the sound bed: the wind's noise rises with the wind and the rain (the rain's hiss rides on it); the birds go quiet in
        // the rain and before a storm. Only after the waking (the awakening keeps its own silence)
        if (Player.Lying <= 0 && !Player.InputLocked)
            Sfx?.Ambient(Mathf.Clamp(0.35f * (0.6f + 0.4f * w.Wind) + 0.3f * w.Rain, 0, 1), Flocks.Sheltering ? 0 : 0.5f * (1 - Mathf.Clamp(w.Rain * 1.5f, 0, 1)));
    }

    /// <summary>Jumps the weather clock to the next stretch of a weather (checks and the test map). False when none comes within 10 h.</summary>
    public bool JumpToWeather(WeatherKind kind)
    {
        float t = Weather.FirstOf(kind, WeatherTime);
        if (t < 0) return false;
        WeatherTime = t + WeatherData.TransitionSeconds + 1;
        WeatherNow = Weather.At(WeatherTime);
        ApplyWeather();
        return true;
    }

    /// <inheritdoc />
    public override void _ExitTree()
    {
        // leaving the Planície: the animals elsewhere (the Vale, the checks) hear and hide as in fair weather; the wind is calm
        GroupCache.Clear();
        FaunaSleep.WakeAll();
        FaunaWeather.Reset();
        Wind.Strength = 1;
        VegetationTouch.Clear();
        base._ExitTree();
    }

    private void SnapshotWeather(SaveData d) { d.WeatherTime = WeatherTime; d.Wetness = WeatherView?.Wetness ?? 0; }
}
