# Fauna — Cervos da Planície em manada, o Cervo de Cristal e o Bosque do Orvalho (T08e)

*Criado em 2026-11-30 com a T08e. É a fonte única das decisões da espécie e do habitat. A T08
(`user-docs/tasks/T08-fauna-expandida-chefes.md`) aponta para cá. Prancha de criação:
`user-docs/relatorios/2026-11-30-t08e-prancha-cervos.html`. Valores em `assets/data/plains/plains_cervo.json` (manada,
percepção, defesa, raro, forma), `plains_worldgen.json` → `grove` (o bosque), `plains_progression.json` (`creatures.deer`,
`hides.deer*`) e `plains_items.json` (materiais).*

## 1. Overview

O **Bosque do Orvalho** é um círculo de relva úmida na Planície, um por mundo, escolhido pela semente. Na entrada fica uma
**árvore antiga**, há **flores de orvalho** pelo chão, as **árvores têm espaço entre as copas** e no meio fica uma
**clareira de pastagem**. Nela vive uma **manada de 7 a 13 cervos**: fêmeas, filhotes e **2 ou 3 machos com galhada**.
Calma, cada cervo segue seu ritmo. Um pasta de focinho baixo, outro ergue a cabeça, um filhote se atrasa e trota até a
mãe. Quando um deles percebe o jogador, o **alerta passa aos vizinhos**. As fêmeas fogem por uma **saída caminhável**,
os filhotes as acompanham e os machos **ocupam a retaguarda**: um entre o jogador e a manada, outro na passagem e, havendo
um terceiro, outro atrás das últimas fêmeas. O macho pressionado **anuncia a investida** pela postura, investe em linha
reta e precisa se recuperar, e essa é a abertura. Quando o último filhote alcança o grupo e a manada está longe o
bastante, os defensores **interrompem a defesa e recuam**. Em 1% das manadas, um adulto é o **Cervo de Cristal**.

## 2. Player Fantasy

"Entro no bosque de dia e vejo a manada espalhada na relva. Fico quieto e assisto: os adultos pastando, um filhote
correndo atrás da mãe. Avanço de repente: as cabeças sobem uma depois da outra, os filhotes disparam e, pela posição dos
machos, entendo que eles ficaram para cobrir a retirada. Posso assistir a tudo sem lutar, ou ler a investida, desviar e
acertar na recuperação."

## 3. Detailed Rules

### 3.1 O Bosque do Orvalho (onde, como se reconhece)

- **Um por mundo.** O gerador procura, numa ordem fixa pela semente, anéis de distância (`distance_min` 22 a
  `distance_max` 40 ladrilhos) a partir de onde você acorda. Começa pelo ângulo preferido (`angle` 100°, sul levemente a
  oeste, com uma variação de ±25° pela semente) e alterna para os lados de 15° em 15°. Fica com o primeiro círculo
  (`radius` 7) que seja só **relva**, sem água nem vau a menos de 1 ladrilho, e com uma folga (`clear_margin` 2) **livre dos
  lugares fixos** (clareira, fogueira, tocas garantidas, lamaçal do javali, víbora, tartaruga, gafanhoto, raposa,
  trouxa) e do quadrado do Mapa de testes.
- **Jornadas antigas:** sem o bosque gravado, o lugar é escolhido ao carregar, evitando também todo ladrilho que a jornada
  tocou: o que foi coletado, caçado, esfolado, cortado ou quebrado, as trilhas examinadas, os marcadores do mapa, as pistas
  e a esteira onde você meditou. Se a área prevista estiver ocupada, o bosque vai para a próxima posição adequada.
- **Fixo para sempre:** o centro escolhido é gravado na jornada (`grove` no save). Ao sair da área, meditar, fechar e
  continuar, o bosque fica no mesmo lugar, mesmo que depois você mexa nos ladrilhos dele.
- **Como se reconhece:**
  - a **árvore antiga** (`ancient_tree`: o Salgueiro dos Anciãos) fica na borda voltada para onde você acorda;
  - há **flores de orvalho** brancas, azul-claras e rosadas, com o triplo da densidade na entrada. As gotas brilham mais de
    manhã;
  - o chão tem uma **relva mais verde e fria**;
  - no meio fica a **clareira de pastagem** (`pasture_radius` 3,2), sem árvores.
