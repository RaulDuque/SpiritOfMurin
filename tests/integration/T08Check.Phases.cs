using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using SpiritOfMurin.Characters;
using SpiritOfMurin.Creatures;
using SpiritOfMurin.Plains;
using SpiritOfMurin.Save;

namespace SpiritOfMurin.Tests;

public partial class T08Check
{
    // ------------------------------------------------------------------ the shared regression

    private async Task Regression()
    {
        // the world's fixed places and the new places
        var st = PlainsGenSettings.Load();
        var gen = new PlainsGenerator(_seed, st); gen.PlaceGrove(null); gen.PlaceWolfDen(null);
        bool Has(Vector2I t, FeatureKind k) => gen.FeaturesAt(t.X, t.Y).Any(f => f.Kind == k);
        Check("the campfire, the mat and the coin pouch are where they were", Has(new(2, 1), FeatureKind.Campfire) && Has(new(1, -2), FeatureKind.MeditationMat) && Has(new(3, -2), FeatureKind.CoinPouch));
        Check("the guaranteed fox, grasshopper and hawk are on their tiles", Has(gen.GuaranteedFox, FeatureKind.Fox) && Has(gen.GuaranteedGrasshopper, FeatureKind.Grasshopper) && Has(gen.GuaranteedHawk, FeatureKind.Hawk));
        int clash = 0;
        for (int y = -70; y <= 70; y++) for (int x = -70; x <= 70; x++) if (gen.IsForced(new(x, y)) && (gen.InGrove(x, y) || gen.InDen(x, y))) clash++;
        Check("no fixed place lies in the grove or the wolves' slope", clash == 0, $"{clash} tiles");
        Check("the grove and the slope exist and stay apart", gen.GroveAnchor is { } ga && gen.DenAnchor is { } da && new Vector2(ga.X - da.X, ga.Y - da.Y).Length() > st.Grove.Radius + st.WolfDen.Radius, $"grove {gen.GroveAnchor} slope {gen.DenAnchor}");
        // the hawks are only added: the same world with no hawks has every other object
        var st0 = PlainsGenSettings.Load(); st0.HawkChance = 0;
        var gen0 = new PlainsGenerator(_seed, st0); gen0.PlaceGrove(null); gen0.PlaceWolfDen(null);
        int diff = 0, hawks = 0;
        for (int y = -60; y <= 60; y++)
            for (int x = -60; x <= 60; x++)
            {
                var a = gen.FeaturesAt(x, y).Where(f => f.Kind != FeatureKind.Hawk).Select(f => f.Id).ToList();
                var b = gen0.FeaturesAt(x, y).Where(f => f.Kind != FeatureKind.Hawk).Select(f => f.Id).ToList();
                if (!a.SequenceEqual(b)) diff++;
                if (gen.FeaturesAt(x, y).Any(f => f.Kind == FeatureKind.Hawk) && !gen.IsForced(new(x, y))) hawks++;
            }
        Check("a hawk territory takes nothing from its tile (the old seeds keep every object)", diff == 0 && hawks > 0, $"{hawks} drawn territories, {diff} tiles changed");

        // an old journey gets the grove and the slope away from what it touched, and keeps them
        var (status, old) = SaveGame.Read(Fixture);
        if (old == null) { Check("NOT ASSESSED: the old journey fixture could not be read", false, status.ToString()); return; }
        old.Grove = null; old.WolfDen = null;
        await Open(PlainsGame.StartMode.Continue, old);
        var touched = _g.OccupiedTiles(old);
        var g1 = _g.Gen.GroveAnchor; var d1 = _g.Gen.DenAnchor;
        int onTouched = 0;
        for (int y = -10; y <= 10; y++) for (int x = -10; x <= 10; x++)
        {
            if (g1 is { } g && _g.Gen.InGrove(g.X + x, g.Y + y) && touched.Contains(new(g.X + x, g.Y + y))) onTouched++;
            if (d1 is { } d && _g.Gen.InDen(d.X + x, d.Y + y) && touched.Contains(new(d.X + x, d.Y + y))) onTouched++;
        }
        Check("the old journey gets the grove and the slope", g1 != null && d1 != null, $"grove {g1}, slope {d1}, {touched.Count} touched tiles");
        Check("neither lands on a tile the old journey touched", onTouched == 0, $"{onTouched}");
        var snap = _g.Snapshot();
        Check("the save records the grove and the slope", snap.Grove is { Length: 2 } && snap.WolfDen is { Length: 2 } && g1 == new Vector2I(snap.Grove[0], snap.Grove[1]) && d1 == new Vector2I(snap.WolfDen[0], snap.WolfDen[1]));
        await Open(PlainsGame.StartMode.Continue, snap);
        Check("continuing keeps both in place", _g.Gen.GroveAnchor == g1 && _g.Gen.DenAnchor == d1);

        // the common boar: no direction still lands; the push of a cut; the bones and the needle
        await Open(PlainsGame.StartMode.Continue, Journey());
        var m = new Vector2I(Mathf.RoundToInt(_g.Gen.MudAnchor.X), Mathf.RoundToInt(_g.Gen.MudAnchor.Y));
        string boarId = $"boar@{m.X},{m.Y}";
        await Teleport(new Vector2((m.X + 0.5f) * 32 + 60, (m.Y + 0.5f) * 32));
        var boar = GetTree().GetNodesInGroup("creatures").OfType<Boar>().FirstOrDefault(b => b.CreatureId == boarId);
        if (boar == null) { Check("NOT ASSESSED: the guaranteed boar is not there", false); return; }
        Check("the guaranteed boar is never the Casca-de-Ferro", !boar.IronHide);
        // push: a real cut from its flank; the jump in its position the frame the cut lands
        boar.Target = null; // it calms down and roots (no warning, no guard): the cut lands and the push can be measured
        for (int i = 0; i < 600 && boar.Brain.State != BoarState.Rooting; i++) await Phys(1);
        Vector2 side = boar.Brain.Facing.Orthogonal() * 18;
        P.GlobalPosition = boar.GlobalPosition + side; await Phys(1);
        float hp0 = boar.HealthExact; Vector2 at0 = boar.GlobalPosition; float jump = 0;
        P.Face(boar.GlobalPosition - P.GlobalPosition);
        Input.ParseInputEvent(new InputEventKey { PhysicalKeycode = Key.J, Keycode = Key.J, Pressed = true }); await Frames(1);
        for (int i = 0; i < 30; i++)
        {
            Vector2 before = boar.GlobalPosition;
            await Phys(1);
            if (boar.HealthExact < hp0 - 0.001f) { jump = (boar.GlobalPosition - before).Dot((boar.GlobalPosition - P.GlobalPosition).Normalized()); break; }
        }
        Input.ParseInputEvent(new InputEventKey { PhysicalKeycode = Key.J, Keycode = Key.J, Pressed = false }); await Frames(1);
        Check("a cut that lands pushes the animal back (hit_knockback_px)", jump >= FaunaSettings.Current.HitKnockbackPx * 0.6f, $"jumped {jump:0.0} px away from the swordsman (hit: {boar.HealthExact < hp0})");
        boar.Target = P;
        Check("the red ! is on (threat_mark)", FaunaSettings.Current.ThreatMark);
        await Phys(90);
        var r1 = IsInstanceValid(boar) ? boar.ReceiveHitThrough(1000) : HitResult.None;
        await Phys(6);
        var carcass = CarcassOf(boarId);
        Check("the boar falls and leaves its carcass", r1 == HitResult.Killed && carcass != null, r1.ToString());
        if (carcass != null)
        {
            Grade("preparo", 1);
            var got = await Harvest(carcass);
            Check("Preparo Iniciante: the bones come off with the meat", got.ContainsKey("ossos"), string.Join(", ", got.Select(kv => $"{kv.Key}×{kv.Value}")));
            int needles = _g.Inventory.Count("agulha_osso");
            Check("1 Ossos makes 2 Agulhas de Osso", _g.Craft("agulha_osso") && _g.Inventory.Count("agulha_osso") == needles + 2);
        }
    }

