using System.Collections.Generic;
using Godot;
using SpiritOfMurin.Characters.Visual;

namespace SpiritOfMurin.Elements;

/// <summary>
/// The base of the creator's Dez-Árvores pack (user-docs/.../Arvores-Murim/Dez-Arvores): each tree brings its own layers and
/// palette (<see cref="Camadas"/>, <see cref="Cores"/>), sharing the sway and the axe's work. Renamed from the pack's
/// <c>ArvoreDoBosqueArt</c> so it lives beside the first pack's base of the same name; the drawings are unchanged.
/// </summary>
public abstract class ArvoreDoBosqueDezArt : ElementArt
{
    internal abstract BosqueCamada[] Camadas { get; }
    internal abstract Color[] Cores { get; }
    protected abstract int Raio { get; }
    protected abstract int Altura { get; }
    protected abstract bool Salgueiro { get; }

    /// <summary>
    /// 2A (natureza): o sprite e o balanço de cada espécie (pela classe), sem sombra pintada (a do chão é do PlainsShadows).
    /// O segundo nome é a variação (tamanho) que a variação do lugar às vezes escolhe.
    /// </summary>
    private static readonly Dictionary<string, (string, string)> Sprites = new()
    {
        ["PinheiroAgulhaDeAcoArt"] = ("christmas_tree1", "christmas_tree2"),
        ["PinheiroEscadaDaSerraArt"] = ("christmas_tree2", "christmas_tree1"),
        ["PinheiroIrmaosDaGeadaArt"] = ("christmas_tree2", "christmas_tree3"),
        ["PinheiroLequeDoPenhascoArt"] = ("christmas_tree1", "christmas_tree2"),
        ["PinheiroToucaDeNeveArt"] = ("christmas_tree1", "christmas_tree3"),
        ["SalgueiroBrotoDaFonteArt"] = ("moss_tree2", "moss_tree3"),
        ["SalgueiroGuardiaoOcoArt"] = ("moss_tree1", "moss_tree2"),
        ["SalgueiroLanternaDePrimaveraArt"] = ("tree3", "tree1"),
        ["SalgueiroPonteDoRioArt"] = ("moss_tree2", "moss_tree1"),
        ["SalgueiroVeuDeJadeArt"] = ("tree1", "tree2"),
    };

    // A silhueta de neve recebe luz de jade na planície. Galeria mantém a paleta de origem.
    private Color[]? _planicie;
    private Color[] PaletaPlanicie()
    {
        if (_planicie != null) return _planicie;
        _planicie = (Color[])Cores.Clone();
        for (int i=5; i<=8; i++) _planicie[i] = _planicie[i].Lerp(ArvoreDoBosqueArt.Paletas[Salgueiro ? 1 : 7][i], .42f);
        if (this is PinheiroToucaDeNeveArt) _planicie[10] = new Color("#b4bf76");
        return _planicie;
    }

    internal void DesenharMatriz(CanvasItem c, ElementDef def, in ElementPose p)
        => FloraCodigo.BosqueDez(c, def, p, Camadas, PaletaPlanicie(), Altura, Salgueiro, toco: false);

    public override void Draw(CanvasItem c, ElementDef? def, in ElementPose p)
    {
        if (EstiloNatureza.Codigo) { FloraCodigo.BosqueDez(c, def, p, Camadas, Cores, Altura, Salgueiro); return; } // style "Código": the old drawing in code
        int hv = Hv(p.Variation) & int.MaxValue;
        bool salgueiro = Salgueiro;
        int pe = -3;
        if (p.State == ElementState.Depleted || p.State == ElementState.Falling)
        {
            Toco(c, pe);
            if (p.State == ElementState.Depleted) return;
        }
        var (a, b) = Sprites.TryGetValue(GetType().Name, out var par) ? par : salgueiro ? ("moss_tree1", "moss_tree2") : ("christmas_tree1", "christmas_tree2");
        string nome = hv % 4 == 0 ? b : a;
        // acento raro (1 em 12): a Lanterna de Primavera floresce em rosa; as outras árvores ficam sempre verdes
        if (GetType().Name == "SalgueiroLanternaDePrimaveraArt" && (hv >> 3) % 12 == 0) nome = hv % 2 == 0 ? "flower_tree1" : "flower_tree2";
        var sprite = NaturezaRaster.Obter("arvores", nome, true);
        if (sprite == null) { NaturezaRaster.Reserva(c, pe, 24, 60); return; }
        NaturezaRaster.Arvore(c, sprite, p, hv, pe, salgueiro ? 1.3f : 1f);
        if (p.State == ElementState.Falling) return;
        int cortes = Mathf.Clamp(Mathf.CeilToInt(p.Progress * 4), 0, 4);
        var pal = Cores;
        for (int i = 0; i < cortes; i++)
        {
            Fill(c, -2, pe - 3 - 2 * i, 3, 2, pal[4]);
            Fill(c, -2, pe - 3 - 2 * i, 2, 1, pal[3]);
        }
    }

    private void Toco(CanvasItem c, int pe)
    {
        var pal = Cores;
        int r = 3 + Altura / 24;
        Fill(c, -r, pe - 5, 2 * r, 6, pal[0]);
        Fill(c, 1-r, pe - 4, 2 * r-2, 4, pal[1]);
        Fill(c, 1-r, pe - 5, 2 * r-2, 2, pal[3]);
        Fill(c, -2, pe - 5, 3, 1, pal[2]);
    }
}
