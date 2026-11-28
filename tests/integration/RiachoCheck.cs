using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using SpiritOfMurin.Characters;
using SpiritOfMurin.Elements;
using SpiritOfMurin.Game;
using SpiritOfMurin.Plains;
using SpiritOfMurin.Save;

namespace SpiritOfMurin.Tests;

/// <summary>
/// T08b — the Víbora da Grama and the Tartaruga de Riacho. Phases, each its own run (<c>--seed=N</c> where it matters):
/// <list type="bullet">
/// <item><c>prancha</c>: both drawn by <see cref="ViboraArt"/> and <see cref="TartarugaArt"/> in every pose, common and rare,
/// one PNG strip per row in <c>--out</c> (the game's own pixels at 1×).</item>
/// </list>
/// </summary>
public partial class RiachoCheck : Node2D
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
            "prancha" => Board(), "habitat" => HabitatPhase(), "vibora" => ViperPhase(), "veneno" => VenomPhase(), "tartaruga" => TurtlePhase(),
            "erva" => HerbPhase(), "raro" => RarePhase(), "persiste" => PersistPhase(), "persiste2" => PersistResume(), "oldsave" => OldSave(), "video" => Video(),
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
    private void Finish() { int f = _results.Count(r => !r.Ok); GD.Print($"riacho {_phase} seed {_seed}: {_results.Count - f}/{_results.Count} OK"); GetTree().Quit(f == 0 && _results.Count > 0 ? 0 : 1); }
    private async Task Frames(int n) { for (int i = 0; i < n; i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); }

    /// <summary>One viper frozen in a pose, with its stone and grass when asked (the board).</summary>
    private sealed partial class StillViper : Node2D
    {
        public ViboraPose Pose;
        public bool Stone, Grass, Stir;
        public override void _Draw()
        {
            if (Stone) { DrawSetTransform(new Vector2(-4, 2)); ViboraArt.PedraQuente(this, 0.3f, true); DrawSetTransform(Vector2.Zero); }
            ViboraArt.Draw(this, Pose);
            if (Grass) ViboraArt.Capim(this, 0.12f, Stir);
        }
    }

    /// <summary>One turtle frozen in a pose (the board).</summary>
    private sealed partial class StillTurtle : Node2D
    {
        public TartarugaPose Pose;
        public override void _Draw() => TartarugaArt.Draw(this, Pose);
    }

    /// <summary>The viper's board columns.</summary>
    public static readonly (string Name, ViboraPose Pose, bool Stone, bool Grass, bool Stir)[] ViperCols =
    {
        ("aquecendo na pedra", new ViboraPose { Fase = ViboraFase.Aquecendo, Lado = 1 }, true, false, false),
        ("capim mexe", new ViboraPose { Fase = ViboraFase.Alerta, Lado = 1, T = 0.1f }, false, true, true),
        ("enrolada em S", new ViboraPose { Fase = ViboraFase.Enrolada, Lado = 1, T = 0.05f }, false, false, false),
        ("bote 1/2", new ViboraPose { Fase = ViboraFase.Bote, Lado = 1, Bote = 0.5f }, false, false, false),
        ("bote", new ViboraPose { Fase = ViboraFase.Bote, Lado = 1, Bote = 1 }, false, false, false),
        ("volta à pedra", new ViboraPose { Fase = ViboraFase.Voltando, Lado = -1, T = 0.2f }, false, false, false),
        ("abatida", new ViboraPose { Fase = ViboraFase.Morta, Lado = 1 }, false, false, false),
    };

    /// <summary>The turtle's board columns.</summary>
    public static readonly (string Name, TartarugaPose Pose)[] TurtleCols =
    {
        ("andando", new TartarugaPose { Fase = TartarugaFase.Andando, Lado = 1, T = 0.2f }),
        ("parada", new TartarugaPose { Fase = TartarugaFase.Parada, Lado = 1 }),
        ("recolhida", new TartarugaPose { Fase = TartarugaFase.Recolhida, Lado = 1 }),
        ("golpe no casco", new TartarugaPose { Fase = TartarugaFase.Recolhida, Lado = 1, Faisca = 1 }),
        ("espiando", new TartarugaPose { Fase = TartarugaFase.Espiando, Lado = 1, Pescoco = 0.4f }),
        ("pescoço fora", new TartarugaPose { Fase = TartarugaFase.Espiando, Lado = 1, Pescoco = 1 }),
        ("abatida", new TartarugaPose { Fase = TartarugaFase.Morta, Lado = 1 }),
    };

    private async Task Board()
    {
        if (_out.Length == 0) { Check("NOT ASSESSED: the board needs --out", false); return; }
        DirAccess.MakeDirRecursiveAbsolute(ProjectSettings.GlobalizePath(_out));
        var cam = new Camera2D { Position = new Vector2(320, 180) };
        AddChild(cam); cam.MakeCurrent();
        int saved = 0;
        foreach (var (rare, file) in new[] { (false, "vibora"), (true, "vibora_jade") })
        {
            RenderingServer.SetDefaultClearColor(new Color("#56703f")); // the Planície's grass
            var made = new List<Node2D>();
            for (int c = 0; c < ViperCols.Length; c++)
            {
                var col = ViperCols[c]; var p = col.Pose; p.Jade = rare;
                var n = new StillViper { Pose = p, Stone = col.Stone, Grass = col.Grass, Stir = col.Stir, Position = new Vector2(44 + c * 88, 120) };
                AddChild(n); made.Add(n);
            }
            saved += await Strip(made, file);
        }
        foreach (var (rare, picked, file) in new[] { (false, false, "tartaruga"), (true, false, "tartaruga_musgo"), (true, true, "tartaruga_musgo_colhida") })
        {
            RenderingServer.SetDefaultClearColor(new Color("#4c6440")); // the wet bank
            var made = new List<Node2D>();
            for (int c = 0; c < TurtleCols.Length; c++)
            {
                var p = TurtleCols[c].Pose; p.MusgoAntigo = rare; p.ErvaColhida = picked;
                var n = new StillTurtle { Pose = p, Position = new Vector2(44 + c * 88, 120) };
                AddChild(n); made.Add(n);
            }
            saved += await Strip(made, file);
        }
        Check($"board strips saved: {saved}/5", saved == 5);
    }

    private async Task<int> Strip(List<Node2D> made, string file)
    {
        await Frames(3);
        await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
        var img = GetViewport().GetTexture().GetImage();
        img.GetRegion(new Rect2I(0, 80, 640, 60)).SavePng($"{_out}/{file}.png");
        foreach (var n in made) n.QueueFree();
        await Frames(1);
        return 1;
    }
}
