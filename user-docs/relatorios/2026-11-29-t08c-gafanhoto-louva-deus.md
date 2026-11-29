# T08c — Gafanhoto-Lâmina, Louva-a-Deus Jade e o Aparo — 2026-11-29

*Pedido: [prompts/20-t08c-gafanhoto-louva-deus.md](prompts/20-t08c-gafanhoto-louva-deus.md). Tarefa: [T08](../tasks/T08-fauna-expandida-chefes.md)
(a T08c fica marcada; a próxima é a **T08d**, a raposa e o coelho). Design: `design/gdd/fauna-gafanhoto-louva.md`.
Pranchas: [gafanhoto e louva-a-deus](2026-11-29-t08c-prancha-gafanhoto-louva-deus.html) e [Pata Serrilhada](2026-11-29-t08c-prancha-pata-serrilhada.html).*

## 0. As duas pastas

- **`D:\Progr\SpiritOfMurin`** é a sua: você joga e edita nela (`main`).
- **`D:\Progr\SpiritOfMurin-t08`** é o worktree da fauna, criado na T08a para eu desenvolver sem mexer na sua pasta.
  - Estava na branch da T08b (`2892d44`), já publicada.
  - Fora do Git, tinha só arquivos que o Godot gera (`.uid` e um cache), sem trabalho seu.
  - Criei nele a branch `t08c-gafanhoto-louva-deus` a partir da `origin/main` (`27ea905`), que contém a T08b.
- Nada da sua pasta, da sua arte ou da sua jornada foi tocado.

## 1. Decisões (suas, uma por vez)

| Pergunta | Escolha |
|---|---|
| Prancha dos dois insetos (silhuetas sobre o capim) | **Aprovada como está** |
| Não havia aparo do jogador: criar agora ou treinar esquiva? | **Criar o aparo agora** |
| Chance e unidade do raro | **5% por indivíduo** (o tufo, com a semente) |
| Pata Serrilhada equipável já? | **Equipável agora** (prancha da arma aprovada) |

Pedido no meio da entrega: o **mapa de testes com o personagem no nível 100 e todas as técnicas no Livro**, e **dois
protocolos de teste** (seção 7).

## 2. O que você consegue fazer agora

### O gafanhoto, no capim alto dos arbustos

1. Ele fica **parado num tufo alto**, que balança de leve. Duas folhas do tufo ficam na frente dele.
2. Andando, a uns **72 px** (de dia, das 9 h às 17 h), ele **dobra as patas**: os joelhos sobem num Λ, e a cabeça ainda segue você.
3. Aos **70% do aviso** (0,39 s), **o ponto fica fixo**: um brilho corre pelas lâminas e as antenas apontam para a frente.
4. Aos **0,55 s**, ele **salta**. O corpo sobe até 16 px, e **a sombra corre em linha reta pelo chão** até onde ele vai pousar.
5. O **pouso** acerta uma vez quem ficou na linha.
   - **Se você saiu da linha, ele cai de lado, debatendo-se, por 1,3 s: a abertura.**
   - No ar, ele não pode ser cortado.
6. Se você sair do território dele (120 px em volta do tufo), ele **volta ao tufo em saltinhos**.
7. **Onde:** num tufo do capim dos arbustos, nunca a menos de 9 ladrilhos de onde você acorda. **Garantido:** um do outro lado
   dos Campos das Tocas.

### O Louva-a-Deus Jade (o raro, 5% dos tufos)

1. **Guarda alta:** de pé, lâminas dobradas na frente da cabeça, asas em leque. Chega devagar quando você está no território dele.
2. A 26 px: **preparo** (0,45 s), **1º golpe** (uma lâmina, alcance 22 px, contato próprio).
3. **Pausa (0,6 s): a lâmina fica erguida atrás da cabeça.** É o sinal de que vem outro golpe.
4. **2º golpe:** as duas lâminas varrem, com alcance de 30 px e um passo à frente. É o outro contato.
5. **Abertura (1,2 s):** ele baixa o corpo, apoia as lâminas no chão e abaixa a cabeça. É a hora de entrar.

### O Aparo (novo)

- **U** ou o **botão do meio** (troca em Esc → Controles). Só com algo na mão.
- Ergue a lâmina à frente por **0,18 s**, com um arco claro.
- Quando segura um golpe: um clarão, o som seco, e o louva-a-deus **recua meio passo**. No 2º golpe, a abertura dele fica **0,6 s mais longa**.
- Custa 6 de vigor, que **voltam quando ele segura**: errar o tempo é que custa.
- Nesta versão, só as lâminas do louva-a-deus são aparáveis. O pouso do gafanhoto pede outra resposta: sair da linha.
- **Esquiva:** um passo (L) durante a pausa também escapa do 2º golpe.

