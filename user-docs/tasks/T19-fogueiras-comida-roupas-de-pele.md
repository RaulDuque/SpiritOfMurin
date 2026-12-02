# T19 — Fogueiras, comida e roupas de pele

**Estado:** **feita em 2026-12-02** (implementada e compilada; testes aguardam o criador; [relatório](../relatorios/2026-12-02-t19-acampamento.md); [GDD](../../design/gdd/acampamento.md)) · **Frente:** sobrevivência · **Depende de:** T18 (espaços corpo e cabeça), T08f (ossos e Agulha de Osso), T08b (veneno), T09 (chuva) · **Combina com:** T20 (prática de Fabricação), T18b (desgaste das roupas) · **Origem:** pedido do criador de 2026-12-02 ("fogueiras, comida e roupas de pele") · **Tamanho estimado:** 3 sessões (fogueira; receitas; roupas de pele)

## Objetivo do jogador

Longe da clareira, juntar galhos e pedras, montar uma fogueira num chão que aceite fogo, cozinhar ali o que caçou e
colheu e voltar a ela depois, achando-a no mapa. Escolher a comida pelo que precisa agora: um caldo que devolve Vida, um
chá que devolve Ki, uma infusão que corta o veneno. Ver o efeito antes de comer. Com as peles da caça, a Agulha de Osso
e as tiras, costurar um gorro e um colete de pele e vesti-los como as peças da T18.

## O que o jogo já faz (conferido no código em 2026-12-02)

- **Fogueira fixa da clareira:** classe `Campfire` em `src/Plains/Landmarks.cs` (desenho, luz à noite em `SetNight`). Ela
  nasce pela semente: `PlainsGenerator.cs` (`Force(2, 1, FeatureKind.Campfire, mid)`) e `PlainsWorld.cs`
  (`case FeatureKind.Campfire`). No mapa usa `MapIcon.Campfire` (`src/Game/MapIcons.cs`). **Não há como fabricar nem
  pôr uma fogueira nova.**
- **Cozinhar:** E na fogueira chama `PlainsGame.Cook()` (`src/Plains/PlainsGame.cs`). Ele faz **a primeira receita
  possível** com `station: "fogueira"`: não deixa escolher. A estação vale a até 48 px de qualquer `Campfire`.
- **Receitas de fogueira hoje:** só carnes assadas (`assar_macia`, `assar_ave`, `assar_rija`, `assar_tartaruga`,
  `assar_raposa`, `assar_cervo`, `assar_lobo`) em `assets/data/plains/plains_items.json`. Todas devolvem **Vigor**
  (`vigor_now`), com o bônus do Preparo de Caça (`HarvestRules.CookedVigor`).
- **Comer e usar:** `PlainsGame` (por volta da linha 1720) aplica `heal_now`, `regen_amount`/`regen_seconds`,
  `vigor_now` e `antidote`. A potência de INT multiplica o que tem `medicine: true`. O texto do efeito na bolsa sai da
  linha ~1585 ("+4,0 Vida em 6 s", "+25 vigor", "neutraliza o veneno da víbora"). **Nenhum item devolve Ki.**
- **Veneno:** `VenomSettings` em `src/Creatures/ViperBrain.cs`; drena Vida e Ki; a Raiz Amarga (`antidote: true`)
  neutraliza. Com veneno, o Ki não volta nem pagando Vigor (`plains_progression.json → recovery`).
- **Recuperação paga com Vigor:** `src/Progression/RecoveryRules.cs`, regras em `design/gdd/plains-progression.md` §3.3.1.
- **Gravar a jornada:** só a esteira (`MeditationMat` em `Landmarks.cs`; `PlainsGame.Meditate`). A fogueira não grava.
- **Chuva:** `src/Plains/Weather.cs` (chuva, `Wetness`). Decisão da T09 ainda em vigor: a fogueira não apaga na chuva
  (`design/gdd/clima-e-agua.md`).
- **Peles e couros:** Esfolar dá peles por grau (`plains_progression.json → hides`; `HarvestRules.Skin`). **Agulha de
  Osso** (`agulha_osso`, 2 por Ossos) existe como material, "para costurar couro em roupas e bolsas, mais adiante". Tiras
  de amarração vêm das peles rasgadas.
