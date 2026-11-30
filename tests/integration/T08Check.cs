using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using SpiritOfMurin.Characters;
using SpiritOfMurin.Creatures;
using SpiritOfMurin.Game;
using SpiritOfMurin.Plains;
using SpiritOfMurin.Save;

namespace SpiritOfMurin.Tests;

/// <summary>
/// The pending checks of the T08d–T08i deliveries (<c>user-docs/tasks/testes-pendentes.md</c>), one phase per delivery plus
/// the shared regression and a visual phase (viewport pictures for the creator). Each its own run, <c>--seed=N</c>.
/// The behaviours are driven through each brain (deterministic, no 1–2% luck) and the world through the real Planície.
/// <list type="bullet">
/// <item><c>regressao</c>: the fixed places, the hawks only added to the seeds, an old journey gets the grove and the slope
/// away from what it touched and keeps them, the common boar, the push of a cut, the bones and the needle.</item>
/// <item><c>t08d</c> the fox · <c>t08e</c> the deer and the grove · <c>t08f</c> the wolves and the slope · <c>t08g</c> the hawk ·
/// <c>t08i</c> the rare ones and the Rastreamento grade 3.</item>
/// <item><c>visual</c>: pictures of the game's viewport in <c>--shots</c> (never the desktop).</item>
/// </list>
/// </summary>
public partial class T08Check : Node2D
{
    private readonly List<(string Name, bool Ok, string Detail)> _results = new();
    private string _phase = "regressao", _shots = "";
    private int _seed = 20261126;
    private const string SavePath = "user://teste_t08.json";
    private const string Fixture = "res://tests/fixtures/saves/jornada_antes_do_ki.json";
    private PlainsGame _g = null!;
    private Player P => _g.Player;

    /// <inheritdoc />
    public override void _Ready()
    {
        foreach (string a in OS.GetCmdlineUserArgs())
        {
            if (a.StartsWith("--phase=")) _phase = a["--phase=".Length..];
            if (a.StartsWith("--shots=")) _shots = a["--shots=".Length..];
            if (a.StartsWith("--seed=") && int.TryParse(a["--seed=".Length..], out int sd)) _seed = sd;
        }
        if (Godot.FileAccess.FileExists(Prefs.Path)) DirAccess.RemoveAbsolute(ProjectSettings.GlobalizePath(Prefs.Path));
        Bindings.Init(); Assist.Reload(); Aim.Reload(); Aim.UseForSession(false);
        _ = Guard(_phase switch
        {
            "regressao" => Regression(), "t08d" => Fox(), "t08e" => DeerPhase(), "t08f" => WolfPhase(), "t08g" => HawkPhase(), "t08i" => RarePhase(), "visual" => Visual(),
            _ => Unknown(),
        });
    }

    private Task Unknown() { Check($"NOT ASSESSED: unknown phase '{_phase}'", false); return Task.CompletedTask; }

    private async Task Guard(Task t)
    {
        try { await t; }
        catch (System.Exception ex) { Check("NOT ASSESSED: the phase stopped on an exception", false, ex.GetType().Name + ": " + ex.Message + " " + ex.StackTrace?.Split('\n').FirstOrDefault()); }
        int f = _results.Count(r => !r.Ok);
        GD.Print($"t08 {_phase} seed {_seed}: {_results.Count - f}/{_results.Count} OK");
        GetTree().Quit(f == 0 && _results.Count > 0 ? 0 : 1);
    }

    private void Check(string name, bool ok, string detail = "") { _results.Add((name, ok, detail)); GD.Print($"{(ok ? "OK  " : "FAIL")} {name}{(detail.Length > 0 ? " — " + detail : "")}"); }
    private async Task Phys(int n) { for (int i = 0; i < n; i++) await ToSignal(GetTree(), SceneTree.SignalName.PhysicsFrame); }
    private async Task Frames(int n) { for (int i = 0; i < n; i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); }
    private const float Dt = 1f / 60;

    private SaveData Journey(float hour = 12)
    {
        return new SaveData
        {
            Region = "planicie", Phase = "planicie", Seed = _seed, Spot = new[] { 16f, 16f }, LossApplied = true, Health = 10, Vigor = 60, Ki = 100, Level = 3,
            Inventory = { new SavedItem { Id = "faca_pedra", Count = 1 }, new SavedItem { Id = "sabre_ferro", Count = 1 } },
            Equipped = "sword", EquippedItem = "sabre_ferro", Hour = hour,
        };
    }

    private async Task Open(PlainsGame.StartMode mode, SaveData? write = null, float hour = 12)
    {
        if (write != null) SaveGame.Write(SavePath, write); else if (mode == PlainsGame.StartMode.New) SaveGame.Erase(SavePath);
        if (_g != null && IsInstanceValid(_g)) { _g.QueueFree(); await Frames(2); }
        _g = GD.Load<PackedScene>("res://src/Plains/Plains.tscn").Instantiate<PlainsGame>();
        _g.SavePath = SavePath; _g.ShowIntro = false; _g.Start = mode; _g.Seed = _seed;
        AddChild(_g);
        await Phys(40);
        _g.Sky.Hour = hour;
    }

    private async Task Teleport(Vector2 at) { P.GlobalPosition = at; P.GetNode<Camera2D>("Camera").ResetSmoothing(); _g.World.UpdateAround(at); await Phys(8); }

    private void Grade(string skill, int g) { for (int i = 0; i < 600 && _g.Skills.Grade(skill) < g; i++) _g.Skills.AddPractice(skill, $"t08#{skill}#{i}"); }

    private async Task Shot(string name)
    {
        if (_shots.Length == 0) return;
        DirAccess.MakeDirRecursiveAbsolute(ProjectSettings.GlobalizePath(_shots));
        await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
        GetViewport().GetTexture().GetImage().SavePng($"{_shots}/{name}.png");
    }

    // how many ids out of n roll rare (fixed hash; checks a rate, never a single animal's luck)
    private static int Rate(System.Func<string, bool> rare, string prefix, int n) { int k = 0; for (int i = 0; i < n; i++) if (rare($"{prefix}{i},{i * 7 % 13}")) k++; return k; }

    // takes every part of a carcass by E (and K when asked), returns the items gained
    private async Task<Dictionary<string, int>> Harvest(Carcass c, bool withKi = false)
    {
        var before = _g.Catalog.Items.Keys.ToDictionary(k => k, k => _g.Inventory.Count(k));
        await Teleport(c.GlobalPosition + new Vector2(6, 2));
        for (int i = 0; i < 8 && IsInstanceValid(c) && !c.IsQueuedForDeletion() && c.Parts.Count > 0; i++)
        {
            bool ki = withKi && c.Parts[0] is "hide" or "crystal";
            _g.TryInteract(ki);
            await Phys(3);
        }
        return _g.Catalog.Items.Keys.Where(k => _g.Inventory.Count(k) > before[k]).ToDictionary(k => k, k => _g.Inventory.Count(k) - before[k]);
    }

    private Carcass? CarcassOf(string id) => _g.World.Objects.GetChildren().OfType<Carcass>().FirstOrDefault(c => c.CreatureId == id && !c.IsQueuedForDeletion());
}
