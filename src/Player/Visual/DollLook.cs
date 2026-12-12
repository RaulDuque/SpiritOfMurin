using System.Collections.Generic;

namespace SpiritOfMurin.Characters.Visual;

/// <summary>Which way a figure is drawn.</summary>
public enum DollView { Front, Back, Side }

/// <summary>The shape of the garment worn over the tunic.</summary>
public enum VestStyle { None, Plain, Fur, Plates }

/// <summary>The shape of the head covering.</summary>
public enum HatStyle { None, Cone, FurCap, Cap }

/// <summary>The hair: the swordsman's topknot with a ribbon, a short cut, a bun at the back, a ponytail.</summary>
public enum HairStyle { Knot, Short, Bun, Tail }

/// <summary>
/// Everything that makes one figure look like itself in the "Código" style: the colour of each layer (skin, trousers,
/// boots, tunic, vest, sash, hat, apron, headband…) and a few shape switches. The swordsman's look is made from what he
/// wears (<see cref="DollLooks.ForPlayer"/>); every Cais person is one of these in data (<see cref="DollLooks"/>).
/// An item with its own drawing (<see cref="ICamadaRoupa"/>, by id) rides on the look as <c>BodyLayer</c>/<c>HatLayer</c> with its palette (tint and rarity), so
/// two looks share a cached picture only when they wear the same pieces. It is a value type: two equal looks share one cached picture.
/// <c>Edge</c> is the colour of the boots' cuff (the swordsman's bronze; 0 = the boot's own light tone, as every person of the Cais has it).
/// <c>CaudaLonga</c> turns the topknot into a high ponytail with a long tail of hair (model 06); <c>Modelo</c> is the swordsman's model of the board (1..10; 0 = not the swordsman):
/// it keeps one model's pictures apart from another's in the cache (<see cref="DollTexture.Descartar"/> frees the models not in use).
/// </summary>
public readonly record struct DollLook(
    uint Skin, uint Hair, HairStyle HairStyle, uint Ribbon,
    uint Shirt, uint Trousers, uint Boots, bool Barefoot, bool BareArms,
    uint Vest, VestStyle VestStyle, uint Sash, uint Trim, uint Accent,
    uint Hat, HatStyle HatStyle, uint HatBand,
    uint Apron, uint Headband, int Realm,
    ICamadaRoupa? BodyLayer = null, ItemPalette BodyPal = default, ICamadaRoupa? HatLayer = null, ItemPalette HatPal = default,
    uint Edge = 0, bool CaudaLonga = false, int Modelo = 0)
{
    /// <summary>The same look in another cultivation realm (the swordsman's marks).</summary>
    public DollLook WithRealm(int realm) => this with { Realm = realm };
}

/// <summary>The looks: the swordsman by outfit and hat, the Cais people by name. A new item without a drawing of its own uses its colour on a generic layer.</summary>
public static class DollLooks
{
    private static uint C(int rgb) => Tone.Rgb(rgb);

    /// <summary>
    /// The swordsman, model 01 of the board (the creator's choice): dark auburn hair in a topknot with a red ribbon, a black coat (the layer
    /// <see cref="Roupas.Heroi01Camada"/> gives it its bronze borders when the base robe is worn), black trousers, black boots with a bronze cuff, a dark leather belt.
    /// </summary>
    public static DollLook Hero => new(
        Skin: C(0xE2B58E), Hair: C(0x4E2527), HairStyle: HairStyle.Knot, Ribbon: C(0xC83A32),
        Shirt: C(0x34323C), Trousers: C(0x26242C), Boots: C(0x2E2622), Barefoot: false, BareArms: false,
        Vest: 0, VestStyle: VestStyle.None, Sash: C(0x4A3426), Trim: C(0xB9833E), Accent: 0,
        Hat: 0, HatStyle: HatStyle.None, HatBand: 0, Apron: 0, Headband: 0, Realm: 0, Edge: C(0xB9833E));

    /// <summary>The plain base every person of the Cais is dressed from (the swordsman's old cream tunic, jade vest and dark jade sash): the village keeps it as it always was.</summary>
    private static DollLook Neutral => new(
        Skin: C(0xE2B58E), Hair: C(0x1C181D), HairStyle: HairStyle.Knot, Ribbon: C(0xC4503F),
        Shirt: C(0xF5EEDC), Trousers: C(0x4A4234), Boots: C(0x6B5842), Barefoot: false, BareArms: false,
        Vest: C(0x2F7A53), VestStyle: VestStyle.Plain, Sash: C(0xB5432F), Trim: C(0x68C28E), Accent: 0,
        Hat: 0, HatStyle: HatStyle.None, HatBand: 0, Apron: 0, Headband: 0, Realm: 0);

    /// <summary>True for what the swordsman wears when nothing else is on: no outfit, or the base robe (<c>tunica_verde</c>). In the "Código" style that is the chosen model's coat (01 by default).</summary>
    public static bool BaseRobe(string? outfit) => outfit is null or "" or "tunica_verde";

