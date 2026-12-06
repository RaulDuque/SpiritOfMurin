# Durabilidade, conserto e as armas Haste e Adagas (T18b)

*Criado em 2026-12-02 · ficha: [T18b](../../user-docs/tasks/T18b-armas-durabilidade-reparo.md) · prancha:
[2026-12-02-t18b-prancha-armas-conserto.html](../../user-docs/relatorios/2026-12-02-t18b-prancha-armas-conserto.html) ·
continua [equipment.md](equipment.md), [inventory-sheet-hud.md](inventory-sheet-hud.md) e [acampamento.md](acampamento.md)*

## 1. Overview

Ferramentas, armas, roupas e capacetes passam a existir como **unidades**: cada uma tem um número próprio e a sua
durabilidade. Materiais e comida continuam em pilhas. Só o uso que conta desgasta a peça. A 25% ela fica "Gasta", a 10%
"Quase quebrando" e no zero "Quebrada", até ser consertada. O conserto se faz sem vila: na fogueira acesa, com o material
da peça, ou com a Pedra de Amolar, em qualquer lugar, só no que está na mão. Cada conserto baixa o máximo, e a peça cujo
máximo chega a zero se desfaz. Entram também duas famílias de arma: **Haste** (Lança de Bambu) e **Adagas** (Adagas de
Osso), cada uma com uma técnica que se descobre usando. **No prólogo nada se desgasta.**

## 2. Player Fantasy

"Esta picareta já viu muita pedra." Duas picaretas iguais contam histórias diferentes. O jogador sabe, olhando a bolsa,
quanto cada peça aguenta. Recebe o aviso antes de ficar na mão no meio de um veio. Consertar junto ao fogo é parte do
acampamento. A arma muda o duelo: com a lança, o lobo fica longe, mas cada estocada cobra uma espera. Com as adagas é
preciso entrar, e quatro cortes saem sem nenhuma abertura.

## 3. Detailed Rules

### 3.1 Decisões do criador (2026-12-02)

| # | Pergunta | Escolha |
|---|---|---|
| 1 | No zero | **B, Quebrada**: a ferramenta recusa o trabalho, a arma dá dano 1 e a roupa não protege, até ser consertada |
| 2 | Conserto sem vila | **A + B**: na fogueira (tudo) e com a Pedra de Amolar (lâminas e ferramentas na mão) |
| 3 | O máximo baixa? | **Regra do criador**: cada conserto tira 10%, depois 15%, 20%, 25%… do máximo **original**. Quando o máximo chega a 0, a peça se desfaz e some. A Pedra de Amolar conta como conserto, com um terço da perda |
| 4 | Túnica verde e espada | **No prólogo nada se desgasta; depois dele, tudo**, inclusive a túnica verde. A espada só existe no Vale (`never_wear`) |
| 5 | Atalho com duas unidades | **A**: a da mão; senão, a mais gasta que ainda funciona. As quebradas nunca são escolhidas |
| 6 | Famílias de arma | **Haste e Adagas** agora. Bastão e Pesada ficam para a próxima entrega de armas, com os números da prancha |
| — | Fabricação nos marcos | **Regra 1**: Iniciante, o conserto rende +25%; Adepto, a peça nova sai com +20% de máximo; Mestre, +40% de máximo e conserto +50% |
| — | Prática do conserto | +1 de Fabricação por material gasto. Uma peça cheia não aparece para conserto e é recusada sem gastar nem dar prática. A Pedra de Amolar dá +1 só quando devolve algum ponto. Os bônus de Lenhador e Minerador ficam aprovados como estão |

### 3.2 Unidades

- Uma peça desgasta quando tem `durability.max > 0` e não está em `never_wear`. As unidades **seguem a contagem da bolsa**.
  Quando entra uma peça, nasce uma unidade cheia, com o máximo do grau de Fabricação de quem a fabricou. Quando sai uma, sai
  a unidade que não está em uso, primeiro a quebrada e depois a mais gasta.
- A túnica verde sempre tem uma unidade, porque nunca sai da bolsa. Ela se desgasta e se conserta como as outras, mas
  **não some**: o conserto que levaria o máximo dela a 0 aparece recusado ("fica com você"). Como a defesa dela é 0,
  quebrada ela não muda nada em combate.
