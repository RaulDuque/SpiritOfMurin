# Materiais raros com propriedades (T18c)

*Criado em 2026-12-05. Decisões do criador de 2026-12-04 e 2026-12-05. Ficha: `user-docs/tasks/T18c-materiais-raros-propriedades.md`.
Prancha aprovada: `user-docs/relatorios/2026-12-04-t18c-prancha-materiais-raros.html`.*

## 1. Overview

Um material raro dá identidade a uma peça. O jade conduz o Ki, a obsidiana corta fundo e quebra fácil, e o couro
Casca-de-Ferro é uma couraça pesada. Cada exemplar de uma peça feita de material raro sorteia uma raridade quando nasce.
São seis graus, de Comum a Celestial, e cada grau dá de zero a sete bônus de atributo. O sorteio fica guardado na unidade
da T18b, junto com o desgaste. A soma dos bônus nunca é gravada. O jogo a recalcula a partir das peças ativas, que são a
da mão, a do corpo e a da cabeça. Uma peça quebrada não dá nada. A primeira série tem o Machado de Jade, a Lâmina de
Obsidiana e o Colete Casca-de-Ferro. Elas não têm receita antes do ferreiro (T15, decisão 1 C). Por enquanto, só podem ser
experimentadas no Laboratório e vistas na Inspeção.

## 2. Player Fantasy

Achar um exemplar "Raro" e sentir que ele é seu: FOR 3 (+2), com a origem escrita na ficha. Ao encarar o pinheiro, comparar
na bolsa o machado de pedra com o de jade e ver três números lado a lado: quantos golpes, quanto Ki e quanto desgaste. Saber
de onde vem cada vantagem: a força e o reforço vêm do machado, e a condução vem do jade.

## 3. Detailed Rules

### 3.1 Material
- `assets/data/materiais/propriedades.json` descreve cada material:
  - a identidade (`property`) e o efeito em palavras (`effect`);
  - a condução de Ki (`ki_conduction`);
  - o peso de cada atributo no sorteio (`attributes`);
  - o estado: `jogavel` quando já existe uma peça dele, `futuro` quando ele fica para o ferreiro.
- A peça declara o material no próprio arquivo, no campo `"material": "<id do item>"`. Os números próprios da peça (força,
  dano, defesa, peso, durabilidade) ficam no arquivo da peça.
- Origem jogável dos materiais da primeira série. Nenhum material subterrâneo virou coleta de superfície.

| Material | De onde vem |
|---|---|
| `jade_bruta` | veios de jade (`assets/data/elements/minerios/jade/`), nas cavernas e masmorras; o pequeno também aparece no bosque, como já era |
| `obsidiana` | veios de obsidiana, nas cavernas e masmorras |
| `couro_casca_ferro` | a carcaça do Javali Casca-de-Ferro, esfolada com Esfolar Adepto, ou Iniciante guiando o Ki |

### 3.2 Raridade (decisão 2)
- **Quais peças sorteiam:** só as peças com `material`. As ferramentas comuns de pedra não sorteiam, para evitar que o
  jogador fabrique e desfaça peças em busca de uma raridade alta.
- **Quando:** uma vez, quando a unidade nasce (`UnitStore.Sync` → `RollNew`).
- **Com o quê:** a semente da jornada, o número da unidade e o id do item. A mesma jornada dá sempre o mesmo resultado.
- **Onde fica:** o grau vai para `ItemUnit.Rarity` e os valores para `ItemUnit.Bonus`.
- Graus (em `raridade.json`):

| Grau | Chance | Atributos | Valor de cada um |
|---|---|---|---|
| Comum | 60% | 0 | — |
| Incomum | 25% | 1 | +1..+2 |
| Raro | 10% | 2 | +1..+3 |
| Épico | 4% | 3–4 | +2..+4 |
| Lendário | 0,9% | 5–6 | +3..+5 |
| Celestial | 0,1% | 7 | +5 em todos |

- Os atributos são escolhidos sem repetição. Cada um tem peso 1, mais o peso que o material lhe dá.
- O nome do grau aparece ao lado do nome da peça na bolsa, na cor do grau.

