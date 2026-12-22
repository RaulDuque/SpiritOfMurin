using Godot;
using System.Collections.Generic;

namespace SpiritOfMurin.Elements;

/// <summary>Modelos da Planície, em coordenadas do pé. As faixas passam pelo mesmo forno das árvores do bosque.</summary>
internal static class NaturezaViva
{
    // obwcr = casca, dmhl = folhagem, feg = flor, musgo e sombra fria
    private static readonly Color[] Pinho = { new("#23252a"), new("#483332"), new("#74503b"), new("#b18153"), new("#936542"),
        new("#163b38"), new("#245844"), new("#427a50"), new("#82ac61"), new("#efcf9b"), new("#778741"), new("#102f32") };
    private static readonly Color[] Rio = { new("#25262b"), new("#463839"), new("#715346"), new("#ba905f"), new("#937456"),
        new("#28493c"), new("#497344"), new("#769843"), new("#b4bf62"), new("#ffd1af"), new("#89974d"), new("#193b37") };
    private static readonly Dictionary<(bool, int, int, int, int), BosqueCamada[]> Modelos = new();

    private static readonly string[] Acervo =
    {
        "pinheiro_agulha_de_aco", "pinheiro_escada_da_serra", "pinheiro_irmaos_da_geada",
        "pinheiro_leque_do_penhasco", "pinheiro_touca_de_neve",
        "salgueiro_broto_da_fonte", "salgueiro_guardiao_oco", "salgueiro_lanterna_de_primavera",
        "salgueiro_ponte_do_rio", "salgueiro_veu_de_jade"
    };

    internal static void Desenhar(CanvasItem c, in ElementPose p, int hv, bool rio, VisibilidadeCopa? copa = null, int perfil = 0)
    {
        if (c is WorldElement { Silhueta: >= 0 } arvore)
        {
            if (arvore.Silhueta == 5)
            {
                FloraCodigo.DoisCumes(c, arvore.Def, p, hv);
                return;
            }
            if (ElementArts.Get(Acervo[arvore.Silhueta + (rio ? 5 : 0)]) is ArvoreDoBosqueDezArt arte)
            {
                arte.DesenharMatriz(c, arvore.Def, p);
                return;
            }
        }
        int d = c is WorldElement e ? e.Densidade : perfil;
        int v = hv % 6, lado = VolumeKit.Luz(c).Side < 0 ? -1 : 1;
        int porte = (c as WorldElement)?.Porte ?? 100;
        float escala = porte * .01f;
        // Normal keeps 3 densities × 6 silhouettes. Additional sizes share four profiles each.
        if (porte != 100)
        {
            d = porte < 100 ? 0 : porte == 120 ? 1 : 2;
            v = c is WorldElement exemplar
                ? (hv + exemplar.PerfilCopa) & 3
                : hv % 4;
        }
        int altura = Mathf.RoundToInt((rio ? 59 + 3 * d + v : 76 + 7 * d + v)*escala);
        var chave = (rio, d, v, lado, porte);
        if (!Modelos.TryGetValue(chave, out var camadas))
        {
            if (!VolumeKit.Pagar(rio ? 3 : 2))
            {
                VolumeKit.Retomar(c);
                if (!Modelos.TryGetValue((rio, d, v, -lado, porte), out camadas))
                {
                    if (rio) FloraCodigo.Salgueiro(c, null, p);
                    else FloraCodigo.Pinheiro(c, null, p);
                    return;
                }
            }
            else Modelos[chave] = camadas = Criar(rio, d, v, lado, altura, porte);
        }
        bool queda = p.State == ElementState.Falling;
        // Contato difuso apenas junto às raízes. A cena projeta a sombra longa.
        if (!queda)
        {
            int raio = Mathf.RoundToInt(11*Mathf.Sqrt(escala));
            c.DrawRect(new Rect2(-raio, -5, 2*raio, 3), new Color(0.08f, 0.11f, 0.08f, 0.21f));
            c.DrawRect(new Rect2(3-raio, -3, 2*raio-6, 2), new Color(0.08f, 0.11f, 0.08f, 0.28f));
        }
        if (queda) c.DrawSetTransform(new Vector2(0, -3), p.FallSide * Mathf.Min(1, p.FallT * p.FallT) * 1.5f);
        var pal = rio ? Rio : Pinho;
        BosqueDesenho.Desenhar(c, camadas, pal, pal[5], pal[6], pal[7], 0, 1, altura, 0,
            queda ? 0 : -3, hv, p.Time, p.Wind, Mathf.Sqrt(escala), 0.55f, copa);
        if (queda) c.DrawSetTransform(Vector2.Zero);
        else if (p.Flash > 0) VolumeKit.Pixel(c, -3, -12, 0xFFFFFFFF, p.Flash * 0.5f, 6, 9);
    }

