# Sprint 2 · Pacote 2D — Arquitetura-base da expansão Murim

> Documento de arquitetura, sem código. Autor: CTO. Data: 2026-12-09.
> Base de leitura: `src/World/Underground.cs`, `src/Caves/*`, `src/Dungeons/*`, `src/Save/SaveGame.cs`, `src/Vale/ValeState.cs`,
> `src/Plains/PlainsGame.Cave.cs`, `PlainsGame.Dungeon.cs`, `PlainsGame.Village.CurralQuest.cs`, `assets/data/lugares/lugares.json`
> e `docs/design/murim/` (índice em `README.md`).
> Regra vigente (commit 9cb39eb): nenhum agente abre o Godot nem roda testes. A validação antes de commit é a revisão estática
> do dev - senior mais `dotnet build --no-incremental` com 0 erros. O que precisar ser visto no jogo vira checklist para o criador.
> IDs: seguem o registro do Creative Director Murim, [`docs/design/murim/00-registro-de-ids.md`](../design/murim/00-registro-de-ids.md).
> **Todo id deste documento é provisório até o criador aprovar o registro.** Ids que o registro ainda não tem estão marcados **(CTO, prov.)**.

## 1. Resumo

1. A expansão cabe no padrão que já existe: **lugar** (`PlaceDef`/`PlaceState`) montado longe da superfície na mesma cena.
2. Serra das Nuvens, cada nível da mina e a Tumba viram **lugares** com id estável. A Planície e o gerador dela não mudam.
3. Entradas por escada, fenda, poço e portal viram uma lista de **entradas** com id próprio, em vez de "uma boca por lugar".
4. Platôs, pontes e telhados usam **andares** (0, 1, 2) dentro de um lugar: ZIndex = andar × 100, camadas de tela ≥ 1000, e bits de colisão próprios por andar (paredes, água/vão, beiral).
5. Baús e estelas novos têm **id global** e estado num registro próprio no save; baús e portas das masmorras atuais ficam como estão.
6. A estela não ensina a técnica: ela **arma** o reconhecimento da sequência e grava a pista no Livro. A tecla aparece no primeiro uso certo.
7. Capítulos, fatos da história, contratos e reputação ganham um bloco `Story` no save; a missão do curral continua como está.
8. O save **continua no formato 3**, como já fizeram T13, T19 e T20: todo campo novo é aditivo e opcional, um save antigo carrega igual e nada é movido.
9. Sprint 3 faz a fundação (save, entradas, baús, estelas); Sprint 4 o conteúdo vertical; Sprint 5 capítulos e contratos.
10. Cada arquivo tem um dono só. As decisões do criador estão na seção 9.

## 2. O que já existe e se reaproveita

| Peça atual | Onde | Como serve à expansão |
|---|---|---|
| Lugar com id estável e estado próprio | `src/World/Underground.cs:25` (`PlaceDef`), `:64` (`PlaceState`) | cada nível da mina, a Tumba e a Serra são lugares; `PlaceState.Opened/Dead/Seen/Worked` guardam o que muda dentro |
| Dados de lugares | `assets/data/lugares/lugares.json` (`anchor` `""`, `encosta`, `primeira`, `dentro`; `leads_to`) | ganha lugares novos; `anchor: "dentro"` já cobre lugar sem boca na superfície |
| Interior longe da superfície, mesma cena | `PlainsGame.Cave.cs:142` (`InteriorAt` = 0, 300000) e `PlainsGame.Dungeon.cs:167` (+40000) | bolsa, Vida, Ki e progresso continuam sem troca de cena; só falta uma tabela de deslocamentos por tipo |
| Esconder e pausar a superfície | `PlainsGame.Cave.cs` `HideSurface` | o mesmo para qualquer lugar |
| Volta pela mesma boca | `Underground.Leave` (`:163`) | generalizar para "volta pela entrada usada" |
| Interação com E | `IPlaceUse` (`src/Dungeons/DungeonWorld.cs:17`), `DungeonChest` (`:432`) | baú e estela novos implementam `IPlaceUse` |
| Vão, borda e queda sem dano | `Player.GapLayer` = 16, `Player.LedgeLayer` = 64 (`src/Player/Player.cs:87`, `:94`); travessias (`Crossing*.cs`) | vãos de 48/64/96 px da Serra e "volta ao último apoio" |
| Fogueira com `Place` | `SavedFire.Place` (`SaveGame.cs:24`) | precedente de registro com escopo de lugar |
| Escolha "uma vez por jornada, longe do que foi visto" | `VillageAt`, `Grove`, `WolfDen`, `CaveBlocked` em `SaveData` | posição da porta da Trilha do Penhasco na Planície |
| Geração versionada | `LakeGeneration`, `LakeLegacyCells` | `LayoutGen` por lugar: um save antigo mantém a planta que já viu |
| Livro de Técnicas | `BookEntry` (`src/Vale/ValeState.cs:8`), estado `Pista` já usado (`PlainsGame.Sulco.cs:369`) | a estela grava uma entrada `Pista`; o primeiro uso certo vira `Plena` |
| Missão do curral | `PlainsGame.Village.CurralQuest.cs` (etapas em `VillageHeard` "cais-marcas-curral:n") | fica como está; o quadro novo só a lê como contrato concluído |
| Escrita segura do save | `SaveGame.Save` (temporário, releitura, `File.Replace`, `.anterior`) | protege a gravação: um JSON inválido com os campos novos nunca substitui o arquivo |

