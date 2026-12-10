using System.Collections.Generic;
using Godot;
using SpiritOfMurin.Characters.Visual;

namespace SpiritOfMurin.Elements;

internal sealed class BosqueCamada
{
    internal readonly int Movimento;
    internal readonly int Altura;
    internal readonly int Topo;
    internal readonly (int X, int Y, int Largura, int Cor)[] Faixas;

    internal BosqueCamada(int x, int y, int movimento, params string[] linhas)
    {
        Movimento = movimento;
        Altura = linhas.Length;
        Topo = y;
        const string pigmentos = "obwcrdmhlfeg";
        var faixas = new List<(int, int, int, int)>();
        for (int i = 0; i < linhas.Length; i++)
        {
            string linha = linhas[i];
            for (int inicio = 0; inicio < linha.Length;)
            {
                char cor = linha[inicio];
                int fim = inicio + 1;
                while (fim < linha.Length && linha[fim] == cor) fim++;
                if (cor != '.') faixas.Add((x + inicio, y + i, fim - inicio, pigmentos.IndexOf(cor)));
                inicio = fim;
            }
        }
        Faixas = faixas.ToArray();
    }

    // a copy moved dx px to the side (one tree taken out of a drawing with two, centred on its own foot)
    internal BosqueCamada(BosqueCamada fonte, int dx)
    {
        Movimento = fonte.Movimento; Altura = fonte.Altura; Topo = fonte.Topo;
        Faixas = System.Array.ConvertAll(fonte.Faixas, f => (f.X + dx, f.Y, f.Largura, f.Cor));
    }
}

public abstract class ArvoreDoBosqueArt : ElementArt
{
    protected abstract int PrimeiraVariante { get; }
    internal static readonly Color[][] Paletas =
    {
        new Color[] { new("#202a23"), new("#56473c"), new("#786548"), new("#ae9367"), new("#393a32"), new("#415f45"), new("#62864e"), new("#88a757"), new("#b4c87c"), new("#c66c82"), new("#ffd4c4"), new("#f4c67c") },
        new Color[] { new("#202a23"), new("#56473c"), new("#786548"), new("#ae9367"), new("#393a32"), new("#2e5347"), new("#4b7653"), new("#739754"), new("#abc17c"), new("#c66c82"), new("#ffd4c4"), new("#f4c67c") },
        new Color[] { new("#202a23"), new("#56473c"), new("#786548"), new("#ae9367"), new("#393a32"), new("#365748"), new("#587b55"), new("#81a269"), new("#b2c886"), new("#c66c82"), new("#ffd4c4"), new("#f4c67c") },
        new Color[] { new("#202a23"), new("#56473c"), new("#786548"), new("#ae9367"), new("#393a32"), new("#344d40"), new("#596e43"), new("#819154"), new("#abb777"), new("#c66c82"), new("#ffd4c4"), new("#f4c67c") },
        new Color[] { new("#202a23"), new("#56473c"), new("#786548"), new("#ae9367"), new("#393a32"), new("#2f4844"), new("#45665a"), new("#678770"), new("#9eae86"), new("#c66c82"), new("#ffd4c4"), new("#f4c67c") },
        new Color[] { new("#202a23"), new("#56473c"), new("#786548"), new("#ae9367"), new("#393a32"), new("#304e4b"), new("#47695f"), new("#799987"), new("#d4dfc5"), new("#c66c82"), new("#ffd4c4"), new("#f4c67c") },
        new Color[] { new("#202a23"), new("#56473c"), new("#786548"), new("#ae9367"), new("#393a32"), new("#294a4c"), new("#395e62"), new("#628486"), new("#94aba4"), new("#c66c82"), new("#ffd4c4"), new("#f4c67c") },
        new Color[] { new("#202a23"), new("#56473c"), new("#786548"), new("#ae9367"), new("#393a32"), new("#304a3e"), new("#486549"), new("#6f8557"), new("#a9ad71"), new("#c66c82"), new("#ffd4c4"), new("#f4c67c") },
        new Color[] { new("#202a23"), new("#56473c"), new("#786548"), new("#ae9367"), new("#393a32"), new("#243f3d"), new("#345945"), new("#557953"), new("#889265"), new("#c66c82"), new("#ffd4c4"), new("#f4c67c") },
        new Color[] { new("#202a23"), new("#56473c"), new("#786548"), new("#ae9367"), new("#393a32"), new("#2d4743"), new("#456756"), new("#6f8c69"), new("#acb991"), new("#c66c82"), new("#ffd4c4"), new("#f4c67c") }
    };
    private static readonly int[] Raios = { 24,36,31,46,49,17,18,39,34,46 };
    internal static readonly int[] Alturas = { 36,51,62,58,82,34,57,55,84,71 };

    /// <summary>
    /// 2A (natureza): o sprite de cada modelo (0 a 4 salgueiros, 5 a 9 pinheiros), na pasta <c>arvores</c>; a parte 1 e a 2 do Dois Cumes
    /// são a árvore menor e a maior. Sem sombra pintada (a do chão é do PlainsShadows).
    /// Sprint 3 (A, curadoria): só verdes na planície; as árvores de neve (<c>snow_*</c>) e de flor rosa (<c>flower_tree*</c>)
    /// ficam fora (os PNGs continuam na pasta, para um bioma de neve e o acento raro do Bosque do Orvalho).
    /// </summary>
    private static readonly string[] Sprites =
    {
        "moss_tree1", "moss_tree2", "tree1", "tree2", "moss_tree1",
        "christmas_tree3", "christmas_tree2", "christmas_tree1", "christmas_tree2", "christmas_tree1"
    };

