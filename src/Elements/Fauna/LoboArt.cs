using System;
using Godot;

namespace SpiritOfMurin.Elements;

/// <summary>Which wolf, for its drawing (T08f).</summary>
public enum LoboPapel
{
    /// <summary>A common wolf.</summary>
    Comum,
    /// <summary>The pack's alpha: bigger, heavier shoulders and ruff, faint red pigments.</summary>
    Alfa,
    /// <summary>A pup (pedido 2026-12-02): small (<c>shape.filhote</c>), round, big head, short snout, soft brown-grey coat.</summary>
    Filhote,
}

/// <summary>A wolf's coat.</summary>
public enum LoboPelagem
{
    /// <summary>Black, charcoal.</summary>
    Negro,
    /// <summary>Silver-grey to white.</summary>
    Cinza,
}

/// <summary>What a wolf is doing, for its drawing.</summary>
public enum LoboFase
{
    /// <summary>Lying down, the tail curled.</summary>
    Deitado,
    /// <summary>Walking (patrolling, going home).</summary>
    Andando,
    /// <summary>Nose to the ground.</summary>
    Farejando,
    /// <summary>Up, ears forward, tail out: it noticed you.</summary>
    Alerta,
    /// <summary>The howl: the muzzle pointed up.</summary>
    Uivando,
    /// <summary>Running.</summary>
    Correndo,
    /// <summary>Circling in the ring: a low trot, head low, eyes on you.</summary>
    Cercando,
    /// <summary>The bite's warning: crouched, ears back, hackles up, the tail straight back (the red ! over it).</summary>
    Agachado,
    /// <summary>The bite: stretched in the leap, jaws open.</summary>
    Bote,
    /// <summary>After the bite: off balance, head turned — the opening.</summary>
    Recuperando,
    /// <summary>Running off: the tail tucked, the ears back.</summary>
    Recuando,
    /// <summary>Head down over a catch.</summary>
    Comendo,
    /// <summary>Dead (the carcass): on its side.</summary>
    Morto,
}

/// <summary>Everything a wolf's drawing needs at one moment (local pixels, origin at its feet).</summary>
public struct LoboPose
{
    /// <summary>Common or alpha.</summary>
    public LoboPapel Papel;
    /// <summary>The coat.</summary>
    public LoboPelagem Pelagem;
    /// <summary>What it is doing.</summary>
    public LoboFase Fase;
    /// <summary>+1 facing right, −1 facing left.</summary>
    public int Lado;
    /// <summary>Seconds running (the gait, the tail, the howl).</summary>
    public float T;
    /// <summary>True for the Alfa Carmesim.</summary>
    public bool Carmesim;
    /// <summary>0 … 1 through the bite's warning (the red ! pops in).</summary>
    public float Aviso;
    /// <summary>True to draw the red ! during the warning.</summary>
    public bool Marca;
    /// <summary>0–1: a white flash after a hit.</summary>
    public float Flash;
    /// <summary>The shape (<c>plains_lobo.json</c> → <c>shape</c>; 0 = the defaults).</summary>
    public LoboForma Forma;
    /// <summary>Atelier 05: 0 … 1 through the attack's moment — the leap travelled in the <see cref="LoboFase.Bote"/>
    /// (<see cref="LoboArt.ProgressoBote"/>), the recovery spent in <see cref="LoboFase.Recuperando"/>.</summary>
    public float Progresso;
    /// <summary>Atelier 05: the fraction of the warning at which the aim locks (<c>tell_track_fraction</c>; 0 = 0.7). The
    /// weight finishes sinking onto the hocks at that instant.</summary>
    public float Trava;
    // 11A: sinais de apresentação. Não participam de mira, velocidade ou colisão.
    public int Vista;
    public bool Finta, Cobertura, Farejo, Recorte;
    public float Despertar;
    public float? Passada;
    public float Ritmo, Curva, Freio;
}

/// <summary>The wolf's shape, in data (<c>assets/data/plains/plains_lobo.json</c> → <c>shape</c>).</summary>
public struct LoboForma
{
    /// <summary>Body length, px.</summary>
    public float Corpo;
    /// <summary>Snout length past the head, px.</summary>
    public float Focinho;
    /// <summary>Ear height, px.</summary>
    public float Orelha;
    /// <summary>Tail length, px.</summary>
    public float Cauda;
    /// <summary>Leg length, px.</summary>
    public float Perna;
    /// <summary>The alpha's scale.</summary>
    public float Alfa;
    /// <summary>The pup's scale (pedido 2026-12-02).</summary>
    public float Filhote;