Camadas de colisão em uso: 1 paredes, 2 jogador, 4 criaturas, 16 água funda e vão (`PlainsWorld.WaterLayer` = `Player.GapLayer`), 64 beiral (`Player.LedgeLayer`). **Livres: 8, 32, 128, 256, 512 …** Nenhuma camada tem nome em `project.godot` hoje.

## 3. Modelo de dados proposto

### 3.1 IDs estáveis (regras)

- `snake_case` ASCII, sem acento, nunca renomeados depois de publicados no save. Renomear = criar alias em `ids_antigos` no JSON do dado. O nome de exibição pode mudar.
- Prefixos do registro: `serra_`, `pantano_`, `costa_`, `mina_`, `tumba_`, `cidade_`, `bau_`, `estela_`, `tec_`, `cap_`, `ctr_`, `quadro_`.
- Técnicas: `tec_t01_palma_do_rio_parado` … `tec_t08_brasa_do_dantian` (registro §3), sem colisão com as tarefas T01–T20 nem com `combat_techniques.json`.
- Ids atuais continuam: `gruta_do_eco`, `masmorra_do_eco`, `masmorra_do_sulco`, `caverna@tx,ty`, `masmorra@<id>`, `cais-marcas-curral`.
- **Lugar** (mapa montado, com `PlaceState`) é diferente de **área** (faixa, POI ou sala dentro de um lugar, usada para mapa, banner e fatos). Só o lugar tem estado próprio no save.

### 3.2 Lugares e áreas (`assets/data/lugares/lugares.json`, campos novos opcionais)

| Lugar | Tipo | Áreas (registro) | Observação |
|---|---|---|---|
| `serra_das_nuvens` | `regiao` (novo) | `serra_pe_da_serra`, `serra_cinturao_de_neblina`, `serra_cume`; POIs `serra_mirante_do_falcao`, `serra_cla_penhasco` (camadas `serra_cla_c1_base` … `serra_cla_c5_pico_do_mestre`), `serra_templo_dos_sinos`; elementos `serra_escadaria_do_templo`, `serra_ponte_de_cordas`, `serra_desfiladeiro_tres_perguntas` | andares 0–2; as 5 camadas do Clã são áreas distribuídas nesses andares |
| `mina_n1`, `mina_n2`, `mina_n3` | `caverna` | pai `mina_caverna` (grupo, sem mapa próprio) | um lugar por nível; nome de exibição em aberto (risco R6) |
| `tumba_mestre_antigo` | `tumulo` | `tumba_anel_silencio`, `tumba_anel_peso`, `tumba_anel_eco`, `tumba_camara_central`; salas `tumba_s1_vestibulo_estelas`, `tumba_s2_corredor_reflexos`, `tumba_s4_sala_guardiao` | `tumba_s3_camara_tecnicas` reservada (backlog) |
| `cidade_submersa` | reservado | `cidade_salao_dos_ecos` | fora das Sprints 3–5, salvo decisão do Producer e do criador |

Os telhados (`pantano_aldeia_afundada_telhados`) usam o mesmo modelo de andares quando o Pântano entrar.

Campos novos de `PlaceDef` (todos com padrão que reproduz o comportamento atual):

- `parent` (string): grupo do lugar (`mina_caverna`, `subterraneo`) para mapa e textos.
- `areas` (lista): `id`, `floor`, retângulo; o banner e o mapa usam a área, o save só o lugar.
- `floors` (int, padrão 1): quantos andares o lugar tem.
- `layout` (string): qual gerador ou planta monta o lugar (`caverna`, `masmorra`, `serra`, `mina`, `tumba`).
- `layout_gen` (int, padrão 1): versão da regra de geração; um save guarda a versão que viu.
- `camera` (`[l, t, r, b]` opcional): limites da câmera; vazio = limites da própria planta.
- `interior_slot` (int): qual deslocamento do mundo o lugar usa (tabela fixa em código, ver 3.4).

### 3.3 Entradas (novo arquivo `assets/data/lugares/entradas.json`)

| Campo | Exemplo | Para quê |
|---|---|---|
| `id` | `mina_entrada_fenda_do_vento` | chave estável |
| `from` / `to` | `serra_das_nuvens` → `mina_n1` (`""` = Planície) | origem e destino |
| `kind` | `escada`, `fenda`, `poco`, `portal`, `trilha` | animação, som e regra de passagem |
| `at` / `arrive` | ponto nomeado na planta de cada lado (`"mirante/fenda"`) | onde se entra e onde se aparece |
| `floor_from` / `floor_to` | 1 → 0 | andar de saída e de chegada |
| `needs` | `""`, `item:corda`, `tecnica:dash_pleno`, `aberta:mina_entrada_poco_da_forja` | trava; vazio = livre |
| `two_way` | `true` | regra do design: toda rota é de dois sentidos |

