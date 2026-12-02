# GDD: Acampamento — a Fogueira de Pedras, os preparos e as roupas de pele (T19)

*Criado em 2026-12-02 (T19). Decisões do criador de 2026-12-02: combustível **B**, chuva **C**, recolher **B**, caverna e
masmorra **C**, espaços das roupas **A**, agulha **A**; arte do gorro **A** e do colete **A** (prancha
`user-docs/relatorios/2026-12-02-t19-prancha-roupas-pele.html`).*

- **Dados:** `assets/data/plains/acampamento.json` (regras da fogueira), `assets/data/plains/plains_items.json` (o kit, os
  preparos, as receitas), `assets/data/equipamento/capacetes/gorro_pele.json` e `roupas/colete_pele.json`.
- **Código:**
  - `src/Plains/CampSettings.cs` (leitura das regras);
  - `src/Plains/PlainsGame.Camp.cs` (prévia, montar, memória, lista da fogueira, lenha, recolher, chuva, mapa, fumaça);
  - `src/Plains/PlainsGame.Food.cs` (Ki aos poucos, proteção contra o bote, efeito com os números de agora);
  - `Campfire` em `src/Plains/Landmarks.cs` (acesa ou em brasa);
  - `CaveCreature.Smoke` em `src/Creatures/CaveCreature.cs` (os morcegos e a fumaça).
- **Desenho:** `src/Elements/Capacetes/GorroPeleArt.cs`, `src/Elements/Roupas/ColetePeleArt.cs`; ícones em
  `src/Game/ItemIcons.cs`. A prancha sai de `tools/pranchas/prancha_roupas_pele.py`.

## 1. Overview

Longe da clareira, o jogador monta uma fogueira com o kit Fogueira de Pedras, num chão que aceite fogo. Ali ele cozinha
o que trouxe da caçada e da coleta. O jogo guarda a fogueira na jornada e a mostra no mapa, então dá para voltar a ela
depois. Ela queima por um tempo, se reacende com lenha e apaga na chuva quando está sem abrigo. Recolhida, devolve as
pedras. A fogueira pode ser montada também em caverna e masmorra, onde a fumaça espanta os morcegos. Os preparos de
fogueira fazem coisas diferentes:
- o caldo devolve a Vida;
- o chá devolve o Ki;
- a infusão neutraliza o veneno e protege do próximo bote.

O efeito aparece antes de comer, com os números do momento. Com as peles e a Agulha de Osso, o jogador costura um gorro e
um colete e os veste como as peças da T18.

## 2. Player Fantasy

"Eu escolho onde passar a noite." A expedição tem começo, meio e volta: caçar, juntar lenha, achar chão seco, acender,
cozinhar, costurar a pele do lobo e seguir. O mapa vai ganhando pontos de fogo que contam por onde se andou.

## 3. Detailed Rules

### 3.1 O kit e a prévia
- **Fabricar** a Fogueira de Pedras (aba Fabricação) com 4 Pedras Brutas e 2 Galhos Rijos. Conta Fabricação, como qualquer
  receita da bancada: 1 por ingrediente e 2 por peça, mais 10 na primeira (identidade `fogueira_pedras`).
- **Usar** o kit, pela bolsa ou por um atalho, abre a **prévia**: uma roda de pedras fantasma `preview_ahead` px à frente
  dos pés, na direção do olhar.
  - Verde: dá para montar.
  - Vermelha, com um X: não dá, e o motivo aparece em cima.
- **E** confirma: o kit é gasto e a fogueira nasce acesa. **Esc**, a tecla da bolsa ou a tecla do menu desistem, sem gastar
  nada. Desmaiar também desiste, e o kit fica na bolsa.
- **Limite:** `max_fires` fogueiras montadas por jornada, acesas ou apagadas. Recolher uma libera a vaga.
- Montar, reacender, recolher e vestir não dão prática nem XP.

### 3.2 Onde pode e onde não pode (o motivo da prévia vermelha)

