// Atelier 05 — a prancha dos encontros: para o cervo, o lobo e o falcão, os quadros aviso → ataque → recuperação nos
// instantes em que o jogo ativa a guarda, o dano e a abertura, desenhados pelos próprios arquivos de arte do jogo
// (src/Elements/Fauna/*Art.cs) com as formas e os tempos dos JSON (assets/data/plains). Grava um HTML que mostra cada
// quadro a 1× e ampliado sobre relva, lama, chão escuro, ao entardecer e à noite (o tom do plains_ambient.json).
// Uso: dotnet run --project tools/pranchas/encontros [-- <raiz do projeto> <arquivo de saída>]
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;
using Godot;
using SpiritOfMurin.Elements;

static class Programa
{
    static string _raiz = "";

    static JsonElement Dados(string nome)
    {
        var texto = File.ReadAllText(Path.Combine(_raiz, "assets", "data", "plains", nome));
        return JsonDocument.Parse(texto, new JsonDocumentOptions { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true }).RootElement.Clone();
    }

    static float N(JsonElement e, string chave, float padrao) => e.TryGetProperty(chave, out var v) && v.ValueKind == JsonValueKind.Number ? v.GetSingle() : padrao;

    sealed record Quadro(string Linha, string Coluna, string Instante, List<object[]> Cmds);
    sealed record Secao(string Id, string Titulo, string Onde, string[] Colunas, string[] Notas, List<Quadro> Quadros, object[] Linha_do_tempo);

    static List<object[]> Gravar(Action<CanvasItem> desenhar) { var c = new CanvasItem(); desenhar(c); return c.Cmds; }

    static string F(float v) => v.ToString("0.00", CultureInfo.InvariantCulture);

