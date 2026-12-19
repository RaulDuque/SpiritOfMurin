using Godot;
using SpiritOfMurin.Elements;

namespace SpiritOfMurin.Plains;

public partial class VillageDistrictProp : Node2D
{
    public DetalheCais Kind { get; init; }
    public int Variant { get; init; }

    public Texture2D? RasterArtwork { get; init; }
    public Vector2 ArtworkExtent { get; init; }

    public override void _Ready()
    {
        if (RasterArtwork != null) TextureFilter = TextureFilterEnum.Nearest;
    }

    public override void _Draw()
    {
        if (Kind == DetalheCais.CasaDeCha && RasterArtwork is { } texture)
            CaisRasterPreviewArt.DrawTeaHouse(this, texture);
        else if (RasterArtwork is { } prop)
            CaisRasterPreviewArt.DrawProp(this, prop, ArtworkExtent);
        else
            DetalhesCaisArt.Draw(this, Kind, Variant);
        CaisGarden.District(this);
    }
}
