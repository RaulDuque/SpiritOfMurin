using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using SpiritOfMurin.Characters;
using SpiritOfMurin.Creatures;
using SpiritOfMurin.Elements;
using SpiritOfMurin.Game;
using SpiritOfMurin.Plains;
using SpiritOfMurin.Save;

namespace SpiritOfMurin.Tests;

/// <summary>
/// T08a — the pheasants. Phases, each its own run (<c>--seed=N</c> where it matters):
/// <list type="bullet">
/// <item><c>prancha</c>: the pheasant drawn by <see cref="FaisaoArt"/> in every pose (pecking, walking, the sentinel, the run,
/// the take-off, the flight), common and Cauda-de-Fogo, next to an ambient bird drawn exactly as <c>Birds</c> draws it;
/// one PNG strip per row in <c>--out</c> (the game's own pixels at 1×).</item>
/// </list>
/// </summary>
public partial class FaisaoCheck : Node2D
{
    private readonly List<(string Name, bool Ok, string Detail)> _results = new();
    private string _phase = "prancha", _out = "", _shots = "";
    private int _seed = 20261126;

    /// <inheritdoc />
    public override void _Ready()
    {
        foreach (string a in OS.GetCmdlineUserArgs())
        {
            if (a.StartsWith("--phase=")) _phase = a["--phase=".Length..];
            if (a.StartsWith("--out=")) _out = a["--out=".Length..];
            if (a.StartsWith("--shots=")) _shots = a["--shots=".Length..];
            if (a.StartsWith("--seed=") && int.TryParse(a["--seed=".Length..], out int sd)) _seed = sd;
        }
        if (Godot.FileAccess.FileExists(Prefs.Path)) DirAccess.RemoveAbsolute(ProjectSettings.GlobalizePath(Prefs.Path));
        Bindings.Init(); Assist.Reload(); Aim.Reload(); Aim.UseForSession(false);
        _ = Guard(_phase switch
        {
            "prancha" => Board(), "grupo" => GroupPhase(), "fuga" => FleePhase(), "foco" => FocusPhase(), "caca" => HuntPhase(),
            "raro" => RarePhase(), "persiste" => PersistPhase(), "persiste2" => PersistResume(), "oldsave" => OldSave(), "video" => Video(),
            _ => Unknown(),
        });
    }

    private Task Unknown() { Check($"NOT ASSESSED: unknown phase '{_phase}'", false); return Task.CompletedTask; }

    private async Task Guard(Task t)
    {
        try { await t; }
        catch (System.Exception ex) { Check("NOT ASSESSED: the phase stopped on an exception", false, ex.GetType().Name + ": " + ex.Message + " " + ex.StackTrace?.Split('\n').FirstOrDefault()); }
        Finish();
    }

    private void Check(string name, bool ok, string detail = "") { _results.Add((name, ok, detail)); GD.Print($"{(ok ? "OK  " : "FAIL")} {name}{(detail.Length > 0 ? " — " + detail : "")}"); }
    private void Finish() { int f = _results.Count(r => !r.Ok); GD.Print($"faisao {_phase} seed {_seed}: {_results.Count - f}/{_results.Count} OK"); GetTree().Quit(f == 0 && _results.Count > 0 ? 0 : 1); }
    private async Task Frames(int n) { for (int i = 0; i < n; i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); }

    /// <summary>One pheasant frozen in a pose (the board).</summary>
    private sealed partial class Still : Node2D
    {
        public FaisaoPose Pose;
        public override void _Draw() => FaisaoArt.Draw(this, Pose);
    }