- **Espaços de roupa:** `corpo` e `cabeca` (`EquipRules.Slots` em `src/Items/EquipRules.cs`). Uma peça por arquivo em
  `assets/data/equipamento/roupas/` e `capacetes/`, com `defense` e `weight` (`assets/data/equipamento/LEIA-ME.md`).
  `/create roupa` e `/create capacete` já geram peças jogáveis.

## O que falta

1. **Fogueira de acampamento:** item fabricável (por exemplo "Fogueira de Pedras") que se põe no chão com E, com uma
   prévia verde (pode) ou vermelha (não pode) e o motivo ("Na água não", "Perto demais de outra fogueira").
2. **Chão válido:** relva, terra, margem seca e areia; nunca água rasa ou funda, junco, dentro de touceira ou rente a uma
   árvore. Caverna e masmorra: conforme a decisão abaixo.
3. **Memória:** cada fogueira posta fica gravada (posição e estado) e aparece no mapa e no minimapa com o ícone de
   fogueira. Um limite de fogueiras acesas por jornada, em dados.
4. **Escolher o que cozinhar:** E na fogueira abre uma lista curta das receitas de fogueira possíveis (com "tenho X de
   Y"), em vez de fazer a primeira.
5. **Receitas distintas** (comida e preparos de fogueira, **não poções**: o Alquimista fica para a fase das poções):
   - **Vida:** um caldo (cura aos poucos, maior que a erva);
   - **Ki:** um chá (devolve Ki aos poucos; não funciona com veneno, como a recuperação de hoje);
   - **Veneno:** uma infusão que neutraliza e protege por alguns segundos contra o próximo bote.
6. **Campo novo de Ki** nos itens (`ki_now` e/ou `ki_regen_amount` + `ki_regen_seconds`), lido pela mesma rotina de
   comer.
7. **Efeito antes de consumir:** na bolsa, no atalho e na lista da fogueira, mostrar o efeito com os números reais de
   agora ("Vida 6/12 → 9/12 em 8 s", "Ki 40/100 → 70/100", "neutraliza o veneno · protege 20 s").
8. **Roupas de pele:** um gorro (cabeça) e um colete (corpo) costurados com pele, tiras e a Agulha de Osso; arte numa
   classe `<Nome>Art` própria, prancha visual antes do código, prévia na Inspeção.
9. A esteira continua sendo o único lugar que grava, até o criador decidir outra coisa.

## Dependências

- **T18:** espaços `corpo` e `cabeca`, camadas do personagem e `/create roupa|capacete`.
- **T08f / T08b:** ossos, Agulha de Osso, glândulas e Raiz Amarga como ingredientes.
- **T09:** chuva, se a decisão for apagar a fogueira na chuva.
- **T20 (opcional):** fabricar fogueiras, caldos e roupas conta prática de Fabricação. Se a T20 vier depois, a T19 deixa
  um ponto de chamada pronto.
- **T18b (opcional):** desgaste das roupas de pele. Sem a T18b, as peças nascem sem desgaste.

## Decisões abertas (do criador)

> **Respondidas em 2026-12-02:** 1 **B** (queima e reacende com lenha), 2 **C** (apaga só sem abrigo), 3 **B** (devolve
> as pedras), 4 **C** (em qualquer lugar fechado, com fumaça que espanta morcegos), 5 **A** (só corpo e cabeça), 6 **A**
> (a agulha se gasta). Prancha: gorro **A** e colete **A**. As opções abaixo ficam como registro.

1. **Combustível da fogueira.**
   - A) não precisa: acesa, fica acesa;
   - B) queima por um tempo de jogo (por exemplo 1 dia) e se reacende com 1 Galho Rijo ou 1 Tora;
   - C) acesa enquanto você está perto; longe, vira brasa e reacende sozinha quando você volta.
   Recomendação: **B**, com o tempo em dados e brasa visível. Dá motivo para juntar lenha sem punir quem se afasta.
