using System;
using Godot;

namespace SpiritOfMurin.Characters.Visual;

/// <summary>
/// The swordsman's powers in the "Código" style (Pacote C, Artista de Poderes): replaces the base's simple layer (<see cref="PoderBasico"/>) with the
/// realm's five stages (E0–E4: colours, marks on the body, aura), the Ki gesture's flash, the light leap, the recovery motes and the jade's conduction.
/// The game's realm logic reaches E2 today; E3 and E4 are drawn and ready, used when the realm logic grows (<see cref="Player.DollRealm"/> 3 and 4).
/// <para><b>Where to change:</b> colours in <see cref="PaletaPoderes"/>; marks in <see cref="MarcasReino"/>; aura in <see cref="AuraReino"/>; leap in
/// <see cref="SaltoLeveArt"/>; recovery in <see cref="RecuperacaoArt"/>; gesture and conduction in <see cref="GestoKiArt"/>.</para>
/// </summary>
public sealed class CamadaPoderesMurim : ICamadaPoder
{
    /// <summary>This layer's id.</summary>
    public const string Nome = "poderes_murim";

    /// <summary>The highest stage drawn.</summary>
    public const int EstagioMax = 4;

    /// <inheritdoc />
    public string Id => Nome;

    /// <inheritdoc />
    public string? Substitui => PoderBasico.Nome;


    /// <summary>The stage (0..4) of a realm index.</summary>
    public static int Estagio(int realm) => Math.Clamp(realm, 0, EstagioMax);

    /// <inheritdoc />
    public DollLook AjustarLook(in DollLook look, int realm)
    {
        int e = Estagio(realm);
        // B keeps the scarlet tie and the equipment finish. The realm has its own seal and brow mark.
        if (e <= 0 || look.Modelo == 1) return look;
        uint jade = FamiliaPoder.U(PaletaPoderes.Ki.Meio), jadeLuz = FamiliaPoder.U(PaletaPoderes.Ki.Luz);
        uint ouro = FamiliaPoder.U(PaletaPoderes.Ouro.Meio), ouroLuz = FamiliaPoder.U(PaletaPoderes.Ouro.Luz);
        uint trim = e switch { 1 => Tone.Mix(look.Trim, jadeLuz, 0.5f), 2 => ouro, 3 => ouro, _ => ouroLuz };
        uint ribbon = e switch { 1 => jade, 2 => ouro, 3 => ouro, _ => ouroLuz };
        return look with { Trim = trim, Ribbon = look.HairStyle == HairStyle.Knot ? ribbon : look.Ribbon };
    }

    /// <inheritdoc />
    public void MarcasNoCorpo(PixelBuffer b, in DollSpec spec, in DollBodyAnchors a) => MarcasReino.Pintar(b, spec, a, Estagio(spec.Look.Realm));

    /// <inheritdoc />
    public void Atras(CanvasItem item, PixelPainter p, in DollAnchors a, in DollPowerState s)
    {
        int e = Estagio(s.Realm);
        var pl = item as Player;
        var mem = PoderesEstado.De(item); // one memory per figure: a mannequin's frame never touches the swordsman's
        mem.Estagio = e;
        mem.Conduz = pl != null && pl.HeldArtCodigo != null && pl.WeaponMaterial.Contains("jade", StringComparison.OrdinalIgnoreCase);

        // the leap's moments, from the change of action
        if (s.Acao == DollAcao.Salto && mem.Anterior != DollAcao.Salto) mem.Decolagem = s.Tempo;
        if (s.Acao != DollAcao.Salto && mem.Anterior == DollAcao.Salto) mem.Pouso = s.Tempo;
        mem.Anterior = s.Acao;

        AuraReino.Desenhar(item, a, e, s.Tempo);
        if (s.Acao == DollAcao.Salto) SaltoLeveArt.Anel(item, s.Tempo - mem.Decolagem, s.Altura, e);
        if (s.Acao == DollAcao.Ki && a.Back) GestoKiArt.Clarao(item, p, a, s.Progresso, e); // seen from behind the palm is behind the body
    }

    /// <inheritdoc />
    public void Frente(CanvasItem item, PixelPainter p, in DollAnchors a, in DollPowerState s)
    {
        int e = Estagio(s.Realm);
        var pl = item as Player;
        var mem = PoderesEstado.De(item);
        if (s.Acao == DollAcao.Salto) SaltoLeveArt.Vento(item, s.Altura, s.Tempo);
        else SaltoLeveArt.Poeira(item, s.Tempo - mem.Pouso);
        if (pl != null) RecuperacaoArt.Desenhar(item, a, pl.RecoveringLife, pl.RecoveringKi, pl.RecoveryRateMult, s.Tempo);
        if (mem.Conduz && pl != null)
        {
            bool fluindo = s.Acao is DollAcao.Ki or DollAcao.Reforco || pl.Charging;
            GestoKiArt.Conducao(item, a, CamadasArma.Resolve(pl.HeldArtCodigo), fluindo, s.Tempo);
        }
        if (s.Acao == DollAcao.Ki && !a.Back) GestoKiArt.Clarao(item, p, a, s.Progresso, e);
    }
}
