using System.Collections.Generic;
using System.Linq;
using Godot;
using SpiritOfMurin.Creatures;
using SpiritOfMurin.Game;
using SpiritOfMurin.Save;

namespace SpiritOfMurin.Plains;

/// <summary>
/// T08h — the ducks on the game's side: a flock on each lake that has one (fixed by the seed and the lake's id), made while
/// the lake is near and freed when it is far, like the fish; where a flock that flew away went (the creator's decision of
/// 2026-11-30: they <b>migrate</b> to the nearest other lake, and their own lake stays empty until the next morning, when they
/// come home); and the Pato-de-Jade's page in the Livro. The dead ducks and the parts taken are the world state's, as for every
/// animal, so leaving, meditating and continuing keep them. Design: <c>design/gdd/fauna-pato.md</c>.
/// </summary>
public partial class PlainsGame
{
    private readonly Dictionary<string, DuckFlock> _duckFlocks = new();

    /// <summary>The flocks that are away from their own lake: flock id → (the lake they are on now, the journey time they go home).</summary>
    public Dictionary<string, DuckAway> DucksAway { get; } = new();

    /// <summary>The duck flocks alive now (checks).</summary>
    public IReadOnlyCollection<DuckFlock> DuckFlocks => _duckFlocks.Values;

    // every half second (with the fish): the flocks of the lakes near the view, home and visiting
    private void UpdateDucks()
    {
        var ds = DuckSettings.Current;
        int ts = Gen.Settings.TileSize;
        float near = Ambient.Fish.NearPx;
        // the ones whose night away is over go home
        foreach (var (id, away) in DucksAway.ToList())
            if (WeatherTime >= away.ReturnAt && !(_duckFlocks.TryGetValue(id, out var f) && (f.LeavingView || f.Brain.Phase is not (DuckPhase.Rest or DuckPhase.Gone))))
            {
                DucksAway.Remove(id);
                if (_duckFlocks.Remove(id, out var visitor)) visitor.QueueFree();
            }
        var keep = new HashSet<string>();
        var here = Gen.TileOfPixel(Player.GlobalPosition);
        foreach (var lake in Gen.LakesNear(here, near / ts))
        {
            if (lake.CentrePixel(ts).DistanceTo(Player.GlobalPosition) > near + (lake.Generation == 3 ? lake.Reach : lake.Radius) * ts) continue;
            var bank = lake.BankTiles().ToList();
            if (lake.Generation == 3 && bank.Count == 0) continue;
            // its own flock, unless it is away
            if (DuckFlockBrain.LakeHasFlock(ds, SeedInUse, lake))
            {
                var home = DuckFlockBrain.HomeTile(SeedInUse, lake, bank);
                string id = DuckFlockBrain.FlockIdOf(home);
                if (!DucksAway.ContainsKey(id)) { keep.Add(id); SpawnFlock(id, lake, home); }
            }
            // the flocks visiting it: on the far side of the bank from its own flock
            foreach (var (id, away) in DucksAway)
                if (away.Lake == lake.Id && WeatherTime < away.ReturnAt)
                {
                    keep.Add(id);
                    SpawnFlock(id, lake, VisitorTile(lake, bank));
                }
        }
        foreach (var id in _duckFlocks.Keys.Where(k => !keep.Contains(k) && !_duckFlocks[k].LeavingView).ToList()) { _duckFlocks[id].QueueFree(); _duckFlocks.Remove(id); }
        CheckJadeDiscovery();
    }

    private void SpawnFlock(string id, Lake lake, Vector2I home)
    {
        if (_duckFlocks.TryGetValue(id, out var f) && IsInstanceValid(f) && (f.LeavingView || (f.Lake.Id == lake.Id && f.Brain.Phase != DuckPhase.Gone))) return;
        if (f != null && IsInstanceValid(f)) f.QueueFree();
        var flock = new DuckFlock
        {
            FlockId = id, Lake = lake, Home = home, World = World, Target = Player, Depth = DepthUnder, Play = n => Sfx?.Play(n),
            Position = new Vector2((home.X + 0.5f) * Gen.Settings.TileSize, (home.Y + 0.5f) * Gen.Settings.TileSize), Name = "Patos_" + id.Replace('@', '_').Replace(',', '_'),
        };
        flock.FlewAway += Migrate;
        GetNode<Node2D>("World").AddChild(flock);
        _duckFlocks[id] = flock;
    }

