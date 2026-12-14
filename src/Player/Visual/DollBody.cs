using System;

namespace SpiritOfMurin.Characters.Visual;

/// <summary>What the body picture depends on: the view, the mirror, the walk frame, the lean, the bob, the ribbon's phase and the look.</summary>
/// <param name="Asleep">Eyes closed (one pixel line instead of two).</param>
/// <param name="Frame">−1 standing, 0..3 the four steps of the walk, 4 the dash stance.</param>
/// <param name="Quarter">The three-quarter turn: <c>View</c> is still Front or Back (so the clothes' layers draw as they always did), but the body is turned toward the side the picture faces (right, or left when <c>Mirror</c>): head, shoulders and steps.</param>
public readonly record struct DollSpec(DollView View, bool Mirror, int Frame, int Lean, int Bob, int Tail, DollLook Look, bool Asleep = false, bool Quarter = false);

/// <summary>
/// The paper doll's body in code, layer by layer, bottom to top: legs and boots, the tunic, the vest (with its own rim
/// over the tunic), the apron, the sash, the neck and head, the hair, the headband, the hat, the ribbon and the marks of
/// the cultivation realm. Arms and the weapon in the hand are live (<see cref="DollArms"/>), not here. Pure code
/// (no Godot types): the same code paints the figure in the game and on the offline board.
/// </summary>
public static class DollBody
{
    /// <summary>Size of the buffer and where the figure's (0, 0) sits.</summary>
    public const int W = 64, H = 72, Ox = 32, Oy = 56;

    /// <summary>The outline colour of every figure (the art's 1 px dark line).</summary>
    public static readonly uint Ink = Tone.Rgb(0x17130E);

    private static readonly PixelBuffer Scratch = new(W, H, Ox, Oy);

    /// <summary>A new buffer of the right size.</summary>
    public static PixelBuffer NewBuffer() => new(W, H, Ox, Oy);

    // ---- the head matrices (14 wide, facing the camera / the back / facing right). Letters: h hair, v hair light, a hair shine,
    // s skin shade, p skin, l skin light, e eye, m mouth
    private static readonly string[] HeadFront =
    {
        "...hhvvvvhh...",
        "..hvvaavvvvh..",
        ".hvvvvvvvvvvh.",
        ".hvhhhhhhhhvh.",
        ".hhhpllllphhh.",
        ".hhpllllllphh.",
        ".hhpllllllphh.",
        ".hhpellllephh.",
        ".hhpepllpephh.",
        ".hhspllllpshh.",
        "..hsppmmppsh..",
        "....spppps....",
        ".....ssss.....",
    };

    private static readonly string[] HeadBack =
    {
        "...hhvvvvhh...",
        "..hvvaavvvvh..",
        ".hvvvvvvvvvvh.",
        ".hvvvvvvvvvvh.",
        ".hvvvvhhvvvvh.",
        ".hvvvvvhvvvvh.",
        ".hvvvvvvhvvvh.",
        ".hvvvvvvvvvvh.",
        ".hhvvvvvvvvhh.",
        ".hhhvvvvvvhhh.",
        "..hhhvvvvhhh..",
        "...hhhhhhhh...",
        ".....hhhh.....",
    };

    private static readonly string[] HeadSide =
    {
        "....hhvvvhh...",
        "...hvvaaavvhh.",
        "..hvvvvvvvvvhh",
        "..hvvvhhhhhhhp",
        "..hvvvvhhhpllp",
        "..hvvvhhhhllpp",
        "..hvhvvhhhlllp",
        "..hhvvvvhhplep",
        "..hhvhvvhhplpp",
        "...hhvvhhsplp.",
        "....hhhhsppmp.",
        ".....hhhsppps.",
        ".......sssss..",
    };

    // three-quarter heads, facing right (the picture is mirrored for the left): the face is pushed to the right edge, the hair mass stays behind
    private static readonly string[] HeadQuarterFront =
    {
        "...hhvvvvhh...",
        "..hvvaavvvvh..",
        ".hvvvvvvvvvvhh",
        ".hvvhhhhhhhhvh",
        ".hhhhpllllllph",
        ".hhhpllllllllp",
        ".hhhpllllllllp",
        ".hhhpellllelpp",
        ".hhhpepllpeppp",
        ".hhhspllllpspp",
        "..hhspppmmpps.",
        ".....spppps...",
        "......ssss....",
    };

    // ... and the back of the head turned to the right: the cheek and the ear show on the right edge
    private static readonly string[] HeadQuarterBack =
    {
        "...hhvvvvhh...",
        "..hvvaavvvvh..",
        ".hvvvvvvvvvvh.",
        ".hvvvvvvvvvvhh",
        ".hvvvvvhhvvvhp",
        ".hvvvvvvhvvvhp",
        ".hvvvvvvvhvvpp",
        ".hvvvvvvvvvvpp",
        ".hhvvvvvvvvhps",
        ".hhhvvvvvvhhs.",
        "..hhhvvvvhhh..",
        "...hhhhhhhh...",
        "......hhhh....",
    };

    private static uint Pal(char ch, in Tone skin, in Tone hair, uint ink) => ch switch
    {
        'h' => hair.Base, 'v' => Tone.Mix(hair.Base, 0xFFFFFFFFu, 0.16f), 'a' => Tone.Mix(hair.Base, 0xFFFFFFFFu, 0.32f),
        's' => skin.Shade, 'p' => skin.Base, 'l' => skin.Light, 'e' => ink, 'm' => Tone.Mix(skin.Shade, 0xFF5A2A28u, 0.4f),
        _ => 0,
    };