    /// <summary>The values the board was drawn with.</summary>
    public static LoboForma Padrao => new() { Corpo = 16, Focinho = 4, Orelha = 4, Cauda = 9, Perna = 7, Alfa = 1.25f, Filhote = 0.6f };

    /// <summary>The pup's shape: every length × <see cref="Filhote"/>, the snout shorter still (<see cref="LoboArt.FilhoteFocinho"/>).</summary>
    public readonly LoboForma DoFilhote() => new()
    {
        Corpo = Corpo * Filhote, Focinho = Mathf.Max(1, Focinho * Filhote * LoboArt.FilhoteFocinho), Orelha = Mathf.Max(2, Orelha * Filhote),
        Cauda = Cauda * Filhote, Perna = Mathf.Max(3, Perna * Filhote * LoboArt.FilhotePerna), Alfa = Alfa, Filhote = Filhote,
    };

    /// <summary>This shape, with any 0 value replaced by the default.</summary>
    public readonly LoboForma OuPadrao()
    {
        var d = Padrao;
        return new LoboForma
        {
            Corpo = Corpo > 0 ? Corpo : d.Corpo, Focinho = Focinho > 0 ? Focinho : d.Focinho, Orelha = Orelha > 0 ? Orelha : d.Orelha,
            Cauda = Cauda > 0 ? Cauda : d.Cauda, Perna = Perna > 0 ? Perna : d.Perna, Alfa = Alfa > 0 ? Alfa : d.Alfa,
            Filhote = Filhote > 0 ? Filhote : d.Filhote,
        };
    }
}

/// <summary>Ateliê 11A. Guardião 9/4. Uma malha para a campanha, mostruários e carcaças.</summary>
public static class LoboArt
{
    public const float FilhoteFocinho = 0.5f, FilhotePerna = 0.85f;
    internal static float Ciclo(float speed) => Mathf.Lerp(16,42,Mathf.SmoothStep(25,119,speed));
    public const float AterrissagemBote = 0.75f;
    public static float ProgressoBote(float seconds, float distance, float speed) =>
        Mathf.Clamp(seconds * Mathf.Max(1, speed) / Mathf.Max(1, distance), 0, 1);

    // Índices 0–5 da prancha B, depois olho, pigmento, presa, esforço, segundo olho e tinta.
    private static Color[] Tons(string a, string b, string c, string d, string e, string f, bool raro = false) =>
        [new("#"+a), new("#"+b), new("#"+c), new("#"+d), new("#"+e), new("#"+f), new(raro ? "#ff653e" : "#ffcd69"),
         new("#a44b37"), new("#fff0c6"), new(raro ? "#ff5933" : "#a94b38"), new("#eab361"), new("#100f13")];

    private static readonly Color[] Negro = Tons("11141a", "1a1e27", "303948", "414956", "65758b", "9baebd");
    private static readonly Color[] Cinza = Tons("3a3943", "565b67", "6e7378", "a2a7a6", "c1c6bf", "e6e8e0");
    private static readonly Color[] Alfa = Tons("14161c", "262b36", "363c50", "4a5163", "8a91a2", "ccd2d0");
    private static readonly Color[] Carmesim = Tons("0c0809", "140f13", "2a1f26", "4a3640", "804049", "e2463a", true);
    private static readonly Color[] Filhote = Tons("24201d", "463f3a", "594f48", "6a615a", "a89c90", "d5c4aa");
    private static readonly Color SombraCor = new(8/255f, 10/255f, 8/255f, 0.35f);

    // Também usado por CervoArt e FalcaoArt.
    internal static Rect2 Encaixe(float x, float y, float w, float h)
    {
        float x0 = Mathf.Round(x), x1 = Mathf.Round(x + w), y0 = Mathf.Round(y), y1 = Mathf.Round(y + h);
        if (x1 <= x0) { x0 = Mathf.Floor(x + w / 2); x1 = x0 + 1; }
        if (y1 <= y0) { y0 = Mathf.Floor(y + h / 2); y1 = y0 + 1; }
        return new Rect2(x0, y0, x1 - x0, y1 - y0);
    }
    [ThreadStatic] private static Quadro? _quadro;
    private static Quadro Montar(LoboPose p)
    {
        var q = _quadro ??= new Quadro();
        q.Montar(p);
        return q;
    }

