# Clima, água e vegetação reativa (T09)

## Hidrografia v3 · 1B, 2B, 3A e 4B

Vigora para jornadas novas. A geração anterior permanece nas demais, inclusive em áreas não visitadas. Lagoas e cinco larguras de referência coexistem em regiões de 6, 12 e 24 blocos. Pesos de candidatura iniciais de 45%, 28%, 17%, 7%, 2,5% e 0,5%. Proteger acessos terrestres antes da densidade. Na v3, o mapa revela apenas os blocos descobertos. O litoral permanece exclusivo do [protótipo independente](../../user-docs/relatorios/2026-12-22-hidrografia-v3.html). [Contrato, cálculos e verificações](../../user-docs/relatorios/2026-12-22-hidrografia-v3.md). A seção seguinte descreve a etapa anterior.

## 08R.3 · apresentação da geografia existente

A Planície usa a rampa do Imugi modulada pelo leito, vaus, sombra e identidade do Cais. Reflexos e ondulação aproveitam WaterFx e o clima vigente. O Rio Nublado usa a mesma família cromática com seu bloqueio original. A distância visual nunca decide se o jogador nada, anda, gasta Ki ou atravessa. A apresentação também vale para jornadas antigas quando o chão é redesenhado.

Preservar lagoas pequenas. Larguras nominais de 750, 1.500, 3.000, 6.000 e 7.500 px e direção costeira aprovadas como estudos. Geração separada depende das [decisões hidrográficas](../../user-docs/relatorios/2026-12-22-atelier11e7-bacias.md).

*Status: implementado em 2026-11-30 (entregas A, B e C da T09). Testes aguardam solicitação do criador.*
*Tarefa: `user-docs/tasks/T09-clima-e-agua.md`. Relatório: `user-docs/relatorios/2026-11-30-t09-clima-e-agua.md`.*

## 1. Visão geral

A Planície ganha três camadas que reagem ao jogador e entre si:
- **Água viva (A).** Uma consulta única diz se um ladrilho é terra, margem, raso ou fundo. Ela decide a lentidão do passo,
  as ondinhas e respingos de quem atravessa o raso (você e os bichos), a correnteza do riacho e o balanço calmo do lago.
- **Vegetação viva (A).** Capim, juncos, arbustos e flores do bosque deitam na direção do contato (corpo, disparo de Ki,
  lâmina) e voltam sozinhos. A lâmina corta o capim no arco real do golpe.
- **Lagos e peixes (B).** Lagos gerados pela semente, com contorno orgânico, margem, faixa rasa com enseadas, centro
  fundo, juncos e uma clareira com vista. Têm cor própria no mapa. Os peixes visíveis fogem quando você entra na água.
- **Clima (C).** Calma, vento forte, chuva leve, chuva forte e tempestade com relâmpagos. As transições são graduais e o
  clima é uma função da semente e do tempo da jornada.

## 2. Fantasia do jogador

"A Planície está viva e não gira em volta de mim, mas me percebe." Um cervo atravessa o vau e deixa uma fila de
ondinhas. O capim se abre só no caminho do coelho. O lago está parado até você pôr o pé, e aí os peixes somem no fundo.
Uma tarde calma escurece, os pássaros somem, começa a chover e um clarão no horizonte chega antes do trovão. Na chuva
forte, o coelho não ouve você chegar.

## 3. Regras

### 3.1 Profundidade (uma consulta para todos)
- `WaterDepth` = `Land` | `Bank` | `Shallow` | `Deep`, via `PlainsGenerator.DepthAt(tx, ty)`, `DepthAtPixel(p)` ou
  `DepthOf(TileKind)`. No jogo: `PlainsGame.DepthUnder(p)`, que lê os blocos em cache.
- O vau do riacho e a beira rasa do lago são `Ford` e valem `Shallow`. A água aberta é `Water` e vale `Deep`. As margens
  são `Bank`.
