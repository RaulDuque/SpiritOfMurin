using Godot;
using SpiritOfMurin.Creatures;

namespace SpiritOfMurin.Elements;

/// <summary>
/// What every sleeping animal shares in its drawing (T13, "sono"): the slow breath (a 1 px swell of the body, its period
/// from <c>plains_fauna.json</c> → <c>sono.especies.&lt;id&gt;.breath_seconds</c>), the closed eye (a short dark line
/// instead of the dot) and a small, faint "z" that rises now and then (<c>zzz</c>). Each species keeps its own curled
/// pose in its own <c>*Art</c> class; this is only the common part.
/// <b>Where to change it:</b> the z's colour <see cref="ZCor"/> and shape in <see cref="Zzz"/>; the eye in <see cref="OlhoFechado"/>.
/// </summary>
public static class SonoArt
{
    /// <summary>The "z" colour (soft, almost white); its alpha is the most it shows.</summary>
    public static readonly Color ZCor = new(0.92f, 0.94f, 1f, 0.55f);

    /// <summary>The breath now as whole pixels (0 or 1): the body is one pixel taller on the in-breath.</summary>
    public static float Inspira(float t, SpeciesSleep? s, float phase = 0) => Mathf.Round(SleepRules.Breath(t, s?.BreathSeconds ?? 3, phase));

    /// <summary>True once it has lain long enough to really sleep (<c>sono.settle_seconds</c>): eyes closed, the z shows.</summary>
    public static bool Dormindo(float secondsLying) => secondsLying >= FaunaSettings.Current.Sono.SettleSeconds;

    /// <summary>A closed eye: a <paramref name="w"/> px dark line at (x, y).</summary>
    public static void OlhoFechado(CanvasItem c, float x, float y, Color cor, float w = 2) => c.DrawRect(new Rect2(Mathf.Round(x), Mathf.Round(y), w, 1), cor);

    /// <summary>
    /// The small "z": it rises from <paramref name="at"/> about 7 px and fades, once every two breaths (so it is rare and
    /// quiet), drifting to the side the head faces. Nothing when the species' <c>zzz</c> is false.
    /// </summary>
    public static void Zzz(CanvasItem c, Vector2 at, float t, SpeciesSleep? s, int lado = 1, float phase = 0)
    {
        if (s is { Zzz: false }) return;
        float period = Mathf.Max(0.5f, s?.BreathSeconds ?? 3) * 2;
        float k = Mathf.PosMod(t / period + phase, 1f);
        if (k > 0.6f) return; // shows only part of the cycle
        float q = k / 0.6f, a = ZCor.A * Mathf.Sin(q * Mathf.Pi);
        var col = new Color(ZCor, a);
        float x = Mathf.Round(at.X + lado * q * 3), y = Mathf.Round(at.Y - q * 7);
        // a 3×3 z: top bar, the diagonal pixel, bottom bar
        c.DrawRect(new Rect2(x, y, 3, 1), col);
        c.DrawRect(new Rect2(x + 1, y + 1, 1, 1), col);
        c.DrawRect(new Rect2(x, y + 2, 3, 1), col);
    }
}
