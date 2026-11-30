# Fauna — Falcão-de-Vento e Falcão Asas-de-Nuvem (T08g)

*Criado em 2026-11-30 com a T08g. É a fonte única das decisões da espécie. A T08 aponta para cá.
Prancha: `user-docs/relatorios/2026-11-30-t08g-prancha-falcao.html`. Valores em:
- `assets/data/plains/plains_falcao.json`: voo, alvos, aviso, rasante, janela, materiais, raro e forma;
- `plains_worldgen.json` (`hawk_*`): os territórios;
- `plains_progression.json` (`creatures.hawk`): o nível;
- `plains_items.json`: os materiais.*

## 1. Overview

De dia, o Falcão-de-Vento **circula alto** sobre áreas abertas, e a **sombra nítida** no chão mostra onde ele está e a que
altura. Quando avista um coelho fora da toca, um filhote de cervo sem proteção ou você em campo aberto, **guincha** (`!`
vermelho), fecha a volta e **mergulha em linha reta** até o ponto, que trava no fim do aviso. No fundo do mergulho, pega a
presa ou acerta você uma vez. Depois **fica no chão de asas abertas** por um instante. Essa é a **abertura**: a lâmina e o
Disparo de Ki (K) o alcançam. Em seguida ele **sobe** de volta. No ar, golpes do chão não o atingem. Em 1% dos territórios
quem circula é o **Falcão Asas-de-Nuvem**, branco-azulado, com um **rastro de vento**.

## 2. Player Fantasy

"Uma sombra passa pelo capim. Olho para cima e vejo o falcão girando sobre os Campos das Tocas. Ele guincha, a sombra
corre para um coelho, ou para mim. Saio do ponto e, quando ele bate as asas no chão, corro e acerto."

## 3. Detailed Rules

### 3.1 Territórios
- **Garantido:** um **sobre os Campos das Tocas**, centrado no ladrilho do bando de faisões (um ladrilho que já era fixo:
  nenhuma semente muda o que tinha no chão).
- **Sorteados:**
  - centro num ladrilho de relva aberta (`hawk_chance` 0,4%);
  - pelo menos `hawk_spacing_tiles` (18) entre dois territórios, contando o garantido;
  - a pelo menos `hawk_min_start_tiles` (10) da clareira;
  - fora do Bosque do Orvalho e da Encosta Cinzenta.

  O falcão é **somado** ao ladrilho; nada sai dele.
- **Identidade:** cada território tem um id (`hawk@x,y`); o nível vai de 4 a 7.

### 3.2 Voo circular e a sombra
- **O voo:** de dia (`day_from` 6 h a `day_to` 19 h) ele gira num círculo (`circle_radius` 110 px, `circle_degrees`
  38°/s) a `altitude` 72 px acima da sombra.
- **A sombra:** fica sempre nítida e repete a silhueta. Asas abertas no voo, uma flecha no mergulho; menor e mais achatada
  quanto mais alto.
- **O desenho:** no ar, a ave passa por cima de tudo; a sombra fica no chão, sob os animais.
- **À noite:** ele vai para um poleiro distante e não aparece.

### 3.3 Alvos, aviso e rasante
- **Alvos**, dentro do território (`territory_radius` 280):
  - um **coelho** fora da toca a até `spot_rabbit` (210), menos os das tocas garantidas da clareira (`spare_start_rabbits`);
  - um **filhote de cervo** a até `spot_fawn` (230);
  - **você**, se estiver **em campo aberto** (nenhuma árvore a menos de `player_open_radius`, 44 px), a até `spot_player`
    (150) e com `targets_player`.

  Coelhos e filhotes vêm primeiro.
- **O aviso:** o guincho e o **`!` vermelho**, com a volta mais fechada, por `tell_seconds` (0,7 s). O ponto segue o alvo e
  trava no fim. Sair do ponto escapa.
- **O rasante:** em linha reta até o ponto (`dive_speed` 240, mínimo `dive_min_seconds` 0,45 s). A altura cai até 0 e a
  sombra e a ave se encontram.
- **No fundo:**
  - a presa a até `catch_radius` (10) é levada. O coelho vira uma carcaça sem XP para você, como na caça da raposa. O
    filhote leva `fawn_damage`;
  - você a até `hit_radius` (13) leva `dive_damage` (2, mais 0,5 por nível acima de 4), uma vez.
- **As marcas:** ficam no chão por `mark_seconds` (120 s): três riscos de garra e uma pena caída, com tufo de pelo se ele
  levou a presa.

### 3.4 A janela de vulnerabilidade
- **Alcance:** ele só pode ser focado e atingido quando está **abaixo de `focus_max_height`** (12 px). Isso vale no fim do
  rasante, no chão e no começo da subida.
- **No chão:** fica de asas abertas por `ground_seconds` (1,2 s), mais `feed_seconds` (3 s) se pegou um coelho, e depois
  sobe em `climb_seconds` (1,1 s).
