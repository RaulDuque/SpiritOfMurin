# T09 — da margem do riacho à primeira trovoada (2026-11-30)

**Implementado e compilado. Testes aguardam solicitação do criador.**
- `dotnet build`: 0 erros.
- Nenhum teste, Painel, protocolo, captura ou vídeo foi rodado, por regra.
- Os pontos para conferir depois estão em [testes-pendentes](../tasks/testes-pendentes.md).

Design: [`design/gdd/clima-e-agua.md`](../../design/gdd/clima-e-agua.md). Tarefa: [T09](../tasks/T09-clima-e-agua.md).

## O que mudou, em três entregas

### A — água, folhagem e profundidade
- **Uma consulta de profundidade** para tudo: `WaterDepth` (terra, margem, raso, fundo) em `PlainsGenerator.DepthAt`,
  `DepthAtPixel`, `DepthOf` e, no jogo, `PlainsGame.DepthUnder`.
  - Movimento, ondinhas, peixes, chuva e (na T08h) patos leem a mesma resposta.
- **Lentidão do vau conferida:** era aplicada uma vez só, num lugar (`Player.TerrainSpeed`). Continua assim, agora pela
  profundidade, então a beira do lago recebe a mesma regra do vau sem somar duas vezes.
  - Nadar, andar sobre a água com Ki, esquivar e a ponte do Vale ficaram como estavam.
  - Os bichos terrestres continuam barrados na água funda (inclusive a dos lagos).
- **Ondinhas e respingos de quem anda no raso:** você e os bichos perto da tela.
  - Um cervo cruzando o vau deixa uma fila de anéis. Parado, nada novo nasce e os anéis somem.
  - O falcão deixa só a sombra; respinga apenas se descer na água.
  - Há teto de anéis e de gotas para a passagem de uma manada.
- **Superfície em coordenadas do mundo:**
  - o riacho tem linhas de correnteza que descem pela linha dele e brilhos que acendem e apagam, contínuos entre blocos;
  - o lago tem só um balanço lento que acompanha o vento.
- **Vegetação que responde:** capim alto, juncos, arbustos e flores do bosque.
  - Deitam na direção do contato (corpo, disparo de Ki, lâmina) e voltam ao repouso.
  - O vento mexe a área toda; o coelho abre só o caminho dele.
  - O golpe de espada ou faca corta o capim no **alcance e no arco reais** da lâmina e joga folhas na direção do corte. O
    capim cresce de novo.
  - A colheita de ervas e o corte de árvores e bambus não mudaram.
- **Bordas diagonais:** o sistema de bordas (`ChunkGround.Fringe`) ganhou cantos.
  - Margens em diagonal e encontros lama/areia/relva viram uma linha inclinada pontilhada, não uma escada de quadrados.
  - A linha clara da beira da água agora vale para os quatro lados.
- **Camadas conferidas:**
  - **Ajustado:** as poças da chuva ficam no chão, sob os pés e os objetos (camada −7). A chuva cai por cima de tudo, sob o
    HUD.
  - **Ajustado:** o clarão fica sob as barras do HUD.
  - **Já estava certo:**
    - os peixes ficam sob a superfície (−9), a superfície sob as ondinhas (−8 e −4);
    - os pés, troncos, bases de rocha e a sombra das aves seguem o Y-Sort de antes;
    - a ponte do Vale não foi tocada.

### B — lagos e peixes
- **Lagos pela semente:** contorno orgânico, margem, faixa rasa (mais larga nas enseadas) e centro fundo.
  - O mesmo ladrilho é a mesma margem vindo de qualquer lado.
  - Cerca de 1 lago por 6×6 blocos e nenhum a menos de 3 blocos da clareira (os dois valores em dados).
- **Respeitam:** o riacho, o Bosque do Orvalho, a Encosta Cinzenta, os lugares fixos, o quadrado do Mapa de testes e
  **o que uma jornada antiga já conhece**.
  - Na primeira carga com lagos, uma jornada antiga grava os blocos que explorou e os que tocou (coletas, minérios,
    cortes, marcas).
  - Nenhum lago aparece neles, então as jazidas da superfície e as já mineradas ficam como estavam.
- **Identidade da margem:** moitas de juncos (na areia e no raso em frente), enseadas rasas e uma clareira com vista
  para o fundo, sem objetos.
- **Mapa (M) e minimapa:** o lago tem azul próprio, só nos blocos explorados, e o nome "lago" quando você já viu o meio
  dele.
- **Peixes:** dorsos escuros sob a superfície. Fogem e afundam quando você entra na água do lago e voltam alguns segundos
  depois que você sai. Pescar fica para depois.
- **API para os patos (T08h):** ver "Prompt pronto da T08h" no [arquivo da T08](../tasks/T08-fauna-expandida-chefes.md).

