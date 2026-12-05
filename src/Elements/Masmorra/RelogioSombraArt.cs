using Godot;

namespace SpiritOfMurin.Elements;

/// <summary>T12b: what the shadow clock shows now.</summary>
public struct RelogioSombraEstado
{
    /// <summary>The shadow's angle (radians), length (px) and sun (0 → 1).</summary>
    public float Angulo, Comprimento, Sol;
    /// <summary>The marks' angles (radians), five.</summary>
    public float[] Marcas;
    /// <summary>The dial's radius and the marks' radius (px).</summary>
    public float Raio, RaioMarcas;
    /// <summary>The mark lit by a try (−1 none), and the try's fading (1 → 0).</summary>
    public int MarcaAcesa;
    /// <summary>The try's fading (1 just tried → 0).</summary>
    public float Brilho;
    /// <summary>True when the shadow's tip shines (a near try).</summary>
    public bool Ponta;
}

/// <summary>
/// T12b — gate 2 of the Masmorra do Sulco, the shadow clock under the light shaft: a disc of daylight on the floor (a faint
/// blue one by night), five marks carved on its lower arc (wave, leaf, bird, flame, fish), the pillar's shadow walking with
/// the hour of the game — long and to the left in the morning, short at noon, to the right in the afternoon, none at night —
/// and the smooth door with one of the five marks carved on it. The pillar itself is drawn by <see cref="Pilar"/> (it stands
/// in the y-sorted layer). Dial centre at (0, 0). Numbers in <c>masmorra_do_sulco.json → gates.sombra</c>.
/// </summary>
public static class RelogioSombraArt
{
    /// <summary>Colours.</summary>
    public static readonly Color Dia = new("#fff1c8"), Noite = new("#8fc6ff"), Marca = new("#4a443a"), Sol = new("#ffcf6a"), SombraC = new("#0a0a12"),
        Pedra = new("#7d7465"), PedraClara = new("#a39886"), PedraEscura = new("#5f574c"), PortaC = new("#6d665a"), PortaBorda = new("#93897a");

    /// <summary>One of the five glyphs (0 wave, 1 leaf, 2 bird, 3 flame, 4 fish) centred at <paramref name="at"/>.</summary>
    public static void Glifo(CanvasItem c, Vector2 at, int i, Color col)
    {
        void P(float x, float y, float w, float h) => c.DrawRect(new Rect2(at.X + x, at.Y + y, w, h), col);
        switch (i)
        {
            case 0: P(-3, 0, 2, 1); P(-1, -1, 2, 1); P(1, 0, 2, 1); P(3, -1, 2, 1); break;
            case 1: P(-1, -3, 2, 6); P(-3, -1, 2, 2); P(1, -2, 2, 2); break;
            case 2: P(-4, -2, 3, 1); P(-1, -1, 2, 2); P(1, -2, 3, 1); break;
            case 3: P(-1, -3, 2, 2); P(-2, -1, 4, 3); break;
            default: P(-3, -1, 5, 2); P(2, -2, 2, 4); break;
        }
    }

    /// <summary>The disc, the marks and the shadow.</summary>
    public static void Disco(CanvasItem c, RelogioSombraEstado e)
    {
        c.DrawCircle(Vector2.Zero, e.Raio, e.Sol > 0 ? new Color(Dia, 0.12f + 0.18f * e.Sol) : new Color(Noite, 0.08f));
        c.DrawArc(Vector2.Zero, e.Raio, 0, Mathf.Tau, 48, new Color(Dia, 0.2f * e.Sol + 0.05f), 1);
        for (int i = 0; i < (e.Marcas?.Length ?? 0); i++)
        {
            float a = e.Marcas![i];
            var at = new Vector2(Mathf.Cos(a) * e.RaioMarcas, Mathf.Sin(a) * e.RaioMarcas * 0.75f);
            float glow = e.MarcaAcesa == i ? 0.4f + 0.6f * e.Brilho : 0;
            Glifo(c, at, i, glow > 0 ? new Color(Sol, glow) : Marca);
        }
        if (e.Sol <= 0.05f) return;
        var tip = new Vector2(Mathf.Cos(e.Angulo) * e.Comprimento, Mathf.Sin(e.Angulo) * e.Comprimento * 0.75f);
        c.DrawLine(Vector2.Zero, tip, new Color(SombraC, 0.55f * e.Sol), 6);
        c.DrawCircle(tip, 3, new Color(SombraC, 0.6f * e.Sol));
        if (e.Ponta) c.DrawCircle(tip, 3, new Color(Sol, 0.5f * e.Brilho));
    }

    /// <summary>The pillar (feet at (0, 0)).</summary>
    public static void Pilar(CanvasItem c)
    {
        c.DrawRect(new Rect2(-5, -30, 10, 30), Pedra);
        c.DrawRect(new Rect2(-5, -30, 2, 30), PedraClara);
        c.DrawRect(new Rect2(3, -30, 2, 30), PedraEscura);
        c.DrawRect(new Rect2(-6, -32, 12, 3), PedraClara);
    }

    /// <summary>
    /// The smooth door across the way (<paramref name="size"/>, centred), with the carved mark <paramref name="marca"/>:
    /// lit on a try (<paramref name="brilho"/>), trembling on a near one, sliding up into the wall when open (0 → 1).
    /// </summary>
    public static void Porta(CanvasItem c, Vector2 size, int marca, float brilho, bool treme, float aberta, float t)
    {
        var r = new Rect2(-size / 2, size);
        c.DrawRect(r, MasmorraArt.Junta);
        if (aberta >= 1) return;
        float shake = treme ? Mathf.Round(Mathf.Sin(t * 60) * brilho) : 0, h = r.Size.Y * (1 - aberta);
        c.DrawRect(new Rect2(r.Position.X + shake, r.Position.Y, r.Size.X, h), PortaC);
        c.DrawRect(new Rect2(r.Position.X + shake, r.Position.Y, r.Size.X, 1), PortaBorda);
        if (h > 8) Glifo(c, new Vector2(shake, r.Position.Y + h / 2), marca, brilho > 0 && !treme ? new Color(Sol, 0.4f + 0.6f * brilho) : Marca);
    }
}