- **Passo:** o fator de velocidade é aplicado **em um só lugar** (`PlainsGame.UpdateWater` → `Player.TerrainSpeed`):
  nadando é `deep_water.swim_speed`, no raso é `shallow_speed` e no resto é 1. Antes, a regra lia `TileKind.Ford`
  direto; agora lê a profundidade, então a beira do lago recebe a mesma lentidão do vau, sem somar duas vezes.
- **Nadar, andar sobre a água com Ki e esquivar** seguem `WaterRules` sem mudança. A água funda continua bloqueando os
  bichos terrestres pela camada `WaterLayer`; os lagos usam os mesmos ladrilhos, então os bichos não entram no fundo
  deles.
- **Ponte do Vale:** não foi tocada. O Vale não usa a Planície nem esta consulta.

### 3.2 Ondinhas e respingos
- Quem anda no raso (você ou um bicho a até `water_fx.near_px` de você) deixa uma ondinha a cada `splash_interval` s e
  joga `drops_per_step` respingos para frente. Parado, não nasce ondinha nova e as antigas somem.
- O falcão no alto deixa só a sombra. Ele respinga apenas quando desce (altitude ≤ 3 px) sobre água.
- O coelho dentro da toca não conta.
- Limites: `max_ripples` e `max_drops`. Uma manada atravessando não enche a tela; o excedente é recusado
  (`Ripples.Refused`).

### 3.3 Superfície
- **Riacho:** duas linhas de correnteza por ladrilho descem pela linha do riacho. A fase está em pixels do mundo, então
  as linhas cruzam a divisa entre blocos sem emenda. Alguns brilhos acendem e apagam (`creek_glint`).
- **Lago:** um balanço lento e fraco que acompanha o vento (`lake_swell`, `lake_speed`). É mais calmo que o riacho.
- Só os ladrilhos à vista são desenhados (`WaterSurface.HalfView`).

### 3.4 Vegetação
- `VegetationTouch` junta, uma vez por quadro, todos os contatos:
  - **Corpos:** você (`player_radius`), o coelho e o gafanhoto (`rabbit_radius`, que abre só o caminho dele) e os outros
    bichos (`animal_radius`).
  - **Empurrões:** o disparo de Ki ao longo do caminho (`ki_radius`, `ki_strength`).
  - **Cortes:** o golpe de lâmina, com o alcance real e o arco real (`Player.BladeArcDegrees`).
- Cada tufo e cada junco tem memória. Ele deita na hora, na direção do movimento do corpo (e um pouco para longe dele), e
  volta em `return_seconds`.
- O vento continua movendo a área inteira em ondas. Na chuva e no vento forte, `Wind.Strength` aumenta.
- Os arbustos (`WorldElement`) já reagiam aos corpos. Agora reagem também ao disparo de Ki. As flores do bosque
  (`DewFlowers`) inclinam (skew) e voltam.
- **Corte:** os tufos de capim e os juncos dentro do arco ficam baixos por `cut_regrow_seconds`. Folhas voam na direção do
  corte (`cut_leaves` por tufo, `cut_leaves_max` por golpe). Ervas para colher, árvores e bambus mantêm as regras deles:
  o corte de capim é só visual.

### 3.5 Bordas
- O sistema de bordas (`ChunkGround.Fringe`) ganhou cantos (`Corners`):
  - Onde os dois vizinhos de um canto são de ordem maior (por exemplo, a margem vista da água numa beira diagonal), um
    triângulo pontilhado preenche o canto.
  - Onde só o vizinho diagonal é maior, um dente pequeno evita a quina.
- A linha clara da beira da água vale agora para os quatro lados, por causa das margens redondas dos lagos.

### 3.6 Lagos
- O mundo é dividido em quadrados de `cell_chunks` × `cell_chunks` blocos (6 × 6). Cada quadrado tem um lago com chance
  `chance`. O centro é sorteado dentro do quadrado, com folga, e o lago inteiro cabe nele.
