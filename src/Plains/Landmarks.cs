using Godot;

namespace SpiritOfMurin.Plains;

/// <summary>
/// One print of a trail leading to a burrow (paw prints) or a boar's spot (hoof prints). E examines it:
/// the animal, the direction and, with Rastreamento, the distance and the animal's level. With
/// <see cref="Glow"/> the print shines (the next print after the one examined, or every print at grade 3).
/// </summary>
public partial class TrackPrint : Node2D
{
    /// <summary>The print's stable id.</summary>
    public string FeatureId { get; set; } = "";
    /// <summary>The trail it belongs to (world state key: examined once).</summary>
    public string TrailId { get; set; } = "";
    /// <summary>The animal the trail leads to.</summary>
    public string CreatureId { get; set; } = "";
    /// <summary>Number of the print along the trail (0 = the start).</summary>
    public int Index { get; set; }
    /// <summary>Direction the trail leads.</summary>
    public Vector2 Dir { get; set; } = Vector2.Right;
    /// <summary>True for hoof prints (boar), false for paw prints (rabbit).</summary>
    public bool Hoof => CreatureId.StartsWith("boar");
    /// <summary>T08d: a fox's paw (four toes and a pad, in a single line).</summary>
    public bool FoxPaw => CreatureId.StartsWith("fox");
    /// <summary>T08g: the marks of a hawk's dive (claw scratches and a fallen feather); <see cref="Deep"/>: it took the prey.</summary>
    public bool HawkMark => CreatureId.StartsWith("hawk");
    /// <summary>T08f: a wolf's paw (four clawed toes and a pad, wider than the fox's).</summary>
    public bool WolfPaw => CreatureId.StartsWith("wolf");
    /// <summary>T08f: a bigger, deeper print (the alpha).</summary>
    public bool Big { get; set; }
    /// <summary>T08f: a print laid while the wolf circled in the ring (the encirclement).</summary>
    public bool Ring { get; set; }
    /// <summary>T08e: a deer's cloven hoof (two slim teardrops).</summary>
    public bool DeerHoof => CreatureId.StartsWith("deer");
    /// <summary>T08e: a fawn's print (smaller).</summary>
    public bool Small { get; set; }
    /// <summary>T08e: a print pressed deep (a stag holding its post: the hooves planted, spread).</summary>
    public bool Deep { get; set; }
    /// <summary>Seconds of shine left (0 = none); &lt;0 shines for good.</summary>
    public float Glow { get; set; }

    /// <summary>True for a fresh print left by a moving animal (T07); false for the world's generated trails.</summary>
    public bool Fresh { get; set; }
    /// <summary>Seconds since it was left (fresh prints).</summary>
    public float Age { get; set; }
    /// <summary>Seconds a fresh print lasts (<c>track_seconds</c>).</summary>
    public float Life { get; set; } = 90;
    /// <summary>1 when new, fading to 0 at the end of its life (always 1 for a generated print).</summary>
    public float Opacity => Fresh ? Mathf.Clamp(1.5f * (1 - Age / Mathf.Max(1, Life)), 0, 1) : 1;

    private float _time;

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        _time += (float)delta;
        if (Glow > 0) Glow = Mathf.Max(0, Glow - (float)delta);
        if (Fresh) { Age += (float)delta; if (Age >= Life) { QueueFree(); return; } }
        this.RedrawIfOnScreen();
    }

    /// <inheritdoc />
    public override void _Draw() => SpiritOfMurin.Elements.PegadaArt.Draw(this, _time); // src/Elements/Fauna/PegadaArt.cs
}

/// <summary>
/// A campfire: the clearing's (fixed, always lit) or one the player built with the Fogueira de Pedras (T19:
/// <see cref="FireId"/> set, lit while it has fuel, embers when it is out). E opens the list of what can be cooked.
/// <b>Where to change it:</b> the drawing in <see cref="_Draw"/> (the stones, the logs, the flame; the embers when out);
/// the rules of a built fire in <c>assets/data/plains/acampamento.json</c>.
/// </summary>
public partial class Campfire : StaticBody2D
{
    private float _time;
    /// <summary>T19: the built fire's id in the journey ("" for the clearing's fire).</summary>
    public string FireId { get; set; } = "";
    /// <summary>T19: true while it burns (the clearing's always does); out, only the embers glow and nothing cooks.</summary>
    public bool Lit { get; set; } = true;
    private static readonly Color Ash = new("#4a4740"), Char = new("#2a2420");
    private static readonly Color Stone = new("#6b6a60"), StoneDark = new("#3b3a34"), Log = new("#5a3e28"), Ember = new("#c9532e"), Flame = new("#e8a13a"), FlameHi = new("#f4dc8a"), Outline = new("#16140f");

