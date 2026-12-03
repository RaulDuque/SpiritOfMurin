using System.Collections.Generic;
using Godot;

namespace SpiritOfMurin.Game;

/// <summary>
/// The items' pictures, drawn in code as pixel art (the HTML prototype's drawItemIcon style), centred on a
/// point and scaled by whole pixels. Each item has its own silhouette so it can be recognised in the bag:
/// the knife, the herb, the meat, the hide, the flint, the branch, the coins and the prologue's items.
/// Unknown ids get a plain bundle. T06b: the items that were confused in the bag (and the ores that had no picture) are
/// drawn from pixel grids at the end of this file, chosen by the creator on the icon board.
/// </summary>
public static class ItemIcons
{
    private static readonly Color Ink = new("#2a2118");

    /// <summary>Draws the icon of <paramref name="id"/> centred at <paramref name="c"/>, each art pixel <paramref name="s"/> screen pixels.</summary>
    public static void Draw(CanvasItem ci, string id, Vector2 c, float s = 2)
    {
        void R(float x, float y, float w, float h, string col) => ci.DrawRect(new Rect2(c.X + x * s, c.Y + y * s, w * s, h * s), new Color(col));
        void O(float x, float y, float w, float h) => ci.DrawRect(new Rect2(c.X + (x - 1) * s, c.Y + (y - 1) * s, (w + 2) * s, (h + 2) * s), Ink);
        if (DrawGrid(ci, id, c, s)) return; // T06b: the drawings chosen on the icon board (pixel grids, below)
        string key = id.StartsWith("grama_sangue") ? "grama" : id;
        switch (key)
        {
            case "galho_rijo": // a forked brown branch
                O(-6, 0, 12, 2); R(-6, 0, 12, 2, "#7a5a3a"); R(-6, 0, 12, 1, "#9a7a52"); R(2, -3, 2, 3, "#7a5a3a"); R(3, -4, 1, 1, "#5f8f4a"); R(-3, 2, 1, 2, "#6a4a2c"); break;
            case "faca_pedra": // flint blade bound to a wooden grip
                O(-6, -1, 12, 3); R(-1, -1, 7, 3, "#9a988e"); R(0, -1, 6, 1, "#d6d4ca"); R(-6, -1, 5, 3, "#7a5a3a"); R(-2, -2, 1, 5, "#c8b48a"); R(-4, -2, 1, 5, "#c8b48a"); break;
            case "pata_serrilhada": case "lamina_jade": // T08c: the serrated leg — green knee, pale toothed blade (jade for the mantis's)
                {
                    bool jade = id == "lamina_jade";
                    O(-6, -2, 13, 4); R(-6, -2, 3, 4, jade ? "#3fae7e" : "#7c9a46"); R(-6, 1, 3, 1, jade ? "#1f6e4c" : "#4f6630");
                    R(-3, -1, 10, 2, jade ? "#e6f4e4" : "#e2dab0"); R(-2, 0, 1, 1, "#3a3424"); R(0, 0, 1, 1, "#3a3424"); R(2, 0, 1, 1, "#3a3424"); R(4, 0, 1, 1, "#3a3424"); R(6, -1, 1, 1, "#3a3424");
                    break;
                }
            case "quitina_leve": case "quitina_jade": // T08c: a curved plate of chitin with a pale rim
                {
                    string g = id == "quitina_jade" ? "#3fae7e" : "#7c9a46", d = id == "quitina_jade" ? "#1f6e4c" : "#4f6630";
                    O(-5, -4, 10, 7); R(-5, -3, 10, 6, g); R(-4, -4, 8, 1, g); R(-5, 2, 10, 1, d); R(-3, -2, 6, 1, id == "quitina_jade" ? "#92e6be" : "#a8be68"); R(-1, -3, 1, 5, d); break;
                }
            case "pele_raposa_rasgada": case "pele_raposa": case "pele_raposa_fina": case "pele_prateada_rasgada": case "pele_prateada": // T08d: a stretched pelt, red or silver, cream belly; rags for the torn one
                {
                    bool silver = id.StartsWith("pele_prateada"), torn = id.EndsWith("rasgada");
                    string fur = silver ? "#8e8c88" : id == "pele_raposa_fina" ? "#d8702e" : "#c8642a", dark = silver ? "#4e4c4a" : "#94461e";
                    O(-6, -4, 12, 9); R(-5, -4, 10, 9, fur); R(-6, -3, 1, 2, dark); R(5, -3, 1, 2, dark); R(-6, 3, 1, 2, dark); R(5, 3, 1, 2, dark);
                    R(-2, -1, 4, 4, "#f0e2c8"); if (torn) { R(-3, -4, 1, 2, "#2a2118"); R(2, 2, 2, 1, "#2a2118"); }
                    break;
                }
            case "pelo_lunar": // T08i: a tuft of silver-white fur with a glint
                O(-5, -4, 10, 8); R(-5, -3, 10, 6, "#c9d2dc"); R(-4, -4, 6, 2, "#eef3f8"); R(-2, 0, 5, 2, "#ffffff"); R(3, -4, 1, 1, "#cfe6ff"); R(-4, 2, 2, 1, "#9aa6b4"); break;
            case "couro_casca_ferro": // T08i: a near-black hide with grey-metal plates
                O(-6, -4, 12, 9); R(-5, -4, 10, 9, "#2b2826"); R(-6, -3, 1, 2, "#151316"); R(5, -3, 1, 2, "#151316"); R(-6, 3, 1, 2, "#151316"); R(5, 3, 1, 2, "#151316");
                R(-4, -3, 3, 2, "#7e848c"); R(0, -3, 3, 2, "#7e848c"); R(-2, 0, 3, 2, "#7e848c"); R(-4, -3, 3, 1, "#c4cad2"); R(0, -3, 3, 1, "#c4cad2"); break;
            case "presa_pesada": // T08i: a long, dense, almost metallic tusk
                O(-5, -5, 10, 10); R(-4, 2, 3, 3, "#8a7a6a"); R(-2, 0, 2, 3, "#f2ead4"); R(0, -2, 2, 3, "#f2ead4"); R(2, -4, 2, 3, "#e0d8c4"); R(3, -5, 1, 1, "#c4cad2"); R(-1, 1, 1, 1, "#c4cad2"); break;
            case "penas_voo": // T08g: two long flight feathers, barred
                O(-5, -5, 10, 10); R(-4, 3, 8, 1, "#3a2a1e"); R(-3, -5, 2, 8, "#6b4a32"); R(-2, -4, 1, 6, "#c8b490"); R(1, -4, 2, 7, "#5a3e2a"); R(2, -3, 1, 5, "#c8b490"); R(-3, -2, 2, 1, "#2e2018"); R(1, 0, 2, 1, "#2e2018"); break;
            case "pluma_leve": // T08g: a white-blue plume with a breath of wind
                O(-4, -5, 8, 10); R(-1, -5, 2, 9, "#dfe9f2"); R(-3, -3, 2, 4, "#c8dcea"); R(1, -4, 2, 5, "#c8dcea"); R(0, 4, 1, 1, "#7f9fbe"); R(3, -2, 2, 1, "#bfe6ff"); break;
            case "garras_falcao": // T08g: curved yellow-black talons on a foot
                O(-5, -4, 10, 8); R(-2, -4, 3, 4, "#e8c040"); R(-5, 0, 2, 3, "#2a2420"); R(-2, 0, 2, 4, "#2a2420"); R(1, 0, 2, 3, "#2a2420"); R(3, -1, 2, 2, "#2a2420"); break;
            case "couro_resistente_rasgado": case "couro_resistente": case "couro_resistente_intacto": case "couro_runico": // T08f: a thick grey hide; holes in the torn one; crimson rune-stripes on the runic one
                {
                    bool runic = id == "couro_runico";
                    string fur = runic ? "#2a1f26" : id == "couro_resistente_intacto" ? "#6a7080" : "#555b68", dark = runic ? "#140f13" : "#30343e";
                    O(-6, -4, 12, 9); R(-5, -4, 10, 9, fur); R(-6, -3, 1, 2, dark); R(5, -3, 1, 2, dark); R(-6, 3, 1, 2, dark); R(5, 3, 1, 2, dark);
                    R(-3, 0, 6, 3, runic ? "#4a3640" : "#9aa0ac");
                    if (id == "couro_resistente_rasgado") { R(-3, -3, 1, 2, "#16140f"); R(2, 1, 2, 1, "#16140f"); }
                    if (runic) { R(-4, -3, 1, 5, "#b4202c"); R(-1, -4, 1, 3, "#e2463a"); R(2, -3, 1, 5, "#b4202c"); R(-2, 2, 4, 1, "#b4202c"); }
                    break;
                }
            case "carne_lobo": case "carne_lobo_assada": // T08f: a dark, sinewy cut
                {
                    bool roast = id.EndsWith("assada");
                    O(-5, -3, 10, 7); R(-5, -3, 10, 7, roast ? "#6a3a20" : "#86302e"); R(-4, -2, 2, 1, roast ? "#b0803e" : "#d8a090"); R(1, -1, 3, 1, roast ? "#4a2410" : "#5a1c1c"); R(-2, 1, 4, 1, roast ? "#b0803e" : "#d8a090");
                    break;
                }
            case "presas_lobo": case "presa_sangrenta": // T08f: two long curved fangs (the blood one stained red)
                {
                    bool blood = id == "presa_sangrenta";
                    string fang = "#ece4d0", tip = blood ? "#b4202c" : "#c8bc9a";
                    O(-4, -5, 8, 10); R(-3, -5, 2, 6, fang); R(-2, 1, 1, 2, tip); R(1, -5, 2, 6, fang); R(2, 1, 1, 2, tip);
                    if (blood) { R(-3, -5, 2, 2, "#b4202c"); R(1, -4, 1, 2, "#e2463a"); }
                    break;
                }
            case "ossos": // T08f: two crossed bones
                O(-5, -4, 10, 8); R(-5, -4, 2, 2, "#e2dcc4"); R(-3, -2, 6, 2, "#e2dcc4"); R(3, 0, 2, 2, "#e2dcc4"); R(3, -4, 2, 2, "#c8c0a4"); R(-5, 0, 2, 2, "#c8c0a4"); break;
            case "fogueira_pedras": // T19: the kit: a ring of stones with two crossed logs tied on top
                O(-6, -1, 12, 6); O(-4, -6, 8, 4);
                R(-6, 1, 3, 3, "#6b6a60"); R(-2, 2, 4, 3, "#3b3a34"); R(3, 1, 3, 3, "#6b6a60"); R(-4, -1, 3, 2, "#3b3a34"); R(1, -1, 3, 2, "#6b6a60");
                R(-4, -6, 8, 2, "#5a3e28"); R(-3, -4, 6, 2, "#7a5a3a"); R(-1, -6, 2, 4, "#c9b48a"); break;
            case "caldo_ossos": // T19: broth in the cracked shell: a pale bone across, steam
                O(-6, -1, 12, 6); R(-6, -1, 12, 6, "#6b5a3a"); R(-5, 0, 10, 2, "#c99a5a"); R(-5, 0, 10, 1, "#e0b878"); R(-3, -2, 6, 2, "#e2dcc4"); R(-6, 4, 12, 1, "#4a3d28");
                R(-2, -6, 1, 3, "#d8d0c0"); R(1, -7, 1, 3, "#d8d0c0"); break;
            case "cha_erva_agua": // T19: a clay cup of pale jade tea with a leaf and steam
                O(-4, -2, 8, 7); R(-4, -2, 8, 7, "#8a5a3a"); R(-3, -1, 6, 2, "#8fe8c8"); R(-3, -1, 6, 1, "#b8f4dc"); R(4, 0, 2, 3, "#8a5a3a"); R(-4, 4, 8, 1, "#5a3a24");
                R(-1, -2, 2, 1, "#3f8f5a"); R(-2, -6, 1, 3, "#d8d0c0"); R(1, -7, 1, 3, "#d8d0c0"); break;
            case "infusao_amarga": // T19: a dark cup, bitter brown with a curl of root and willow bark
                O(-4, -2, 8, 7); R(-4, -2, 8, 7, "#5a4632"); R(-3, -1, 6, 2, "#7a4a2a"); R(-3, -1, 6, 1, "#9a6a3a"); R(4, 0, 2, 3, "#5a4632"); R(-4, 4, 8, 1, "#3a2c20");
                R(-2, -4, 1, 3, "#c9a46a"); R(1, -5, 2, 1, "#8a7a5a"); R(2, -4, 1, 2, "#8a7a5a"); break;
            case "gorro_pele": // T19: the fur cap: brown crown, cream turned-up band, the seam
                O(-5, -5, 10, 9);
                R(-3, -5, 6, 1, "#7d6247"); R(-4, -4, 8, 3, "#7d6247"); R(-2, -4, 3, 2, "#a08263"); R(0, -4, 1, 3, "#2e2219"); R(-5, -1, 10, 1, "#7d6247");
                R(-5, 0, 10, 3, "#cdbd9e"); R(-4, 0, 3, 1, "#e8dcc2"); R(1, 0, 3, 1, "#e8dcc2"); R(-5, 3, 10, 1, "#a8977a"); break;
            case "colete_pele": // T19: the wolf-leather vest folded: two leather panels, the grey fur collar, the cord
                O(-6, -6, 12, 12); R(-6, -6, 12, 12, "#5f4c3d"); R(-6, -6, 3, 12, "#3b2f26"); R(3, -6, 3, 12, "#7d6752");
                R(-1, -4, 2, 10, "#f5eedc"); R(-6, -6, 12, 2, "#8a857b"); R(-4, -6, 3, 1, "#b4ae9f"); R(1, -6, 3, 1, "#b4ae9f");
                R(1, -2, 1, 1, "#c9b48a"); R(1, 1, 1, 1, "#c9b48a"); R(1, 4, 1, 1, "#c9b48a"); break;
            case "agulha_osso": // T08f: a thin bone needle with its eye
                O(-1, -6, 2, 12); R(-1, -6, 2, 11, "#e2dcc4"); R(-1, -5, 1, 1, "#16140f"); R(0, 4, 1, 2, "#a8a28a"); break;
            case "couro_macio_rasgado": case "couro_macio": case "couro_macio_intacto": // T08e: a soft tan hide, pale belly; holes in the torn one, a sheen on the whole one
                {
                    string tan = id == "couro_macio_intacto" ? "#b07a48" : "#9a6a3e", dark = "#6e4a2a";
                    O(-6, -4, 12, 9); R(-5, -4, 10, 9, tan); R(-6, -3, 1, 2, dark); R(5, -3, 1, 2, dark); R(-6, 3, 1, 2, dark); R(5, 3, 1, 2, dark);
                    R(-3, 0, 6, 3, "#d8c09a");
                    if (id == "couro_macio_rasgado") { R(-3, -3, 1, 2, "#2a2118"); R(2, 1, 2, 1, "#2a2118"); R(-1, 3, 1, 1, "#2a2118"); }
                    if (id == "couro_macio_intacto") R(-4, -3, 4, 1, "#d6a878");
                    break;
                }
            case "carne_cervo": case "carne_cervo_assada": // T08e: a dark, lean cut
                {
                    bool roast = id.EndsWith("assada");
                    O(-5, -3, 10, 7); R(-5, -3, 10, 7, roast ? "#7a4022" : "#9a3a36"); R(-4, -2, 4, 1, roast ? "#c08a48" : "#e8b8a8"); R(2, 1, 2, 2, roast ? "#5a2e14" : "#6e2424");
                    break;
                }
            case "chifre_cervo": // T08e: an antler beam with its tines
                O(-5, -5, 10, 10); R(-4, 3, 2, 2, "#9c8862"); R(-3, -1, 1, 4, "#d9c9a3"); R(-2, -3, 1, 2, "#d9c9a3"); R(-1, -5, 1, 2, "#d9c9a3");
                R(-2, 0, 3, 1, "#d9c9a3"); R(0, -2, 3, 1, "#d9c9a3"); R(2, -4, 2, 1, "#d9c9a3"); break;
            case "chifre_cristal": // T08e: the translucent antler with the Ki inside
                O(-5, -5, 10, 10); R(-4, 3, 2, 2, "#7fd3da"); R(-3, -1, 1, 4, "#c8f2f4"); R(-2, -3, 1, 2, "#c8f2f4"); R(-1, -5, 1, 2, "#c8f2f4");
                R(-2, 0, 3, 1, "#c8f2f4"); R(0, -2, 3, 1, "#c8f2f4"); R(2, -4, 2, 1, "#c8f2f4"); R(-3, 1, 1, 1, "#8ff7e4"); R(-1, -4, 1, 1, "#ffffff"); break;
            case "lascas_cristal": // T08e: shards of the cracked crystal
                O(-5, -3, 10, 7); R(-5, 0, 3, 2, "#c8f2f4"); R(-1, -3, 2, 4, "#c8f2f4"); R(2, -1, 3, 3, "#a8dfe4"); R(0, -2, 1, 1, "#8ff7e4"); break;
            case "carne_raposa": case "carne_raposa_assada": // T08d: a lean cut
                {
                    bool roast = id.EndsWith("assada");
                    O(-5, -3, 10, 7); R(-5, -3, 10, 7, roast ? "#8a4a26" : "#b84a46"); R(-4, -2, 3, 1, roast ? "#c8904a" : "#f0c8b8"); R(2, 1, 2, 2, roast ? "#6a3618" : "#8a2e2e");
                    break;
                }
            case "dentes_raposa": // T08d: two thin fangs on a strip of gum
                O(-4, -4, 8, 8); R(-4, -4, 8, 2, "#8a3e3a"); R(-3, -2, 1, 5, "#ece4d0"); R(2, -2, 1, 5, "#ece4d0"); R(-1, -2, 2, 2, "#ece4d0"); break;
            case "cauda_raposa": case "cauda_raposa_prateada": // T08d: the bushy tail, pale tip
                {
                    bool silver = id == "cauda_raposa_prateada";
                    O(-6, -3, 12, 6); R(-6, -1, 3, 2, silver ? "#4e4c4a" : "#94461e"); R(-3, -3, 6, 6, silver ? "#5a5856" : "#c8642a"); R(3, -2, 3, 4, silver ? "#ffffff" : "#f6f1e4");
                    break;
                }
            case "pele_cobra": // T08b: a coiled strip of scaled skin
                O(-6, -4, 12, 8); R(-6, -4, 12, 8, "#6e7438"); R(-5, -3, 2, 2, "#3a3e1c"); R(-1, -1, 2, 2, "#3a3e1c"); R(3, -3, 2, 2, "#3a3e1c"); R(-6, 2, 12, 2, "#c8bc80"); break;
            case "glandula_veneno": case "glandula_jade": // T08b: a small sac with a drop
                {
                    string g = id == "glandula_jade" ? "#2fa878" : "#9ab83a";
                    O(-4, -4, 8, 8); R(-4, -3, 8, 6, g); R(-3, -4, 6, 1, g); R(-2, -2, 2, 2, "#e8f0c0"); R(1, 4, 2, 2, g); break;
                }
            case "carapaca_rachada": case "casco_espiritual": // T08b: the shell, cracked or mossy
                {
                    bool spirit = id == "casco_espiritual";
                    O(-6, -4, 12, 8); R(-6, -3, 12, 6, "#5e5a34"); R(-5, -4, 10, 1, "#86804a"); R(-2, -3, 1, 6, "#3c3a22"); R(2, -3, 1, 6, "#3c3a22"); R(-6, 2, 12, 1, "#7a6a40");
                    if (spirit) { R(-5, -3, 3, 2, "#4e7a3a"); R(3, -2, 3, 2, "#4e7a3a"); R(0, -6, 1, 2, "#5a9a6a"); R(-1, -7, 3, 1, "#bff0d8"); }
                    else { R(0, -3, 1, 2, "#16140f"); R(1, -1, 1, 2, "#16140f"); }
                    break;
                }
            case "erva_agua": // T08b: the spirit herb, pale jade leaves
                O(-4, -5, 8, 10); R(0, -2, 1, 7, "#5a9a6a"); R(-3, -3, 3, 2, "#bff0d8"); R(1, -5, 3, 2, "#bff0d8"); R(-2, 1, 2, 2, "#8ad8b0"); R(1, 0, 3, 2, "#8ad8b0"); break;
            case "penas_faisao": case "penas_cauda_de_fogo": // T08a: two long feathers, the shaft and the barbs
                {
                    string f = id == "penas_cauda_de_fogo" ? "#b03a5a" : "#b07444", d = id == "penas_cauda_de_fogo" ? "#7a2e48" : "#6e4a30";
                    O(-5, -6, 4, 12); O(1, -5, 4, 11);
                    R(-5, -6, 4, 12, f); R(-4, -6, 1, 12, "#e6dcc4"); R(-5, -2, 4, 1, d); R(-5, 2, 4, 1, d);
                    R(1, -5, 4, 11, f); R(2, -5, 1, 11, "#e6dcc4"); R(1, -1, 4, 1, d); R(1, 3, 4, 1, d);
                    break;
                }
            case "carne_macia": case "carne_rija": case "carne_macia_assada": case "carne_rija_assada": case "carne_ave": case "carne_ave_assada": case "carne_tartaruga": case "carne_tartaruga_assada":
                {
                    bool roast = id.EndsWith("assada"), tough = id.Contains("rija");
                    string flesh = roast ? (tough ? "#7a3f22" : "#9a5a2c") : tough ? "#a8383a" : "#d8606a", fat = roast ? "#c8904a" : "#f0c8b8";
                    O(-5, -3, 9, 7); R(-5, -3, 9, 7, flesh); R(-4, -2, 3, 2, fat); R(1, 1, 2, 2, fat); R(4, -1, 3, 2, "#efe4c8"); R(6, -2, 1, 1, "#efe4c8"); R(6, 1, 1, 1, "#efe4c8");
                    if (roast) { R(-5, 3, 9, 1, "#4a2a14"); }
                    break;
                }
            case "pele_rasgada": case "pele_comum": case "pele_fina":
                {
                    string hide = id == "pele_fina" ? "#c8a878" : id == "pele_comum" ? "#a8845a" : "#8f6f4a";
                    O(-6, -4, 12, 9); R(-5, -4, 10, 9, hide); R(-6, -3, 1, 2, hide); R(5, -3, 1, 2, hide); R(-6, 3, 1, 2, hide); R(5, 3, 1, 2, hide);
                    R(-3, -2, 6, 1, "#d8c098"); if (id == "pele_rasgada") { R(1, 0, 1, 4, "#5a3a24"); R(2, 2, 2, 1, "#5a3a24"); }
                    break;
                }
            case "couro_rasgado": case "couro_comum": case "couro_grosso":
                {
                    string lea = id == "couro_grosso" ? "#4a2e1c" : id == "couro_comum" ? "#6a4228" : "#7a5234";
                    O(-6, -4, 12, 8); R(-6, -4, 12, 8, lea); R(-6, -4, 12, 1, "#8a6244"); R(-4, -1, 8, 1, "#3a2414"); if (id == "couro_rasgado") R(2, 0, 1, 4, "#2a1a10");
                    break;
                }
            case "presa_javali": case "presa_espiritual":
                {
                    string tusk = id == "presa_espiritual" ? "#d4fbf6" : "#e6dcc0";
                    O(-5, -4, 10, 9); R(-4, 2, 2, 2, tusk); R(-3, 0, 2, 2, tusk); R(-2, -2, 2, 2, tusk); R(-1, -4, 2, 2, tusk);
                    R(2, 2, 2, 2, tusk); R(3, 0, 2, 2, tusk); R(3, -2, 1, 2, tusk);
                    if (id == "presa_espiritual") { R(-5, -5, 1, 1, "#6fd8d2"); R(4, -4, 1, 1, "#6fd8d2"); R(0, 4, 1, 1, "#6fd8d2"); }
                    break;
                }
            case "tendao": O(-5, -3, 10, 6); R(-5, -1, 10, 2, "#efe4c8"); R(-3, -3, 2, 2, "#d8ccb0"); R(1, 1, 2, 2, "#d8ccb0"); R(-5, 1, 2, 1, "#c8b8a0"); break;
            case "tira_amarracao": O(-6, -2, 12, 4); R(-6, -2, 12, 2, "#a8845a"); R(-6, 0, 12, 2, "#8f6f4a"); R(-2, -2, 1, 4, "#5a3a24"); R(2, -2, 1, 4, "#5a3a24"); break;
            case "bolsa_simples": // a tied pouch
                O(-5, -4, 10, 10); R(-4, -1, 8, 7, "#8f6f4a"); R(-5, 1, 10, 4, "#8f6f4a"); R(-2, -4, 4, 3, "#a8845a"); R(-3, -1, 6, 1, "#5a3a24"); R(-3, 2, 2, 2, "#a8845a"); break;
            case "moedas": // a stack of coins
                O(-5, -3, 10, 8); R(-5, 1, 10, 3, "#c9a14a"); R(-5, 1, 10, 1, "#f0d27a"); R(-4, -2, 8, 3, "#d4ae58"); R(-4, -2, 8, 1, "#f5dc8a"); R(-1, -3, 2, 1, "#fff2c0"); R(-5, 4, 10, 1, "#8a6a2a"); break;
            // pedido 14, Entrega 5: tools and the materials of trees, rocks and bamboo
            case "pa_velha": case "pa_lapidada": // T10: the shovel (its drawing in src/Elements/Tools/PaArt.cs)
                Elements.PaArt.Icon(ci, id, c, s); break;
            // T11 — the torch and the caves' materials
            case "tocha": // a stick with a resin head and a small flame
                O(-1, -2, 2, 9); R(-1, -2, 2, 9, "#7a5a3a"); O(-2, -5, 4, 3); R(-2, -5, 4, 3, "#d4862a"); R(-1, -7, 2, 2, "#ffe08a"); R(0, -8, 1, 1, "#fff2c0"); break;
            case "cristal_opaco": // a milky crystal
                O(-3, -6, 6, 11); R(-3, -4, 6, 7, "#c8d8dc"); R(-2, -6, 4, 2, "#e4eef0"); R(1, -4, 2, 7, "#9fb4ba"); R(-1, -3, 1, 3, "#f4fbff"); break;
            case "pedra_umida": // a smooth dark wet stone with a shine
                O(-5, -3, 10, 6); R(-5, -2, 10, 5, "#4d4a44"); R(-3, -3, 6, 1, "#6b665c"); R(-3, -1, 2, 1, "#cfe9f2"); R(-4, 2, 8, 1, "#2c2a27"); break;
            case "seda_aranha": // a coil of pale thread
                O(-4, -4, 8, 8); R(-4, -4, 8, 8, "#e8e4d8"); R(-3, -3, 6, 6, "#c8c0b0"); R(-1, -1, 2, 2, "#e8e4d8"); R(3, 2, 3, 1, "#e8e4d8"); break;
            case "garra_urso": // a curved dark claw
                O(-3, -5, 5, 10); R(-3, -5, 3, 4, "#e8e0d0"); R(-2, -1, 3, 3, "#c8b8a0"); R(0, 2, 2, 3, "#8f7458"); R(-3, -5, 1, 1, "#ffffff"); break;
            case "tora": // a log with its rings
                O(-6, -3, 12, 6); R(-6, -3, 12, 6, "#7a5a3a"); R(-6, -3, 12, 1, "#9a7a52"); R(3, -3, 3, 6, "#c9a26a"); R(4, -1, 1, 2, "#8a6a3e"); break;
            case "resina": // an amber drop
                O(-3, -4, 6, 8); R(-2, -4, 4, 2, "#e8a13a"); R(-3, -2, 6, 4, "#d4862a"); R(-2, 2, 4, 2, "#a8641a"); R(-1, -3, 1, 2, "#ffe08a"); break;
            case "quartzo": // a pale crystal
                O(-3, -6, 6, 11); R(-2, -6, 4, 2, "#f4fbff"); R(-3, -4, 6, 7, "#cfe6ee"); R(1, -4, 2, 7, "#9fc4d2"); R(-2, 3, 4, 2, "#8a877a"); R(-1, -3, 1, 3, "#ffffff"); break;
            case "vara_bambu": // a straight green rod with its rings
                O(-7, -1, 14, 2); R(-7, -1, 14, 2, "#5f8f4a"); R(-7, -1, 14, 1, "#7fae5d"); R(-3, -1, 1, 2, "#3b6332"); R(2, -1, 1, 2, "#3b6332"); R(6, -1, 1, 2, "#d8d29a"); break;
            case "casca_salgueiro": // a curled strip of grey bark
                O(-5, -2, 10, 5); R(-5, -2, 10, 3, "#8a7a5e"); R(-5, 1, 10, 2, "#6a5a44"); R(-5, -2, 10, 1, "#a8987a"); R(3, -2, 2, 5, "#d8c08a"); break;
            case "broto_bambu": // a pale shoot in green sheaths
                O(-3, -5, 6, 10); R(-2, -5, 4, 3, "#e6e0a8"); R(-3, -2, 6, 5, "#7fae5d"); R(-3, 3, 6, 2, "#5f8f4a"); R(0, -2, 1, 5, "#4d7a3c"); break;
            // T18b — the spear, the bone daggers and the whetstone
            case "lanca_bambu": // a long pale bamboo shaft on the diagonal, dark nodes, a lashed flint point up-right
                {
                    for (int i = 0; i < 13; i++) O(-7 + i, 6 - i, 1, 1);
                    for (int i = 0; i < 13; i++) R(-7 + i, 6 - i, 1, 1, i == 3 || i == 7 ? "#6b5a2c" : "#cdb56a");
                    O(5, -7, 3, 3); R(5, -6, 2, 2, "#8c8a80"); R(6, -7, 2, 1, "#c9c6ba"); R(4, -4, 2, 1, "#e6dcc0");
                    break;
                }
            case "adagas_osso": // two crossed ivory bone blades with strip-wrapped grips
                O(-6, -6, 12, 12);
                for (int i = 0; i < 9; i++) { R(-5 + i, -5 + i, 1, 1, i < 3 ? "#e6dcc0" : "#ebe3cf"); R(4 - i, -5 + i, 1, 1, i < 3 ? "#e6dcc0" : "#ebe3cf"); }
                R(-5, -5, 2, 2, "#8a7a5a"); R(3, -5, 2, 2, "#8a7a5a"); R(3, 3, 1, 1, "#bdb39b"); R(-4, 3, 1, 1, "#bdb39b");
                break;
            case "pedra_amolar": // a flat dark wet stone set on a pale rough stone, a bright line where blades pass
                O(-6, -3, 12, 7); R(-6, 0, 12, 4, "#8f877a"); R(-6, 3, 12, 1, "#6a6458"); R(-5, -3, 10, 3, "#3e4a4c"); R(-5, -3, 10, 1, "#5c6c70"); R(-3, -2, 6, 1, "#c9d6d8");
                break;
            // T18 — weapons, robes and hats (their drawings on the body are in src/Elements/Armas|Roupas|Capacetes)
            case "sabre_ferro": // the worn iron sabre on the diagonal, grip down-left, a one-pixel bend and a nick in the edge
                {
                    for (int i = 0; i < 10; i++) { int b = i >= 4 && i <= 7 ? 1 : 0; O(-1 + i - b, 1 - i - b, 2, 1); }
                    O(-4, 0, 1, 1); O(0, 4, 1, 1); O(-6, 3, 4, 4);
                    for (int i = 0; i < 10; i++) { int b = i >= 4 && i <= 7 ? 1 : 0; R(-1 + i - b, 1 - i - b, 1, 1, "#b9b8ae"); if (i != 6) R(i - b, 1 - i - b, 1, 1, "#dcd8c8"); }
                    R(8, -9, 1, 1, "#dcd8c8");
                    for (int k = 0; k < 5; k++) R(-4 + k, k, 1, 1, "#4a4640");
                    R(-3, 3, 2, 2, "#3b2a1f"); R(-5, 4, 2, 2, "#3b2a1f"); R(-6, 6, 1, 1, "#4a4640"); R(1, -1, 1, 1, "#6e5844");
                    break;
                }
            case "tunica_viajante": // folded raw linen, crossed collar, worn-jade sash with its knot, a patch
                O(-6, -6, 12, 12); R(-6, -6, 12, 12, "#b3ad97"); R(-6, -6, 3, 12, "#8a846f"); R(3, -6, 3, 12, "#d6d2bf");
                R(2, -6, 1, 1, "#8a846f"); R(1, -5, 1, 1, "#8a846f"); R(0, -4, 1, 1, "#8a846f"); R(-1, -3, 1, 1, "#8a846f");
                R(-6, -1, 12, 2, "#4f7a64"); R(-6, 1, 12, 1, "#3a5a4b"); R(2, -2, 2, 2, "#6e5a40"); R(2, 3, 2, 2, "#8a846f");
                break;
            case "tunica_verde": // the creator's tunic: ivory, jade trim, deep-green sash and the gold buckle
                O(-6, -6, 12, 12); R(-6, -6, 12, 12, "#f5eedc"); R(-6, -6, 3, 12, "#cbb37c"); R(-1, -6, 1, 5, "#2f7a53"); R(2, -6, 1, 5, "#2f7a53");
                R(-6, -1, 12, 2, "#2f7a53"); R(-6, 1, 12, 1, "#1c4f35"); R(2, -1, 2, 2, "#f5cb5c"); R(-6, 5, 12, 1, "#2f7a53");
                break;
            case "chapeu_bambu": // the woven bamboo hat seen from a little above: the brim, the low crown and its cord
                O(-8, 0, 16, 3); O(-4, -4, 8, 4);
                R(-8, 0, 16, 3, "#7f8757"); R(-7, 2, 14, 1, "#5c6340"); R(-5, 0, 10, 1, "#98a06a");
                R(-4, -4, 8, 4, "#7f8757"); R(-2, -4, 3, 3, "#98a06a"); R(-4, -1, 8, 1, "#1c4f35"); R(0, -1, 1, 1, "#2f7a53");
                break;
            case "trouxa_viajante": // the traveller's bundle (T18)
                O(-6, -4, 12, 8); R(-6, -4, 12, 8, "#b3ad97"); R(-6, 2, 12, 2, "#8a846f"); R(-1, -4, 2, 8, "#4f7a64"); R(5, -7, 2, 5, "#3b2a1f"); R(4, -3, 4, 1, "#4a4640");
                break;
            // the prologue (prototype icons)
            case "espada": O(-7, -1, 14, 3); R(-2, -1, 9, 2, "#eef3f2"); R(-2, 1, 9, 1, "#b8c0c0"); R(-4, -2, 1, 5, "#c79e4e"); R(-7, -1, 3, 3, "#7a5a3a"); break;
            case "prata": R(-5, 0, 10, 3, "#c9ccd0"); R(-6, -2, 3, 3, "#e3e6ea"); R(3, -2, 3, 3, "#e3e6ea"); R(-2, -3, 4, 3, "#f4f6f7"); R(-5, 2, 10, 1, "#8e9196"); break;
            case "balsamo": R(-4, -2, 8, 7, "#8a5a3a"); R(-3, -4, 6, 2, "#a87048"); R(-2, -6, 4, 2, "#3f8f5a"); R(-3, 0, 6, 2, "#7fd08a"); R(2, -1, 1, 5, "#6a4128"); break;
            case "pedra": R(-1, -6, 2, 1, "#8fe8d8"); R(-3, -5, 6, 3, "#4fc0b0"); R(-4, -2, 8, 3, "#3aa89a"); R(-3, 1, 6, 2, "#2f8a80"); R(-1, 3, 2, 1, "#2f8a80"); R(-2, -4, 2, 2, "#d8fff6"); break;
            case "erva": R(0, -4, 1, 10, "#4f8a3a"); R(-4, -2, 4, 2, "#7fbf5a"); R(1, -4, 4, 2, "#7fbf5a"); R(-3, 1, 3, 2, "#6aa84a"); R(1, 2, 3, 2, "#6aa84a"); R(-1, -6, 3, 2, "#eef4d6"); break;
            case "faixa": R(-6, -2, 12, 4, "#a28f58"); R(-6, -2, 12, 1, "#c8b37a"); R(3, 2, 2, 5, "#a28f58"); R(0, 2, 2, 4, "#8f7c48"); break;
            case "pingente": R(0, -7, 1, 3, "#c79e4e"); R(-3, -4, 6, 1, "#5fc9a0"); R(-4, -3, 1, 6, "#5fc9a0"); R(3, -3, 1, 6, "#3fa880"); R(-3, 3, 6, 1, "#3fa880"); R(-1, 4, 2, 4, "#8f2d2d"); break;
            default: O(-4, -4, 8, 8); R(-4, -4, 8, 8, "#a89878"); R(-4, -1, 8, 1, "#5a3a24"); break;
        }
    }

