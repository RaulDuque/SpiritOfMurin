using System.Collections.Generic;
using System.Linq;
using Godot;
using SpiritOfMurin.Combat;
using SpiritOfMurin.Elements;
using SpiritOfMurin.Game;
using SpiritOfMurin.Progression;
using SpiritOfMurin.Save;

namespace SpiritOfMurin.Plains;

/// <summary>
/// T13 — the cultivation realm and the first breakthrough. The realm is kept apart from the body's level (XP), the
/// crafts' proficiencies and the creatures' levels. The first realm (Reunião de Ki) holds the body at level 10: one
/// notice, the XP kept up to one level (the rest lost, shown on the sheet), the worn stone by the mat wakes up. The
/// mission: three understandings (water, wind, echo), then meditating on the mat breaks through, once: the Refinamento
/// de Ki, the kept XP let in, the Disparo de Ki back to its full form (and the Concentrado with it, if known), the
/// paid recovery a little stronger. Data: <c>assets/data/reinos/reinos.json</c>; design: <c>design/gdd/reinos-cultivo.md</c>.
/// </summary>
public partial class PlainsGame
{
    private RealmData? _realmData;
    private InscriptionStone? _stone;
    private float _stoneLook, _stillFor;
    private string _stillKind = "";

    /// <summary>T13: the realms' data.</summary>
    public RealmData Realms => _realmData ??= RealmData.Load();

    /// <summary>T13: where this journey is in the realms.</summary>
    public RealmProgress Realm { get; private set; } = new();

    /// <summary>T13: the realm in force.</summary>
    public RealmDef RealmNow => Realms.At(Realm.Index);

    /// <summary>T13: the ceiling in force (0 = none).</summary>
    public int RealmCap => Realm.EffectiveCap(RealmNow);

    // on load: the realm saved, or a journey from before T13 migrated into the first realm (its level kept, even above 10)
    private void RestoreRealm(SaveData? d)
    {
        if (d?.Realm is { Length: > 0 } id)
        {
            Realm = new RealmProgress
            {
                Index = Realms.IndexOf(id), CapNoticeShown = d.RealmCapNotice, LegacyCap = d.RealmLegacyCap, InscriptionRead = d.InscriptionRead,
            };
            foreach (var u in d.Understood ?? new()) Realm.Understood.Add(u);
            foreach (var b in d.BrokeFrom ?? new()) Realm.BrokeFrom.Add(b);
        }
        else Realm = RealmProgress.FromLegacy(d?.Level ?? 1, Realms);
        Stats.RestoreXpLost(d?.XpLost ?? 0);
        ApplyRealm();
    }

    // the realm's numbers on the body: the ceiling (the kept XP clamped) and the paid recovery's multiplier
    private void ApplyRealm()
    {
        Stats.StoredXpLevels = Realms.StoredXpLevels;
        Stats.SetLevelCap(RealmCap);
        Player.RecoveryRateMult = RealmNow.RecoveryMult;
        Player.DollRealm = System.Math.Min(2, Realm.Index); // the "Código" style's marks and aura
    }

    private void SnapshotRealm(SaveData d)
    {
        d.Realm = RealmNow.Id; d.RealmCapNotice = Realm.CapNoticeShown; d.RealmLegacyCap = Realm.LegacyCap; d.InscriptionRead = Realm.InscriptionRead;
        d.Understood = Realm.Understood.OrderBy(u => u).ToList(); d.BrokeFrom = Realm.BrokeFrom.OrderBy(b => b).ToList(); d.XpLost = Stats.XpLost;
    }

    /// <summary>T13: the test map's swordsman (level 100) is never held by a ceiling.</summary>
    private void FreeRealmForTestMap() { Realm.LegacyCap = System.Math.Max(Realm.LegacyCap, Stats.Level); Realm.CapNoticeShown = true; ApplyRealm(); }

