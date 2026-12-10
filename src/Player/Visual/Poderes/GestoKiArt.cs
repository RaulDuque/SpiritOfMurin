using Godot;

namespace SpiritOfMurin.Characters.Visual;

/// <summary>
/// The Ki in the hand (plano do Pacote C, seções 3.2 e 3.7): the palm's flash when the shot leaves (a jade core and four short rays that grow and fade),
/// and the jade's conduction: a 1 px glint running along a jade blade every 2 s, and while the Ki moves (the shot, the reinforcement) three points
/// flowing from the blade into the hand.
/// </summary>
public static class GestoKiArt
{
    /// <summary>Where the open palm is during the Ki gesture (the same point the base drew).</summary>
    public static Vector2 Palma(in DollAnchors a)
    {
        var f = a.Pose;
        return new Vector2(f.Fx * 11 + f.Nx * 3 + 1, f.ShoulderY + 4 + f.Fy * 8);
    }

    /// <summary>The palm's flash, at <paramref name="k"/> (0..1) through the gesture. The core goes through <paramref name="p"/> (outlined), the rays straight onto the item.</summary>
    public static void Clarao(CanvasItem item, PixelPainter p, in DollAnchors a, float k, int estagio)
    {
        var c = Palma(a);
        var fam = PaletaPoderes.Ki;
        int tam = k < 0.5f ? 3 : 2;
        p.Rect(c.X - tam / 2, c.Y - tam / 2, tam, tam, fam.Meio);
        p.Rect(c.X, c.Y, 1, 1, fam.Luz);
        if (k > 0.6f) return;
        float r = 2 + k / 0.6f * 4, alfa = 1 - k / 0.6f;
        var raio = PaletaPoderes.A(estagio >= 2 ? PaletaPoderes.Ouro.Luz : fam.Luz, alfa);
        for (int i = 0; i < 4; i++)
        {
            float ang = i * Mathf.Pi / 2 + Mathf.Pi / 4;
            var d = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang));
            for (int j = 2; j <= (int)r; j++) item.DrawRect(new Rect2((c + d * j).Round(), Vector2.One), raio);
        }
    }

    /// <summary>The jade blade's conduction: the idle glint and, when <paramref name="fluindo"/>, the Ki flowing from the blade into the hand.</summary>
    public static void Conducao(CanvasItem item, in DollAnchors a, ICamadaArma? arma, bool fluindo, float t)
    {
        // the idle glint: once every 2 s a light pixel runs the blade's length in 0.25 s
        float ciclo = Mathf.PosMod(t, 2f);
        if (ciclo < 0.25f)
        {
            var q = Espinha(a, arma, 0.2f + ciclo / 0.25f * 0.75f);
            item.DrawRect(new Rect2(q.Round(), Vector2.One), PaletaPoderes.Ki.Luz);
        }
        if (!fluindo) return;
        int n = OrcamentoFagulhas.Pedir(3);
        for (int i = 0; i < n; i++)
        {
            float u = Mathf.PosMod(t * 2.2f + i / 3f, 1f); // 0 at the blade, 1 in the hand
            var q = Espinha(a, arma, 0.6f * (1 - u));
            item.DrawRect(new Rect2(q.Round(), Vector2.One), PaletaPoderes.A(u > 0.6f ? PaletaPoderes.Ki.Luz : PaletaPoderes.Ki.Meio, 0.5f + 0.5f * u));
        }
    }

    private static Vector2 Espinha(in DollAnchors a, ICamadaArma? arma, float u) => arma?.Espinha(a, u) ?? a.Hand.Lerp(a.Tip, u);
}
