using Godot;

namespace SpiritOfMurin.Characters.Visual.Roupas;

/// <summary>
/// What the models 02 to 10 of the swordsman share (see <see cref="HeroiModelos"/>): the three views (front, back, profile), the skirt, and the arms' extras. A model is one
/// small class that fills the three views with the drawing of its coat; <see cref="Heroi01Camada"/> is the first and stands alone. None of these classes has a public
/// constructor, so none is in the registry (<see cref="CamadasRoupa"/>): they are reached only through <see cref="HeroiModelos.Camada"/>.
/// <b>The three-quarter turn</b> drops the tunic's columns x = −4 and x = 3 (<c>DollBody.Turn</c>): a model keeps its unique details off those two columns where it can.
/// </summary>
public abstract class HeroiCamadaBase : ICamadaRoupa
{
    /// <summary>Ties the layer to its art id (never an item's).</summary>
    protected HeroiCamadaBase(string id) => Id = id;

    /// <inheritdoc />
    public string Id { get; }

    /// <inheritdoc />
    public DollSlot Slot => DollSlot.Corpo;

    /// <inheritdoc />
    public virtual uint Borda(in ItemPalette pal) => 0; // the trim is sewn into the cloth: no rim

    /// <inheritdoc />
    public abstract DollLook Vestir(in DollLook look, in ItemPalette pal);

    /// <inheritdoc />
    public void Pintar(PixelBuffer b, in DollSpec spec, in DollBodyAnchors a, in ItemPalette pal)
    {
        switch (a.View)
        {
            case DollView.Front: Frente(b, a, pal); break;
            case DollView.Back: Costas(b, a, pal); break;
            default: Perfil(b, a, pal); break;
        }
        Saia(b, a, pal);
        RoupaPincel.Brilhar(b, pal, a.View == DollView.Back ? 0 : -3, a.ShoulderY + 3);
    }

    /// <summary>The chest and the collar from the front.</summary>
    protected abstract void Frente(PixelBuffer b, in DollBodyAnchors a, in ItemPalette pal);

    /// <summary>The back.</summary>
    protected abstract void Costas(PixelBuffer b, in DollBodyAnchors a, in ItemPalette pal);

    /// <summary>The side, facing right.</summary>
    protected abstract void Perfil(PixelBuffer b, in DollBodyAnchors a, in ItemPalette pal);

    /// <summary>The skirt and the hem (painted after the three views).</summary>
    protected abstract void Saia(PixelBuffer b, in DollBodyAnchors a, in ItemPalette pal);

    /// <inheritdoc />
    public virtual void PintarBraco(PixelPainter p, in DollLook look, Vector2 shoulder, Vector2 hand, bool far) { }
}

/// <summary>The little brushes the models share.</summary>
internal static class HeroiPincel
{
    /// <summary>The four tones of 0xRRGGBB.</summary>
    public static Tone T(int rgb) => Tone.Of(Tone.Rgb(rgb));

    /// <summary>
    /// A skirt of <paramref name="rows"/> rows under the tunic (over the legs' tops): the first row in shade (it sits under the belt), the lower rows flaring by
    /// <paramref name="flare"/> px each side, an optional hem colour on the last row, and a slit (<paramref name="fenda"/> rows tall, from the bottom) that shows the legs.
    /// </summary>
    public static void Saia(PixelBuffer b, in DollBodyAnchors a, in Tone cloth, int rows, uint hem, int flare, int fenda)
    {
        bool side = a.View == DollView.Side;
        int y0 = a.HemY + 1;
        for (int i = 0; i < rows; i++)
        {
            int fl = flare > 0 && i >= rows - 3 ? flare : 0;
            int x0 = a.TorsoLeft - fl, w = a.TorsoWidth + 2 * fl, y = y0 + i;
            b.Rect(x0, y, w, 1, i == 0 ? cloth.Shade : cloth.Base);
            if (i > 0) b.Set(x0, y, cloth.Light);
            b.Set(x0 + w - 1, y, cloth.Shade);
            if (hem != 0 && i == rows - 1) b.Rect(x0, y, w, 1, hem);
        }
        if (fenda > 0 && !side)
        {
            int cx = a.View == DollView.Back ? -1 : 0;
            for (int i = rows - fenda; i < rows; i++) { b.Set(cx, y0 + i, 0); }
        }
    }

    /// <summary>A diagonal of <paramref name="n"/> pixels from (<paramref name="x"/>, <paramref name="y"/>), moving <paramref name="dx"/> (±1) a row.</summary>
    public static void Diag(PixelBuffer b, int x, int y, int dx, int n, uint c)
    {
        for (int i = 0; i < n; i++) b.Set(x + dx * i, y + i, c);
    }

    /// <summary>A shoulder cap on the live arm (lit on top); the far arm is a little darker.</summary>
    public static void Ombro(PixelPainter p, Vector2 s, bool far, in Tone t, int w, int h)
    {
        uint bc = far ? Tone.Mix(t.Base, t.Dark, 0.3f) : t.Base, lc = far ? Tone.Mix(t.Light, t.Dark, 0.3f) : t.Light, sc = far ? Tone.Mix(t.Shade, t.Dark, 0.3f) : t.Shade;
        float x = s.X - w / 2f, y = s.Y - 1;
        p.Rect(x, y, w, h, DollArms.Col(bc));
        p.Rect(x, y, w, 1, DollArms.Col(lc));
        if (h >= 3) p.Rect(x, y + h - 1, w, 1, DollArms.Col(sc));
    }

    /// <summary>A bracer of <paramref name="rows"/> rows on the forearm, above the cuff.</summary>
    public static void Braceira(PixelPainter p, Vector2 hand, bool far, in Tone t, int rows = 2)
    {
        uint bc = far ? Tone.Mix(t.Base, t.Dark, 0.3f) : t.Base, lc = far ? Tone.Mix(t.Light, t.Dark, 0.3f) : t.Light;
        p.Rect(hand.X - 1, hand.Y - 2 - rows, 4, rows, DollArms.Col(bc));
        p.Rect(hand.X - 1, hand.Y - 2 - rows, 4, 1, DollArms.Col(lc));
    }
}

