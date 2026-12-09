using Godot;
using static SpiritOfMurin.Elements.VilarejoArt;

namespace SpiritOfMurin.Elements;

/// <summary>Corpo e roupa compartilhados pelos moradores do Cais.</summary>
public static class VilarejoPessoasArt
{
    private static readonly Color Pires = new("#c9b88a"), Copo = new("#efe6cf"), Cha = new("#7a9a4a"), CabeloPadrao = new("#3a2a20"),
        ChapeuFita = new("#7a6a3a"), LencoBrilho = new("#fff2b8"), AventalFita = new("#2a1a10");

    /// <summary>The colours of one person.</summary>
    public sealed class Roupa
    {
        /// <summary>Robe.</summary>
        public Color Manto; /** <summary>Robe's shade.</summary> */ public Color Sombra = new(0, 0, 0, 0.25f);
        /// <summary>Skin.</summary>
        public Color Pele = new("#d0a07a"); /** <summary>Trousers.</summary> */ public Color Calca = new("#3a3a30");
        /// <summary>Apron (none when null).</summary>
        public Color? Avental; /** <summary>Sash.</summary> */ public Color? Faixa;
        /// <summary>Hair.</summary>
        public Color? Cabelo; /** <summary>Scarf.</summary> */ public Color? Lenco; /** <summary>Straw hat.</summary> */ public Color? Chapeu;
        /// <summary>Bare arms.</summary>
        public bool BracosNus;
    }

