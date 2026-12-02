# Fauna — Lobos em alcateia, Lobo Alfa, Alfa Carmesim e a Encosta Cinzenta (T08f)

*Criado em 2026-11-30 com a T08f. É a fonte única das decisões da espécie e do território. A T08 aponta para cá.
Prancha: `user-docs/relatorios/2026-11-30-t08f-prancha-lobos.html`.
Valores:
- `assets/data/plains/plains_lobo.json`: alcateia, percepção, cerco, bote, recuo, noite, caça aos cervos, raro e forma;
- `plains_worldgen.json` → `wolf_den`: o território;
- `plains_progression.json`: `creatures.wolf` e `wolf_alpha`, `hides.wolf*` e `bones`;
- `plains_items.json`: os materiais;
- `plains_fauna.json`: `threat_mark` e `hit_knockback_px`.*

## 1. Overview

A **Encosta Cinzenta** é o território da alcateia, um por mundo, escolhido pela semente: uma encosta de terra cinza e pedras,
com poucos pinheiros, longe da fogueira. A entrada tem **ossadas antigas**, **marcas de garra** numa pedra e num tronco e
uma **trilha de pegadas** entrando. Na toca vivem **5 a 9 lobos**: um **Lobo Alfa**, maior e mais encorpado, e lobos comuns
de pelagem **negra** ou **cinza-prateada**.

Calmos, os lobos descansam deitados, patrulham a borda e farejam o chão. Quando um deles percebe você, ele se levanta, o
**Alfa uiva** e a alcateia **cerca** você. Cada lobo ocupa um lugar no anel. Um por vez se **agacha com um `!` vermelho** e
dá o bote. Os outros **fintam** para distrair, e o Alfa conduz um bote mais pesado a cada poucos.

Depois de perdas, a alcateia **recua**, com o Alfa entre você e os outros, e ele é o **último a sair**. Ao entardecer e à
noite, a alcateia **caça a manada do Bosque do Orvalho**, e os machos defendem a retirada contra os lobos. Em 1% das
alcateias, o Alfa é o **Alfa Carmesim**.

## 2. Player Fantasy

"Chego de mansinho e vejo os lobos deitados entre as pedras. Um levanta a cabeça, o Alfa uiva, e de repente estou no meio de
um anel. Leio qual deles se agacha com o `!`, saio da linha ou aparo, e acerto o que passou reto. Quando a alcateia cede,
o Alfa fica por último, me encarando, até os outros sumirem."

## 3. Detailed Rules

### 3.1 A Encosta Cinzenta

- **Lugar:** um por mundo, a `distance_min` 30 a `distance_max` 54 ladrilhos de onde você acorda.
  - A busca começa no ângulo preferido (`angle` 250°, noroeste, ±25° pela semente) e alterna de 15° em 15°.
  - O círculo (`radius` 6) precisa ser de relva ou de capim de arbustos, sem água a menos de 1 ladrilho.
  - A folga em volta (`clear_margin` 2) precisa estar livre dos lugares fixos.
  - O território fica longe do **Bosque do Orvalho**: o raio do bosque, mais o raio do território, mais a folga, mais 3 ladrilhos.
- **Jornadas antigas:** o lugar é escolhido ao carregar, desviando de tudo o que a jornada tocou (a mesma regra do bosque).
  Depois fica gravado no save (`wolf_den`).
- **O que o território tem:**
  - chão de **terra cinza** com pedrinhas e capim seco;
  - **pedras** (`rock_chance`; a chave `habitats.encosta` decide quais rochas, inclusive as de ferro e quartzo, que se mineram);
  - **pinheiros** espaçados (`tree_chance`; `habitats.encosta` nos pinheiros);
  - **ossadas** (`bones_chance`, o triplo na entrada).
- **Na entrada** (o lado voltado à clareira):
  - uma pedra com **marcas de garra**;
  - ossadas;
  - uma **trilha de pegadas de lobo** que entra (`trail_tiles` 6);
  - os pinheiros perto da entrada também têm garras.
