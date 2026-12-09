using Godot;
using static SpiritOfMurin.Elements.VilarejoArt;
using static SpiritOfMurin.Elements.VilarejoPessoasArt;

namespace SpiritOfMurin.Elements;

public static class LumiArt
{
    public static void Lumi(CanvasItem c, float x, float y, bool balanca, GenteAtividade atividade = GenteAtividade.Idle,
        float tempo = 0f, Vector2 direcao = default, float passo = 0f)
    {
        Pessoa(c, x, y, new Roupa { Manto = new("#5a7a8a"), Sombra = new("#3e5a68"), Lenco = new("#e8c35a"), Faixa = new("#e8c35a"), Calca = new("#3a4048"), Cabelo = new("#2a221e") }, atividade, tempo, direcao, passo);
        if (balanca)
        {
            R(c, x + 8, y - 22, 1, 6, VilarejoArt.Ferro); R(c, x + 4, y - 16, 9, 1, VilarejoArt.FerroClaro);
            int sway = Mathf.Sin(tempo * 2.2f) > 0.3f ? 1 : 0;
            R(c, x + 3, y - 15 - sway, 4, 1, new Color("#c9a040")); R(c, x + 10, y - 15 + sway, 4, 1, new Color("#c9a040"));
        }
    }
}