- **Forma:** borda = `R · (1 + a₁ sin 2θ + a₂ sin 3θ + a₃ sin 5θ)`, com as amplitudes limitadas por `wobble`. Da borda
  para dentro:
  - a faixa rasa (`shallow_band`, mais larga nas `inlets` enseadas, + `inlet_extra`);
  - o fundo.
  Da borda para fora fica a margem (`bank_width`).
- **Pureza:** é função da semente e do quadrado. O mesmo ladrilho é a mesma margem vindo de qualquer lado.
- **Respeita** (`LakeFits`; nenhuma dessas leituras chama `TileAt`, então não há recursão):
  - fica a pelo menos `min_start_chunks` blocos da clareira;
  - não chega perto do riacho nem da margem dele (`creek_gap`);
  - fica longe do Bosque do Orvalho e da Encosta Cinzenta (`place_gap`);
  - não toca lugares fixos nem o chão carimbado (o quadrado do Mapa de testes);
  - não entra nos blocos que uma jornada antiga já conhece.
- **Jornada antiga:** um save sem `lake_blocked` grava, na primeira carga, os blocos explorados e os blocos dos ladrilhos
  que ela tocou (coletas, minérios, cortes, marcas). Nenhum lago aparece neles, para sempre. Assim, as jazidas da
  superfície e as já mineradas ficam como estavam.
- **Identidade da margem:**
  - `reed_patches` moitas de juncos (na margem e na água rasa em frente);
  - uma clareira com vista para o fundo, sem objetos.
  A margem fora disso segue as chances do habitat `bank`: tartarugas, salgueiros e pedras.
- **Mapa:** os ladrilhos do lago usam `map_deep` e `map_shallow` no mapa (M) e no minimapa. T13: quando um bloco
  explorado mostra água de um lago, o lago inteiro aparece no mapa, também nos blocos ainda não andados (só a água; a
  terra em volta continua em branco). O nome aparece sobre a margem norte: "lago", "lago grande" ou "lago vasto"
  (`map_label` da classe).

### 3.6a Tamanhos dos lagos (T13, 2026-12-02)
Pedido do criador: lagos visivelmente maiores, com variedade, incluindo lagos grandes onde dá para nadar sem chegar logo
à outra margem.

- **Medidas:** 1 ladrilho = 32 px; 1 bloco = 16 ladrilhos (512 px); 1 quadrado de lagos = `cell_chunks` (6) blocos =
  96 ladrilhos.
- **Classes** (`lakes.size_classes`): cada quadrado sorteia uma classe pelo peso, depois o raio dentro da faixa da classe.
  Tudo vem da semente e das coordenadas do quadrado (sais 740 a 750; a chance de ter lago continua no sal 700, então os
  quadrados com lago são os mesmos de antes, onde o lago couber).
- **Cada classe** pode trazer a sua ondulação, faixa rasa, enseadas e juncos. Os lagos grandes têm mais enseadas e mais
  juncos, e o contorno um pouco mais calmo.
- **Cabe no quadrado:** um lago nunca passa da borda do seu quadrado (alcance + `cell_margin` dos dois lados). Um raio que
  não cabe encolhe até caber. Por isso cada ladrilho só consulta o lago do próprio quadrado, e a busca entre blocos não
  precisa crescer. `LakesNear` já soma o alcance (`Reach`) de cada lago.
- **Recusa:** um lago recusado pelo riacho, pela clareira, pelo bosque, pela encosta ou por um lugar fixo tenta a classe
  menor (`fallback_smaller`). Os lagos vastos ficam no meio do quadrado e são os mais recusados perto do riacho.

