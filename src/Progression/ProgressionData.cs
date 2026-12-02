using System.Collections.Generic;
using System.Text.Json;
using SpiritOfMurin.Plains;

namespace SpiritOfMurin.Progression;

/// <summary>XP rewards by action.</summary>
public sealed class XpRewards
{
    /// <summary>XP per creature level for a hunt, by creature kind (rabbit, boar).</summary>
    public Dictionary<string, int> HuntPerLevel { get; set; } = new() { ["rabbit"] = 6, ["boar"] = 9 };
    /// <summary>XP for the first craft of each recipe.</summary>
    public int FirstCraft { get; set; } = 5;
    /// <summary>XP for the first examination of a trail.</summary>
    public int TrailExamined { get; set; } = 3;
    /// <summary>XP for each new plant harvested.</summary>
    public int HerbHarvested { get; set; } = 1;
    /// <summary>XP for each piece of meat cooked.</summary>
    public int MeatCooked { get; set; } = 2;
    /// <summary>
    /// T20 (decision of 2026-12-02: only at the milestones): XP for reaching each grade of a proficiency, by grade (index 0
    /// unused, 1 Iniciante, 2 Adepto, 3 Mestre). It goes through the normal XP, so the realm's limit (T13) keeps it in reserve.
    /// </summary>
    public int[] SkillMilestone { get; set; } = { 0, 10, 25, 50 };
}

/// <summary>Level-1 values of the character.</summary>
public sealed class BaseStats
{
    /// <summary>Maximum vigor.</summary>
    public float MaxVigor { get; set; } = 50;
    /// <summary>Vigor regained per second.</summary>
    public float VigorRegen { get; set; } = 14;
    /// <summary>Seconds after spending vigor before it regenerates.</summary>
    public float VigorRegenDelay { get; set; } = 0.6f;
    /// <summary>Vigor a step costs.</summary>
    public float StepVigorCost { get; set; } = 12;
    /// <summary>Vigor a cut costs.</summary>
    public float CutVigorCost { get; set; } = 3;
    /// <summary>Maximum Ki.</summary>
    public float MaxKi { get; set; } = 100;
    /// <summary>Ki regained per second (meditating fills it).</summary>
    public float KiRegen { get; set; } = 0.5f;
    /// <summary>Ki spent to preserve a material while skinning.</summary>
    public float KiPreserveCost { get; set; } = 15;
    /// <summary>Base chance of a secondary material.</summary>
    public float SecondaryChance { get; set; } = 0.10f;
    /// <summary>Base potency multiplier of medicinal preparations.</summary>
    public float MedicinePotency { get; set; } = 1.0f;
    /// <summary>Base chance that one of the character's hits is critical (0-1).</summary>
    public float CritChance { get; set; } = 0.05f;
    /// <summary>Damage multiplier of a critical hit.</summary>
    public float CritMultiplier { get; set; } = 1.5f;
}

/// <summary>Effect of each attribute point.</summary>
public sealed class PerPoint
{
    /// <summary>FOR: melee damage per point (fraction; the Ki shots are not affected).</summary>
    public float ForMeleeDamage { get; set; } = 0.06f;
    /// <summary>VIT: maximum Vida per point.</summary>
    public float VitMaxHealth { get; set; } = 2;
    /// <summary>INT: medicinal potency per point.</summary>
    public float IntMedicinePotency { get; set; } = 0.12f;
    /// <summary>CON: maximum vigor per point.</summary>
    public float ConMaxVigor { get; set; } = 10;
    /// <summary>CON: vigor regeneration per point (fraction).</summary>
    public float ConVigorRegen { get; set; } = 0.10f;
    /// <summary>CON: less damage taken per point (fraction).</summary>
    public float ConDamageReduction { get; set; } = 0.03f;
    /// <summary>CON: the most damage CON can take away (fraction).</summary>
    public float ConReductionCap { get; set; } = 0.45f;
    /// <summary>AGI: walking speed per point (fraction).</summary>
    public float AgiMoveSpeed { get; set; } = 0.04f;
    /// <summary>AGI: step distance per point (fraction).</summary>
    public float AgiStepDistance { get; set; } = 0.05f;
    /// <summary>AGI: shorter cut and step recovery per point (fraction).</summary>
    public float AgiRecovery { get; set; } = 0.05f;
    /// <summary>AGI: cap of each AGI bonus.</summary>
    public float AgiCap { get; set; } = 0.40f;
    /// <summary>SOR: secondary material chance per point.</summary>
    public float SorSecondaryChance { get; set; } = 0.05f;
    /// <summary>SOR: critical chance per point.</summary>
    public float SorCritChance { get; set; } = 0.01f;
    /// <summary>The highest critical chance (base + SOR).</summary>
    public float CritCap { get; set; } = 0.40f;
    /// <summary>KI: maximum Ki per point.</summary>
    public float KiMaxKi { get; set; } = 15;
}

