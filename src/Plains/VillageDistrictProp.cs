using Godot;
using SpiritOfMurin.Elements;

namespace SpiritOfMurin.Plains;

public partial class VillageDistrictProp : Node2D
{
    public DetalheCais Kind { get; init; }
    public int Variant { get; init; }

    public override void _Draw() => DetalhesCaisArt.Draw(this, Kind, Variant);
}
