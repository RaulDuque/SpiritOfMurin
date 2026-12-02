# T19: acampamento, comida e costura

*2026-12-02 · ficha: [T19](../tasks/T19-fogueiras-comida-roupas-de-pele.md) · GDD novo: [acampamento.md](../../design/gdd/acampamento.md) · prancha: [2026-12-02-t19-prancha-roupas-pele.html](2026-12-02-t19-prancha-roupas-pele.html) · prompt: `promptgpt/pos-t13/03-T19-fogueiras-comida-roupas-de-pele.md`*

**Situação:** implementado e compilado (`dotnet build`: 0 erros, 4 avisos antigos). **Testes aguardam solicitação do
criador.** Pela regra desta rodada, não abri o jogo, não rodei o Painel nem os protocolos e não fiz capturas nem vídeos.
**Nada deste relatório foi observado em jogo.** O que está abaixo é o comportamento do código como foi escrito.

## Suas decisões (2026-12-02)

| Pergunta | Escolha |
|---|---|
| 1. Combustível | **B**: queima um tempo (24 h de jogo, em dados) e reacende com 1 Galho Rijo ou 1 Tora |
| 2. Chuva | **C**: apaga só sem abrigo (árvore em pé perto; caverna e masmorra sempre abrigam) |
| 3. Recolher | **B**: devolve as 4 Pedras Brutas; a lenha queimada se perde |
| 4. Caverna e masmorra | **C**: pode em qualquer lugar fechado; a fumaça espanta os morcegos |
| 5. Espaços das roupas de pele | **A**: só corpo e cabeça |
| 6. Agulha de Osso | **A**: gasta na costura (1 por peça; 1 Ossos dá 2 agulhas) |
| Arte do gorro (prancha) | **A**: gorro redondo com aba de pelo creme |
| Arte do colete (prancha) | **A**: colete aberto na frente, com cordão de tiras e gola de pelo |

## O percurso que você pediu, passo a passo (como o código faz)

1. **Caçar e trazer.** Carne, pele, ossos e ervas vêm como antes.
2. **Fabricar o kit** (aba Fabricação): Fogueira de Pedras = 4 Pedras Brutas + 2 Galhos Rijos. Fabricação +8 (+10 na
   primeira).
3. **Escolher o chão.** Ao usar o kit, pela bolsa ou por atalho, aparece a prévia à frente dos pés.
   - Verde: "✓ chão bom · E montar a fogueira aqui".
   - Vermelha, com o motivo: "Na água não", "No vau alagado não", "No junco da margem não", "Entre as touceiras não", "Rente
     a Pinheiro não", "Perto demais de outra fogueira (60 px; precisa de 96)", "Aqui é um lugar marcado (a esteira de
     meditação)…". Na caverna: "Na soleira não: é a passagem de saída", "Diante da passagem selada não", "Na água da
     caverna não".
   - **Nada é gasto até você confirmar com E.** Esc ou a tecla da bolsa desistem.
4. **Montar.** O kit é gasto e a fogueira nasce acesa, com luz à noite. O aviso diz quanto tempo ela queima e se tem abrigo.
5. **Cozinhar.** E na fogueira (a da clareira também) abre a bolsa na **lista da fogueira**. Cada receita mostra "tenho X
   de Y", o que ela produz, o efeito de uma porção com os seus números de agora e a prática que dá. Escolha com E; só ela
   é feita.
6. **Costurar.** Gorro de Pele e Colete de Couro de Lobo, na aba Fabricação. A bolsa compara com o que você está vestindo
   de verdade, inclusive o peso em Vigor por corte.
7. **Voltar.** A fogueira fica gravada, depois de meditar, e aparece no mapa e no minimapa. Longe dela, o combustível
   continua contando; ao voltar, ela pode estar em brasa. Ponha lenha pela lista.

## O que foi implementado

