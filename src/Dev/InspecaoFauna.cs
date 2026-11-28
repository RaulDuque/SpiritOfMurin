using System.Collections.Generic;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using Godot;
using SpiritOfMurin.Creatures;
using SpiritOfMurin.Elements;

namespace SpiritOfMurin.Dev;

public partial class Inspecao
{
    /// <summary>
    /// The fauna view (T08a, T08b): one page per species, the drawing at ×3 and at the game's size, in every state, with the
    /// files to edit. On the viper's and the turtle's pages the encounter plays in a loop with its real times and the numbers
    /// can be changed live: ↑ / ↓ pick one, ← / → change it, <b>S</b> writes them to the JSON, <b>L</b> reads the JSON again
    /// (an edit made in the file shows by itself, checked twice a second). 1 / 2 / 3 change the page.
    /// </summary>
    public sealed partial class FaunaView : Node2D
    {
        /// <summary>The pages, by name (<c>--fauna=vibora</c>).</summary>
        public static readonly string[] Pages = { "faisao", "vibora", "tartaruga" };
        /// <summary>The page shown.</summary>
        public int Page;

        private float _t, _watch;
        private int _sel;
        private string _note = "";
        private ulong _viperStamp, _turtleStamp;

        /// <summary>One editable number: its name on screen, its JSON path, the step and its limits.</summary>
        private sealed record Knob(string Name, string Path, float Step, float Min, float Max);

        private static readonly Knob[] ViperKnobs =
        {
            new("curva: comprimento", "curve.comprimento", 1, 10, 40), new("curva: onda", "curve.onda", 0.5f, 0, 6), new("curva: ondas", "curve.ondas", 0.25f, 0.5f, 3),
            new("curva: altura do S", "curve.altura_s", 0.5f, 1, 10), new("curva: cabeça erguida", "curve.cabeca", 0.5f, 0, 12), new("curva: alcance do bote", "curve.alcance", 1, 6, 30),
            new("curva: grossura", "curve.grossura", 1, 1, 5), new("tempo: capim mexe (s)", "stir_seconds", 0.05f, 0.05f, 2), new("tempo: aviso do bote (s)", "warn_seconds", 0.05f, 0.1f, 2),
            new("tempo: bote (s)", "strike_seconds", 0.02f, 0.06f, 1), new("tempo: recuperação (s)", "recover_seconds", 0.1f, 0.2f, 5), new("volta: velocidade (px/s)", "return_speed", 2, 4, 80),
        };

        private static readonly Knob[] TurtleKnobs =
        {
            new("casco: largura", "shell.largura", 1, 8, 24), new("casco: altura do domo", "shell.altura", 1, 4, 14), new("casco: placas", "shell.placas", 1, 2, 4),
            new("tempo: recolhida (s)", "withdraw_seconds", 0.1f, 0.3f, 8), new("tempo: espiando (s)", "peek_seconds", 0.1f, 0.2f, 4), new("casco fechado segura (fração)", "front_reduction", 0.05f, 0, 1),
        };

        private Knob[] Knobs => Page == 1 ? ViperKnobs : TurtleKnobs;
        private string Path => Page == 1 ? ViperSettings.DefaultPath : TurtleSettings.DefaultPath;

        /// <inheritdoc />
        public override void _Ready()
        {
            _viperStamp = Godot.FileAccess.GetModifiedTime(ViperSettings.DefaultPath);
            _turtleStamp = Godot.FileAccess.GetModifiedTime(TurtleSettings.DefaultPath);
        }

        /// <inheritdoc />
        public override void _Process(double delta)
        {
            _t += (float)delta; _watch += (float)delta;
            if (_watch > 0.5f)
            {
                _watch = 0;
                // an edit made in the JSON shows by itself
                ulong v = Godot.FileAccess.GetModifiedTime(ViperSettings.DefaultPath), t = Godot.FileAccess.GetModifiedTime(TurtleSettings.DefaultPath);
                if (v != _viperStamp) { _viperStamp = v; ViperSettings.Reload(); _note = "plains_vibora.json mudou: relido."; }
                if (t != _turtleStamp) { _turtleStamp = t; TurtleSettings.Reload(); _note = "plains_tartaruga.json mudou: relido."; }
            }
            QueueRedraw();
        }

