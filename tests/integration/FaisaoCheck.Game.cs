using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using SpiritOfMurin.Characters;
using SpiritOfMurin.Creatures;
using SpiritOfMurin.Elements;
using SpiritOfMurin.Plains;
using SpiritOfMurin.Save;

namespace SpiritOfMurin.Tests;

/// <summary>
/// T08a phases through the real Planície (each its own run, <c>--seed=N</c>):
/// <list type="bullet">
/// <item><c>fuga</c>: approaching walking, the sentinel raises its neck at the alert distance; the others keep pecking for the
/// signal's time, then run, then take off and fly to the trees; times measured against the data. Sneaking stops short of it.</item>
/// <item><c>foco</c>: a pheasant on the ground takes the focus (Space) with name and level; once it flies the focus ends; the
/// ambient flocks in the sky never take it.</item>
/// <item><c>caca</c>: one sabre cut fells a bird; its carcass gives feathers (by hand) and bird meat, once each.</item>
/// <item><c>raro</c>: the Cauda-de-Fogo follows the flock's draw (seed and place); its carcass gives the rare feathers.</item>
/// <item><c>persiste</c> then <c>persiste2</c>: leaving the block and coming back, then meditating and continuing, the flock
/// keeps its size and its rare bird; the dead bird stays a carcass.</item>
/// <item><c>oldsave</c>: the journey from before the Ki loads; the flock is there.</item>
/// </list>
/// </summary>
public partial class FaisaoCheck
{
    private const string Fixture = "res://tests/fixtures/saves/jornada_antes_do_ki.json";

    private SaveData Journey(bool sabre) => new()
    {
        Region = "planicie", Phase = "planicie", Seed = _seed, Spot = new[] { 16f, 16f }, LossApplied = true, Health = 10, Vigor = 60, Ki = 100, Level = 2,
        Inventory = { new SavedItem { Id = "faca_pedra", Count = 1 }, new SavedItem { Id = "sabre_ferro", Count = 1 } },
        Equipped = sabre ? "sword" : "knife", EquippedItem = sabre ? "sabre_ferro" : "faca_pedra", Hour = 9,
    };

    // walks toward a point holding the direction keys until the condition holds (or the frames run out)
    private async Task WalkUntil(Vector2 to, System.Func<bool> stop, int maxFrames = 400, bool sneak = false)
    {
        if (sneak) KeyEv(Key.Shift, true);
        Key? held = null;
        for (int i = 0; i < maxFrames && !stop(); i++)
        {
            Vector2 d = to - P.GlobalPosition;
            Key k = Mathf.Abs(d.X) > Mathf.Abs(d.Y) ? (d.X > 0 ? Key.D : Key.A) : (d.Y > 0 ? Key.S : Key.W);
            if (held != k) { if (held is { } h) KeyEv(h, false); KeyEv(k, true); held = k; await Flush(); }
            await Phys(1);
        }
        if (held is { } hh) KeyEv(hh, false);
        if (sneak) KeyEv(Key.Shift, false);
        await Flush(); await Phys(2);
    }

    // a point near <paramref name="around"/> with no animal within the focus radius (the ambient-flock check)
    private Vector2 QuietSpot(Vector2 around)
    {
        foreach (var off in new[] { new Vector2(-600, 200), new Vector2(600, 200), new Vector2(-600, -300), new Vector2(0, 600), new Vector2(0, -600), new Vector2(900, -200) })
        {
            var at = around + off;
            if (!GetTree().GetNodesInGroup("creatures").OfType<IHittable>().Any(h => h.GlobalPosition.DistanceTo(at) < _g.FocusRadius * 1.3f)) return at;
        }
        return around + new Vector2(-1500, 0);
    }

