# Pacote Criativo 01: Artes Marciais e Combos Secretos

> **Status:** proposta de design (Murim). Nada aqui está implementado, exceto o que está marcado como **Já existe**.
> **Escopo:** 4 escolas e 8 Técnicas Secretas (T01 a T08). Serve de base para o roteiro e o bestiário.
> **Taxa assumida dos quadros:** 60 quadros por segundo (1 quadro = 16,7 ms). É referência de design. Conferir a taxa real do Godot antes de implementar.

## 1. Como ler este documento

- **Já existe:** mecânica ou número que já está no código ou nos docs lidos, com a fonte.
- **Proposta:** todo o resto. Os números são ponto de partida para testar, não valor final.
- Os comandos usam **ações remapeáveis**, como em `src/Game/Bindings.cs`. Entre parênteses fica a tecla padrão, só como referência.
- **Controle:** hoje o gamepad não está mapeado no jogo. `Bindings` aceita duas entradas por ação, tecla ou botão do mouse. O layout de controle está na seção 1b (proposta).

Ações usadas:

| Ação | Função | Padrão (referência) |
|---|---|---|
| `[move]` | andar | WASD |
| `[cut]` | corte | J |
| `[ki]` | Ki (disparo; esfola perto de carcaça) | K |
| `[step]` | passo | L |
| `[lock]` | travar no alvo | Espaço |
| `[reinforce]` | modificador do Reforço de Ki | Shift |
| `[sneak]` | agachar (Planície: andar quieto) | a confirmar |
| `[parry]` | aparo, com a lâmina de frente | a confirmar |

## 1b. Layout de controle proposto (gamepad)

> **Situação:** o gamepad não está mapeado. Hoje `src/Game/Bindings.cs` só aceita teclas e botões do mouse. O layout abaixo é **proposta** e exige estender `Bindings` (decisão do Lead Dev). Nada foi implementado.

Legenda (rótulos no padrão Xbox; a posição equivale em outros controles):

| Ação | Teclado (padrão) | Controle (proposto) | Usada em |
|---|---|---|---|
| `[move]` | WASD | analógico esquerdo ou direcional | direção de passos e golpes |
| `[cut]` | J | X | T02, T03, T04 |
| `[ki]` | K | Y | T01, T07, T08 |
| `[step]` | L | A | T05, T06 |
| `[parry]` | a confirmar | B | T03 |
| `[lock]` | Espaço | clique no analógico direito (R3) | T01, T06, T07 |
| `[reinforce]` | Shift | LB (segurado) | T08 |
| `[sneak]` | a confirmar | LT (segurado) | T02, T06 |
| `[use]` | E | RB | fora das técnicas (examinar e pegar) |

Regras de leitura, iguais nos dois dispositivos:
- **`+` = ao mesmo tempo:** os botões estão apertados juntos, com tolerância de 0,1 s entre eles. A ordem não importa.
- **"em ordem":** um toque depois do outro, dentro da janela indicada.
- **"x2 em 0,5 s", "x3 em 0,6 s":** toques repetidos dentro da janela.
- **Segurar Ns:** o botão fica apertado pelo tempo indicado.
- **Soltar:** a ação acontece ao soltar. Soltar antes do tempo mínimo vira o golpe comum (T04).
- **Direção relativa:** com `[lock]` ativo, esquerda e direita são as do personagem (frente do corpo). Sem alvo, valem as da tela. Proposta, a confirmar com o Lead Dev e o Game Designer.

## 2. Regras-base que as técnicas respeitam

- **Já existe, Ki:** barra de 100. Disparo de Ki comum custa 30 (versão plena). Reforço de Ki custa 75. Disparo Concentrado custa 100.
- **Já existe, Vigor:** máximo `50 + 10·CON`. Cada corte e passo gasta Vigor.
- **Já existe, recusa:** sem recurso suficiente, a técnica recusa com a falta dita ("falta Ki (10/45)") e não gasta nada. As propostas seguem o mesmo padrão.
- **Já existe, recuperação do corpo:** sem golpes por 5 s, o Ki sobe 3,5/s a partir de 20/100, até 50.
- **Já existe, atributos:**
  - **FOR:** +6% de dano corpo a corpo. Não vale para disparos de Ki.
  - **CON:** vigor máximo e redução do dano recebido.
  - **AGI:** velocidade, passo e recuperação do corte.
  - **SOR:** chance de crítico e de material secundário.
  - **VIT, INT, KI:** existem na ficha. As propostas usam INT e KI como requisito.