## 3. Materiais (proficiências que já existem)

| Material | De onde | Como |
|---|---|---|
| Quitina Leve | carcaça do gafanhoto | E com lâmina (**Esfolar**) |
| Pata Serrilhada | carcaça do gafanhoto | E à mão; **equipe pela bolsa**: lâmina curta, alcance 25 px (a faca tem 22), esfola e corta bambu |
| Quitina de Jade | carcaça do louva-a-deus | E com lâmina (**Esfolar**) |
| Lâmina de Jade | carcaça do louva-a-deus | E à mão; guardada para uma arma futura |

- A bolsa mostra **de onde vem cada uma** (campo "onde").
- Cada parte vem **uma vez por carcaça**.
- Junto de uma erva ou pegada, o E oferece as duas coisas na lista da T06.
- **Persistência:**
  - a carcaça guarda só o que ainda não foi tirado, ao sair do bloco, gravar e continuar;
  - o tufo raro continua sendo o louva-a-deus;
  - um gafanhoto abatido não volta.

## 4. Onde mexer

| Para mudar… | Arquivo |
|---|---|
| **As patas e as lâminas do gafanhoto** (comprimento, coxa, lâmina, quanto os joelhos sobem) | `assets/data/plains/plains_gafanhoto.json` → `shape`, ou a Inspeção; a pose de cada fase em `src/Elements/Fauna/GafanhotoArt.cs` → `Pernas`; dentes e brilho em `Lamina` |
| **A sombra do salto** | `GafanhotoArt.cs` → `Sombra` (largura em `shape.sombra`); a altura e o tempo do salto em `jump_height`, `jump_seconds` |
| Corpo, antenas, asas, o tufo, cores | `GafanhotoArt.cs` → `Draw`, `Asas`, `Touceira`, constantes no topo |
| **As lâminas do louva-a-deus em cada fase** | `src/Elements/Fauna/LouvaDeusArt.cs` → `Bracos`; pescoço em `Pescoco`; asas da guarda em `Asas`; tamanhos em `mantis_shape` |
| **A pausa do raro**, o alcance e o tempo de cada golpe, preparo, abertura | `plains_gafanhoto.json` → `mantis` (`pause_seconds`, `strike1_*`, `strike2_*`, `windup_seconds`, `open_seconds`) |
| Aviso, salto, território, horas quentes, chance do raro | `plains_gafanhoto.json` (cada chave explicada no `_doc`) |
| O Aparo (janela, recuperação, vigor, largura) | `assets/data/plains/plains_fauna.json` → `parry_*`; a pose em `src/Player/Player.cs` (`ActionKind.Parry`) |
| A Pata Serrilhada | desenho `src/Elements/Armas/PataSerrilhadaArt.cs`, números `assets/data/equipamento/armas/pata_serrilhada.json` |
| Comportamento | `src/Creatures/GrasshopperBrain.cs`, `src/Creatures/MantisBrain.cs`; corpo e tufo em `src/Creatures/Grasshopper.cs` |
| Quantos tufos nascem | `grasshopper_chance` e `grasshopper_min_start_tiles` em `plains_worldgen.json` |

**Inspeção → F → 4 (gafanhoto) e 5 (louva-a-deus).**
- O encontro roda em laço com os tempos reais, ampliado e no tamanho do jogo.
- ↑ ↓ escolhem um número, ← → mudam ao vivo, **S** grava no JSON e **L** relê.

O guia de edição (`docs/elementos/EQUIPAMENTO.md`) ganhou os exemplos da Pata Serrilhada e do Aparo. O `INDICE.md` e o `PADRAO.md` listam as duas espécies e a arma.

## 5. Ajustes de jogo feitos durante os testes (sobre a proposta da prancha)

- **Pausa de 0,5 → 0,6 s.** Depois de um golpe, você fica 0,7 s invulnerável. Com 0,5 s, o 2º contato caía dentro desse tempo e nunca acertava.
- **O ataque começa a 26 px, não 30.** 30 px era o limite exato do 1º golpe (22 + 8 de largura), e às vezes ele passava raspando.
- **O 2º golpe dá um passo à frente** (`strike2_lunge`, 18 px). O 1º golpe, quando acerta, empurra você 26 px, e sem o passo o 2º nunca alcançava.
- **O passo para a 12 px de você** (`strike2_gap`). Achado nos testes do aparo: colado a você, o louva-a-deus atravessava o seu corpo e o golpe vinha de trás, onde o aparo não cobre.