### C — clima
- **Cinco climas:** calma, vento forte, chuva leve, chuva forte e tempestade com relâmpagos.
  - Mudam aos poucos (25 s de transição) e duram trechos sorteados pela semente.
  - Os pesos estão em dados: 70% calma ou vento, 25% chuva, 5% tempestade.
- **Função da semente + tempo da jornada:** o tempo vai no save. Meditar, fechar e continuar voltam no mesmo clima, com o
  tempo restante; as poças também. Uma jornada nova começa sempre calma (3 min).
- **Dia de 8 minutos:** o clima escurece a tinta da hora. À noite aplica só 35% disso, para a faixa da investida, o "!", o
  corpo do bicho, a barra de vida e o pulso do Mestre continuarem legíveis.
- **Sinais:**
  - a chuva leve pontilha o lago e o riacho;
  - a chuva forte faz poças (sobretudo no lamaçal) e mais respingos;
  - o clarão vem na hora e o trovão depois de `distância ÷ velocidade do som` (trovão seco perto, ronco longe);
  - o vento sobe no som de fundo com o vento e a chuva, e os pássaros calam;
  - uma frase curta avisa cada mudança.
- **Bichos:**
  - na chuva forte, o coelho ouve a uma distância menor e fica mais na toca;
  - os pássaros do céu somem antes da tempestade;
  - o javali continua territorial;
  - no lamaçal, pegadas novas ficam fundas e as antigas somem mais rápido.
- **Primeira versão (decisão segura, como pedido):** o relâmpago é só luz e som. A fogueira continua acesa.

## Quero mudar isto → abro este arquivo → altero este campo

| Quero mudar | Arquivo | Campo |
|---|---|---|
| Lentidão no raso (vau e beira do lago) | `assets/data/plains/plains_ambient.json` | `shallow_speed` |
| Velocidade nadando, Ki por segundo sobre a água | `plains_ambient.json` | `deep_water.swim_speed`, `deep_water.walk_ki_per_second` |
| Intervalo das ondinhas e respingos | `plains_ambient.json` | `water_fx.splash_interval`, `water_fx.drops_per_step` |
| Cor das ondinhas e dos respingos | `plains_ambient.json` | `water_fx.ripple_color`, `water_fx.drop_color` |
| Máximo de ondinhas (manada no vau) | `plains_ambient.json` | `water_fx.max_ripples`, `water_fx.max_drops`, `water_fx.near_px` |
| Força e velocidade da correnteza do riacho | `plains_ambient.json` | `water_fx.creek_current`, `water_fx.creek_speed`, `water_fx.creek_glint` |
| Calma da superfície do lago | `plains_ambient.json` | `water_fx.lake_swell`, `water_fx.lake_speed` |
| Quanto o capim/junco deita e quanto demora a voltar | `plains_ambient.json` | `vegetation.tilt_px`, `vegetation.return_seconds` |
| Largura que você, o coelho e os bichos abrem | `plains_ambient.json` | `vegetation.player_radius`, `rabbit_radius`, `animal_radius` |
| Empurrão do disparo de Ki na vegetação | `plains_ambient.json` | `vegetation.ki_radius`, `vegetation.ki_strength` |
| Capim cortado: tempo para crescer, folhas por golpe | `plains_ambient.json` | `vegetation.cut_regrow_seconds`, `cut_leaves`, `cut_leaves_max` |
| Juncos por ladrilho | `plains_ambient.json` | `vegetation.reeds_per_tile` |
| Desenho do capim e dos juncos | `src/Plains/Ambient.cs` | `GrassSway` (`Blade*`, `Reed*`, `DrawReed`) |
| Quantos peixes, velocidade, fuga, volta | `plains_ambient.json` | `fish.min`, `fish.max`, `fish.speed`, `fish.scatter_speed`, `fish.scatter_radius`, `fish.return_seconds` |
| Cor e visibilidade dos peixes | `plains_ambient.json` | `fish.color`, `fish.opacity` |
| Desenho dos peixes | `src/Plains/Fish.cs` | `FishShoal._Draw` |
| Quantos lagos e a que distância da clareira | `assets/data/plains/plains_worldgen.json` | `lakes.cell_chunks`, `lakes.chance`, `lakes.min_start_chunks` |
| Tamanho e forma do lago | `plains_worldgen.json` | `lakes.radius_min`, `radius_max`, `wobble` |
| Faixa rasa, margem, enseadas, juncos | `plains_worldgen.json` | `lakes.shallow_band`, `bank_width`, `inlets`, `inlet_extra`, `reed_patches` |
| Folga do riacho, do bosque e da encosta | `plains_worldgen.json` | `lakes.creek_gap`, `lakes.place_gap` |
| Onde o pato pode mergulhar | `plains_worldgen.json` | `lakes.dive_margin` |
| Cor do lago no mapa e no minimapa | `plains_worldgen.json` | `lakes.map_deep`, `lakes.map_shallow` |
| Desligar os lagos | `plains_worldgen.json` | `lakes.enabled` |
| Frequência de cada clima | `assets/data/plains/plains_clima.json` | `states.<clima>.weight` |
| Duração de cada clima | `plains_clima.json` | `states.<clima>.min_seconds`, `max_seconds` |
| Vento, chuva e escurecimento de cada clima | `plains_clima.json` | `states.<clima>.wind`, `rain`, `dim` |
| Tempo da troca de clima, começo calmo | `plains_clima.json` | `transition_seconds`, `start_calm_seconds` |
| Escuridão da chuva à noite | `plains_clima.json` | `night_dim_share` |
| Riscos da chuva (quantidade, cor, opacidade) | `plains_clima.json` | `rain.streaks`, `rain.color`, `rain.opacity`, `rain.night_opacity` |
| Pingos no lago, respingos no chão | `plains_clima.json` | `rain.water_dots_per_second`, `rain.ground_splashes_per_second` |
| Poças (quando aparecem, encher, secar) | `plains_clima.json` | `rain.puddle_from`, `puddle_fill_seconds`, `puddle_dry_seconds` |
| Frequência dos relâmpagos | `plains_clima.json` | `lightning.min_gap`, `lightning.max_gap` |
| Brilho, duração e cor do clarão | `plains_clima.json` | `lightning.flash_alpha`, `flash_seconds`, `flash_color` |
| Atraso do trovão (distância e velocidade do som) | `plains_clima.json` | `lightning.near_px`, `far_px`, `sound_px_per_second` |
| Som do trovão | `src/Audio/Sfx.cs` | casos `"thunder"` e `"thunder_far"` |
| Coelho na chuva, pássaros, pegadas no lamaçal | `plains_clima.json` | `fauna.rabbit_hearing`, `rabbit_burrow`, `birds_leave_before`, `deep_tracks_from`, `old_tracks_fade` |
| Aparência de um minério | `src/Elements/Minerios/<material>/Veio<Material><Tamanho>Art.cs` | a malha de pixels e a paleta da classe |
| Nome, tamanho da base, cores, raridade de um minério | `assets/data/elements/minerios/<material>/<id>.json` | `name`, `base_half_width`/`base_height`, `look`, `habitats` |