/// <summary>Model 02, "Andarilho cinzento": a grey robe with a crossed cream collar, a wide leather belt, a burlap shawl with fringe over one shoulder, grey bracers.</summary>
public sealed class Heroi02Camada : HeroiCamadaBase
{
    private static readonly uint Cinza = Tone.Rgb(0x868A92), Couro = Tone.Rgb(0x6B4A2E);

    /// <summary>The one instance.</summary>
    public static readonly Heroi02Camada Instance = new();
    private Heroi02Camada() : base("_heroi02") { }

    /// <inheritdoc />
    public override DollLook Vestir(in DollLook look, in ItemPalette pal) =>
        look with { Shirt = Cinza, Vest = 0, VestStyle = VestStyle.Fur, Sash = Couro, Trim = RoupaPincel.Acento(pal, Tone.Rgb(0xA8864A)) };

    private static void Cinto(PixelBuffer b, in DollBodyAnchors a, in Tone cu)
    {
        b.Rect(a.TorsoLeft, a.WaistY - 1, a.TorsoWidth, 1, cu.Base);
        b.Rect(a.TorsoLeft, a.WaistY + 3, a.TorsoWidth, 1, cu.Shade);
    }

    private static void Xale(PixelBuffer b, int x, int top, int w, in Tone es)
    {
        RoupaPincel.Bloco(b, x, top, w, 4, es);
        b.Set(x + 1, top + 1, es.Shade); b.Set(x + 2, top + 2, es.Light); // the weave
        for (int i = 0; i < w; i++) if (i != 2) b.Set(x + i, top + 4, i % 2 == 0 ? es.Shade : es.Base); // the fringe
        b.Set(x, top + 5, es.Dark); if (w > 3) b.Set(x + 3, top + 5, es.Dark);
    }

    /// <inheritdoc />
    protected override void Frente(PixelBuffer b, in DollBodyAnchors a, in ItemPalette pal)
    {
        int T = a.ShoulderY, W = a.WaistY;
        var g = HeroiPincel.T(0x868A92); var cr = HeroiPincel.T(0xE8DEC4); var es = HeroiPincel.T(0xB89B68); var cu = Tone.Of(Couro);
        b.Rect(-3, T, 2, 1, cr.Base); b.Rect(1, T, 2, 1, cr.Base);
        // the crossed collar: the left lapel over the right
        b.Set(2, T + 1, g.Shade); b.Set(1, T + 2, g.Shade); b.Set(0, T + 3, g.Shade);
        b.Set(-3, T + 1, g.Shade); b.Set(-2, T + 2, g.Shade); b.Set(-1, T + 3, g.Shade); b.Set(0, T + 4, g.Shade);
        b.Set(-2, T + 1, cr.Base); b.Set(-1, T + 2, cr.Base); b.Set(0, T + 3, cr.Light);
        b.Set(1, T + 1, cr.Shade); b.Set(0, T + 2, cr.Shade);
        b.Rect(0, T + 5, 1, W - T - 6, g.Shade);
        Xale(b, -6, T, 4, es);
        Cinto(b, a, cu);
    }

    /// <inheritdoc />
    protected override void Costas(PixelBuffer b, in DollBodyAnchors a, in ItemPalette pal)
    {
        int T = a.ShoulderY, W = a.WaistY;
        var g = HeroiPincel.T(0x868A92); var cr = HeroiPincel.T(0xE8DEC4); var es = HeroiPincel.T(0xB89B68);
        b.Rect(-3, T, 6, 1, cr.Shade);
        b.Rect(-1, T + 2, 1, W - T - 3, g.Shade);
        Xale(b, -6, T, 4, es);
        Cinto(b, a, Tone.Of(Couro));
    }

    /// <inheritdoc />
    protected override void Perfil(PixelBuffer b, in DollBodyAnchors a, in ItemPalette pal)
    {
        int T = a.ShoulderY, W = a.WaistY;
        var g = HeroiPincel.T(0x868A92); var cr = HeroiPincel.T(0xE8DEC4); var es = HeroiPincel.T(0xB89B68);
        b.Set(2, T, cr.Base); b.Set(3, T + 1, cr.Base); b.Rect(2, T + 1, 1, 3, g.Shade); b.Set(3, T + 2, g.Shade);
        Xale(b, -3, T, 4, es);
        Cinto(b, a, Tone.Of(Couro));
    }

    /// <inheritdoc />
    protected override void Saia(PixelBuffer b, in DollBodyAnchors a, in ItemPalette pal)
    {
        var g = HeroiPincel.T(0x868A92);
        HeroiPincel.Saia(b, a, g, 2, g.Dark, 0, 0);
    }

    /// <inheritdoc />
    public override void PintarBraco(PixelPainter p, in DollLook look, Vector2 shoulder, Vector2 hand, bool far) =>
        HeroiPincel.Braceira(p, hand, far, HeroiPincel.T(0xA8ABB2), 2);
}

/// <summary>Model 03, "Discípulo jade": a green sleeveless over-robe lined in cream over a long cream skirt, puffy cream sleeves, a belt with a pouch, green bracers.</summary>
public sealed class Heroi03Camada : HeroiCamadaBase
{
    private static readonly uint Creme = Tone.Rgb(0xF0E8D0), Couro = Tone.Rgb(0x7A5530);

    /// <summary>The one instance.</summary>
    public static readonly Heroi03Camada Instance = new();
    private Heroi03Camada() : base("_heroi03") { }

    /// <inheritdoc />
    public override DollLook Vestir(in DollLook look, in ItemPalette pal) =>
        look with { Shirt = Creme, Vest = 0, VestStyle = VestStyle.Fur, Sash = Couro, Trim = RoupaPincel.Acento(pal, Tone.Rgb(0xB08A4A)) };

    private static Tone Verde => HeroiPincel.T(0x4F8A5C);

