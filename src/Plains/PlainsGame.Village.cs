using System.Collections.Generic;
using System.Linq;
using Godot;
using SpiritOfMurin.Game;
using SpiritOfMurin.Items;
using SpiritOfMurin.Save;

namespace SpiritOfMurin.Plains;

/// <summary>
/// T15 — the Cais da Lanterna in the game: where it stands (chosen once per journey, saved, reused), its pieces and people,
/// the hours (lanterns 18h30–6h, Tia Lumi 6h–19h, Mestre Brasa 6h–21h), the first entry (banner and the map's mark), the
/// safety inside the fence (offensive actions refused before any cost, the Ki shot stopped at the entrance, the animals kept
/// out by the fence's water-layer bodies), the conversations, Tia Lumi's stall (buy and sell, with the stock restocked at
/// each dawn) and Mestre Brasa's workshop (repairs by the T18b rule with +50%, and orders paid once, ready at the next dawn,
/// made at pickup with one rarity roll). Every value is data: <c>assets/data/plains/plains_vilarejo.json</c>
/// (<see cref="VillageSettings"/>); the drawing is <c>src/Elements/Vilarejo/</c>.
/// </summary>
public partial class PlainsGame
{
    private VillageSettings? _villageData;
    /// <summary>T15: the village's data.</summary>
    public VillageSettings VillageData => _villageData ??= VillageSettings.Load();

    private readonly VillageLook _villageLook = new();
    private Rect2 _villageDeck;
    private readonly List<Node> _villageNodes = new();
    private readonly List<(PointLight2D Light, string Kind)> _villageLights = new();
    private readonly List<VillageNpc> _villageNpcs = new();
    private float _villagePrevHour = -1, _notHereWait;
    private string? _villageStation; // "loja" or "oficina" while the bag shows the stall's or the workshop's list
    private string? _talkWho; // the person whose conversation is open
    private int _smithArmed; // the unit whose repair would undo it, after the first press (the second confirms)

    /// <summary>T15: true once the swordsman walked into the village.</summary>
    public bool VillageFound { get; private set; }
    /// <summary>T15: the journey's dawns counted since the village was placed.</summary>
    public int VillageDawns { get; private set; }
    /// <summary>T15: Tia Lumi's stock now (item → units).</summary>
    public Dictionary<string, int> VillageStock { get; private set; } = new();
    /// <summary>T15: the items that come back on a later dawn (item → the dawn count).</summary>
    public Dictionary<string, int> VillageBackOn { get; private set; } = new();
    /// <summary>T15: Mestre Brasa's orders (paid; waiting or ready).</summary>
    public List<VillageOrder> VillageOrders { get; } = new();
    private readonly HashSet<string> _villageHeard = new();

    // ------------------------------------------------------------------ placing and saving

    /// <summary>
    /// T15: places the village (the saved place, or the finite search; an older journey keeps it off what it touched and
    /// explored) and restores its state. The empty laboratory has none.
    /// </summary>
    private void PlaceVillage(SaveData? d)
    {
        VillageFound = d?.VillageFound ?? false;
        VillageDawns = d?.VillageDawns ?? 0;
        VillageStock = d?.VillageStock != null ? new Dictionary<string, int>(d.VillageStock) : VillageRules.FullStock(VillageData.Shop);
        AddFishStock();
        foreach (var s in VillageData.Shop.Sells) if (!VillageStock.ContainsKey(s.Item)) VillageStock[s.Item] = s.Stock; // an item added to the data later
        VillageBackOn = d?.VillageBackOn != null ? new Dictionary<string, int>(d.VillageBackOn) : new();
        VillageOrders.Clear();
        if (d?.VillageOrders != null) VillageOrders.AddRange(d.VillageOrders.Where(o => VillageData.Smith.Order(o.Model) != null));
        _villageHeard.Clear();
        foreach (var h in d?.VillageHeard ?? new()) _villageHeard.Add(h);
        if (Laboratory) return; // the empty laboratory stays empty
        (Vector2I, bool)? saved = d?.VillageAt is { Length: >= 2 } at ? (new Vector2I(at[0], at[1]), at.Length > 2 && at[2] == 1) : null;
        HashSet<Vector2I>? touched = null;
        int south = 0;
        if (saved == null && d != null)
        {
            touched = OccupiedTiles(d);
            foreach (var f in _fires) touched.Add(Gen.TileOfPixel(new Vector2(f.X, f.Y)));
            foreach (var g in d.Digs ?? new()) touched.Add(Gen.TileOfPixel(new Vector2(g.X, g.Y)));
            south = ProtectedSouth(d, touched);
        }
        var explored = Explored;
        int ct = Gen.Settings.ChunkTiles;
        Gen.PlaceVillage(VillageData, saved, south, touched == null && explored.Count == 0 ? null
            : t => explored.Contains(new Vector2I(Mathf.FloorToInt((float)t.X / ct), Mathf.FloorToInt((float)t.Y / ct))) || (touched?.Contains(t) ?? false),
            savedHeight: d?.VillageAt is { Length: >= 4 } savedAt ? savedAt[3] : 17);
    }

