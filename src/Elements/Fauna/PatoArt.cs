using Godot;

namespace SpiritOfMurin.Elements;

/// <summary>What a duck is doing, for its drawing (T08h).</summary>
public enum PatoFase
{
    /// <summary>Sitting on the bank, head low on the breast.</summary>
    Repouso,
    /// <summary>Head down at the reeds, tail up (looking for food).</summary>
    Comendo,
    /// <summary>Standing, the neck straight up: it heard you (the tell).</summary>
    Alerta,
    /// <summary>Waddling on the bank (two frames).</summary>
    Andando,
    /// <summary>On the water (the body sinks to the water line).</summary>
    Nadando,
    /// <summary>Going under: tail up, head down.</summary>
    Mergulho,
    /// <summary>Under the water: nothing shows (the bubbles are the flock's).</summary>
    Submerso,
    /// <summary>In the air, wings beating (two frames).</summary>
    Voando,
    /// <summary>T13: asleep on the bank among the reeds: the head turned back onto the body, the eye a closed line, a slow breath.</summary>
    Dormindo,
}

/// <summary>Everything the duck's drawing needs at one moment (local pixels, origin at its feet / on the water surface).</summary>
public struct PatoPose
{
    /// <summary>What it is doing.</summary>
    public PatoFase Fase;
    /// <summary>+1 facing right, −1 facing left.</summary>
    public int Lado;
    /// <summary>Seconds running (steps, wings, wake).</summary>
    public float T;
    /// <summary>How many px of the body are under the water (0 on land; <c>shallow_sink_px</c> in the shallows, <c>deep_sink_px</c> swimming).</summary>
    public float Afunda;
    /// <summary>Height in the air (px; the shadow stays below).</summary>
    public float Altura;
    /// <summary>True while it moves on the water (the short wake behind it).</summary>
    public bool Esteira;
    /// <summary>True for the rare Pato-de-Jade.</summary>
    public bool Jade;
    /// <summary>0–1: the white flash right after a hit.</summary>
    public float Flash;
    /// <summary>T13: the species' sleep line (breath period, the z); null outside the Planície.</summary>
    public Creatures.SpeciesSleep? Sono;
    /// <summary>T13: a seeded offset so the flock does not breathe in step.</summary>
    public float Fase0;
}

/// <summary>
/// The duck's drawing (T08h, element standard). The body is drawn from <b>pixel maps</b> (<see cref="PixelForma"/>: one
/// letter per pixel, the letter is the colour of <see cref="Paleta"/>), one map per pose, so the board
/// (<c>tools/pranchas/prancha_pato.py</c>) draws the very same pixels. In the water the same map sinks by
/// <see cref="PatoPose.Afunda"/> and is cut at the surface, with a light water line and, when it moves, a short wake.
/// <b>Where to change it by hand:</b>
/// <list type="bullet">
/// <item>the <b>bill</b>: the letters <c>d</c> in the maps (<see cref="Repouso"/>, <see cref="Alerta"/>, <see cref="Andar1"/> …); its colour: <c>Bico</c>;</item>
/// <item>the <b>wings</b>: folded, the <c>j</c> letters (the speculum) of the body maps; open, <see cref="Voo1"/> (up) and <see cref="Voo2"/> (down);</item>
/// <item>the <b>head that rises</b> (the moment it hears you): <see cref="Alerta"/>;</item>
/// <item>the <b>water line</b>: how deep it sits, <c>shallow_sink_px</c> and <c>deep_sink_px</c> in <c>assets/data/plains/plains_pato.json</c>;
/// its colour <see cref="LinhaDagua"/>; the wake <see cref="Esteira"/>;</item>
/// <item>the colours: <see cref="Paleta"/> (the common duck) and <see cref="PaletaJade"/> (the Pato-de-Jade).</item>
/// </list>
/// Letters: a contorno · b cabeça · c brilho da cabeça · d bico · e colar · f peito · g corpo · h corpo claro · i dorso ·
/// j espelho da asa · k cauda · l patas · m olho · n barriga.
/// </summary>
public static class PatoArt
{
    /// <summary>The common duck's colours, by letter (a … n).</summary>
    public static readonly Color[] Paleta =
    {
        new("#1a1712"), new("#2e6a4a"), new("#4c8a62"), new("#d8b84a"), new("#e8e2cc"), new("#7a4a32"), new("#8a8a7a"),
        new("#a8a898"), new("#5e5648"), new("#3a5a9a"), new("#2a2620"), new("#d0803a"), new("#0c0c0c"), new("#c8c2a8"),
    };

    /// <summary>The Pato-de-Jade (rare): jade head with a pale sheen and a jade speculum; the rest as the common one.</summary>
    public static readonly Color[] PaletaJade =
    {
        new("#1a1712"), new("#2f9a82"), new("#8ae6cc"), new("#d8b84a"), new("#e8e2cc"), new("#6a4a3a"), new("#8a8a7a"),
        new("#a8a898"), new("#4e5a50"), new("#5fe0c4"), new("#2a2620"), new("#d0803a"), new("#0c0c0c"), new("#c8c2a8"),
    };