    /// <inheritdoc />
    protected override void Frente(PixelBuffer b, in DollBodyAnchors a, in ItemPalette pal)
    {
        int T = a.ShoulderY, W = a.WaistY, H = a.HemY;
        var gn = Verde; var cm = Tone.Of(Creme); var tan = HeroiPincel.T(0x9A7648);
        RoupaPincel.Bloco(b, -6, T, 4, H - T + 1, gn); RoupaPincel.Bloco(b, 2, T, 4, H - T + 1, gn);
        b.Set(-6, T, 0); b.Set(5, T, 0);
        b.Rect(-3, T + 1, 1, H - T, cm.Base); b.Rect(2, T + 1, 1, H - T, cm.Base); // the lining shows along the opening
        b.Set(-3, T, gn.Light); b.Set(2, T, gn.Light);
        RoupaPincel.Bloco(b, 3, W + 3, 3, 3, tan); b.Set(4, W + 3, tan.Dark); // the pouch on the belt
    }

    /// <inheritdoc />
    protected override void Costas(PixelBuffer b, in DollBodyAnchors a, in ItemPalette pal)
    {
        int T = a.ShoulderY, H = a.HemY;
        var gn = Verde; var cm = Tone.Of(Creme);
        RoupaPincel.Bloco(b, -6, T, 12, H - T + 1, gn);
        b.Set(-6, T, 0); b.Set(5, T, 0);
        b.Rect(-1, T + 2, 1, H - T - 2, gn.Shade);
        b.Rect(-2, T, 4, 1, cm.Base);
    }

    /// <inheritdoc />
    protected override void Perfil(PixelBuffer b, in DollBodyAnchors a, in ItemPalette pal)
    {
        int T = a.ShoulderY, W = a.WaistY, H = a.HemY;
        var gn = Verde; var cm = Tone.Of(Creme); var tan = HeroiPincel.T(0x9A7648);
        RoupaPincel.Bloco(b, -4, T, 8, H - T + 1, gn);
        b.Rect(3, T + 1, 1, H - T, cm.Base);
        RoupaPincel.Bloco(b, 0, W + 3, 3, 3, tan);
    }

    /// <inheritdoc />
    protected override void Saia(PixelBuffer b, in DollBodyAnchors a, in ItemPalette pal)
    {
        var cm = Tone.Of(Creme); var gn = Verde;
        HeroiPincel.Saia(b, a, cm, 5, gn.Base, 1, 3);
        int y0 = a.HemY + 1;
        for (int i = 0; i < 3; i++) // the over-robe's skirts, over the cream
        {
            int fl = i >= 2 ? 1 : 0;
            if (a.View == DollView.Front) { b.Rect(-6 - fl, y0 + i, 4 + fl, 1, i == 0 ? gn.Shade : gn.Base); b.Rect(2, y0 + i, 4 + fl, 1, i == 0 ? gn.Shade : gn.Base); }
            else b.Rect(a.TorsoLeft - fl, y0 + i, a.TorsoWidth + 2 * fl, 1, i == 0 ? gn.Shade : gn.Base);
        }
    }

    /// <inheritdoc />
    public override void PintarBraco(PixelPainter p, in DollLook look, Vector2 shoulder, Vector2 hand, bool far)
    {
        var cm = Tone.Of(Creme);
        HeroiPincel.Ombro(p, shoulder, far, cm, 6, 4); // the puffed sleeve
        HeroiPincel.Braceira(p, hand, far, Verde, 2);
    }
}

/// <summary>Model 04, "Guerreiro grená": a maroon tunic with lamellar chest armour, a grey plate pauldron, a black scarf and a torn black strip at the hip.</summary>
public sealed class Heroi04Camada : HeroiCamadaBase
{
    private static readonly uint Grena = Tone.Rgb(0x7A2A30), Couro = Tone.Rgb(0x2C2420);

    /// <summary>The one instance.</summary>
    public static readonly Heroi04Camada Instance = new();
    private Heroi04Camada() : base("_heroi04") { }

    /// <inheritdoc />
    public override DollLook Vestir(in DollLook look, in ItemPalette pal) =>
        look with { Shirt = Grena, Vest = 0, VestStyle = VestStyle.Fur, Sash = Couro, Trim = RoupaPincel.Acento(pal, Tone.Rgb(0x8A8C96)) };

    private static void Laminas(PixelBuffer b, int x, int top, int w, int h, in Tone st)
    {
        RoupaPincel.Bloco(b, x, top, w, h, st);
        for (int y = top + 2; y < top + h - 1; y += 2) b.Rect(x, y, w, 1, st.Dark);          // the rows of plates
        for (int y = top + 1; y < top + h - 1; y += 2)
            for (int i = 1 + (y / 2) % 2; i < w - 1; i += 3) b.Set(x + i, y, st.Shade);      // the lacing, in brick
    }

    private static void Cachecol(PixelBuffer b, int T, bool front, bool side)
    {
        var bk = HeroiPincel.T(0x1E1D24);
        if (side) { b.Rect(-3, T - 1, 6, 3, bk.Base); b.Rect(-3, T - 1, 6, 1, bk.Light); b.Rect(-5, T + 2, 2, 5, bk.Base); b.Rect(-5, T + 6, 2, 1, bk.Shade); return; }
        b.Rect(-3, T - 1, 6, 1, bk.Base); b.Rect(-5, T, 10, 2, bk.Base); b.Rect(-5, T, 10, 1, bk.Light);
        if (front) b.Rect(-1, T, 2, 2, 0); // the neck's V stays open
        b.Rect(-5, T + 2, 3, 4, bk.Base); b.Rect(-5, T + 5, 3, 1, bk.Shade); b.Set(-4, T + 6, bk.Shade); // the scarf's tail
    }

    /// <inheritdoc />
    protected override void Frente(PixelBuffer b, in DollBodyAnchors a, in ItemPalette pal)
    {
        int T = a.ShoulderY, W = a.WaistY;
        Laminas(b, -5, T + 2, 10, W - T - 2, HeroiPincel.T(0x5E616C));
        Cachecol(b, T, true, false);
    }

    /// <inheritdoc />
    protected override void Costas(PixelBuffer b, in DollBodyAnchors a, in ItemPalette pal)
    {
        int T = a.ShoulderY, W = a.WaistY;
        Laminas(b, -5, T + 2, 10, W - T - 2, HeroiPincel.T(0x5E616C));
        Cachecol(b, T, false, false);
    }