- **Árvores do anel:** usam as árvores aprovadas com a chave `habitats.orvalho` (Salgueiro do Arco Verde, da Nascente, do
  Remanso, da Lua Rosa, Pinheiro do Vento Leste e, desde 2026-12-01, os Pinheiros do Cume Baixo e do Cume Alto, as duas
  árvores do antigo Dois Cumes separadas). Nunca ficam a menos de `tree_spacing` (2,6) ladrilhos
  uma da outra, o que deixa espaço entre as copas para ver os filhotes. Há também alguns arbustos e pedras soltas. Todos
  são elementos normais: dá para cortar e quebrar.
- **Ao entrar:** o nome "Bosque do Orvalho" aparece uma vez, com uma dica, e fica uma pista no mapa.

### 3.2 A manada (composição, fixa por semente e lugar)

- **Tamanho:** `herd_min`–`herd_max` (7–13). **Machos com galhada:** `defenders_min`–`defenders_max` (2–3).
- **Filhotes:** `fawn_share` (35%) dos que não são machos, pelo menos `fawns_min` (1) e no máximo metade. O resto são
  fêmeas. Cada filhote segue uma fêmea.
- **Identidade:** cada integrante tem um id estável, `deer@x,y#i`, com o papel e o nível (4–6) fixos pela semente. Ao
  sair e voltar ao bloco, a manada se refaz igual: os mortos aparecem como carcaças, com as partes já retiradas guardadas.
- **Entre blocos:** a manada é um nó só. Se os cervos correm para outro bloco carregado, ela vai junto com esse bloco e não
  some na borda. Os cervos nunca entram em água funda, nem nos blocos ainda não carregados, porque o terreno é lido do
  gerador.

### 3.3 Calma: cada cervo no seu ritmo

- **Atividades:**
  - **pastar**, de focinho baixo, por `graze_seconds_min`–`max`;
  - **olhar**, de cabeça erguida, por `look_seconds_min`–`max`;
  - **passos** até outro tufo (`step_distance`, `walk_speed`).
- **Ritmo de cada um:** cada cervo sorteia os próprios tempos pela semente e pelo número do ciclo. Assim nunca levantam a
  cabeça nem mudam de direção todos no mesmo quadro, e o primeiro quadro já começa desencontrado.
- **Os machos** ficam na borda do grupo.
- **O filhote** pasta junto da mãe. Quando ela se afasta, ele **fica para trás** por `fawn_lag_seconds` (3 s) e depois
  **trota** até ela (`fawn_catch_speed`).
- **À noite** (21 h–5 h) a manada se deita na pastagem. Ainda percebe você, só que de mais perto.

### 3.4 Alerta (sinal) e retirada

- **Percepção:** cada cervo percebe você a `notice_still` 70, `notice_sneak` 110, `notice_walk` 190 ou `notice_loud` 250
  px, conforme você se move. **Pastando, só a 55%** (`grazing_notice_mult`): com Shift dá para chegar a cerca de 60 px de
  um cervo de focinho baixo.
- **O sinal:** cabeça alta, orelhas para a frente e a **cauda branca erguida**. O alerta passa de um cervo aos vizinhos a
  até `relay_radius` (90 px), com `relay_delay` (0,18 s) por salto: as cabeças sobem em onda.
- **A ação:** `alert_seconds` (0,8 s) depois do primeiro alerta, a manada corre. Um golpe em qualquer cervo, ou a luta
  ali perto, faz todos dispararem na hora.
- **A saída:** a manada testa `exit_directions` (16) direções que se afastam de você, cada uma por `exit_probe_tiles` (8)
  ladrilhos de terreno real:
  - a água funda encerra o caminho;
  - o lamaçal, a margem e o vau pesam contra;
  - troncos e pedras na linha também pesam contra.

  Ela foge pela direção mais livre. O ponto de encontro fica a `retreat_distance` (300 px) nessa direção, antes de
  qualquer água.
- **A fuga:**
  - as fêmeas correm (`flee_speed` 120 px/s; você anda a 105) e se espalham em volta do ponto de encontro;
  - os filhotes vão **nos calcanhares da mãe** (`fawn_speed` 112, são os últimos);
  - no caminho, contornam troncos, pedras e a beira da água e atravessam os arbustos, que se abrem e tremem.
