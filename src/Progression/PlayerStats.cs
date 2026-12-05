using System;
using System.Collections.Generic;
using Godot;

namespace SpiritOfMurin.Progression;

/// <summary>
/// The character's level, XP, unspent points and the seven attributes (FOR, VIT, INT, CON, AGI, SOR, KI),
/// with every derived number. Pure logic (no nodes), fed by <see cref="ProgressionData"/>.
/// </summary>
public sealed class PlayerStats
{
    /// <summary>Attribute ids in sheet order.</summary>
    public static readonly string[] AttributeIds = { "for", "vit", "int", "con", "agi", "sor", "ki" };

    /// <summary>Short and long names of each attribute.</summary>
    public static readonly Dictionary<string, (string Short, string Long)> Names = new()
    {
        ["for"] = ("FOR", "Força"), ["vit"] = ("VIT", "Vitalidade"), ["int"] = ("INT", "Inteligência"), ["con"] = ("CON", "Constituição"),
        ["agi"] = ("AGI", "Agilidade"), ["sor"] = ("SOR", "Sorte"), ["ki"] = ("KI", "Energia espiritual"),
    };

    private readonly ProgressionData _d;
    private readonly int _baseHealth;
    private readonly Dictionary<string, int> _attr = new();

    /// <summary>Current level (starts at 1).</summary>
    public int Level { get; private set; } = 1;
    /// <summary>XP gathered toward the next level.</summary>
    public int Xp { get; private set; }
    /// <summary>Attribute points not yet spent.</summary>
    public int Points { get; private set; }
    /// <summary>Total XP ever gained.</summary>
    public int TotalXp { get; private set; }

    /// <summary>Creates level-1 stats. <paramref name="baseHealth"/> is the Vida of a level-1 character (PlayerTuning.MaxHealth).</summary>
    public PlayerStats(ProgressionData data, int baseHealth)
    {
        _d = data; _baseHealth = baseHealth;
        foreach (var a in AttributeIds) _attr[a] = 0;
    }

    /// <summary>Points invested in an attribute (the sheet's number; the pieces' bonus is <see cref="PieceBonus"/>).</summary>
    public int Get(string attr) => _attr.TryGetValue(attr, out int v) ? v : 0;

    /// <summary>
    /// T18c: what the active pieces add to an attribute, already capped (<c>Items.EquipBonus</c>); null = no pieces. Never
    /// saved: the game hands the sum of what is in the hand and worn, so taking a piece off takes its bonus at once.
    /// </summary>
    public System.Func<string, int>? Pieces { get; set; }

    /// <summary>T18c: the pieces' bonus on an attribute (0 without pieces).</summary>
    public int PieceBonus(string attr) => Pieces?.Invoke(attr) ?? 0;

    /// <summary>T18c: invested points + the pieces' bonus: what every derived number reads.</summary>
    public int Total(string attr) => Get(attr) + PieceBonus(attr);

    /// <summary>T18c: the same stats without the pieces (what the level gives: a raised maximum from it may fill the bar; one from a piece never does).</summary>
    public PlayerStats WithoutPieces() { var c = Clone(); c.Pieces = null; return c; }

    /// <summary>XP needed to go from <paramref name="level"/> to the next.</summary>
    public int XpToNext(int level) => Mathf.RoundToInt(_d.XpBase * Mathf.Pow(_d.XpGrowth, level - 1));

    /// <summary>XP still missing for the next level.</summary>
    public int XpMissing => XpToNext(Level) - Xp;

    /// <summary>
    /// T13: the realm's level ceiling (0 = none). At the ceiling the XP stops turning into levels: what comes in is
    /// kept in <see cref="Xp"/> up to <see cref="StoredXpMax"/> (the XP of one more level) and the rest is lost
    /// (<see cref="XpLost"/>). Raising the ceiling (the breakthrough) lets the kept XP in at once.
    /// </summary>
    public int LevelCap { get; private set; }

    /// <summary>T13: XP that arrived at the ceiling with the store already full (never comes back; the sheet says so).</summary>
    public int XpLost { get; private set; }

    /// <summary>T13: true while the level is held by the realm's ceiling.</summary>
    public bool AtCap => LevelCap > 0 && Level >= LevelCap;