    /// <inheritdoc />
    protected override void Perfil(PixelBuffer b, in DollBodyAnchors a, in ItemPalette pal)
    {
        int T = a.ShoulderY, W = a.WaistY;
        Laminas(b, -3, T + 2, 7, W - T - 2, HeroiPincel.T(0x5E616C));
        Cachecol(b, T, false, true);
    }

    /// <inheritdoc />
    protected override void Saia(PixelBuffer b, in DollBodyAnchors a, in ItemPalette pal)
    {
        var mr = Tone.Of(Grena); var bk = HeroiPincel.T(0x1E1D24);
        HeroiPincel.Saia(b, a, mr, 2, mr.Dark, 0, 0);
        int y0 = a.HemY - 2;
        if (a.View == DollView.Front) // the torn strip at the left hip
        {
            b.Rect(-6, y0, 2, 5, bk.Base); b.Rect(-6, y0, 2, 1, bk.Light); b.Set(-6, y0 + 5, bk.Shade); b.Set(-5, y0 + 4, 0);
        }
        else if (a.View == DollView.Back) { b.Rect(3, y0, 2, 5, bk.Base); b.Set(4, y0 + 5, bk.Shade); }
        else { b.Rect(-1, y0, 2, 5, bk.Base); b.Set(0, y0 + 5, bk.Shade); }
    }

    /// <inheritdoc />
    public override void PintarBraco(PixelPainter p, in DollLook look, Vector2 shoulder, Vector2 hand, bool far)
    {
        var st = HeroiPincel.T(0x8E919C);
        if (far) HeroiPincel.Ombro(p, shoulder, true, st, 4, 3); else HeroiPincel.Ombro(p, shoulder, false, st, 6, 4);
        HeroiPincel.Braceira(p, hand, far, HeroiPincel.T(0x2A2830), 2);
    }
}

/// <summary>Model 05, "Viajante mostarda": a long mustard coat, a brown hood folded at the neck, crossed straps, a belt with a pouch, baggy black trousers, tan boots.</summary>
public sealed class Heroi05Camada : HeroiCamadaBase
{
    private static readonly uint Mostarda = Tone.Rgb(0xC99A3A), Couro = Tone.Rgb(0x3E2A1E);

    /// <summary>The one instance.</summary>
    public static readonly Heroi05Camada Instance = new();
    private Heroi05Camada() : base("_heroi05") { }

    /// <inheritdoc />
    public override DollLook Vestir(in DollLook look, in ItemPalette pal) =>
        look with { Shirt = Mostarda, Vest = 0, VestStyle = VestStyle.Fur, Sash = Couro, Trim = RoupaPincel.Acento(pal, Tone.Rgb(0x9A7A3A)) };

    private static void Tiras(PixelBuffer b, int T, int n, int x0, int x1)
    {
        var st = HeroiPincel.T(0x5A3E26);
        for (int i = 0; i < n; i++)
        {
            b.Set(x0 + i, T + 1 + i, st.Base); b.Set(x0 + i + 1, T + 1 + i, st.Shade);
            b.Set(x1 - i, T + 1 + i, st.Base); b.Set(x1 - i - 1, T + 1 + i, st.Shade);
        }
    }

    /// <inheritdoc />
    protected override void Frente(PixelBuffer b, in DollBodyAnchors a, in ItemPalette pal)
    {
        int T = a.ShoulderY, W = a.WaistY;
        var mu = Tone.Of(Mostarda); var br = HeroiPincel.T(0x6A4A2E); var tan = HeroiPincel.T(0x8A6A3E);
        b.Rect(0, T + 4, 1, W - T - 4, mu.Shade);
        Tiras(b, T, W - T - 1, -5, 4);
        b.Rect(-5, T - 1, 10, 3, br.Base); b.Rect(-4, T - 1, 8, 1, br.Light); b.Rect(-5, T + 1, 10, 1, br.Shade); // the folded hood
        b.Rect(-1, T, 2, 2, 0);
        RoupaPincel.Bloco(b, 2, W + 3, 3, 3, tan); b.Set(3, W + 3, tan.Dark);
    }

    /// <inheritdoc />
    protected override void Costas(PixelBuffer b, in DollBodyAnchors a, in ItemPalette pal)
    {
        int T = a.ShoulderY, W = a.WaistY;
        var mu = Tone.Of(Mostarda); var br = HeroiPincel.T(0x6A4A2E);
        b.Rect(-1, T + 5, 1, W - T - 5, mu.Shade);
        Tiras(b, T, W - T - 1, -5, 4);
        b.Rect(-4, T - 1, 8, 5, br.Base); b.Rect(-4, T - 1, 8, 1, br.Light); b.Rect(-4, T + 3, 8, 1, br.Shade); b.Rect(-2, T + 4, 4, 1, br.Shade); b.Rect(-1, T + 5, 2, 1, br.Dark);
    }

    /// <inheritdoc />
    protected override void Perfil(PixelBuffer b, in DollBodyAnchors a, in ItemPalette pal)
    {
        int T = a.ShoulderY, W = a.WaistY;
        var st = HeroiPincel.T(0x5A3E26); var br = HeroiPincel.T(0x6A4A2E); var tan = HeroiPincel.T(0x8A6A3E);
        for (int i = 0; i < W - T - 1; i++) { b.Set(-3 + i * 6 / (W - T - 1), T + 1 + i, st.Base); b.Set(-2 + i * 6 / (W - T - 1), T + 1 + i, st.Shade); }
        b.Rect(-4, T - 1, 7, 3, br.Base); b.Rect(-4, T - 1, 7, 1, br.Light); b.Rect(-4, T + 1, 7, 1, br.Shade); b.Rect(-5, T + 2, 3, 4, br.Shade); b.Rect(-5, T + 2, 1, 4, br.Base);
        RoupaPincel.Bloco(b, 0, W + 3, 3, 3, tan);
    }

    /// <inheritdoc />
    protected override void Saia(PixelBuffer b, in DollBodyAnchors a, in ItemPalette pal)
    {
        var mu = Tone.Of(Mostarda);
        HeroiPincel.Saia(b, a, mu, 5, mu.Shade, 0, 3);
    }

    /// <inheritdoc />
    public override void PintarBraco(PixelPainter p, in DollLook look, Vector2 shoulder, Vector2 hand, bool far) =>
        HeroiPincel.Braceira(p, hand, far, HeroiPincel.T(0x3A2E26), 2);
}