    // a visiting flock rests across the lake from the lake's own flock (or at its home, when it has none)
    private Vector2I VisitorTile(Lake lake, List<Vector2I> bank)
    {
        var home = DuckFlockBrain.HomeTile(SeedInUse, lake, bank);
        if (bank.Count == 0) return home;
        float opposite = (new Vector2(home.X + 0.5f, home.Y + 0.5f) - lake.Centre).Angle() + Mathf.Pi;
        return bank.OrderBy(t => Mathf.Abs(Mathf.Wrap((new Vector2(t.X + 0.5f, t.Y + 0.5f) - lake.Centre).Angle() - opposite, -Mathf.Pi, Mathf.Pi))).First();
    }

    // the flock flew away: to the nearest other lake within reach, until the next morning (then home)
    private void Migrate(DuckFlock f)
    {
        var ds = DuckSettings.Current;
        var from = f.Lake;
        var to = Gen.LakesNear(new Vector2I(Mathf.FloorToInt(from.Centre.X), Mathf.FloorToInt(from.Centre.Y)), ds.MigrateRadiusTiles)
            .Where(l => l.Id != from.Id).OrderBy(l => l.Centre.DistanceSquaredTo(from.Centre)).FirstOrDefault();
        float hour = Sky?.Hour ?? 12;
        float hoursToMorning = Mathf.PosMod(ds.DayFrom - hour, 24);
        if (hoursToMorning < 1) hoursToMorning += 24;
        DucksAway[f.FlockId] = new DuckAway { Lake = to?.Id ?? "", ReturnAt = WeatherTime + hoursToMorning / 24f * Mathf.Max(10, Ambient.DaySeconds) };
        // UpdateDucks releases the old group once the last visible bird has left.
        Hud.Toast(to != null ? "Os patos levantam voo rumo a outro lago." : "Os patos voam em direção ao horizonte.");
    }

    // the Pato-de-Jade seen close for the first time: a page in the Livro and a little XP (once per journey)
    private void CheckJadeDiscovery()
    {
        if (Book.Any(b => b.Name == "Pato-de-Jade")) return;
        var s = DuckSettings.Current;
        var duck = GetTree().Cached("creatures").OfType<Duck>().FirstOrDefault(d => d.Rare && d.CanBeHit && d.GlobalPosition.DistanceTo(Player.GlobalPosition) <= s.DiscoverRadius);
        if (duck == null) return;
        Book.Add(new SpiritOfMurin.Vale.BookEntry
        {
            Name = "Pato-de-Jade", Kind = "descoberta", State = "Visto",
            Where = "Visto de perto na margem de um lago: a cabeça verde-jade e um espelho de jade na asa que brilha quando ele mergulha. Poucos bandos têm um.",
        });
        Hud.Banner("Pato-de-Jade", 2.4f);
        Hud.Toast(Bindings.F("Descoberta: o Pato-de-Jade. Uma página nova no Livro ([book])."), important: true);
        Sfx?.Play("learn");
        GainXp(s.DiscoverXp, "descoberta");
    }

    // the journey: where the flocks are (journeys from before: none away)
    private void SnapshotDucks(SaveData d) => d.DucksAway = DucksAway.ToDictionary(kv => kv.Key, kv => new DuckAway { Lake = kv.Value.Lake, ReturnAt = kv.Value.ReturnAt });
    private void RestoreDucks(SaveData? d)
    {
        DucksAway.Clear();
        if (d?.DucksAway != null) foreach (var (k, v) in d.DucksAway) DucksAway[k] = v;
    }
}