        /// <summary>The view's keys; true when it used the key (F and Esc go back to the scene).</summary>
        public bool Key(Godot.Key k, bool echo)
        {
            switch (k)
            {
                case Godot.Key.Key1 when !echo: Page = 0; _sel = 0; return true;
                case Godot.Key.Key2 when !echo: Page = 1; _sel = 0; return true;
                case Godot.Key.Key3 when !echo: Page = 2; _sel = 0; return true;
            }
            if (Page == 0) return k is not (Godot.Key.F or Godot.Key.Escape);
            switch (k)
            {
                case Godot.Key.Up: _sel = (_sel + Knobs.Length - 1) % Knobs.Length; return true;
                case Godot.Key.Down: _sel = (_sel + 1) % Knobs.Length; return true;
                case Godot.Key.Left: Change(-1); return true;
                case Godot.Key.Right: Change(+1); return true;
                case Godot.Key.S when !echo: Save(); return true;
                case Godot.Key.L when !echo:
                    if (Page == 1) ViperSettings.Reload(); else TurtleSettings.Reload();
                    _note = "Lido de novo do JSON."; return true;
                case Godot.Key.F or Godot.Key.Escape: return false;
            }
            return true;
        }

        // the number picked, one step up or down, applied at once (the drawing and the loop read it)
        private void Change(int dir)
        {
            var k = Knobs[_sel];
            float v = Mathf.Clamp(Get(k.Path) + dir * k.Step, k.Min, k.Max);
            Set(k.Path, Mathf.Snapped(v, 0.001f));
            _note = $"{k.Name} = {Get(k.Path):0.###} (S grava no JSON)";
        }

        private float Get(string path)
        {
            var v = ViperSettings.Current; var t = TurtleSettings.Current;
            return path switch
            {
                "curve.comprimento" => v.Curve.Comprimento, "curve.onda" => v.Curve.Onda, "curve.ondas" => v.Curve.Ondas, "curve.altura_s" => v.Curve.AlturaS,
                "curve.cabeca" => v.Curve.Cabeca, "curve.alcance" => v.Curve.Alcance, "curve.grossura" => v.Curve.Grossura,
                "stir_seconds" => v.StirSeconds, "warn_seconds" => v.WarnSeconds, "strike_seconds" => v.StrikeSeconds, "recover_seconds" => v.RecoverSeconds, "return_speed" => v.ReturnSpeed,
                "shell.largura" => t.Shell.Largura, "shell.altura" => t.Shell.Altura, "shell.placas" => t.Shell.Placas,
                "withdraw_seconds" => t.WithdrawSeconds, "peek_seconds" => t.PeekSeconds, "front_reduction" => t.FrontReduction,
                _ => 0,
            };
        }

        private void Set(string path, float x)
        {
            var v = ViperSettings.Current; var t = TurtleSettings.Current;
            switch (path)
            {
                case "curve.comprimento": v.Curve.Comprimento = x; break; case "curve.onda": v.Curve.Onda = x; break; case "curve.ondas": v.Curve.Ondas = x; break;
                case "curve.altura_s": v.Curve.AlturaS = x; break; case "curve.cabeca": v.Curve.Cabeca = x; break; case "curve.alcance": v.Curve.Alcance = x; break;
                case "curve.grossura": v.Curve.Grossura = x; break;
                case "stir_seconds": v.StirSeconds = x; break; case "warn_seconds": v.WarnSeconds = x; break; case "strike_seconds": v.StrikeSeconds = x; break;
                case "recover_seconds": v.RecoverSeconds = x; break; case "return_speed": v.ReturnSpeed = x; break;
                case "shell.largura": t.Shell.Largura = x; break; case "shell.altura": t.Shell.Altura = x; break; case "shell.placas": t.Shell.Placas = Mathf.RoundToInt(x); break;
                case "withdraw_seconds": t.WithdrawSeconds = x; break; case "peek_seconds": t.PeekSeconds = x; break; case "front_reduction": t.FrontReduction = x; break;
            }
        }