    /// <summary>An ambient bird drawn exactly as <c>Birds._Draw</c> draws one (shadow on the ground, the bird up in the air).</summary>
    private sealed partial class AmbientBird : Node2D
    {
        public float Height = 70, Flap;
        public override void _Draw()
        {
            DrawRect(new Rect2(new Vector2(-3, -1), new Vector2(6, 2)), new Color(0.03f, 0.04f, 0.03f, 0.3f));
            Vector2 p = new Vector2(0, -Height).Round();
            int wing = Mathf.Sin(Flap) > 0 ? -2 : 1;
            var ink = new Color("#2a2420");
            DrawRect(new Rect2(p.X - 1, p.Y, 2, 2), ink);
            DrawRect(new Rect2(p.X - 4, p.Y + wing, 3, 1), ink); DrawRect(new Rect2(p.X + 1, p.Y + wing, 3, 1), ink);
            DrawRect(new Rect2(p.X - 5, p.Y + wing + (wing < 0 ? 1 : -1), 1, 1), ink); DrawRect(new Rect2(p.X + 4, p.Y + wing + (wing < 0 ? 1 : -1), 1, 1), ink);
        }
    }

    /// <summary>The board's columns: name and pose (the flight ones high in the air).</summary>
    public static readonly (string Name, FaisaoPose Pose)[] Cols =
    {
        ("bicando", new FaisaoPose { Fase = FaisaoFase.Bicando, Lado = 1, T = 0.4f }),
        ("andando", new FaisaoPose { Fase = FaisaoFase.Andando, Lado = 1, T = 0.1f }),
        ("sentinela", new FaisaoPose { Fase = FaisaoFase.Sentinela, Lado = 1 }),
        ("correndo_1", new FaisaoPose { Fase = FaisaoFase.Correndo, Lado = 1, T = 0.05f }),
        ("correndo_2", new FaisaoPose { Fase = FaisaoFase.Correndo, Lado = 1, T = 0.2f }),
        ("decolando", new FaisaoPose { Fase = FaisaoFase.Decolando, Lado = 1, T = 0.05f, Altura = 6 }),
        ("voando", new FaisaoPose { Fase = FaisaoFase.Voando, Lado = 1, T = 0.26f, Altura = 26 }),
        ("voando_esq", new FaisaoPose { Fase = FaisaoFase.Voando, Lado = -1, T = 0.03f, Altura = 40 }),
    };

    private async Task Board()
    {
        if (_out.Length == 0) { Check("NOT ASSESSED: the board needs --out", false); return; }
        DirAccess.MakeDirRecursiveAbsolute(ProjectSettings.GlobalizePath(_out));
        RenderingServer.SetDefaultClearColor(new Color("#56703f")); // the Planície's grass
        var cam = new Camera2D { Position = new Vector2(320, 180) };
        AddChild(cam); cam.MakeCurrent();
        int saved = 0;
        foreach (var (rare, orange, file) in new[] { (false, false, "comum"), (true, false, "cauda_de_fogo"), (true, true, "cauda_de_fogo_laranja") })
        {
            var made = new List<Node2D>();
            for (int c = 0; c < Cols.Length; c++)
            {
                var p = Cols[c].Pose; p.CaudaDeFogo = rare; p.FogoLaranja = orange;
                var n = new Still { Pose = p, Position = new Vector2(40 + c * 64, 120) };
                AddChild(n); made.Add(n);
            }
            var amb = new AmbientBird { Position = new Vector2(40 + Cols.Length * 64 + 10, 120), Flap = 1 };
            AddChild(amb); made.Add(amb);
            await Frames(3);
            await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
            var img = GetViewport().GetTexture().GetImage();
            img.GetRegion(new Rect2I(0, 20, 640, 120)).SavePng($"{_out}/{file}.png");
            foreach (var n in made) n.QueueFree();
            await Frames(1);
            saved++;
        }
        Check($"board strips saved: {saved}/3", saved == 3);
    }
    // ------------------------------------------------------------------ the Planície
    private const string SavePath = "user://teste_faisao.json";
    private PlainsGame _g = null!;
    private Player P => _g.Player;
    private async Task Phys(int n) { for (int i = 0; i < n; i++) await ToSignal(GetTree(), SceneTree.SignalName.PhysicsFrame); }
    private async Task Flush() => await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
    private static void KeyEv(Key k, bool down) => Input.ParseInputEvent(new InputEventKey { PhysicalKeycode = k, Keycode = k, Pressed = down });
    private async Task Tap(Key k) { KeyEv(k, true); await Flush(); await Phys(2); KeyEv(k, false); await Flush(); await Phys(1); }

