using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using SpiritOfMurin.Characters;
using SpiritOfMurin.Creatures;
using SpiritOfMurin.Game;
using SpiritOfMurin.Plains;
using SpiritOfMurin.Save;

namespace SpiritOfMurin.Tests;

/// <summary>
/// T08c phases through the real Planície (each its own run, <c>--seed=N</c>; assist off; <c>user://teste_insetos.json</c>):
/// <list type="bullet">
/// <item><c>habitat</c>: tufts with a grasshopper in the bushes' tall grass, the guaranteed one past the Campos das Tocas;
/// the clearing and the earlier encounters (campfire, mat, burrows, boar, pheasants, viper, turtle) still there.</item>
/// <item><c>gafanhoto</c>: walking in, it folds at the alert distance; the spot is fixed after its time (the glint); the
/// jump's shadow runs on the straight line to the landing; the landing hits once.</item>
/// <item><c>erra</c>: stepping out of the line once the spot is fixed, it misses and lies tipped over; a cut then lands
/// (the counter); every cut logs the target meant, the one hit, the distance, the direction and anything on the way.</item>
/// <item><c>diagonal</c>: the same reading walking in on the game's diagonal, stepping out on the other diagonal.</item>
/// <item><c>volta</c>: after a jump, walking out of its ground, it hops back into its tuft.</item>
/// <item><c>louva</c>: the Louva-a-Deus Jade (a real rare tuft): guard, windup, 1st strike (its own contact), the pause,
/// 2nd strike (its own contact), the opening (a cut lands).</item>
/// <item><c>aparo</c>: the Aparo (U) held at each strike holds both (no Vida lost, pushed back, longer opening); pressed
/// too early it does not; a step out during the pause dodges the 2nd strike.</item>
/// <item><c>coleta</c>: the grasshopper's carcass gives the Quitina Leve (blade, Esfolar) and the Pata Serrilhada (by hand),
/// once each; the leg equips as a blade; beside an herb the carcass is one choice in the T06 list.</item>
/// <item><c>raro</c>: 5% per individual over many places, fixed; the rare tuft builds a mantis every time; its carcass gives
/// the Quitina de Jade and the Lâmina de Jade.</item>
/// <item><c>persiste</c> then <c>persiste2</c>: leaving the block, coming back, writing and continuing the journey: the
/// carcass keeps only what was not taken, the rare stays the rare.</item>
/// <item><c>oldsave</c>: the journey from before the Ki loads; the guaranteed grasshopper is there.</item>
/// <item><c>video</c>: <c>--out=gafanhoto</c> (the miss and the counter) or <c>--out=louva</c> (the whole sequence, parried).</item>
/// </list>
/// </summary>
public partial class InsetosCheck
{
    private const string SavePath = "user://teste_insetos.json";
    private const string Fixture = "res://tests/fixtures/saves/jornada_antes_do_ki.json";
    private PlainsGame _g = null!;
    private Player P => _g.Player;
    private PlainsHud Hud => _g.Hud;

    private async Task Phys(int n) { for (int i = 0; i < n; i++) await ToSignal(GetTree(), SceneTree.SignalName.PhysicsFrame); }
    private async Task Flush() => await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
    private static void KeyEv(Key k, bool down) => Input.ParseInputEvent(new InputEventKey { PhysicalKeycode = k, Keycode = k, Pressed = down });
    private async Task Tap(Key k) { KeyEv(k, true); await Flush(); await Phys(2); KeyEv(k, false); await Flush(); await Phys(1); }
    private float Dt => 1f / Engine.PhysicsTicksPerSecond;

    private SaveData Journey(float hour = 12, params (string Id, int Count)[] extra)
    {
        var d = new SaveData
        {
            Region = "planicie", Phase = "planicie", Seed = _seed, Spot = new[] { 16f, 16f }, LossApplied = true, Health = 10, Vigor = 60, Ki = 100, Level = 3,
            Inventory = { new SavedItem { Id = "faca_pedra", Count = 1 }, new SavedItem { Id = "sabre_ferro", Count = 1 } },
            Equipped = "sword", EquippedItem = "sabre_ferro", Hour = hour,
        };
        foreach (var (id, n) in extra) d.Inventory.Add(new SavedItem { Id = id, Count = n });
        return d;
    }

    private async Task Open(PlainsGame.StartMode mode, SaveData? write = null)
    {
        if (write != null) SaveGame.Write(SavePath, write); else if (mode == PlainsGame.StartMode.New) SaveGame.Erase(SavePath);
        _g = GD.Load<PackedScene>("res://src/Plains/Plains.tscn").Instantiate<PlainsGame>();
        _g.SavePath = SavePath; _g.ShowIntro = false; _g.Start = mode; _g.Seed = _seed;
        AddChild(_g);
        await Phys(40);
        _g.Sky.Hour = 12; // the hot hours: the grasshoppers defend their tufts
        P.Hurt += _ => _hurts++;
    }

    private int _hurts;

    private async Task Teleport(Vector2 at) { P.GlobalPosition = at; P.GetNode<Camera2D>("Camera").ResetSmoothing(); await Phys(8); }

    private async Task Shot(string name)
    {
        if (_shots.Length == 0) return;
        DirAccess.MakeDirRecursiveAbsolute(ProjectSettings.GlobalizePath(_shots));
        await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
        GetViewport().GetTexture().GetImage().SavePng($"{_shots}/{name}.png"); // the game's own picture, never the desktop
    }

    private static readonly (Key Key, Vector2 Dir)[] Arrows = { (Key.D, Vector2.Right), (Key.A, Vector2.Left), (Key.S, Vector2.Down), (Key.W, Vector2.Up) };

