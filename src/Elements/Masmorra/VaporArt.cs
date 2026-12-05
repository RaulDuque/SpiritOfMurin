using Godot;

namespace SpiritOfMurin.Elements;

/// <summary>
/// T12b — a steam vent (reusable in any dungeon): a short dark fissure in the floor. Warning: it glows dull orange and thin
/// wisps rise, more and higher as the jet nears; active: a white column over a damp circle (the struck area); pause: the floor
/// around it dark and wet, drying. Works with the sound off. The vent at (0, 0); the reach (the circle) and the times are in
/// <c>masmorra_do_sulco.json → traps.vapor</c>.
/// </summary>
public static class VaporArt
{
    /// <summary>Colours.</summary>
    public static readonly Color Fresta = new("#151311"), FrestaBorda = new("#3a352d"), Brasa = new("#ff8a4a"), Vapor = new("#f2f5f7"), VaporFraco = new("#c7d0d4"), Molhado = new("#141820");

    private static float H(int i) { uint x = (uint)i * 2654435761u; x ^= x >> 13; return (x & 1023) / 1023f; }

    /// <summary>Draws the vent. <paramref name="seed"/> varies the wisps between vents.</summary>
    public static void Draw(CanvasItem c, ArmadilhaPose p, float reach, int seed)
    {
        if (p.Fase == 0 && p.Pausa > 0 && p.Pausa < 0.9f) c.DrawCircle(Vector2.Zero, reach * 0.8f, new Color(Molhado, 0.35f * (1 - p.Pausa / 0.9f)));
        c.DrawRect(new Rect2(-7, -1, 14, 3), FrestaBorda);
        c.DrawRect(new Rect2(-6, 0, 12, 1), p.Fase == 1 ? new Color(Brasa, 0.3f + 0.6f * p.Aviso) : Fresta);
        if (p.Fase == 1)
            for (int i = 0; i < 4; i++)
            {
                float k = Mathf.PosMod(p.T * 1.6f + H(seed * 9 + i), 1);
                c.DrawRect(new Rect2(-6 + i * 4 + Mathf.Sin(p.T * 7 + i) * 1.5f, -2 - k * (6 + 8 * p.Aviso), 1, 2), new Color(VaporFraco, (1 - k) * (0.4f + 0.5f * p.Aviso)));
            }
        if (p.Fase != 2) return;
        float rise = Mathf.Min(1, p.Ativo * 5);
        c.DrawCircle(Vector2.Zero, reach * 0.9f, new Color(Vapor, 0.25f));
        for (int i = 0; i < 12; i++)
        {
            float k = Mathf.PosMod(p.T * 2.4f + H(seed * 13 + i), 1), hh = k * 44 * rise, w = 5 + k * 8;
            c.DrawCircle(new Vector2(Mathf.Sin(p.T * 5 + i * 1.7f) * (2 + k * 5), -4 - hh), w * 0.5f, new Color(i % 3 != 0 ? Vapor : VaporFraco, 0.75f * (1 - k * 0.8f)));
        }
    }
}