    /// <inheritdoc />
    public override void _Ready()
    {
        AddToGroup("shadow_campfires");
        AddChild(new CollisionShape2D { Shape = new RectangleShape2D { Size = new Vector2(16, 6) }, Position = new Vector2(0, -3) });
    }

    private PointLight2D? _light;

    /// <summary>The fire's warm light, by the night's darkness (0 day … 1 night), flickering.</summary>
    public void SetNight(float darkness, float radius, float energy)
    {
        if (_light == null) { _light = SoftLight.Make(radius, new Color("#ffb060")); _light.Position = new Vector2(0, -10); AddChild(_light); }
        _light.Energy = Lit ? energy * darkness * (0.9f + 0.1f * Mathf.Sin(_time * 11)) : energy * darkness * 0.12f * (0.8f + 0.2f * Mathf.Sin(_time * 3)); // T19: out, the embers barely glow
    }

    /// <summary>The light's strength now (checks).</summary>
    public float LightEnergy => _light?.Energy ?? 0;

    /// <inheritdoc />
    public override void _Process(double delta) { _time += (float)delta; this.RedrawIfOnScreen(); }

    private void R(float x, float y, float w, float h, Color c) => DrawRect(new Rect2(Mathf.Round(x), Mathf.Round(y), w, h), c);

    /// <inheritdoc />
    public override void _Draw()
    {
        for (int i = 0; i < 7; i++) { float a = i * Mathf.Tau / 7; R(Mathf.Cos(a) * 9 - 2, Mathf.Sin(a) * 4 - 4, 4, 3, i % 2 == 0 ? Stone : StoneDark); }
        if (!Lit)
        {
            // T19: out: charred logs on grey ash, a few embers breathing (the fire waits for firewood)
            R(-7, -5, 14, 2, Outline); R(-6, -5, 12, 1, Char); R(-2, -7, 4, 3, Char); R(-5, -4, 10, 1, Ash);
            float e = 0.45f + 0.35f * Mathf.Sin(_time * 2.5f);
            R(-3, -5, 1, 1, new Color(Ember, e)); R(1, -6, 1, 1, new Color(Ember, 1 - e * 0.6f)); R(3, -5, 1, 1, new Color(Flame, e * 0.7f));
            return;
        }
        R(-7, -5, 14, 2, Outline); R(-6, -5, 12, 1, Log); R(-2, -7, 4, 4, Log);
        float k = Mathf.Sin(_time * 9) * 1.2f, k2 = Mathf.Sin(_time * 13 + 1) * 1f;
        R(-4, -10 + k, 8, 6, Ember); R(-3, -13 + k2, 6, 7, Flame); R(-1, -15 + k, 3, 6, FlameHi);
        for (int i = 0; i < 2; i++) { float t = Mathf.PosMod(_time * 0.8f + i * 0.5f, 1f); R(-1 + i * 2, -18 - t * 14, 1, 1, new Color(Flame, 1 - t)); }
    }
}

/// <summary>The meditation mat by the clearing: E meditates (writes the journey, fills Ki, sets where Continuar wakes you).</summary>
public partial class MeditationMat : Node2D
{
    private float _time;
    /// <summary>Seconds of the shine after a meditation.</summary>
    public float Shine { get; set; }
    private static readonly Color Straw = new("#a3925f"), StrawDark = new("#7a6b44"), Ki = new("#6fd8d2"), Outline = new("#16140f");

    /// <inheritdoc />
    public override void _Process(double delta) { _time += (float)delta; Shine = Mathf.Max(0, Shine - (float)delta); this.RedrawIfOnScreen(); }

    private void R(float x, float y, float w, float h, Color c) => DrawRect(new Rect2(Mathf.Round(x), Mathf.Round(y), w, h), c);

    /// <inheritdoc />
    public override void _Draw()
    {
        R(-11, -7, 22, 9, Outline); R(-10, -6, 20, 7, Straw);
        for (int i = -8; i < 10; i += 3) R(i, -6, 1, 7, StrawDark);
        // a thread of ki rising beside the mat
        float a = 0.25f + Shine / 1.6f * 0.7f;
        for (int i = 0; i < 6; i++) R(9 + Mathf.Round(Mathf.Sin(_time * 2 + i) * 1.5f), -10 - i * 3, 1, 2, new Color(Ki, a * (1 - i / 7f)));
    }
}