    // ------------------------------------------------------------------------------------------------------------
    /// <summary>Paints the body for <paramref name="s"/> into <paramref name="b"/> (cleared first), outline included.</summary>
    public static void Render(PixelBuffer b, in DollSpec s)
    {
        b.Clear();
        var look = s.Look;
        var skin = Tone.Of(look.Skin);
        var hair = Tone.Of(look.Hair);
        int dy = -s.Bob;
        bool front = s.View == DollView.Front, back = s.View == DollView.Back, side = s.View == DollView.Side;
        if (s.Quarter && !side) { RenderQuarter(b, s, look, skin, hair, dy); return; }

        if (look.Modelo == 1) Legs01(b, s); else Legs(b, s, look);
        Torso(b, s, look, dy);
        Head(b, s, look, skin, hair, dy);
        CamadasPoder.MarcasNoCorpo(b, s, DollBodyAnchors.For(s)); // the realm's marks: src/Player/Visual/Camadas (PoderBasico, or the Powers layer)
        if (s.Mirror) b.FlipX();
        b.Outline(Ink);
    }

    // ---- the three-quarter turn (the four diagonals): the same layers as the front or the back, then the torso is narrowed and moved
    // toward the facing side, the head is the turned one, the legs step in depth. The picture faces right; Mirror flips it for the left.
    private static readonly PixelBuffer TorsoBuf = NewBuffer(), HeadBuf = NewBuffer(), MarkBuf = NewBuffer();

    /// <summary>How far the chest is pushed toward the facing side (px), and the two columns of the tunic dropped to narrow it (12 → 10 wide).</summary>
    private const int TurnShift = 1, DropA = -4, DropB = 3;

    private static void RenderQuarter(PixelBuffer b, in DollSpec s, in DollLook look, in Tone skin, in Tone hair, int dy)
    {
        var tb = TorsoBuf; tb.Clear();
        var hb = HeadBuf; hb.Clear();
        var mb = MarkBuf; mb.Clear();
        if (look.Modelo == 1) Legs01(b, s); else LegsQuarter(b, s, look);
        Torso(tb, s, look, dy);
        Head(hb, s, look, skin, hair, dy);
        CamadasPoder.MarcasNoCorpo(mb, s, DollBodyAnchors.For(s)); // the realm's marks, painted as from the front, then turned with the body
        int neck = DollBodyAnchors.For(s).NeckY; // rows up to here belong to the head
        Turn(b, tb, int.MinValue, int.MaxValue, true);
        Turn(b, hb, int.MinValue, int.MaxValue, false);
        Turn(b, mb, neck + 1, int.MaxValue, true);
        Turn(b, mb, int.MinValue, neck, false);
        if (s.Mirror) b.FlipX();
        b.Outline(Ink);
    }

    /// <summary>Paints the rows <paramref name="y0"/>..<paramref name="y1"/> of <paramref name="src"/> over <paramref name="dst"/>; <paramref name="body"/> narrows them (two columns dropped) and moves them toward the facing side.</summary>
    private static void Turn(PixelBuffer dst, PixelBuffer src, int y0, int y1, bool body)
    {
        int ya = Math.Max(y0, -src.Oy), yb = Math.Min(y1, src.H - src.Oy - 1);
        for (int y = ya; y <= yb; y++)
            for (int x = -src.Ox; x < src.W - src.Ox; x++)
            {
                uint c = src.At(x, y);
                if (c == 0) continue;
                int tx = x;
                if (body)
                {
                    if (x == DropA || x == DropB) continue;
                    int right = (x < DropA ? 1 : 0) + (x < DropB ? 1 : 0), left = (x > DropA ? 1 : 0) + (x > DropB ? 1 : 0);
                    tx = x + (right - left) / 2 + TurnShift;
                }
                dst.Set(tx, y, c);
            }
    }

    // Fixed sole, knee between hip and ankle. Only the swinging foot lifts.
    private static void Legs01(PixelBuffer b, in DollSpec s)
    {
        var pants = Tone.Of(s.Look.Trousers);
        var boots = Tone.Of(s.Look.Boots);
        bool side = s.View == DollView.Side;
        int stride = s.Frame switch { 0 => 1, 2 => -1, 4 => 2, _ => 0 };
        for (int sign = 1; sign >= -1; sign -= 2)
        {
            int hip = sign * (side ? 2 : 3);
            int dx = side ? (stride == 2 ? 5 : stride * 4) : s.Quarter ? stride * 2 : stride == 2 ? 2 : 0;
            int foot = hip + sign * dx;
            if (side && stride == -1) foot -= sign * 2;
            int lift = (s.Frame == 1 && sign < 0 || s.Frame == 3 && sign > 0) ? 3 : 0;
            if (!side && !s.Quarter && sign * stride == 1) lift = 2;
            int knee = (hip + foot) / 2 + (lift > 0 ? side ? 2 : sign : 0);
            bool far = side && sign > 0;
            for (int y = -17; y < -4 - lift; y++)
            {
                int x = y < -9 ? hip + (knee - hip) * (y + 17) / 8
                    : knee + (foot - knee) * (y + 9) / (5 - lift);
                b.Rect(x - 2, y, 4, 1, far ? pants.Shade : pants.Base);
                b.Set(x - 2, y, far ? pants.Base : pants.Light);
                b.Set(x + 1, y, pants.Dark);
                if (y == -9) b.Rect(x - 1, y, 2, 1, pants.Shade);
            }
            int toe = foot - 2 + (side || s.Quarter ? 1 : 0);
            b.Rect(foot - 2, -5 - lift, 4, 4, far ? boots.Shade : boots.Base);
            b.Rect(foot - 2, -5 - lift, 4, 1, s.Look.Edge != 0 ? s.Look.Edge : boots.Light);
            b.Rect(toe, -2 - lift, 5, 2, boots.Dark);
            b.Rect(toe, -2 - lift, 3, 1, far ? boots.Base : boots.Light);
        }
    }