2. **Chuva.**
   - A) não apaga (como hoje);
   - B) apaga na chuva forte e se reacende com lenha;
   - C) apaga só sem abrigo (debaixo de árvore grande continua).
   Recomendação: **A** nesta tarefa (a fogueira é o ponto seguro, e a T09 recomendou isso); B ou C depois, se você quiser.
3. **Recolher a fogueira.**
   - A) não se recolhe: fica no mundo para sempre;
   - B) apagar e desmontar devolve as pedras (a lenha queimada se perde);
   - C) desmontar devolve tudo.
   Recomendação: **B**. O limite de fogueiras faz sentido, e a lenha gasta tem custo.
4. **Fogueira em caverna e masmorra.** A) não pode; B) só nas cavernas geradas; C) em qualquer lugar fechado, com fumaça
   que espanta morcegos. Recomendação: **A** agora (as cavernas têm regras de luz e memória próprias, T11).
5. **Roupas de pele: quais espaços?** A) só os dois de hoje (corpo e cabeça); B) mais um espaço "costas" (capa de pele);
   C) mais "mãos" e "pés". Recomendação: **A**. Novos espaços mexem nas camadas aprovadas do personagem e merecem uma
   tarefa própria.
6. **A Agulha de Osso** é gasta na costura (A) ou é uma ferramenta que fica na bolsa (B)? Recomendação: **B**: fica e,
   com a T18b, se desgasta.

## Dados editáveis (proposta)

- `assets/data/plains/plains_items.json`:
  - item `fogueira_pedras`: `category: "ferramenta"`, `place: { "kind": "campfire" }`;
  - itens de comida novos com os campos de hoje e os novos: `ki_now`, `ki_regen_amount`, `ki_regen_seconds`,
    `venom_ward_seconds`;
  - receitas com `station: "fogueira"` e um campo novo `needs` (item que precisa estar na bolsa sem ser gasto: a Agulha
    de Osso, a Carapaça Rachada como tigela).
- `assets/data/plains/acampamento.json` (novo): `max_fires`, `min_distance_between`, `burn_hours`, `refuel_items`,
  `rain_puts_out`, `pickup_returns`, `valid_ground` (lista de terrenos), `cook_radius` (hoje 48 px fixo no código).
- `assets/data/equipamento/capacetes/gorro_pele.json` e `assets/data/equipamento/roupas/colete_pele.json`: `wear`
  (`slot`, `art`, `defense`, `weight`), `onde`.
- Exemplo de receitas (números para começar, todos em dados):

| Receita | Ingredientes | Efeito |
|---|---|---|
| Caldo de Ossos | 1 Ossos + 1 carne crua qualquer + Carapaça Rachada (tigela, não gasta) | +8 Vida em 10 s (medicinal: INT aumenta) |
| Chá de Erva de Água | 1 Erva de Água + 1 Broto de Bambu | +30 Ki em 8 s (nada com veneno) |
| Infusão Amarga | 1 Raiz Amarga + 1 Casca de Salgueiro | neutraliza o veneno e protege 20 s |
| Gorro de Pele | 1 Pele Comum + 1 Tira + Agulha de Osso (não gasta) | cabeça, defesa 0,03, peso 0 |
| Colete de Couro de Lobo | 1 Couro Resistente + 2 Tiras + Agulha de Osso (não gasta) | corpo, defesa 0,10, peso 0,08 |

## Critérios de conclusão (jogáveis)

1. Com os materiais, fabrico a Fogueira de Pedras, aperto E num chão de relva e ela fica ali, acesa, com luz à noite.
2. Na água rasa, no junco ou rente a uma árvore, a prévia fica vermelha, aparece o motivo e nada é gasto.
3. Afasto-me, medito na esteira, fecho o jogo, volto com Continuar: a fogueira está no mesmo lugar e no mapa.
4. E na fogueira mostra a lista do que dá para cozinhar; escolho o caldo e só ele é feito.
5. Ao selecionar o caldo, o chá ou a infusão, vejo o efeito com os meus números de agora antes de usar.
6. O chá devolve Ki; envenenado, ele recusa com o motivo, e a infusão neutraliza.
7. Costuro o gorro e o colete, visto pela bolsa, vejo no personagem nas 4 vistas e a defesa entra na conta da T18.
8. Jornada antiga carrega sem fogueiras novas e sem perder nada; a esteira continua sendo o único lugar que grava.

