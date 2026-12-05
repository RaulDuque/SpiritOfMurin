using Godot;

namespace SpiritOfMurin.Elements;

/// <summary>
/// T12 — the dungeon's built stone (each room recognised by its floor even with the map shut): the anteroom's worn slabs,
/// the plates corridor's square tiles, the gallery's long flagstones, the detour's rubble, the sentinel's round chamber with
/// a ring in the floor, the treasure room's tiles with a gold trim. Also the walls, the braziers, the stairway up, the stone
/// gate, the shortcut's door, the chest and the glint in the detour. Edit shapes and colours here.
/// </summary>
public static class MasmorraArt
{
    /// <summary>Colours.</summary>
    public static readonly Color Rocha = new("#0f0e11"), Parede = new("#3a3633"), ParedeTopo = new("#55504a"), Junta = new("#26231f"),
        PisoA = new("#4d4942"), PisoB = new("#545047"), Ouro = new("#b08a3a"), Entulho = new("#5f5a51"), Brasa = new("#ff9a4a"), Chama = new("#ffd27a"),
        Madeira = new("#5a3d24"), MadeiraClara = new("#7a5634"), Ferragem = new("#8b8f8a"), PortaPedra = new("#605a50");

    /// <summary>One floor cell, in the style of its room (the role's name: "antessala", "placas"…; "" for tunnels).</summary>
    public static void Piso(CanvasItem c, float x, float y, int s, uint h, string sala)
    {
        var a = (h & 1) == 0 ? PisoA : PisoB;
        c.DrawRect(new Rect2(x, y, s, s), a);
        int gx = Mathf.FloorToInt(x / s), gy = Mathf.FloorToInt(y / s);
        switch (sala)
        {
            case "placas": // square tiles of 2×2 cells
                if (gx % 2 == 0) c.DrawRect(new Rect2(x, y, 1, s), Junta);
                if (gy % 2 == 0) c.DrawRect(new Rect2(x, y, s, 1), Junta);
                break;
            case "galeria": // long flagstones across
                if (gy % 3 == 0) c.DrawRect(new Rect2(x, y, s, 1), Junta);
                if ((gx + gy / 3) % 5 == 0) c.DrawRect(new Rect2(x, y, 1, s), Junta);
                break;
            case "desvio": // rubble
                if (h % 7 == 0) c.DrawRect(new Rect2(x + 2, y + 3, 3, 2), Entulho);
                if (h % 11 == 0) c.DrawRect(new Rect2(x + 4, y + 1, 2, 2), Entulho);
                break;
            case "tesouro": // tiles with a gold trim
                if (gx % 3 == 0 || gy % 3 == 0) c.DrawRect(new Rect2(x, y, s, 1), Junta);
                if (gx % 3 == 0 && gy % 3 == 0) c.DrawRect(new Rect2(x, y, 2, 2), new Color(Ouro, 0.6f));
                break;
            case "sentinela": // flagstones (the ring is drawn by the room)
                if ((gx + gy) % 4 == 0) c.DrawRect(new Rect2(x, y, s, 1), Junta);
                break;
            case "antessala": // big worn slabs
                if (gx % 4 == 0) c.DrawRect(new Rect2(x, y, 1, s), Junta);
                if (gy % 3 == 0) c.DrawRect(new Rect2(x, y, s, 1), Junta);
                if (h % 13 == 0) c.DrawRect(new Rect2(x + 3, y + 3, 2, 1), Entulho);
                break;
            // T12b: the Masmorra do Sulco's rooms
            case "desabamento": // a darker bed under the flags (the flags are drawn by the room)
                c.DrawRect(new Rect2(x, y, s, s), a.Darkened(0.25f));
                break;
            case "fosso": // the dry pit: dark, rubble
                c.DrawRect(new Rect2(x, y, s, s), a.Darkened(0.35f));
                if (h % 5 == 0) c.DrawRect(new Rect2(x + 2, y + 3, 3, 2), Entulho.Darkened(0.3f));
                break;
            case "poco": // round worn slabs
                if ((gx + gy) % 3 == 0) c.DrawRect(new Rect2(x, y + s - 1, s, 1), Junta);
                break;
            case "canal": case "cisterna": // damp stones
                c.DrawRect(new Rect2(x, y, s, s), a.Lerp(new Color("#3d4a52"), 0.25f));
                if (h % 6 == 0) c.DrawRect(new Rect2(x + 3, y + 2, 2, 1), new Color("#5f7a88", 0.5f));
                break;
            case "vapores": // a mosaic with damp stains
                c.DrawRect(new Rect2(x, y, s, s), (gx + gy) % 2 == 0 ? new Color("#5a5346") : new Color("#4f493d"));
                if (h % 9 == 0) c.DrawRect(new Rect2(x + 1, y + 1, 4, 3), new Color("#2c3036", 0.4f));
                break;
            case "sulco": case "vestibulo": // long slabs along the way
                if (gx % 2 == 0) c.DrawRect(new Rect2(x, y, 1, s), Junta);
                if (gy % 4 == 0) c.DrawRect(new Rect2(x, y, s, 1), Junta);
                break;
            case "vigias": // diagonal flagstones
                if ((gx + gy) % 3 == 0) c.DrawRect(new Rect2(x, y, s, 1), Junta);
                if ((gx - gy) % 3 == 0) c.DrawRect(new Rect2(x, y, 1, s), Junta);
                break;
            default: // tunnels: rough
                if (h % 5 == 0) c.DrawRect(new Rect2(x + 1, y + 5, 3, 1), Junta);
                break;
        }
    }

