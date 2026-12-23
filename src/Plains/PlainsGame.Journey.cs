using System.Collections.Generic;
using System.Linq;
using Godot;
using SpiritOfMurin.Elements;
using SpiritOfMurin.Characters;
using SpiritOfMurin.Caves;
using SpiritOfMurin.Creatures;
using SpiritOfMurin.Items;
using SpiritOfMurin.Progression;
using SpiritOfMurin.Save;
using SpiritOfMurin.Audio;
using SpiritOfMurin.Combat;
using SpiritOfMurin.Vale;
using SpiritOfMurin.Game;

namespace SpiritOfMurin.Plains;

public partial class PlainsGame
{
    /// <summary>The journey's money (Moedas), saved with it.</summary>
    public Wallet Wallet { get; } = new();

    /// <summary>Receives coins (the base for merchants later); shows "+N moedas".</summary>
    public int ReceiveCoins(int amount, string why = "")
    {
        int total = Wallet.Receive(amount);
        if (amount > 0) { Feed?.Add("coins", "moedas", amount); Hud.Log($"+{amount} moedas{(why.Length > 0 ? " (" + why + ")" : "")}   (tem {total})"); }
        return total;
    }

    /// <summary>Spends coins; refuses (and says so) when the balance is short. Returns true when paid.</summary>
    public bool SpendCoins(int amount, string what = "")
    {
        if (Wallet.Spend(amount, out string why)) { Hud.Toast($"−{amount} moedas{(what.Length > 0 ? " (" + what + ")" : "")}   (tem {Wallet.Coins})"); return true; }
        Hud.Toast(why); return false;
    }

    private bool Meditate(MeditationMat m)
    {
        if (InspectingWater)
        {
            Hud.Toast("Hidrografia · sessão sem gravação. Home retorna à margem.");
            return false;
        }
        var near = GetTree().Cached("creatures").OfType<IHittable>().FirstOrDefault(b => b is IGuarded { Guarding: true } && b.GlobalPosition.DistanceTo(Player.GlobalPosition) < 200);
        if (near != null) { Hud.Toast(near is Deer ? "Não dá para meditar com um cervo investindo." : "Não dá para meditar com um javali investindo."); return false; }
        Spot = m.GlobalPosition + new Vector2(0, 12);
        TryBreakthrough(); // T13: with the stone read and the understandings, the body breaks through (once), before the save
        Ki = Stats.MaxKi;
        Player.RestoreVigor(Player.MaxVigor);
        m.Shine = 1.6f;
        var w = SaveGame.Save(SavePath, Snapshot()); // Atelier 06: "gravada" only after the file was confirmed and in place
        bool ok = w.Ok;
        if (ok) { Hud.Toast("Meditação gravada. Ki e vigor cheios."); Hud.Toast("Se cair, volta a esta esteira. Se fechar o jogo, Continuar volta aqui."); }
        else Hud.Toast($"A meditação não foi gravada: {w.Message}. A jornada anterior continua salva.");
        return ok;
    }

    /// <summary>The journey as it would be written now.</summary>
    public SaveData Snapshot()
    {
        var (collected, dead, parts, trails) = World.State.Snapshot();
        var skills = Skills.Snapshot();
        var save = new SaveData
        {
            Seed = SeedInUse, Spot = new[] { Spot.X, Spot.Y }, Hour = Sky.Hour,
            Collected = collected, Dead = dead.ToDictionary(kv => kv.Key, kv => new[] { kv.Value.X, kv.Value.Y }), PartsTaken = parts, Trails = trails,
            Inventory = Inventory.Entries.Select(e => new SavedItem { Id = e.Id, Count = e.Count }).ToList(),
            Equipped = Player.Equipped switch { Player.Weapon.Knife => "knife", Player.Weapon.Sword => "sword", Player.Weapon.Axe => "axe", Player.Weapon.Pickaxe => "pickaxe", Player.Weapon.Shovel => "shovel", _ => "none" },
            EquippedItem = EquippedItem, Worked = World.State.WorkSnapshot(),
            Grove = Gen.GroveAnchor is { } grove ? new[] { grove.X, grove.Y } : null, // T08e
            WolfDen = Gen.DenAnchor is { } den ? new[] { den.X, den.Y } : null, // T08f
            Health = Player.Health, Vigor = Player.Vigor, Ki = Ki,
            Level = Stats.Level, Xp = Stats.Xp, Points = Stats.Points, TotalXp = Stats.TotalXp, Attributes = Stats.Attributes,
            Practice = skills.Practice.ToDictionary(kv => kv.Key, kv => (int)kv.Value), PracticeKeys = skills.Keys,
            SkillPractice = skills.Practice, SkillVariety = skills.Variety, SkillLast = skills.Last, Crafted = _crafted.ToList(),
            Region = "planicie", Phase = "planicie", Book = Book, LossApplied = LossApplied, TechniquesReturned = TechniquesReturned,
            Explored = Explored.Select(c => new[] { c.X, c.Y }).ToList(), SeenAnimals = SeenAnimals.OrderBy(a => a).ToList(), Markers = _plainsMapMarkers.Select(m => new[] { m.X, m.Y }).ToList(), Clues = Clues.ToList(), Coins = Wallet.Coins,
        };
        SnapshotEquipment(save); // T18
        SnapshotUnits(save); // T18b
        SnapshotCreek(save); // T08b: the venom left
        SnapshotBleed(save); // 2026-12-02: the bleeding left
        SnapshotRealm(save); // T13: the realm, the stone read, the understandings, the breakthroughs
        SnapshotPockets(save); // T06b
        SnapshotLakes(save); // T09: where the lakes may not go
        SnapshotWeather(save); // T09: the weather clock and the puddles
        SnapshotDucks(save); // T08h: the flocks away from their lake
        SnapshotCaves(save); // T11: the blocks a cave may not use, the Gruta do Eco's tile
        SnapshotDigs(save); // T10: the holes, the signs' blocked tiles, the Pá Velha, the places below
        SnapshotCamp(save); // T19: the fires built, with their fuel and shelter
        SnapshotFood(save); // T19: the tea's Ki and the infusion's protection
        SnapshotMastery(save); // atelier 04: the practice, the crossings' places and banks
        SnapshotVillage(save); // T15: the village's place, the stall's stock, the orders, the dawns
        if (World.State.CreekTrail.Count > 0)
            save.CreekTrail = World.State.CreekTrail.Select(tile => new[] { tile.X, tile.Y }).ToList();
        else if (_suspendedTrail != null) save.CreekTrail = _suspendedTrail;
        save.JucaShift = _suspendedTrail != null ? _saved?.JucaShift : SnapshotShift();
        return save;
    }

}