    // walks toward a point holding the direction keys (one axis, or both when diagonal) until the condition holds
    private async Task WalkUntil(Vector2 to, System.Func<bool> stop, int maxFrames = 400, bool diagonal = false)
    {
        var held = new HashSet<Key>();
        for (int i = 0; i < maxFrames && !stop(); i++)
        {
            Vector2 d = to - P.GlobalPosition;
            var want = new HashSet<Key>();
            if (diagonal && Mathf.Abs(d.X) > 2 && Mathf.Abs(d.Y) > 2) { want.Add(d.X > 0 ? Key.D : Key.A); want.Add(d.Y > 0 ? Key.S : Key.W); }
            else want.Add(Mathf.Abs(d.X) > Mathf.Abs(d.Y) ? (d.X > 0 ? Key.D : Key.A) : (d.Y > 0 ? Key.S : Key.W));
            foreach (var k in held.Except(want).ToList()) { KeyEv(k, false); held.Remove(k); }
            foreach (var k in want.Except(held).ToList()) { KeyEv(k, true); held.Add(k); }
            await Flush();
            await Phys(1);
        }
        foreach (var k in held) KeyEv(k, false);
        foreach (var a in new[] { "move_left", "move_right", "move_up", "move_down" }) Input.ActionRelease(a); // stops at the next physics frame, not the next drawn one
        await Flush(); await Phys(2);
    }

    // holds one or two keys for some frames
    private async Task Hold(Key[] keys, int frames) { foreach (var k in keys) KeyEv(k, true); await Flush(); await Phys(frames); foreach (var k in keys) KeyEv(k, false); await Flush(); }

    // the keys that move most nearly along a direction (two of them on a diagonal)
    private static Key[] KeysFor(Vector2 dir)
    {
        var k = new List<Key>();
        if (Mathf.Abs(dir.X) > 0.38f) k.Add(dir.X > 0 ? Key.D : Key.A);
        if (Mathf.Abs(dir.Y) > 0.38f) k.Add(dir.Y > 0 ? Key.S : Key.W);
        return k.ToArray();
    }

    /// <summary>
    /// Faces a creature and cuts once, and logs it so a collision fault can be told from a cut that met another animal: the
    /// target meant, what was actually hit (every creature's health before and after), the distance and the direction,
    /// and any creature lying on the way. True when the target lost health.
    /// </summary>
    private async Task<bool> CutLogged(IHittable target, string why)
    {
        var meant = (Node2D)target;
        Vector2 dir = meant.GlobalPosition - P.GlobalPosition;
        float dist = dir.Length();
        var before = GetTree().GetNodesInGroup("creatures").OfType<IHittable>().Where(h => IsInstanceValid((Node)h)).ToDictionary(h => h.CreatureId, h => h.HealthExact);
        var onTheWay = GetTree().GetNodesInGroup("creatures").OfType<IHittable>().Where(h => h != target && IsInstanceValid((Node)h) && Player.InBladeArc(P.GlobalPosition, dir.Normalized(), 40, 60, h.GlobalPosition, h.BodyRadius)).Select(h => h.CreatureId).ToList();
        P.Face(dir);
        KeyEv(Key.J, true); await Flush();
        for (int i = 0; i < 12; i++) { await Phys(1); if (P.BladeArea() is { Phase: 1 }) break; }
        KeyEv(Key.J, false); await Flush();
        await Phys(12);
        var hit = before.Where(kv => GetTree().GetNodesInGroup("creatures").OfType<IHittable>().FirstOrDefault(h => h.CreatureId == kv.Key) is not { } h2 || h2.HealthExact < kv.Value - 0.001f).Select(kv => kv.Key).ToList();
        bool landed = hit.Contains(target.CreatureId);
        GD.Print($"corte ({why}): alvo pretendido {target.CreatureId} · atingido [{string.Join(", ", hit)}] · distância {dist:0.0} px · direção {Mathf.RadToDeg(dir.Angle()):0}° · no caminho [{string.Join(", ", onTheWay)}]");
        return landed;
    }

    private List<Feature> FeaturesNear(FeatureKind kind, int radius) =>
        Enumerable.Range(-radius, radius * 2 + 1).SelectMany(ty => Enumerable.Range(-radius, radius * 2 + 1).SelectMany(tx => _g.Gen.FeaturesAt(tx, ty)))
            .Where(f => f.Kind == kind).OrderBy(f => f.Position.Length()).ToList();

    private GrasshopperTuft? TuftAt(Vector2 at) => _g.World.Objects.GetChildren().OfType<GrasshopperTuft>().Where(n => !n.IsQueuedForDeletion()).FirstOrDefault(n => n.GlobalPosition.DistanceTo(at) < 4);
    private Carcass? CarcassOf(string id) => _g.World.Objects.GetChildren().OfType<Carcass>().FirstOrDefault(c => c.CreatureId == id && !c.IsQueuedForDeletion());

    // true when nothing solid (trees, rocks, bushes) stands between a and b (three parallel rays, the body's width)
    private bool ClearLine(Vector2 a, Vector2 b)
    {
        var space = GetViewport().World2D.DirectSpaceState;
        Vector2 side = (b - a).Normalized().Orthogonal() * 6;
        foreach (var o in new[] { Vector2.Zero, side, -side })
        {
            var q = PhysicsRayQueryParameters2D.Create(a + o, b + o, 1);
            q.Exclude = new Godot.Collections.Array<Rid> { P.GetRid() };
            if (space.IntersectRay(q).Count > 0) return false;
        }
        return true;
    }

    /// <summary>The way the test walks in (unit vector from the tuft toward the swordsman), with a clear line.</summary>
    private Vector2 _in = Vector2.Right;

    // goes near a tuft from a direction with a clear, dry line; waits for its insect to be built
    private async Task<GrasshopperTuft?> GoToTuft(Feature f, float back = 110, bool diagonal = false, bool isolate = true)
    {
        var dirs = diagonal
            ? new[] { new Vector2(1, 1), new Vector2(-1, 1), new Vector2(1, -1), new Vector2(-1, -1) }.Select(d => d.Normalized()).ToArray()
            : new[] { Vector2.Right, Vector2.Left, Vector2.Down, Vector2.Up, new Vector2(1, 1).Normalized(), new Vector2(-1, 1).Normalized() };
        await Teleport(f.Position + dirs[0] * back);
        await Phys(6);
        foreach (var d in dirs)
        {
            var from = f.Position + d * back;
            var tile = _g.Gen.TileOfPixel(from);
            if (_g.Gen.TileAt(tile.X, tile.Y) is TileKind.Water or TileKind.Ford || !ClearLine(from, f.Position + d * 8)) continue;
            _in = d;
            await Teleport(from);
            break;
        }
        await Phys(10);
        var t = TuftAt(f.Position);
        for (int i = 0; i < 30 && (t == null || (t.Hopper == null && t.Mantis == null) || !((Node)(t.Hopper as Node ?? t.Mantis!)).IsInsideTree()); i++) { await Phys(1); t = TuftAt(f.Position); }
        if (isolate && (t?.Hopper as Node2D ?? t?.Mantis) is { } keep) Isolate(keep);
        return t;
    }

