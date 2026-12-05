using System.Collections.Generic;
using Godot;

namespace SpiritOfMurin.Items;

/// <summary>
/// T05b: the Reforço da ferramenta (<c>combat_techniques.json → ki_reinforce.tool</c>). The same gesture as the
/// Reforço de Ki (modifier + cut) with a tool in hand: no Ki up front; each strike that really works the target costs
/// <see cref="KiPerHit"/> and does power × <see cref="WorkMult"/>, for <see cref="Hits"/> productive strikes or until
/// the tool leaves the hand.
/// </summary>
public sealed class ToolKiSettings
{
    /// <summary>Name in the messages.</summary>
    public string Name { get; set; } = "Reforço da ferramenta";
    /// <summary>Ki paid by each reinforced strike that works the target (decision 3: 6).</summary>
    public float KiPerHit { get; set; } = 6;
    /// <summary>The work of a reinforced strike: power × this (decision 3: 1,5).</summary>
    public float WorkMult { get; set; } = 1.5f;
    /// <summary>Productive strikes one gesture covers.</summary>
    public int Hits { get; set; } = 6;
    /// <summary>Tool kinds it works with (decision 5: machado, picareta, pá and the knife).</summary>
    public List<string> AppliesTo { get; set; } = new() { "machado", "picareta", "pa", "faca" };
    /// <summary>A kind limited to some element families (the knife: only the bamboo). Missing = every family it works.</summary>
    public Dictionary<string, List<string>> OnlyOn { get; set; } = new() { ["faca"] = new() { "bambu" } };
    /// <summary>
    /// Decision (2026-12-02): the Ki is paid only when the reinforcement saves a strike (<see cref="ToolKiRules.Saves"/>):
    /// the other strikes go plain (no Ki, plain wear). The simplest case: a plain strike already finishes the target.
    /// </summary>
    public bool EconomicLastHit { get; set; } = true;
    /// <summary>
    /// Decision (2026-12-02): true = a piece with less durability than the reinforced wear still takes the reinforced
    /// strike and ends Broken (the wear stops at 0); false = the reinforcement refuses and the strike goes plain.
    /// </summary>
    public bool BreakOnReinforced { get; set; } = true;
    /// <summary>The reinforced wear when a tool has no <c>durability.per_use_reinforced</c>: per_use × this (decision 4: the double).</summary>
    public float ReinforcedWearMult { get; set; } = 2;

    /// <summary>T18c: a copy with another Ki per reinforced strike (the jade's conduction; <c>EquipBonus.KiCost</c> rounds it).</summary>
    public ToolKiSettings WithKiPerHit(float kiPerHit)
    {
        var c = (ToolKiSettings)MemberwiseClone();
        c.KiPerHit = kiPerHit;
        return c;
    }
}

/// <summary>Why a strike with the reinforcement on went plain (or that it was reinforced).</summary>
public enum ToolKiWhy { Reinforced, Off, Economic, NoKi, Fragile }

/// <summary>One strike's decision: reinforced or not, the power it works with, the Ki and the wear it costs.</summary>
public readonly record struct ToolKiStrike(bool Reinforced, float Power, float Ki, float Wear, ToolKiWhy Why);

/// <summary>
/// The whole work by one way (plain or reinforced): strikes, how many reinforced, Ki, wear, whether it finishes, the strike
/// in which the piece reaches 0 (-1 = never), the work left when it breaks first, the durability after, and whether the Ki
/// ran short on the way.
/// </summary>
public readonly record struct ToolKiPlan(int Strikes, int Reinforced, float Ki, float Wear, bool Finishes, int BreaksAt, float WorkLeft, float DurAfter, bool KiShort);

/// <summary>
/// The rules of the Reforço da ferramenta, pure (no nodes): the same <see cref="Decide"/> runs in the forecast
/// (<see cref="Plan"/>) and in the strike, so the numbers shown are the numbers paid.
/// </summary>
public static class ToolKiRules
{
    private const float Eps = 0.0001f;

    /// <summary>True when the reinforcement works with <paramref name="kind"/> on an element of <paramref name="family"/>.</summary>
    public static bool Applies(ToolKiSettings s, string kind, string family) =>
        s.AppliesTo.Contains(kind) && (!s.OnlyOn.TryGetValue(kind, out var only) || only.Contains(family));

    /// <summary>True when the gesture can turn it on with <paramref name="kind"/> in hand (before knowing the target).</summary>
    public static bool AppliesToKind(ToolKiSettings s, string kind) => s.AppliesTo.Contains(kind);

    /// <summary>The reinforced wear of a piece: its own <c>per_use_reinforced</c>, else per_use × the settings' multiplier.</summary>
    public static float ReinforcedWear(ToolKiSettings s, DurabilityDef? d) =>
        d == null ? 0 : d.PerUseReinforced > 0 ? d.PerUseReinforced : d.PerUse * s.ReinforcedWearMult;

