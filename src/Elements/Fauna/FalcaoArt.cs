using System;
using Godot;

namespace SpiritOfMurin.Elements;

/// <summary>What the hawk is doing, for its drawing (T08g).</summary>
public enum FalcaoFase
{
    /// <summary>Soaring: seen from above, wings spread wide, the tail fanned.</summary>
    Planando,
    /// <summary>The screech before the dive: soaring, head turned, beak open (with the red !).</summary>
    Guinchando,
    /// <summary>The dive: wings folded back, narrow, the talons forward.</summary>
    Mergulho,
    /// <summary>On the ground after the dive, wings open and raised to climb (the opening).</summary>
    Pousado,
    /// <summary>Climbing: wings beating.</summary>
    Subindo,
    /// <summary>Dead (the carcass): on the ground, wings spread flat.</summary>
    Morto,
}

/// <summary>Everything a hawk's drawing needs at one moment (local px: origin at its shadow on the ground).</summary>
public struct FalcaoPose
{
    /// <summary>What it is doing.</summary>
    public FalcaoFase Fase;
    /// <summary>+1 heading right, −1 heading left.</summary>
    public int Lado;
    /// <summary>Seconds running (wing beats, the wind trail).</summary>
    public float T;
    /// <summary>Height above the shadow (px): the bird is drawn this far up.</summary>
    public float Altura;
    /// <summary>True for the Falcão Asas-de-Nuvem (white-blue, the wind trail).</summary>
    public bool AsasDeNuvem;
    /// <summary>0 … 1 through the warning (the red !).</summary>
    public float Aviso;
    /// <summary>True to draw the red ! during the screech.</summary>
    public bool Marca;
    /// <summary>0–1: a white flash after a hit.</summary>
    public float Flash;
    /// <summary>The shape (<c>plains_falcao.json</c> → <c>shape</c>; 0 = the defaults).</summary>
    public FalcaoForma Forma;
    /// <summary>Atelier 05: where it heads on the ground (seen from above the body lies along it: right, left, up or down
    /// the screen, whichever is nearest). Zero = <see cref="Lado"/>, left or right.</summary>
    public Vector2 Rumo;
    internal bool Guides;
    /// <summary>Atelier 05: 0 … 1 through the dive (the descent done) or the climb.</summary>
    public float Progresso;
    /// <summary>Atelier 05: seconds in the moment — on the ground, the feet touch first and the wings open after
    /// (<see cref="FalcaoArt.PousoContato"/>, <see cref="FalcaoArt.PousoAbrir"/>).</summary>
    public float NaFase;
    /// <summary>Atelier 05: its circling height (<c>altitude</c>; 0 = 72): the shadow's size and darkness are read against it.</summary>
    public float Teto;
    public float Inclinacao;
}

/// <summary>The hawk's shape, in data (<c>assets/data/plains/plains_falcao.json</c> → <c>shape</c>).</summary>
public struct FalcaoForma
{
    /// <summary>Body length, px.</summary>
    public float Corpo;
    /// <summary>Half wingspan when soaring, px.</summary>
    public float Asa;
    /// <summary>How far the folded wings stick out in the dive, px.</summary>
    public float AsaMergulho;
    /// <summary>Tail length, px.</summary>
    public float Cauda;
    /// <summary>Beak length, px.</summary>
    public float Bico;
    /// <summary>Talon length, px.</summary>
    public float Garra;
    /// <summary>The shadow's width at full wingspan, px.</summary>
    public float Sombra;

    /// <summary>The values the board was drawn with.</summary>
    public static FalcaoForma Padrao => new() { Corpo = 8, Asa = 11, AsaMergulho = 4, Cauda = 5, Bico = 2, Garra = 2, Sombra = 14 };

    /// <summary>This shape, with any 0 value replaced by the default.</summary>
    public readonly FalcaoForma OuPadrao()
    {
        var d = Padrao;
        return new FalcaoForma
        {
            Corpo = Corpo > 0 ? Corpo : d.Corpo, Asa = Asa > 0 ? Asa : d.Asa, AsaMergulho = AsaMergulho > 0 ? AsaMergulho : d.AsaMergulho,
            Cauda = Cauda > 0 ? Cauda : d.Cauda, Bico = Bico > 0 ? Bico : d.Bico, Garra = Garra > 0 ? Garra : d.Garra, Sombra = Sombra > 0 ? Sombra : d.Sombra,
        };
    }
}


