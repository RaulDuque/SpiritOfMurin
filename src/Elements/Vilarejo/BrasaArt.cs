using Godot;
using static SpiritOfMurin.Elements.VilarejoArt;
using static SpiritOfMurin.Elements.VilarejoPessoasArt;

namespace SpiritOfMurin.Elements;

public static class BrasaArt
{
    public static void Brasa(CanvasItem c, float x, float y, bool escuro, bool martelo)
    {
        var o = new Roupa { Manto = new("#5a4a40"), Sombra = new("#3e322a"), Avental = new("#4a2e1e"), BracosNus = true, Pele = new("#b9805a"), Cabelo = new("#1a1410"), Calca = new("#2a221a") };
        if (escuro) { var d = VilarejoArt.Silhueta; o.Manto = o.Sombra = o.Pele = o.Calca = d; o.Avental = d; o.Cabelo = d; }
        Pessoa(c, x, y, o);
        var cabo = escuro ? VilarejoArt.Silhueta : VilarejoArt.MadeiraEscura;
        var cabeca = escuro ? VilarejoArt.Silhueta : VilarejoArt.Pedra;
        if (martelo) { R(c, x + 7, y - 34, 2, 12, cabo); R(c, x + 4, y - 38, 8, 5, cabeca); }
        else { R(c, x + 7, y - 20, 2, 10, cabo); R(c, x + 5, y - 12, 7, 4, cabeca); }
    }
}
