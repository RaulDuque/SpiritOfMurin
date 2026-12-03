using System.Collections.Generic;
using System.Linq;
using Godot;
using SpiritOfMurin.Characters;
using SpiritOfMurin.Combat;
using SpiritOfMurin.Creatures;
using SpiritOfMurin.Game;
using SpiritOfMurin.Save;
using SpiritOfMurin.Vale;

namespace SpiritOfMurin.Plains;

/// <summary>
/// Maestria e travessias (atelier 04, decisões do criador 2026-12-03). The weakened Passo Lateral and Passo longo come back
/// to full by correct use: the side step counts when it goes round an animal's active guard and a blow lands on that animal
/// in the opening; the long step counts when it carries the body over a real gap from one bank to the other and lands whole
/// (the bank it left rearms when the step lands back on it). The count is in the journey; once it reaches the goal the full
/// version firms, but only from the realm the data names (the Refinamento de Ki). Two optional crossings: the Vala dos Apoios
/// Baixos (32 px, the weakened step's training) and the Escarpa dos Degraus (64 px, only the full step; the Fragmento de Ki
/// waits on its high ground, taken once; stone steps lead down behind, the safe way back). A step that ends inside a gap
/// puts the body back where it left from, with no harm and no practice.
/// Numbers: <c>combat_techniques.json</c> (<c>mastery</c>) and <c>plains_travessias.json</c>; rules: <see cref="MasteryRules"/>.
/// </summary>
public partial class PlainsGame
{
    private CrossingSettings? _crossingData;
    private readonly List<Crossing> _crossingNodes = new();
    private Vector2 _dashFrom, _safeSpot;
    private bool _dashTracking, _safeKnown;
    private (string Id, float Until) _opening = ("", 0);
    private float _masteryClock;
    private ulong _bankToastAt, _fallToastAt;
    private const string PracticedTechs = "side_step,dash";

    /// <summary>The crossings' data.</summary>
    public CrossingSettings CrossingData => _crossingData ??= CrossingSettings.Load();

    /// <summary>The practice toward the mastery of the weakened steps, kept in the journey.</summary>
    public MasteryProgress Mastery { get; } = new();

    /// <summary>The crossings in the world (for checks).</summary>
    public IReadOnlyList<Crossing> CrossingNodes => _crossingNodes;

    /// <summary>The laboratory's demonstration of the crossings (chosen in its menu; never the campaign).</summary>
    private bool DemoCrossings { get; set; }

    private float FootRadius => (Player.GetNodeOrNull<CollisionShape2D>("Feet")?.Shape as CircleShape2D)?.Radius ?? 7f;

    // on load, after the digs: the practice, the places (the journey's, or chosen now away from what an older journey
    // touched), the Fragmento's Ki already taken
    private void PlaceCrossings(SaveData? d)
    {
        Mastery.Restore(d?.TechPractice, d?.CrossingBanks);
        Player.CollisionMask |= Player.LedgeLayer;
        var data = CrossingData;
        if (Laboratory)
        {
            if (!DemoCrossings) return; // the empty laboratory stays empty
            var learn = data.Get("travessia_apoios"); var cliff = data.Get("travessia_escarpa");
            if (learn != null) Gen.SetCrossing(learn.Id, new Vector2I(2, -10), new Vector2I(learn.Size[0], learn.Size[1]));
            if (cliff != null) Gen.SetCrossing(cliff.Id, new Vector2I(2, 3), new Vector2I(cliff.Size[0], cliff.Size[1]));
        }
        else
        {
            HashSet<Vector2I>? occupied = null;
            foreach (var def in data.Crossings)
            {
                Vector2I? saved = d?.Crossings != null && d.Crossings.TryGetValue(def.Id, out var at) && at is { Length: 2 } ? new Vector2I(at[0], at[1]) : null;
                if (saved == null && d != null) occupied ??= OccupiedTiles(d);
                Gen.PlaceCrossing(def, data.ClearMargin, saved, occupied == null ? null : t => occupied.Contains(t));
            }
        }
        Stats.BonusMaxKi = World.State.IsCollected(data.Fragment.Id) ? data.Fragment.MaxKi : 0;
    }

