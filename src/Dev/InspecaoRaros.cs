using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using Godot;
using SpiritOfMurin.Creatures;

namespace SpiritOfMurin.Dev;

public partial class Inspecao
{
    public sealed partial class FaunaView
    {
        // T08i: the rare ones — the Coelho Lunar and the Javali Casca-de-Ferro beside the common ones (live, calm) and the
        // Rastreamento grade 3 pulse; the numbers live in three files (plains_coelho.json, plains_javali.json, plains_fauna.json)
        private static readonly Knob[] RareKnobs =
        {
            new("Lunar: chance", "coelho:chance", 0.005f, 0, 0.5f), new("Lunar: ouve × ", "coelho:hear_mult", 0.05f, 1, 3), new("Lunar: alerta × ", "coelho:alert_mult", 0.05f, 0.1f, 1),
            new("Lunar: corrida × ", "coelho:dash_mult", 0.05f, 1, 3), new("Lunar: à noite × ", "coelho:night_dash_mult", 0.05f, 1, 2), new("Lunar: brilho de dia", "coelho:glow_day", 0.05f, 0, 1),
            new("Lunar: brilho à noite", "coelho:glow_night", 0.05f, 0, 1), new("Ferro: chance", "javali:chance", 0.005f, 0, 0.5f), new("Ferro: escala", "javali:scale", 0.05f, 1, 1.6f),
            new("Ferro: frente blindada (°)", "javali:front_arc_degrees", 5, 30, 240), new("Ferro: vida × ", "javali:health_mult", 0.1f, 1, 4), new("Ferro: investida × ", "javali:charge_speed_mult", 0.05f, 1, 2),
            new("Ki: alcance (px)", "qi:radius", 20, 100, 2000), new("Ki: intervalo (s)", "qi:interval_seconds", 0.5f, 1, 30), new("Ki: pulso (s)", "qi:pulse_seconds", 0.1f, 0.3f, 4),
            new("Ki: raio do pulso (px)", "qi:pulse_radius", 2, 16, 120), new("Ki: arco (°)", "qi:arc_degrees", 5, 10, 180), new("Ki: imprecisão (°)", "qi:direction_jitter_degrees", 1, 0, 90),
        };

        private Node2D? _rareStage;

        private float GetRare(string path)
        {
            var c = LunarRabbitSettings.Current; var j = IronBoarSettings.Current; var q = FaunaSettings.Current.QiSense;
            return path switch
            {
                "coelho:chance" => c.Chance, "coelho:hear_mult" => c.HearMult, "coelho:alert_mult" => c.AlertMult, "coelho:dash_mult" => c.DashMult,
                "coelho:night_dash_mult" => c.NightDashMult, "coelho:glow_day" => c.GlowDay, "coelho:glow_night" => c.GlowNight,
                "javali:chance" => j.Chance, "javali:scale" => j.Scale, "javali:front_arc_degrees" => j.FrontArcDegrees, "javali:health_mult" => j.HealthMult, "javali:charge_speed_mult" => j.ChargeSpeedMult,
                "qi:radius" => q.Radius, "qi:interval_seconds" => q.IntervalSeconds, "qi:pulse_seconds" => q.PulseSeconds, "qi:pulse_radius" => q.PulseRadius,
                "qi:arc_degrees" => q.ArcDegrees, "qi:direction_jitter_degrees" => q.DirectionJitterDegrees,
                _ => 0,
            };
        }

        private void SetRare(string path, float x)
        {
            var c = LunarRabbitSettings.Current; var j = IronBoarSettings.Current; var q = FaunaSettings.Current.QiSense;
            switch (path)
            {
                case "coelho:chance": c.Chance = x; break; case "coelho:hear_mult": c.HearMult = x; break; case "coelho:alert_mult": c.AlertMult = x; break;
                case "coelho:dash_mult": c.DashMult = x; break; case "coelho:night_dash_mult": c.NightDashMult = x; break; case "coelho:glow_day": c.GlowDay = x; break;
                case "coelho:glow_night": c.GlowNight = x; break;
                case "javali:chance": j.Chance = x; break; case "javali:scale": j.Scale = x; break; case "javali:front_arc_degrees": j.FrontArcDegrees = x; break;
                case "javali:health_mult": j.HealthMult = x; break; case "javali:charge_speed_mult": j.ChargeSpeedMult = x; break;
                case "qi:radius": q.Radius = x; break; case "qi:interval_seconds": q.IntervalSeconds = x; break; case "qi:pulse_seconds": q.PulseSeconds = x; break;
                case "qi:pulse_radius": q.PulseRadius = x; break; case "qi:arc_degrees": q.ArcDegrees = x; break; case "qi:direction_jitter_degrees": q.DirectionJitterDegrees = x; break;
            }
        }

