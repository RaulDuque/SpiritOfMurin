using Godot;
using SpiritOfMurin.Characters.Visual;
using SpiritOfMurin.Plains;

namespace SpiritOfMurin.Elements;

internal static class Afloramento
{
    // Ordem da prancha. Índice 10 reserva a versão baixa do Dente.
    private static readonly Vector2I[][] Perfis =
    {
        new Vector2I[] { new(-16, -3), new(-13, -10), new(-3, -14), new(9, -13), new(15, -8), new(14, -2), new(5, 0), new(-10, -1) },
        new Vector2I[] { new(-14, -6), new(-12, -16), new(-5, -21), new(1, -19), new(3, -15), new(5, -18), new(12, -14), new(15, -4), new(9, 0), new(-8, 0) },
        new Vector2I[] { new(-12, -2), new(-10, -15), new(2, -29), new(8, -27), new(11, -14), new(14, -8), new(11, -1), new(-5, 0) },
        new Vector2I[] { new(-16, -3), new(-13, -15), new(-7, -19), new(-2, -14), new(2, -22), new(9, -24), new(15, -15), new(14, -4), new(5, 0), new(-8, -1) },
        new Vector2I[] { new(-14, -3), new(-12, -17), new(3, -24), new(12, -20), new(14, -13), new(13, -2), new(2, 0) },
        new Vector2I[] { new(-16, -4), new(-10, -14), new(-3, -19), new(7, -18), new(13, -12), new(15, -3), new(4, -1), new(-7, 0) },
        new Vector2I[] { new(-13, -3), new(-14, -14), new(-9, -19), new(-4, -18), new(2, -23), new(11, -19), new(13, -5), new(7, -1), new(-8, 0) },
        new Vector2I[] { new(-15, -5), new(-12, -17), new(1, -24), new(12, -22), new(14, -16), new(11, -3), new(0, 0), new(-8, -1) },
        new Vector2I[] { new(-15, -6), new(-10, -21), new(-2, -23), new(11, -15), new(14, -2), new(4, 0), new(-10, -3) },
        new Vector2I[] { new(-16, -4), new(-16, -12), new(-9, -13), new(-8, -21), new(1, -24), new(10, -20), new(15, -10), new(13, -5), new(9, -5), new(10, -1), new(-6, 0) }
    };
    private static readonly VolumeImagem?[,,] Cache = new VolumeImagem[11, 6, 2];
    private static readonly uint[][] Tons =
    {
        new uint[] { 0xffded5b4, 0xffb3aa94, 0xff88867b, 0xff646463, 0xff424244, 0xff24252a },
        new uint[] { 0xffe0d4ab, 0xffc3c3a0, 0xff909987, 0xff64706b, 0xff3e4b4b, 0xff242e32 },
        new uint[] { 0xffedd0a0, 0xffbca282, 0xff917c68, 0xff665956, 0xff443c42, 0xff26232c }
    };

    internal static int Escolher(PlainsGenerator g, Vector2I t, int variation)
    {
        int v = ElementArt.Hv(variation);
        var solo = g.TileAt(t.X, t.Y);
        bool passagem = false;
        for (int i = 0; i <= 4; i++)
        {
            var a = t + (i switch { 1 => Vector2I.Left, 2 => Vector2I.Right, 3 => Vector2I.Up, 4 => Vector2I.Down, _ => Vector2I.Zero });
            passagem |= g.IsCreekTrail(a) || g.InCrossing(a.X, a.Y);
            var vizinho = i == 0 ? solo : g.TileAt(a.X, a.Y);
            passagem |= vizinho == TileKind.Ford;
            if (solo == TileKind.Grass && i == 1 + v / 4 % 4 && vizinho != TileKind.Water)
                solo = vizinho;
        }
        if (g.InGrove(t.X, t.Y)) return v % 2 == 0 ? 6 : 9;
        if (g.InDen(t.X, t.Y)) solo = TileKind.Grass;
        if (solo is TileKind.Bank or TileKind.Ford) return v % 2;
        if (solo == TileKind.Mud) return v % 2 == 0 ? 5 : 8;
        if (solo == TileKind.BushGrass) return v % 2 == 0 ? 6 : 9;
        return (v % 4) switch { 0 => passagem ? 10 : 2, 1 => 3, 2 => 4, _ => 7 };
    }