    // the southernmost row of what the save protects: the blocks walked, what was touched, the crossings, the grove, the
    // slope, the Sulco's entrance (the reserve is looked for beyond it)
    private int ProtectedSouth(SaveData d, HashSet<Vector2I> touched)
    {
        int ct = Gen.Settings.ChunkTiles, south = 0;
        foreach (var c in Explored) south = System.Math.Max(south, (c.Y + 1) * ct);
        foreach (var t in touched) south = System.Math.Max(south, t.Y + 1);
        foreach (var r in Gen.Crossings.Values) south = System.Math.Max(south, r.End.Y);
        if (Gen.GroveAnchor is { } g) south = System.Math.Max(south, g.Y + (int)Gen.Settings.Grove.Radius + 1);
        if (Gen.DenAnchor is { } dn) south = System.Math.Max(south, dn.Y + (int)Gen.Settings.WolfDen.Radius + 1);
        if (Gen.SulcoCave is { } sc) south = System.Math.Max(south, sc.Tile.Y + 3);
        foreach (var cb in d.CaveBlocked ?? new()) if (cb is { Length: 2 }) south = System.Math.Max(south, (cb[1] + 1) * ct);
        return south;
    }

    private void SnapshotVillage(SaveData d)
    {
        d.VillageAt = Gen.Village is { } v && !Laboratory ? new[] { v.Fence.Position.X, v.Fence.Position.Y, v.East ? 1 : 0, v.Fence.Size.Y } : null;
        d.VillageFound = VillageFound;
        d.VillageDawns = VillageDawns;
        d.VillageStock = new Dictionary<string, int>(VillageStock);
        d.VillageBackOn = VillageBackOn.Count > 0 ? new Dictionary<string, int>(VillageBackOn) : null;
        d.VillageOrders = VillageOrders.Count > 0 ? VillageOrders.Select(o => new VillageOrder { Model = o.Model, OrderedOn = o.OrderedOn, Paid = o.Paid }).ToList() : null;
        d.VillageHeard = _villageHeard.Count > 0 ? _villageHeard.OrderBy(h => h).ToList() : null;
    }

    private bool IsInsideVillageFootprint(Vector2 at)
    {
        var tile = Gen.TileOfPixel(at);
        return Gen.InVillage(tile.X, tile.Y);
    }

    // the village on the map and the minimap, once found
    private void DrawVillageMap(MapView v)
    {
        if (!VillageFound || Gen.Village is not { } vp || Laboratory) return;
        int ts = Gen.Settings.TileSize;
        var centre = vp.FencePixel(ts) + new Vector2(vp.Fence.Size.X * ts / 2f, vp.Fence.Size.Y * ts / 2f);
        v.WorldIcon(centre, MapIcon.Village);
        v.WorldLabel(centre + new Vector2(0, -40), VillageData.Name, MapView.Ink);
    }

}