        /// <summary>Writes the page's numbers into its JSON, keeping everything else in the file (the <c>_doc</c> included).</summary>
        public bool Save()
        {
            string file = Path;
            var root = JsonNode.Parse(Godot.FileAccess.GetFileAsString(file)) as JsonObject;
            if (root == null) { _note = "Não consegui ler o JSON."; return false; }
            foreach (var k in Knobs)
            {
                JsonObject at = root; string key = k.Path;
                int dot = key.IndexOf('.');
                if (dot > 0) { at = root[key[..dot]] as JsonObject ?? new JsonObject(); root[key[..dot]] = at; key = key[(dot + 1)..]; }
                float x = Get(k.Path);
                at[key] = k.Path == "shell.placas" ? JsonValue.Create(Mathf.RoundToInt(x)) : JsonValue.Create(System.Math.Round((double)x, 3));
            }
            var opts = new JsonSerializerOptions { WriteIndented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };
            using var f = Godot.FileAccess.Open(file, Godot.FileAccess.ModeFlags.Write);
            if (f == null) { _note = "Não consegui gravar o JSON (arquivo só de leitura?)."; return false; }
            f.StoreString(root.ToJsonString(opts) + "\n");
            f.Close();
            if (Page == 1) _viperStamp = Godot.FileAccess.GetModifiedTime(file); else _turtleStamp = Godot.FileAccess.GetModifiedTime(file);
            _note = $"Gravado em {file.Replace("res://", "")}.";
            return true;
        }

        private void Text(string t, Vector2 at, int size = 8, string col = "#ece5d0")
        {
            var font = ThemeDB.FallbackFont;
            DrawStringOutline(font, at, t, HorizontalAlignment.Left, -1, size, 3, new Color("#16140f"));
            DrawString(font, at, t, HorizontalAlignment.Left, -1, size, new Color(col));
        }

        /// <inheritdoc />
        public override void _Draw()
        {
            DrawRect(new Rect2(0, 0, 640, 360), new Color(Page == 2 ? "#4c6440" : "#56703f"));
            Text("1 faisão · 2 víbora · 3 tartaruga · F volta aos elementos", new Vector2(360, 16), 8, "#a39e8c");
            switch (Page)
            {
                case 1: DrawViper(); break;
                case 2: DrawTurtle(); break;
                default: DrawPheasant(); break;
            }
        }

        private void DrawPheasant()
        {
            Text("FAUNA — Faisão (T08a)", new Vector2(10, 16), 11, "#ffd166");
            var fases = new (FaisaoFase F, string Name, float H)[] { (FaisaoFase.Bicando, "bicando", 0), (FaisaoFase.Andando, "andando", 0), (FaisaoFase.Sentinela, "sentinela", 0),
                (FaisaoFase.Correndo, "correndo", 0), (FaisaoFase.Decolando, "decolando", 6), (FaisaoFase.Voando, "voando", 10) };
            for (int row = 0; row < 2; row++)
                for (int i = 0; i < fases.Length; i++)
                {
                    var at = new Vector2(55 + i * 100, 120 + row * 110);
                    DrawSetTransform(at, 0, Vector2.One * 3);
                    FaisaoArt.Draw(this, new FaisaoPose { Fase = fases[i].F, Lado = 1, T = _t, Altura = fases[i].H, CaudaDeFogo = row == 1 });
                    DrawSetTransform(Vector2.Zero, 0, Vector2.One);
                    Text(fases[i].Name, at + new Vector2(-18, 18), 8);
                }
            Text("comum", new Vector2(10, 70), 9, "#a6f2e2"); Text("Cauda-de-Fogo (raro)", new Vector2(10, 180), 9, "#a6f2e2");
            Text("penacho e cabeça: src/Elements/Fauna/FaisaoArt.cs → Cabeca · asas: Asas · sombra: Sombra · cores: no topo", new Vector2(10, 300), 8);
            Text("tempo de fuga (sinal, corrida, voo), distância de alerta, tamanho do bando, chance do raro: assets/data/plains/plains_faisao.json", new Vector2(10, 314), 8);
            Text("comportamento: src/Creatures/PheasantFlockBrain.cs · bando e ave: src/Creatures/Pheasant.cs · onde nasce: pheasant_flock_chance em plains_worldgen.json", new Vector2(10, 328), 8);
            Text("na Planície: o raro é sorteado por BANDO (lugar + semente) — mapa de testes ou Inspeção para vê-lo sem procurar", new Vector2(10, 342), 8);
        }