    /// <summary>T13: shows the "limit of the body" notice once, the first time the level sits at the ceiling.</summary>
    private void CheckRealmCap()
    {
        if (!Stats.AtCap || Realm.CapNoticeShown || Realms.BreakthroughFrom(RealmNow.Id) == null) return;
        Realm.CapNoticeShown = true;
        Hud.Banner(Realms.Text("cap_banner"), 3.0f);
        Hud.Toast(Realms.Text("cap_toast", RealmNow.Name, RealmCap), important: true);
        AddClue("reino", Realms.Text("sheet_hint"), Player.GlobalPosition);
        Sfx?.Play("learn");
    }

    // ------------------------------------------------------------------ the stone by the mat

    // keeps the inscription stone beside the mat while the mat's block is loaded (looked for twice a second)
    private void KeepInscriptionStone(float dt)
    {
        if (InCave) return;
        if (_stone != null && IsInstanceValid(_stone) && !_stone.IsQueuedForDeletion()) { _stone.Awake = Stats.AtCap || Realm.BrokeFrom.Count > 0; _stone.Read = Realm.InscriptionRead; return; }
        _stoneLook -= dt;
        if (_stoneLook > 0) return;
        _stoneLook = 0.5f;
        var mat = World.Objects.GetChildren().OfType<MeditationMat>().FirstOrDefault(m => !m.IsQueuedForDeletion());
        if (mat == null) return;
        var off = Realms.Mission.InscriptionOffset;
        _stone = new InscriptionStone { Name = "PedraInscricao", Position = mat.Position + new Vector2(off.Length > 0 ? off[0] : -34, off.Length > 1 ? off[1] : -6) };
        World.Objects.AddChild(_stone);
        mat.TreeExiting += () => { if (_stone != null && IsInstanceValid(_stone)) _stone.QueueFree(); _stone = null; };
    }

    // E on the stone: before the limit, only scratches; at the limit, the verses (once recorded as a clue)
    private bool ReadInscription(InscriptionStone s)
    {
        if (!Stats.AtCap && Realm.BrokeFrom.Count == 0) { Hud.Toast(Realms.Text("stone_before")); return true; }
        if (Realm.InscriptionRead) { Hud.Toast(Realms.Text("stone_again")); return true; }
        Realm.InscriptionRead = true;
        s.Read = true;
        Hud.Toast(Realms.Text("stone_read"), important: true);
        AddClue("reino-pedra", Realms.Text("sheet_hint_read"), s.GlobalPosition);
        Sfx?.Play("learn");
        CheckEcoRetroactive();
        RefreshSheet();
        return true;
    }

    // ------------------------------------------------------------------ the understandings

    private bool MissionOpen => Realm.InscriptionRead && Realms.BreakthroughFrom(RealmNow.Id) is { Mission: "tres_compreensoes" } && !Realm.BrokeFrom.Contains(RealmNow.Id);

    // every frame: standing still by a lake's water or out in the wind, after reading the stone
    private void UpdateUnderstandings(float dt)
    {
        KeepInscriptionStone(dt);
        if (!MissionOpen) { _stillFor = 0; return; }
        bool still = Player.Noise == SpiritOfMurin.Characters.Player.NoiseLevel.Still && !Player.Charging && Player.OnWater == WaterState.None && Player.Lying <= 0 && !Hud.AnyPanelOpen;
        string kind = !still || InCave ? "" : !Realm.Understood.Contains("agua") && NearLakeWater() ? "agua" : !Realm.Understood.Contains("vento") && WindStrongEnough() ? "vento" : "";
        if (kind != _stillKind) { _stillKind = kind; _stillFor = 0; }
        if (kind.Length == 0) return;
        _stillFor += dt;
        if (Realms.Mission.Understandings.TryGetValue(kind, out var u) && _stillFor >= u.StillSeconds) Understand(kind);
    }