- A mão guarda a sua unidade (`HandUnit`), e cada espaço de roupa a sua (`WearingUnits`). A última unidade usada de cada
  item fica em `LastUnits`. Por isso desequipar e reequipar, trocar de área, dormir e continuar a jornada mantêm a mesma
  peça enquanto ela funcionar.

### 3.3 O que desgasta (uma unidade de desgaste = um contato válido)

| Peça | Gasta (`per_use`, padrão 1) | Não gasta |
|---|---|---|
| Ferramenta | um golpe que tirou trabalho de verdade (árvore, veio, terra). O golpe que termina o elemento conta uma vez | golpe no ar, ferramenta errada, toco ou veio esgotado, golpe recusado por estar quebrada |
| Faca e lâminas que esfolam | cada pele tirada de uma carcaça | abrir a bolsa, examinar |
| Arma | um golpe que encontrou um corpo. **Vários alvos no mesmo golpe contam uma vez.** Guarda e casca também contam: é um contato | golpe no ar, capim cortado |
| Golpe aparado | a lâmina na mão gasta `parried` (padrão 0,5) | — |
| Roupa | cada golpe recebido que acertou o corpo (o dano passou da invulnerabilidade e da esquiva) | veneno e drenos (não são golpes), esquiva, invulnerabilidade |
| Capacete | igual à roupa, com `per_use` 0,5 | o mesmo |

### 3.4 Avisos e o zero

- A 25% (`warn_at`): "X está gasta (12/50)." uma vez, e a barrinha do ícone fica âmbar.
- A 10% (`danger_at`): "X está quase quebrando!", um som curto e a barra vermelha.
- No zero, "Quebrada": a frase do que deixou de funcionar e um X vermelho no ícone. Com outra unidade igual que funcione, ela vai
  sozinha para a mão. A Pedra de Amolar (`consumable`) acaba e some.

### 3.5 Conserto

- **Na fogueira (A):** E na fogueira abre a lista de sempre, com uma seção "Consertar" por unidade gasta. Cada linha mostra a
  unidade (e se está na mão ou vestida), o material e quanto você tem, a durabilidade antes → depois, o máximo antes →
  depois com o número do conserto, a prática e se há chama. **Precisa de chama:** com a fogueira em brasa, ponha lenha. Tudo
  é conferido de novo ao confirmar. A chuva sem abrigo apaga a fogueira, como na T19. Uma recusa (falta material, brasa,
  longe, peça inteira) mantém a peça e os materiais.
- **Pedra de Amolar (B):** 1 Pedra Úmida + 1 Pedra Bruta, 5 usos. Pela bolsa ou por atalho, afia a lâmina ou ferramenta
  **na mão**: devolve `whetstone_restores` (10) e perde um terço do que o conserto na fogueira perderia. Roupas e capacetes
  só se consertam na fogueira.
- **Ordem:** primeiro o máximo baixa, depois os pontos voltam, até o novo máximo.

### 3.6 Haste e Adagas

| | Lança de Bambu (`haste`) | Adagas de Osso (`dupla`) |
|---|---|---|
| Receita | 1 Vara de Bambu + 1 Sílex + 1 Tira | 2 Ossos + 2 Tiras |
| Alcance · arco | 54 px · 44° (estocada estreita) | 20 px · 150° |
| Dano · combo | 2 · 2 golpes | 1 · 4 cortes |
| Um golpe | 0,53 s; passo livre em 0,30 s; **abertura 0,09 s** | 0,22 s; passo livre em 0,09 s; sem abertura |
| No primeiro duelo | alcança o lobo enquanto ele finta (26 px), mas a estocada é estreita e sai devagar; golpear no aviso do bote ainda dá tempo de sair (0,46 s < 0,55 s), por pouco | é preciso entrar; o momento é logo depois do bote, quando o lobo fica 0,9 s parado: cabem dois combos |
| Técnica | Varredura Baixa: o 2º golpe vira uma varrida de 160° que empurra 3× | Corte Cruzado: o 4º corte acerta duas vezes (dano em dobro) |
| Conserto | 1 Vara de Bambu → +25 (máx. 70) | 1 Ossos → +30 (máx. 90) |

