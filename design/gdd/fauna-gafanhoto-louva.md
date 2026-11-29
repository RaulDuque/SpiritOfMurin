# Fauna — Gafanhoto-Lâmina e Louva-a-Deus Jade (T08c)

*Criado em 2026-11-29 com a T08c. É a fonte única das decisões das duas espécies e do Aparo; a T08
(`user-docs/tasks/T08-fauna-expandida-chefes.md`) aponta para cá. Pranchas aprovadas:
`user-docs/relatorios/2026-11-29-t08c-prancha-gafanhoto-louva-deus.html` e
`user-docs/relatorios/2026-11-29-t08c-prancha-pata-serrilhada.html`. Valores em `assets/data/plains/plains_gafanhoto.json`,
no bloco `parry_*` de `assets/data/plains/plains_fauna.json` e em `assets/data/equipamento/armas/pata_serrilhada.json`.*

## 1. Overview

Dois encontros no capim alto dos arbustos, que se leem pela silhueta mesmo quando o verde do corpo se mistura ao capim.
- **O Gafanhoto-Lâmina** defende um **tufo alto** nas horas quentes. Quando percebe o jogador, **dobra as patas**: a
  cabeça ainda o segue, até que o **ponto fica fixo** (um brilho corre pelas lâminas). Ele **salta** até lá; o corpo sobe e
  a **sombra fica no chão**, desenhando a linha. O **pouso** acerta uma vez quem ficou na linha. Quem saiu da linha vê o
  gafanhoto **cair de lado**, debatendo-se: a abertura. Fora do território, ele **volta ao tufo** em saltinhos.
- **O Louva-a-Deus Jade** é o raro do gafanhoto (5% dos tufos, por indivíduo). Espera em **guarda alta** (lâminas
  dobradas na frente da cabeça, asas em leque) e ataca quem chega perto com **dois golpes**: o 1º, uma **pausa** com a
  lâmina **erguida atrás da cabeça** (vem outro), o 2º mais longo, e então a **postura baixa** (a abertura).
- **O Aparo** (novo, decisão do criador): uma janela curta com a lâmina erguida na frente, que segura as lâminas do
  louva-a-deus.

## 2. Player Fantasy

- **Gafanhoto:** "o tufo está quieto, mas sei que tem dono. Quando as patas dobram e as lâminas brilham, ele já decidiu
  onde pousar: saio da linha e o pego caído."
- **Louva-a-Deus:** "a pata recolhida diz que vem o segundo; aparo os dois, ou dou um passo na pausa, e entro quando ele
  abaixa as lâminas."

## 3. Detailed Rules

### 3.1 Onde e quando

- **Habitat:** um tufo de capim alto num ladrilho de **arbustos** (`TileKind.BushGrass`), sorteio próprio por ladrilho
  (`grasshopper_chance`, 3%), a pelo menos `grasshopper_min_start_tiles` (9) ladrilhos de onde se acorda.
- **Garantido:** um tufo do outro lado dos Campos das Tocas, 4 ladrilhos além do centro dos arbustos, na linha que sai da
  clareira (`PlainsGenerator.GuaranteedGrasshopper`). É um ladrilho fixo novo: numa jornada antiga, o objeto sorteado que
  estivesse nele dá lugar ao tufo (como a víbora e a tartaruga garantidas da T08b).
- **Horas quentes** (`hot_from`–`hot_to`, 9–17 h): defende o tufo. Fora delas fica no tufo e só reage de muito perto
  (alerta × `cold_alert_mult`, 0,45).
- **Níveis:** gafanhoto 2–4, louva-a-deus 3–4 (`plains_progression.json` → `creatures`).

### 3.2 Gafanhoto: sinal → ação → abertura

1. **Alerta** pela distância e pelo jeito de andar: parado 20, agachado 36, andando 72, lutando 92 px.
2. **Dobra** (`fold_seconds`, 0,55 s). Durante `track_fraction` (70%) a cabeça segue o jogador; depois o **ponto fica fixo**
   e o brilho corre pelas lâminas.
3. O ponto fica dentro do salto (`jump_max`, 110 px) e do território (`territory_radius`, 120 px em volta do tufo).
4. **Salto** (`jump_seconds`, 0,55 s; altura `jump_height`, 16 px): o corpo segue a parábola; a sombra corre em linha reta
   no chão. No ar (mais de 6 px de altura) ele não pode ser cortado.
5. **Pouso** `overshoot` (10 px) além do ponto, na mesma linha. Acerta quem estiver a `hit_radius` (12 px): **uma vez por
   pouso**, dano `damage` (1). Depois fica parado `settle_seconds` (0,6 s).