/// <summary>Model 06, "Sombra de prata": a long black coat with silver on every border, a high collar, plates on the shoulders, waves embroidered on the hem; the high ponytail is the look's (<c>CaudaLonga</c>).</summary>
public sealed class Heroi06Camada : HeroiCamadaBase
{
    private static readonly uint Negro = Tone.Rgb(0x24232C), Faixa = Tone.Rgb(0x3A3846), Prata = Tone.Rgb(0xC9CED8);

    /// <summary>The one instance.</summary>
    public static readonly Heroi06Camada Instance = new();
    private Heroi06Camada() : base("_heroi06") { }

    /// <inheritdoc />
    public override DollLook Vestir(in DollLook look, in ItemPalette pal) =>
        look with { Shirt = Negro, Vest = 0, VestStyle = VestStyle.Fur, Sash = Faixa, Trim = RoupaPincel.Acento(pal, Prata) };

    /// <inheritdoc />
    protected override void Frente(PixelBuffer b, in DollBodyAnchors a, in ItemPalette pal)
    {
        int T = a.ShoulderY, W = a.WaistY;
        var sv = Tone.Of(RoupaPincel.Acento(pal, Prata));
        b.Rect(-3, T - 2, 1, 3, sv.Base); b.Set(-3, T - 2, sv.Light);
        b.Rect(2, T - 2, 1, 3, sv.Base); b.Set(2, T - 2, sv.Light); b.Set(2, T, sv.Shade);
        b.Rect(-2, T + 2, 1, W - T - 2, sv.Shade); b.Rect(1, T + 2, 1, W - T - 2, sv.Base); // the opening's silver edges
        b.Set(-2, T + 2, sv.Light);
    }

    /// <inheritdoc />
    protected override void Costas(PixelBuffer b, in DollBodyAnchors a, in ItemPalette pal)
    {
        int T = a.ShoulderY, W = a.WaistY;
        var sv = Tone.Of(RoupaPincel.Acento(pal, Prata));
        b.Rect(-3, T - 2, 1, 3, sv.Base); b.Rect(2, T - 2, 1, 3, sv.Base);
        b.Rect(-2, T, 4, 1, sv.Base);
        b.Rect(-1, T + 2, 1, W - T - 2, sv.Shade);
        b.Set(-1, T + 5, sv.Light); b.Set(-2, T + 6, sv.Base); b.Set(0, T + 6, sv.Base); b.Set(-1, T + 7, sv.Base); // the small crest between the shoulder blades
    }

    /// <inheritdoc />
    protected override void Perfil(PixelBuffer b, in DollBodyAnchors a, in ItemPalette pal)
    {
        int T = a.ShoulderY, W = a.WaistY;
        var sv = Tone.Of(RoupaPincel.Acento(pal, Prata));
        b.Rect(-3, T - 2, 6, 1, sv.Base); b.Rect(2, T - 2, 1, 3, sv.Shade); b.Set(-3, T - 2, sv.Light);
        b.Rect(3, T, 1, W - T, sv.Base); b.Set(3, T, sv.Light);
    }

    /// <inheritdoc />
    protected override void Saia(PixelBuffer b, in DollBodyAnchors a, in ItemPalette pal)
    {
        var bk = Tone.Of(Negro); var sv = Tone.Of(RoupaPincel.Acento(pal, Prata));
        HeroiPincel.Saia(b, a, bk, 5, sv.Base, 0, 3);
        int y0 = a.HemY + 1;
        for (int x = a.TorsoLeft; x < a.TorsoLeft + a.TorsoWidth; x++) // the waves: two rows of silver crests
        {
            int k = (x - a.TorsoLeft) & 3;
            if (k == 0 || k == 3) b.Set(x, y0 + 2, sv.Shade);
            if (k == 1 || k == 2) b.Set(x, y0 + 3, sv.Shade);
        }
        if (a.View != DollView.Side) b.Set(a.View == DollView.Back ? -1 : 0, y0 + 4, 0);
    }

    /// <inheritdoc />
    public override void PintarBraco(PixelPainter p, in DollLook look, Vector2 shoulder, Vector2 hand, bool far)
    {
        var sv = Tone.Of(RoupaPincel.Acento(look.BodyPal, Prata)); var pl = HeroiPincel.T(0x3A3846);
        HeroiPincel.Ombro(p, shoulder, far, pl, 5, 3);
        p.Rect(shoulder.X - 2.5f, shoulder.Y + 1, 5, 1, DollArms.Col(far ? Tone.Mix(sv.Base, sv.Dark, 0.3f) : sv.Base));
        p.Rect(hand.X - 1, hand.Y - 4, 4, 1, DollArms.Col(far ? Tone.Mix(sv.Base, sv.Dark, 0.3f) : sv.Base));
    }
}

/// <summary>Model 07, "Sábio bege": a beige crossed robe with wide sleeves and a dark brown collar, a brown sash with draped ends, a long skirt with an embroidered hem.</summary>
public sealed class Heroi07Camada : HeroiCamadaBase
{
    private static readonly uint Bege = Tone.Rgb(0xD9C9A3), Faixa = Tone.Rgb(0x6A4A30);

    /// <summary>The one instance.</summary>
    public static readonly Heroi07Camada Instance = new();
    private Heroi07Camada() : base("_heroi07") { }

    /// <inheritdoc />
    public override DollLook Vestir(in DollLook look, in ItemPalette pal) =>
        look with { Shirt = Bege, Vest = 0, VestStyle = VestStyle.None, Sash = Faixa, Trim = RoupaPincel.Acento(pal, Tone.Rgb(0x5A3F2C)) };

    private static Tone Marrom(in ItemPalette pal) => Tone.Of(RoupaPincel.Acento(pal, Tone.Rgb(0x5A3F2C)));

    /// <inheritdoc />
    protected override void Frente(PixelBuffer b, in DollBodyAnchors a, in ItemPalette pal)
    {
        int T = a.ShoulderY, W = a.WaistY;
        var br = Marrom(pal);
        for (int i = 0; i < 6; i++) { b.Set(-3 + i, T + i, br.Base); b.Set(-3 + i, T + i + 1, br.Shade); } // the long lapel, left shoulder to the right hip
        for (int i = 0; i < 3; i++) b.Set(2 - i, T + i, br.Base);                                       // the short lapel, right shoulder to the middle
        b.Rect(2, T + 6, 1, W - T - 6, br.Base);
        b.Set(-3, T, br.Light);
    }

