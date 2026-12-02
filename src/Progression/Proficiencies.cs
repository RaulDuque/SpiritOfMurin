using System;
using System.Collections.Generic;
using System.Linq;

namespace SpiritOfMurin.Progression;

/// <summary>
/// T20: the proficiencies (ofícios), each with a level from 1 to <see cref="SkillCurve.MaxLevel"/> and the grades
/// Bruto, Iniciante, Adepto and Mestre as milestones at <see cref="SkillCurve.GradeLevels"/>. Practice is a number with
/// fractions (a strike of the axe gives the work it removed), so a bar moves a little at each strike.
/// <list type="bullet">
/// <item>A <b>key</b> (a carcass part, a plant, a trail) counts once: reopening a carcass or re-examining a track gives nothing.</item>
/// <item>A <b>variety</b> identity (a species of tree, an ore, an animal kind, a recipe) gives the variety bonus once.</item>
/// <item>Zero practice never counts (a strike that did no work).</item>
/// </list>
/// <see cref="Grade"/> keeps the 0-3 of before, so every benefit that reads a grade works unchanged.
/// <b>Where to change it:</b> <c>plains_progression.json</c> → <c>skill_curve</c>, <c>skill_practice</c>, <c>skills</c>.
/// </summary>
public sealed class Proficiencies
{
    /// <summary>Every skill id, in sheet order (hidden ones are left out of the sheet, <see cref="Shown"/>).</summary>
    public static readonly string[] SkillIds = { "esfolar", "preparo", "erboristeria", "rastreamento", "lenhador", "minerador", "fabricacao", "alquimia" };

    /// <summary>What one gain did: how much, and the level and grade before and after.</summary>
    public readonly record struct Gain(bool Counted, float Amount, int LevelBefore, int LevelAfter, int GradeBefore, int GradeAfter, bool Discovery)
    {
        /// <summary>True when a level went up.</summary>
        public bool LevelUp => LevelAfter > LevelBefore;
        /// <summary>True when a grade (a milestone) was reached.</summary>
        public bool GradeUp => GradeAfter > GradeBefore;
    }

    /// <summary>The saved form (T20; <c>SaveData.SkillPractice</c> and the fields beside it).</summary>
    public sealed record Saved(Dictionary<string, float> Practice, List<string> Keys, List<string> Variety, Dictionary<string, string> Last);

    private readonly ProgressionData _d;
    private readonly Dictionary<string, float> _practice = new();
    private readonly HashSet<string> _keys = new();
    private readonly HashSet<string> _variety = new();
    private readonly Dictionary<string, string> _last = new();

    /// <summary>Creates all skills at level 1 (Bruto).</summary>
    public Proficiencies(ProgressionData data) { _d = data; foreach (var s in SkillIds) _practice[s] = 0; }

    private SkillCurve Curve => _d.SkillCurve;

    /// <summary>The skills the sheet shows (not hidden in the data).</summary>
    public IEnumerable<string> Shown => SkillIds.Where(s => !_d.Skill(s).Hidden);

    /// <summary>Practice gathered in a skill, from level 1.</summary>
    public float Practice(string skill) => _practice.TryGetValue(skill, out float p) ? p : 0;

    /// <summary>Practice to go from level <paramref name="level"/> to the next one.</summary>
    public int Need(int level) => (int)Math.Round(Curve.Base * Math.Pow(Curve.Growth, Math.Max(0, level - 1)), MidpointRounding.AwayFromZero);

    /// <summary>Practice from level 1 to <paramref name="level"/>.</summary>
    public float TotalTo(int level)
    {
        float t = 0;
        for (int l = 1; l < Math.Min(level, Curve.MaxLevel + 1); l++) t += Need(l);
        return t;
    }

    /// <summary>The level a practice total gives.</summary>
    public int LevelFor(float practice)
    {
        int level = 1; float acc = 0;
        while (level < Curve.MaxLevel)
        {
            int n = Need(level);
            if (practice + 0.0001f < acc + n) break;
            acc += n; level++;
        }
        return level;
    }

    /// <summary>The current level of a skill (1 to the maximum).</summary>
    public int Level(string skill) => LevelFor(Practice(skill));

    /// <summary>The grade (0 Bruto, 1 Iniciante, 2 Adepto, 3 Mestre) a level is in.</summary>
    public int GradeOfLevel(int level)
    {
        int g = 0;
        foreach (int l in Curve.GradeLevels) if (level >= l) g++;
        return Math.Min(g, 3);
    }

    /// <summary>Current grade (0-3) of a skill: every benefit reads this.</summary>
    public int Grade(string skill) => GradeOfLevel(Level(skill));

    /// <summary>The level of the next grade, or null at Mestre.</summary>
    public int? NextGradeLevel(string skill)
    {
        int g = Grade(skill);
        return g < Curve.GradeLevels.Length && g < 3 ? Curve.GradeLevels[g] : null;
    }

