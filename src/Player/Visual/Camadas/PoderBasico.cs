using Godot;

namespace SpiritOfMurin.Characters.Visual;

/// <summary>
/// The base's simple power layer, so the game is complete without anyone else: the realm's colours (ribbon, trim), the seal on the sash and gold
/// studs of the last realm, a faint jade or gold aura with a few motes, and the glow of the Ki gesture. Replaced by any layer that sets
/// <see cref="ICamadaPoder.Substitui"/> to <see cref="Nome"/>.
/// </summary>
public sealed class PoderBasico : ICamadaPoder
{
    /// <summary>This layer's id.</summary>
    public const string Nome = "_poder_basico";

    /// <inheritdoc />
    public string Id => Nome;

    /// <inheritdoc />
    public DollLook AjustarLook(in DollLook look, int realm)
    {
        if (realm <= 0) return look;
        uint trim = realm == 1 ? Tone.Mix(look.Trim, 0xFFB8F0D0u, 0.5f) : Tone.Rgb(0xF5CB5C);
        uint ribbon = realm == 1 ? Tone.Rgb(0x3F9A6A) : Tone.Rgb(0xF5CB5C);
        return look with { Trim = trim, Ribbon = look.HairStyle == HairStyle.Knot ? ribbon : look.Ribbon };
    }

    /// <inheritdoc />
    public void MarcasNoCorpo(PixelBuffer b, in DollSpec spec, in DollBodyAnchors a) => DollBody.MarcasBasicas(b, spec, a);

    /// <inheritdoc />
    public void Atras(CanvasItem item, PixelPainter p, in DollAnchors a, in DollPowerState s)
    {
        if (s.Acao == DollAcao.Ki)
        {
            var f = a.Pose;
            p.Rect(f.Fx * 11 + f.Nx * 3, f.ShoulderY + 3 + f.Fy * 8, 3, 3, new Color(0.31f, 0.72f, 0.49f));
            p.Rect(f.Fx * 12 + f.Nx * 3, f.ShoulderY + 4 + f.Fy * 8, 1, 1, new Color(0.90f, 1f, 0.94f));
        }
        DollAura.Draw(item, s.Realm, s.Tempo);
    }
}