- **Pendência:** **PER** e **VON** não existem no projeto. Este pacote não os usa. Se forem criados, mapeamos depois.

## 3. Escolas

| Escola | Foco | Recurso principal | Atributo guia |
|---|---|---|---|
| Punho e Palma | golpes de mão vazia, quebra de guarda | Vigor | CON, FOR |
| Lâmina e Espada | aparo, combo, varredura | Vigor e Ki | FOR, AGI |
| Passos Leves | esquiva, sumiço, deslocamento | Vigor | AGI |
| Cultivo Interno de Ki | Ki, dantian, troca de recursos | Ki | KI, INT |

- **Proposta, mão vazia:** as técnicas de Punho e Palma só valem com a mão vazia. Com arma na mão, não disparam.

## 4. Técnicas Secretas

Ordem: duas por escola, na ordem da tabela acima.

### T01 · Palma do Rio Parado
- **Escola:** Punho e Palma · **Status:** proposta
- **Comando:** segure `[lock]` e aperte `[ki]` duas vezes em até 0,5 s.
- **Controle (proposto):** R3 segurado + Y x2 em 0,5 s. R3 continua apertado durante os dois toques. Equivale a Espaço + K x2. Atenção: seção 8, item 2.
- **Descoberta:** estela "Palma que não treme" perto dos bambus (proposta). A estela mostra os dois toques. Alternativa por treino: com `[lock]` segurado, acertar a palma no aviso de investida de um javali, três vezes.
- **Custo:** 12 Ki + 6 Vigor.
- **Requisitos:** AGI 2 (ler o tempo), KI 1.

| Fase | Quadros | Tempo |
|---|---|---|
| Preparação | 6 | 0,10 s |
| Janela de aparo (efeito) | 12 | 0,20 s |
| Recuperação | 18 | 0,30 s |

- **Efeito:** se um golpe inimigo entra na janela, é desviado. O inimigo recua 24 px e leva 2 de dano. Sem acerto, o custo é gasto e o jogador fica 0,3 s aberto.
- **Ponto de integração:** a janela usa o aparo que já existe em `design/gdd/combat-tracking-fauna.md`.
- **Visual:** uma palma de jade abre no ar e solta um anel fino de ar. O capim em volta se dobra para longe (como o Ki já faz com o capim).
- **Esfolamento:** se `[ki]` for apertado perto de carcaça, vale o esfolamento. A técnica não dispara.

### T02 · Raiz que Racha a Pedra
- **Escola:** Punho e Palma · **Status:** proposta
- **Comando:** segure `[sneak]` (agachado) e aperte `[cut]`.
- **Controle (proposto):** LT segurado + X. LT já está apertado quando X entra. Equivale a Sneak + J.
- **Descoberta:** estela de tumba com um punho batendo no chão (proposta). Alternativa por treino: três golpes de `[sneak]` + `[cut]` no mesmo ponto de terra.
- **Custo:** 0 Ki + 18 Vigor.
- **Requisitos:** CON 3, FOR 2.

| Fase | Quadros | Tempo |
|---|---|---|
| Preparação | 10 | 0,17 s |
| Impacto (efeito) | 3 | 0,05 s |
| Recuperação | 22 | 0,37 s |

- **Efeito:** raio de 40 px ao redor do pé. Dano 5 nos alvos no raio. Quem fica no raio perde a guarda por 1,0 s (mesmo nome de `stagger` já usado no prólogo).
- **Mineração:** o golpe não tira minério nem conta como trabalho de mineração. A rachadura não abre veio.
- **Visual:** pó de terra sobe em anel. Uma rachadura fina de luz jade fica no chão por 1 s.

