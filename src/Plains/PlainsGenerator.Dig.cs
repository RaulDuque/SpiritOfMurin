using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using SpiritOfMurin.Creatures;

namespace SpiritOfMurin.Plains;

/// <summary>
/// T10 — the dig signs and the shovel's ground: which empty tiles show a sign (pure: seed + tile, plus the tiles an older
/// journey already touched, kept in the save), which ground the shovel refuses and why, and where the Pá Velha lies.
/// The rules and the numbers: <see cref="DigRules"/>, <c>plains_escavacao.json</c>.
/// </summary>
public sealed partial class PlainsGenerator
{
    private HashSet<Vector2I> _digBlocked = new();

    /// <summary>The digging numbers the generator reads (the signs per habitat).</summary>
    public DigSettings Dig { get; set; } = DigSettings.Current;

    /// <summary>
    /// The tiles where no dig sign may appear: what an older journey (saved before the T10) collected, hunted, cut, examined
    /// or marked, so a new sign never lands on a place the journey already remembers. Empty for a new journey.
    /// </summary>
    public IReadOnlyCollection<Vector2I> DigBlocked => _digBlocked;

    /// <summary>T10: tiles the game protects from signs (the mouths of the places below, <c>Underground.IsMouth</c>); null = none.</summary>
    public Func<Vector2I, bool>? DigProtected { get; set; }

    /// <summary>Sets the tiles where no sign may appear (see <see cref="DigBlocked"/>).</summary>
    public void SetDigBlocked(IEnumerable<Vector2I> tiles) => _digBlocked = new HashSet<Vector2I>(tiles);

    /// <summary>The objects whose owning tile is (tx, ty): the generated ones and, on an empty tile, a T10 dig sign.</summary>
    public IEnumerable<Feature> FeaturesAt(int tx, int ty)
    {
        if (Empty)
        {
            if (IsForced(new Vector2I(tx, ty)))
                foreach (var feature in RawFeaturesAt(tx, ty)) yield return feature;
            yield break;
        }
        if (InCrossing(tx, ty)) yield break; // atelier 04: the ditch and the escarpment stand on clean ground
        bool any = false;
        foreach (var f in BaseFeaturesAt(tx, ty)) { if (f.Kind != FeatureKind.Hawk) any = true; yield return f; } // a hawk lives in the air
        if (any) yield break;
        var sign = SignAt(tx, ty);
        if (sign == DigSign.None) yield break;
        var origin = new Vector2(tx * Settings.TileSize, ty * Settings.TileSize);
        var pos = origin + new Vector2(8 + Rand01(tx, ty, 72) * 16, 12 + Rand01(tx, ty, 73) * 14);
        yield return new Feature(DigRules.SpotId(new Vector2I(tx, ty)), FeatureKind.DigSign, new Vector2I(tx, ty), pos, (int)(Hash(Seed, tx, ty, 30) % 1000), Link: sign == DigSign.Mineral ? "mineral" : "vegetal");
    }

    /// <summary>The habitat name the elements and the digging use at a tile: the grove ("orvalho"), the wolves' slope ("encosta") or the ground's.</summary>
    public string DigHabitat(int tx, int ty) => InGrove(tx, ty) ? "orvalho" : InDen(tx, ty) ? "encosta" : HabitatAt(tx, ty).ToString().ToLowerInvariant();

    /// <summary>
    /// The sign an empty tile shows (None for most): never in water, on the clearing, on fixed or stamped places, on a lake's
    /// reeds or view, on the bank of a lake with its duck flock, near the waking spot or on a tile an older journey touched.
    /// </summary>
    public DigSign SignAt(int tx, int ty)
    {
        if (Empty) return DigSign.None;
        var t = new Vector2I(tx, ty);
        if (StartDistance(tx, ty) < Dig.MinStartTiles || IsForced(t) || _digBlocked.Contains(t) || DigProtected?.Invoke(t) == true) return DigSign.None;
        if (CaveAt(tx, ty) != null) return DigSign.None; // T11: a cave's mouth and its apron
        var tile = TileAt(tx, ty);
        if (tile is TileKind.Water or TileKind.Ford) return DigSign.None;
        if (tile == TileKind.Bank && LakeAt(tx, ty) is { } lake && (lake.ReedAt(tx, ty) || lake.ViewAt(tx, ty) || DucksHome(lake))) return DigSign.None;
        return DigRules.SignFor(Dig, DigHabitat(tx, ty), Rand01(tx, ty, 70), Rand01(tx, ty, 71));
    }

