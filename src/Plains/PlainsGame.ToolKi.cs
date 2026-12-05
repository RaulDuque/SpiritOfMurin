using System.Collections.Generic;
using System.Linq;
using Godot;
using SpiritOfMurin.Characters;
using SpiritOfMurin.Elements;
using SpiritOfMurin.Game;
using SpiritOfMurin.Items;

namespace SpiritOfMurin.Plains;

/// <summary>
/// T05b — the Reforço da ferramenta. The Reforço de Ki's gesture (modifier + cut) with an axe, a pickaxe or a shovel in
/// hand (or the knife with no animal threatening: only on the bamboo) turns it on without Ki up front. Each strike that
/// really works the target then costs <c>ki_per_hit</c> and does power × <c>work_mult</c>, for <c>hits</c> productive
/// strikes or until the tool leaves the hand. The cost, the work and the wear are one decision per swing
/// (<see cref="ToolKiRules.Decide"/>): paid once, worn once on the unit that struck, the reinforced wear in place of the
/// plain one. A strike that does no work costs nothing and says why. The forecast (<see cref="ToolKiRules.Plan"/>) uses
/// the same decision, so the numbers shown are the numbers paid. Numbers: <c>combat_techniques.json → ki_reinforce.tool</c>
/// and each tool's <c>durability.per_use_reinforced</c>; words: <c>plains_hud.json → tool_ki</c>.
/// </summary>
public partial class PlainsGame
{
    private static readonly ToolKiSettings ToolKiDefault = new();
    private ToolKiSettings ToolKiS => Tech?.Data.KiReinforce.Tool ?? ToolKiDefault;

    /// <summary>T18c: the reinforcement's numbers for a piece: the Ki per strike lowered by its material's conduction (only the piece that strikes conducts).</summary>
    private ToolKiSettings ToolKiFor(string itemId, ItemUnit? unit)
    {
        var s = ToolKiS;
        float c = itemId.Length > 0 ? EquipBonus.Conduction(Catalog.Get(itemId), unit, Materials, EquipData.Bonus) : 0;
        return c > 0 ? s.WithKiPerHit(EquipBonus.KiCost(s.KiPerHit, c)) : s;
    }

    /// <summary>T18c: the reinforcement's numbers for the unit in hand now.</summary>
    private ToolKiSettings ToolKiHand => ToolKiFor(EquippedItem, HandUnitNow);
    private static ToolKiTexts TkT => HudSettings.Current.ToolKi;

    private int _toolKiLeft;          // productive reinforced strikes left (0 = off)
    private string _toolKiItem = "";  // the item it was turned on with (another item in hand turns it off)
    private bool _toolKiNoKiSaid;     // "falta Ki" once per gesture
    private int _tkSwing = -1;        // the swing whose decision is taken (one decision per swing)
    private ToolKiStrike _tkStrike;
    private int _tkPaidSwing = -1;    // the swing that already paid its Ki
    private int _tkEvalSwing = -1;    // the swing to explain when it did no work (air, stump)
    private ulong _tkEvalAt;
    private bool _tkEvalHit, _tkEvalSaid;
    private WorldElement? _tkEvalStump;
    private ulong _tkSaidAt;

    /// <summary>True while the Reforço da ferramenta is on for the thing in hand.</summary>
    public bool ToolKiOn => _toolKiLeft > 0 && EquippedItem.Length > 0 && _toolKiItem == EquippedItem;

    /// <summary>Productive reinforced strikes left (0 = off).</summary>
    public int ToolKiLeft => ToolKiOn ? _toolKiLeft : 0;

    // wired once (Ready): the player asks whether the gesture is the tool's, and tells when it completes
    private void WireToolKi()
    {
        Player.ToolGesture = GestureIsTool;
        Player.ToolGestureDone += OnToolGesture;
    }

    // decision (2026-12-02): the tools always; the knife only with no animal threatening near (else it is the combat Reforço)
    private bool GestureIsTool()
    {
        if (ToolInHand is not { } t || !ToolKiRules.AppliesToKind(ToolKiS, t.Kind)) return false;
        if (Player.Equipped == Player.Weapon.Knife) return _nearWho == null;
        return Player.ToolHeld;
    }

