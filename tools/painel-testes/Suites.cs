namespace PainelTestes;

/// <summary>
/// Uma execução de teste: uma cena do Godot com os seus argumentos (cada fase é um processo, como fechar e abrir o jogo).
/// <c>WindowOnly</c>: a fase depende de captura de imagem ou de janela real; sem janela ela é PULADA (e o relatório diz que não é aprovação).
/// </summary>
public sealed record Suite(string Group, string Name, string Scene, string[] Args, bool WindowOnly = false, string About = "");

/// <summary>Os testes do projeto, na ordem em que dependem uns dos outros (a mesma do tools/godot/testes-janela.ps1).</summary>
public static class Suites
{
    /// <summary>As fases do teste do pedido 13 (mira, técnicas, bolsa, moedas), na ordem.</summary>
    public static readonly (string Phase, string About)[] Novidades =
    {
        ("aim", "Mira pelo mouse: andar para um lado e acertar para o outro; tecla remapeada; faca; Ki; alvo travado tem prioridade; destravar volta ao cursor; mira por teclado; outras janelas."),
        ("charge", "Disparo de Ki carregado (secreto): toque, carga parcial, carga completa de 100, guarda rompida, sem Ki, pausa/inventário/foco cancelam, tecla remapeada, descoberta e Livro; no máximo um projétil."),
        ("charge-plains", "Disparo carregado na Planície: selado antes do nível 3, enfraquecido depois; junto à carcaça o botão esfola."),
        ("reinforce", "Reforço de Ki: ativar com 75, recusar com 74, três golpes +10% e o quarto normal, faca 1 → 1,1, rolagem de ruptura fixa (sucesso e falha), Shift sozinho anda quieto, teclas remapeadas."),
        ("bag", "Bolsa com figuras: ícones e pilhas; fabricar a faca pelo teclado (materiais diminuem, faca aparece); equipar com clique; usar a erva pelo teclado e pelo botão; tela cheia."),
        ("money", "Moedas: começa sem dinheiro; bolsinha junto à esteira dá +25; voltar ao bloco mantém recolhida; receber e gastar, recusa por saldo; meditar salva."),
        ("money2", "Continuar: saldo e bolsinha recolhida voltam."),
        ("oldsave", "Save de antes desta entrega (sem moedas) carrega com itens e equipamento; o despertar começa sem dinheiro."),
    };

    /// <summary>As fases do teste do pedido 14.0 (FOR, CON, crítico, números de vida e de dano, Qi → Ki).</summary>
    public static readonly (string Phase, string About)[] Atributos =
    {
        ("plains", "FOR 5 aumenta o corte da faca (1 → 1,3); crítico ×1,5 com '!'; CON 5 recebe 3,4 de 4; vida do javali em números dentro da barra; números de dano ligam e desligam no Modo de assistência; FOR salvo."),
        ("vale", "Prólogo: vida do discípulo em números na barra; o golpe mostra o dano; sem ficha, sem FOR nem crítico."),
        ("oldsave", "Qi → Ki: jornada real de antes do renome continua com Ki, KI e o Livro; a tecla do Qi num botão do mouse vira a do Ki."),
        ("diagonal", "Andar na diagonal: 0,8 da velocidade em cada eixo (cerca de 13% mais distância que reto); reto continua 105 px/s."),
    };