    /// <summary>True when a lake has its own duck flock (T08h): its bank is theirs, even while the flock is away.</summary>
    public bool DucksHome(Lake lake) => DuckFlockBrain.LakeHasFlock(DuckSettings.Current, Seed, lake);

    /// <summary>
    /// Why the shovel does not dig the tile <paramref name="t"/> (a short sentence), or null when it can. The game adds the
    /// lakes visited by a migrating flock and the underground entrances through <paramref name="extra"/>; the test map's square
    /// sets <paramref name="ignoreFixed"/> (its tiles are all fixed, and they are there to be dug).
    /// </summary>
    public string? DigRefusal(Vector2I t, Func<Vector2I, string?>? extra = null, bool ignoreFixed = false)
    {
        var tile = TileAt(t.X, t.Y);
        var depth = DepthAt(t.X, t.Y);
        if (tile is TileKind.Water or TileKind.Ford || depth is WaterDepth.Shallow or WaterDepth.Deep) return "A pá não cava na água.";
        if (StartDistance(t.X, t.Y) < Settings.ClearingRadius + Dig.ClearingMarginTiles) return "Aqui é a clareira onde você despertou: a terra fica como está.";
        if (extra?.Invoke(t) is { } why) return why;
        if (CaveAt(t.X, t.Y) != null) return "A boca da caverna fica como está: a pá não mexe aqui."; // T11
        if (ignoreFixed) return null; // the test map's square: every tile is fixed there, and it is made to be dug
        if (IsForced(t)) return "Este lugar fica como está: a pá não mexe aqui.";
        if (tile == TileKind.Bank && LakeAt(t.X, t.Y) is { } lake && DucksHome(lake)) return "A margem é dos patos: cavar aqui espantaria o bando de vez.";
        foreach (var f in BaseFeaturesAt(t.X, t.Y))
            switch (f.Kind)
            {
                case FeatureKind.Burrow or FeatureKind.Fox: return "Uma toca: a pá a desmancharia.";
                case FeatureKind.Campfire or FeatureKind.MeditationMat or FeatureKind.WolfPack or FeatureKind.ViperStone: return "Este lugar fica como está: a pá não mexe aqui.";
            }
        if (DigRules.Toughness(Dig, DigHabitat(t.X, t.Y)) <= 0) return "O chão aqui é duro demais para a pá.";
        return null;
    }

    /// <summary>
    /// T10: the tile where the Pá Velha lies: the first free tile around the boar's mud (from the data's offset, ring by
    /// ring), on dry ground with nothing on it, away from <paramref name="blocked"/> (what an older journey touched).
    /// </summary>
    public Vector2I OldShovelTile(Func<Vector2I, bool>? blocked = null)
    {
        var o = Dig.OldShovel;
        var m = new Vector2I(Mathf.RoundToInt(MudAnchor.X), Mathf.RoundToInt(MudAnchor.Y));
        var start = new Vector2I(m.X + (o.Offset.Length > 0 ? o.Offset[0] : 3), m.Y + (o.Offset.Length > 1 ? o.Offset[1] : -2));
        bool Free(Vector2I t) => !IsForced(t) && (blocked == null || !blocked(t)) && IsWalkableGround(TileAt(t.X, t.Y)) && TileAt(t.X, t.Y) != TileKind.Ford
            && StartDistance(t.X, t.Y) >= Settings.ClearingRadius + 1 && !BaseFeaturesAt(t.X, t.Y).Any(f => f.Kind != FeatureKind.Hawk);
        for (int r = 0; r <= Mathf.Max(0, o.SearchTiles); r++)
            for (int dy = -r; dy <= r; dy++)
                for (int dx = -r; dx <= r; dx++)
                {
                    if (Math.Max(Math.Abs(dx), Math.Abs(dy)) != r) continue;
                    var t = new Vector2I(start.X + dx, start.Y + dy);
                    if (Free(t)) return t;
                }
        return start;
    }
}