        /// <summary>The viper's loop with its real times: basking 1 s → the grass stirs → the S (the tell) → the strike → the way back.</summary>
        public static (ViperState State, float K) ViperLoop(ViperSettings s, float t)
        {
            float[] d = { 1f, s.StirSeconds, s.WarnSeconds, s.StrikeSeconds, s.RecoverSeconds };
            ViperState[] st = { ViperState.Basking, ViperState.Stir, ViperState.Coiled, ViperState.Strike, ViperState.Return };
            float total = 0; foreach (var x in d) total += x;
            float u = Mathf.PosMod(t, total);
            for (int i = 0; i < d.Length; i++) { if (u < d[i]) return (st[i], u / Mathf.Max(0.001f, d[i])); u -= d[i]; }
            return (ViperState.Basking, 0);
        }

        private void DrawViper()
        {
            var s = ViperSettings.Current;
            Text("FAUNA — Víbora da Grama (T08b)", new Vector2(10, 16), 11, "#ffd166");
            var (st, k) = ViperLoop(s, _t);
            float strike = st == ViperState.Strike ? Mathf.Sin(Mathf.Pi * k) : 0;
            // the loop, big, on its stone with its grass
            for (int row = 0; row < 2; row++)
            {
                var at = new Vector2(120, 105 + row * 85);
                DrawSetTransform(at + new Vector2(-12, 6), 0, Vector2.One * 3);
                ViboraArt.PedraQuente(this, _t, true);
                DrawSetTransform(at + new Vector2(0, 18), 0, Vector2.One * 3);
                ViboraArt.Capim(this, _t, st is ViperState.Stir or ViperState.Coiled);
                float back = st == ViperState.Return ? (1 - k) * 8 : 0;
                DrawSetTransform(at + new Vector2(back * 3, 0), 0, Vector2.One * 3);
                ViboraArt.Draw(this, Viper.PoseOf(st, st == ViperState.Return ? Vector2.Left : Vector2.Right, _t, strike, row == 1));
                DrawSetTransform(Vector2.Zero, 0, Vector2.One);
                Text(row == 0 ? "comum" : "Víbora Jade (raro)", at + new Vector2(-100, -36), 9, "#a6f2e2");
            }
            string[] names = { "na pedra", "capim mexe", "enrolada em S (aviso)", "BOTE", "volta à pedra (abertura)" };
            Text($"agora: {names[(int)st switch { 0 => 0, 1 => 1, 2 => 2, 3 => 3, _ => 4 }]}", new Vector2(10, 262), 9, st == ViperState.Strike ? "#ff9a7a" : "#ece5d0");
            // the same at the game's size
            for (int i = 0; i < 5; i++)
            {
                var at = new Vector2(30 + i * 46, 292);
                ViperState fs = (ViperState)(i switch { 0 => 0, 1 => 1, 2 => 2, 3 => 3, _ => 4 });
                DrawSetTransform(at, 0, Vector2.One);
                ViboraArt.Draw(this, Viper.PoseOf(fs, Vector2.Right, _t, fs == ViperState.Strike ? 1 : 0, false));
                DrawSetTransform(Vector2.Zero, 0, Vector2.One);
            }
            Text("tamanho do jogo ↑", new Vector2(10, 312), 7, "#a39e8c");
            DrawKnobs(new Vector2(372, 40));
            Text("curva: src/Elements/Fauna/ViboraArt.cs → Espinha · cabeça: Cabeca · capim: Capim · pedra: PedraQuente · cores: no topo", new Vector2(10, 330), 7);
            Text("números (curva, aviso, bote, recuperação, veneno): assets/data/plains/plains_vibora.json · comportamento: src/Creatures/ViperBrain.cs", new Vector2(10, 342), 7);
            Text(_note, new Vector2(10, 354), 7, "#ffd166");
        }