    /// <summary>An item's colour (a "#rrggbb" string, such as a rarity's) as an opaque pixel colour; 0 when empty or not a colour.</summary>
    public static uint TintOf(string? hex)
    {
        if (string.IsNullOrEmpty(hex)) return 0;
        string h = hex.TrimStart('#');
        return h.Length == 6 && int.TryParse(h, System.Globalization.NumberStyles.HexNumber, null, out int rgb) ? Tone.Rgb(rgb) : 0;
    }

    /// <summary>True when the art id has a drawing of its own as an outfit (the others are drawn generic, in the item's colour).</summary>
    public static bool KnownOutfit(string? id) => id is "tunica_verde" or "tunica_viajante" or "colete_pele" or "colete_casca_ferro";

    /// <summary>True when the art id has a drawing of its own as a hat.</summary>
    public static bool KnownHat(string? id) => id is "chapeu_bambu" or "gorro_pele";

    /// <summary>True for the rarities that add a 1 px gleam to a generic piece (lendário, celestial).</summary>
    public static bool Gleams(string? rarity) => rarity is "lendario" or "celestial";

    /// <summary>True for the rarities that tint a generic piece's trim, buckle or brim (incomum, raro, épico).</summary>
    public static bool Tints(string? rarity) => rarity is "incomum" or "raro" or "epico" or "lendario" or "celestial";

    /// <summary>
    /// The swordsman's look from what he wears: the outfit's art id (its slot, "corpo"), the hat's, each piece's rarity colour and rarity id, the colour the item
    /// itself gives (<c>wear.color</c>, 0 = none) and the cultivation realm (0..2). A piece with a layer by id (<see cref="CamadasRoupa"/>) is drawn by it; the
    /// others get the generic drawing: the piece's own colour, else its rarity's, else linen #D8D2C0; the rarity tints the trim (body) or the band (head)
    /// and a lendário or celestial piece gets a 1 px gleam. The realm's colours come last, from the power layers.
    /// </summary>
    public static DollLook ForPlayer(string? outfit, uint outfitTint, string? hat, uint hatTint, int realm, string outfitRarity = "", string hatRarity = "",
        uint outfitColor = 0, uint hatColor = 0, int modelo = 1)
    {
        // the model of the board the player chose (src/Player/Visual/Heroi): its hair, trousers and boots are the base of every outfit; its own coat is the base robe
        modelo = Roupas.HeroiModelos.Limitar(modelo);
        var l = Roupas.HeroiModelos.Base(modelo);
        var bp = new ItemPalette(outfitColor != 0 ? outfitColor : outfitTint, outfitRarity);
        var hp = new ItemPalette(hatColor != 0 ? hatColor : hatTint, hatRarity);
        // the base robe is the model 01 in this style (src/Player/Visual/Roupas/Heroi01Camada.cs); any other outfit with a drawing goes over the black coat as before
        var bl = BaseRobe(outfit) ? Roupas.HeroiModelos.Camada(modelo) : CamadasRoupa.Get(outfit, DollSlot.Corpo);
        if (bl != null)
        {
            l = l with { BodyLayer = bl, BodyPal = bp, VestStyle = VestStyle.Plain, Vest = bp.Main.Base, Sash = bp.Main.Dark, Trim = bp.Main.Light };
            l = bl.Vestir(l, bp);
        }
        else switch (outfit)
        {
            case "tunica_viajante":
                l = l with { Shirt = C(0xB3AD97), VestStyle = VestStyle.None, Vest = C(0xD6D2BF), Sash = C(0x4F7A64), Trim = C(0x6E5A40) };
                break;
            case "colete_pele":
                l = l with { Shirt = C(0xC9BFA5), Vest = C(0x5F4C3D), VestStyle = VestStyle.Fur, Sash = C(0x3B2F26), Trim = C(0xC9B48A), Accent = C(0x8A857B) };
                break;
            case "colete_casca_ferro":
                l = l with { Shirt = C(0x8A846F), Vest = C(0x5B5852), VestStyle = VestStyle.Plates, Sash = C(0x24221F), Trim = C(0xD8D2C2), Accent = C(0xA9A395) };
                break;
            default: // no drawing of its own: the tunic keeps its cream, the vest and the sash take the item's colour, the rarity tints the trim
                uint t = bp.Tint == 0 ? C(0xD8D2C0) : bp.Tint;
                uint trim = Tints(outfitRarity) && outfitTint != 0 ? outfitTint : Tone.Mix(t, C(0xFFF3D0), 0.55f);
                l = l with { Vest = t, VestStyle = VestStyle.Plain, Sash = Tone.Mix(t, C(0x0D0A10), 0.55f), Trim = trim, BodyPal = bp };
                break;
        }
        if (CamadasRoupa.Get(hat, DollSlot.Cabeca) is { } hl)
        {
            l = l with { HatLayer = hl, HatPal = hp, Hat = hp.Main.Base, HatBand = hp.Main.Light };
            l = hl.Vestir(l, hp);
        }
        else switch (hat)
        {
            case null or "": break;
            case "chapeu_bambu": l = l with { Hat = C(0x98A06A), HatStyle = HatStyle.Cone, HatBand = C(0x1C4F35) }; break;
            case "gorro_pele": l = l with { Hat = C(0x7D6247), HatStyle = HatStyle.FurCap, HatBand = C(0xCDBD9E) }; break;
            default:
                uint t = hp.Tint == 0 ? C(0xD8D2C0) : hp.Tint;
                uint band = Tints(hatRarity) && hatTint != 0 ? hatTint : Tone.Mix(t, C(0xFFF3D0), 0.5f);
                l = l with { Hat = t, HatStyle = HatStyle.Cap, HatBand = band, HatPal = hp };
                break;
        }
        return CamadasPoder.AjustarLook(l, realm).WithRealm(realm);
    }

