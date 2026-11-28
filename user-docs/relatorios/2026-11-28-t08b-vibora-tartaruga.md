# T08b — Víbora da Grama e Tartaruga de Riacho — 2026-11-28

*Pedido: [prompts/19-t08b-vibora-tartaruga.md](prompts/19-t08b-vibora-tartaruga.md). Tarefa: [T08](../tasks/T08-fauna-expandida-chefes.md)
(só a T08b fica marcada; a próxima, **T08c**, ficou visível no índice). Design: `design/gdd/fauna-vibora-tartaruga.md`.
Prancha: [2026-11-28-t08b-prancha-vibora-tartaruga.html](2026-11-28-t08b-prancha-vibora-tartaruga.html).
Feito no worktree da fauna, na branch própria `t08b-vibora-tartaruga`, a partir da `main` (`cdad320`).*

**As suas edições manuais:** conferi antes de começar. Estão todas em `user-docs\assets`:
- os rascunhos antigos do protagonista apagados;
- as pastas `Atlas-Rochas-e-Fauna`, `flora` e `personagembase` ainda fora do Git.

Nada seu em `src`, então o visual preservado é o que está no projeto. Nenhum arquivo seu foi tocado.

## 1. Decisões (suas)

| Pergunta | Escolha |
|---|---|
| "Faça também para as outras criaturas" | **T08b e as seguintes**, uma de cada vez: T08c → T08d → T08e → T08f → T08g → T08i |
| O veneno drena… | **Vida e Ki** |
| Prancha (silhuetas, aviso do bote, tartaruga recolhida, Víbora Jade, Musgo-Antigo) | **Aprovada** |
| Colher a erva da Musgo-Antigo com calma | **Sim, como na prancha** |

## 2. O que você consegue fazer agora

### A víbora, perto de uma pedra quente

1. Ela toma sol numa **pedra quente** da margem do riacho. De dia, a pedra solta um tremor de calor.
2. Andando, a uns 64 px, o **capim em volta mexe**: é a primeira coisa que você vê.
3. Ela se **enrola em S** com a cabeça erguida: é o aviso. Dura 0,6 s.
   - Nos primeiros 70% do aviso, a cabeça segue você. Depois, a linha fica fixa.
4. O **bote** é curto e reto. Se você ficou na linha, ela morde (−1 Vida) e envenena. **Se saiu da linha** depois de ela
   fixar, o bote erra.
5. A **volta à pedra** dura pelo menos 1,4 s e **é a abertura**: ela não reage, e o golpe entra. Ela não persegue e só
   repete o bote depois de chegar à pedra e descansar.
6. Perto do meio-dia ela percebe de mais longe. À noite fica sob a pedra.
7. **Onde:** nas pedras da margem e no capim junto ao riacho, nunca a menos de 8 ladrilhos de onde você acorda
   (`viper_min_start_tiles`). Há uma garantida 12 passos ao norte do início, junto ao riacho.

### O veneno

- **Duração visível:** aparece "Veneno N s" ao lado da Vida, com uma barrinha que esvazia, e **a barra de Vida fica verde**.
- **Efeito:** drena **Vida e Ki** e, enquanto dura, **o Ki não se recupera sozinho**.
  - Sem isso, a regeneração normal de Ki anularia o dreno.
  - Sozinho, o veneno nunca baixa a Vida abaixo de 1: é leve.
- **Renovação:** cada mordida soma 8 s, até o **teto de 20 s**.
- **Raiz Amarga:** pela bolsa ou pelo atalho, **neutraliza o veneno e ainda cura** (+1 Vida, como antes).
  - A bolsa escreve os dois efeitos: "Efeito: +1,0 Vida na hora, neutraliza o veneno da víbora."
  - A descrição também mudou: "Dois efeitos: alivia na hora (+Vida) e o amargor neutraliza o veneno da víbora."
  - Com veneno, dá para usar a raiz mesmo com a Vida cheia.

### A tartaruga, perto da margem úmida

1. Ela anda devagar pela margem do riacho, sem entrar na água funda.
2. Andando perto (56 px), ela **se recolhe** depois de um instante de reação (0,3 s).
3. **Com o casco fechado, o golpe de frente resvala:** faísca, som seco e 90% do dano segurado (0,2 de um corte de 2).
   **De lado ou por trás, entra inteiro.**
4. Depois de 2,5 s quieta, ela **espia**: o pescoço sai aos poucos, **o casco abre** e o golpe entra inteiro.
   Se você continuar perto, ela fecha de novo.