    private bool NearLakeWater()
    {
        if (!Realms.Mission.Understandings.TryGetValue("agua", out var u)) return false;
        var at = Player.GlobalPosition;
        for (int i = 0; i < 9; i++)
        {
            Vector2 p = i == 8 ? at : at + Vector2.Right.Rotated(i * Mathf.Pi / 4) * u.WaterReach;
            if (Gen.DepthAtPixel(p) is WaterDepth.Shallow or WaterDepth.Deep) { var t = Gen.TileOfPixel(p); if (Gen.LakeAt(t.X, t.Y) != null) return true; }
        }
        return false;
    }

    private bool WindStrongEnough() => Realms.Mission.Understandings.TryGetValue("vento", out var u) && WeatherNow.Wind >= u.WindMin;

    // one understanding gathered (each once); the message says how many are left
    private void Understand(string kind)
    {
        if (!Realm.Understood.Add(kind)) return;
        _stillFor = 0; _stillKind = "";
        int left = Realm.Missing(Realms).Count();
        Hud.Toast(Realms.Text("understood_" + kind) + (left > 0 ? $" ({Realm.Understood.Count}/{Realms.Mission.Understandings.Count})" : " Medite na esteira."), important: true);
        Sfx?.Play("learn");
        RefreshSheet();
    }

    /// <summary>T13: the Ki given to a guided slab: the echo understanding (counted only once the stone was read).</summary>
    private void OnSlabGivenKi() { if (MissionOpen) Understand("eco"); }

    // a journey that already opened the slab or found the Fragmento do Eco has the echo understanding at once
    private void CheckEcoRetroactive()
    {
        if (!MissionOpen || Realm.Understood.Contains("eco")) return;
        bool known = Book.Any(b => b.Name == FragmentPage || b.Tech == "salto_leve") || Below.Places.Keys.Any(id => Below.States.TryGetValue(id, out var st) && st.Opened.Contains("passagem_funda"));
        if (known) Understand("eco");
    }

    // ------------------------------------------------------------------ the breakthrough

    /// <summary>
    /// T13: at the mat, with the stone read and the three understandings, the body breaks through (once per realm): the next
    /// realm, the ceiling raised (the kept XP let in), the reward technique back to full. Called before the journey is written,
    /// so the save keeps it; a second meditation (or a reload) finds the realm already left and gives nothing again.
    /// </summary>
    private void TryBreakthrough()
    {
        var bt = Realms.BreakthroughFrom(RealmNow.Id);
        if (bt == null || Realm.BrokeFrom.Contains(RealmNow.Id) || !Stats.AtCap || !Realm.InscriptionRead) return;
        CheckEcoRetroactive();
        var missing = Realm.Missing(Realms).Select(k => Realms.Mission.Understandings[k].Name).ToList();
        if (missing.Count > 0) { Hud.Toast(Realms.Text("meditate_missing", missing: string.Join(", ", missing))); return; }
        string before = RealmTechniqueLine(bt.RewardTechnique);
        Realm.BrokeFrom.Add(RealmNow.Id);
        Realm.Index = System.Math.Min(Realm.Index + 1, Realms.Realms.Count - 1);
        Realm.LegacyCap = 0;
        int levels = 0;
        Stats.StoredXpLevels = Realms.StoredXpLevels;
        levels = Stats.SetLevelCap(RealmCap);
        Player.RecoveryRateMult = RealmNow.RecoveryMult;
        RestoreToFull(bt.RewardTechnique, force: true);
        foreach (var t in bt.RewardAlso) RestoreToFull(t, force: false);
        CheckAllMastery(); // atelier 04: a step whose practice was complete firms with the new realm
        string after = RealmTechniqueLine(bt.RewardTechnique);
        Hud.Banner(Realms.Text("breakthrough_banner", next: RealmNow.Name), 3.4f);
        Hud.Toast(Realms.Text("breakthrough_toast", next: RealmNow.Name), important: true);
        Hud.Toast($"{Tech.Data.Get(bt.RewardTechnique).Name}: {before} → {after}");
        if (levels > 0) Hud.Toast(Bindings.F($"A XP guardada entra: nível {Stats.Level}! +{levels * Data.PointsPerLevel} pontos ([sheet])."), important: true);
        AddClue("reino-ruptura", $"Ruptura: {RealmNow.Name}. {Tech.Data.Get(bt.RewardTechnique).Name} plena.", Player.GlobalPosition);
        Sfx?.Play("learn");
        RefreshSheet();
    }

