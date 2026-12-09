using Godot;
using static SpiritOfMurin.Elements.VilarejoArt;
using static SpiritOfMurin.Elements.VilarejoPessoasArt;

namespace SpiritOfMurin.Elements;

public static class BrasaArt
{
    public static void Brasa(CanvasItem c, float x, float y, bool escuro, bool martelo, GenteAtividade atividade = GenteAtividade.Idle,
        float tempo = 0f)
    {
        var o = new Roupa { Manto = new("#5a4a40"), Sombra = new("#3e322a"), Avental = new("#4a2e1e"), BracosNus = true, Pele = new("#b9805a"), Cabelo = new("#1a1410"), Calca = new("#2a221a") };
        if (escuro) { var d = VilarejoArt.Silhueta; o.Manto = o.Sombra = o.Pele = o.Calca = d; o.Avental = d; o.Cabelo = d; }
        Pessoa(c, x, y, o, atividade, tempo);
        var cabo = escuro ? VilarejoArt.Silhueta : VilarejoArt.MadeiraEscura;
        var cabeca = escuro ? VilarejoArt.Silhueta : VilarejoArt.Pedra;
        int fase = atividade == GenteAtividade.Forge ? GentePoseArt.FaseMarreta(tempo) : martelo ? 0 : 3;
        switch (fase)
        {
            case 0: R(c, x + 7, y - 34, 2, 12, cabo); R(c, x + 4, y - 38, 8, 5, cabeca); break;
            case 1: R(c, x + 8, y - 36, 2, 13, cabo); R(c, x + 6, y - 41, 8, 5, cabeca); break; // antecipacao: puxa para tras
            case 2: R(c, x + 7, y - 24, 2, 12, cabo); R(c, x + 5, y - 13, 8, 5, cabeca); GentePoseArt.Faiscas(c, x + 10, y - 13, GentePoseArt.ProgressoGolpe(tempo)); break;
            default: R(c, x + 7, y - 20, 2, 10, cabo); R(c, x + 5, y - 12, 7, 4, cabeca); break;
        }
    }
}