    /// <summary>
    /// Sets aside the other animals within <paramref name="radius"/> of <paramref name="keep"/> (stopped, hidden, out of the
    /// creatures' group), so the encounter is measured alone: a neighbour grasshopper's landing or a pheasant on the way
    /// would otherwise change the numbers. Logs who was set aside.
    /// </summary>
    private void Isolate(Node2D keep, float radius = 320)
    {
        var aside = new List<string>();
        foreach (var n in GetTree().GetNodesInGroup("creatures").OfType<Node2D>().ToList())
        {
            if (n == keep || !IsInstanceValid(n) || n.GlobalPosition.DistanceTo(keep.GlobalPosition) > radius) continue;
            n.ProcessMode = ProcessModeEnum.Disabled; n.Visible = false; n.RemoveFromGroup("creatures");
            aside.Add(n is IHittable h ? h.CreatureId : n.Name);
        }
        foreach (var fl in _g.World.Objects.GetChildren().OfType<PheasantFlock>().Where(fl => fl.GlobalPosition.DistanceTo(keep.GlobalPosition) <= radius).ToList())
        {
            fl.ProcessMode = ProcessModeEnum.Disabled; fl.Visible = false;
            foreach (var b in _g.World.Objects.GetChildren().OfType<Pheasant>().Where(b => b.Flock == fl)) { b.ProcessMode = ProcessModeEnum.Disabled; b.Visible = false; b.RemoveFromGroup("creatures"); }
            aside.Add(fl.FlockId);
        }
        GD.Print($"isolado: {(keep is IHittable k ? k.CreatureId : keep.Name)}; postos de lado: [{string.Join(", ", aside)}]");
    }

    // a rare tuft (a Louva-a-Deus Jade), nearest first, out to a wide square around the start
    private Feature FindRare(int max = 160)
    {
        for (int r = 1; r <= max; r++)
            for (int ty = -r; ty <= r; ty++)
                for (int tx = -r; tx <= r; tx += (ty == -r || ty == r) ? 1 : 2 * r)
                    foreach (var f in _g.Gen.FeaturesAt(tx, ty))
                        if (f.Kind == FeatureKind.Grasshopper && GrasshopperBrain.IsRare(GrasshopperSettings.Current, _seed, f.Id)) return f;
        return default;
    }

    // ------------------------------------------------------------------ habitat and the clearing

    private async Task HabitatPhase()
    {
        await Open(PlainsGame.StartMode.Continue, Journey());
        Check("the assist is off (the reading is the game's own)", !Assist.Areas);
        var hs = FeaturesNear(FeatureKind.Grasshopper, 40);
        var s = _g.Gen.Settings;
        Check($"seed {_seed}: tufts with a grasshopper within 40 tiles: {hs.Count} (the guaranteed one plus their own roll)", hs.Count >= 1);
        Check("every tuft is in the bushes' tall grass", hs.All(f => _g.Gen.TileAt(f.Tile.X, f.Tile.Y) == TileKind.BushGrass), string.Join(" ", hs.Where(f => _g.Gen.TileAt(f.Tile.X, f.Tile.Y) != TileKind.BushGrass).Select(f => $"{f.Id}:{_g.Gen.TileAt(f.Tile.X, f.Tile.Y)}")));
        float nearest = hs.Count == 0 ? 0 : hs.Min(f => new Vector2(f.Tile.X + 0.5f, f.Tile.Y + 0.5f).Length());
        Check($"none in the clearing: the nearest is {nearest:0.0} tiles from where you wake (at least {s.GrasshopperMinStartTiles})", nearest >= s.GrasshopperMinStartTiles);
        var b = new Vector2I(Mathf.RoundToInt(_g.Gen.BushAnchor.X), Mathf.RoundToInt(_g.Gen.BushAnchor.Y));
        var gt = _g.Gen.GuaranteedGrasshopper;
        Check($"the guaranteed one is past the Campos das Tocas (tile {gt}, {new Vector2(gt.X, gt.Y).Length():0} tiles out; the burrows' anchor at {b})", hs.Any(f => f.Tile == gt) && new Vector2(gt.X, gt.Y).Length() > new Vector2(b.X, b.Y).Length());
        // the clearing and the encounters from before are still there
        var kinds = new[] { FeatureKind.Campfire, FeatureKind.MeditationMat, FeatureKind.CoinPouch, FeatureKind.Burrow, FeatureKind.Boar, FeatureKind.PheasantFlock, FeatureKind.ViperStone, FeatureKind.Turtle };
        var near = Enumerable.Range(-20, 41).SelectMany(ty => Enumerable.Range(-20, 41).SelectMany(tx => _g.Gen.FeaturesAt(tx, ty))).ToList();
        var missing = kinds.Where(k => !near.Any(f => f.Kind == k)).ToList();
        Check("the clearing and the earlier encounters are all there (campfire, mat, coin pouch, burrows, boar, pheasants, viper, turtle)", missing.Count == 0, string.Join(",", missing));
        var fire = near.First(f => f.Kind == FeatureKind.Campfire);
        Check("the campfire is reachable from where you wake (nothing solid between)", ClearLine(_g.Gen.StartPixel, fire.Position + new Vector2(-12, 0)));
        var t = await GoToTuft(hs[0]);
        Check("by day the grasshopper sits still in its tuft", t?.Hopper is { } h0 && h0.Brain.State == GrasshopperState.Rest || t?.Mantis != null, t == null ? "no tuft" : t.Hopper?.Brain.State.ToString() ?? "mantis");
        await Shot("01-tufo");
    }

    // ------------------------------------------------------------------ the jump that hits