    public override void Draw(CanvasItem c, ElementDef? def, in ElementPose p)
    {
        if (EstiloNatureza.Codigo) { FloraCodigo.Bosque(c, def, p, PrimeiraVariante); return; } // style "Código": the old drawing in code
        int hv = Hv(p.Variation) & int.MaxValue;
        int escolha = (int)(def?.LookF("variante", 0) ?? 0);
        int id = PrimeiraVariante + (escolha >= 1 && escolha <= 5 ? escolha - 1 : hv % 5);
        int parte = (int)(def?.LookF("parte", 0) ?? 0);
        int pe = -3;
        if (p.State == ElementState.Depleted || p.State == ElementState.Falling)
        {
            Toco(c, pe, id);
            if (p.State == ElementState.Depleted) return;
        }
        string nome = id >= 5 && parte == 1 ? "christmas_tree2" : id >= 5 && parte == 2 ? "christmas_tree1" : Sprites[id];
        var sprite = NaturezaRaster.Obter("arvores", nome, true);
        if (sprite == null) { NaturezaRaster.Reserva(c, pe, 24, 60); return; }
        // balança em pé (os salgueiros um pouco mais); caindo, gira em volta do pé
        NaturezaRaster.Arvore(c, sprite, p, hv, pe, id < 5 ? 1.3f : 1f);
        if (p.State == ElementState.Falling) return;
        int cortes = Mathf.Clamp(Mathf.CeilToInt(p.Progress * 4), 0, 4);
        var pal = Paletas[id];
        for (int i = 0; i < cortes; i++)
        {
            Fill(c, -2, pe - 3 - 2 * i, 3, 2, pal[4]);
            Fill(c, -2, pe - 3 - 2 * i, 2, 1, pal[3]);
        }
    }

    private static readonly Dictionary<(int Id, int Parte), (BosqueCamada[] Camadas, int Raio, int Altura)?> _partes = new();

    /// <summary>
    /// 2026-12-01: the trees of one drawing, one at a time. A drawing with several trunks (the Pinheiro dos Dois Cumes) is
    /// split at each trunk layer (<c>Movimento = 0</c>): the trunk and the crowns drawn after it are one tree. The tree is
    /// moved so its trunk stands on the element's foot; its shadow and its height come from its own size. Null when the
    /// drawing has no such part (the whole drawing is used).
    /// </summary>
    internal static (BosqueCamada[] Camadas, int Raio, int Altura)? Parte(int id, int parte)
    {
        if (_partes.TryGetValue((id, parte), out var pronta)) return pronta;
        (BosqueCamada[], int, int)? saida = null;
        var grupos = new List<List<BosqueCamada>>();
        foreach (var camada in BosqueModelos.Todas[id])
        {
            if (camada.Movimento == 0 || grupos.Count == 0) grupos.Add(new List<BosqueCamada>());
            grupos[^1].Add(camada);
        }
        if (grupos.Count > 1 && parte >= 1 && parte <= grupos.Count && grupos[parte - 1][0].Movimento == 0)
        {
            var grupo = grupos[parte - 1];
            var tronco = grupo[0];
            // the trunk's middle a little above the roots (the roots spread to the sides)
            int linha = tronco.Topo + Mathf.Max(0, tronco.Altura - 10);
            int x0 = int.MaxValue, x1 = int.MinValue;
            foreach (var f in tronco.Faixas) if (f.Y == linha) { x0 = Mathf.Min(x0, f.X); x1 = Mathf.Max(x1, f.X + f.Largura); }
            int dx = x0 == int.MaxValue ? 0 : -Mathf.RoundToInt((x0 + x1) / 2f);
            var camadas = grupo.ConvertAll(cm => new BosqueCamada(cm, dx)).ToArray();
            int esq = int.MaxValue, dir = int.MinValue, topo = 0;
            foreach (var cm in camadas)
                foreach (var f in cm.Faixas) { esq = Mathf.Min(esq, f.X); dir = Mathf.Max(dir, f.X + f.Largura); topo = Mathf.Min(topo, f.Y); }
            saida = (camadas, Mathf.Max(12, Mathf.RoundToInt((dir - esq) / 2f * 0.75f)), Mathf.Max(20, -topo));
        }
        _partes[(id, parte)] = saida;
        return saida;
    }

    private static void Toco(CanvasItem c, int pe, int id)
    {
        var pal = Paletas[id];
        int r = 3 + Alturas[id] / 24;
        Fill(c, -r, pe - 5, 2 * r, 6, pal[0]);
        Fill(c, 1-r, pe - 4, 2 * r-2, 4, pal[1]);
        Fill(c, 1-r, pe - 5, 2 * r-2, 2, pal[3]);
        Fill(c, -2, pe - 5, 3, 1, pal[2]);
    }
}