- **Ao entrar:** o nome "Encosta Cinzenta" aparece uma vez e fica uma pista no mapa.

### 3.2 A alcateia

- **Composição:**
  - `pack_min`–`pack_max` (5–9) lobos, fixos pela semente e pelo lugar;
  - o índice 0 é o **Alfa**;
  - os comuns são **negros** (`black_share` 50%) ou **cinzentos**;
  - ids estáveis: `wolf@x,y#i`.
- **Níveis:** lobo 5–8 (`creatures.wolf`), Alfa 8–10 (`creatures.wolf_alpha`).
- **Vida:** lobo 5, Alfa 10; +1 (Alfa +2) por nível acima do mínimo.
- **Entre blocos:** a alcateia é um nó só e passa para o bloco onde os lobos estão, como a manada. Os lobos nunca entram em
  água funda, porque o terreno é lido do gerador.

### 3.3 Calma e percepção

- **Atividades:** cada lobo tem o próprio ritmo, sorteado:
  - **deitado** (`rest_seconds_min`–`max`); o Alfa fica deitado na toca a maior parte do tempo;
  - **patrulhando** a borda do território (`patrol_speed`);
  - **farejando** o chão.
- **Percepção:** `notice_still` 60, `sneak` 100, `walk` 200, `loud` 260 px.
  - **Deitado, só a 60%**: com Shift dá para observar de uns 60 px.
  - **À noite, ×1,25.**
- **O alerta:** o lobo se levanta com as orelhas em pé e passa o alerta aos outros. Depois de `alert_seconds` (0,7 s) o Alfa
  **uiva** (`howl_seconds` 1,2 s).
  - O uivo chama todos para o cerco.
  - Por `howl_buff_seconds` (8 s), o intervalo entre botes cai para 60%.
- **Golpes:** um golpe em qualquer lobo faz a alcateia atacar na hora.

### 3.4 Cerco, fintas, bote e a liderança do Alfa

- **O anel:** os lobos comuns se espalham num anel em volta de você (`circle_radius` 72 px), cada um no seu lugar, e o anel
  gira (`orbit_degrees` 22°/s). O Alfa fica mais longe (`alpha_circle_mult` 1,3).
- **Quem morde:** um lobo por vez (`max_biters` 1, a regra do começo da área), o mais perto que esteja pronto.
- **O aviso:** o lobo **se agacha**, eriça o pelo, deita as orelhas e mostra o dente, com o **`!` vermelho** sobre ele
  (`tell_seconds` 0,55 s). A cabeça segue você por 70% do aviso e depois a direção **trava**.
- **O bote:** em linha reta (`lunge_speed` 230, `lunge_distance` 84). Morde uma vez no contato: 1,5 o lobo, 3 o Alfa, mais
  0,5 por nível. Depois passa reto.
- **A abertura:** depois do bote, o lobo fica desequilibrado por `recover_seconds` (0,9 s), a hora de acertar. Um tronco
  no caminho também encerra o bote.
- **O Aparo (U):** de frente, segura a mordida. O lobo é jogado para trás (`parry_push`) e fica aberto mais
  `parry_recover_bonus`.
- **Fintas:** enquanto um morde, os outros dão avanços curtos e recuam (`feint_*`). Fintas não mordem.
- **O Alfa:** a cada `alpha_attack_every` (3) botes, o bote é dele, mais pesado. Com o **Modo de assistência**, a linha do
  bote, o corredor do avanço e o arco da abertura aparecem; a barra de vida aparece junto ao lobo que ameaça.
- **Desistência:** se você se afastar mais que `leash_radius` (560 px) da toca, a alcateia desiste e volta.

### 3.5 Recuo

- **Quando:** a alcateia recua ao perder `retreat_losses` (40%) dos lobos, ou quando a vida somada cai abaixo de
  `retreat_health` (45%), ou quando **o Alfa cai**.
- **Como:**
  - os comuns fogem para longe de você, para chão firme (`retreat_distance` 360);
  - o Alfa fica **entre você e eles**, encarando, por `alpha_cover_seconds` (2,2 s) ou até os outros se afastarem;
  - então ele recua **por último**.