    private async Task HopperPhase()
    {
        await Open(PlainsGame.StartMode.Continue, Journey());
        var s = GrasshopperSettings.Current;
        Check("the assist is off", !Assist.Areas);
        var f = FeaturesNear(FeatureKind.Grasshopper, 40).FirstOrDefault(x => !GrasshopperBrain.IsRare(s, _seed, x.Id));
        var t = f.Id == null ? null : await GoToTuft(f);
        var g = t?.Hopper;
        if (g == null) { Check("NOT ASSESSED: no grasshopper near the start", false); return; }
        await Phys(30);
        Check("seen from 110 px it sits in its tuft", g.Brain.State == GrasshopperState.Rest);
        float foldAt = -1;
        await WalkUntil(g.GlobalPosition, () => { if (g.Brain.State == GrasshopperState.Fold && foldAt < 0) foldAt = P.GlobalPosition.DistanceTo(g.GlobalPosition); return foldAt >= 0; });
        Check($"walking, it folds its legs at about {s.AlertWalk} px ({foldAt:0} px)", foldAt > 0 && foldAt <= s.AlertWalk + 4 && foldAt >= s.AlertWalk - 14);
        await Shot("02-dobra-as-patas");
        float fixAt = -1, jumpAt = -1, maxOff = 0, top = 0; int hits0 = _hurts; float hp0 = P.Health;
        for (int i = 0; i < 200 && g.Brain.State is GrasshopperState.Fold or GrasshopperState.Jump; i++)
        {
            await Phys(1);
            if (g.Brain.SpotFixed && fixAt < 0) { fixAt = g.Brain.SinceAlarm; await Shot("03-ponto-fixado"); }
            if (g.Brain.State == GrasshopperState.Jump)
            {
                if (jumpAt < 0) jumpAt = g.Brain.SinceAlarm - g.Brain.StateTime;
                maxOff = Mathf.Max(maxOff, ViperBrain.DistanceToSegment(g.GlobalPosition, g.Brain.JumpFrom, g.Brain.LandAt));
                if (g.Brain.Height > top) { top = g.Brain.Height; if (top > s.JumpHeight * 0.9f && top < s.JumpHeight * 0.97f) await Shot("04-no-ar-sombra"); }
            }
        }
        await Phys(2);
        await Shot("05-pousou");
        Check($"the spot is fixed after {s.FoldSeconds * s.TrackFraction:0.00} s of the fold ({fixAt:0.00} s), the jump at {s.FoldSeconds:0.00} s ({jumpAt:0.00} s), on its own clock",
            Mathf.Abs(fixAt - s.FoldSeconds * s.TrackFraction) < 0.05f && Mathf.Abs(jumpAt - s.FoldSeconds) < 0.05f);
        Check($"in the air the shadow stays on the straight line to the landing (at most {maxOff:0.0} px off) while the body rises {top:0} px", maxOff < 1.5f && top > s.JumpHeight * 0.8f);
        Check($"standing on the line, the landing hits once: Vida {hp0:0.0} → {P.Health:0.0}, {_hurts - hits0} hit(s)", _hurts - hits0 == 1 && g.Brain.Hits == 1);
        Check("then it settles where it landed", g.Brain.State == GrasshopperState.Settle, g.Brain.State.ToString());
    }

    // ------------------------------------------------------------------ the miss and the counter (also on the diagonal)

    private async Task MissPhase(bool diagonal)
    {
        await Open(PlainsGame.StartMode.Continue, Journey());
        var s = GrasshopperSettings.Current;
        var f = FeaturesNear(FeatureKind.Grasshopper, 40).FirstOrDefault(x => !GrasshopperBrain.IsRare(s, _seed, x.Id));
        var t = f.Id == null ? null : await GoToTuft(f, 100, diagonal);
        var g = t?.Hopper;
        if (g == null) { Check("NOT ASSESSED: no grasshopper near the start", false); return; }
        await Phys(20);
        await WalkUntil(g.GlobalPosition, () => g.Brain.State == GrasshopperState.Fold, 300, diagonal);
        for (int i = 0; i < 120 && !g.Brain.SpotFixed; i++) await Phys(1);
        bool fixedBefore = g.Brain.SpotFixed && g.Brain.State == GrasshopperState.Fold;
        Vector2 aim = g.Brain.Target;
        int h0 = _hurts; float hp0 = P.Health;
        // out of the line: across the approach (on the diagonal: along the other diagonal)
        var across = new Vector2(-_in.Y, _in.X);
        await Hold(KeysFor(across), 16);
        for (int i = 0; i < 60 && g.Brain.State is GrasshopperState.Fold or GrasshopperState.Jump; i++) await Phys(1);
        float off = P.GlobalPosition.DistanceTo(g.Brain.LandAt);
        await Shot(diagonal ? "13-diagonal-errou" : "06-errou-caido");
        Check($"{(diagonal ? "on the diagonal: " : "")}stepping out of the line after the spot is fixed, the landing misses ({off:0} px from where it landed; Vida {hp0:0.0} → {P.Health:0.0})",
            fixedBefore && _hurts == h0 && g.Brain.Misses == 1 && g.Brain.Target == aim);
        Check("…and it lies tipped over: the opening", g.Brain.State == GrasshopperState.Stagger && g.Brain.Vulnerable, g.Brain.State.ToString());
        if (diagonal) { Check($"it jumped on the diagonal line ({Mathf.RadToDeg((g.Brain.LandAt - g.Brain.JumpFrom).Angle()):0}°)", Mathf.Abs(Mathf.Abs((g.Brain.LandAt - g.Brain.JumpFrom).Normalized().X) - 0.707f) < 0.15f); return; }
        // the counter: walk in and cut while it is down
        await WalkUntil(g.GlobalPosition, () => P.GlobalPosition.DistanceTo(g.GlobalPosition) <= 18, 60);
        bool still = g.Brain.State == GrasshopperState.Stagger;
        bool landed = await CutLogged(g, "contra-ataque na aterrissagem");
        await Shot("07-contra-ataque");
        Check("the counter on the landing: a cut while it is down lands", still && landed, $"state then {g.Brain.State}");
    }

    // ------------------------------------------------------------------ back to the tuft