    // walks up to a bird (sneaking, just outside its hearing), faces it and cuts once — no focus, so a boar nearby is not chosen instead
    private async Task CutBird(Pheasant bird)
    {
        // come from outside the flock (away from its middle), so the walk does not pass by the others first
        var others = bird.Flock?.Birds.Where(b => b != bird && IsInstanceValid(b)).ToList() ?? new List<Pheasant>();
        Vector2 mid = others.Count > 0 ? others.Aggregate(Vector2.Zero, (a, b) => a + b.GlobalPosition) / others.Count : bird.GlobalPosition + Vector2.Left;
        Vector2 outside = (bird.GlobalPosition - mid).LengthSquared() > 1 ? (bird.GlobalPosition - mid).Normalized() : Vector2.Left;
        float near = PheasantSettings.Current.AlertSneak + 2;
        // a bush or a rock may block the way: try from outside, then from the four sides, until the bird is within reach
        foreach (var dir in new[] { outside, Vector2.Left, Vector2.Right, Vector2.Up, Vector2.Down })
        {
            if (!IsInstanceValid(bird)) return;
            await Teleport(bird.GlobalPosition + dir * 150);
            await WalkUntil(bird.GlobalPosition, () => P.GlobalPosition.DistanceTo(bird.GlobalPosition) <= near, sneak: true);
            if (P.GlobalPosition.DistanceTo(bird.GlobalPosition) <= near + 4 || bird.Flock?.Brain.Phase != FlockPhase.Feeding) break;
        }
        P.Face(bird.GlobalPosition - P.GlobalPosition);
        LastCut = $"dist {P.GlobalPosition.DistanceTo(bird.GlobalPosition):0} px, olhando {P.Facing.Angle() * 57.3f:0}° (ave a {(bird.GlobalPosition - P.GlobalPosition).Angle() * 57.3f:0}°)";
        bool live = false;
        KeyEv(Key.J, true); await Flush();
        for (int i = 0; i < 12 && IsInstanceValid(bird); i++) { await Phys(1); if (P.BladeArea() is { Phase: 1 } ba && IsInstanceValid(bird)) { live = true; LastCut += $", lâmina viva r={ba.Radius:0} dir {ba.Dir.Angle() * 57.3f:0}° dist {P.GlobalPosition.DistanceTo(bird.GlobalPosition):0} foco {(_g.Focused as Node)?.Name ?? "nenhum"} arco {Player.InBladeArc(P.GlobalPosition, ba.Dir, ba.Radius, P.CutArcDegrees, bird.GlobalPosition, bird.BodyRadius)} perto: {string.Join(",", GetTree().GetNodesInGroup("creatures").OfType<IHittable>().Where(h => h.GlobalPosition.DistanceTo(P.GlobalPosition) < 80).Select(h => h.Kind + "@" + h.GlobalPosition.DistanceTo(P.GlobalPosition).ToString("0")))}"; break; } }
        KeyEv(Key.J, false); await Flush();
        if (!live) LastCut += ", a lâmina não ficou viva";
        await Phys(10);
        LastCut += IsInstanceValid(bird) ? $", depois: vida {bird.HealthExact:0.0}, atingível {bird.CanBeHit}, visível {bird.Visible}, altura {bird.Height:0}, dist {P.GlobalPosition.DistanceTo(bird.GlobalPosition):0}" : ", depois: a ave saiu da cena";
    }

    private string LastCut = "";