    /// <summary>
    /// A villager's body. <paramref name="atividade"/>, <paramref name="tempo"/>, <paramref name="direcao"/>
    /// and <paramref name="passo"/> (-1..1) are optional; the defaults draw the old static pose.
    /// </summary>
    public static void Pessoa(CanvasItem c, float x, float y, Roupa o, GenteAtividade atividade = GenteAtividade.Idle,
        float tempo = 0f, Vector2 direcao = default, float passo = 0f)
    {
        var Contorno = VilarejoArt.Contorno;
                bool dorme = atividade == GenteAtividade.Rest;
        bool fala = atividade == GenteAtividade.Talk;
        bool cha = atividade == GenteAtividade.ServeTea;
        bool ronda = atividade == GenteAtividade.Patrol;
        float fase = GentePoseArt.Fase(o.Manto);
        int passoPx = Mathf.RoundToInt(Mathf.Clamp(passo, -1f, 1f) * 2f);
        bool anda = passoPx != 0;
        int dir = direcao.X > 0.2f ? 1 : direcao.X < -0.2f ? -1 : 0;
        bool costas = dir == 0 && direcao.Y < -0.5f;
        int resp = anda ? 0 : GentePoseArt.Respira(tempo, fase, dorme ? 1.1f : 1.9f);
        int bob = anda ? -1 : 0;
        int by = resp + bob;
        int marreta = atividade == GenteAtividade.Forge ? GentePoseArt.FaseMarreta(tempo) : 0;
        if (marreta == 1) by = -1; else if (marreta == 2) by = 1;
        float yb = y + by;
        float hx = x + (anda ? dir : 0), hy = yb + (dorme ? 2 : 0);
        int balanco = anda ? Mathf.Sign(passoPx) : 0;

        GentePoseArt.Contato(c, x, y - 1, anda && dir != 0 ? 6 : 4);
        int levA = 0, levB = 0, dxA = 0, dxB = 0;
        if (anda)
        {
            if (dir != 0) { dxA = passoPx; dxB = -passoPx; }
            else if (passoPx > 0) levA = 1;
            else if (passoPx < 0) levB = 1;
        }
        R(c, x - 4 + dxA, y - 10, 3, 9 - levA, o.Calca); R(c, x + 1 + dxB, y - 10, 3, 9 - levB, o.Calca);
        R(c, x - 7, yb - 27, 14, 18, Contorno); R(c, x - 6, yb - 26, 12, 16, o.Manto); R(c, x + 3, yb - 26, 3, 16, o.Sombra);
        if (o.Avental is { } ap) { R(c, x - 5, yb - 22, 10, 13, ap); R(c, x - 5, yb - 22, 10, 1, AventalFita); }
        if (o.Faixa is { } fx) R(c, x - 6, yb - 17, 12, 2, fx);
        var seam = o.Manto.Lerp(o.Pele, 0.2f);
        if (!(o.Manto == VilarejoArt.Silhueta))
        {
            R(c, x - 4, yb - 25, 5, 1, seam);
            R(c, x + 4, yb - 22, 1, 10, o.Sombra);
            R(c, x - 4, yb - 13, 6, 1, seam);
        }
        // Bracos: balancam em oposicao ao passo; na fala o direito faz gesto; no cha segura a xicara.
        int bl = balanco, br = -balanco;
        if (fala && Mathf.Sin(tempo * 7f) > 0.4f) br = -2;
        int raise = cha ? 5 : 0;
        if (o.BracosNus) { R(c, x - 9, yb - 25 + bl, 3, 11, o.Pele); R(c, x + 6, yb - 25 + br, 3, 11 - raise, o.Pele); }
        else
        {
            R(c, x - 9, yb - 25 + bl, 3, 11, o.Manto); R(c, x + 6, yb - 25 + br, 3, 11 - raise, o.Manto);
            R(c, x - 9, yb - 15 + bl, 3, 2, o.Pele); R(c, x + 6, yb - 15 + br - raise, 3, 2, o.Pele);
        }
        if (cha)
        {
            float cx = x + 9, cy = yb - 19;
            R(c, cx - 1, cy + 3, 6, 1, Pires);
            R(c, cx, cy, 4, 3, Copo); R(c, cx + 1, cy, 2, 1, Cha);
            GentePoseArt.Vaporzinho(c, cx + 1, cy, tempo);
        }
        if (ronda) { R(c, x + 9, yb - 40, 2, 39 - by, VilarejoArt.MadeiraEscura); R(c, x + 9, yb - 41, 2, 2, VilarejoArt.Ferro); }
        // Cabeca
        R(c, hx - 5, hy - 37, 10, 10, Contorno);
        bool escuroCabelo = costas;
        R(c, hx - 4, hy - 36, 8, 8, escuroCabelo ? (o.Cabelo ?? CabeloPadrao) : o.Pele);
        if (!costas)
        {
            int olhar = anda ? dir : 0;
            if (dorme) { R(c, hx - 3, hy - 32, 2, 1, Contorno); R(c, hx + 1, hy - 32, 2, 1, Contorno); }
            else { R(c, hx - 2 + olhar, hy - 33, 1, 1, Contorno); R(c, hx + 1 + olhar, hy - 33, 1, 1, Contorno); }
            if (fala && Mathf.Sin(tempo * 9f) > 0f) R(c, hx - 1 + (anda ? dir : 0), hy - 30, 2, 1, Contorno);
        }
        if (o.Cabelo is { } h) R(c, hx - 5, hy - 38, 10, 3, h);
        if (o.Lenco is { } s) { R(c, hx - 6, hy - 39, 12, 5, s); R(c, hx + 4, hy - 35, 4, 3, s); R(c, hx - 6, hy - 39, 12, 1, LencoBrilho); }
        if (o.Chapeu is { } hat)
        {
            R(c, hx - 11, hy - 38, 22, 3, Contorno); R(c, hx - 10, hy - 38, 20, 2, hat); R(c, hx - 5, hy - 42, 10, 5, Contorno); R(c, hx - 4, hy - 41, 8, 4, hat);
            R(c, hx - 10, hy - 37, 20, 1, ChapeuFita);
        }
        GentePoseArt.Balao(c, hx, hy - (o.Chapeu != null ? 43 : 40), atividade, tempo);
    }

}
