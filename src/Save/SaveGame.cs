using System;
using System.Collections.Generic;
using System.Text.Json;
using SpiritOfMurin.Plains;
using SpiritOfMurin.Vale;

namespace SpiritOfMurin.Save;

/// <summary>One inventory line in the save.</summary>
public sealed class SavedItem
{
    /// <summary>Item id.</summary>
    public string Id { get; set; } = "";
    /// <summary>Quantity.</summary>
    public int Count { get; set; }
}

/// <summary>T19: a campfire the player built (its identity, where it is, its fuel and its shelter).</summary>
public sealed class SavedFire
{
    /// <summary>Stable id in the journey ("fogueira#3").</summary>
    public string Id { get; set; } = "";
    /// <summary>"" on the Planície; the place id of a cave or dungeon.</summary>
    public string Place { get; set; } = "";
    /// <summary>Position (world px; inside a place, the place's own world position).</summary>
    public float X { get; set; }
    /// <summary>Position (world px).</summary>
    public float Y { get; set; }
    /// <summary>The journey clock (the weather's seconds) until which it burns; at or below the clock it is out (embers).</summary>
    public float FuelUntil { get; set; }
    /// <summary>True when a standing tree shelters it from the rain (always inside a place).</summary>
    public bool Sheltered { get; set; }
}

/// <summary>
/// The Planície journey as written when meditating (format 1 of the Godot game; snake_case JSON in
/// <c>user://</c>). It holds what the creator asked to keep: seed, meditation spot, what was collected
/// and hunted, inventory, equipment, Vida, Ki, vigor, level, points, attributes and proficiencies.
/// </summary>
public sealed class SaveData
{
    /// <summary>Current format. Format 1 (Planície only, before the campaign) still loads, as a Planície journey.</summary>
    public const int CurrentFormat = 3; // T18b: the units of the pieces that wear

    /// <summary>Always "spiritofmurin".</summary>
    [System.Text.Json.Serialization.JsonRequired]
    public string Game { get; set; } = "spiritofmurin";
    /// <summary>Format version.</summary>
    [System.Text.Json.Serialization.JsonRequired]
    public int Format { get; set; } = CurrentFormat;
    /// <summary>Region of the journey ("planicie").</summary>
    public string Region { get; set; } = "planicie";
    /// <summary>When it was written (ISO 8601, local time).</summary>
    public string SavedAt { get; set; } = "";
    /// <summary>World seed.</summary>
    public int Seed { get; set; }
    /// <summary>Meditation spot (world pixels): where Continuar wakes the character.</summary>
    [System.Text.Json.Serialization.JsonRequired]
    public float[] Spot { get; set; } = { 0, 0 };
    /// <summary>Ids of collected objects.</summary>
    public List<string> Collected { get; set; } = new();
    /// <summary>Dead animals and where their carcass lies.</summary>
    public Dictionary<string, float[]> Dead { get; set; } = new();
    /// <summary>Carcass parts already taken ("creature#part").</summary>
    public List<string> PartsTaken { get; set; } = new();
    /// <summary>Trails already examined.</summary>
    public List<string> Trails { get; set; } = new();
    /// <summary>Inventory in pickup order.</summary>
    public List<SavedItem> Inventory { get; set; } = new();
    /// <summary>Weapon in hand ("none", "knife", "sword").</summary>
    public string Equipped { get; set; } = "none";
    /// <summary>Vida.</summary>
    public float Health { get; set; }
    /// <summary>Vigor.</summary>
    public float Vigor { get; set; }
    /// <summary>Ki.</summary>
    public float Ki { get; set; }
    /// <summary>Level.</summary>
    public int Level { get; set; } = 1;
    /// <summary>XP toward the next level.</summary>
    public int Xp { get; set; }
    /// <summary>Unspent attribute points.</summary>
    public int Points { get; set; }
    /// <summary>All XP ever gained.</summary>
    public int TotalXp { get; set; }
    /// <summary>Points invested per attribute.</summary>
    public Dictionary<string, int> Attributes { get; set; } = new();
    /// <summary>Practice per proficiency.</summary>
    public Dictionary<string, int> Practice { get; set; } = new();
    /// <summary>What already gave practice (so it never counts twice).</summary>
    public List<string> PracticeKeys { get; set; } = new();
    /// <summary>
    /// T20: practice per proficiency with fractions (the level comes from the curve). Null for a journey from before T20:
    /// it is converted from <see cref="Practice"/> (the old grade becomes the milestone's level), which is still written,
    /// rounded down, for whoever reads it.
    /// </summary>
    public Dictionary<string, float>? SkillPractice { get; set; }
    /// <summary>T20: the variety identities that already gave their bonus ("lenhador:pinheiro").</summary>
    public List<string>? SkillVariety { get; set; }
    /// <summary>T20: the text of each proficiency's last gain (shown in the sheet).</summary>
    public Dictionary<string, string>? SkillLast { get; set; }
    /// <summary>Recipes already made once (first-craft XP).</summary>
    public List<string> Crafted { get; set; } = new();
    /// <summary>T06b: the Bolsa Simples' pockets already explained ("erva", "comida"); null for journeys from before.</summary>
    public List<string>? PocketsTold { get; set; }