**A lâmina desenhada e o alcance concordam nas 8 direções.** A pose põe a mão a 11 px dos pés e a ponta 20 px × `Length`
além dela, na mesma elipse 3/4 em todas as direções. Por isso `Length` = (alcance − 11) / 20: 2,15 na lança e 0,45 nas
adagas. Uma arma de arco estreito varre só o próprio arco ao golpear, e a ponta fica onde acerta. O rastro da lança é um
risco curto na linha, lá onde a ponta chega.

A descoberta das técnicas é registrada no Livro ("com a Lança de Bambu: o 2º golpe do combo"). Quantos acertos cada uma
pede fica no [relatório de solução](../../user-docs/relatorios/2026-12-02-t18b-SOLUCAO.md).

### 3.7 Save (formato 3)

`Units` (uid, id, dur, max, orig, repairs), `UnitSeq`, `HandUnit`, `WearingUnits` e `LastUnits`. Uma jornada de formato 2
ou 1 não tem unidades. Ao carregar, a contagem da bolsa cria cada peça cheia; a mão e as roupas pegam a unidade #1 do que
tinham. Carregar de novo não cria unidades a mais, porque a contagem manda. O resto do save fica como estava: ruptura,
masmorra, lugares, fogueiras, reino.

## 4. Formulas

- **Perda de máximo** no conserto n (0 = o primeiro): `perda = max(1, round(orig × (repair_loss_first + repair_loss_step × n) × fator))`,
  com fator 1 na fogueira e `whetstone_loss_factor` (1/3) na pedra. Picareta de Pedra (50): 5, 8, 10, 13, 15, o que dá
  50 → 45 → 37 → 27 → 14 → 0 (se desfaz no 5º conserto).
- **Devolução:** `ganho = round(restores × (1 + repair_bonus_by_grade[grau]))`; `depois = min(novo máximo, ⌈dur⌉ + ganho)`.
- **Peça nova:** `max = round(durability.max × (1 + max_bonus_by_grade[grau]))`. Picareta de Pedra: Bruto 50, Iniciante 50,
  Adepto 60, Mestre 70.
- **Estado:** Quebrada se `dur ≤ 0`; Quase quebrando se `dur/max ≤ danger_at`; Gasta se `≤ warn_at`.
- **Exemplo (picareta 14/50, 1 Sílex, restores 20):** Bruto 14 → 34/45; Iniciante e Adepto 14 → 39/45; Mestre 14 → 44/45.

## 5. Edge Cases

- **Vários alvos num golpe:** um contato só. Golpe que acerta um bicho e uma árvore ao mesmo tempo: um só.
- **Armadura** (casca da tartaruga, couro do javali, estátua): o golpe desviado também gasta, porque houve contato.
- **Peça cheia na fogueira:** não aparece. Pela Pedra de Amolar, a recusa diz "inteira" e não gasta nem dá prática.
- **Recusa:** falta material, brasa, longe da fogueira, chuva sem abrigo antes de confirmar. Nada muda.
- **Último conserto:** a linha avisa em vermelho que a peça se desfaz e o material se perde. Confirmar desfaz a peça.
- **Quebrar na mão com reserva:** a reserva vai para a mão. Sem reserva, a peça quebrada fica na mão.
- **Atalho com todas quebradas:** recusa com o motivo e não troca a mão. Pela bolsa, ainda se pode empunhar a quebrada.
- **Colete vestido e outro igual na bolsa (jornada antiga):** duas unidades cheias; a vestida é a #1.
- **Agulha de Osso:** continua gasta só na costura; o conserto nunca pede agulha.
- **Golpe reforçado (T05b):** com o Reforço da ferramenta, um golpe com trabalho de verdade gasta `per_use_reinforced`
  (2 nas ferramentas e na faca) **no lugar** do `per_use`, uma vez por golpe e só na unidade que golpeou. Se o mesmo golpe já
  tinha gastado o normal num bicho, o reforçado cobra só a diferença. Uma peça com menos que isso ainda dá o golpe
  reforçado e fica Quebrada (o desgaste para em 0). Regras em [world-resources.md](world-resources.md) §3, item 9.

## 6. Dependencies

