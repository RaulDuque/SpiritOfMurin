# Patos no lago (T08h)

*Status: implementado em 2026-11-30. Testes aguardam solicitação do criador.*
*Tarefa: `user-docs/tasks/T08-fauna-expandida-chefes.md` (T08h).*
*Relatório: `user-docs/relatorios/2026-11-30-t08h-patos.md`.*
*Base de água e lagos: `design/gdd/clima-e-agua.md`.*

## 1. Visão geral

De dia, um bando de 3 a 6 patos vive na margem de um lago, entre os juncos. Uns comem, outros descansam. Um pato ouve você
e ergue a cabeça. Se você chega perto, ele dá o alarme e o bando vai gingando até a entrada rasa e nada para o meio.

Se você entrar na água atrás deles, mergulham onde é fundo e reaparecem longe, deixando uma trilha de bolhas. Se você
insistir, ou acertar um, o bando levanta voo e migra para outro lago.

## 2. Fantasia do jogador

"Eu sou um intruso que pode ser discreto." De longe você observa o bando sem ser notado. Com Shift, chega mais perto. Andando
normalmente, vê **qual** pato te notou primeiro. Parado na margem, assiste aos patos nadando.

## 3. Regras

### 3.1 Onde e quando
- **Um bando por lago**, com chance `flock_chance` (0,8), sorteada pela semente e pelo id do lago. O lago fixo do Mapa de
  testes sempre tem bando.
- **Lugar do bando:** um ladrilho de margem de uma moita de juncos (`DuckFlockBrain.HomeTile`, sobre
  `Lake.BankTiles()`). O id do bando é `duckflock@x,y` e o de cada pato é `duck@x,y#i`.
- **Horário:** de dia (`day_from`–`day_to`). **Mudado em 2026-12-02 (aguarda o aval do criador):** à noite o bando dorme visível no caniço da margem (ver `fauna-sono.md`); para voltar ao comportamento antigo (o bando some à noite), apague a linha `pato` em `plains_fauna.json` → `sono.especies`.
- **Gerência:** o jogo cria o bando quando o lago está perto (a mesma distância dos peixes) e o desfaz quando fica longe
  (`PlainsGame.Ducks.cs`). Não depende dos blocos, então um caminho pode cruzar a borda de um bloco.

### 3.2 O encontro
- **Repouso:** cada pato fica no seu lugar da margem. Quem está nos juncos come (cabeça baixa, cauda para cima); os outros
  descansam.
- **Ouviu (`Wary`):**
  - **Quando:** você chega a `hear_*` px do pato mais perto (parado, agachado, andando ou lutando).
  - **Quem:** só esse pato reage. Ergue a cabeça e vira para você; os outros continuam.
  - **Se você recua:** passados `wary_calm_seconds` fora do alcance, ele baixa a cabeça de novo.
- **Alarme:**
  - **Quando:** você chega a `alarm_*` px, ou fica `wary_max_seconds` ao alcance da audição.
  - **O sinal:** o pato que ouviu dá o grasnado e o sinal dura `signal_seconds`.
- **Para a água:**
  - **Ordem:** cada pato reage `react_stagger` s depois do anterior, do mais perto de você para o mais longe (o que ouviu
    primeiro).
  - **Margem:** cada um anda gingando até a entrada rasa (`Lake.ShallowEntry(lugar do bando)`).
  - **Água:** nada pela água do lago até o fundo mais longe de você.
  - **Caminhos:** são buscas sobre os ladrilhos reais do gerador (`DuckFlockBrain.Path`), então seguem enseadas curvas
    e cruzam a borda de um bloco.
- **Na água:** derivam devagar. Se você ficar a mais de `calm_distance` px, fora da água, por `calm_seconds` s, voltam pela
  entrada até os seus lugares.
- **Insistir:**
  - **O que é:** você na água do mesmo lago a até `insist_radius` px de um pato.
  - **Onde é fundo** (`Lake.CanDive`): o pato mergulha por `dive_seconds`, seguindo um caminho só de água funda, a
    `dive_speed`. Deixa uma bolha a cada `bubble_interval`, e reaparece longe.
  - **Onde é raso:** ele foge nadando a `flee_swim_speed`.
  - **Pausa:** entre um mergulho e outro há `dive_cooldown`.
- **Decolagem:**
  - **Quando:** depois de `insist_seconds` de insistência, ou quando um pato é atingido.
  - **Como:** o bando levanta voo para longe de você. Quem estava submerso sobe primeiro e então voa.
  - **Depois:** em `flight_seconds` o bando some e migra.

### 3.3 Migração (decisão do criador, 2026-11-30)
- O bando vai para o lago mais perto dentro de `migrate_radius_tiles`. Lá ele pousa na margem oposta à do bando da casa,
  se houver.
- O lago de origem fica sem esse bando até a manhã seguinte (`day_from`). Nessa hora, o bando volta para casa.
- O save guarda `ducks_away`: id do bando → `{ lake, return_at }`, com o tempo da jornada da T09 (`weather_time`).
- Uma jornada antiga carrega sem nenhum bando fora de casa.

### 3.4 Superfície, submerso e foco
- **Na superfície** (em terra, no raso ou nadando): o pato entra no foco (Espaço) e recebe golpes no alcance e na mira
  normais (`CanBeHit`).