| Situação | Motivo mostrado | Dado |
|---|---|---|
| Água funda ou rasa | "Na água não: o fogo não pega." | `ground_reasons.water` |
| Vau do riacho, lamaçal (margem alagada) | "No vau alagado não…" / "Na lama alagada não…" | `ford`, `mud` |
| Junco do lago | "No junco da margem não: o chão está alagado." | `reed` |
| Entre as touceiras | "Entre as touceiras não: o capim seco pega fogo." | `bushgrass` |
| Rente a árvore, bambu ou rocha em pé | "Rente a Pinheiro não: o fogo pega na madeira." | `tree_clearance` |
| Perto de outra fogueira (a da clareira conta) | "Perto demais de outra fogueira (60 px; precisa de 96)." | `min_distance_between` |
| Ponto marcado: esteira, fogueira da clareira, trouxa, pedra da víbora, árvore antiga, pá velha, sinal no chão, boca de caverna, escavação | "Aqui é um lugar marcado (a esteira de meditação)…" | `place_clearance` |
| Caverna/masmorra: rocha | "Na rocha não: não há chão aqui." | — |
| Caverna/masmorra: poça | "Na água da caverna não…" | — |
| Caverna/masmorra: soleira (saída, escada) | "Na soleira não: é a passagem de saída." | `caves.exit_clearance` |
| Caverna/masmorra: passagem selada | "Diante da passagem selada não…" | `caves.exit_clearance` |
| Masmorra: baú, porta, armadilha, alavanca | "Aqui é um ponto deste lugar (baú)…" | `place_clearance` |
| Um bicho no lugar | "Tem um bicho bem aí." | — |

Os chãos que aceitam fogo são relva e margem seca (`valid_ground`).

### 3.3 Memória, mapa e blocos
- Cada fogueira grava na jornada:
  - um id que nunca se repete (`fogueira#3`);
  - o lugar: vazio na Planície, ou o id da caverna/masmorra;
  - a posição;
  - até quando queima, no relógio da jornada (os segundos do clima);
  - se tem abrigo.
- O nó da fogueira existe só enquanto o bloco dela está carregado (ou enquanto você está no lugar dela, embaixo da terra).
  Quando o bloco descarrega, ficam a identidade e o estado. O combustível continua correndo pelo relógio da jornada, e a
  regra da chuva continua valendo pelo abrigo gravado.
- O abrigo é calculado ao montar e de novo cada vez que o bloco carrega. Se a árvore foi cortada, a fogueira perde o abrigo.
- O mapa (M) e o minimapa mostram o ícone de fogueira em cada fogueira montada. Na Planície aparecem as de fora; numa
  caverna ou masmorra, as daquele lugar.
- A esteira continua sendo o único lugar que grava a jornada. Uma fogueira montada depois da última meditação some se você
  fechar sem meditar, como qualquer outra mudança.

### 3.4 Combustível (decisão B) e chuva (decisão C)
- Acesa ou reacendida, a fogueira queima `burn_hours` horas de jogo. Um dia tem 24 h, que são `day_seconds` (480) segundos
  de jornada. Sem lenha, vira brasa: toras pretas, cinza e poucos pontos de brasa, com uma luz bem fraca. Em brasa, ela não
  cozinha.
- **Pôr lenha** (na lista da fogueira): gasta `refuel_count` de um dos `refuel_items` (Galho Rijo ou Tora) e volta a
  queimar `burn_hours` a partir de agora. O tempo não acumula.
- **Chuva:** com a chuva a partir de `rain.puts_out_from` (a chuva leve é 0,35), uma fogueira **sem abrigo** na Planície
  apaga. Abrigo é uma árvore em pé a até `rain.shelter_radius` px. Dentro de caverna e masmorra sempre há abrigo.
- Com chuva e sem abrigo, a lenha não pega: "Com esta chuva e sem abrigo ela não pega: espere passar."
- Política em dados: `rain.policy` = `sem_abrigo` (atual), `nunca` ou `chuva_forte`. Com `chuva_forte`, qualquer fogueira
  apaga a partir do limiar.