    // ---------------------------------------------------------------------------------------------------------------
    // T06b — the drawings chosen on the icon board (user-docs/relatorios/2026-12-02-t06b-prancha-icones.html).
    // Each one is a grid of characters: '.' is empty, every other character is a colour of its palette. The ink outline
    // is added around every filled pixel (the 8 neighbours), except the "glow" characters (sparkles without an outline).
    // To change a drawing, edit its rows or its palette here; the board shows the same grids.
    // ---------------------------------------------------------------------------------------------------------------

    private sealed record Grid(string[] Rows, Dictionary<char, string> Pal, string Glow = "");
    private readonly record struct Run(int X, int Y, int W, Color C);
    private static readonly Dictionary<string, Run[]> _runs = new();

    private static Dictionary<char, string> Pal(params (char k, string c)[] p) { var d = new Dictionary<char, string>(); foreach (var (k, c) in p) d[k] = c; return d; }

    private static readonly Dictionary<char, string> Flint = Pal(('a', "#e8eaee"), ('b', "#7b8290"), ('c', "#555b68"), ('d', "#3a3f4a"));
    private static readonly Dictionary<char, string> Stone = Pal(('a', "#b4b0a0"), ('b', "#8a877a"), ('c', "#5d5b51"), ('k', "#3b3a34"));
    private static readonly Dictionary<char, string> IronOre = Pal(('k', "#4a4642"), ('g', "#2f2c29"), ('r', "#d0703a"), ('R', "#8a4a2a"), ('h', "#6a645e"));
    private static readonly Dictionary<char, string> Gold = Pal(('a', "#f8e08a"), ('b', "#e0b040"), ('c', "#9a7426"), ('W', "#fffbe0"), ('z', "#fff6b0"));
    private static readonly Dictionary<char, string> Root = Pal(('l', "#5f8f4a"), ('b', "#a87a4a"), ('B', "#6e4a2a"), ('E', "#e8d040"), ('W', "#fff6a8"));
    private static Dictionary<char, string> Herb(string tip, string blade = "#5f9a44", string dark = "#3f7a30") => Pal(('g', blade), ('G', dark), ('r', tip), ('t', "#c8b48a"));
    private static Dictionary<char, string> Tool(bool lap) => Pal(('a', "#e8e6dc"), ('b', lap ? "#b8b6ac" : "#8c8a80"), ('h', lap ? "#7fae5d" : "#7a5a3a"), ('H', lap ? "#5a8a40" : "#5a3e28"), ('t', "#c8b48a"));

