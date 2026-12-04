using System.Collections.Generic;

namespace SpiritOfMurin.Elements;

/// <summary>
/// Atelier 02 — one item icon drawn as a pixel grid: <see cref="Linhas"/> are the rows ('.' is empty, every other
/// character is a colour of <see cref="Paleta"/>). The palette is a text "m=#b8434b M=#7e2a36 s=*#e8e4dc": a '*' before the
/// colour marks a "glow" pixel (steam, sparkle) that gets no ink outline. The ink outline goes around every other pixel.
/// Drawn by <c>SpiritOfMurin.Game.ItemIcons</c>; the board <c>tools/pranchas/prancha_atelier02.py</c> reads the same
/// files, so what you change here is what the board and the bag show.
/// </summary>
public sealed record IconeGrade(string[] Linhas, string Paleta)
{
    /// <summary>The palette as character → colour, and the glow characters.</summary>
    public (Dictionary<char, string> Cores, string Brilho) Ler()
    {
        var cores = new Dictionary<char, string>();
        string brilho = "";
        foreach (var par in Paleta.Split(' ', System.StringSplitOptions.RemoveEmptyEntries))
        {
            if (par.Length < 4 || par[1] != '=') continue;
            string cor = par[2..];
            if (cor.StartsWith('*')) { brilho += par[0]; cor = cor[1..]; }
            cores[par[0]] = cor;
        }
        return (cores, brilho);
    }
}