    // a technique to full in the Livro and the set; force=false only touches one already discovered (not sealed/unknown)
    private void RestoreToFull(string tech, bool force)
    {
        var st = Tech.State(tech);
        if (st == TechniqueState.Full) return;
        if (!force && st is TechniqueState.Unknown or TechniqueState.Sealed) return;
        Tech.Set(tech, TechniqueState.Full);
        foreach (var b in Book.Where(b => b.Tech == tech)) b.State = "Plena";
    }

    // "custo 45 Ki + 10 vigor, alcance 105, dano 1" for the version in force
    private string RealmTechniqueLine(string tech)
    {
        var p = Tech.Params(tech);
        if (p == null) return Tech.State(tech) == TechniqueState.Sealed ? "selada" : "desconhecida";
        string cost = p.VigorCost > 0 ? $"{p.KiCost:0} Ki + {p.VigorCost:0} vigor" : $"{p.KiCost:0} Ki";
        return $"custo {cost}, alcance {p.Range:0}, dano {p.Damage}";
    }

    // ------------------------------------------------------------------ the sheet

    /// <summary>T13: the sheet's realm lines: realm and ceiling, the XP state, the clue and the mission's progress.</summary>
    private List<string> RealmSheetLines()
    {
        var l = new List<string>();
        int cap = RealmCap;
        l.Add(cap > 0 ? Realms.Text("sheet_realm", RealmNow.Name, cap) : Realms.Text("sheet_realm_free", RealmNow.Name));
        if (RealmNow.Summary.Length > 0) l.Add("  " + RealmNow.Summary);
        if (Stats.AtCap)
        {
            l.Add($"  Corpo no limite: a XP fica guardada ({Stats.Xp}/{Stats.StoredXpMax}) e entra na ruptura, até 1 nível." + (Stats.XpLost > 0 ? $" Perdida além disso: {Stats.XpLost}." : ""));
            if (Realms.BreakthroughFrom(RealmNow.Id) != null && !Realm.BrokeFrom.Contains(RealmNow.Id))
            {
                l.Add("  " + (Realm.InscriptionRead ? Realms.Text("sheet_hint_read") : Realms.Text("sheet_hint")));
                if (Realm.InscriptionRead)
                    l.Add("  Compreensões: " + string.Join(" · ", Realms.Mission.Understandings.Select(kv => (Realm.Understood.Contains(kv.Key) ? "[x] " : "[ ] ") + kv.Value.Name)));
            }
        }
        if (RealmNow.RecoveryMult > 1.001f) l.Add($"  Recuperação paga com Vigor ×{RealmNow.RecoveryMult:0.##} (o custo por ponto não muda).");
        l.Add("  O nível do corpo, o reino, as proficiências e o nível das criaturas (visto ao focar) são coisas separadas.");
        return l;
    }
}

/// <summary>T13: the worn stone beside the mat (E reads it). Drawn by <see cref="PedraInscricaoArt"/>.</summary>
public partial class InscriptionStone : Node2D, SpiritOfMurin.Dungeons.IPlaceUse
{
    private float _t;
    /// <summary>True at the body's limit (the marks glow).</summary>
    public bool Awake { get; set; }
    /// <summary>True once read.</summary>
    public bool Read { get; set; }
    /// <inheritdoc />
    public override void _Process(double delta) { _t += (float)delta; this.RedrawIfOnScreen(); }
    /// <inheritdoc />
    public override void _Draw() => PedraInscricaoArt.Draw(this, Awake, Read, _t);
    /// <inheritdoc />
    public string UseName => "pedra gasta";
    /// <inheritdoc />
    public string UseHint(Vector2 at) => Bindings.F("[use] · ler a pedra");
    /// <inheritdoc />
    public float UseReach => 8;
    /// <inheritdoc />
    public bool Usable => true;
}