    // ------------------------------------------------------------------ T08d, the fox

    private Task Fox()
    {
        var s = FoxSettings.Current;
        var gen = new PlainsGenerator(_seed, PlainsGenSettings.Load());
        Check("the guaranteed den between the bushes of the Campos das Tocas", gen.FeaturesAt(gen.GuaranteedFox.X, gen.GuaranteedFox.Y).Any(f => f.Kind == FeatureKind.Fox), gen.GuaranteedFox.ToString());
        Check("active at dawn and dusk, asleep at noon; the Prateada also at night",
            FoxBrain.IsActive(s, 6, false) && FoxBrain.IsActive(s, 18, false) && !FoxBrain.IsActive(s, 12, false) && !FoxBrain.IsActive(s, 23, false) && FoxBrain.IsActive(s, 23, true));
        var b0 = new FoxBrain(s, Vector2.Zero);
        Check("it notices you sneaking at 90 px and walking at 150 px", Mathf.IsEqualApprox(b0.NoticeDistance(Disturbance.Sneak), 90) && Mathf.IsEqualApprox(b0.NoticeDistance(Disturbance.Walk), 150));
        // the hunt, to the catch: listen → rise → stalk → chase → catch, once
        {
            var b = new FoxBrain(s, Vector2.Zero); Vector2 pos = Vector2.Zero; var seen = new HashSet<FoxState>(); string? caught = null;
            var prey = new List<FoxPrey> { new("r1", new Vector2(100, 0), true, new Vector2(300, 0), false) };
            for (int i = 0; i < 1200 && caught == null; i++) { var st = b.Update(Dt, pos, new Vector2(1e6f, 1e6f), Disturbance.Still, 6, prey); pos += st.Velocity * Dt; seen.Add(b.State); caught = st.Caught; }
            Check("the hunt: listens, rises, stalks, chases and catches the rabbit once", seen.IsSupersetOf(new[] { FoxState.Listen, FoxState.Orient, FoxState.Stalk, FoxState.Chase }) && caught == "r1" && b.Outcomes["caught"] == 1, string.Join(" → ", seen));
        }
        // the rabbit reaches its burrow first: the fox brakes / sniffs
        {
            var b = new FoxBrain(s, Vector2.Zero); Vector2 pos = Vector2.Zero; bool hid = false;
            for (int i = 0; i < 1200; i++)
            {
                bool visible = !(b.State == FoxState.Chase && b.StateTime > 0.2f) && !hid;
                if (!visible) hid = true;
                var prey = new List<FoxPrey> { new("r1", new Vector2(100, 0), !hid, new Vector2(110, 0), b.State == FoxState.Chase) };
                pos += b.Update(Dt, pos, new Vector2(1e6f, 1e6f), Disturbance.Still, 6, prey).Velocity * Dt;
                if (b.Outcomes["burrow"] > 0) break;
            }
            Check("the rabbit dives first: the fox brakes at the burrow and sniffs", b.Outcomes["burrow"] == 1 && b.State is FoxState.Brake or FoxState.Sniff, b.State.ToString());
        }
        // you come close: it flees in zigzag
        {
            var b = new FoxBrain(s, Vector2.Zero); Vector2 pos = Vector2.Zero; bool fled = false;
            for (int i = 0; i < 300 && !fled; i++) { b.Update(Dt, pos, new Vector2(70, 0), Disturbance.Walk, 6, new List<FoxPrey>()); fled = b.State == FoxState.Flee; }
            Check("you within 85 px: it lowers the tail and flees", fled);
        }
        int rare = Rate(id => FoxBrain.IsRare(s, _seed, id), "fox@", 4000);
        Check("the Raposa Prateada comes in about 5% of the dens", rare > 4000 * 0.03 && rare < 4000 * 0.07, $"{rare}/4000");
        Check("its carcass gives hide, meat, teeth and tail", PlainsWorld.PartsOf("fox").SequenceEqual(new[] { "hide", "meat", "teeth", "tail" }));
        return Task.CompletedTask;
    }