    // after the world is set up: the nodes of the crossings placed
    private void BuildCrossings()
    {
        foreach (var n in _crossingNodes) n.QueueFree();
        _crossingNodes.Clear();
        var holder = GetNode<Node2D>("World");
        foreach (var (id, rect) in Gen.Crossings)
        {
            var def = CrossingData.Get(id);
            if (def == null) continue;
            var node = new Crossing
            {
                Name = "Travessia_" + id, Def = def, Position = Gen.CrossingPixel(rect),
                PrizeThere = def.Prize == "fragment" && !World.State.IsCollected(CrossingData.Fragment.Id),
                PrintsRead = Clues.Any(c => c.Id == "travessia-marcas-" + id),
            };
            holder.AddChild(node);
            _crossingNodes.Add(node);
        }
    }

    private void SnapshotMastery(SaveData d)
    {
        d.TechPractice = Mastery.Counts.Count > 0 ? new Dictionary<string, int>(Mastery.Counts) : null;
        d.CrossingBanks = Mastery.Banks.Count > 0 ? new Dictionary<string, int>(Mastery.Banks) : null;
        d.Crossings = Gen.Crossings.Count > 0 && !Laboratory ? Gen.Crossings.ToDictionary(kv => kv.Key, kv => new[] { kv.Value.Position.X, kv.Value.Position.Y }) : null;
    }

    private void WireMastery()
    {
        Player.ActionStarted += (kind, _) =>
        {
            if (kind != Player.ActionKind.Dash) return;
            _dashFrom = Player.GlobalPosition; // where the body stood when it left
            _dashTracking = true;
        };
        Player.SideStepped += OnSideStepForPractice;
    }

    // ------------------------------------------------------------------ every frame

    private void UpdateCrossings(float dt)
    {
        _masteryClock += dt;
        if (InCave || _crossingNodes.Count == 0) { _dashTracking = false; return; }
        Vector2 p = Player.GlobalPosition;
        if (Player.Gliding || Player.Leaping) return; // a step in the air: judged when it ends
        // a step that ended: first the fall, then the practice
        foreach (var c in _crossingNodes)
        {
            var gap = c.GapWorld;
            if (MasteryRules.Over(gap, p))
            {
                Fall(c);
                _dashTracking = false;
                return;
            }
            if (MasteryRules.PushOut(gap, p, FootRadius) is { } rest) { Player.GlobalPosition = rest; p = rest; }
        }
        if (_dashTracking)
        {
            _dashTracking = false;
            foreach (var c in _crossingNodes)
            {
                int side = MasteryRules.CrossedTo(c.GapWorld, _dashFrom, p, FootRadius);
                if (side != 0) { OnCrossed(c, side); break; }
            }
        }
        _safeSpot = p; _safeKnown = true;
        foreach (var c in _crossingNodes)
        {
            // the first arrival: the hint and the map's clue
            string clueId = "travessia-" + c.Def.Id;
            if (!Clues.Any(k => k.Id == clueId) && p.DistanceTo(c.GapWorld.GetCenter()) < CrossingData.HintRadius)
            {
                Hud.Toast(Bindings.F(c.Def.Hint));
                AddClue(clueId, c.Def.Clue, p, c.GapWorld.GetCenter());
            }
            // the Mestra's footprints read by standing on the first one
            if (!c.PrintsRead && c.PrintsWorld.FirstOrDefault() is var first && first != Vector2.Zero && p.DistanceTo(first) < 14)
            {
                c.PrintsRead = true;
                Hud.Toast(c.Def.HintExamine);
                AddClue("travessia-marcas-" + c.Def.Id, c.Def.HintExamine, p, c.PrintsWorld.LastOrDefault());
            }
            // the stone step down from the high ground: the safe way back
            if (c.DescentWorld.Size.X > 0 && c.DescentWorld.HasPoint(p))
            {
                Player.GlobalPosition = c.DescentToWorld;
                _safeSpot = c.DescentToWorld;
                Hud.Toast("Você desce pelos degraus de pedra atrás da escarpa.");
                Sfx?.Play("stone");
            }
            if (c.PrizeThere && p.DistanceTo(c.PrizeWorld) < 18) TakeFragment(c);
        }
    }