    private static readonly string[] HerbRows = { "rr..rr..rr", "gg..gg..gg", "gG..gG..gG", ".gG.gG.gG.", ".gG.gG.gG.", "..gggggg..", "...tttt...", "...gGGg...", "..gG..Gg.." };
    private static readonly string[] AxeRows = { "..abb.....", ".abbbbtt..", "abbbbbhh..", "abbbbbhh..", "abbbbbhh..", ".abbbbtt..", "..abb.hh..", "......hh..", "......hh..", "......hh..", "......hH..", "......HH.." };
    private static readonly string[] PickRows = { "...bbbbbbbb...", ".abbbbttbbbba.", "abb...hh...bba", "ab....hh....ba", "a.....hh.....a", "......hh......", "......hh......", "......hh......", "......hh......", "......hH......", "......HH......" };

    private static readonly Dictionary<string, Grid> Grids = new()
    {
        // Sílex: a sharp bluish flake (proposal A)
        ["carne_ave"] = new(new[] { ".........bb.", "........b.bb", ".......bb.b.", "...ffffbfb..", "..fmmmmmfb..", ".fmlmmmmd...", ".fmlmmmdf...", ".fmmmmdf....", "..fdddf.....", "...fff......" }, Pal(('f', "#4b2e29"), ('m', "#b44952"), ('l', "#efa7a0"), ('d', "#823748"), ('b', "#e9d8af"))),
        ["carne_ave_assada"] = new(new[] { ".........bb.", "........b.bb", ".......bb.b.", "...ffffbfb..", "..fmmmmmfb..", ".fmlmmmmd...", ".fmlmmmdf...", ".fmmmmdf....", "..fdddf.....", "...fff......" }, Pal(('f', "#4b2e29"), ('m', "#ae6940"), ('l', "#e4ae69"), ('d', "#743c28"), ('b', "#e9d8af"))),
        ["carne_macia"] = new(new[] { "....ffff....", "..fflllmff..", ".fmmllmmmdf.", "fmmmmmmllmdf", "fmlmmllmmmdf", ".fmlmmmmdff.", "..ffdddff...", "....fff....." }, Pal(('f', "#4b2e29"), ('m', "#b44952"), ('l', "#efa7a0"), ('d', "#823748"), ('b', "#e9d8af"))),
        ["carne_macia_assada"] = new(new[] { "....ffff....", "..fflllmff..", ".fmmllmmmdf.", "fmmmmmmllmdf", "fmlmmllmmmdf", ".fmlmmmmdff.", "..ffdddff...", "....fff....." }, Pal(('f', "#4b2e29"), ('m', "#ae6940"), ('l', "#e4ae69"), ('d', "#743c28"), ('b', "#e9d8af"))),
        ["carne_rija"] = new(new[] { ".........bb.", "......ffbb.b", "....ffmmbbb.", "..ffmlmmd...", ".fmlmmlmdf..", "fmmlmmmddf..", "fmmmlddff...", ".fdddff.....", "..fff......." }, Pal(('f', "#4b2e29"), ('m', "#b44952"), ('l', "#efa7a0"), ('d', "#823748"), ('b', "#e9d8af"))),
        ["carne_rija_assada"] = new(new[] { ".........bb.", "......ffbb.b", "....ffmmbbb.", "..ffmlmmd...", ".fmlmmlmdf..", "fmmlmmmddf..", "fmmmlddff...", ".fdddff.....", "..fff......." }, Pal(('f', "#4b2e29"), ('m', "#ae6940"), ('l', "#e4ae69"), ('d', "#743c28"), ('b', "#e9d8af"))),
        ["carne_tartaruga"] = new(new[] { "..fffff.....", ".fllmmmff...", "fmlmmlmmmff.", "fmmmllmmmdf.", ".fdmmmlmmdf.", "..ffdddmmdf.", "....ffdddf..", "......fff..." }, Pal(('f', "#4b2e29"), ('m', "#b44952"), ('l', "#efa7a0"), ('d', "#823748"), ('b', "#e9d8af"))),
        ["carne_tartaruga_assada"] = new(new[] { "..fffff.....", ".fllmmmff...", "fmlmmlmmmff.", "fmmmllmmmdf.", ".fdmmmlmmdf.", "..ffdddmmdf.", "....ffdddf..", "......fff..." }, Pal(('f', "#4b2e29"), ('m', "#ae6940"), ('l', "#e4ae69"), ('d', "#743c28"), ('b', "#e9d8af"))),
        ["faca_pedra"] = new(new[] { "..........aa", ".........aba", "........abba", ".......abbca", "......abbca.", ".....abbca..", "....dacca...", "...edda.....", "..eed.......", ".eed........", ".dd........." }, Pal(('a', "#aec3c3"), ('b', "#809195"), ('c', "#465862"), ('d', "#806142"), ('e', "#caa775"))),
        ["galho_rijo"] = new(new[] { ".........ll.", ".....bb.ll..", ".....baab...", "..b..bba....", "..ab.bb.....", "...bbb......", "....baab....", "...ba..bb...", "..ba........", ".ba.........", "bb.........." }, Pal(('a', "#bc9062"), ('b', "#71533b"), ('c', "#637481"), ('d', "#5b4538"), ('e', "#c19e66"), ('l', "#dcc196"), ('m', "#a3764e"))),
        ["pele_comum"] = new(new[] { "ba......ab..", ".baaaaabb...", "..almlma....", "...allma....", "...amlla....", "..ammmmma...", ".baammmaba..", "ba..aaa..ab." }, Pal(('a', "#bc9062"), ('b', "#71533b"), ('c', "#637481"), ('d', "#5b4538"), ('e', "#c19e66"), ('l', "#dcc196"), ('m', "#a3764e"))),
        ["silex"] = new(new[] { "..........a", ".........ab", "........abb", ".......abcb", "......abbcb", ".....abcbbb", "....abbcbbc", "...abcbbbcc", "..abbbcbbcc", ".abcbbbbccc", "abbbbbbcccc", "ddddddddddd" }, Flint),
        // Pedra Bruta: a rounded block with a crack (A)
        ["pedra_bruta"] = new(new[] { "...aaaaaa....", "..abbbbbbaa..", ".abbbbbbbbba.", "abbbbbkbbbbba", "bbbbbbbkbbbbb", "bbbbbbkbbbbbc", "bbbbbbbkbbbcc", "cbbbbbbbbbccc", ".ccbbbbbbccc.", "...ccccccc..." }, Stone),
        // Minério de Ferro: a dark rock with rust crystals coming out of it (A)
        ["minerio_ferro"] = new(new[] { "...r.......r..", "..rR...r..rR..", "..rRr.rRr.rR..", ".hkRkhkRkkRkh.", "hkkkkkkkkkkkkk", "kkgkkkkkkkgkkk", "kkkkkrRkkkkkkk", "kkkkkkRkkkkkkg", ".kkkkkkkkkkkg.", "..gggggggggg.." }, IronOre),
        // Pepita de Ouro: small, with a sparkle (A)
        ["pepita_ouro"] = new(new[] { ".......z...", "......zWz..", ".......z...", "...aaa.....", "..abbba....", ".aWbbbbc...", ".abbbbbcc..", "..bbbbccc..", "...cccc...." }, Gold, "z"),
        // Grama Sangue-de-Coelho: a tied bunch; the tips' red tells the quality (A)
        ["grama_sangue_q0"] = new(HerbRows, Herb("#8a4a3a", "#6a7a3a", "#4e5a2a")),
        ["grama_sangue_q1"] = new(HerbRows, Herb("#c0382e")),
        ["grama_sangue_q2"] = new(HerbRows, Herb("#d8463a")),
        ["grama_sangue_q3"] = new(HerbRows, Herb("#ff6a5a")),
        // Raiz Amarga (the antidote): a root lying down with the bitter yellow core showing (B)
        ["raiz_amarga"] = new(new[] { "..ll........", ".l..l.......", "....b.......", "..bbbbbbbb..", ".bbBbbbbbbEE", "bbbbbbBbbEWE", ".bbbbbbbbbEE", "..bbbbbbbb..", "..b..b.b....", ".b...b..b..." }, Root),
        // Machado: the handle standing, a wide blade on one side only (A)
        ["machado_pedra"] = new(AxeRows, Tool(false)),
        ["machado_lapidado"] = new(AxeRows, Tool(true)),
        // Picareta: the handle standing, the head an arch with two points (A)
        ["picareta_pedra"] = new(PickRows, Tool(false)),
        ["picareta_lapidada"] = new(PickRows, Tool(true)),
        // the ores that had no drawing: each its own silhouette (B)
        ["minerio_cobre"] = new(new[] { "..hhhhhhhh...", ".hoooooooohh.", "hoopPoooooooo", "oooppoooopooO", "oooooooooppOO", "OoooooOooooOO", ".OOOOOOOOOOO." }, Pal(('o', "#c87a3a"), ('O', "#8a4a22"), ('p', "#5fb08a"), ('P', "#3a8a6a"), ('h', "#e8a060"))),
        ["minerio_estanho"] = new(new[] { "..hhhh..", ".hssssS.", ".sddddS.", ".ssssSS.", ".SSSSSS.", ".hssssS.", ".ssssSS.", ".ssssSS.", ".SSSSSS.", ".hssssS.", ".ssssSS.", "..SSSS.." }, Pal(('s', "#c8ccd0"), ('S', "#8a9096"), ('h', "#eef0f2"), ('d', "#3a3e44"))),
        ["carvao"] = new(new[] { "....hhh.....", "...hcccC....", "...ccwcC....", ".hhcccCChhh.", "hcccCCChcccC", "ccwcCChccwcC", "cccCC.cccCCC", ".CCC...CCCC." }, Pal(('c', "#2a2826"), ('C', "#151414"), ('h', "#6a6a74"), ('w', "#b0b8c8"))),
        ["minerio_prata"] = new(new[] { "...hhhh...", ".hhsssS...", "hssS......", "hsS.......", "ssS.......", "ssS.......", "sssS......", ".ssSS.....", "..SSSSS...", "....SS...." }, Pal(('s', "#c8d4e8"), ('S', "#8a96ae"), ('h', "#f4f8ff"))),
        ["minerio_ouro"] = new(new[] { "..aa..aa..aa..", ".abbaabbaabba.", ".bbbbbbbbbbbb.", "kkbbkkkkbbkkkk", "kkkkkkkkkkkkkk", "kkkkbbkkkkkkkg", ".kkkkkkkkkkgg.", "..gggggggggg.." }, Pal(('a', "#fff0a0"), ('b', "#e0b040"), ('k', "#5a5246"), ('g', "#3a342c"))),
        ["jade_bruta"] = new(new[] { "...hhhhh...", ".hhjjjjjj..", "hwjjjjjjjj.", "hjjjjjjjjjJ", "jjjjjjjjjJJ", "jjjjjjjjJJJ", ".jjjjjjJJJ.", "..JJJJJJJ.." }, Pal(('j', "#3fae7e"), ('J', "#1f6e4c"), ('h', "#a6f2c8"), ('w', "#ffffff"))),
        ["obsidiana"] = new(new[] { ".....p..", "....pw..", "...poo..", "...poO..", "..pooO..", "..poOO..", ".pooOO..", ".poOOO..", "pooOOO..", "ooOOOO..", ".OOO...." }, Pal(('o', "#2a2430"), ('O', "#141018"), ('p', "#8a6ab8"), ('w', "#e0d0ff"))),
        ["minerio_mithril"] = new(new[] { ".........ww", "........wmM", ".......wmmM", "......wmmM.", ".....wmmM..", "....wmmM...", "...wmmM....", "..wmmM.....", ".mmMM......", "mM........." }, Pal(('m', "#c8e4f2"), ('M', "#7aa8c2"), ('w', "#ffffff"))),
        ["fragmento_espiritual"] = new(new[] { "z.....z", "...w...", "..wfF..", ".wffFF.", "..fFF..", "...F...", "z.....z" }, Pal(('f', "#6fd8e8"), ('F', "#2a9ab0"), ('w', "#e0ffff"), ('z', "#a8f4ff")), "z"),
        ["pedra_espiritual"] = new(new[] { "...ssss...", ".sssssssS.", "ssscccsssS", "sscwwccssS", "sscwccssSS", "ssscccsSSS", ".ssssSSSS.", "...SSSS..." }, Pal(('s', "#4a5a60"), ('S', "#2c383c"), ('c', "#8ff7e4"), ('w', "#ffffff"))),
        ["minerio_carmesim"] = new(new[] { "..h..h..h....", ".hrhhrhhrh...", "hrrrrrrrrrrh.", "rrvrrrvrrrrrr", "rvvvrvvvrrrrR", "rrvrrrvrrrrRR", "rrrrrrrrrRRRR", ".RRRRRRRRRRR." }, Pal(('r', "#6a2026"), ('R', "#3a1216"), ('v', "#e2463a"), ('h', "#9a3a3a"))),
        // Penas de Jade (had no drawing): one wide jade feather (B)
        ["penas_jade"] = new(new[] { "......jj", ".....jjJ", "....jwjJ", "...jwjJ.", "..jwjJ..", ".jwjJ...", ".wjJ....", "w......." }, Pal(('j', "#3fae7e"), ('J', "#1f6e4c"), ('w', "#e6f4e4"))),
    };