Entradas previstas:

| Id | De → para | Origem do id |
|---|---|---|
| `serra_entrada_trilha_do_penhasco` | Planície ↔ `serra_das_nuvens` | (CTO, prov.) |
| `mina_entrada_fenda_do_vento` | Serra (Mirante) ↔ mina | registro |
| `mina_entrada_poco_da_forja` | Serra (Clã) ↔ mina | registro |
| `mina_entrada_poco_dos_sinos` | Serra (Templo) ↔ mina | registro |
| `mina_escada_n1_n2`, `mina_escada_n2_n3` | entre níveis | (CTO, prov.) |
| `tumba_entrada_boca_da_nevoa`, `tumba_entrada_olho_do_lago` | Pântano ↔ Tumba | registro; só quando o Pântano existir |

O nível de destino das três entradas da mina está em conflito nos documentos (mundo: N1, N2, N3; vilas: todas no N1). O modelo aceita os dois: muda só o campo `to` no dado (decisão 11).

Transição: sair de um lugar e entrar em outro é **Leave + Enter** (irmãos), sem pilha de lugares. O save guarda o lugar e a entrada usada.

### 3.4 Andares, camadas e câmera

- **Andar** = um `Node2D` `Andar_<n>` dentro do lugar, com `ZIndex` base = n × 100 (relativo).
- **Colisão: um conjunto de bits por andar.** Hoje água/vão (16) e beiral (64) são de todos; com dois andares, o vão do andar 1 pararia o jogador no andar 0. Tabela (CTO, prov.):

| Andar | Paredes | Água e vão | Beiral |
|---|---|---|---|
| 0 (superfície, como hoje) | 1 | 16 | 64 |
| 1 | 8 | 128 | 256 |
| 2 | 32 | 512 | 1024 |

  Jogador e criaturas continuam nas camadas 2 e 4. Ao trocar de andar (escada, rampa, área de transição) muda **só a máscara**, com operação de bits: `mask = (mask & ~BitsDoAndar(de)) | BitsDoAndar(para)`. Nada mais na máscara é tocado (cada sistema que hoje liga ou desliga 16/64, como nado e salto, passa a pedir o bit do andar atual por `Floors.Gap(andar)` e `Floors.Ledge(andar)` em vez da constante). Alternativa mais simples para lugares com um só andar ativo por vez: desligar `CollisionLayer` do andar inativo; a tabela fica como regra para os que têm andares visíveis juntos (Serra).
- **Nomes das camadas** em `project.godot` (`layer_names/2d_physics/layer_1` … `layer_11`): `paredes_a0`, `jogador`, `criaturas`, `paredes_a1`, `agua_vao_a0`, `paredes_a2`, `beiral_a0`, `agua_vao_a1`, `beiral_a1`, `agua_vao_a2`, `beiral_a2`. Só nomes; nenhum valor muda. Dono: lote 3B.
- **Queda e vão**: "volta ao último apoio", sem dano, como no design (§7.1), com os bits do andar.
- **Ordem de desenho (ZIndex)**: hoje CombatText 60, GainFeed 55, NearBar 52 e TargetMarker 50 (`PlainsGame.cs:322-327`) ficariam atrás do `Andar_1` (100). Regra:
  - camadas de tela e marcadores: `ZIndex` ≥ 1000 (CombatText 1060, GainFeed 1055, NearBar 1052, TargetMarker 1050), sem mudar a ordem entre eles;
  - jogador e criaturas: `ZIndex` = andar × 100, trocado na mudança de andar (sem reparentar; o jogador já é reparentado ao entrar no lugar e não deve sê-lo de novo);
  - falcão em voo: andar × 100 + 20; pato e faisão em voo: andar × 100 + 5;
  - efeitos de chão (`ChaoMolhado` −7 com `ZAsRelative=false`, sombra do falcão −4, bolhas −3): andar × 100 + valor atual. `ChaoMolhado` passa a ser relativo ao andar ou recebe o deslocamento explícito.
- **Deslocamentos dos interiores**: tabela única em `Floors.cs`. Os slots 0 e 1 vêm de `CaveSettings.InteriorAt` (`CaveSettings.cs:210`) e ficam **exatamente** como hoje: slot 0 = 300000 (cavernas), slot 1 = +40000 (masmorras). Saves e plantas atuais dependem desses valores. Slots novos (Serra, mina, tumba) só se somam depois, todos abaixo de 1.000.000 px por precisão de `float`.
- **Câmera**: limites por lugar (campo `camera` ou retângulo da planta), definidos ao entrar e restaurados ao sair. Zoom não muda.
- **Chunking**: a Planície continua com chunks de 512 px e raio 2. Lugares pequenos montam inteiros. Lugares grandes (Serra, mina) montam por **sala/área**: ativam as que estão a até 1 área do jogador e pausam as outras (mesma ideia do `ScreenCull`). Nada é gerado por chunk dentro dos lugares, para manter a planta determinística por semente + id + `layout_gen`.

