using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Godot;
using SpiritOfMurin.Creatures;
using SpiritOfMurin.Game;
using SpiritOfMurin.Save;

namespace SpiritOfMurin.Plains;

/// <summary>
/// T08e: the Bosque do Orvalho and its deer in the game — where the grove goes (kept in the journey), the first time you walk
/// into it, the stags' charge and antlers, the words for a fallen deer and for its prints (read better with Rastreamento).
/// The herd itself: <c>src/Creatures/Deer.cs</c> and <c>DeerHerdBrain.cs</c>; the numbers: <c>plains_cervo.json</c>.
/// </summary>
public partial class PlainsGame
{
    private bool _groveAnnounced;
    private ulong _antlerToastAt;

    // the grove's place: the journey's own, or chosen now away from everything an older journey touched
    private void PlaceGrove(SaveData? d)
    {
        Vector2I? saved = d?.Grove is { Length: 2 } g ? new Vector2I(g[0], g[1]) : null;
        HashSet<Vector2I>? occupied = d == null || saved != null ? null : OccupiedTiles(d);
        Gen.PlaceGrove(saved, occupied == null ? null : t => occupied.Contains(t));
        _groveAnnounced = Clues.Any(c => c.Id == "bosque-orvalho");
    }

    private static readonly Regex TileInId = new(@"@(-?\d+),(-?\d+)", RegexOptions.Compiled);

    /// <summary>
    /// T08e: the tiles an older journey touched (what was collected, hunted, carved, cut, examined, marked, and its clues), so
    /// the grove never lands on them: a cut tree, a carcass or a map marker stays where the player left it.
    /// </summary>
    public HashSet<Vector2I> OccupiedTiles(SaveData d)
    {
        var set = new HashSet<Vector2I>();
        void Id(string id) { foreach (Match m in TileInId.Matches(id)) set.Add(new Vector2I(int.Parse(m.Groups[1].Value), int.Parse(m.Groups[2].Value))); }
        void Px(float x, float y) => set.Add(Gen.TileOfPixel(new Vector2(x, y)));
        foreach (var id in d.Collected) Id(id);
        foreach (var (id, at) in d.Dead) { Id(id); if (at is { Length: 2 }) Px(at[0], at[1]); }
        foreach (var id in d.PartsTaken) Id(id);
        foreach (var id in d.Trails) Id(id);
        foreach (var id in (d.Worked ?? new()).Keys) Id(id);
        foreach (var mk in d.Markers ?? new()) if (mk is { Length: 2 }) Px(mk[0], mk[1]);
        foreach (var c in d.Clues ?? new()) if (c?.At is { Length: 2 }) Px(c.At[0], c.At[1]);
        if (d.Spot is { Length: 2 }) Px(d.Spot[0], d.Spot[1]);
        return set;
    }

    // the first steps into the grove: its name, once, and a clue on the map
    private void UpdateGrove()
    {
        if (_groveAnnounced || Gen.GroveAnchor is null) return;
        var t = Gen.TileOfPixel(Player.GlobalPosition);
        if (Gen.GroveDistance(t.X, t.Y) > Gen.Settings.Grove.Radius - 0.5f) return;
        _groveAnnounced = true;
        Hud.Banner("Bosque do Orvalho", 2.2f);
        Hud.Toast(Bindings.F("Relva úmida e flores de orvalho: uma manada pasta nas clareiras. Com Shift você chega mais perto sem espantá-la."));
        AddClue("bosque-orvalho", "O Bosque do Orvalho: a árvore antiga na entrada, as flores úmidas e as clareiras de pastagem dos cervos.", Player.GlobalPosition, Gen.GrovePixel);
    }

    private void HookDeer(Deer d)
    {
        d.HitPlayer += _ => { Sfx?.Play("hurt"); Hud.Toast("A galhada acertou! Saia da linha quando ele abaixar a cabeça e raspar o casco."); };
        d.Deflected += OnAntlers;
    }