    private static void LegsQuarter(PixelBuffer b, in DollSpec s, in DollLook look)
    {
        var pants = Tone.Of(look.Trousers);
        var boots = Tone.Of(look.Boots);
        var foot = Tone.Of(look.Skin);
        int f = s.Frame, ax = -4, bx = 1, liftA = 0, liftB = 0;
        switch (f)
        {
            case 0: ax -= 2; bx += 2; break;           // the near leg strides forward, the far one stays back
            case 1: liftB = 2; break;                   // passing
            case 2: ax += 2; bx -= 2; break;           // the legs cross in depth
            case 3: liftA = 2; break;
            case 4: ax -= 2; bx += 2; break;           // the dash's wide stance
        }
        // which leg is in front: the one that strides toward the facing side is the near one from the front and the far one from behind (frames 0 and 4: the right one, frame 2: the left one)
        bool aTop = s.View == DollView.Front ? f == 2 : f != 2;
        if (aTop)
        {
            Leg(b, bx, liftB, false, pants, boots, foot, look.Barefoot, look.Edge);
            Leg(b, ax, liftA, true, pants, boots, foot, look.Barefoot, look.Edge);
        }
        else
        {
            Leg(b, ax, liftA, true, pants, boots, foot, look.Barefoot, look.Edge);
            Leg(b, bx, liftB, false, pants, boots, foot, look.Barefoot, look.Edge);
        }
    }

    // ---- blocks
    private static void Blk(PixelBuffer d, int x, int y, int w, int h, in Tone t)
    {
        d.Rect(x, y, w, h, t.Base);
        if (w >= 3) d.Rect(x + w - 1, y, 1, h, t.Shade);
        if (w >= 6) d.Rect(x, y, 1, h, t.Light);
        if (h >= 4) d.Rect(x, y, w, 1, t.Light);
        if (h >= 3) d.Rect(x, y + h - 1, w, 1, t.Shade);
        if (h >= 3 && w >= 3) d.Set(x + w - 1, y + h - 1, t.Dark);
    }

    // ------------------------------------------------------------------------------------------------------------
    private static void Legs(PixelBuffer b, in DollSpec s, in DollLook look)
    {
        var pants = Tone.Of(look.Trousers);
        var boots = Tone.Of(look.Boots);
        var foot = Tone.Of(look.Skin);
        int f = s.Frame;
        if (s.View != DollView.Side)
        {
            int liftL = f == 0 ? 2 : 0, liftR = f == 2 ? 2 : 0, spread = f == 4 ? 2 : 0;
            Leg(b, -5 - spread, liftL, true, pants, boots, foot, look.Barefoot, look.Edge);
            Leg(b, 1 + spread, liftR, false, pants, boots, foot, look.Barefoot, look.Edge);
            return;
        }
        int frontDx, backDx, frontLift = 0, backLift = 0;
        switch (f)
        {
            case 0: frontDx = 3; backDx = -3; break;
            case 1: frontDx = 0; backDx = 0; frontLift = 2; break;
            case 2: frontDx = -3; backDx = 3; break;
            case 3: frontDx = 0; backDx = 0; backLift = 2; break;
            case 4: frontDx = 4; backDx = -4; break;
            default: frontDx = 1; backDx = -1; break;
        }
        var backPants = Tone.Of(Tone.Mix(look.Trousers, 0xFF0D0A10u, 0.25f));
        var backBoots = Tone.Of(Tone.Mix(look.Boots, 0xFF0D0A10u, 0.25f));
        uint backEdge = look.Edge == 0 ? 0 : Tone.Mix(look.Edge, 0xFF0D0A10u, 0.25f);
        SideLeg(b, -2, backDx, backLift, backPants, backBoots, foot, look.Barefoot, backEdge);
        SideLeg(b, -1, frontDx, frontLift, pants, boots, foot, look.Barefoot, look.Edge);
    }

    // edge: the colour of the boot's cuff (the look's Edge; 0 = the boot's own light tone)
    private static void Leg(PixelBuffer b, int x, int lift, bool left, in Tone pants, in Tone boots, in Tone foot, bool bare, uint edge = 0)
    {
        int bootTop = -3 - lift;
        Blk(b, x, -11, 4, bootTop + 11, pants);
        b.Rect(x, -8 - lift / 2, 3, 1, pants.Shade); // the knee's crease
        if (bare) { b.Rect(x, bootTop, 4, 3, foot.Base); b.Rect(x, bootTop + 2, 4, 1, foot.Shade); return; }
        int bx = left ? x - 1 : x;
        b.Rect(bx, bootTop, 5, 3, boots.Base);
        b.Rect(bx, bootTop, 5, 1, edge != 0 ? edge : boots.Light);   // the cloth cuff (the hero's: bronze)
        b.Rect(bx + 4, bootTop + 1, 1, 2, boots.Shade);
        b.Rect(bx, bootTop + 2, 5, 1, boots.Dark); // the sole
    }