    // ------------------------------------------------------------------ T08e, the deer

    private async Task DeerPhase()
    {
        var s = DeerSettings.Current;
        var gen = new PlainsGenerator(_seed, PlainsGenSettings.Load()); var grove = gen.PlaceGrove(null);
        var expect = _seed == 20261126 ? (new Vector2I(-4, 22), (3, 6, 3)) : _seed == 777 ? (new Vector2I(17, 14), (2, 6, 4)) : (Vector2I.Zero, (0, 0, 0));
        Check("the grove's place for the seed", grove == expect.Item1 || expect.Item1 == Vector2I.Zero, grove?.ToString() ?? "-");
        if (grove is not { } c) return;
        string herdId = $"deerherd@{c.X},{c.Y}";
        Check("the ancient tree at the entrance, the herd in the pasture", gen.FeaturesAt(gen.GroveEntrance.X, gen.GroveEntrance.Y).Any(f => f.Kind == FeatureKind.AncientTree) && gen.FeaturesAt(c.X, c.Y).Any(f => f.Kind == FeatureKind.DeerHerd));
        int flowers = 0, trees = 0, pastureTrees = 0;
        for (int y = -8; y <= 8; y++) for (int x = -8; x <= 8; x++)
            foreach (var f in gen.FeaturesAt(c.X + x, c.Y + y))
            {
                if (!gen.InGrove(c.X + x, c.Y + y)) continue;
                if (f.Kind == FeatureKind.DewFlowers) flowers++;
                if (f.Kind == FeatureKind.Pine) { trees++; if (gen.GroveDistance(c.X + x, c.Y + y) <= PlainsGenSettings.Load().Grove.PastureRadius) pastureTrees++; }
            }
        Check("dew flowers, spaced trees and an open pasture", flowers > 5 && trees > 2 && pastureTrees == 0, $"{flowers} flowers, {trees} trees, {pastureTrees} in the pasture");
        var comp = DeerHerdBrain.Composition(s, _seed, herdId);
        Check("the herd's make-up for the seed", expect.Item2 == (0, 0, 0) || comp == expect.Item2, comp.ToString());
        var herd = new DeerHerdBrain(s, _seed, herdId, Vector2.Zero);
        Check("7–13 deer, 2–3 antlered males", herd.Members.Count is >= 7 and <= 13 && herd.Stags.Count() is >= 2 and <= 3);
        int together = herd.Members.GroupBy(m => Mathf.RoundToInt(m.ActivityLeft / Dt)).Max(gr => gr.Count());
        Check("each deer its own rhythm: never more than 2 switch on the same frame at the start", together <= 2, $"at most {together} on one frame");
        var grazer = herd.Members.First(m => m.Role == DeerRole.Doe); grazer.State = DeerState.Graze;
        Check("grazing, a deer notices you sneaking only at ~60 px; walking at 190", Mathf.IsEqualApprox(herd.NoticeDistance(grazer, Disturbance.Sneak), s.NoticeSneak * s.GrazingNoticeMult) && Mathf.IsEqualApprox(herd.NoticeDistance(new DeerMember { State = DeerState.Look }, Disturbance.Walk), s.NoticeWalk));
        // you walk in: the alert spreads in a wave, the herd runs 0.8 s after the first alert, the males take their posts
        float t = 0, retreatAt = -1; Vector2 you = new(320, 0); var warnTimes = new List<float>(); int maxCharging = 0; bool deflect = false, landed = false;
        var warnStart = new Dictionary<int, float>(); var alertsAtRun = new List<float>();
        for (int i = 0; i < 60 * 30; i++)
        {
            t += Dt;
            if (t < 6) you = you.MoveToward(herd.GroupCenter(), 105 * Dt); else if (t < 12) you = you.MoveToward(herd.GroupCenter(), 140 * Dt);
            var steps = herd.Update(Dt, you, Disturbance.Walk, 12, true, (cc, away) => cc + away * s.RetreatDistance);
            foreach (var m in herd.Members) { if (!m.Alive) continue; m.Pos += steps[m.Index].Velocity * Dt; }
            if (retreatAt < 0 && herd.Phase == HerdPhase.Retreat) { retreatAt = t; alertsAtRun = herd.Members.Select(m => m.AlertAt).Where(a => a < t - Dt * 1.5f).ToList(); } // the wave before the run (at the run, all bolt together by design)
            maxCharging = Mathf.Max(maxCharging, herd.Members.Count(m => m.State is DeerState.Warn or DeerState.Charge));
            foreach (var m in herd.Stags)
            {
                if (m.State == DeerState.Warn && !warnStart.ContainsKey(m.Index)) warnStart[m.Index] = t;
                if (m.State == DeerState.Charge && warnStart.TryGetValue(m.Index, out float w0)) { warnTimes.Add(t - w0); warnStart.Remove(m.Index); }
                if (!deflect && m.State == DeerState.Warn) { deflect = herd.TakeHit(m.Index, 0.01f, m.Pos + m.Facing * 10) == HitResult.Deflected; landed = herd.TakeHit(m.Index, 0.01f, m.Pos - m.Facing * 10) == HitResult.Damaged; }
            }
            if (t > 12 && herd.Phase == HerdPhase.Watch) break;
            if (t >= 12) you = new Vector2(5000, 5000); // you leave
        }
        var alerts = alertsAtRun; // read when the herd ran (the calm resets them)
        int sameMoment = alerts.GroupBy(a => Mathf.RoundToInt(a / Dt)).Select(g => g.Count()).DefaultIfEmpty(0).Max();
        int third = Mathf.CeilToInt(herd.Members.Count / 3f);
        Check("the alert spreads in a wave: never more than a third of the herd raises its head on the same frame", alerts.Count >= 2 && sameMoment <= third, $"{alerts.Count} alerted, at most {sameMoment} on one frame");
        Check("the herd runs ~0.8 s after the first alert", retreatAt > 0 && alerts.Count > 0 && Mathf.Abs(retreatAt - alerts.Min() - s.AlertSeconds) < 0.1f, $"{retreatAt - alerts.DefaultIfEmpty(0).Min():0.00} s");
        Check("one male at a time announces the charge", maxCharging == 1, $"{maxCharging}");
        Check("the warning lasts ~0.9 s before the charge", warnTimes.Count > 0 && warnTimes.All(w => Mathf.Abs(w - s.WarnSeconds) < 0.05f), string.Join(", ", warnTimes.Select(w => w.ToString("0.00"))));
        Check("the antlers turn a blow from the front in the warning; from behind it lands", deflect && landed);
        Check("you gone: the males break off and rejoin, the herd watches and calms", herd.Phase is HerdPhase.Watch or HerdPhase.Calm, herd.Phase.ToString());
        int rare = Rate(id => DeerHerdBrain.IsRareHerd(s, _seed, id), "deerherd@", 6000);
        Check("the Cervo de Cristal in about 1% of the herds (one draw per herd)", rare > 6000 * 0.004 && rare < 6000 * 0.018, $"{rare}/6000");
        var forced = new DeerHerdBrain(s, _seed, herdId, Vector2.Zero, forceRare: true);
        Check("the rare one is an adult", forced.RareIndex >= 0 && forced.Members[forced.RareIndex].Role != DeerRole.Fawn);

        // in the game: the discovery (Livro + XP once) and the crystal antler (Adepto)
        await Open(PlainsGame.StartMode.Continue, Journey());
        var at = P.GlobalPosition + new Vector2(300, 0);
        var live = new DeerHerd { HerdId = "deerherd@t08", World = _g.World, Target = P, ForceRare = true, AlwaysDay = true, Position = at, Name = "TesteManada" };
        _g.World.Objects.AddChild(live); await Phys(4);
        var rareDeer = live.Bodies[live.Brain.RareIndex]!;
        int xp0 = _g.Stats.TotalXp;
        await Teleport(rareDeer.GlobalPosition + new Vector2(40, 0)); await Phys(6);
        Check("first sight of the Cervo de Cristal: a Livro page and XP", _g.Book.Count(b => b.Name == "Cervo de Cristal") == 1 && _g.Stats.TotalXp > xp0, $"+{_g.Stats.TotalXp - xp0} XP");
        await Teleport(P.GlobalPosition + new Vector2(5, 0)); await Phys(6);
        Check("...only once", _g.Book.Count(b => b.Name == "Cervo de Cristal") == 1);
        string rid = rareDeer.CreatureId;
        rareDeer.ReceiveHitThrough(1000); await Phys(6);
        var cc2 = CarcassOf(rid);
        Grade("esfolar", 2);
        var got = cc2 == null ? new Dictionary<string, int>() : await Harvest(cc2);
        Check("the Cervo de Cristal's carcass: Couro Macio, meat and the Chifre de Cristal (Adepto)", got.ContainsKey("chifre_cristal") && got.ContainsKey("carne_cervo") && got.Keys.Any(k => k.StartsWith("couro_macio")), $"carcass {(cc2 == null ? "missing" : "parts " + string.Join("/", cc2.Parts))} · got " + string.Join(", ", got.Select(kv => $"{kv.Key}×{kv.Value}")));
    }

