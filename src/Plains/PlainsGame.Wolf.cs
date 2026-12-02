using System.Linq;
using Godot;
using SpiritOfMurin.Creatures;
using SpiritOfMurin.Game;
using SpiritOfMurin.Save;

namespace SpiritOfMurin.Plains;

/// <summary>
/// T08f: the wolves in the game — where the Encosta Cinzenta goes (kept in the journey), the first steps into it, the bites
/// (parried or not), the words for a fallen wolf and for its prints (the ring read by Rastreamento); also the creator's
/// small decisions of 2026-11-30: the first sight of the Cervo de Cristal (a Livro page and a little XP, once), the push of a
/// cut that lands, and the bones of the Preparo de Caça.
/// </summary>
public partial class PlainsGame
{
    private bool _denAnnounced;
    private ulong _biteToastAt;

    // the territory's place: the journey's own, or chosen now (after the grove) away from what an older journey touched
    private void PlaceWolfDen(SaveData? d)
    {
        Vector2I? saved = d?.WolfDen is { Length: 2 } g ? new Vector2I(g[0], g[1]) : null;
        var occupied = d == null || saved != null ? null : OccupiedTiles(d);
        Gen.PlaceWolfDen(saved, occupied == null ? null : t => occupied.Contains(t));
        _denAnnounced = Clues.Any(c => c.Id == "encosta-cinzenta");
    }

    // the first steps into the territory, once; and the first sight of the Cervo de Cristal (decision A)
    private void UpdateWolves()
    {
        if (!_denAnnounced && Gen.DenAnchor != null)
        {
            var t = Gen.TileOfPixel(Player.GlobalPosition);
            if (Gen.DenDistance(t.X, t.Y) <= Gen.Settings.WolfDen.Radius - 0.5f)
            {
                _denAnnounced = true;
                Hud.Banner("Encosta Cinzenta", 2.2f);
                Hud.Toast(Bindings.F("Ossadas, marcas de garra, pegadas de lobo: o território da alcateia. Com Shift você observa de longe; perto demais, eles cercam."));
                AddClue("encosta-cinzenta", "A Encosta Cinzenta: o território da alcateia. Ossadas e marcas de garra na entrada.", Player.GlobalPosition, Gen.DenPixel);
            }
        }
        CheckCrystalDiscovery();
        CheckLunarDiscovery();
    }

    /// <summary>T08e decision A (2026-11-30): coming near the Cervo de Cristal for the first time gives a Livro page and a little XP, once per journey.</summary>
    private void CheckCrystalDiscovery()
    {
        if (Book.Any(b => b.Name == "Cervo de Cristal")) return;
        float r = DeerSettings.Current.DiscoverRadius;
        var rare = GetTree().Cached("deer").OfType<Deer>().FirstOrDefault(d => d.Rare && d.CanBeHit && d.GlobalPosition.DistanceTo(Player.GlobalPosition) <= r);
        if (rare == null) return;
        Book.Add(new SpiritOfMurin.Vale.BookEntry
        {
            Name = "Cervo de Cristal", Kind = "descoberta", State = "Vista",
            Where = "Visto de perto no Bosque do Orvalho: a galhada translúcida guarda Ki natural, que sobe em fios ao entardecer para quem para e observa. Um em cem rebanhos tem um.",
        });
        Hud.Banner("Cervo de Cristal", 2.6f);
        Hud.Toast(Bindings.F("Descoberta: o Cervo de Cristal. Uma página nova no Livro ([book])."), important: true);
        Sfx?.Play("learn");
        GainXp(DeerSettings.Current.DiscoverXp, "descoberta");
    }

    private void HookWolf(Wolf w)
    {
        w.BitPlayer += x =>
        {
            Sfx?.Play("hurt");
            ulong now = Time.GetTicksMsec();
            if (now - _biteToastAt > 5000 || _biteToastAt == 0) { _biteToastAt = now; Hud.Toast(Bindings.F(x.Alpha ? "O Alfa mordeu! Quando ele se agachar com o ! vermelho, saia da linha ou apare com [parry]." : "Mordida! O lobo se agacha com o ! vermelho antes do bote: saia da linha ou apare com [parry].")); }
        };
    }

