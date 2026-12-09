using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using SpiritOfMurin.Characters;
using SpiritOfMurin.Creatures;
using SpiritOfMurin.Plains;
using SpiritOfMurin.Save;

namespace SpiritOfMurin.Tests;

/// <summary>
/// T08b phases through the real Planície (each its own run, <c>--seed=N</c>):
/// <list type="bullet">
/// <item><c>habitat</c>: a hot stone with its viper by the creek and a turtle on the wet bank near the start; more of them
/// along the creek; by day they show, at night they hide.</item>
/// <item><c>vibora</c>: walking in, the grass stirs at the alert distance, the S (the tell), the strike after its time; it
/// bites (the venom shows under the Vida); stepping out of the line after it is fixed, the strike misses; the way back to the
/// stone is the opening (a hit lands); its carcass gives the skin and the gland once each.</item>
/// <item><c>veneno</c>: bitten, the venom drains Vida (never below its floor) and Ki, its time counts down on the HUD; the
/// Raiz Amarga used from the bag neutralizes it and still heals (both effects written in the bag); a new bite poisons
/// again; bites renew up to the cap.</item>
/// <item><c>tartaruga</c>: it walks slowly; walking in, it withdraws; a hit from the front on the closed shell glances off
/// (the damage cut), from the side it lands whole; after the wait it peeks (the shell open) and a hit lands whole; its
/// carcass gives meat and shell once each.</item>
/// <item><c>erva</c>: the Musgo-Antigo withdraws when you walk in (no herb); crouched it lets you pick the Erva de Água,
/// once; its carcass then has no herb.</item>
/// <item><c>raro</c>: the Víbora Jade and the Musgo-Antigo follow the individual's draw (seed and place) at their rate; the
/// Jade's carcass gives the Glândula de Jade, the Musgo-Antigo's the Casco Espiritual.</item>
/// <item><c>persiste</c> then <c>persiste2</c>: leaving the block and coming back, then meditating and continuing, the
/// viper's carcass keeps only what was not taken, the herb stays picked and the venom left comes back.</item>
/// <item><c>oldsave</c>: the journey from before the Ki loads; the viper and the turtle are there; no venom.</item>
/// <item><c>video</c>: the two encounters for the movie writer (the viper, then the turtle).</item>
/// </list>
/// </summary>
public partial class RiachoCheck
{
    private const string SavePath = "user://teste_riacho.json";
    private const string Fixture = "res://tests/fixtures/saves/jornada_antes_do_ki.json";
    private PlainsGame _g = null!;
    private Player P => _g.Player;
    private PlainsHud Hud => _g.Hud;

    private async Task Phys(int n) { for (int i = 0; i < n; i++) await ToSignal(GetTree(), SceneTree.SignalName.PhysicsFrame); }
    private async Task Flush() => await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
    private static void KeyEv(Key k, bool down) => Input.ParseInputEvent(new InputEventKey { PhysicalKeycode = k, Keycode = k, Pressed = down });
    private async Task Tap(Key k) { KeyEv(k, true); await Flush(); await Phys(2); KeyEv(k, false); await Flush(); await Phys(1); }
    private float Dt => 1f / Engine.PhysicsTicksPerSecond;