### 3.5 Recolher (decisão B)
**Recolher a fogueira** (na lista) apaga e desmonta. Devolve `pickup_returns`, que são as 4 Pedras Brutas; a lenha
queimada se perde. Recolher não dá prática.

### 3.6 Caverna e masmorra (decisão C)
- Dá para montar em qualquer lugar fechado (`caves.allowed`), com as recusas da tabela.
- **Fumaça:** um morcego a até `caves.smoke_radius` px de uma fogueira acesa se afasta dela a `caves.flee_speed` px/s, em
  vez de atacar. Ele também se afasta quando quem ele caça está perto do fogo e ele chega a menos de 2× o raio. Os outros
  bichos das grutas não mudam.
- Lá embaixo, a luz da fogueira está sempre no máximo.

### 3.7 A lista da fogueira
- **E** numa fogueira, a da clareira ou uma montada, abre a bolsa na lista do que dá para cozinhar ali, em vez de fazer a
  primeira receita. Trocar de aba ou fechar a bolsa volta ao normal.
- Cada receita mostra:
  - "tenho X de Y" de cada ingrediente, e o que precisa ficar na bolsa sem ser gasto (a carapaça do caldo);
  - **Produz:** a quantidade;
  - **Ao comer, agora:** o efeito de uma porção com os seus números deste momento;
  - **Prática:** o ofício e quanto ele ganha, com o bônus da primeira vez quando ainda não foi feito.
