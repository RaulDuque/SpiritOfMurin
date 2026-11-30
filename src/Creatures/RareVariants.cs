using System.Collections.Generic;
using System.Text.Json;
using SpiritOfMurin.Plains;

namespace SpiritOfMurin.Creatures;

/// <summary>The Coelho Lunar's numbers (T08i), from <c>assets/data/plains/plains_coelho.json</c> (each key explained in its <c>_doc</c>).</summary>
public sealed class LunarRabbitSettings
{
    /// <summary>Default data path.</summary>
    public const string DefaultPath = "res://assets/data/plains/plains_coelho.json";
#pragma warning disable CS1591 // explained in the JSON's _doc
    public float Chance { get; set; } = 0.02f;
    public float HearMult { get; set; } = 1.5f;
    public float AlertMult { get; set; } = 0.6f;
    public float DashMult { get; set; } = 1.3f;
    public float DuskFrom { get; set; } = 17;
    public float DawnTo { get; set; } = 6;
    public float NightDashMult { get; set; } = 1.15f;
    public float GlowDay { get; set; } = 0.12f;
    public float GlowNight { get; set; } = 0.45f;
    public int Health { get; set; } = 1;
    public float DiscoverRadius { get; set; } = 80;
    public int DiscoverXp { get; set; } = 12;
#pragma warning restore CS1591

    /// <summary>Loads the data (defaults when the file is missing).</summary>
    public static LunarRabbitSettings Load(string path = DefaultPath) => Godot.FileAccess.FileExists(path) ? JsonSerializer.Deserialize<LunarRabbitSettings>(Godot.FileAccess.GetFileAsString(path), PlainsGenSettings.Json) ?? new() : new();
    private static LunarRabbitSettings? _current;
    /// <summary>The loaded data.</summary>
    public static LunarRabbitSettings Current => _current ??= Load();
    /// <summary>Reads the file again.</summary>
    public static LunarRabbitSettings Reload() => _current = Load();

    /// <summary>True at dusk and night (it runs faster and glows more).</summary>
    public bool Night(float hour) => hour >= 0 && (hour >= DuskFrom || hour < DawnTo);

    /// <summary>A tuning for the Coelho Lunar: a copy of the common one, warier and faster.</summary>
    public RabbitTuning Apply(RabbitTuning t)
    {
        var x = (RabbitTuning)t.Duplicate();
        x.HearWalk *= HearMult; x.HearSneak *= HearMult; x.HearStill *= HearMult; x.HearLoud *= HearMult;
        x.AlertTime *= AlertMult; x.DashSpeed *= DashMult; x.Health = Health;
        return x;
    }

    /// <summary>The draw: one per burrow (its id) with the seed.</summary>
    public static bool IsLunar(int seed, string id) => FaunaRoll.Roll01(seed, id, 91) < Current.Chance;
}

/// <summary>The Javali Casca-de-Ferro's numbers (T08i), from <c>assets/data/plains/plains_javali.json</c>.</summary>
public sealed class IronBoarSettings
{
    /// <summary>Default data path.</summary>
    public const string DefaultPath = "res://assets/data/plains/plains_javali.json";
#pragma warning disable CS1591
    public float Chance { get; set; } = 0.02f;
    public float Scale { get; set; } = 1.15f;
    public float FrontArcDegrees { get; set; } = 110;
    public float HealthMult { get; set; } = 1.6f;
    public float ChargeSpeedMult { get; set; } = 1.1f;
    public int ContactDamageBonus { get; set; } = 1;
    public bool LaminaThrough { get; set; } = true;
#pragma warning restore CS1591

    /// <summary>Loads the data (defaults when the file is missing).</summary>
    public static IronBoarSettings Load(string path = DefaultPath) => Godot.FileAccess.FileExists(path) ? JsonSerializer.Deserialize<IronBoarSettings>(Godot.FileAccess.GetFileAsString(path), PlainsGenSettings.Json) ?? new() : new();
    private static IronBoarSettings? _current;
    /// <summary>The loaded data.</summary>
    public static IronBoarSettings Current => _current ??= Load();
    /// <summary>Reads the file again.</summary>
    public static IronBoarSettings Reload() => _current = Load();

    /// <summary>A tuning for the Casca-de-Ferro: a copy, tougher, faster, heavier.</summary>
    public BoarTuning Apply(BoarTuning t)
    {
        var x = (BoarTuning)t.Duplicate();
        x.Health = Godot.Mathf.CeilToInt(x.Health * HealthMult); x.ChargeSpeed *= ChargeSpeedMult; x.ContactDamage += ContactDamageBonus;
        return x;
    }

    /// <summary>The draw: one per boar (its id) with the seed.</summary>
    public static bool IsIron(int seed, string id) => FaunaRoll.Roll01(seed, id, 92) < Current.Chance;
}

/// <summary>
/// The Rastreamento grade 3 sense (T08i), from <c>plains_fauna.json</c> → <c>qi_sense</c>: a faint pulse of Ki round the
/// swordsman when a rare animal is alive nearby, brighter toward where it is.
/// </summary>
public sealed class QiSenseSettings
{
#pragma warning disable CS1591 // explained in plains_fauna.json's _doc
    public bool Enabled { get; set; } = true;
    public int MinGrade { get; set; } = 3;
    public float Radius { get; set; } = 640;
    public float IntervalSeconds { get; set; } = 7;
    public float PulseSeconds { get; set; } = 1.4f;
    public float PulseRadius { get; set; } = 46;
    public float ArcDegrees { get; set; } = 50;
    public float DirectionJitterDegrees { get; set; } = 20;
    public bool Announce { get; set; } = true;
    public string Color { get; set; } = "#8ff7e4";
    public List<string> Rares { get; set; } = new();
#pragma warning restore CS1591
}