/// <summary>
/// A proficiency (T20): its name, whether the sheet shows it, the text of each grade's benefit and the yield it adds when
/// it is the craft of an element (Lenhador, Minerador). The level comes from <see cref="SkillCurve"/>.
/// </summary>
public sealed class SkillDef
{
    /// <summary>Name shown to the player.</summary>
    public string Name { get; set; } = "";
    /// <summary>
    /// The practice of the old grades 1, 2 and 3 (before T20). Only read to convert an old journey: the grade it had
    /// becomes the level of that milestone.
    /// </summary>
    public int[] Thresholds { get; set; } = { 1, 4, 9 };
    /// <summary>How it grows, one line (the sheet shows it before the first gain).</summary>
    public string How { get; set; } = "";
    /// <summary>True keeps the skill out of the sheet (Alquimista, until the potions exist).</summary>
    public bool Hidden { get; set; }
    /// <summary>What each grade (0 Bruto … 3 Mestre) gives, one line each, shown in the sheet and when a grade is reached.</summary>
    public string[] Benefits { get; set; } = System.Array.Empty<string>();
    /// <summary>Lenhador / Minerador: units of the element's main material (its last drop: the log, the ore) added, by grade (0-3).</summary>
    public int[] ExtraYield { get; set; } = System.Array.Empty<int>();
    /// <summary>Lenhador / Minerador: chance added to each bonus material of the element, by grade (0-3).</summary>
    public float[] BonusChance { get; set; } = System.Array.Empty<float>();

    /// <summary>A per-grade value of an array (0 when the array is shorter).</summary>
    public static T ByGrade<T>(T[] a, int grade) where T : struct => a.Length == 0 ? default : a[System.Math.Clamp(grade, 0, a.Length - 1)];
}

/// <summary>
/// T20: the proficiencies' level curve. Practice from level L to L+1 = round(<see cref="Base"/> × <see cref="Growth"/>^(L−1));
/// the grades are milestones at <see cref="GradeLevels"/> (Iniciante, Adepto, Mestre).
/// </summary>
public sealed class SkillCurve
{
    /// <summary>Practice from level 1 to 2.</summary>
    public float Base { get; set; } = 10;
    /// <summary>Growth per level.</summary>
    public float Growth { get; set; } = 1.07f;
    /// <summary>The highest level.</summary>
    public int MaxLevel { get; set; } = 50;
    /// <summary>The levels of the grades Iniciante, Adepto and Mestre.</summary>
    public int[] GradeLevels { get; set; } = { 10, 25, 40 };
}

