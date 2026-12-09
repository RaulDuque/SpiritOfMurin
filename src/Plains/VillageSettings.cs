using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace SpiritOfMurin.Plains;

/// <summary>
/// T15 — the Cais da Lanterna, read from <c>assets/data/plains/plains_vilarejo.json</c> (every number is there; its
/// <c>_doc</c> explains each key). The defaults below are the approved values, used when a key is missing.
/// </summary>
public sealed class VillageSettings
{
    /// <summary>The data file.</summary>
    public const string DefaultPath = "res://assets/data/plains/plains_vilarejo.json";

    /// <summary>Stable id (saved; never changes).</summary>
    public string Id { get; set; } = "cais_da_lanterna";
    /// <summary>Name shown (banner, map).</summary>
    public string Name { get; set; } = "Cais da Lanterna";
    /// <summary>Where the village is born.</summary>
    public VillagePlacementDef Placement { get; set; } = new();
    /// <summary>The village's pieces, in px from the fence's north-west corner.</summary>
    public VillageLayoutDef Layout { get; set; } = new();
    public VillageLayoutDef? LegacyLayout { get; set; }
    public VillageLayoutDef? PreviousLayout { get; set; }

    public VillageLayoutDef LayoutForHeight(int? savedHeight) => savedHeight switch
    {
        <= 21 => LegacyLayout ?? Layout,
        <= 23 => PreviousLayout ?? Layout,
        _ => Layout
    };
    /// <summary>The hours of the lanterns, the stall and the workshop.</summary>
    public VillageHoursDef Hours { get; set; } = new();
    /// <summary>The lights at night.</summary>
    public VillageLightsDef Lights { get; set; } = new();
    /// <summary>Tia Lumi's stall.</summary>
    public VillageShopDef Shop { get; set; } = new();
    [System.Text.Json.Serialization.JsonPropertyName("fish_shop")]
    public VillageShopDef FishShop { get; set; } = new();
    /// <summary>Mestre Brasa's workshop.</summary>
    public VillageSmithDef Smith { get; set; } = new();
    /// <summary>The three people's names and lines.</summary>
    public VillagePeopleDef People { get; set; } = new();
    /// <summary>The short notices.</summary>
    public VillageTextsDef Texts { get; set; } = new();

    /// <summary>Parses the JSON (snake_case).</summary>
    public static VillageSettings Parse(string json) => JsonSerializer.Deserialize<VillageSettings>(json, PlainsGenSettings.Json) ?? new VillageSettings();

    /// <summary>Loads the data from a Godot path (missing file: the defaults).</summary>
    public static VillageSettings Load(string path = DefaultPath) => Godot.FileAccess.FileExists(path) ? Parse(Godot.FileAccess.GetFileAsString(path)) : new VillageSettings();
}

/// <summary>T15: the search for the village's place (decisions 1 and 24).</summary>
public sealed class VillagePlacementDef
{
    /// <summary>The preferred band, in chunks south of the clearing [from, to].</summary>
    public int[] BandChunks { get; set; } = { 15, 18 };
    /// <summary>Minimum straight distance (px) from the waking spot to the nearest entrance (gate or dock).</summary>
    public float MinEntrancePx { get; set; } = 7560;
    /// <summary>How far south (chunks) the search follows the west bank.</summary>
    public int DownriverChunks { get; set; } = 40;
    /// <summary>The next band (chunks), on both banks, in blocks never explored [from, to].</summary>
    public int[] WideChunks { get; set; } = { 40, 60 };
    /// <summary>Chunks left free beyond the southernmost protected place before the reserve.</summary>
    public int FallbackBeyondChunks { get; set; } = 2;
    /// <summary>How long (chunks) the reserve is searched.</summary>
    public int FallbackSpanChunks { get; set; } = 40;
    /// <summary>Rows from the ford's last row to the lantern pole.</summary>
    public int LanternAfterFord { get; set; } = 5;
    /// <summary>Rows from the lantern pole to the north fence.</summary>
    public int GateAfterLantern { get; set; } = 4;
    /// <summary>How much (tiles) the creek may wind beside the fence.</summary>
    public float CreekWobbleMax { get; set; } = 6;
    /// <summary>Tiles kept free around the village's footprint.</summary>
    public int ProtectMargin { get; set; } = 3;
}

/// <summary>T15: the village's pieces (px from the fence's north-west corner unless said).</summary>
public sealed class VillageLayoutDef
{
    public VillageSquareDef? Square { get; set; }

    [System.Text.Json.Serialization.JsonPropertyName("house_residents")]
    public string[] HouseResidents { get; set; } = [];