    /// <summary>T12b: the safe mosaic landing at the stairs' foot (it shows no vent reaches it).</summary>
    public static void Patamar(CanvasItem c, Rect2 r)
    {
        for (float y = r.Position.Y; y < r.End.Y; y += 8)
            for (float x = r.Position.X; x < r.End.X; x += 8)
            {
                uint h = (uint)(x * 73856093) ^ (uint)(y * 19349663);
                c.DrawRect(new Rect2(x, y, 8, 8), (h & 4) == 0 ? new Color("#6c6252") : new Color("#8a7d64"));
                c.DrawRect(new Rect2(x, y, 8, 1), new Color("#3a352d"));
            }
        c.DrawRect(new Rect2(r.Position.X, r.Position.Y - 1, r.Size.X, 1), new Color("#c9b48a", 0.6f));
    }

    /// <summary>A wall cell: built blocks (the face that touches the floor below shows the courses).</summary>
    public static void Bloco(CanvasItem c, float x, float y, int s, uint h, bool face, bool rim)
    {
        c.DrawRect(new Rect2(x, y, s, s), face ? Parede : rim ? Parede.Darkened(0.2f) : Rocha);
        if (face)
        {
            c.DrawRect(new Rect2(x, y, s, 1), ParedeTopo);
            c.DrawRect(new Rect2(x, y + s / 2, s, 1), Junta);
            if ((h & 2) == 0) c.DrawRect(new Rect2(x + s / 2, y, 1, s / 2), Junta); else c.DrawRect(new Rect2(x, y + s / 2, 1, s / 2), Junta);
        }
    }

    /// <summary>The sentinel chamber's ring in the floor (local to the room's centre).</summary>
    public static void Anel(CanvasItem c, Vector2 centre, float r)
    {
        c.DrawArc(centre, r, 0, Mathf.Tau, 40, Junta, 2);
        c.DrawArc(centre, r - 5, 0, Mathf.Tau, 40, new Color(ParedeTopo, 0.5f), 1);
    }

    /// <summary>A brazier: a bowl on a stand, embers and a flame.</summary>
    public static void Braseiro(CanvasItem c, float t)
    {
        c.DrawRect(new Rect2(-1, -8, 2, 8), Ferragem);
        c.DrawRect(new Rect2(-5, -11, 10, 3), Ferragem.Darkened(0.3f));
        c.DrawRect(new Rect2(-4, -12, 8, 1), Brasa);
        float f = Mathf.Sin(t * 11) * 1.2f;
        c.DrawRect(new Rect2(-2 + f * 0.5f, -16, 4, 4), Brasa); c.DrawRect(new Rect2(-1 + f, -18, 2, 3), Chama);
    }

    /// <summary>The stairway up (the way back to the Gruta do Eco), a pale glow at the top and two arrows.</summary>
    public static void Escada(CanvasItem c, float t)
    {
        for (int i = 0; i < 4; i++) c.DrawRect(new Rect2(-16 + i * 2, -4 - i * 5, 32 - i * 4, 4), new Color(ParedeTopo, 0.9f - i * 0.15f));
        float k = 0.5f + 0.5f * Mathf.Sin(t * 2.4f);
        var a = new Color("#cfe9e2", 0.35f + 0.35f * k);
        for (int j = 0; j < 2; j++) { float y = -14 + j * 6; c.DrawRect(new Rect2(-3, y, 6, 1), a); c.DrawRect(new Rect2(-2, y - 1, 4, 1), a); c.DrawRect(new Rect2(-1, y - 2, 2, 1), a); }
    }

