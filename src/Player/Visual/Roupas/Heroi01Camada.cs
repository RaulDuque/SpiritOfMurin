using Godot;

namespace SpiritOfMurin.Characters.Visual.Roupas;

/// <summary>Modelo 01 · B. A roupa é composta sobre as pernas, sem fundo na fenda.</summary>
public sealed class Heroi01Camada : ICamadaRoupa
{
    /// <summary>The coat's black (a little blue, so it does not sink into the outline), the bronze of its borders and the dark leather of the belt.</summary>
    public static readonly uint Negro = Tone.Rgb(0x34323C), Bronze = Tone.Rgb(0xB9833E), Faixa = Tone.Rgb(0x4A3426);

    /// <summary>The one instance (the registry does not hold it: the base robe asks for it directly).</summary>
    public static readonly Heroi01Camada Instance = new();

    private Heroi01Camada() { }

    /// <inheritdoc />
    public string Id => "_heroi01";

    /// <inheritdoc />
    public DollSlot Slot => DollSlot.Corpo;

    /// <inheritdoc />
    public uint Borda(in ItemPalette pal) => 0; // the trim is sewn into the cloth: no rim around it

    /// <inheritdoc />
    public DollLook Vestir(in DollLook look, in ItemPalette pal) =>
        // VestStyle.Fur only asks the base for the buckle on the belt (this layer draws no vest); Trim is the buckle colour
        look with { Shirt = Negro, Vest = 0, VestStyle = VestStyle.Fur, Sash = Faixa, Trim = RoupaPincel.Acento(pal, Bronze) };

    /// <inheritdoc />
    public void Pintar(PixelBuffer b, in DollSpec spec, in DollBodyAnchors a, in ItemPalette pal)
    {
        var cloth = Tone.Of(Negro);
        var trim = Tone.Of(Bronze);
        bool side = a.View == DollView.Side;
        int top = a.ShoulderY;
        int swing = spec.Frame switch { 1 => -1, 3 => 1, 4 => -2, _ => 0 };
        for (int row = 0; row < 23; row++)
        {
            int half = a.TorsoWidth / 2 + (row switch
            {
                0 => -1, < 5 => 0, < 8 => -1, <= 12 => -2, < 16 => -1, < 18 => 0, _ => 1
            });
            if (side) half = System.Math.Max(3, half);
            int drift = row >= 20 ? swing : 0;
            int gap = row < 17 ? 0 : 1 + (row - 17) / 3;
            if (row >= 20 && spec.Frame is 0 or 2 or 4) gap++;
            for (int x = -half; x < half; x++)
            {
                if (x >= -gap && x < gap) continue;
                uint color = x == -half ? cloth.Light : x >= half - 2 || x == -3 ? cloth.Shade : Negro;
                if (row > 14 && (x == -half || x == half - 1 || row == 22))
                    color = x < 0 ? Bronze : trim.Shade;
                else if (row >= 16 && (x == -gap - 1 || x == gap))
                    color = x < 0 ? cloth.Light : cloth.Dark;
                b.Set(x + drift, top + row, color);
            }
        }
        if (a.View == DollView.Back)
        {
            b.Rect(-1, top, 1, 12, trim.Shade);
            b.Rect(-3, top + 4, 5, 1, Bronze);
            b.Set(-1, top + 3, trim.Light);
        }
        else
        {
            // Keep both strokes inside the columns retained by the quarter turn.
            int start = side ? 0 : spec.Quarter ? -3 : -4;
            for (int i = 0; i <= 6; i++)
            {
                int inner = start + (1 - start) * i / 6;
                b.Set(inner, top + i, Tone.Rgb(0xEFD4A6));
            }
            for (int i = 0; i < 12; i++)
            {
                int x = side ? 2 - System.Math.Min(2, i / 3) : 2 - System.Math.Min(4, (i * 4 + 2) / 7);
                b.Set(x, top + i, i < 7 ? Bronze : trim.Light);
                b.Set(x + 1, top + i, i < 7 ? trim.Shade : cloth.Dark);
            }
        }
    }

    /// <inheritdoc />
    public void PintarBraco(PixelPainter p, in DollLook look, Vector2 shoulder, Vector2 hand, bool far)
    {
        var br = Tone.Of(Bronze);
        uint baseC = far ? Tone.Mix(br.Base, br.Dark, 0.3f) : br.Base, lightC = far ? Tone.Mix(br.Light, br.Dark, 0.3f) : br.Light;
        // the shoulder pad: a bronze cap on the shoulder, lit on top
        p.Rect(shoulder.X - 2, shoulder.Y - 1, 4, 2, DollArms.Col(baseC));
        p.Rect(shoulder.X - 2, shoulder.Y - 1, 4, 1, DollArms.Col(lightC));
        // the bracer: two rows of bronze on the forearm, just above the leather cuff
        p.Rect(hand.X - 1, hand.Y - 4, 4, 2, DollArms.Col(baseC));
        p.Rect(hand.X - 1, hand.Y - 4, 4, 1, DollArms.Col(lightC));
    }
}
