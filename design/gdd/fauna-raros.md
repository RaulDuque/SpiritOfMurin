# Fauna — Coelho Lunar, Javali Casca-de-Ferro e Rastreamento grau 3 (T08i)

*Criado em 2026-11-30 com a T08i. É a fonte única destas decisões. A T08 aponta para cá.
Prancha: `user-docs/relatorios/2026-11-30-t08i-prancha-raros.html`. Valores em:
- `assets/data/plains/plains_coelho.json`: o Coelho Lunar;
- `plains_javali.json`: o Casca-de-Ferro;
- `plains_fauna.json` → `qi_sense`: o grau 3;
- `plains_progression.json` → `hides.rabbit_lunar` e `boar_iron`;
- `plains_items.json`: os materiais.*

## 1. Overview

Esta entrega fecha as variantes raras das fichas antigas e o grau 3 do Rastreamento.
- O **Coelho Lunar** é um coelho branco-prateado com brilho lunar, mais arisco e veloz, sobretudo ao entardecer e à noite.
  Dá Pelo Lunar e, na primeira vez que é visto de perto, uma página no Livro.
- O **Javali Casca-de-Ferro** é maior e quase negro, com placas metálicas e cerdas de agulha. Tem a **frente blindada em
  qualquer momento**: é preciso desviar e acertar os flancos ou a traseira. Dá Couro Casca-de-Ferro e Presa Pesada.
- O **Rastreamento grau 3** (Mestre) sente o Ki de um raro vivo por perto. Um pulso discreto de Ki em volta do jogador
  aponta a direção aproximada.

## 2. Player Fantasy

"Com o Rastreamento de mestre, sinto um arrepio de Ki apontando para o noroeste. Chego de mansinho: um coelho prateado
brilha entre os arbustos. Mais adiante, um javali escuro com placas nas costas investe. Meu golpe de frente resvala; dou
um passo para o lado e acerto o flanco."

## 3. Detailed Rules

### 3.1 Coelho Lunar
- **Sorteio:** `chance` 2% por toca (ficha: 1–2% por surgimento elegível), um sorteio fixo pela semente e pelo lugar da toca.
  As **tocas garantidas da clareira nunca** têm o raro, para que o começo do jogo continue igual. A identidade se mantém ao
  sair do bloco, meditar e continuar.
- **Comportamento:** é o mesmo cérebro do coelho, mais arisco e mais rápido:
  - ouve você de mais longe (`hear_mult` 1,5);
  - congela menos antes de disparar (`alert_mult` 0,6);
  - corre mais (`dash_mult` 1,3);
  - **ao entardecer e à noite** (17 h–6 h), corre ainda mais (`night_dash_mult` 1,15).

  Para chegar perto é preciso Shift, de preferência de dia.
- **Visual:** pelagem branco-prateada, ventre branco e o interior das orelhas rosado. O **brilho lunar** é um halo suave com
  dois lampejos: fraco de dia (`glow_day`) e forte ao entardecer e à noite (`glow_night`).
- **Descoberta:** ao chegar a `discover_radius` (80 px) dele pela primeira vez, você ganha uma página no Livro e
  `discover_xp` (12), uma vez por jornada, como o Cervo de Cristal.
- **Materiais:** a pele dá **Pelo Lunar** (o "Pelo de Prata" da ficha) a partir do Esfolar Iniciante; com Bruto, a pele
  rasga. A carne é a do coelho.

### 3.2 Javali Casca-de-Ferro
- **Sorteio:** `chance` 2% por javali, fixo pela semente e pelo lugar. O **javali garantido do lamaçal perto da clareira
  nunca** é o raro.
- **Frente blindada:** golpes vindos de dentro de `front_arc_degrees` (110°) em volta de para onde ele olha **resvalam nas
  placas em qualquer momento**, também na recuperação. A faísca e o empurrão são os do couro do javali.
  - Pelos **flancos e por trás**, o golpe entra.
  - Depois da investida, **dê um passo para o lado** e acerte o flanco.
  - O Disparo de Ki é julgado pelo lado de onde você está.
  - A Lâmina ainda atravessa com a fração da T07 (`lamina_through`).
  - O Ki concentrado e o golpe reforçado ainda quebram a investida, mas a frente continua blindada.
- **Força:** vida ×1,6, investida ×1,1, +1 de dano no contato.
- **Visual:** 15% maior (`scale`), pelagem quase negra com o claro em cinza-metal, quatro **placas metálicas** com a borda
  brilhante no dorso, **cerdas de agulha** entre elas e **presa mais longa**.