    // a step that ended over the gap: back to the bank it left from, no harm, no practice
    private void Fall(Crossing c)
    {
        Player.GlobalPosition = _safeKnown ? _safeSpot : c.GapWorld.Position - new Vector2(FootRadius + 2, 0);
        Sfx?.Play("stone");
        ulong now = Time.GetTicksMsec();
        if (now - _fallToastAt < 1500 && _fallToastAt != 0) return;
        _fallToastAt = now;
        bool weak = Tech.State("dash") == TechniqueState.Weakened;
        bool tooWide = weak && Tech.Data.Dash.Weak.Distance - 2 * FootRadius < Mathf.Min(c.GapWorld.Size.X, c.GapWorld.Size.Y);
        Hud.Toast(CrossingData.FallText + (tooWide ? " " + CrossingData.ShortText : ""));
    }

    // a long step that landed whole on the other bank
    private void OnCrossed(Crossing c, int side)
    {
        if (Tech.State("dash") != TechniqueState.Weakened || Tech.Data.Dash.Mastery is not { Goal: > 0 } m) return;
        if (Mastery.Of("dash") >= m.Goal) return;
        if (!Mastery.Armed(c.Def.Id, side))
        {
            ulong now = Time.GetTicksMsec();
            if (now - _bankToastAt > 6000 || _bankToastAt == 0) { _bankToastAt = now; Hud.Toast("Mesmo sentido de antes: volte pelo passo à outra margem para a travessia contar de novo."); }
            return;
        }
        Mastery.Landed(c.Def.Id, side);
        Practised("dash", m);
    }

    // ------------------------------------------------------------------ the side step

    private void OnSideStepForPractice(Node2D target)
    {
        if (Tech.State("side_step") != TechniqueState.Weakened || Tech.Data.SideStep.Mastery is not { Goal: > 0 } m) return;
        if (target is IHittable h && target is IGuarded { Guarding: true }) _opening = (h.CreatureId, _masteryClock + Mathf.Max(0.1f, m.OpeningWindow));
        else _opening = ("", 0);
    }

    /// <summary>A blow (blade or Ki) that hurt <paramref name="h"/>: the opening a side step made round its guard, used once.</summary>
    private void NoteOpeningHit(IHittable h)
    {
        if (_opening.Id.Length == 0 || h.CreatureId != _opening.Id || _masteryClock > _opening.Until) return;
        _opening = ("", 0);
        if (Tech.State("side_step") != TechniqueState.Weakened || Tech.Data.SideStep.Mastery is not { Goal: > 0 } m) return;
        Practised("side_step", m);
    }

    // ------------------------------------------------------------------ the count and the mastery

    private void Practised(string id, TechniqueMastery m)
    {
        if (Mastery.Of(id) >= m.Goal) return;
        int n = Mastery.Add(id, m.Goal);
        string name = Tech.Data.Get(id).Name;
        Hud.Toast($"{name}: domínio {n}/{m.Goal}");
        Sfx?.Play("chime");
        if (n < m.Goal) return;
        if (RealmAllows(m)) CheckMastery(id);
        else
        {
            Hud.Toast($"{name}: o corpo já aprendeu o passo, mas o Ki ainda não o sustenta. Ele firma quando você chegar ao {RealmName(m)}.", important: true);
            AddClue("maestria-" + id, $"{name}: prática completa ({m.Goal}/{m.Goal}). Firma no {RealmName(m)}.", Player.GlobalPosition);
        }
    }

    private bool RealmAllows(TechniqueMastery m) => m.Realm.Length == 0 || Realm.Index >= Realms.IndexOf(m.Realm);

    private string RealmName(TechniqueMastery m) => m.Realm.Length == 0 ? "" : Realms.At(Realms.IndexOf(m.Realm)).Name;

    /// <summary>
    /// The practised technique back to full when the count is complete and the realm allows it (called on each count, after
    /// a breakthrough and on load). A full technique is never touched; nothing ever goes back to weakened.
    /// </summary>
    private void CheckMastery(string id)
    {
        if (Tech.State(id) != TechniqueState.Weakened || Tech.Data.Get(id).Mastery is not { Goal: > 0 } m) return;
        if (Mastery.Of(id) < m.Goal || !RealmAllows(m)) return;
        string name = Tech.Data.Get(id).Name;
        string before = StepLine(id, Tech.Data.Get(id).Weak);
        Tech.Set(id, TechniqueState.Full);
        foreach (var b in Book.Where(b => b.Tech == id)) b.State = "Plena";
        Hud.Banner($"{name} dominado", 3.0f);
        Hud.Toast($"{name}: {before} → {StepLine(id, Tech.Data.Get(id).Full)}", important: true);
        AddClue("maestria-" + id, $"{name} dominado pelo uso: {m.Changes}", Player.GlobalPosition);
        Sfx?.Play("learn");
    }