- **Fogueira de Pedras** (`src/Plains/PlainsGame.Camp.cs`, regras em `assets/data/plains/acampamento.json`):
  - prévia verde/vermelha com o motivo e confirmação;
  - limite de 5 fogueiras montadas;
  - memória na jornada: id, lugar, posição, combustível e abrigo;
  - nó criado e desfeito com o bloco, com o estado mantido;
  - ícone no mapa e no minimapa;
  - brasa quando apagada (desenho novo em `Campfire`);
  - chuva C, pôr lenha e recolher;
  - montagem em caverna e masmorra, com a fumaça que afasta os morcegos (`CaveCreature.Smoke`).
- **Lista da fogueira:** substitui o "assa a primeira receita possível". Cozinha-se só a até `cook_radius` (48 px) de uma
  fogueira acesa. A aba Fabricação segue a mesma regra.
- **Preparos** (comida e preparos, não poções), em `plains_items.json`, com a mesma rotina de comer:
  - **Caldo de Ossos:** +8 Vida em 10 s, medicinal. Precisa da Carapaça Rachada na bolsa, que não se gasta (campo novo
    `needs`).
  - **Chá de Erva de Água:** +30 Ki em 8 s (campos novos `ki_regen_amount`, `ki_regen_seconds`; também existe `ki_now`).
    Com veneno, a bolsa recusa com o motivo; se o veneno pega no meio, o Ki pendente espera.
  - **Infusão Amarga:** neutraliza o veneno e protege 20 s do próximo bote (campo novo `venom_ward_seconds`). Não estanca
    o sangramento do morcego, e o efeito avisa quando você está sangrando.
  - **Raiz Amarga:** igual à publicada. Neutraliza e cura 1, sem proteção.
- **Efeito antes de consumir** (`src/Plains/PlainsGame.Food.cs` → `EffectNow`):
  - na bolsa: "Agora, se usar: Vida 6/12 → 12/12 em 10 s";
  - na lista da fogueira;
  - no rodapé dos atalhos (os dois primeiros com consumível);
  - no aviso ao usar.
  - Vida, Ki, Vigor e veneno aparecem em linhas separadas.
- **Bolso G:** continua escolhendo só comida que devolve Vigor. Chá, infusão e caldo não têm Vigor, então G não os come; a
  bolsa avisa na linha deles.
- **Roupas de pele:**
  - Gorro de Pele (cabeça, defesa 3%, peso 0) e Colete de Couro de Lobo (corpo, defesa 10%, peso +8%), uma peça por arquivo
    em `assets/data/equipamento/`.
  - A arte é a opção A da prancha, nas classes `GorroPeleArt` e `ColetePeleArt`, registradas e visíveis na Inspeção.
  - Ícones novos para o kit, os três preparos e as duas peças.
- **Prática (T20) no evento certo:**

| Evento | Ofício | Prática |
|---|---|---|
| Fabricar o kit | Fabricação | 6 ingredientes × 1 + 1 peça × 2 = **8**, +10 na primeira (`fogueira_pedras`) |
| Costurar o gorro | Fabricação | 3 + 2 = **5**, +10 no primeiro (`gorro_pele`; a receita com pele de raposa usa a mesma identidade) |
| Costurar o colete | Fabricação | 4 + 2 = **6**, +10 no primeiro (`colete_pele`) |
| Caldo de Ossos | Preparo de Caça | **3** por porção, +10 no primeiro caldo |
| Chá de Erva de Água / Infusão Amarga | Erboristeria | **3** por porção, +10 no primeiro de cada |
| Assar carne (como antes) | Preparo de Caça | 3 por peça, +10 na primeira de cada carne |
| Montar, pôr lenha, recolher, vestir | — | **nada** |

- **Uma porção e várias:** cada E numa receita faz uma porção, porque o `count` é 1 em todas. Para fazer várias, aperte E
  de novo; cada vez gasta os ingredientes daquela porção e dá a prática por peça. O +10 vem só na primeira vez. Exemplos:
  - 5 caldos seguidos dão 13 + 3 + 3 + 3 + 3 = **25** de Preparo de Caça;
  - 2 chás dão 13 + 3 = 16 de Erboristeria.

  Falta de ingrediente, fogueira em brasa, distância ou desistir não gastam nada e não mudam a prática.
