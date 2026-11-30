using Godot;
using SpiritOfMurin.Creatures;
using SpiritOfMurin.Elements;

namespace SpiritOfMurin.Dev;

public partial class Inspecao
{
    public sealed partial class FaunaView
    {
        // T08e: the deer's numbers on the Inspeção page (F → 7)
        private float GetDeer(string path)
        {
            var s = DeerSettings.Current; var k = s.Shape;
            return path switch
            {
                "shape.corpo" => k.Corpo, "shape.perna" => k.Perna, "shape.pescoco" => k.Pescoco, "shape.cabeca" => k.Cabeca, "shape.galhada" => k.Galhada,
                "shape.pontas" => k.Pontas, "shape.filhote" => k.Filhote, "herd_min" => s.HerdMin, "herd_max" => s.HerdMax, "defenders_max" => s.DefendersMax,
                "notice_walk" => s.NoticeWalk, "relay_radius" => s.RelayRadius, "retreat_distance" => s.RetreatDistance, "safe_distance" => s.SafeDistance,
                "withdraw_delay" => s.WithdrawDelay, "threat_distance" => s.ThreatDistance, "warn_seconds" => s.WarnSeconds, "recover_seconds" => s.RecoverSeconds,
                _ => 0,
            };
        }

        private void SetDeer(string path, float x)
        {
            var s = DeerSettings.Current; var k = s.Shape;
            switch (path)
            {
                case "shape.corpo": k.Corpo = x; break; case "shape.perna": k.Perna = x; break; case "shape.pescoco": k.Pescoco = x; break;
                case "shape.cabeca": k.Cabeca = x; break; case "shape.galhada": k.Galhada = x; break; case "shape.pontas": k.Pontas = Mathf.Round(x); break;
                case "shape.filhote": k.Filhote = x; break;
                case "herd_min": s.HerdMin = Mathf.RoundToInt(x); break; case "herd_max": s.HerdMax = Mathf.RoundToInt(x); break; case "defenders_max": s.DefendersMax = Mathf.RoundToInt(x); break;
                case "notice_walk": s.NoticeWalk = x; break; case "relay_radius": s.RelayRadius = x; break; case "retreat_distance": s.RetreatDistance = x; break;
                case "safe_distance": s.SafeDistance = x; break; case "withdraw_delay": s.WithdrawDelay = x; break; case "threat_distance": s.ThreatDistance = x; break;
                case "warn_seconds": s.WarnSeconds = x; break; case "recover_seconds": s.RecoverSeconds = x; break;
            }
        }

        /// <summary>
        /// A role's loop on the deer page: the doe grazes, looks up, takes the alert and runs; the fawn grazes, trots after its
        /// mother, takes the alert and runs; the stag looks up, plants its hooves, announces the charge, charges, recovers and
        /// rejoins the herd (with the real warning and recovery times).
        /// </summary>
        public static (DeerState State, float K, float StateTime) DeerLoop(DeerRole role, DeerSettings s, float t)
        {
            (DeerState St, float D)[] seq = role switch
            {
                DeerRole.Stag => new[] { (DeerState.Look, 1.2f), (DeerState.Hold, 1.4f), (DeerState.Warn, s.WarnSeconds), (DeerState.Charge, s.ChargeDistance / Mathf.Max(1, s.ChargeSpeed)), (DeerState.Recover, s.RecoverSeconds), (DeerState.Withdraw, 1.0f) },
                DeerRole.Fawn => new[] { (DeerState.Graze, 1.6f), (DeerState.CatchUp, 1.0f), (DeerState.Alert, s.AlertSeconds), (DeerState.Flee, 1.4f), (DeerState.Rest, 1.0f) },
                _ => new[] { (DeerState.Graze, 2.0f), (DeerState.Look, 1.2f), (DeerState.Alert, s.AlertSeconds), (DeerState.Flee, 1.4f), (DeerState.Rest, 1.0f) },
            };
            float total = 0; foreach (var x in seq) total += x.D;
            float u = Mathf.PosMod(t, total);
            foreach (var (st, d) in seq) { if (u < d) return (st, u / Mathf.Max(0.001f, d), u); u -= d; }
            return (seq[0].St, 0, 0);
        }