    private string WolfFellText(Wolf w) => w.Pup
        ? Bindings.F($"{w.DisplayName} abatido. [use] na carcaça: um pouco de carne.")
        : Bindings.F($"{w.DisplayName} (Nv {w.Level}) abatido{(w.Rare ? "!" : ".")} [use] na carcaça: couro, carne e {(w.Rare ? "a presa sangrenta" : "as presas")}{(w.Rare ? " (o Couro Rúnico pede Esfolar Adepto, ou Iniciante com [ki])" : "")}.");

    /// <summary>The decision of 2026-11-30: a cut that lands pushes the animal back a little (a blow on a guard glances off and never comes here; never the turtle's shell).</summary>
    private void Knockback(IHittable h, Vector2 origin, float mult = 1)
    {
        float px = FaunaSettings.Current.HitKnockbackPx * Mathf.Max(0, mult); // T18b: the weapon's push (and the spear's sweep)
        // only a cut that landed comes here (one that met a guard glanced off before): the boar or the stag the cut itself
        // just set warning must still be pushed, so the guard is not looked at again
        if (px <= 0 || h is not CharacterBody2D body || h is Turtle or SpiritOfMurin.Dungeons.Sentinel) return; // T12: the stone statue is not pushed
        Vector2 away = body.GlobalPosition - origin;
        if (away.LengthSquared() < 0.01f) return;
        body.MoveAndCollide(away.Normalized() * px);
    }

    // T08f: a wolf's prints — the alpha's bigger and deeper; prints laid in the ring tell of the encirclement
    private bool ExamineWolf(TrackPrint t, int g, IHittable? target, Vector2 at, (float Center, float Half) sector)
    {
        var wolf = target as Wolf;
        bool alpha = t.Big || t.CreatureId.EndsWith("#0");
        string age = t.Fresh ? (t.Age < 20 ? " Frescas: passou agora há pouco." : $" Deixadas há uns {Mathf.RoundToInt(t.Age / 10f) * 10} segundos.") : " Antigas: o caminho de sempre da alcateia.";
        string first = alpha ? "Pegadas de lobo grandes e fundas, as almofadas abertas: o Alfa" : "Pegadas de lobo: quatro dedos com garras e uma almofada, mais largas que as da raposa";
        string text = $"{first}.{age} Levam {TrackingRules.Words(sector, g)}.";
        if (g >= 1) text += $" O rastro termina a uns {Mathf.RoundToInt(at.DistanceTo(t.GlobalPosition) / 32f)} passos.";
        if (g >= 2)
        {
            string kind = alpha ? "wolf_alpha" : "wolf";
            text += $" Pela marca: {(alpha ? "o Alfa" : "lobo")} de Nv {World.LevelOf(kind, t.CreatureId)}.";
            if (wolf?.Pack.Brain is { } b) text += $" Uma alcateia: {b.Alive.Count()} lobos{(b.Crimson ? ", e o Alfa tem manchas vermelhas fortes" : "")}.";
        }
        if (g >= 3)
        {
            // the ring: fresh prints of the same pack curving round one point
            int ring = Tracks.Prints.Count(p => p.Ring && p.CreatureId.StartsWith(t.CreatureId.Split('#')[0]) && p.GlobalPosition.DistanceTo(t.GlobalPosition) < 160);
            if (t.Ring || ring >= 4) text += " As pegadas se abrem em arco em volta de um ponto: a alcateia cercou alguém aqui, cada lobo no seu lugar do anel.";
            else if (wolf?.Pack.Brain is { Retreats: > 0 }) text += " As trilhas se juntam e fogem em linha, o Alfa por último: a alcateia recuou.";
        }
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
