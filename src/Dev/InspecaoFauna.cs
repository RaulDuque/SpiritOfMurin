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
    /// The fauna view (T08a, T08b, T08c): one page per species, the drawing big and at the game's size, in every state, with
    /// the files to edit. On the viper's, the turtle's, the grasshopper's and the mantis's pages the encounter plays in a loop
    /// with its real times and the numbers can be changed live: ↑ / ↓ pick one, ← / → change it, <b>S</b> writes them to the
    /// JSON, <b>L</b> reads the JSON again (an edit made in the file shows by itself, checked twice a second).
    /// 1 / 2 / 3 / 4 / 5 change the page.
    /// </summary>
    public sealed partial class FaunaView : Node2D
    {
        /// <summary>The pages, by name (<c>--fauna=vibora</c>, <c>--fauna=gafanhoto</c>, <c>--fauna=louva</c>).</summary>
        public static readonly string[] Pages = { "faisao", "vibora", "tartaruga", "gafanhoto", "louva", "raposa", "cervo", "lobo", "falcao", "raros", "pato", "anatomia" };
        /// <summary>The page shown.</summary>
        public int Page;

        private float _t, _watch;
        private int _sel;
        private string _note = "";
        private ulong _viperStamp, _turtleStamp, _hopperStamp, _foxStamp, _deerStamp, _wolfStamp, _hawkStamp, _duckStamp;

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

        private static readonly Knob[] HopperKnobs =
        {
            new("corpo: comprimento", "shape.comprimento", 1, 8, 20), new("patas: coxa", "shape.coxa", 1, 2, 10), new("patas: lâmina", "shape.lamina", 1, 2, 10),
            new("patas: joelho ao dobrar", "shape.joelho", 1, 0, 8), new("sombra: largura", "shape.sombra", 1, 4, 20), new("tempo: dobra as patas (s)", "fold_seconds", 0.05f, 0.1f, 2),
            new("aviso: cabeça segue (fração)", "track_fraction", 0.05f, 0, 1), new("salto: tempo no ar (s)", "jump_seconds", 0.05f, 0.2f, 2), new("salto: altura (px)", "jump_height", 1, 2, 40),
            new("salto: alcance (px)", "jump_max", 5, 30, 200), new("errou: caído (s)", "stagger_seconds", 0.1f, 0.2f, 4), new("território (px)", "territory_radius", 5, 40, 300),
        };

        private static readonly Knob[] MantisKnobs =
        {
            new("pescoço: altura", "mantis_shape.pescoco", 1, 4, 14), new("braço: coxa", "mantis_shape.braco", 1, 3, 9), new("braço: lâmina", "mantis_shape.lamina", 1, 3, 10),
            new("asas na guarda", "mantis_shape.asa", 1, 0, 12), new("tempo: preparo do 1º (s)", "mantis.windup_seconds", 0.05f, 0.1f, 2), new("1º golpe: contato (s)", "mantis.strike1_active", 0.02f, 0.04f, 0.5f),
            new("1º golpe: alcance (px)", "mantis.strike1_reach", 1, 8, 50), new("pausa (s)", "mantis.pause_seconds", 0.05f, 0.1f, 2), new("2º golpe: contato (s)", "mantis.strike2_active", 0.02f, 0.04f, 0.5f),
            new("2º golpe: alcance (px)", "mantis.strike2_reach", 1, 8, 60), new("abertura (s)", "mantis.open_seconds", 0.1f, 0.2f, 4),
        };

        // T08d: the fox — the shape (snout, ears, tail, legs) and the times, distances and speeds of the hunt and the flight
        private static readonly RaposaFase[] FoxPoses = System.Enum.GetValues<RaposaFase>();
        private static readonly Knob[] FoxKnobs =
        {
            new("focinho", "shape.focinho", 1, 2, 8), new("orelhas", "shape.orelha", 1, 2, 7), new("cauda: comprimento", "shape.cauda", 1, 6, 18),
            new("cauda: grossura", "shape.cauda_grossura", 1, 2, 6), new("corpo", "shape.corpo", 1, 10, 20), new("pernas", "shape.perna", 1, 3, 7),
            new("percebe o coelho (px)", "prey_sense", 10, 60, 320), new("percebe você andando (px)", "notice_walk", 10, 40, 320), new("foge a (px)", "flee_at", 5, 30, 200),
            new("espreita (px/s)", "stalk_speed", 2, 8, 80), new("persegue (px/s)", "chase_speed", 5, 60, 240), new("foge (px/s)", "flee_speed", 5, 60, 240),
            new("território (px)", "territory_radius", 10, 80, 480), new("desiste após (s)", "chase_give_up_seconds", 0.25f, 0.5f, 10), new("fareja (s)", "sniff_seconds", 0.25f, 0.25f, 8),
        };

        // T08e: the deer — the shape (body, legs, neck, head, antlers, the fawn's size) and the herd's numbers
        private static readonly Knob[] DeerKnobs =
        {
            new("corpo", "shape.corpo", 1, 10, 24), new("pernas", "shape.perna", 1, 5, 14), new("pescoço", "shape.pescoco", 1, 3, 12),
            new("cabeça", "shape.cabeca", 1, 3, 8), new("galhada: altura", "shape.galhada", 1, 4, 16), new("galhada: pontas", "shape.pontas", 1, 1, 5),
            new("filhote: tamanho", "shape.filhote", 0.02f, 0.4f, 0.9f), new("manada: mínimo", "herd_min", 1, 4, 20), new("manada: máximo", "herd_max", 1, 4, 20),
            new("defensores: máximo", "defenders_max", 1, 1, 4), new("percebe você andando (px)", "notice_walk", 10, 60, 400), new("alerta passa a (px)", "relay_radius", 5, 20, 200),
            new("fuga: distância (px)", "retreat_distance", 10, 80, 600), new("segurança (px)", "safe_distance", 10, 80, 600), new("retirada após (s)", "withdraw_delay", 0.1f, 0, 6),
            new("ameaça a (px)", "threat_distance", 4, 30, 200), new("aviso da investida (s)", "warn_seconds", 0.05f, 0.2f, 2.5f), new("recuperação (s)", "recover_seconds", 0.1f, 0.3f, 4),
        };

        // T08f: the wolves — the shape (body, snout, ears, tail, legs, the alpha's size) and the pack's numbers
        private static readonly Knob[] WolfKnobs =
        {
            new("corpo", "shape.corpo", 1, 10, 24), new("focinho", "shape.focinho", 1, 2, 8), new("orelhas", "shape.orelha", 1, 2, 7),
            new("cauda", "shape.cauda", 1, 4, 16), new("pernas", "shape.perna", 1, 4, 12), new("Alfa: escala", "shape.alfa", 0.05f, 1, 1.8f),
            new("alcateia: mínimo", "pack_min", 1, 2, 12), new("alcateia: máximo", "pack_max", 1, 2, 12), new("cerco: raio (px)", "circle_radius", 4, 30, 160),
            new("percebe você andando (px)", "notice_walk", 10, 60, 400), new("aviso do bote (s)", "tell_seconds", 0.05f, 0.15f, 2), new("bote: alcance (px)", "lunge_distance", 4, 30, 200),
            new("abertura (s)", "recover_seconds", 0.1f, 0.2f, 3), new("intervalo entre botes (s)", "attack_cooldown", 0.1f, 0.5f, 6), new("recua: perdas (fração)", "retreat_losses", 0.05f, 0.1f, 1),
            new("recua: vida (fração)", "retreat_health", 0.05f, 0, 1), new("Alfa cobre o recuo (s)", "alpha_cover_seconds", 0.1f, 0, 6), new("uivo (s)", "howl_seconds", 0.1f, 0.2f, 4),
        };

        // T08g: the hawks — the shape (body, wings soaring and in the dive, tail, beak, talons, the shadow) and the hunt's numbers
        private static readonly Knob[] HawkKnobs =
        {
            new("corpo", "shape.corpo", 1, 4, 16), new("asa planando (meia)", "shape.asa", 1, 5, 20), new("asa no mergulho", "shape.asa_mergulho", 1, 1, 8),
            new("cauda", "shape.cauda", 1, 2, 10), new("bico", "shape.bico", 1, 1, 4), new("garras", "shape.garra", 1, 1, 4), new("sombra: largura", "shape.sombra", 1, 6, 30),
            new("altura (px)", "altitude", 4, 20, 160), new("círculo: raio (px)", "circle_radius", 5, 40, 300), new("círculo: graus/s", "circle_degrees", 2, 5, 120),
            new("aviso: guincho (s)", "tell_seconds", 0.05f, 0.15f, 2), new("rasante (px/s)", "dive_speed", 10, 80, 500), new("janela no chão (s)", "ground_seconds", 0.1f, 0.2f, 4),
            new("subida (s)", "climb_seconds", 0.1f, 0.3f, 4), new("avista coelho (px)", "spot_rabbit", 10, 60, 400), new("avista você (px)", "spot_player", 10, 0, 400),
            new("intervalo entre rasantes (s)", "dive_cooldown", 0.5f, 1, 20), new("alcançável até a altura (px)", "focus_max_height", 1, 2, 40),
        };

        private Knob[] Knobs => Page switch { 10 => DuckKnobs, 1 => ViperKnobs, 2 => TurtleKnobs, 3 => HopperKnobs, 5 => FoxKnobs, 6 => DeerKnobs, 7 => WolfKnobs, 8 => HawkKnobs, 9 => RareKnobs, _ => MantisKnobs };
        private string Path => Page switch { 10 => DuckSettings.DefaultPath, 1 => ViperSettings.DefaultPath, 2 => TurtleSettings.DefaultPath, 5 => FoxSettings.DefaultPath, 6 => DeerSettings.DefaultPath, 7 => WolfSettings.DefaultPath, 8 => HawkSettings.DefaultPath, _ => GrasshopperSettings.DefaultPath };

        /// <inheritdoc />
        public override void _Ready()
        {
            _viperStamp = Godot.FileAccess.GetModifiedTime(ViperSettings.DefaultPath);
            _turtleStamp = Godot.FileAccess.GetModifiedTime(TurtleSettings.DefaultPath);
            _hopperStamp = Godot.FileAccess.GetModifiedTime(GrasshopperSettings.DefaultPath);
            _foxStamp = Godot.FileAccess.GetModifiedTime(FoxSettings.DefaultPath);
            _deerStamp = Godot.FileAccess.GetModifiedTime(DeerSettings.DefaultPath);
            _wolfStamp = Godot.FileAccess.GetModifiedTime(WolfSettings.DefaultPath);
            _hawkStamp = Godot.FileAccess.GetModifiedTime(HawkSettings.DefaultPath);
            _duckStamp = Godot.FileAccess.GetModifiedTime(DuckSettings.DefaultPath);
        }

        /// <inheritdoc />
        public override void _Process(double delta)
        {
            if (Page == 11 && !_freezeAnatomy) _artTime += (float)delta * _rate;
            _t += (float)delta; _watch += (float)delta;
            if (_watch > 0.5f)
            {
                _watch = 0;
                // an edit made in the JSON shows by itself
                ulong v = Godot.FileAccess.GetModifiedTime(ViperSettings.DefaultPath), t = Godot.FileAccess.GetModifiedTime(TurtleSettings.DefaultPath), g = Godot.FileAccess.GetModifiedTime(GrasshopperSettings.DefaultPath);
                if (v != _viperStamp) { _viperStamp = v; ViperSettings.Reload(); _note = "plains_vibora.json mudou: relido."; }
                if (t != _turtleStamp) { _turtleStamp = t; TurtleSettings.Reload(); _note = "plains_tartaruga.json mudou: relido."; }
                if (g != _hopperStamp) { _hopperStamp = g; GrasshopperSettings.Reload(); _note = "plains_gafanhoto.json mudou: relido."; }
                ulong fx = Godot.FileAccess.GetModifiedTime(FoxSettings.DefaultPath);
                if (fx != _foxStamp) { _foxStamp = fx; FoxSettings.Reload(); _note = "plains_raposa.json mudou: relido."; }
                ulong dx = Godot.FileAccess.GetModifiedTime(DeerSettings.DefaultPath);
                if (dx != _deerStamp) { _deerStamp = dx; DeerSettings.Reload(); _note = "plains_cervo.json mudou: relido."; }
                ulong wx = Godot.FileAccess.GetModifiedTime(WolfSettings.DefaultPath);
                if (wx != _wolfStamp) { _wolfStamp = wx; WolfSettings.Reload(); _note = "plains_lobo.json mudou: relido."; }
                ulong hx = Godot.FileAccess.GetModifiedTime(HawkSettings.DefaultPath);
                if (hx != _hawkStamp) { _hawkStamp = hx; HawkSettings.Reload(); _note = "plains_falcao.json mudou: relido."; }
                ulong kx = Godot.FileAccess.GetModifiedTime(DuckSettings.DefaultPath);
                if (kx != _duckStamp) { _duckStamp = kx; DuckSettings.Reload(); _note = "plains_pato.json mudou: relido."; }
            }
            if (_rareStage != null) _rareStage.Visible = Page == 9; // T08i: the live rare ones only on their page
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
                case Godot.Key.Key4 when !echo: Page = 3; _sel = 0; return true;
                case Godot.Key.Key5 when !echo: Page = 4; _sel = 0; return true;
                case Godot.Key.Key6 when !echo: Page = 5; _sel = 0; return true;
                case Godot.Key.Key7 when !echo: Page = 6; _sel = 0; return true;
                case Godot.Key.Key8 when !echo: Page = 7; _sel = 0; return true;
                case Godot.Key.Key9 when !echo: Page = 8; _sel = 0; return true;
                case Godot.Key.Key0 when !echo: Page = 9; _sel = 0; return true;
                case Godot.Key.B when !echo: Page = 11; _sel = 0; return true;
                case Godot.Key.Minus when !echo: Page = 10; _sel = 0; return true; // T08h: the duck
            }
            if (Page == 11) return AnatomyKey(k,echo);
            if (Page == 0) return k is not (Godot.Key.F or Godot.Key.Escape);
            switch (k)
            {
                case Godot.Key.Up: _sel = (_sel + Knobs.Length - 1) % Knobs.Length; return true;
                case Godot.Key.Down: _sel = (_sel + 1) % Knobs.Length; return true;
                case Godot.Key.Left: Change(-1); return true;
                case Godot.Key.Right: Change(+1); return true;
                case Godot.Key.S when !echo: Save(); return true;
                case Godot.Key.L when !echo:
                    if (Page == 10) DuckSettings.Reload(); else if (Page == 1) ViperSettings.Reload(); else if (Page == 2) TurtleSettings.Reload(); else if (Page == 5) FoxSettings.Reload(); else if (Page == 6) DeerSettings.Reload(); else if (Page == 7) WolfSettings.Reload(); else if (Page == 8) HawkSettings.Reload(); else if (Page == 9) { LunarRabbitSettings.Reload(); IronBoarSettings.Reload(); FaunaSettings.Reload(); } else GrasshopperSettings.Reload();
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
            if (Page == 10) return GetDuck(path);
            if (Page == 6) return GetDeer(path);
            if (Page == 7) return GetWolf(path);
            if (Page == 8) return GetHawk(path);
            if (Page == 9) return GetRare(path);
            var v = ViperSettings.Current; var t = TurtleSettings.Current; var g = GrasshopperSettings.Current; var m = g.Mantis; var fs = FoxSettings.Current;
            return path switch
            {
                "shape.focinho" when Page == 5 => fs.Shape.Focinho, "shape.orelha" when Page == 5 => fs.Shape.Orelha, "shape.cauda" when Page == 5 => fs.Shape.Cauda,
                "shape.cauda_grossura" when Page == 5 => fs.Shape.CaudaGrossura, "shape.corpo" when Page == 5 => fs.Shape.Corpo, "shape.perna" when Page == 5 => fs.Shape.Perna,
                "prey_sense" => fs.PreySense, "notice_walk" => fs.NoticeWalk, "flee_at" => fs.FleeAt, "stalk_speed" => fs.StalkSpeed, "chase_speed" => fs.ChaseSpeed,
                "flee_speed" => fs.FleeSpeed, "territory_radius" when Page == 5 => fs.TerritoryRadius, "chase_give_up_seconds" => fs.ChaseGiveUpSeconds, "sniff_seconds" => fs.SniffSeconds,
                "curve.comprimento" => v.Curve.Comprimento, "curve.onda" => v.Curve.Onda, "curve.ondas" => v.Curve.Ondas, "curve.altura_s" => v.Curve.AlturaS,
                "curve.cabeca" => v.Curve.Cabeca, "curve.alcance" => v.Curve.Alcance, "curve.grossura" => v.Curve.Grossura,
                "stir_seconds" => v.StirSeconds, "warn_seconds" => v.WarnSeconds, "strike_seconds" => v.StrikeSeconds, "recover_seconds" => v.RecoverSeconds, "return_speed" => v.ReturnSpeed,
                "shell.largura" => t.Shell.Largura, "shell.altura" => t.Shell.Altura, "shell.placas" => t.Shell.Placas,
                "withdraw_seconds" => t.WithdrawSeconds, "peek_seconds" => t.PeekSeconds, "front_reduction" => t.FrontReduction,
                "shape.comprimento" => g.Shape.Comprimento, "shape.coxa" => g.Shape.Coxa, "shape.lamina" => g.Shape.Lamina, "shape.joelho" => g.Shape.Joelho, "shape.sombra" => g.Shape.Sombra,
                "fold_seconds" => g.FoldSeconds, "track_fraction" => g.TrackFraction, "jump_seconds" => g.JumpSeconds, "jump_height" => g.JumpHeight, "jump_max" => g.JumpMax,
                "stagger_seconds" => g.StaggerSeconds, "territory_radius" => g.TerritoryRadius,
                "mantis_shape.pescoco" => g.MantisShape.Pescoco, "mantis_shape.braco" => g.MantisShape.Braco, "mantis_shape.lamina" => g.MantisShape.Lamina, "mantis_shape.asa" => g.MantisShape.Asa,
                "mantis.windup_seconds" => m.WindupSeconds, "mantis.strike1_active" => m.Strike1Active, "mantis.strike1_reach" => m.Strike1Reach, "mantis.pause_seconds" => m.PauseSeconds,
                "mantis.strike2_active" => m.Strike2Active, "mantis.strike2_reach" => m.Strike2Reach, "mantis.open_seconds" => m.OpenSeconds,
                _ => 0,
            };
        }

        private void Set(string path, float x)
        {
            if (Page == 10) { SetDuck(path, x); return; }
            if (Page == 6) { SetDeer(path, x); return; }
            if (Page == 7) { SetWolf(path, x); return; }
            if (Page == 8) { SetHawk(path, x); return; }
            if (Page == 9) { SetRare(path, x); return; }
            var v = ViperSettings.Current; var t = TurtleSettings.Current; var g = GrasshopperSettings.Current; var m = g.Mantis; var fs = FoxSettings.Current;
            if (Page == 5)
            {
                switch (path)
                {
                    case "shape.focinho": fs.Shape.Focinho = x; break; case "shape.orelha": fs.Shape.Orelha = x; break; case "shape.cauda": fs.Shape.Cauda = x; break;
                    case "shape.cauda_grossura": fs.Shape.CaudaGrossura = x; break; case "shape.corpo": fs.Shape.Corpo = x; break; case "shape.perna": fs.Shape.Perna = x; break;
                    case "prey_sense": fs.PreySense = x; break; case "notice_walk": fs.NoticeWalk = x; break; case "flee_at": fs.FleeAt = x; break;
                    case "stalk_speed": fs.StalkSpeed = x; break; case "chase_speed": fs.ChaseSpeed = x; break; case "flee_speed": fs.FleeSpeed = x; break;
                    case "territory_radius": fs.TerritoryRadius = x; break; case "chase_give_up_seconds": fs.ChaseGiveUpSeconds = x; break; case "sniff_seconds": fs.SniffSeconds = x; break;
                }
                return;
            }
            switch (path)
            {
                case "curve.comprimento": v.Curve.Comprimento = x; break; case "curve.onda": v.Curve.Onda = x; break; case "curve.ondas": v.Curve.Ondas = x; break;
                case "curve.altura_s": v.Curve.AlturaS = x; break; case "curve.cabeca": v.Curve.Cabeca = x; break; case "curve.alcance": v.Curve.Alcance = x; break;
                case "curve.grossura": v.Curve.Grossura = x; break;
                case "stir_seconds": v.StirSeconds = x; break; case "warn_seconds": v.WarnSeconds = x; break; case "strike_seconds": v.StrikeSeconds = x; break;
                case "recover_seconds": v.RecoverSeconds = x; break; case "return_speed": v.ReturnSpeed = x; break;
                case "shell.largura": t.Shell.Largura = x; break; case "shell.altura": t.Shell.Altura = x; break; case "shell.placas": t.Shell.Placas = Mathf.RoundToInt(x); break;
                case "withdraw_seconds": t.WithdrawSeconds = x; break; case "peek_seconds": t.PeekSeconds = x; break; case "front_reduction": t.FrontReduction = x; break;
                case "shape.comprimento": g.Shape.Comprimento = x; break; case "shape.coxa": g.Shape.Coxa = x; break; case "shape.lamina": g.Shape.Lamina = x; break;
                case "shape.joelho": g.Shape.Joelho = x; break; case "shape.sombra": g.Shape.Sombra = x; break;
                case "fold_seconds": g.FoldSeconds = x; break; case "track_fraction": g.TrackFraction = x; break; case "jump_seconds": g.JumpSeconds = x; break;
                case "jump_height": g.JumpHeight = x; break; case "jump_max": g.JumpMax = x; break; case "stagger_seconds": g.StaggerSeconds = x; break; case "territory_radius": g.TerritoryRadius = x; break;
                case "mantis_shape.pescoco": g.MantisShape.Pescoco = x; break; case "mantis_shape.braco": g.MantisShape.Braco = x; break;
                case "mantis_shape.lamina": g.MantisShape.Lamina = x; break; case "mantis_shape.asa": g.MantisShape.Asa = x; break;
                case "mantis.windup_seconds": m.WindupSeconds = x; break; case "mantis.strike1_active": m.Strike1Active = x; break; case "mantis.strike1_reach": m.Strike1Reach = x; break;
                case "mantis.pause_seconds": m.PauseSeconds = x; break; case "mantis.strike2_active": m.Strike2Active = x; break; case "mantis.strike2_reach": m.Strike2Reach = x; break;
                case "mantis.open_seconds": m.OpenSeconds = x; break;
            }
        }

        private static readonly HashSet<string> Whole = new() { "shell.placas", "shape.pontas", "herd_min", "herd_max", "defenders_max", "pack_min", "pack_max" };

        /// <summary>Writes the page's numbers into its JSON, keeping everything else in the file (the <c>_doc</c> included).</summary>
        public bool Save()
        {
            if (Page == 9) return SaveRares(); // T08i: three files
            string file = Path;
            var root = JsonNode.Parse(Godot.FileAccess.GetFileAsString(file)) as JsonObject;
            if (root == null) { _note = "Não consegui ler o JSON."; return false; }
            foreach (var k in Knobs)
            {
                JsonObject at = root; string key = k.Path;
                int dot = key.IndexOf('.');
                if (dot > 0) { at = root[key[..dot]] as JsonObject ?? new JsonObject(); root[key[..dot]] = at; key = key[(dot + 1)..]; }
                float x = Get(k.Path);
                at[key] = Whole.Contains(k.Path) ? JsonValue.Create(Mathf.RoundToInt(x)) : JsonValue.Create(System.Math.Round((double)x, 3));
            }
            var opts = new JsonSerializerOptions { WriteIndented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };
            using var f = Godot.FileAccess.Open(file, Godot.FileAccess.ModeFlags.Write);
            if (f == null) { _note = "Não consegui gravar o JSON (arquivo só de leitura?)."; return false; }
            f.StoreString(root.ToJsonString(opts) + "\n");
            f.Close();
            ulong stamp = Godot.FileAccess.GetModifiedTime(file);
            if (Page == 10) _duckStamp = stamp; else if (Page == 1) _viperStamp = stamp; else if (Page == 2) _turtleStamp = stamp; else if (Page == 5) _foxStamp = stamp; else if (Page == 6) _deerStamp = stamp; else if (Page == 7) _wolfStamp = stamp; else if (Page == 8) _hawkStamp = stamp; else _hopperStamp = stamp;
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
            DrawRect(new Rect2(0, 0, 640, 360), new Color(Page == 2 ? "#4c6440" : Page >= 3 ? "#4c5a3e" : "#56703f"));
            Text("1 faisão · 2 víbora · 3 tartaruga · 4 gafanhoto · 5 louva · 6 raposa · 7 cervo · 8 lobo · 9 falcão · 0 raros · − pato · B anatomia · F volta", new Vector2(10, 27), 7, "#ddd8c6");
            switch (Page)
            {
                case 1: DrawViper(); break;
                case 2: DrawTurtle(); break;
                case 3: DrawHopper(); break;
                case 4: DrawMantis(); break;
                case 5: DrawFox(); break;
                case 6: DrawDeer(); break;
                case 7: DrawWolf(); break;
                case 8: DrawHawk(); break;
                case 9: DrawRares(); break;
                case 11: DrawAnatomy(); break;
                case 10: DrawDuck(); break;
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
                    DrawSetTransform(at, 0, Vector2.One * 1.45f);
                    FaisaoArt.Draw(this, new FaisaoPose { Fase = fases[i].F, Lado = 1, T = _t, Altura = fases[i].H, CaudaDeFogo = row == 1 });
                    DrawSetTransform(Vector2.Zero, 0, Vector2.One);
                    Text(fases[i].Name, at + new Vector2(-18, 18), 8);
                }
            Text("comum", new Vector2(10, 70), 9, "#a6f2e2"); Text("Cauda-de-Fogo (raro)", new Vector2(10, 180), 9, "#a6f2e2");
            Text("penacho e cabeça: src/Elements/Fauna/AveArt.cs → Head · asas: Wing · sombra: FaisaoArt · cores: FaunaPixel", new Vector2(10, 300), 8);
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
                var at = new Vector2(164, 105 + row * 85);
                DrawSetTransform(at + new Vector2(-12, 6), 0, Vector2.One * 2);
                ViboraArt.PedraQuente(this, _t, true);
                DrawSetTransform(at + new Vector2(0, 18), 0, Vector2.One * 2);
                ViboraArt.Capim(this, _t, st is ViperState.Stir or ViperState.Coiled);
                float back = st == ViperState.Return ? (1 - k) * 8 : 0;
                DrawSetTransform(at + new Vector2(back * 2, 0), 0, Vector2.One * 2);
                var pose = Viper.PoseOf(st, st == ViperState.Return ? Vector2.Left : Vector2.Right, _t, strike, row == 1);
                pose.Travel = st == ViperState.Return ? k * 8 : 0;
                pose.QuietClock = _t;
                pose.RestShape = row == 0 ? 2 : 3;
                ViboraArt.Draw(this, pose);
                DrawSetTransform(Vector2.Zero, 0, Vector2.One);
                Text(row == 0 ? "comum" : "Víbora Jade (raro)", at + new Vector2(-100, -36), 9, "#a6f2e2");
            }
            string[] names = { "na pedra", "capim mexe", "enrolada em S (aviso)", "BOTE", "volta à pedra (abertura)" };
            Text($"agora: {names[(int)st switch { 0 => 0, 1 => 1, 2 => 2, 3 => 3, _ => 4 }]}", new Vector2(10, 262), 9, st == ViperState.Strike ? "#ff9a7a" : "#ece5d0");
            // the same at the game's size
            for (int i = 0; i < 5; i++)
            {
                var at = new Vector2(65 + i * 82, 292);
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
                DrawSetTransform(at, 0, Vector2.One * 2);
                TartarugaArt.Draw(this, Turtle.PoseOf(st, Vector2.Right, _t, st == TurtleState.Peek ? k : 1, st == TurtleState.Walk, row == 1, false));
                DrawSetTransform(Vector2.Zero, 0, Vector2.One);
                Text(row == 0 ? "comum" : "Musgo-Antigo (raro)", at + new Vector2(72, -38), 9, "#a6f2e2");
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

        /// <summary>
        /// The grasshopper's loop with its real times: at rest 1 s → folding (the tell; the spot fixed after the track
        /// fraction) → the jump → tipped over (the opening) → two hops back. K is 0–1 inside the state.
        /// </summary>
        public static (GrasshopperState State, float K) HopperLoop(GrasshopperSettings s, float t)
        {
            float[] d = { 1f, s.FoldSeconds, s.JumpSeconds, s.StaggerSeconds, s.HopSeconds * 2 };
            GrasshopperState[] st = { GrasshopperState.Rest, GrasshopperState.Fold, GrasshopperState.Jump, GrasshopperState.Stagger, GrasshopperState.Return };
            float total = 0; foreach (var x in d) total += x;
            float u = Mathf.PosMod(t, total);
            for (int i = 0; i < d.Length; i++) { if (u < d[i]) return (st[i], u / Mathf.Max(0.001f, d[i])); u -= d[i]; }
            return (GrasshopperState.Rest, 0);
        }

        private void DrawHopper()
        {
            var s = GrasshopperSettings.Current;
            Text("FAUNA — Gafanhoto-Lâmina (T08c)", new Vector2(10, 16), 11, "#ffd166");
            var (st, k) = HopperLoop(s, _t);
            // the loop at ×2: from the tuft (left) to the landing (right) and the hops back; the shadow on the ground line
            Vector2 tuft = new(40, 170);
            const float Dist = 75; // local px of the jump drawn here (×2)
            float x = st switch { GrasshopperState.Jump => Dist * k, GrasshopperState.Stagger => Dist, GrasshopperState.Return => Dist * (1 - k), _ => 0 };
            float h = st == GrasshopperState.Jump ? 4 * s.JumpHeight * k * (1 - k) : st == GrasshopperState.Return ? 4 * s.JumpHeight * 0.3f * Mathf.PosMod(k * 2, 1) * (1 - Mathf.PosMod(k * 2, 1)) : 0;
            float fold = st == GrasshopperState.Fold ? Mathf.Clamp(k / Mathf.Max(0.01f, s.TrackFraction), 0, 1) : 0;
            bool fixedSpot = st == GrasshopperState.Jump || st == GrasshopperState.Fold && k >= s.TrackFraction;
            DrawSetTransform(tuft, 0, Vector2.One * 2);
            GafanhotoArt.Touceira(this, st == GrasshopperState.Fold ? Mathf.Round(Mathf.Sin(_t * 20)) : 0, false);
            DrawSetTransform(tuft + new Vector2(x * 2, 0), 0, Vector2.One * 2);
            GafanhotoArt.Draw(this, Grasshopper.PoseOf(st, st == GrasshopperState.Return ? Vector2.Left : Vector2.Right, _t, fold, fixedSpot, h));
            DrawSetTransform(Vector2.Zero, 0, Vector2.One);
            if (st is GrasshopperState.Rest or GrasshopperState.Fold) { DrawSetTransform(tuft, 0, Vector2.One * 2); GafanhotoArt.Touceira(this, 0, true); DrawSetTransform(Vector2.Zero, 0, Vector2.One); }
            Text("comum", new Vector2(10, 70), 9, "#a6f2e2");
            string now = st switch
            {
                GrasshopperState.Fold => fixedSpot ? "PONTO FIXADO (brilho nas lâminas): saia da linha" : "dobra as patas (a cabeça ainda segue você)",
                GrasshopperState.Jump => "no ar: a sombra mostra a linha do salto",
                GrasshopperState.Stagger => "errou: caído de lado (a abertura)",
                GrasshopperState.Return => "volta ao tufo em saltinhos",
                _ => "no tufo",
            };
            Text($"agora: {now}", new Vector2(10, 222), 9, st == GrasshopperState.Fold && fixedSpot ? "#ff9a7a" : "#ece5d0");
            // every pose at the game's size
            var poses = new (GrasshopperState S, float F, bool Fx, float H)[] { (GrasshopperState.Rest, 0, false, 0), (GrasshopperState.Fold, 0.5f, false, 0), (GrasshopperState.Fold, 1, true, 0),
                (GrasshopperState.Jump, 1, true, 12), (GrasshopperState.Settle, 0, false, 0), (GrasshopperState.Stagger, 0, false, 0), (GrasshopperState.Dead, 0, false, 0) };
            for (int i = 0; i < poses.Length; i++)
            {
                DrawSetTransform(new Vector2(24 + i * 36, 268), 0, Vector2.One);
                GafanhotoArt.Draw(this, Grasshopper.PoseOf(poses[i].S, Vector2.Right, _t, poses[i].F, poses[i].Fx, poses[i].H));
                DrawSetTransform(Vector2.Zero, 0, Vector2.One);
            }
            Text("tamanho do jogo ↑ (repouso, dobra, fixado, no ar, pouso, errou, abatido)", new Vector2(10, 288), 7, "#a39e8c");
            DrawKnobs(new Vector2(372, 40));
            Text("patas e lâminas: src/Elements/Fauna/GafanhotoArt.cs → Pernas, Lamina · sombra do salto: Sombra · asas: Asas · tufo: Touceira · cores: no topo", new Vector2(10, 318), 7);
            Text("tempos, salto, território, alerta: assets/data/plains/plains_gafanhoto.json · comportamento: src/Creatures/GrasshopperBrain.cs · corpo: Grasshopper.cs", new Vector2(10, 330), 7);
            Text("na Planície: tufos do capim dos arbustos (grasshopper_chance em plains_worldgen.json); 5% deles são o Louva-a-Deus Jade (página 5)", new Vector2(10, 342), 7);
            Text(_note, new Vector2(10, 354), 7, "#ffd166");
        }

        /// <summary>The mantis's loop with its real times: guard 1 s → windup → 1st strike → the pause → 2nd strike → the opening.</summary>
        public static (MantisState State, float K) MantisLoop(MantisSettings s, float t)
        {
            float[] d = { 1f, s.WindupSeconds, s.Strike1Out + s.Strike1Active, s.PauseSeconds, s.Strike2Out + s.Strike2Active, s.OpenSeconds };
            MantisState[] st = { MantisState.Guard, MantisState.Windup, MantisState.Strike1, MantisState.Pause, MantisState.Strike2, MantisState.Open };
            float total = 0; foreach (var x in d) total += x;
            float u = Mathf.PosMod(t, total);
            for (int i = 0; i < d.Length; i++) { if (u < d[i]) return (st[i], u); u -= d[i]; }
            return (MantisState.Guard, 0);
        }

        private void DrawMantis()
        {
            var g = GrasshopperSettings.Current; var s = g.Mantis;
            Text("FAUNA — Louva-a-Deus Jade (T08c, o raro do gafanhoto)", new Vector2(10, 16), 11, "#ffd166");
            var (st, u) = MantisLoop(s, _t);
            float outK = st == MantisState.Strike1 ? Mathf.Clamp(u / Mathf.Max(0.01f, s.Strike1Out), 0, 1) : st == MantisState.Strike2 ? Mathf.Clamp(u / Mathf.Max(0.01f, s.Strike2Out), 0, 1) : 0;
            bool live = st == MantisState.Strike1 ? u >= s.Strike1Out : st == MantisState.Strike2 && u >= s.Strike2Out;
            var at = new Vector2(110, 175);
            DrawSetTransform(at, 0, Vector2.One * 4);
            LouvaDeusArt.Draw(this, Mantis.PoseOf(st, Vector2.Right, _t, outK));
            DrawSetTransform(Vector2.Zero, 0, Vector2.One);
            if (live) // the contact: the strike's reach, at the game's scale ×4
            {
                float reach = st == MantisState.Strike2 ? s.Strike2Reach : s.Strike1Reach;
                DrawLine(at + new Vector2(0, -20), at + new Vector2(reach * 4, -20), new Color("#ff9a7a"), 2);
                Text($"CONTATO ({reach:0} px)", at + new Vector2(reach * 4 - 50, -26), 8, "#ff9a7a");
            }
            string now = st switch
            {
                MantisState.Windup => "preparo: a lâmina vai sair", MantisState.Strike1 => "1º GOLPE", MantisState.Pause => "PAUSA: pata recolhida atrás da cabeça — vem o 2º",
                MantisState.Strike2 => "2º GOLPE (mais longo)", MantisState.Open => "ABERTURA: postura baixa, entre agora", _ => "guarda alta",
            };
            Text($"agora: {now}", new Vector2(10, 222), 9, st is MantisState.Strike1 or MantisState.Strike2 ? "#ff9a7a" : st == MantisState.Open ? "#a6f2e2" : "#ece5d0");
            var poses = new (MantisState S, float O)[] { (MantisState.Guard, 0), (MantisState.Strike1, 1), (MantisState.Pause, 0), (MantisState.Strike2, 1), (MantisState.Open, 0), (MantisState.Dead, 0) };
            for (int i = 0; i < poses.Length; i++)
            {
                DrawSetTransform(new Vector2(24 + i * 44, 268), 0, Vector2.One);
                LouvaDeusArt.Draw(this, Mantis.PoseOf(poses[i].S, Vector2.Right, _t, poses[i].O));
                DrawSetTransform(Vector2.Zero, 0, Vector2.One);
            }
            Text("tamanho do jogo ↑ (guarda, 1º golpe, pausa, 2º golpe, abertura, abatido)", new Vector2(10, 288), 7, "#a39e8c");
            DrawKnobs(new Vector2(372, 40));
            Text("lâminas de cada fase: src/Elements/Fauna/LouvaDeusArt.cs → Bracos · pescoço: Pescoco · asas da guarda: Asas · cores: no topo", new Vector2(10, 318), 7);
            Text("alcance de cada golpe, preparo, pausa, abertura, aparo: plains_gafanhoto.json → mantis · comportamento: src/Creatures/MantisBrain.cs", new Vector2(10, 330), 7);
            Text("o Aparo (U ou botão do meio) segura os dois golpes de frente: plains_fauna.json → parry_*", new Vector2(10, 342), 7);
            Text(_note, new Vector2(10, 354), 7, "#ffd166");
        }

        /// <summary>The fox's loop: sitting 1.2 s → listening → rising → stalking → the chase → the brake at the burrow → sniffing → the flight.</summary>
        public static (FoxState State, float K) FoxLoop(FoxSettings s, float t)
        {
            float[] d = { 1.2f, s.ListenSeconds, s.OrientSeconds, 1.6f, 1.0f, s.BrakeSeconds, 1.2f, 1.2f };
            FoxState[] st = { FoxState.Rest, FoxState.Listen, FoxState.Orient, FoxState.Stalk, FoxState.Chase, FoxState.Brake, FoxState.Sniff, FoxState.Flee };
            float total = 0; foreach (var x in d) total += x;
            float u = Mathf.PosMod(t, total);
            for (int i = 0; i < d.Length; i++) { if (u < d[i]) return (st[i], u / Mathf.Max(0.001f, d[i])); u -= d[i]; }
            return (FoxState.Rest, 0);
        }

        private void DrawFox()
        {
            var s = FoxSettings.Current;
            Text("FAUNA — Raposa Ruiva (T08d) e a Prateada (rara)", new Vector2(10, 16), 11, "#ffd166");
            var (st, k) = FoxLoop(s, _t);
            // where it is along the loop (×3): it creeps, runs, brakes, sniffs and runs off the other way
            float x = st switch { FoxState.Stalk => 12 * k, FoxState.Chase => 12 + 30 * k, FoxState.Brake => 42, FoxState.Sniff => 42, FoxState.Flee => 42 - 40 * k, _ => 0 };
            Vector2 facing = st == FoxState.Flee ? Vector2.Left : Vector2.Right;
            float flick = st == FoxState.Chase ? Mathf.Sin(_t * 3) : st == FoxState.Flee ? (Mathf.PosMod(_t, 0.7f) < 0.35f ? 1 : -1) : 0;
            for (int row = 0; row < 2; row++)
            {
                var at = new Vector2(60 + x * 3, 110 + row * 85);
                DrawSetTransform(at, 0, Vector2.One * 3);
                RaposaArt.Draw(this, Fox.PoseOf(st, facing, _t, flick, st == FoxState.Listen ? 1 : Mathf.Sin(_t * 0.9f) * 0.8f, st is FoxState.Stalk or FoxState.Chase or FoxState.Flee, row == 1));
                DrawSetTransform(Vector2.Zero, 0, Vector2.One);
                Text(row == 0 ? "Raposa Ruiva" : "Raposa Prateada (5%, rara)", new Vector2(10, at.Y - 50), 9, "#a6f2e2");
            }
            string now = st switch
            {
                FoxState.Rest => "sentada, as orelhas girando", FoxState.Listen => "ESCUTA: orelhas para o coelho", FoxState.Orient => "levanta e se orienta",
                FoxState.Stalk => "espreita: baixa e devagar", FoxState.Chase => "PERSEGUE: a cauda marca as viradas", FoxState.Brake => "freia na toca: o coelho chegou primeiro",
                FoxState.Sniff => "fareja o último ponto", FoxState.Flee => "FOGE de você em zigue-zague, cauda baixa", _ => "",
            };
            Text($"agora: {now}", new Vector2(10, 238), 9, st is FoxState.Chase or FoxState.Flee ? "#ff9a7a" : "#ece5d0");
            var poses = FoxPoses;
            for (int i = 0; i < poses.Length; i++)
            {
                DrawSetTransform(new Vector2(19 + i * 29, 280), 0, Vector2.One * .55f);
                RaposaArt.Draw(this, new RaposaPose { Fase = poses[i], Lado = 1, T = _t, Orelhas = poses[i] == RaposaFase.Escutando ? -1 : 0, Forma = s.Shape.ToForma() });
                DrawSetTransform(Vector2.Zero, 0, Vector2.One);
            }
            Text("12 poses · miniaturas em ordem de RaposaFase, da sentada à carcaça", new Vector2(10, 298), 7, "#a39e8c");
            DrawKnobs(new Vector2(372, 40));
            Text("focinho: src/Elements/Fauna/RaposaArt.cs → Cabeca · orelhas: Cabeca · cauda: Cauda · pernas: Pata · pelagem: FaunaPixel", new Vector2(10, 318), 7);
            Text("percepção, velocidades, território, horários, desistência: assets/data/plains/plains_raposa.json · comportamento: src/Creatures/FoxBrain.cs · corpo: Fox.cs", new Vector2(10, 330), 7);
            Text("na Planície: tocas na borda dos arbustos (fox_chance, fox_spacing_tiles em plains_worldgen.json); uma garantida nos Campos das Tocas", new Vector2(10, 342), 7);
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