- T18 (`equipment.md`): catálogo das peças, camadas, Inspeção, técnicas por descoberta.
- T06/T06b (`inventory-sheet-hud.md`): bolsa, comparação, atalhos, ícones e marcas da casa.
- T19 (`acampamento.md`): a lista da fogueira, combustível de 24 h, reacender, chuva sem abrigo; recolher devolve 4 pedras.
- T20 (`plains-progression.md`): `Train` e os graus de Fabricação.
- T05b (feita, [world-resources.md](world-resources.md) §3, item 9): o Reforço da ferramenta e o desgaste reforçado.
- T18c (feita, [materiais-raros.md](materiais-raros.md)): a unidade guarda também `rarity` e `bonus`; uma peça quebrada não dá bônus nem conduz.
- T15 (feita, [vilarejo.md](vilarejo.md)): Mestre Brasa conserta pela mesma regra, com o material rendendo +50% (`DurabilityRules.PreviewWithBonus`), mão de obra de 3 ou 6 Moedas, sem prática; o contador de consertos é o mesmo da fogueira.
- Depois: próxima entrega de armas (Bastão, Pesada).

## 7. Tuning Knobs

| Quero mudar | Arquivo | Campo |
|---|---|---|
| Quanto cada peça aguenta / gasta / gasta aparada | a peça (`assets/data/equipamento/**` ou `plains_items.json`) | `durability.max`, `per_use`, `parried` |
| Material e quanto volta no conserto | a peça | `durability.repair.item`, `count`, `restores` |
| Limiares dos avisos | `assets/data/equipamento/_regras.json` | `durability.warn_at`, `danger_at` |
| Dano da arma quebrada | `_regras.json` | `durability.broken_damage` |
| Perda de máximo por conserto | `_regras.json` | `durability.repair_loss_first`, `repair_loss_step` |
| Pedra de Amolar: perda e devolução | `_regras.json` | `durability.whetstone_loss_factor`, `whetstone_restores` |
| Usos da Pedra de Amolar / receita | `plains_items.json` | `pedra_amolar.durability.max`; `recipes` → `pedra_amolar` |
| Fabricação por grau | `_regras.json` | `durability.repair_bonus_by_grade`, `max_bonus_by_grade` |
| Prática do conserto | `_regras.json` | `durability.practice_per_material` |
| Qual unidade o atalho pega | `_regras.json` | `durability.quick_slot_pick` (`mais_gasta` ou `menos_gasta`) |
| Peças que nunca desgastam | `_regras.json` | `durability.never_wear` |
| Desgaste do golpe reforçado (T05b) | a ferramenta (`plains_items.json`, `faca_pedra.json`) | `durability.per_use_reinforced`; sem ele, `per_use × combat_techniques.json → ki_reinforce.tool.reinforced_wear_mult` |
| Números da lança e das adagas | `assets/data/equipamento/armas/lanca_bambu.json`, `adagas_osso.json` | `weapon.*` (`arc` = meio arco, `push`) |
| Técnicas novas | `_tecnicas_armas.json` | `varredura_baixa`, `corte_cruzado` |
| Comprimento desenhado | `src/Elements/Armas/LancaBambuArt.cs`, `AdagasOssoArt.cs` | `Length` = (alcance − 11) / 20 |

## 8. Acceptance Criteria

1. Fabrico duas picaretas de pedra, uso uma em dois veios, e a bolsa mostra as duas separadas: "50/50" e 50 menos os golpes que tiraram trabalho (por exemplo "36/50").
2. Golpear o ar, um toco ou uma rocha com a ferramenta errada não muda o número.
3. A 25% aparece "Gasta" e a barra âmbar; a 10%, o aviso e o som; no zero, "Quebrada", com a frase e o X.
4. Na fogueira acesa, a lista mostra o conserto com o material, antes → depois e o máximo. Em brasa, a recusa mantém tudo.
   A Pedra de Amolar afia o que está na mão.
5. Lança e Adagas são fabricáveis e jogáveis, têm arte (na Inspeção, nas 8 direções) e aparecem na comparação da bolsa com
   alcance, arco e abertura. Uma técnica de cada aparece no Livro depois de usá-las.
6. Uma jornada antiga carrega com cada peça cheia, a mesma peça na mão, as mesmas roupas e os atalhos funcionando, e
   carregar de novo não cria unidades.
7. Salvar com uma peça a 12/60 e continuar mostra 12/60.
