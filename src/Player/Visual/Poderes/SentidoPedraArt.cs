using System.Collections.Generic;
using Godot;

namespace SpiritOfMurin.Characters.Visual;

/// <summary>
/// The Sentido da Pedra's pulse (plano do Pacote C, seção 3.8): a ring of jade pixels opening from the swordsman, and each stone it reached marked by four
/// L-shaped corners that snap in when the ring passes and fade at the end. Called by <c>StoneSensePulse._Draw</c> (in the plains' scene) with its clock and data.
/// In the "Atual" style it draws the drawing the game had.
/// </summary>
public static class SentidoPedraArt
{
    /// <summary>The most marks drawn.</summary>
    public const int MaxMarcas = 24;

    /// <summary>How long the ring takes to open (s).</summary>
    public const float Abertura = 0.9f;

    private static readonly Color JadeAtual = new("#6fd8d2");

    /// <summary>Draws the pulse at <paramref name="t"/> seconds of its <paramref name="vida"/>, opening to <paramref name="raio"/>, with the reached <paramref name="marcas"/> (local px).</summary>
    public static void Desenhar(CanvasItem c, float t, float raio, float vida, IReadOnlyList<Vector2> marcas)
    {
        if (!EstiloPersonagens.Codigo) { Atual(c, t, raio, vida, marcas); return; }
        float anel = Mathf.Clamp(t / Abertura, 0, 1);
        float r = 12 + anel * (raio - 12);
        if (anel < 1)
        {
            // the ring: 32 pixel dashes, the leading edge light, a fainter echo just inside
            float a = 1 - anel;
            for (int i = 0; i < 32; i++)
            {
                float ang = i * Mathf.Tau / 32f;
                var d = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang));
                c.DrawRect(new Rect2((d * r).Round() - Vector2.One, new Vector2(2, 2)), PaletaPoderes.A(PaletaPoderes.Ki.Meio, 0.8f * a));
                c.DrawRect(new Rect2((d * r).Round(), Vector2.One), PaletaPoderes.A(PaletaPoderes.Ki.Luz, 0.9f * a));
                if (r > 20) c.DrawRect(new Rect2((d * (r - 6)).Round(), Vector2.One), PaletaPoderes.A(PaletaPoderes.Ki.Meio, 0.35f * a));
            }
        }
        float fim = Mathf.Clamp((vida - t) / 1.5f, 0, 1);
        int n = Mathf.Min(marcas.Count, MaxMarcas);
        for (int i = 0; i < n; i++)
        {
            var m = marcas[i];
            float dist = m.Length();
            if (dist > r) continue;
            float passou = t - Mathf.Clamp((dist - 12) / Mathf.Max(1, raio - 12), 0, 1) * Abertura; // seconds since the ring reached it
            float estalo = Mathf.Clamp(1 - passou / 0.2f, 0, 1); // the corners snap in from a wider box
            Cantos(c, m + new Vector2(0, -7), 9 + Mathf.Round(estalo * 4), fim);
        }
    }

    private static void Cantos(CanvasItem c, Vector2 centro, float meio, float alfa)
    {
        var luz = PaletaPoderes.A(PaletaPoderes.Ki.Luz, 0.9f * alfa);
        var sombra = PaletaPoderes.A(PaletaPoderes.Contorno, 0.6f * alfa);
        c.DrawRect(new Rect2(centro - new Vector2(meio - 2, meio - 2), new Vector2(meio * 2 - 4, meio * 2 - 4)), PaletaPoderes.A(PaletaPoderes.Ki.Meio, 0.10f * alfa));
        for (int sx = -1; sx <= 1; sx += 2)
            for (int sy = -1; sy <= 1; sy += 2)
            {
                var k = (centro + new Vector2(sx * meio, sy * meio)).Round();
                float x0 = sx < 0 ? k.X : k.X - 4, y0 = sy < 0 ? k.Y : k.Y - 4;
                float yh = sy < 0 ? k.Y : k.Y - 1, xv = sx < 0 ? k.X : k.X - 1;
                // the dark under-edge first, then the light L
                c.DrawRect(new Rect2(x0, yh + 1, 5, 1), sombra);
                c.DrawRect(new Rect2(xv + 1, y0, 1, 5), sombra);
                c.DrawRect(new Rect2(x0, yh, 5, 1), luz);
                c.DrawRect(new Rect2(xv, y0, 1, 5), luz);
            }
    }

    private static void Atual(CanvasItem c, float t, float raio, float vida, IReadOnlyList<Vector2> marcas)
    {
        float ring = Mathf.Clamp(t / Abertura, 0, 1);
        if (ring < 1) c.DrawArc(Vector2.Zero, 12 + ring * (raio - 12), 0, Mathf.Tau, 48, new Color(JadeAtual, 0.7f * (1 - ring)), 2);
        float fade = Mathf.Clamp((vida - t) / 1.5f, 0, 1);
        for (int i = 0; i < marcas.Count; i++) // an index, not foreach: no boxed enumerator each frame
        {
            var m = marcas[i];
            if (m.Length() > 12 + ring * (raio - 12)) continue;
            var r = new Rect2(m + new Vector2(-9, -16), new Vector2(18, 18));
            c.DrawRect(r, new Color(JadeAtual, 0.9f * fade), false, 1);
            c.DrawRect(new Rect2(r.Position + new Vector2(2, 2), r.Size - new Vector2(4, 4)), new Color(JadeAtual, 0.12f * fade));
        }
    }
}