        private void DrawDeer()
        {
            var s = DeerSettings.Current;
            Text("FAUNA — Cervos da Planície (T08e): fêmea, filhote, macho e o Cervo de Cristal", new Vector2(10, 16), 11, "#ffd166");
            var rows = new (DeerRole Role, bool Rare, string Name, (CervoFase F, string N)[] Poses)[]
            {
                (DeerRole.Doe, false, "Fêmea", new[] { (CervoFase.Pastando, "pasta"), (CervoFase.Olhando, "olha"), (CervoFase.Alerta, "alerta"), (CervoFase.Correndo, "foge"), (CervoFase.Deitado, "deitada") }),
                (DeerRole.Fawn, false, "Filhote", new[] { (CervoFase.Pastando, "pasta"), (CervoFase.Trotando, "alcança"), (CervoFase.Alerta, "alerta"), (CervoFase.Correndo, "foge"), (CervoFase.Deitado, "deitado") }),
                (DeerRole.Stag, false, "Macho", new[] { (CervoFase.Olhando, "olha"), (CervoFase.Firme, "DEFESA"), (CervoFase.Aviso, "AVISO"), (CervoFase.Investida, "investida"), (CervoFase.Recuperando, "abertura") }),
                (DeerRole.Stag, true, "Cervo de Cristal", new[] { (CervoFase.Olhando, "dia"), (CervoFase.Olhando, "entardecer"), (CervoFase.Firme, "defesa"), (CervoFase.Correndo, "foge"), (CervoFase.Pastando, "pasta") }),
            };
            float glow = 0.5f + 0.5f * Mathf.Sin(_t * 0.8f);
            for (int r = 0; r < rows.Length; r++)
            {
                var row = rows[r];
                float y = 74 + r * 62;
                var (st, k, stT) = DeerLoop(row.Role, s, _t + r * 0.7f);
                float dx = st switch { DeerState.Flee => 30 * k, DeerState.Charge => 30 * k, DeerState.Withdraw => 30 - 30 * k, DeerState.CatchUp => 14 * k, _ => st == DeerState.Recover ? 30 : 0 };
                Vector2 facing = st == DeerState.Withdraw ? Vector2.Left : Vector2.Right;
                bool moving = st is DeerState.Flee or DeerState.Charge or DeerState.Withdraw or DeerState.CatchUp;
                DrawSetTransform(new Vector2(40 + dx * 2, y), 0, Vector2.One * 2);
                CervoArt.Draw(this, Deer.PoseOf(row.Role, st, facing, _t, moving, row.Rare, row.Rare ? glow : 0, row.Rare, 0, 0, stT, s));
                DrawSetTransform(Vector2.Zero, 0, Vector2.One);
                Text(row.Name + (row.Rare ? " (1% por manada)" : ""), new Vector2(10, y - 44), 9, row.Rare ? "#8ff7e4" : "#a6f2e2");
                // the poses at the game's size
                for (int i = 0; i < row.Poses.Length; i++)
                {
                    var (f, n) = row.Poses[i];
                    var at = new Vector2(150 + i * 44, y);
                    bool dusk = row.Rare && i == 1;
                    DrawSetTransform(at, 0, Vector2.One);
                    CervoArt.Draw(this, new CervoPose
                    {
                        Papel = row.Role switch { DeerRole.Stag => CervoPapel.Macho, DeerRole.Fawn => CervoPapel.Filhote, _ => CervoPapel.Femea },
                        Fase = f, Lado = 1, T = _t, Cristal = row.Rare, Brilho = dusk ? glow : 0.2f, Entardecer = dusk, Aviso = f == CervoFase.Aviso ? Mathf.PosMod(_t, 1) : 0, Forma = s.Shape.ToForma(),
                    });
                    DrawSetTransform(Vector2.Zero, 0, Vector2.One);
                    Text(n, at + new Vector2(-10, 10), 7, f is CervoFase.Aviso or CervoFase.Firme ? "#ff9a7a" : "#a39e8c");
                }
            }
            DrawKnobs(new Vector2(372, 40));
            Text("fêmea: corpo/pernas/cabeça em src/Elements/Fauna/CervoArt.cs → Corpo, Pernas, Cabeca · filhote: shape.filhote, Manchas · macho: MachoEscala, Juba, Galhada", new Vector2(10, 318), 7);
            Text("cristal: cores Cristal, CristalBorda, Ki, KiNucleo, FiosDeKi · manada, alerta, fuga, defesa: assets/data/plains/plains_cervo.json · comportamento: DeerHerdBrain.cs", new Vector2(10, 330), 7);
            Text("bosque: plains_worldgen.json → grove; árvores com habitats.orvalho; chão e flores: src/Elements/Flora/OrvalhoArt.cs", new Vector2(10, 342), 7);
            Text(_note, new Vector2(10, 354), 7, "#ffd166");
        }
    }
}