## Exemplos jogáveis

- **A noite no bosque:** caço um cervo no Bosque do Orvalho ao entardecer, monto a fogueira na pastagem, asso a carne e
  faço um Caldo de Ossos com o osso do cervo. Durmo de pé esperando a manhã ao lado do fogo. No dia seguinte, o mapa
  mostra a fogueira no bosque e eu volto a ela depois de caçar.
- **A víbora do riacho:** a víbora me acerta. Abro a bolsa e a Infusão Amarga diz "neutraliza o veneno · protege 20 s".
  Uso, volto à pedra quente e o próximo bote não envenena.
- **O colete do lobo:** depois da Encosta Cinzenta, com Couro Resistente, tiras e a agulha, costuro o colete. A bolsa
  compara: "Defesa 8% → 10% · Vigor por corte +10% → +8%".

## Prompt pronto para executar

```text
Tarefa T19 do SpiritOfMurin — Fogueiras, comida e roupas de pele.

Quero montar uma fogueira longe da clareira, num chão que aceite fogo, cozinhar ali e achá-la de novo quando voltar.
Quero comidas que fazem coisas diferentes (Vida, Ki, veneno) e ver o efeito antes de comer. E quero costurar roupas com
as peles da caça.

1. Base e regra de tempo
Parta da origin/main atualizada. Leia GUIA.md, CLAUDE.md, docs/elementos/PADRAO.md,
user-docs/tasks/T19-fogueiras-comida-roupas-de-pele.md, design/gdd/plains-progression.md (§3.3.1 e §3.7),
design/gdd/clima-e-agua.md (a fogueira e a chuva) e assets/data/equipamento/LEIA-ME.md. Use uma worktree separada e
preserve as minhas edições manuais e a arte do protagonista. Não crie nem execute testes, não abra o jogo: só a
compilação final (dotnet build). Registre o que conferir em user-docs/tasks/testes-pendentes.md.

2. O que construir
- A Fogueira de Pedras: fabricar, pôr no chão com prévia verde ou vermelha e o motivo, gravar na jornada e mostrar no
  mapa e no minimapa.
- E na fogueira abre a lista do que dá para cozinhar, com "tenho X de Y".
- Receitas distintas de fogueira para Vida, Ki e veneno, usando a mesma rotina de comer de hoje, com um campo novo de Ki.
  São comida e preparos, não poções.
- O efeito com os meus números de agora antes de consumir, na bolsa, no atalho e na lista da fogueira.
- Gorro e colete de pele (espaços cabeça e corpo da T18), com prancha HTML antes do código e prévia na Inspeção.
- A esteira continua sendo o único lugar que grava a jornada.
- Números, terrenos válidos, limites e receitas em dados (assets/data/plains/acampamento.json e plains_items.json).

3. Decisões que ainda preciso tomar (pergunte uma por vez, com recomendação; avance nas partes independentes)
1) Combustível: A) não precisa; B) queima por um tempo e reacende com lenha; C) brasa quando estou longe.
2) Chuva: A) não apaga; B) apaga na chuva forte; C) apaga só sem abrigo.
3) Recolher: A) não se recolhe; B) devolve as pedras; C) devolve tudo.
4) Caverna e masmorra: A) não pode; B) só nas cavernas geradas; C) em qualquer lugar.
5) Espaços das roupas de pele: A) só corpo e cabeça; B) mais costas; C) mais mãos e pés.
6) A Agulha de Osso: A) gasta na costura; B) fica na bolsa como ferramenta.

4. Fechamento
Atualize o GDD (design/gdd/plains-progression.md §3.7 ou um GDD novo de acampamento), o índice dos elementos e as
pendências. Relatório em user-docs/relatorios/ + índice, com a tabela "quero mudar isto → arquivo → campo". Commits
atômicos e push para a main. Envie o link do commit, o do relatório e "Implementado e compilado. Testes aguardam
solicitação do criador." (só se a compilação passou).
```