    /// <summary>Practice still missing for the next grade (0 at Mestre).</summary>
    public float MissingToNextGrade(string skill) => NextGradeLevel(skill) is { } l ? Math.Max(0, TotalTo(l) - Practice(skill)) : 0;

    /// <summary>The bar of the current level: practice inside it, practice it needs, and whether this is the top level.</summary>
    public (float Have, int Need, bool Max) Bar(string skill)
    {
        int level = Level(skill);
        if (level >= Curve.MaxLevel) return (0, 0, true);
        return (Math.Max(0, Practice(skill) - TotalTo(level)), Need(level), false);
    }

    /// <summary>The text of the last gain of a skill ("" before the first).</summary>
    public string LastGain(string skill) => _last.TryGetValue(skill, out var t) ? t : "";

    /// <summary>Keeps the text of the last gain (written by the game, which knows the words).</summary>
    public void SetLastGain(string skill, string text) => _last[skill] = text;

    /// <summary>True when that key already gave practice in that skill.</summary>
    public bool HasPracticed(string skill, string key) => _keys.Contains(skill + ":" + key);

    /// <summary>True when that variety identity already gave its bonus in that skill.</summary>
    public bool HasDiscovered(string skill, string variety) => _variety.Contains(skill + ":" + variety);

    /// <summary>
    /// Adds <paramref name="amount"/> of practice. A <paramref name="key"/> counts once (null = no key: the work itself is
    /// the measure); a new <paramref name="variety"/> adds the variety bonus once. Nothing counts when the total is 0.
    /// The total never passes the top level.
    /// </summary>
    public Gain Add(string skill, float amount, string? key = null, string? variety = null)
    {
        if (key != null && _keys.Contains(skill + ":" + key)) return default;
        float bonus = 0;
        bool discovery = variety != null && _d.SkillPractice.VarietyBonus > 0 && !_variety.Contains(skill + ":" + variety);
        if (discovery) bonus = _d.SkillPractice.VarietyBonus;
        float total = Math.Max(0, amount) + bonus;
        if (total <= 0) return default;
        if (key != null) _keys.Add(skill + ":" + key);
        if (discovery) _variety.Add(skill + ":" + variety);
        int lb = Level(skill), gb = GradeOfLevel(lb);
        _practice[skill] = Math.Min(Practice(skill) + total, TotalTo(Curve.MaxLevel));
        int la = Level(skill);
        return new Gain(true, total, lb, la, gb, GradeOfLevel(la), discovery);
    }

    /// <summary>
    /// The practice of before T20 for one new <paramref name="key"/> (<see cref="SkillPractice.PerKey"/>). Returns the grade
    /// reached when it went up, 0 when it counted without a new grade, -1 when the key already counted.
    /// </summary>
    public int AddPractice(string skill, string key)
    {
        var g = Add(skill, _d.SkillPractice.PerKey, key);
        return !g.Counted ? -1 : g.GradeUp ? g.GradeAfter : 0;
    }

    /// <summary>Saved form.</summary>
    public Saved Snapshot() => new(new(_practice), new(_keys), new(_variety), new(_last));

    /// <summary>Restores a journey saved after T20.</summary>
    public void Restore(Saved s)
    {
        foreach (var id in SkillIds) _practice[id] = s.Practice.TryGetValue(id, out float v) ? Math.Clamp(v, 0, TotalTo(Curve.MaxLevel)) : 0;
        _keys.Clear(); foreach (var k in s.Keys) _keys.Add(k);
        _variety.Clear(); foreach (var k in s.Variety) _variety.Add(k);
        _last.Clear(); foreach (var (k, v) in s.Last) _last[k] = v;
    }

    /// <summary>
    /// Converts a journey from before T20 (decision of 2026-12-02): the grade it had (from the old thresholds) becomes the
    /// level of that milestone, with the bar at its start, so every benefit stays; a Bruto keeps its old practice × the
    /// practice per key, short of Iniciante. The keys keep counting, so nothing already practised gives again.
    /// </summary>
    public void RestoreLegacy(IDictionary<string, int> oldPractice, IEnumerable<string> keys)
    {
        int first = Curve.GradeLevels.Length > 0 ? Curve.GradeLevels[0] : 2;
        foreach (var id in SkillIds)
        {
            int p = oldPractice.TryGetValue(id, out int v) ? Math.Max(0, v) : 0;
            int g = 0;
            foreach (int t in _d.Skill(id).Thresholds) if (p >= t) g++;
            g = Math.Min(g, Math.Min(3, Curve.GradeLevels.Length));
            _practice[id] = g > 0 ? TotalTo(Curve.GradeLevels[g - 1]) : Math.Min(p * _d.SkillPractice.PerKey, Math.Max(0, TotalTo(first) - 1));
        }
        _keys.Clear(); foreach (var k in keys) _keys.Add(k);
        _variety.Clear(); _last.Clear();
    }
}