    private async Task FleePhase()
    {
        await Open(PlainsGame.StartMode.Continue, Journey(false));
        var f = StartFlock();
        if (f == null) { Check("NOT ASSESSED: no flock near the start", false); return; }
        var s = PheasantSettings.Current;
        // sneaking (Shift) up to just outside the sneaking distance: nothing happens
        await Teleport(f.Sentinel!.GlobalPosition + new Vector2(-150, 0));
        await WalkUntil(f.Sentinel.GlobalPosition, () => P.GlobalPosition.DistanceTo(f.Sentinel!.GlobalPosition) <= s.AlertSneak + 8, sneak: true);
        await Phys(30);
        Check($"sneaking up to {P.GlobalPosition.DistanceTo(f.Sentinel!.GlobalPosition):0} px (Shift) does not alarm the flock (sneak distance {s.AlertSneak})", f.Brain.Phase == FlockPhase.Feeding, f.Brain.Phase.ToString());
        // back off, then walk in
        await Teleport(f.Sentinel.GlobalPosition + new Vector2(-150, 0));
        await Phys(20);
        var sentinel = f.Sentinel!;
        float alertAt = -1;
        await WalkUntil(sentinel.GlobalPosition, () => { if (f.Brain.Phase != FlockPhase.Feeding && alertAt < 0) alertAt = P.GlobalPosition.DistanceTo(sentinel.GlobalPosition); return alertAt >= 0; });
        Check($"walking, the sentinel notices you at about {s.AlertWalk} px ({alertAt:0} px)", alertAt > 0 && alertAt <= s.AlertWalk + 4 && alertAt >= s.AlertWalk - 12, $"{alertAt:0}");
        // the timeline, frame by frame: the sentinel's neck, the others pecking, the run, the flight
        float dt = 1f / Engine.PhysicsTicksPerSecond, t = 0, runAt = -1, flyAt = -1, searchAt = -1;
        bool othersStill = true, neckUp = false, rose = false;
        await Shot("02-sentinela-alerta");
        bool shotRun = false, shotFly = false;
        for (int i = 0; i < 600 && searchAt < 0; i++)
        {
            await Phys(1); t += dt;
            var ph = f.Brain.Phase;
            if (ph == FlockPhase.Alert)
            {
                neckUp |= sentinel.Fase == FaisaoFase.Sentinela;
                othersStill &= f.Birds.Where(b => b != sentinel).All(b => b.Fase is FaisaoFase.Bicando or FaisaoFase.Andando);
            }
            if (ph == FlockPhase.Run && runAt < 0) runAt = f.Brain.SinceAlert; // the flock's own clock since the alert (physics time)
            if (ph == FlockPhase.Run && !shotRun && f.Brain.T > 0.15f) { shotRun = true; await Shot("03-correm"); }
            if (ph == FlockPhase.Flight && flyAt < 0) flyAt = f.Brain.SinceAlert;
            if (ph == FlockPhase.Flight) { rose |= f.Birds.Any(b => b.Height > s.FlightHeight * 0.5f); if (!shotFly && f.Brain.T > 0.4f) { shotFly = true; await Shot("04-voam"); } }
            if (ph is FlockPhase.Search or FlockPhase.Approach) searchAt = f.Brain.SinceAlert;
        }
        Check("the sentinel raises its neck (the tell)", neckUp);
        Check("…while the others keep pecking (no one runs during the signal)", othersStill);
        Check($"the run starts after the signal ({s.SignalSeconds:0.00} s): {runAt:0.00} s", runAt >= s.SignalSeconds - 2 * dt && runAt <= s.SignalSeconds + 3 * dt, $"{runAt:0.000}");
        Check($"the take-off follows the run ({s.RunSeconds:0.00} s later): {flyAt - runAt:0.00} s", flyAt > runAt && Mathf.Abs(flyAt - runAt - s.RunSeconds) <= 3 * dt, $"{flyAt - runAt:0.000}");
        Check($"they rise and fly off, still present and seeking ground after {s.FlightSeconds:0.0} s of flight", f.Birds.Contains(sentinel) && rose && searchAt > flyAt && Mathf.Abs(searchAt - flyAt - s.FlightSeconds) <= 4 * dt, $"{searchAt - flyAt:0.00}");
    }