- **Depois:** reagrupam e voltam à toca (`regroup_seconds`). **Uma alcateia vencida não volta para mais**: se você chegar
  de novo, ela recua.

### 3.6 A noite (decisão 3: B, confirmada pelo criador em 2026-11-30)

A alcateia existe a qualquer hora e fica **mais agressiva à noite**, das 19 h 30 às 5 h 30: percebe você de mais longe
(×1,25) e ataca com mais frequência (intervalo ×0,7). As outras opções da decisão estão na T08: só à noite (A) ou ignorar
o horário (C).

### 3.7 A caça aos cervos (ligação da T08e)

- **Quando:** ao entardecer e à noite (18 h–6 h), descansada (`hunt_rest_seconds` 120), se houver cervos a até
  `deer_hunt_range` (1800 px) da toca.
- **O cerco:** a alcateia corre até a manada, forma o anel em volta dela (`deer_circle_radius` 96) e morde **os filhotes, as
  fêmeas e os atrasados**, nunca os machos (`deer_bite_damage`).
- **A manada:** vê o lobo caçador mais próximo como a ameaça (como se fosse você, correndo e lutando). O alerta dispara e
  as fêmeas fogem. Os machos ocupam bloqueio, passagem e retaguarda e **investem contra o lobo** (o dano da galhada vai no
  lobo).
- **Com uma presa:** a alcateia come (`feed_seconds`, agora 60: ver §3.12) e volta. Desiste depois de `hunt_give_up_seconds` (40).
- **Você tem prioridade:** se a alcateia perceber você durante a caça, troca de alvo.
- **O cervo morto pelos lobos** não dá XP de caça. A carcaça fica para quem chegar.

### 3.8 O Alfa Carmesim

- **Sorteio:** 1% por alcateia (`rare_chance`; 28 em 2000 sementes). É **um sorteio para o grupo**, fixo pela semente e
  pelo lugar. O Alfa carrega a variante. A identidade se mantém ao sair, meditar e continuar.
- **Visual:** pelagem quase negra com **listras carmesim** naturais no dorso e no focinho e **olhos vermelho-vivo**. O Alfa
  comum tem só um leve pigmento ferrugem no peito.
- **Mais forte:** vida ×1,4, mordida ×1,3, intervalo ×0,8.
- **Materiais:**
  - **Couro Rúnico**, que pede Esfolar **Adepto**, ou Iniciante guiando o Ki com K; com menos, as runas se rompem e sai
    Couro Resistente;
  - **Presa Sangrenta**, no lugar das presas.

### 3.9 Materiais

| Carcaça | Partes (uma vez cada) |
|---|---|
| Lobo | **Couro Resistente** (Esfolar: Rasgado, Resistente ou Intacto), **Carne de Lobo** (assa e dá 26 de vigor) e **Presas de Lobo** (com lâmina, Preparo de Caça) |
| Alfa | o mesmo; as presas saem em dois pares |
| Alfa Carmesim | Couro Rúnico (ou Resistente), Carne e **Presa Sangrenta** |

O tendão de sorte e os **ossos** (veja 3.11) também saem dos lobos. Na bolsa, a ficha de cada material diz como obtê-lo.

### 3.10 Rastros

- **As pegadas:** o lobo deixa **quatro dedos com garras e uma almofada**, mais largas que as da raposa. O **Alfa** deixa
  pegadas maiores e mais escuras.
- **O exame (E) pelo Rastreamento:**

  | Grau | O que se lê |
  |---|---|
  | Adepto | o nível e o tamanho da alcateia (e se o Alfa tem as manchas vermelhas) |
  | Mestre | as pegadas deixadas **no anel**: "a alcateia cercou alguém aqui, cada lobo no seu lugar do anel"; ou as trilhas juntas fugindo em linha, com o Alfa por último |

- **A trilha da entrada** do território é antiga e permanente.

### 3.11 Decisões pequenas fechadas com a T08f (criador, 2026-11-30)

