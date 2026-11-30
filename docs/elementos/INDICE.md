# Índice dos elementos — onde está cada um hoje

*Atualizado em 2026-11-28 (T07: javali, coelho, pegadas e efeitos do combate no padrão; antes: pedido 14). Padrão: [PADRAO.md](PADRAO.md).*

**Como ler o estado:**
- **no padrão:** desenho, dados, comportamento e prévia nos lugares do padrão.
- **parcial:** os dados estão em arquivo, mas o desenho está dentro de uma classe maior.
- **antigo:** funciona, mas ainda não foi reorganizado. A tarefa da coluna final organiza.

## Mundo (Planície e Vale)

| Elemento (id) | Desenho | Dados | Comportamento | Onde nasce | Estado | Tarefa |
|---|---|---|---|---|---|---|
| Pinheiro (`pinheiro`) | `src/Elements/Flora/PinheiroArt.cs` | `assets/data/elements/arvores/pinheiro.json` | `src/Elements/WorldElement.cs` | Planície: `habitats` + feature `pine`; Vale: `src/Vale/ValeMap.cs` (decor) | no padrão | — |
| Pedra decorativa (`pedra`) | `src/Elements/Rocks/RochaArt.cs` | `assets/data/elements/rochas/pedra.json` | `WorldElement` | `habitats` + feature `boulder` | no padrão | — |
| Rocha com veio (`rocha_quartzo`) | `RochaArt.cs` (veio, rachaduras, cascalho) | `rochas/rocha_quartzo.json` | `WorldElement` + `ResourceRules` | `habitats` + feature `boulder` | no padrão | — |
| Rocha enferrujada (`rocha_ferro`) — criada com `/create rocha` | `RochaArt.cs` (manchas `look.rust`) | `rochas/rocha_ferro.json` | `WorldElement` + `ResourceRules` | `habitats` (lamaçal, relva, margem) | no padrão | — |
| Salgueiro de margem (`salgueiro`) — criado com `/create arvore` | `src/Elements/Flora/SalgueiroArt.cs` | `arvores/salgueiro.json` | `WorldElement` | `habitats` (margem) + feature `pine` | no padrão | — |
| Árvores do pacote Arvores-Murim (5 salgueiros, 5 pinheiros: `salgueiro_nascente` … `pinheiro_dois_cumes`) | `src/Elements/Flora/ArvoreDoBosqueArt.cs` + `BosqueModelos.cs` (desenhos), `SalgueiroBosqueArt.cs`, `PinheiroBosqueArt.cs` | `assets/data/elements/arvores/<id>.json` (`look.variante` 1–5; salgueiros na margem, pinheiros no capim, dividindo com os atuais) | `WorldElement` | **no mundo** desde a T08a (aprovadas pelo criador) | — |
| Árvores do pacote Dez-Árvores (5 salgueiros, 5 pinheiros: `salgueiro_veu_de_jade`, `pinheiro_agulha_de_aco` …) | `src/Elements/Flora/ArvoreDoBosqueDezArt.cs` (base do pacote, renomeada) + uma classe por árvore (`SalgueiroVeuDeJadeArt.cs` …) | `assets/data/elements/arvores/<id>.json` (`"so_teste": true`) | `WorldElement` | **só no mapa de testes** | — |
| Rochas do Atlas (10: `rocha_geodo_da_lua`, `rocha_colmeia_de_basalto` …) | `src/Elements/Rocks/Rocha*Art.cs` (pacote Atlas-Rochas-e-Fauna do criador; movidas de `src/Elements/Atlas/` em 2026-11-30) | `assets/data/elements/rochas/rocha_*.json` (`"so_teste": true`) | `WorldElement` | **só no mapa de testes** | — |
| Touceira de bambu (`bambu_verde`) | `src/Elements/Flora/BambuArt.cs` | `bambus/bambu_verde.json` | `WorldElement` | feature `bamboo` (`plains_worldgen.json`) + `habitats` | no padrão | — |
| Arbusto (`arbusto`) | `src/Elements/Flora/ArbustoArt.cs` | `arbustos/arbusto.json` | `WorldElement` (contato) | feature `bush` | no padrão | — |
| Capim alto | `src/Plains/Ambient.cs` (`GrassSway`) | `plains_ambient.json` (`tall_grass`) | o mesmo | por tile de relva | parcial | T17 |
| Terreno da Planície (relva, margem, água, vau, lamaçal) | `src/Plains/ChunkGround.cs` | `plains_worldgen.json` | `PlainsGenerator.cs` | semente | antigo | T17 |
| Terreno do Vale (tiles, ponte, rio, túmulo) | `src/Vale/ValeTerrain.cs` | `src/Vale/ValeMap.cs` (mapa à mão) | `ValeTerrain.Build` | à mão | antigo | T17 |
| Céu, vento, folhas, pássaros, ondinhas | `src/Plains/Ambient.cs` (`DayNight`, `Wind`, `LeafFx`, `Birds`, `Ripples`) | `plains_ambient.json` | o mesmo | — | parcial | T08 / T09 |