**A redução coincide com o estado real do casco.** Ela só vale quando o cérebro está em "recolhida", o mesmo estado que
desenha o casco fechado (`TurtleBrain.ShellClosed`).

### Raros e a erva

- **Víbora Jade:** escamas verde-jade. A carcaça dá a Glândula de Jade.
- **Tartaruga Musgo-Antigo:** musgo e uma erva espiritual brilhando no casco.
  - **Para colher a erva:** chegue **agachado (Shift)** sem golpear e aperte E ("colher a Erva de Água, com calma").
  - Dá uma vez por tartaruga, e ela segue viva, sem a erva.
  - Andando, ela se recolhe e não dá.
- **A unidade do sorteio dos raros é o indivíduo:** o lugar dele no mundo, com a semente. A chance é de 5%, por isso o
  resultado é o mesmo ao sair do bloco, meditar e continuar.
- **Para ver os raros sem procurar:** Inspeção, **F** e depois **2** ou **3**, ou o mapa de testes.

## 3. Como obter cada material nesta versão

Conferi as proficiências que existem: **Esfolar, Preparo de Caça, Erboristeria, Rastreamento**. **Extração e Alquimia
ainda não existem**, então a glândula não foi ligada a elas.

| Material | De onde | Como |
|---|---|---|
| Pele de Cobra | carcaça da víbora | E com lâmina (**Esfolar**) |
| Glândula de Veneno | carcaça da víbora | E com lâmina (**Preparo de Caça**); guardada para a Extração e a Alquimia |
| Glândula de Jade | carcaça da Víbora Jade | no lugar da Glândula de Veneno |
| Carne de Tartaruga | carcaça da tartaruga | E com lâmina (**Preparo de Caça**); assa na fogueira (vigor) |
| Carapaça Rachada | carcaça da tartaruga | E à mão; guardada para o futuro escudo improvisado |
| Casco Espiritual | carcaça da Musgo-Antigo | no lugar da Carapaça Rachada |
| Erva de Água | Musgo-Antigo viva (com calma) ou a carcaça dela, se a erva ainda estiver lá | E à mão (**Erboristeria**) |

Cada parte vem uma vez por animal. Os testes conferem que nada duplica, inclusive depois de sair do bloco e de continuar.

## 4. Onde mexer (como na túnica)

| Para mudar… | Arquivo |
|---|---|
| **Curva da víbora** (comprimento, onda, ondas, altura do S, cabeça erguida, alcance do bote, grossura) | `assets/data/plains/plains_vibora.json` → `curve`, ou a **Inspeção**; a forma de cada pose em `src/Elements/Fauna/ViboraArt.cs` → `Espinha` |
| Cabeça e língua, capim, pedra quente, cores | `ViboraArt.cs` → `Cabeca`, `Capim`, `PedraQuente`, constantes no topo |
| **Tempos do bote e da recuperação**, distâncias de alerta, veneno | `plains_vibora.json` (cada chave explicada no `_doc`) |
| **Desenho do casco** | forma em `plains_tartaruga.json` → `shell` (ou a Inspeção); o desenho em `src/Elements/Fauna/TartarugaArt.cs` → `Casco` |
| Cabeça, patas, musgo e erva, cores | `TartarugaArt.cs` → `Cabeca`, `Pernas`, `Musgo`, constantes no topo |
| Tempo recolhida, espiando, redução frontal, alcance da colheita | `plains_tartaruga.json` |
| Comportamento | `src/Creatures/ViperBrain.cs`, `src/Creatures/TurtleBrain.cs`; corpo em `Viper.cs` e `Turtle.cs` |
| Quantas pedras e tartarugas nascem | `viper_stone_chance` e `turtle_chance` em `assets/data/plains/plains_worldgen.json` |
| Nome, nível, temperamento | `plains_progression.json` → `creatures.viper` e `creatures.turtle` |

**Inspeção → F** abre a vista de fauna. **1** mostra o faisão, **2** a víbora e **3** a tartaruga.
- O encontro roda em laço com os tempos reais, ampliado e no tamanho do jogo, nas formas comum e rara.
- ↑ ↓ escolhem um número, ← → mudam ao vivo, **S** grava no JSON e **L** relê.
- Na víbora: a curva, o capim mexendo, o aviso, o bote, a recuperação e a velocidade da volta.
- Na tartaruga: a largura e a altura do casco, as placas, a espera recolhida, o espiar e a redução frontal.
- Uma edição feita direto no JSON também aparece sozinha.