    static int Main(string[] args)
    {
        _raiz = args.Length > 0 ? Path.GetFullPath(args[0]) : AcharRaiz();
        string saida = args.Length > 1 ? args[1] : Path.Combine(_raiz, "user-docs", "relatorios", "2026-12-03-atelier05-prancha.html");
        var secoes = new List<Secao> { Lobo(), Cervo(), Falcao() };

        // os fundos: as cores do chão do jogo (ChunkGround.cs) e o tom do dia (plains_ambient.json → palette)
        string chao = File.ReadAllText(Path.Combine(_raiz, "src", "Plains", "ChunkGround.cs"));
        string Cor(string nome, string padrao) { var m = Regex.Match(chao, $@"\b{nome} = new\(""(#[0-9a-fA-F]{{6}})""\)"); return m.Success ? m.Groups[1].Value : padrao; }
        var fundos = new Dictionary<string, string> { ["relva"] = Cor("Ground", "#4c5a3e"), ["lama"] = Cor("Mud", "#4a3d2c"), ["chão escuro"] = Cor("RootedDark", "#33271b") };
        var amb = Dados("plains_ambient.json");
        var paleta = amb.GetProperty("palette").EnumerateArray().Select(p => (H: p.GetProperty("hour").GetSingle(), C: new Color(p.GetProperty("color").GetString()!))).OrderBy(p => p.H).ToList();
        Color Tom(float hora)
        {
            for (int i = 0; i < paleta.Count - 1; i++)
                if (hora >= paleta[i].H && hora <= paleta[i + 1].H) return paleta[i].C.Lerp(paleta[i + 1].C, (hora - paleta[i].H) / Math.Max(0.01f, paleta[i + 1].H - paleta[i].H));
            return paleta[^1].C;
        }
        var tons = new Dictionary<string, string> { ["dia"] = new Color(1, 1, 1).Css(), ["entardecer (19h)"] = Tom(19f).Css(), ["noite (0h)"] = Tom(0f).Css() };

        var json = JsonSerializer.Serialize(new { secoes, fundos, tons }, new JsonSerializerOptions { WriteIndented = false });
        string modelo = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "modelo.html"));
        Directory.CreateDirectory(Path.GetDirectoryName(saida)!);
        File.WriteAllText(saida, modelo.Replace("/*DADOS*/null", json));
        Console.WriteLine($"Prancha gravada: {saida} ({secoes.Sum(s => s.Quadros.Count)} quadros)");
        return 0;
    }

    static string AcharRaiz()
    {
        var d = new DirectoryInfo(AppContext.BaseDirectory);
        while (d != null && !File.Exists(Path.Combine(d.FullName, "SpiritOfMurin.csproj"))) d = d.Parent;
        return d?.FullName ?? Directory.GetCurrentDirectory();
    }

    // ---- o lobo: o mesmo que WolfPackBrain e Wolf.PoseOf fazem com o tempo de cada estado ----
    static Secao Lobo()
    {
        var d = Dados("plains_lobo.json");
        var sh = d.GetProperty("shape");
        var forma = new LoboForma { Corpo = N(sh, "corpo", 16), Focinho = N(sh, "focinho", 4), Orelha = N(sh, "orelha", 4), Cauda = N(sh, "cauda", 9), Perna = N(sh, "perna", 7), Alfa = N(sh, "alfa", 1.25f), Filhote = N(sh, "filhote", 0.6f) };
        float tell = N(d, "tell_seconds", 0.55f), trava = N(d, "tell_track_fraction", 0.7f), vel = N(d, "lunge_speed", 230), dist = N(d, "lunge_distance", 84), rec = N(d, "recover_seconds", 0.9f), raio = N(d, "bite_radius", 11);
        float salto = dist / Math.Max(1, vel);
        var cols = new (string Nome, string Instante, LoboPose P)[]
        {
            ("aviso: mira", $"{F(tell * 0.25f)} s de {F(tell)} s — ainda gira para você", new() { Fase = LoboFase.Agachado, Aviso = 0.25f, T = 0.1f }),
            ("aviso: travado", $"a mira trava em {F(tell * trava)} s; o salto sai em {F(tell)} s", new() { Fase = LoboFase.Agachado, Aviso = Math.Min(1, trava + 0.1f), T = 0.1f }),
            ("bote: no ar", $"morde a até {raio:0} px em qualquer quadro do salto ({F(salto)} s, {dist:0} px)", new() { Fase = LoboFase.Bote, Progresso = 0.4f }),
            ("bote: pousa", $"de {LoboArt.AterrissagemBote * 100:0}% do salto as dianteiras descem", new() { Fase = LoboFase.Bote, Progresso = 0.85f }),
            ("abertura", $"recuperação de {F(rec)} s (+ aparo/golpe): acerte agora", new() { Fase = LoboFase.Recuperando, Progresso = 0.3f }),
            ("abertura: fim", $"últimos 30% ({F(rec * 0.7f)}–{F(rec)} s): o peito volta", new() { Fase = LoboFase.Recuperando, Progresso = 0.85f }),
        };
        var linhas = new (string Nome, LoboPapel P, LoboPelagem C, bool Rare, int Lado)[]
        {
            ("Lobo Negro", LoboPapel.Comum, LoboPelagem.Negro, false, 1), ("Lobo Cinzento", LoboPapel.Comum, LoboPelagem.Cinza, false, 1),
            ("Lobo Alfa", LoboPapel.Alfa, LoboPelagem.Negro, false, 1), ("Alfa Carmesim", LoboPapel.Alfa, LoboPelagem.Negro, true, 1),
            ("Lobo Negro espelhado", LoboPapel.Comum, LoboPelagem.Negro, false, -1), ("Alfa espelhado", LoboPapel.Alfa, LoboPelagem.Negro, false, -1),
        };
        var q = new List<Quadro>();
        foreach (var l in linhas)
            foreach (var c in cols)
            {
                var p = c.P; p.Papel = l.P; p.Pelagem = l.C; p.Carmesim = l.Rare; p.Lado = l.Lado; p.Forma = forma; p.Trava = trava; p.Marca = true;
                q.Add(new(l.Nome, c.Nome, c.Instante, Gravar(cv => LoboArt.Draw(cv, p))));
            }
        return new("lobo", "Lobo — cerco, aviso do bote, salto, aterrissagem", "src/Elements/Fauna/LoboArt.cs (PesoDe, Pernas, Ombros); tempos: plains_lobo.json",
            cols.Select(c => c.Nome).ToArray(),
            new[]
            {
                "Guarda: o lobo não tem guarda (Guarding = false). O Passo Lateral não conta prática contra ele; o aviso pede saída, não contorno.",
                "Dano: em qualquer quadro do salto em que você esteja a menos de bite_radius; uma vez por salto.",
                "Abertura: toda a recuperação; o aparo soma parry_recover_bonus e cada golpe recebido soma 0,2 s.",
                "O Alfa se lê pela silhueta: crista da juba acima do pescoço e peito fundo abaixo da barriga (veja a linha da noite). O vermelho aparece onde está o esforço: jarretes no aviso, peito no salto, dianteiras na aterrissagem.",
            },
            q,
            new object[] { new { nome = "aviso", s = tell, marca = tell * trava, rotulo = "trava" }, new { nome = "salto", s = salto, marca = salto * LoboArt.AterrissagemBote, rotulo = "pousa" }, new { nome = "recuperação", s = rec, marca = rec * 0.7f, rotulo = "volta" } });
    }

    // ---- o cervo: DeerHerdBrain (Warn → Charge → Recover) e Deer.PoseOf ----
    static Secao Cervo()
    {
        var d = Dados("plains_cervo.json");
        var sh = d.GetProperty("shape");
        var forma = new CervoForma { Corpo = N(sh, "corpo", 16), Perna = N(sh, "perna", 9), Pescoco = N(sh, "pescoco", 7), Cabeca = N(sh, "cabeca", 5), Galhada = N(sh, "galhada", 9), Pontas = N(sh, "pontas", 3), Filhote = N(sh, "filhote", 0.62f) };
        float warn = N(d, "warn_seconds", 0.9f), trava = N(d, "warn_track_fraction", 0.6f), vel = N(d, "charge_speed", 200), dist = N(d, "charge_distance", 120), rec = N(d, "recover_seconds", 1.4f), raio = N(d, "charge_hit_radius", 13);
        float corrida = dist / Math.Max(1, vel), tAr = 0.8f / CervoArt.SaltosPorSegundo, tImp = 0.44f / CervoArt.SaltosPorSegundo;
        var cols = new (string Nome, string Instante, CervoPose P)[]
        {
            ("aviso: mira", $"{F(warn * 0.3f)} s de {F(warn)} s — o casco raspa, a galhada desce", new() { Fase = CervoFase.Aviso, Aviso = 0.3f, T = 0.05f }),
            ("aviso: travado", $"a mira trava em {F(warn * trava)} s: cascos firmes, galhada na linha do golpe", new() { Fase = CervoFase.Aviso, Aviso = Math.Min(1, trava + 0.15f) }),
            ("investida: impulso", $"o peso passa da anca aos cascos; atinge a até {raio:0} px", new() { Fase = CervoFase.Investida, T = tImp }),
            ("investida: no ar", $"{dist:0} px em {F(corrida)} s; um golpe por investida", new() { Fase = CervoFase.Investida, T = tAr }),
            ("abertura", $"recuperação de {F(rec)} s: cabeça alta, boca aberta, vapor", new() { Fase = CervoFase.Recuperando, Progresso = 0.3f }),
            ("abertura: fim", "nos últimos 25% a boca fecha: a abertura acaba", new() { Fase = CervoFase.Recuperando, Progresso = 0.85f }),
        };
        var linhas = new (string Nome, CervoPapel P, bool Cristal, bool Dusk, int Lado, float Mira)[]
        {
            ("Macho", CervoPapel.Macho, false, false, 1, 0), ("Cervo de Cristal (entardecer)", CervoPapel.Macho, true, true, 1, 0),
            ("Macho, investida para baixo da tela", CervoPapel.Macho, false, false, 1, 0.9f), ("Macho, investida para cima da tela", CervoPapel.Macho, false, false, 1, -0.9f),
            ("Macho espelhado", CervoPapel.Macho, false, false, -1, 0),
        };
        var q = new List<Quadro>();
        foreach (var l in linhas)
            foreach (var c in cols)
            {
                var p = c.P; p.Papel = l.P; p.Cristal = l.Cristal; p.Entardecer = l.Dusk; p.Brilho = l.Cristal ? 0.8f : 0; p.Lado = l.Lado; p.Mira = l.Mira; p.Forma = forma; p.Trava = trava;
                q.Add(new(l.Nome, c.Nome, c.Instante, Gravar(cv => CervoArt.Draw(cv, p))));
            }
        // a manada: pastar, alerta e a fuga (o filhote mantém o porte)
        var manada = new (string Nome, CervoPose P)[]
        {
            ("pasta", new() { Fase = CervoFase.Pastando }), ("alerta", new() { Fase = CervoFase.Alerta }),
            ("foge: impulso", new() { Fase = CervoFase.Correndo, T = tImp }), ("foge: no ar", new() { Fase = CervoFase.Correndo, T = tAr }),
        };
        foreach (var (nome, papel, cristal) in new[] { ("Fêmea", CervoPapel.Femea, false), ("Filhote", CervoPapel.Filhote, false), ("Macho", CervoPapel.Macho, false), ("Cervo de Cristal", CervoPapel.Macho, true) })
            foreach (var m in manada)
            {
                var p = m.P; p.Papel = papel; p.Cristal = cristal; p.Brilho = cristal ? 0.5f : 0; p.Lado = 1; p.Forma = forma;
                q.Add(new("manada: " + nome, m.Nome, "", Gravar(cv => CervoArt.Draw(cv, p))));
            }
        return new("cervo", "Cervo — aviso, investida, abertura (e a manada)", "src/Elements/Fauna/CervoArt.cs (Pernas, Cabeca, Galhada, PassadaEm); tempos: plains_cervo.json",
            cols.Select(c => c.Nome).Concat(manada.Select(m => m.Nome)).Distinct().ToArray(),
            new[]
            {
                "Guarda: só o macho, durante o aviso e a investida (Guarding = !Vulnerable). Golpes de frente batem na galhada; o Passo Lateral conta prática aqui.",
                "Dano: em qualquer quadro da investida a menos de charge_hit_radius; uma vez por investida.",
                "Abertura: a recuperação inteira (recover_seconds + o que um golpe ou a guarda quebrada somam).",
                "A galhada aponta para cima ou para baixo da tela com a direção real (Mira); o cristal nasce do osso a partir de CristalDesde e mantém contorno ao entardecer.",
            },
            q,
            new object[] { new { nome = "aviso", s = warn, marca = warn * trava, rotulo = "trava" }, new { nome = "investida", s = corrida, marca = -1f, rotulo = "" }, new { nome = "recuperação", s = rec, marca = rec * 0.75f, rotulo = "fecha" } });
    }

    // ---- o falcão: HawkBrain (Spot → Dive → Ground → Climb) e Hawk.PoseOf ----
    static Secao Falcao()
    {
        var d = Dados("plains_falcao.json");
        var sh = d.GetProperty("shape");
        var forma = new FalcaoForma { Corpo = N(sh, "corpo", 8), Asa = N(sh, "asa", 11), AsaMergulho = N(sh, "asa_mergulho", 4), Cauda = N(sh, "cauda", 5), Bico = N(sh, "bico", 2), Garra = N(sh, "garra", 2), Sombra = N(sh, "sombra", 14) };
        float alt = N(d, "altitude", 72), tell = N(d, "tell_seconds", 0.7f), chao = N(d, "ground_seconds", 1.2f), foco = N(d, "focus_max_height", 12), minimo = N(d, "dive_min_seconds", 0.45f);
        float Altura(float k) => alt * (1 - k) * (1 - k * 0.3f); // a descida do HawkBrain
        var cols = new (string Nome, string Instante, FalcaoPose P)[]
        {
            ("voo circular", $"a {alt:0} px: envergadura inteira, sombra pequena e clara", new() { Fase = FalcaoFase.Planando, Altura = alt }),
            ("guincho (!)", $"{F(tell * 0.1f)} s de {F(tell)} s: o corpo vira para a linha do mergulho", new() { Fase = FalcaoFase.Guinchando, Altura = alt, Aviso = 0.1f }),
            ("asas rígidas", $"fim do aviso: asas recolhidas e retas; o ponto trava em {F(tell)} s", new() { Fase = FalcaoFase.Guinchando, Altura = alt, Aviso = 0.9f }),
            ("mergulho", $"40% da descida (≥ {F(minimo)} s): pulsos recolhidos, a {Altura(0.4f):0} px", new() { Fase = FalcaoFase.Mergulho, Altura = Altura(0.4f), Progresso = 0.4f }),
            ("garras abertas", $"de {FalcaoArt.GarrasDesde * 100:0}%: pés à frente; o dano é no último quadro", new() { Fase = FalcaoFase.Mergulho, Altura = Altura(0.9f), Progresso = 0.9f }),
            ("pouso: contato", $"0–{F(FalcaoArt.PousoContato)} s no chão: só os pés tocam", new() { Fase = FalcaoFase.Pousado, NaFase = 0.05f }),
            ("pouso: asas abrem", $"até {F(FalcaoArt.PousoContato + FalcaoArt.PousoAbrir)} s: as asas abrem para equilibrar", new() { Fase = FalcaoFase.Pousado, NaFase = FalcaoArt.PousoContato + FalcaoArt.PousoAbrir * 0.5f }),
            ("abertura", $"{F(chao)} s no chão (mais o tempo de comer): acerte agora", new() { Fase = FalcaoFase.Pousado, NaFase = 1f, T = 0.1f }),
        };
        var linhas = new (string Nome, bool Nuvem, Vector2 Rumo, int Lado)[]
        {
            ("Falcão-de-Vento", false, Vector2.Zero, 1), ("Asas-de-Nuvem", true, Vector2.Zero, 1),
            ("rumo para baixo da tela", false, Vector2.Down, 1), ("rumo para cima da tela", false, Vector2.Up, 1), ("espelhado", false, Vector2.Zero, -1),
        };
        var q = new List<Quadro>();
        foreach (var l in linhas)
            foreach (var c in cols)
            {
                var p = c.P; p.AsasDeNuvem = l.Nuvem; p.Rumo = l.Rumo; p.Lado = l.Lado; p.Teto = alt; p.Forma = forma; p.Marca = true;
                q.Add(new(l.Nome, c.Nome, c.Instante, Gravar(cv => FalcaoArt.Draw(cv, p))));
            }
        return new("falcao", "Falcão — voo, aviso, mergulho, pouso", "src/Elements/Fauna/FalcaoArt.cs (Voo, Mergulho, Pousado, Sombra); tempos: plains_falcao.json",
            cols.Select(c => c.Nome).ToArray(),
            new[]
            {
                "Guarda: nenhuma (Guarding = false); o Passo Lateral não conta prática contra o falcão. O aviso pede sair do ponto do mergulho.",
                $"Dano: no último quadro do mergulho, se você estiver a até hit_radius do ponto travado.",
                $"Abertura: enquanto a altura ≤ {foco:0} px (focus_max_height): fim do mergulho, todo o tempo no chão e o começo da subida.",
                "A altura se lê pela distância entre ave e sombra e pelo tamanho e força da sombra (SombraMinima, SombraFraca); a borda clara da sombra a mantém visível no chão escuro.",
            },
            q,
            new object[] { new { nome = "aviso", s = tell, marca = tell, rotulo = "trava" }, new { nome = "mergulho", s = minimo, marca = minimo * FalcaoArt.GarrasDesde, rotulo = "garras" }, new { nome = "no chão", s = chao, marca = FalcaoArt.PousoContato + FalcaoArt.PousoAbrir, rotulo = "asas" } });
    }
}