    /// <summary>True when <paramref name="id"/> has a grid drawing (it was drawn).</summary>
    public static bool HasGrid(string id) => Grids.ContainsKey(id);

    /// <summary>Draws the grid of <paramref name="id"/> centred at <paramref name="c"/> (false: the id has no grid).</summary>
    private static bool DrawGrid(CanvasItem ci, string id, Vector2 c, float s)
    {
        if (!Grids.TryGetValue(id, out var g)) return false;
        if (!_runs.TryGetValue(id, out var runs)) _runs[id] = runs = Build(g);
        foreach (var r in runs) ci.DrawRect(new Rect2(c.X + r.X * s, c.Y + r.Y * s, r.W * s, s), r.C);
        return true;
    }

    /// <summary>Turns a grid into horizontal runs of one colour (the outline first, then the colours), centred on (0, 0).</summary>
    private static Run[] Build(Grid g)
    {
        int h = g.Rows.Length, w = 0;
        foreach (var row in g.Rows) w = Mathf.Max(w, row.Length);
        int ox = -w / 2, oy = -h / 2;
        char At(int x, int y) => y < 0 || y >= h || x < 0 || x >= g.Rows[y].Length ? '.' : g.Rows[y][x];
        bool Solid(int x, int y) { char ch = At(x, y); return ch != '.' && !g.Glow.Contains(ch); }
        var cells = new Dictionary<(int, int), Color>();
        for (int y = -1; y <= h; y++)
            for (int x = -1; x <= w; x++)
            {
                if (At(x, y) != '.') continue;
                bool near = false;
                for (int dy = -1; dy <= 1 && !near; dy++) for (int dx = -1; dx <= 1; dx++) if (Solid(x + dx, y + dy)) { near = true; break; }
                if (near) cells[(x, y)] = Ink;
            }
        for (int y = 0; y < h; y++)
            for (int x = 0; x < g.Rows[y].Length; x++)
            {
                char ch = g.Rows[y][x];
                if (ch != '.') cells[(x, y)] = new Color(g.Pal.TryGetValue(ch, out var col) ? col : "#ff00ff");
            }
        var runs = new List<Run>();
        for (int y = -1; y <= h; y++)
            for (int x = -1; x <= w; x++)
            {
                if (!cells.TryGetValue((x, y), out var col)) continue;
                if (cells.TryGetValue((x - 1, y), out var prev) && prev == col) continue; // inside a run already
                int len = 1;
                while (cells.TryGetValue((x + len, y), out var nx) && nx == col) len++;
                runs.Add(new Run(ox + x, oy + y, len, col));
            }
        return runs.ToArray();
    }
}