### 3.5 Baús de tesouro (`assets/data/tesouros/baus.json`)

`id`, `place`, `area`, `at` (ponto nomeado), `floor`, `kind` (`comum`, `selado`, `de_mestre`, mais a marca `isca` do cofre falso), `needs` (chave, ordem de sinos, técnica), `loot` fixo no dado (moedas, itens, página), `clue` (frase de pista opcional), `event` (opcional: o encontro que o faz aparecer, como E2 e E5).
Estado no save: lista de ids abertos. Loot fixo: abrir dá sempre o mesmo, uma vez por jornada.

Baús das Sprints 3–4 (registro §2, os que caem na Serra, na mina e na tumba): `bau_serra_mirante_falcao`, `bau_serra_cla_relicario_fundador`, `bau_serra_templo_relicario_sino`, `bau_mina_n1_cache`, `bau_mina_n2_camara_alagada`, `bau_mina_n2_pele_cristalina`, `bau_mina_n3_camara_selada`, `bau_tumba_falso_anel_silencio`, `bau_tumba_sarcofago`. Também cabe na Sprint 3: `bau_planicie_esconderijo_pele_marcada` (Planície, evento E2). Os de Pântano, Costa e Cidade esperam as regiões.
O Mapa das Veias aparece em dois baús (registro §6, conflito 3): o dado aceita, mas a decisão é do criador (decisão 12).

### 3.6 Estelas e o Livro de Técnicas (`assets/data/tesouros/estelas.json` e `assets/data/tecnicas/sequencias.json`)

Estela: `id`, `code` (`E-T02`), `place`, `area`, `at`, `floor`, `tech` (vazio nas estelas só de lore), `short` e `long` (texto do roteiro), `scrapable` (pode ser raspada pela Ordem do Pó; a raspagem é **estado** da mesma estela, nunca outro id, e nunca fecha a via).

| Id (registro §4) | Técnica | Sprint |
|---|---|---|
| `estela_t02_raiz`, `estela_t04_garca` | `tec_t02_raiz_que_racha_a_pedra`, `tec_t04_garca_que_gira` | 4 (Tumba, `tumba_s1_vestibulo_estelas`) |
| `estela_tumba_01_origem`, `_02_filosofia`, `_03_cisao`, `_06_guardiao`, `_07_heranca` | só lore | 4 |
| `estela_t01_palma_bambuzal` | `tec_t01_palma_do_rio_parado` | local em conflito (registro §6, conflito 5) |
| `estela_t06_vento_suyin`, `estela_t07_cultivo_seita`, `pedra_t05_quatro_pegadas` | T06, T07, T05 | com o Pântano e a Costa |
| `estela_mae_portao_jianghu` | final do arco | Ato IV |

T03 e T08 não têm estela por desenho: o reconhecedor as arma pelo treino e pela experimentação.
Sequência (dado da técnica, dono Martial Arts & Ki Designer): `tech`, passos em ações abstratas (`lock`, `ki`, `cut`, `sneak`, `step`, `parry`, `reinforce`), janelas em segundos, condições (`mao_vazia`, `parado`, `vigor_min`).

Fluxo proposto:

```mermaid
flowchart LR
    L["Ler a estela (E)"] --> P["Livro: ficha tec_t0x em estado Pista<br/>fontes += estela_t0x"]
    P --> A["Reconhecedor arma a sequência de tec_t0x"]
    A --> U["Primeiro uso certo"]
    U --> F["Ficha vira Plena<br/>tecla aparece no Livro"]
```

- Uma ficha por técnica, mesmo com várias vias (estela, fragmento, mestre, treino). A ficha guarda as **fontes** já vistas.
- Sem nenhuma via lida, a sequência também é reconhecida quando a técnica prevê descoberta por experimentação (T05, T08). Isso é decisão do criador (seção 9, item 2).
- Estela lida: estado no save com `lida_curta` / `lida_longa`, para o texto "ler mais".

Campos novos em `BookEntry` (opcionais): `Id` (estável), `Sources` (lista de ids de pista).

Cuidados com o Livro atual:
- `ValeState.AddBook` deduplica por **Name** (`ValeState.cs:94`). Fichas novas passam a deduplicar por `Id` quando ele existir, e por `Name` só quando `Id` estiver vazio.
- A cópia do Livro ao carregar (`PlainsGame.cs:399`) cria `BookEntry` campo a campo e hoje descartaria `Id` e `Sources`. Essa cópia precisa levar os campos novos (lote 3A).
- `Id` só recebe ids do registro (`tec_t0x_…`). As técnicas antigas (`thrust`, `ki_wave` e as demais chaves em `Tech`) continuam em `Tech` e **não** viram `Id`. Uma ficha antiga sem técnica do registro fica com `Id` vazio. Misturar os dois espaços quebraria a busca por id.

### 3.7 Capítulos, fatos, contratos e reputação