## Objetos com interação

| Elemento | Desenho | Dados | Comportamento | Onde nasce | Estado | Tarefa |
|---|---|---|---|---|---|---|
| Sílex, galho, erva, raiz, bolsinha de moedas | `src/Plains/Pickup.cs` | `plains_items.json` | `PlainsGame.TakePickup` | features `flint`, `branch`, `herb`, `root`, `coinpouch` | antigo | T17 |
| Fogueira, esteira de meditação | `src/Plains/Landmarks.cs` (`Campfire`, `MeditationMat`) | `plains_worldgen.json`, `plains_ambient.json` | `PlainsGame.TryInteract` | clareira (forçados) | antigo | T17 |
| Pegada (gerada na trilha ou fresca) | `src/Elements/Fauna/PegadaArt.cs` | `assets/data/plains/plains_fauna.json` (`track_seconds` = quanto dura a fresca, `track_spacing_*`, `track_max`, `track_sector_degrees`) | `TrackPrint` (`Landmarks.cs`), `src/Creatures/FreshTracks.cs` (pegadas pelo caminho real), `TrackingRules` (`FaunaSettings.cs`), `PlainsGame.Examine` | trilhas da clareira (gerador) + atrás de coelhos e javalis em movimento | no padrão | — |
| Carcaça | `src/Creatures/Carcass.cs` | `plains_progression.json` (`hides`, `spiritual`) | `PlainsGame.TakePart` | onde o animal morre | antigo | T17 |
| Baú, vaso, erva, corpo, objeto caído do Vale | `src/Vale/ValeProps.cs` (`ValeChest`, `ValePot`, `ValeHerb`, `ValeCorpse`, `ValeDrop`) | `src/Vale/ValeState.cs` | `ValeGame` | `ValeMap.cs` | antigo | T17 |

## Criaturas e lutadores