    // ---- the campaign (format 2) ----

    /// <summary>
    /// Campaign phase: "vale" (the prologue), "senior_won" (the Senior fell: Continuar resumes at the
    /// awakening, the safe point of the ending), "planicie" (after the awakening; also every format-1 save).
    /// </summary>
    public string Phase { get; set; } = "planicie";
    /// <summary>The prologue's story state (region "vale").</summary>
    public ValeState? Vale { get; set; }
    /// <summary>The prologue's items (region "vale"), lost at the awakening.</summary>
    public List<SavedItem> ValeInventory { get; set; } = new();
    /// <summary>The Livro de Técnicas (carried from the prologue into the Planície).</summary>
    public List<BookEntry> Book { get; set; } = new();
    /// <summary>True once the awakening took the prologue's equipment (it happens once).</summary>
    public bool LossApplied { get; set; }
    /// <summary>True once the weakened techniques came back at the unlock level (the message shows once).</summary>
    public bool TechniquesReturned { get; set; }
    /// <summary>Planície chunks explored (the map), as [x, y].</summary>
    public List<int[]> Explored { get; set; } = new();
    /// <summary>Animals already seen or tracked (T07): only these show on the map. Old saves: empty.</summary>
    public List<string> SeenAnimals { get; set; } = new();
    /// <summary>Manual map markers (world px), as [x, y].</summary>
    public List<float[]> Markers { get; set; } = new();
    /// <summary>The hour of the day (0-24) when the journey was written; -1 (older journeys) starts at the data's start hour.</summary>
    public float Hour { get; set; } = -1;
    /// <summary>The journey's money (Moedas). Journeys saved before it load with 0.</summary>
    public int Coins { get; set; }
    /// <summary>T08b: seconds of the viper's venom left (journeys from before: 0).</summary>
    public float Poison { get; set; }
    /// <summary>2026-12-02: seconds of the bat's bleeding left (journeys from before: 0).</summary>
    public float Bleed { get; set; }
    /// <summary>T19: the campfires built (journeys from before: none).</summary>
    public List<SavedFire>? Fires { get; set; }
    /// <summary>T19: the next built fire's number (ids never repeat).</summary>
    public int FireSeq { get; set; }
    /// <summary>T19: Ki still to come back from a tea, and how fast (per second).</summary>
    public float KiRegenLeft { get; set; }
    /// <summary>T19: Ki per second of the tea still running.</summary>
    public float KiRegenRate { get; set; }
    /// <summary>T19: seconds left of the infusion's protection against the next bite.</summary>
    public float VenomWard { get; set; }
    /// <summary>T13: the realm's id (journeys from before: null = the first realm, migrated keeping the level).</summary>
    public string? Realm { get; set; }
    /// <summary>T13: the limit notice was shown.</summary>
    public bool RealmCapNotice { get; set; }
    /// <summary>T13: a journey already above the first ceiling before T13 keeps its level as the ceiling.</summary>
    public int RealmLegacyCap { get; set; }
    /// <summary>T13: the stone by the mat was read at the limit.</summary>
    public bool InscriptionRead { get; set; }
    /// <summary>T13: the understandings gathered.</summary>
    public List<string>? Understood { get; set; }
    /// <summary>T13: the realms already broken out of (each reward once).</summary>
    public List<string>? BrokeFrom { get; set; }
    /// <summary>T13: XP lost at the ceiling with the store full.</summary>
    public int XpLost { get; set; }
    /// <summary>Work done on the world's elements by place id (trees cut, rocks broken; pedido 14). Older journeys: empty.</summary>
    public Dictionary<string, float> Worked { get; set; } = new();
    /// <summary>The item in hand (its id), so two axes are told apart; empty in older journeys (then <see cref="Equipped"/> decides).</summary>
    public string EquippedItem { get; set; } = "";
    /// <summary>T18: what is worn in each slot ("corpo", "cabeca" → item id; "" = the green tunic, the bare head). Null in older journeys.</summary>
    public Dictionary<string, string>? Wearing { get; set; }
    /// <summary>T18: swings that hit, per weapon drawing (the practice that reveals its techniques).</summary>
    public Dictionary<string, int> WeaponHits { get; set; } = new();
    /// <summary>T18: the weapon techniques found.</summary>
    public List<string> WeaponTechniques { get; set; } = new();
    /// <summary>T08e: the Bosque do Orvalho's centre tile [x, y], chosen once for the journey (older journeys: null, chosen at the next load away from what they touched).</summary>
    public int[]? Grove { get; set; }
    /// <summary>Atelier 04: the crossings' corner tiles [x, y] by crossing id, chosen once for the journey (older journeys: null, chosen at the next load away from what they touched).</summary>
    public Dictionary<string, int[]>? Crossings { get; set; }
    /// <summary>Atelier 04: correct executions of each weakened technique (side_step, dash) toward its mastery. Null in older journeys (nothing practised).</summary>
    public Dictionary<string, int>? TechPractice { get; set; }
    /// <summary>Atelier 04: the bank (−1/+1) the last counted long step landed on, by crossing id (the other bank rearms it).</summary>
    public Dictionary<string, int>? CrossingBanks { get; set; }
    /// <summary>T08f: the Encosta Cinzenta's den tile [x, y], chosen once for the journey (older journeys: null, chosen at the next load).</summary>
    public int[]? WolfDen { get; set; }
    /// <summary>T09: the chunks where no lake may appear ([x, y]): an older journey's explored and touched chunks, fixed at its first load with lakes. Null in journeys from before the lakes.</summary>
    public List<int[]>? LakeBlocked { get; set; }
    /// <summary>T13: the generation of the lake rules the journey was written with (0 = before the size classes, 2 = T13, 3 = hierarchical basins).</summary>
    public int LakeGeneration { get; set; }
    /// <summary>T13: the cells of lakes ([cx, cy]) that keep the first generation's lake (what an older journey saw keeps its outline). Null before the T13.</summary>
    public List<int[]>? LakeLegacyCells { get; set; }
    /// <summary>T09: the journey's weather clock (s): the weather is a function of the seed and this time, so it comes back the same. Older journeys: 0 (a calm start).</summary>
    public float WeatherTime { get; set; }
    /// <summary>T09: how wet the ground is (the puddles), 0-1.</summary>
    public float Wetness { get; set; }
    /// <summary>T08h: the duck flocks away from their own lake (flock id → where they are and when they go home). Null in older journeys.</summary>
    public Dictionary<string, DuckAway>? DucksAway { get; set; }
    /// <summary>T11: the chunks where no cave mouth may appear ([x, y]): an older journey's explored and touched chunks, fixed at its first load with the caves. Null before the T11.</summary>
    public List<int[]>? CaveBlocked { get; set; }
    /// <summary>T11: the Gruta do Eco's recess tile ([tx, ty]), kept once found. Null before the T11.</summary>
    public int[]? CaveFirst { get; set; }
    /// <summary>T12b: the Masmorra do Sulco's entrance (the cave's id), chosen once per journey and kept. Null before it was chosen.</summary>
    public string? SulcoCaveId { get; set; }
    /// <summary>T12b: that cave's recess tile ([tx, ty]).</summary>
    public int[]? SulcoCaveTile { get; set; }
    /// <summary>T12b: that cave's size (used when the entrance is a mouth made because no generated cave fitted).</summary>
    public string? SulcoCaveSize { get; set; }
    /// <summary>T10: the dig spots touched (the holes, their work, their finds and whether these were taken). Null in older journeys.</summary>
    public List<DigRecord>? Digs { get; set; }