/// <summary>T20: how much practice each kind of work gives (<c>plains_progression.json</c> → <c>skill_practice</c>).</summary>
public sealed class SkillPractice
{
    /// <summary>The proficiency of each element family ("arvore" → "lenhador", "rocha" → "minerador").</summary>
    public Dictionary<string, string> ByFamily { get; set; } = new() { ["arvore"] = "lenhador", ["bambu"] = "lenhador", ["rocha"] = "minerador" };
    /// <summary>Practice per unit of work a strike really removed (limited to what was left).</summary>
    public float PerWork { get; set; } = 1;
    /// <summary>Practice for finishing an element (the tree falls, the vein runs out).</summary>
    public float FinishBonus { get; set; } = 4;
    /// <summary>Practice once per new identity (species of tree, ore, animal kind, plant, recipe).</summary>
    public float VarietyBonus { get; set; } = 10;
    /// <summary>Practice of the old skills for each new thing (a carcass part, a plant, a trail).</summary>
    public float PerKey { get; set; } = 10;
    /// <summary>Preparo de Caça: practice per piece cooked at the fire.</summary>
    public float CookPerPiece { get; set; } = 3;
    /// <summary>Fabricação: practice per input unit consumed.</summary>
    public float CraftPerInput { get; set; } = 1;
    /// <summary>Fabricação: practice per piece finished.</summary>
    public float CraftPerPiece { get; set; } = 2;
}

/// <summary>A creature's level range and what each level above the minimum changes.</summary>
public sealed class CreatureDef
{
    /// <summary>Name shown when focused.</summary>
    public string Name { get; set; } = "";
    /// <summary>One-word temper shown when focused.</summary>
    public string Temper { get; set; } = "";
    /// <summary>Lowest level.</summary>
    public int MinLevel { get; set; } = 1;
    /// <summary>Highest level.</summary>
    public int MaxLevel { get; set; } = 1;
    /// <summary>Hearing radius per level above the minimum (fraction).</summary>
    public float HearingPerLevel { get; set; }
    /// <summary>Running / charging speed per level above the minimum (fraction).</summary>
    public float SpeedPerLevel { get; set; }
    /// <summary>Health (hits) per level above the minimum.</summary>
    public int HealthPerLevel { get; set; }
    /// <summary>Contact damage per level above the minimum (rounded down).</summary>
    public float DamagePerLevel { get; set; }
}

/// <summary>Spiritual extraction: which part of which creature turns into what with Ki at grade 3.</summary>
public sealed class SpiritualDef
{
    /// <summary>Carcass part ("presas").</summary>
    public string Part { get; set; } = "";
    /// <summary>Item obtained.</summary>
    public string Item { get; set; } = "";
}

/// <summary>All progression numbers, from <c>res://assets/data/plains/plains_progression.json</c> (snake_case keys).</summary>
public sealed class ProgressionData
{
    /// <summary>Default data path.</summary>
    public const string DefaultPath = "res://assets/data/plains/plains_progression.json";

