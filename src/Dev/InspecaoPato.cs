using Godot;
using SpiritOfMurin.Creatures;
using SpiritOfMurin.Elements;

namespace SpiritOfMurin.Dev;

public partial class Inspecao
{
    public sealed partial class FaunaView
    {
        // T08h: the ducks' numbers on the Inspeção page (F → −)
        private static readonly Knob[] DuckKnobs =
        {
            new("ouve você andando (px)", "hear_walk", 5, 20, 300), new("ouve você agachado (px)", "hear_sneak", 5, 10, 200),
            new("alarme andando (px)", "alarm_walk", 5, 10, 250), new("alarme agachado (px)", "alarm_sneak", 2, 5, 150),
            new("sinal do sentinela (s)", "signal_seconds", 0.05f, 0.1f, 3), new("entre um e outro reagir (s)", "react_stagger", 0.02f, 0, 1),
            new("linha d'água no raso (px)", "shallow_sink_px", 1, 0, 8), new("linha d'água nadando (px)", "deep_sink_px", 1, 1, 12),
            new("tempo submerso (s)", "dive_seconds", 0.1f, 0.5f, 8), new("velocidade submerso (px/s)", "dive_speed", 2, 10, 120),
            new("insistir: distância (px)", "insist_radius", 5, 20, 250), new("insistir até voar (s)", "insist_seconds", 0.5f, 1, 20),
            new("nado fugindo (px/s)", "flee_swim_speed", 2, 10, 120), new("andar gingando (px/s)", "walk_speed", 1, 6, 80),
        };

        private float GetDuck(string path)
        {
            var s = DuckSettings.Current;
            return path switch
            {
                "hear_walk" => s.HearWalk, "hear_sneak" => s.HearSneak, "alarm_walk" => s.AlarmWalk, "alarm_sneak" => s.AlarmSneak,
                "signal_seconds" => s.SignalSeconds, "react_stagger" => s.ReactStagger, "shallow_sink_px" => s.ShallowSinkPx, "deep_sink_px" => s.DeepSinkPx,
                "dive_seconds" => s.DiveSeconds, "dive_speed" => s.DiveSpeed, "insist_radius" => s.InsistRadius, "insist_seconds" => s.InsistSeconds,
                "flee_swim_speed" => s.FleeSwimSpeed, "walk_speed" => s.WalkSpeed,
                _ => 0,
            };
        }

        private void SetDuck(string path, float x)
        {
            var s = DuckSettings.Current;
            switch (path)
            {
                case "hear_walk": s.HearWalk = x; break; case "hear_sneak": s.HearSneak = x; break; case "alarm_walk": s.AlarmWalk = x; break;
                case "alarm_sneak": s.AlarmSneak = x; break; case "signal_seconds": s.SignalSeconds = x; break; case "react_stagger": s.ReactStagger = x; break;
                case "shallow_sink_px": s.ShallowSinkPx = x; break; case "deep_sink_px": s.DeepSinkPx = x; break; case "dive_seconds": s.DiveSeconds = x; break;
                case "dive_speed": s.DiveSpeed = x; break; case "insist_radius": s.InsistRadius = x; break; case "insist_seconds": s.InsistSeconds = x; break;
                case "flee_swim_speed": s.FleeSwimSpeed = x; break; case "walk_speed": s.WalkSpeed = x; break;
            }
        }

        private static readonly Color WaterTop = new("#3b6a73"), WaterDeep = new("#22434e");

        // one pose of the duck at a scale, with its ground or its water
        private void DuckAt(Vector2 at, float scale, PatoFase f, bool jade, float sink, float alt = 0, bool wake = false)
        {
            if (sink > 0) DrawRect(new Rect2(at.X - 12 * scale, at.Y, 24 * scale, 6 * scale), sink >= DuckSettings.Current.DeepSinkPx ? WaterDeep : WaterTop);
            DrawSetTransform(at, 0, Vector2.One * scale);
            PatoArt.Draw(this, new PatoPose { Fase = f, Lado = 1, T = _t, Afunda = sink, Altura = alt, Jade = jade, Esteira = wake });
            DrawSetTransform(Vector2.Zero, 0, Vector2.One);
        }

        private void DrawDuck()
        {
            var s = DuckSettings.Current;
            Text("FAUNA — Pato (T08h) e o Pato-de-Jade (raro, 3% dos bandos)", new Vector2(10, 16), 11, "#ffd166");
            // the moment that matters: the head going up when it hears you, at the game's size and ×4
            bool up = Mathf.PosMod(_t, 3) > 1.5f;
            var f = up ? PatoFase.Alerta : (Mathf.PosMod(_t, 6) < 3 ? PatoFase.Comendo : PatoFase.Repouso);
            Text("o instante em que ele ouve você (1× e 4×):", new Vector2(10, 34), 8, up ? "#ffd166" : "#a39e8c");
            DuckAt(new Vector2(30, 70), 1, f, false, 0);
            DuckAt(new Vector2(60, 70), 1, PatoFase.Comendo, false, 0);
            DuckAt(new Vector2(130, 110), 4, f, false, 0);
            Text(up ? "ERGUE A CABEÇA" : "comendo / descansando", new Vector2(10, 126), 8, up ? "#ffd166" : "#ece5d0");
            // every pose, common and jade, ×2
            var poses = new (PatoFase F, float Sink, float Alt, bool Wake, string Name)[]
            {
                (PatoFase.Repouso, 0, 0, false, "repouso"), (PatoFase.Comendo, 0, 0, false, "comendo"), (PatoFase.Alerta, 0, 0, false, "alerta"),
                (PatoFase.Andando, 0, 0, false, "andando"), (PatoFase.Andando, s.ShallowSinkPx, 0, false, "no raso"), (PatoFase.Nadando, s.DeepSinkPx, 0, true, "nadando"),
                (PatoFase.Mergulho, s.DeepSinkPx, 0, false, "mergulho"), (PatoFase.Voando, 0, 10, false, "voando"),
            };
            for (int r = 0; r < 2; r++)
                for (int i = 0; i < poses.Length; i++)
                {
                    var p = poses[i];
                    var at = new Vector2(24 + i * 42, 176 + r * 62);
                    DuckAt(at, 2, p.F, r == 1, p.Sink, p.Alt, p.Wake);
                    if (r == 0) Text(p.Name, new Vector2(at.X - 18, at.Y + 22), 7, "#a39e8c");
                }
            Text("comum", new Vector2(342, 176), 7, "#a6f2e2"); Text("Pato-de-Jade", new Vector2(342, 238), 7, "#8ae6cc");
            DrawKnobs(new Vector2(372, 40));
            Text("bico (letras d), asas (j dobradas; Voo1/Voo2 abertas), cabeça que sobe (Alerta), cores (Paleta, PaletaJade, LinhaDagua): src/Elements/Fauna/PatoArt.cs", new Vector2(10, 306), 7);
            Text("linha d'água (shallow/deep_sink_px), distâncias de alerta (hear_*, alarm_*), tempo submerso (dive_seconds): assets/data/plains/plains_pato.json", new Vector2(10, 318), 7);
            Text("comportamento: src/Creatures/DuckFlockBrain.cs (bando) e Duck.cs · no jogo: src/Plains/PlainsGame.Ducks.cs · prancha: tools/pranchas/prancha_pato.py", new Vector2(10, 330), 7);
            Text("na Planície: um bando em cada lago com flock_chance; sempre um no lago do Mapa de testes", new Vector2(10, 342), 7);
            Text(_note, new Vector2(10, 354), 7, "#ffd166");
        }
    }
}
