using Godot;
using SpiritOfMurin.Dungeons;
using SpiritOfMurin.Elements;
using SpiritOfMurin.Game;

namespace SpiritOfMurin.Plains;

public partial class VillageDoor : Node2D, IPlaceUse
{
    public string DisplayName { get; init; } = "";
    public System.Func<bool> Use { get; init; } = null!;
    public string UseName => DisplayName;
    public float UseReach => 8;
    public System.Func<bool>? Available { get; init; }
    public bool Usable => Available?.Invoke() ?? true;
    public string UseHint(Vector2 at) => Bindings.F($"[use] · {DisplayName}");
}

public partial class VillageRoom : Node2D
{
    public bool IsForge { get; init; }

    public bool IsTeaHouse { get; init; }

    public override void _Draw()
    {
        if (IsTeaHouse) TeaHouseArt.Draw(this);
        else InteriorVilarejoArt.Interior(this, IsForge);
    }
}