    /// <summary>The light line where the body meets the water; the wake's colour.</summary>
    public static readonly Color LinhaDagua = new("#cfe9f2"), Esteira = new("#a8ccd4");

    /// <summary>The ground shadow (the same as the other animals).</summary>
    public static readonly Color SombraCor = new(8 / 255f, 10 / 255f, 8 / 255f, 0.35f);

    /// <summary>Sitting on the bank, head low on the breast.</summary>
    internal static readonly PixelForma Repouso = new(-8, -10,
        "..........aaa...",
        ".........abbca..",
        ".........abmbdda",
        "...aaaaaaabbea..",
        "..aiiiiiiiieffa.",
        ".akiiiijjjjgffa.",
        ".akgggggggggffa.",
        "..aghhhhhhhhga..",
        "...annnnnnnna...",
        "....aaaaaaaa....");

    /// <summary>T13: asleep, the head laid back onto the body (bill hidden in the feathers), the eye closed (the <c>aa</c> in the head).</summary>
    internal static readonly PixelForma Dormindo = new(-8, -10,
        "......aaaa......",
        ".....abbcba.....",
        "....abaabbba....",
        "..aaaabbbbaaaa..",
        ".akiiiiiiiijjfa.",
        ".akiiijjjjiiffa.",
        ".akgggggggggffa.",
        "..aghhhhhhhhga..",
        "...annnnnnnna...",
        "....aaaaaaaa....");

    /// <summary>Standing, the neck straight up and the head high: it heard you.</summary>
    internal static readonly PixelForma Alerta = new(-8, -16,
        "...........aaa..",
        "..........abbca.",
        "..........abmbdd",
        "..........abbaa.",
        "...........aea..",
        "...........afa..",
        "...aaaaaaaafffa.",
        "..aiiiiiiiiiffa.",
        ".akiiijjjjiigfa.",
        ".akggggggggggfa.",
        "..aghhhhhhhhga..",
        "...annnnnnnna...",
        "....aaaaaaaa....",
        "......al.al.....",
        "......al.al.....",
        ".....lll.lll....");

    /// <summary>Waddling, legs apart.</summary>
    internal static readonly PixelForma Andar1 = new(-8, -14,
        "..........aaa...",
        ".........abbca..",
        ".........abmbdda",
        "..........aeaa..",
        "...aaaaaaaaffa..",
        "..aiiiiiiiiiffa.",
        ".akiiijjjjiigfa.",
        ".akggggggggggfa.",
        "..aghhhhhhhhga..",
        "...annnnnnnna...",
        "....aaaaaaaa....",
        ".....al...al....",
        "....al.....al...",
        "...lll.....lll..");

    /// <summary>Waddling, legs together.</summary>
    internal static readonly PixelForma Andar2 = new(-8, -14,
        "..........aaa...",
        ".........abbca..",
        ".........abmbdda",
        "..........aeaa..",
        "...aaaaaaaaffa..",
        "..aiiiiiiiiiffa.",
        ".akiiijjjjiigfa.",
        ".akggggggggggfa.",
        "..aghhhhhhhhga..",
        "...annnnnnnna...",
        "....aaaaaaaa....",
        "......al.al.....",
        "......al.al.....",
        ".....lll.lll....");

    /// <summary>Head down at the reeds, tail up.</summary>
    internal static readonly PixelForma Comendo = new(-8, -9,
        "..aa............",
        ".akaaaaaaaa.....",
        ".akiiiiiiiiia...",
        "..aiiijjjjiigaa.",
        "..aggggggggggfa.",
        "...ahhhhhhhhfbba",
        "....annnnnnabmba",
        "......al.al.add.",
        ".....lll.lll....");

    /// <summary>On the water: the body of the walk without the legs (it sinks to the water line).</summary>
    internal static readonly PixelForma Nado = new(-8, -11,
        "..........aaa...",
        ".........abbca..",
        ".........abmbdda",
        "..........aeaa..",
        "...aaaaaaaaffa..",
        "..aiiiiiiiiiffa.",
        ".akiiijjjjiigfa.",
        ".akggggggggggfa.",
        "..aghhhhhhhhga..",
        "...annnnnnnna...",
        "....aaaaaaaa....");

    /// <summary>Going under: the tail up, the head already in the water.</summary>
    internal static readonly PixelForma Mergulho = new(-8, -6,
        "......aa........",
        ".....akka.......",
        "....akiiia......",
        "...akiijjia.....",
        "...aggggggga....",
        "....annnnna.....");