/// <summary>
/// The Falcão-de-Vento (T08g, element standard). In the air it is seen <b>from above</b> — the body along its heading, the
/// wings spread wide across it, the barred tail fanned — and its <b>shadow</b> on the ground repeats the silhouette, smaller
/// and fainter the higher it flies, always crisp, with a faint light rim so it still reads on dark ground. In the
/// <b>dive</b> the wings fold back into a narrow arrow; <b>on the ground</b> after the dive it is seen from the side with
/// its wings open and raised (the opening); climbing, the wings beat. The <b>Falcão Asas-de-Nuvem</b> is white-blue and
/// leaves a faint <b>wind trail</b> behind it in flight and in the dive.
/// Atelier 05, the encounter in three moments, each on the brain's instant:
/// <list type="bullet">
/// <item><b>circling</b> (<c>Soar</c>): the full wingspan, a light leading edge on each wing;</item>
/// <item><b>the warning</b> (<c>Spot</c>, the red !): the body turns along the approach (<see cref="FalcaoPose.Rumo"/>,
/// the dive's line), the wings go <b>rigid and straight</b> and draw in as the warning runs out;</item>
/// <item><b>the dive</b> (<c>Dive</c>): the <b>wrists tucked</b> into a narrow arrow; the feet thrown forward open in the last
/// stretch (<see cref="GarrasDesde"/>), where the talons land (<c>HitPlayer</c> on the dive's last frame);</item>
/// <item><b>on the ground</b> (<c>Ground</c>, the opening): first the <b>feet touch</b> with the wings still folded
/// (<see cref="PousoContato"/>), then the <b>wings open</b> to catch its balance (<see cref="PousoAbrir"/>) and stay up.</item>
/// </list>
/// <b>Where to change it:</b>
/// <list type="bullet">
/// <item>body, wingspan soaring and in the dive, tail, beak, talons, the shadow's width: <c>plains_falcao.json</c> →
/// <c>shape</c> (or Inspeção F → 9); the flight, warning and dive in AveArt.Hawk,
/// the ground pose in AveArt.Hawk, the shadow in <see cref="Sombra"/> (<see cref="SombraCor"/>,
/// <see cref="SombraBorda"/>, <see cref="SombraMinima"/>);</item>
/// <item>the colours: <see cref="Vento"/> (the common one) and <see cref="Nuvem"/> (the rare one); the wind trail in
/// <see cref="Rastro"/> (<see cref="RastroCor"/>);</item>
/// <item>the behaviour: <c>src/Creatures/HawkBrain.cs</c>.</item>
/// </list>
/// </summary>
public static class FalcaoArt
{
    /// <summary>A plumage: back, wing, wing tips, belly, belly streaks, tail, tail bars (also the wings' light leading edge), beak and talons.</summary>
    public readonly record struct Paleta(Color Dorso, Color Asa, Color Pontas, Color Ventre, Color Estrias, Color Cauda, Color Barras, Color Bico);

    /// <summary>The Falcão-de-Vento: brown back, dark tips, pale streaked belly, barred tail, yellow beak base and feet.</summary>
    public static readonly Paleta Vento = new(new("#6b4a32"), new("#5a3e2a"), new("#2e2018"), new("#e8dcc0"), new("#8a6a48"), new("#7a5a3c"), new("#c8b490"), new("#e8c040"));
    /// <summary>The Falcão Asas-de-Nuvem: white-blue, grey-blue tips, pale tail.</summary>
    public static readonly Paleta Nuvem = new(new("#dfe9f2"), new("#c8dcea"), new("#7f9fbe"), new("#f6f9fc"), new("#b4c8dc"), new("#d4e2ee"), new("#9fb8d0"), new("#e8c040"));

    /// <summary>Outline, eye, the wind trail's colour, the shadow (its darkness at the ground; it fades with height), the
    /// shadow's light rim (it makes the shadow read on dark ground and mud).</summary>
    public static readonly Color Contorno = new("#16140f"), Olho = new("#16140f"), RastroCor = new(0.75f, 0.9f, 1f, 0.55f), SombraCor = new(8 / 255f, 10 / 255f, 8 / 255f, 0.5f),
        SombraBorda = new(0.86f, 0.9f, 0.8f, 0.16f);

