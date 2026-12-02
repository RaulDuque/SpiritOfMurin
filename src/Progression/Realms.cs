using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using SpiritOfMurin.Plains;

namespace SpiritOfMurin.Progression;

/// <summary>One cultivation realm (T13): id, name, level ceiling and the paid-recovery multiplier.</summary>
public sealed class RealmDef
{
    /// <summary>Stable id (saved; never changes).</summary>
    public string Id { get; set; } = "";
    /// <summary>Name shown.</summary>
    public string Name { get; set; } = "";
    /// <summary>Highest body level in this realm (0 = no ceiling yet).</summary>
    public int Cap { get; set; }
    /// <summary>Multiplies the Vida and Ki per second of the recovery paid with Vigor (the Vigor per point stays).</summary>
    public float RecoveryMult { get; set; } = 1;
    /// <summary>One line for the sheet.</summary>
    public string Summary { get; set; } = "";
}

/// <summary>The breakthrough out of one realm: the mission and the reward in the hands.</summary>
public sealed class BreakthroughDef
{
    /// <summary>The realm it leaves.</summary>
    public string From { get; set; } = "";
    /// <summary>The mission's id.</summary>
    public string Mission { get; set; } = "";
    /// <summary>The technique that comes back full.</summary>
    public string RewardTechnique { get; set; } = "";
    /// <summary>Techniques that follow it when already discovered.</summary>
    public List<string> RewardAlso { get; set; } = new();
}

/// <summary>One understanding of the mission.</summary>
public sealed class UnderstandingDef
{
    /// <summary>Name shown.</summary>
    public string Name { get; set; } = "";
    /// <summary>Seconds standing still to understand (0 = not a stillness one).</summary>
    public float StillSeconds { get; set; }
    /// <summary>Water: px to the lake's water.</summary>
    public float WaterReach { get; set; } = 26;
    /// <summary>Wind: the weather's least wind strength.</summary>
    public float WindMin { get; set; } = 2;
}

/// <summary>The first mission ("tres_compreensoes").</summary>
public sealed class RealmMissionDef
{
    /// <summary>Where the inscription stone stands from the mat, px.</summary>
    public float[] InscriptionOffset { get; set; } = { -34, -6 };
    /// <summary>The understandings by id ("agua", "vento", "eco").</summary>
    public Dictionary<string, UnderstandingDef> Understandings { get; set; } = new();
}

/// <summary>The realms' data (<c>assets/data/reinos/reinos.json</c>; each key explained in its <c>_doc</c>).</summary>
public sealed class RealmData
{
    /// <summary>Default data path.</summary>
    public const string DefaultPath = "res://assets/data/reinos/reinos.json";
    /// <summary>The realms in order.</summary>
    public List<RealmDef> Realms { get; set; } = new();
    /// <summary>Levels' worth of XP kept at the ceiling.</summary>
    public float StoredXpLevels { get; set; } = 1;
    /// <summary>The breakthroughs.</summary>
    public List<BreakthroughDef> Breakthrough { get; set; } = new();
    /// <summary>The first mission.</summary>
    public RealmMissionDef Mission { get; set; } = new();
    /// <summary>The texts by key.</summary>
    public Dictionary<string, string> Texts { get; set; } = new();

    /// <summary>Parses the JSON (snake_case keys).</summary>
    public static RealmData Parse(string json)
    {
        var d = JsonSerializer.Deserialize<RealmData>(json, PlainsGenSettings.Json) ?? new RealmData();
        if (d.Realms.Count == 0) d.Realms.Add(new RealmDef { Id = "reuniao_ki", Name = "Reunião de Ki", Cap = 10 });
        return d;
    }

    /// <summary>Loads the file (or the built-in first realm when it is missing).</summary>
    public static RealmData Load(string path = DefaultPath) => Godot.FileAccess.FileExists(path) ? Parse(Godot.FileAccess.GetFileAsString(path)) : Parse("{}");

    /// <summary>The realm at an index (clamped).</summary>
    public RealmDef At(int index) => Realms[Math.Clamp(index, 0, Realms.Count - 1)];

    /// <summary>The index of a realm id (0 when unknown: journeys from before T13 start in the first realm).</summary>
    public int IndexOf(string? id) { int i = Realms.FindIndex(r => r.Id == id); return i < 0 ? 0 : i; }

    /// <summary>The breakthrough out of a realm, or null.</summary>
    public BreakthroughDef? BreakthroughFrom(string id) => Breakthrough.FirstOrDefault(b => b.From == id);

    /// <summary>A text with {realm}/{cap}/{next}/{missing} filled.</summary>
    public string Text(string key, string realm = "", int cap = 0, string next = "", string missing = "") =>
        (Texts.TryGetValue(key, out var t) ? t : key).Replace("{realm}", realm).Replace("{cap}", cap.ToString()).Replace("{next}", next).Replace("{missing}", missing);
}

/// <summary>
/// The realm the journey is in (T13), kept apart from the body's level, the crafts' proficiencies and the creatures'
/// levels. Pure state; saved by <c>SaveData</c>.
/// </summary>
public sealed class RealmProgress
{
    /// <summary>Index of the realm in <see cref="RealmData.Realms"/>.</summary>
    public int Index { get; set; }
    /// <summary>True once the "limit reached" notice was shown (once per journey).</summary>
    public bool CapNoticeShown { get; set; }
    /// <summary>A journey that was already above the ceiling before T13 keeps its level: the ceiling counts from it.</summary>
    public int LegacyCap { get; set; }
    /// <summary>True once the inscription was read at the ceiling.</summary>
    public bool InscriptionRead { get; set; }
    /// <summary>The understandings gathered ("agua", "vento", "eco").</summary>
    public HashSet<string> Understood { get; } = new();
    /// <summary>The breakthroughs done (the realm ids left): each reward is given once.</summary>
    public HashSet<string> BrokeFrom { get; } = new();

    /// <summary>The ceiling in force for a realm: its cap, or the legacy level when higher; 0 = none.</summary>
    public int EffectiveCap(RealmDef r) => r.Cap <= 0 ? 0 : Math.Max(r.Cap, LegacyCap);

    /// <summary>
    /// Migrates a journey from before T13: it starts in the first realm and, when its level is already above the first
    /// ceiling, that level becomes the ceiling (nothing is lost; the next level waits for the breakthrough).
    /// </summary>
    public static RealmProgress FromLegacy(int level, RealmData d)
    {
        var p = new RealmProgress();
        int cap = d.At(0).Cap;
        if (cap > 0 && level > cap) p.LegacyCap = level;
        return p;
    }

    /// <summary>The understandings still missing, in the data's order.</summary>
    public IEnumerable<string> Missing(RealmData d) => d.Mission.Understandings.Keys.Where(k => !Understood.Contains(k));
}
