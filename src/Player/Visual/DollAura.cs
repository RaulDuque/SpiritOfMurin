using Godot;

namespace SpiritOfMurin.Characters.Visual;

/// <summary>
/// The evolution effect of the "Código" swordsman, drawn live behind the body: nothing in the first realm, a faint jade glow with a few
/// rising motes in the second, a gold double halo with orbiting sparks in the third. Soft low-alpha rectangles only: cheap and still pixel-clean.
/// </summary>
public static class DollAura
{
    /// <summary>Draws the aura of <paramref name="realm"/> (0..2) around a figure standing at (0, 0), at time <paramref name="t"/> seconds.</summary>
    public static void Draw(CanvasItem item, int realm, float t)
    {
        if (realm <= 0) return;
        bool gold = realm >= 2;
        var halo = gold ? new Color(0.96f, 0.80f, 0.36f) : new Color(0.31f, 0.72f, 0.49f);
        var core = gold ? new Color(1f, 0.93f, 0.62f) : new Color(0.90f, 1f, 0.94f);
        float pulse = 0.8f + 0.2f * Mathf.Sin(t * 3f);
        float a = (gold ? 0.16f : 0.10f) * pulse;
        item.DrawRect(new Rect2(-8, -34, 16, 31), new Color(halo, a));
        item.DrawRect(new Rect2(-6, -40, 12, 38), new Color(halo, a));
        if (gold)
        {
            item.DrawRect(new Rect2(-10, -30, 20, 24), new Color(halo, a * 0.7f));
            item.DrawRect(new Rect2(-4, -46, 8, 6), new Color(halo, a * 0.7f));
        }
        int motes = gold ? 5 : 3;
        for (int i = 0; i < motes; i++)
        {
            float k = Mathf.PosMod(t * (gold ? 0.7f : 0.5f) + i / (float)motes, 1f);
            float ang = i * 2.4f + t * (gold ? 1.6f : 0.8f);
            float x = Mathf.Round(Mathf.Sin(ang) * (gold ? 9f : 7f)), y = Mathf.Round(-4 - k * 36);
            item.DrawRect(new Rect2(x, y, 1, 1), new Color(core, (1 - k) * 0.9f));
        }
    }
}