        /// <summary>Writes the rare page's numbers into their three files, keeping everything else (the <c>_doc</c> included).</summary>
        private bool SaveRares()
        {
            var files = new (string File, string Prefix, string? Inner)[] { (LunarRabbitSettings.DefaultPath, "coelho:", null), (IronBoarSettings.DefaultPath, "javali:", null), (FaunaSettings.DefaultPath, "qi:", "qi_sense") };
            var opts = new JsonSerializerOptions { WriteIndented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };
            foreach (var (file, prefix, inner) in files)
            {
                if (JsonNode.Parse(Godot.FileAccess.GetFileAsString(file)) is not JsonObject root) { _note = $"Não consegui ler {file}."; return false; }
                JsonObject at = inner == null ? root : root[inner] as JsonObject ?? new JsonObject();
                if (inner != null) root[inner] = at;
                foreach (var k in RareKnobs)
                    if (k.Path.StartsWith(prefix)) at[k.Path[prefix.Length..]] = JsonValue.Create(System.Math.Round((double)GetRare(k.Path), 3));
                using var f = Godot.FileAccess.Open(file, Godot.FileAccess.ModeFlags.Write);
                if (f == null) { _note = $"Não consegui gravar {file}."; return false; }
                f.StoreString(root.ToJsonString(opts) + "\n");
            }
            _note = "Gravado em plains_coelho.json, plains_javali.json e plains_fauna.json (qi_sense).";
            return true;
        }

        // the four animals, live and calm (no one to hear), two by two, at twice the size
        private void EnsureRareStage()
        {
            if (_rareStage != null) { _rareStage.Visible = Page == 9; return; }
            if (Page != 9) return;
            _rareStage = new Node2D { Name = "Raros", Scale = Vector2.One * 2 };
            AddChild(_rareStage);
            var rt = new RabbitTuning(); var bt = new BoarTuning();
            for (int i = 0; i < 2; i++)
            {
                var hole = new Vector2(30 + i * 50, 48);
                _rareStage.AddChild(new Rabbit { CreatureId = $"inspecao#coelho#{i}", Tuning = i == 1 ? LunarRabbitSettings.Current.Apply(rt) : rt, Lunar = i == 1, Hour = () => _rareNight ? 22 : 12, BurrowAt = hole, Position = hole + new Vector2(8, 4), Variation = i, Name = $"Coelho_{i}" });
                var home = new Vector2(50 + i * 80, 120);
                _rareStage.AddChild(new Boar { CreatureId = $"inspecao#javali#{i}", Tuning = i == 1 ? IronBoarSettings.Current.Apply(bt) : bt, IronHide = i == 1, HomeAt = home, Position = home, Variation = 5 + i, Name = $"Javali_{i}" });
            }
        }

        private bool _rareNight;

        private void DrawRares()
        {
            EnsureRareStage();
            _rareNight = Mathf.PosMod(_t, 8) > 4; // the Lunar's glow: day 4 s, night 4 s
            Text("FAUNA — raros da T08i: Coelho Lunar e Javali Casca-de-Ferro (ao lado dos comuns) e o Rastreamento grau 3", new Vector2(10, 16), 11, "#ffd166");
            Text($"comum · Coelho Lunar ({(_rareNight ? "noite: brilho forte" : "dia: brilho fraco")})", new Vector2(20, 50), 8, "#a6f2e2");
            Text("comum · Javali Casca-de-Ferro (placas, cerdas, presa longa; frente blindada)", new Vector2(20, 186), 8, "#a6f2e2");
            // the Ki pulse, as the Rastreamento grade 3 shows it
            var q = FaunaSettings.Current.QiSense;
            float k = Mathf.PosMod(_t, Mathf.Max(0.5f, q.PulseSeconds) + 0.6f) / Mathf.Max(0.5f, q.PulseSeconds);
            if (k <= 1)
            {
                var at = new Vector2(300, 300); float r = 8 + (q.PulseRadius - 8) * k, a = -0.6f, arc = Mathf.DegToRad(q.ArcDegrees);
                var tint = new Color(q.Color);
                DrawArc(at, r, 0, Mathf.Tau, 40, new Color(tint, 0.22f * (1 - k)), 1);
                DrawArc(at, r, a - arc / 2, a + arc / 2, 12, new Color(tint, 0.75f * (1 - k)), 2);
            }
            Text("pulso de Ki (grau 3): o arco aponta o raro vivo mais perto", new Vector2(200, 352), 7, "#8ff7e4");
            DrawKnobs(new Vector2(372, 40));
            Text("Lunar: CoelhoArt.cs → Desenhar, FaunaPixel · plains_coelho.json · Ferro: JavaliArt.cs → Desenhar, Placa, FaunaPixel · plains_javali.json", new Vector2(10, 318), 7);
            Text("pulso: plains_fauna.json → qi_sense · comportamento: PlainsGame.Rare.cs, Rabbit.cs, Boar.cs (frente blindada em Hit)", new Vector2(10, 330), 7);
            Text(_note, new Vector2(10, 342), 7, "#ffd166");
        }
    }
}