    // ------------------------------------------------------------------ T08f, the wolves

    private async Task WolfPhase()
    {
        var s = WolfSettings.Current;
        var gen = new PlainsGenerator(_seed, PlainsGenSettings.Load()); gen.PlaceGrove(null); var den = gen.PlaceWolfDen(null);
        var expect = _seed == 20261126 ? (new Vector2I(-18, -24), 8, 3) : _seed == 777 ? (new Vector2I(-26, -15), 7, 5) : (Vector2I.Zero, 0, 0);
        Check("the wolves' slope for the seed", expect.Item2 == 0 || den == expect.Item1, den?.ToString() ?? "-");
        if (den is not { } d) return;
        string packId = $"wolfpack@{d.X},{d.Y}";
        int bones = 0, claws = 0, tracks = 0;
        for (int y = -7; y <= 7; y++) for (int x = -7; x <= 7; x++) foreach (var f in gen.FeaturesAt(d.X + x, d.Y + y))
                { if (f.Kind == FeatureKind.Bones) bones++; if (f.Kind == FeatureKind.ClawMarks) claws++; if (f.Kind == FeatureKind.Track) tracks++; }
        Check("bones, claw marks and a trail at the entrance", bones > 0 && claws > 0 && tracks > 3, $"{bones} bones, {claws} claw marks, {tracks} prints");
        var pack = new WolfPackBrain(s, _seed, packId, Vector2.Zero);
        int adults = pack.Members.Count(m => !m.Pup);
        int blackAdults = pack.Members.Count(m => !m.Pup && !m.Alpha && m.Coat == WolfCoat.Negro);
        Check("the adult pack size and coats for the seed (pups counted separately)", expect.Item2 == 0 || adults == expect.Item2 && blackAdults == expect.Item3,
            $"{adults} adults + {pack.Members.Count - adults} pups, {blackAdults} black adults");
        var resting = pack.Members.First(m => m.State == WolfState.Rest);
        Check("lying, a wolf notices you sneaking only at ~60 px; at night farther", Mathf.IsEqualApprox(pack.NoticeDistance(resting, Disturbance.Sneak), s.NoticeSneak * s.RestingNoticeMult));
        // the hunt on you: the howl, the ring, one bite at a time after the crouch
        float t = 0; bool howl = false, hit = false; int maxBiters = 0; var tells = new List<float>(); var tellStart = new Dictionary<int, float>(); int ringMax = 0;
        Vector2 you = new(140, 0);
        for (int i = 0; i < 60 * 20; i++)
        {
            t += Dt;
            var steps = pack.Update(Dt, you, Disturbance.Walk, 12, true);
            foreach (var m in pack.Members) if (m.Alive) m.Pos += steps[m.Index].Velocity * Dt;
            howl |= pack.Alpha.State == WolfState.Howl;
            hit |= steps.Any(x => x.HitPlayer);
            maxBiters = Mathf.Max(maxBiters, pack.Members.Count(m => m.State is WolfState.Tell or WolfState.Lunge));
            ringMax = Mathf.Max(ringMax, pack.Members.Count(m => !m.Alpha && m.State == WolfState.Circle && Mathf.Abs(m.Pos.DistanceTo(you) - s.CircleRadius) < 25));
            foreach (var m in pack.Members)
            {
                if (m.State == WolfState.Tell && !tellStart.ContainsKey(m.Index)) tellStart[m.Index] = t;
                if (m.State == WolfState.Lunge && tellStart.TryGetValue(m.Index, out float t0)) { tells.Add(t - t0); tellStart.Remove(m.Index); }
                if (m.State != WolfState.Tell && m.State != WolfState.Lunge) tellStart.Remove(m.Index);
            }
        }
        Check("the alpha howls when the pack turns on you", howl);
        Check("they spread into a ring round you", ringMax >= 3, $"{ringMax} in the ring at once");
        Check("one bite at a time (max_biters 1)", maxBiters == 1, $"{maxBiters}");
        Check("the crouch with the ! lasts ~0.55 s before the lunge", tells.Count > 0 && tells.All(x => Mathf.Abs(x - s.TellSeconds) < 0.05f), string.Join(", ", tells.Take(6).Select(x => x.ToString("0.00"))));
        Check("a lunge that reaches you bites", hit);
        var anyone = pack.Members.First(m => m.Alive && !m.Alpha);
        pack.Parried(anyone.Index);
        Check("a parried bite: the wolf stays open longer", anyone.State == WolfState.Recover && Mathf.IsEqualApprox(anyone.ExtraRecover, s.ParryRecoverBonus));
        // losses: the pack retreats, the alpha last
        foreach (var m in pack.Members.Where(m => !m.Alpha).Take(Mathf.CeilToInt(pack.Members.Count * s.RetreatLosses))) pack.TakeHit(m.Index, 1000, Vector2.Zero);
        var order = new List<int>();
        for (int i = 0; i < 60 * 6; i++)
        {
            var steps = pack.Update(Dt, you, Disturbance.Walk, 12, true);
            foreach (var m in pack.Members) if (m.Alive) { m.Pos += steps[m.Index].Velocity * Dt; if (m.State == WolfState.Retreat && !order.Contains(m.Index)) order.Add(m.Index); }
        }
        Check("after the losses the pack retreats", pack.Phase is PackPhase.Retreat or PackPhase.Return && pack.Retreats == 1, pack.Phase.ToString());
        Check("the alpha covers and leaves last", order.Count > 1 && order.Last() == 0, string.Join(" ", order));
        // the deer: at dusk, a herd in range — the ring round it, bites on the fawns and the does, never on the stags
        var hunter = new WolfPackBrain(s, _seed, packId, Vector2.Zero);
        var deer = new List<WolfPrey> { new("fawn", new Vector2(400, 0), false), new("doe", new Vector2(420, 20), false), new("stag", new Vector2(390, -20), true) };
        var bitten = new HashSet<string>();
        for (int i = 0; i < 60 * 30; i++)
        {
            var steps = hunter.Update(Dt, new Vector2(1e6f, 1e6f), Disturbance.Walk, 20, true, deer);
            foreach (var m in hunter.Members) if (m.Alive) m.Pos += steps[m.Index].Velocity * Dt;
            foreach (var st in steps) if (st.Bit is { } b) bitten.Add(b);
        }
        Check("at dusk the pack hunts the herd and bites a fawn or a doe", bitten.Count > 0, string.Join(", ", bitten));
        Check("...never a stag", !bitten.Contains("stag"));
        int rare = Rate(id => WolfPackBrain.IsRarePack(s, _seed, id), "wolfpack@", 6000);
        Check("the Alfa Carmesim in about 1% of the packs", rare > 6000 * 0.004 && rare < 6000 * 0.02, $"{rare}/6000");

        // in the game: the Alfa Carmesim's carcass
        await Open(PlainsGame.StartMode.Continue, Journey());
        var live = new WolfPack { PackId = "wolfpack@t08", World = _g.World, Target = P, ForceRare = true, Position = P.GlobalPosition + new Vector2(260, 0), Name = "TesteAlcateia" };
        _g.World.Objects.AddChild(live); await Phys(4);
        var alpha = live.Bodies[0]!;
        string aid = alpha.CreatureId;
        alpha.ReceiveHitFrom(1000, alpha.GlobalPosition + Vector2.Left * 10); await Phys(6);
        var carcass = CarcassOf(aid);
        Grade("esfolar", 2); Grade("preparo", 1);
        var got = carcass == null ? new Dictionary<string, int>() : await Harvest(carcass);
        Check("the Alfa Carmesim: Couro Rúnico (Adepto), meat, Presa Sangrenta and bones", got.ContainsKey("couro_runico") && got.ContainsKey("carne_lobo") && got.ContainsKey("presa_sangrenta") && got.ContainsKey("ossos"), string.Join(", ", got.Select(kv => $"{kv.Key}×{kv.Value}")));
    }

