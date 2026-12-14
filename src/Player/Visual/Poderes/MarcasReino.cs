namespace SpiritOfMurin.Characters.Visual;

/// <summary>
/// The realm's marks baked into the swordsman's cached body (plano do Pacote C, seção 3.1), one more detail per stage, never removing the earlier ones:
/// <list type="bullet">
/// <item>E1: the jade seal on the sash.</item>
/// <item>E2: the seal turns gold; gold studs on the shoulders; the cinnabar mark between the brows (front, no hat).</item>
/// <item>E3: a gold glint in the eyes (front) and gold stitches along the tunic's hem.</item>
/// <item>E4: the brow mark opens into a small flower; a cloud pattern runs along the sash.</item>
/// </list>
/// Only the swordsman (the topknot) gets them. Coordinates unmirrored, as every body layer.
/// </summary>
public static class MarcasReino
{
    private static readonly uint Jade = FamiliaPoder.U(PaletaPoderes.Ki.Meio), JadeLuz = FamiliaPoder.U(PaletaPoderes.Ki.Luz);
    private static readonly uint Ouro = FamiliaPoder.U(PaletaPoderes.Ouro.Meio), OuroLuz = FamiliaPoder.U(PaletaPoderes.Ouro.Luz), OuroSombra = FamiliaPoder.U(PaletaPoderes.Ouro.Sombra);
    private static readonly uint Cinabrio = FamiliaPoder.U(PaletaPoderes.Cinabrio);

    /// <summary>Paints the marks of stage <paramref name="estagio"/> (1..4) on <paramref name="b"/>.</summary>
    public static void Pintar(PixelBuffer b, in DollSpec s, in DollBodyAnchors a, int estagio)
    {
        var look = s.Look;
        if (estagio <= 0 || look.HairStyle != HairStyle.Knot) return;
        bool side = s.View == DollView.Side, back = s.View == DollView.Back, front = s.View == DollView.Front;
        bool semChapeu = look.HatStyle == HatStyle.None && look.HatLayer == null;

        // E1+: the seal on the sash (jade; gold from E2), with its glint
        int sx = side ? 1 : -1;
        if (look.VestStyle is VestStyle.Fur or VestStyle.Plates) sx = side ? 3 : 1;
        if (look.Modelo == 1) sx = side ? -1 : -3;
        int sy = a.WaistY;
        if (!back)
        {
            b.Rect(sx, sy, 2, 2, estagio >= 2 ? Ouro : Jade);
            b.Set(sx, sy, estagio >= 2 ? OuroLuz : JadeLuz);
        }
        if (estagio < 2) return;

        // E2+: gold studs on the shoulders, the cinnabar mark between the brows
        if (!side) { b.Set(-6, a.ShoulderY + 1, Ouro); b.Set(5, a.ShoulderY + 1, Ouro); }
        if (front && semChapeu && estagio < 4) b.Rect(-1, a.HeadTop + 4, 2, 1, Cinabrio);
        if (estagio < 3) return;

        // E3+: the eyes catch a gold glint (front only: in profile the eye is one pixel), gold stitches on the hem
        if (front)
        {
            int ey = a.HeadTop + 7;
            Brilho(b, a.HeadLeft + 4, ey); Brilho(b, a.HeadLeft + 9, ey);
        }
        for (int x = a.TorsoLeft + 1; x < a.TorsoLeft + a.TorsoWidth - 1; x += 2)
            if (b.At(x, a.HemY) != 0) b.Set(x, a.HemY, OuroSombra);
        if (estagio < 4) return;

        // E4: the brow mark opens into a flower (5 px, gold heart), and clouds along the sash
        if (front && semChapeu)
        {
            int fy = a.HeadTop + 4;
            b.Set(-1, fy, Cinabrio); b.Set(0, fy, Cinabrio); b.Set(-1, fy - 1, Cinabrio); b.Set(0, fy - 1, Cinabrio);
            b.Set(-2, fy, Cinabrio); b.Set(1, fy, Cinabrio);
            b.Set(0, fy, Ouro);
        }
        int ny = a.WaistY + 1;
        for (int x = a.TorsoLeft; x < a.TorsoLeft + a.TorsoWidth; x++)
        {
            if (!back && x >= sx - 1 && x <= sx + 2) continue; // the seal keeps its place
            int m = (x - a.TorsoLeft) % 4;
            if (b.At(x, ny) == 0) continue;
            if (m == 0) b.Set(x, ny, OuroLuz);
            else if (m == 1 && b.At(x, ny - 1) != 0) b.Set(x, ny - 1, OuroLuz);
        }
    }

    private static void Brilho(PixelBuffer b, int x, int y)
    {
        if (b.At(x, y) != 0 && b.At(x, y + 1) != 0) b.Set(x, y, OuroLuz);
    }
}