### T03 · Fio Contra o Aparo
- **Escola:** Lâmina e Espada · **Status:** proposta
- **Comando:** aperte `[parry]` e, em até 0,3 s, `[cut]`.
- **Controle (proposto):** B em ordem, depois X em até 0,3 s. Equivale à tecla de aparo e a J. O aparo vale só com a lâmina de frente.
- **Descoberta:** treino. Cinco aparos bem-sucedidos com a espada. Quando o total chega a cinco, o Livro anuncia a técnica.
- **Custo:** 0 Ki + 8 Vigor.
- **Requisitos:** FOR 2, AGI 2.

| Fase | Quadros | Tempo |
|---|---|---|
| Janela após o aparo | 18 | 0,30 s |
| Corte (efeito) | 5 | 0,08 s |
| Recuperação | 16 | 0,27 s |

- **Efeito:** corte com alcance 50% maior que o corte comum. Dano 4, igual ao terceiro corte do combo que já existe (3º corte = 4).
- **Visual:** faísca branca no aparo, e um risco curto do lado de fora do golpe.

### T04 · Garça que Gira
- **Escola:** Lâmina e Espada · **Status:** proposta
- **Comando:** segure `[cut]` por 0,5 s e solte.
- **Controle (proposto):** segurar X por 0,5 s e soltar. Equivale a segurar J e soltar. Soltar antes de 0,5 s vira o corte comum. Atenção: seção 8, item 5.
- **Descoberta:** estela de tumba com uma garça girando (proposta). Alternativa por experimentação: segurar `[cut]` em campo aberto com dois ou mais inimigos a até 60 px.
- **Custo:** 10 Ki + 20 Vigor.
- **Requisitos:** FOR 3, AGI 2.

| Fase | Quadros | Tempo |
|---|---|---|
| Carga | 30 | 0,50 s |
| Volta (efeito, 360°) | 12 | 0,20 s |
| Recuperação | 26 | 0,43 s |

- **Efeito:** arco de 360° com raio de 56 px. Dano 3 em cada alvo, uma vez por volta. Solto antes de 30 quadros, vira o corte comum.
- **Diferença para o que já existe:** a Meia-Lua do sabre varre ±120°. A Garça dá a volta completa.
- **Recusa:** sem Vigor suficiente, aparece "falta Vigor (x/20)" e nada é gasto.
- **Visual:** a lâmina deixa um anel de rastro branco-jade. O capim em volta voa para fora.

### T05 · Três Pegadas no Junco
- **Escola:** Passos Leves · **Status:** proposta
- **Comando:** aperte `[step]` três vezes em até 0,6 s, com direções diferentes (zigue-zague: esquerda, direita, esquerda).
- **Controle (proposto):** A três vezes em até 0,6 s, com o analógico esquerdo apontado para cada passo: esquerda, direita, esquerda. As direções são relativas ao personagem quando R3 está ativo. Equivale a L três vezes com as teclas de direção.
- **Descoberta:** pedra com quatro pegadas na Passarela dos Afogados, junto de Jori das Palafitas (M04), no Pântano da Névoa Negra (proposta). Pisar na ordem certa ensina a técnica. Segue o padrão das três pegadas que já ensinam o passo lateral.
- **Custo:** 9 Vigor por passo (27 no total).
- **Requisitos:** AGI 3.

| Fase | Quadros | Tempo |
|---|---|---|
| Passo 1 (preparação + deslocamento) | 12 | 0,20 s |
| Passo 2 | 12 | 0,20 s |
| Passo 3 + recuperação | 16 | 0,27 s |

- **Efeito:** três passos de 40 px cada, na direção pedida. Cada passo dá 0,08 s de invulnerabilidade (mesmo valor do passo lateral atual). Não atravessa água funda.
- **Visual:** três marcas de pé claras no chão, que somem em 1 s. O junco se dobra e volta.

