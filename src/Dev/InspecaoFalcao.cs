using Godot;
using SpiritOfMurin.Creatures;
using SpiritOfMurin.Elements;

namespace SpiritOfMurin.Dev;

public partial class Inspecao
{
    public sealed partial class FaunaView
    {
        // T08g: the hawks' numbers on the Inspeção page (F → 9)
        private float GetHawk(string path)
        {
            var s = HawkSettings.Current; var k = s.Shape;
            return path switch
            {
                "shape.corpo" => k.Corpo, "shape.asa" => k.Asa, "shape.asa_mergulho" => k.AsaMergulho, "shape.cauda" => k.Cauda, "shape.bico" => k.Bico,
                "shape.garra" => k.Garra, "shape.sombra" => k.Sombra, "altitude" => s.Altitude, "circle_radius" => s.CircleRadius, "circle_degrees" => s.CircleDegrees,
                "tell_seconds" => s.TellSeconds, "dive_speed" => s.DiveSpeed, "ground_seconds" => s.GroundSeconds, "climb_seconds" => s.ClimbSeconds,
                "spot_rabbit" => s.SpotRabbit, "spot_player" => s.SpotPlayer, "dive_cooldown" => s.DiveCooldown, "focus_max_height" => s.FocusMaxHeight,
                _ => 0,
            };
        }

        private void SetHawk(string path, float x)
        {
            var s = HawkSettings.Current; var k = s.Shape;
            switch (path)
            {
                case "shape.corpo": k.Corpo = x; break; case "shape.asa": k.Asa = x; break; case "shape.asa_mergulho": k.AsaMergulho = x; break;
                case "shape.cauda": k.Cauda = x; break; case "shape.bico": k.Bico = x; break; case "shape.garra": k.Garra = x; break; case "shape.sombra": k.Sombra = x; break;
                case "altitude": s.Altitude = x; break; case "circle_radius": s.CircleRadius = x; break; case "circle_degrees": s.CircleDegrees = x; break;
                case "tell_seconds": s.TellSeconds = x; break; case "dive_speed": s.DiveSpeed = x; break; case "ground_seconds": s.GroundSeconds = x; break;
                case "climb_seconds": s.ClimbSeconds = x; break; case "spot_rabbit": s.SpotRabbit = x; break; case "spot_player": s.SpotPlayer = x; break;
                case "dive_cooldown": s.DiveCooldown = x; break; case "focus_max_height": s.FocusMaxHeight = x; break;
            }
        }

        /// <summary>The hawk's loop: circling → the screech (the !) → the dive → on the ground, wings open (the opening) → the climb, with the real times.</summary>
        public static (HawkState State, float K, float StateTime) HawkLoop(HawkSettings s, float t)
        {
            (HawkState St, float D)[] seq = { (HawkState.Soar, 1.8f), (HawkState.Spot, s.TellSeconds), (HawkState.Dive, Mathf.Max(s.DiveMinSeconds, 0.6f)), (HawkState.Ground, s.GroundSeconds), (HawkState.Climb, s.ClimbSeconds) };
            float total = 0; foreach (var x in seq) total += x.D;
            float u = Mathf.PosMod(t, total);
            foreach (var (st, d) in seq) { if (u < d) return (st, u / Mathf.Max(0.001f, d), u); u -= d; }
            return (HawkState.Soar, 0, 0);
        }

        private void DrawHawk()
        {
            var s = HawkSettings.Current;
            Text("FAUNA — Falcão-de-Vento (T08g) e o Falcão Asas-de-Nuvem (raro)", new Vector2(10, 16), 11, "#ffd166");
            var (st, k, stT) = HawkLoop(s, _t);
            // the loop at half its real height: the bird and its shadow on the ground line
            float alt = st switch { HawkState.Soar or HawkState.Spot => s.Altitude * 0.5f, HawkState.Dive => s.Altitude * 0.5f * (1 - k) * (1 - .3f*k), HawkState.Climb => s.Altitude * 0.5f * k * k, _ => 0 };
            float x = st switch { HawkState.Dive => 40 * k, HawkState.Ground => 40, HawkState.Climb => 40 + 20 * k, _ => 10 * Mathf.Sin(_t) };
            for (int row = 0; row < 2; row++)
            {
                var ground = new Vector2(70 + x * 2, 150 + row * 110);
                DrawLine(new Vector2(10, ground.Y + 2), new Vector2(360, ground.Y + 2), new Color(0, 0, 0, 0.2f));
                DrawSetTransform(ground, 0, Vector2.One * 1.22f);
                FalcaoArt.Draw(this, Hawk.PoseOf(st, Vector2.Right, _t, alt, row == 1, 0, stT, k) with { Altura = alt });
                DrawSetTransform(Vector2.Zero, 0, Vector2.One);
                Text(row == 0 ? "Falcão-de-Vento" : "Falcão Asas-de-Nuvem (1% por território)", new Vector2(10, ground.Y - 100), 9, row == 1 ? "#bfe6ff" : "#a6f2e2");
            }
            string now = st switch
            {
                HawkState.Soar => "circula alto: a sombra no chão mostra onde ele está", HawkState.Spot => "GUINCHO e ! vermelho: o ponto do mergulho trava no fim",
                HawkState.Dive => "RASANTE em linha reta: saia do ponto", HawkState.Ground => "NO CHÃO, asas abertas: a abertura (corte ou K)", HawkState.Climb => "sobe de volta", _ => "",
            };
            Text($"agora: {now}", new Vector2(10, 284), 9, st is HawkState.Spot or HawkState.Dive ? "#ff9a7a" : st == HawkState.Ground ? "#6fd8d2" : "#ece5d0");
            var poses = new (FalcaoFase F, float H)[] { (FalcaoFase.Planando, 20), (FalcaoFase.Guinchando, 20), (FalcaoFase.Mergulho, 8), (FalcaoFase.Pousado, 0), (FalcaoFase.Subindo, 6) };
            for (int i = 0; i < poses.Length; i++)
                for (int r = 0; r < 2; r++)
                {
                    DrawSetTransform(new Vector2(214 + i * 30, 70 + r * 44), 0, Vector2.One * .54f);
                    FalcaoArt.Draw(this, new FalcaoPose { Fase = poses[i].F, Lado = 1, T = _t, Altura = poses[i].H, AsasDeNuvem = r == 1, NaFase = Mathf.PosMod(_t,1.2f), Progresso = Mathf.PosMod(_t,1), Marca = true, Aviso = Mathf.PosMod(_t, 1), Forma = s.Shape.ToForma() });
                    DrawSetTransform(Vector2.Zero, 0, Vector2.One);
                }
            Text("tamanho do jogo: planando, guincho, rasante, no chão, subindo", new Vector2(200, 30), 7, "#a39e8c");
            DrawKnobs(new Vector2(372, 40));
            Text("corpo, asas (planando e no mergulho), cauda, bico, garras, sombra: src/Elements/Fauna/AveArt.cs → Hawk · sombra: FalcaoArt · cores: FaunaPixel · rastro: Rastro, RastroCor", new Vector2(10, 318), 7);
            Text("altura, círculo, aviso, rasante, janela no chão, alvos: assets/data/plains/plains_falcao.json · comportamento: src/Creatures/HawkBrain.cs · corpo: Hawk.cs", new Vector2(10, 330), 7);
            Text("na Planície: hawk_chance, hawk_spacing_tiles em plains_worldgen.json; um garantido sobre os Campos das Tocas", new Vector2(10, 342), 7);
            Text(_note, new Vector2(10, 354), 7, "#ffd166");
        }
    }
}