    private static void SideLeg(PixelBuffer b, int hip, int dx, int lift, in Tone pants, in Tone boots, in Tone foot, bool bare, uint edge = 0)
    {
        int bootTop = -3 - lift;
        int upperX = hip + dx / 2, lowerX = hip + dx;
        Blk(b, upperX, -11, 4, 4, pants);
        if (bootTop - (-7) > 0) Blk(b, lowerX, -7, 4, bootTop + 7, pants);
        if (bare) { b.Rect(lowerX, bootTop, 5, 3, foot.Base); b.Rect(lowerX, bootTop + 2, 5, 1, foot.Shade); return; }
        b.Rect(lowerX, bootTop, 5, 3, boots.Base);
        b.Rect(lowerX, bootTop, 4, 1, edge != 0 ? edge : boots.Light);
        b.Rect(lowerX + 4, bootTop + 1, 1, 2, boots.Shade);
        b.Rect(lowerX, bootTop + 2, 5, 1, boots.Dark);
    }

    // ------------------------------------------------------------------------------------------------------------
    private static uint RealmTrim(in DollLook look) => look.Trim; // the realm's colours come through CamadasPoder.AjustarLook

    private static void Torso(PixelBuffer b, in DollSpec s, in DollLook look, int dy)
    {
        var shirt = Tone.Of(look.Shirt);
        bool side = s.View == DollView.Side, back = s.View == DollView.Back;
        var anchors = DollBodyAnchors.For(s);
        int top = anchors.ShoulderY, bottom = anchors.HemY;
        bool coat = look.BodyLayer is Roupas.Heroi01Camada;
        int x0 = side ? -4 : -6, w = side ? 8 : 12;
        // tunic
        if (!coat) Blk(b, x0, top, w, bottom - top + 1, shirt);
        if (!side) { b.Set(x0, top, 0); b.Set(x0 + w - 1, top, 0); }
        // collar and neck: the V of the neck in front
        var skin = Tone.Of(look.Skin);
        int nx = -2;
        if (look.Modelo == 1) b.Rect(nx, top - 3, 4, 1, skin.Shade);
        b.Rect(nx, top - 2, 4, 2, skin.Base);
        b.Rect(nx, top - 2, 1, 2, skin.Shade);
        b.Rect(nx, top - 1, 4, 1, skin.Shade);
        if (s.View == DollView.Front) { b.Rect(-1, top, 2, 2, skin.Base); b.Set(-1, top + 1, skin.Shade); b.Set(0, top + 1, skin.Shade); }
        if (back) b.Rect(nx - 1, top, 6, 1, shirt.Dark);

        // the vest over it, in its own layer so its rim shows over the tunic
        if (look.BodyLayer is { } bl)
        {
            // an item's own drawing (src/Player/Visual/Roupas, by id): the registry takes the place of the generic vest
            var layer = Scratch; layer.Clear();
            bl.Pintar(layer, s, DollBodyAnchors.For(s), look.BodyPal);
            b.Compose(layer, bl.Borda(look.BodyPal));
        }
        else if (look.VestStyle != VestStyle.None && look.Vest != 0)
        {
            var layer = Scratch; layer.Clear();
            Vest(layer, s, look, dy);
            b.Compose(layer, Tone.Of(look.Vest).Dark);
        }
        if (look.Apron != 0) Apron(b, s, look, dy);
        if (look.Sash != 0) Sash(b, s, look, dy);
    }

    private static void Vest(PixelBuffer l, in DollSpec s, in DollLook look, int dy)
    {
        var v = Tone.Of(look.Vest);
        uint trim = RealmTrim(look);
        var a = DollBodyAnchors.For(s);
        int top = a.ShoulderY, bot = a.WaistY;
        bool side = s.View == DollView.Side, back = s.View == DollView.Back;
        int h = bot - top + 1;
        if (side)
        {
            Blk(l, -4, top, 8, h, v);
            l.Rect(3, top + 1, 1, h - 1, trim);
            l.Rect(-4, bot, 8, 1, v.Shade);
        }
        else if (back)
        {
            Blk(l, -6, top, 12, h, v);
            l.Rect(-6, top, 1, 1, 0); l.Rect(5, top, 1, 1, 0);
            l.Rect(0, top + 2, 1, h - 3, v.Shade);
        }
        else
        {
            Blk(l, -6, top, 4, h, v);
            Blk(l, 2, top, 4, h, v);
            l.Set(-6, top, 0); l.Set(5, top, 0);
            l.Rect(-3, top + 1, 1, h - 1, trim); // the opening's trim
            l.Rect(2, top + 1, 1, h - 1, trim);
        }
        switch (look.VestStyle)
        {
            case VestStyle.Fur:
                {
                    var fur = Tone.Of(look.Accent);
                    int fx = side ? -5 : -6, fw = side ? 9 : 12;
                    l.Rect(fx, top - 1, fw, 2, fur.Base);
                    l.Rect(fx, top, fw, 1, fur.Shade);
                    for (int i = 0; i < fw; i += 2) l.Set(fx + i, top - 2, fur.Light);
                    for (int i = 1; i < fw; i += 2) l.Set(fx + i, top - 1, fur.Light);
                    if (!back && !side) { l.Rect(-1, top + 3, 2, 1, trim); l.Set(-2, top + 4, trim); l.Set(1, top + 4, trim); l.Rect(-1, top + 5, 2, 1, trim); }
                    break;
                }
            case VestStyle.Plates:
                {
                    var acc = Tone.Of(look.Accent);
                    uint seam = v.Dark;
                    int px = side ? -4 : -6, pw = side ? 8 : 12;
                    for (int ry = top + 3; ry < bot; ry += 3) l.Rect(px, ry, pw, 1, seam);
                    if (!side) l.Rect(back ? 0 : -1, top + 1, 1, h - 1, seam);
                    for (int ry = top + 1; ry < bot; ry += 3) { l.Set(px + 1, ry, trim); l.Set(px + pw - 2, ry, trim); }
                    // the shoulder pads with their bristles
                    if (!side)
                    {
                        Blk(l, -8, top, 3, 3, v); Blk(l, 5, top, 3, 3, v);
                        l.Set(-8, top - 1, acc.Base); l.Set(-6, top - 1, acc.Light); l.Set(5, top - 1, acc.Light); l.Set(7, top - 1, acc.Base);
                    }
                    else
                    {
                        Blk(l, -2, top - 0, 4, 3, v); l.Set(-1, top - 1, acc.Base); l.Set(1, top - 1, acc.Light);
                    }
                    break;
                }
            default:
                if (DollLooks.Gleams(look.BodyPal.Rarity) && !back) l.Set(side ? 2 : -5, top + 2, Tone.Rgb(0xFFF8D8)); // the lendário and celestial gleam: 1 px, in the picture
                break;
        }
    }