    public static Rect2 Caixa(LoboPose p) => Montar(p).Limites();

    public static void Draw(CanvasItem c, LoboPose p) => Montar(p).Pintar(c);

    // Coordenadas locais antes de aplicar o porte. O desenho é espelhado somente na saída.
    private readonly record struct P(double X, double Y);

    private sealed class Quadro
    {
        private const int W = 192, H = 128, X0 = 96, Y0 = 96;
        private readonly byte[] _tinta = new byte[W * H];
        private readonly Color[] _cores = new Color[12];
        private int _x0, _x1, _y0, _y1;
        private double _z, _u, _theta, _quadril, _ombro, _tras, _frente, _salto, _finta;
        private double _hx, _hy, _cos, _sin, _cabeca;
        private bool _cria, _alfa, _raro, _cinza, _repouso, _morto, _voo, _corre, _anda;
        private LoboForma _forma;
        private LoboPose _p;
        private Vector2 _marca;
        private Rect2 _sombra;

        // A prancha arredonda meios pixels para o inteiro superior, inclusive em x negativo.
        private static int Ar(double n) => (int)Math.Floor(n + 0.5);
        private int Px(double n) => Ar(n * _z);
        private void Faixa(int x, int y, int len, int cor)
        {
            if (y < -Y0 + 2 || y >= H - Y0 - 2) return;
            int fim = Math.Min(W - X0 - 3, x + len - 1);
            x = Math.Max(-X0 + 2, x);
            if (fim < x) return;
            _tinta.AsSpan((Y0+y)*W + X0+x, fim-x+1).Fill((byte)(cor+1));
            _x0 = Math.Min(_x0, x); _x1 = Math.Max(_x1, fim);
            _y0 = Math.Min(_y0, y); _y1 = Math.Max(_y1, y);
        }

        private void Ponto(double x, double y, int cor, double w = 1, double h = 1)
        {
            int n = Math.Max(1, Px(h)), largura = Math.Max(1, Px(w));
            for (int i = 0; i<n; i++) Faixa(Px(x), Px(y)+i, largura, cor);
        }

        private void Linha(P a, P b, int cor, double w = 1)
        {
            int x = Px(a.X), y = Px(a.Y), dx = Px(b.X)-x, dy = Px(b.Y)-y;
            int n = Math.Max(1, (int)Math.Ceiling(Math.Sqrt(dx*dx+dy*dy))), l = Math.Max(1, Px(w));
            for (int i = 0; i <= n; i++)
            {
                int u = Ar(x+dx*(double)i/n), v = Ar(y+dy*(double)i/n);
                for (int j = 0; j<l; j++) Faixa(u, v+j, l, cor);
            }
        }

        // Interseções na grade nativa. O maior polígono é o torso de dez vértices.
        private void Plano(int cor, params ReadOnlySpan<P> pontos)
        {
            Span<int> xs = stackalloc int[12];
            int lo = H, hi = -H;
            foreach (var p in pontos) { lo = Math.Min(lo, Px(p.Y)); hi = Math.Max(hi, Px(p.Y)); }
            for (int y = lo; y<hi; y++)
            {
                int n = 0;
                P a = pontos[^1];
                foreach (var b in pontos)
                {
                    int y1 = Px(a.Y), y2 = Px(b.Y);
                    if ((y1 <= y) != (y2 <= y))
                    {
                        int x = Px(a.X);
                        xs[n++] = Ar(x+(Px(b.X)-x)*(double)(y-y1)/(y2-y1));
                    }
                    a = b;
                }
                xs[..n].Sort();
                for (int j = 0; j+1<n; j += 2) Faixa(xs[j], y, xs[j+1]-xs[j]+1, cor);
            }
        }

