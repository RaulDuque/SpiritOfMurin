using System.Linq;
using Godot;
using SpiritOfMurin.Creatures;

namespace SpiritOfMurin.Tests.Unit.Plains;

/// <summary>T08c: the Gafanhoto-Lâmina's fold, fixed spot, jump, landing hit and miss, the way back; the Louva-a-Deus Jade's two strikes, pause, opening and parry; the rare draw.</summary>
public static class InsectFaunaTests
{
    private const float Dt = 1f / 60;

    // equal to the data at the time of writing (no file I/O)
    private static GrasshopperSettings G() => new()
    {
        HotFrom = 9, HotTo = 17, AlertStill = 20, AlertSneak = 36, AlertWalk = 72, AlertLoud = 92, ColdAlertMult = 0.45f, FoldSeconds = 0.55f, TrackFraction = 0.7f,
        JumpMax = 110, JumpSeconds = 0.55f, JumpHeight = 16, Overshoot = 10, HitRadius = 12, Damage = 1, SettleSeconds = 0.6f, StaggerSeconds = 1.3f,
        TerritoryRadius = 120, HopDistance = 22, HopSeconds = 0.3f, Health = 2, BodyRadius = 7, RareChance = 0.05f,
        Mantis = new MantisSettings
        {
            AlertStill = 18, AlertSneak = 30, AlertWalk = 60, AlertLoud = 76, Trigger = 26, WindupSeconds = 0.45f, Strike1Out = 0.1f, Strike1Active = 0.1f, Strike1Reach = 22,
            PauseSeconds = 0.6f, Strike2Out = 0.12f, Strike2Active = 0.12f, Strike2Reach = 30, OpenSeconds = 1.2f, ContactRadius = 8, Damage = 1, ParryPush = 8,
            ParryOpenBonus = 0.6f, StalkSpeed = 12, WalkSpeed = 18, TerritoryRadius = 90, Health = 4, BodyRadius = 9,
        },
    };

    /// <summary>At rest → folds at the walking distance → the head follows, then the spot is fixed → jumps → lands on a player who stayed: one hit.</summary>
    [UnitTest]
    public static void Grasshopper_FoldFixJumpAndHit()
    {
        // Arrange
        var b = new GrasshopperBrain(G(), Vector2.Zero);
        Vector2 player = new(90, 0);
        // Act / Assert
        b.Update(Dt, player, Disturbance.Walk, 12, true);
        Assert.Equal(GrasshopperState.Rest, b.State, "at 90 px walking it stays in its tuft");
        player = new(60, 0);
        b.Update(Dt, player, Disturbance.Walk, 12, true);
        Assert.Equal(GrasshopperState.Fold, b.State, "at 60 px it folds its legs");
        float t = 0;
        while (!b.SpotFixed) { b.Update(Dt, player, Disturbance.Still, 12, true); t += Dt; }
        Assert.True(Mathf.Abs(t - 0.55f * 0.7f) < 2 * Dt, $"the spot is fixed after 70% of the fold ({t:0.000})");
        while (b.State == GrasshopperState.Fold) { b.Update(Dt, player, Disturbance.Still, 12, true); t += Dt; }
        Assert.True(Mathf.Abs(t - 0.55f) < 2 * Dt && b.State == GrasshopperState.Jump, $"the fold lasts 0.55 s, then the jump ({t:0.000})");
        float top = 0; int hits = 0;
        while (b.State == GrasshopperState.Jump) { var s = b.Update(Dt, player, Disturbance.Still, 12, true); top = Mathf.Max(top, s.Height); if (s.Hit) hits++; }
        Assert.True(Mathf.Abs(top - 16) < 0.6f, $"it rises to 16 px over its shadow ({top:0.0})");
        Assert.Equal(1, hits, "the landing hits the player who stayed, once");
        Assert.Equal(GrasshopperState.Settle, b.State, "then it settles");
        Assert.True(b.LandAt.DistanceTo(new Vector2(70, 0)) < 0.01f, $"it lands 10 px past the spot ({b.LandAt})");
    }