    /// <summary>Monta a lista para as sementes escolhidas. <paramref name="quick"/> deixa só o prólogo, a recuperação e a unidade.</summary>
    public static List<Suite> Build(int[] seeds, bool quick)
    {
        var l = new List<Suite>();
        const string vale = "res://tests/integration/ValeCheck.tscn", tech = "res://tests/integration/TechCheck.tscn",
            disp = "res://tests/integration/DisplayCheck.tscn", rec = "res://tests/integration/RecoveryCheck.tscn";
        l.Add(new("Unidade", "Testes de unidade", "res://tests/unit/UnitRunner.tscn", Array.Empty<string>(), About: "Fórmulas, gerador do mundo, progressão, técnicas."));
        foreach (var (ph, about) in new[] {
            ("prologue", "Novo jogo → Vale → ponte, manual, túmulo, passo lateral, Sênior, explosão, despertar na Planície."),
            ("resume-vale", "Continuar da meditação no Vale."), ("resume-ending", "Jogo fechado durante o fim do prólogo."),
            ("old-save", "Save antigo (formato 1) continua na Planície."), ("skip", "Pular o fim já visto.") })
            l.Add(new("Prólogo (Vale)", ph, vale, new[] { $"--phase={ph}", "--prefs=user://teste_vale_prefs.json" }, About: about));
        foreach (var (ph, about) in new[] {
            ("vale", "Ponte, guarda, recuo e pista, mapa, manual, livro, meditar."), ("vale2", "Continuar: pistas mantidas; revanche pelo flanco."),
            ("controls", "Esc → Controles: troca do corte por mouse, conflito, fechar sem cortar."), ("controls2", "Novo processo: a tecla nova continua; restaurar padrões."),
            ("assist", "Modo de assistência liga e salva."), ("assist2", "Continua ligado; desliga."),
            ("book", "Livro da Planície: selado e enfraquecido com números reais."), ("layout", "Minimapa em três tamanhos; cantos do mouse em janela, maximizada e tela cheia.") })
            l.Add(new("Recuperação do protótipo", ph, rec, new[] { $"--phase={ph}", "--prefs=user://teste_rec_prefs.json" }, WindowOnly: ph == "layout", About: about));
        const string nov = "res://tests/integration/NovidadesCheck.tscn";
        foreach (var (ph, about) in Novidades)
            l.Add(new("Novidades (pedido 13)", ph, nov, new[] { $"--phase={ph}", "--prefs=user://teste_nov_prefs.json" }, About: about));
        const string atr = "res://tests/integration/AtributosCheck.tscn";
        foreach (var (ph, about) in Atributos)
            l.Add(new("Atributos e Ki (pedido 14)", ph, atr, new[] { $"--phase={ph}", "--prefs=user://teste_atr_prefs.json" }, About: about));
        const string inv = "res://tests/integration/InventarioCheck.tscn";
        foreach (var (ph, about) in new[] {
            ("bolsa", "T06: bolsa com abas (Tudo, Equipamentos, Ferramentas, Consumíveis, Materiais, Fabricação), moedas, comparação em golpes, \"tenho X de Y\", fabricar na mesma tela, machado lapidado derruba em 3."),
            ("atalhos", "T06: 1/2/3 na bolsa põem itens nos atalhos sem usar nada; no mundo trocam a ferramenta e usam a erva até acabar (0 e aviso)."),
            ("atalhos2", "T06: os atalhos continuam depois de fechar e abrir; Controles lista Atalho 1 e Próximo alvo na roda."),
            ("ficha", "T06: mouse na barra mostra \"Vida 60% · 6/10\"; ficha com +, prévia do dano da arma (FOR) e do teto de CON; mouse e teclado."),
            ("entrada", "T06: abrir, confirmar e fechar bolsa, ficha e pausa não corta, não dispara Ki, não coleta."),
            ("oldsave", "T06: jornada antiga carrega com itens, faca, atributos e moedas; abas e atalhos vazios.") })
            l.Add(new("Bolsa, ficha e HUD (T06)", ph, inv, new[] { $"--phase={ph}", "--prefs=user://teste_inv_prefs.json" }, About: about));
        foreach (int s in seeds)
            foreach (var (ph, about) in new[] {
                ("alvo", "T06: fora da clareira, erva e pegada ao alcance: anel e lista, roda do mouse troca, E age só no escolhido."),
                ("rodape", "T06: três galhos viram um só \"+3 Galho Rijo\" sobre a cabeça; junto à carcaça o rodapé diz E e K."),
                ("percurso", "T06: percurso contínuo: falta sílex, a receita diz, recolhe, fabrica, equipa, usa, compara com o lapidado, gasta um ponto, escolhe o alvo.") })
                l.Add(new("Bolsa, ficha e HUD (T06)", $"{ph}, semente {s}", inv, new[] { $"--phase={ph}", $"--seed={s}", "--prefs=user://teste_inv_prefs.json" }, About: about));
        const string fauna = "res://tests/integration/FaunaCheck.tscn";
        foreach (int s in seeds)
            foreach (var (ph, about) in new[] {
                ("duelo", "T07: aparo no aviso (a lâmina resvala, som seco, Vida igual); investida acerta (impacto, empurrão e Vida no mesmo quadro); contra-ataque na recuperação (recuo no quadro em que a Vida cai)."),
                ("faixa", "T07: a faixa da investida aparece quando a direção trava e termina onde a investida termina, com a assistência ligada e desligada; modos curta e desligada."),
                ("barra", "T07: barra compacta com números sobre o animal focado ou o javali em luta; a barra do alto continua; some 3 s depois."),
                ("lamina", "T07: o Passo da Lâmina Silenciosa enfraquecido atravessa o aviso com metade do dano (decisão B)."),
                ("coelho", "T07: ouve andando a ~95 px e com Shift a ~26; orelhas, agachado antes do salto, arbusto balança, mergulho na toca."),
                ("pegadas", "T07: pegadas frescas seguem o caminho real (também a curva) e somem em 90 s; o exame fica mais preciso com Rastreamento; a roda escolhe a pegada em vez da erva."),
                ("tecnicas", "T07: Disparo de Ki pleno termina em 210 px e o enfraquecido em 105, desfazendo-se ali; passo longo 112 × 60 px."),
                ("mapa", "T07: o javali só aparece no mapa depois de visto ou rastreado, e isso fica salvo."),
                ("vento", "T07: na rajada a faixa da investida continua legível."),
                ("oldsave", "T07: a jornada de antes do Ki (fixture) carrega; nenhum javali no mapa; faixa completa por padrão."),
                ("trilhas", "T07: as trilhas geradas da clareira continuam as mesmas e não somem.") })
                l.Add(new("Combate e fauna (T07)", $"{ph}, semente {s}", fauna, new[] { $"--phase={ph}", $"--seed={s}", "--prefs=user://teste_fauna_prefs.json" }, WindowOnly: ph == "vento", About: about));
        const string faisao = "res://tests/integration/FaisaoCheck.tscn";
        foreach (int s in seeds)
            foreach (var (ph, about) in new[] {
                ("grupo", "T08a: um bando de 3–5 faisões nos Campos das Tocas perto do início, de dia; de longe ele continua bicando; à noite não aparece."),
                ("fuga", "T08a: andando, o sentinela percebe a ~92 px e ergue o pescoço; os outros bicam durante o sinal (0,7 s), correm (0,45 s) e voam para as árvores; agachado não assusta."),
                ("foco", "T08a: faisão no chão aceita foco (nome e nível); voando ou fora do alcance o foco acaba; os bandos do céu nunca entram no foco."),
                ("caca", "T08a: um corte de sabre derruba a ave; a carcaça dá penas (à mão) e carne de ave, uma vez cada."),
                ("raro", "T08a: o Cauda-de-Fogo é sorteado por bando (lugar + semente), fixo; a carcaça dele dá as penas raras."),
                ("persiste", "T08a: sair do bloco e voltar mantém o bando e o raro; abate uma ave e medita."),
                ("persiste2", "T08a: Continuar traz o mesmo bando, o mesmo raro e a ave abatida como carcaça (rode depois de 'persiste')."),
                ("oldsave", "T08a: a jornada de antes do Ki carrega e o mundo tem o bando dos Campos das Tocas.") })
                l.Add(new("Faisões (T08a)", $"{ph}, semente {s}", faisao, new[] { $"--phase={ph}", $"--seed={s}", "--prefs=user://teste_faisao_prefs.json" }, About: about));
        const string riacho = "res://tests/integration/RiachoCheck.tscn";
        foreach (int s in seeds)
            foreach (var (ph, about) in new[] {
                ("habitat", "T08b: pedra quente com víbora junto ao riacho e tartaruga na margem úmida, perto do início; de dia aparecem, à noite se escondem."),
                ("vibora", "T08b: andando, o capim mexe a ~64 px; o S (aviso, 0,6 s) e o bote; morde quem fica na linha; sair da linha depois de fixada faz errar; a volta à pedra é a abertura; pele e glândula uma vez cada."),
                ("veneno", "T08b: a mordida envenena (8 s, contando no HUD) e drena Vida e Ki; a Raiz Amarga pela bolsa neutraliza e ainda cura (os dois efeitos escritos); nova mordida envenena de novo e renova até o teto de 20 s."),
                ("tartaruga", "T08b: anda devagar; andando perto, ela se recolhe; golpe de frente no casco fechado resvala (90% segurado), de lado entra inteiro; espia depois de 2,5 s quieta e o golpe entra; carne e casco uma vez cada."),
                ("erva", "T08b: a Musgo-Antigo se recolhe se você chega andando; agachado, E colhe a Erva de Água uma vez, sem matar; a carcaça depois não tem erva."),
                ("raro", "T08b: Víbora Jade e Musgo-Antigo sorteadas por indivíduo (lugar + semente), ~5%, fixas; a carcaça da Jade dá a Glândula de Jade."),
                ("persiste", "T08b: sair do bloco e voltar mantém a carcaça da víbora só com o que não foi tirado; grava a jornada com o veneno restante."),
                ("persiste2", "T08b: Continuar traz a carcaça sem duplicar partes e o veneno que restava (rode depois de 'persiste')."),
                ("oldsave", "T08b: a jornada de antes do Ki carrega, sem veneno, e o mundo tem a víbora e a tartaruga do riacho.") })
                l.Add(new("Víbora e tartaruga (T08b)", $"{ph}, semente {s}", riacho, new[] { $"--phase={ph}", $"--seed={s}", "--prefs=user://teste_riacho_prefs.json" }, About: about));
        const string insetos = "res://tests/integration/InsetosCheck.tscn";
        foreach (int s in seeds)
            foreach (var (ph, about) in new[] {
                ("habitat", "T08c: tufos com gafanhoto no capim dos arbustos, longe da clareira, e um garantido além dos Campos das Tocas; a clareira e os encontros anteriores continuam lá."),
                ("gafanhoto", "T08c: andando, ele dobra as patas a ~72 px; o ponto fixa depois de 70% do aviso (brilho); a sombra segue a linha do salto; o pouso acerta uma vez quem ficou na linha. Assistência desligada."),
                ("erra", "T08c: sair da linha depois de fixado o ponto faz o pouso errar; ele cai de lado (a abertura) e o contra-ataque entra. Cada corte registra o alvo, o atingido, a distância e a direção."),
                ("diagonal", "T08c: a mesma leitura chegando na diagonal do jogo e saindo pela outra diagonal."),
                ("volta", "T08c: depois de um salto, saindo do território, ele volta ao tufo em saltinhos."),
                ("louva", "T08c: Louva-a-Deus Jade real (tufo raro): guarda, preparo, 1º golpe com contato próprio, pausa de 0,6 s, 2º golpe com contato próprio, abertura (o corte entra)."),
                ("aparo", "T08c: o Aparo (U) na hora segura os dois golpes (sem perder Vida, empurra meio passo, abertura mais longa); cedo demais não segura e gasta vigor; um passo na pausa esquiva o 2º."),
                ("coleta", "T08c: carcaça do gafanhoto: Quitina Leve com lâmina (Esfolar) e Pata Serrilhada à mão, uma vez cada; junto de uma erva, o E oferece as duas; a pata vai para a mão como lâmina."),
                ("raro", "T08c: 5% por indivíduo, fixo; o tufo raro sempre vira o louva-a-deus; a carcaça dá a Quitina de Jade e a Lâmina de Jade."),
                ("persiste", "T08c: sair do bloco e voltar mantém a carcaça só com o que não foi tirado e o raro continua raro; grava a jornada."),
                ("persiste2", "T08c: Continuar traz a carcaça sem duplicar e o mesmo raro (rode depois de 'persiste')."),
                ("oldsave", "T08c: a jornada de antes do Ki carrega, com os tufos e os insetos, e com a tecla do Aparo.") })
                l.Add(new("Gafanhoto e louva-a-deus (T08c)", $"{ph}, semente {s}", insetos, new[] { $"--phase={ph}", $"--seed={s}", "--prefs=user://teste_insetos_prefs.json" }, About: about));
        // T08d–T08i: the fox, the deer and the grove, the wolves and the slope, the hawk, the rare ones, and the regression of
        // what they share (tests/integration/T08Check.cs; the groups match user-docs/tasks/testes-pendentes.md)
        const string t08 = "res://tests/integration/T08Check.tscn";
        foreach (int s in seeds)
            foreach (var (grp, ph, about) in new[] {
                ("T08-regressao", "regressao", "Lugares fixos; os falcões só somam às sementes; jornada antiga ganha o bosque e a encosta longe do que tocou e os mantém; javali comum; empurrão de 5 px no corte; ! vermelho; ossos e agulha."),
                ("T08d", "t08d", "Raposa: toca garantida, horários, percepção, caça até a captura, coelho chegando à toca, fuga de você, Prateada ~5%, partes da carcaça."),
                ("T08e", "t08e", "Cervos: lugar do bosque, árvore antiga, flores, pastagem, composição, ritmo de cada um, alerta em onda, fuga 0,8 s depois, um macho por vez, aviso 0,9 s, galhada desvia de frente, retirada, Cristal ~1%, descoberta e Chifre de Cristal."),
                ("T08f", "t08f", "Lobos: lugar da encosta, sinais da entrada, alcateia e pelagens, percepção, uivo, anel, um bote por vez, aviso 0,55 s, aparo, recuo com o Alfa por último, caça aos cervos sem morder machos, Carmesim ~1% e suas partes."),
                ("T08g", "t08g", "Falcão: territórios, no alto intocável, guincho 0,7 s, rasante leva o coelho, abertura no chão, acerta quem fica e erra quem sai, noite no poleiro, Asas-de-Nuvem ~1% e suas partes."),
                ("T08i", "t08i", "Raros: Lunar e Casca-de-Ferro ~2%, nunca os garantidos, Lunar mais arisco, frente blindada sempre, partes, pulso de Ki só no Mestre e apontando o raro, descoberta do Lunar.") })
                l.Add(new(grp, $"{ph}, semente {s}", t08, new[] { $"--phase={ph}", $"--seed={s}", "--prefs=user://teste_t08_prefs.json" }, About: about));
        const string equip = "res://tests/integration/EquipCheck.tscn", eqEv = "res://production/qa/evidence/2026-11-28_t18-equipamento";
        const string eqPrefs = "--prefs=user://teste_equip_prefs.json";
        l.Add(new("Equipamento (T18)", "retrato", equip, new[] { "--phase=retrato", $"--ref={eqEv}/antes", eqPrefs }, WindowOnly: true, About: "T18: o protagonista padrão idêntico ao aprovado, pixel por pixel: 12 poses × 8 direções × espada, faca, machado, picareta e mãos vazias."));
        l.Add(new("Equipamento (T18)", "conjunto", equip, new[] { "--phase=conjunto", $"--ref={eqEv}/conjunto", eqPrefs }, WindowOnly: true, About: "T18: túnica de viajante, chapéu de bambu e sabre (sozinhos e juntos) iguais ao aprovado; sem o chapéu, a cabeça aprovada volta."));
        l.Add(new("Equipamento (T18)", "sabre", equip, new[] { "--phase=sabre", eqPrefs }, WindowOnly: true, About: "T18: a empunhadura acompanha a mão nos 3 cortes × 8 direções; de costas a ordem das camadas; o brilho do Reforço segue a curva."));
        l.Add(new("Equipamento (T18)", "catalogo", equip, new[] { "--phase=catalogo", eqPrefs }, WindowOnly: true, About: "T18 (/create arma, roupa, capacete): cada arquivo de assets/data/equipamento carrega, tem desenho, ícone, números, onde se consegue e prévia."));
        foreach (int s in seeds)
            foreach (var (ph, about) in new[] {
                ("bolsa", "T18: a trouxa sob o pinheiro; I abre a bolsa; compara e equipa sabre, túnica e chapéu (fabricado) separadamente; tira e volta à túnica verde; faca e atalhos da T06."),
                ("combate", "T18: alcance da bolsa = alcance do golpe; mira pelo mouse; alvo travado; Reforço de Ki com o sabre; 12 acertos revelam a Meia-Lua."),
                ("salvar", "T18: veste o conjunto e medita (a jornada é gravada com o equipamento)."),
                ("continuar", "T18: Continuar traz o sabre na mão, a túnica e o chapéu, marcados na bolsa (rode depois de 'salvar').") })
                l.Add(new("Equipamento (T18)", $"{ph}, semente {s}", equip, new[] { $"--phase={ph}", $"--seed={s}", eqPrefs }, About: about));
        l.Add(new("Equipamento (T18)", "mapa", equip, new[] { "--phase=mapa", eqPrefs }, About: "Mapa de testes: todos os itens no chão e na bolsa, todos os elementos (também os so_teste, como as árvores do pacote Arvores-Murim) em 3 estados, artes sem dados, animais e o personagem; arquivo próprio."));
        l.Add(new("Equipamento (T18)", "titulo", equip, new[] { "--phase=titulo", eqPrefs }, About: "A tela inicial oferece 'Mapa de testes' e o teclado o abre, num arquivo próprio."));
        l.Add(new("Equipamento (T18)", "oldsave", equip, new[] { "--phase=oldsave", eqPrefs }, About: "T18: a jornada de antes do Ki (fixture) volta com a túnica verde, sem chapéu e com a faca na mão."));
        if (quick) return l;
        foreach (var ph in new[] { "full", "sealed", "resume2", "resume3", "migrate", "migrate2" })
            l.Add(new("Técnicas seladas", ph, tech, new[] { $"--phase={ph}" }, About: "Selo no despertar e volta enfraquecida no nível 3, com medições."));
        foreach (var (ph, about) in new[] { ("measure", "Bordas antes e depois em janela, maximizada, tela cheia e 1920x1080."), ("click", "Mouse em tela cheia; fechar menu sem cortar; F11."),
            ("map", "Mapa: marcador, explorar, meditar."), ("map2", "Mapa depois de carregar.") })
            l.Add(new("Tela e mapa", ph, disp, new[] { $"--phase={ph}", "--prefs=user://teste_tela_prefs.json" }, WindowOnly: ph is "measure" or "click", About: about));
        l.Add(new("Controles", "Teclado e mouse", "res://tests/integration/ControlsCheck.tscn", Array.Empty<string>(), About: "Andar, corte, passo, mouse."));
        foreach (int s in seeds)
            foreach (var (ph, about) in new[] {
                ("work", "Entrega 5: fabricar machado e picareta; cortar pinheiro (entalhes, queda, toco); recusa da faca; rocha com veio (rachaduras, cascalho) e pedra sem veio; bambu cedendo à faca; sair do bloco e voltar; machado lapidado; meditar."),
                ("resume", "Entrega 5: Continuar traz toco, pinheiro meio cortado, rocha quebrada e inventário, sem materiais em dobro."),
                ("bush", "Entrega 5: coelho e personagem atravessando o arbusto (folhas inclinam e voltam), também na rajada.") })
                l.Add(new("Recursos (Entrega 5)", $"{ph}, semente {s}", "res://tests/integration/RecursosCheck.tscn", new[] { $"--phase={ph}", $"--seed={s}", "--prefs=user://teste_rec5_prefs.json" }, About: about));
        l.Add(new("Elementos (padrão)", "catálogo", "res://tests/integration/ElementosCheck.tscn", new[] { "--phase=catalogo" }, About: "Todo arquivo de assets/data/elements: carrega, id estável, arte existe, habitat, ferramenta errada recusada, esgota com a certa e dá itens reais (inclui o que o /create criar)."));
        foreach (int s in seeds)
            l.Add(new("Elementos (padrão)", $"no mundo, semente {s}", "res://tests/integration/ElementosCheck.tscn", new[] { "--phase=mundo", $"--seed={s}" }, About: "Cada família aparece em volta da clareira; cada elemento trabalhável responde à ferramenta no seu habitat."));
        l.Add(new("Recursos (Entrega 5)", "save antigo", "res://tests/integration/RecursosCheck.tscn", new[] { "--phase=oldsave", "--prefs=user://teste_rec5_prefs.json" }, About: "Jornada de antes da Entrega 5: tudo em pé, faca na mão corta bambu."));
        foreach (int s in seeds)
        {
            l.Add(new("Planície", $"semente {s}", "res://tests/integration/PlainsCheck.tscn", new[] { $"--seed={s}" }, About: "Mundo da semente, faca, coelho, javali, ervas."));
            l.Add(new("Jornada", $"nova, semente {s}", "res://tests/integration/JourneyCheck.tscn", new[] { "--phase=new", $"--seed={s}" }, About: "Jornada nova até meditar."));
            l.Add(new("Jornada", $"retomada, semente {s}", "res://tests/integration/JourneyCheck.tscn", new[] { "--phase=resume", $"--seed={s}" }, About: "Título → Continuar."));
            l.Add(new("Ambientação", $"dia, semente {s}", "res://tests/integration/AmbientCheck.tscn", new[] { "--phase=day", $"--seed={s}" }, About: "Meio-dia, relógio, vento e capim, folhas, pássaros com sombra, vau lento com ondinhas, água funda bloqueia, transições, variedade, camadas."));
            l.Add(new("Ambientação", $"noite, semente {s}", "res://tests/integration/AmbientCheck.tscn", new[] { "--phase=night", $"--seed={s}" }, About: "Noite azulada e legível, luz da fogueira e do personagem, entardecer, meditar salva a hora."));
            l.Add(new("Ambientação", $"retomada da hora, semente {s}", "res://tests/integration/AmbientCheck.tscn", new[] { "--phase=resume", $"--seed={s}" }, About: "Continuar traz a hora salva."));
        }
        return l;
    }
}