        public void Montar(LoboPose p)
        {
            // Somente a faixa de linhas ocupada pelo quadro anterior precisa ser limpa.
            if (_y1 >= _y0) Array.Clear(_tinta, (_y0+Y0)*W, (_y1-_y0+1)*W);
            _x0 = _y0 = 128; _x1 = _y1 = -128;
            _p = p; _forma = p.Forma.OuPadrao();
            _cria = p.Papel == LoboPapel.Filhote; _alfa = p.Papel == LoboPapel.Alfa;
            _raro = _alfa && p.Carmesim; _cinza = !_alfa && !_cria && p.Pelagem == LoboPelagem.Cinza;
            var pal = _cria ? Filhote : _raro ? Carmesim : _alfa ? Alfa : _cinza ? Cinza : Negro;
            for (int i = 0;i<pal.Length;i++)
                _cores[i] = p.Flash>0 && i != 11 ? pal[i].Lerp(Colors.White, Mathf.Clamp(p.Flash*3, 0, 0.85f)) : pal[i];
            _z = _alfa ? _forma.Alfa : _cria ? _forma.Filhote : 1;
            int raio = Px(_forma.Corpo/2)+3;
            _sombra = new Rect2(-raio, -1, 2*raio, 3);
            var fase = p.Fase;
            _morto = fase == LoboFase.Morto;
            _repouso = _morto || fase == LoboFase.Deitado;
            _voo = fase == LoboFase.Bote;
            _corre = fase is LoboFase.Correndo or LoboFase.Recuando;
            _anda = (fase is LoboFase.Andando or LoboFase.Cercando) && !p.Finta;
            double ciclo = p.T*(_corre ? 2.65 : _anda ? 1.55 : fase == LoboFase.Comendo ? 1.3 : 0.52);
            _u = _morto ? 0 : p.Finta || fase is LoboFase.Bote or LoboFase.Recuperando or LoboFase.Uivando
                ? Math.Clamp(p.Progresso, 0, 1) : fase == LoboFase.Agachado ? p.Aviso : ciclo-Math.Floor(ciclo);
            if ((_anda || _corre) && p.Passada is float passada) _u = passada;
            _theta = Math.Tau*_u;
            _salto = _voo ? Math.Sin(Math.PI*_u) : 0;
            _finta = p.Finta ? Math.Sin(Math.PI*_u) : 0;
            double uivo = fase == LoboFase.Uivando ? Math.Min(1, 1.7*Math.Sin(Math.PI*_u)) : 0;
            double peso = fase == LoboFase.Agachado ? 0.6+0.4*_u : fase == LoboFase.Recuperando ? Math.Min(1, (1-_u)/0.3) : 0;
            double respiro = _morto ? 0 : 0.6*Math.Sin(_theta);
            double oscila = _corre ? -.9+.86*Math.Sin(2*_theta+.4) : _anda ? -0.8*Math.Abs(Math.Sin(_theta)) : respiro;
            double extensao = _voo ? 3*_salto : _corre ? Math.Cos(_theta+.55)*1.65 : 0;
            double curto = (1-Math.Abs(p.Vista)*0.19)*_forma.Corpo/16;
            _quadril = (-6-extensao)*curto; _ombro = (5+extensao)*curto-_finta;
            double y = _repouso ? -6+respiro : -6-_forma.Perna+oscila+peso*2-_salto*4+(_voo ? Math.Max(0, (_u-0.75)*4) : 0);
            bool come = fase is LoboFase.Farejando or LoboFase.Comendo;
            _frente = y-2-uivo*2+peso*2+_finta*2+(come ? 2 : 0)+p.Vista*1.4;
            _tras = y-p.Vista*1.3+(_repouso ? 1 : 0);
            if (_corre)
            {
                _frente += .85*Math.Sin(_theta+.5);
                _tras -= 1.05*Math.Sin(_theta-.18);
            }
            _frente += p.Freio*1.65;
            if (_repouso) _frente = y;
            if (p.Cobertura) { _frente -= 2; _ombro++; }
            if (fase == LoboFase.Cercando && !p.Finta) { _frente += 2; _tras++; }
            if (fase == LoboFase.Recuando) { _frente++; _tras += 2; }
            if (fase == LoboFase.Agachado) _tras += 3*Math.Min(1, _u/(p.Trava>0 ? p.Trava : 0.7));
            if (!_repouso)
            {
                _frente += (-6-_frente)*p.Despertar;
                _tras += (-5-_tras)*p.Despertar;
                y += (-6-y)*p.Despertar;
            }
            Cauda();
            Pata(false, false); Pata(true, false);
            Corpo(y);
            Pata(false, true); Pata(true, true);
            _hx = _ombro+(_morto ? 6 : _repouso ? 4 : 5)-uivo*2-peso*2;
            _hy = _morto ? -3 : _repouso ? _frente+2 : _frente-1-uivo*4+(come ? 8+Math.Sin(_theta) : p.Farejo ? 5 : _finta*2)+p.Vista;
            if (_corre) _hy -= .62*oscila + .45*Math.Sin(_theta+.5);
            Juba();
            Cabeca(uivo, come, peso);
        }