    internal static float Chuva => SceneLight.Live ? SceneLight.Rain : 0;
    internal static Color Luz(float calor, float flash)
    {
        float r = Chuva, f = .42f * flash;
        return new Color(1 + .28f * calor - .16f * r + f, 1 - .09f * r + f, 1 - .23f * calor + f);
    }

    internal static bool Desenhar(CanvasItem c, in ElementPose p, int hv, int lado, float calor)
    {
        int id = c is WorldElement e && e.PerfilPedra >= 0 ? e.PerfilPedra : hv % 10;
        int v = (hv / 4 + hv / 24) % 6, l = lado < 0 ? 0 : 1;
        var img = Cache[id, v, l];
        if (img == null)
        {
            if (VolumeKit.Pagar(1)) img = Cache[id, v, l] = Assar(id, v, lado);
            else
            {
                VolumeKit.Retomar(c);
                img = Cache[id, v, 1 - l];
                if (img == null) return false;
            }
        }
        float q = p.State == ElementState.Falling ? p.FallT : 0;
        if (q > 0) c.DrawSetTransform(Vector2.Zero, 0, new Vector2(1, 1 - .96f * q));
        VolumeKit.Pintar(c, img, 0, 0, Luz(calor, p.Flash));
        Fenda(c, hv, -(int)img.Top, 22, p.State == ElementState.Falling ? 1 : p.Progress, lado);
        if (q > 0) c.DrawSetTransform(Vector2.Zero, 0, Vector2.One);
        return true;
    }

    private static VolumeImagem Assar(int id, int v, int lado)
    {
        int i = id == 10 ? 2 : id, seed = i * 71 + v;
        var b = new PixelBuffer(48, 40, 24, 34);
        var tons = Tons[(v + i) % 3];
        bool umido = i is 0 or 1 or 5 or 6 or 8 or 9;
        var modelo = Perfis[i];
        System.Span<Vector2I> vertices = stackalloc Vector2I[modelo.Length];
        System.Span<int> cortes = stackalloc int[modelo.Length];
        int h = 0;
        for (int k = 0; k < modelo.Length; k++)
        {
            var a = modelo[k];
            int y = Mathf.RoundToInt(a.Y * (id == 10 ? .73f : .93f + .025f * v));
            int x = a.X + Mathf.RoundToInt(y * (v % 3 - 1) * .075f);
            if (i == 3 && y > -16) x = x * 4 / 5;
            if (i is 8 or 9 || y > -6) x = Mathf.Clamp(x, -12, 12);
            vertices[k] = new(x, y);
            h = Mathf.Max(h, -y);
        }
        // Varredura em pares para manter o vazio entre os dois cumes.
        for (int y = -h; y < 0; y++)
        {
            int n = 0;
            for (int k = 0; k < vertices.Length; k++)
            {
                var a = vertices[k];
                var d = vertices[(k + 1) % vertices.Length];
                if ((a.Y > y) == (d.Y > y)) continue;
                int x = a.X + (y - a.Y) * (d.X - a.X) / (d.Y - a.Y);
                int j = n++;
                while (j > 0 && cortes[j - 1] > x) { cortes[j] = cortes[j - 1]; j--; }
                cortes[j] = x;
            }
            for (int k = 0; k < n; k += 2)
            for (int x = cortes[k]; x <= cortes[k + 1]; x++)
            {
                float grao = VolumeKit.N(x, y, seed);
                int borda = Mathf.Min(x - cortes[k], cortes[k + 1] - x);
                if (borda == 0 && grao < .18f) continue;
                int eixo = i == 3 ? (x < -2 ? -7 : 5) : v - 3;
                int dx = x - eixo;
                int crista = y + h * 2 / 3 + Mathf.Abs(dx) / 3 - (v % 2 == 0 ? x : -x) / 5;
                int face = crista < 0 ? 1 : crista == 0 ? 0 : dx * lado > (y + h) / 4 ? 2 : dx * lado < -4 ? 4 : 3;
                if (y > -5 || borda < 2 && crista > 1) face++;
                if ((y + h + x / 4 + 16) % (6 + v) == 0 && grao < .55f) face++;
                if (grao > .94f) face--;
                uint cor = tons[Mathf.Clamp(face, 0, 5)];
                int falha = v - 4 + (y + h) / 3 + ((y + h) / 2 % 2);
                if (x == falha && y < -h / 3 && grao > .17f) cor = tons[4];
                if (umido && (crista < 2 || y > -4) && VolumeKit.N((x + 24) / 4, (y + 34) / 3, seed) + grao * .31f > .91f)
                    cor = face <= 1 ? 0xff9dab59u : face <= 3 ? 0xff657b40u : 0xff394b31u;
                if (i is 5 or 8 && y > -3 - grao * 3) cor = grao > .75f ? 0xff82633fu : 0xff534534u;
                b.Set(x, y, cor);
            }
        }
        b.Outline(0xff1d1c20);
        VolumeKit.Sombra(b, 0, -1, 14, 3, lado);
        for (int k = 0; k < 7; k++)
        {
            int x = (k % 2 == 0 ? 1 : -1) * (7 + (seed + 7 * k) % 12);
            int y = (seed + k * 3) % 5 - 2;
            b.Rect(x, y, 2 + k % 2, 1, 0xff463829);
            b.Rect(x, y - 1, 1 + k % 2, 1, tons[2 + k % 2]);
        }
        return new VolumeImagem(b) { Top = -h };
    }