    private static void Apron(PixelBuffer b, in DollSpec s, in DollLook look, int dy)
    {
        var a = Tone.Of(look.Apron);
        bool side = s.View == DollView.Side, back = s.View == DollView.Back;
        if (back)
        {
            b.Rect(-5, -25 + dy, 1, 3, a.Shade); b.Rect(4, -25 + dy, 1, 3, a.Shade); // the straps' back
            return;
        }
        int x = side ? 1 : -4, w = side ? 4 : 8;
        Blk(b, x, -22 + dy, w, 14 - dy, a);
        if (!side) { b.Rect(-4, -26 + dy, 1, 5, a.Base); b.Rect(3, -26 + dy, 1, 5, a.Base); } // the straps over the shoulders
    }

    private static void Sash(PixelBuffer b, in DollSpec s, in DollLook look, int dy)
    {
        var t = Tone.Of(look.Sash);
        uint trim = RealmTrim(look);
        bool side = s.View == DollView.Side, back = s.View == DollView.Back;
        int y = DollBodyAnchors.For(s).WaistY;
        if (look.BodyLayer is Roupas.Heroi01Camada)
        {
            int half = side ? 3 : 4;
            b.Rect(-half, y, half * 2, 3, t.Base);
            b.Rect(-half, y, half * 2, 1, t.Light);
            if (!back)
            {
                int buckleX = side ? 1 : -1;
                b.Rect(buckleX, y, 3, 3, trim);
                b.Set(buckleX + 1, y + 1, t.Dark);
            }
            return;
        }
        int x0 = side ? -4 : -6, w = side ? 8 : 12;
        Blk(b, x0, y, w, 3, t);
        b.Rect(x0, y + 1, w, 1, t.Base);
        bool buckle = look.VestStyle is VestStyle.Fur or VestStyle.Plates;
        if (side)
        {
            if (!buckle) { b.Rect(-6, y, 2, 3, t.Base); b.Rect(-7 - (s.Frame == 0 || s.Frame == 2 ? 1 : 0), y + 2, 2, 5, t.Shade); b.Rect(-6, y + 2, 1, 4, t.Base); }
            else b.Rect(2, y, 2, 3, trim);
            return;
        }
        if (buckle) { b.Rect(-1, y, 2, 3, trim); b.Set(-1, y + 1, Tone.Of(trim).Dark); return; }
        int kx = back ? -1 : 1;
        b.Rect(kx, y - 1, 3, 4, t.Light); b.Rect(kx + 1, y, 1, 2, t.Shade); // the knot
        b.Rect(kx, y + 3, 2, 4, t.Base); b.Rect(kx + 2, y + 3, 2, 3, t.Shade); // the two tails
        b.Rect(kx, y + 6, 2, 1, t.Shade);
    }