        private void Cauda()
        {
            P anterior = new(_quadril-2, _tras+2);
            double comprimento = (_p.Fase == LoboFase.Recuando ? 0.42 : _cria ? 0.74 : 0.93)*_forma.Cauda/9;
            for (int j = 0;j <= 13;j++)
            {
                double a = j/13d, x = _quadril-2-j*comprimento;
                double y = _tras+1+(_repouso ? 2 : _voo ? 1 : _p.Fase == LoboFase.Recuando ? 10 : _cinza ? 5 : 8)*Math.Sin(a*1.65)
                    +a*(_morto ? 0 : Math.Sin(_theta-a*2)*(_corre ? 3 : 1.5))-(_raro ? 3*a*a : 0);
                int w = 1+Ar(2.6*Math.Sin(a*Math.PI));
                P ponta = new(x, y + _p.Curva*a*a*4);
                Linha(anterior, ponta, 1, w);
                Ponto(x, y-1, _raro && a>0.7 ? 5 : 3, 1, w*0.66);
                if (j<9) Ponto(x, y-1, 4);
                anterior = ponta;
            }
        }

        private void Pata(bool dianteira, bool perto)
        {
            double x = (dianteira ? _ombro : _quadril)+(perto ? -1 : 2);
            double y = (dianteira ? _frente : _tras)+3;
            float speed = _p.Passada.HasValue ? _p.Ritmo : _corre ? 118 : 34;
            // Blend the contact windows instead of switching all four feet in one frame.
            double trot = Mathf.SmoothStep(36,52,speed);
            double gallop = _corre ? Mathf.SmoothStep(66,86,speed) : 0;
            double start = (perto ? 0 : .5)+(dianteira ? .25 : 0);
            double diagonal = dianteira == perto ? .5 : 0;
            double run = (dianteira ? .05 : .55)+(perto ? .105 : 0);
            if (start > diagonal+.5) start -= 1;
            if (run > diagonal+.5) run -= 1;
            start = (start+(diagonal-start)*trot)*(1-gallop)+run*gallop;
            double phase = (_u+1-start)%1;
            double stance = .58-.16*trot-.15*gallop;
            double swing = Math.Max(0,(phase-stance)/(1-stance));
            double range = Ciclo(speed)*stance*.5;
            double passo = !_anda && !_corre ? 0 : range*(phase<stance ? 1-2*phase/stance : -Math.Cos(Math.PI*swing));
            double pe = x+(dianteira ? 1 : -1)+passo+(dianteira ? 6 : -6)*_salto+(dianteira ? _finta*(perto ? 3 : -1) : 0);
            if (_anda || _corre)
            {
                // Cancel shoulder excursion while planted. Return only above the ground.
                double baseX = (dianteira ? 5 : -6)*(1-Math.Abs(_p.Vista)*.19)*_forma.Corpo/16;
                pe += baseX - (dianteira ? _ombro : _quadril);
            }
            double sola = -1-(_voo ? _salto*(dianteira ? 6 : 5) : (_anda||_corre) ?
                Math.Sin(Math.PI*swing)*(2+1.2*trot+1.4*gallop) : 0);
            double joelho = x+(dianteira ? -2 : 2)+passo*0.22, jy = y+(_repouso ? 1 : 3);
            double jarrete = (joelho+pe)/2+(dianteira ? 0.4 : -2), ay = (jy+sola)/2;
            if (_p.Fase == LoboFase.Recuperando && dianteira)
            {
                double carga = Math.Min(1, (1-_u)/0.3);
                joelho -= carga;
                pe += (perto ? 2 : -1)*carga;
                jarrete = (joelho+pe)/2;
            }
            if (_p.Cobertura && dianteira) pe += perto ? 2 : -1;
            if (_p.Fase == LoboFase.Agachado && !dianteira) { jarrete -= 2; ay = sola-1; }
            if (_voo && _u >= AterrissagemBote && dianteira) { sola = -1; pe++; }
            if (_repouso)
            {
                pe = x+(_morto ? (dianteira ? 5 : -3) : dianteira ? 4 : 3);
                sola = _morto ? 1 : -1;
                jy = Math.Min(jy, -2); ay = -1;
            }
            int tom = perto ? 3 : 1;
            Linha(new(x-1, y-1), new(joelho-1, jy-1), tom, dianteira ? 2 : 3);
            Linha(new(joelho, jy), new(jarrete, ay), perto ? 2 : 0, 2);
            Linha(new(jarrete, ay), new(pe, sola), tom);
            Ponto(pe, sola, tom, 3);
            if (!perto) return;
            Linha(new(x-1, y-1), new(joelho-1, jy-1), 4);
            Ponto(pe+1, sola, 4);
        }