- `assets/data/historia/capitulos.json`: `id`, `name`, `act`, `opens_when` (lista de fatos), `done_when` (fatos).
  Ids (registro §5): `cap_00_prologo_vale`, `cap_01_clareira`, `cap_02_cais_da_lanterna`, `cap_03a_serra`, `cap_03b_pantano`, `cap_03c_costa`, `cap_03d_subterraneo` (os quatro 03 são **paralelos**: o modelo guarda o estado de cada capítulo, não um "capítulo atual" único), `cap_04_portao_de_jianghu`. Arco: `arco_marcas_que_ninguem_apagou`.
- **Fatos**: lista de strings gravadas uma vez (`enc_e1_ajudou` … `enc_e6_deixou` do registro, `estela_t02_raiz:lida`, `bau_tumba_sarcofago:aberto`). Capítulos e contratos só leem fatos; nenhum sistema escreve o estado de outro.
- `assets/data/historia/contratos.json`: `id`, `board`, `chapter_min`, `rep_min` (`{faccao: valor}`), `goal` (`cacar`, `entregar`, `escoltar`, `achar`, com alvo e quantidade), `reward`, `expires_dawns` (0 = não expira), `repeatable`.
- Quadros (registro §5): `quadro_cais_avisos`, `quadro_cais_cruzadas`. Contratos provisórios, ainda sem texto nem recompensa: `ctr_cais_minerio_serra_coral_costa`, `ctr_cais_escolta_minerio_penhasco`, `ctr_cais_infiltracao_mare_oculta`. A Sprint 5 só tem conteúdo se o design escrever os contratos antes (risco R11).
- As encomendas F01–F08 do Mestre Brasa continuam na forja (`VillageOrders`), fora do quadro.
- Estado do contrato: `oferecido`, `aceito`, `pronto`, `entregue`, `falhou`; `accepted_on` (contagem de alvoradas, como `VillageDawns`) e progresso.
- Reputação: `{ "serra_cla_penhasco": 0, "costa_seita_da_mare_oculta": 0, "cais_da_lanterna": 0 }` (chaves = ids das zonas das facções; CTO, prov.), inteiros com limites no dado.
- A missão do curral não migra: o quadro lê `VillageHeard` e mostra `cais-marcas-curral` como concluída quando a etapa final existir.

## 4. Save: continua no formato 3, só campos aditivos

**Decisão técnica (recomendada): `Format` fica em 3**, como fizeram T13, T19 e T20. Motivo:
- Subir para 4 não protege nada: depois da segunda meditação o `.anterior` também está em formato 4.
- Numa build antiga, o jogador que vê a jornada recusada tende a usar "Começar outra jornada", que chama `SaveGame.Erase` (`SaveGame.cs:444-453`, via `src/Campaign/CampaignRoot.cs:111` e `PlainsGame.cs:290`, caso `"erase"`). `Erase` apaga o arquivo principal, o `.anterior` e os temporários: a jornada se perde inteira.
- Se um dia o formato precisar subir, a gravação deve deixar antes uma cópia `.formato3` (última gravação em formato 3), que `Erase` **não** apaga. Isso exige mudar `Erase` e é decisão do criador (seção 9, item 3).

Regras para todo campo novo:
- Aditivo e opcional; nada é movido, renomeado nem apagado.
- **Nunca renomear** propriedades de `SaveData`, `StoryState`, `PlaceState` ou `BookEntry`. Com `UnmappedMemberHandling.Skip` (`PlainsGenSettings.cs:220-222`), um nome trocado faz o valor antigo sumir em silêncio. Se o nome em C# precisar mudar, usar `[JsonPropertyName("nome_antigo")]`.
- Tipos de referência são anuláveis (null = save antigo). Tipos de valor usam o padrão do C# como "não havia": `Floor` é `int`, padrão 0 = superfície.

| Campo | Tipo | Ausente (save antigo) significa |
|---|---|---|
| `InsideVia` | `string?` | entrou pela boca antiga (comportamento atual) |
| `Floor` | `int` (não anulável) | padrão 0 = andar 0 |
| `PlaceGens` | `Dictionary<string,int>?` | cada lugar usa `layout_gen` 1 |
| `RegionGates` | `Dictionary<string,int[]>?` | portas de região ainda não colocadas; escolhidas no próximo carregamento longe do que foi explorado (padrão `VillageAt`) |
| `EntrancesOpen` | `List<string>?` | nenhuma entrada destravada |
| `Chests` | `List<string>?` | nenhum baú novo aberto |
| `Steles` | `Dictionary<string,int>?` | nenhuma estela lida (1 curta, 2 longa) |
| `Story` | `StoryState?` | capítulo derivado do `Phase` e do reino atual; sem fatos, contratos e reputação |

`StoryState`: `Chapters` (`id → aberto | concluido`), `Facts`, `Contracts` (`id → estado`), `Reputation`.

Migração ao carregar (`SaveGame.FromJson`, mesmo ponto onde o formato 1 e 2 já são tratados, `SaveGame.cs:348`):