### T06 · Vento Sem Rastro
- **Escola:** Passos Leves · **Status:** proposta
- **Comando:** com `[lock]` num alvo que vai atacar (aviso de golpe na tela), segure `[sneak]` e aperte `[step]`.
- **Controle (proposto):** R3 ativo no alvo + LT segurado + A. LT já está apertado quando A entra. Equivale a Espaço + Sneak + L. Atenção: seção 8, itens 3 e 4.
- **Descoberta:** estela na mata de bambu (proposta). Alternativa por treino: três esquivas de aviso com `[sneak]` aberto.
- **Custo:** 15 Ki + 10 Vigor.
- **Requisitos:** AGI 4, KI 2.

| Fase | Quadros | Tempo |
|---|---|---|
| Preparação | 4 | 0,07 s |
| Sumiço (efeito) | 90 | 1,50 s |
| Reaparição | 12 | 0,20 s |

- **Efeito:** por 1,5 s os inimigos perdem o alvo e procuram pelo último rastro. O golpe que vinha é desviado e o corpo aparece 30 px longe.
- **Rastro:** o rastro fica para quem sabe ler pegadas. Já existe: animais deixam pegadas novas pelo caminho que percorreram.
- **Visual:** folhas secas se levantam em volta do corpo. A silhueta vira uma mancha de sombra por 0,3 s.

### T07 · Círculo Pequeno do Céu
- **Escola:** Cultivo Interno de Ki · **Status:** proposta
- **Comando:** parado, segure `[lock]` (sem alvo) e `[ki]` por 3 s.
- **Controle (proposto):** parado, R3 + Y segurados juntos por 3 s. Equivale a Espaço + K por 3 s. Atenção: seção 8, item 1.
- **Descoberta:** estela de cultivo com um mestre sentado (proposta). Alternativa por observação: parar e recuperar Ki duas vezes sem golpes.
- **Custo:** 0 Ki + 5 Vigor. Recarga de 90 s (proposta).
- **Requisitos:** KI 2, CON 2.

| Fase | Quadros | Tempo |
|---|---|---|
| Concentração (parado) | 180 | 3,00 s |
| Efeito | 30 | 0,50 s |
| Recuperação (vulnerável) | 60 | 1,00 s |

- **Efeito:** +25 Ki de imediato. Sem o gasto do chá de erva. O custo é o tempo parado e a recarga.
- **Visual:** uma linha de luz jade sobe em espiral da barriga até a cabeça. O cabelo se mexe sem vento.

### T08 · Brasa do Dantian
- **Escola:** Cultivo Interno de Ki · **Status:** proposta
- **Comando:** aperte `[reinforce]` e `[ki]` juntos, com Vigor de 40 ou mais.
- **Controle (proposto):** LB + Y juntos, com Vigor de 40 ou mais. Equivale a Shift + K juntos. Atenção: seção 8, item 1.
- **Descoberta:** experimentação. Usar o Reforço e o Disparo na mesma respiração, com Vigor de 40 ou mais. O Livro registra a sequência como "feita por você".
- **Custo:** 40 Vigor + 0 Ki.
- **Requisitos:** KI 3, CON 3.

| Fase | Quadros | Tempo |
|---|---|---|
| Preparação | 20 | 0,33 s |
| Brasa (efeito, buff) | 300 | 5,00 s |
| Recuperação | 12 | 0,20 s |

- **Efeito:** nos 5 s, até dois Disparos de Ki não custam Ki e saem com dano +1 (2 para 3).
- **Forja:** a Brasa não aquece peça, não substitui a forja e não muda o trabalho de Mestre Brasa.
- **Visual:** uma brasa âmbar aparece na barriga e sobe. O disparo sai com um anel dourado e dois riscos.

## 5. Interações com sistemas existentes

| Sistema | Regra desta proposta |
|---|---|
| Esfolamento | `[ki]` perto de carcaça continua esfolando. T01 e T08 não disparam nesse caso. |
| Mineração | T02 não tira minério e não conta como trabalho de mineração. |
| Forja | Nenhuma técnica substitui a forja. T08 não aquece peça. |
| Livro de Técnicas | Cada técnica entra com sequência, origem e estado (Plena). Se houver versão enfraquecida, segue o padrão de `combat_techniques.json`. |
| Atributos | Usa só FOR, CON, AGI, INT, KI e SOR. PER e VON não existem (pendência). |

## 6. Pendências