| Elemento | Desenho | Dados | Comportamento | Onde nasce | Estado | Tarefa |
|---|---|---|---|---|---|---|
| Coelho de Campo (`rabbit`) | `src/Elements/Fauna/CoelhoArt.cs` (orelhas em `Ears`, agachado e corrida em `Draw`, mergulho em `Dive`) | `assets/data/plains/RabbitTuning.tres`, `plains_progression.json` (`creatures.rabbit`), `plains_fauna.json` (`rabbit_dive_seconds`) | `src/Creatures/RabbitBrain.cs` + `Rabbit.cs` | feature `burrow` | no padrão | — |
| Faisão (`pheasant`) e Faisão Cauda-de-Fogo (T08a) | `src/Elements/Fauna/FaisaoArt.cs` (penacho e cabeça em `Cabeca`, asas em `Asas`, sombra em `Sombra`, cores no topo) | `assets/data/plains/plains_faisao.json`, `creatures.pheasant`, `pheasant_flock_chance` (worldgen) | `src/Creatures/PheasantFlockBrain.cs` + `Pheasant.cs` (bando e ave) | feature `pheasantflock` (Campos das Tocas) | no padrão | — |
| Víbora da Grama (`viper`) e Víbora Jade (T08b) | `src/Elements/Fauna/ViboraArt.cs` (a curva em `Espinha`, cabeça e língua em `Cabeca`, o capim em `Capim`, a pedra quente em `PedraQuente`, cores no topo); a linha do bote na assistência em `Viper.DrawAssist` | `assets/data/plains/plains_vibora.json` (curva, aviso, bote, recuperação, veneno), `creatures.viper`, `hides.viper`, `viper_stone_chance` (worldgen) | `src/Creatures/ViperBrain.cs` + `Viper.cs` (`ViperNest`: a pedra); o veneno em `src/Combat/Poison.cs` e `PlainsGame.Riacho.cs` | feature `viperstone` (Pedras do Riacho) | no padrão | — |
| Tartaruga de Riacho (`turtle`) e Musgo-Antigo (T08b) | `src/Elements/Fauna/TartarugaArt.cs` (o casco em `Casco`, cabeça em `Cabeca`, patas em `Pernas`, musgo e erva em `Musgo`, cores no topo) | `assets/data/plains/plains_tartaruga.json` (casco, recolhida, espiando, redução frontal, erva), `creatures.turtle`, `turtle_chance` (worldgen) | `src/Creatures/TurtleBrain.cs` + `Turtle.cs`; a colheita calma em `PlainsGame.Riacho.cs` | feature `turtle` (margem) | no padrão | — |
| Gafanhoto-Lâmina (`grasshopper`, T08c) | `src/Elements/Fauna/GafanhotoArt.cs` (patas de trás e lâminas em `Pernas` e `Lamina`, a sombra do salto em `Sombra`, as asas em `Asas`, o tufo em `Touceira`, cores no topo); a linha do salto na assistência em `Grasshopper.DrawAssist` | `assets/data/plains/plains_gafanhoto.json` (forma `shape`, aviso, salto, território, horas quentes, raro), `creatures.grasshopper`, `grasshopper_chance` (worldgen) | `src/Creatures/GrasshopperBrain.cs` + `Grasshopper.cs` (`GrasshopperTuft`: o tufo e o inseto) | feature `grasshopper` (capim dos arbustos) + um garantido além dos Campos das Tocas | no padrão | — |
| Louva-a-Deus Jade (`mantis`, T08c, o raro do gafanhoto) | `src/Elements/Fauna/LouvaDeusArt.cs` (as lâminas de cada fase em `Bracos`, o pescoço em `Pescoco`, as asas da guarda em `Asas`, cores no topo) | `plains_gafanhoto.json` → `mantis` (alcance e tempo de cada golpe, pausa, abertura, passo do 2º golpe, aparo) e `mantis_shape`; `creatures.mantis` | `src/Creatures/MantisBrain.cs` + `Mantis` (em `Grasshopper.cs`); o Aparo em `Player.TryParry` | 5% dos tufos (por indivíduo) | no padrão | — |
| Raposa Ruiva (`fox`, T08d) e Raposa Prateada (rara) | `src/Elements/Fauna/RaposaArt.cs` (focinho em `Cabeca`, orelhas em `Orelhas`, cauda em `Cauda`, pernas em `Pernas`, postura de cada fase em `Postura`, pelagem/ponta da cauda/patas nas cores do topo e na `Paleta` Prateada); a pata na pegada em `PegadaArt.cs` | `assets/data/plains/plains_raposa.json` (forma, horários, território, percepção, velocidades, desistência, raro), `creatures.fox`, `hides.fox`/`fox_silver`, `fox_*` (worldgen), `track_spacing_fox` (fauna) | `src/Creatures/FoxBrain.cs` + `Fox.cs`; o coelho a ouve em `Rabbit.cs`; o tremor dos arbustos em `WorldElement.Rustle` | feature `fox` (borda dos arbustos) + uma garantida nos Campos das Tocas | no padrão | — | | `src/Elements/Fauna/` (`CoelhoMeiaLuaArt` … herdam `Rabbit`/`Boar`; `LoboDoAtlas` + 5 lobos; movidos de `src/Elements/Atlas/` em 2026-11-30; a malha de pixels em `src/Elements/PixelForma.cs` e `ModeloAnimal.cs`; o visualizador em `src/Dev/AmostrasDoVale.cs`); integração em `CoelhoArt.cs`/`JavaliArt.cs` (`IModeloDaFauna`) | — | os de `Rabbit`/`Boar`; os lobos ainda sem IA (T08f) | **só no mapa de testes** (`scenes/atlas/Amostras.tscn` compara todos) | — |
| Cervos da Planície (`deer`, T08e): fêmea, filhote, macho e o Cervo de Cristal (raro) | `src/Elements/Fauna/CervoArt.cs` (corpo da fêmea em `Corpo`, pernas em `Pernas`, cabeça/orelhas/pescoço em `Cabeca`, manchas do filhote em `Manchas`/`Mancha`, pescoço com juba e tamanho do macho em `Juba`/`MachoEscala`, galhada em `Galhada`, chifres e Ki do Cristal em `Cristal`/`CristalBorda`/`Ki`/`KiNucleo`/`FiosDeKi`); o casco fendido em `PegadaArt.cs` | `assets/data/plains/plains_cervo.json` (manada, percepção, alerta, fuga, defesa, raro, forma), `creatures.deer`, `hides.deer`/`deer_fawn`/`deer_stag`/`deer_crystal` | `src/Creatures/DeerHerdBrain.cs` (manada) + `Deer.cs` (`DeerHerd` e `Deer`) | feature `deerherd` na pastagem do Bosque do Orvalho | no padrão | — |
| Bosque do Orvalho (T08e): chão, flores de orvalho, árvores do bosque | `src/Elements/Flora/OrvalhoArt.cs` (`Chao`, `Flores`, cores no topo); a árvore antiga e as árvores são elementos normais | `plains_worldgen.json` → `grove`; `habitats.orvalho` em `assets/data/elements/arvores/*.json` e no `arbusto.json` | `src/Plains/PlainsGenerator.Grove.cs` (lugar, regras), `DewFlowers.cs` | um por mundo, gravado na jornada | no padrão | — |
| Lobos da Planície (`wolf`, `wolf_alpha`, T08f): negro, cinzento, Lobo Alfa e Alfa Carmesim (raro) | `src/Elements/Fauna/LoboArt.cs` (corpo em `Corpo`, cabeça e focinho em `Cabeca`, orelhas em `Orelhas`, cauda em `Cauda`, pernas em `Pernas`, ombros do Alfa em `Ombros`; pelagens `Negro`, `Cinza`, `Alfa`, `Carmesim`; listras `Listras`/`ListraCor`/`ListraLuz`, olhos `OlhoCarmesim`); o ! vermelho em `AmeacaArt.cs`; a pata em `PegadaArt.cs` | `assets/data/plains/plains_lobo.json` (alcateia, percepção, cerco, bote, recuo, noite, caça aos cervos, raro, forma), `creatures.wolf`/`wolf_alpha`, `hides.wolf`/`wolf_alpha`/`wolf_crimson`, `bones` | `src/Creatures/WolfPackBrain.cs` (alcateia) + `Wolf.cs` (`WolfPack` e `Wolf`) | feature `wolfpack` na toca da Encosta Cinzenta | no padrão | — |
| Encosta Cinzenta (T08f): chão de pedra, ossadas, marcas de garra | `src/Elements/Rocks/EncostaArt.cs` (`Chao`, `Ossada`, `Garras`); pedras e pinheiros são elementos normais | `plains_worldgen.json` → `wolf_den`; `habitats.encosta` em `assets/data/elements` | `src/Plains/PlainsGenerator.WolfDen.cs`, `DenSigns.cs` | uma por mundo, gravada na jornada | no padrão | — |
| Falcão-de-Vento (`hawk`, T08g) e Falcão Asas-de-Nuvem (raro) | `src/Elements/Fauna/FalcaoArt.cs` (voo visto de cima em `Voo`, mergulho em `Mergulho`, no chão em `Pousado`, a sombra em `Sombra`, o rastro de vento em `Rastro`; cores `Vento` e `Nuvem`); as marcas do rasante em `PegadaArt.cs` (ramo `HawkMark`) | `assets/data/plains/plains_falcao.json` (voo, alvos, aviso, rasante, janela, materiais, raro, forma), `creatures.hawk`, `hawk_*` (worldgen) | `src/Creatures/HawkBrain.cs` + `Hawk.cs` | feature `hawk` (garantido sobre os Campos das Tocas + sorteados em relva aberta, somados ao ladrilho) | no padrão | — |
| Coelho Lunar e Javali Casca-de-Ferro (raros de `rabbit` e `boar`, T08i) | `src/Elements/Fauna/CoelhoArt.cs` (`Lunar*`, `Brilho`) e `JavaliArt.cs` (`Ferro*`, `Placas`, `FerroPlacas`) | `assets/data/plains/plains_coelho.json`, `plains_javali.json`, `hides.rabbit_lunar`/`boar_iron`; o pulso do Rastreamento grau 3 em `plains_fauna.json` → `qi_sense` | `src/Creatures/RareVariants.cs`, `Rabbit.cs`, `Boar.cs` (frente blindada em `Hit`); pulso e descoberta em `src/Plains/PlainsGame.Rare.cs` | as mesmas tocas e javalis sorteados (fora os da clareira) | no padrão | — |
| Javali da Mata (`boar`) | `src/Elements/Fauna/JavaliArt.cs` (poeira em `Dust`, faixa da investida em `Strip`, resvalo em `Glance`, corpo e recuo em `Body`); áreas da assistência em `Boar.DrawAssist` | `BoarTuning.tres`, `creatures.boar`, `plains_fauna.json` (recuo, empurrão do aparo, fator da Lâmina) | `src/Creatures/BoarBrain.cs` + `Boar.cs` | feature `boar` | no padrão | — |
| Efeitos do combate com a fauna | `src/Combat/KiFizzle.cs` (onde o Disparo de Ki se desfaz), `src/Game/NearBar.cs` (barra junto ao animal), `src/Game/TrackHint.cs` (cone da direção ao examinar) | `plains_fauna.json` (`near_bar_seconds`, `combat_radius`, `track_hint_seconds`) | `PlainsGame` (`UpdateNearBar`, `UpdateWaves`, `Examine`) | — | no padrão | — |
| Discípulo da Guarda Fechada | `src/Combat/FighterArt.cs` | `assets/data/vale_combat.json` | `src/Vale/ValeFighter.cs` (`Kind.Disciple`) | `ValeMap.cs` | parcial | T08 |
| Espadachim Sênior (chefe) | `FighterArt.cs` + `src/Vale/SeniorFinale.cs` (cena final) | `vale_combat.json` | `ValeFighter` (`Kind.Senior`) | `ValeMap.cs` | parcial | T08 |
| Estátua da mestra | `FighterArt.cs` | `vale_combat.json` | `ValeFighter` (`Kind.Statue`) | `ValeMap.cs` | parcial | — |
| NPCs | — | — | — | — | não existe | T14 / T15 |