    /// <summary>Atelier 05: the shadow's size at the circling height, against its size on the ground (the darkness falls the same way, to <see cref="SombraFraca"/>).</summary>
    public const float SombraMinima = 0.7f;
    /// <summary>Atelier 05: the shadow's darkness at the circling height, against <see cref="SombraCor"/>'s.</summary>
    public const float SombraFraca = 0.75f;
    /// <summary>Atelier 05: the share of the dive after which the feet are thrown forward, open.</summary>
    public const float GarrasDesde = 0.8f;
    /// <summary>Atelier 05: seconds on the ground with only the feet down, wings still folded.</summary>
    public const float PousoContato = 0.18f;
    /// <summary>Atelier 05: seconds the wings take to open after the feet touch.</summary>
    public const float PousoAbrir = 0.27f;

    [ThreadStatic] private static int _side, _axis;
    [ThreadStatic] private static float _dy;

    /// <summary>Atelier 05: which way the body lies on the screen for a heading — 0 across (left/right, by the side),
    /// +1 down the screen, −1 up.</summary>
    public static int Eixo(Vector2 rumo) => rumo.LengthSquared() < 0.01f || Mathf.Abs(rumo.Y) <= Mathf.Abs(rumo.X) ? 0 : rumo.Y > 0 ? 1 : -1;

    // a rect in the bird's frame (x forward, y across) to the screen: mirrored by the side, or turned to head up/down;
    // the edges snapped (LoboArt.Encaixe), the altitude added on the screen's vertical
    private static Rect2 Tela(float x, float y, float w, float h, float dy) =>
        _axis == 0 ? LoboArt.Encaixe(_side < 0 ? -x - w : x, y + dy, w, h)
        : _axis > 0 ? LoboArt.Encaixe(-(y + h), x + dy, h, w)
        : LoboArt.Encaixe(y, -(x + w) + dy, h, w);

    private static void Frame(in FalcaoPose p, float dy)
    {
        bool side = p.Fase is FalcaoFase.Pousado or FalcaoFase.Morto; // seen from the side on the ground
        _axis = side ? 0 : Eixo(p.Rumo);
        _side = _axis == 0 && !side && p.Rumo.LengthSquared() >= 0.01f ? (p.Rumo.X < 0 ? -1 : 1) : p.Lado < 0 ? -1 : 1;
        _dy = dy;
    }

    /// <summary>Draws the hawk <paramref name="p"/> (its shadow at the origin, the bird <see cref="FalcaoPose.Altura"/> above).</summary>
    public static void Draw(CanvasItem c, FalcaoPose p)
    {
        Sombra(c, p);
        Ave(c, p);
    }

    private static AveArt Montar(in FalcaoPose p, in FalcaoForma k)
    {
        var rumo = p.Fase == FalcaoFase.Morto ? Vector2.Zero : p.Rumo.Normalized();
        // Retain the dive projection through contact, then settle into the perched profile.
        float flight = p.Fase switch
        {
            FalcaoFase.Pousado => 1 - Mathf.SmoothStep(0,PousoContato,p.NaFase),
            FalcaoFase.Subindo => Mathf.SmoothStep(0,PousoContato,p.NaFase),
            _ => 1
        };
        if (flight < 1 && rumo != Vector2.Zero)
            rumo = new Vector2(Mathf.Lerp(p.Lado < 0 ? -1 : 1, rumo.X, flight), rumo.Y * flight);
        int side = Mathf.Abs(rumo.X) > .08f ? (rumo.X < 0 ? -1 : 1) : p.Lado;
        var art = new AveArt(0, p.AsasDeNuvem, side, rumo,p.Guides);
        art.Hawk(p,k);
        return art;
    }

    public static void Ave(CanvasItem c, FalcaoPose p)
    {
        var k = p.Forma.OuPadrao();
        Frame(p, -Mathf.Round(p.Altura));
        if (p.AsasDeNuvem && p.Fase is not (FalcaoFase.Pousado or FalcaoFase.Morto)) Rastro(c,p,k);
        var art = Montar(p,k);
        art.Paint(c,p.Flash,p.Altura);
        if (p.Marca && p.Fase == FalcaoFase.Guinchando)
            AmeacaArt.Draw(c, new Vector2(0, art.Bounds(p.Altura).Position.Y-8), p.Aviso);
    }

