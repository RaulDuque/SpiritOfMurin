using System.Collections.Generic;
using Godot;

namespace SpiritOfMurin.Characters.Visual;

/// <summary>Which crescent a Ki shot shows.</summary>
public enum VarianteCrescente { Comum, Lamina, Concentrado }

/// <summary>
/// The Ki shot's crescent in the "Código" style (plano do Pacote C, seção 3.2): painted once per (variant, one of 16 directions, realm stage, conduction)
/// into a small picture with a thin dark edge, then every wave in flight only draws its picture (one texture per frame). The stage adds on top:
/// E1 two trailing sparks, E2 a 1 px gold rim, E3 an echo crescent behind at 40 %, E4 a continuous trail; a full charge that breaks guards adds two
/// parallel streaks; a jade blade in the hand gives the crescent a wider light core.
/// </summary>
public static class CrescenteKiArt
{
    /// <summary>Size of the crescent's picture and where the wave's centre sits in it.</summary>
    public const int Tam = 40, Centro = 20;

    /// <summary>How many directions are painted.</summary>
    public const int Direcoes = 16;

    private static readonly Dictionary<int, ImageTexture> Cache = new();
    private static readonly PixelBuffer Buf = new(Tam, Tam, Centro, Centro);

    /// <summary>The variant of a shot: the blade's wave, a charged shot (any Ki invested: <c>KiShot.Charge</c> &gt; 0), or the plain one.</summary>
    public static VarianteCrescente Variante(bool lamina, float carga) => lamina ? VarianteCrescente.Lamina : carga > 0f ? VarianteCrescente.Concentrado : VarianteCrescente.Comum;

    /// <summary>The direction bucket (0..15) nearest to <paramref name="dir"/>.</summary>
    public static int Balde(Vector2 dir) => Mathf.PosMod(Mathf.RoundToInt(dir.Angle() / Mathf.Tau * Direcoes), Direcoes);

    /// <summary>The picture of the crescent (made once).</summary>
    public static ImageTexture Textura(VarianteCrescente v, int balde, int estagio, bool conduz)
    {
        int chave = ((int)v * Direcoes + balde) * 10 + estagio * 2 + (conduz ? 1 : 0);
        if (Cache.TryGetValue(chave, out var tex)) return tex;
        Pintar(v, balde, estagio, conduz);
        tex = TexturaPoderes.Assar(Buf);
        Cache[chave] = tex;
        return tex;
    }

    private static void Pintar(VarianteCrescente v, int balde, int estagio, bool conduz)
    {
        Buf.Clear();
        float ang = balde * Mathf.Tau / Direcoes;
        var dir = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang));
        int half = v switch { VarianteCrescente.Lamina => 9, VarianteCrescente.Concentrado => 8, _ => 7 };
        float curva = v switch { VarianteCrescente.Lamina => 6, VarianteCrescente.Concentrado => 5, _ => 4 };
        uint sombra = FamiliaPoder.U(PaletaPoderes.Ki.Sombra), meio = FamiliaPoder.U(PaletaPoderes.Ki.Meio), luz = FamiliaPoder.U(PaletaPoderes.Ki.Luz);
        float a = ang + Mathf.Pi / 2;
        var lado = new Vector2(Mathf.Cos(a), Mathf.Sin(a) * 0.7f);
        // the body: 3×3 per point (4×4 in the charged one), the tips in the shade
        for (int i = -half; i <= half; i++)
        {
            float u = i / (float)half;
            var p = (lado * i + dir * (1 - u * u) * curva).Round();
            int s = v == VarianteCrescente.Concentrado && Mathf.Abs(u) < 0.6f ? 4 : 3;
            Buf.Rect((int)p.X - 1, (int)p.Y - 1, s, s, Mathf.Abs(u) > 0.8f ? sombra : meio);
        }
        // the light core along the middle (wider with the jade's conduction)
        float nucleo = conduz ? 0.7f : 0.5f;
        for (int i = -half; i <= half; i++)
        {
            float u = i / (float)half;
            if (Mathf.Abs(u) >= nucleo) continue;
            var p = (lado * i + dir * (1 - u * u) * curva).Round();
            Buf.Rect((int)p.X, (int)p.Y, 2, 2, luz);
            if (conduz && Mathf.Abs(u) < 0.25f) Buf.Rect((int)p.X - 1, (int)p.Y, 3, 2, luz);
        }
        if (estagio >= 2) TexturaPoderes.Contornar(Buf, FamiliaPoder.U(PaletaPoderes.Ouro.Meio)); // E2+: the gold rim
        TexturaPoderes.Contornar(Buf, FamiliaPoder.U(PaletaPoderes.Contorno));
    }

    /// <summary>
    /// Draws a wave flying along <paramref name="dir"/> at its own (0, 0), faded to <paramref name="alfa"/>, <paramref name="foi"/> px into its flight.
    /// <paramref name="quebra"/> is the full charge that breaks guards.
    /// </summary>
    public static void Desenhar(CanvasItem item, Vector2 dir, VarianteCrescente v, int estagio, bool conduz, bool quebra, float alfa, float foi)
    {
        var tex = Textura(v, Balde(dir), estagio, conduz);
        var canto = new Vector2(-Centro, -Centro);
        var tras = -dir;
        var lado = new Vector2(-dir.Y, dir.X);

        if (estagio >= 4)
        {
            // a continuous trail: a short line of fading jade behind the wave
            for (int j = 6; j <= 22; j += 2)
                item.DrawRect(new Rect2((tras * j).Round(), new Vector2(2, 2)), PaletaPoderes.A(j < 12 ? PaletaPoderes.Ki.Luz : PaletaPoderes.Ki.Meio, alfa * (1 - j / 24f) * 0.8f));
        }
        if (estagio >= 3) item.DrawTexture(tex, canto + (tras * 7).Round(), PaletaPoderes.A(Colors.White, alfa * 0.4f)); // the echo
        if (quebra)
        {
            for (int s = -1; s <= 1; s += 2)
            {
                var o = lado * (4 * s);
                for (int j = 4; j <= 14; j++) item.DrawRect(new Rect2((o + tras * j).Round(), Vector2.One), PaletaPoderes.A(PaletaPoderes.Ki.Luz, alfa * 0.7f * (1 - (j - 4) / 11f)));
            }
        }
        if (estagio >= 1)
        {
            int n = OrcamentoFagulhas.Pedir(2);
            for (int i = 0; i < n; i++)
            {
                float k = Mathf.PosMod(foi / 14f + i * 0.5f, 1f);
                var q = tras * (6 + k * 10) + lado * (i == 0 ? -3 : 3) * (1 - k);
                item.DrawRect(new Rect2(q.Round(), Vector2.One), PaletaPoderes.A(estagio >= 2 ? PaletaPoderes.Ouro.Luz : PaletaPoderes.Ki.Luz, alfa * (1 - k)));
            }
        }
        item.DrawTexture(tex, canto, PaletaPoderes.A(Colors.White, alfa));
    }
}