### 3.3 Soma dos bônus (o único lugar: `src/Items/EquipBonus.cs`)
1. Peças ativas: o item da mão, a peça do corpo e a peça da cabeça (`PlainsGame.ActivePieces`).
2. Para cada peça inteira, somam-se o `bonus` fixo do arquivo (se houver) e o sorteio da unidade.
3. Uma peça quebrada (durabilidade 0) não dá nada. A ficha e a bolsa dizem "quebrada: sem bônus até o conserto" (T18b, decisão 1 B).
4. A soma de cada atributo é limitada a `bonus.attr_cap` (+5, decisão 2b). Quando o limite corta, a ficha mostra "(teto +5; +N nas peças)".
5. `PlayerStats.Total(attr)` é a soma dos pontos investidos com o bônus já limitado. Todo valor derivado lê o total: Vida
   máxima, Ki máximo, vigor, dano, defesa de CON, crítico e chance de material secundário.
6. A soma nunca é gravada. Ela é calculada a cada leitura, então tirar uma peça tira o bônus na hora.

### 3.4 Sem cura repetível
- Só sobe a barra atual o aumento do máximo que vem do nível, ou seja, dos pontos investidos (`Stats.WithoutPieces()`).
- O aumento vindo de uma peça nunca cura. Vale para Vida e Vigor.
- Ao tirar a peça, o máximo cai e a barra é cortada no novo máximo. O Ki só é cortado no máximo.
- Por isso, trocar a peça várias vezes nunca enche a barra.

### 3.5 Condução de Ki (decisão 4 B)
- A condução vale para o Reforço da ferramenta (T05b), o Reforço de combate e o Disparo de Ki.
- Não vale para andar sobre a água nem para o Disparo Concentrado (`ki_charge`, sem mudança nesta entrega).
- Só conduz a peça que age: a que está na mão na hora do golpe ou do gesto.
- Uma peça quebrada não conduz.
- **Reforço da ferramenta:** o custo do golpe passa a `KiCost(ki_per_hit, c)`. O plano econômico da T05b continua o mesmo, só
  que com esse custo. O golpe cobra o Ki que foi decidido para ele (`_tkStrike.Ki`). Se uma peça reserva entra na mão no
  meio do trabalho, ela conduz a partir do golpe seguinte.

### 3.6 Bolsa e ficha
- **Bolsa** (linhas da unidade):
  - material e propriedade;
  - grau;
  - "quebrada: sem bônus até o conserto", quando for o caso;
  - o bônus de atributo, antes → depois de equipar no mesmo lugar;
  - a condução.
- **Comparação com o elemento à frente:** se há uma árvore, pedra ou bambu à frente, a bolsa compara a ferramenta da mão com
  esta unidade. Mostra golpes, Ki total e desgaste lado a lado, normal e reforçado, e diz "economiza N de Ki" e a diferença
  de desgaste.
- **Ficha:**
  - a linha do atributo mostra "FOR 3 (+1)", com o bônus em verde-jade;
  - o detalhe lista a origem de cada parte ("+1 de Lâmina de Obsidiana (Raro)", "permanente: 3"), o teto e as peças quebradas;
  - a prévia do ponto continua calculada com o total.
- **Livro de técnicas:** o Reforço e o Disparo mostram o custo com a peça que conduz.

### 3.7 Save (Atelier 06 e T18b)
- `ItemUnit` grava `rarity` e `bonus` junto com uid, desgaste, máximo e consertos, no formato 3 da T18b. Não há formato novo.
- Uma jornada antiga carrega com `rarity` vazio e `bonus` nulo, e as peças dela não dão bônus.
- Ao Continuar, pelo arquivo principal ou pela cópia anterior, o fluxo é este:
  1. as unidades voltam;
  2. as peças vestidas voltam;
  3. o bônus é recalculado;
  4. só então a Vida, o Vigor e o Ki gravados são reaplicados.
  Assim, uma Vida acima do máximo sem peças não é cortada.
- O laboratório continua começando vazio. As peças de demonstração entram só pelo cenário "Peças raras + pinheiro".

## 4. Formulas