    /// <summary>The stone gate across a tunnel (size in px): down (open, a slot in the floor) or up, lowering by <paramref name="down"/> 0 → 1.</summary>
    public static void Portao(CanvasItem c, Vector2 size, float down)
    {
        var r = new Rect2(-size / 2, size);
        c.DrawRect(new Rect2(r.Position.X - 1, r.Position.Y, r.Size.X + 2, r.Size.Y), Junta);
        if (down >= 1) return;
        float h = r.Size.Y * (1 - down);
        c.DrawRect(new Rect2(r.Position.X, r.Position.Y, r.Size.X, h), PortaPedra);
        for (float y = r.Position.Y + 6; y < r.Position.Y + h; y += 8) c.DrawRect(new Rect2(r.Position.X, y, r.Size.X, 1), Junta);
        c.DrawRect(new Rect2(r.Position.X + r.Size.X / 2 - 1, r.Position.Y + 4, 2, Mathf.Max(0, h - 8)), new Color(SentinelaArt.Olho, 0.35f));
    }

    /// <summary>The shortcut's door (size in px), its bolt on the inside (<paramref name="bolt"/>: −1 left, +1 right); open: slid into the wall.</summary>
    public static void Porta(CanvasItem c, Vector2 size, int bolt, float open)
    {
        var r = new Rect2(-size / 2, size);
        c.DrawRect(r, Junta);
        if (open >= 1) return;
        float h = r.Size.Y * (1 - open);
        c.DrawRect(new Rect2(r.Position.X, r.Position.Y, r.Size.X, h), PortaPedra.Lightened(0.08f));
        c.DrawRect(new Rect2(r.Position.X, r.Position.Y + h - 1, r.Size.X, 1), Junta);
        // the bolt: a bar and a ring on the inside face only
        float bx = bolt > 0 ? r.End.X : r.Position.X - 3;
        c.DrawRect(new Rect2(bx, r.Position.Y + h * 0.4f, 3, 6), Ferragem);
        c.DrawArc(new Vector2(bx + 1.5f, r.Position.Y + h * 0.4f + 9), 2, 0, Mathf.Tau, 8, Ferragem, 1);
    }

    /// <summary>The chest on its step: closed (iron bands), or open (the lid up, empty and dark inside).</summary>
    public static void Bau(CanvasItem c, bool open, float t)
    {
        c.DrawRect(new Rect2(-14, -3, 28, 5), PortaPedra); c.DrawRect(new Rect2(-14, -3, 28, 1), ParedeTopo);
        c.DrawRect(new Rect2(-10, -13, 20, 11), Madeira);
        c.DrawRect(new Rect2(-10, -9, 20, 1), Ferragem);
        c.DrawRect(new Rect2(-6, -13, 2, 11), Ferragem); c.DrawRect(new Rect2(4, -13, 2, 11), Ferragem);
        if (open)
        {
            c.DrawRect(new Rect2(-9, -14, 18, 2), Rocha);
            c.DrawRect(new Rect2(-10, -22, 20, 8), MadeiraClara); c.DrawRect(new Rect2(-10, -22, 20, 1), Ferragem);
            return;
        }
        c.DrawRect(new Rect2(-10, -17, 20, 5), MadeiraClara); c.DrawRect(new Rect2(-10, -17, 20, 1), Ferragem);
        c.DrawRect(new Rect2(-1, -12, 2, 3), Ouro);
        if (Mathf.PosMod(t, 2.2f) < 0.15f) c.DrawRect(new Rect2(5, -17, 1, 1), Colors.White);
    }

    /// <summary>The glint in the detour: coins and a crystal among the rubble.</summary>
    public static void Brilho(CanvasItem c, float t)
    {
        c.DrawRect(new Rect2(-7, -3, 14, 4), Entulho);
        c.DrawRect(new Rect2(-4, -4, 3, 2), Ouro); c.DrawRect(new Rect2(1, -3, 3, 2), Ouro);
        c.DrawRect(new Rect2(-1, -9, 3, 6), new Color("#c8d8dc"));
        if (Mathf.PosMod(t, 1.6f) < 0.18f) { c.DrawRect(new Rect2(2, -10, 1, 1), Colors.White); c.DrawRect(new Rect2(-5, -6, 1, 1), Colors.White); }
    }
}