| | Raio médio (ladrilhos) | Diâmetro médio (ladrilhos) | Diâmetro (blocos) | Peso antes das recusas |
|---|---|---|---|---|
| **Antes (T09, geração 1)** | 5–9 | 10–18 | 0,6–1,1 | (um só tamanho) |
| pequeno | 4–6 | 8–12 | 0,5–0,75 | 30 |
| médio | 7–10 | 14–20 | 0,9–1,25 | 30 |
| grande | 12–17 | 24–34 | 1,5–2,1 | 25 |
| vasto | 20–27 | 40–54 | 2,5–3,4 | 15 |

O contorno ondulado chega a ~1,3–1,4 vez o raio médio em alguns pontos: o lago antigo mais largo media ~26 ladrilhos
(1,6 bloco), e um vasto chega a ~70 (4,4 blocos).

- **Nadar:** nadando a 105 px/s × `swim_speed` 0,45 ≈ 47 px/s (~1,5 ladrilho/s), atravessar o fundo de um lago vasto
  leva de 25 a 35 s (o antigo maior levava ~10 s). Nadar não gasta Vigor nem Ki e não afoga. Não dá para atacar, mas os
  bichos de terra não entram na água funda. Então um lago vasto é um lugar longo, não uma armadilha. Andar sobre a água
  com Shift gasta `walk_ki_per_second` (10 Ki/s); com o Ki zerado, você afunda e nada.
- **Jornada antiga (gerações):** o save grava `lake_generation` (2) e `lake_legacy_cells`. Uma jornada gravada com lagos,
  mas antes da T13 (`lake_blocked` presente, sem geração), escolhe na primeira carga os quadrados que guardam o lago da
  geração 1 (o código de antes, com `radius_min`/`radius_max`):
  - todo quadrado a até 1 bloco de um bloco explorado ou tocado;
  - os quadrados da Pá Velha, da primeira gruta e dos buracos cavados;
  - os lagos dos bandos de patos fora de casa (o de origem e o de destino).
  Esses quadrados mantêm o contorno exato. O resto do mundo ganha os tamanhos novos, e a regra de `lake_blocked` continua
  valendo. Uma jornada de antes dos lagos não viu nenhum, então recebe os tamanhos novos fora dos blocos que conhece.
  Não mude `radius_min`, `radius_max`, `wobble`, `shallow_band`, `inlets`, `inlet_extra` nem `reed_patches` do bloco
  `lakes`: eles desenham os lagos da geração 1 que as jornadas antigas já viram.

### 3.7 Peixes
- Um cardume (`FishShoal`) por lago perto de você (`fish.near_px`), com `min`–`max` dorsos escuros que nadam devagar na
  água.
- Entrando na água do lago a menos de `scatter_radius` da beira, eles disparam para longe de você e afundam (somem).
  `return_seconds` depois que você sai da água, voltam devagar.
- É só ambiente: sem corpo, sem pesca (a pesca é decisão futura).

### 3.8 Clima
- Cinco estados: `calm`, `wind`, `light_rain`, `heavy_rain`, `storm`.
- **Agenda:** trechos sorteados um depois do outro pela semente (`WeatherSchedule`). O primeiro trecho de uma jornada é
  calmo por `start_calm_seconds`. O mesmo clima não se repete em seguida (vira calma).
- **Transição:** `transition_seconds`, interpolando vento, chuva e escurecimento.
- **Tempo:** `WeatherTime` (segundos de jornada) vai no save. Meditar, fechar e continuar voltam no mesmo clima e no
  mesmo ponto do trecho. As poças (`Wetness`) também vão no save.
- **Pesos** (dados): calma 50, vento 20 (70% juntos), chuva leve 17, chuva forte 8 (25%), tempestade 5 (5%).
- **Luz:** o clima escurece a tinta do horário (`dim`). À noite só `night_dim_share` dele é aplicado, para a leitura do
  combate (faixa da investida, "!", corpo do bicho, barra de vida e pulso do Mestre) continuar igual.
