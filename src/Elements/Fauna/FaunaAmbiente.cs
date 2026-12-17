using Godot;
using SpiritOfMurin.Plains;

namespace SpiritOfMurin.Elements;

internal static class FaunaAmbiente
{
    internal static bool Rim => SceneLight.Live && (SceneLight.Daylight < .6f || SceneLight.Rain > .45f);
    internal static bool Dry(PlainsGenerator? gen, Vector2 position)
    {
        if (SceneLight.Live && SceneLight.Rain > .05f) return false;
        if (gen == null) return false;
        var tile = gen.TileOfPixel(position);
        return gen.TileAt(tile.X, tile.Y) is TileKind.Grass or TileKind.BushGrass;
    }
}