- **Materiais:**
  - **Couro Casca-de-Ferro**, com Esfolar Adepto, ou Iniciante guiando o Ki com K; com menos, sai Couro Grosso;
  - **Presa Pesada** (a "Presa de Aço" da ficha), nas presas;
  - a carne é a do javali, com o tendão e os ossos.

### 3.3 Rastreamento grau 3 (Sentido Selvagem)
- **Quando:** com Rastreamento Mestre (`min_grade` 3), a cada `interval_seconds` (7 s), o raro **vivo** mais perto, a até
  `radius` (640 px), faz o Ki em volta de você **pulsar**.
- **O pulso:** um anel fino que se abre até `pulse_radius` (46 px) em `pulse_seconds` (1,4 s). Num arco de `arc_degrees`
  (50°) ele fica mais forte, **apontando o raro**, com até `direction_jitter_degrees` (20°) de imprecisão. É um sentido,
  não uma bússola.
- **A frase:** na primeira vez para cada raro aparece uma frase curta, "algo raro está vivo por perto, para (direção)".
  `announce` desliga a frase.
- **Quais raros contam:** todos (`rares` vazio): Coelho Lunar, Casca-de-Ferro, Cervo de Cristal, Alfa Carmesim,
  Asas-de-Nuvem, Raposa Prateada, Víbora Jade, Musgo-Antigo, Cauda-de-Fogo e Louva-a-Deus Jade. Para restringir, liste as
  chaves (por exemplo `["coelho_lunar", "cervo_de_cristal"]`).
- **Desligar:** `enabled: false`. A cor fica em `color`.
- **O exame das pegadas:** com Adepto, as pegadas também denunciam o Coelho Lunar (fios de pelo prateado) e o Casca-de-Ferro
  (cascos fundos e riscos de cerdas).

## 4. Formulas

- **Raros:** `lunar = sorteio(semente, toca, 91) < chance` e `ferro = sorteio(semente, javali, 92) < chance`, os dois fora
  dos ladrilhos fixos.
- **Lunar:** `ouvir × hear_mult`, `alerta × alert_mult`, `corrida × dash_mult × (noite ? night_dash_mult : 1)`.
- **Ferro:** resvala se `|ângulo(frente, golpe)| ≤ front_arc_degrees / 2`. Vida `teto(vida × health_mult)`.
- **Pulso:** `raio(t) = 8 + (pulse_radius − 8) × t / pulse_seconds`; o arco aponta `direção(raro) + imprecisão`.

## 5. Edge Cases

- **O Lunar entrou na toca:** continua vivo, e o pulso continua apontando para ele.
- **O Casca-de-Ferro de frente na recuperação:** o golpe resvala. É a diferença para o javali comum.
- **Muitos raros por perto (o Mapa de testes):** o pulso aponta o mais próximo.
- **Rastreamento abaixo de Mestre:** nenhum pulso.

## 6. Dependencies

- **T07:** o coelho, o javali, a faísca e o empurrão do couro, o exame.
- **T08d a T08g:** os outros raros contados pelo pulso.
- **T08e:** o padrão da descoberta no Livro.

## 7. Tuning Knobs

- **Ao vivo:** Inspeção → F → **0** (raros). ↑↓ escolhe, ←→ muda e S grava os 18 números nos três arquivos.

## 8. Acceptance Criteria

1. O Coelho Lunar e o Casca-de-Ferro saem em cerca de 2% das tocas e dos javalis sorteados, nunca nos garantidos da
   clareira. Cada um é sempre o mesmo ao continuar.
2. O Lunar foge de mais longe e corre mais, ainda mais à noite. O brilho é forte à noite e fraco de dia.
3. A primeira vez perto do Lunar dá uma página no Livro e 12 XP, uma vez.
4. De frente, o Casca-de-Ferro desvia todo golpe, também na recuperação. Pelos flancos e por trás o golpe entra. A Lâmina
   atravessa com a fração.
5. Pelo Lunar (Iniciante ou mais), Couro Casca-de-Ferro (Adepto, ou Iniciante + Ki) e Presa Pesada saem uma vez por carcaça.
6. Com Rastreamento Mestre, um raro vivo a até 640 px faz o Ki pulsar a cada 7 s, apontando para ele, com a frase uma vez.
   Abaixo de Mestre, nada acontece.

*Situação: Implementado e compilado. Testes aguardam solicitação do criador.*
