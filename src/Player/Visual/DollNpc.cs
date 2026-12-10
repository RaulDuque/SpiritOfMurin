using Godot;
using SpiritOfMurin.Elements;

namespace SpiritOfMurin.Characters.Visual;

/// <summary>
/// The Cais people in the "Código" style: the same layered doll as the swordsman (<see cref="DollBody"/>, arms by <see cref="DollFigure"/>),
/// dressed by data (<see cref="DollLooks.ByName"/>, <see cref="DollLooks.Passerby"/>). What an activity shows is kept from the current
/// drawing: sleeping eyes and the zzz, the talk balloon and gesture, the tea cup and steam, the patrol staff, the smith's hammer, sparks and
/// dark evening silhouette, Tomé seated on his stool with the fishing line, the basket of the passer-by. Only the drawing changes.
/// </summary>
public static class DollNpc
{
    private static readonly Color Pires = new("#c9b88a"), Copo = new("#efe6cf"), Cha = new("#7a9a4a"), Banco = new("#4a4030");

    /// <summary>One resident of the Cais by name (<c>lumi</c>, <c>tome</c>, <c>mei</c>/<c>dona-cha</c>, <c>brasa</c>, <c>tratador</c>); false for another name (nothing is drawn).</summary>
    public static bool TryDraw(CanvasItem c, string who, GenteAtividade act, float time, Vector2 facing, float stride, bool away, Vector2? rodTip, bool dark, Vector2 offset)
    {
        var look = DollLooks.ByName(who);
        if (look == null) return false;
        switch (who)
        {
            case "tome": Draw(c, look.Value, facing, stride, act, time, sit: !away, rodTip: rodTip, offset: offset); break;
            case "brasa": Draw(c, look.Value, facing, stride, act, time, hammer: act == GenteAtividade.Forge ? GentePoseArt.FaseMarreta(time) : 3, dark: dark, offset: offset); break;
            case "tratador": Draw(c, look.Value, facing, stride, act, time, basket: true, offset: offset); break;
            default: Draw(c, look.Value, facing, stride, act, time, offset: offset); break;
        }
        return true;
    }

    /// <summary>A passer-by of the Cais (the variant picks the dress; the third carries a basket).</summary>
    public static void DrawPasserby(CanvasItem c, int variant, Vector2 direction, float stride, GenteAtividade act = GenteAtividade.Idle, float time = 0f)
        => Draw(c, DollLooks.Passerby(variant), direction, stride, act, time, basket: (variant & 3) == 2);

    /// <summary>The walk frame from the stride (−1..1 through the step; 0 = standing): 0 and 2 the legs apart, 1 passing, −1 standing.</summary>
    public static int FrameOf(float stride)
    {
        if (stride == 0f) return -1;
        return stride >= 0.5f ? 0 : stride <= -0.5f ? 2 : 1;
    }

    private static readonly FighterPose Pose = new();
    private static readonly PixelPainter Painter = new(); // reused: every Flush clears it

