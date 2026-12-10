using Godot;

namespace SpiritOfMurin.Characters.Visual.Armas;

/// <summary>
/// The tools in the hand in the "Código" style (Weapons Artist, C2): the axe, the pickaxe and the shovel, of stone (on a pine handle) and
/// lapidated (polished stone on a bamboo handle, the same colours as the bag's icons in <c>src/Game/ItemIcons.cs</c>), and the jade axe.
/// The head of the axe and of the pickaxe sits on the side <see cref="ArmaBrilho.Lado"/> gives: it hangs the same way looking left or right
/// and leads the swing in a cut. The lengths are the current drawings' (axe and pickaxe 0.55, shovel 0.6).
/// <b>Where to change them:</b> the colours in <see cref="Cores"/>, the heads in <see cref="Machado"/>, <see cref="Picareta"/>, <see cref="Pa"/>.
/// </summary>
public abstract class FerramentaCamada : ICamadaArma
{
    /// <summary>The colours of one tool: the head's three tones and its polish, the handle, its shade, its nodes (bamboo), the binding.</summary>
    public readonly record struct Cores(Color Luz, Color Base, Color Sombra, Color Brilho, Color Cabo, Color CaboSombra, Color No, Color Amarra, bool Bambu);

    /// <summary>Flint on pine (the stone tools).</summary>
    public static readonly Cores Pedra = new(new("#d6d4ca"), new("#8c8a80"), new("#62605a"), new("#d6d4ca"), new("#7a5a3a"), new("#5a3e28"), new("#5a3e28"), new("#c8b48a"), false);

    /// <summary>Polished stone on bamboo (the lapidated tools, as their icons).</summary>
    public static readonly Cores Lapidado = new(new("#e8e6dc"), new("#b8b6ac"), new("#8c8a80"), new("#ffffff"), new("#7fae5d"), new("#5a8a40"), new("#4e7a36"), new("#c8b48a"), true);

    /// <summary>The shovel's T grip.</summary>
    protected static readonly Color PunhoT = new("#4e3824");

    /// <inheritdoc />
    public abstract string Id { get; }

    /// <inheritdoc />
    public virtual float Comprimento => 0.55f;

    /// <summary>How far the drawing goes past the tip (the shovel's blade), for the gleam.</summary>
    protected virtual float Alem => 0f;

    /// <inheritdoc />
    public void NaMao(PixelPainter p, in DollAnchors a, in ItemPalette pal)
    {
        Desenhar(p, a);
        ArmaBrilho.Raridade(p, this, a, pal, Alem);
    }

    /// <summary>The tool from the hand to the tip.</summary>
    protected abstract void Desenhar(PixelPainter p, in DollAnchors a);

    /// <summary>The handle from the hand to the tip, its shaded side and, for bamboo, two nodes.</summary>
    protected static void Cabo(PixelPainter p, in DollAnchors a, in Cores c)
    {
        Vector2 h = a.Hand, t = a.Tip;
        p.Line(h.X, h.Y, t.X, t.Y, c.Cabo, 2);
        p.Line(h.X, h.Y + 1, t.X, t.Y + 1, c.CaboSombra, 1);
        if (!c.Bambu) return;
        Vector2 q1 = h.Lerp(t, 0.4f), q2 = h.Lerp(t, 0.75f);
        p.Rect(q1.X - 1, q1.Y, 2, 1, c.No);
        p.Rect(q2.X - 1, q2.Y, 2, 1, c.No);
    }

    /// <summary>The axe: a wedge on the head's side, a shaded heel, the light edge (and the polish's glint when lapidated).</summary>
    protected static void Machado(PixelPainter p, in DollAnchors a, in Cores c)
    {
        Cabo(p, a, c);
        var (d, n) = ArmaBrilho.Eixo(a);
        Vector2 h = a.Tip, nn = n * ArmaBrilho.Lado(a);
        L(p, h - d - nn, h - d + nn * 3, c.Sombra, 1);          // the heel, toward the hand
        L(p, h - nn, h + nn * 4, c.Base, 3);                     // the wedge
        L(p, h + nn * 5 - d, h + nn * 5 + d, c.Luz, 1);         // the edge
        if (c.Bambu) R(p, h + nn * 3 + d, c.Brilho);             // the polish
        p.Rect(h.X - d.X * 2, h.Y - d.Y * 2, 2, 2, c.Amarra);    // the binding
    }

