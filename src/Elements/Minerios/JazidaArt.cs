using System.Collections.Generic;
using Godot;

namespace SpiritOfMurin.Elements;

/// <summary>
/// A jazida (veio) de minério da Planície e das cavernas: um sprite de cristal (<c>assets/art/natureza/cristais</c>), sem
/// sombra pintada (a do chão é do PlainsShadows). A cor vem do minério e o tamanho (grande, média, pequena) do nome da classe
/// (<c>VeioOuroGrandeArt</c>: ouro, grande). Ao quebrar, o cristal afunda e deixa lascas; a picareta abre rachaduras de 1 px e
/// as faíscas brancas mostram que a jazida pode ser minerada. As letras do desenho antigo, passadas pelas classes dos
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

    private readonly string nomeInteiro, nomeLasca;

    protected JazidaArt(string[] paleta, params string[] linhas)
    {
        string nome = GetType().Name;
        if (nome.StartsWith("Veio")) nome = nome.Substring(4);
        if (nome.EndsWith("Art")) nome = nome.Substring(0, nome.Length - 3);
        int tamanho = nome.EndsWith("Grande") ? 1 : nome.EndsWith("Media") ? 2 : 3;
        foreach (var fim in new[] { "Grande", "Media", "Pequena" })
            if (nome.EndsWith(fim)) { nome = nome.Substring(0, nome.Length - fim.Length); break; }
        string cor = Cores.TryGetValue(nome.ToLowerInvariant(), out var c) ? c : "blue";
        nomeInteiro = cor + "_crystal" + tamanho;
        nomeLasca = cor + "_crystal4";
    }

    public override void Draw(CanvasItem c, ElementDef? def, in ElementPose p)
    {
        int seed = Hv(p.Variation);
        bool inteira = p.State == ElementState.Standing;
        float quebra = inteira ? 0 : p.State == ElementState.Depleted ? 1 : Mathf.Clamp(p.FallT, 0, 1);
        const float pe = -2;
        if (!inteira) NaturezaRaster.Entulho(c, "cristais", nomeLasca, nomeLasca, seed, quebra, pe);
        if (quebra >= 1) return;
        var sprite = NaturezaRaster.Obter("cristais", nomeInteiro);
        if (sprite == null) { NaturezaRaster.Reserva(c, pe, 14, 14); return; }
        // ao quebrar, o cristal afunda em volta do pé
        NaturezaRaster.Desenhar(c, sprite, 0, pe, 0, 1, 1 - quebra, inteira ? p.Flash : 0);
        if (!inteira) return;
        if (p.Progress > 0) NaturezaRaster.Rachaduras(c, sprite, pe, p.Progress, seed);
        NaturezaRaster.Brilho(c, sprite, pe, seed, p.Time);
    }
}
