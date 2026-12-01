# Escavação com a pá, prospecção e lugares subterrâneos (T10)

*Criado em 2026-11-30 (T10). Dados: `assets/data/plains/plains_escavacao.json`, `assets/data/lugares/lugares.json`.
Código: `src/Plains/DigRules.cs`, `PlainsGenerator.Dig.cs`, `DigSite.cs`, `PlainsGame.Dig.cs`, `src/World/Underground.cs`.
Desenho: `src/Elements/Solo/EscavacaoArt.cs`, `src/Elements/Tools/PaArt.cs`. Prancha: `user-docs/relatorios/2026-11-30-t10-prancha-escavacao.html`.*

## 1. Visão geral

A pá abre a terra onde o chão é mole: relva, lama, margem, mato, a encosta e o bosque. Cada ladrilho tem um único ponto de
escavação, com id estável `dig@tx,ty`. Alguns ladrilhos vazios mostram uma **pista**, e ela diz o que está enterrado:
- **terra fofa com uma raiz aparecendo** (pista vegetal);
- **pedrinhas coloridas na borda de uma falha** (pista mineral).

Cavar revela um **achado solto**, que se recolhe com E, ou um **veio** pequeno ou médio. O veio é a mesma jazida que a
picareta da T05 já minera, com o desenho, as rachaduras, a resistência e os materiais dela.

Escavar, minerar e entrar numa caverna são três ações diferentes:
- **Escavar:** a pá trabalha o chão.
- **Minerar:** a picareta trabalha a rocha exposta.
- **Entrar numa caverna:** uma boca na superfície leva a outra cena e devolve o personagem pela mesma boca. A base disso
  está pronta para a T11.

## 2. Fantasia do jogador

Caminhando pela Planície, o jogador nota algo diferente no chão e decide se vale a pena cavar. Quem conhece o desenho do
cobre reconhece a cor das pedrinhas antes de cavar. Quem praticou Rastreamento confirma o que está embaixo ao examinar. A
pá raspa e expõe o veio, e a picareta, trazida pelo atalho, termina o trabalho. Dias depois, o buraco e o veio pela
metade continuam como ficaram.

## 3. Regras

**3.1 A pá**
- **Como se consegue (decisão do criador: "os dois"):**
  - A **Pá Velha** (`pa_velha`, força 1) fica num ladrilho livre perto do lamaçal do javali. O lugar é escolhido uma vez
    por jornada e gravado em `old_shovel`.
  - Pegar a Pá Velha libera a receita da **Pá Lapidada** (`pa_lapidada`, força 2): Vara de Bambu 1 + Pedra Bruta 2 +
    Tira de Amarração 1. São materiais que já se obtêm antes da pá.
  - O campo `requires` em `plains_items.json` controla essa liberação.
- **Equipamento:** ela entra como as outras ferramentas: `equip: shovel`, desenho na mão, ícone na bolsa, atalhos 1–6/Q/R
  e o golpe ([cut]).
- **Vigor (decisão do criador):** 3 por golpe, o mesmo custo do machado e da picareta. O valor é `tool.vigor` da pá; com
  0, vale o `cut_vigor_cost`.
- **Onde morde:** o golpe atinge um ponto à frente dos pés, a até `min(18, alcance da pá)` px.
  - Se uma pista ou um buraco estiver a até 16 px desse ponto, o golpe trabalha esse ponto.
  - Senão, trabalha o ponto do próprio ladrilho, se houver; não havendo, abre um novo ali.
  - Se o golpe acertar uma rocha, uma árvore ou um bicho, a pá não cava naquele golpe.

**3.2 Onde a pá não cava** (o motivo aparece numa frase curta)
- **Água:** raso, fundo ou vau (`DepthAt` da T09): "A pá não cava na água."
- **Clareira inicial:** até `ClearingRadius + clearing_margin_tiles`.
- **Lugares fixos e carimbados:** fogueira, esteira, pontos de missão, lugares feitos à mão e o quadrado do Mapa de Testes.
  No Mapa de Testes, o quadrado é a exceção: ali tudo se cava.
