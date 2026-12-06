# Painel de Testes

O `PainelDeTestes.exe`, na raiz do projeto, abre uma janela com duas fileiras de botões.

**Abrir** (cada botão compila o código antes de abrir):

| Botão | O que faz |
|---|---|
| **▶ Jogar** | Abre o jogo com a sua jornada normal. A tela inicial também oferece o Laboratório e a Galeria |
| **Vitrine** | Todos os personagens, bichos e itens do jogo, em 8 seções: 1 protagonista (8 direções, faca, mãos vazias, ajoelhado, deitado e um boneco que você controla); 2 discípulo, Sênior e estátua do prólogo em todas as poses; 3 moradores do Cais da Lanterna (Tia Lumi, Pescador Tomé, Mestre Brasa); 4 guardiões das masmorras (Estátua da Mestra, Vigia do Sol, Vigia da Lua) em todas as fases; 5 fauna da Planície (coelhos e javalis com as variantes e os raros, lobos do Atlas, raposa, pato, faisão, víbora, tartaruga, gafanhoto, louva-a-deus); 6 cervos, lobos e falcões; 7 bichos das cavernas; 8 o ícone de cada item, por aba da bolsa. Comandos: PgDn/PgUp troca a seção, Home volta ao topo, a roda dá zoom, o botão direito arrasta a vista, R volta o boneco, Esc sai |
| **Inspeção** | Cada árvore, rocha, bambu e arbusto de `assets/data/elements` no tamanho do jogo, em todos os estados. Comandos: ← → elemento, ↑ ↓ estado, J golpe, G rajada, A corpo atravessando. O personagem peça por peça: Tab arma, R roupa, C chapéu, Z pose, Q/E gira, Espaço anima. F abre a fauna com os números editáveis (1–9 e 0 trocam a página) |
| **Galeria de elementos** | A Planície com tudo lado a lado e o nome: itens (E pega), elementos em 3 estados, animais, encontros ao vivo, o lago, as portas da Gruta do Eco e da Masmorra do Sulco, a placa do Cais da Lanterna e a escavação. Tudo também na bolsa |
| **Laboratório de testes** | A Planície vazia com o menu "Cenário de teste" no alto: pinheiro, rocha, javali, manada, alcateia, falcão, travessias dos passos e peças raras |

A Galeria e o Laboratório usam um arquivo próprio (`user://teste_mapa.json`). A sua jornada não muda.

**Testes:**

| Botão | O que faz |
|---|---|
| **Rodar testes (com janela)** | Roda os testes automáticos do grupo escolhido. Você assiste o jogo se jogar sozinho no monitor escolhido |
| **Prólogo + recuperação (com janela)** | Roda só o Vale, a recuperação do protótipo e a unidade (mais curto) |
| **Rodar testes sem janela (rápido)** | Roda os mesmos testes sem abrir a janela do jogo. Pula os poucos que só funcionam com janela |
| **Grupo** | "Todos os grupos" é o Protocolo Total. Um grupo da lista é o Protocolo Exclusivo: só aquele grupo, mais a unidade |
| **Parar** | Interrompe a rodada |

**Opções:**
- o monitor onde a janela abre (a lista mostra os monitores ligados);
- a semente (20261126, 777 ou as duas);
- "Lento", para acompanhar com calma;
- **Abrir último relatório**: abre no navegador o relatório mais recente;
- **Escolher o Godot…**: só é preciso se o Godot não estiver em `C:\Users\<você>\Tools\Godot\4.7.2-stable-mono\…`.

**Modo ao vivo** (marcado por padrão): com uma tela aberta pelo painel, cada vez que você salva um `.cs` ou `.tscn` em `src/` ou um `.json` em `assets/data/`, o painel:
- recompila;
- se compilou, fecha e reabre a mesma tela com o código novo (alguns segundos);
- se deu erro, mostra o arquivo, a linha e a mensagem, e a tela aberta continua com a versão anterior.

O Godot C# não troca o código com o jogo rodando. Por isso o painel reabre em vez de atualizar na hora.

**Por que uma mudança "não aparece":** o jogo usa o código **compilado**. O F5 do editor compila sozinho; abrir o Godot direto, não. O painel agora compila sempre antes de abrir.

**Relatório:** no fim de cada rodada, ele é escrito em `production/qa/execucoes/<data>/relatorio.html` (e `relatorio.md`) e abre no navegador. O relatório traz:
- cada execução com o resultado (OK ou FALHA e quantas verificações passaram), o que ela verifica e o tempo;
- os detalhes de cada verificação e as medidas;
- um log por execução.

**Seus dados:** os testes usam saves e preferências próprios (`user://teste_*.json`). A sua jornada e as suas teclas não são tocadas.

**Linha de comando:** `PainelDeTestes.exe --auto [--sem-janela] [--rapido] [--so=<grupo>,<grupo>]` roda sozinho, escreve o relatório e fecha.

**Os dois protocolos** (regra de 2026-11-29, `CLAUDE.md` → "Protocolos de teste"):
- **Exclusivo** (o de cada entrega): `PainelDeTestes.exe --auto --so=T08c` roda só os grupos cujo nome contém `T08c`, mais
  os testes de unidade. Vários grupos: `--so=T08c,Faisões,Técnicas`. Na janela, o mesmo vale escolhendo o grupo na lista
  "Grupo".
- **Total** (quando você pedir): `PainelDeTestes.exe --auto`, o jogo inteiro (≈ 20 min).

**Gerar o .exe de novo** (depois de mudar o código em `tools/painel-testes/`):

    dotnet publish tools/painel-testes -c Release -o tools/painel-testes/publicado
    copy tools\painel-testes\publicado\PainelDeTestes.exe PainelDeTestes.exe