    private void OnToolGesture()
    {
        var s = ToolKiHand; // T18c: the jade in hand asks less Ki
        if (HandBroken) { SayTk(ToolKiTexts.Fill(TkT.Broken, ("peca", UnitName(HandUnitNow!))), force: true); Sfx?.Play("fizzle"); return; }
        if (Ki + 0.0001f < s.KiPerHit) { SayTk(ToolKiTexts.Fill(TkT.NoKiStart, ("nome", s.Name), ("tem", Mathf.FloorToInt(Ki)), ("custo", s.KiPerHit)), force: true); Sfx?.Play("fizzle"); return; }
        _toolKiLeft = Mathf.Max(1, s.Hits); _toolKiItem = EquippedItem; _toolKiNoKiSaid = false;
        bool knife = ToolInHand?.Kind == "faca";
        Hud.Toast(ToolKiTexts.Fill(TkT.On, ("nome", s.Name), ("golpes", _toolKiLeft), ("ki", s.KiPerHit), ("mult", s.WorkMult)) + (knife ? TkT.OnKnife : ""));
        Sfx?.Play("chime");
    }

    // each frame: off when the tool leaves the hand; the glow and the Ki line; the swing that did no work explained
    private void UpdateToolKi()
    {
        if (_toolKiLeft > 0 && _toolKiItem != EquippedItem)
        {
            _toolKiLeft = 0;
            Hud.Toast(ToolKiTexts.Fill(TkT.Left, ("nome", ToolKiS.Name)));
        }
        Player.ToolReinforced = ToolKiOn;
        Hud.SetToolReinforce(ToolKiLeft);
        if (_tkEvalSwing >= 0 && Time.GetTicksMsec() >= _tkEvalAt)
        {
            int sw = _tkEvalSwing; _tkEvalSwing = -1;
            bool worked = _tkSwing == sw; // a productive contact took a decision in this swing
            if (!worked && !_tkEvalSaid && ToolKiOn)
            {
                if (_tkEvalStump is { } st && IsInstanceValid(st)) SayTk(st.Def.Family == "rocha" ? TkT.Spent : TkT.Stump);
                else if (!_tkEvalHit) SayTk(TkT.Air);
            }
            _tkEvalStump = null;
        }
    }

    // OnBlade, every live frame of a swing while it is on: remembers what the swing met, to explain it after
    private void NoteToolKiSwing(int swing, Vector2 origin, Vector2 dir, float reach)
    {
        if (!ToolKiOn) return;
        if (_tkEvalSwing != swing)
        {
            _tkEvalSwing = swing; _tkEvalAt = Time.GetTicksMsec() + 300; _tkEvalHit = false; _tkEvalSaid = false; _tkEvalStump = null;
        }
        if (_hitThisSwing.Count > 0) _tkEvalHit = true;
        if (_tkEvalStump != null) return;
        foreach (var n in GetTree().Cached("elements"))
            if (n is WorldElement { State: ElementState.Depleted } e && e.Def.Workable
                && Player.InBladeArc(origin, dir, reach, Player.CutArcDegrees, e.GlobalPosition + new Vector2(0, -4), Mathf.Max(6, e.Def.BaseHalfWidth)))
            { _tkEvalStump = e; break; }
    }

    // a refusal already said why (wrong tool, no vein, the shovel's ground): no second message for the swing
    private void ToolKiSaid(int swing) { if (_tkEvalSwing == swing) _tkEvalSaid = true; }

    /// <summary>The wear of one strike of the unit in hand: plain or reinforced (0 when it does not wear).</summary>
    private float HandWearFor(bool reinforced)
    {
        if (HandUnitNow is not { } u) return 0;
        var d = Catalog.Get(u.Id).Durability;
        return reinforced ? ToolKiRules.ReinforcedWear(ToolKiS, d) : d?.PerUse ?? 1;
    }

