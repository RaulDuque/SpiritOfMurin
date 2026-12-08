using Godot;

namespace SpiritOfMurin.Elements;

/// <summary>Paleta e primitivas compartilhadas pelos desenhos do Cais.</summary>
public static class VilarejoArt
{
    public static readonly Color Contorno = new("#16140f"), Bambu = new("#a8a04a"), BambuEscuro = new("#6f6a2e"), BambuNo = new("#d6cf7a"),
        Madeira = new("#7a5a3a"), MadeiraEscura = new("#4e3826"), Tabua = new("#9a7a52"), TabuaEscura = new("#6b5238"),
        Telha = new("#6e3027"), Telha2 = new("#8a4a2e"), TelhaVermelha = new("#9a6a3a"), Parede = new("#c9b48a"), Parede2 = new("#a8936a"),
        Palha = new("#b49a5a"), Palha2 = new("#8f7a44"), Lanterna = new("#c8402a"), LanternaClara = new("#ff9a5a"),
        ToldoAmarelo = new("#e8c35a"), ToldoBranco = new("#efe6cf"), Ferro = new("#3a3a40"), FerroClaro = new("#6a6a74"),
        Fogo = new("#ff8a2a"), FogoClaro = new("#ffd27a"), Pedra = new("#8a877a"), Silhueta = new("#141016"), Terra = new("#6b5a3e"), Terra2 = new("#5e4f36");

    internal static readonly Color Sombra = new(0, 0, 0, 0.25f), SombraForte = new(0, 0, 0, 0.31f);

    internal static void R(CanvasItem c, float x, float y, float w, float h, Color col) =>
        c.DrawRect(new Rect2(Mathf.Round(x), Mathf.Round(y), Mathf.Round(w), Mathf.Round(h)), col);

    internal static readonly Color InkRoof = new("#2c3237"), BlueTile = new("#505864"),
        JadeTile = new("#718184"),
        RiverDeep = new("#294e60"), RiverEdge = new("#4d7480"),
        Ripple = new("#74939a"), Plaster = new("#c8b698");

    internal static void Polygon(CanvasItem c, Color color, params Vector2[] corners) => c.DrawColoredPolygon(corners, color);

}