    /// <summary>The Trilha do Riacho as ordered tile coordinates from its first ford to the Cais.</summary>
    public List<int[]>? CreekTrail { get; set; }
    public TrailShift? JucaShift { get; set; }

    public sealed class TrailShift
    {
        public int Route { get; set; }
        public int Day { get; set; }
        public string Phase { get; set; } = "";
        public int Direction { get; set; }
        public float Progress { get; set; }
        public bool Heard { get; set; }
        public float TurnAt { get; set; }
        public bool EarlyReturn { get; set; }
    }
    /// <summary>T10: the tiles where no dig sign may appear ([x, y]): what an older journey touched, fixed at its first load with the shovel. Null before the T10.</summary>
    public List<int[]>? DigBlocked { get; set; }
    /// <summary>T10: where the Pá Velha lies ([tx, ty]), chosen once per journey away from what it touched. Null before the T10.</summary>
    public int[]? OldShovel { get; set; }
    /// <summary>T10: the saved state of each underground place (by place id). Null before the T10.</summary>
    public Dictionary<string, SpiritOfMurin.World.PlaceState>? Places { get; set; }
    /// <summary>T10: the underground place the swordsman is inside ("" or null: on the surface).</summary>
    public string? InsidePlace { get; set; }
    /// <summary>Clues found in the Planície, oldest first (the map's "última pista").</summary>
    public List<SpiritOfMurin.Vale.Clue> Clues { get; set; } = new();
    /// <summary>T18b: the units of the pieces that wear (null in a journey from before: every piece becomes full).</summary>
    public List<SpiritOfMurin.Items.ItemUnit>? Units { get; set; }
    /// <summary>T18b: the next unit number.</summary>
    public int UnitSeq { get; set; }
    /// <summary>T18b: the unit in the hand (0: none).</summary>
    public int HandUnit { get; set; }
    /// <summary>T18b: the unit worn in each slot.</summary>
    public Dictionary<string, int>? WearingUnits { get; set; }
    /// <summary>T18b: the last unit held or worn of each item (taken again when the piece goes back to the hand or the body).</summary>
    public Dictionary<string, int>? LastUnits { get; set; }
    /// <summary>T15: the Cais da Lanterna's fence corner and bank ([tx, ty, east 0/1]), chosen once per journey and kept. Null before it was chosen.</summary>
    public int[]? VillageAt { get; set; }
    /// <summary>T15: true once the swordsman walked into the village (the banner and the map's mark are given once).</summary>
    public bool VillageFound { get; set; }
    /// <summary>T15: the journey's dawns counted since the village was placed (the stall's restock and the orders run on it).</summary>
    public int VillageDawns { get; set; }
    /// <summary>T15: Tia Lumi's stock now (item → units). Null: full.</summary>
    public Dictionary<string, int>? VillageStock { get; set; }
    /// <summary>T15: the items bought that come back on a later dawn (item → the dawn count they return; the Bolsa Simples).</summary>
    public Dictionary<string, int>? VillageBackOn { get; set; }
    /// <summary>T15: Mestre Brasa's orders, paid and waiting or ready.</summary>
    public List<VillageOrder>? VillageOrders { get; set; }
    /// <summary>T15: what the village has already said once (Tomé's clue).</summary>
    public List<string>? VillageHeard { get; set; }
}