- **Reunião:** o grupo está reunido quando todas as fêmeas e filhotes estão a `regroup_radius` (60 px) do ponto de
  encontro. Se alguém ficar preso atrás de um obstáculo, a reunião vale assim mesmo depois de um tempo razoável.

### 3.5 Os machos defensores

- **Postos**, sorteados pela proximidade com você quando a retirada começa:
  - o mais próximo faz o **bloqueio**: fica entre você e a manada, a `guard_gap` (46 px) do grupo;
  - o segundo guarda a **passagem**: fica a `pass_offset` (70 px) à frente do ponto de onde a manada saiu;
  - o terceiro, se houver, cobre a **retaguarda**: fica a `rear_offset` (34 px) atrás da fêmea mais próxima de você.
- **Firme:** no posto, de frente para você, cascos abertos, galhada meio baixa. Se você manter distância, ele só segura.
- **O aviso:** quando você chega a `threat_distance` (92 px) dele, ou do grupo que ele protege:
  - ele **raspa o casco**, levanta poeira e **abaixa a galhada toda** na sua direção (`warn_seconds` 0,9 s);
  - a cabeça acompanha você por 60% do aviso e depois **trava a direção**;
  - com `one_charger`, só um macho avisa por vez. A postura mostra qual vai avançar.
- **A investida:** ele corre em linha reta (`charge_speed` 200, `charge_distance` 120) e acerta uma vez no contato
  (`contact_damage` 2, mais 0,5 por nível acima de 4). Um tronco ou a água encerram a investida.
- **A abertura:** depois da investida, ele passa `recover_seconds` (1,4 s) de cabeça erguida, bufando vapor. Depois volta
  ao posto e só investe de novo após `charge_cooldown`.
- **Golpes:** durante o aviso e a investida, a **galhada desvia os golpes de frente**, com o mesmo empurrão e o mesmo som
  do couro do javali. Golpes pelos lados ou por trás entram. O Ki concentrado e o golpe reforçado quebram a investida; a
  Lâmina passa pela galhada com a fração de dano da T07.
- **Retirada:** quando o último filhote chega ao grupo, os machos ainda seguram o posto por `withdraw_delay` (1,2 s). Aí:
  - se o grupo está a mais de `safe_distance` (280 px) de você, os sobreviventes **interrompem a defesa e correm** para o
    grupo;
  - se você ainda está perto, a manada foge mais um trecho e os machos continuam na retaguarda.
- **Depois:**
  1. reunida e sem você por perto, a manada fica alerta por `calm_seconds` (8 s);
  2. então volta a pastar ali;
  3. depois de `return_home_seconds` (14 s), volta andando para a pastagem do bosque.

### 3.6 Rastros, arbustos e a leitura do Rastreamento

- **Pegadas:**
  - o adulto deixa um **casco fendido**, dois traços finos, a cada `track_spacing` (18 px);
  - o filhote deixa marcas **menores**, a cada `fawn_track_spacing` (12 px);
  - o macho no posto deixa um par **fundo e aberto**, mais escuro, com as unhas cravadas, **cada vez que se vira** para
    encarar você. Por isso a trilha dele muda de direção onde ele parou para defender.
- **Exame com E:**

  | Grau de Rastreamento | O que se lê |
  |---|---|
  | 0 | qual animal e para onde vai |
  | Iniciante | também a distância |
  | Adepto | se é fêmea, filhote ou macho, o nível e a composição da manada (quantos cervos, machos com galhada e filhotes) |
  | Mestre | numa pegada funda: "a trilha deste macho vira de volta: ele parou e se virou para enfrentar quem vinha, enquanto as fêmeas seguiram para (direção)". Nas outras: que a manada fugiu em grupo e para onde |

- **Arbustos:** abrem e tremem com a passagem dos cervos, como na T08d.

### 3.7 Materiais (decisão do criador, pedido da T08e)

