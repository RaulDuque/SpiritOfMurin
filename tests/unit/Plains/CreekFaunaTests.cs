using System.Linq;
using Godot;
using SpiritOfMurin.Combat;
using SpiritOfMurin.Creatures;

namespace SpiritOfMurin.Tests.Unit.Plains;

/// <summary>T08b: the creek's fauna — the viper's tell, strike and way back; the turtle's shell; the venom's drain, cap and cure; the rare draws.</summary>
public static class CreekFaunaTests
{
    private const float Dt = 1f / 60;

    // equal to the data at the time of writing (no file I/O)
    private static ViperSettings V() => new()
    {
        DayFrom = 7, DayTo = 18, NoonFrom = 11, NoonTo = 14, NoonAlertMult = 1.3f, AlertStill = 18, AlertSneak = 30, AlertWalk = 64, AlertLoud = 84,
        StirSeconds = 0.35f, WarnSeconds = 0.6f, TrackFraction = 0.7f, StrikeTrigger = 36, StrikeSeconds = 0.2f, StrikeLunge = 10, BiteRadius = 7,
        ReturnSpeed = 22, RecoverSeconds = 1.4f, RestSeconds = 0.8f, CalmSeconds = 1.6f, Health = 2, RareChance = 0.05f,
        Venom = new VenomSettings { SecondsPerBite = 8, MaxSeconds = 20, HealthPerSecond = 0.12f, KiPerSecond = 0.6f, HealthFloor = 1 },
        Curve = new ViperCurveData { Alcance = 16 },
    };

    private static TurtleSettings T() => new() { DayFrom = 6, DayTo = 19, ThreatStill = 12, ThreatSneak = 18, ThreatWalk = 56, ThreatLoud = 80, ReactSeconds = 0.3f, WithdrawSeconds = 2.5f, PeekSeconds = 1.2f, FrontHalfAngle = 70, FrontReduction = 0.9f, Health = 3, RareChance = 0.05f };

    /// <summary>Basking → the grass stirs at the walking distance → the S for the tell's time → the strike bites a player on the line → back to the stone; no new strike until home and rested.</summary>
    [UnitTest]
    public static void Viper_TellStrikeAndWayBack()
    {
        // Arrange
        var b = new ViperBrain(V(), Vector2.Zero);
        Vector2 player = new(-70, 0);
        // Act / Assert
        b.Update(Dt, player, Disturbance.Walk, 9, true);
        Assert.Equal(ViperState.Basking, b.State, "at 70 px walking it keeps basking");
        player = new(-24, 0);
        b.Update(Dt, player, Disturbance.Walk, 9, true);
        Assert.Equal(ViperState.Stir, b.State, "at 24 px the grass stirs");
        float t = 0; while (b.State == ViperState.Stir) { b.Update(Dt, player, Disturbance.Still, 9, true); t += Dt; }
        Assert.True(Mathf.Abs(t - 0.35f) < 2 * Dt && b.State == ViperState.Coiled, $"the stir lasts 0.35 s, then the S ({t:0.000})");
        t = 0; bool bit = false;
        while (b.State == ViperState.Coiled) { bit |= b.Update(Dt, player, Disturbance.Still, 9, true).Bit; t += Dt; }
        Assert.True(Mathf.Abs(t - 0.6f) < 2 * Dt && b.State == ViperState.Strike, $"the tell lasts 0.6 s, then the strike ({t:0.000})");
        while (b.State == ViperState.Strike) bit |= b.Update(Dt, player, Disturbance.Still, 9, true).Bit;
        Assert.True(bit, "the strike bites the player standing on its line");
        Assert.Equal(ViperState.Return, b.State, "then it slithers back");
        t = 0; while (b.State == ViperState.Return) { b.Update(Dt, player, Disturbance.Still, 9, true); t += Dt; }
        Assert.True(t >= 1.4f - Dt, $"the way back lasts at least 1.4 s ({t:0.00})");
        b.Update(Dt, player, Disturbance.Walk, 9, true);
        Assert.Equal(ViperState.Basking, b.State, "home, it rests before another alarm");
        Assert.Equal(1, b.Strikes, "one strike only");
    }

    /// <summary>Stepping out of the line after it is fixed: the strike misses; the line follows the player before that.</summary>
    [UnitTest]
    public static void Viper_StepOutOfTheLine()
    {
        // Arrange
        var b = new ViperBrain(V(), Vector2.Zero);
        Vector2 player = new(-22, 0);
        b.Update(Dt, player, Disturbance.Walk, 9, true);
        while (b.State != ViperState.Coiled) b.Update(Dt, player, Disturbance.Still, 9, true);
        while (!b.LineLocked) b.Update(Dt, player, Disturbance.Still, 9, true);
        // Act: a side step of 16 px once the line is fixed
        player = new(-22, -16);
        bool bit = false;
        while (b.State is ViperState.Coiled or ViperState.Strike) bit |= b.Update(Dt, player, Disturbance.Walk, 9, true).Bit;
        // Assert
        Assert.True(!bit && b.Strikes == 1, "out of the line, the strike misses");
        Assert.True(ViperBrain.DistanceToSegment(new Vector2(0, 5), new Vector2(-10, 0), new Vector2(10, 0)) == 5, "distance to the line");
    }