        private void Corpo(double y)
        {
            double h = _quadril, f = _ombro, b = _tras, t = _frente;
            double ventre = _repouso ? -1 : y+4, peito = _repouso ? -1 : t+9;
            Plano(2, new(h-3, b+2), new(h, b-1), new(0, y), new(f, t-1), new(f+4, t+2),
                new(f+2, peito), new(f-1, peito), new(0, ventre), new(h+3, ventre+1), new(h-2, b+6));
            Plano(3, new(h-3, b+1), new(h, b-1), new(0, y), new(f, t-1), new(f+2, t+4),
                new(0, ventre-1), new(h+2, b+5), new(h-2, b+5));
            Linha(new(h-2, b), new(h, b-1), 4);
            Linha(new(h+1, b), new(0, y), 2);
            Linha(new(0, y), new(f, t-1), 4);
            if (_cinza) Plano(2, new(h, b), new(0, y), new(f, t), new(f-3, t+3), new(0, y+1), new(h+2, b+3));
            if (_p.Recorte && !_morto) Linha(new(h, b-1), new(h+2, b-1), _raro ? 4 : 5);
        }

        private void Juba()
        {
            double f = _ombro, t = _frente, peito = _repouso ? -1 : t+9;
            Plano(3, new(f-4, t+1), new(f+1, t-5), new(_hx+2, _hy-1), new(_hx+1, _hy+3), new(f+2, peito), new(f-1, t+4));
            int tufos = _cria ? 3 : 5;
            for (int j = 0;j<tufos;j++)
            {
                double x = f+1-j*0.36, y = t-5+j*2+(_corre?.75*Math.Sin(_theta-.35*j):0);
                bool par = j%2 == 0;
                double w = (_cria ? 3 : 6)+(par ? 1 : 0)+(_raro && par ? 2 : 0)+(!_cria && !_alfa && !_cinza && j == 0 ? 1 : 0);
                P ponta = new(x-w, y+(_raro ? -2 : j>0 ? 2 : 0));
                Plano(par ? 3 : 2, new(x+2, y), ponta, new(x-1, y+3));
                Linha(ponta, new(x-1, y), _raro ? 5 : j>0 ? 3 : 4);
            }
            Plano(_cinza ? 5 : 4, new(_hx, _hy+1), new(_hx+2, _hy+2), new(f+2, peito), new(f+1, t+4));
            if (!_cria) Linha(new(f-2, t), new(f, t-1), _alfa ? (_raro ? 5 : 7) : 4);
            if (!_alfa) return;
            if (_p.Fase == LoboFase.Agachado) Ponto(_quadril-1, -3, 9, 2);
            if (_voo) Ponto(f, t+4, 9, 2);
            if (_p.Fase == LoboFase.Recuperando) Ponto(f+2, -4, 9, 2);
        }