    /// <summary>The pickaxe: a long point leading, a short one behind in shade, the binding.</summary>
    protected static void Picareta(PixelPainter p, in DollAnchors a, in Cores c)
    {
        Cabo(p, a, c);
        var (d, n) = ArmaBrilho.Eixo(a);
        Vector2 h = a.Tip, nn = n * ArmaBrilho.Lado(a);
        L(p, h - nn * 3, h + nn * 5, c.Base, 2);
        R(p, h - nn * 3, c.Sombra);                              // the short point
        R(p, h + nn * 5, c.Luz);                                 // the long point's tip
        if (c.Bambu) R(p, h + nn * 2, c.Brilho);
        p.Rect(h.X - d.X * 2, h.Y - d.Y * 2, 2, 2, c.Amarra);
    }

    /// <summary>The shovel: a T grip behind the hand, a flat blade past the tip in line with the handle, its light side and worn edge.</summary>
    protected static void Pa(PixelPainter p, in DollAnchors a, in Cores c, Color mancha)
    {
        Cabo(p, a, c);
        var (d, n) = ArmaBrilho.Eixo(a);
        Vector2 hand = a.Hand, tip = a.Tip, nn = n * ArmaBrilho.Lado(a);
        Vector2 g = hand - d * 2;
        L(p, g - n * 2, g + n * 2, PunhoT, 1);                   // the T grip
        Vector2 end = tip + d * 5;
        L(p, tip, end, c.Base, 5);                               // the blade
        L(p, tip - nn * 2 + d, end - nn * 2, c.Luz, 1);          // its light side
        L(p, end - n * 2, end + n * 2, c.Luz, 1);                // the worn edge
        R(p, tip + d * 2 + nn, mancha);                          // verdigris (old) or the polish's glint
    }

    /// <summary>A pixel line between two points.</summary>
    protected static void L(PixelPainter p, Vector2 a, Vector2 b, Color c, int w) => p.Line(a.X, a.Y, b.X, b.Y, c, w);

    /// <summary>One pixel.</summary>
    protected static void R(PixelPainter p, Vector2 a, Color c) => p.Rect(a.X, a.Y, 1, 1, c);
}

/// <summary>The stone axe (<c>machado</c>: flint on pine).</summary>
public sealed class CamadaMachado : FerramentaCamada
{
    /// <inheritdoc />
    public override string Id => "machado";
    /// <inheritdoc />
    protected override void Desenhar(PixelPainter p, in DollAnchors a) => Machado(p, a, Pedra);
}

/// <summary>The lapidated axe (<c>machado_lapidado</c>: polished stone on bamboo). Shown once the item's <c>tool.art</c> names it.</summary>
public sealed class CamadaMachadoLapidado : FerramentaCamada
{
    /// <inheritdoc />
    public override string Id => "machado_lapidado";
    /// <inheritdoc />
    protected override void Desenhar(PixelPainter p, in DollAnchors a) => Machado(p, a, Lapidado);
}

/// <summary>The stone pickaxe (<c>picareta</c>).</summary>
public sealed class CamadaPicareta : FerramentaCamada
{
    /// <inheritdoc />
    public override string Id => "picareta";
    /// <inheritdoc />
    protected override void Desenhar(PixelPainter p, in DollAnchors a) => Picareta(p, a, Pedra);
}

/// <summary>The lapidated pickaxe (<c>picareta_lapidada</c>). Shown once the item's <c>tool.art</c> names it.</summary>
public sealed class CamadaPicaretaLapidada : FerramentaCamada
{
    /// <inheritdoc />
    public override string Id => "picareta_lapidada";
    /// <inheritdoc />
    protected override void Desenhar(PixelPainter p, in DollAnchors a) => Picareta(p, a, Lapidado);
}

/// <summary>The old shovel (<c>pa</c>: bronze with verdigris on pine).</summary>
public sealed class CamadaPa : FerramentaCamada
{
    private static readonly Cores Bronze = new(new("#d8c49a"), new("#9a7448"), new("#6e5232"), new("#d8c49a"), new("#7a5a3a"), new("#5a3e28"), new("#5a3e28"), new("#c8b48a"), false);
    private static readonly Color Azinhavre = new("#5f8f72");
    /// <inheritdoc />
    public override string Id => "pa";
    /// <inheritdoc />
    public override float Comprimento => 0.6f;
    /// <inheritdoc />
    protected override float Alem => 5f;
    /// <inheritdoc />
    protected override void Desenhar(PixelPainter p, in DollAnchors a) => Pa(p, a, Bronze, Azinhavre);
}