- **Tocas e covis:** coelho, raposa, toca dos lobos, pedra da víbora.
- **Bocas de lugares subterrâneos:** `Underground.IsMouth`.
- **Margem de lago com bando de patos próprio (T08h):** vale mesmo com o bando migrado, para que ele encontre a margem ao
  voltar de manhã.
- **Margem de lago onde um bando visitante está pousado:** enquanto `WeatherTime < ReturnAt`.
- **Pedra exposta:** a pá avisa "O veio está exposto. Use a picareta." e ensina o atalho da picareta. Em rocha sem veio, o
  aviso é "Rocha dura demais para a pá".
- **Item no chão a até 10 px do ponto:** "pegue antes". A escolha de alvo da T06 continua com o E.

**3.3 Pistas**
- **Onde aparecem:** só em ladrilho vazio, com uma chance por habitat (`signs`) fixa pela semente e pelo ladrilho.
- **Onde nunca aparecem:**
  - na água ou no vau;
  - a menos de `min_start_tiles` do despertar;
  - em lugares fixos ou carimbados;
  - nos juncos ou na clareira com vista de um lago;
  - na margem de um lago dos patos;
  - nas bocas de lugares subterrâneos;
  - nos ladrilhos que uma jornada antiga já tocou (`dig_blocked`, gravado na primeira carga com a T10).
- **O que se vê e o que se lê:**

| Pista | Aparência (tamanho do jogo) | Diferente de |
|---|---|---|
| Vegetal | montinho de terra fofa (14×9 px) com uma raiz clara curvada saindo e uma folhinha | o chão do javali: mancha chata de 22×11 com torrões e cascos; a pegada: duas marcas escuras de 2 px |
| Mineral | falha fina e escura em zigue-zague, com 3–4 pedrinhas na borda na **cor do veio** (`look.vein`), que às vezes brilham; com pedra solta embaixo, as pedrinhas são pálidas | o chão do javali e as pegadas (nenhum dos dois tem cor nem falha) |

- **Examinar uma pista (E):**
  - **Iniciante:** "o chão está diferente aqui".
  - **Com `kind_grade` (1):** distingue vegetal de mineral. A Erboristeria lê a raiz; o Rastreamento lê as pedrinhas.
  - **Com Rastreamento `find_grade` (2):** nomeia o minério ou o item.
  - A primeira vez dá prática (Rastreamento ou Erboristeria) e o XP de pista.
  - O pulso de Ki do Rastreamento Mestre não muda: continua só para animais raros.

**3.4 O ponto e seus estados** (`DigStage`)

| Estado | Como se vê | O que o leva adiante |
|---|---|---|
| Intacto | relva, ou a pista | o primeiro golpe |
| Começado | terra raspada com farelo ao lado (`Raspado`) | golpes até a resistência do solo |
| Revelado | cova escura com o monte de terra ao lado (`Aberto`); dentro, o **ícone do achado com brilho** (recolher com E) ou o **veio em pé** (minerar com a picareta) | E no achado; a picareta esgota o veio |
| Esgotado | cova seca e vazia (`Vazio`); o veio minerado deixa o cascalho | — |
| Assentado | terra chata e meio transparente (`Assentado`) | só um buraco esgotado **sem veio**, depois de `close_after_days` dias (decisão do criador) |

- O trabalho no solo fica em `DigRecord.Work`.
- O trabalho da picareta no veio fica em `Worked["veio@tx,ty"]`, como em qualquer rocha. Por isso um veio pela metade volta
  com as rachaduras.
- O achado, o bônus de SOR e os materiais do veio saem uma única vez.

**3.5 Mapa (decisão do criador)**
Só o veio confirmado vai para o mapa e o minimapa: revelado e ainda não esgotado, com o ícone `Vein` e um ponto na cor
do minério. As pistas examinadas não viram marcador.

## 4. Fórmulas