    /// <summary>T13: how many levels' worth of XP the ceiling keeps (<c>reinos.json</c> → <c>stored_xp_levels</c>; decision 3: 1).</summary>
    public float StoredXpLevels { get; set; } = 1;

    /// <summary>T13: the most XP kept while at the ceiling (one level's worth by default).</summary>
    public int StoredXpMax => Math.Max(0, Mathf.RoundToInt(XpToNext(Level) * StoredXpLevels));

    /// <summary>Adds XP; returns how many levels were gained (each gives <see cref="ProgressionData.PointsPerLevel"/>).</summary>
    public int AddXp(int amount)
    {
        if (amount < 0) return 0;
        Xp += amount; TotalXp += amount;
        return Settle();
    }

    /// <summary>
    /// T13: sets the ceiling (0 = none) and settles the XP already held: a raised ceiling lets the kept XP turn into
    /// levels. Returns the levels gained.
    /// </summary>
    public int SetLevelCap(int cap)
    {
        LevelCap = Math.Max(0, cap);
        return Settle();
    }

    // turns XP into levels up to the ceiling; at the ceiling the XP is kept up to one level and the rest counted as lost
    private int Settle()
    {
        int gained = 0;
        while (!AtCap && Xp >= XpToNext(Level)) { Xp -= XpToNext(Level); Level++; Points += _d.PointsPerLevel; gained++; }
        if (AtCap && Xp > StoredXpMax) { XpLost += Xp - StoredXpMax; Xp = StoredXpMax; }
        return gained;
    }

    /// <summary>T13: restores the XP lost at the ceiling (a loaded journey).</summary>
    public void RestoreXpLost(int lost) => XpLost = Math.Max(0, lost);

    /// <summary>Spends one point on an attribute. False (and no change) when there are no points or the id is unknown.</summary>
    public bool Spend(string attr)
    {
        if (Points <= 0 || !_attr.ContainsKey(attr)) return false;
        Points--; _attr[attr]++;
        return true;
    }

    /// <summary>Restores a saved state.</summary>
    public void Restore(int level, int xp, int points, int totalXp, IDictionary<string, int> attrs)
    {
        Level = Math.Max(1, level); Xp = Math.Max(0, xp); Points = Math.Max(0, points); TotalXp = Math.Max(0, totalXp);
        foreach (var a in AttributeIds) _attr[a] = attrs.TryGetValue(a, out int v) ? Math.Max(0, v) : 0;
    }

    /// <summary>A copy of the invested points.</summary>
    public Dictionary<string, int> Attributes => new(_attr);

    // ------------------------------------------------------------------ derived values

    private float Agi(float perPoint) => Mathf.Min(_d.PerPoint.AgiCap, Total("agi") * perPoint);