- **`!` vermelho:** aparece sobre o javali, o cervo macho e o lobo durante o aviso do ataque. Desliga em
  `plains_fauna.json` → `threat_mark`. O desenho fica em `AmeacaArt.cs`.
- **Empurrão:** um corte que acerta empurra o animal 5 px para trás (`hit_knockback_px`). Não empurra quem está com a
  guarda (javali ou macho investindo) nem a tartaruga.
- **Ossos:** o javali, os cervos adultos e os lobos dão **Ossos** junto com a carne, a partir do Preparo de Caça Iniciante
  (`bones`). Na fabricação, 1 Ossos vira 2 **Agulhas de Osso**. Os arcos curtos ficam para quando houver arma de longe.
- **Descoberta do Cervo de Cristal (T08e, opção A):** ao chegar a `discover_radius` (90 px) dele pela primeira vez, você
  ganha uma página "Cervo de Cristal" no Livro e `discover_xp` (15), uma vez por jornada.

### 3.12 Território de caça, presas e filhotes (pedido do criador 2026-12-02)

> "lobos caçam durante a noite se o jogador entra no território deles; eles não param de atacar até que ele mate os lobos ou
> que ele saia do território dele. lobos também caçam outros animais que entram em seu território e o devoram; leva 1 min esse
> devorar; eles se reúnem na presa e comem; se o jogador entrar no território ele para de comer para o atacar. alcateias com
> filhotes dão mais dano, e se o jogador matar os lobos antes de eles devorarem a presa ele pode pegar os recursos da presa."

- **Território de caça:** um círculo de `hunt_territory_radius` (320 px) em volta da toca, maior que o território onde
  descansam (`territory_radius` 150).
- **À noite** (`night_from`–`night_to`), o jogador dentro do território de caça é caçado **na hora**, sem precisar ser
  percebido. Com `night_no_retreat` (true), a alcateia **não recua por perdas** enquanto ele estiver dentro: ataca até
  morrerem todos os adultos ou até ele sair do território; aí volta para a toca. De dia, tudo como antes (percepção, recuo,
  coleira).
- **Presas:** qualquer animal de `prey_kinds` (coelho, javali, raposa, faisão, cervo) que entra no território de caça vira
  presa, **a qualquer hora**, se a alcateia estiver descansada (`hunt_rest_seconds`). A caça aos cervos no alcance
  (`deer_hunt_range`) ao entardecer continua como em §3.7. A alcateia cerca o animal mais perto (`prey_circle_radius` 56) e
  morde (`prey_bite_damage`; o Alfa ×1,5). Durante a caça o animal é seguido até `leash_radius` da toca. Os machos de
  galhada nunca são mordidos.
- **A presa morta** deixa a carcaça normal dela, com as partes normais, e não dá XP de caça ao jogador.
- **Comer:** a alcateia se reúne em volta da carcaça e come por `feed_seconds` (60 s). O relógio só anda com algum lobo a
  até `feed_reach` da carcaça. A carcaça perde as partes aos poucos (proporcional ao tempo); no fim fica **consumida**: todas
  as partes marcadas como tiradas, ela some e nunca volta.
- **Interrupção:** se o jogador entra no território de caça, ou chega a `feed_guard_radius` (160 px) da carcaça, a alcateia
  para de comer e ataca (a qualquer hora). Saindo, ela volta à carcaça quando não houver ninguém perto. De dia, uma alcateia
  já vencida recua em vez de atacar e abandona a carcaça.
- **Recursos da presa:** se o jogador matar ou espantar os lobos antes do fim, a carcaça fica com o que sobrou, e ele tira as
  partes como sempre (E, ou K com Ki).
- **Filhotes:** uma alcateia tem filhotes com chance `pup_chance` (35%), de `pups_min` a `pups_max` (1–3), fixo pela semente e
  pelo lugar. Eles ficam a até `pup_den_radius` da toca, deitados ou brincando em corridinhas, e nunca lutam; quando a
  alcateia luta, encolhem-se no lugar deles. São um lobo pequeno e redondo (cabeça grande, focinho curto, pelagem
  marrom-acinzentada; `shape.filhote` e o topo do `LoboArt.cs`).