- **Golpes:** o corte e o **Disparo de Ki (K)** acertam. Um golpe que acerta empurra o falcão `hit_push` (6 px).
- **Assistência:**
  - no aviso, a linha tracejada do mergulho até o ponto, com o anel do ponto;
  - no rasante, a linha cheia;
  - no chão, o arco da abertura.

  A barra junto ao animal aparece no rasante e no chão.
- **Intervalo:** depois de um rasante, `dive_cooldown` (6 s); depois de um em você, `player_dive_cooldown` (9 s).

### 3.5 Variante rara: Falcão Asas-de-Nuvem
- **Sorteio:** 1% por território (`rare_chance`), um sorteio fixo pela semente e pelo lugar. A identidade se mantém ao
  sair, meditar e continuar.
- **Visual:** plumagem **branco-azulada**, pontas cinza-azuladas e um **rastro de vento** (três riscos claros) atrás dele no
  voo e mais longo no rasante.
- **Material:** dá a **Pluma Leve**, tirada à mão, para técnicas de movimento futuras, além dos materiais comuns.

### 3.6 Materiais

| Material | Como sai |
|---|---|
| **Penas de Voo** | com lâmina (Esfolar): `flight_feathers` 2, mais `flight_feathers_per_grade` 1 por grau. São melhores que as de faisão para flechas futuras |
| **Garras de Falcão** | com lâmina (Preparo de Caça) |
| **Carne de Ave** | Preparo de Caça; assa como a do faisão |
| **Pluma Leve** | só no raro, à mão |

Cada parte sai uma vez por carcaça e fica guardada ao voltar. Na bolsa, a ficha de cada material diz como obtê-lo.

### 3.7 Rastros e Rastreamento

O exame das marcas do rasante lê:

| Grau | O que se lê |
|---|---|
| 0 | "uma ave de rapina desceu aqui" e há quanto tempo |
| Iniciante | que veio num mergulho reto do alto: olhe a sombra |
| Adepto | a espécie (ou o Asas-de-Nuvem, pela pena) e o nível |
| Mestre | se ele **levou a presa** ou **errou** o mergulho |

## 4. Formulas

- **Altura no rasante:** `altura = altura₀ × (1 − k) × (1 − 0,3k)`, com `k = t / max(dive_min_seconds, distância / dive_speed)`.
- **Altura na subida:** `altura = altitude × k²`, com `k = t / climb_seconds`.
- **Largura da sombra:** `sombra × limitar(1 − altura / 260, 0,55, 1)`.
- **Dano em você:** `dive_damage + piso(0,5 × (nível − 4))`.
- **Penas de Voo:** `flight_feathers + flight_feathers_per_grade × grau do Esfolar`.
- **Raro:** `sorteio(semente, território, 81) < rare_chance`.

## 5. Edge Cases

- **O alvo some no aviso** (o coelho entrou na toca): o falcão volta a circular. Se o alvo era você, o ponto fica no último
  lugar visto.
- **Você entra sob uma árvore:** deixa de ser alvo (o ponto do aviso já travado continua).
- **À noite:** ele não aparece e não pode ser atingido.
- **No ar:** o Disparo de Ki e a lâmina passam sem acertar (ele não está "baixo").
- **Morto:** cai onde está. A carcaça fica no ladrilho do território.

## 6. Dependencies

- **T07:** foco, barra, assistência e exame.
- **T08a:** a regra "ave interagível × bando distante": a sombra colada na ave baixa e longe dela no alto.
- **T08d:** a captura do coelho.
- **T08e:** os filhotes.
- **T08f:** o `!` vermelho e o empurrão.
- **Gerador:** `IsHawkTerritory`, o garantido em `PlaceStartGuarantees`.

## 7. Tuning Knobs

- **Tudo em `plains_falcao.json`**, cada chave explicada no `_doc`.
- **Os territórios:** `hawk_*` em `plains_worldgen.json`.
- **Ao vivo:** Inspeção → F → 9. ↑↓ escolhe, ←→ muda e S grava 18 números.

## 8. Acceptance Criteria

1. Na semente 20261126 há um território garantido sobre os Campos das Tocas, centrado no ladrilho (−9, −5), e 8
   sorteados num raio de 60 ladrilhos. Na semente 777, o garantido fica em (−9, −7) e também há 8 sorteados.
2. De dia ele circula a 72 px e a sombra acompanha. À noite some.
3. O guincho com o `!` vem 0,7 s antes do rasante. Sair do ponto evita o dano.
4. O rasante pega um coelho visível ou acerta você uma vez em campo aberto. Sob uma árvore, você não é alvo.
5. Só no chão (ou rente a ele) o falcão pode ser focado e atingido, pelo corte e pelo Disparo de Ki. Um golpe o empurra.
6. O Asas-de-Nuvem sai em cerca de 1% dos territórios, sempre o mesmo, com o rastro de vento e a Pluma Leve.
7. Penas de Voo (por grau), Garras e Carne de Ave saem uma vez por carcaça e persistem.
8. As marcas do rasante ficam no chão. O Rastreamento Mestre diz se ele levou a presa.

*Situação: Implementado e compilado. Testes aguardam solicitação do criador.*