    // ------------------------------------------------------------------------------------------------------------
    private static readonly string[] BRearQuarter =
    {
        "..dhhhhd..",
        ".dhvvhhhd.",
        "dhvhhdhhhd",
        "dhhdddhhhd",
        "ddhdhhdhdp",
        "kdhdhdhddl",
        "kddhdhddps",
        ".kdhddkdps",
        "..kddkkss.",
        "...ksssk..",
    };
    private static readonly string[] BBack =
    {
        "..dhhhhd..",
        ".dhvvhhhd.",
        "dhvhhhhhhd",
        "dhhhdhhdhd",
        "ddhdhhddhd",
        "kdhdhdhddk",
        "kddhdhdddk",
        ".kdhddkdk.",
        "..kddddk..",
        "...kssk...",
    };
    private static readonly string[] BSide =
    {
        "..dhhhhd..",
        ".dhvvhhhd.",
        "dhvhhhhdhd",
        "dhhhddhlld",
        "ddhhdplllp",
        "kddhpdkkk.",
        "kdhspppklp",
        ".kddspllll",
        "..kdssplp.",
        "..kdssppp.",
        "..d.ss....",
    };
    private static readonly string[] BQuarter =
    {
        "..dhhhhd..",
        ".dhvvhhhd.",
        "dhvhhhdhhd",
        "dhhhdhpllp",
        "ddhdplllil",
        "kdhpkklplk",
        "kdhsplklpk",
        ".kdsplllip",
        ".kd.sspsp.",
        ".d..sspp..",
        "....ss....",
    };
    private static readonly string[] BFront =
    {
        "..dhhhhd..",
        ".dhvvhhhd.",
        "dhvhhdhhhd",
        "dhhdplldhd",
        "dhdpllllld",
        "dpkkplpkkd",
        "dsilkplkps",
        "dsplllilps",
        "d.splspl.d",
        "d..sppp..d",
        "...ssss...",
    };
    private static void Head(PixelBuffer b, in DollSpec s, in DollLook look, in Tone skin, in Tone hair, int dy)
    {
        string[] rows = s.Quarter && s.View != DollView.Side
            ? (s.View == DollView.Front ? HeadQuarterFront : HeadQuarterBack)
            : s.View switch { DollView.Front => HeadFront, DollView.Back => HeadBack, _ => HeadSide };
        bool hero = look.Modelo == 1;
        if (hero) rows = s.View switch
        {
            DollView.Side => BSide,
            DollView.Back => s.Quarter ? BRearQuarter : BBack,
            _ => s.Quarter ? BQuarter : BFront
        };
        var a = DollBodyAnchors.For(s);
        int left = a.HeadLeft, top = a.HeadTop;
        for (int y = 0; y < rows.Length; y++)
            for (int x = 0; x < rows[y].Length; x++)
            {
                uint c = s.Asleep && y == 7 && rows[y][x] == 'e' ? skin.Base : Pal(rows[y][x], skin, hair, Ink);
                if (hero) c = rows[y][x] switch
                {
                    'd' => hair.Shade, 'k' => s.Asleep && y == 6 ? skin.Base : Ink,
                    'i' => skin.Light, _ => c
                };
                if (c != 0) b.Set(left + x, top + y, c);
            }
        // a short cut has no crown shine
        bool hat = look.HatStyle != HatStyle.None || look.HatLayer is { EscondeCoque: true };
        if (!hat) HairExtras(b, s, look, hair, left, top);
        if (hero && s.View == DollView.Front)
        {
            b.Rect(s.Quarter ? 1 : -1, top + 8, 2, 1, Tone.Rgb(0x9F5041));
            b.Rect(-5, top + 5, 1, 5, hair.Shade);
            b.Set(-5 - (hat ? 0 : s.Tail - 1), top + 10, hair.Dark);
        }
        if (look.Headband != 0) Headband(b, s, look, left, top);
        if (look.HatLayer is { } hl)
        {
            var layer = Scratch; layer.Clear();
            hl.Pintar(layer, s, DollBodyAnchors.For(s), look.HatPal);
            b.Compose(layer, hl.Borda(look.HatPal));
        }
        else if (look.HatStyle != HatStyle.None) Hat(b, s, look, top);
    }

    private static void HairExtras(PixelBuffer b, in DollSpec s, in DollLook look, in Tone hair, int left, int top)
    {
        bool side = s.View == DollView.Side, back = s.View == DollView.Back, quarter = s.Quarter && !side;
        switch (look.HairStyle)
        {
            case HairStyle.Knot:
                {
                    int cx = side ? -4 : quarter ? -3 : -2; // the knot sits on the crown (toward the back in profile, a little behind in three-quarters)
                    if (look.CaudaLonga) { Cauda(b, s, look, hair, cx, top, side || quarter ? -1 : 1, s.View == DollView.Front && !quarter && !side); break; }
                    b.Rect(cx + 1, top - 4, 2, 1, hair.Base);
                    b.Rect(cx, top - 3, 4, 3, hair.Base);
                    b.Rect(cx, top - 3, 1, 3, Tone.Mix(hair.Base, 0xFFFFFFFFu, 0.16f));
                    b.Set(cx + 1, top - 3, Tone.Mix(hair.Base, 0xFFFFFFFFu, 0.32f));
                    b.Rect(cx + 3, top - 2, 1, 2, hair.Shade);
                    // the ribbon around its base (a cream hair tie over it), and its streamer
                    uint rb = look.Ribbon;
                    var r = Tone.Of(rb);
                    b.Rect(cx - 1, top - 1, 6, 1, r.Base);
                    b.Rect(cx, top - 1, 2, 1, r.Light);
                    b.Rect(cx + 4, top - 1, 1, 1, r.Shade);
                    if (look.Edge != 0 || look.Modelo != 0) b.Rect(cx + 1, top - 3, 2, 1, Tone.Rgb(0xEADFC4)); // the swordsman's cream tie (the models of the board)
                    if (look.Modelo == 1)
                    {
                        // B: fixed root, the fold travels toward the free end one phase later.
                        int phase = Math.Clamp(s.Tail, 0, 2) - 1;
                        for (int i = 0; i <= 14; i++)
                        {
                            int y = top - 1 - Math.Min(i, 7) * (2 + phase) / 7
                                + Math.Max(0, i - 7) * (6 - phase) / 7;
                            int x = cx - i;
                            b.Rect(x, y, 1, 2, i > 11 ? r.Shade : r.Base);
                            if (i is > 3 and < 12) b.Set(x, y, r.Light);
                        }
                        break;
                    }
                    int dir = side || quarter ? -1 : 1; // the streamer trails behind: to the back of the head in profile and in three-quarters, to the right from the front and the back
                    Streamer(b, cx + (dir < 0 ? -2 : 5), top - 1, dir, Math.Clamp(s.Tail, 0, 2), r);
                    break;
                }
            case HairStyle.Bun:
                {
                    int cx = side ? -4 : quarter ? -3 : -2;
                    b.Rect(cx, top - 3, 4, 3, hair.Base);
                    b.Rect(cx + 1, top - 4, 2, 1, hair.Base);
                    b.Rect(cx, top - 3, 1, 2, Tone.Mix(hair.Base, 0xFFFFFFFFu, 0.2f));
                    if (look.Ribbon != 0) b.Rect(cx - 1, top - 1, 6, 1, look.Ribbon);
                    break;
                }
            case HairStyle.Tail:
                {
                    if (back && quarter) { b.Rect(-3, top + 11, 3, 5, hair.Base); b.Rect(-1, top + 11, 1, 5, hair.Shade); }
                    else if (quarter) { b.Rect(-6, top + 9, 2, 5, hair.Base); b.Rect(-6, top + 9, 1, 5, Tone.Mix(hair.Base, 0xFFFFFFFFu, 0.16f)); b.Rect(-5, top + 9, 1, 5, hair.Shade); }
                    else if (back) { b.Rect(-1, top + 11, 3, 5, hair.Base); b.Rect(1, top + 11, 1, 5, hair.Shade); }
                    else if (side) { b.Rect(-3, top + 6, 3, 8, hair.Base); b.Rect(-3, top + 6, 1, 8, Tone.Mix(hair.Base, 0xFFFFFFFFu, 0.16f)); b.Rect(-1, top + 6, 1, 8, hair.Shade); }
                    else { b.Rect(5, top + 10, 2, 4, hair.Base); b.Rect(6, top + 10, 1, 4, hair.Shade); }
                    break;
                }
        }
    }

