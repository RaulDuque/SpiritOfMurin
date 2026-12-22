namespace SpiritOfMurin.Elements;

/// <summary>Presentation only. Supply a persistent creature ID and a fixed channel per trait.
/// Never derive rarity, statistics or loot from these samples.</summary>
internal static class IndividualAnatomy
{
    internal static uint Sample(string persistentId, uint channel)
    {
        unchecked
        {
            uint h = 2166136261u ^ channel;
            foreach (char c in persistentId) h = (h ^ c) * 16777619u;
            h ^= h >> 16;
            h *= 0x7feb352du;
            return h ^ (h >> 15);
        }
    }

    internal enum MarineForm { Oval, Streamlined, RobustHead }
    internal static MarineForm SeaTurtle(string persistentId) => (MarineForm)(Sample(persistentId, 1) % 3);
}