/// <summary>T15: one of Mestre Brasa's orders: the piece, the dawn count it was paid on and what was charged (once).</summary>
public sealed class VillageOrder
{
    /// <summary>The piece (item id, the order's id in plains_vilarejo.json).</summary>
    public string Model { get; set; } = "";
    /// <summary>The dawn count when it was accepted and paid.</summary>
    public int OrderedOn { get; set; }
    /// <summary>The labour charged at acceptance (Moedas).</summary>
    public int Paid { get; set; }
}

/// <summary>T08h: a duck flock that migrated: the lake it is on now (<c>lago@cx,cy</c>; empty = gone from the region) and the journey time it goes home.</summary>
public sealed class DuckAway
{
    /// <summary>The lake it is on now (empty: away from every lake near).</summary>
    public string Lake { get; set; } = "";
    /// <summary>The journey time (s, the weather clock) when it goes back to its own lake (the next morning).</summary>
    public float ReturnAt { get; set; }
}

/// <summary>What reading the save found.</summary>
public enum SaveStatus { None, Ok, Damaged }

/// <summary>Atelier 06: how a write ended.</summary>
public enum SaveOutcome
{
    /// <summary>Written, read back, validated and in place of the previous journey.</summary>
    Ok,
    /// <summary>A later request was already written: this older one was dropped (the newer progress stays).</summary>
    Superseded,
    /// <summary>The disk is full: nothing replaced, the previous journey intact.</summary>
    NoSpace,
    /// <summary>The candidate could not be written: nothing replaced.</summary>
    WriteFailed,
    /// <summary>The candidate read back differently or did not load: nothing replaced.</summary>
    VerifyFailed,
    /// <summary>The candidate was good but could not take the main file's place: the previous journey intact.</summary>
    ReplaceFailed,
}