    /// <summary>
    /// The decision for a productive strike of <paramref name="tool"/> on a target of <paramref name="family"/> with
    /// <paramref name="left"/> work to do: taken once per swing (a second target in the same swing follows it, paid once).
    /// </summary>
    private ToolKiStrike ToolKiForStrike(int swing, string family, float left, ToolDef tool)
    {
        var s = ToolKiHand; // T18c: the conduction of the piece that strikes
        if (_tkSwing == swing)
            return _tkStrike with { Power = Mathf.Max(0.01f, tool.Power) * (_tkStrike.Reinforced ? Mathf.Max(1, s.WorkMult) : 1) };
        bool on = ToolKiOn && ToolKiRules.Applies(s, tool.Kind, family);
        float dur = HandUnitNow?.Dur ?? float.MaxValue;
        var d = ToolKiRules.Decide(s, on, left, tool.Power, Ki, dur, HandWearFor(false), HandWearFor(true));
        if (ToolKiOn && !on) d = d with { Why = ToolKiWhy.Off };
        _tkSwing = swing; _tkStrike = d;
        if (ToolKiOn)
            switch (d.Why)
            {
                case ToolKiWhy.Economic: SayTk(TkT.Economic); break;
                case ToolKiWhy.NoKi when !_toolKiNoKiSaid: _toolKiNoKiSaid = true; SayTk(ToolKiTexts.Fill(TkT.NoKi, ("tem", Mathf.FloorToInt(Ki)), ("custo", s.KiPerHit)), force: true); break;
                case ToolKiWhy.Fragile: SayTk(ToolKiTexts.Fill(TkT.Fragile, ("peca", UnitName(HandUnitNow!)))); break;
                case ToolKiWhy.Off: SayTk(TkT.NotHere); break;
            }
        return d;
    }

    // the Ki of a reinforced strike that worked: once per swing; the last productive strike turns it off
    private void PayToolKi(int swing)
    {
        if (_tkPaidSwing == swing) return;
        _tkPaidSwing = swing;
        // T18c: the cost decided for the piece that struck (a spare that took the hand pays from the next strike on)
        Ki = Mathf.Max(0, Ki - (_tkSwing == swing && _tkStrike.Reinforced ? _tkStrike.Ki : ToolKiHand.KiPerHit));
        _toolKiLeft--;
        if (_toolKiLeft <= 0) { _toolKiLeft = 0; Hud.Toast(ToolKiTexts.Fill(TkT.Ended, ("nome", ToolKiS.Name))); }
    }

    private void SayTk(string m, bool force = false)
    {
        if (!force && Time.GetTicksMsec() - _tkSaidAt < 1500) return;
        _tkSaidAt = Time.GetTicksMsec();
        Hud.Toast(m);
    }

    // ------------------------------------------------------------------ the forecast

    /// <summary>The plain and the reinforced way for <paramref name="left"/> work with the thing in hand now (its unit and the Ki in the bar).</summary>
    public (ToolKiPlan Plain, ToolKiPlan Reinforced) ToolKiForecast(ToolDef tool, string family, float left, ItemUnit? unit = null, string? itemId = null)
    {
        unit ??= HandUnitNow;
        string id = itemId ?? unit?.Id ?? EquippedItem;
        var s = ToolKiFor(id, unit); // T18c: the same conduction the strike uses
        var dd = Catalog.Get(id).Durability;
        bool wears = unit != null && Wears(id);
        float dur = unit?.Dur ?? 0;
        float wn = wears ? dd?.PerUse ?? 1 : 0, wr = wears ? ToolKiRules.ReinforcedWear(s, dd) : 0;
        bool on = ToolKiRules.Applies(s, tool.Kind, family);
        return (ToolKiRules.Plan(s, false, left, tool.Power, Ki, dur, wn, wr, wears),
                ToolKiRules.Plan(s, on, left, tool.Power, Ki, dur, wn, wr, wears));
    }

    /// <summary>"normal: 6 golpes, desgaste 6 · reforçado: 4 golpes, 24 Ki, desgaste 8", with the break and the short Ki when they happen.</summary>
    public string ToolKiLine((ToolKiPlan Plain, ToolKiPlan Reinforced) f, bool withReinforced = true)
    {
        string Way(string tpl, ToolKiPlan p) =>
            ToolKiTexts.Fill(tpl, ("golpes", p.Strikes), ("ki", Num(p.Ki)), ("desgaste", Num(p.Wear)))
            + (!p.Finishes ? " (" + ToolKiTexts.Fill(TkT.BreaksBefore, ("n", p.BreaksAt)) + ")" : p.BreaksAt > 0 ? " (" + TkT.BreaksEnd + ")" : "");
        string line = Way(TkT.Plain, f.Plain);
        if (withReinforced)
        {
            line += " · " + Way(TkT.Reinforced, f.Reinforced);
            if (f.Reinforced.KiShort) line += " (" + ToolKiTexts.Fill(TkT.KiShort, ("n", f.Reinforced.Reinforced)) + ")";
        }
        return line;
    }