    [System.Text.Json.Serialization.JsonPropertyName("pens")]
    public VillagePenDef[] Pens { get; set; } = [];

    /// <summary>The fence, in tiles [width, height].</summary>
    public int[] Fence { get; set; } = { 22, 23 };
    /// <summary>The north gate's opening [x, width] (px).</summary>
    public float[] Gate { get; set; } = { 250, 40 };
    /// <summary>The dock's row, in tiles below the north fence.</summary>
    public int DockRow { get; set; } = 6;
    /// <summary>How far (tiles) the dock goes past the water's edge.</summary>
    public float DockIntoWater { get; set; } = 1.6f;
    /// <summary>The workshop's top-left.</summary>
    public float[] Workshop { get; set; } = { 44, 46 };
    /// <summary>The forge's top-left.</summary>
    public float[] Forge { get; set; } = { 60, 84 };
    /// <summary>The anvil's base.</summary>
    public float[] Anvil { get; set; } = { 114, 112 };
    /// <summary>Mestre Brasa's feet.</summary>
    public float[] Brasa { get; set; } = { 104, 126 };
    /// <summary>The houses [x, y, width, height, roof color (0 slate, 1 terracotta), facing (0 south, 1 north/back, 2 west/side)].</summary>
    public List<float[]> Houses { get; set; } = new();
    /// <summary>The well's centre.</summary>
    public float[] Well { get; set; } = { 368, 286 };
    /// <summary>The stall's top-left (the counter's corner).</summary>
    public float[] Stall { get; set; } = { 608, 146 };
    /// <summary>Tia Lumi's feet (behind the counter).</summary>
    public float[] Lumi { get; set; } = { 630, 150 };
    /// <summary>The gate's lantern pole (base).</summary>
    public float[] GateLantern { get; set; } = { 244, 12 };
    /// <summary>The dock's lantern pole (base).</summary>
    public float[] DockLantern { get; set; } = { 692, 218 };
    /// <summary>The path from the gate (x of its middle).</summary>
    public float PathX { get; set; } = 270;
    /// <summary>The houses (by index) whose window lights in the evening.</summary>
    public int[] LitWindows { get; set; } = { 0, 2, 3, 4 };
}

/// <summary>T15: the hours (journey clock, 0-24).</summary>
public sealed class VillageSquareDef
{
    public float WestStreet { get; set; }
    public float EastStreet { get; set; }
    public float SouthAvenue { get; set; }
    public float SouthExit { get; set; }
    public float PenLane { get; set; }
    public float PenLeft { get; set; }
}

public sealed class VillagePenDef
{
    [System.Text.Json.Serialization.JsonPropertyName("animals")]
    public string[] Animals { get; set; } = [];
}

public sealed class VillageHoursDef
{
    [System.Text.Json.Serialization.JsonPropertyName("fish_open")]
    public float FishOpen { get; set; } = 7;

    [System.Text.Json.Serialization.JsonPropertyName("fish_close")]
    public float FishClose { get; set; } = 18;

    [System.Text.Json.Serialization.JsonPropertyName("tome_start")]
    public float TomeStart { get; set; } = 6;

    [System.Text.Json.Serialization.JsonPropertyName("tome_end")]
    public float TomeEnd { get; set; } = 20;

    /// <summary>Dona Hana serves tea inside the tea house.</summary>
    [System.Text.Json.Serialization.JsonPropertyName("tea_start")]
    public float TeaStart { get; set; } = 16;
    [System.Text.Json.Serialization.JsonPropertyName("tea_end")]
    public float TeaEnd { get; set; } = 20;

    /// <summary>Nilo patrols the dock, using an existing village resident.</summary>
    [System.Text.Json.Serialization.JsonPropertyName("patrol_start")]
    public float PatrolStart { get; set; } = 17;
    [System.Text.Json.Serialization.JsonPropertyName("patrol_end")]
    public float PatrolEnd { get; set; } = 20;

    /// <summary>Residents settle at home during this overnight interval.</summary>
    [System.Text.Json.Serialization.JsonPropertyName("rest_start")]
    public float RestStart { get; set; } = 20;
    [System.Text.Json.Serialization.JsonPropertyName("rest_end")]
    public float RestEnd { get; set; } = 6;