- **Golpes para abrir:** `ceil(strikes_do_solo / força_da_pá)`.
  - Relva 2, margem 2, lama 1, mato 3, encosta 3, bosque 2.
  - A Pá Velha leva 2 golpes na relva; a Lapidada, 1.
- **Pista no ladrilho:** existe quando `Rand01(tx, ty, 70) < signs[habitat].chance`.
  - É mineral quando `Rand01(tx, ty, 71) < signs[habitat].mineral`; senão, vegetal.
- **Achado:** `Roll(seed, "dig@tx,ty", "find") × (vein + nothing + Σ pesos dos itens)` cai numa faixa da tabela da
  pista: `mineral`, `vegetal` ou `free`.
  - Se cair num veio, `Roll(…, "vein")` escolhe o elemento pelos pesos de `veins[habitat]`.
  - Se cair num item, `Roll(…, "count")` dá a quantidade entre `min` e `max`.
- **Bônus (regra da T05):** sai quando `Roll(seed, id, "bonus:item") < min(cap, chance + per_sor × SOR)`. É sorteado uma
  vez, ao revelar, e mais SOR só acrescenta.
- **Pesos dos veios:** foram tirados dos habitats de cada jazida, com pequena × 1 e média × 0,5. Exemplo na relva: cobre
  pequena 0,5, quartzo pequena 0,5, carvão pequena 0,25, cobre média 0,2.
- **Assentar:**
  - **Condição:** `Esgotado ∧ sem veio ∧ WeatherTime − EmptiedAt ≥ close_after_days × day_seconds`.
  - **Valores:** 3 × 480 s.

## 5. Casos de borda

- **Jornada antiga (sem `digs`):**
  - carrega sem buracos;
  - grava em `dig_blocked` os ladrilhos que já tocou: coleta, caça, partes, trilhas, trabalho, marcadores, pistas
    (`Clues`) e o lugar onde estava. Nenhuma pista nasce ali.
  - A Pá Velha também evita esses ladrilhos.
- **Sair do bloco, meditar, fechar e continuar:**
  - os registros voltam do save, e o bloco refaz o nó do ponto e do veio;
  - o achado é o mesmo, porque é fixado pela semente e pelo id;
  - o achado já sorteado fica gravado no registro (`find`).
- **Reabrir a bolsa ou trocar de ferramenta:** nada muda, porque o achado não depende da ferramenta.
- **Pista ao lado de uma erva ou pegada:** a roda da T06 escolhe o alvo do E, e a pá usa a outra tecla ([cut]).
- **Lago cujo bando migrou:** a margem continua protegida (`DucksHome`, que só depende da semente e do lago).
- **Buraco assentado:** golpear de novo responde "a terra assentou aqui". O ponto continua esgotado.

## 6. Dependências

- **T05:** ferramentas, `WorldElement`, `ResourceRules`, trabalho salvo e SOR.
- **T06:** bolsa, atalhos, fabricação e escolha de alvo.
- **T07:** prática de Rastreamento e Erboristeria, e o XP de pista.
- **T08h:** bandos e `ducks_away`.
- **T09:** `DepthAt`, `LakeAt`, lagos e `WeatherTime`.
- **Minérios** (2026-11-30): os 12 materiais em 3 tamanhos.

## 7. Botões de ajuste

- **Em `plains_escavacao.json`:**
  - `soil.*.strikes`
  - `signs.*.chance`, `signs.*.mineral`
  - `min_start_tiles`, `clearing_margin_tiles`
  - `finds.{mineral,vegetal,free}` (`vein`, `nothing`, `items[]`, `bonus[]`)
  - `veins.<habitat>.<elemento>`
  - `read.kind_grade`, `read.find_grade`
  - `close_after_days`
  - `xp_found`
  - `old_shovel.search_tiles`, `old_shovel.offset`
- **Em `plains_items.json`:** `pa_velha`, `pa_lapidada` (`tool.power`, `reach`, `vigor`) e a receita `pa_lapidada`
  (`inputs`, `requires`).

## 8. Critérios de aceite