    private async Task ReturnPhase()
    {
        await Open(PlainsGame.StartMode.Continue, Journey());
        var s = GrasshopperSettings.Current;
        var f = FeaturesNear(FeatureKind.Grasshopper, 40).FirstOrDefault(x => !GrasshopperBrain.IsRare(s, _seed, x.Id));
        var t = f.Id == null ? null : await GoToTuft(f);
        var g = t?.Hopper;
        if (g == null) { Check("NOT ASSESSED: no grasshopper near the start", false); return; }
        await WalkUntil(g.GlobalPosition, () => g.Brain.State == GrasshopperState.Fold, 300);
        for (int i = 0; i < 120 && g.Brain.State is GrasshopperState.Fold or GrasshopperState.Jump; i++) await Phys(1);
        Vector2 landed = g.GlobalPosition;
        Check($"it left its tuft ({landed.DistanceTo(g.Brain.Home):0} px away)", landed.DistanceTo(g.Brain.Home) > 20);
        // walk out of its ground, the way we came
        await WalkUntil(g.Brain.Home + _in * (s.TerritoryRadius + 90), () => P.GlobalPosition.DistanceTo(g.Brain.Home) > s.TerritoryRadius + 60, 400);
        bool hopped = false;
        for (int i = 0; i < 600 && !(g.Brain.State == GrasshopperState.Rest); i++) { await Phys(1); hopped |= g.Brain.State == GrasshopperState.Return; if (g.Brain.State == GrasshopperState.Return && g.Brain.Height > 2 && i % 20 == 0) await Shot("08-volta-ao-tufo"); }
        Check($"out of its ground, it hops back into its tuft ({g.GlobalPosition.DistanceTo(g.Brain.Home):0.0} px from it)", hopped && g.Brain.State == GrasshopperState.Rest && g.GlobalPosition.DistanceTo(g.Brain.Home) < 1);
        await Phys(10);
        await Shot("09-de-volta-no-tufo");
    }

    // ------------------------------------------------------------------ the mantis

    private async Task<Mantis?> GoToMantis(float back = 80)
    {
        var f = FindRare();
        if (f.Id == null) return null;
        var t = await GoToTuft(f, back);
        if (t?.Mantis is { } m) Isolate(m);
        return t?.Mantis;
    }

    private async Task MantisPhase()
    {
        await Open(PlainsGame.StartMode.Continue, Journey());
        var s = GrasshopperSettings.Current.Mantis;
        var m = await GoToMantis();
        if (m == null) { Check("NOT ASSESSED: no Louva-a-Deus Jade found", false); return; }
        await Phys(20);
        await Shot("20-louva-guarda");
        Check("seen from 80 px it stands in its high guard", m.Brain.State == MantisState.Guard);
        await WalkUntil(m.GlobalPosition, () => m.Brain.State == MantisState.Windup, 300);
        float t = 0, s1 = -1, c1 = -1, pa = -1, s2 = -1, c2 = -1, op = -1, end = -1; int h0 = _hurts;
        var hurtAt = new List<float>();
        int lastHurts = _hurts;
        for (int i = 0; i < 300 && end < 0; i++)
        {
            await Phys(1); t += Dt;
            if (_hurts != lastHurts) { hurtAt.Add(t); lastHurts = _hurts; }
            var st = m.Brain.State;
            if (st is MantisState.Strike1 or MantisState.Strike2 && m.Brain.Live)
                GD.Print($"louva {st} vivo: distância {P.GlobalPosition.DistanceTo(m.GlobalPosition):0.0} px, da linha {ViperBrain.DistanceToSegment(P.GlobalPosition, m.Brain.Position, m.Brain.Tip):0.0} px, contatos {m.Brain.Contacts1}/{m.Brain.Contacts2}, invulnerável {P.Invulnerable}");
            if (st == MantisState.Strike1 && s1 < 0) { s1 = t; }
            if (m.Brain.Contacts1 == 1 && c1 < 0) { c1 = t; await Shot("21-primeiro-golpe"); }
            if (st == MantisState.Pause && pa < 0) { pa = t; }
            if (st == MantisState.Pause && m.Brain.StateTime > 0.25f && m.Brain.StateTime < 0.3f) await Shot("22-pausa-pata-recolhida");
            if (st == MantisState.Strike2 && s2 < 0) s2 = t;
            if (m.Brain.Contacts2 == 1 && c2 < 0) { c2 = t; await Shot("23-segundo-golpe"); }
            if (st == MantisState.Open && op < 0) { op = t; }
            if (op > 0 && t - op > 0.2f && end < 0) { end = t; await Shot("24-abertura"); }
        }
        Check($"the 1st strike's contact comes {s.Strike1Out:0.00} s into it ({c1 - s1:0.00} s), the pause lasts {s.PauseSeconds:0.00} s ({s2 - pa:0.00} s)",
            c1 > 0 && Mathf.Abs(c1 - s1 - s.Strike1Out) < 0.04f && Mathf.Abs(s2 - pa - s.PauseSeconds) < 0.04f);
        Check($"the 2nd strike has its own contact, {c2 - c1:0.00} s after the 1st", c2 > 0 && c2 - c1 > s.PauseSeconds);
        Check($"both strikes hurt, each once ({_hurts - h0} hits at {string.Join(", ", hurtAt.Select(x => x.ToString("0.00")))} s)", _hurts - h0 == 2 && m.Brain.Contacts1 == 1 && m.Brain.Contacts2 == 1);
        Check("after the 2nd it opens (low, blades on the ground)", m.Brain.State == MantisState.Open);
        await WalkUntil(m.GlobalPosition, () => P.GlobalPosition.DistanceTo(m.GlobalPosition) <= 18, 60); // the strikes pushed the swordsman back
        bool landed = await CutLogged(m, "abertura do louva-a-deus");
        Check("a cut in the opening lands", landed);
    }

    // holds U until the parry starts (the input reaches the body a few frames later in a window), then lets go; logs the delay
    private async Task PressParry(Mantis m, string what)
    {
        string at = $"{m.Brain.State} +{m.Brain.StateTime:0.000} s";
        float t0 = m.Brain.SinceWindup;
        // the action the U key maps to, pressed between physics frames (a key event would wait for a drawn frame)
        Input.ActionPress("parry");
        for (int i = 0; i < 15 && P.Current != Player.ActionKind.Parry; i++) await Phys(1);
        Input.ActionRelease("parry");
        float waited = m.Brain.SinceWindup - t0;
        GD.Print($"aparo ({what}): U apertado em {at}; o aparo começou {waited:0.000} s depois; janela aberta {P.ParryOpen}; louva agora em {m.Brain.State} +{m.Brain.StateTime:0.000} s");
    }

