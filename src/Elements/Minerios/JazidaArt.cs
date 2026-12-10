using System.Collections.Generic;
using Godot;
using SpiritOfMurin.Characters.Visual;

namespace SpiritOfMurin.Elements;

/// <summary>
/// A jazida (veio) de minério da Planície e das cavernas. Sprint 3 (A, curadoria): não é mais um cristal solto na grama, e sim
/// uma <b>pedra cinza</b> (rock 4, a mesma pedra comum) com a ponta de um cristal pequeno (<c>assets/art/natureza/cristais</c>)
/// saindo do topo, sem sombra pintada (a do chão é do PlainsShadows). A cor do cristal vem do minério e o tamanho (grande, média,
/// pequena) do nome da classe (<c>VeioOuroGrandeArt</c>: ouro, grande). Ao quebrar, a pedra e o cristal afundam e deixam lascas;
/// a picareta abre rachaduras de 1 px na pedra e as faíscas brancas no cristal mostram que a jazida pode ser minerada. As letras do desenho antigo, passadas pelas classes dos
/// minérios, não são mais usadas.
/// </summary>
public abstract class JazidaArt : ElementArt
{
    /// <summary>A cor do cristal de cada minério (o nome da classe sem "Veio", o tamanho e "Art", em minúsculas).</summary>
    private static readonly Dictionary<string, string> Cores = new()
    {
        ["carmesim"] = "dark_red", ["carvao"] = "black", ["cobre"] = "red", ["estanho"] = "yellow_green",
        ["ferro"] = "blue", ["jade"] = "green", ["mithril"] = "violet", ["obsidiana"] = "black",
        ["ouro"] = "yellow", ["pedraespiritual"] = "pink", ["prata"] = "white", ["quartzo"] = "white",
    };

    private readonly string nomePedra, nomeCristal, nomeLasca;
    /// <summary>Quanto do pé do cristal fica dentro da pedra (px acima do pé da pedra), pelo tamanho; o cristal é desenhado atrás da pedra.</summary>
    private readonly int pe;
    // the old letter drawing (kept for the style "Código"): one letter a pixel, its palette and the runs of one colour
    private readonly string[] forma;
    private readonly Color[] cores;
    private readonly int largura;
    private readonly (int X, int Y, int W, int Cor)[] trechos;

    protected JazidaArt(string[] paleta, params string[] linhas)
    {
        forma = linhas;
        cores = System.Array.ConvertAll(paleta, cor => new Color(cor));
        largura = linhas[0].Length;
        var lista = new List<(int, int, int, int)>();
        for (int y = 0; y < linhas.Length; y++)
        {
            string linha = linhas[y];
            for (int x = 0; x < linha.Length;)
            {
                int fim = x + 1;
                while (fim < linha.Length && linha[fim] == linha[x]) fim++;
                if (linha[x] != '.') lista.Add((x, y, fim - x, linha[x] - 'a'));
                x = fim;
            }
        }
        trechos = lista.ToArray();
        string nome = GetType().Name;
        if (nome.StartsWith("Veio")) nome = nome.Substring(4);
        if (nome.EndsWith("Art")) nome = nome.Substring(0, nome.Length - 3);
        int tamanho = nome.EndsWith("Grande") ? 1 : nome.EndsWith("Media") ? 2 : 3;
        foreach (var fim in new[] { "Grande", "Media", "Pequena" })
            if (nome.EndsWith(fim)) { nome = nome.Substring(0, nome.Length - fim.Length); break; }
        string cor = Cores.TryGetValue(nome.ToLowerInvariant(), out var c) ? c : "blue";
        // a pedra base (rock 4: 2 grande, 3 média, 4 pequena) e o cristal pequeno que sai do topo dela
        nomePedra = "rock4_" + (tamanho + 1);
        nomeCristal = cor + "_crystal" + (tamanho == 3 ? 4 : 3);
        nomeLasca = cor + "_crystal4";
        pe = tamanho == 1 ? 29 : tamanho == 2 ? 18 : 16;
    }

    public override void Draw(CanvasItem c, ElementDef? def, in ElementPose p)
    {
        if (EstiloNatureza.Codigo) { RochasCodigo.Jazida(c, def, p, forma, cores, largura, trechos); return; } // style "Código": the old drawing in code
        int seed = Hv(p.Variation);
        bool inteira = p.State == ElementState.Standing;
        float quebra = inteira ? 0 : p.State == ElementState.Depleted ? 1 : Mathf.Clamp(p.FallT, 0, 1);
        const float chao = -2;
        if (!inteira)
        {
            // as lascas: da pedra (cinza) e uma ou duas do cristal
            string lascaPedra = nomePedra == "rock4_4" ? "rock4_5" : "rock4_4";
            NaturezaRaster.Entulho(c, "rochas", lascaPedra, "rock4_5", seed, quebra, chao);
            var lasca = NaturezaRaster.Obter("cristais", nomeLasca);
            if (lasca != null)
            {
                float e = Mathf.Clamp(quebra, 0, 1);
                NaturezaRaster.Desenhar(c, lasca, Mathf.Round(-4 - e * 6), chao + 1);
                NaturezaRaster.Desenhar(c, lasca, Mathf.Round(5 + e * 6), chao + 2);
            }
        }
        if (quebra >= 1) return;
        var pedra = NaturezaRaster.Obter("rochas", nomePedra);
        if (pedra == null) { NaturezaRaster.Reserva(c, chao, 14, 14); return; }
        var cristal = NaturezaRaster.Obter("cristais", nomeCristal);
        float flash = inteira ? p.Flash : 0;
        // o cristal vem primeiro: a pedra, desenhada depois, cobre o pé dele e só a ponta aparece; ao quebrar, os dois afundam
        float peCristal = chao - pe * (1 - quebra);
        if (cristal != null) NaturezaRaster.Desenhar(c, cristal, 0, peCristal, 0, 1, 1 - quebra, flash);
        NaturezaRaster.Desenhar(c, pedra, 0, chao, 0, 1, 1 - quebra, flash);
        if (!inteira) return;
        if (p.Progress > 0) NaturezaRaster.Rachaduras(c, pedra, chao, p.Progress, seed);
        if (cristal != null) NaturezaRaster.Brilho(c, cristal, peCristal, seed, p.Time);
    }
}