| Carcaça | Partes (uma vez cada) |
|---|---|
| Fêmea | Couro Macio (Esfolar, por grau) e Carne de Cervo (Preparo de Caça) |
| Filhote | couro um grau abaixo (Couro Macio Rasgado até Iniciante) e Carne de Cervo |
| Macho | Couro Macio, Carne de Cervo e **Chifre de Cervo** (com lâmina, Preparo de Caça) |
| Cervo de Cristal | Couro Macio, Carne de Cervo e **Chifre de Cristal** no lugar do chifre comum: sai inteiro com Esfolar Adepto, ou com Iniciante guiando o Ki com K; com menos, trinca em **Lascas de Cristal** |

- **Graus do Couro Macio:** Rasgado (Bruto), Macio (Iniciante) e Intacto (Adepto e Mestre).
- **Assar:** a Carne de Cervo assa na fogueira (`assar_cervo`) e recupera 30 de vigor.
- **Tendão:** a sorte do tendão vale para os cervos.
- **Na bolsa:** a ficha de cada material diz como obtê-lo (`onde`).

### 3.8 Variante rara: o Cervo de Cristal

- **Sorteio:** 1% por manada elegível (`rare_chance` 0,01). É **um único sorteio para a manada**, fixo pela semente e pelo
  lugar. Se der raro, um segundo sorteio fixo escolhe um **adulto** (fêmea ou macho) para carregar a variante. Uma manada
  grande tem a mesma chance de raro que uma pequena. A identidade se mantém ao sair da área, meditar, fechar e continuar.
- **Como se reconhece:** pela silhueta da **galhada translúcida** (azul-gelo, borda ciano) com um **Ki suave** dentro dela.
  Uma fêmea escolhida ganha dois espetos curtos de cristal.
- **A pista ao entardecer:** entre 17 h e 20 h 30, se você **ficar parado** por `still_reveal_seconds` (1,5 s) com ele à
  vista, o Ki fica mais forte e sobe em **fios** das pontas. Recompensa quem para para observar.
- **Descoberta (decisão do criador, opção A, 2026-11-30):** ao chegar a `discover_radius` (90 px) dele pela primeira vez,
  você ganha uma página "Cervo de Cristal" no Livro e `discover_xp` (15), uma única vez por jornada (feito com a T08f).

## 4. Formulas

- `tamanho = herd_min + piso(sorteio(semente, manada, 21) × (herd_max − herd_min + 1))`.
- `machos = min(tamanho − 3, defenders_min + piso(sorteio(…, 22) × (defenders_max − defenders_min + 1)))`.
- `filhotes = limitar(arredondar((tamanho − machos) × fawn_share), min(fawns_min, resto/2), resto/2)`. As fêmeas são o
  resto.
- `raro = sorteio(semente, manada, 31) < rare_chance`. O adulto escolhido é `adultos[piso(sorteio(…, 32) × nº adultos)]`.
  Medido em 2000 sementes: 17 manadas raras, cerca de 0,85%, perto de 1%.
- **Percepção:** `distância = notice[movimento] × (pastando ? 0,55 : 1) × (deitado ? 0,6 : 1)`.
- **Alerta em onda:** `alerta(vizinho) = min(alerta(vizinho), alerta(cervo) + relay_delay)` para vizinhos a até
  `relay_radius`.
- **Saída:** `pontuação = 1,6 × afastamento + 1,2 × alcance/sonda − 0,6 × lentidão − 0,35 × bloqueio`.
  `ponto de encontro = centro + direção × min(retreat_distance, alcance − 20)`.
- **Vida:** `health_* + health_per_level × (nível − 4)` (fêmea 4, filhote 2, macho 6, +1 por nível).
- **Dano da investida:** `contact_damage + piso(0,5 × (nível − 4))`.
- **XP da caça:** `hunt_per_level.deer` (10) × nível, com o multiplicador de nível da T07.

## 5. Edge Cases

- **Mundo sem lugar para o bosque** (nenhum círculo livre entre 22 e 40 ladrilhos): não há bosque nem manada. A busca
  testa 24 ângulos × 10 distâncias.
- **Jornada antiga com marcas espalhadas:** o bosque desvia de cada ladrilho tocado. Depois de gravado, não muda mais.
- **Todos os machos mortos:** a manada foge e se reúne sem defensores.
- **Mãe morta:** o filhote corre para o ponto de encontro sozinho.
- **Bloqueio morto:** os outros machos herdam os postos, começando pelo bloqueio.
- **A manada encurralada pela água:** a saída descarta direções com água. Se todas forem ruins, foge pela menos ruim e o
  ponto de encontro recua até chão firme.