    public static Rect2 Caixa(FalcaoPose p)
    {
        var k = p.Forma.OuPadrao();
        var box = Montar(p,k).Bounds(p.Altura);
        float radius = Mathf.Max(k.Sombra/2+2, k.Asa*2+9);
        return box.Merge(new Rect2(-radius,-p.Altura-radius-10,2*radius,p.Altura+radius*2+10));
    }

    public static float Envergadura(in FalcaoPose p) => p.Fase switch
    {
        FalcaoFase.Guinchando => Mathf.Lerp(1, 0.6f, Mathf.SmoothStep(0, 1, p.Aviso)),
        FalcaoFase.Subindo => 0.75f + 0.25f * Mathf.Sin(p.T * 14),
        _ => 0.97f + 0.03f * Mathf.Sin(p.T * 2),
    };

    public static void Sombra(CanvasItem c, FalcaoPose p)
    {
        var k = p.Forma.OuPadrao();
        Frame(p, 0);
        float teto = p.Teto > 0 ? p.Teto : 72;
        float h = Mathf.Clamp(p.Altura / teto, 0, 1.2f);
        float s = Mathf.Lerp(1, SombraMinima, h), a = SombraCor.A * Mathf.Lerp(1, SombraFraca, h);
        var col = new Color(SombraCor, a);
        if (p.Fase is not (FalcaoFase.Pousado or FalcaoFase.Morto) && p.Rumo.LengthSquared() > .01f)
        {
            Vector2 spine = p.Rumo.Normalized() * ((k.Corpo+k.Cauda)*s*.5f);
            Vector2 wing = p.Rumo.Normalized().Orthogonal() * (p.Fase==FalcaoFase.Mergulho
                ? Mathf.Lerp(k.Sombra*s,4,p.Progresso) : k.Sombra*s*Envergadura(p)) * .5f;
            c.DrawLine(-spine,spine,SombraBorda,4);
            c.DrawLine(-wing,wing,SombraBorda,5);
            c.DrawLine(-spine,spine,col,2);
            c.DrawLine(-wing,wing,col,3);
            return;
        }
        Span<Rect2> marks = stackalloc Rect2[2];
        int count = 0;
        if (p.Fase is FalcaoFase.Pousado or FalcaoFase.Morto) marks[count++] = Tela(-k.Sombra / 2, -1, k.Sombra, 3, 0);
        else
        {
            float body = Mathf.Round((k.Corpo + k.Cauda) * s);
            marks[count++] = Tela(-body / 2, -1, body, 2, 0);
            if (p.Fase == FalcaoFase.Mergulho)
            {
                float span = Mathf.Round(Mathf.Lerp(k.Sombra*s,4,p.Progresso));
                marks[count++] = Tela(-2,-span/2,3,span,0);
            }
            else
            {
                float span = Mathf.Max(3, Mathf.Round(k.Sombra * s * Envergadura(p)));
                marks[count++] = Tela(-1, -span / 2, 3, span, 0); // the wings across the heading
            }
        }
        foreach (var r in marks[..count]) c.DrawRect(r.Grow(1), SombraBorda);
        foreach (var r in marks[..count]) c.DrawRect(r, col);
    }

    /// <summary>The Asas-de-Nuvem's wind trail: a single faint streak behind it, longer in the dive.</summary>
    public static void Rastro(CanvasItem c, in FalcaoPose p, in FalcaoForma k)
    {
        float len = p.Fase == FalcaoFase.Mergulho ? 16 : 9;
        var forward = p.Rumo.LengthSquared() > .01f ? p.Rumo.Normalized() : new Vector2(_side,0);
        var root = new Vector2(0,_dy-6) - forward * (k.Corpo + k.Cauda + 3);
        root += forward.Orthogonal() * Mathf.Sin(p.T*3+1)*.6f;
        c.DrawLine(root.Round(),(root-forward*len).Round(),new Color(RastroCor,RastroCor.A*.76f),1);
    }
}