**Sorteio do grau.**
- `r = SplitMix64(semente ⊕ uid ⊕ FNV(itemId))`, convertido para [0, 1).
- O grau é o primeiro em que a chance acumulada passa de `r`.
- Exemplo: `r = 0,93` → Comum (0,60) + Incomum (0,85) + Raro (0,95) → Raro.

**Escolha dos atributos.**
- `peso(a) = 1 + material.attributes[a]`.
- Jade: ki 4, int 3, e os outros cinco com 1 cada, total 12.
- A chance de KI ser o primeiro escolhido é 4/12 = 33%. A de FOR é 1/12 = 8%.
- `valor ~ inteiro uniforme em [value.min, value.max]`. Quando o grau dá os 7 atributos, cada um recebe `value.max`.

**Soma.**
- `bruto(a) = Σ_peças inteiras (bonus_fixo(a) + sorteio(a))`.
- `bônus(a) = min(attr_cap, bruto(a))`.
- `total(a) = pontos(a) + bônus(a)`.
- Exemplo: Machado Raro (FOR +2), Colete Lendário (FOR +4) e 1 ponto investido. O bruto é 6, o bônus fica em 5 e o total em
  6. A ficha mostra "FOR 6 (+5)" e "(teto +5; +6 nas peças)".

**Cura.**
- `cura = max(0, máx_sem_peças_agora − máx_sem_peças_antes)`.
- Exemplo: vestir o Celestial (VIT +5) leva a Vida máxima de 10 a 20, e a Vida atual continua a mesma.

**Condução.**
- `c = min(conduction_cap, material.ki_conduction)`; vale 0 se a peça estiver quebrada.
- `custo = max(1, arredondar(base × (1 − c)))`, com as metades para cima.
- Jade, `c = 0,15`:
  - golpe reforçado da ferramenta: 6 → 5,1 → 5;
  - Disparo de Ki: 30 → 25,5 → 26;
  - Reforço de combate: 75 → 63,75 → 64.

**Pinheiro (dureza 6), conferido na prancha.**

| Ferramenta | Normal: golpes / Ki / desgaste | Reforçado: golpes / Ki / desgaste |
|---|---|---|
| Machado de Pedra 60/60 (força 1) | 6 / 0 / 6 | 4 / 24 / 8 |
| Machado Lapidado (força 2) | 3 / 0 / 3 | 2 / 12 / 4 |
| Machado de Jade 150/150 (força 2) | 3 / 0 / 3 | 2 / **10** / 4 |
| Machado de Jade com 3/150 | 3 / 0 / 3 (quebra no 3º) | 2 / 10 / 3 (quebra no 2º, desgaste para em 0) |

- O Machado de Jade ganha da pedra em golpes e desgaste pela força 2, a mesma vantagem do machado lapidado.
- O jade acrescenta só a condução: 2 de Ki a menos do que o lapidado com o mesmo plano.
- O jade também acrescenta durabilidade: 150, contra 60 da pedra.

## 5. Edge Cases

| Situação | O que acontece |
|---|---|
| Peça quebrada na mão ou vestida | Não dá bônus de atributo nem condução. A bolsa diz "quebrada: sem bônus até o conserto" e a ficha lista a peça como quebrada. Ao ser consertada, volta a dar tudo na hora (`FinishRepair` → `ApplyStats`) |
| Peça quebra no meio do combate | `Announce` recalcula. O máximo cai e a barra é cortada no máximo novo |
| Trocar peças em sequência com VIT, CON ou KI | Nunca cura. Só o aumento vindo dos pontos investidos cura (§3.4) |
| Soma acima do teto | Fica em +5. A ficha mostra a soma bruta das origens e "(teto +5; +N nas peças)" |
| Peça reserva assume a mão no meio do trabalho | O golpe em curso usa a peça que golpeou. A nova conduz a partir do próximo golpe |
| Reforço da ferramenta com Ki só para parte do plano | O plano econômico da T05b decide com o custo já conduzido. A prática de Lenhador e Minerador continua proporcional ao trabalho efetivo |
| Jornada antiga (sem raridade) | As peças carregam sem grau e sem bônus. Não há novo sorteio. O sorteio só acontece quando a unidade nasce |
| Continuar pela cópia anterior | A mesma ordem do principal (§3.7). Os bônus são recalculados das unidades daquela cópia |
| Vida gravada acima do máximo sem peças | Reaplicada depois das peças, então não é cortada |
| Laboratório | Começa vazio. A demonstração entra só pelo cenário próprio e não toca na jornada |
| Material `futuro` | Tem linha de dados, mas nenhuma peça o usa. Fica para o ferreiro (T15) |