    private async Task FocusPhase()
    {
        await Open(PlainsGame.StartMode.Continue, Journey(false));
        var f = StartFlock();
        if (f == null) { Check("NOT ASSESSED: no flock near the start", false); return; }
        var s = PheasantSettings.Current;
        // the ambient flocks first, far from the pheasants: they never take the focus
        await Teleport(QuietSpot(f.GlobalPosition)); await Phys(10);
        _g.Flocks.Flock(); _g.Flocks.Flock(); await Phys(20);
        await Tap(Key.Space);
        Check($"the ambient flocks in the sky ({_g.Flocks.Count} birds) never take the focus", _g.Flocks.Count > 0 && _g.Focused == null, _g.Focused?.Kind ?? "");
        // sneak close to the flock and focus a bird on the ground
        await Teleport(f.Sentinel!.GlobalPosition + new Vector2(-150, 0));
        await WalkUntil(f.Sentinel.GlobalPosition, () => P.GlobalPosition.DistanceTo(f.Sentinel!.GlobalPosition) <= 60, sneak: true);
        await Tap(Key.Space); await Phys(3);
        Check("a pheasant on the ground takes the focus (Space) with its name and level", _g.Focused is Pheasant && _g.Hud.FocusText.Contains("Faisão") && _g.Hud.FocusText.Contains("Nv"), _g.Hud.FocusText);
        await Shot("05-foco-no-faisao");
        // walking in, the flock flies: the focus ends when the bird leaves the ground
        await WalkUntil(f.GlobalPosition, () => f.Brain.Phase == FlockPhase.Flight, 300);
        bool endedFlying = false;
        for (int i = 0; i < 120 && !endedFlying; i++) { await Phys(1); endedFlying = _g.Focused == null; }
        Check($"when it flies (higher than {s.FocusMaxHeight} px) the focus ends", endedFlying);
        // a bird still on the ground but out of reach also drops the focus
        await Open(PlainsGame.StartMode.Continue, Journey(false));
        f = StartFlock()!;
        await Teleport(f.Sentinel!.GlobalPosition + new Vector2(-150, 0));
        await WalkUntil(f.Sentinel.GlobalPosition, () => P.GlobalPosition.DistanceTo(f.Sentinel!.GlobalPosition) <= PheasantSettings.Current.AlertSneak + 2, sneak: true);
        // T08c: a grasshopper's tuft may stand beside the flock, and Space focuses the nearest animal: the others step aside here
        var aside = GetTree().GetNodesInGroup("creatures").OfType<Node2D>().Where(n => n is not Pheasant && n.GlobalPosition.DistanceTo(P.GlobalPosition) < _g.FocusRadius * 1.5f).ToList();
        foreach (var n in aside) { n.ProcessMode = ProcessModeEnum.Disabled; n.Visible = false; n.RemoveFromGroup("creatures"); }
        GD.Print($"foco: postos de lado [{string.Join(", ", aside.Select(n => n is IHittable h ? h.CreatureId : (string)n.Name))}]");
        await Tap(Key.Space); await Phys(3);
        bool had = _g.Focused is Pheasant;
        string first = _g.Focused?.CreatureId ?? "nada";
        await Teleport(f.GlobalPosition + new Vector2(-_g.FocusRadius * 1.6f, 0)); await Phys(6);
        Check("out of reach the focus ends too", had && _g.Focused == null, $"focado primeiro: {first}; depois: {_g.Focused?.CreatureId ?? "nada"}");
    }

    private async Task HuntPhase()
    {
        await Open(PlainsGame.StartMode.Continue, Journey(true));
        var f = StartFlock();
        if (f == null) { Check("NOT ASSESSED: no flock near the start", false); return; }
        var target = f.Sentinel!;
        string info = $"fase {f.Brain.Phase}";
        await CutBird(target);
        var carcass = _g.World.Objects.GetChildren().OfType<Carcass>().FirstOrDefault(c => c.Kind == "pheasant");
        Check("one sabre cut (2 damage) fells a pheasant on the ground", carcass != null && _g.World.State.CarcassAt(carcass.CreatureId) != null, carcass == null ? "não caiu: " + info + "; " + LastCut : carcass.CreatureId);
        if (carcass == null) return;
        Check("…and the flock flies off", f.Brain.Phase is FlockPhase.Run or FlockPhase.Flight or FlockPhase.Search or FlockPhase.Approach, f.Brain.Phase.ToString());
        await Shot("06-carcaca");
        await Teleport(carcass.GlobalPosition + new Vector2(-8, 4));
        while (_g.Interactables().FirstOrDefault() is not Carcass && _g.Interactables().Count > 1) await Tap(Key.E);
        var first = _g.Interactables().OfType<Carcass>().FirstOrDefault() ?? carcass;
        carcass = first;
        bool rareOne = first.Rare;
        string feather = rareOne ? "penas_cauda_de_fogo" : "penas_faisao";
        int want = rareOne ? PheasantSettings.Current.RareFeathers : PheasantSettings.Current.Feathers;
        string cid = first.CreatureId;
        int pf = _g.Inventory.Count(feather);
        await Tap(Key.E);
        Check($"E takes the feathers by hand ({want} {(rareOne ? "Penas de Cauda-de-Fogo — this one is the rare bird" : "Penas de Faisão")})", _g.Inventory.Count(feather) == pf + want);
        int meat = _g.Inventory.Count("carne_ave");
        await Tap(Key.E);
        Check("E takes the bird meat", _g.Inventory.Count("carne_ave") > meat);
        await Phys(3);
        Check("once each: both parts of that carcass are taken and it is gone", _g.World.State.IsPartTaken(cid, "feathers") && _g.World.State.IsPartTaken(cid, "meat") && (!IsInstanceValid(carcass) || carcass.IsQueuedForDeletion()));
        // leaving and coming back does not bring that carcass (or its parts) back
        Vector2 home = f.GlobalPosition; // the flock node goes when the block unloads
        await Teleport(home + new Vector2(3000, 0)); await Phys(20);
        await Teleport(home + new Vector2(-150, 0)); await Phys(20);
        Check("…and coming back to the block it does not return", !_g.World.Objects.GetChildren().OfType<Carcass>().Any(c => c.CreatureId == cid && !c.IsQueuedForDeletion()));
        Check("bird meat roasts at the campfire (recipe 'assar_ave')", _g.Catalog.Recipes.Any(r => r.Output == "carne_ave_assada" && r.Station == "fogueira"));
    }