/// <summary>Atelier 06: a write's outcome and, when it failed, a short message for the player.</summary>
/// <param name="Outcome">How it ended.</param>
/// <param name="Message">Short, for a toast ("" when it worked).</param>
public readonly record struct SaveResult(SaveOutcome Outcome, string Message)
{
    /// <summary>True when the journey on disk now holds this progress or a newer one.</summary>
    public bool Ok => Outcome is SaveOutcome.Ok or SaveOutcome.Superseded;
}

/// <summary>Atelier 06: what Continuar can resume.</summary>
/// <param name="Status">Ok when a journey can be resumed; Damaged when files exist but none reads; None when there is none.</param>
/// <param name="Data">The journey (null unless Ok).</param>
/// <param name="FromBackup">True when the main file was missing or damaged and this is the previous copy.</param>
/// <param name="MainStatus">What the main file was.</param>
/// <param name="Message">A short line for the title ("" when the main file was fine or there is no journey).</param>
public readonly record struct LoadResult(SaveStatus Status, SaveData? Data, bool FromBackup, SaveStatus MainStatus, string Message);

/// <summary>
/// Writes and reads the journey file. Atelier 06 — the last valid journey is never put at risk:
/// <list type="number">
/// <item>the candidate goes to an <b>exclusive temporary file in the same folder</b> (<c>&lt;file&gt;.tmp-&lt;pid&gt;-&lt;order&gt;-&lt;random&gt;</c>,
/// created with CreateNew), flushed to the disk and closed;</item>
/// <item>it is <b>read back and loaded by <see cref="FromJson"/></b>, the game's own loader; a difference or a failure discards it;</item>
/// <item>only then it takes the main file's place: over a valid main file with <c>File.Replace</c>, which keeps the old
/// main as the <b>previous copy</b> (<see cref="BackupSuffix"/>; Windows ReplaceFile, Linux link + rename); over a
/// damaged or missing main file with a rename that overwrites (<c>File.Move</c>), leaving the previous copy as it was.</item>
/// </list>
/// Policy of the previous copy: one per journey, always the last valid main file that a successful write replaced; a
/// damaged main file never becomes the previous copy. Requests are ordered when they are made: a request older than the
/// last one written is dropped (<see cref="SaveOutcome.Superseded"/>), so an older write that ends last cannot overwrite
/// newer progress. Reading for Continuar (<see cref="Load"/>) prefers a valid main file and falls back to the previous
/// copy, without touching either. <see cref="Erase"/> removes the main file, its previous copy and its temporaries.
/// </summary>
public static class SaveGame
{
    /// <summary>Default save path.</summary>
    public const string DefaultPath = "user://jornada_planicie.json";