    // the long ponytail's reach and fall by phase (model 06): it hangs, sways, streams out
    private static readonly int[] TailReach = { 2, 5, 8 }, TailDrop = { 17, 15, 12 };

    /// <summary>
    /// Model 06's high ponytail: a tall knot tied with the look's ribbon colour (silver), and a long tail of hair, three pixels wide and tapering, that hangs, sways or streams
    /// by the step's phase (<see cref="DollSpec.Tail"/>, in the cache key) toward <paramref name="dir"/>. From the front (<paramref name="frente"/>) it leaves the knot sideways at once and falls
    /// outside the right edge of the head, so it never covers the face (eyes); in profile, three-quarters and from the back it is as before.
    /// </summary>
    private static void Cauda(PixelBuffer b, in DollSpec s, in DollLook look, in Tone hair, int cx, int top, int dir, bool frente = false)
    {
        var r = Tone.Of(look.Ribbon);
        int phase = Math.Clamp(s.Tail, 0, 2);
        b.Rect(cx + 1, top - 6, 2, 1, hair.Base);
        b.Rect(cx, top - 5, 4, 3, hair.Base);
        b.Rect(cx, top - 5, 1, 3, Tone.Mix(hair.Base, 0xFFFFFFFFu, 0.16f));
        b.Set(cx + 1, top - 5, Tone.Mix(hair.Base, 0xFFFFFFFFu, 0.32f));
        b.Rect(cx + 3, top - 4, 1, 2, hair.Shade);
        b.Rect(cx - 1, top - 2, 6, 1, r.Base);   // the tie
        b.Rect(cx, top - 2, 2, 1, r.Light);
        b.Rect(cx + 4, top - 2, 1, 1, r.Shade);
        const int L = 17;
        int ax = dir > 0 ? cx + 3 : cx, ay = top - 1;
        for (int i = 0; i < L; i++)
        {
            float t = i / (float)(L - 1);
            int dx = (int)MathF.Round(TailReach[phase] * (1f - (1f - t) * (1f - t)));
            int dy = (int)MathF.Round(TailDrop[phase] * t) - (phase == 2 ? (int)MathF.Round(MathF.Sin(t * MathF.PI) * 1.5f) : 0);
            int w = i < 11 ? 3 : i < 15 ? 2 : 1;
            if (frente) dx = Math.Max(dx, Math.Min(i * 2, 8)); // front: out past the head's right edge (x = 6) before it falls, so the face stays clear
            int x = ax + dir * dx, px = dir > 0 ? x : x - (w - 1), y = ay + dy;
            b.Rect(px, y, w, 2, hair.Base);
            b.Rect(px, y, 1, 2, dir > 0 ? Tone.Mix(hair.Base, 0xFFFFFFFFu, 0.16f) : hair.Shade);
            b.Rect(px + w - 1, y, 1, 2, dir > 0 ? hair.Shade : Tone.Mix(hair.Base, 0xFFFFFFFFu, 0.16f));
        }
    }

    // the ribbon's streamer by phase (0 hangs, 1 sways, 2 streams out): how far it reaches outward and how far it falls over its ten steps
    private static readonly int[] StreamReach = { 3, 6, 9 }, StreamDrop = { 9, 7, 5 };

    /// <summary>
    /// The topknot ribbon's streamer from (<paramref name="ax"/>, <paramref name="ay"/>) toward <paramref name="dir"/> (+1 right, −1 left): a 2 px strip of ten steps that swings out
    /// fast and then settles, a shade darker toward its end. The phase is part of the body's cache key (<see cref="DollSpec.Tail"/>); the player picks it from the step.
    /// </summary>
    private static void Streamer(PixelBuffer b, int ax, int ay, int dir, int phase, in Tone r)
    {
        const int L = 10;
        for (int i = 0; i < L; i++)
        {
            float t = i / (float)(L - 1);
            int dx = (int)MathF.Round(StreamReach[phase] * (1f - (1f - t) * (1f - t)));
            int dy = (int)MathF.Round(StreamDrop[phase] * t) - (phase == 2 ? (int)MathF.Round(MathF.Sin(t * MathF.PI) * 1.5f) : 0);
            int x = ax + dir * dx, px = dir > 0 ? x : x - 1, y = ay + dy;
            b.Rect(px, y, 2, 2, r.Base);
            if (i < 3) b.Rect(px, y, 2, 1, r.Light);            // lit where it leaves the knot
            else if (i >= L - 2) b.Rect(px, y + 1, 2, 1, r.Shade); // the shaded end
        }
    }