        private P Face(double x, double y) => new(_hx+_cabeca*(x*_cos-y*_sin), _hy+_cabeca*(y*_cos+x*_sin));
        private void Detalhe(double x, double y, int cor, double altura = 1)
        {
            var a = Face(x, y);
            Ponto(a.X, a.Y, cor, 1, altura);
        }
        private void Cabeca(double uivo, bool come, double peso)
        {
            double angulo = -0.94*uivo+(come ? 0.65 : _p.Farejo ? 0.37 : 0);
            (_sin, _cos) = Math.SinCos(angulo);
            _cabeca = _cria ? 1.42 : 1;
            double orelha = peso>0 || _corre ? 3 : _morto ? 4 : _repouso ? 2 : 2*_p.Despertar;
            double altura = 2+_forma.Orelha;
            Plano(1, Face(0, -1), Face(2-orelha, -altura), Face(3, -1));
            Plano(3, Face(-3, 1), Face(-2, -3), Face(1, -3), Face(3, -1), Face(3, 2), Face(0, 3));
            Plano(3, Face(-3, -1), Face(-3-orelha, -altura-(_cria ? 1 : 0)), Face(0, -2));
            Linha(Face(-3-orelha, 1-altura), Face(-2, -2), 2);
            double sn = (_cria ? 4 : _p.Vista != 0 ? 5 : 6)*_forma.Focinho/4;
            int boca = uivo>0 || _voo || _p.Fase == LoboFase.Agachado ? 1 : 0;
            Plano(4, Face(1, 0), Face(3, -1), Face(sn, 0), Face(sn, 2), Face(1, 2));
            Linha(Face(1, 2), Face(sn-1, 2+boca), 0);
            Linha(Face(1, 3), Face(sn-1, 3+boca), _cinza ? 5 : 3);
            Detalhe(sn, 0, 0, 2);
            Linha(Face(-1, -2), Face(2, -2), 4);
            P olho = Face(1, -1);
            Ponto(olho.X, olho.Y, 0, 2);
            if (!_repouso) Detalhe(2, -1, 6);
            if (boca != 0) Detalhe(sn-1, 2, 8);
            if (_p.Vista>0 && !_repouso)
            {
                // Três quartos frontal. A ponte vem para dentro e as duas orelhas se separam.
                Detalhe(0, -1, _raro ? 6 : 10);
                if (_p.Vista == 2) Linha(Face(3, 1), Face(sn, 2), 2);
            }
            if (_p.Vista<0)
            {
                Linha(Face(0, -1), Face(2, -1), 3);
                Plano(2, Face(-3, 1), Face(-2, -2), Face(1, -1), Face(0, 3));
            }
            if (_p.Recorte && !_morto) Detalhe(1, -2, _raro ? 4 : 5);
            _marca = new Vector2((_p.Lado<0 ? -1 : 1)*Px(_hx), Math.Min(Px(_hy-10), _y0-4));
        }

        private bool Aviso => _p.Marca && _p.Fase == LoboFase.Agachado;
        private Rect2 Retangulo(int x, int y, int largura, int altura) =>
            new(_p.Lado<0 ? -x-largura : x, y, largura, altura);

        public Rect2 Limites()
        {
            var caixa = _sombra.Merge(Retangulo(_x0-1, _y0-1, _x1-_x0+3, _y1-_y0+3));
            return Aviso ? caixa.Merge(new Rect2(_marca.X-2, _marca.Y-12, 4, 14)) : caixa;
        }

        private byte Amostra(int i)
        {
            if (_tinta[i] != 0) return _tinta[i];
            return (_tinta[i-1]|_tinta[i+1]|_tinta[i-W]|_tinta[i+W]|_tinta[i-W-1]|
                _tinta[i-W+1]|_tinta[i+W-1]|_tinta[i+W+1]) != 0 ? (byte)12 : (byte)0;
        }

        public void Pintar(CanvasItem c)
        {
            c.DrawRect(_sombra, _voo ? new Color(SombraCor, 0.17f) : SombraCor);
            // Emitir apenas faixas visíveis e unir vizinhos de mesma cor, inclusive no contorno.
            for (int y = _y0-1;y <= _y1+1;y++)
            {
                int inicio = _x0-1;
                byte anterior = 0;
                for (int x = inicio;x <= _x1+2;x++)
                {
                    byte cor = x>_x1+1 ? (byte)0 : Amostra((y+Y0)*W+x+X0);
                    if (cor == anterior) continue;
                    if (anterior != 0) c.DrawRect(Retangulo(inicio, y, x-inicio, 1), _cores[anterior-1]);
                    inicio = x; anterior = cor;
                }
            }
            if (Aviso) AmeacaArt.Draw(c, _marca, _p.Aviso);
        }
    }
}