- Numa fogueira montada vêm também **Pôr lenha / Reacender**, com o estado ("Acesa: queima mais 14 h de jogo"; "Apagada
  (brasa)") e o abrigo, e **Recolher**.
- Cozinha-se a até `cook_radius` px de uma fogueira **acesa**. As receitas "na fogueira" da aba Fabricação seguem a mesma
  regra.

### 3.8 Os preparos (comida, não poções)

| Preparo | Ingredientes | Efeito por porção | Ofício e prática |
|---|---|---|---|
| Caldo de Ossos | 1 Ossos + 1 Carne Macia **ou** Rija; Carapaça Rachada na bolsa (tigela, não se gasta) | +8 Vida em 10 s, medicinal (× potência de INT) | Preparo de Caça: +3 por porção, +10 no primeiro caldo |
| Chá de Erva de Água | 1 Erva de Água + 1 Broto de Bambu | +30 Ki em 8 s; com veneno a bolsa recusa ("Com veneno o Ki não volta…"); se o veneno pega no meio, o Ki pendente espera | Erboristeria: +3, +10 no primeiro chá |
| Infusão Amarga | 1 Raiz Amarga + 1 Casca de Salgueiro | neutraliza o veneno e, por 20 s, o próximo bote não envenena; serve também sem veneno (só a proteção); **não** estanca o sangramento do morcego | Erboristeria: +3, +10 na primeira infusão |
| Carnes assadas (como antes) | 1 carne crua | Vigor (+25% por grau de Preparo) | Preparo de Caça: +3 por peça, +10 na primeira de cada carne |

- Os campos novos dos itens são `ki_now`, `ki_regen_amount`, `ki_regen_seconds` e `venom_ward_seconds`. A mesma rotina de
  comer aplica os efeitos antigos e os novos.
- A Raiz Amarga continua como era: neutraliza o veneno e cura 1. Não protege do próximo bote.
- **Bolso G:** escolhe só comida que devolve Vigor (`vigor_now`). O chá e a infusão não devolvem Vigor, então G nunca os
  consome; eles saem pela bolsa ou por um atalho. A bolsa avisa isso na linha deles. O caldo também não tem Vigor e fica de
  fora do G.
- **Efeito com os números de agora:** aparece em três lugares, sempre a partir do mesmo cálculo (`EffectNow`):
  - na bolsa, nas linhas "Agora, se usar:" de cada consumível;
  - na lista da fogueira;
  - na linha de rodapé dos atalhos (os dois primeiros com consumível: "1 Chá de Erva de Água: Ki 40/100 → 70/100 em 8 s").

  Exemplos: "Vida 6/12 → 12/12 em 10 s", "Ki 40/100: com veneno não volta (neutralize antes)", "Neutraliza o veneno
  (faltavam 9 s)", "Protege 20 s: o próximo bote da víbora não envenena". O aviso ao usar repete os números.
- **Cozinhar uma porção e cozinhar várias:** cada E numa receita faz **uma** porção (o `count` da receita, 1 em todas).
  Para fazer várias, aperte E de novo; cada vez gasta os ingredientes daquela porção e dá a prática por peça. O bônus de
  variedade (+10) vem só na primeira vez de cada preparo. Exemplos:
  - cinco caldos seguidos dão ao Preparo de Caça 13 + 3 + 3 + 3 + 3 = 25 de prática;
  - um chá dá 13 à Erboristeria, e o segundo, 3.

  Se faltar ingrediente, a fogueira estiver em brasa ou você estiver longe, nada é gasto e a prática não muda.
- **XP do personagem:** cada preparo na fogueira dá `xp.meat_cooked` (2), como a carne assada já dava. Os marcos dos
  ofícios dão a XP da T20 (10/25/50), e na trava do reino ela vai para a reserva.

### 3.9 Roupas de pele (decisões A e A)

| Peça | Espaço | Receita (a agulha **se gasta**) | Defesa | Peso |
|---|---|---|---|---|
| Gorro de Pele (`gorro_pele`) | cabeça | 1 Pele Comum **ou** 1 Pele de Raposa + 1 Tira + 1 Agulha de Osso | 3% | 0 |
| Colete de Couro de Lobo (`colete_pele`) | corpo | 1 Couro Resistente + 2 Tiras + 1 Agulha de Osso | 10% | +8% |

- Costurar conta Fabricação, com a chave de descoberta da receita:
  - gorro: 3 ingredientes + 1 peça = 5, mais 10 no primeiro;
  - colete: 6, mais 10 no primeiro.

  As duas receitas do gorro compartilham a identidade `gorro_pele`: a segunda não repete o bônus. Vestir não dá prática.
- 1 Ossos dá 2 agulhas, então cada peça custa meio osso.
- **Comparação na bolsa:** além de peça contra peça (defesa e peso), aparece a linha "Com tudo o que veste: defesa 8% → 11%
  · Vigor por corte 2,2 → 2,4". Ela soma as outras peças vestidas, o teto `defense_cap` e o custo do golpe da ferramenta
  na mão.
- **Arte:**
  - o gorro tem copa de pelo pardo com costura e aba virada de pelo creme, e esconde o coque e a faixa, como o chapéu de
    bambu;
  - o colete é de couro de lobo aberto na frente, com gola de pelo cinza e cordão de tiras, sobre a túnica verde. As
    mangas, a saia e a faixa jade continuam as da túnica.
  - Os dois aparecem nas 4 vistas e na Inspeção (`src/Dev/Inspecao.tscn`, setas de roupa e chapéu), sem código extra.
- Sem a T18b, as peças nascem sem desgaste.

## 4. Formulas

| Grandeza | Fórmula | Exemplo |
|---|---|---|
| Segundos de queima | `burn_hours × day_seconds / 24` | 24 h × 480 / 24 = 480 s |
| Horas que faltam | `(fuel_until − relógio) × 24 / day_seconds` | 240 s restantes = 12 h |
| Apaga na chuva | `chuva ≥ rain.puts_out_from` e sem abrigo (política `sem_abrigo`) | chuva leve 0,35 ≥ 0,3: apaga ao relento |
| Prática de um preparo | `cook_per_piece × count` (+ `variety_bonus` na primeira vez) | caldo: 3 (+10) |
| Prática de uma costura/kit | `craft_per_input × ingredientes + craft_per_piece × count` (+10 na primeira) | colete: 1×4 + 2×1 = 6 (+10) |
| Vida do caldo | `regen_amount × potência de INT` | 8 × 1,0 = 8 |
| Ki do chá | `ki_now + ki_regen_amount`, a `ki_regen_amount / ki_regen_seconds` por segundo, parado com veneno | 30 em 8 s = 3,75/s |
| Vigor por corte | `custo base × (1 + peso vestido)` | 2 × 1,18 = 2,36 |

## 5. Edge Cases
- **Kit sem confirmar:** fechar a prévia, desmaiar ou entrar/sair de caverna não gasta o kit.
- **Limite cheio:** a prévia nem abre e diz como liberar uma vaga.
- **Fogueira longe:** o relógio continua. Ao voltar, ela pode estar em brasa, mesmo que você não tenha visto apagar.
- **Chuva com o bloco descarregado:** a regra continua para todas as fogueiras da Planície pelo abrigo gravado.
- **Caverna:** a chuva não chega. Sair e voltar refaz o nó no mesmo lugar.
- **Jornada antiga:** carrega sem fogueiras montadas, sem Ki pendente e sem proteção. Nada se perde, e a esteira grava como
  sempre.
- **Chá durante o veneno:** a bolsa recusa usar. Se o veneno pega depois de beber, o Ki pendente espera e volta quando o
  veneno passar.
- **Infusão sem veneno:** pode usar, e só a proteção vale. A Raiz Amarga sem veneno continua recusada.
- **Morcego e sangramento:** a infusão não trata o sangramento; a linha de efeito avisa quando você está sangrando.
- **Recolher a fogueira da clareira:** não existe; ela é fixa e não tem lenha.

## 6. Dependencies
- T18 (espaços, camadas, comparação), T08f (ossos, agulha), T08b (veneno, Raiz Amarga), T09 (clima e relógio), T11/T12
  (cavernas, masmorras, morcegos), T20 (prática por ofício, marcos e XP), T06b (bolsos G/H, atalhos).
- T18b (feita, [durabilidade.md](durabilidade.md)): desgaste do gorro e do colete; seção "Consertar" na lista da fogueira (precisa de chama); benefícios de grau da Fabricação. A agulha continua gasta só na costura.

## 7. Tuning Knobs
Todos em `acampamento.json`, com explicação no `_doc` do arquivo: `max_fires`, `min_distance_between`, `preview_ahead`,
`cook_radius`, `valid_ground`, `ground_reasons`, `tree_clearance`, `place_clearance`, `burn_hours`, `refuel_items`,
`refuel_count`, `rain.*`, `pickup_returns`, `caves.*`. Nos itens: `ki_*`, `venom_ward_seconds`, `regen_*`, `place`. Nas
receitas: `inputs`, `needs`, `station`, `skill`, `discovery`. Nas roupas: `wear.defense`, `wear.weight`.

## 8. Acceptance Criteria
1. Com 4 Pedras Brutas e 2 Galhos Rijos, fabrico o kit (+8 de Fabricação, +10 na primeira). Ao usá-lo, a prévia fica verde
   na relva; E monta, e a fogueira fica acesa com luz à noite.
2. Na água, no junco, no lamaçal, entre touceiras, rente a uma árvore ou na esteira, a prévia fica vermelha com o motivo e
   nada é gasto.
3. Medito, fecho e Continuar: a fogueira está no mesmo lugar e no mapa e no minimapa, com o combustível que restava.
4. E na fogueira mostra a lista com "tenho X de Y". Escolho o caldo e só ele é feito.
5. Ao selecionar o caldo, o chá ou a infusão, vejo o efeito com os meus números de agora, também na bolsa e no rodapé dos
   atalhos.
6. O chá devolve Ki; envenenado, recusa com o motivo, e a infusão neutraliza e protege do próximo bote.
7. Costuro o gorro e o colete, cada um gastando uma agulha, e visto pela bolsa. Aparecem nas 4 vistas, e a defesa e o peso
   entram na conta da T18.
8. Sem lenha a fogueira vira brasa e reacende com 1 Galho Rijo. Na chuva, sem árvore perto, ela apaga; debaixo de árvore,
   não.
9. Recolher devolve 4 Pedras Brutas. Numa caverna monto a fogueira, e os morcegos não chegam perto dela.
10. Uma jornada antiga carrega sem fogueiras novas e sem perder nada; a esteira continua sendo o único lugar que grava.
