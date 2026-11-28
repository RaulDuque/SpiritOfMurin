namespace SpiritOfMurin.Creatures;

/// <summary>
/// The fauna's fixed rolls (T08b): a number from the seed, an id and a salt, the same on every machine and every load, so a
/// rare variant drawn for an individual (its place id) survives leaving the block, meditating and continuing with nothing
/// saved. The same hash the pheasant flocks use.
/// </summary>
public static class FaunaRoll
{
    /// <summary>A 32-bit hash of the seed, the id and a salt.</summary>
    public static uint Hash(int seed, string id, int salt)
    {
        unchecked
        {
            uint h = 2166136261u ^ (uint)seed * 16777619u ^ (uint)salt * 2654435761u;
            foreach (char c in id) h = (h ^ c) * 16777619u;
            h ^= h >> 15; h *= 2246822519u; h ^= h >> 13;
            return h;
        }
    }

    /// <summary>A number in [0, 1) from the seed, the id and a salt.</summary>
    public static float Roll01(int seed, string id, int salt) => (Hash(seed, id, salt) & 0xFFFFFF) / (float)0x1000000;
}