    /// <summary>Maximum Vida.</summary>
    public int MaxHealth => _baseHealth + Mathf.RoundToInt(Total("vit") * _d.PerPoint.VitMaxHealth);
    /// <summary>Potency multiplier of medicinal preparations.</summary>
    public float MedicinePotency => _d.Base.MedicinePotency + Total("int") * _d.PerPoint.IntMedicinePotency;
    /// <summary>Maximum vigor.</summary>
    public float MaxVigor => _d.Base.MaxVigor + Total("con") * _d.PerPoint.ConMaxVigor;
    /// <summary>Vigor regained per second (CON, then <c>recovery.vigor_regen_mult</c>: pedido 2026-12-02, the Vigor comes back more slowly).</summary>
    public float VigorRegen => _d.Base.VigorRegen * (1 + Total("con") * _d.PerPoint.ConVigorRegen) * _d.Recovery.VigorRegenMult;
    /// <summary>Walking speed multiplier.</summary>
    public float MoveSpeedMultiplier => 1 + Agi(_d.PerPoint.AgiMoveSpeed);
    /// <summary>Step distance multiplier.</summary>
    public float StepDistanceMultiplier => 1 + Agi(_d.PerPoint.AgiStepDistance);
    /// <summary>Recovery time multiplier of cuts and steps (below 1 is faster).</summary>
    public float RecoveryMultiplier => 1 - Agi(_d.PerPoint.AgiRecovery);
    /// <summary>Chance of a secondary material.</summary>
    public float SecondaryChance => Mathf.Min(0.9f, _d.Base.SecondaryChance + Total("sor") * _d.PerPoint.SorSecondaryChance);
    /// <summary>Maximum Ki.</summary>
    public float MaxKi => _d.Base.MaxKi + Total("ki") * _d.PerPoint.KiMaxKi + BonusMaxKi;
    /// <summary>Atelier 04: Ki ceiling gained for good outside the attributes (the Fragmento de Ki of the escarpment).</summary>
    public float BonusMaxKi { get; set; }
    /// <summary>FOR: multiplier of melee damage (sword, knife, cuts and thrusts; not the Ki shots).</summary>
    public float MeleeDamageMultiplier => 1 + Total("for") * _d.PerPoint.ForMeleeDamage;
    /// <summary>CON: fraction of a hit's damage that is still taken (1 = all of it).</summary>
    public float DamageTakenMultiplier => 1 - Mathf.Min(_d.PerPoint.ConReductionCap, Total("con") * _d.PerPoint.ConDamageReduction);
    /// <summary>Chance that one of the character's hits is critical (base + SOR, capped).</summary>
    public float CritChance => Mathf.Min(_d.PerPoint.CritCap, _d.Base.CritChance + Total("sor") * _d.PerPoint.SorCritChance);
    /// <summary>Damage multiplier of a critical hit.</summary>
    public float CritMultiplier => _d.Base.CritMultiplier;

    /// <summary>
    /// What one more point in <paramref name="attr"/> changes, as lines "label: now → after", computed by
    /// applying the point to a copy (so the preview can never disagree with the real effect).
    /// </summary>
    public List<string> Preview(string attr, float herbRegen = 4)
    {
        var after = Clone(); after._attr[attr] = Get(attr) + 1;
        static string P(float v) => $"{v * 100:0}%";
        return attr switch
        {
            "for" => new() { $"Dano corpo a corpo: {P(MeleeDamageMultiplier)} → {P(after.MeleeDamageMultiplier)}" },
            "vit" => new() { $"Vida máxima: {MaxHealth} → {after.MaxHealth}" },
            "int" => new() { $"Potência dos preparos medicinais: {P(MedicinePotency)} → {P(after.MedicinePotency)}", $"Grama Sangue-de-Coelho comum: {herbRegen * MedicinePotency:0.0} → {herbRegen * after.MedicinePotency:0.0} de Vida" },
            "con" => new() { $"Vigor máximo: {MaxVigor:0} → {after.MaxVigor:0}", $"Recuperação do vigor: {VigorRegen:0.0}/s → {after.VigorRegen:0.0}/s", $"Dano recebido: {P(DamageTakenMultiplier)} → {P(after.DamageTakenMultiplier)}" },
            "agi" => new() { $"Velocidade ao andar: {P(MoveSpeedMultiplier)} → {P(after.MoveSpeedMultiplier)}", $"Distância do passo: {P(StepDistanceMultiplier)} → {P(after.StepDistanceMultiplier)}", $"Tempo de recuperação do corte e do passo: {P(RecoveryMultiplier)} → {P(after.RecoveryMultiplier)}" },
            "sor" => new() { $"Chance de material secundário (tendão na caça, uma planta ou lasca a mais na coleta): {P(SecondaryChance)} → {P(after.SecondaryChance)}", $"Chance de crítico (×{CritMultiplier:0.0#} de dano): {P(CritChance)} → {P(after.CritChance)}" },
            "ki" => new() { $"Ki máximo: {MaxKi:0} → {after.MaxKi:0}", $"Esfolas com Ki seguidas (custo {_d.Base.KiPreserveCost:0}): {Mathf.FloorToInt(MaxKi / _d.Base.KiPreserveCost)} → {Mathf.FloorToInt(after.MaxKi / _d.Base.KiPreserveCost)}" },
            _ => new(),
        };
    }

    private PlayerStats Clone()
    {
        var c = new PlayerStats(_d, _baseHealth);
        c.Restore(Level, Xp, Points, TotalXp, _attr);
        c.BonusMaxKi = BonusMaxKi;
        c.Pieces = Pieces;
        return c;
    }
}
