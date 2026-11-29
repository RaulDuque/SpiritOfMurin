using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using SpiritOfMurin.Elements;
using SpiritOfMurin.Game;
using SpiritOfMurin.Save;

namespace SpiritOfMurin.Tests;

/// <summary>
/// T08c — the Gafanhoto-Lâmina and the Louva-a-Deus Jade. Phases, each its own run (<c>--seed=N</c> where it matters):
/// <list type="bullet">
/// <item><c>prancha</c>: both drawn by <see cref="GafanhotoArt"/> and <see cref="LouvaDeusArt"/> in every pose, among the
/// Planície's tall grass, plus the jump's line with its shadow; one PNG strip per row in <c>--out</c> (the game's own pixels at 1×).</item>
/// </list>
/// </summary>
public partial class InsetosCheck : Node2D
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
            "prancha" => Board(),
            "prancha_arma" => WeaponBoard(),
            "habitat" => HabitatPhase(), "gafanhoto" => HopperPhase(), "erra" => MissPhase(false), "diagonal" => MissPhase(true), "volta" => ReturnPhase(),
            "louva" => MantisPhase(), "aparo" => ParryPhase(), "coleta" => HarvestPhase(), "raro" => RarePhase(), "persiste" => PersistPhase(), "persiste2" => PersistResume(),
            "oldsave" => OldSave(), "video" => Video(),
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
    private void Finish() { int f = _results.Count(r => !r.Ok); GD.Print($"insetos {_phase} seed {_seed}: {_results.Count - f}/{_results.Count} OK"); GetTree().Quit(f == 0 && _results.Count > 0 ? 0 : 1); }
    private async Task Frames(int n) { for (int i = 0; i < n; i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); }

    /// <summary>The Planície's ground colour (<c>ChunkGround</c>).</summary>
    public static readonly Color Chao = new("#4c5a3e");

    /// <summary>A strip of the Planície: the ground and tall-grass tufts (<c>GrassSway</c>'s blades) at fixed spots.</summary>
    private sealed partial class Meadow : Node2D
    {
        public float[] TuftsX = System.Array.Empty<float>();
        private static readonly Color Blade = new("#6f8a4c"), BladeHi = new("#8ea660"), BladeDark = new("#3d4a33"), Tuft = new("#65774c"), TuftDark = new("#3d4a33");
        public override void _Draw()
        {
            DrawRect(new Rect2(0, 80, 640, 60), Chao);
            for (int i = 0; i < 64; i++) { float x = (i * 37) % 640, y = 84 + (i * 23) % 54; DrawRect(new Rect2(x, y, 1, 3), Tuft); DrawRect(new Rect2(x + 2, y + 1, 1, 2), TuftDark); DrawRect(new Rect2(x - 2, y + 1, 1, 2), Tuft); }
            for (int i = 0; i < TuftsX.Length; i++) Tall(this, new Vector2(TuftsX[i], 118 + (i % 3)), 7 + (i * 5) % 5, (i % 4) - 1.5f);
        }
        public static void Tall(CanvasItem c, Vector2 p, float h, float bend)
        {
            for (int b = -1; b <= 1; b++)
            {
                float bh = h - Mathf.Abs(b) * 2, bx = p.X + b * 2;
                for (int y = 0; y < bh; y++) { float k = y / bh, off = Mathf.Round(bend * k * k + b * k); c.DrawRect(new Rect2(bx + off, p.Y - y, 1, 1), y > bh - 2 ? BladeHi : b == 1 ? BladeDark : Blade); }
            }
        }
    }

    /// <summary>One grasshopper frozen in a pose, with its home tuft when asked (the board).</summary>
    private sealed partial class StillHopper : Node2D
    {
        public GafanhotoPose Pose;
        public bool Home;
        public override void _Draw()
        {
            if (Home) GafanhotoArt.Touceira(this, 0, false);
            GafanhotoArt.Draw(this, Pose);
            if (Home) GafanhotoArt.Touceira(this, 0, true);
        }
    }

    /// <summary>One mantis frozen in a pose (the board).</summary>
    private sealed partial class StillMantis : Node2D
    {
        public LouvaPose Pose;
        public override void _Draw() => LouvaDeusArt.Draw(this, Pose);
    }

    /// <summary>The grasshopper's board columns.</summary>
    public static readonly (string Name, GafanhotoPose Pose, bool Home)[] HopperCols =
    {
        ("repouso no tufo", new GafanhotoPose { Fase = GafanhotoFase.Repouso, Lado = 1 }, true),
        ("dobra as patas", new GafanhotoPose { Fase = GafanhotoFase.Preparando, Lado = 1, Dobra = 0.5f }, false),
        ("ponto fixado", new GafanhotoPose { Fase = GafanhotoFase.Preparando, Lado = 1, Dobra = 1, Fixo = true, T = 0.1f }, false),
        ("no ar, subindo", new GafanhotoPose { Fase = GafanhotoFase.Saltando, Lado = 1, Altura = 7 }, false),
        ("no ar, no alto", new GafanhotoPose { Fase = GafanhotoFase.Saltando, Lado = 1, Altura = 14 }, false),
        ("pousando (golpe)", new GafanhotoPose { Fase = GafanhotoFase.Pousando, Lado = 1 }, false),
        ("errou: desequilibrado", new GafanhotoPose { Fase = GafanhotoFase.Desequilibrado, Lado = 1, T = 0.05f }, false),
        ("abatido", new GafanhotoPose { Fase = GafanhotoFase.Morto, Lado = 1 }, false),
    };

    /// <summary>The mantis's board columns.</summary>
    public static readonly (string Name, LouvaPose Pose)[] MantisCols =
    {
        ("guarda alta", new LouvaPose { Fase = LouvaFase.Guarda, Lado = 1 }),
        ("1º golpe, saindo", new LouvaPose { Fase = LouvaFase.Golpe1, Lado = 1, Golpe = 0.5f }),
        ("1º golpe", new LouvaPose { Fase = LouvaFase.Golpe1, Lado = 1, Golpe = 1 }),
        ("pausa: pata recolhida", new LouvaPose { Fase = LouvaFase.Pausa, Lado = 1 }),
        ("2º golpe, saindo", new LouvaPose { Fase = LouvaFase.Golpe2, Lado = 1, Golpe = 0.5f }),
        ("2º golpe", new LouvaPose { Fase = LouvaFase.Golpe2, Lado = 1, Golpe = 1 }),
        ("abertura: postura baixa", new LouvaPose { Fase = LouvaFase.Aberta, Lado = 1 }),
        ("abatido", new LouvaPose { Fase = LouvaFase.Morto, Lado = 1 }),
    };

    private async Task Board()
    {
        if (_out.Length == 0) { Check("NOT ASSESSED: the board needs --out", false); return; }
        DirAccess.MakeDirRecursiveAbsolute(ProjectSettings.GlobalizePath(_out));
        var cam = new Camera2D { Position = new Vector2(320, 180) };
        AddChild(cam); cam.MakeCurrent();
        RenderingServer.SetDefaultClearColor(Chao);
        int saved = 0;
        // the tufts sit between the figures and right behind them, so the camouflage can be judged
        float[] between = Enumerable.Range(0, 8).SelectMany(c => new[] { 40 + c * 80 - 22f, 40 + c * 80 + 24f }).ToArray();
        // the meadows alone (the board's silhouette mode compares each figure's pixels with these)
        { var m = new Meadow { TuftsX = between }; AddChild(m); saved += await Strip(new List<Node2D> { m }, "fundo"); }
        { var m = new Meadow { TuftsX = new[] { 20f, 52, 610, 628 } }; AddChild(m); saved += await Strip(new List<Node2D> { m }, "fundo_salto"); }
        {
            var made = new List<Node2D> { new Meadow { TuftsX = between } };
            AddChild(made[0]);
            for (int c = 0; c < HopperCols.Length; c++)
            {
                var col = HopperCols[c];
                var n = new StillHopper { Pose = col.Pose, Home = col.Home, Position = new Vector2(40 + c * 80, 120) };
                AddChild(n); made.Add(n);
            }
            saved += await Strip(made, "gafanhoto");
        }
        {
            var made = new List<Node2D> { new Meadow { TuftsX = between } };
            AddChild(made[0]);
            for (int c = 0; c < MantisCols.Length; c++)
            {
                var n = new StillMantis { Pose = MantisCols[c].Pose, Position = new Vector2(40 + c * 80, 120) };
                AddChild(n); made.Add(n);
            }
            saved += await Strip(made, "louva");
        }
        {
            // the jump's line: the same grasshopper every 1/8 of the flight, the shadow always on the ground under the line
            var made = new List<Node2D> { new Meadow { TuftsX = new[] { 20f, 52, 610, 628 } } };
            AddChild(made[0]);
            var home = new StillHopper { Pose = new GafanhotoPose { Fase = GafanhotoFase.Preparando, Lado = 1, Dobra = 1, Fixo = true }, Home = true, Position = new Vector2(60, 124) };
            AddChild(home); made.Add(home);
            for (int i = 1; i <= 7; i++)
            {
                float t = i / 8f;
                var n = new StillHopper
                {
                    Pose = new GafanhotoPose { Fase = GafanhotoFase.Saltando, Lado = 1, Altura = 4 * 16 * t * (1 - t) },
                    Position = new Vector2(60 + t * 440, 124 - t * 8), Modulate = new Color(1, 1, 1, 0.45f + 0.07f * i),
                };
                AddChild(n); made.Add(n);
            }
            var land = new StillHopper { Pose = new GafanhotoPose { Fase = GafanhotoFase.Desequilibrado, Lado = 1, T = 0.05f }, Position = new Vector2(500 + 60, 116 - 1) };
            AddChild(land); made.Add(land);
            saved += await Strip(made, "salto");
        }
        Check($"board strips saved: {saved}/5", saved == 5);
    }

    /// <summary>The bag's pictures of the new items, 3× (the board).</summary>
    private sealed partial class Icons : Node2D
    {
        public static readonly string[] Ids = { "faca_pedra", "pata_serrilhada", "quitina_leve", "lamina_jade", "quitina_jade" };
        public override void _Draw()
        {
            for (int i = 0; i < Ids.Length; i++)
            {
                var c = new Vector2(64 + i * 128, 110);
                DrawRect(new Rect2(c - new Vector2(26, 26), new Vector2(52, 52)), new Color("#2a2620"));
                ItemIcons.Draw(this, Ids[i], c, 3);
            }
        }
    }

    /// <summary>The Pata Serrilhada in the hand next to the stone knife, in the T18 board's columns, and the new items' pictures.</summary>
    private async Task WeaponBoard()
    {
        if (_out.Length == 0) { Check("NOT ASSESSED: the board needs --out", false); return; }
        DirAccess.MakeDirRecursiveAbsolute(ProjectSettings.GlobalizePath(_out));
        var cam = new Camera2D { Position = new Vector2(320, 180) };
        AddChild(cam); cam.MakeCurrent();
        RenderingServer.SetDefaultClearColor(new Color("#4a5a3a"));
        var scene = GD.Load<PackedScene>("res://src/Player/Player.tscn");
        int saved = 0;
        foreach (var look in new[] { new EquipCheck.Look("faca", Characters.Player.Weapon.Knife, 0, "faca_pedra"), new EquipCheck.Look("pata", Characters.Player.Weapon.Knife, 0, "pata_serrilhada") })
        {
            var made = new List<Node2D>();
            for (int c = 0; c < EquipCheck.BoardCols.Length; c++)
            {
                var p = scene.Instantiate<Characters.Player>();
                p.GetNode<Camera2D>("Camera").Enabled = false;
                p.Position = new Vector2(36 + c * 72 + 8, 150);
                p.InputLocked = true; p.CollisionLayer = 0; p.CollisionMask = 0; p.StartWeapon = look.W;
                AddChild(p); EquipCheck.Dress(p, look);
                p.FreezePose(EquipCheck.BoardCols[c].Dir, EquipCheck.BoardCols[c].Pose);
                made.Add(p);
            }
            await Frames(3);
            await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
            GetViewport().GetTexture().GetImage().GetRegion(new Rect2I(0, 150 - 62, 640, 84)).SavePng($"{_out}/arma_{look.Name}.png");
            foreach (var n in made) n.QueueFree();
            await Frames(1);
            saved++;
        }
        { var ic = new Icons(); AddChild(ic); saved += await Strip(new List<Node2D> { ic }, "icones"); }
        Check($"weapon board strips saved: {saved}/3", saved == 3);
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
