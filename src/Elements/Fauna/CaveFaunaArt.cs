using System.Collections.Generic;
using Godot;

namespace SpiritOfMurin.Elements;

/// <summary>T11: the phase a cave creature's drawing shows.</summary>
public enum CaveFase
{
    /// <summary>At rest (a bat hangs from the ceiling).</summary>
    Repouso,
    /// <summary>It noticed you: head up, turned to you.</summary>
    Percepcao,
    /// <summary>The warning: the body tells the attack, the eyes shine.</summary>
    Aviso,
    /// <summary>The attack.</summary>
    Ataque,
    /// <summary>The opening: off balance, turned away.</summary>
    Recuperacao,
}

/// <summary>T11: what a cave creature's drawing needs this frame.</summary>
public struct CaveFaunaPose
{
    /// <summary>The phase.</summary>
    public CaveFase Fase;
    /// <summary>1 facing right, -1 left.</summary>
    public int Lado;
    /// <summary>Its own clock (s), for the walk and the wings.</summary>
    public float T;
    /// <summary>0-1 through the phase (the warning grows, the opening ends).</summary>
    public float Progresso;
    /// <summary>The white of a hit (0-1).</summary>
    public float Flash;
    /// <summary>True while walking (a small bob).</summary>
    public bool Andando;
    /// <summary>Height above the ground (px): the bats fly.</summary>
    public float Altura;
}

/// <summary>
/// T11 — the drawing of a cave creature: one pixel map per phase (a letter per colour of <see cref="Paleta"/>), facing right,
/// origin at the feet; a shadow; the eyes (the letter <see cref="Olho"/>) shine during the warning so the body and its
/// direction read in the dark. One class per species (<see cref="TexugoArt"/>, <see cref="AranhaArt"/>…), registered in
/// <see cref="CaveFaunaArts"/>; the board (<c>tools/pranchas/prancha_caverna.py</c>) reads the same maps.
/// </summary>
public abstract class CaveFaunaArt
{
    /// <summary>The colours, one per letter (a, b, c…).</summary>
    public abstract string[] Paleta { get; }
    /// <summary>The index of the eye's letter (it shines during the warning).</summary>
    public virtual int Olho => 6;
    /// <summary>The eye's colour during the warning.</summary>
    public virtual string OlhoAceso => "#fff2a0";
    /// <summary>Half width of the shadow (px).</summary>
    public virtual float Sombra => 8;

    internal abstract PixelForma Forma(in CaveFaunaPose p);

    private Color[]? _cores, _acesos;
    private Color[] Cores => _cores ??= System.Array.ConvertAll(Paleta, c => new Color(c));
    private Color[] Acesos { get { if (_acesos == null) { _acesos = (Color[])Cores.Clone(); _acesos[Olho] = new Color(OlhoAceso); } return _acesos; } }

    /// <summary>Draws the creature in its pose on <paramref name="c"/> (origin at the feet).</summary>
    public virtual void Draw(CanvasItem c, in CaveFaunaPose p)
    {
        float sh = Sombra * (p.Altura > 0 ? 0.6f : 1);
        c.DrawRect(new Rect2(-sh, -1, sh * 2, 3), new Color(0, 0, 0, p.Altura > 0 ? 0.18f : 0.32f));
        float bob = p.Andando ? Mathf.Round(Mathf.Abs(Mathf.Sin(p.T * 10)) * -1) : 0;
        var pal = p.Fase is CaveFase.Aviso or CaveFase.Ataque ? Acesos : Cores;
        Forma(p).Pintar(c, pal, p.Lado, 0, bob - Mathf.Round(p.Altura), flash: p.Flash);
        if (p.Fase == CaveFase.Recuperacao && p.Altura <= 0) Poeira(c, p);
    }

    /// <summary>The dust of an attack that skidded to a stop (the opening).</summary>
    protected static void Poeira(CanvasItem c, in CaveFaunaPose p)
    {
        float k = 1 - p.Progresso;
        if (k <= 0.05f) return;
        var dust = new Color("#9a958a", 0.55f * k);
        for (int i = 0; i < 4; i++)
            c.DrawRect(new Rect2(Mathf.Round(-p.Lado * (6 + i * 4) - 1), Mathf.Round(-2 - (i % 2) * 2 - (1 - k) * 3), 2, 2), dust);
    }
}

/// <summary>T11: the cave creatures' drawings by art id (<c>species.&lt;id&gt;.art</c> in <c>caverna.json</c>).</summary>
public static class CaveFaunaArts
{
    private static readonly Dictionary<string, CaveFaunaArt> Arts = new()
    {
        ["texugo"] = new TexugoArt(),
        ["aranha"] = new AranhaArt(),
        ["urso"] = new UrsoArt(),
        ["lobo_caverna"] = new LoboCavernaArt(),
        ["morcego"] = new MorcegoArt(),
    };

    /// <summary>The drawing for an art id (the badger's when unknown).</summary>
    public static CaveFaunaArt Get(string art) => Arts.TryGetValue(art, out var a) ? a : Arts["texugo"];

    /// <summary>The registered ids.</summary>
    public static IEnumerable<string> Ids => Arts.Keys;
}
