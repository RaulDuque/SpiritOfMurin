using Godot;
using SpiritOfMurin.Elements;

namespace SpiritOfMurin.Characters.Visual.Armas;

/// <summary>
/// The weapons that already have their own drawing (<see cref="ArmaArts"/>: the sword, the knife, the sabre…) as "Código" layers: the same
/// drawing, the same length and the same scabbard, plus the rarity's gleam (<see cref="ArmaBrilho.Raridade"/>). One small class per id below.
/// <b>Where to change a look:</b> the weapon's own file in <c>src/Elements/Armas/</c> (both styles use it).
/// </summary>
public abstract class ArmaDesenhada : ICamadaArma
{
    private readonly ArmaArt? _art;

    /// <summary>The layer of the drawing registered as <paramref name="id"/>.</summary>
    protected ArmaDesenhada(string id) { Id = id; _art = ArmaArts.Get(id); }

    /// <inheritdoc />
    public string Id { get; }

    /// <inheritdoc />
    public float Comprimento => _art?.Length ?? 1f;

    /// <inheritdoc />
    public bool Curva => _art?.Curved ?? false;

    /// <inheritdoc />
    public void NoCorpo(PixelPainter p, in DollAnchors a, in ItemPalette pal) => _art?.OnBody(p, a.Pose);

    /// <inheritdoc />
    public void NaMao(PixelPainter p, in DollAnchors a, in ItemPalette pal)
    {
        if (_art != null) _art.InHand(p, a.Pose);
        else DollFigure.GenericBlade(p, a.Pose, pal.Tint);
        ArmaBrilho.Raridade(p, this, a, pal);
    }

    /// <inheritdoc />
    public Vector2 Espinha(in DollAnchors a, float t) => _art?.Spine(a.Pose, t) ?? a.Hand.Lerp(a.Tip, t);
}

/// <summary>The sword (<c>espada</c>).</summary>
public sealed class CamadaEspada : ArmaDesenhada { /** <summary>The layer.</summary> */ public CamadaEspada() : base("espada") { } }

/// <summary>The stone knife (<c>faca_pedra</c>).</summary>
public sealed class CamadaFacaPedra : ArmaDesenhada { /** <summary>The layer.</summary> */ public CamadaFacaPedra() : base("faca_pedra") { } }

/// <summary>The iron sabre (<c>sabre_ferro</c>).</summary>
public sealed class CamadaSabreFerro : ArmaDesenhada { /** <summary>The layer.</summary> */ public CamadaSabreFerro() : base("sabre_ferro") { } }

/// <summary>The grasshopper's serrated leg (<c>pata_serrilhada</c>).</summary>
public sealed class CamadaPataSerrilhada : ArmaDesenhada { /** <summary>The layer.</summary> */ public CamadaPataSerrilhada() : base("pata_serrilhada") { } }

/// <summary>The bamboo spear (<c>lanca_bambu</c>).</summary>
public sealed class CamadaLancaBambu : ArmaDesenhada { /** <summary>The layer.</summary> */ public CamadaLancaBambu() : base("lanca_bambu") { } }

/// <summary>The bone daggers (<c>adagas_osso</c>).</summary>
public sealed class CamadaAdagasOsso : ArmaDesenhada { /** <summary>The layer.</summary> */ public CamadaAdagasOsso() : base("adagas_osso") { } }

/// <summary>The obsidian blade (<c>lamina_obsidiana</c>).</summary>
public sealed class CamadaLaminaObsidiana : ArmaDesenhada { /** <summary>The layer.</summary> */ public CamadaLaminaObsidiana() : base("lamina_obsidiana") { } }