- **XP:** cada preparo na fogueira dá `xp.meat_cooked` (2), como a carne assada já dava; a primeira de cada receita da
  bancada dá `first_craft`, como antes. Os marcos dos ofícios dão a XP da T20, e na trava do reino ela vai para a reserva.
  A curva 1–50 não mudou.
- **A esteira continua sendo o único lugar que grava a jornada.**
- **Jornada antiga:** carrega sem fogueiras montadas, sem Ki pendente e sem proteção. Os campos novos (`fires`,
  `fire_seq`, `ki_regen_left`, `ki_regen_rate`, `venom_ward`) são opcionais.

## Quero mudar isto → arquivo → campo

| Quero mudar | Arquivo | Campo |
|---|---|---|
| Ingredientes do kit | `assets/data/plains/plains_items.json` | `recipes` → `fogueira_pedras.inputs` |
| Quantas fogueiras ao mesmo tempo | `assets/data/plains/acampamento.json` | `max_fires` |
| Distância entre fogueiras | `acampamento.json` | `min_distance_between` |
| Quais chãos aceitam fogo / o texto de cada recusa | `acampamento.json` | `valid_ground`, `ground_reasons` |
| Quão perto de árvore ou rocha | `acampamento.json` | `tree_clearance` |
| Distância dos lugares marcados | `acampamento.json` | `place_clearance` |
| Quanto tempo queima | `acampamento.json` | `burn_hours` |
| O que serve de lenha e quanto | `acampamento.json` | `refuel_items`, `refuel_count` |
| Regra da chuva (sem abrigo / nunca / chuva forte), limiar e raio do abrigo | `acampamento.json` | `rain.policy`, `rain.puts_out_from`, `rain.shelter_radius` |
| O que volta ao recolher | `acampamento.json` | `pickup_returns` |
| Caverna e masmorra: permitir, soleira, alcance da fumaça, fuga dos morcegos | `acampamento.json` | `caves.allowed`, `caves.exit_clearance`, `caves.smoke_radius`, `caves.flee_speed` |
| Distância para cozinhar | `acampamento.json` | `cook_radius` |
| Onde fica a prévia | `acampamento.json` | `preview_ahead` |
| Vida do caldo | `plains_items.json` | `caldo_ossos.regen_amount`, `regen_seconds` |
| Ki do chá | `plains_items.json` | `cha_erva_agua.ki_regen_amount`, `ki_regen_seconds` (ou `ki_now`) |
| Proteção da infusão | `plains_items.json` | `infusao_amarga.venom_ward_seconds` |
| Ingredientes dos preparos; tigela que não se gasta | `plains_items.json` | `recipes` → `inputs`, `needs` |
| Ofício que cada receita treina | `plains_items.json` | `recipes` → `skill` |
| Prática por porção / por ingrediente / por peça | `assets/data/plains/plains_progression.json` | `skill_practice.cook_per_piece`, `craft_per_input`, `craft_per_piece` |
| XP de cada preparo | `plains_progression.json` | `xp.meat_cooked` |
| Receitas do gorro e do colete (a agulha se gasta) | `plains_items.json` | `recipes` → `gorro_pele`, `gorro_pele_raposa`, `colete_pele` |
| Defesa e peso das peças | `assets/data/equipamento/capacetes/gorro_pele.json`, `roupas/colete_pele.json` | `wear.defense`, `wear.weight` |
| Cores e pixels do gorro / do colete | `src/Elements/Capacetes/GorroPeleArt.cs`, `src/Elements/Roupas/ColetePeleArt.cs` | `Colors`, as matrizes (refaça a prancha com `python tools/pranchas/prancha_roupas_pele.py`) |
| Desenho da brasa e da prévia | `src/Plains/Landmarks.cs` (`Campfire._Draw`), `src/Plains/PlainsGame.Camp.cs` (`CampPreview`) | — |