**`/create mob`:** continua gerando **só a ficha de planejamento** para uma espécie nova. Comportamento novo ainda é
código, como nesta entrega.

## 5. Testes

**Resultado final: bateria completa pelo `PainelDeTestes.exe --auto`, com janela no monitor 2 e sementes 20261126 e 777
(3ª rodada, 18 min 50 s): 1406/1413 verificações aprovadas. Das 143 execuções, 138 terminaram com código 0 e 5 com
código 1.** Relatório em `production/qa/evidence/2026-11-28_t08b-vibora-tartaruga/painel/relatorio.md`. As 5 falhas:

| Execução | Fase e semente | Causa | Prova |
|---|---|---|---|
| Combate e fauna (T07) | `coelho`, 20261126 | **instabilidade antiga** (orelhas e agachamento do coelho), já registrada na T18 | passou na repetição isolada |
| Técnicas seladas | `sealed` | **instabilidade antiga**, já registrada na T18. O tiro de Ki enfraquecido bate num faisão do bando no caminho até o coelho, e o javali se move durante o passo lateral | o **código da T08a (`cdad320`) falha igual** nas mesmas duas checagens (rodado num worktree temporário) |
| Faisões (T08a) | `persiste` e `persiste2`, 777 | o corte numa ave não acertou: o erro intermitente da T08a, que lá ocorreu 2 vezes no desenvolvimento. O `persiste2` falha porque depende do `persiste` | 5 de 5 isolado, tanto neste código quanto no da T08a: só aparece no ritmo da bateria |
| Bolsa, ficha e HUD (T06) | `alvo`, 777 | **causada por esta entrega, no teste.** O ponto escolhido ficava colado a um javali que empurrava o personagem, e com mais bichos no mundo o ritmo dos quadros mudou | 3 de 5 antes; **corrigido** (ponto sem animais a 80 px); depois, 5 de 5 em cada semente |

**As 3 baterias desta entrega (repetições):**
- **1ª:** 1409/1413. As falhas trouxeram a víbora a 5 ladrilhos do início e dois testes antigos que contavam com a fauna
  antiga. Tudo corrigido; ver abaixo.
- **2ª:** 1399/1413. O teste da víbora travava numa pedra depois da mudança do gerador, e foi corrigido. O `controls2`
  passou 4/4 por dentro e só saiu com código de erro no fechamento; passou 2 de 2 isolado.
- **3ª:** o resultado final acima.

**Testes da T08b (`RiachoCheck`), rodados durante o desenvolvimento e de novo para as evidências:**

| Fase | 20261126 | 777 |
|---|---|---|
| `habitat` (margem e capim junto ao riacho, dia e noite) | 8/8 | 8/8 |
| `vibora` (capim → S → bote medidos; morde na linha; erra fora dela; abertura; pele e glândula uma vez) | 14/14 | 14/14 |
| `veneno` (dreno de Vida e Ki, HUD contando, raiz pela bolsa neutraliza e cura, nova mordida, teto 8 → 12,6 → 17,2 → 20) | 10/10 | 10/10 |
| `tartaruga` (recolhe, casco fechado resvala de frente, lado inteiro, espia e abre, carne e casco uma vez) | 8/8 | 8/8 |
| `erva` (andando não dá, agachado colhe uma vez, carcaça sem erva, Casco Espiritual) | 6/6 | 6/6 |
| `raro` (5% por indivíduo, fixo; Glândula de Jade) | 4/4 | 4/4 |
| `persiste` → `persiste2` (carcaça sem duplicar, veneno restante volta) | 3/3 + 2/2 | 3/3 + 2/2 |
| `oldsave` (jornada antiga, sem veneno, com as duas espécies) | 3/3 | 3/3 |
| Unidade (`CreekFaunaTests`, 6 novos) | 73/73 no total | |

O mapa de testes (`EquipCheck mapa`) passa 12/12, com uma verificação nova para a víbora e a tartaruga.

**Repetições e correções durante o desenvolvimento:**
- **Defeito real:** o desenho da pedra perguntava o estado da víbora antes de ela entrar na cena. O erro aparecia no log
  sem derrubar o jogo. Corrigido em `ViperNest.Stirring`.
