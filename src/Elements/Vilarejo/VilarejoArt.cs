using Godot;

namespace SpiritOfMurin.Elements;

/// <summary>
/// T15 — the Cais da Lanterna's pieces (elements <c>cerca_bambu</c>, <c>poste_lanterna</c>, <c>casa_baixa</c>, <c>poco</c>,
/// <c>barraca_lumi</c>, <c>oficina_brasa</c>, <c>forja</c>, <c>bigorna</c>, <c>cais</c>, <c>barco</c>), drawn in pixels as on
/// the approved board (<c>user-docs/relatorios/2026-12-05-t15-prancha-cais-da-lanterna.html</c>): the same palette and the
/// same proportions. Each function draws from a top-left (or a base, where said) in the caller's local pixels. Where each
/// piece stands is data (<c>assets/data/plains/plains_vilarejo.json</c> → layout); the rules are in
/// <c>src/Plains/PlainsGame.Village.cs</c>. To change a colour, edit it here.
/// </summary>
public static class VilarejoArt
{
    /// <summary>The palette (the board's).</summary>
    public static readonly Color Contorno = new("#16140f"), Bambu = new("#a8a04a"), BambuEscuro = new("#6f6a2e"), BambuNo = new("#d6cf7a"),
        Madeira = new("#7a5a3a"), MadeiraEscura = new("#4e3826"), Tabua = new("#9a7a52"), TabuaEscura = new("#6b5238"),
        Telha = new("#6e3027"), Telha2 = new("#8a4a2e"), TelhaVermelha = new("#9a6a3a"), Parede = new("#c9b48a"), Parede2 = new("#a8936a"),
        Palha = new("#b49a5a"), Palha2 = new("#8f7a44"), Lanterna = new("#c8402a"), LanternaClara = new("#ff9a5a"),
        ToldoAmarelo = new("#e8c35a"), ToldoBranco = new("#efe6cf"), Ferro = new("#3a3a40"), FerroClaro = new("#6a6a74"),
        Fogo = new("#ff8a2a"), FogoClaro = new("#ffd27a"), Pedra = new("#8a877a"), Silhueta = new("#141016"), Terra = new("#6b5a3e"), Terra2 = new("#5e4f36");

    private static readonly Color Sombra = new(0, 0, 0, 0.25f), SombraForte = new(0, 0, 0, 0.31f);

    private static void R(CanvasItem c, float x, float y, float w, float h, Color col) =>
        c.DrawRect(new Rect2(Mathf.Round(x), Mathf.Round(y), Mathf.Round(w), Mathf.Round(h)), col);

    /// <summary>A stretch of bamboo fence running east from (x, y) (y = its foot).</summary>
    public static void CercaH(CanvasItem c, float x, float y, float len)
    {
        for (float i = 0; i < len; i += 6) { R(c, x + i, y - 14, 3, 16, Bambu); R(c, x + i + 2, y - 14, 1, 16, BambuEscuro); R(c, x + i, y - 9, 3, 1, BambuNo); }
        R(c, x, y - 11, len, 2, BambuEscuro); R(c, x, y - 5, len, 2, BambuEscuro); R(c, x, y + 1, len, 1, Sombra);
    }

    /// <summary>A stretch of bamboo fence running south from (x, y).</summary>
    public static void CercaV(CanvasItem c, float x, float y, float len)
    {
        for (float i = 0; i < len; i += 5) { R(c, x - 2, y + i - 12, 4, 15, Bambu); R(c, x, y + i - 12, 1, 15, BambuEscuro); }
        R(c, x + 2, y, 1, len, Sombra);
    }

    /// <summary>The gate's frame: two posts and a lintel over an opening of <paramref name="w"/> px from (x, y = the foot).</summary>
    public static void Portao(CanvasItem c, float x, float y, float w)
    {
        R(c, x - 2, y - 24, 3, 26, MadeiraEscura); R(c, x + w - 1, y - 24, 3, 26, MadeiraEscura); R(c, x - 2, y - 26, w + 4, 3, MadeiraEscura);
    }