    private static void Headband(PixelBuffer b, in DollSpec s, in DollLook look, int left, int top)
    {
        var h = Tone.Of(look.Headband);
        bool side = s.View == DollView.Side, back = s.View == DollView.Back;
        int y = top + 3;
        if (side) { b.Rect(left + 2, y, 11, 1, h.Base); b.Rect(left + 2, y + 1, 11, 1, h.Shade); b.Rect(left - 1, y, 3, 2, h.Base); b.Rect(left - 2, y + 2, 2, 3, h.Shade); return; }
        b.Rect(left + 1, y, 12, 1, h.Base);
        b.Rect(left + 1, y + 1, 12, back ? 1 : 0, h.Shade);
        b.Rect(left + 2, y, 3, 1, h.Light);
        if (back) b.Rect(-1, y, 3, 5, h.Base);
        else { b.Rect(left + 12, y, 2, 4, h.Base); b.Rect(left + 13, y + 2, 1, 2, h.Shade); }
    }

    private static void Hat(PixelBuffer b, in DollSpec s, in DollLook look, int top)
    {
        var h = Tone.Of(look.Hat);
        var band = Tone.Of(look.HatBand);
        bool side = s.View == DollView.Side, front = s.View == DollView.Front;
        int cx = side ? -1 : 0; // the hat's centre column boundary
        switch (look.HatStyle)
        {
            case HatStyle.Cone:
                {
                    // the cone: rows from the tip (2 wide) down, two wider each row; then the brim
                    for (int i = 0; i < 8; i++)
                    {
                        int w = 2 + i * 2, y = top - 7 + i;
                        b.Rect(cx - w / 2, y, w, 1, h.Base);
                        b.Set(cx - w / 2, y, h.Light); b.Set(cx - w / 2 + 1, y, h.Light);
                        b.Rect(cx + w / 2 - 2, y, 2, 1, h.Shade);
                        for (int x = cx - w / 2 + 2; x < cx + w / 2 - 2; x++) if (((x + y) & 3) == 0) b.Set(x, y, h.Shade);
                    }
                    b.Rect(cx - 8, top + 1, 16, 1, band.Base);                 // the band at the cone's foot
                    b.Rect(cx - 9, top + 2, 18, 1, h.Light);                  // the brim's top rim
                    b.Rect(cx - 9, top + 3, 18, 1, h.Shade);                  // under the brim
                    b.Rect(cx - 8, top + 4, 16, 1, Tone.Mix(look.Hat, Tone.Rgb(0x0D0A10), 0.6f)); // its shadow on the hair
                    if (front) { b.Rect(-6, top + 4, 1, 4, band.Base); b.Rect(5, top + 4, 1, 4, band.Base); }
                    break;
                }
            case HatStyle.FurCap:
            case HatStyle.Cap:
                {
                    bool fur = look.HatStyle == HatStyle.FurCap;
                    int[] ws = fur ? new[] { 6, 10, 12, 14, 14, 14 } : new[] { 6, 10, 12, 14, 14 };
                    int y0 = top - ws.Length + 2;
                    for (int i = 0; i < ws.Length; i++)
                    {
                        int w = ws[i], x = cx - w / 2 + (side ? 0 : 0);
                        b.Rect(x, y0 + i, w, 1, h.Base);
                        b.Set(x, y0 + i, h.Light);
                        b.Set(x + w - 1, y0 + i, h.Shade);
                    }
                    if (fur) for (int i = 0; i < 14; i++) for (int j = 0; j < 4; j++) if (((i * 3 + j * 5) % 7) == 0) b.Set(cx - 7 + i, y0 + j, h.Light);
                    int by = y0 + ws.Length;
                    b.Rect(cx - 7, by, 14, 2, band.Base);
                    b.Rect(cx - 7, by, 14, 1, band.Light);
                    b.Rect(cx - 7, by + 1, 14, 1, band.Shade);
                    if (fur) for (int i = 0; i < 14; i += 2) b.Set(cx - 7 + i, by + 2, h.Shade);
                    if (look.HatLayer == null && DollLooks.Gleams(look.HatPal.Rarity)) b.Set(cx - 4, y0 + 1, Tone.Rgb(0xFFF8D8)); // the lendário and celestial gleam: 1 px, in the picture
                    break;
                }
        }
    }

    // ------------------------------------------------------------------------------------------------------------
    /// <summary>The base's realm marks (the power layer <see cref="PoderBasico"/> calls it): the sash's seal, and the last realm's gold studs and brow mark.</summary>
    public static void MarcasBasicas(PixelBuffer b, in DollSpec s, in DollBodyAnchors a)
    {
        var look = s.Look;
        if (look.HairStyle != HairStyle.Knot) return;
        bool side = s.View == DollView.Side, back = s.View == DollView.Back;
        uint jade = Tone.Rgb(0x68C28E), lightJade = Tone.Rgb(0xC8F5DC), gold = Tone.Rgb(0xF5CB5C), cinnabar = Tone.Rgb(0xD0503C);
        int y = a.WaistY;
        if (!back)
        {
            // the seal on the sash: a jade stone (1st realm), a gold one with its glint (2nd)
            int sx = side ? 1 : -1;
            if (look.VestStyle is VestStyle.Fur or VestStyle.Plates) { sx = side ? 3 : 1; }
            b.Rect(sx, y, 2, 2, look.Realm >= 2 ? gold : jade);
            b.Set(sx, y, lightJade);
        }
        if (look.Realm >= 2)
        {
            // gold studs on the shoulders, and the mark between the brows
            if (!side) { b.Set(-6, a.ShoulderY + 1, gold); b.Set(5, a.ShoulderY + 1, gold); }
            if (s.View == DollView.Front && look.HatStyle == HatStyle.None && look.HatLayer == null) b.Rect(-1, a.HeadTop + 4, 2, 1, cinnabar);
        }
    }
}