## Decisões que continuam pendentes

- Os bônus de achados de Lenhador e Minerador seguem como na T20, aguardando sua avaliação.
- Os benefícios de grau da Fabricação ficam para a T18b, assim como o desgaste das roupas e da agulha.
- Proposta minha, a confirmar: os preparos da fogueira dão a XP de `meat_cooked` (2), como a carne assada. Se preferir que
  só a carne dê XP, basta trocar a condição em `PlainsGame.Craft`.
- Proposta minha, a confirmar: o chá e a infusão treinam **Erboristeria**; o caldo, **Preparo de Caça**. Para trocar, mude
  `recipes[].skill`.

## Implementado × pendente × observado

| | Situação |
|---|---|
| Fogueira (prévia, recusas, montar, memória, mapa, combustível, chuva, recolher, caverna/masmorra, fumaça) | implementado, não observado |
| Lista da fogueira com "tenho X de Y", efeito por porção e prática | implementado, não observado |
| Preparos de Vida, Ki e veneno; campos novos; G sem preparos | implementado, não observado |
| Efeito com os números de agora (bolsa, lista, atalhos, aviso) | implementado, não observado |
| Gorro e colete (dados, arte A, ícones, Inspeção, comparação com o vestido) | implementado, não observado; a arte foi vista só na prancha |
| Bônus de Lenhador/Minerador, Fabricação por grau, desgaste | pendente (criador / T18b) |
| Observação real em jogo | **nenhuma**: aguarda você |

## Roteiro curto para experimentar depois

1. Jornada nova ou o Mapa de testes. Junte 4 Pedras Brutas (picareta nos veios) e 2 Galhos Rijos, e fabrique a Fogueira de
   Pedras. Veja +8 de Fabricação (+10 na primeira) na ficha.
2. Use o kit na margem do riacho, no vau, no junco do lago, entre touceiras e rente a um pinheiro. A prévia fica vermelha
   com o motivo, e Esc desiste sem gastar.
3. Monte na relva aberta. Espere anoitecer para ver a luz. Aperte E e veja a lista com "tenho X de Y".
4. Cace um javali (com Preparo Iniciante saem Ossos), pegue a Carapaça Rachada de uma tartaruga e faça um Caldo de Ossos.
   Olhe a linha "Ao comer, agora" antes e o aviso depois.
5. Deixe a víbora morder. Na bolsa, o chá diz "com veneno não volta"; a Infusão Amarga neutraliza e protege 20 s.
6. Costure o gorro e o colete. Compare na bolsa com a túnica e o chapéu vestidos, inclusive o Vigor por corte. Vista e
   gire o personagem nas 4 direções.
7. Espere chover longe de árvores: a fogueira apaga. Monte outra debaixo de uma árvore: ela aguenta. Ponha 1 Galho Rijo
   para reacender e recolha uma: voltam 4 Pedras Brutas.
8. Entre numa caverna, monte a fogueira longe da saída e veja os morcegos se afastarem.
9. Medite, feche e Continuar: as fogueiras estão nos mesmos lugares, no mapa, com o combustível que restava.

## Testes existentes que vão precisar de ajuste (quando você pedir)

- `tests/integration/JourneyCheck.cs` → "E at the campfire roasts the meat (once)": agora E abre a lista da fogueira, e
  assar exige escolher a receita (E de novo na lista). A asserção precisa passar pela lista.
- `tests/integration/PlainsRoute.cs` só anota o que E faz na fogueira e não quebra, mas a nota vai mostrar a lista em vez de
  "Assou".

## Commits

Veja o histórico da branch `main` a partir de `e90dee6`. Os commits são atômicos:
1. dados e código da fogueira e dos preparos;
2. roupas de pele com a arte e a prancha;
3. GDD e índices;
4. relatório e tarefas.
