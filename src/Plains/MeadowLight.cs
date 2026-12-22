using Godot;

namespace SpiritOfMurin.Plains;

// 11E.6 · wave6 e o campo de luz do Jabuti. Coordenadas em pixels do mundo.
internal static class MeadowLight
{
    private static readonly Color[] Field = { new("#36593d"), new("#47683e"), new("#557542"), new("#628047"), new("#768c49") };
    private static readonly Color[] Wood = { new("#203b37"), new("#284439"), new("#33593e"), new("#416645"), new("#527447") };

    private static readonly Color[] Lake =
    {
        new("#87B69A"), new("#67A69A"), new("#52968D"), new("#468782"), new("#397A80"),
        new("#306D76"), new("#295E6C"), new("#245569"), new("#224E5C"), new("#1B3E4C")
    };

    internal static Color Water(float x, float y, float distance, float grain)
    {
        float ripple = 4*Mathf.Sin(y*.57f+x*.031f)+4*Mathf.Cos(y*.12f+x*.048f)+grain*4;
        float floor = 105 + Wave(x,y)*.56f + 12*Mathf.Sin(x*.007f+Mathf.Sin(y*.019f)) + 10*Mathf.Cos(y*.014f+x*.006f);
        float depth = Mathf.Clamp((Mathf.Min(distance+ripple,floor)-6)/12,0,9);
        int i = Mathf.Min((int)depth,8);
        return Lake[i].Lerp(Lake[i+1],depth-i);
    }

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