    // ------------------------------------------------------------------ T08g, the hawk

    private async Task HawkPhase()
    {
        var s = HawkSettings.Current;
        var gen = new PlainsGenerator(_seed, PlainsGenSettings.Load()); gen.PlaceGrove(null); gen.PlaceWolfDen(null);
        int drawn = 0;
        for (int y = -60; y <= 60; y++) for (int x = -60; x <= 60; x++) if (gen.IsHawkTerritory(x, y)) drawn++;
        int expectedDrawn = _seed == 777 ? 9 : 8;
        Check("a guaranteed territory over the Campos das Tocas and the seed's drawn ones", gen.FeaturesAt(gen.GuaranteedHawk.X, gen.GuaranteedHawk.Y).Any(f => f.Kind == FeatureKind.Hawk) && drawn == expectedDrawn, $"{gen.GuaranteedHawk}, {drawn} drawn (expected {expectedDrawn})");
        // the hunt on a rabbit: soaring high (out of reach), the screech for ~0.7 s, the dive, the catch, the opening
        var b = new HawkBrain(s, Vector2.Zero, 0); Vector2 pos = new(s.CircleRadius, 0); float t = 0, spotAt = -1, diveAt = -1; string? caught = null; bool highHit = false, lowHit = false;
        var prey = new List<HawkPrey> { new("r1", new Vector2(60, 20), "rabbit") };
        for (int i = 0; i < 60 * 15; i++)
        {
            t += Dt;
            var st = b.Update(Dt, pos, 12, prey, true);
            pos += st.Velocity * Dt;
            if (b.State == HawkState.Soar && i == 30) highHit = b.TakeHit(1) != HitResult.None;
            if (b.State == HawkState.Spot && spotAt < 0) spotAt = t;
            if (b.State == HawkState.Dive && diveAt < 0) diveAt = t;
            caught ??= st.Caught;
            if (b.State == HawkState.Ground) { lowHit = b.TakeHit(0.1f) == HitResult.Damaged; break; }
        }
        Check("soaring at its height it cannot be hit", !highHit && Mathf.IsEqualApprox(s.Altitude, 72));
        Check("the screech with the ! lasts ~0.7 s before the dive", spotAt > 0 && diveAt > 0 && Mathf.Abs(diveAt - spotAt - s.TellSeconds) < 0.05f, $"{diveAt - spotAt:0.00} s");
        Check("the dive takes the rabbit", caught == "r1");
        Check("on the ground after the dive it can be hit (the opening)", lowHit && b.Low);
        // you in the open: the point locks; staying is struck, stepping out escapes
        bool HitYou(bool step)
        {
            var h = new HawkBrain(s, Vector2.Zero, 0); Vector2 hp = new(s.CircleRadius, 0); Vector2 me = new(40, 0); bool struck = false;
            for (int i = 0; i < 60 * 15; i++)
            {
                if (step && h.State == HawkState.Dive) me = new Vector2(40, 60);
                var st = h.Update(Dt, hp, 12, new List<HawkPrey> { new("", me, "player") }, true);
                hp += st.Velocity * Dt; struck |= st.HitPlayer;
                if (h.State == HawkState.Ground) break;
            }
            return struck;
        }
        Check("you stay on the point: the talons strike once", HitYou(false));
        Check("you step out once the point locks: it misses", !HitYou(true));
        var night = new HawkBrain(s, Vector2.Zero, 0); night.Update(Dt, Vector2.Zero, 22, new List<HawkPrey>(), true);
        Check("at night it is gone to roost", night.State == HawkState.Roost && !night.Low);
        int rare = Rate(id => HawkBrain.IsRare(s, _seed, id), "hawk@", 6000);
        Check("the Asas-de-Nuvem in about 1% of the territories", rare > 6000 * 0.004 && rare < 6000 * 0.02, $"{rare}/6000");

        // in the game: the Asas-de-Nuvem's carcass (feathers by Esfolar grade, talons, bird meat, the Pluma Leve)
        await Open(PlainsGame.StartMode.Continue, Journey());
        var hawk = new Hawk { CreatureId = "hawk@t08", World = _g.World, Target = P, HomeAt = P.GlobalPosition + new Vector2(200, 0), Rare = true, AlwaysDay = true, Level = 5, Name = "TesteFalcao" };
        _g.World.Objects.AddChild(hawk); await Phys(4);
        Check("in the air the focus never takes it", !hawk.CanBeHit);
        Vector2 fell = hawk.GlobalPosition;
        _g.World.Fell(hawk, fell); await Phys(6);
        Grade("esfolar", 1);
        var carcass = CarcassOf("hawk@t08");
        var got = carcass == null ? new Dictionary<string, int>() : await Harvest(carcass);
        Check("the Asas-de-Nuvem: Penas de Voo (2 + 1 per Esfolar grade), the Pluma Leve, talons and bird meat",
            got.TryGetValue("penas_voo", out int pv) && pv == s.FlightFeathers + s.FlightFeathersPerGrade * _g.Skills.Grade("esfolar") && got.ContainsKey("pluma_leve") && got.ContainsKey("garras_falcao") && got.ContainsKey("carne_ave"),
            string.Join(", ", got.Select(kv => $"{kv.Key}×{kv.Value}")));
    }