    private async Task RarePhase()
    {
        await Open(PlainsGame.StartMode.Continue, Journey(true));
        var s = PheasantSettings.Current;
        // the draw is by flock (place + seed): look through this seed's flocks for one with a Cauda-de-Fogo
        var ids = new List<(string Id, Vector2 At)>();
        for (int ty = -40; ty <= 40; ty++) for (int tx = -40; tx <= 40; tx++) foreach (var ft in _g.Gen.FeaturesAt(tx, ty)) if (ft.Kind == FeatureKind.PheasantFlock) ids.Add((ft.Id, ft.Position));
        var rares = ids.Where(x => PheasantFlockBrain.RareIndex(s, _seed, x.Id) >= 0).ToList();
        Check($"seed {_seed}: {rares.Count} of {ids.Count} flocks near the start have a Cauda-de-Fogo (chance {s.RareChance:0%} per flock)", ids.Count > 0);
        Check("the draw is fixed: the same flock gives the same answer every time", ids.All(x => PheasantFlockBrain.RareIndex(s, _seed, x.Id) == PheasantFlockBrain.RareIndex(s, _seed, x.Id) && PheasantFlockBrain.Size(s, _seed, x.Id) == PheasantFlockBrain.Size(s, _seed, x.Id)));
        if (rares.Count == 0) { Check("NOT ASSESSED: no rare flock within 40 tiles for this seed (try the other seed)", false); return; }
        var (rid, rat) = rares.OrderBy(x => x.At.DistanceTo(_g.Gen.StartPixel)).First();
        await Teleport(rat + new Vector2(-220, 0)); await Phys(20);
        var f = Flocks().FirstOrDefault(x => x.FlockId == rid);
        Check("the rare flock is built in the world with the drawn bird", f != null && f.RareIndex == PheasantFlockBrain.RareIndex(s, _seed, rid) && f.Birds.Count(b => b.Rare) == 1);
        if (f == null) return;
        var bird = f.Birds.First(b => b.Rare);
        await Teleport(bird.GlobalPosition + new Vector2(-150, 0)); await Phys(10);
        await Shot("07-cauda-de-fogo");
        await CutBird(bird);
        var c = _g.World.Objects.GetChildren().OfType<Carcass>().FirstOrDefault(x => x.CreatureId == bird.CreatureId);
        Check("the Cauda-de-Fogo falls to one cut", c != null && c.Rare, LastCut);
        if (c == null) return;
        await Teleport(c.GlobalPosition + new Vector2(-8, 4));
        while (_g.Interactables().FirstOrDefault() is not Carcass && _g.Interactables().Count > 1) await Tap(Key.E);
        await Tap(Key.E);
        Check($"its carcass gives the rare feathers ({s.RareFeathers} Penas de Cauda-de-Fogo)", _g.Inventory.Count("penas_cauda_de_fogo") == s.RareFeathers);
    }