- **Sinais:**
  - a chuva leve pontilha o lago e o riacho;
  - a chuva forte faz poças (sobretudo no lamaçal) e mais respingos no chão;
  - riscos de chuva caem inclinados pelo vento;
  - o clarão vem na hora e o trovão depois de `distância ÷ sound_px_per_second` s (perto = trovão seco, longe = ronco);
  - o som de fundo do vento sobe com o vento e a chuva, e os pássaros calam na chuva.
- **Bichos:**
  - na chuva forte, a audição do coelho cai para `rabbit_hearing` e ele fica `rabbit_burrow` vezes mais tempo na toca;
  - os pássaros do céu somem `birds_leave_before` s antes da tempestade (e durante);
  - o javali não muda;
  - no lamaçal, as pegadas novas ficam fundas a partir de `deep_tracks_from` de chuva e as antigas somem até
    `old_tracks_fade` vezes mais rápido.
- **Primeira versão:** o relâmpago é só luz e som. A fogueira da clareira continua acesa.
- **Fogueiras montadas (T19, decisão C do criador, 2026-12-02):** com a chuva a partir de `rain.puts_out_from`
  (`acampamento.json`), uma fogueira montada **sem abrigo** apaga e vira brasa; debaixo de uma árvore em pé
  (`rain.shelter_radius`) ou dentro de caverna e masmorra ela continua. Regras: `design/gdd/acampamento.md` §3.4.

## 4. Fórmulas

| Grandeza | Fórmula | Fonte |
|---|---|---|
| Borda do lago | `e(θ) = R·(1 + a₁ sin(2θ+p₁) + a₂ sin(3θ+p₂) + a₃ sin(5θ+p₃))`, `a₁ ∈ [0,4w; w]`, `a₂ ≤ 0,6w`, `a₃ ≤ 0,35w`, `w = wobble` | `Lake.EdgeAt` |
| Faixa rasa | `s(θ) = shallow_band + inlet_extra · Σ max(0, 1 − |θ − θᵢ| / 0,45)` | `Lake.ShallowAt` |
| Profundidade | `d < e − s` → fundo; `d < e` → raso; `d < e + bank_width` → margem | `Lake.DepthAt` |
| Mergulho | `e − s − d ≥ dive_margin` | `Lake.CanDive` |
| Alcance | `R·(1 + a₁ + a₂ + a₃) + inlet_extra + bank_width + 1` | `Lake.Reach` |
| Mistura do clima | `v = lerp(v_anterior, v_atual, smoothstep(0, 1, (t − início)/transition_seconds))` | `WeatherSchedule.At` |
| Escurecimento | `dim_efetivo = dim · lerp(1, night_dim_share, escuridão)`; RGB × (1 − dim), azul × (1 − 0,7·dim) | `DayNight.Advance` |
| Atraso do trovão | `atraso = distância / sound_px_per_second` | `WeatherFx.Strike` |
| Clarão | `alfa = flash_alpha · clamp(1 − (dist − near)/(far − near), 0,15, 1)` | `WeatherFx.Strike` |
| Audição do coelho | `raio × lerp(1, rabbit_hearing, clamp((chuva − 0,5)/0,35, 0, 1))` | `PlainsGame.ApplyWeather` |
| Inclinação de planta | `Σ (direção·0,65 + lado·0,35) · tilt_px · (1 − dist/raio)`, limitada a 1,8 · `tilt_px` | `VegetationTouch.Lean` |

## 5. Casos de borda
- **Lago e riacho:** a checagem varre cada linha que o lago cobre e mede a distância à linha do riacho. Lago e riacho
  nunca se tocam (`creek_gap`).
- **Lago e bosque:** um mundo novo escolhe o bosque já vendo os lagos (o bosque evita água). Depois, um lago que caia na
  folga do bosque é recusado. Os dois resultados são estáveis entre cargas, porque o bosque fica gravado.
- **Jornada antiga sem lagos:** nenhum lago nos blocos explorados ou tocados. Fora deles, lagos aparecem normalmente.
- **Lago grande e quadrado (T13):** o raio que não cabe no quadrado encolhe. Um lago nunca é cortado reto na borda do
  quadrado.