1. `CurrentFormat` continua 3; a faixa aceita (1 a 3) não muda.
2. `BookEntry.Id` vazio fica vazio. Só recebe id quando a técnica antiga tiver par no registro, por tabela explícita no código (nunca copiando `Tech`; ver 3.6).
3. `Story` null: os capítulos vêm de `Phase` e `VillageFound`:
   - `vale` → `cap_00_prologo_vale` aberto;
   - `senior_won` (o Sênior venceu, antes do despertar; `SaveGame.cs:107`) → `cap_00_prologo_vale` aberto, como `vale`: ainda é prólogo;
   - `planicie` → prólogo concluído e `cap_01_clareira` aberto;
   - `VillageFound` → `cap_02_cais_da_lanterna` aberto.
   - Qualquer outro `Phase` → igual a `vale`, sem erro.
   É derivação na leitura, não escrita no arquivo antigo.
4. `PlaceState` dos lugares atuais não muda. Lugares novos nascem vazios.
5. Nada é apagado nem renomeado. O `.anterior` continua sendo a última cópia válida.

O que acontece com um save antigo: carrega no mesmo ponto, com o mesmo mundo, inventário e Livro; as portas novas aparecem longe do que ele já explorou.
Limite conhecido (voltar de versão): uma build anterior abre o save, ignora os campos novos e, se gravar, os perde. A jornada continua, mas o progresso da expansão (baús, estelas, capítulos, andar) some; ao voltar à build nova, esses campos chegam null e os baús abertos poderiam dar o loot de novo. Não é suportado, mas não apaga a jornada.

## 5. Divisão em lotes por arquivo (Sprints 3 a 5)

Regra: um dono por arquivo em cada sprint. Toda entrega passa pela revisão estática do dev - senior e por `dotnet build --no-incremental` com 0 erros, sem abrir o Godot nem rodar testes. Validação no jogo: checklist curto para o criador.

### Sprint 3 · Fundação (save, entradas, baús, estelas)

| Lote | Dono | Arquivos (exclusivos) |
|---|---|---|
| 3A Save aditivo e integração | CTO | `src/Save/SaveGame.cs`, `src/Save/SaveMigration.cs` (novo), `src/Vale/ValeState.cs` (só `BookEntry` e `AddBook`), e os pontos de integração da tabela abaixo |
| 3B Lugares, entradas, andares | CTO | `src/World/Underground.cs`, `src/World/Entrances.cs` (novo), `src/World/Floors.cs` (novo: bits por andar, ZIndex, slots, câmera), nomes de camadas em `project.godot` |
| 3C Dados | Game Designer SpiritOfMurin, com ids do Creative Director | `assets/data/lugares/lugares.json`, `assets/data/lugares/entradas.json`, `assets/data/tesouros/baus.json`, `assets/data/tesouros/estelas.json` (novos) |
| 3D Transição genérica | Lead Dev | `src/Plains/PlainsGame.Places.cs` (novo; chama `HideSurface` e `Underground`; `PlainsGame.Cave.cs` só recebe a troca de uma chamada, pelo mesmo dono) |
| 3E Baú e estela no mundo | Lead de Suporte | `src/World/Treasure/WorldChest.cs`, `src/World/Treasure/WorldStele.cs`, `src/Plains/PlainsGame.Treasure.cs` (novos) |
| 3F Arte de baú e estela | Tech Artist | `src/World/Treasure/TreasureArt.cs` (novo; desenho estático, redesenho só ao mudar estado) |
| 3G Reconhecedor de sequência | Game Developer | `src/Combat/TechniqueSequences.cs` (novo), `assets/data/tecnicas/sequencias.json` (novo, números do Martial Arts & Ki Designer) |
| 3H Livro com Pista e fontes | Tech Artist | `src/Game/BookPanel.cs` |

Ordem: 3A → 3B → (3C, 3D, 3E, 3F, 3G em paralelo) → 3H.

**Pontos de integração (dono único: CTO, lote 3A).** Esses arquivos são tocados por vários lotes; só o CTO os edita na Sprint 3:

| Arquivo e ponto | O que recebe |
|---|---|
| `src/Plains/PlainsGame.Journey.cs` (`Snapshot`, :59) | uma linha por lote: `SnapshotTreasure(d)`, `SnapshotPlaces(d)` … |
| `src/Plains/PlainsGame.cs` (carregamento, :396-447; cópia do Livro, :399; ZIndex das camadas de tela, :322-327) | uma linha `Restore…(d)` por lote; cópia do Livro com `Id` e `Sources`; ZIndex ≥ 1000 |
| `src/Plains/PlainsGame.Dungeon.cs` (`UsePlace`, :280) | um caso que repassa para `IPlaceUse` de baú e estela |
| `src/Player/Player.cs` | troca de andar (máscara por bits e ZIndex) chamando `Floors` |
| `src/Vale/ValeGame.cs` (`Snapshot`, :863) | os campos novos atravessam o Vale sem se perder |

Regra: cada lote expõe `Snapshot…`/`Restore…` (ou o método equivalente) no **seu** parcial ou classe nova e pede ao CTO a chamada de 1 linha. Nenhum lote edita esses arquivos diretamente.
Na Sprint 4, `src/Caves/CaveWorld.cs` fica com o dono do lote 4C (Lead de Suporte) e `src/Dungeons/DungeonWorld.cs` com o do lote 4D (Lead Dev); a integração continua com o CTO.

