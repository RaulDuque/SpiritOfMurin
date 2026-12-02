using System;
using Godot;
using SpiritOfMurin.Combat;

namespace SpiritOfMurin.Characters;

/// <summary>
/// T12 — the light leap (the Masmorra do Eco's fragment): a second step pressed while the first is still on (within
/// <c>window</c> seconds) leaves the ground. The body goes <c>distance</c> px in <c>time</c> seconds, up to <c>height</c> px
/// (its shadow stays on the floor). Off the ground the plates do not feel it and the shallow water does not slow it; blows,
/// blades and darts still reach it (no untouchable time). Unlike the side step (round a locked target), the long step
/// (a dash along the ground) and the water walk (Shift over deep water), it is the only way over the floor itself. It works
/// once the fragment is found (<see cref="CanLeap"/>); the first leap names the technique (the region records it).
/// Numbers: <c>combat_techniques.json → salto_leve</c>.
/// </summary>
public partial class Player
{
    /// <summary>True once the swordsman knows the leap (its fragment found, or the technique discovered).</summary>
    public bool CanLeap { get; set; }
    /// <summary>Raised when a leap lands (the region names the technique the first time).</summary>
    public event Action? Leapt;
    /// <summary>True while off the ground in a leap.</summary>
    public bool Leaping => _leapT >= 0;

    private float _leapT = -1, _lastStepAt = -10;
    private Vector2 _leapDir = Vector2.Down;

    private TechniqueParams? LeapParams => Tech?.Data.SaltoLeve.Full;

    private Vector2 LeapVelocity => LeapParams is { } p ? _leapDir * p.Distance / Mathf.Max(0.05f, p.Time) : Vector2.Zero;

    // the second step within the window: pay and leave the ground
    private bool TryLeap(Vector2 move)
    {
        if (!CanLeap || Leaping || LeapParams is not { } p || _time - _lastStepAt > p.Window) return false;
        if (OnWater == Plains.WaterState.Swim) return false;
        if (MaxVigor > 0 && p.VigorCost > 0 && Vigor < p.VigorCost) { TechniqueRefused?.Invoke("salto_leve", $"{Tech!.Data.SaltoLeve.Name}: falta vigor ({Mathf.FloorToInt(Vigor)}/{p.VigorCost:0})."); return false; }
        if (p.KiCost > 0 && Ki < p.KiCost) { TechniqueRefused?.Invoke("salto_leve", $"{Tech!.Data.SaltoLeve.Name}: falta Ki ({Mathf.FloorToInt(Ki)}/{p.KiCost:0})."); return false; }
        if (MaxVigor > 0 && p.VigorCost > 0) { Vigor -= p.VigorCost; _vigorWait = VigorRegenDelay; }
        Ki -= p.KiCost;
        _leapDir = move != Vector2.Zero ? move.Normalized() : Facing;
        Facing = _leapDir;
        _leapT = 0;
        _lastStepAt = -10;
        _act = null; _buffer = null;
        ActionStarted?.Invoke(ActionKind.Step, 2);
        return true;
    }

    // the arc of the leap; landing ends it
    private void UpdateLeap(float dt)
    {
        if (_leapT < 0 || LeapParams is not { } p) { if (_leapT >= 0) { _leapT = -1; Airborne = 0; } return; }
        _leapT += dt;
        float u = _leapT / Mathf.Max(0.05f, p.Time);
        if (u >= 1) { _leapT = -1; Airborne = 0; Leapt?.Invoke(); return; }
        Airborne = Mathf.Sin(Mathf.Pi * u) * p.Height;
    }
}