- **Ajuste de jogo:** o golpe faz barulho alto, e a tartaruga se recolhia antes de a lâmina chegar, então a abertura
  nunca existiria. Ela ganhou um tempo de reação (`react_seconds`, 0,3 s). Um golpe a recolhe na hora, depois do dano.
- **Ajuste de jogo:** a regeneração de Ki (0,5/s) quase anulava o dreno do veneno (0,6/s). Enquanto o veneno dura, o Ki
  não regenera.
- **Ajuste de jogo, achado pela 1ª bateria:** na semente 777, uma víbora sorteada caía a 5 ladrilhos do início, ao lado
  da clareira. Além de pôr veneno logo no despertar, a mordida empurrava o personagem no teste de alvo da T06, que falhava
  às vezes. As víboras sorteadas ficaram a pelo menos 8 ladrilhos do início, e depois disso o teste de alvo passou 4 de 4.
- **Testes antigos ajustados à fauna nova (1ª bateria):**
  - o `oldsave` da T07 contava "animais vistos", e uma víbora vista ao carregar entrava na conta. Mas o mapa só mostra
    javalis vistos, e a checagem agora confere javalis;
  - o vento da Ambientação era medido num capim onde a tartaruga ou a víbora garantida abre os tufos. A medição agora tira
    os animais, como já tirava o personagem.
- **Ajustes de teste:**
  - a víbora é abordada por uma linha sem obstáculo, escolhida por raios de física. Depois de afastar as víboras do
    início, a mais próxima tinha uma pedra no caminho;
  - o aviso passou a ser medido no relógio da própria víbora (a medição começava alguns quadros atrasada);
  - o desvio desconta o veneno que ainda drenava;
  - o teto volta para perto da pedra entre mordidas, porque a mordida empurra para trás;
  - a tartaruga é abordada pelo lado seco, contornando árvores e pedras;
  - o golpe "por trás" escolhe um lado em terra, porque nadando não se ataca.

Todos os testes usam `user://teste_riacho.json`. A sua jornada não foi tocada.

## 6. Evidências (só o viewport)

Em `production/qa/evidence/2026-11-28_t08b-vibora-tartaruga/`:
- **Vídeos**, de perto (o centro da câmera ampliado 2×):
  - `video-vibora-perto.gif`: a víbora na pedra, o capim, o S, o bote errando quando você sai da linha e o golpe na volta;
  - `video-tartaruga-perto.gif`: a tartaruga andando, recolhendo, o golpe resvalando no casco, a espera e o espiar.
- `jogo_20261126/` e `jogo_777/`: cada passo (pedra quente, capim mexe, S, bote, veneno na barra, saiu da linha, abertura,
  raiz na bolsa, teto do veneno, recolhida, golpe no casco, espiando, carcaça, Musgo-Antigo, colheita, Víbora Jade).
- `inspecao_vibora.png` e `inspecao_tartaruga.png`: as páginas novas da Inspeção.
- `mapa/14-mapa-vibora-e-tartaruga.png`: o mapa de testes com as duas espécies em cada estado.
- `prancha/`: as faixas da prancha.

## 7. Roteiro curto — Painel → Jogar

1. **Novo jogo** (ou a sua jornada), de dia, de preferência perto do meio-dia.
2. Da clareira, vá para **leste** até o riacho (uns 7 passos).
3. **Víbora:** suba pela margem uns **12 passos para o norte** até a pedra quente.
   - Pare a uns 120 px para vê-la tomando sol.
   - Ande até ela: o capim mexe e ela se enrola em S.
   - Logo depois do S, **saia da linha** (W ou S) e golpeie na volta dela.
4. **Veneno:** deixe-a morder uma vez. Abra a bolsa (**I**), escolha a **Raiz Amarga** e aperte **E**.
   A raiz nasce na terra revirada do lamaçal do javali.
5. **Tartaruga:** volte e desça pela margem uns **9 passos para o sul**.
   - Andando, ela se recolhe; golpeie de frente e veja resvalar.
   - Afaste-se, espere ela espiar e golpeie.

**Para ver tudo sem procurar:** na tela inicial, **Mapa de testes**, ou **Painel → Inspeção → F → 2 / 3**.

## 8. O que ficou de fora

- **Lagos e tartarugas de lago:** T09.
- **Extração e Alquimia:** as glândulas ficam guardadas para elas.
- **Venda dos materiais:** T15.
- **Próxima subentrega: T08c** (Gafanhoto-Lâmina e Louva-a-Deus Jade). As perguntas dela ficam para a entrega dela.