    /// <summary>The lantern pole with its red paper lantern; base at (x, y). Returns the lantern's centre.</summary>
    public static Vector2 PosteLanterna(CanvasItem c, float x, float y, bool acesa)
    {
        R(c, x - 1, y - 34, 3, 36, Bambu); R(c, x, y - 34, 1, 36, BambuEscuro); R(c, x - 1, y - 26, 3, 1, BambuNo); R(c, x - 1, y - 14, 3, 1, BambuNo);
        R(c, x + 1, y - 34, 8, 2, BambuEscuro); R(c, x + 7, y - 32, 1, 3, Contorno);
        R(c, x + 4, y - 29, 7, 9, Contorno); R(c, x + 5, y - 28, 5, 7, Lanterna); R(c, x + 5, y - 27, 5, 1, new Color("#e8604a")); R(c, x + 5, y - 23, 5, 1, new Color("#a0301e")); R(c, x + 6, y - 20, 3, 1, Contorno);
        R(c, x - 3, y, 7, 2, SombraForte);
        var l = new Vector2(x + 7.5f, y - 24);
        if (acesa) { R(c, l.X - 2, l.Y - 4, 5, 7, LanternaClara); R(c, l.X - 1, l.Y - 3, 3, 5, new Color("#ffe0a0")); }
        return l;
    }

    /// <summary>The fisherman's boat, top-left (x, y).</summary>
    public static void Barco(CanvasItem c, float x, float y)
    {
        R(c, x, y, 30, 8, Contorno); R(c, x + 1, y + 1, 28, 6, MadeiraEscura); R(c, x + 3, y + 2, 24, 3, Madeira); R(c, x - 2, y + 2, 3, 3, MadeiraEscura); R(c, x + 29, y + 2, 3, 3, MadeiraEscura);
    }

    /// <summary>The dock: planks <paramref name="len"/> px long and <paramref name="w"/> px wide from (x, y), with its piles.</summary>
    public static void Cais(CanvasItem c, float x, float y, float len, float w)
    {
        R(c, x, y - 1, len, w + 2, Contorno);
        for (float i = 0; i < len; i += 5) { R(c, x + i, y, Mathf.Min(4, len - i), w, Tabua); if (i + 4 < len) R(c, x + i + 4, y, 1, w, TabuaEscura); }
        for (float i = 8; i < len; i += 22) { R(c, x + i, y + w, 3, 5, MadeiraEscura); R(c, x + i, y - 4, 3, 4, MadeiraEscura); }
    }

    /// <summary>A low house seen 3/4, top-left (x, y): wall in front, roof above. Returns the window's corner.</summary>
    public static Vector2 Casa(CanvasItem c, float x, float y, float w, float h, bool telha, bool janelaAcesa)
    {
        R(c, x, y + h * 0.45f, w, h * 0.55f, Contorno); R(c, x + 1, y + h * 0.45f, w - 2, h * 0.55f - 1, Parede); R(c, x + 1, y + h - 4, w - 2, 3, Parede2);
        R(c, x - 3, y, w + 6, h * 0.5f, Contorno); R(c, x - 2, y + 1, w + 4, h * 0.5f - 2, telha ? TelhaVermelha : Palha);
        for (float i = 0; i < w + 4; i += 4) R(c, x - 2 + i, y + 2, 1, h * 0.5f - 4, Palha2);
        R(c, x + w / 2 - 4, y + h - 14, 8, 13, MadeiraEscura);
        var win = new Vector2(x + 6, y + h * 0.6f);
        R(c, win.X, win.Y, 6, 5, Contorno); R(c, win.X + 1, win.Y + 1, 4, 3, janelaAcesa ? new Color("#ffcf7a") : new Color("#2a2620"));
        return win;
    }

    /// <summary>The well, centred on (x, y).</summary>
    public static void Poco(CanvasItem c, float x, float y)
    {
        R(c, x - 9, y - 6, 18, 12, Contorno); R(c, x - 8, y - 5, 16, 10, Pedra); R(c, x - 5, y - 3, 10, 5, new Color("#1a2a30"));
        R(c, x - 9, y - 18, 2, 13, MadeiraEscura); R(c, x + 7, y - 18, 2, 13, MadeiraEscura); R(c, x - 9, y - 19, 18, 2, MadeiraEscura); R(c, x, y - 17, 1, 10, Parede);
    }