6. **Errou:** fica **caído de lado** `stagger_seconds` (1,3 s) — a abertura.
7. Depois: se o jogador continua no território e à vista, dobra de novo; senão **volta ao tufo** em saltinhos de
   `hop_distance` (22 px) a cada `hop_seconds` (0,3 s).
8. Golpeado parado no tufo, vira-se para quem bateu.

### 3.3 Louva-a-Deus Jade: dois golpes, a pausa, a abertura

1. **Guarda alta** (postura defensiva própria). Dentro do território (`territory_radius`, 90 px) e à vista, aproxima-se
   devagar (`stalk_speed`, 12 px/s).
2. A `trigger` (26 px), **preparo** (`windup_seconds`, 0,45 s), virando-se com o jogador.
3. **1º golpe:** a lâmina da frente sai (`strike1_out`, 0,1 s) e tem **contato próprio** por `strike1_active` (0,1 s), alcance
   `strike1_reach` (22 px), linha de `contact_radius` (8 px).
4. **Pausa** (`pause_seconds`, 0,6 s): a lâmina fica erguida atrás da cabeça e acompanha o jogador.
5. **2º golpe:** as duas lâminas varrem (`strike2_out` 0,12 s, contato `strike2_active` 0,12 s, alcance `strike2_reach`
   30 px). O corpo **avança** até `strike2_lunge` (18 px), mas para a `strike2_gap` (12 px) do jogador: nunca o atravessa.
6. **Abertura** (`open_seconds`, 1,2 s): postura baixa, lâminas no chão; não golpeia. Depois volta à guarda.
7. Cada golpe acerta **uma vez**, com o próprio momento de contato.

*Ajustes desta entrega (sobre a proposta da prancha):* pausa de 0,5 → **0,6 s** (o jogador fica 0,7 s invulnerável depois de
um golpe; com 0,5 s o 2º contato caía dentro dela); gatilho de 30 → **26 px** (30 era o limite exato do 1º golpe, que às
vezes passava raspando); o **passo do 2º golpe** (o 1º golpe, quando acerta, empurra o jogador 26 px para trás, e o 2º
não o alcançaria) e o **limite de 12 px** desse passo (sem ele o louva-a-deus atravessava quem estivesse colado).

### 3.4 O Aparo (decisão do criador: criar agora)

- Ação **`parry`**: tecla **U** e **botão do meio** (troca em Esc → Controles). Só com algo na mão.
- Abre uma janela de `parry_window` (0,18 s) com a lâmina erguida à frente; o corpo fica preso mais `parry_recovery`
  (0,22 s). Custa `parry_vigor_cost` (6) de vigor, **devolvido quando segura um golpe**: errar o tempo é que custa.
- Segura um golpe **aparável** que chega de frente (`parry_arc_degrees`, 120° no total). Nesta versão, só as duas lâminas do
  louva-a-deus são aparáveis; o pouso do gafanhoto não (é para sair da linha).
- Golpe aparado: nada de dano, um clarão na lâmina, o som seco do aparo e o louva-a-deus **recua meio passo**
  (`parry_push`, 8 px). O 2º golpe aparado **alonga a abertura** em `parry_open_bonus` (0,6 s).
- O prólogo (Vale) não liga o Aparo: nada muda lá.

### 3.5 Materiais (proficiências que já existem)

| Material | De onde | Como |
|---|---|---|
| Quitina Leve | carcaça do gafanhoto | E com lâmina (**Esfolar**); guardada para a Extração, que ainda não existe |
| Pata Serrilhada | carcaça do gafanhoto | E à mão; **equipável** como lâmina curta (decisão do criador) |
| Quitina de Jade | carcaça do louva-a-deus | E com lâmina (**Esfolar**) |
| Lâmina de Jade | carcaça do louva-a-deus | E à mão; guardada para uma arma futura |

A bolsa diz de onde vem cada uma (campo `onde`). Cada parte vem uma vez por carcaça.

### 3.6 Pata Serrilhada como arma (decisão do criador: equipável agora; prancha aprovada)

Lâmina curta (`equip: knife`), alcance 25 px (a faca de pedra tem 22), dano 1, 2 cortes, esfola e corta bambu.

## 4. Formulas

- Altura no salto: `h(k) = 4 · jump_height · k · (1 − k)`, `k = t / jump_seconds`.
- Ponto do salto: `alvo = jogador`, limitado a `jump_max` a partir do gafanhoto e a `territory_radius` a partir do tufo;
  pouso = `alvo + direção · overshoot`.
- Acerto do pouso: `|jogador − pouso| ≤ hit_radius`, uma vez por pouso.
- Golpe do louva-a-deus: acerta quando a distância do jogador ao segmento `corpo → corpo + direção · alcance · saída` é
  `≤ contact_radius` durante o contato.