- Confirmar a taxa de quadros real (assumida: 60 fps).
- Confirmar o layout da seção 1b e estender `Bindings` para gamepad (decisão do Lead Dev).
- Resolver os conflitos da seção 8 antes de fechar as sequências.
- Confirmar PER e VON: se não existirem, retirar do briefing; se forem criados, mapear.
- Validar os números em teste. Este documento não testou nada.
- Nomes finais de estelas, tumbas e lugares: decisão do roteiro.

## 7. Lista para o roteiro

Ids, nomes e sequências de teclado não mudaram. A coluna de controle foi acrescentada.

| ID | Nome | Escola | Comando (teclado) | Descoberta | Controle (proposto) |
|---|---|---|---|---|---|
| T01 | Palma do Rio Parado | Punho e Palma | `[lock]` + `[ki]` x2 | estela dos bambus / treino com javali | R3 + Y x2 em 0,5 s |
| T02 | Raiz que Racha a Pedra | Punho e Palma | `[sneak]` + `[cut]` | estela da tumba / treino de terra | LT + X |
| T03 | Fio Contra o Aparo | Lâmina e Espada | `[parry]` + `[cut]` (0,3 s) | treino: 5 aparos | B em ordem, X em até 0,3 s |
| T04 | Garça que Gira | Lâmina e Espada | segurar `[cut]` 0,5 s | estela da garça / campo aberto | segurar X 0,5 s e soltar |
| T05 | Três Pegadas no Junco | Passos Leves | `[step]` x3 em zigue-zague | pedra de quatro pegadas | A x3 em 0,6 s, analógico esquerdo em cada passo |
| T06 | Vento Sem Rastro | Passos Leves | `[lock]` + `[sneak]` + `[step]` | estela de bambu / treino de esquiva | R3 ativo + LT + A |
| T07 | Círculo Pequeno do Céu | Cultivo Interno de Ki | `[lock]` + `[ki]` parado 3 s | estela de cultivo / observar | R3 + Y juntos, 3 s parado |
| T08 | Brasa do Dantian | Cultivo Interno de Ki | `[reinforce]` + `[ki]` juntos | experimentação com Vigor 40+ | LB + Y juntos |

## 8. Conflitos com o que já existe (sinalizados, não resolvidos)

Nenhuma sequência foi trocada em silêncio. Os itens abaixo precisam de decisão.

| # | Conflito | O que acontece hoje | Decisão pendente |
|---|---|---|---|
| 1 | T07 e T08 contra o Disparo Concentrado | Segurar `[ki]` passa de 0,22 s e começa a carga (`ki_charge`, `hold`), com Ki de 30 ou mais. T07 segura Y por 3 s e T08 segura Y junto com LB | A carga deve ficar suspensa nessas duas técnicas? Ou só com `[lock]` sem alvo? |
| 2 | T01 e T07 com o mesmo começo (`[lock]` + `[ki]`) | T01 são dois toques curtos em 0,5 s. T07 é um segurar de 3 s. Um primeiro toque acima de 0,22 s já vira carga | Definir se um toque longo cancela T01 e passa a ser T07, ou se T01 exige toques abaixo de 0,22 s |
| 3 | T06 e o passo lateral | Passo lateral existente: `[lock]` + `[step]` com direção, contornando o alvo. T06 usa `[lock]` + `[sneak]` + `[step]` | Com `[sneak]` segurado, o passo lateral ainda vale? Se não, T06 tem prioridade |
| 4 | T06 e o passo longo | Passo longo existente: `[sneak]` + direção + `[step]` (`dash` em `combat_techniques.json`). T06 começa igual, com `[lock]` a mais | Qual tem prioridade quando há alvo travado e aviso de golpe? |
| 5 | T04 e o `[cut]` segurado | Não confirmei o que `[cut]` segurado faz hoje com alvo travado (estocada, Reforço com modificador). Não li esse trecho do código | Verificar no código antes de fechar T04 |

Gamepad: o layout da seção 1b depende de estender `Bindings`, que hoje só aceita tecla e botão do mouse. Isso fica na pendência da seção 6, para o Lead Dev.