1. Com a pá na mão, o golpe na relva abre uma marca já no primeiro golpe e mostra quantos faltam.
2. A pá não cava na água, na clareira, nem em lugares fixos, tocas, bocas ou margens dos patos, e dá o motivo. Na rocha com
   veio, o aviso é "O veio está exposto. Use a picareta.".
3. Uma pista mineral de cobre mostra as pedrinhas verde-água. Cavar expõe a jazida de cobre, e a picareta a minera com
   rachaduras e materiais.
4. Um veio revelado e não minerado continua exposto depois de sair, meditar e continuar. Um veio pela metade volta com as
   rachaduras. O achado sai uma única vez.
5. A receita da Pá Lapidada só aparece depois da Pá Velha e mostra tenho/necessário.
6. O mapa mostra só o veio revelado, até ele se esgotar.
7. Um buraco vazio sem veio vira terra assentada depois de `close_after_days` dias e continua esgotado.
8. Uma jornada antiga carrega sem erro, sem pista nos lugares que tocou.

## Lugares subterrâneos (base para a T11 e a T12)

**O modelo** (`src/World/Underground.cs`)
- `PlaceDef` (`assets/data/lugares/lugares.json`) tem:
  - `id` estável e `kind` (caverna, dungeon ou túmulo);
  - `scene`, a cena de destino;
  - `tile` e `anchor`, a boca na superfície, absoluta ou relativa à Encosta Cinzenta;
  - `exit` e `exit_distance`, a direção e a distância da volta;
  - `leads_to`, a passagem para outro lugar.
- `PlaceState` é o estado salvo de cada lugar: `collected`, `worked` (veios), `opened`, `disarmed`, `dead`, `seen` e
  `visited`. Ele é gravado em `SaveData.places`, e o lugar onde o personagem está fica em `SaveData.inside_place`.
- `Underground` cuida do resto:
  - carrega os lugares;
  - resolve as bocas (`ResolveMouths`);
  - protege as bocas (`IsMouth`: a pá e as pistas não mexem nelas);
  - tem `Enter(id)`, que devolve a cena, e `Leave(id, tileSize)`, que devolve a posição e a direção na superfície;
  - escolhe uma jazida grande com `LargeVein(catalog, kind, roll)`: os `minerio_*_grande.json`, com habitats caverna,
    dungeon e túmulo.

**Como montar uma entrada e voltar pela mesma boca** (roteiro para a T11)
1. **Cadastrar o lugar** em `lugares.json`, com `id`, `kind`, `scene`, `anchor: "encosta"`, `tile` relativo, `exit` e
   `exit_distance`.
2. **Fazer o gerador respeitar a boca:**
   - `PlaceDigs` já faz `Gen.DigProtected = Below.IsMouth`, então as pistas não nascem ali.
   - A T11 deve fazer o mesmo para os lagos, numa regra como `LakeFits`, e para os objetos, carimbando a boca com
     `AddStamp`.
3. **Desenhar a boca** como um elemento no padrão: `src/Elements/<Família>/BocaArt.cs` mais os dados. Com E perto dela:
   `PlainsGame` grava a jornada (`Snapshot`, como ao meditar), chama `Below.Enter(id)` e troca para `scene` pelo
   `CampaignRoot`.
4. **Ler e gravar o estado dentro:** a cena do lugar usa `Below.StateOf(id)` e `PlaceState.Mark(...)`, que impede uma
   segunda recompensa. As jazidas grandes vêm de `Underground.LargeVein`, e o trabalho da picareta fica em
   `PlaceState.Worked`.
5. **Sair:** `Below.Leave(id, TileSize)` devolve o ponto `boca + exit × exit_distance` e a direção. A Planície coloca o
   personagem ali, olhando para `exit`, sem gerar a superfície de novo de outro jeito, porque ela é função da semente.
6. **Continuar dentro do lugar:** com `inside_place` preenchido, a T11 decide se continua lá dentro ou na boca. A
   recomendação é a boca, como o desmaio na regra atual.