    /// <summary>Stepping out of the line after the spot is fixed: the landing misses and it lies tipped over (the opening) for its time.</summary>
    [UnitTest]
    public static void Grasshopper_MissAfterTheSpotIsFixed()
    {
        // Arrange
        var b = new GrasshopperBrain(G(), Vector2.Zero);
        Vector2 player = new(50, 0);
        b.Update(Dt, player, Disturbance.Walk, 12, true);
        while (!b.SpotFixed) b.Update(Dt, player, Disturbance.Still, 12, true);
        Vector2 fixedAt = b.Target;
        // Act: a side step of 30 px
        player = new(50, 30);
        bool hit = false;
        while (b.State is GrasshopperState.Fold or GrasshopperState.Jump) hit |= b.Update(Dt, player, Disturbance.Walk, 12, true).Hit;
        // Assert
        Assert.True(!hit && b.Misses == 1, "out of the line, the landing misses");
        Assert.True(b.Target == fixedAt, "the spot did not follow the player once fixed");
        Assert.True(b.Vulnerable && b.State == GrasshopperState.Stagger, "it lies tipped over: the opening");
        float t = 0; while (b.State == GrasshopperState.Stagger) { b.Update(Dt, player, Disturbance.Still, 12, true); t += Dt; }
        Assert.True(Mathf.Abs(t - 1.3f) < 2 * Dt, $"the opening lasts 1.3 s ({t:0.000})");
    }

    /// <summary>A diagonal approach and a side step on the diagonal: the spot is on the player's diagonal line, and leaving it makes the landing miss.</summary>
    [UnitTest]
    public static void Grasshopper_DiagonalLine()
    {
        // Arrange
        var b = new GrasshopperBrain(G(), Vector2.Zero);
        Vector2 player = new(40, 40);
        b.Update(Dt, player, Disturbance.Walk, 12, true);
        while (!b.SpotFixed) b.Update(Dt, player, Disturbance.Still, 12, true);
        // Act: step across the diagonal line (perpendicular), 24 px
        player += new Vector2(1, -1).Normalized() * 24;
        bool hit = false;
        while (b.State is GrasshopperState.Fold or GrasshopperState.Jump) hit |= b.Update(Dt, player, Disturbance.Walk, 12, true).Hit;
        // Assert
        Assert.True(Mathf.Abs(b.LandAt.Angle() - Mathf.Pi / 4) < 0.01f, "it jumped along the diagonal");
        Assert.True(!hit, "out of the diagonal line, the landing misses");
    }

    /// <summary>The spot never leaves its ground; when the player leaves, it hops back to the tuft; in the air it cannot be cut.</summary>
    [UnitTest]
    public static void Grasshopper_TerritoryAndWayBack()
    {
        // Arrange
        var s = G();
        var b = new GrasshopperBrain(s, Vector2.Zero);
        // Act / Assert: a far spot is clamped to the jump and to the ground
        Assert.True(GrasshopperBrain.Aim(s, Vector2.Zero, new Vector2(100, 0), new Vector2(400, 0)).DistanceTo(new Vector2(120, 0)) < 0.01f, "the spot stays inside its ground");
        Assert.True(GrasshopperBrain.Aim(s, Vector2.Zero, Vector2.Zero, new Vector2(0, 300)).Length() <= 110.01f, "and inside the jump");
        Vector2 player = new(60, 0);
        b.Update(Dt, player, Disturbance.Walk, 12, true);
        while (b.State != GrasshopperState.Jump) b.Update(Dt, player, Disturbance.Still, 12, true);
        bool airborneUncuttable = false;
        while (b.State == GrasshopperState.Jump) { b.Update(Dt, player, Disturbance.Still, 12, true); if (b.Height > 8) airborneUncuttable |= !b.CanBeHit; }
        Assert.True(airborneUncuttable, "high in the air it cannot be cut");
        player = new(600, 0); // far away: out of its ground
        float t = 0;
        while (b.State != GrasshopperState.Rest && t < 10) { b.Update(Dt, player, Disturbance.Walk, 12, true); t += Dt; }
        Assert.True(b.State == GrasshopperState.Rest && b.Position.DistanceTo(Vector2.Zero) < 0.5f, $"it hopped back to the tuft ({b.Position}, {t:0.0} s)");
    }

    /// <summary>Outside the hot hours it only reacts when stepped right next to.</summary>
    [UnitTest]
    public static void Grasshopper_ColdHours()
    {
        var b = new GrasshopperBrain(G(), Vector2.Zero);
        b.Update(Dt, new Vector2(50, 0), Disturbance.Walk, 20, true);
        Assert.Equal(GrasshopperState.Rest, b.State, "at 50 px at night it stays still (72 × 0.45 = 32 px)");
        b.Update(Dt, new Vector2(30, 0), Disturbance.Walk, 20, true);
        Assert.Equal(GrasshopperState.Fold, b.State, "at 30 px it reacts");
    }