    private async Task ParryPhase()
    {
        await Open(PlainsGame.StartMode.Continue, Journey());
        var s = GrasshopperSettings.Current.Mantis;
        var m = await GoToMantis();
        if (m == null) { Check("NOT ASSESSED: no Louva-a-Deus Jade found", false); return; }
        Check($"the Aparo is on in the Planície (window {P.ParryWindow:0.00} s) and has a key ({Bindings.Both("parry")})", P.ParryWindow > 0 && Bindings.Both("parry") != "?");
        await WalkUntil(m.GlobalPosition, () => m.Brain.State == MantisState.Windup, 300);
        P.Face(m.GlobalPosition - P.GlobalPosition);
        Vector2 at0 = m.GlobalPosition; int h0 = _hurts; float hp0 = P.Health;
        // U a little before each strike (the end of the windup, the end of the pause): the contact comes inside the window
        for (int i = 0; i < 120 && !(m.Brain.State == MantisState.Windup && m.Brain.StateTime >= s.WindupSeconds - 0.06f); i++) await Phys(1);
        await PressParry(m, "1º golpe");
        for (int i = 0; i < 30 && m.Brain.Contacts1 == 0; i++) await Phys(1);
        await Phys(1);
        float pushed = at0.DistanceTo(m.GlobalPosition); // the first strike does not step in: only the parry moved it
        await Shot("25-aparo-primeiro");
        for (int i = 0; i < 120 && !(m.Brain.State == MantisState.Pause && m.Brain.StateTime >= s.PauseSeconds - 0.06f); i++) await Phys(1);
        P.Face(m.GlobalPosition - P.GlobalPosition);
        await PressParry(m, "2º golpe");
        for (int i = 0; i < 30 && m.Brain.Contacts2 == 0; i++) await Phys(1);
        await Phys(1);
        await Shot("26-aparo-segundo");
        for (int i = 0; i < 30 && m.Brain.State != MantisState.Open; i++) await Phys(1);
        Check($"the Aparo at each strike holds both: no Vida lost ({hp0:0.0} → {P.Health:0.0}), {m.Brain.ParriedCount} parried", _hurts == h0 && m.Brain.ParriedCount == 2);
        Check($"the parry pushes it back half a step ({pushed:0.0} px after the first; {s.ParryPush:0} in the data)", Mathf.Abs(pushed - s.ParryPush) < 1f);
        Check($"the parried 2nd strike opens it longer ({m.Brain.OpenFor:0.0} s instead of {s.OpenSeconds:0.0})", Mathf.Abs(m.Brain.OpenFor - s.OpenSeconds - s.ParryOpenBonus) < 0.01f);
        // too early: pressed as the windup starts, the window is closed when the strike arrives
        for (int i = 0; i < 300 && m.Brain.State != MantisState.Guard; i++) await Phys(1);
        await WalkUntil(m.GlobalPosition, () => m.Brain.State == MantisState.Windup, 200);
        P.Face(m.GlobalPosition - P.GlobalPosition);
        for (int i = 0; i < 300 && P.Invulnerable; i++) await Phys(1);
        int h1 = _hurts, p1 = m.Brain.ParriedCount, c1 = m.Brain.Contacts1; float v1 = P.Vigor;
        await PressParry(m, "cedo demais");
        float vSpent = P.Vigor; // right after the press (it comes back on its own a moment later)
        for (int i = 0; i < 60 && m.Brain.Contacts1 == c1; i++) await Phys(1);
        await Phys(2);
        Check($"pressed too early (at the windup) the window is closed when the strike arrives: hit, and the vigor was spent ({v1:0} → {vSpent:0})", _hurts == h1 + 1 && m.Brain.ParriedCount == p1 && vSpent < v1);
        // the dodge, in a cycle of its own: a step away early in the pause and the 2nd strike misses
        for (int i = 0; i < 400 && m.Brain.State != MantisState.Guard; i++) await Phys(1);
        for (int i = 0; i < 300 && P.Invulnerable; i++) await Phys(1);
        await WalkUntil(m.GlobalPosition, () => m.Brain.State == MantisState.Windup, 200);
        for (int i = 0; i < 120 && !(m.Brain.State == MantisState.Pause && m.Brain.StateTime < 0.3f); i++) await Phys(1);
        int h2 = _hurts, c2 = m.Brain.Contacts2;
        var away = KeysFor((P.GlobalPosition - m.GlobalPosition).Normalized()); // away from where it stands now (it walks)
        string pauseAt = $"+{m.Brain.StateTime:0.000} s";
        foreach (var k in away) KeyEv(k, true);
        KeyEv(Key.L, true); await Flush();
        for (int i = 0; i < 15 && P.Current != Player.ActionKind.Step; i++) await Phys(1);
        GD.Print($"esquiva: L apertado na pausa {pauseAt}; o passo começou com o louva em {m.Brain.State} +{m.Brain.StateTime:0.000} s, a {P.GlobalPosition.DistanceTo(m.GlobalPosition):0} px");
        KeyEv(Key.L, false); foreach (var k in away) KeyEv(k, false); await Flush();
        for (int i = 0; i < 60 && m.Brain.State != MantisState.Open; i++) await Phys(1);
        await Shot("27-esquiva");
        Check($"a step out during the pause dodges the 2nd strike ({P.GlobalPosition.DistanceTo(m.GlobalPosition):0} px away)", _hurts == h2 && m.Brain.Contacts2 == c2);
    }

    // ------------------------------------------------------------------ the parts, the leg as a blade

    private async Task<string?> KillHopper(Grasshopper g)
    {
        string id = g.CreatureId;
        for (int k = 0; k < 10 && IsInstanceValid(g) && g.Brain.State != GrasshopperState.Dead; k++)
        {
            // wait for it to be on the ground, then cut from beside it
            for (int i = 0; i < 120 && IsInstanceValid(g) && !g.CanBeHit; i++) await Phys(1);
            if (!IsInstanceValid(g)) break;
            P.GlobalPosition = g.GlobalPosition - _in.Orthogonal() * 14; await Phys(1);
            await CutLogged(g, "abater o gafanhoto");
        }
        await Phys(10);
        return id;
    }

