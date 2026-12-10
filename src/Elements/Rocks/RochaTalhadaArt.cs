using System.Collections.Generic;
using Godot;
using SpiritOfMurin.Characters.Visual;
namespace SpiritOfMurin.Elements;

/// <summary>
/// As pedras especiais: um sprite de pedra (<c>assets/art/natureza/rochas/rockN_*</c>, sem sombra pintada: a do chão é do
/// PlainsShadows). Cada classe usa uma família de pedra (<see cref="Familias"/>) e o tamanho vem da largura do desenho antigo
/// (<see cref="Forma"/>). Quebrando, a pedra afunda e deixa lascas; a picareta abre rachaduras de 1 px e as faíscas brancas mostram
/// que a pedra tem veio (<c>veined</c>). <see cref="Forma"/> e <see cref="Paleta"/> das classes só servem agora para o tamanho.
/// </summary>
public abstract class RochaTalhadaArt : ElementArt
{
    internal abstract PixelForma Forma { get; }
    internal abstract Color[] Paleta { get; }
    private int? _familia;

    /// <summary>A família (1 a 8) de cada pedra especial.</summary>
    private static readonly Dictionary<string, int> Familias = new()
    {
        ["RochaAltarDeMusgoArt"] = 4, ["RochaColmeiaDeBasaltoArt"] = 8, ["RochaCoracaoDeFerrugemArt"] = 2, ["RochaDenteDaSerraArt"] = 1,
        ["RochaEspiralDoTempoArt"] = 6, ["RochaGemeasDoTrovaoArt"] = 7, ["RochaGeodoDaLuaArt"] = 3, ["RochaLajeDasMaresArt"] = 6,
        ["RochaPortaDoVentoArt"] = 5, ["RochaSeixosDoRemansoArt"] = 4,
    };

    public override void Draw(CanvasItem c, ElementDef? def, in ElementPose p)
    {
        if (EstiloNatureza.Codigo) { RochasCodigo.Talhada(c, def, p, Forma, Paleta); return; } // style "Código": the old drawing in code
        int seed = Hv(p.Variation);
        const float pe = -2;
        _familia ??= Familias.TryGetValue(GetType().Name, out var f) ? f : 5;
        int fam = _familia.Value;
        bool inteira = p.State == ElementState.Standing;
        float k = inteira ? 0 : p.State == ElementState.Depleted ? 1 : Mathf.Clamp(p.FallT, 0, 1);
        if (!inteira) NaturezaRaster.Entulho(c, "rochas", NaturezaRaster.Rocha(fam, 4), NaturezaRaster.Rocha(fam, 5), seed, k, pe);
        if (k >= 1) return;
        var sprite = NaturezaRaster.Obter("rochas", NaturezaRaster.Rocha(fam, Forma.Largura >= 44 ? 1 : 2));
        if (sprite == null) { NaturezaRaster.Reserva(c, pe, 24, 20); return; }
        // ao quebrar, a pedra afunda em volta do pé
        NaturezaRaster.Desenhar(c, sprite, 0, pe, 0, 1, 1 - k, inteira ? p.Flash : 0);
        if (!inteira) return;
        if (def is { Veined: true }) NaturezaRaster.Brilho(c, sprite, pe, seed, p.Time);
        if (p.Progress > 0) NaturezaRaster.Rachaduras(c, sprite, pe, p.Progress, seed);
    }
}