- **Alcateia com filhotes:** enquanto algum filhote vive, a mordida dos adultos no jogador vale ×`pup_damage_mult` (1,3) e o
  foco mostra "Protegendo filhotes".
- **Filhote abatido:** aguenta `pup_health` (2) golpes, chama a alcateia como qualquer lobo ferido e deixa uma carcaça
  pequena só com carne (Carne de Lobo). A morte fica gravada como a dos adultos (o id é `wolf@x,y#i`, depois dos adultos).
- **Não é gravado:** o progresso da refeição em andamento. Se o bloco descarregar, a carcaça fica com o que sobrou.

## 4. Formulas

- `tamanho = pack_min + piso(sorteio(semente, alcateia, 51) × (pack_max − pack_min + 1))`.
- `carmesim = sorteio(…, 52) < rare_chance`.
- **Pelagem do lobo i:** `sorteio(…#i, 61) < black_share`.
- **Percepção:** `notice[movimento] × (deitado ? 0,6 : 1) × (noite ? 1,25 : 1)`.
- **Intervalo entre botes:** `attack_cooldown × (uivo ? 0,6 : 1) × (noite ? 0,7 : 1) × (Carmesim ? 0,8 : 1)`.
- **Mordida:** `(bite_damage (lobo) ou alpha_bite_damage × (Carmesim ? 1,3 : 1)) × (filhote vivo ? pup_damage_mult : 1)`, mais `piso(0,5 × (nível − mínimo))`. Ex.: lobo Nv 5 com filhotes: 1,5 × 1,3 = 1,95.
- **Filhotes:** `sorteio(…, 53) < pup_chance` → `pups_min + piso(sorteio(…, 54) × (pups_max − pups_min + 1))`.
- **Partes que sobram na refeição:** `teto(partes_totais × (1 − tempo_comendo / feed_seconds))`; um javali (3 partes) com 30 s comidos fica com 2.
- **Território de caça:** `distância(jogador, toca) ≤ hunt_territory_radius`, ou, com uma refeição, `distância(jogador, carcaça) ≤ feed_guard_radius`.
- **Recuo:** `mortos ≥ teto(n × retreat_losses)` ou `vida somada ≤ vida máxima × retreat_health` ou o Alfa caído.
- **Lugar no anel:** `alvo + direção(órbita + 2π·i/n) × circle_radius × (Alfa ? 1,3 : 1)`.

## 5. Edge Cases

- **Sem lugar para o território:** não há alcateia (24 ângulos × 13 distâncias testados).
- **O Alfa morto primeiro:** a alcateia recua na hora, sem cobertura.
- **Só o Alfa vivo:** ele recua sem ficar para cobrir.
- **Bote contra um tronco:** termina ali, com o lobo desequilibrado.
- **A manada fora do alcance ou fora de hora:** não há caça. Os lobos e os cervos precisam estar em blocos carregados (o
  raio carregado cobre o caminho entre os dois nas sementes de referência).
- **Você fugiu para longe da toca:** a alcateia desiste e volta.
- **Uma alcateia vencida:** sempre recua de você até o fim da sessão — de dia. À noite, dentro do território de caça, ela ataca até o fim (§3.12).
- **Caça à noite iniciada fora do território:** segue as regras do dia (recuo, coleira) até o jogador entrar no território de caça.
- **O jogador tira todas as partes da carcaça enquanto os lobos lutam:** a refeição acaba; eles não voltam a ela.
- **A presa foge do território (coelho na toca, faisão voando):** a alcateia desiste depois de `hunt_give_up_seconds` e descansa.
- **Todos os adultos mortos:** os filhotes ficam na toca, sozinhos, deitados ou brincando.

## 6. Dependencies