    private async Task HarvestPhase()
    {
        await Open(PlainsGame.StartMode.Continue, Journey());
        var s = GrasshopperSettings.Current;
        var f = FeaturesNear(FeatureKind.Grasshopper, 40).FirstOrDefault(x => !GrasshopperBrain.IsRare(s, _seed, x.Id));
        var t = f.Id == null ? null : await GoToTuft(f);
        if (t?.Hopper is not { } g) { Check("NOT ASSESSED: no grasshopper near the start", false); return; }
        string id = (await KillHopper(g))!;
        var c = CarcassOf(id);
        Check("the grasshopper falls: a carcass with chitin and the serrated leg", c != null && c.Parts.SequenceEqual(new[] { "chitin", "leg" }), c == null ? "none" : string.Join(",", c.Parts));
        if (c == null) return;
        await Shot("10-carcaca");
        // beside an herb, the carcass is one of two choices (the T06 list)
        var herb = new Pickup { FeatureId = "teste#erva", ItemId = "grama_sangue", Kind = FeatureKind.Herb, Position = c.GlobalPosition + new Vector2(10, 4), Name = "teste_erva" };
        _g.World.Objects.AddChild(herb);
        await Teleport(c.GlobalPosition + new Vector2(2, 8));
        var list = _g.Interactables();
        Check($"beside an herb, E offers both and names them ({string.Join(" · ", list.Select(_g.TargetName))})", list.Contains(c) && list.Contains(herb) && list.Select(_g.TargetName).Contains("carcaça de gafanhoto"));
        await Shot("11-escolha-carcaca-erva");
        herb.QueueFree(); await Phys(2);
        int q0 = _g.Inventory.Count("quitina_leve"), p0 = _g.Inventory.Count("pata_serrilhada");
        float practice0 = _g.Skills.Practice("esfolar");
        _g.TryInteract(false); await Phys(2);
        _g.TryInteract(false); await Phys(2);
        var next = _g.ChosenTarget();
        string third = next == null ? "nada" : _g.TargetName(next);
        _g.TryInteract(false); await Phys(4); // a third E: the carcass is gone, so nothing of it comes (it may pick up something else nearby)
        int q = _g.Inventory.Count("quitina_leve") - q0, p = _g.Inventory.Count("pata_serrilhada") - p0;
        Check($"Quitina Leve ({q}) with the blade (Esfolar practice {practice0} → {_g.Skills.Practice("esfolar")}) and the Pata Serrilhada ({p}) by hand, once each; the carcass is gone (a third E went to: {third})",
            q == 1 && p == 1 && CarcassOf(id) == null && !third.StartsWith("carcaça de gafanhoto") && _g.Skills.Practice("esfolar") > practice0);
        var qd = _g.Catalog.Get("quitina_leve");
        Check($"the bag says how to get the Quitina Leve ('{qd.Onde}')", qd.Onde.Contains("Esfolar") && qd.Onde.Contains("Gafanhoto"));
        // the leg is a blade: equip it
        _g.Equip("pata_serrilhada"); await Phys(4);
        Check($"the Pata Serrilhada goes in the hand as a short blade (art {P.HeldArt}, reach {P.Blade?.Reach:0} px)", P.Equipped == Player.Weapon.Knife && P.HeldArt == "pata_serrilhada" && P.Blade is { Reach: 25 });
        P.Face(Vector2.Right); await Phys(10);
        await Shot("12-pata-na-mao");
    }

    // ------------------------------------------------------------------ the rare

    private async Task RarePhase()
    {
        await Open(PlainsGame.StartMode.Continue, Journey());
        var s = GrasshopperSettings.Current;
        int n = 20000, rare = 0;
        for (int i = 0; i < n; i++) if (GrasshopperBrain.IsRare(s, _seed, $"grasshopper@{i % 211 - 105},{i / 211 - 47}")) rare++;
        Check($"Louva-a-Deus Jade: {rare * 100f / n:0.0}% of {n} places (rare_chance {s.RareChance:P0}, per individual)", Mathf.Abs(rare / (float)n - s.RareChance) < 0.01f);
        var f = FindRare();
        if (f.Id == null) { Check("NOT ASSESSED: no rare tuft found", false); return; }
        var t = await GoToTuft(f, 80);
        Check($"the rare tuft at {f.Tile} builds a Louva-a-Deus Jade (the draw is fixed: seed and place)", t?.Mantis != null && t.Rare);
        if (t?.Mantis is not { } m) return;
        string id = m.CreatureId;
        for (int k = 0; k < 12 && IsInstanceValid(m) && m.Brain.State != MantisState.Dead; k++)
        {
            for (int i = 0; i < 200 && IsInstanceValid(m) && m.Brain.State is not (MantisState.Open or MantisState.Guard); i++) await Phys(1);
            if (!IsInstanceValid(m)) break;
            P.GlobalPosition = m.GlobalPosition + new Vector2(-m.Brain.Facing.X * 14, 0); await Phys(1);
            await CutLogged(m, "abater o louva-a-deus");
        }
        await Phys(10);
        var c = CarcassOf(id);
        Check("its carcass has the jade chitin and the jade blade", c != null && c.Parts.SequenceEqual(new[] { "chitin", "jadeblade" }), c == null ? "none" : string.Join(",", c.Parts));
        if (c == null) return;
        await Teleport(c.GlobalPosition + new Vector2(-3, 0));
        _g.TryInteract(false); await Phys(2); _g.TryInteract(false); await Phys(2);
        Check("…and gives the Quitina de Jade and the Lâmina de Jade", _g.Inventory.Count("quitina_jade") == 1 && _g.Inventory.Count("lamina_jade") == 1 && _g.Inventory.Count("quitina_leve") == 0);
        await Shot("30-louva-abatido");
    }

    // ------------------------------------------------------------------ persistence, the old journey

