using Godot;

namespace SpiritOfMurin.Plains;

/// <summary>
/// T08f: a sign of the wolves' territory (decor, no body): old bones on the ground, or claw marks on the rock or trunk it
/// stands at. Drawing: <c>src/Elements/Rocks/EncostaArt.cs</c> (<c>Ossada</c>, <c>Garras</c>).
/// </summary>
public partial class DenSign : Node2D
{
    /// <summary>True for claw marks (drawn over a rock or a trunk), false for bones.</summary>
    public bool Claws { get; set; }
    /// <summary>Seeded variation.</summary>
    public int Variation { get; set; }

    /// <inheritdoc />
    public override void _Draw()
    {
        if (Claws) SpiritOfMurin.Elements.EncostaArt.Garras(this, Variation);
        else SpiritOfMurin.Elements.EncostaArt.Ossada(this, Variation);
    }
}