## 6. Dependencies

- **T18b, durabilidade** (`design/gdd/durabilidade.md`): unidade, quebra, conserto e save. Este GDD acrescenta `rarity` e
  `bonus` à unidade.
- **T05b, reforço da ferramenta:** plano econômico e previsão. A condução altera só `ki_per_hit`
  (`ToolKiSettings.WithKiPerHit`).
- **Progressão** (`design/gdd/plains-progression.md` §3.2): os atributos e os valores derivados, que agora leem `Total`.
- **T18, equipamento:** mão, corpo e cabeça. Arte em camadas e comparação na bolsa.
- **Atelier 06, save:** a ordem do Continuar e a cópia anterior.
- **T15, ferreiro** (feita, [vilarejo.md](vilarejo.md)): Mestre Brasa encomenda as três peças (receita, mão de obra 24 / 18 / 30, pronta no amanhecer seguinte); a raridade é sorteada uma vez, quando a unidade nasce na retirada.

## 7. Tuning Knobs

| Knob | Onde | Atual | Faixa segura | O que muda |
|---|---|---|---|---|
| `attr_cap` | `equipamento/_regras.json` → `bonus` | 5 | 3–10 | O máximo que as peças somam por atributo |
| `conduction_cap` | idem | 0,4 | 0,2–0,6 | O teto da condução de uma peça |
| `ki_conduction` | `materiais/propriedades.json` | jade 0,15 | 0–0,4 | Quanto o Reforço e o Disparo custam a menos |
| `attributes` (pesos) | idem | 2–3 | 0–6 | O quanto o material puxa o sorteio para os atributos dele |
| `chance`, `count`, `value` | `materiais/raridade.json` | tabela §3.2 | as chances somando 1 | A frequência e a força de cada grau |
| `tool.power`, `durability.max` | arquivo da peça | jade 2 / 150 | força 1–3 | Golpes e vida útil |
| `weapon.damage`, `durability.max` | `armas/lamina_obsidiana.json` | 3 / 45 | dano 2–4 | Dano alto × quebra fácil |
| `wear.defense`, `wear.weight` | `roupas/colete_casca_ferro.json` | 0,16 / 0,14 | defesa 0,1–0,25 | Couraça × Vigor gasto |

## 8. Acceptance Criteria

1. No cenário "Peças raras + pinheiro", de frente para o pinheiro com o Machado de Pedra 60/60 na mão, a bolsa mostra no
   Machado de Jade comum: normal 3/0/3 contra 6/0/6, reforçado 2/10/4 contra 4/24/8, "economiza 14 de Ki" e "4 de desgaste a menos" no reforçado.
2. Vestir o Colete Lendário: a ficha mostra o "(+N)" nos atributos sorteados, e o detalhe mostra "+N de Colete Casca-de-Ferro
   (Lendário)" e "permanente: P". Tirar o colete faz os "(+N)" sumirem na hora.
3. Com a Vida cheia, vestir e tirar o Machado Celestial cinco vezes. A Vida atual nunca passa do valor de antes de vestir.
4. Com o Machado Celestial e o Colete Lendário juntos, nenhum atributo passa de "(+5)".
5. Quebrar a Lâmina de Obsidiana Épica: os "(+N)" dela somem e a ficha diz que ela está quebrada. Consertá-la traz os
   bônus de volta.
6. Com o Machado de Jade na mão, o Disparo de Ki custa 26 e o Reforço de combate 64. Com a Lâmina de Obsidiana, os custos
   voltam a 30 e 75.
7. Meditar vestindo peças raras e Continuar: graus, sorteios, desgaste e Vida iguais. O mesmo vale pela cópia anterior.
8. O Laboratório recém-aberto não tem peças raras. Elas só entram pelo cenário próprio.
