using Godot;
using SpiritOfMurin.Creatures;
using SpiritOfMurin.Elements;

namespace SpiritOfMurin.Dev;

public partial class Inspecao
{
    public sealed partial class FaunaView
    {
        // T08f: the wolves' numbers on the Inspeção page (F → 8)
        private float GetWolf(string path)
        {
            var s = WolfSettings.Current; var k = s.Shape;
            return path switch
            {
                "shape.corpo" => k.Corpo, "shape.focinho" => k.Focinho, "shape.orelha" => k.Orelha, "shape.cauda" => k.Cauda, "shape.perna" => k.Perna, "shape.alfa" => k.Alfa,
                "pack_min" => s.PackMin, "pack_max" => s.PackMax, "circle_radius" => s.CircleRadius, "notice_walk" => s.NoticeWalk, "tell_seconds" => s.TellSeconds,
                "lunge_distance" => s.LungeDistance, "recover_seconds" => s.RecoverSeconds, "attack_cooldown" => s.AttackCooldown, "retreat_losses" => s.RetreatLosses,
                "retreat_health" => s.RetreatHealth, "alpha_cover_seconds" => s.AlphaCoverSeconds, "howl_seconds" => s.HowlSeconds,
                _ => 0,
            };
        }

        private void SetWolf(string path, float x)
        {
            var s = WolfSettings.Current; var k = s.Shape;
            switch (path)
            {
                case "shape.corpo": k.Corpo = x; break; case "shape.focinho": k.Focinho = x; break; case "shape.orelha": k.Orelha = x; break;
                case "shape.cauda": k.Cauda = x; break; case "shape.perna": k.Perna = x; break; case "shape.alfa": k.Alfa = x; break;
                case "pack_min": s.PackMin = Mathf.RoundToInt(x); break; case "pack_max": s.PackMax = Mathf.RoundToInt(x); break;
                case "circle_radius": s.CircleRadius = x; break; case "notice_walk": s.NoticeWalk = x; break; case "tell_seconds": s.TellSeconds = x; break;
                case "lunge_distance": s.LungeDistance = x; break; case "recover_seconds": s.RecoverSeconds = x; break; case "attack_cooldown": s.AttackCooldown = x; break;
                case "retreat_losses": s.RetreatLosses = x; break; case "retreat_health": s.RetreatHealth = x; break; case "alpha_cover_seconds": s.AlphaCoverSeconds = x; break;
                case "howl_seconds": s.HowlSeconds = x; break;
            }
        }

        /// <summary>A wolf's loop on the wolf page: rest → sniff → alert → (the alpha howls) → the ring → the crouch with the ! → the bite → the opening → the retreat, with the real times.</summary>
        public static (WolfState State, float K, float StateTime) WolfLoop(bool alpha, WolfSettings s, float t)
        {
            (WolfState St, float D)[] seq = alpha
                ? new[] { (WolfState.Rest, 1.4f), (WolfState.Alert, s.AlertSeconds), (WolfState.Howl, s.HowlSeconds), (WolfState.Circle, 1.2f), (WolfState.Tell, s.TellSeconds), (WolfState.Lunge, s.LungeDistance / Mathf.Max(1, s.LungeSpeed)), (WolfState.Recover, s.RecoverSeconds), (WolfState.Cover, 1.0f), (WolfState.Retreat, 1.0f) }
                : new[] { (WolfState.Sniff, 1.4f), (WolfState.Alert, s.AlertSeconds), (WolfState.Circle, 1.2f), (WolfState.Feint, s.FeintSeconds), (WolfState.Tell, s.TellSeconds), (WolfState.Lunge, s.LungeDistance / Mathf.Max(1, s.LungeSpeed)), (WolfState.Recover, s.RecoverSeconds), (WolfState.Retreat, 1.0f) };
            float total = 0; foreach (var x in seq) total += x.D;
            float u = Mathf.PosMod(t, total);
            foreach (var (st, d) in seq) { if (u < d) return (st, u / Mathf.Max(0.001f, d), u); u -= d; }
            return (seq[0].St, 0, 0);
        }