/// <summary>The lapidated shovel (<c>pa_lapidada</c>: polished stone on bamboo). Shown once the item's <c>tool.art</c> names it.</summary>
public sealed class CamadaPaLapidada : FerramentaCamada
{
    /// <inheritdoc />
    public override string Id => "pa_lapidada";
    /// <inheritdoc />
    public override float Comprimento => 0.6f;
    /// <inheritdoc />
    protected override float Alem => 5f;
    /// <inheritdoc />
    protected override void Desenhar(PixelPainter p, in DollAnchors a) => Pa(p, a, Lapidado, Lapidado.Brilho);
}

/// <summary>
/// The jade axe (<c>machado_jade</c>): a wider wedge of Jade da Carpa Celeste on pine, and the jade's conduction made visible:
/// <list type="bullet">
/// <item>at rest the edge breathes: 2 px of pale light every ~2.2 s;</item>
/// <item>with the Reforço de Ki or the Ki shot, a vein of light runs from the grip up the handle and across the head, and a jade ring glows at the grip;</item>
/// <item>during the Ki shot, a pulse goes from the grip to the edge as the gesture plays.</item>
/// </list>
/// </summary>
public sealed class CamadaMachadoJade : FerramentaCamada
{
    private static readonly Cores Jade = new(new("#a6f2c8"), new("#3fae7e"), new("#1f6e4c"), new("#e6fff0"), new("#7a5a3a"), new("#5a3e28"), new("#5a3e28"), new("#c9b48a"), false);
    private static readonly Color Veia = new("#e6fff0"), Anel = new("#4eb87d");
    private static readonly Color Respiro = new(Jade.Luz, 0.45f), VeiaHalo = new(Veia, 0.5f), AnelBrilho = new(Anel, 0.85f), Pulso = new(Colors.White, 0.8f);

    /// <inheritdoc />
    public override string Id => "machado_jade";

    /// <inheritdoc />
    protected override void Desenhar(PixelPainter p, in DollAnchors a)
    {
        var c = Jade;
        Cabo(p, a, c);
        var (d, n) = ArmaBrilho.Eixo(a);
        Vector2 hand = a.Hand, h = a.Tip, nn = n * ArmaBrilho.Lado(a);
        L(p, h - d - nn, h - d + nn * 4, c.Sombra, 1);   // the dark heel
        L(p, h - nn, h + nn * 4, c.Base, 3);              // the jade body
        L(p, h + nn * 5 - d, h + nn * 5 + d, c.Luz, 1);  // the polished edge
        p.Rect(h.X - d.X * 2, h.Y - d.Y * 2, 2, 2, c.Amarra);

        float tm = a.Pose.Time;
        bool ki = a.Estado.Acao == DollAcao.Ki;
        bool conduz = ki || a.Estado.Reforco > 0.05f;
        Vector2 edge = h + nn * 5;

        // the edge breathes
        float ph = Mathf.PosMod(tm, 2.2f);
        if (ph < 0.35f)
        {
            float s = ph / 0.35f;
            Vector2 q = edge + d * (s < 0.5f ? -1f : 0f);
            L(p, q, q + d, Veia, 1);
            p.GlowLine(edge.X + nn.X, edge.Y + nn.Y, edge.X + nn.X, edge.Y + nn.Y, Respiro, 3);
        }
        if (!conduz) return;

        // the vein: up the handle (three quarters of the way), then across the head to the edge
        float v = Mathf.PosMod(tm * 1.8f, 1f);
        Vector2 at = v < 0.75f ? hand.Lerp(h, v / 0.75f) : h.Lerp(edge, (v - 0.75f) / 0.25f);
        R(p, at, Veia);
        p.GlowLine(at.X, at.Y, at.X, at.Y, VeiaHalo, 3);

        // the jade ring at the grip (under the hand)
        for (int k = 0; k < 6; k++)
        {
            float ang = k * Mathf.Tau / 6f + tm * 1.5f;
            Vector2 q = hand + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * 3f;
            p.GlowLine(q.X, q.Y, q.X, q.Y, AnelBrilho, 1);
        }

        // the shot's pulse, from the grip to the edge as the gesture plays
        if (ki)
        {
            float s = Mathf.Clamp(a.Estado.Progresso, 0f, 1f);
            Vector2 q = s < 0.75f ? hand.Lerp(h, s / 0.75f) : h.Lerp(edge, (s - 0.75f) / 0.25f);
            p.GlowLine(q.X, q.Y, q.X, q.Y, Pulso, 3);
            R(p, q, Veia);
        }
    }
}