    /// <inheritdoc />
    protected override void Costas(PixelBuffer b, in DollBodyAnchors a, in ItemPalette pal)
    {
        int T = a.ShoulderY, W = a.WaistY;
        var br = Marrom(pal); var bg = Tone.Of(Bege);
        b.Rect(-3, T, 6, 1, br.Base); b.Rect(-2, T + 1, 4, 1, br.Shade);
        b.Rect(-1, T + 3, 1, W - T - 3, bg.Shade);
    }

    /// <inheritdoc />
    protected override void Perfil(PixelBuffer b, in DollBodyAnchors a, in ItemPalette pal)
    {
        int T = a.ShoulderY, W = a.WaistY;
        var br = Marrom(pal);
        b.Rect(-3, T - 1, 5, 1, br.Base);
        for (int i = 0; i < 4; i++) { b.Set(0 + i, T + i, br.Base); b.Set(0 + i, T + i + 1, br.Shade); }
        b.Rect(3, T + 4, 1, W - T - 4, br.Base);
    }

    /// <inheritdoc />
    protected override void Saia(PixelBuffer b, in DollBodyAnchors a, in ItemPalette pal)
    {
        var bg = Tone.Of(Bege); var br = Marrom(pal);
        HeroiPincel.Saia(b, a, bg, 6, br.Base, 1, 0);
        int y0 = a.HemY + 1, fl = 1;
        for (int x = a.TorsoLeft - fl; x < a.TorsoLeft + a.TorsoWidth + fl; x++) // the embroidered hem: a row of small brown motifs over the border
            if ((x & 3) == 0) { b.Set(x, y0 + 3, br.Base); b.Set(x, y0 + 4, br.Shade); }
    }

    /// <inheritdoc />
    public override void PintarBraco(PixelPainter p, in DollLook look, Vector2 shoulder, Vector2 hand, bool far)
    {
        var bg = Tone.Of(Bege); var br = Marrom(look.BodyPal);
        uint bc = far ? Tone.Mix(bg.Base, bg.Dark, 0.3f) : bg.Base, sc = far ? Tone.Mix(bg.Shade, bg.Dark, 0.3f) : bg.Shade, rc = far ? Tone.Mix(br.Base, br.Dark, 0.3f) : br.Base;
        // the wide sleeve: a bell that opens around the wrist, with a brown border
        p.Rect(hand.X - 3, hand.Y - 7, 7, 6, DollArms.Col(bc));
        p.Rect(hand.X - 3, hand.Y - 7, 1, 6, DollArms.Col(far ? bc : bg.Light));
        p.Rect(hand.X + 3, hand.Y - 7, 1, 6, DollArms.Col(sc));
        p.Rect(hand.X - 3, hand.Y - 2, 7, 1, DollArms.Col(rc));
    }
}

/// <summary>Model 08, "Caçador de losangos": a green quilted tunic (diamond pattern) over dark undersleeves, a brown crossed strap, big belt pouches, brown gauntlets.</summary>
public sealed class Heroi08Camada : HeroiCamadaBase
{
    private static readonly uint Escuro = Tone.Rgb(0x3A3A40), Couro = Tone.Rgb(0x5A3A22);

    /// <summary>The one instance.</summary>
    public static readonly Heroi08Camada Instance = new();
    private Heroi08Camada() : base("_heroi08") { }

    /// <inheritdoc />
    public override DollLook Vestir(in DollLook look, in ItemPalette pal) =>
        look with { Shirt = Escuro, Vest = 0, VestStyle = VestStyle.Fur, Sash = Couro, Trim = RoupaPincel.Acento(pal, Tone.Rgb(0x8A6238)) };

    private static Tone Verde => HeroiPincel.T(0x5E8A4A);

    private static void Losangos(PixelBuffer b, int x0, int y0, int w, int h, in Tone gn)
    {
        for (int y = y0; y < y0 + h; y++)
            for (int x = x0; x < x0 + w; x++)
            {
                if (((x + y) & 3) == 0 || ((x - y) & 3) == 0) b.Set(x, y, gn.Shade);
                else if (((x + y) & 3) == 2 && ((x - y) & 3) == 2) b.Set(x, y, gn.Light);
            }
    }

    private static void Tira(PixelBuffer b, int x, int y, int n, int dx)
    {
        var st = HeroiPincel.T(0x7A5230);
        for (int i = 0; i < n; i++) { b.Set(x + dx * i, y + i, st.Base); b.Set(x + dx * i + 1, y + i, st.Shade); }
    }

    /// <inheritdoc />
    protected override void Frente(PixelBuffer b, in DollBodyAnchors a, in ItemPalette pal)
    {
        int T = a.ShoulderY, W = a.WaistY, H = a.HemY;
        var gn = Verde; var tan = HeroiPincel.T(0x9A7648);
        RoupaPincel.Bloco(b, -6, T, 12, H - T + 1, gn); b.Set(-6, T, 0); b.Set(5, T, 0);
        Losangos(b, -6, T + 1, 12, H - T, gn);
        b.Rect(-2, T, 4, 1, gn.Dark); // the collar's edge
        Tira(b, -5, T + 1, 9, 1);
        RoupaPincel.Bloco(b, -6, W + 3, 3, 3, tan); RoupaPincel.Bloco(b, 3, W + 3, 3, 3, tan);
        b.Set(-5, W + 3, tan.Dark); b.Set(4, W + 3, tan.Dark);
    }

    /// <inheritdoc />
    protected override void Costas(PixelBuffer b, in DollBodyAnchors a, in ItemPalette pal)
    {
        int T = a.ShoulderY, H = a.HemY;
        var gn = Verde;
        RoupaPincel.Bloco(b, -6, T, 12, H - T + 1, gn); b.Set(-6, T, 0); b.Set(5, T, 0);
        Losangos(b, -6, T + 1, 12, H - T, gn);
        Tira(b, 3, T + 1, 9, -1);
    }

