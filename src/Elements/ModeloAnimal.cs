using Godot;
namespace SpiritOfMurin.Elements;

internal sealed record ModeloAnimal(Color[] Pal, PixelForma Corpo, PixelForma Detalhe, PixelForma Terceira);
internal interface IModeloDaFauna { ModeloAnimal Modelo { get; } }