    internal static void Fenda(CanvasItem c, int seed, int altura, int largura, float trabalho, int lado, string[]? mascara = null)
    {
        if (trabalho <= 0) return;
        int x = seed % 3 - 1, y = -altura * 2 / 3;
        bool Dentro(int a, int b) => mascara == null || (b >= -altura && b < 0 &&
            (uint)(a + largura / 2) < mascara[b + altura].Length && mascara[b + altura][a + largura / 2] != '.');
        if (!Dentro(x, y))
            for (int d = 1; d < largura / 2; d++)
                if (Dentro(x + d, y) || Dentro(x - d, y)) { x += Dentro(x + d, y) ? d : -d; break; }
        int comprimento = trabalho < .3f ? 2 : 2 + (int)(altura * .54f * trabalho);
        for (int j = 0; j < comprimento; j++)
        {
            if (j % 2 == 1) x += ((seed + j) % 3) - 1;
            if (!Dentro(x, y + j)) continue;
            if (trabalho >= .79f && Dentro(x - lado, y + j))
                VolumeKit.Pixel(c, x - lado, y + j, 0xff16141a, .95f);
            if (j % 3 != 2 && Dentro(x + lado, y + j))
                VolumeKit.Pixel(c, x + lado, y + j, 0xffeddaab, .76f);
            VolumeKit.Pixel(c, x, y + j, 0xff100f15, 1);
            if (trabalho < .59f || j != 1 && j != 4) continue;
            for (int k = 1; k <= Mathf.Min(largura / 4, (int)(trabalho * 7)); k++)
            {
                int a = x + (j == 1 ? k : -k), b = y + j + k / 2;
                if (Dentro(a, b)) VolumeKit.Pixel(c, a, b, 0xff211d20, 1);
            }
        }
        if (trabalho >= .79f)
        {
            VolumeKit.Pixel(c, -5, -1, 0xff231e1c, 1, 5, 2);
            VolumeKit.Pixel(c, -4, -2, 0xffafa28b, 1, 3);
        }
    }
}