    private async Task PersistPhase()
    {
        await Open(PlainsGame.StartMode.Continue, Journey());
        var s = GrasshopperSettings.Current;
        var f = FeaturesNear(FeatureKind.Grasshopper, 40).FirstOrDefault(x => !GrasshopperBrain.IsRare(s, _seed, x.Id));
        var t = f.Id == null ? null : await GoToTuft(f);
        if (t?.Hopper is not { } g) { Check("NOT ASSESSED: no grasshopper near the start", false); return; }
        string id = (await KillHopper(g))!;
        var c = CarcassOf(id);
        if (c == null) { Check("NOT ASSESSED: the grasshopper did not fall", false); return; }
        await Teleport(c.GlobalPosition + new Vector2(-3, 0));
        _g.TryInteract(false); await Phys(4); // the chitin only
        Check("the carcass: the chitin taken, the leg left", CarcassOf(id) is { } c1 && c1.Parts.SequenceEqual(new[] { "leg" }));
        Vector2 at = c.GlobalPosition;
        await Teleport(at + new Vector2(3000, 0)); await Phys(20);
        await Teleport(at + new Vector2(-10, 0)); await Phys(20);
        var c2 = CarcassOf(id);
        Check("leaving the block and coming back, the carcass is there with only the leg, and no grasshopper in its tuft", c2 != null && c2.Parts.SequenceEqual(new[] { "leg" }) && TuftAt(f.Position)?.Hopper == null);
        var rf = FindRare();
        if (rf.Id != null)
        {
            var rt = await GoToTuft(rf, 80);
            Check("the rare tuft is still a Louva-a-Deus Jade after leaving and coming back", rt?.Mantis != null);
            await Teleport(rf.Position + new Vector2(3000, 0)); await Phys(20);
            rt = await GoToTuft(rf, 80);
            Check("…and again", rt?.Mantis != null);
        }
        bool ok = SaveGame.Write(SavePath, _g.Snapshot());
        Check("meditating writes the journey", ok);
    }

    private async Task PersistResume()
    {
        await Open(PlainsGame.StartMode.Continue);
        var s = GrasshopperSettings.Current;
        var f = FeaturesNear(FeatureKind.Grasshopper, 40).FirstOrDefault(x => !GrasshopperBrain.IsRare(s, _seed, x.Id));
        string id = f.Id;
        await Teleport(f.Position + new Vector2(-60, 0)); await Phys(20);
        var c = CarcassOf(id);
        Check("continuing, the grasshopper's carcass keeps only the leg (nothing duplicated)", c != null && c.Parts.SequenceEqual(new[] { "leg" }), c == null ? "none" : string.Join(",", c.Parts));
        var rf = FindRare();
        var rt = rf.Id == null ? null : await GoToTuft(rf, 80);
        Check("continuing, the rare tuft is still the Louva-a-Deus Jade", rf.Id != null && rt?.Mantis != null);
    }

    private async Task OldSave()
    {
        string old = Godot.FileAccess.GetFileAsString(Fixture);
        Check("the fixture is there", old.Length > 0);
        using (var fa = Godot.FileAccess.Open(SavePath, Godot.FileAccess.ModeFlags.Write)) fa.StoreString(old);
        await Open(PlainsGame.StartMode.Continue);
        Check("the journey from before the Ki loads in the Planície", _g.Started);
        var hs = FeaturesNear(FeatureKind.Grasshopper, 40);
        var t = hs.Count == 0 ? null : await GoToTuft(hs[0]);
        Check("its world has the grasshoppers' tufts, with their insect", t != null && (t.Hopper != null || t.Mantis != null));
        Check("the Aparo works on that journey too (the key is there)", P.ParryWindow > 0 && InputMap.HasAction("parry"));
    }

    // ------------------------------------------------------------------ the videos

    private async Task Video()
    {
        await Open(PlainsGame.StartMode.Continue, Journey());
        var s = GrasshopperSettings.Current;
        if (_out != "louva")
        {
            var f = FeaturesNear(FeatureKind.Grasshopper, 40).FirstOrDefault(x => !GrasshopperBrain.IsRare(s, _seed, x.Id));
            var t = f.Id == null ? null : await GoToTuft(f, 120);
            if (t?.Hopper is not { } g) { Check("NOT ASSESSED: no grasshopper", false); return; }
            await Phys(60); // it sits in its tuft
            await WalkUntil(g.GlobalPosition, () => g.Brain.State == GrasshopperState.Fold, 300);
            for (int i = 0; i < 120 && !g.Brain.SpotFixed; i++) await Phys(1);
            await Phys(4);
            await Hold(KeysFor(new Vector2(-_in.Y, _in.X)), 16); // out of the line
            for (int i = 0; i < 60 && g.Brain.State != GrasshopperState.Stagger; i++) await Phys(1);
            await WalkUntil(g.GlobalPosition, () => P.GlobalPosition.DistanceTo(g.GlobalPosition) <= 18, 50);
            await CutLogged(g, "vídeo: contra-ataque");
            await Phys(50);
            Check("the grasshopper's take went through", g.Brain.Misses == 1);
        }
        else
        {
            var m = await GoToMantis(90);
            if (m == null) { Check("NOT ASSESSED: no mantis", false); return; }
            await Phys(60); // the guard
            await WalkUntil(m.GlobalPosition, () => m.Brain.State == MantisState.Windup, 300);
            P.Face(m.GlobalPosition - P.GlobalPosition);
            var ms = s.Mantis;
            for (int i = 0; i < 120 && !(m.Brain.State == MantisState.Windup && m.Brain.StateTime >= ms.WindupSeconds - 0.06f); i++) await Phys(1);
            await PressParry(m, "vídeo, 1º");
            for (int i = 0; i < 160 && !(m.Brain.State == MantisState.Pause && m.Brain.StateTime >= ms.PauseSeconds - 0.06f); i++) await Phys(1);
            P.Face(m.GlobalPosition - P.GlobalPosition);
            await PressParry(m, "vídeo, 2º");
            for (int i = 0; i < 40 && m.Brain.State != MantisState.Open; i++) await Phys(1);
            await Phys(10);
            await WalkUntil(m.GlobalPosition, () => P.GlobalPosition.DistanceTo(m.GlobalPosition) <= 18, 40);
            await CutLogged(m, "vídeo: abertura");
            await Phys(60);
            Check("the mantis's take went through", m.Brain.ParriedCount == 2);
        }
    }
}
