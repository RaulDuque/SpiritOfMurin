using System.Linq;
using SpiritOfMurin.Creatures;

namespace SpiritOfMurin.Tests.Unit.Plains;

/// <summary>T08a: the pheasant flock — the sentinel's signal, the run, the flight, the hearing by how you move, the day, the flock's size and the rare bird's draw.</summary>
public static class PheasantTests
{
    // equal to the data at the time of writing (no file I/O)
    private static PheasantSettings S() => new() { FlockMin = 3, FlockMax = 5, AlertStill = 22, AlertSneak = 38, AlertWalk = 92, AlertLoud = 130, SignalSeconds = 0.7f, RunSeconds = 0.45f, FlightSeconds = 2.4f, TakeoffSeconds = 0.35f, FlightHeight = 40, RareChance = 0.25f, DayFrom = 6, DayTo = 19 };

    /// <summary>Feeding → alert at the walking distance → run after the signal → flight after the run → gone after the flight.</summary>
    [UnitTest]
    public static void Flock_SignalRunFlightGone()
    {
        // Arrange
        var b = new PheasantFlockBrain(S());
        const float dt = 1f / 60;
        // Act / Assert
        b.Tick(dt, 120, Disturbance.Walk, true);
        Assert.Equal(FlockPhase.Feeding, b.Phase, "at 120 px walking it keeps feeding");
        b.Tick(dt, 90, Disturbance.Walk, true);
        Assert.Equal(FlockPhase.Alert, b.Phase, "at 90 px walking the sentinel notices");
        float t = 0;
        while (b.Phase == FlockPhase.Alert) { b.Tick(dt, 90, Disturbance.Walk, true); t += dt; }
        Assert.True(System.Math.Abs(t - 0.7f) < 2 * dt, $"the signal lasts 0.7 s ({t:0.000})");
        Assert.Equal(FlockPhase.Run, b.Phase, "then the run");
        t = 0; while (b.Phase == FlockPhase.Run) { b.Tick(dt, 90, Disturbance.Walk, true); t += dt; }
        Assert.True(System.Math.Abs(t - 0.45f) < 2 * dt, $"the run lasts 0.45 s ({t:0.000})");
        Assert.Equal(FlockPhase.Flight, b.Phase, "then the flight");
        Assert.True(b.HeightAt(0) == 0 && System.Math.Abs(b.HeightAt(0.35f) - 40) < 0.01f, "it rises to 40 px over the take-off");
        t = 0; while (b.Phase == FlockPhase.Flight) { b.Tick(dt, 90, Disturbance.Walk, true); t += dt; }
        Assert.Equal(FlockPhase.Search, b.Phase, "flight time opens the landing search");
    }

    /// <summary>How you move sets how close you get: sneaking 38 px, still 22, fighting 130; at night nothing notices; a hit skips the signal.</summary>
    [UnitTest]
    public static void Flock_HearingNightAndStartle()
    {
        // Arrange
        var sneak = new PheasantFlockBrain(S()); var still = new PheasantFlockBrain(S()); var loud = new PheasantFlockBrain(S()); var night = new PheasantFlockBrain(S()); var hit = new PheasantFlockBrain(S());
        // Act
        sneak.Tick(0.016f, 40, Disturbance.Sneak, true); still.Tick(0.016f, 25, Disturbance.Still, true); loud.Tick(0.016f, 125, Disturbance.Loud, true);
        night.Tick(0.016f, 5, Disturbance.Walk, false); hit.Startle();
        // Assert
        Assert.Equal(FlockPhase.Feeding, sneak.Phase, "sneaking at 40 px: unnoticed");
        Assert.Equal(FlockPhase.Feeding, still.Phase, "still at 25 px: unnoticed");
        Assert.Equal(FlockPhase.Alert, loud.Phase, "fighting at 125 px: noticed");
        Assert.Equal(FlockPhase.Feeding, night.Phase, "at night the flock is in the trees");
        Assert.Equal(FlockPhase.Run, hit.Phase, "a hit: straight to the run");
        Assert.True(PheasantFlockBrain.IsDay(S(), 9) && !PheasantFlockBrain.IsDay(S(), 22) && !PheasantFlockBrain.IsDay(S(), 3), "on the ground from 6 to 19 h");
    }

    /// <summary>The flock's size stays in 3–5 and is fixed by seed and place; the rare draw is by flock, fixed, and near its chance over many flocks.</summary>
    [UnitTest]
    public static void Flock_SizeAndRareDraw()
    {
        // Arrange
        var s = S();
        var ids = Enumerable.Range(-60, 121).SelectMany(x => Enumerable.Range(-60, 121).Select(y => $"pheasantflock@{x},{y}")).ToList();
        // Act
        var sizes = ids.Select(id => PheasantFlockBrain.Size(s, 20261126, id)).ToList();
        int rare = ids.Count(id => PheasantFlockBrain.RareIndex(s, 20261126, id) >= 0);
        int rare777 = ids.Count(id => PheasantFlockBrain.RareIndex(s, 777, id) >= 0);
        float rate = rare / (float)ids.Count, rate777 = rare777 / (float)ids.Count;
        // Assert
        Assert.True(sizes.All(n => n >= 3 && n <= 5) && sizes.Distinct().Count() == 3, "sizes 3, 4 and 5, nothing else");
        Assert.True(ids.Take(50).All(id => PheasantFlockBrain.RareIndex(s, 20261126, id) == PheasantFlockBrain.RareIndex(s, 20261126, id)), "the same flock always gives the same answer");
        Assert.True(System.Math.Abs(rate - 0.25f) < 0.02f, $"seed 20261126: {rate:0.000} of {ids.Count} flocks are rare (chance 0.25)");
        Assert.True(System.Math.Abs(rate777 - 0.25f) < 0.02f, $"seed 777: {rate777:0.000} of {ids.Count} flocks are rare (chance 0.25)");
        Assert.True(ids.Where(id => PheasantFlockBrain.RareIndex(s, 777, id) >= 0).All(id => PheasantFlockBrain.RareIndex(s, 777, id) < PheasantFlockBrain.Size(s, 777, id)), "the rare bird is one of the flock");
    }
}
