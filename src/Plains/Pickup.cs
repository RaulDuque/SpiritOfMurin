using Godot;

namespace SpiritOfMurin.Plains;

/// <summary>
/// Something lying in the world that E picks up once: flint, a hard branch, a herb, a bitter root.
/// The origin is its foot (it sits in the y-sorted world). It has no collision.
/// </summary>
public partial class Pickup : Node2D
{
    /// <summary>The generator's stable id (the world state keys on it).</summary>
    public string FeatureId { get; set; } = "";

    /// <summary>Item given when picked up.</summary>
    public string ItemId { get; set; } = "";

    /// <summary>What it looks like.</summary>
    public FeatureKind Kind { get; set; }

    /// <summary>Seeded variation for the drawing.</summary>
    public int Variation { get; set; }

    /// <summary>The test map (2026-11-28): an item id whose bag icon is drawn on the ground instead of the feature's picture; empty for the world's own pickups.</summary>
    public string IconItem { get; set; } = "";

    private float _time;

    private static readonly Color Outline = new("#16140f"), FlintLight = new("#b9b6a8"), FlintMid = new("#8c8a80"), FlintDark = new("#5d5b51"),
        Wood = new("#7a5a3a"), WoodDark = new("#4e3824"), Leaf = new("#4c7c4a"), LeafHi = new("#65a05a"), Vein = new("#b0403a"),
        RootSkin = new("#a08350"), RootDark = new("#6e5530"), Glint = new("#eef3f2");

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        _time += (float)delta;
        if (Kind is FeatureKind.Herb or FeatureKind.Flint or FeatureKind.CoinPouch or FeatureKind.OldShovel) QueueRedraw(); // herb sways, flint and coins glint
    }

    private void R(float x, float y, float w, float h, Color c) => DrawRect(new Rect2(Mathf.Round(x), Mathf.Round(y), w, h), c);

    private void O(float x, float y, float w, float h) => R(x - 1, y - 1, w + 2, h + 2, Outline);

    /// <inheritdoc />
    public override void _Draw()
    {
        if (IconItem.Length > 0) // the test map's showcase: the bag's icon on a small shadow
        {
            DrawRect(new Rect2(-9, -3, 18, 4), new Color(0.04f, 0.03f, 0.02f, 0.35f));
            Game.ItemIcons.Draw(this, IconItem, new Vector2(0, -9), 1);
            return;
        }
        R(-6,-1,13,2,new Color(.08f,.13f,.09f,.32f));
        R(-4,1,7,1,new Color(.13f,.2f,.12f,.24f));
        switch (Kind)
        {
            case FeatureKind.Flint:
                R(-6,-3,12,3,FlintDark); R(-3,-6,7,4,FlintDark);
                R(-5, -4, 10, 4, FlintMid); R(-2, -6, 5, 2, FlintLight); R(-4, -2, 4, 1, FlintDark); R(2, -3, 3, 1, FlintLight);
                if (Mathf.PosMod(_time + Variation * 0.37f, 2.4f) < 0.15f) R(0, -6, 1, 1, Glint);
                break;
            case FeatureKind.CoinPouch: // a small tied leather pouch with a coin peeking out
                O(-5, -7, 10, 7); O(-2, -9, 4, 2);
                R(-5, -7, 10, 7, new Color("#8f6f4a")); R(-4, -7, 8, 1, new Color("#a8845a")); R(-2, -9, 4, 2, new Color("#a8845a")); R(-3, -6, 6, 1, new Color("#5a3a24"));
                R(3, -3, 3, 2, new Color("#f0d27a")); R(3, -3, 3, 1, new Color("#fff2c0"));
                if (Mathf.PosMod(_time + Variation * 0.29f, 2.0f) < 0.15f) R(4, -4, 1, 1, Glint);
                break;
            case FeatureKind.Bundle: // T18: a traveller's linen bundle tied with a cord, a sabre's dark grip and iron guard sticking out
                O(-7, -7, 13, 7); O(5, -11, 2, 6); O(3, -6, 6, 2);
                R(-7, -7, 13, 7, new Color("#b3ad97")); R(-7, -2, 13, 2, new Color("#8a846f")); R(-5, -7, 9, 1, new Color("#d6d2bf"));
                R(-2, -7, 2, 7, new Color("#4f7a64")); R(-3, -8, 4, 1, new Color("#4f7a64"));
                R(5, -11, 2, 6, new Color("#3b2a1f")); R(3, -6, 6, 2, new Color("#4a4640"));
                break;
            case FeatureKind.OldShovel: // T10: the Pá Velha lying in the mud: a cracked handle and the green-stained bronze blade, half sunk (src/Elements/Tools/PaArt.cs has its colours)
                O(-10, -4, 13, 2); O(3, -6, 7, 5);
                R(-10, -4, 13, 2, Wood); R(-10, -3, 13, 1, WoodDark); R(-11, -5, 1, 4, WoodDark); R(-5, -4, 1, 1, Outline);
                R(3, -6, 7, 5, Elements.PaArt.Bronze); R(3, -6, 7, 1, Elements.PaArt.Edge); R(5, -4, 1, 1, Elements.PaArt.Verdigris); R(8, -3, 1, 1, Elements.PaArt.Verdigris);
                R(2, -2, 9, 2, new Color("#4a3d2c")); // the mud over the blade's lower edge
                if (Mathf.PosMod(_time + Variation * 0.23f, 2.6f) < 0.15f) R(9, -6, 1, 1, Glint);
                break;
            case FeatureKind.Branch:
                for (int j=0; j<6; j++)
                {
                    int y = -2 - j/2;
                    R(-9+3*j,y,4,2,WoodDark);
                    R(-9+3*j,y,3,1,Wood);
                }
                R(2,-6,2,3,WoodDark); R(3,-7,3,1,Wood);
                R(-6,-4,2,2,Wood); R(-8,-5,3,1,LeafHi);
                break;
            case FeatureKind.Herb:
            {
                int sway = Mathf.RoundToInt(Wind.At(GlobalPosition) * Wind.Dir.X);
                for (int i = -2; i <= 2; i++)
                {
                    int h = 10 - Mathf.Abs(i) * 2 + ((Variation+i)&1);
                    for(int j=0; j<h; j++)
                    {
                        float u = j/(float)h;
                        float x = Mathf.Round(i*(1+2*u*u)+sway*u);
                        R(x-1,-j-1,j==h-1?1:3,1,i<0?Leaf:LeafHi);
                        if(j>1 && j<h-1) R(x,-j-1,1,1,Vein);
                    }
                }
                break;
            }
            case FeatureKind.Root:
                // a pale forked root half out of the turned earth, with a small sprout on top
                O(-4, -4, 8, 4); O(-7, -1, 3, 1); O(4, -1, 4, 1); O(-1, -8, 2, 4);
                R(-4, -4, 8, 4, RootSkin); R(-4, -1, 8, 1, RootDark); R(-7, -1, 3, 1, RootSkin); R(4, -1, 4, 1, RootSkin);
                R(-1, -8, 2, 4, Leaf); R(1, -8, 2, 1, LeafHi); R(-2, -3, 1, 1, RootDark);
                break;
        }
    }
}