    /// <summary>
    /// One productive strike: <paramref name="on"/> = the reinforcement is on and applies here; <paramref name="left"/> = the
    /// target's work still to do; <paramref name="ki"/> = the Ki in the bar; <paramref name="dur"/> = the piece's durability now.
    /// </summary>
    public static ToolKiStrike Decide(ToolKiSettings s, bool on, float left, float power, float ki, float dur, float wearPlain, float wearReinforced)
    {
        power = Mathf.Max(0.01f, power);
        if (!on) return new(false, power, 0, wearPlain, ToolKiWhy.Off);
        if (s.EconomicLastHit && !Saves(s, left, power, Mathf.Max(1, ReinforcedAffordable(s, ki)))) return new(false, power, 0, wearPlain, ToolKiWhy.Economic);
        if (ki + Eps < s.KiPerHit) return new(false, power, 0, wearPlain, ToolKiWhy.NoKi);
        if (!s.BreakOnReinforced && dur + Eps < wearReinforced) return new(false, power, 0, wearPlain, ToolKiWhy.Fragile);
        return new(true, power * Mathf.Max(1, s.WorkMult), s.KiPerHit, wearReinforced, ToolKiWhy.Reinforced);
    }

    /// <summary>How many reinforced strikes the Ki in the bar pays for (the free regeneration not counted).</summary>
    public static int ReinforcedAffordable(ToolKiSettings s, float ki) => s.KiPerHit <= 0 ? 999 : Mathf.FloorToInt((ki + Eps) / s.KiPerHit);

    /// <summary>
    /// The fewest strikes for <paramref name="left"/> work with at most <paramref name="reinforced"/> reinforced ones
    /// (durability not counted): the smallest T with power × (r × mult + T − r) ≥ left, r = min(T, reinforced).
    /// </summary>
    public static int FewestStrikes(ToolKiSettings s, float left, float power, int reinforced)
    {
        if (left <= Eps) return 0;
        float m = Mathf.Max(1, s.WorkMult);
        reinforced = Mathf.Max(0, reinforced);
        for (int t = 1; t < 999; t++)
        {
            int r = Mathf.Min(t, reinforced);
            if (power * (r * m + t - r) >= left - Eps) return t;
        }
        return 999;
    }

    /// <summary>
    /// The economic strike (decision 2026-12-02, "o Ki só é gasto quando o reforço poupa trabalho de verdade"): the fewest
    /// strikes the Ki allows, reached with the fewest reinforced strikes, those first. This strike is reinforced while some
    /// are still needed; the rest go plain. A plain strike that already finishes the target is the simplest case; the relva
    /// with the Pá Velha (2 of work, 1 of power: 2 strikes either way) never reinforces; the salgueiro (5) goes R R n n.
    /// </summary>
    public static bool Saves(ToolKiSettings s, float left, float power, int reinforced)
    {
        if (reinforced <= 0 || s.WorkMult <= 1 || left <= Eps) return false;
        int best = FewestStrikes(s, left, power, reinforced);
        for (int r = 0; r <= reinforced; r++)
            if (FewestStrikes(s, left, power, r) == best) return r > 0; // the fewest reinforced strikes that reach it
        return true;
    }

    /// <summary>
    /// The whole remaining work one way: strike after strike with <see cref="Decide"/>, the piece wearing until it reaches 0
    /// (a broken tool refuses the next strike; the strike that brings it to 0 still works). <paramref name="wears"/> false =
    /// a piece that never wears (no durability, or the prologue's). The reinforcement is taken as renewed whenever its
    /// strikes run out (the player repeats the gesture).
    /// </summary>
    public static ToolKiPlan Plan(ToolKiSettings s, bool reinforce, float left, float power, float ki, float dur, float wearPlain, float wearReinforced, bool wears = true)
    {
        int strikes = 0, reinforced = 0, breaksAt = -1; float kiUsed = 0, wear = 0; bool kiShort = false;
        while (left > Eps && (!wears || dur > Eps) && strikes < 999)
        {
            var d = Decide(s, reinforce, left, power, ki, dur, wearPlain, wearReinforced);
            strikes++;
            if (d.Reinforced) { reinforced++; kiUsed += d.Ki; ki -= d.Ki; }
            else if (d.Why == ToolKiWhy.NoKi) kiShort = true;
            left -= d.Power;
            if (!wears) continue;
            wear += Mathf.Min(d.Wear, dur);
            dur -= d.Wear;
            if (dur <= Eps) { dur = 0; breaksAt = strikes; }
        }
        return new ToolKiPlan(strikes, reinforced, kiUsed, wear, left <= Eps, breaksAt, Mathf.Max(0, left), Mathf.Max(0, dur), kiShort);
    }
}