- Passo do 2º golpe: `min(strike2_lunge, max(0, distância − strike2_gap))`.
- Raro: `FaunaRoll.Roll01(semente, id do tufo, 2) < rare_chance` (0,05).
- Aparo: segura se `ação = Aparo`, `t ≤ parry_window` e `|ângulo(frente, golpe)| ≤ parry_arc_degrees / 2`.

## 5. Edge Cases

- **Dois tufos vizinhos:** cada inseto defende o seu; o pouso de um pode acertar quem luta com o outro (é o jogo). Os
  testes põem os vizinhos de lado para medir cada um sozinho, e registram quem foi posto de lado.
- **Corte que encontra outro animal:** os testes registram o alvo pretendido, o atingido, a distância, a direção e quem
  estava no caminho (aconteceu com um gafanhoto vizinho na semente 20261126).
- **Jogador colado no louva-a-deus:** o passo do 2º golpe para a 12 px; o golpe ainda acerta.
- **No ar:** o gafanhoto não pode ser cortado; a sombra continua mostrando onde vai pousar.
- **À noite:** o gafanhoto quase não reage; o tufo continua lá.
- **Jornada antiga:** carrega com os tufos; a tecla do Aparo existe (vem do mapa de entradas do projeto).

## 6. Dependencies

- T07 (linguagem de combate, foco, barra junto ao animal), T06 (escolha do E entre carcaça, erva e pegada).
- T18 (armas em dados e camadas): a Pata Serrilhada.
- `FaunaRoll` (sorteio fixo do raro), `PlainsWorld` (carcaças e partes), `PlainsGenerator` (tufos).

## 7. Tuning Knobs

Todos em `assets/data/plains/plains_gafanhoto.json` (com `_doc`), editáveis também na Inspeção (F → 4 e 5):
- gafanhoto: `hot_from/to`, `alert_*`, `cold_alert_mult`, `fold_seconds`, `track_fraction`, `jump_max`, `jump_seconds`,
  `jump_height`, `overshoot`, `hit_radius`, `damage`, `settle_seconds`, `stagger_seconds`, `territory_radius`,
  `hop_distance/seconds`, `health`, `body_radius`, `rare_chance`, a forma `shape` (corpo, coxa, lâmina, joelho, sombra);
- louva-a-deus (`mantis`): `alert_*`, `trigger`, `windup_seconds`, `strike1_*`, `pause_seconds`, `strike2_*` (com `lunge` e
  `gap`), `open_seconds`, `contact_radius`, `damage`, `parry_push`, `parry_open_bonus`, `stalk_speed`, `walk_speed`,
  `territory_radius`, `health`, `body_radius`; a forma `mantis_shape` (pescoço, braço, lâmina, asas);
- o Aparo: `parry_*` em `plains_fauna.json`; onde nascem: `grasshopper_chance` e `grasshopper_min_start_tiles` em
  `plains_worldgen.json`; a arma: `pata_serrilhada.json`.

## 8. Acceptance Criteria (`tests/integration/InsetosCheck.cs`, sementes 20261126 e 777, assistência desligada)

1. Tufos no capim dos arbustos, nenhum na clareira; o garantido além dos Campos das Tocas; a clareira e os encontros
   anteriores continuam lá (`habitat`).
2. O gafanhoto dobra as patas a ~72 px andando; o ponto fixa aos 70% da dobra; a sombra segue a linha; o pouso acerta uma
   vez quem ficou (`gafanhoto`).
3. Sair da linha depois de fixado faz errar; ele fica caído; o contra-ataque entra (`erra`); o mesmo na diagonal
   (`diagonal`).
4. Fora do território, volta ao tufo (`volta`).
5. O louva-a-deus: preparo, 1º golpe com contato próprio, pausa de 0,6 s, 2º golpe com contato próprio, abertura; o corte
   entra na abertura (`louva`).
6. O Aparo segura os dois golpes, empurra meio passo e alonga a abertura; cedo demais não segura e gasta vigor; um passo na
   pausa esquiva o 2º (`aparo`).
7. Quitina Leve e Pata Serrilhada, uma vez cada; junto de uma erva, o E oferece as duas; a pata vai para a mão (`coleta`).
8. 5% por indivíduo, fixo; o tufo raro sempre vira o louva-a-deus; Quitina de Jade e Lâmina de Jade (`raro`).
9. Carcaça e raro mantidos ao sair do bloco, voltar, gravar e continuar (`persiste`, `persiste2`); jornada antiga
   (`oldsave`).
10. Unidade: `tests/unit/Plains/InsectFaunaTests.cs` (9 testes).