- **Jornada antiga com lagos (T13):** os quadrados perto do que ela conhece guardam o lago da T09. Patos, bocas de
  caverna achadas, buracos e a Pá Velha ficam onde estavam. Uma boca ainda não achada, longe de tudo, pode mudar de lugar
  junto com o lago novo.
- **Mapa de testes:** o quadrado carimbado recusa lagos, então o mapa ganha um lago fixo (`PinLake`) a oeste do quadrado.
- **Vale:** ao sair da Planície, `FaunaWeather`, `Wind.Strength` e `VegetationTouch` voltam ao normal (`_ExitTree`).
- **Muitos corpos:** a vegetação lê só o que está a `near_px` de você. As ondinhas têm teto.
- **Ondinha de quem nada:** nadar no fundo faz ondinha sem respingo. Andar sobre a água com Ki também faz ondinha.

## 6. Dependências
- `PlainsGenerator` (`TileAt`, bosque, encosta, carimbos), `PlainsWorld` (blocos, `WaterLayer`), `ChunkGround`.
- `Ambient.cs` (`DayNight`, `Wind`, `LeafFx`, `Birds`, `GrassSway`, `Ripples`).
- `WorldElement` (arbustos), `DewFlowers`, `Rabbit`/`RabbitBrain`, `FreshTracks`, `Hawk`, `KiWave`, `Player`
  (`BladeActive`, `BladeArcDegrees`, `TerrainSpeed`, `OnWater`), `Sfx`, `SaveData`, `MapView`.
- Próximo: **T08h (patos)** usa `DepthAt`, `LakeAt`, `LakesNear`, `Lake.BankTiles`, `Lake.ShallowEntry`, `Lake.CanDive`.

## 7. Ajustes (tudo em dados)
- `plains_ambient.json`:
  - `water_fx`: ondinhas, respingos, correnteza, brilho, balanço do lago;
  - `vegetation`: inclinação, retorno, raios, Ki, corte, juncos;
  - `fish`: quantidade, velocidade, fuga, retorno, cor;
  - `shallow_speed`.
- `plains_worldgen.json` → `lakes`: densidade, distância, tamanho, forma, faixas, enseadas, juncos, folgas, mergulho e
  cores do mapa. T13: `size_classes` (peso, raio, forma e nome no mapa de cada tamanho), `cell_margin`,
  `fallback_smaller`.
- `plains_clima.json`: estados (peso, duração, vento, chuva, escurecimento, relâmpago), transição, início calmo, noite,
  relâmpago, chuva, poças e bichos.

## 8. Critérios de aceite
1. Forçar cada clima (`-- --clima=<chave>`) mostra os sinais dele. O relâmpago nunca tira Vida.
2. A mesma semente e o mesmo `WeatherTime` dão o mesmo clima em duas execuções.
3. Meditar na chuva, fechar e continuar volta na chuva, com o tempo restante.
4. A chuva forte reduz a audição do coelho e alonga a toca. Os pássaros somem antes da tempestade.
5. Nas sementes 20261126 e 777 existe lago a menos de ~100 ladrilhos da clareira. Ele aparece no mapa com a cor própria
   depois de explorado.
6. Na beira do lago, o passo cai para `shallow_speed` (uma vez só) e deixa ondinhas. Parado, nenhuma ondinha nova.
7. Um cervo atravessando o vau deixa uma sequência de ondinhas. O falcão no alto não respinga.
8. O capim deita na direção do corpo e volta em `return_seconds`. O coelho abre uma faixa menor que a sua. O disparo de
   Ki empurra capim e arbustos. O golpe corta o capim no arco real e as folhas voam na direção do corte.
9. Entrar na água do lago faz os peixes fugirem e sumirem. Eles voltam depois de `return_seconds` fora da água.
10. Uma jornada antiga carrega sem lago nos blocos que ela conhecia e mantém o que minerou.
