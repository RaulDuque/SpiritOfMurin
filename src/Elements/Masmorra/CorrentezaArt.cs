using Godot;

namespace SpiritOfMurin.Elements;

/// <summary>
/// T12b — the channel's surge (reusable): the shallow channel is always there (calm ripples; the walk is slower in it).
/// Warning: foam piles at the upstream end and dark streaks quicken; active: the surge runs down the channel in white bands,
/// pushing whoever stands in it; pause: calm again. A grate at the downstream end. The strip from (0, 0) along +X (the node is
/// rotated to the water's way), <paramref name="length"/> long and <paramref name="width"/> wide (the same strip the push uses).
/// Numbers in <c>masmorra_do_sulco.json → traps.correnteza</c>.
/// </summary>
public static class CorrentezaArt
{
    /// <summary>Colours.</summary>
    public static readonly Color Agua = new("#2f5d78"), Agua2 = new("#3f7c9c"), Espuma = new("#e8f4f8"), Borda = new("#2a2622"), Grade = new("#3a3f42");

    /// <summary>Draws the channel.</summary>
    public static void Draw(CanvasItem c, ArmadilhaPose p, float length, float width)
    {
        float hw = width / 2;
        c.DrawRect(new Rect2(-1, -hw - 2, length + 2, 2), Borda);
        c.DrawRect(new Rect2(-1, hw, length + 2, 2), Borda);
        c.DrawRect(new Rect2(0, -hw, length, width), new Color(Agua, 0.92f));
        float sp = p.Fase == 2 ? 140 : p.Fase == 1 ? 30 + 40 * p.Aviso : 12;
        for (int i = 0; i < 9; i++)
        {
            float hy = (((uint)i * 2654435761u >> 8) & 1023) / 1023f;
            float x = Mathf.PosMod(p.T * sp + hy * length, length);
            c.DrawRect(new Rect2(x, -hw + 3 + (i * 5) % Mathf.Max(4, (int)width - 6), 6, 1), Agua2);
        }
        if (p.Fase == 1)
        {
            float fh = 3 + p.Aviso * 8;
            c.DrawRect(new Rect2(0, -hw, fh, width), new Color(Espuma, 0.5f + 0.4f * p.Aviso));
            for (int i = 0; i < (int)width; i += 3) c.DrawRect(new Rect2(fh, -hw + i, 1 + (i * 7 % 3), 2), new Color(Espuma, 0.6f));
        }
        if (p.Fase == 2)
            for (int i = 0; i < 5; i++)
            {
                float x = Mathf.PosMod(p.Ativo + i / 5f, 1) * length;
                c.DrawRect(new Rect2(x, -hw, 3, width), new Color(Espuma, 0.85f));
                c.DrawRect(new Rect2(x - 2, -hw + 2, 2, width - 4), new Color(Espuma, 0.4f));
            }
        for (int i = 0; i < (int)(width / 7); i++) c.DrawRect(new Rect2(length - 8, -hw + 2 + i * 7, 8, 2), Grade);
    }
}