## 6. Testes

### Protocolo desta entrega

Durante o desenvolvimento rodei as fases da T08c uma a uma. No fim, a **bateria total** pelo `PainelDeTestes.exe --auto`, com
janela no monitor 2 e as duas sementes, como pedia o texto da T08c. Depois do seu pedido, a segunda rodada total foi
**interrompida** e o resto seguiu o **Protocolo Exclusivo** (seção 7).

### Bateria total (revisão testada: `548490a`)

**1530/1534 verificações, 166 execuções, 21 min 31 s.**
- 163 execuções terminaram com código 0 e 3 com código 1. O Painel termina com código 0 e escreve o relatório.
- Relatório: `production/qa/evidence/2026-11-29_t08c-gafanhoto-louva/painel/relatorio.md`.

| Execução | Causa | Correção | Repetição isolada (revisão `28cdb98` + mudanças locais) |
|---|---|---|---|
| Faisões `foco`, 20261126 | **Causada pela entrega, no teste.** O Espaço foca o animal mais próximo, e agora há um gafanhoto (`grasshopper@-8,-9`) a dois ladrilhos do bando. O teste supunha que só havia o faisão | Os outros animais perto do faisão são postos de lado, e o teste registra quais | 4/4 (20261126) e 4/4 (777) |
| Técnicas `sealed` | **Causada pela entrega.** O disparo enfraquecido parava no mesmo gafanhoto, no caminho do coelho. O ângulo do passo lateral era medido 20 quadros depois, com o javali já na investida (117° em vez de ~60°). **A revisão anterior, `27ea905`, passa 19/19 duas vezes**, rodada num worktree temporário | Os vizinhos do alvo são postos de lado, e o ângulo é medido no fim do passo | 19/19 três vezes; ângulo 68,7° (a anterior mede 67°) |
| Equipamento `catalogo` | **Causada pela entrega, no teste.** O teste exigia que toda peça viesse de uma receita ou da trouxa, e a Pata Serrilhada vem de uma carcaça | Uma peça cujo "onde" é uma carcaça passa a contar | 8/8 |

As três correções estão no commit `28cdb98`, só em testes. A segunda bateria total, sobre `28cdb98`, foi **interrompida a seu
pedido** e não entra no resultado.

### Fases da T08c (`InsetosCheck`, assistência desligada, `user://teste_insetos.json`)

Todas rodaram nas duas sementes, na revisão do código da entrega. A bateria total acima as inclui: 24 execuções, todas OK.

| Fase | 20261126 | 777 |
|---|---|---|
| `habitat`: tufos no capim dos arbustos, nenhum na clareira; o garantido além dos Campos das Tocas; a clareira, a fogueira, a esteira, a bolsinha, as tocas, o javali, os faisões, a víbora e a tartaruga continuam lá | 8/8 | 8/8 |
| `gafanhoto`: dobra a ~72 px (medido 68); ponto fixo em 0,40 s, salto em 0,55 s; sombra a 0,0 px da linha; o pouso acerta uma vez | 7/7 | 7/7 |
| `erra`: sair da linha depois de fixado faz errar; ele fica caído; o contra-ataque entra | 3/3 | 3/3 |
| `diagonal`: o mesmo chegando na diagonal (salto a 43°) e saindo pela outra | 3/3 | 3/3 |
| `volta`: fora do território, volta ao tufo | 2/2 | 2/2 |
| `louva`: contato do 1º aos 0,10 s, pausa de 0,60 s, 2º com contato próprio 0,83 s depois, os dois acertam, abertura, o corte entra | 6/6 | 6/6 |
| `aparo`: segura os dois, recua 8 px, abertura de 1,8 s; cedo demais não segura e gasta vigor; um passo na pausa esquiva | 6/6 | 6/6 |
| `coleta`: Quitina Leve e Pata Serrilhada uma vez cada; o E oferece carcaça e erva; a pata vai para a mão (alcance 25) | 5/5 | 5/5 |
| `raro`: 5,1% em 20 000 lugares; o tufo raro sempre vira o louva-a-deus; Quitina e Lâmina de Jade | 4/4 | 4/4 |
| `persiste` → `persiste2`: carcaça só com a pata; o raro continua raro; gravar e continuar | 5/5 + 2/2 | 5/5 + 2/2 |
| `oldsave`: a jornada antiga carrega, com os tufos e a tecla do Aparo | 4/4 | 4/4 |
| Unidade: `InsectFaunaTests` (9 novos) | 82/82 no total | |