    /// <summary>The lanterns light.</summary>
    public float LanternOn { get; set; } = 18.5f;
    /// <summary>The lanterns go out.</summary>
    public float LanternOff { get; set; } = 6;
    /// <summary>Tia Lumi opens.</summary>
    public float ShopOpen { get; set; } = 6;
    /// <summary>Tia Lumi lowers the awning.</summary>
    public float ShopClose { get; set; } = 19;
    /// <summary>Mestre Brasa opens.</summary>
    public float SmithOpen { get; set; } = 6;
    /// <summary>Mestre Brasa leaves the forge on embers.</summary>
    public float SmithClose { get; set; } = 21;
    /// <summary>The dawn (restock, orders ready).</summary>
    public float Dawn { get; set; } = 6;
}

/// <summary>T15: the lights at night.</summary>
public sealed class VillageLightsDef
{
    /// <summary>A lantern's light radius (px).</summary>
    public float LanternRadius { get; set; } = 70;
    /// <summary>A lantern's colour.</summary>
    public string LanternColor { get; set; } = "#ffaa5a";
    /// <summary>A lit lantern's energy.</summary>
    public float LanternEnergy { get; set; } = 0.9f;
    /// <summary>The forge's light radius.</summary>
    public float ForgeRadius { get; set; } = 120;
    /// <summary>The forge's colour.</summary>
    public string ForgeColor { get; set; } = "#ff8c32";
    /// <summary>The forge's energy while Brasa works.</summary>
    public float ForgeEnergy { get; set; } = 1;
    /// <summary>The forge's energy on embers.</summary>
    public float EmbersEnergy { get; set; } = 0.35f;
    /// <summary>A lit window's radius.</summary>
    public float WindowRadius { get; set; } = 28;
    /// <summary>A lit window's colour.</summary>
    public string WindowColor { get; set; } = "#ffc878";
    /// <summary>A lit window's energy.</summary>
    public float WindowEnergy { get; set; } = 0.7f;
}

/// <summary>T15: one thing Tia Lumi sells.</summary>
public sealed class VillageSaleDef
{
    /// <summary>The item.</summary>
    public string Item { get; set; } = "";
    /// <summary>Price (Moedas) per unit.</summary>
    public int Price { get; set; }
    /// <summary>The daily stock (restocked to this at each dawn).</summary>
    public int Stock { get; set; }
    /// <summary>When above 0: after a purchase it only comes back on this dawn (the Bolsa Simples: the 3rd).</summary>
    public int RestockDawns { get; set; }
}

/// <summary>T15: Tia Lumi's stall.</summary>
public sealed class VillageShopDef
{
    /// <summary>What she sells.</summary>
    public List<VillageSaleDef> Sells { get; set; } = new();
    /// <summary>What she pays per unit (item → Moedas): common materials only.</summary>
    public Dictionary<string, int> Buys { get; set; } = new();
}

/// <summary>T15: one of Mestre Brasa's orders.</summary>
public sealed class VillageOrderDef
{
    /// <summary>The piece made (item id; also the order's id).</summary>
    public string Id { get; set; } = "";
    /// <summary>The materials taken at acceptance.</summary>
    public Dictionary<string, int> Inputs { get; set; } = new();
    /// <summary>The labour (Moedas), charged once at acceptance.</summary>
    public int Fee { get; set; }
    /// <summary>Dawns until it is ready (1: the next dawn).</summary>
    public int ReadyDawns { get; set; } = 1;
    /// <summary>Brasa's short clue about where the material is.</summary>
    public string Hint { get; set; } = "";
}

/// <summary>T15: Mestre Brasa's workshop.</summary>
public sealed class VillageSmithDef
{
    /// <summary>The share restored beyond the material's base (0.5 = +50%).</summary>
    public float RepairBonus { get; set; } = 0.5f;
    /// <summary>The repair's labour for a common piece.</summary>
    public int RepairFeeCommon { get; set; } = 3;
    /// <summary>The repair's labour for a piece of rare material.</summary>
    public int RepairFeeRare { get; set; } = 6;
    /// <summary>The materials that make a piece rare for the fee.</summary>
    public List<string> RareMaterials { get; set; } = new();
    /// <summary>The orders.</summary>
    public List<VillageOrderDef> Orders { get; set; } = new();

    /// <summary>The order of a piece, or null.</summary>
    public VillageOrderDef? Order(string id) => Orders.Find(o => o.Id == id);
}

/// <summary>T15: a person's name and lines.</summary>
public sealed class VillagePersonDef
{
    /// <summary>Name shown.</summary>
    public string Name { get; set; } = "";
    /// <summary>Tia Lumi open.</summary>
    public string Open { get; set; } = "";
    /// <summary>Tia Lumi closed.</summary>
    public string Closed { get; set; } = "";
    /// <summary>The greeting (Tomé, Brasa).</summary>
    public string Line { get; set; } = "";
    /// <summary>Tomé's clue ("Perguntar").</summary>
    public string Clue { get; set; } = "";
    /// <summary>Brasa: an order is ready.</summary>
    public string Ready { get; set; } = "";
    /// <summary>Brasa: after hours.</summary>
    public string Embers { get; set; } = "";
}