### Sprint 4 · Zonas verticais

| Lote | Dono | Arquivos |
|---|---|---|
| 4A Serra: planta e andares | Game Developer | `src/Highlands/HighlandLayout.cs`, `src/Highlands/HighlandWorld.cs` (novos) |
| 4B Serra: vento, vão, frio | Lead Dev | `src/Highlands/HighlandRules.cs`, `src/Plains/PlainsGame.Highlands.cs` (novos) |
| 4C Mina 3 níveis | Lead de Suporte | `src/Mines/MineLayout.cs`, `src/Mines/MineWorld.cs` (novos; base `CaveWorld`) |
| 4D Tumba | Lead Dev | `src/Tombs/TombLayout.cs`, `src/Tombs/TombWorld.cs` (novos; base `DungeonWorld`, armadilhas `TrapCycle`) |
| 4E Arte | Tech Artist | `src/Highlands/HighlandArt.cs`, `src/Mines/MineArt.cs`, `src/Tombs/TombArt.cs` (novos) |
| 4F Mapa (M) por andar e lugar | Tech Artist | `src/Game/MapView.cs`, `src/Plains/PlainsGame.Map.cs` |
| 4G Dados das plantas | Game Designer | `assets/data/serra/serra.json`, `assets/data/mina/mina.json`, `assets/data/tumba/tumba.json` (novos) |
| 4H Revisão de performance | CTO | só leitura e parecer: redesenho, alocação por quadro, áreas ativas |

### Sprint 5 · História e contratos

| Lote | Dono | Arquivos |
|---|---|---|
| 5A Modelo de história | CTO | `src/Story/StoryState.cs`, `src/Story/Chapters.cs`, `src/Story/Contracts.cs` (novos; regras puras, sem nós) |
| 5B Quadro no Cais | Lead Dev | `src/Plains/PlainsGame.Contracts.cs` (novo), ponto de montagem em `src/Plains/PlainsGame.Village.PublicSpace.cs` |
| 5C Painel do quadro e capítulo | Tech Artist | `src/Game/ContractBoardPanel.cs` (novo), `src/Game/GamePanels.cs` |
| 5D Fatos nos sistemas | Game Developer | `src/Plains/PlainsGame.Journey.cs` (gravar fatos de baú, estela, entrada) |
| 5E Dados | Game Designer, com textos do Lore Writer | `assets/data/historia/capitulos.json`, `assets/data/historia/contratos.json` (novos) |

## 6. Protocolo de validação sem executar

- Por lote: revisão estática do dev - senior (foco: save, ids, determinismo, alocação por quadro) e `dotnet build --no-incremental` com 0 erros.
- Save: o dev - senior confere à mão um JSON formato 3 real (cópia, nunca o arquivo do criador) contra o `FromJson` novo, campo a campo, por leitura.
- Checklist do criador (um por sprint), por exemplo para a Sprint 3: carregar a jornada atual → mesmo lugar, mesma bolsa, mesmo Livro; meditar e recarregar → continua igual; entrar e sair da Gruta do Eco → volta pela mesma boca; abrir um baú novo e recarregar → continua aberto e sem loot repetido; ler uma estela → ficha Pista no Livro; fazer a sequência → ficha Plena com a tecla.
- FPS e tempo de quadro: só o criador mede, à mão, antes e depois de cada sprint, no mesmo lugar (Cais ao meio-dia, Gruta do Eco, e na Sprint 4 o Cume da Serra).

## 7. Riscos

