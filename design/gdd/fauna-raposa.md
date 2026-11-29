# Fauna — Raposa Ruiva e a caça ao coelho (T08d)

*Criado em 2026-11-30 com a T08d. É a fonte única das decisões da espécie; a T08 (`user-docs/tasks/T08-fauna-expandida-chefes.md`)
aponta para cá. Prancha de criação: `user-docs/relatorios/2026-11-30-t08d-prancha-raposa.html`. Valores em
`assets/data/plains/plains_raposa.json`, `plains_worldgen.json` (`fox_*`) e `plains_fauna.json` (`track_spacing_fox`).*

## 1. Overview

Ao amanhecer e ao entardecer, uma raposa ruiva fica na borda entre o campo aberto, as tocas e os arbustos. Ela **escuta**,
**se orienta** para um coelho de verdade, **espreita** baixa e devagar e **persegue**. O coelho a ouve como ouve o jogador
e corre para a toca. Três desfechos: o coelho chega primeiro (ela **freia** na entrada, fareja e desiste), ela o
**alcança** em campo aberto (captura no contato, uma vez), ou o jogador **interrompe** (ela foge em zigue-zague para um
arbusto, e o coelho escapa). Ela evita o combate com o jogador.

## 2. Player Fantasy

"Parado na borda dos arbustos, vejo a ponta de uma cauda; fico quieto e assisto à caçada — ou chego de mansinho, ou corro
e espanto a raposa."

## 3. Detailed Rules

### 3.1 Onde, quando, quantas

- **Toca:** um ladrilho de capim aberto ao lado dos arbustos (`NearBushes`), a pelo menos `fox_min_start_tiles` (10) da
  clareira, sorteio próprio `fox_chance` (1,5%). Entre candidatas a menos de `fox_spacing_tiles` (10) ladrilhos, fica só a de
  maior sorteio: as raposas ficam poucas e afastadas. Tudo vem só da semente, igual em qualquer bloco.
- **Garantida:** uma toca entre os dois arbustos dos Campos das Tocas e uma toca de coelho 4 ladrilhos ao norte dela, para
  a caçada (ladrilhos fixos novos; numa jornada antiga, o objeto sorteado que estivesse neles dá lugar a eles).
- **Horários:** amanhecer (5 h–8 h 30) e entardecer (17 h–20 h 30). Fora deles dorme enrolada na toca e foge se você chegar
  muito perto. A Prateada fica ativa também à noite.
- **Nível:** 2–4 (`creatures.fox`).
- **Os coelhos da clareira ficam na jornada:** ela nunca caça os coelhos das tocas garantidas do começo
  (`spare_start_rabbits`).

### 3.2 Comportamento (sinal → ação → desfecho)

| Estado | O que se vê | Sai quando |
|---|---|---|
| Sentada | sentada, cauda nas patas, orelhas girando | um coelho visível a `prey_sense` (170 px), dentro do território (220 px) |
| Escuta | orelhas viradas para o coelho | `listen_seconds` (0,9 s) |
| Orienta | levanta, focinho para ele | `orient_seconds` (0,6 s) |
| Espreita | baixa, devagar (26 px/s), cauda reta | a `chase_at` (54 px) ou se o coelho dispara → persegue |
| Persegue | esticada (150 px/s), a cauda marca cada virada | captura a `catch_radius` (8 px); coelho na toca → freia; passou de `chase_give_up_seconds` (3,5 s) ou abriu `chase_give_up_distance` (190 px) → fareja |
| Freia | patas da frente travadas, poeira | `brake_seconds` (0,5 s) → fareja a entrada |
| Fareja | focinho no chão no último ponto | `sniff_seconds` (2,5 s) → volta ao território |
| Come | cabeça baixa sobre a presa | `feed_seconds` (8 s) |
| Observa | em pé, olhando você | você chegou a `notice_*` (parado 60, Shift 90, andando 150, lutando 200 px) |
| Foge | cauda baixa, orelhas para trás, zigue-zague (35° a cada 0,35 s) para um arbusto a até 160 px | você continuou chegando, ficou a `flee_at` (85 px), ou fez barulho de luta dentro do alcance |

- **O coelho percebe a raposa** pelo mesmo alerta que já tem para o jogador: espreitando só a `rabbit_hear_stalk` (24 px),
  correndo a `rabbit_hear_chase` (120 px). Ele ergue as orelhas, dispara em dois trechos e mergulha na toca.
- **Uma presa por vez, a mais próxima**, escolhida ao escutar e mantida até o desfecho; o focinho, as orelhas e (na
  assistência) uma linha tracejada apontam para ela.
- **Desvia** de troncos e pedras (tenta 35°, 70° e 105° para cada lado) e **atravessa arbustos**.
- **Captura:** o coelho morre uma vez; o mundo o marca como morto e deixa **uma** carcaça (pele e carne, como sempre). Sem XP
  de caça para o jogador. Ao cruzar a borda de um bloco, o resultado se mantém.

### 3.3 O que a paisagem conta

- **Arbustos:** abrem na direção em que cada bicho passa, na ordem real; agora também **tremem rápido** e **soltam três
  folhas** na direção da passagem (`WorldElement.Rustle`), o que se distingue do balanço lento do vento.
- **Pegadas:** a raposa deixa pegadas frescas pelo caminho real (`track_spacing_fox`, 16 px): **quatro dedos e uma almofada,
  uma atrás da outra, em linha** (a do coelho são dois pontos e um dedinho). E com o Rastreamento: direção pelo grau; Iniciante
  diz a distância; Adepto diz "raposa de Nv N" e se ela segue um coelho agora; Mestre diz se ela já pegou ou perdeu um coelho
  por ali.

### 3.4 Materiais (decisão do criador)

| Material | Como |
|---|---|
| Pele de Raposa | E com lâmina (**Esfolar**): Bruto → Rasgada, Iniciante → Pele, Adepto/Mestre → Fina; com Ki, um grau acima |
| Carne de Raposa | E com lâmina (**Preparo de Caça**); assa na fogueira (Carne de Raposa Assada, +22 vigor) |
| Dentes de Raposa | E com lâmina (Preparo de Caça) |
| Cauda de Raposa | E à mão |

### 3.5 Variante rara (decisão do criador): Raposa Prateada

5% por indivíduo (a toca, com a semente), fixo. Pelagem cinza-prateada, cauda escura de ponta branca. Ativa também à noite,
percebe você de mais longe (× `rare_notice_mult`, 1,3). Dá a Pele Prateada (no lugar da comum) e a Cauda de Raposa Prateada.

## 4. Tuning Knobs

Tudo em `plains_raposa.json` (cada chave no `_doc`) e na Inspeção (F → 6): forma (`shape`), horários, território,
percepção do coelho e do jogador, velocidades de espreita, perseguição, fuga e caminhada, desistência, farejo, freada,
alimentação, zigue-zague, cobertura, o quanto o coelho ouve a raposa, poupar os coelhos do começo, o raro.

## 5. Acceptance Criteria

*Implementado. Testes aguardam solicitação do criador.*