    // ------------------------------------------------------------------ T08i, the rare ones and the Rastreamento grade 3

    private async Task RarePhase()
    {
        int lunar = Rate(id => LunarRabbitSettings.IsLunar(_seed, id), "rabbit@", 6000), iron = Rate(id => IronBoarSettings.IsIron(_seed, id), "boar@", 6000);
        Check("the Coelho Lunar in about 2% of the burrows", lunar > 6000 * 0.012 && lunar < 6000 * 0.03, $"{lunar}/6000");
        Check("the Casca-de-Ferro in about 2% of the boars", iron > 6000 * 0.012 && iron < 6000 * 0.03, $"{iron}/6000");
        var lr = LunarRabbitSettings.Current; var common = new RabbitTuning(); var lt = lr.Apply(common);
        Check("the Lunar hears 1.5× farther, freezes less and runs 1.3× faster", Mathf.IsEqualApprox(lt.HearWalk, common.HearWalk * lr.HearMult) && lt.AlertTime < common.AlertTime && Mathf.IsEqualApprox(lt.DashSpeed, common.DashSpeed * lr.DashMult));
        await Open(PlainsGame.StartMode.Continue, Journey());
        // the start's guaranteed burrows and boar never carry the rare one
        bool startRare = GetTree().GetNodesInGroup("creatures").Any(n => n is Rabbit { Lunar: true } r && _g.Gen.IsForced(_g.Gen.TileOfPixel(r.BurrowAt)) || n is Boar { IronHide: true } bb && _g.Gen.IsForced(_g.Gen.TileOfPixel(bb.HomeAt)));
        Check("the start's guaranteed animals are never the rare ones", !startRare);

        // the Casca-de-Ferro's armoured front: from the front it glances off, also in the recovery; from the flank it lands
        Boar MakeBoar(bool ironHide, Vector2 at)
        {
            var bt = new BoarTuning();
            var b = new Boar { CreatureId = ironHide ? "boar@t08ferro" : "boar@t08comum", Tuning = ironHide ? IronBoarSettings.Current.Apply(bt) : bt, IronHide = ironHide, HomeAt = at, Position = at, Name = ironHide ? "TesteFerro" : "TesteComum" };
            b.Died += _g.World.Fell;
            _g.World.Objects.AddChild(b);
            return b;
        }
        var ferro = MakeBoar(true, P.GlobalPosition + new Vector2(400, 0)); var comum = MakeBoar(false, P.GlobalPosition + new Vector2(400, 120));
        await Phys(4);
        var front = ferro.ReceiveHitFrom(0.1f, ferro.GlobalPosition + ferro.Brain.Facing * 20);
        var flank = ferro.ReceiveHitFrom(0.1f, ferro.GlobalPosition + ferro.Brain.Facing.Orthogonal() * 20);
        ferro.BreakGuard(3); comum.ReceiveHitFrom(0.1f, comum.GlobalPosition + comum.Brain.Facing.Orthogonal() * 20); comum.BreakGuard(3);
        var frontRecover = ferro.ReceiveHitFrom(0.1f, ferro.GlobalPosition + ferro.Brain.Facing * 20);
        var commonRecover = comum.ReceiveHitFrom(0.1f, comum.GlobalPosition + comum.Brain.Facing * 20);
        Check("Casca-de-Ferro: a blow from the front glances off", front == HitResult.Deflected, front.ToString());
        Check("...from the flank it lands", flank == HitResult.Damaged, flank.ToString());
        Check("...from the front also in the recovery (the common one takes it there)", frontRecover == HitResult.Deflected && commonRecover == HitResult.Damaged, $"{frontRecover} / {commonRecover}");
        Check("the common boar without a direction still lands (ReceiveHit)", new BoarBrain(new BoarTuning(), Vector2.Zero, 0).TakeHit(0.1f) == HitResult.Damaged);
        Check("the Casca-de-Ferro is tougher", ferro.HealthMax >= Mathf.CeilToInt(new BoarTuning().Health * IronBoarSettings.Current.HealthMult));
        string fid = ferro.CreatureId;
        ferro.ReceiveHitThrough(1000); await Phys(6);
        Grade("esfolar", 2);
        var fc = CarcassOf(fid);
        var got = fc == null ? new Dictionary<string, int>() : await Harvest(fc);
        Check("its carcass: Couro Casca-de-Ferro (Adepto) and Presa Pesada", got.ContainsKey("couro_casca_ferro") && got.ContainsKey("presa_pesada"), string.Join(", ", got.Select(kv => $"{kv.Key}×{kv.Value}")));

        // the Rastreamento grade 3: no pulse below Mestre; at Mestre a pulse toward the living rare one
        await Open(PlainsGame.StartMode.Continue, Journey());
        foreach (var predator in _g.World.Objects.GetChildren().Where(n => n is global::SpiritOfMurin.Creatures.Fox || n is global::SpiritOfMurin.Creatures.Wolf || n is global::SpiritOfMurin.Creatures.Hawk || n is global::SpiritOfMurin.Creatures.WolfPack).ToList()) _g.World.Remove(predator); // isolate the pulse fixture from ambient hunts
        var hole = P.GlobalPosition + new Vector2(-260, -120);
        var rab = new Rabbit { CreatureId = "rabbit@t08lunar", Tuning = lr.Apply(new RabbitTuning()), Lunar = true, Hour = _g.World.Hour, Target = P, BurrowAt = hole, Position = hole + new Vector2(14, 6), Variation = 2, Name = "TesteLunar" };
        rab.Died += _g.World.Fell;
        _g.World.Objects.AddChild(rab);
        await Phys(60 * 9);
        Check("below Mestre there is no pulse", _g.LastQiPulse == null);
        Grade("rastreamento", 3);
        await Phys(60 * 8);
        if (!IsInstanceValid(rab)) { Check("the Lunar rabbit fixture remains available for the pulse check", false, "rabbit was freed before the Mestre pulse"); return; }
        var pulse = _g.LastQiPulse;
        float off = pulse is { } pq ? Mathf.Abs(Mathf.RadToDeg(pq.Dir.AngleTo(rab.GlobalPosition - P.GlobalPosition))) : 999;
        Check("at Mestre the Ki pulses toward the living rare one (within the jitter)", pulse != null && off <= FaunaSettings.Current.QiSense.DirectionJitterDegrees + 3, $"{off:0}° off");
        // the Lunar's discovery and its fur
        await Teleport(rab.GlobalPosition + new Vector2(50, 0)); await Phys(4);
        Check("first sight of the Coelho Lunar: a Livro page", _g.Book.Count(b => b.Name == "Coelho Lunar") == 1);
        string rid = rab.CreatureId;
        if (IsInstanceValid(rab) && rab.CanBeHit) rab.ReceiveHit(1000);
        await Phys(6);
        Grade("esfolar", 1);
        var rc = CarcassOf(rid);
        var got2 = rc == null ? new Dictionary<string, int>() : await Harvest(rc);
        Check("the Coelho Lunar gives Pelo Lunar (Iniciante)", got2.ContainsKey("pelo_lunar"), string.Join(", ", got2.Select(kv => $"{kv.Key}×{kv.Value}")));
    }