| # | Risco | Gravidade | Mitigação |
|---|---|---|---|
| R1 | Mudar o gerador da Planície quebra mundos salvos | alta | regiões novas são lugares; a Planície só ganha a porta, colocada longe do que foi explorado |
| R2 | Subir o formato do save: build antiga recusa, o `.anterior` também já está no formato novo, e "Começar outra jornada" chama `SaveGame.Erase`, que apaga tudo | alta | `Format` fica em 3, campos aditivos (seção 4); se o formato subir um dia, cópia `.formato3` que `Erase` não apaga |
| R3 | `SaveData` e `PlainsGame` já são grandes (500 e muitos parciais) | média | blocos novos (`StoryState`, registros) em classes próprias; parciais novos em vez de crescer os atuais |
| R4 | Interiores grandes custam quadro (redesenho contínuo, como `DungeonChest._Process` que redesenha todo quadro) | média | arte de baú e estela estática; áreas ativas por proximidade; revisão 4H |
| R5 | Sem testes automatizados nem execução, regressões de save só aparecem no jogo do criador | alta | migração aditiva, nada apagado; revisão campo a campo; checklist curto |
| R6 | Nomes divergentes no design: níveis da mina ("Galeria Superior / Galeria do Fundo / Poço Sem Fim" em biomas §10.3 x "Galerias Superiores / Veio Profundo / Coração da Montanha" em vilas §3.1) | baixa | ids neutros `mina_n1..n3` (registro); nome só no texto |
| R7 | Conflitos de comando T01×T07, T07/T08×carga de Ki, T06×passo lateral (técnicas §8) | média | reconhecedor só entra depois da decisão do Martial Arts & Ki Designer |
| R8 | A estela "liberar a sequência de botões" contradiz o roteiro (§5.1: pista nunca cita botões) | média | proposta 3.6: a estela arma a técnica; a tecla aparece no Livro depois do primeiro uso |
| R9 | Pântano e Costa não existem e a Tumba depende das entradas do Pântano | média | na Sprint 4 a Tumba ganha entrada provisória pela mina n2 ou pela Planície (decisão 6) |
| R10 | Precisão de `float` em coordenadas muito altas | baixa | todos os slots abaixo de 1.000.000 px |
| R11 | Contratos ainda não escritos (registro §5): a Sprint 5 pode ficar só com o sistema, sem conteúdo | média | Game Designer e Lore Writer escrevem 3 contratos durante a Sprint 4 |
| R12 | O registro de ids (`docs/design/murim/00-registro-de-ids.md`) e a pasta `docs/design/` ainda estão fora do Git | média | versionar o registro antes do lote 3C; ids só valem para o save depois da aprovação do criador |
| R13 | Cais ampliado (vilas §5, cidade de ~1.500 pessoas) x vila de pescadores existente | baixa | o quadro monta no espaço público atual (`PlainsGame.Village.PublicSpace.cs`), sem pressupor a versão ampliada |
| R14 | `KiMigration.Migrate` troca "Qi"/"qi"/"QI" por "Ki" no **texto inteiro** do save: um id com "qi" (ex.: `pequi`, `aqui`) seria reescrito e deixaria de bater com o dado | média | proibir "qi" em ids (regra no registro, conferida no lote 3C); ou restringir a migração aos campos antigos conhecidos (decisão do lote 3A) |
| R15 | `InteriorAt` (`CaveSettings.cs:210`) define onde as cavernas e masmorras atuais são montadas | alta | slots 0 e 1 ficam exatamente 300000 e +40000; slots novos só se somam |
| R16 | `AddBook` deduplica por `Name` (`ValeState.cs:94`) e a cópia do Livro (`PlainsGame.cs:399`) descarta campos novos | alta | deduplicar por `Id` quando houver; cópia leva `Id` e `Sources`; `Id` nunca recebe `thrust`/`ki_wave` (3.6) |
| R17 | Ids abreviados no registro (`c5_pico_do_mestre`, `s2_corredor_reflexos`, `s4_sala_guardiao`) são atalho de escrita de `serra_cla_c5_…` e `tumba_s2_…` | baixa | dados e código usam sempre o id completo; o lote 3C confere que todo id começa pelo prefixo da zona |
| R18 | Andares com colisão e ZIndex compartilhados (vão do andar 1 barra o andar 0; texto de combate atrás do andar 1) | alta | bits por andar e ZIndex da seção 3.4 |

## 8. Fora deste documento

Plantas detalhadas, números de dano, loot exato, textos e nomes finais (donos: designers do Pacote Criativo 01). Pântano, Costa, Cidade Submersa e Portão dos Três Ecos ficam para depois da Sprint 5.

## 9. Decisões do criador

1. **Serra como lugar separado** (porta ao fim da Trilha do Penhasco, recomendado: não toca o mundo salvo) ou contínua com a Planície (exige mexer no gerador e no save do mundo).
2. **Estela**: arma a técnica e a tecla aparece no primeiro uso certo (recomendado, segue o roteiro) ou mostra a sequência de botões já na leitura.
3. **Formato do save**: manter `Format = 3` com campos novos aditivos (recomendado; uma build antiga ainda abre a jornada, só perde o progresso da expansão se gravar) ou subir para 4, o que exige gravar antes uma cópia `.formato3` e mudar `SaveGame.Erase` para não apagá-la.
4. **Registro de ids**: aprovar `docs/design/murim/00-registro-de-ids.md` (técnicas `tec_t01_…`, capítulos `cap_00_…`, baús `bau_…`); depois de ir para o save, nenhum id muda.
5. **Baús**: uma vez por jornada com loot fixo (recomendado) ou com sorteio pela semente.
6. **Tumba antes do Pântano**: entrada provisória pela mina ou esperar o Pântano.
7. **Marco de descanso por região** (desmaio acorda perto) ou manter a esteira da clareira.
8. **Contratos**: podem expirar por alvoradas e falhar, ou nunca expiram.
9. **Reputação**: quais facções entram na Sprint 5 e a escala (proposta: −100 a +100, começa em 0).
10. **PER e VON**: entram como atributos ou continuam substituídos por Rastreamento e CON+KI (afeta `bau_pantano_lago_cavidade` e as provas da tumba).
11. **Entradas da mina**: Fenda, Poço da Forja e Poço dos Sinos levam aos níveis 1, 2 e 3 (documento de mundo) ou todas ao nível 1 (documento de vilas).
12. **Mapa das Veias**: fica no relicário do Clã ou no cache do nível 1 da mina.
13. **Cidade Submersa**: fica fora das Sprints 3–5 (recomendado) ou entra.