- **T07:** foco, barra, assistência, pegadas e exame.
- **T08c:** o Aparo.
- **T08e:** a manada e os machos defensores (a manada recebe a ameaça do lobo).
- **T08d:** os arbustos que tremem.
- **Gerador** (`PlainsGenerator.WolfDen.cs`), **save** (`SaveData.WolfDen`) e **elementos** (`habitats.encosta`).
- **Futuro:** a T08g (falcão) e a T08i (Rastreamento grau 3: sentir o Ki do Alfa Carmesim por perto).

## 7. Tuning Knobs

- **Tudo em `plains_lobo.json`**, cada chave explicada no `_doc`.
- **Ao vivo:** Inspeção → F → 8. ↑↓ escolhe, ←→ muda e S grava 18 números.
- **O território:** `plains_worldgen.json` → `wolf_den`.
- **O `!` e o empurrão:** `plains_fauna.json`.
- **Os ossos:** `plains_progression.json` → `bones`.
- **Pedido 2026-12-02:** `hunt_territory_radius` (200–480), `night_no_retreat`, `prey_kinds`, `prey_bite_damage` (1–3), `prey_circle_radius` (40–90), `feed_seconds` (20–120), `feed_guard_radius` (80–240), `feed_reach`, `pup_chance` (0–1), `pups_min`/`pups_max`, `pup_health` (1–4), `pup_damage_mult` (1–1,6), `pup_den_radius`, `pup_speed`, `pup_rest_seconds_min/max`, `body_radius_pup`, `shape.filhote` (0,45–0,75). O filhote em `plains_progression.json` → `creatures.wolf_pup` e `xp.hunt_per_level.wolf_pup`.

## 8. Acceptance Criteria

1. **Sementes de referência:**
   - **20261126:** a Encosta Cinzenta a noroeste, a cerca de 30 ladrilhos da fogueira; alcateia de 8 (o Alfa, 3 negros, 4
     cinzentos); 19 pedras, 4 pinheiros, 8 ossadas, 2 marcas de garra e uma trilha de 10 pegadas na entrada;
   - **777:** alcateia de 7.
2. Com Shift, dá para observar os lobos deitados a uns 60 px sem alertá-los. Andando, o alerta vem a 200 px.
3. O Alfa uiva depois do alerta. Os lobos se espalham num anel, só um morde por vez, com o `!` e a postura baixa antes do
   bote, e os outros fintam.
4. O bote acerta uma vez. O Aparo de frente segura a mordida. A recuperação é a abertura.
5. Com 40% de perdas, 45% da vida ou o Alfa morto, a alcateia recua e o Alfa sai por último.
6. Ao entardecer, com a manada no alcance, os lobos cercam os cervos e mordem filhotes ou fêmeas. Os machos investem contra
   os lobos.
7. O Alfa Carmesim aparece em cerca de 1% das alcateias, sempre o mesmo ao continuar. Couro Rúnico só sai com Esfolar
   Adepto (ou Iniciante + Ki).
8. Couro por grau, carne, presas, ossos e as partes raras saem uma vez por carcaça e persistem.
9. As pegadas do Alfa são maiores. O Rastreamento Mestre lê o anel.
10. (2026-12-02) À noite, ao passar a 320 px da toca, a alcateia ataca sem alerta; matando lobos ela não recua; saindo dos 320 px ela volta para a toca. De dia, nada muda.
11. (2026-12-02) Um coelho, javali, raposa, faisão ou cervo (não macho) que entra nos 320 px é cercado e mordido a qualquer hora; morto, a alcateia se reúne e come por 60 s; a carcaça perde partes aos poucos e some no fim, sem voltar ao recarregar.
12. (2026-12-02) Entrando no território enquanto comem, eles param e atacam. Matando ou espantando os lobos antes do fim, as partes que sobraram saem com E.
13. (2026-12-02) Uma alcateia com filhotes (sempre a mesma por semente) mostra 1–3 filhotes pequenos junto à toca, que não lutam; o foco dos adultos diz "Protegendo filhotes" e a mordida no jogador tira ×1,3. Um filhote morto deixa carne e continua morto ao continuar.

*Situação: Implementado e compilado. Testes aguardam solicitação do criador.*