    private async Task PersistPhase()
    {
        await Open(PlainsGame.StartMode.Continue, Journey(true));
        var f = StartFlock();
        if (f == null) { Check("NOT ASSESSED: no flock near the start", false); return; }
        string fid = f.FlockId; int size = f.Size, rare = f.RareIndex;
        Vector2 home = f.GlobalPosition;
        // leave the block and come back
        await Teleport(home + new Vector2(3000, 0)); await Phys(30);
        Check("leaving the block unloads the flock", !Flocks().Any(x => x.FlockId == fid));
        await Teleport(home + new Vector2(-200, 0)); await Phys(30);
        var back = Flocks().FirstOrDefault(x => x.FlockId == fid);
        Check($"coming back: the same flock, {size} birds, the same rare bird ({rare})", back != null && back.Size == size && back.RareIndex == rare);
        if (back == null) return;
        // fell one bird, then meditate (the journey is written)
        var bird = back.Birds.First();
        await CutBird(bird);
        string deadId = bird.CreatureId;
        Check("a bird fell", _g.World.State.CarcassAt(deadId) != null, $"{bird.CreatureId}");
        var mat = _g.World.Objects.GetChildren().OfType<MeditationMat>().First();
        await Teleport(mat.GlobalPosition + new Vector2(-8, 4));
        while (_g.Interactables().FirstOrDefault() is not MeditationMat && _g.Interactables().Count > 1) await Tap(Key.E);
        await Tap(Key.E);
        var (st, d) = SaveGame.Read(SavePath);
        Check("meditating writes the journey", st == SaveStatus.Ok && d!.Dead.ContainsKey(deadId));
        using (var fl = Godot.FileAccess.Open("user://teste_faisao_flock.txt", Godot.FileAccess.ModeFlags.Write)) fl.StoreString($"{fid}|{size}|{rare}|{deadId}");
    }

    private async Task PersistResume()
    {
        if (!Godot.FileAccess.FileExists("user://teste_faisao_flock.txt")) { Check("NOT ASSESSED: run --phase=persiste first", false); return; }
        var parts = Godot.FileAccess.GetFileAsString("user://teste_faisao_flock.txt").Split('|');
        string fid = parts[0], deadId = parts[3]; int size = int.Parse(parts[1]), rare = int.Parse(parts[2]);
        await Open(PlainsGame.StartMode.Continue);
        var f = Flocks().FirstOrDefault(x => x.FlockId == fid);
        if (f == null) { await Teleport(_g.Gen.StartPixel); await Phys(20); f = Flocks().FirstOrDefault(x => x.FlockId == fid); }
        Check($"Continuar: the same flock ({size} birds, rare bird {rare})", f != null && f.Size == size && f.RareIndex == rare);
        if (f == null) return;
        await Phys(5);
        int dead = Enumerable.Range(0, size).Count(i => _g.World.State.CarcassAt(f.BirdId(i)) != null);
        Check("…the birds that fell are carcasses, the others are alive", dead >= 1 && f.Birds.Count == size - dead && _g.World.Objects.GetChildren().OfType<Carcass>().Any(c => c.CreatureId == deadId), $"{dead} caídos, {f.Birds.Count} vivos de {size}");
    }

    private async Task OldSave()
    {
        string old = Godot.FileAccess.GetFileAsString(Fixture);
        Check("the fixture is there", old.Length > 0);
        using (var f = Godot.FileAccess.Open(SavePath, Godot.FileAccess.ModeFlags.Write)) f.StoreString(old);
        await Open(PlainsGame.StartMode.Continue);
        await Teleport(_g.Gen.StartPixel); await Phys(20);
        Check("a journey from before T08a loads and its world has the flock of the Campos das Tocas", StartFlock() is { Size: >= 3 });
    }

    private async Task Video()
    {
        await Open(PlainsGame.StartMode.Continue, Journey(false));
        var f = StartFlock();
        if (f == null) { Check("NOT ASSESSED: no flock near the start", false); return; }
        await Teleport(f.Sentinel!.GlobalPosition + new Vector2(-170, 6));
        await Phys(150); // watching the flock feed
        await WalkUntil(f.Sentinel.GlobalPosition, () => f.Brain.Phase != FlockPhase.Feeding, 400);
        var birds = f.Birds.ToArray();
        bool flew = false;
        for (int i = 0; i < 260 && f.Birds.Count > 0; i++)
        {
            await Phys(1);
            flew |= f.Brain.Phase == FlockPhase.Flight;
        }
        await Phys(30);
        Check("the take went through (the flock seen, then the whole flight)", flew && f.Birds.SequenceEqual(birds));
    }
}