    /// <summary>Night: under the stone (no alarm, no hit); midday: it feels you farther; hits kill it in its health.</summary>
    [UnitTest]
    public static void Viper_NightNoonAndHits()
    {
        // Arrange
        var night = new ViperBrain(V(), Vector2.Zero); var noon = new ViperBrain(V(), Vector2.Zero); var hit = new ViperBrain(V(), Vector2.Zero);
        // Act
        night.Update(Dt, new Vector2(-5, 0), Disturbance.Walk, 22, true);
        noon.Update(Dt, new Vector2(-75, 0), Disturbance.Walk, 12, true);
        var r1 = hit.TakeHit(1); var r2 = hit.TakeHit(1);
        // Assert
        Assert.True(night.State == ViperState.Hidden && night.TakeHit(5) == HitResult.None, "at night it hides and cannot be hit");
        Assert.Equal(ViperState.Stir, noon.State, "at midday it feels you at 75 px (64 × 1.3)");
        Assert.True(r1 == HitResult.Damaged && r2 == HitResult.Killed, "two hits of 1 kill it");
    }

    /// <summary>The turtle withdraws after its reaction time; the closed shell holds 90% from the front, nothing from the side; it peeks after the quiet wait (open); a threat closes it again.</summary>
    [UnitTest]
    public static void Turtle_ShellFollowsItsState()
    {
        // Arrange
        var b = new TurtleBrain(T(), Vector2.Zero, 3);
        Vector2 near = new(40, 0), far = new(200, 0);
        // Act / Assert
        b.Update(Dt, near, Disturbance.Walk, 9);
        Assert.Equal(TurtleState.Walk, b.State, "it takes a moment to react");
        float t = Dt; while (b.State == TurtleState.Walk && t < 1) { b.Update(Dt, near, Disturbance.Walk, 9); t += Dt; }
        Assert.True(b.State == TurtleState.Withdrawn && Mathf.Abs(t - 0.3f) < 3 * Dt, $"withdrawn after 0.3 s ({t:0.00})");
        Vector2 front = b.Position + b.Facing * 10, side = b.Position + new Vector2(-b.Facing.Y, b.Facing.X) * 10;
        Assert.True(Mathf.Abs(b.DamageFrom(2, front) - 0.2f) < 0.001f, "closed, from the front: 90% held back");
        Assert.True(b.DamageFrom(2, side) == 2, "closed, from the side: nothing held back");
        Assert.Equal(HitResult.Deflected, b.TakeHit(1, front), "a hit on the closed front glances off");
        t = 0; while (b.State == TurtleState.Withdrawn && t < 5) { b.Update(Dt, far, Disturbance.Still, 9); t += Dt; }
        Assert.True(b.State == TurtleState.Peek && Mathf.Abs(t - 2.5f) < 2 * Dt, $"it peeks after 2.5 s of quiet ({t:0.00})");
        Assert.True(!b.ShellClosed && b.DamageFrom(2, b.Position + b.Facing * 10) == 2, "peeking, the shell is open: the whole damage");
        for (int i = 0; i < 20; i++) b.Update(Dt, b.Position + b.Facing * 15, Disturbance.Walk, 9);
        Assert.Equal(TurtleState.Withdrawn, b.State, "a threat while it peeks closes it again");
        var night = new TurtleBrain(T(), Vector2.Zero, 1);
        night.Update(Dt, far, Disturbance.Still, 23);
        Assert.Equal(TurtleState.Hidden, night.State, "at night it is in the creek");
    }

    /// <summary>The venom: each bite adds 8 s up to the cap of 20; it drains Vida (never under the floor) and Ki; the cure clears it.</summary>
    [UnitTest]
    public static void Venom_RenewCapDrainCure()
    {
        // Arrange
        var p = new Poison(V().Venom);
        // Act / Assert
        Assert.True(p.Bite() == 8 && p.Bite() == 16 && p.Bite() == 20 && p.Bite() == 20, "8, 16, then the cap of 20");
        var (hp, ki) = p.Tick(1, 5);
        Assert.True(Mathf.Abs(hp - 0.12f) < 0.0001f && Mathf.Abs(ki - 0.6f) < 0.0001f, "one second: 0.12 Vida and 0.6 Ki");
        var (floor, _) = p.Tick(1, 1.05f);
        Assert.True(Mathf.Abs(floor - 0.05f) < 0.0001f, "it stops at the floor of 1 Vida");
        Assert.True(p.Cure() && !p.Active && !p.Cure(), "the cure clears it (once)");
        Assert.True(p.Tick(1, 5) == (0, 0), "clean: nothing drained");
    }

    /// <summary>The rare draws are by individual, fixed, and near their chance over many places.</summary>
    [UnitTest]
    public static void Rare_ByIndividual()
    {
        // Arrange
        var ids = Enumerable.Range(-60, 121).SelectMany(x => Enumerable.Range(-60, 121).Select(y => $"{x},{y}")).ToList();
        // Act
        float jade = ids.Count(id => ViperBrain.IsRare(V(), 20261126, "viper@" + id)) / (float)ids.Count;
        float moss = ids.Count(id => TurtleBrain.IsRare(T(), 777, "turtle@" + id)) / (float)ids.Count;
        // Assert
        Assert.True(Mathf.Abs(jade - 0.05f) < 0.01f && Mathf.Abs(moss - 0.05f) < 0.01f, $"about 5% each ({jade:P1}, {moss:P1})");
        Assert.True(ids.All(id => ViperBrain.IsRare(V(), 20261126, "viper@" + id) == ViperBrain.IsRare(V(), 20261126, "viper@" + id)), "fixed: the same place always gives the same answer");
    }
}