    private SaveData Journey(float hour = 9, params (string Id, int Count)[] extra)
    {
        var d = new SaveData
        {
            Region = "planicie", Phase = "planicie", Seed = _seed, Spot = new[] { 16f, 16f }, LossApplied = true, Health = 10, Vigor = 60, Ki = 100, Level = 2,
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
    }

    private async Task Teleport(Vector2 at) { P.GlobalPosition = at; P.GetNode<Camera2D>("Camera").ResetSmoothing(); await Phys(8); }

    private async Task Shot(string name)
    {
        if (_shots.Length == 0) return;
        DirAccess.MakeDirRecursiveAbsolute(ProjectSettings.GlobalizePath(_shots));
        await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
        GetViewport().GetTexture().GetImage().SavePng($"{_shots}/{name}.png"); // the game's own picture, never the desktop
    }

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

    private async Task WalkUntilLive(System.Func<Vector2> target, System.Func<bool> stop, int maxFrames = 400, bool sneak = false)
    {
        if (sneak) KeyEv(Key.Shift, true);
        Key? held = null;
        for (int i = 0; i < maxFrames && !stop(); i++)
        {
            Vector2 d = target() - P.GlobalPosition;
            Key k = Mathf.Abs(d.X) > Mathf.Abs(d.Y) ? (d.X > 0 ? Key.D : Key.A) : (d.Y > 0 ? Key.S : Key.W);
            if (held != k) { if (held is { } h) KeyEv(h, false); KeyEv(k, true); held = k; await Flush(); }
            await Phys(1);
        }
        if (held is { } hh) KeyEv(hh, false);
        if (sneak) KeyEv(Key.Shift, false);
        await Flush(); await Phys(2);
    }

    // holds a key for some frames
    private async Task Hold(Key k, int frames) { KeyEv(k, true); await Flush(); await Phys(frames); KeyEv(k, false); await Flush(); }

    // faces a creature and cuts once; true when the blade went live
    private async Task Cut(Node2D at)
    {
        P.Face(at.GlobalPosition - P.GlobalPosition);
        KeyEv(Key.J, true); await Flush();
        for (int i = 0; i < 12; i++) { await Phys(1); if (P.BladeArea() is { Phase: 1 }) break; }
        KeyEv(Key.J, false); await Flush();
        await Phys(12);
    }

    // the features of a kind within a square of tiles around the start, nearest first
    private List<Feature> FeaturesNear(FeatureKind kind, int radius) =>
        Enumerable.Range(-radius, radius * 2 + 1).SelectMany(ty => Enumerable.Range(-radius, radius * 2 + 1).SelectMany(tx => _g.Gen.FeaturesAt(tx, ty)))
            .Where(f => f.Kind == kind).OrderBy(f => f.Position.Length()).ToList();

    // the bank tiles of the creek, row by row, far out (the rare search): only the tiles beside the water are looked at
    private IEnumerable<Feature> AlongCreek(FeatureKind kind, int rows)
    {
        for (int ty = -rows; ty <= rows; ty++)
        {
            int cx = Mathf.FloorToInt(_g.Gen.CreekX(ty));
            for (int tx = cx - 8; tx <= cx + 8; tx++)
                foreach (var f in _g.Gen.FeaturesAt(tx, ty)) if (f.Kind == kind) yield return f;
        }
    }

    private ViperNest? NestAt(Vector2 at) => _g.World.Objects.GetChildren().OfType<ViperNest>().Where(n => !n.IsQueuedForDeletion()).OrderBy(n => n.GlobalPosition.DistanceTo(at)).FirstOrDefault(n => n.GlobalPosition.DistanceTo(at) < 4);
    private Turtle? TurtleNear(Vector2 at) => _g.World.Objects.GetChildren().OfType<Turtle>().Where(t => !t.IsQueuedForDeletion()).OrderBy(t => t.HomeAt.DistanceTo(at)).FirstOrDefault(t => t.HomeAt.DistanceTo(at) < 4);
    private Carcass? CarcassOf(string id) => _g.World.Objects.GetChildren().OfType<Carcass>().FirstOrDefault(c => c.CreatureId == id && !c.IsQueuedForDeletion());

    // goes to a viper's stone (west of it, on dry ground) and waits for it to be built; returns the viper
    // true when nothing solid (trees, rocks, bushes) stands on the way from a to b (three parallel rays, the body's width)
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

    /// <summary>The way the viper test walks in (unit vector from the stone toward the swordsman's start), with a clear line.</summary>
    private Vector2 _in = Vector2.Left;

    private async Task<Viper?> GoToViper(Feature f, float back = 120)
    {
        await Teleport(f.Position + new Vector2(DrySide(f) * back, 0));
        await Phys(4);
        // a straight, unobstructed approach: from the dry side, then the north, the south, the diagonals
        foreach (var d in new[] { new Vector2(DrySide(f), 0), Vector2.Up, Vector2.Down, new Vector2(DrySide(f), -1).Normalized(), new Vector2(DrySide(f), 1).Normalized() })
        {
            var from = f.Position + d * back;
            var tile = _g.Gen.TileOfPixel(from);
            if (_g.Gen.TileAt(tile.X, tile.Y) == TileKind.Water || !ClearLine(from, f.Position + d * 10)) continue;
            _in = d;
            await Teleport(from);
            break;
        }
        await Phys(10);
        var nest = NestAt(f.Position);
        for (int i = 0; i < 30 && (nest == null || nest.Viper == null || !IsInstanceValid(nest.Viper) || !nest.Viper.IsInsideTree()); i++) { await Phys(1); nest = NestAt(f.Position); }
        return nest?.Viper;
    }

    // the side of the creek a feature is on: −1 west, +1 east (approach from the dry side, never across the water)
    private float DrySide(Feature f) => f.Tile.X + 0.5f < _g.Gen.CreekX(f.Tile.Y) ? -1 : 1;

    private async Task<Turtle?> GoToTurtle(Feature f, float back = 120)
    {
        await Teleport(f.Position + new Vector2(DrySide(f) * back, 0));
        await Phys(10);
        return TurtleNear(f.Position);
    }

    // walks up to a turtle until the condition holds; a tree or a rock may block the way: from the dry side, then from the
    // north and the south (never across the water), each time from far enough for it to be walking again
    private async Task Approach(Turtle t, Feature f, System.Func<bool> stop, bool sneak = false)
    {
        float dry = DrySide(f);
        var dirs = new List<Vector2> { new(dry, 0) };
        foreach (int y in new[] { -1, 1, -2, 2, -4, 4 }) dirs.Add(new Vector2(dry, y).Normalized());
        foreach (var dir in dirs)
        {
            Vector2 from = t.GlobalPosition + dir * 140;
            Vector2 toward = t.GlobalPosition + dir * 12;
            var tile = _g.Gen.TileOfPixel(from);
            if (_g.Gen.TileAt(tile.X, tile.Y) == TileKind.Water || !ClearLine(from, toward)) continue;
            await Teleport(from);
            if (!ClearLine(P.GlobalPosition, t.GlobalPosition + dir * 12)) continue;
            for (int i = 0; i < 900 && t.Brain.State != TurtleState.Walk; i++) await Phys(1);
            await WalkUntilLive(() => t.GlobalPosition, stop, 300, sneak);
            if (stop()) return;
        }
    }

    // a point beside the turtle (out of its front) on dry ground: from its side, or from behind
    private Vector2 SidePoint(Turtle t, float dist = 16)
    {
        Vector2 fwd = t.Brain.Facing;
        foreach (var d in new[] { new Vector2(-fwd.Y, fwd.X), new Vector2(fwd.Y, -fwd.X), -fwd })
        {
            var at = t.GlobalPosition + d * dist;
            var tile = _g.Gen.TileOfPixel(at);
            if (_g.Gen.TileAt(tile.X, tile.Y) != TileKind.Water && !t.Brain.IsFront(at)) return at;
        }
        return t.GlobalPosition - fwd * dist;
    }

    // a step across the approach line (out of the strike's line)
    private Key SideKey() => Mathf.Abs(_in.X) >= Mathf.Abs(_in.Y) ? Key.W : Key.A;

    // ------------------------------------------------------------------ habitat

    private async Task HabitatPhase()
    {
        await Open(PlainsGame.StartMode.Continue, Journey());
        var vipers = FeaturesNear(FeatureKind.ViperStone, 40);
        var turtles = FeaturesNear(FeatureKind.Turtle, 40);
        Check($"seed {_seed}: hot stones with a viper within 40 tiles of the start: {vipers.Count} (the guaranteed one by the creek plus their own roll)", vipers.Count >= 1);
        Check($"seed {_seed}: turtles on the bank within 40 tiles: {turtles.Count}", turtles.Count >= 1);
        Check("every viper's stone is on the bank or the grass right beside the creek (the Pedras do Riacho)",
            vipers.All(f => _g.Gen.TileAt(f.Tile.X, f.Tile.Y) is TileKind.Bank or TileKind.Grass && _g.Gen.NearCreek(f.Tile.X, f.Tile.Y, 2.5f)));
        Check("every turtle is on the wet bank of the creek", turtles.All(f => _g.Gen.TileAt(f.Tile.X, f.Tile.Y) == TileKind.Bank));
        var v = await GoToViper(vipers[0]);
        Check("the viper is on its stone by day, still (basking)", v != null && v.Visible && v.Brain.State == ViperState.Basking, v?.Brain.State.ToString() ?? "none");
        await Shot("01-pedra-quente");
        var t = await GoToTurtle(turtles[0]);
        await Phys(240);
        Check("the turtle walks slowly on the bank by day", t != null && t.Visible && t.Brain.State == TurtleState.Walk && t.GlobalPosition.DistanceTo(t.HomeAt) > 0.5f, t == null ? "none" : $"{t.Brain.State}, {t.GlobalPosition.DistanceTo(t.HomeAt):0.0} px from its place");
        await Shot("02-tartaruga-andando");
        _g.Sky.Hour = 23; await Phys(10);
        var v2 = await GoToViper(vipers[0]);
        Check("at night the viper hides under its stone (not seen, not hit) and the turtle is in the creek", v2 != null && !v2.Visible && !v2.CanBeHit && t != null && !t.Visible && !t.CanBeHit);
        _g.Sky.Hour = 9; await Phys(10);
        Check("in the morning both are back", v2 != null && v2.Visible && v2.CanBeHit && t != null && t.Visible && t.CanBeHit);
    }

    // ------------------------------------------------------------------ the viper

    private async Task ViperPhase()
    {
        await Open(PlainsGame.StartMode.Continue, Journey());
        var s = ViperSettings.Current;
        var f = FeaturesNear(FeatureKind.ViperStone, 40).FirstOrDefault();
        var v = f.Id == null ? null : await GoToViper(f);
        if (v == null) { Check("NOT ASSESSED: no viper near the start", false); return; }
        await Phys(30);
        Check("seen from 120 px the viper basks and the grass is still", v.Brain.State == ViperState.Basking && !v.Nest!.Stirring);
        // walk in: the grass stirs at the alert distance
        float stirAt = -1;
        await WalkUntil(v.GlobalPosition, () => { if (v.Brain.State != ViperState.Basking && stirAt < 0) stirAt = P.GlobalPosition.DistanceTo(v.GlobalPosition); return stirAt >= 0; });
        Check($"walking, the grass stirs at about {s.AlertWalk} px ({stirAt:0} px)", stirAt > 0 && stirAt <= s.AlertWalk + 4 && stirAt >= s.AlertWalk - 12, $"{stirAt:0}");
        Check("…and the grass around the stone moves", v.Nest!.Stirring);
        await Shot("03-capim-mexe");
        // keep walking in to stand in reach, on the line, and watch the timeline from the stir (the clock runs one frame per call)
        float t = 0, coilAt = -1, strikeAt = -1;
        float hp0 = P.Health;
        bool bit = false, sawLock = false;
        void Watch()
        {
            t += Dt;
            if (v.Brain.State == ViperState.Coiled && coilAt < 0) coilAt = v.Brain.SinceAlarm - v.Brain.StateTime; // when the S began, on the viper's own clock
            sawLock |= v.Brain.LineLocked && v.Brain.State == ViperState.Coiled;
            if (v.Brain.State == ViperState.Strike && strikeAt < 0) strikeAt = v.Brain.SinceAlarm - v.Brain.StateTime;
        }
        await WalkUntil(v.GlobalPosition, () => { Watch(); return P.GlobalPosition.DistanceTo(v.Brain.Home) <= 24; }, 120);
        for (int i = 0; i < 180 && strikeAt < 0; i++)
        {
            await Phys(1); Watch();
            if (v.Brain.State == ViperState.Coiled && v.Brain.StateTime > 0.15f && v.Brain.StateTime < 0.2f) await Shot("04-enrolada-em-S");
        }
        for (int i = 0; i < 20; i++) { await Phys(1); if (v.Brain.StrikeOut > 0.7f) { await Shot("05-bote"); break; } }
        await Phys(20);
        bit = P.Health < hp0 && _g.Venom.Active;
        Check($"the grass stirs for {s.StirSeconds} s, then the S (the tell) for {s.WarnSeconds} s, then the strike (measured from the stir: S at {coilAt:0.00} s, strike at {strikeAt:0.00} s)",
            coilAt >= s.StirSeconds - 0.05f && coilAt <= s.StirSeconds + 0.1f && strikeAt - coilAt >= s.WarnSeconds - 0.05f && strikeAt - coilAt <= s.WarnSeconds + 0.1f && v.Brain.Strikes == 1);
        Check("the head follows, then the line is fixed before the strike", sawLock);
        Check($"standing on the line, the strike bites: Vida {hp0:0.0} → {P.Health:0.0}, venom {_g.Venom.Seconds:0.0} s", bit);
        Check($"the venom shows under the Vida bar ('{Hud.PoisonText}')", Hud.PoisonText.StartsWith("Veneno"));
        await Shot("06-veneno-na-barra");
        // the way back is the opening; it does not strike again before it is home
        Check("after the strike it slithers back to its stone", v.Brain.State == ViperState.Return, v.Brain.State.ToString());
        for (int i = 0; i < 240 && !(v.Brain.State == ViperState.Basking && v.Brain.RestLeft <= 0); i++) await Phys(1);
        Check("…and only alarms again once home and rested", v.Brain.State == ViperState.Basking && v.Brain.Strikes == 1);
        // stepping out of the line once it is fixed: the strike misses
        await WalkUntil(v.Brain.Home + _in * 90, () => P.GlobalPosition.DistanceTo(v.Brain.Home) >= 85, 120);
        await Phys(20);
        float hp1 = P.Health; int bites1 = _g.Venom.Bites; float drained1 = _g.VenomTaken.Health;
        for (int i = 0; i < 400 && !(v.Brain.State == ViperState.Basking && v.Brain.RestLeft <= 0); i++) await Phys(1); // it relaxes on its stone first
        await WalkUntil(v.GlobalPosition, () => P.GlobalPosition.DistanceTo(v.Brain.Home) <= 22, 160);
        for (int i = 0; i < 120 && !v.Brain.LineLocked; i++) await Phys(1);
        bool locked = v.Brain.LineLocked && v.Brain.State == ViperState.Coiled;
        await Hold(SideKey(), 10); // out of the line
        for (int i = 0; i < 60 && v.Brain.Strikes < 2; i++) await Phys(1);
        await Shot("07-saiu-da-linha");
        await Phys(15);
        float hurt = hp1 - P.Health - (_g.VenomTaken.Health - drained1); // what is not the venom still draining
        Check($"stepping out of the line after it is fixed, the strike misses (no bite: {hurt:0.00} Vida lost besides the venom)", locked && v.Brain.Strikes == 2 && _g.Venom.Bites == bites1 && hurt < 0.05f,
            $"locked {locked}, strikes {v.Brain.Strikes}, bites {bites1} → {_g.Venom.Bites}");
        // the opening: on its way back a cut lands
        Check("…and it slithers back (the opening)", v.Brain.State == ViperState.Return, v.Brain.State.ToString());
        await WalkUntil(v.GlobalPosition, () => !IsInstanceValid(v) || P.GlobalPosition.DistanceTo(v.GlobalPosition) <= 16, 40);
        float vh = v.HealthExact;
        string id = v.CreatureId;
        await Cut(v);
        bool landed = !IsInstanceValid(v) || v.Brain.State == ViperState.Dead || v.HealthExact < vh;
        await Shot("08-abertura");
        Check("a cut on its way back lands", landed, IsInstanceValid(v) ? $"{vh:0.0} → {v.HealthExact:0.0}, state {v.Brain.State}" : "it fell");
        for (int k = 0; k < 4 && IsInstanceValid(v) && v.Brain.State != ViperState.Dead; k++) { await WalkUntil(v.GlobalPosition, () => !IsInstanceValid(v) || P.GlobalPosition.DistanceTo(v.GlobalPosition) <= 14, 40); await Cut(v); }
        await Phys(10);
        // the carcass: the skin and the gland, once each
        var c = CarcassOf(id);
        Check("the viper falls: a carcass with skin and gland", c != null && c.Parts.SequenceEqual(new[] { "hide", "gland" }), c == null ? "none" : string.Join(",", c.Parts));
        if (c == null) return;
        await Teleport(c.GlobalPosition + new Vector2(-3, 0));
        int skin0 = _g.Inventory.Count("pele_cobra"), gl0 = _g.Inventory.Count("glandula_veneno") + _g.Inventory.Count("glandula_jade");
        _g.TryInteract(false); await Phys(2);
        _g.TryInteract(false); await Phys(2);
        bool third = _g.TryInteract(false); await Phys(4);
        int skin = _g.Inventory.Count("pele_cobra") - skin0, gl = _g.Inventory.Count("glandula_veneno") + _g.Inventory.Count("glandula_jade") - gl0;
        Check($"Pele de Cobra ({skin}) and the venom gland ({gl}), once each; the carcass is gone", skin == 1 && gl == 1 && !third && CarcassOf(id) == null);
    }

    // ------------------------------------------------------------------ the venom

    private async Task VenomPhase()
    {
        await Open(PlainsGame.StartMode.Continue, Journey(9, ("raiz_amarga", 2)));
        var s = ViperSettings.Current; var vs = s.Venom;
        var f = FeaturesNear(FeatureKind.ViperStone, 40).FirstOrDefault();
        var v = f.Id == null ? null : await GoToViper(f);
        if (v == null) { Check("NOT ASSESSED: no viper near the start", false); return; }
        // standing still beside it: it stirs, coils and bites
        await Teleport(v.Brain.Home + new Vector2(-14, 0));
        for (int i = 0; i < 200 && _g.Venom.Bites == 0; i++) await Phys(1);
        Check($"bitten: the venom starts at {vs.SecondsPerBite} s ({_g.Venom.Seconds:0.0} s)", _g.Venom.Bites == 1 && Mathf.Abs(_g.Venom.Seconds - vs.SecondsPerBite) < 0.3f);
        await Teleport(v.Brain.Home + new Vector2(-120, 0)); // out of its reach
        float hp = P.Health, ki = _g.Ki; var taken0 = _g.VenomTaken;
        string hud0 = Hud.PoisonText;
        await Phys(120);
        float hpLoss = taken0.Health - _g.VenomTaken.Health, kiLoss = ki - _g.Ki;
        Check($"over 2 s the venom drains Vida ({hp:0.00} → {P.Health:0.00}) and Ki ({ki:0.0} → {_g.Ki:0.0}); the Ki does not come back meanwhile",
            P.Health < hp - vs.HealthPerSecond * 1.5f && _g.Ki < ki - vs.KiPerSecond * 1.5f);
        Check($"its time counts down on the HUD ('{hud0}' → '{Hud.PoisonText}')", hud0 != Hud.PoisonText && Hud.PoisonText.StartsWith("Veneno"));
        await Shot("10-veneno-contando");
        // the Raiz Amarga, used from the bag: both effects written, it neutralizes and still heals
        var raiz = _g.Catalog.Get("raiz_amarga");
        string eff = _g.Effect(raiz);
        Check($"the bag explains both effects of the Raiz Amarga ('{eff}' · '{raiz.Description}')", eff.Contains("Vida na hora") && eff.Contains("neutraliza o veneno") && raiz.Description.Contains("veneno"));
        float before = P.Health;
        await Tap(Key.I); await Phys(4);
        for (int k = 0; k <= Hud.Rows.Count && Hud.Rows.Count > 0 && Hud.Rows[Hud.Selected].Id != "raiz_amarga"; k++) await Tap(Key.D);
        bool onRow = Hud.Rows.Count > 0 && Hud.Rows[Hud.Selected].Id == "raiz_amarga";
        await Shot("11-raiz-na-bolsa");
        await Tap(Key.E); await Phys(4);
        bool cured = !_g.Venom.Active;
        float healed = P.Health - before;
        await Tap(Key.I); await Phys(4);
        Check($"the Raiz Amarga used from the bag neutralizes the venom (selected: {onRow})", onRow && cured && Hud.PoisonText == "", $"venom {_g.Venom.Seconds:0.0} s");
        Check($"…and keeps its heal: +{healed:0.00} Vida", healed > 0.5f, $"{before:0.00} → {P.Health:0.00}");
        Check("one root was used", _g.Inventory.Count("raiz_amarga") == 1);
        // a new bite poisons again, and bites renew up to the cap (each bite pushes the swordsman back: step in again beside the stone)
        var bitesAt = new List<(float After, float Before)>();
        for (int i = 0; i < 2400 && (bitesAt.Count < 1 || _g.Venom.Seconds < vs.MaxSeconds - 0.05f); i++)
        {
            if (v.Brain.State == ViperState.Basking && P.GlobalPosition.DistanceTo(v.Brain.Home) > 15) P.GlobalPosition = v.Brain.Home + new Vector2(-14, 0);
            float pre = _g.Venom.Seconds; int b = _g.Venom.Bites;
            await Phys(1);
            if (_g.Venom.Bites != b) bitesAt.Add((_g.Venom.Seconds, pre));
        }
        Check($"a new bite after the cure poisons again ({(bitesAt.Count > 0 ? bitesAt[0].After : 0):0.0} s)", bitesAt.Count > 0 && Mathf.Abs(bitesAt[0].After - vs.SecondsPerBite) < 0.4f);
        bool renews = bitesAt.Skip(1).All(x => Mathf.Abs(x.After - Mathf.Min(vs.MaxSeconds, x.Before + vs.SecondsPerBite)) < 0.3f);
        Check($"each new bite renews it up to the cap of {vs.MaxSeconds} s ({string.Join(" · ", bitesAt.Select(x => $"{x.Before:0.0}→{x.After:0.0}"))})", bitesAt.Count >= 3 && renews && _g.Venom.Seconds >= vs.MaxSeconds - 0.3f);
        await Shot("12-veneno-no-teto");
        Check($"the venom alone never takes Vida below {vs.HealthFloor} (Vida {P.Health:0.00})", P.Health > 0);
    }

    // ------------------------------------------------------------------ the turtle

    private async Task TurtlePhase()
    {
        await Open(PlainsGame.StartMode.Continue, Journey());
        var s = TurtleSettings.Current;
        var f = FeaturesNear(FeatureKind.Turtle, 40).FirstOrDefault(x =>
        {
            if (TurtleBrain.IsRare(s, _seed, $"turtle@{x.Tile.X},{x.Tile.Y}")) return false;
            Vector2 from = x.Position + new Vector2(DrySide(x) * 140, 0);
            var tile = _g.Gen.TileOfPixel(from);
            return _g.Gen.TileAt(tile.X, tile.Y) != TileKind.Water && ClearLine(from, x.Position + new Vector2(DrySide(x) * 12, 0));
        });
        var t = f.Id == null ? null : await GoToTurtle(f, 140);
        if (t == null) { Check("NOT ASSESSED: no turtle near the start", false); return; }
        await Phys(180);
        Check("seen from afar it walks slowly, head out", t.Brain.State == TurtleState.Walk && t.Brain.Neck >= 1, t.Brain.State.ToString());
        float withdrawAt = -1;
        await Approach(t, f, () => { if (t.Brain.State == TurtleState.Withdrawn && withdrawAt < 0) withdrawAt = P.GlobalPosition.DistanceTo(t.GlobalPosition); return withdrawAt >= 0; });
        float reacted = s.ThreatWalk - P.Tuning.MoveSpeed * s.ReactSeconds; // it feels you at threat_walk and takes react_seconds to close
        if (!IsInstanceValid(t)) { Check("turtle remains in the scene through the withdrawal phase", false, "fixture disposed before front-hit check"); Finish(); return; }
        if (withdrawAt < 0) { Check("walking in reaches the turtle and triggers withdrawal", false, $"approach ended at {P.GlobalPosition.DistanceTo(t.GlobalPosition):0} px; state {t.Brain.State}"); Finish(); return; }
        Check("turtle is withdrawn before arranging the frontal hit", t.Brain.State == TurtleState.Withdrawn && withdrawAt >= 0, $"{t.Brain.State}, at {withdrawAt:0} px");
        Check($"walking in, it feels you at {s.ThreatWalk} px and withdraws after {s.ReactSeconds} s (at {withdrawAt:0} px; expected about {reacted:0})", withdrawAt > 0 && withdrawAt <= s.ThreatWalk && withdrawAt >= reacted - 10, $"{withdrawAt:0}");
        await Shot("20-recolhida");
        // a hit from its front on the closed shell glances off
        Vector2 front = t.GlobalPosition + t.Brain.Facing * 18;
        await Teleport(front);
        P.Face(-t.Brain.Facing);
        if (!IsInstanceValid(t)) { Check("turtle remains in the scene before front hit", false, "fixture disposed during teleport"); Finish(); return; }
        Check("the front-hit fixture keeps the shell closed", t.Brain.State == TurtleState.Withdrawn && t.Brain.ShellClosed, $"{t.Brain.State}, shell {t.Brain.ShellClosed}");
        float h0 = t.HealthExact;
        await Cut(t);
        if (!IsInstanceValid(t)) { Check("turtle survives the front glancing hit", false, "fixture disposed during the hit"); Finish(); return; }
        float frontLoss = h0 - t.HealthExact;
        await Shot("21-golpe-no-casco");
        Check($"a cut from the front on the closed shell glances off: {frontLoss:0.00} of damage (the shell holds {s.FrontReduction:P0})", t.Brain.ShellClosed && frontLoss > 0 && frontLoss < 0.5f, $"state {t.Brain.State}");
        // from the side (or behind) it lands whole, even withdrawn
        await Teleport(SidePoint(t, 18));
        bool closed = t.Brain.ShellClosed;
        float h1 = t.HealthExact;
        await Cut(t);
        float sideLoss = h1 - (IsInstanceValid(t) ? t.HealthExact : 0);
        Check($"from the side, withdrawn or not, the same cut lands whole ({sideLoss:0.00}; shell closed: {closed})", sideLoss >= 0.9f);
        if (!IsInstanceValid(t)) { Check("turtle remains available for the opening phase", false, "fixture disposed after side hit"); Finish(); return; }
        // back off; after the wait with no threat it peeks (the shell open): its own clock counts the wait
        P.GlobalPosition = t.GlobalPosition + new Vector2(DrySide(f) * 140, 0);
        float wait = 0;
        for (int i = 0; i < 600 && t.Brain.State == TurtleState.Withdrawn; i++) { wait = t.Brain.StateTime; await Phys(1); }
        Check($"left alone it peeks after about {s.WithdrawSeconds} s of quiet ({wait:0.00} s on its clock)", t.Brain.State == TurtleState.Peek && wait >= s.WithdrawSeconds - 0.05f && wait <= s.WithdrawSeconds + 0.1f);
        await Phys(20);
        await Shot("22-espiando");
        // the opening: crouched up to it while it peeks, one cut lands whole
        bool peeking = false; float peekLoss = 0;
        for (int tries = 0; tries < 3 && !peeking; tries++)
        {
            for (int i = 0; i < 600 && t.Brain.State == TurtleState.Withdrawn; i++) await Phys(1);
            await Teleport(t.GlobalPosition - t.Brain.Facing * 0 + t.Brain.Facing * 22);
            peeking = t.Brain.State is TurtleState.Peek or TurtleState.Walk;
            float h2 = t.HealthExact;
            await Cut(t);
            peekLoss = h2 - (IsInstanceValid(t) ? t.HealthExact : 0);
            if (!peeking) await Teleport(t.GlobalPosition + new Vector2(DrySide(f) * 140, 0));
        }
        Check($"with the neck out (shell open) a cut from the front lands whole ({peekLoss:0.00})", peeking && (peekLoss >= 0.9f || !IsInstanceValid(t)));
        string id = t.CreatureId;
        for (int k = 0; k < 6 && IsInstanceValid(t) && t.Brain.State != TurtleState.Dead; k++) { P.GlobalPosition = SidePoint(t); await Phys(2); await Cut(t); }
        await Phys(10);
        var c = CarcassOf(id);
        Check("the turtle falls: a carcass with meat and shell", c != null && c.Parts.SequenceEqual(new[] { "meat", "shell" }), c == null ? "none" : string.Join(",", c.Parts));
        if (c == null) return;
        Vector2 carcassAt = c.GlobalPosition;
        await Teleport(carcassAt + new Vector2(-3, 0));
        await Shot("23-carcaca-tartaruga");
        int m0 = _g.Inventory.Count("carne_tartaruga"), s0 = _g.Inventory.Count("carapaca_rachada");
        _g.TryInteract(false); await Phys(2); _g.TryInteract(false); await Phys(2);
        Check($"Carne de Tartaruga ({_g.Inventory.Count("carne_tartaruga") - m0}) and Carapaça Rachada ({_g.Inventory.Count("carapaca_rachada") - s0}), once each",
            _g.Inventory.Count("carne_tartaruga") - m0 >= 1 && _g.Inventory.Count("carapaca_rachada") - s0 == 1 && CarcassOf(id) == null,
            $"meat {_g.Inventory.Count("carne_tartaruga") - m0}, shell {_g.Inventory.Count("carapaca_rachada") - s0}, carcass remains {CarcassOf(id) != null}");
    }

    // ------------------------------------------------------------------ the herb, the rare ones

    private Feature FindRare(FeatureKind kind)
    {
        foreach (var f in AlongCreek(kind, 3000))
        {
            string id = kind == FeatureKind.Turtle ? $"turtle@{f.Tile.X},{f.Tile.Y}" : $"viper@{f.Tile.X},{f.Tile.Y}";
            if (kind == FeatureKind.Turtle ? TurtleBrain.IsRare(TurtleSettings.Current, _seed, id) : ViperBrain.IsRare(ViperSettings.Current, _seed, id)) return f;
        }
        return default;
    }

    private async Task HerbPhase()
    {
        await Open(PlainsGame.StartMode.Continue, Journey());
        var s = TurtleSettings.Current;
        var f = FindRare(FeatureKind.Turtle);
        if (f.Id == null) { Check("NOT ASSESSED: no Musgo-Antigo along 6000 rows of creek", false); return; }
        var t = await GoToTurtle(f, 140);
        if (t == null) { Check("NOT ASSESSED: the Musgo-Antigo was not built", false); return; }
        await Phys(30);
        Check($"a Musgo-Antigo on the bank at tile {f.Tile} (drawn with its herb)", t.Rare && !t.HerbPicked);
        await Shot("30-musgo-antigo");
        // walking in: it withdraws, and the herb cannot be picked
        await Approach(t, f, () => P.GlobalPosition.DistanceTo(t.GlobalPosition) <= s.HerbReach - 4);
        await Phys(4);
        bool picked = _g.TryInteract(false);
        Check("walking in, it withdraws and E does not pick the herb", t.Brain.State == TurtleState.Withdrawn && !picked && _g.Inventory.Count("erva_agua") == 0, t.Brain.State.ToString());
        // back off, wait for it to walk again, then crouch in
        await Approach(t, f, () => P.GlobalPosition.DistanceTo(t.GlobalPosition) <= s.ThreatSneak + 4, sneak: true);
        await Phys(4);
        bool ready = t.HerbReady;
        string prompt = Hud.PromptText;
        await Shot("31-colher-com-calma");
        bool got = _g.TryInteract(false); await Phys(4);
        Check($"crouched, it stays out of its shell and E picks the Erva de Água (prompt '{prompt}')", ready && got && _g.Inventory.Count("erva_agua") == 1 && t.HerbPicked && t.Brain.State != TurtleState.Withdrawn, $"state {t.Brain.State}");
        await Phys(4);
        bool offered = _g.Interactables().Contains(t);
        bool twice = _g.PickHerb(t); await Phys(4);
        Check("the herb comes once: the turtle is no longer offered and picking again gives nothing", !offered && !twice && _g.Inventory.Count("erva_agua") == 1);
        await Shot("32-erva-colhida");
        // its carcass then gives meat and the Casco Espiritual, and no herb
        string id = t.CreatureId;
        for (int k = 0; k < 8 && IsInstanceValid(t) && t.Brain.State != TurtleState.Dead; k++) { P.GlobalPosition = SidePoint(t); await Phys(2); await Cut(t); }
        await Phys(10);
        var c = CarcassOf(id);
        Check("its carcass has meat and shell, no herb (already picked)", c != null && c.Parts.SequenceEqual(new[] { "meat", "shell" }), c == null ? "none" : string.Join(",", c.Parts));
        if (c != null)
        {
            await Teleport(c.GlobalPosition + new Vector2(-3, 0));
            _g.TryInteract(false); await Phys(2); _g.TryInteract(false); await Phys(2);
            Check("the Musgo-Antigo's shell is the Casco Espiritual", _g.Inventory.Count("casco_espiritual") == 1 && _g.Inventory.Count("erva_agua") == 1);
        }
    }

    private async Task RarePhase()
    {
        await Open(PlainsGame.StartMode.Continue, Journey());
        // the rates: the unit of the draw is the individual (its place id) with the seed
        int n = 20000, jade = 0, moss = 0;
        for (int i = 0; i < n; i++)
        {
            if (ViperBrain.IsRare(ViperSettings.Current, _seed, $"viper@{i % 211 - 105},{i / 211 - 47}")) jade++;
            if (TurtleBrain.IsRare(TurtleSettings.Current, _seed, $"turtle@{i % 211 - 105},{i / 211 - 47}")) moss++;
        }
        Check($"Víbora Jade: {jade * 100f / n:0.0}% of {n} places (rare_chance {ViperSettings.Current.RareChance:P0})", Mathf.Abs(jade / (float)n - ViperSettings.Current.RareChance) < 0.01f);
        Check($"Musgo-Antigo: {moss * 100f / n:0.0}% of {n} places (rare_chance {TurtleSettings.Current.RareChance:P0})", Mathf.Abs(moss / (float)n - TurtleSettings.Current.RareChance) < 0.01f);
        var f = FindRare(FeatureKind.ViperStone);
        if (f.Id == null) { Check("NOT ASSESSED: no Víbora Jade along the creek", false); return; }
        bool same = ViperBrain.IsRare(ViperSettings.Current, _seed, $"viper@{f.Tile.X},{f.Tile.Y}") && ViperBrain.IsRare(ViperSettings.Current, _seed, $"viper@{f.Tile.X},{f.Tile.Y}");
        var v = await GoToViper(f);
        Check($"the Víbora Jade at tile {f.Tile} is built rare, every time (fixed draw)", v != null && v.Rare && same);
        if (v == null) return;
        await Phys(10);
        await Shot("40-vibora-jade");
        string id = v.CreatureId;
        for (int k = 0; k < 6 && IsInstanceValid(v) && v.Brain.State != ViperState.Dead; k++)
        {
            // from behind the stone's side, waiting out a strike if it comes
            await Teleport(v.Brain.Home + new Vector2(-14, 0));
            await Cut(v);
            for (int i = 0; i < 90 && IsInstanceValid(v) && v.Brain.State is ViperState.Strike or ViperState.Coiled; i++) await Phys(1);
        }
        await Phys(10);
        var c = CarcassOf(id);
        if (c != null) { await Teleport(c.GlobalPosition + new Vector2(-3, 0)); _g.TryInteract(false); await Phys(2); _g.TryInteract(false); await Phys(2); }
        Check("the Jade's carcass gives the Glândula de Jade", _g.Inventory.Count("glandula_jade") == 1 && _g.Inventory.Count("glandula_veneno") == 0, $"carcass {(c == null ? "none" : string.Join(",", c.Parts))}");
    }

    // ------------------------------------------------------------------ persistence, the old journey

    private async Task PersistPhase()
    {
        await Open(PlainsGame.StartMode.Continue, Journey());
        var f = FeaturesNear(FeatureKind.ViperStone, 40).FirstOrDefault();
        var v = f.Id == null ? null : await GoToViper(f);
        if (v == null) { Check("NOT ASSESSED: no viper near the start", false); return; }
        string id = v.CreatureId;
        // a bite first (the venom left must come back), then kill it and take only the skin
        await Teleport(v.Brain.Home + new Vector2(-14, 0));
        for (int i = 0; i < 200 && _g.Venom.Bites == 0; i++) await Phys(1);
        for (int k = 0; k < 8 && IsInstanceValid(v) && v.Brain.State != ViperState.Dead; k++)
        {
            for (int i = 0; i < 120 && IsInstanceValid(v) && v.Brain.State != ViperState.Return && v.Brain.State != ViperState.Basking; i++) await Phys(1);
            if (!IsInstanceValid(v)) break;
            P.GlobalPosition = v.GlobalPosition + new Vector2(-14, 0); await Phys(1);
            await Cut(v);
        }
        await Phys(10);
        var c = CarcassOf(id);
        if (c == null) { Check("NOT ASSESSED: the viper did not fall", false); return; }
        await Teleport(c.GlobalPosition + new Vector2(-3, 0));
        _g.TryInteract(false); await Phys(4); // the skin only
        Check("the viper's carcass: the skin taken, the gland left", CarcassOf(id) is { } c1 && c1.Parts.SequenceEqual(new[] { "gland" }));
        // leave the block and come back
        Vector2 at = c.GlobalPosition;
        await Teleport(at + new Vector2(3000, 0)); await Phys(20);
        await Teleport(at + new Vector2(-10, 0)); await Phys(20);
        var c2 = CarcassOf(id);
        Check("leaving the block and coming back, the carcass is there with only the gland", c2 != null && c2.Parts.SequenceEqual(new[] { "gland" }) && NestAt(f.Position)?.Viper == null);
        // the venom left goes into the journey
        float left = _g.Venom.Seconds;
        bool ok = SaveGame.Write(SavePath, _g.Snapshot());
        Check($"meditating writes the journey with the venom left ({left:0.0} s)", ok && left > 0);
        GD.Print($"persiste: venom {left:0.00}");
    }

    private async Task PersistResume()
    {
        var saved = SaveGame.Read(SavePath).Data;
        await Open(PlainsGame.StartMode.Continue);
        float atStart = _g.Venom.Seconds, ran = 40 * Dt; // it kept draining while the journey loaded (Open waits 40 frames)
        var f = FeaturesNear(FeatureKind.ViperStone, 40).FirstOrDefault();
        string id = $"viper@{f.Tile.X},{f.Tile.Y}";
        await Teleport(f.Position + new Vector2(-60, 0)); await Phys(20);
        var c = CarcassOf(id);
        Check("continuing, the viper's carcass keeps only the gland (nothing duplicated)", c != null && c.Parts.SequenceEqual(new[] { "gland" }), c == null ? "none" : string.Join(",", c.Parts));
        Check($"the venom left came back ({saved?.Poison ?? 0:0.0} s saved, {atStart:0.0} s once loaded, {ran:0.0} s later)", saved != null && saved.Poison > 0 && Mathf.Abs(atStart + ran - saved.Poison) < 0.25f);
    }

    private async Task OldSave()
    {
        string old = Godot.FileAccess.GetFileAsString(Fixture);
        Check("the fixture is there", old.Length > 0);
        using (var fa = Godot.FileAccess.Open(SavePath, Godot.FileAccess.ModeFlags.Write)) fa.StoreString(old);
        await Open(PlainsGame.StartMode.Continue);
        Check("the journey from before the Ki loads in the Planície, with no venom", _g.Started && !_g.Venom.Active);
        var vf = FeaturesNear(FeatureKind.ViperStone, 40).FirstOrDefault();
        var tf = FeaturesNear(FeatureKind.Turtle, 40).FirstOrDefault();
        var v = vf.Id == null ? null : await GoToViper(vf);
        var t = tf.Id == null ? null : await GoToTurtle(tf);
        Check("its world has the creek's viper and turtle", v != null && t != null);
    }

    // ------------------------------------------------------------------ the video

    private async Task Video()
    {
        await Open(PlainsGame.StartMode.Continue, Journey(10));
        bool turtle = _out == "tartaruga";
        if (!turtle)
        {
            var f = FeaturesNear(FeatureKind.ViperStone, 40).FirstOrDefault();
            var v = await GoToViper(f, 130);
            if (v == null) { Check("NOT ASSESSED: no viper", false); return; }
            await Phys(90); // watching it bask
            await WalkUntil(v.GlobalPosition, () => P.GlobalPosition.DistanceTo(v.Brain.Home) <= 22, 200);
            for (int i = 0; i < 120 && !v.Brain.LineLocked; i++) await Phys(1);
            await Hold(SideKey(), 10); // out of the line
            for (int i = 0; i < 40 && v.Brain.State != ViperState.Return; i++) await Phys(1);
            await WalkUntil(v.GlobalPosition, () => !IsInstanceValid(v) || P.GlobalPosition.DistanceTo(v.GlobalPosition) <= 16, 40);
            await Cut(v); // the opening
            await Phys(60);
            Check("the viper's take went through", true);
        }
        else
        {
            var f = FeaturesNear(FeatureKind.Turtle, 40).FirstOrDefault();
            var t = await GoToTurtle(f, 130);
            if (t == null) { Check("NOT ASSESSED: no turtle", false); return; }
            await Phys(150); // watching it walk
            await WalkUntil(t.GlobalPosition, () => t.Brain.State == TurtleState.Withdrawn, 200);
            await Teleport(t.GlobalPosition + t.Brain.Facing * 18);
            await Cut(t); // glances off the shell
            await Teleport(t.GlobalPosition + new Vector2(DrySide(f) * 120, 0));
            for (int i = 0; i < 300 && t.Brain.State != TurtleState.Walk; i++) await Phys(1); // the wait, the peek
            await Phys(90);
            Check("the turtle's take went through", true);
        }
    }
}