        /// <summary>The turtle's loop with its real times: walking 2 s → withdrawn → peeking.</summary>
        public static (TurtleState State, float K) TurtleLoop(TurtleSettings s, float t)
        {
            float[] d = { 2f, s.WithdrawSeconds, s.PeekSeconds };
            TurtleState[] st = { TurtleState.Walk, TurtleState.Withdrawn, TurtleState.Peek };
            float total = d[0] + d[1] + d[2], u = Mathf.PosMod(t, total);
            for (int i = 0; i < 3; i++) { if (u < d[i]) return (st[i], u / Mathf.Max(0.001f, d[i])); u -= d[i]; }
            return (TurtleState.Walk, 0);
        }

        private void DrawTurtle()
        {
            var s = TurtleSettings.Current;
            Text("FAUNA — Tartaruga de Riacho (T08b)", new Vector2(10, 16), 11, "#ffd166");
            var (st, k) = TurtleLoop(s, _t);
            for (int row = 0; row < 2; row++)
            {
                var at = new Vector2(130, 110 + row * 85);
                DrawSetTransform(at, 0, Vector2.One * 4);
                TartarugaArt.Draw(this, Turtle.PoseOf(st, Vector2.Right, _t, st == TurtleState.Peek ? k : 1, st == TurtleState.Walk, row == 1, false));
                DrawSetTransform(Vector2.Zero, 0, Vector2.One);
                Text(row == 0 ? "comum" : "Musgo-Antigo (raro)", at + new Vector2(-110, -40), 9, "#a6f2e2");
            }
            string now = st switch { TurtleState.Withdrawn => $"recolhida: o casco fechado segura {s.FrontReduction:P0} de frente", TurtleState.Peek => "espiando: casco aberto (a abertura)", _ => "andando" };
            Text($"agora: {now}", new Vector2(10, 262), 9);
            var fases = new[] { TurtleState.Walk, TurtleState.Withdrawn, TurtleState.Peek };
            for (int i = 0; i < 3; i++)
            {
                DrawSetTransform(new Vector2(30 + i * 46, 292), 0, Vector2.One);
                TartarugaArt.Draw(this, Turtle.PoseOf(fases[i], Vector2.Right, _t, 0.5f, i == 0, false, false));
                DrawSetTransform(Vector2.Zero, 0, Vector2.One);
            }
            Text("tamanho do jogo ↑", new Vector2(10, 312), 7, "#a39e8c");
            DrawKnobs(new Vector2(372, 40));
            Text("casco: src/Elements/Fauna/TartarugaArt.cs → Casco · cabeça: Cabeca · patas: Pernas · musgo e erva: Musgo · cores: no topo", new Vector2(10, 330), 7);
            Text("números (casco, recolhida, espiando, redução frontal, erva): assets/data/plains/plains_tartaruga.json · comportamento: src/Creatures/TurtleBrain.cs", new Vector2(10, 342), 7);
            Text(_note, new Vector2(10, 354), 7, "#ffd166");
        }

        private void DrawKnobs(Vector2 at)
        {
            DrawRect(new Rect2(at - new Vector2(6, 14), new Vector2(266, 20 + Knobs.Length * 13)), new Color(0.05f, 0.06f, 0.05f, 0.8f));
            Text("↑↓ escolhe · ←→ muda · S grava · L relê", at, 8, "#a39e8c");
            for (int i = 0; i < Knobs.Length; i++)
            {
                bool sel = i == _sel;
                Text($"{(sel ? "▶ " : "  ")}{Knobs[i].Name}", at + new Vector2(0, 16 + i * 13), 8, sel ? "#ffd166" : "#ece5d0");
                Text($"{Get(Knobs[i].Path):0.###}", at + new Vector2(210, 16 + i * 13), 8, sel ? "#ffd166" : "#ece5d0");
            }
        }
    }
}