**Repetições isoladas durante o desenvolvimento:** `aparo` e `louva` rodaram 4 a 7 vezes até ficarem estáveis. As causas
que eu corrigi:
- **No jogo:** o passo do 2º golpe atravessava o personagem (seção 5).
- **Nos testes:**
  - o vizinho do louva-a-deus raro (outro gafanhoto a 2 ladrilhos) saltava em cima do personagem no meio da medição. Agora os vizinhos ficam de lado e o log registra quais;
  - uma tecla enviada pelo teste só chegava ao personagem depois de um quadro desenhado, até 0,17 s mais tarde. Agora o teste aperta a ação direto;
  - o terceiro E, na semente 777, pegava uma pegada ao lado da carcaça. Isso é a escolha da T06 funcionando, e a checagem passou a aceitar.

**Cada corte registra no log** o alvo pretendido, o atingido, a distância, a direção e quem estava no caminho. Exemplo real:
`alvo pretendido grasshopper@35,-21 · atingido [grasshopper@33,-21, grasshopper@35,-21] · distância 14 px · direção 180° · no caminho [grasshopper@33,-21]`.
Era um vizinho de verdade na linha, não uma falha de colisão.

### Protocolo Exclusivo (o que mudou depois do seu pedido)

- Mapa de testes, `EquipCheck mapa`: **14/14**. Personagem no nível 100, com 198 pontos e as 8 técnicas "Plena" no Livro.
- Filtro do Painel (`--so=GrupoQueNaoExiste`, sem janela): roda só os testes de unidade, **82/82**.

## 7. Os dois protocolos de teste (regra sua, 2026-11-29; está no `CLAUDE.md`)

| Protocolo | Quando | Como |
|---|---|---|
| **Exclusivo** (padrão) | toda entrega | só o que a entrega criou ou mexeu: `PainelDeTestes.exe --auto --so=<grupo>,<grupo>`, por exemplo `--so=T08d`, com os testes de unidade sempre junto. Inclui os grupos dos sistemas compartilhados que ela alterar |
| **Total** | só quando você pedir | `PainelDeTestes.exe --auto`, o jogo inteiro (≈ 20 min) |

O `/subir-git`, o LEIA-ME do Painel e o modelo de pedido da T08 já seguem essa regra.

## 8. Evidências (só o viewport), em `production/qa/evidence/2026-11-29_t08c-gafanhoto-louva/`

- **Vídeos** (o centro da câmera, 240 × 135 px do jogo, ampliado 3×):
  - `video-gafanhoto-perto.gif`: o tufo, a dobra, o salto, o erro e o seu contra-ataque;
  - `video-louva-perto.gif`: guarda, os dois golpes aparados, a pausa, a abertura e o corte.
- `inspecao_gafanhoto.png` e `inspecao_louva.png`: as páginas novas da Inspeção.
- `mapa/15-mapa-gafanhoto-e-louva.png`: os dois lado a lado no Mapa de testes.
- `mapa/16-mapa-livro-nivel-100.png`: o Livro no nível 100.
- `prancha/`: as faixas das duas pranchas.
- `painel/relatorio.md`: a bateria total.
- Para poupar tokens, não gravei as capturas passo a passo de cada fase, como foi feito na T08b.

## 9. Percurso natural na campanha — Painel → Jogar

1. **Continuar** (ou Novo jogo), **de dia**, entre 9 h e 17 h.
2. Da clareira, siga para **noroeste** até os **Campos das Tocas** (os arbustos com as tocas dos coelhos e os faisões).
3. **Atravesse os arbustos** até o outro lado, uns 18 ladrilhos da clareira. O tufo alto que balança sozinho é o do gafanhoto garantido.
4. Ande até ele. Quando as patas dobrarem e **as lâminas brilharem, dê um passo de lado** (A ou D). Golpeie com J enquanto ele está caído.
5. Na carcaça, aperte **E** duas vezes. A **Pata Serrilhada** se equipa pela bolsa (**I**).
6. **Louva-a-Deus Jade:** é 1 em 20 tufos. Para treinar o **Aparo** (U) sem procurar, use o **Mapa de testes** ou a **Inspeção (F → 5)**.

## 10. O que ficou de fora

- **Extração:** a quitina sai pelo Esfolar e fica guardada para quando a Extração existir.
- **Usar a Lâmina de Jade e a Quitina:** numa entrega de armas ou armaduras.
- **Outros golpes aparáveis**, como o discípulo do Vale ou a investida do javali: só quando você decidir.
- **Próxima sub-entrega: T08d**, a raposa e a interação com o coelho.