    /// <summary>Guard → windup → 1st strike (contact once) → the pause → 2nd strike, longer (contact once) → the opening; each with its own time.</summary>
    [UnitTest]
    public static void Mantis_TwoStrikesPauseAndOpening()
    {
        // Arrange
        var b = new MantisBrain(G().Mantis, Vector2.Zero);
        Vector2 player = new(20, 0);
        // Act
        var seen = new System.Collections.Generic.List<(MantisState S, float T)>();
        int c1 = 0, c2 = 0; float t = 0; MantisState last = b.State;
        while (t < 4)
        {
            var s = b.Update(Dt, player, Disturbance.Walk, true); t += Dt;
            if (s.Contact == 1) c1++; if (s.Contact == 2) c2++;
            if (b.State != last) { seen.Add((b.State, t)); last = b.State; }
            if (b.State == MantisState.Guard && seen.Count > 1) break;
        }
        // Assert
        Assert.True(seen.Select(x => x.S).Take(6).SequenceEqual(new[] { MantisState.Windup, MantisState.Strike1, MantisState.Pause, MantisState.Strike2, MantisState.Open, MantisState.Guard }), "windup, 1st strike, pause, 2nd strike, opening, guard: " + string.Join(", ", seen.Select(x => x.S)));
        Assert.True(c1 == 1 && c2 == 1, $"each strike reaches the player once ({c1}, {c2})");
        float pause = seen[3].T - seen[2].T, open = seen[5].T - seen[4].T;
        Assert.True(Mathf.Abs(pause - 0.6f) < 2 * Dt, $"the pause lasts 0.6 s ({pause:0.000})");
        Assert.True(Mathf.Abs(open - 1.2f) < 2 * Dt, $"the opening lasts 1.2 s ({open:0.000})");
    }

    /// <summary>Each strike has its own reach: at 34 px the 1st (22 px + the 8 px line) misses and the 2nd (30 px) lands.</summary>
    [UnitTest]
    public static void Mantis_EachStrikeItsOwnReach()
    {
        var s = G().Mantis; s.Trigger = 40;
        var b = new MantisBrain(s, Vector2.Zero);
        int c1 = 0, c2 = 0;
        for (int i = 0; i < 240 && b.State != MantisState.Open; i++) { var st = b.Update(Dt, new Vector2(34, 0), Disturbance.Walk, true); if (st.Contact == 1) c1++; if (st.Contact == 2) c2++; }
        Assert.True(c1 == 0 && c2 == 1, $"at 34 px: the first (22 + 8) misses, the second lands ({c1}, {c2})");
    }

    /// <summary>A parried strike pushes it back half a step; a parried 2nd strike makes the opening longer.</summary>
    [UnitTest]
    public static void Mantis_Parry()
    {
        var s = G().Mantis;
        var b = new MantisBrain(s, Vector2.Zero);
        Vector2 player = new(20, 0);
        while (b.State != MantisState.Strike2) b.Update(Dt, player, Disturbance.Walk, true);
        int contact = 0;
        while (contact == 0) contact = b.Update(Dt, player, Disturbance.Walk, true).Contact;
        Vector2 before = b.Position;
        b.Parried(contact);
        Assert.True(Mathf.Abs(before.X - b.Position.X - 8) < 0.01f, $"parried: pushed back 8 px ({before} → {b.Position})");
        while (b.State != MantisState.Open) b.Update(Dt, player, Disturbance.Walk, true);
        Assert.True(Mathf.Abs(b.OpenFor - 1.8f) < 0.001f, $"the parried 2nd strike opens it 1.2 + 0.6 s ({b.OpenFor})");
    }

    /// <summary>The Louva-a-Deus Jade is drawn per individual (the tuft's id) and the seed: fixed, and about 5% over many tufts.</summary>
    [UnitTest]
    public static void Rare_PerIndividual()
    {
        var s = G();
        int n = 4000, rare = Enumerable.Range(0, n).Count(i => GrasshopperBrain.IsRare(s, 20261126, $"grasshopper@{i},{i * 7}"));
        Assert.True(rare > n * 0.035 && rare < n * 0.065, $"about 5% ({rare}/{n})");
        Assert.True(GrasshopperBrain.IsRare(s, 777, "grasshopper@3,4") == GrasshopperBrain.IsRare(s, 777, "grasshopper@3,4"), "the same individual draws the same");
    }
}