## Personagem, armas, ferramentas e roupas

| Elemento | Desenho | Dados | Comportamento | Estado | Tarefa |
|---|---|---|---|---|---|
| Protagonista (referência visual aprovada pelo criador) | em camadas (T18): corpo, pernas e mãos em `src/Player/Player.cs` (`Pose`, `DrawFighter`); cabeça e cabelo em `src/Elements/Corpo/CabecaArt.cs`; a pose compartilhada em `src/Elements/Corpo/FighterPose.cs` | `assets/data/PlayerTuning.tres` | `Player.cs` | no padrão (T18; idêntico ao aprovado, 0 px nas 8 direções) | — |
| Espada (`espada`) | `src/Elements/Armas/EspadaArt.cs` | `assets/data/equipamento/armas/espada.json` | `Player.cs` (`Blade`) | no padrão (T18) | — |
| Pata Serrilhada (`pata_serrilhada`, T08c) | `src/Elements/Armas/PataSerrilhadaArt.cs` (na mão), `ItemIcons.cs` (na bolsa) | `assets/data/equipamento/armas/pata_serrilhada.json` (curta: alcance 25 px; a faca tem 22) | `Player.cs` (`Blade`), `PlainsGame.Equip` | no padrão | — |
| Faca de Pedra (`faca_pedra`) | `src/Elements/Armas/FacaPedraArt.cs`, ícone em `ItemIcons.cs` | `assets/data/equipamento/armas/faca_pedra.json` (`weapon` + `tool`); receita em `plains_items.json` | `Player.cs`, `PlainsGame.Equip` | no padrão (T18) | — |
| Sabre de Ferro Gasto (`sabre_ferro`) | `src/Elements/Armas/SabreFerroArt.cs`, ícone em `ItemIcons.cs` | `assets/data/equipamento/armas/sabre_ferro.json`; técnicas em `_tecnicas_armas.json` | `Player.cs` (`Blade`, Meia-Lua), `PlainsGame.Equipment.cs` | no padrão (T18) | — |
| Túnica Verde (`tunica_verde`, a do criador) e Túnica de Viajante (`tunica_viajante`) | `src/Elements/Roupas/TunicaVerdeArt.cs`, `TunicaViajanteArt.cs` (base `RoupaArt.cs`), ícones em `ItemIcons.cs` | `assets/data/equipamento/roupas/<id>.json` (`wear`: defesa, peso) | `PlainsGame.Equipment.cs`, `EquipRules` | no padrão (T18) | — |
| Chapéu de Bambu Trançado (`chapeu_bambu`) | `src/Elements/Capacetes/ChapeuBambuArt.cs` (base `CapaceteArt.cs`), ícone em `ItemIcons.cs` | `assets/data/equipamento/capacetes/chapeu_bambu.json`; receita em `plains_items.json` | `PlainsGame.Equipment.cs` | no padrão (T18) | — |
| Trouxa de viajante (`trouxa_viajante`, achado da Planície) | `src/Plains/Pickup.cs` (`FeatureKind.Bundle`), ícone em `ItemIcons.cs` | conteúdo em `assets/data/equipamento/_regras.json` (`trouxa`) | `PlainsGenerator` (sob o pinheiro da margem), `PlainsGame.OpenBundle` | no padrão (T18) | — |

## Itens, técnicas e progressão

| Elemento | Onde |
|---|---|
| Itens e receitas da Planície | dados em `assets/data/plains/plains_items.json`, catálogo em `src/Items/ItemCatalog.cs`, ícones em `src/Game/ItemIcons.cs` |
| Itens do prólogo | `src/Vale/ValeState.cs` (`ValeItems`), ícones em `ItemIcons.cs` |
| Técnicas (`thrust`, `ki_wave`, `side_step`, `dash`, `lamina`, `ki_charge`, `ki_reinforce`) | números em `assets/data/combat_techniques.json`, regras em `src/Combat/TechniqueData.cs`, execução em `src/Player/Player.cs` e `src/Combat/KiWave.cs`, página em `src/Game/BookPanel.cs` |
| Atributos (FOR, VIT, INT, CON, AGI, SOR, KI), XP, proficiências | `assets/data/plains/plains_progression.json`, `src/Progression/` |
| Dano, defesa, crítico | `src/Combat/DamageRules.cs` |

## Interface

Ver [PADRAO.md §5](PADRAO.md#5-interface-organizada-por-responsabilidade).