    /// <summary>Atelier 06: the previous copy's suffix (<c>jornada_planicie.json.anterior</c>).</summary>
    public const string BackupSuffix = ".anterior";

    /// <summary>Atelier 06: the temporaries' mark (<c>jornada_planicie.json.tmp-…</c>).</summary>
    public const string TempMark = ".tmp-";

    /// <summary>Atelier 06: how many times a refused replacement is tried (an antivirus or an indexer may hold the file a moment).</summary>
    public const int ReplaceTries = 3;

    /// <summary>Atelier 06: a leftover temporary older than this (a write cut off by a crash) is removed at the next write.</summary>
    public static readonly TimeSpan StaleTemp = TimeSpan.FromMinutes(10);

    private static readonly JsonSerializerOptions Json = new(PlainsGenSettings.Json) { WriteIndented = true };
    private static readonly System.Text.UTF8Encoding Utf8 = new(false);
    private static readonly object Gate = new();
    private static long _order;
    private static readonly Dictionary<string, long> Written = new();

    /// <summary>Serialises a journey.</summary>
    public static string ToJson(SaveData d) => JsonSerializer.Serialize(d, Json);

    /// <summary>Parses a journey; null when the text is not a valid journey of the current format.</summary>
    public static SaveData? FromJson(string text)
    {
        try
        {
            var d = JsonSerializer.Deserialize<SaveData>(KiMigration.Migrate(text), Json); // journeys from before Qi → Ki
            if (d is not { Game: "spiritofmurin" } || d.Spot is not { Length: 2 } || d.Format is < 1 or > SaveData.CurrentFormat) return null;
            // Campos novos ausentes mantêm os valores padrão. Um null explícito ou um par
            // incompleto pode quebrar a restauração depois que a cópia anterior já foi ignorada.
            if (!float.IsFinite(d.Spot[0]) || !float.IsFinite(d.Spot[1]) ||
                d.Collected == null || d.Dead == null || d.PartsTaken == null || d.Trails == null ||
                d.Inventory == null || d.ValeInventory == null || d.Crafted == null || d.Clues == null ||
                d.Explored == null || d.Markers == null) return null;
            foreach (var at in d.Dead.Values)
                if (at is not { Length: 2 } || !float.IsFinite(at[0]) || !float.IsFinite(at[1])) return null;
            if (d.Inventory.Exists(static item => item?.Id == null) ||
                d.ValeInventory.Exists(static item => item?.Id == null) ||
                d.Units?.Exists(static unit => unit?.Id == null) == true ||
                d.Explored.Exists(static point => point == null) ||
                d.Markers.Exists(static point => point == null)) return null;
            if (d.Format == 1) { d.Region = "planicie"; d.Phase = "planicie"; d.Format = SaveData.CurrentFormat; } // migration: the journey stays in the Planície
            if (d.Format == 2) d.Format = SaveData.CurrentFormat; // T18b: no units yet; the Planície makes each piece full (PlainsGame.RestoreUnits)
            return d;
        }
        catch (JsonException) { return null; }
    }

