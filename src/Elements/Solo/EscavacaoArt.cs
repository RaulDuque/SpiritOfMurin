using Godot;

namespace SpiritOfMurin.Elements;

/// <summary>
/// T10 — the drawings of digging on the ground: the two signs (soft earth with a root; pebbles at a crack), the hole in
/// each state (scraped, open, emptied, settled back) and the loose find waiting in the hole. Pixel maps, one letter per
/// colour of <see cref="Paleta"/> (a outline … m stone), origin at the spot's foot; the board
/// (<c>tools/pranchas/prancha_escavacao.py</c>) reads these same maps.
/// <b>Where to change them:</b> the sign of plants in <see cref="SinalVegetal"/>, the mineral one in <see cref="SinalMineral"/>
/// (its pebbles, letters j and k, take the colour of the vein below), the hole in <see cref="Raspado"/>, <see cref="Aberto"/>,
/// <see cref="Vazio"/> and <see cref="Assentado"/>, the colours in <see cref="Paleta"/>.
/// </summary>
public static class EscavacaoArt
{
    /// <summary>
    /// The colours: a outline, b dark earth, c earth, d light earth, e dry crumbs, f root, g root's shade, h leaf, i the
    /// crack, j pebble (the vein's colour), k pebble light, l grass shade, m grey stone.
    /// </summary>
    public static readonly string[] Paleta =
    {
        "#16140f", "#33271b", "#5e4630", "#7a6142", "#9a8058", "#d8c08a", "#8a6a3a", "#65a05a", "#241c14", "#b0a07a", "#e6dcc0", "#3f5a2e", "#8c8a80",
    };

    /// <summary>The pebble colour when the vein is unknown or the spot hides loose stone.</summary>
    public const string PedrinhaComum = "#b0a07a";

    /// <summary>The sign of plants: a small mound of soft, fresh earth with a pale root curling out of it (no hoof prints, unlike the boar's rooted ground).</summary>
    internal static readonly PixelForma SinalVegetal = new(-7, -9,
        "........ff....",
        ".......f..f...",
        "......f...h...",
        "....ddfdd.....",
        "..ddeedgddd...",
        ".dcdcddgdcdd..",
        ".ccdcccccdcc..",
        "..bcbcbccbcb..",
        "...bbbbbbbb...");

    /// <summary>The mineral sign: a thin dark crack in the grass and coloured pebbles at its edge (j, k: the vein's colour).</summary>
    internal static readonly PixelForma SinalMineral = new(-9, -5,
        "..........j.......",
        ".jk....iii..m.....",
        "...iiii...ii.jk...",
        "..m.........iii...",
        "......kj.......i..");

    /// <summary>A hole begun: the turf scraped off, a shallow mark and a few crumbs thrown aside.</summary>
    internal static readonly PixelForma Raspado = new(-7, -3,
        "...dddddd.....",
        ".dcccccccd.ee.",
        ".cbbbbbbbc.de.",
        "..ccccccc.....");

    /// <summary>The open hole: a dark pit around the spot's foot and the pile of earth beside it (a vein stands in it; a loose find lies in it).</summary>
    internal static readonly PixelForma Aberto = new(-12, -4,
        "...................eee..",
        "...cccccccccccc...deeed.",
        ".ccbbbbbbbbbbbbccddddddd",
        "cbbaaaaaaaaaaaabbcdcdcdd",
        "cbaaaaaaaaaaaaaabc.cccc.",
        ".cbbaaaaaaaaaabbc.......",
        "..cccccccccccccc........");

    /// <summary>The emptied hole: the same pit, its bottom bare and dry (nothing left to take).</summary>
    internal static readonly PixelForma Vazio = new(-12, -4,
        "........................",
        "...cccccccccccc....eee..",
        ".ccbbbbbbbbbbbbcc.deeed.",
        "cbbccbcbbcbbcbbbbcdcdcd.",
        "cbbcbbbcbbcbbcbbc..ccc..",
        ".cbbbbbbbbbbbbbc........",
        "..cccccccccccccc........");

    /// <summary>An emptied hole a few days later: settled earth, flat and faint (drawn half transparent).</summary>
    internal static readonly PixelForma Assentado = new(-8, -2,
        "..dd.dcd.dd.....",
        ".dcdcdddcdcdd...",
        "..dd.ddd.dd.....");

    private static Color[]? _cores;
    private static Color[] Cores => _cores ??= System.Array.ConvertAll(Paleta, c => new Color(c));

    /// <summary>The palette with the pebbles in <paramref name="vein"/> (and a lighter tone of it), or the common one.</summary>
    public static Color[] ComPedrinhas(Color? vein)
    {
        var p = (Color[])Cores.Clone();
        if (vein is { } v) { p[9] = v; p[10] = v.Lerp(Colors.White, 0.45f); }
        return p;
    }

    /// <summary>Draws a sign: the root's mound or the crack with pebbles (in <paramref name="vein"/>'s colour, if any); a glint now and then.</summary>
    public static void DrawSign(CanvasItem c, bool mineral, Color? vein, float time, int variation)
    {
        int side = variation % 2 == 0 ? 1 : -1;
        if (mineral)
        {
            SinalMineral.Pintar(c, ComPedrinhas(vein), side);
            if (Mathf.PosMod(time + variation * 0.31f, 3.1f) < 0.14f) c.DrawRect(new Rect2(side > 0 ? -8 : 7, -4, 1, 1), Colors.White);
        }
        else SinalVegetal.Pintar(c, Cores, side);
    }

    /// <summary>Draws the hole in its <paramref name="stage"/> (settled earth when <paramref name="closed"/>).</summary>
    public static void DrawHole(CanvasItem c, Plains.DigStage stage, bool closed, int variation)
    {
        int side = variation % 2 == 0 ? 1 : -1;
        if (closed) { Assentado.Pintar(c, System.Array.ConvertAll(Cores, k => new Color(k, 0.55f)), side); return; }
        switch (stage)
        {
            case Plains.DigStage.Started: Raspado.Pintar(c, Cores, side); break;
            case Plains.DigStage.Revealed: Aberto.Pintar(c, Cores, side); break;
            case Plains.DigStage.Exhausted: Vazio.Pintar(c, Cores, side); break;
        }
    }

    /// <summary>The loose find lying in the open hole: its bag icon at game size and a glint, so it reads as "something to pick up".</summary>
    public static void DrawLooseFind(CanvasItem c, string item, float time)
    {
        Game.ItemIcons.Draw(c, item, new Vector2(0, -2), 1);
        if (Mathf.PosMod(time, 1.6f) < 0.18f) c.DrawRect(new Rect2(3, -6, 1, 1), Colors.White);
    }
}