    private static string Num(float v) => Mathf.IsEqualApprox(v, Mathf.Round(v)) ? Mathf.RoundToInt(v).ToString() : v.ToString("0.0", UiFont.Culture);

    /// <summary>The forecast for an element in front, with the tool in hand: null when the tool does not work it.</summary>
    public string? ElementForecast(WorldElement e)
    {
        if (ToolInHand is not { } tool || !e.Def.Workable || !e.Def.Tools.Contains(tool.Kind) || e.Work >= e.Def.Toughness) return null;
        var f = ToolKiForecast(tool, e.Def.Family, e.Def.Toughness - e.Work);
        bool reinforceable = ToolKiRules.Applies(ToolKiS, tool.Kind, e.Def.Family);
        string done = e.Work > 0.001f ? $" ({Num(e.Work)}/{Num(e.Def.Toughness)} feito)" : "";
        return $"{e.Def.Name}{done} · " + ToolKiLine(f, reinforceable);
    }

    // the bag's lines of a tool unit: plain × reinforced on each kind of target it works, whole, with this unit and the Ki now
    private List<PlainsHud.BagLine> ToolKiBagLines(ItemDef d, ItemUnit u)
    {
        var lines = new List<PlainsHud.BagLine>();
        if (d.Tool is not { } tool || !ToolKiRules.AppliesToKind(ToolKiS, tool.Kind)) return lines;
        var targets = new List<(string Name, string Family, float Tough)>();
        if (tool.Kind == "pa")
            foreach (var (habitat, soil) in DigData.Soil.Where(kv => kv.Value.Strikes > 0).OrderBy(kv => kv.Value.Strikes))
                targets.Add(($"Terra ({habitat})", "terra", soil.Strikes));
        else
            foreach (var g in Elements.All.Values.Where(e => e.Workable && e.Tools.Contains(tool.Kind) && ToolKiRules.Applies(ToolKiS, tool.Kind, e.Family))
                         .GroupBy(e => e.Toughness).OrderBy(g => g.Key))
                targets.Add((g.OrderBy(e => e.Name).First().Name + (g.Count() > 1 ? $" e mais {g.Count() - 1}" : ""), g.First().Family, g.Key));
        if (targets.Count == 0) return lines;
        lines.Add(new($"{ToolKiS.Name} (alvo inteiro, esta unidade, seu Ki):", PlainsHud.BagLineKind.Head));
        const int Cap = 6;
        foreach (var t in targets.Take(Cap))
        {
            var f = ToolKiForecast(tool, t.Family, t.Tough, u, d.Id);
            bool bad = !f.Reinforced.Finishes || f.Reinforced.BreaksAt > 0;
            lines.Add(new($"{t.Name}: {ToolKiLine(f)}", bad ? PlainsHud.BagLineKind.Worse : f.Reinforced.Strikes < f.Plain.Strikes ? PlainsHud.BagLineKind.Better : PlainsHud.BagLineKind.Plain));
        }
        if (targets.Count > Cap) lines.Add(new($"… e mais {targets.Count - Cap} tipos de alvo (a conta aparece de frente para cada um).", PlainsHud.BagLineKind.Plain));
        return lines;
    }

    // the prompt's short count: "6 golpes · reforçado 4" (or only the plain count where the reinforcement does not apply)
    private string WorkStrikesShort(WorldElement e, ToolDef tool)
    {
        var f = ToolKiForecast(tool, e.Def.Family, Mathf.Max(0, e.Def.Toughness - e.Work));
        string plain = $"{f.Plain.Strikes} golpe{(f.Plain.Strikes == 1 ? "" : "s")}";
        return ToolKiRules.Applies(ToolKiS, tool.Kind, e.Def.Family) && f.Reinforced.Strikes < f.Plain.Strikes ? $"{plain} · reforçado {f.Reinforced.Strikes}" : plain;
    }

    // ------------------------------------------------------------------ the shovel

    /// <summary>The ground's work still to do at a spot (a new one: its habitat's), or null when it no longer digs.</summary>
    private float? DigLeft(DigSite? site, Vector2I tile)
    {
        var r = site?.Record ?? World.State.DigOf(DigRules.SpotId(tile));
        if (r is { Stage: DigStage.Revealed or DigStage.Exhausted }) return null;
        float tough = r?.Toughness ?? DigRules.Toughness(DigData, Gen.DigHabitat(tile.X, tile.Y));
        return Mathf.Max(0, tough - (r?.Work ?? 0));
    }
}