    /// <inheritdoc />
    protected override void Perfil(PixelBuffer b, in DollBodyAnchors a, in ItemPalette pal)
    {
        int T = a.ShoulderY, W = a.WaistY, H = a.HemY;
        var gn = Verde; var tan = HeroiPincel.T(0x9A7648);
        RoupaPincel.Bloco(b, -4, T, 8, H - T + 1, gn);
        Losangos(b, -4, T + 1, 8, H - T, gn);
        Tira(b, -3, T + 1, 8, 1);
        RoupaPincel.Bloco(b, 0, W + 3, 3, 3, tan);
    }

    /// <inheritdoc />
    protected override void Saia(PixelBuffer b, in DollBodyAnchors a, in ItemPalette pal)
    {
        var gn = Verde;
        HeroiPincel.Saia(b, a, gn, 3, gn.Dark, 0, 0);
        Losangos(b, a.TorsoLeft, a.HemY + 2, a.TorsoWidth, 1, gn);
    }

    /// <inheritdoc />
    public override void PintarBraco(PixelPainter p, in DollLook look, Vector2 shoulder, Vector2 hand, bool far)
    {
        var gn = Verde; var br = HeroiPincel.T(0x8A5E34);
        HeroiPincel.Ombro(p, shoulder, far, gn, 5, 4); // the short sleeve over the dark undersleeve
        HeroiPincel.Braceira(p, hand, far, br, 3);
    }
}

/// <summary>Model 09, "Mestre roxo": a long purple robe with gold embroidery, a cloak with a hood falling from the shoulders, a cream inner collar, a gold sash.</summary>
public sealed class Heroi09Camada : HeroiCamadaBase
{
    private static readonly uint Roxo = Tone.Rgb(0x6A3F8A), Ouro = Tone.Rgb(0xC9A23A);

    /// <summary>The one instance.</summary>
    public static readonly Heroi09Camada Instance = new();
    private Heroi09Camada() : base("_heroi09") { }

    /// <inheritdoc />
    public override DollLook Vestir(in DollLook look, in ItemPalette pal) =>
        look with { Shirt = Roxo, Vest = 0, VestStyle = VestStyle.Fur, Sash = Ouro, Trim = RoupaPincel.Acento(pal, Tone.Rgb(0x8A6A1A)) };

    private static Tone Capa => HeroiPincel.T(0x4B2A66);

    /// <inheritdoc />
    protected override void Frente(PixelBuffer b, in DollBodyAnchors a, in ItemPalette pal)
    {
        int T = a.ShoulderY, H = a.HemY;
        var cp = Capa; var cr = HeroiPincel.T(0xEADFC4); var go = Tone.Of(Ouro);
        b.Rect(-3, T, 2, 1, cr.Base); b.Rect(1, T, 2, 1, cr.Base); b.Set(-2, T + 1, cr.Shade); b.Set(1, T + 1, cr.Shade); b.Set(-1, T + 2, cr.Shade); b.Set(0, T + 2, cr.Shade);
        for (int y = T + 3; y < H - 2; y += 3) { b.Set(-1, y, go.Base); b.Set(0, y + 1, go.Base); }          // the embroidery
        RoupaPincel.Bloco(b, -6, T, 3, H - T - 1, cp); RoupaPincel.Bloco(b, 3, T, 3, H - T - 1, cp);       // the cloak falls from the shoulders in two panels
        b.Rect(-4, T - 1, 8, 1, cp.Light);                                                                     // the hood's roll around the neck
        b.Rect(-5, T, 1, 1, cp.Light); b.Rect(4, T, 1, 1, cp.Base);
    }

    /// <inheritdoc />
    protected override void Costas(PixelBuffer b, in DollBodyAnchors a, in ItemPalette pal)
    {
        int T = a.ShoulderY, H = a.HemY;
        var cp = Capa; var go = Tone.Of(Ouro);
        RoupaPincel.Bloco(b, -6, T, 12, H - T - 1, cp); b.Set(-6, T, 0); b.Set(5, T, 0);
        b.Rect(-4, T - 1, 8, 4, cp.Base); b.Rect(-4, T - 1, 8, 1, cp.Light); b.Rect(-3, T + 3, 6, 1, cp.Shade); // the hood hangs behind the neck
        b.Rect(-3, T + 4, 1, H - T - 5, cp.Shade); b.Rect(1, T + 4, 1, H - T - 5, cp.Shade); b.Rect(-1, T + 5, 1, H - T - 6, cp.Dark);
        b.Rect(-6, H - 2, 12, 1, go.Shade);
    }

    /// <inheritdoc />
    protected override void Perfil(PixelBuffer b, in DollBodyAnchors a, in ItemPalette pal)
    {
        int T = a.ShoulderY, H = a.HemY;
        var cp = Capa; var cr = HeroiPincel.T(0xEADFC4); var go = Tone.Of(Ouro);
        RoupaPincel.Bloco(b, -4, T, 6, H - T - 1, cp);
        b.Rect(-4, T - 1, 5, 3, cp.Base); b.Rect(-4, T - 1, 5, 1, cp.Light);
        b.Set(2, T, cr.Base); b.Set(3, T + 1, cr.Base); b.Set(2, T + 1, cr.Shade);
        b.Set(3, T + 4, go.Base); b.Set(3, T + 7, go.Base);
    }

    /// <inheritdoc />
    protected override void Saia(PixelBuffer b, in DollBodyAnchors a, in ItemPalette pal)
    {
        var pu = Tone.Of(Roxo); var go = Tone.Of(Ouro);
        HeroiPincel.Saia(b, a, pu, 6, go.Base, 1, 0);
        int y0 = a.HemY + 1;
        for (int x = a.TorsoLeft - 1; x < a.TorsoLeft + a.TorsoWidth + 1; x++) if ((x & 3) == 1) { b.Set(x, y0 + 3, go.Shade); b.Set(x + 1, y0 + 4, go.Shade); }
    }

    /// <inheritdoc />
    public override void PintarBraco(PixelPainter p, in DollLook look, Vector2 shoulder, Vector2 hand, bool far)
    {
        HeroiPincel.Ombro(p, shoulder, far, Capa, 6, 4);
        HeroiPincel.Braceira(p, hand, far, Tone.Of(Ouro), 1);
    }
}