    // y positivo para cima. Recorta linhas vazias para ancorar a flexão na primeira folha.
    private static BosqueCamada[] Criar(bool rio, int d, int v, int lado, int altura, int porte)
    {
        var planos = new BosqueCamada[rio ? 3 : 2];
        var linhas = new char[altura + 5][];
        for (int i = 0; i < linhas.Length; i++) linhas[i] = new char[97];
        int topo = 0, fundo = 0;
        void Limpar()
        {
            foreach (var linha in linhas) System.Array.Fill(linha, '.');
            topo = -4;
            fundo = altura;
        }
        void P(int x, int y, char cor)
        {
            if (x < -48 || x > 48 || y > altura || y < -4) return;
            linhas[altura - y][48 + x] = cor;
            topo = Mathf.Max(topo, y);
            fundo = Mathf.Min(fundo, y);
        }
        void Salvar(int indice, int movimento)
        {
            var recorte = new string[topo - fundo + 1];
            for (int i = 0; i < recorte.Length; i++) recorte[i] = new string(linhas[altura - topo + i]);
            planos[indice] = new BosqueCamada(-48, -topo, movimento, recorte);
        }

        // O trecho abaixo também é transcrito na prancha para comparar a silhueta em repouso.
        int Ruido(int x, int y) => ((x * 337 + y * 179 + v * 613 + x * y * 17) & 1023) % 29;
        int Curva(int y) => Mathf.RoundToInt((v - 2) * y * 0.034f + (rio ? 3 : 1) * Mathf.Sin(y * 0.13f) * Mathf.Min(1f, y / 18f));
        void Galho(int x, int y, int a, int b, int raio)
        {
            int n = Mathf.Max(1, Mathf.Max(Mathf.Abs(a - x), Mathf.Abs(b - y)));
            for (int i = 0; i <= n; i++)
            {
                float t = (float)i / n;
                int u = x + Mathf.RoundToInt((a - x) * t);
                int z = y + Mathf.RoundToInt((b - y) * t - 2 * t * (1 - t));
                int r = Mathf.RoundToInt(raio * (1 - t));
                for (int k = -r - 1; k <= r; k++) P(u, z + k, k == r ? 'r' : k == -r - 1 ? 'o' : 'b');
            }
        }
        Limpar();
        bool jovem = porte < 100, velho = porte >= 130;
        int baseR = (rio ? 5 : 3) + d - (porte == 75 ? 1 : 0);
        int raizes = jovem ? 1 : velho ? 3 : 2;
        for (int j = -raizes; j <= raizes; j++) Galho(j, velho ? 9 : 6, j * (5 + d) + v - 3, Ruido(j, 3) % 4 - 1, jovem ? 1 : 2);
        int alto = rio ? altura - 12 : altura - 4;
        for (int y = 0; y <= alto; y++)
        {
            int r = 1 + Mathf.RoundToInt((baseR - 1) * (1 - (float)y / alto)) + (y < 6 ? (6 - y) / 2 : 0);
            for (int i = -r; i <= r; i++)
            {
                int luz = i * lado;
                int sulco = Ruido(i + y / 9, y / 6);
                char cor = Mathf.Abs(i) == r ? 'o' : luz == r - 1 ? 'c' : luz < 0 || sulco < 5 ? 'b' : sulco > 20 ? 'r' : 'w';
                if ((rio || d > 0) && y < 12 && sulco > 21 && luz < 0) cor = 'e';
                if (velho && y < 20 && luz < 0 && sulco >= 18 && Mathf.Abs(i)<r) cor = 'e';
                if ((v == 4 || velho && v == 1) && y >= 14 && y < 18 && Mathf.Abs(i) <= 1) cor = y == 14 ? 'c' : 'o';
                P(Curva(y) + i, y, cor);
            }
        }
        if (!jovem && v % 2 == 0) Galho(0, 15, -baseR - 4, 21, 2);
        for (int plano = 0; plano < (rio ? 3 : 2); plano++)
        {
            if (plano != 0) Limpar();
            // A second, shaded fan grows inward from older boughs, behind the sunlit tips.
            if (plano == 1 && velho && !rio)
                for (int z = 29; z < altura - 10; z++)
                {
                    int centro = Curva(z);
                    int raioInterno = 3 + (altura-z)/12;
                    for (int i = -raioInterno; i <= raioInterno; i++)
                    {
                        int q = Ruido(i,z/3);
                        if (Mathf.Abs(i) + q%4 > raioInterno || (z+q/6)%17 < 2) continue;
                        P(centro+i,z, q < 8 ? 'g' : i*lado > 2 && q > 19 ? 'm' : 'd');
                    }
                }
            int total = (rio ? 8 : 10) + d * 2 + (porte == 75 ? -3 : porte == 90 ? -1 : porte == 145 ? 6 : velho ? 4 : porte == 120 ? 2 : 0);
            for (int j = 0; j < total; j++)
            {
                int s = j % 2 == 0 ? -1 : 1;
                int q = Ruido(j, 11);
                float t = (float)j / (total - 1);
                int y = altura - 7 - Mathf.RoundToInt((1 - t) * (rio ? Mathf.RoundToInt(19*porte*.01f) : altura - (jovem ? 24 : 33))) + q % 4 - 2;
                int alcance = Mathf.RoundToInt((1 - t) * (rio ? 24 : 15 + d * 2)) + q % 5;
                if (jovem) alcance = alcance*porte/100;
                if (velho && (s == 1) == (v%2 == 0)) alcance += q%6;
                int x = Mathf.Clamp(Curva(y) + s * alcance,-35,35);
                int raiz = y - (rio ? 14 : 5);
                if (plano == 0)
                {
                    Galho(Curva(raiz), raiz, x, y, jovem ? 1 : rio ? 3 : 2);
                    continue;
                }
                if (plano == 2)
                {
                    for (int f = -6; f <= 6; f += 3)
                    {
                        int a = x + f;
                        if (Mathf.Abs(a) < 8 || Ruido(a, j) < 8 - d) continue;
                        int len = Mathf.Min(y - 9, (12 + Ruido(j, f))*porte/100);
                        for (int k = 0; k < len; k++)
                        {
                            int u = a + Mathf.RoundToInt(1.7f * Mathf.Sin(k * 0.17f + j));
                            P(u, y - k, k < 5 ? 'd' : 'm');
                            if (k % 3 != 0) P(u + (k % 6 < 3 ? -1 : 1), y - k, v == 3 && k == len - 2 ? 'f' : k % 5 == 0 ? 'l' : 'h');
                        }
                    }
                    continue;
                }
                // Ilhas de agulhas em leque ou almofadas de folhas sobre o arco.
                int raio = rio ? 8 + d : 5 + Mathf.RoundToInt(5 * (1 - t)) + d;
                raio += porte == 75 ? -2 : jovem ? -1 : velho ? 2 : 0;
                for (int i = -raio; i <= raio; i++)
                {
                    float u = (float)i / raio;
                    int borda = Ruido(i + 22, j) % 3;
                    int crista = Mathf.RoundToInt((rio ? 7 : 5) * (1 - u * u)) + borda;
                    int cauda = Mathf.RoundToInt((rio ? 4 : 3) * (1 - u * u)) + (i % 3 == 0 ? 2 : 0);
                    for (int k = -cauda; k <= crista; k++)
                    {
                        if (!rio && k < -1 && (i + j) % 4 == 0 && borda == 0) continue;
                        int z = y + k - (rio ? 0 : Mathf.RoundToInt(i * s * 0.29f));
                        int mancha = Ruido((i + 25) / 3, (k + 12) / 2 + j);
                        float luz = k + u * lado * 3 + mancha * 0.12f - 2;
                        if (jovem) luz += 1.15f;
                        if (k == crista && borda == 2) luz += 2;
                        if (!rio && (i + k * s) % 4 == 0) luz -= 1.6f;
                        P(x + i, z, luz < -4 ? 'g' : luz < -1 ? 'd' : luz < 2 ? 'm' : luz < 5 ? 'h' : 'l');
                    }
                }
            }
            if (plano == 1)
                for (int k = 0; k < 7; k++)
                {
                    int x = Curva(altura - 6);
                    P(x, altura - k, k < 2 ? 'l' : 'h');
                    if (k > 1) P(x - lado, altura - k, 'm');
                    if (k > 3) P(x + lado, altura - k, 'l');
                }
            if (topo < fundo) P(0,altura-7,'d');
            Salvar(plano, plano == 1 ? 2 : plano == 2 ? 1 : 0);
        }
        return planos;
    }
}