    /// <summary>The previous copy of the journey at <paramref name="path"/>.</summary>
    public static string BackupPath(string path) => path + BackupSuffix;

    /// <summary>Writes the journey safely (see the class). Returns false when the journey on disk does not hold it.</summary>
    public static bool Write(string path, SaveData d) => Save(path, d).Ok;

    /// <summary>Atelier 06: writes the journey safely and says how it ended (the message is short, for a toast).</summary>
    public static SaveResult Save(string path, SaveData d)
    {
        long order = System.Threading.Interlocked.Increment(ref _order); // the request's place in line, taken when it is made
        d.SavedAt = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss");
        string text;
        try { text = ToJson(d); }
        catch (Exception e) when (e is NotSupportedException or InvalidOperationException) { return Fail(SaveOutcome.WriteFailed); }
        string main = Disk(path);
        lock (Gate)
        {
            if (Written.TryGetValue(main, out long last) && last > order) return new SaveResult(SaveOutcome.Superseded, "");
            string dir = System.IO.Path.GetDirectoryName(main) ?? ".";
            string tmp = System.IO.Path.Combine(dir, $"{System.IO.Path.GetFileName(main)}{TempMark}{Environment.ProcessId}-{order}-{Guid.NewGuid():N}");
            try
            {
                System.IO.Directory.CreateDirectory(dir);
                RemoveTemps(main, StaleTemp);
                // 1. the candidate, alone in its own file, flushed and closed
                using (var f = new System.IO.FileStream(tmp, System.IO.FileMode.CreateNew, System.IO.FileAccess.Write, System.IO.FileShare.None))
                {
                    f.Write(Utf8.GetBytes(text));
                    f.Flush(flushToDisk: true);
                }
            }
            catch (System.IO.IOException e) when (DiskFull(e)) { Delete(tmp); return Fail(SaveOutcome.NoSpace); }
            catch (Exception e) when (e is System.IO.IOException or UnauthorizedAccessException) { Delete(tmp); return Fail(SaveOutcome.WriteFailed); }
            // 2. read back and loaded by the game's own loader
            string back;
            try { back = System.IO.File.ReadAllText(tmp, Utf8); }
            catch (Exception e) when (e is System.IO.IOException or UnauthorizedAccessException) { Delete(tmp); return Fail(SaveOutcome.VerifyFailed); }
            if (back != text || FromJson(back) == null) { Delete(tmp); return Fail(SaveOutcome.VerifyFailed); }
            // 3. in place of the main file (the valid one becomes the previous copy; a damaged or missing one is just replaced)
            bool keepOld = System.IO.File.Exists(main) && Valid(main);
            for (int attempt = 1; ; attempt++)
            {
                try
                {
                    if (keepOld) System.IO.File.Replace(tmp, main, main + BackupSuffix, ignoreMetadataErrors: true);
                    else System.IO.File.Move(tmp, main, overwrite: true);
                    break;
                }
                catch (System.IO.IOException e) when (DiskFull(e)) { Delete(tmp); return Fail(SaveOutcome.NoSpace); }
                catch (Exception e) when (e is System.IO.IOException or UnauthorizedAccessException)
                {
                    if (attempt >= ReplaceTries) { Delete(tmp); return Fail(SaveOutcome.ReplaceFailed); }
                    System.Threading.Thread.Sleep(60 * attempt);
                }
            }
            Written[main] = order;
            return new SaveResult(SaveOutcome.Ok, "");
        }
    }

    /// <summary>Reads the main journey file only: status and data (null unless Ok). Continuar uses <see cref="Load"/>.</summary>
    public static (SaveStatus Status, SaveData? Data) Read(string path)
    {
        if (!Godot.FileAccess.FileExists(path)) return (SaveStatus.None, null);
        var d = FromJson(Godot.FileAccess.GetFileAsString(path));
        return d == null ? (SaveStatus.Damaged, null) : (SaveStatus.Ok, d);
    }