## Minérios: comparação do pacote com o jogo

Comparei arquivo por arquivo `user-docs/assets/mundo/minerios/` com o jogo, ignorando a diferença de fim de linha.
- **Minerais de Cultivo** (o pacote mais novo; o LEIA-ME dele diz que atualiza o "pacote anterior", o Jazidas-Murim):
  - 61 de 73 arquivos são **iguais** aos do jogo, incluindo **todos os desenhos** (`Veio*Art.cs`, `JazidaArt.cs`);
  - os 12 diferentes são os `minerio_<material>_grande.json`. A única diferença é `habitats`: no pacote as grandes
    estavam no mundo aberto (`encosta`, `mud`, `grass`, `bank`); no jogo ficam em `caverna`/`dungeon`/`tumulo`, como você
    decidiu. **Não há aparência nova:** nenhum desenho difere.
- **Jazidas-Murim** (o pacote anterior):
  - **Ferro e quartzo:** desenhos `Jazida<Material><Tamanho>Art.cs` que o jogo não usa. O `rocha_ferro.json` do pacote
    chama a pedra de "Costela Ferrugínea", com veio cor de ferrugem (`#c0642e`) e base 12×13. O do jogo (Cultivo) chama
    "Guarda Partida", com veio azulado (`#a0b4bd`) e base 10×11. É a versão **anterior**, não uma mais nova. As duas ficam
    guardadas: a antiga no pacote e a atual no jogo.
  - **Dez Novos:** 60 arquivos só no pacote. Entre eles estão os quatro materiais que o Cultivo **não** trouxe:
    - **ametista** (`rocha_ametista*.json`, `JazidaAmetista*Art.cs`);
    - **chumbo** (`rocha_chumbo*`, `JazidaChumbo*`);
    - **cinábrio** (`rocha_cinabrio*`, `JazidaCinabrio*`);
    - **zinco** (`rocha_zinco*`, `JazidaZinco*`).
    Os quatro ficam como **decisão futura** (entrar como variantes? com que ids, já que os ids publicados não mudam?).
- **Datas:** os arquivos dos pacotes entraram no git em `9dff1ca` (2026-11-30 17:48), depois do [resumo do dia](2026-11-30-resumo-do-dia.md)
  (`8338ae7`). A integração no jogo é de `3eef906`, feita a partir do Cultivo. Nenhum arquivo do pacote é mais novo que o
  que está no jogo, em conteúdo.
