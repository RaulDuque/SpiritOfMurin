using Godot;
using SpiritOfMurin.Elements;
using SpiritOfMurin.Plains;

namespace SpiritOfMurin.Caves;

/// <summary>
/// T11 — a cave's mouth standing on the Planície (made by the block that owns its recess tile): the ridge collides except the
/// recess and the apron of stones in front; E at the threshold goes in. Drawing: <see cref="BocaCavernaArt"/>.
/// </summary>
public partial class CaveMouthNode : StaticBody2D
{
    /// <summary>The mouth's data.</summary>
    public CaveMouth Mouth { get; set; } = new();

    /// <inheritdoc />
    public override void _Ready()
    {
        AddToGroup("cavemouths");
        CollisionLayer = 1; CollisionMask = 0;
        float W = BocaCavernaArt.LarguraMeia, B = BocaCavernaArt.BocaMeia, H = BocaCavernaArt.Altura * 0.62f;
        void Box(float x0, float y0, float x1, float y1) => AddChild(new CollisionShape2D { Position = new Vector2((x0 + x1) / 2, (y0 + y1) / 2), Shape = new RectangleShape2D { Size = new Vector2(x1 - x0, y1 - y0) } });
        Box(-W, -H, -B, 0); Box(B, -H, W + 8, 0); // the rock on each side of the recess (and the standing stone)
        Box(-W, -BocaCavernaArt.Altura, W + 8, -H); // the ridge's back
        Box(-B, -H, B, -BocaCavernaArt.BocaAltura + 18); // the recess's back: you step onto the threshold, not into the rock
    }

    /// <inheritdoc />
    public override void _Draw() => BocaCavernaArt.Draw(this, Mouth.Tile.X * 7 + Mouth.Tile.Y * 13, 0);
}