/// <summary>T15: the three people.</summary>
public sealed class VillagePeopleDef
{
    /// <summary>The merchant.</summary>
    public VillagePersonDef Lumi { get; set; } = new() { Name = "Tia Lumi" };
    /// <summary>The fisherman.</summary>
    public VillagePersonDef Tome { get; set; } = new() { Name = "Pescador Tomé" };
    /// <summary>The smith.</summary>
    public VillagePersonDef Brasa { get; set; } = new() { Name = "Mestre Brasa" };
}

/// <summary>T15: the short notices.</summary>
public sealed class VillageTextsDef
{
    /// <summary>The first entry's banner.</summary>
    public string Banner { get; set; } = "Cais da Lanterna";
    /// <summary>An offensive action refused inside the fence.</summary>
    public string NotHere { get; set; } = "Aqui não";
    /// <summary>The map notebook's entry of the discovery.</summary>
    public string Found { get; set; } = "";
    /// <summary>The notebook's entry of Tomé's clue.</summary>
    public string TomeClueNote { get; set; } = "";
    /// <summary>The Galeria's sign.</summary>
    public string GallerySign { get; set; } = "Placa: Cais da Lanterna";
}

/// <summary>
/// T15 — the village's rules that need no scene (pure; unit-testable): the hours, the money words, the stall's stock and
/// restock, and the orders' timing. The game (<c>PlainsGame.Village.cs</c>) checks with these before it spends anything.
/// </summary>
public static class VillageRules
{
    /// <summary>True when <paramref name="hour"/> is in [from, to) (wrapping past midnight when from &gt; to).</summary>
    public static bool InHours(float hour, float from, float to) => from <= to ? hour >= from && hour < to : hour >= from || hour < to;

    /// <summary>"1 Moeda", "8 Moedas".</summary>
    public static string Coins(int n) => n == 1 ? "1 Moeda" : $"{n} Moedas";

    /// <summary>The shortfall in words: "Falta 1 Moeda", "Faltam 8 Moedas".</summary>
    public static string Short(int n) => n == 1 ? "Falta 1 Moeda" : $"Faltam {n} Moedas";

    /// <summary>The stall's full stock (the limits of each item).</summary>
    public static Dictionary<string, int> FullStock(VillageShopDef shop) => shop.Sells.ToDictionary(s => s.Item, s => Math.Max(0, s.Stock));

    /// <summary>
    /// A dawn passed (<paramref name="dawn"/> is the journey's dawn count now): every item back to its limit, except one with
    /// <c>restock_dawns</c> bought and not yet due (<paramref name="backOn"/>: item → the dawn it returns).
    /// </summary>
    public static void Restock(VillageShopDef shop, Dictionary<string, int> stock, Dictionary<string, int> backOn, int dawn)
    {
        foreach (var s in shop.Sells)
        {
            if (s.RestockDawns > 0 && backOn.TryGetValue(s.Item, out int due))
            {
                if (dawn < due) continue; // still away
                backOn.Remove(s.Item);
            }
            stock[s.Item] = Math.Max(0, s.Stock);
        }
    }

    /// <summary>Why a purchase cannot happen now ("" when it can): closed, out of stock, money short.</summary>
    public static string BuyRefusal(VillageSaleDef s, int inStock, int coins, bool open)
    {
        if (!open) return "A barraca está fechada.";
        if (inStock <= 0) return "Acabou por hoje.";
        if (coins < s.Price) return Short(s.Price - coins) + ".";
        return "";
    }

    /// <summary>True when an order (made on <paramref name="orderedOn"/>) is ready at dawn count <paramref name="dawn"/>.</summary>
    public static bool OrderReady(int orderedOn, int readyDawns, int dawn) => dawn >= orderedOn + Math.Max(1, readyDawns);

    /// <summary>The materials missing for an order, in words ("" when none): "1 Jade da Carpa Celeste, 1 Tora".</summary>
    public static string Missing(VillageOrderDef o, Func<string, int> have, Func<string, string> name) =>
        string.Join(", ", o.Inputs.Where(kv => have(kv.Key) < kv.Value).Select(kv => $"{kv.Value - have(kv.Key)} {name(kv.Key)}"));
}