- **Mantido:**
  - as médias de ferro e quartzo continuam com os ids `rocha_ferro` e `rocha_quartzo`;
  - as grandes continuam só em `caverna`/`dungeon`/`tumulo`;
  - as 10 rochas do Atlas continuam `"so_teste": true`, só no Mapa de testes;
  - os lagos nunca nascem nos blocos minerados de uma jornada antiga.
- A conferência pendente dos minérios e da mudança da pasta Atlas segue separada da aprovação da fauna (em
  [testes-pendentes](../tasks/testes-pendentes.md)).

## Rota curta para ver (Painel → Jogar)

- **Lago no mundo:**
  - Semente **20261126**: o lago mais perto da clareira tem o centro no ladrilho (−60, −15), uns 62 ladrilhos a
    oeste-noroeste, com raio de água ~5,6.
  - Semente **777**: o centro fica em (64, 29), a leste, depois do riacho.
  - **Origem do número:** foi **calculado pelas regras do gerador** (uma cópia em Python do hash e das checagens de
    clareira, riacho e distância), não observado no jogo.
  - **O que essa cópia não confere:** o Bosque do Orvalho, a Encosta Cinzenta e os lugares fixos. Mas eles ficam a mais de
    40 ladrilhos desses dois lagos.
  - **Como chegar:**
    - uma jornada nova sorteia a semente; para usar a de referência, abra com `-- --seed=20261126`;
    - da fogueira, siga ~60 ladrilhos para oeste e um pouco para o norte;
    - o lago aparece no minimapa em azul próprio.
- **Mais rápido: Painel → Mapa de testes.**
  - Há um lago fixo logo a oeste do quadrado, na altura da seção dos cervos (centro (−70, 30)).
  - A placa "T09 — LAGO" mostra onde é.
  - Entre na água para ver os peixes fugirem; corte o capim e os juncos da margem.
- **Clima:** abra com `-- --clima=storm` (ou `calm`, `wind`, `light_rain`, `heavy_rain`). O clima fica fixo nesse
  estado. Sem o argumento, uma jornada nova começa calma por 3 min e depois segue a agenda da semente.

## Situação de cada parte

| Parte | Situação |
|---|---|
| Água e folhagem (A) | Implementada. **Parcial:** a névoa nas bordas na chuva forte (item 7 da tarefa) não foi feita; o capim cortado é só visual (não dá item). |
| Lagos e peixes (B) | Implementada. **Parcial:** sem pesca (decisão aberta); lagos ligados ao riacho ficaram de fora (o gerador mantém folga do riacho). |
| Clima (C) | Implementado. **Parcial:** o som da chuva é o ruído do vento mais forte (não há um som próprio de chuva); dano de raio, fogo, árvores derrubadas e fogueira apagada esperam a sua decisão. |

## Decisões que ficaram com o padrão seguro (dependem de você)

- **Raio causa dano?** Hoje não (A). As opções B e C estão no [arquivo da T09](../tasks/T09-clima-e-agua.md).
- **A fogueira apaga na chuva forte?** Hoje não (A).
- **Peixes:** só ambiente (A). Pesca precisa de vara e proficiência.
- **Clima no Vale:** não muda.
- **Minérios ametista, chumbo, cinábrio e zinco:** entram? Como variantes, com ids novos?

## Arquivos

- **Novos:**
  - `src/Plains/PlainsGenerator.Lakes.cs`;
  - `src/Plains/WaterFx.cs`, `src/Plains/Vegetation.cs`, `src/Plains/Fish.cs`, `src/Plains/Weather.cs`;
  - `src/Plains/PlainsGame.Water.cs`, `src/Plains/PlainsGame.Weather.cs`;
  - `src/Creatures/FaunaWeather.cs`;
  - `assets/data/plains/plains_clima.json`;
  - `design/gdd/clima-e-agua.md`.
- **Alterados:**
  - `Ambient.cs` (`GrassSway`, `Ripples`, `LeafFx.Burst`, `Wind.Strength`, `DayNight.WeatherDim`, `Birds.Sheltering`);
  - `ChunkGround.cs` (cantos), `PlainsGenerator.cs`, `.Grove.cs`, `.WolfDen.cs`, `PlainsGenSettings.cs`;
  - `PlainsGame.cs`, `PlainsGame.TestMap.cs`, `DewFlowers.cs`, `WorldElement.cs`;
  - `Rabbit.cs`, `RabbitBrain.cs`, `FreshTracks.cs`, `Sfx.cs`, `SaveGame.cs`;
  - `plains_ambient.json`, `plains_worldgen.json`.

## Testes

Implementado e compilado. Testes aguardam solicitação do criador. O que conferir está em
[testes-pendentes](../tasks/testes-pendentes.md) → "T09".