    /// <summary>Tia Lumi's stall, the counter's top-left (x, y): open = the striped awning stretched and the scale hanging from
    /// its front edge; closed = the awning rolled up, the scale put away, the counter dark.</summary>
    public static void Barraca(CanvasItem c, float x, float y, bool aberta)
    {
        R(c, x, y + 10, 44, 14, Contorno); R(c, x + 1, y + 11, 42, 12, Madeira); R(c, x + 1, y + 11, 42, 2, Tabua);
        R(c, x + 1, y - 22, 2, 34, MadeiraEscura); R(c, x + 41, y - 22, 2, 34, MadeiraEscura);
        if (aberta)
        {
            R(c, x - 4, y - 26, 52, 10, Contorno);
            for (float i = 0; i < 50; i += 6) { R(c, x - 3 + i, y - 25, 3, 8, ToldoAmarelo); R(c, x + i, y - 25, 3, 8, ToldoBranco); }
            for (int i = 0; i < 52; i += 4) R(c, x - 4 + i, y - 16, 2, 2, i % 8 != 0 ? ToldoAmarelo : ToldoBranco);
            // the scale: beam, chains, two pans
            R(c, x + 33, y - 15, 1, 5, Ferro); R(c, x + 26, y - 10, 15, 1, FerroClaro); R(c, x + 26, y - 9, 1, 5, Ferro); R(c, x + 40, y - 9, 1, 5, Ferro);
            R(c, x + 23, y - 4, 7, 2, new Color("#c9a040")); R(c, x + 37, y - 4, 7, 2, new Color("#c9a040"));
            R(c, x + 4, y + 7, 5, 4, new Color("#5f8a3a")); R(c, x + 11, y + 7, 6, 4, new Color("#a0603a")); R(c, x + 19, y + 8, 4, 3, new Color("#d08a3a"));
        }
        else
        {
            R(c, x - 2, y - 24, 48, 5, Contorno); R(c, x - 1, y - 23, 46, 3, ToldoAmarelo);
            for (float i = 0; i < 46; i += 6) R(c, x - 1 + i, y - 23, 3, 3, ToldoBranco);
            R(c, x + 1, y + 11, 42, 12, new Color("#3a2c20"));
        }
    }

    /// <summary>The stone forge, top-left (x, y): <paramref name="brasa"/> 0 cold, 1 embers, 2 working. Returns the mouth's centre.</summary>
    public static Vector2 Forja(CanvasItem c, float x, float y, int brasa)
    {
        R(c, x, y, 22, 16, Contorno); R(c, x + 1, y + 1, 20, 14, new Color("#6a665c")); R(c, x + 2, y + 2, 18, 3, Pedra); R(c, x + 6, y + 6, 10, 7, new Color("#1a1410"));
        if (brasa >= 2) { R(c, x + 7, y + 8, 8, 4, Fogo); R(c, x + 9, y + 9, 4, 2, FogoClaro); }
        else if (brasa == 1) { R(c, x + 8, y + 10, 6, 2, new Color("#a0401a")); R(c, x + 10, y + 10, 2, 1, Fogo); }
        R(c, x + 14, y - 14, 6, 14, new Color("#4a463c")); R(c, x + 15, y - 14, 4, 1, new Color("#6a665c"));
        return new Vector2(x + 11, y + 9);
    }

    /// <summary>The anvil, base at (x, y); <paramref name="silhueta"/> = cut out dark against the forge's glow.</summary>
    public static void Bigorna(CanvasItem c, float x, float y, bool silhueta)
    {
        var col = silhueta ? Silhueta : Ferro;
        R(c, x - 8, y - 8, 16, 3, col); R(c, x - 10, y - 8, 3, 2, col); R(c, x - 4, y - 5, 8, 4, col); R(c, x - 6, y - 1, 12, 3, col);
        if (!silhueta) R(c, x - 8, y - 8, 16, 1, FerroClaro);
    }

    /// <summary>Mestre Brasa's open-fronted shed, top-left (x, y): the roof on posts, the dark inside.</summary>
    public static void Oficina(CanvasItem c, float x, float y)
    {
        R(c, x - 4, y - 4, 92, 26, Contorno); R(c, x - 3, y - 3, 90, 24, Telha);
        for (float i = 0; i < 90; i += 5) R(c, x - 3 + i, y - 2, 1, 22, Telha2);
        R(c, x, y + 20, 3, 40, MadeiraEscura); R(c, x + 81, y + 20, 3, 40, MadeiraEscura); R(c, x, y + 20, 84, 6, new Color("#2a221a"));
        R(c, x + 3, y + 26, 78, 34, new Color("#3a3028"));
    }

    /// <summary>The trodden path: a band of earth.</summary>
    public static void Caminho(CanvasItem c, Rect2 r)
    {
        R(c, r.Position.X, r.Position.Y, r.Size.X, r.Size.Y, Terra);
        for (float y = r.Position.Y; y < r.End.Y; y += 6) R(c, r.Position.X, y, r.Size.X, 2, Terra2);
    }
}
