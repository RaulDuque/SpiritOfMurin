using System.Collections.Generic;
using System.Linq;
using Godot;
using SpiritOfMurin.Creatures;
using SpiritOfMurin.Game;

namespace SpiritOfMurin.Plains;

/// <summary>
/// T08i: the rare animals in the game — the <b>Rastreamento grade 3</b> sense (a faint pulse of Ki round the swordsman when
/// a rare animal is alive nearby, stronger toward where it is) and the first sight of the <b>Coelho Lunar</b> (a Livro page
/// and a little XP, once, like the Cervo de Cristal). The numbers: <c>plains_fauna.json</c> → <c>qi_sense</c> and
/// <c>plains_coelho.json</c>.
/// </summary>
public partial class PlainsGame
{
    private float _qiSenseIn = 2;
    private readonly HashSet<string> _qiAnnounced = new();

    /// <summary>The last pulse (checks): the rare's id and the direction shown, or null.</summary>
    public (string Id, Vector2 Dir)? LastQiPulse { get; private set; }

    /// <summary>The rare animal of a node and its key (for <c>qi_sense.rares</c>), or null when it is not a living rare one.</summary>
    public static string? RareKey(Node n) => n switch
    {
        Rabbit { Lunar: true } r when r.Brain.State != RabbitState.Dead => "coelho_lunar",
        Boar { IronHide: true } b when b.CanBeHit => "casca_de_ferro",
        Deer { Rare: true } d when d.CanBeHit => "cervo_de_cristal",
        Wolf { Rare: true } w when w.CanBeHit => "alfa_carmesim",
        Hawk { Rare: true } h when h.Brain.State is not (HawkState.Dead or HawkState.Roost) => "asas_de_nuvem",
        Fox { Rare: true } f when f.CanBeHit => "raposa_prateada",
        Viper { Rare: true } => "vibora_jade",
        Turtle { Rare: true } => "musgo_antigo",
        Pheasant { Rare: true, Dead: false } => "cauda_de_fogo",
        Duck { Rare: true } dk when dk.CanBeHit => "pato_de_jade", // T08h
        Mantis m when m.CanBeHit => "louva_jade",
        _ => null,
    };

    // Rastreamento grade 3: every interval, the nearest living rare within the radius makes the Ki round you pulse toward it
    private void UpdateQiSense(float dt)
    {
        var s = FaunaSettings.Current.QiSense;
        if (!s.Enabled || Skills.Grade("rastreamento") < s.MinGrade) return;
        _qiSenseIn -= dt;
        if (_qiSenseIn > 0) return;
        _qiSenseIn = Mathf.Max(1, s.IntervalSeconds);
        Node2D? best = null; string bestKey = ""; float bd = s.Radius;
        foreach (var n in GetTree().GetNodesInGroup("creatures"))
        {
            if (n is not Node2D body || RareKey(n) is not { } key) continue;
            if (s.Rares.Count > 0 && !s.Rares.Contains(key)) continue;
            float d = body.GlobalPosition.DistanceTo(Player.GlobalPosition);
            if (d < bd) { bd = d; best = body; bestKey = key; }
        }
        if (best == null) { LastQiPulse = null; return; }
        // the direction, a little imprecise (a sense, not a compass)
        string id = best is IHittable h ? h.CreatureId : best.Name.ToString();
        float jitter = (FaunaRoll.Roll01(SeedInUse, id, (int)(Time.GetTicksMsec() / 1000)) * 2 - 1) * Mathf.DegToRad(s.DirectionJitterDegrees);
        Vector2 dir = (best.GlobalPosition - Player.GlobalPosition).Normalized().Rotated(jitter);
        LastQiPulse = (id, dir);
        World.Objects.AddChild(new QiPulse { Follow = Player, Dir = dir, Life = s.PulseSeconds, Radius = s.PulseRadius, ArcRadians = Mathf.DegToRad(s.ArcDegrees), Tint = new Color(s.Color), ZIndex = 15, Name = "PulsoDeKi" });
        if (s.Announce && _qiAnnounced.Add(id))
            Hud.Toast($"Uma variação de Ki na relva: algo raro está vivo por perto, para {Compass(dir)}.");
    }

    /// <summary>T08i: coming near the Coelho Lunar for the first time gives a Livro page and a little XP, once per journey (like the Cervo de Cristal).</summary>
    private void CheckLunarDiscovery()
    {
        if (Book.Any(b => b.Name == "Coelho Lunar")) return;
        var s = LunarRabbitSettings.Current;
        var rabbit = GetTree().GetNodesInGroup("creatures").OfType<Rabbit>().FirstOrDefault(r => r.Lunar && r.Brain.Visible && r.GlobalPosition.DistanceTo(Player.GlobalPosition) <= s.DiscoverRadius);
        if (rabbit == null) return;
        Book.Add(new SpiritOfMurin.Vale.BookEntry
        {
            Name = "Coelho Lunar", Kind = "descoberta", State = "Visto",
            Where = "Visto de perto nos Campos das Tocas: a pelagem branco-prateada brilha de leve, mais ao entardecer e à noite, quando ele corre ainda mais. Um em cinquenta coelhos é lunar.",
        });
        Hud.Banner("Coelho Lunar", 2.4f);
        Hud.Toast(Bindings.F("Descoberta: o Coelho Lunar. Uma página nova no Livro ([book])."), important: true);
        Sfx?.Play("learn");
        GainXp(s.DiscoverXp, "descoberta");
    }
}

/// <summary>
/// T08i: one pulse of the Rastreamento grade 3 sense — a thin ring of Ki opening round the swordsman and fading, brighter
/// in an arc toward the rare animal it felt. Colour, size and time in <c>plains_fauna.json</c> → <c>qi_sense</c>.
/// </summary>
public partial class QiPulse : Node2D
{
    /// <summary>Who it surrounds.</summary>
    public Node2D? Follow { get; set; }
    /// <summary>Toward the rare animal.</summary>
    public Vector2 Dir { get; set; } = Vector2.Right;
    /// <summary>Seconds it lasts.</summary>
    public float Life { get; set; } = 1.4f;
    /// <summary>Its widest radius (px).</summary>
    public float Radius { get; set; } = 46;
    /// <summary>The bright arc's width (radians).</summary>
    public float ArcRadians { get; set; } = 0.87f;
    /// <summary>Its colour.</summary>
    public Color Tint { get; set; } = new("#8ff7e4");

    private float _t;

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        _t += (float)delta;
        if (_t >= Life) { QueueFree(); return; }
        if (Follow != null && IsInstanceValid(Follow)) GlobalPosition = Follow.GlobalPosition + new Vector2(0, -10);
        QueueRedraw();
    }

    /// <inheritdoc />
    public override void _Draw()
    {
        float k = Mathf.Clamp(_t / Mathf.Max(0.1f, Life), 0, 1), r = 8 + (Radius - 8) * k, fade = 1 - k;
        DrawArc(Vector2.Zero, r, 0, Mathf.Tau, 40, new Color(Tint, 0.22f * fade), 1);
        float a = Dir.Angle();
        DrawArc(Vector2.Zero, r, a - ArcRadians / 2, a + ArcRadians / 2, 12, new Color(Tint, 0.75f * fade), 2);
        DrawArc(Vector2.Zero, r + 3, a - ArcRadians / 4, a + ArcRadians / 4, 8, new Color(Tint, 0.35f * fade), 1);
    }
}
