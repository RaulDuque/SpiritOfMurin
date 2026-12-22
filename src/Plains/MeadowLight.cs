using Godot;

namespace SpiritOfMurin.Plains;

// 11E.6 · wave6 e o campo de luz do Jabuti. Coordenadas em pixels do mundo.
internal static class MeadowLight
{
    private static readonly Color[] Field = { new("#36593d"), new("#47683e"), new("#557542"), new("#628047"), new("#768c49") };
    private static readonly Color[] Wood = { new("#203b37"), new("#284439"), new("#33593e"), new("#416645"), new("#527447") };

    internal static float Wave(float x, float y) =>
        7 * Mathf.Sin(x*.027f + Mathf.Sin(y*.031f)) + 5 * Mathf.Cos(y*.053f+x*.019f) + 2 * Mathf.Sin(x*.107f+y*.076f);

    internal static Color Grass(float x, float y, float shade, float grain)
    {
        float z = Wave(x+384,y) + 8*Mathf.Sin(x*.012f+y*.021f) + grain*4;
        float u = Mathf.Clamp((z+12)/8,0,4);
        int i = Mathf.Min(3,(int)u);
        return Field[i].Lerp(Field[i+1],u-i).Lerp(Wood[i].Lerp(Wood[i+1],u-i),Mathf.SmoothStep(.12f,.8f,shade));
    }
}