    /// <summary>Flying, wings up.</summary>
    internal static readonly PixelForma Voo1 = new(-8, -9,
        "....aaa.........",
        "...aiiia........",
        "...aijjia.......",
        "....aiiia...aaa.",
        "aa..aaiiaaaabbca",
        "akaaiggggggfabmd",
        ".akgggggggggfadd",
        "..aahhhhhhhhaaa.",
        "....aaaaaaaa....");

    /// <summary>Flying, wings down.</summary>
    internal static readonly PixelForma Voo2 = new(-8, -8,
        "............aaa.",
        "aa..aaaaaaaaabca",
        "akaaiggggggfabmd",
        ".akgggggggggfadd",
        "..aahiiiihhhaaa.",
        "....aijjia......",
        "....aiiia.......",
        ".....aaa........");

    /// <summary>The map a pose uses at a moment (the walk and the flight alternate two frames).</summary>
    internal static PixelForma? FormaDe(PatoFase f, float t) => f switch
    {
        PatoFase.Repouso => Repouso,
        PatoFase.Dormindo => Dormindo,
        PatoFase.Comendo => Comendo,
        PatoFase.Alerta => Alerta,
        PatoFase.Andando => Mathf.PosMod(t * 6f, 2) < 1 ? Andar1 : Andar2,
        PatoFase.Nadando => Nado,
        PatoFase.Mergulho => Mergulho,
        PatoFase.Voando => Mathf.PosMod(t * 9f, 2) < 1 ? Voo1 : Voo2,
        _ => null,
    };

    /// <summary>Draws the duck on <paramref name="c"/> in <paramref name="p"/>.</summary>
    public static void Draw(CanvasItem c, in PatoPose p)
    {
        if (p.Fase == PatoFase.Submerso) return;
        var forma = FormaDe(p.Fase, p.T);
        if (forma == null) return;
        int lado = p.Lado < 0 ? -1 : 1;
        var pal = p.Jade ? PaletaJade : Paleta;
        if (p.Fase == PatoFase.Dormindo && p.Afunda <= 0)
        {
            // T13: the slow breath (the body one pixel fuller on the in-breath) and a faint z now and then
            Sombra(c, 0);
            float br = SonoArt.Inspira(p.T, p.Sono, p.Fase0);
            forma.Pintar(c, pal, lado, 0, 0, sy: 1 + 0.1f * br, flash: p.Flash);
            SonoArt.Zzz(c, new Vector2(lado * 1, -13), p.T, p.Sono, lado, p.Fase0);
            return;
        }
        if (p.Afunda <= 0)
        {
            Sombra(c, p.Altura);
            float bob = p.Fase == PatoFase.Andando ? Mathf.Round(Mathf.Abs(Mathf.Sin(p.T * 12f))) : 0;
            forma.Pintar(c, pal, lado, 0, -Mathf.Round(p.Altura) - bob, flash: p.Flash);
            return;
        }
        // in the water: the body sinks by Afunda and is cut at the surface (y = 0); the light line where it meets the water
        float bobW = Mathf.Round(Mathf.Sin(p.T * 2.4f) * 0.6f);
        float dy = Mathf.Round(p.Afunda) + bobW;
        forma.Pintar(c, pal, lado, 0, dy, flash: p.Flash, corte: 0);
        float w = p.Fase == PatoFase.Mergulho ? 8 : 12;
        c.DrawRect(new Rect2(-w / 2 - (lado > 0 ? 1 : -1), 0, w, 1), new Color(LinhaDagua, 0.75f));
        if (p.Esteira)
        {
            // the wake: two short lines opening behind it, fading
            float back = -lado;
            for (int i = 1; i <= 3; i++)
            {
                float a = 0.55f - i * 0.15f;
                c.DrawRect(new Rect2(back * (7 + i * 2) - (back < 0 ? 2 : 0), -1 + i * 0.5f - 1, 2, 1), new Color(Esteira, a));
                c.DrawRect(new Rect2(back * (7 + i * 2) - (back < 0 ? 2 : 0), 1 + i, 2, 1), new Color(Esteira, a));
            }
        }
    }

    /// <summary>The shadow under the feet: full on the ground, smaller and lighter in the air.</summary>
    public static void Sombra(CanvasItem c, float altura)
    {
        float k = Mathf.Clamp(1 - altura / 60f, 0.35f, 1);
        float w = Mathf.Round(12 * k);
        c.DrawRect(new Rect2(-w / 2, -1, w, 3), new Color(SombraCor, SombraCor.A * k));
    }

    /// <summary>A bubble of a diving duck (drawn by its flock on the water): a small ring with a light dot.</summary>
    public static void Bolha(CanvasItem c, Vector2 at, float vida)
    {
        float a = Mathf.Clamp(vida * 1.6f, 0, 1);
        c.DrawRect(new Rect2(at.Round() - Vector2.One, new Vector2(2, 2)), new Color(LinhaDagua, 0.55f * a));
        c.DrawRect(new Rect2(at.Round() - Vector2.One, Vector2.One), new Color(1, 1, 1, 0.8f * a));
    }
}