        private void DrawWolf()
        {
            var s = WolfSettings.Current;
            Text("FAUNA — Lobos da Planície (T08f): negro, cinzento, o Alfa e o Alfa Carmesim", new Vector2(10, 16), 11, "#ffd166");
            var rows = new (bool Alpha, WolfCoat Coat, bool Rare, string Name)[] { (false, WolfCoat.Negro, false, "Lobo Negro"), (false, WolfCoat.Cinza, false, "Lobo Cinzento"), (true, WolfCoat.Negro, false, "Lobo Alfa"), (true, WolfCoat.Negro, true, "Alfa Carmesim (1% por alcateia)") };
            System.ReadOnlySpan<LoboFase> poses = [LoboFase.Deitado, LoboFase.Farejando, LoboFase.Alerta, LoboFase.Cercando,
                LoboFase.Agachado, LoboFase.Bote, LoboFase.Recuando, LoboFase.Uivando];
            for (int r = 0; r < rows.Length; r++)
            {
                var row = rows[r];
                float y = 94 + r * 69;
                var (st, k, stT) = WolfLoop(row.Alpha, s, _t + r * 0.6f);
                float dx = st switch { WolfState.Lunge => 26 * k, WolfState.Recover => 26, WolfState.Retreat => 26 - 26 * k, WolfState.Feint => 8 * Mathf.Sin(k * Mathf.Pi), _ => 0 };
                Vector2 facing = st == WolfState.Retreat ? Vector2.Left : Vector2.Right;
                DrawSetTransform(new Vector2(34 + dx, y - 6), 0, Vector2.One);
                LoboArt.Draw(this, Wolf.PoseOf(row.Alpha, row.Coat, row.Rare, st, facing, _t, st is WolfState.Retreat or WolfState.Lunge or WolfState.Circle or WolfState.Feint, 0, stT, s));
                DrawSetTransform(Vector2.Zero, 0, Vector2.One);
                Text(row.Name, new Vector2(10, y - 53), 9, row.Rare ? "#ff7a6a" : "#a6f2e2");
                for (int i = 0; i < poses.Length; i++)
                {
                    var at = new Vector2(124 + i % 4 * 68, y - (i < 4 ? 36 : 0));
                    DrawSetTransform(at, 0, Vector2.One);
                    LoboArt.Draw(this, new LoboPose
                    {
                        Papel = row.Alpha ? LoboPapel.Alfa : LoboPapel.Comum, Pelagem = row.Coat == WolfCoat.Cinza ? LoboPelagem.Cinza : LoboPelagem.Negro, Fase = poses[i], Progresso = poses[i] == LoboFase.Uivando ? .5f : .4f,
                        Lado = 1, T = _t, Carmesim = row.Rare, Marca = true, Aviso = Mathf.PosMod(_t / Mathf.Max(.05f, s.TellSeconds), 1), Forma = s.Shape.ToForma(),
                    });
                    DrawSetTransform(Vector2.Zero, 0, Vector2.One);
                }
            }
            DrawKnobs(new Vector2(372, 40));
            Text("Guardião B · ciclo à esquerda · acima: descanso, farejo, alerta, cerco · abaixo: aviso, bote, recuo e uivo", new Vector2(10, 318), 7);
            Text("LoboArt.cs → Corpo, Juba, Cabeca, Pata, Cauda · alcateia, cerco, bote, recuo: assets/data/plains/plains_lobo.json · comportamento: WolfPackBrain.cs", new Vector2(10, 330), 7);
            Text("território: plains_worldgen.json → wolf_den; chão, ossadas, garras: src/Elements/Rocks/EncostaArt.cs · o ! vermelho: AmeacaArt.cs", new Vector2(10, 342), 7);
            Text(_note, new Vector2(10, 354), 7, "#ffd166");
        }
    }
}