/// <summary>Model 10, "Mensageiro da estrada": a blue-grey tunic, a beige scarf wound at the neck with a fringe, an ochre tabard edged in gold, pouches, bandaged bracers; its boots are wrapped (the look's <c>Edge</c>).</summary>
public sealed class Heroi10Camada : HeroiCamadaBase
{
    private static readonly uint Azul = Tone.Rgb(0x3E4654), Couro = Tone.Rgb(0x5A4630);

    /// <summary>The one instance.</summary>
    public static readonly Heroi10Camada Instance = new();
    private Heroi10Camada() : base("_heroi10") { }

    /// <inheritdoc />
    public override DollLook Vestir(in DollLook look, in ItemPalette pal) =>
        look with { Shirt = Azul, Vest = 0, VestStyle = VestStyle.Fur, Sash = Couro, Trim = RoupaPincel.Acento(pal, Tone.Rgb(0xB59A5A)) };

    private static void Cachecol(PixelBuffer b, int T, bool side)
    {
        var sc = HeroiPincel.T(0xD8C8A0);
        if (side) { b.Rect(-3, T - 1, 6, 3, sc.Base); b.Rect(-3, T - 1, 6, 1, sc.Light); b.Rect(-3, T + 1, 6, 1, sc.Shade); b.Rect(-5, T + 1, 2, 5, sc.Base); b.Set(-5, T + 6, sc.Shade); b.Set(-3, T + 6, sc.Shade); return; }
        b.Rect(-4, T - 1, 8, 2, sc.Base); b.Rect(-4, T - 1, 8, 1, sc.Light); b.Rect(-3, T + 1, 6, 1, sc.Shade);
        b.Set(-3, T - 1, sc.Shade); b.Set(-2, T, sc.Shade); b.Set(0, T - 1, sc.Shade); b.Set(1, T, sc.Shade); // the turns of the wrap
        b.Rect(-5, T + 1, 3, 4, sc.Base); b.Rect(-5, T + 1, 3, 1, sc.Shade);                                         // the end hanging
        b.Set(-5, T + 5, sc.Shade); b.Set(-3, T + 5, sc.Shade); b.Set(-4, T + 6, sc.Dark);                           // its fringe
    }

    /// <inheritdoc />
    protected override void Frente(PixelBuffer b, in DollBodyAnchors a, in ItemPalette pal)
    {
        int T = a.ShoulderY, W = a.WaistY, H = a.HemY;
        var oc = HeroiPincel.T(0xC28A32); var gd = HeroiPincel.T(0xE0B85A); var lt = HeroiPincel.T(0x7A5A38);
        RoupaPincel.Bloco(b, -3, T + 3, 6, H - T - 2, oc);
        b.Rect(-3, T + 3, 1, H - T - 2, gd.Base); b.Rect(2, T + 3, 1, H - T - 2, gd.Shade);
        b.Set(0, T + 6, gd.Base); b.Set(-1, T + 7, gd.Base); b.Set(0, T + 8, gd.Base); b.Set(1, T + 7, gd.Base);
        RoupaPincel.Bloco(b, -6, W + 3, 3, 3, lt); RoupaPincel.Bloco(b, 3, W + 3, 3, 3, lt);
        Cachecol(b, T, false);
        b.Rect(-1, T, 2, 2, 0);
    }

    /// <inheritdoc />
    protected override void Costas(PixelBuffer b, in DollBodyAnchors a, in ItemPalette pal)
    {
        int T = a.ShoulderY, H = a.HemY;
        var oc = HeroiPincel.T(0xC28A32); var gd = HeroiPincel.T(0xE0B85A);
        RoupaPincel.Bloco(b, -3, T + 3, 6, H - T - 2, oc);
        b.Rect(-3, T + 3, 1, H - T - 2, gd.Base); b.Rect(2, T + 3, 1, H - T - 2, gd.Shade);
        Cachecol(b, T, false);
    }

    /// <inheritdoc />
    protected override void Perfil(PixelBuffer b, in DollBodyAnchors a, in ItemPalette pal)
    {
        int T = a.ShoulderY, W = a.WaistY, H = a.HemY;
        var oc = HeroiPincel.T(0xC28A32); var gd = HeroiPincel.T(0xE0B85A); var lt = HeroiPincel.T(0x7A5A38);
        RoupaPincel.Bloco(b, 0, T + 3, 4, H - T - 2, oc);
        b.Rect(3, T + 3, 1, H - T - 2, gd.Base);
        RoupaPincel.Bloco(b, -2, W + 3, 3, 3, lt);
        Cachecol(b, T, true);
    }

    /// <inheritdoc />
    protected override void Saia(PixelBuffer b, in DollBodyAnchors a, in ItemPalette pal)
    {
        var az = Tone.Of(Azul); var oc = HeroiPincel.T(0xC28A32); var gd = HeroiPincel.T(0xE0B85A);
        HeroiPincel.Saia(b, a, az, 2, az.Dark, 0, 0);
        int y0 = a.HemY + 1;
        if (a.View == DollView.Side) { b.Rect(0, y0, 4, 2, oc.Base); b.Rect(0, y0 + 1, 4, 1, gd.Base); }
        else { b.Rect(-3, y0, 6, 2, oc.Base); b.Rect(-3, y0 + 1, 6, 1, gd.Base); }
    }

    /// <inheritdoc />
    public override void PintarBraco(PixelPainter p, in DollLook look, Vector2 shoulder, Vector2 hand, bool far)
    {
        var ba = HeroiPincel.T(0xD8C8A0);
        uint bc = far ? Tone.Mix(ba.Base, ba.Dark, 0.3f) : ba.Base, dk = far ? Tone.Mix(ba.Shade, ba.Dark, 0.3f) : ba.Shade;
        p.Rect(hand.X - 1, hand.Y - 5, 4, 3, DollArms.Col(bc)); // the bandage, in turns
        p.Rect(hand.X - 1, hand.Y - 4, 4, 1, DollArms.Col(dk));
        p.Rect(hand.X - 1, hand.Y - 5, 4, 1, DollArms.Col(far ? bc : ba.Light));
    }
}