    /// <summary>Draws one person at (0, 0), feet on the ground; <paramref name="offset"/> is the node's own transform offset to come back to.</summary>
    public static void Draw(CanvasItem c, in DollLook look, Vector2 direction, float stride, GenteAtividade act, float time,
        bool sit = false, Vector2? rodTip = null, int hammer = -1, bool dark = false, bool basket = false, Vector2 offset = default)
    {
        bool side = Mathf.Abs(direction.X) > Mathf.Abs(direction.Y);
        bool back = !side && direction.Y < 0f;
        int s = side && direction.X < 0f ? -1 : 1;
        float walk = Mathf.Clamp(stride, -1f, 1f);
        int frame = FrameOf(walk);
        bool asleep = act == GenteAtividade.Rest, forge = hammer >= 0;
        int resp = frame < 0 ? -GentePoseArt.Respira(time, GentePoseArt.Fase(DollArms.Col(look.Shirt)), asleep ? 1.1f : 1.9f) : 0;
        int bob = DollFigure.Bob(frame) + resp;
        if (forge) bob = hammer == 1 ? 1 : hammer == 2 ? -1 : 0;

        var f = Pose;
        f.View = side ? FighterView.Side : back ? FighterView.Up : FighterView.Down;
        f.S = s; f.Fx = side ? s : 0; f.Fy = side ? 0 : back ? -1 : 1; f.Nx = forge ? 1 : -f.Fy;
        f.LeanX = 0; f.ShoulderY = -25; f.WalkCycle = walk; f.Moving = frame >= 0; f.Dashing = false; f.Time = time; f.HeadY = -41; f.Hem = 0;
        float sy = f.ShoulderY;
        f.Hand = side ? new Vector2(-s + walk * 2.5f, sy + 9) : new Vector2(f.Nx * 7 + f.Fx * 3, sy + 9 + walk * 1.5f);
        if (act == GenteAtividade.Talk && Mathf.Sin(time * 7f) > 0.4f) f.Hand += side ? new Vector2(s * 4, -5) : new Vector2(f.Nx, -5);
        if (act == GenteAtividade.ServeTea) f.Hand = side ? new Vector2(s * 6, sy + 5) : new Vector2(f.Nx * 7, sy + 5);
        if (forge) f.Hand = hammer switch { 0 => new Vector2(7, -26), 1 => new Vector2(8, -28), 2 => new Vector2(7, -15), _ => new Vector2(7, -12) };
        f.Tip = f.Hand;

        var ink = VilarejoArt.Contorno;
        var tint = dark ? (Color?)VilarejoArt.Silhueta : null;
        var hold = new DollHold();
        var spec = new DollSpec(side ? DollView.Side : back ? DollView.Back : DollView.Front, side && s < 0, frame, 0, bob, 0, look, asleep);
        var anchors = DollAnchors.Of(f, spec);
        c.DrawSetTransform(offset); // the contact shadow follows the node's own offset, as the current drawing does
        GentePoseArt.Contato(c, 0, 0, 5);
        float lift = sit ? 6 : 0;
        c.DrawSetTransform(offset + new Vector2(0, -lift));
        var p = Painter;
        DollFigure.Behind(p, anchors, look, hold);
        p.Flush(c, ink, tint);
        if (tint is { } silhouette) DollTexture.DrawSilhouette(c, spec, silhouette); // the dusk silhouette: body and arms in the same flat colour
        else DollTexture.Draw(c, spec);

        if (forge)
        {
            var haft = dark ? VilarejoArt.Silhueta : VilarejoArt.MadeiraEscura; var head = dark ? VilarejoArt.Silhueta : VilarejoArt.Pedra;
            switch (hammer)
            {
                case 0: p.Rect(7, -34, 2, 12, haft); p.Rect(4, -38, 8, 5, head); break;
                case 1: p.Rect(8, -36, 2, 13, haft); p.Rect(6, -41, 8, 5, head); break;
                case 2: p.Rect(7, -24, 2, 12, haft); p.Rect(5, -13, 8, 5, head); break;
                default: p.Rect(7, -20, 2, 10, haft); p.Rect(5, -12, 7, 4, head); break;
            }
            p.Flush(c, ink, tint);
        }
        if (act == GenteAtividade.Patrol)
        {
            float px = f.Hand.X + (side ? s : 0) - 1;
            p.Rect(px, -40, 2, 40, VilarejoArt.MadeiraEscura); p.Rect(px, -41, 2, 2, VilarejoArt.Ferro);
            p.Flush(c, ink, tint);
        }
        if (basket)
        {
            float bx = side ? 8 : -8, by = -9 + bob * -1;
            p.Rect(bx - 3, by - 4, 7, 7, VilarejoArt.MadeiraEscura); p.Rect(bx - 2, by - 3, 5, 4, VilarejoArt.Palha);
            p.Rect(bx - 1, by - 2, 1, 4, VilarejoArt.TabuaEscura); p.Rect(bx + 1, by - 2, 1, 4, VilarejoArt.TabuaEscura); p.Rect(bx - 2, by, 5, 1, VilarejoArt.Tabua);
            p.Flush(c, ink, tint);
        }
        DollFigure.InFront(p, anchors, look, hold);
        p.Flush(c, ink, tint);

        if (act == GenteAtividade.ServeTea)
        {
            float cx = f.Hand.X + (side ? s * 3 : 2), cy = f.Hand.Y - 3;
            VilarejoArt.R(c, cx - 1, cy + 3, 6, 1, Pires); VilarejoArt.R(c, cx, cy, 4, 3, Copo); VilarejoArt.R(c, cx + 1, cy, 2, 1, Cha);
            GentePoseArt.Vaporzinho(c, cx + 1, cy, time);
        }
        if (hammer == 2) GentePoseArt.Faiscas(c, 10, -13, GentePoseArt.ProgressoGolpe(time));
        GentePoseArt.Balao(c, 0, look.HatStyle != HatStyle.None ? -48 : -45, act, time);

        c.DrawSetTransform(offset);
        if (sit)
        {
            VilarejoArt.R(c, -4, -6, 10, 3, Banco);
            if (rodTip is { } tip) TomeArt.FishingLine(c, new Vector2(8, -lift - 20), tip);
        }
    }
}