    private async Task Open(PlainsGame.StartMode mode, SaveData? write = null)
    {
        if (write != null) SaveGame.Write(SavePath, write); else if (mode == PlainsGame.StartMode.New) SaveGame.Erase(SavePath);
        _g = GD.Load<PackedScene>("res://src/Plains/Plains.tscn").Instantiate<PlainsGame>();
        _g.SavePath = SavePath; _g.ShowIntro = false; _g.Start = mode; _g.Seed = _seed;
        AddChild(_g);
        await Phys(40);
    }

    private async Task Teleport(Vector2 at) { P.GlobalPosition = at; P.GetNode<Camera2D>("Camera").ResetSmoothing(); await Phys(6); }

    private async Task Shot(string name)
    {
        if (_shots.Length == 0) return;
        DirAccess.MakeDirRecursiveAbsolute(ProjectSettings.GlobalizePath(_shots));
        await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
        GetViewport().GetTexture().GetImage().SavePng($"{_shots}/{name}.png"); // the game's own picture, never the desktop
    }

    private IEnumerable<PheasantFlock> Flocks() => _g.World.Objects.GetChildren().OfType<PheasantFlock>().Where(f => !f.IsQueuedForDeletion());
    // the guaranteed flock of the Campos das Tocas by the start (the nearest one)
    private PheasantFlock? StartFlock() => Flocks().OrderBy(f => f.GlobalPosition.DistanceTo(_g.Gen.StartPixel)).FirstOrDefault();

    private async Task GroupPhase()
    {
        await Open(PlainsGame.StartMode.New);
        var f = StartFlock();
        Check($"seed {_seed}: a flock of pheasants near the start", f != null);
        if (f == null) return;
        await Phys(4);
        var tile = _g.Gen.TileOfPixel(f.GlobalPosition);
        Check($"…in the Campos das Tocas (open ground beside the bushes, tile {tile})", _g.Gen.NearBushes(tile.X, tile.Y));
        Check($"…of 3 to 5 birds ({f.Size})", f.Size >= PheasantSettings.Current.FlockMin && f.Size <= PheasantSettings.Current.FlockMax && f.Birds.Count == f.Size);
        await Teleport(f.GlobalPosition + new Vector2(-150, 10));
        await Phys(60);
        Check("seen from 150 px the flock keeps feeding (you can watch it)", f.Brain.Phase == FlockPhase.Feeding && f.Birds.All(b => b.Fase is FaisaoFase.Bicando or FaisaoFase.Andando), f.Brain.Phase.ToString());
        await Shot("01-bando-de-longe");
        // more flocks out in the Campos das Tocas, with their own roll (count around the start)
        int count = 0;
        for (int ty = -40; ty <= 40; ty++) for (int tx = -40; tx <= 40; tx++) foreach (var ft in _g.Gen.FeaturesAt(tx, ty)) if (ft.Kind == FeatureKind.PheasantFlock) count++;
        Check($"flocks within 40 tiles of the start: {count} (the guaranteed one plus the Campos das Tocas)", count >= 1);
        // night: the flock sleeps in the trees
        _g.Sky.Hour = 23; await Phys(10);
        Check("at night the flock is not on the ground (not seen, not focusable)", f.Birds.All(b => !b.Visible && !b.CanBeHit));
        _g.Sky.Hour = 9; await Phys(10);
        Check("in the morning it is back", f.Birds.All(b => b.Visible && b.CanBeHit));
    }

}