    private void CheckAllMastery() { foreach (var id in PracticedTechs.Split(',')) CheckMastery(id); }

    private static string StepLine(string id, TechniqueParams p) => id == "dash"
        ? $"{p.Distance:0} px, {p.KiCost:0} Ki + {p.VigorCost:0} vigor"
        : $"{p.Angle:0}°, {p.KiCost:0} Ki + {p.VigorCost:0} vigor";

    // ------------------------------------------------------------------ the prize

    private void TakeFragment(Crossing c)
    {
        var f = CrossingData.Fragment;
        c.PrizeThere = false;
        c.QueueRedraw();
        if (!World.State.MarkCollected(f.Id)) return; // once per journey
        Stats.BonusMaxKi = f.MaxKi;
        ApplyStats();
        Ki = Mathf.Min(Stats.MaxKi, Ki + f.MaxKi);
        Hud.Banner(f.Name, 2.6f);
        Hud.Toast(f.Taken.Replace("{ki}", f.MaxKi.ToString("0")), important: true);
        if (!Book.Any(b => b.Name == f.Page))
            Book.Add(new BookEntry { Name = f.Page, Kind = "fragmento", Key = "—", Where = $"No alto da {c.Def.Name}, além do vão que só o passo pleno vence. Ki máximo +{f.MaxKi:0}, para sempre.", State = "" });
        AddClue("fragmento-ki", $"{f.Name} tomado no alto da {c.Def.Name}: Ki máximo +{f.MaxKi:0}.", Player.GlobalPosition);
        Sfx?.Play("learn");
        RefreshSheet();
    }

    // ------------------------------------------------------------------ the Livro

    /// <summary>The Livro's lines of a practised technique: the correct execution, the progress, the next effect, what changed.</summary>
    public List<string> MasteryLines(string id)
    {
        var l = new List<string>();
        var m = Tech.Data.Get(id).Mastery;
        if (m == null || m.Goal <= 0) return l;
        int n = Mastery.Of(id);
        switch (Tech.State(id))
        {
            case TechniqueState.Weakened:
                l.Add("Execução correta: " + Bindings.F(m.Practice));
                l.Add($"Domínio: {n}/{m.Goal}" + (m.Realm.Length > 0 ? $" · firma no {RealmName(m)}" : ""));
                if (n >= m.Goal && !RealmAllows(m)) l.Add($"O corpo já aprendeu: falta o {RealmName(m)}.");
                l.Add("Ao dominar: " + m.Changes);
                break;
            case TechniqueState.Full when n >= m.Goal:
                l.Add($"Dominado pelo uso ({m.Goal}/{m.Goal}): " + m.Changes);
                break;
            case TechniqueState.Sealed:
                l.Add("A prática começa quando a técnica voltar.");
                break;
        }
        return l;
    }

    // ------------------------------------------------------------------ the laboratory's demonstration

    /// <summary>
    /// The level-100 map's demonstration, apart from the campaign (its own file, erased at each start): both crossings by the
    /// clearing, both steps weakened three executions from the goal, the body already in the Refinamento de Ki.
    /// </summary>
    private void SetupMasteryDemo()
    {
        foreach (var id in PracticedTechs.Split(','))
        {
            Tech.Set(id, TechniqueState.Weakened);
            foreach (var b in Book.Where(b => b.Tech == id)) b.State = "Enfraquecida";
            if (Tech.Data.Get(id).Mastery is { Goal: > 0 } m) Mastery.Counts[id] = System.Math.Max(0, m.Goal - 3);
        }
        Mastery.Banks.Clear();
        Realm.Index = Realms.IndexOf("refinamento_ki");
        ApplyRealm();
        Hud.Toast(Bindings.F("Demonstração das travessias: Passo Lateral e Passo longo enfraquecidos, a 3 execuções do domínio. A vala fica ao norte; a escarpa, ao sul."));
    }
}