    /// <summary>
    /// Atelier 06: what Continuar resumes — the main file when it is valid; otherwise the previous copy when it is valid
    /// (with a short message); otherwise nothing, saying whether a file exists that could not be read. Nothing is
    /// changed on disk: the previous copy stays recoverable until a later write succeeds.
    /// </summary>
    public static LoadResult Load(string path)
    {
        var (status, data) = Read(path);
        if (status == SaveStatus.Ok) return new LoadResult(SaveStatus.Ok, data, false, status, "");
        var (bStatus, bData) = Read(BackupPath(path));
        if (bStatus == SaveStatus.Ok)
            return new LoadResult(SaveStatus.Ok, bData, true, status, status == SaveStatus.Damaged
                ? "A jornada salva estava danificada. Continuar retoma a cópia anterior."
                : "A jornada salva não foi encontrada. Continuar retoma a cópia anterior.");
        if (status == SaveStatus.Damaged || bStatus == SaveStatus.Damaged)
            return new LoadResult(SaveStatus.Damaged, null, false, status, "A jornada salva e a cópia anterior não puderam ser lidas. Começar outra jornada é escolha sua.");
        return new LoadResult(SaveStatus.None, null, false, SaveStatus.None, "");
    }

    /// <summary>Deletes the journey: the main file, its previous copy and its temporaries (new game confirmed; the
    /// laboratory's own file). Only the files of <paramref name="path"/> are touched.</summary>
    public static void Erase(string path)
    {
        string main = Disk(path);
        lock (Gate)
        {
            Delete(main);
            Delete(main + BackupSuffix);
            RemoveTemps(main, TimeSpan.Zero);
        }
    }

    // ---- the disk ----

    // a Godot path (user://, res://) as a path of the operating system; others as they are
    private static string Disk(string path) => path.Contains("://") ? Godot.ProjectSettings.GlobalizePath(path) : path;

    private static bool Valid(string file)
    {
        try { return FromJson(System.IO.File.ReadAllText(file, Utf8)) != null; }
        catch (Exception e) when (e is System.IO.IOException or UnauthorizedAccessException) { return false; }
    }

    private static void Delete(string file)
    {
        try { if (System.IO.File.Exists(file)) System.IO.File.Delete(file); }
        catch (Exception e) when (e is System.IO.IOException or UnauthorizedAccessException) { /* left for the next write's clean-up */ }
    }

    // the temporaries of this journey only, older than the age given
    private static void RemoveTemps(string main, TimeSpan olderThan)
    {
        string dir = System.IO.Path.GetDirectoryName(main) ?? ".";
        if (!System.IO.Directory.Exists(dir)) return;
        try
        {
            foreach (var t in System.IO.Directory.EnumerateFiles(dir, System.IO.Path.GetFileName(main) + TempMark + "*"))
                if (DateTime.UtcNow - System.IO.File.GetLastWriteTimeUtc(t) >= olderThan) Delete(t);
        }
        catch (Exception e) when (e is System.IO.IOException or UnauthorizedAccessException) { }
    }

    // Windows: ERROR_HANDLE_DISK_FULL (39), ERROR_DISK_FULL (112); Linux: ENOSPC (28)
    private static bool DiskFull(System.IO.IOException e)
    {
        int code = e.HResult & 0xFFFF;
        return code is 39 or 112 || (!OperatingSystem.IsWindows() && code == 28);
    }

    private static SaveResult Fail(SaveOutcome o) => new(o, o switch
    {
        SaveOutcome.NoSpace => "sem espaço no disco",
        SaveOutcome.WriteFailed => "não foi possível escrever o arquivo",
        SaveOutcome.VerifyFailed => "o arquivo gravado não conferiu",
        SaveOutcome.ReplaceFailed => "não foi possível substituir a jornada anterior",
        _ => "",
    });
}