    // ---- the Cais people: the clothes are data (colour of the tunic, the hat, the apron, the headband…)
    private static DollLook Person(int skin, int hair, HairStyle style, int shirt, int trousers, int boots = 0x3A3128) => Neutral with
    {
        Skin = C(skin), Hair = C(hair), HairStyle = style, Ribbon = 0, Shirt = C(shirt), Trousers = C(trousers), Boots = C(boots),
        VestStyle = VestStyle.None, Vest = 0, Sash = 0, Trim = 0,
    };

    /// <summary>Lumi: grey-blue tunic, a yellow headband and sash, dark trousers.</summary>
    public static DollLook Lumi => Person(0xD9A988, 0x2A221E, HairStyle.Short, 0x5A7A8A, 0x3A4048) with { Sash = C(0xE8C35A), Trim = C(0xE8C35A), Headband = C(0xE8C35A) };

    /// <summary>Tomé: green tunic, a conical straw hat, brown trousers.</summary>
    public static DollLook Tome => Person(0xC99E79, 0x4A3A2A, HairStyle.Short, 0x6A7A5A, 0x4A4030) with { Hat = C(0xC9B060), HatStyle = HatStyle.Cone, HatBand = C(0x6A7A5A), Sash = C(0x8A6A3A), Trim = C(0x8A6A3A) };

    /// <summary>Mei (dona-chá): teal tunic, a cream apron, a coral head scarf.</summary>
    public static DollLook Mei => Person(0xD9A880, 0x302A28, HairStyle.Bun, 0x426D79, 0x2C4855) with { Apron = C(0xBCA988), Headband = C(0xCA7658) };

    /// <summary>Brasa, the smith: bare arms, a leather apron, a red headband, barefoot-dark boots.</summary>
    public static DollLook Brasa => Person(0xB9805A, 0x1A1410, HairStyle.Short, 0x5A4A40, 0x2A221A, 0x1C1915) with { BareArms = true, Apron = C(0x4A2E1E), Headband = C(0xB8402E), Sash = C(0x2A1A10), Trim = C(0x6A4A30) };

    private static DollLook Pedestre(int shirt, int accent, int trousers, int skin, int hair, HairStyle style) =>
        Person(skin, hair, style, shirt, trousers) with { Sash = C(accent), Trim = C(accent) };

    /// <summary>The four passers-by of the Cais (index 0..3: Indigo, Plum, Olive, Teal).</summary>
    public static DollLook Passerby(int index) => (index & 3) switch
    {
        0 => Pedestre(0x526F87, 0x91A5AC, 0x352922, 0xC99E79, 0x352922, HairStyle.Short),
        1 => Pedestre(0x895C71, 0xB98C93, 0x302820, 0xC88E6B, 0x302820, HairStyle.Bun) with { Ribbon = C(0xD4B184) },
        2 => Pedestre(0x67734B, 0xACB074, 0x584135, 0xB98265, 0x2A1E18, HairStyle.Short),
        _ => Pedestre(0x4D8581, 0x86A59A, 0x38312A, 0xD9A880, 0x2A2420, HairStyle.Tail) with { Headband = C(0xC19860) },
    };

    /// <summary>The look of a Cais person by the id the village uses ("lumi", "tome", "mei", "dona-cha", "tratador", "brasa"), or null.</summary>
    public static DollLook? ByName(string who) => who switch
    {
        "lumi" => Lumi, "tome" => Tome, "mei" or "dona-cha" => Mei, "brasa" => Brasa, "tratador" => Passerby(2),
        _ => null,
    };

    /// <summary>Every look by name (the board uses it).</summary>
    public static IEnumerable<KeyValuePair<string, DollLook>> All()
    {
        yield return new("lumi", Lumi); yield return new("tome", Tome); yield return new("mei", Mei); yield return new("brasa", Brasa);
        for (int i = 0; i < 4; i++) yield return new($"passante{i}", Passerby(i));
    }
}