    // a blow turned by the antlers: the dry sound and the nudge of the boar's hide, its own words
    private void OnAntlers(Deer d)
    {
        Sfx?.Play("parry");
        Vector2 away = Player.GlobalPosition - d.GlobalPosition;
        if (away.LengthSquared() > 0.01f) Player.MoveAndCollide(away.Normalized() * FaunaSettings.Current.ParryNudgePx);
        ulong now = Time.GetTicksMsec();
        if (now - _antlerToastAt > 4000 || _antlerToastAt == 0) { _antlerToastAt = now; Hud.Toast("A galhada desvia o golpe de frente. Desvie da investida e acerte na recuperação."); }
    }

    private string DeerFellText(Deer d)
    {
        string what = d.Rare ? "chifre de cristal" : d.Role == DeerRole.Stag ? "galhada" : "";
        string name = d.DisplayName;
        return Bindings.F($"{name} (Nv {d.Level}) abatido. [use] na carcaça: couro{(d.Role == DeerRole.Fawn ? " pequeno" : "")}, carne{(what.Length > 0 ? " e " + what : "")}.");
    }

    // T08e: a deer's prints — small for a fawn, deep where a stag held its post; Rastreamento reads the herd and the turn
    private bool ExamineDeer(TrackPrint t, int g, IHittable? target, Vector2 at, (float Center, float Half) sector)
    {
        var deer = target as Deer;
        string age = t.Fresh ? (t.Age < 20 ? " Frescas: passou agora há pouco." : $" Deixadas há uns {Mathf.RoundToInt(t.Age / 10f) * 10} segundos.") : "";
        string first = t.Small ? "Pegadas pequenas de casco fendido: um filhote de cervo"
            : t.Deep ? "Pegadas de casco fendido, fundas e abertas: um cervo firmou os cascos aqui"
            : "Pegadas de casco fendido, finas, uma à frente da outra: cervo";
        string text = $"{first}.{age} Levam {TrackingRules.Words(sector, g)}.";
        if (g >= 1) text += $" O rastro termina a uns {Mathf.RoundToInt(at.DistanceTo(t.GlobalPosition) / 32f)} passos.";
        if (g >= 2)
        {
            string who = deer == null ? "cervo" : deer.Role switch { DeerRole.Stag => "macho com galhada", DeerRole.Fawn => "filhote", _ => "fêmea" };
            text += $" Pela marca: {who} de Nv {World.LevelOf("deer", t.CreatureId)}.";
            // Adepto: the herd's make-up, read from the crossing trails
            if (deer?.Herd.Brain is { } b)
            {
                int alive = b.Members.Count(m => m.Alive), stags = b.Stags.Count(), fawns = b.Members.Count(m => m.Alive && m.Role == DeerRole.Fawn);
                text += $" A manada: {alive} cervos, {stags} {(stags == 1 ? "macho" : "machos")} com galhada e {fawns} {(fawns == 1 ? "filhote" : "filhotes")}.";
            }
        }
        if (g >= 3 && t.Deep && deer?.Herd.Brain is { } hb)
            text += $" A trilha deste macho vira de volta: ele parou e se virou para enfrentar quem vinha, enquanto as fêmeas seguiram para {Compass(hb.ExitDir)}.";
        else if (g >= 3 && deer?.Herd.Brain is { Retreats: > 0 } rb)
            text += $" As trilhas se abrem em leque e se juntam de novo para {Compass(rb.ExitDir)}: a manada fugiu em grupo.";
        if (World.State.CarcassAt(t.CreatureId) != null) text += " (O animal já foi caçado.)";
        Hud.Toast(text);
        AddClue("rastro-" + t.TrailId, text, t.GlobalPosition, t.GlobalPosition + t.Dir * 200);
        if (t.CreatureId.Length > 0) SeenAnimals.Add(t.CreatureId);
        if (World.State.MarkTrailExamined(t.TrailId))
        {
            Practice("rastreamento", t.TrailId, TrackKind(t));
            GainXp(Data.Xp.TrailExamined, "pista nova");
        }
        return true;
    }
}