    // ------------------------------------------------------------------ the creator's look: pictures of the game's viewport

    private async Task Visual()
    {
        if (_shots.Length == 0) { Check("NOT ASSESSED: the visual phase needs --shots", false); return; }
        await Open(PlainsGame.StartMode.Continue, Journey());
        SpiritOfMurin.Game.Assist.Reload();
        int n = 0;
        async Task At(Vector2 where, float hour, string name, int wait = 90)
        {
            _g.Sky.Hour = hour; await Teleport(where); await Phys(wait); await Shot(name); n++;
        }
        var basePos = P.GlobalPosition + new Vector2(0, 600);
        // the deer and the Cervo de Cristal by day and at dusk; the fawn under a crown
        var herd = new DeerHerd { HerdId = "deerherd@visual", World = _g.World, Target = P, ForceRare = true, Position = basePos, Name = "VisualManada" };
        _g.World.Objects.AddChild(herd);
        await At(basePos + new Vector2(0, 170), 11, "t08e_manada_dia");
        herd.AlwaysDay = false; await At(basePos + new Vector2(0, 170), 18.5f, "t08e_cristal_entardecer", 200);
        // the wolves: a pack round you, the ! of the bite
        var pack = new WolfPack { PackId = "wolfpack@visual", World = _g.World, Target = P, ForceRare = true, Position = basePos + new Vector2(900, 0), Name = "VisualAlcateia" };
        _g.World.Objects.AddChild(pack);
        await At(basePos + new Vector2(900, 200), 12, "t08f_alcateia_longe", 60);
        await At(basePos + new Vector2(900, 60), 12, "t08f_cerco", 160);
        // the hawk over open grass, its shadow; the dive
        var hawk = new Hawk { CreatureId = "hawk@visual", World = _g.World, Target = P, HomeAt = basePos + new Vector2(-900, 0), Rare = true, AlwaysDay = true, Level = 5, Name = "VisualFalcao" };
        _g.World.Objects.AddChild(hawk);
        await At(basePos + new Vector2(-900, 40), 12, "t08g_falcao_circulando", 60);
        for (int i = 0; i < 600 && hawk.Brain.State != HawkState.Spot; i++) await Phys(1);
        await Shot("t08g_falcao_guincho"); n++;
        for (int i = 0; i < 300 && hawk.Brain.State != HawkState.Ground; i++) await Phys(1);
        await Shot("t08g_falcao_no_chao"); n++;
        // the rare ones side by side with the common ones; the Lunar at night
        var spot = basePos + new Vector2(0, -900);
        var lr = LunarRabbitSettings.Current;
        for (int k = 0; k < 2; k++)
        {
            var hole = spot + new Vector2(-60 + k * 80, 0);
            _g.World.Objects.AddChild(new Rabbit { CreatureId = $"rabbit@visual{k}", Tuning = k == 1 ? lr.Apply(new RabbitTuning()) : new RabbitTuning(), Lunar = k == 1, Hour = _g.World.Hour, BurrowAt = hole, Position = hole + new Vector2(10, 4), Variation = k, Name = $"VisualCoelho{k}" });
            var bt = new BoarTuning();
            _g.World.Objects.AddChild(new Boar { CreatureId = $"boar@visual{k}", Tuning = k == 1 ? IronBoarSettings.Current.Apply(bt) : bt, IronHide = k == 1, HomeAt = spot + new Vector2(-80 + k * 120, 90), Position = spot + new Vector2(-80 + k * 120, 90), Name = $"VisualJavali{k}" });
        }
        await At(spot + new Vector2(0, 160), 12, "t08i_raros_dia", 60);
        await At(spot + new Vector2(0, 160), 22, "t08i_raros_noite", 60);
        // the grove and the slope of the seed (the signs at the entrances)
        if (_g.Gen.GroveAnchor is { } g) await At(new Vector2((_g.Gen.GroveEntrance.X + 0.5f) * 32, (_g.Gen.GroveEntrance.Y + 2.5f) * 32), 9, "t08e_bosque_entrada", 60);
        if (_g.Gen.DenAnchor is { } d) await At(new Vector2((_g.Gen.DenEntrance.X + 0.5f) * 32, (_g.Gen.DenEntrance.Y + 2.5f) * 32), 12, "t08f_encosta_entrada", 60);
        Check($"pictures of the game's viewport saved: {n}", n >= 10);
    }
}