- **Preso atrás de troncos:** cada cervo contorna o obstáculo testando desvios de 30° a 120°. Se não houver saída, a
  reunião vale depois de `retreat_distance / fawn_speed × 2,5 + 3` segundos.
- **Você continua perseguindo:** a manada foge trecho após trecho e os machos seguem na retaguarda.
- **Meditar com um macho investindo** a menos de 200 px não é permitido, como com o javali.

## 6. Dependencies

- **T07:** a linguagem de combate (aviso, ativo, recuperação), o foco, a barra junto ao animal, as pegadas frescas e o
  exame.
- **T08d:** os arbustos que tremem.
- **T18:** a lâmina na mão.
- **Gerador da Planície** (`PlainsGenerator.Grove.cs`), **save** (`SaveData.Grove`) e **elementos**
  (`habitats.orvalho`).
- **T08f (lobos, feito).** Ao entardecer e à noite, a alcateia caça a manada, de preferência os filhotes e os atrasados.
  A manada vê o lobo caçador como ameaça e os machos investem contra ele (`design/gdd/fauna-lobo.md` §3.7).
- **Futuro: T08g (falcão).** O falcão desce sobre os filhotes no campo aberto.

## 7. Tuning Knobs

- **Tudo em `plains_cervo.json`.** Cada chave está explicada no `_doc`. Os principais:
  - composição: `herd_min`/`max`, `defenders_min`/`max`, `fawn_share`;
  - alerta e fuga: `notice_*`, `grazing_notice_mult`, `relay_*`, `retreat_distance`, `regroup_radius`;
  - defesa: `safe_distance`, `withdraw_delay`, `threat_distance`, `warn_seconds`, `charge_*`, `recover_seconds`;
  - raro: `rare_chance`, `dusk_*`, `still_reveal_seconds`;
  - forma do desenho: `shape`.
- **O bosque:** `plains_worldgen.json` → `grove`.
- **Que árvores o bosque tem:** `habitats.orvalho` nos arquivos de `assets/data/elements/arvores/`.
- **Ao vivo:** Inspeção → F → 7. ↑↓ escolhe, ←→ muda e **S** grava 18 números.

## 8. Acceptance Criteria

1. Nas sementes 20261126 e 777, o bosque existe:
   - um círculo de relva com a árvore antiga na borda voltada à clareira, flores de orvalho e uma clareira de pastagem;
   - uma manada de 7 a 13 cervos, com 2 ou 3 machos (20261126: 12 cervos com 3 machos, 6 fêmeas e 3 filhotes; 777: 12
     cervos com 2 machos, 6 fêmeas e 4 filhotes).
2. Ao carregar uma jornada antiga, o bosque não cobre nenhum ladrilho que ela tocou e fica gravado no save seguinte.
3. Parado ou com Shift, dá para observar a manada pastando sem alertá-la a mais de 60 px de um cervo de focinho baixo.
   Andando, o alerta começa a até 190 px.
4. O alerta sobe em onda: cabeças erguidas em momentos diferentes. A manada corre 0,8 s depois do primeiro alerta.
5. As fêmeas fogem para uma saída sem água e contornam troncos e pedras. Os filhotes vão atrás da mãe. A manada se reúne do
   outro lado, também depois de cruzar a borda de um bloco.
6. Os machos ocupam bloqueio, passagem e retaguarda, e dá para ver qual vai avançar (aviso: casco raspando, galhada baixa).
   A investida acerta uma vez no contato e a recuperação aceita dano. A galhada desvia golpes de frente durante o aviso e a
   investida.
7. Quando o último filhote chega ao grupo e a manada está a 280 px, os machos interrompem a defesa e recuam.
8. O Cervo de Cristal aparece em cerca de 1% das manadas (um sorteio por manada), no mesmo adulto ao continuar. Ao
   entardecer, parado, o Ki sobe em fios.
9. Couro (por grau), carne, chifre do macho e Chifre de Cristal ou lascas saem uma vez por carcaça e persistem.
10. As pegadas do filhote são menores e as do macho no posto são fundas e viram com ele. O Rastreamento Mestre lê a virada.

*Situação: implementado e compilado. Testes aguardam solicitação do criador.*