- **Submerso:** sai do foco e não recebe golpes. Ao reaparecer, volta às regras normais.
- **Voando acima de `focus_max_height`:** sai do foco.
- **Ondinhas:** saem de `PlainsGame.UpdateWaders`, uma por passada (o intervalo do `water_fx`). Submerso ou no ar, o pato
  não faz ondinha. As bolhas são do bando.
- **Juncos:** o pato é um corpo pequeno em `VegetationTouch` (`rabbit_radius`): abre só o caminho dele.

### 3.5 O corpo
- **Em terra:** patas à vista e sombra.
- **No raso:** o corpo desce `shallow_sink_px` e a água corta as patas. Os respingos são os da T09.
- **Nadando** (fundo): o corpo desce `deep_sink_px`, o peito fica na linha d'água (uma linha clara) e deixa uma esteira
  curta quando se move.
- **Mergulho:** só a cauda fica de fora. **Submerso:** nada aparece além das bolhas.

### 3.6 Caça e materiais (decisões do criador, 2026-11-30)
- **Partes:** `feathers` e `meat`.
- **Pato comum:** `feathers` dá **Penas de Faisão** (`penas_faisao`, ×`feathers`): só penas e carne, sem material
  novo. `meat` dá **Carne de Ave**.
- **Pato-de-Jade** (raro, **3% dos bandos**, sorteio por bando): `feathers` dá **Penas de Jade** (`penas_jade`,
  ×`rare_feathers`). Visto de perto (`discover_radius`), ganha uma página no Livro e `discover_xp` uma vez. O pulso de Ki
  do Rastreamento Mestre o aponta.
- **Abatidos e partes:** ficam no estado do mundo, como os de todos os animais. Voltar, meditar e continuar preservam.
- **XP de caça:** `hunt_per_level.duck` (5). Ficha: `creatures.duck` (Nv 1–3, assustadiço).

## 4. Fórmulas

| Grandeza | Fórmula | Fonte |
|---|---|---|
| Ouviu | `dist ≤ hear_(movimento)` | `DuckFlockBrain.HearDistance` |
| Alarme | `dist ≤ alarm_(movimento)` ou `T(Wary) ≥ wary_max_seconds` | `DuckFlockBrain.Tick` |
| Ordem da reação | `atraso_i = posição_i (pela distância, quem ouviu = 0) × react_stagger` | `ReactDelay` |
| Volta à margem | `dist > calm_distance` por `calm_seconds`, fora da água | `Tick` |
| Decolagem | `Σ dt insistindo ≥ insist_seconds` ou um golpe | `Tick`, `Startle` |
| Altura do voo | `flight_height · clamp(t / takeoff_seconds, 0, 1)` | `HeightAt` |
| Raro | `roll(seed, id do bando) < rare_chance` | `RareIndex` |
| Volta da migração | `return_at = tempo + ((day_from − hora) mod 24, ≥ 1 h) / 24 · day_seconds` | `PlainsGame.Migrate` |

## 5. Casos de borda
- **Sem caminho:**
  - pela margem: o pato vai em linha reta até o fundo;
  - na fase "para a água": depois de 15 s o bando é tratado como na água;
  - na volta: o último ponto é sempre o lugar do pato.
- **Lago sem juncos:** o bando fica em qualquer ladrilho de margem.
- **Lago sem fundo para mergulhar:** os patos fogem nadando.
- **Migração sem outro lago perto:** o bando some até a manhã seguinte.
- **Pato morto num bando que migrou:** a carcaça fica onde caiu (estado do mundo) e o bando volta sem ele.
- **Noite:** o bando não aparece.

## 6. Dependências
- **T09:**
  - `PlainsGenerator.DepthAt`, `LakeAt`, `LakesNear`, `LakeById` e `PinLake`;
  - `Lake.BankTiles`, `ShallowEntry`, `CanDive` e `ReedAt`;
  - `PlainsGame.DepthUnder`, `UpdateWaders`, `UpdateTouch` e o tempo da jornada.
- `PlainsWorld.Fell`, `Carcass`, `PartsOf`, `IHittable`, foco, Livro, Rastreamento grau 3 e `Sfx` (`quack`).

## 7. Ajustes
Tudo em `assets/data/plains/plains_pato.json`; o desenho em `src/Elements/Fauna/PatoArt.cs`. A Inspeção (F → −) altera e
grava as distâncias, a linha d'água, o mergulho e a velocidade.

## 8. Critérios de aceite
1. De dia, no lago do Mapa de testes, há de 3 a 6 patos na margem, uns comendo junto aos juncos e outros descansando.
2. Andando até `hear_walk`, só o pato mais perto ergue a cabeça. Com Shift, dá para chegar até `hear_sneak` sem que nenhum
   reaja.
3. No alarme, o mais perto se move primeiro e os outros em sequência. Todos entram pela mesma entrada rasa e seguem pela
   água, mesmo numa enseada curva.
4. Em terra aparecem as patas. No raso, respingos e as patas cortadas. Nadando, o peito na linha e a esteira.
5. Na água atrás deles, mergulham onde `CanDive` (somem do foco e dos golpes, com uma trilha de bolhas) e reaparecem
   longe. Ao insistir, decolam.
6. O bando que decolou aparece no lago mais perto e volta à casa na manhã seguinte. Isso se mantém ao meditar e continuar.
7. Um pato abatido continua abatido e as partes recolhidas continuam recolhidas.