    /// <summary>XP from level 1 to 2.</summary>
    public float XpBase { get; set; } = 20;
    /// <summary>Growth of the XP needed per level.</summary>
    public float XpGrowth { get; set; } = 1.5f;
    /// <summary>Attribute points per level gained.</summary>
    public int PointsPerLevel { get; set; } = 2;
    /// <summary>XP rewards.</summary>
    public XpRewards Xp { get; set; } = new();
    /// <summary>XP multiplier per level of difference (creature − character).</summary>
    public float LevelDiffStep { get; set; } = 0.15f;
    /// <summary>Lowest hunt XP multiplier.</summary>
    public float LevelDiffMin { get; set; } = 0.4f;
    /// <summary>Highest hunt XP multiplier.</summary>
    public float LevelDiffMax { get; set; } = 1.6f;
    /// <summary>Level-1 values.</summary>
    public BaseStats Base { get; set; } = new();
    /// <summary>Effect of each point.</summary>
    public PerPoint PerPoint { get; set; } = new();
    /// <summary>Proficiencies by id (esfolar, preparo, erboristeria, rastreamento, lenhador, minerador, fabricacao, alquimia).</summary>
    public Dictionary<string, SkillDef> Skills { get; set; } = new();
    /// <summary>T20: the proficiencies' level curve.</summary>
    public SkillCurve SkillCurve { get; set; } = new();
    /// <summary>T20: the practice each kind of work gives.</summary>
    public SkillPractice SkillPractice { get; set; } = new();
    /// <summary>Names of grades 0-3.</summary>
    public string[] GradeNames { get; set; } = { "Bruto", "Iniciante", "Adepto", "Mestre" };
    /// <summary>Hide item by creature kind and Esfolar grade (0-3).</summary>
    public Dictionary<string, string[]> Hides { get; set; } = new();
    /// <summary>Spiritual extraction by creature kind.</summary>
    public Dictionary<string, SpiritualDef> Spiritual { get; set; } = new();
    /// <summary>Preparo de Caça grade from which a carcass gives a second piece of meat.</summary>
    public int MeatExtraGrade { get; set; } = 2;
    /// <summary>Extra vigor of cooked meat per Preparo de Caça grade of the cook (fraction).</summary>
    public float CookedVigorBonusPerGrade { get; set; } = 0.25f;
    /// <summary>Herb item by Erboristeria grade (0-3).</summary>
    public string[] HerbQuality { get; set; } = { "grama_sangue_q0", "grama_sangue_q1", "grama_sangue_q2", "grama_sangue_q3" };
    /// <summary>Creature definitions by kind (rabbit, boar).</summary>
    public Dictionary<string, CreatureDef> Creatures { get; set; } = new();
    /// <summary>Secondary material by source (rabbit, boar: item id; herb, flint: "extra" = one more of the same).</summary>
    public Dictionary<string, string> Secondary { get; set; } = new();
    /// <summary>T08f (decision of 2026-11-30): bones from the bigger carcasses, with the meat, from a Preparo de Caça grade.</summary>
    public BoneRule Bones { get; set; } = new();
    /// <summary>Pedido 2026-12-02: Vida and Ki come back while low, paying Vigor; Vigor regen slower (<see cref="RecoveryData"/>).</summary>
    public RecoveryData Recovery { get; set; } = new();

    /// <summary>Parses the data from JSON text.</summary>
    public static ProgressionData Parse(string json) => JsonSerializer.Deserialize<ProgressionData>(json, PlainsGenSettings.Json) ?? new ProgressionData();

    /// <summary>Loads the data from a Godot path.</summary>
    public static ProgressionData Load(string path = DefaultPath) => Parse(Godot.FileAccess.GetFileAsString(path));

    /// <summary>The skill definition, or a default named after the id.</summary>
    public SkillDef Skill(string id) => Skills.TryGetValue(id, out var s) ? s : new SkillDef { Name = id };

    /// <summary>Name of a grade (0-3).</summary>
    public string GradeName(int g) => GradeNames[System.Math.Clamp(g, 0, GradeNames.Length - 1)];

    /// <summary>T20: what a grade (0-3) of a skill gives, from the data ("" when not written).</summary>
    public string SkillBenefit(string id, int grade)
    {
        var b = Skill(id).Benefits;
        return b.Length == 0 ? "" : b[System.Math.Clamp(grade, 0, b.Length - 1)];
    }

    /// <summary>T20: the proficiency trained by working an element of <paramref name="family"/>, or null.</summary>
    public string? SkillOfFamily(string family) => SkillPractice.ByFamily.TryGetValue(family, out var s) && s.Length > 0 ? s : null;
}


/// <summary>T08f: the bones of the Preparo de Caça (<c>plains_progression.json</c> → <c>bones</c>).</summary>
public sealed class BoneRule
{
    /// <summary>The Preparo de Caça grade from which the bones come off whole.</summary>
    public int MinGrade { get; set; } = 1;
    /// <summary>The item.</summary>
    public string Item { get; set; } = "ossos";
    /// <summary>How many.</summary>
    public int Count { get; set; } = 1;
    /// <summary>The carcass kinds that give bones.</summary>
    public List<string> Kinds { get; set; } = new();
}
