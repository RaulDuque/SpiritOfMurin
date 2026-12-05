# T18c — Materiais raros com propriedades (2026-12-05)

*Pedido: `promptgpt/pos-t13/06-T18c-materiais-raros-propriedades.md`. Branch `t18c/materiais-raros`, publicada na `main`.
Regras completas: [design/gdd/materiais-raros.md](../../design/gdd/materiais-raros.md).
Prancha aprovada: [2026-12-04-t18c-prancha-materiais-raros.html](2026-12-04-t18c-prancha-materiais-raros.html).*

**Implementado e compilado (`dotnet build`, 0 erros). Testes aguardam solicitação do criador.** O jogo, o Painel e os
testes não foram abertos nesta entrega.

## Decisões do criador

| # | Pergunta | Resposta |
|---|---|---|
| 1 | Fabricação: lapidação manual, forja de pedra ou ferreiro? | **C**: nada de material raro antes do ferreiro (T15). As peças são experimentadas no Laboratório e na Inspeção |
| 2 | Que atributos um material dá? | Qualquer um dos sete, conforme a **raridade de cada exemplar**: Comum 60% (nenhum), Incomum 25% (1, +1..2), Raro 10% (2, +1..3), Épico 4% (3–4, +2..4), Lendário 0,9% (5–6, +3..5), Celestial 0,1% (os 7 a +5) |
| 2b | Teto | **A**: +5 por atributo, somando todas as peças ativas |
| 3 | Primeira série | **A**: Machado de Jade, Lâmina de Obsidiana, Colete Casca-de-Ferro |
| 4 | Onde a condução do jade vale | **B**: no Reforço (da ferramenta e de combate) e no Disparo; não ao andar sobre a água |
| — | Prancha | **Aprovada inteira**: jade com força 2, durabilidade 150 e condução de 15%; obsidiana com dano 3, combo 2, alcance 24 e durabilidade 45; colete com defesa 0,16, peso 0,14 e durabilidade 200; peça quebrada sem bônus; ferramentas comuns de pedra sem sorteio |

## O que foi implementado

- **Identidade dos materiais:** em `assets/data/materiais/propriedades.json` estão os três materiais jogáveis (jade,
  obsidiana e couro Casca-de-Ferro) e seis futuros, que ficam para o ferreiro. Cada um tem a propriedade em palavras, a
  condução de Ki e os pesos do sorteio.
- **Raridade por exemplar:** cada unidade nova de uma peça com `material` sorteia um grau e os atributos uma vez só. O
  sorteio usa a semente da jornada e o número da unidade, então dá sempre o mesmo resultado. Fica guardado na unidade da
  T18b (`rarity`, `bonus`) e aparece na bolsa ao lado do nome, na cor do grau.
- **Bônus em um único lugar** (`src/Items/EquipBonus.cs`):
  - soma as peças ativas (mão, corpo e cabeça), e uma peça quebrada não soma;
  - aplica o teto de +5 por atributo;
  - guarda a origem de cada parte;
  - é recalculada a cada leitura e nunca é gravada.
  Todo valor derivado da ficha lê os pontos investidos mais esse bônus (`PlayerStats.Total`).
- **Sem cura repetível:** quando o máximo de Vida ou Vigor sobe por causa de uma peça, a barra atual não sobe junto. Só o
  aumento que vem do nível enche a barra. Ao tirar a peça, a barra é cortada no máximo novo.
- **Ficha:**
  - a linha do atributo mostra "FOR 3 (+1)", com o bônus em verde-jade;
  - o detalhe mostra "Bônus das peças: +1 · permanente: 3";
  - abaixo vem a origem de cada parte ("+1 de Lâmina de Obsidiana (Raro)"), o teto quando ele corta e as peças quebradas.
- **Bolsa:**
  - linhas de material, raridade e bônus, com o antes → depois de equipar no mesmo lugar, e a condução;
  - de frente para uma árvore, pedra ou bambu, a comparação com a ferramenta da mão mostra golpes, Ki total e desgaste lado
    a lado, normal e reforçado, e diz quanto Ki economiza e a diferença de desgaste.
- **Condução de Ki:**
  - só a peça na mão conduz;
  - o custo do golpe reforçado da ferramenta, do Reforço de combate e do Disparo de Ki cai pela condução, arredondado num
    só lugar (`EquipBonus.KiCost`);
  - o plano econômico da T05b continua o mesmo e usa o custo já conduzido;
  - o golpe cobra o Ki que foi decidido para ele, então uma reserva que assume a mão conduz a partir do golpe seguinte;
  - o Livro mostra o custo com a peça que conduz.
- **As três peças:** cada uma tem dados próprios, desenho na mão ou no corpo, ícone na bolsa e prévia na Inspeção. Para
  permitir isso, o desenho das ferramentas na mão passou a sair de `tool.art`.
- **Save:**
  - não há formato novo, a unidade só ganha dois campos;
  - ao Continuar, pelo principal ou pela cópia anterior, as peças vestidas voltam antes de a Vida, o Vigor e o Ki gravados
    serem reaplicados;
  - jornadas antigas carregam sem bônus;
  - o laboratório continua começando vazio.

## Pinheiro à frente (dureza 6)

O cálculo é o mesmo do jogo: o trabalho do golpe, o que falta e a durabilidade.

| Ferramenta | Normal: golpes / Ki / desgaste | Reforçado: golpes / Ki / desgaste | De onde vem a vantagem |
|---|---|---|---|
| Machado de Pedra 60/60 | 6 / 0 / 6 | 4 / 24 / 8 | — (os valores de referência) |
| Machado Lapidado | 3 / 0 / 3 | 2 / 12 / 4 | força 2 |
| **Machado de Jade 150/150** | 3 / 0 / 3 | 2 / **10** / 4 | força 2 (como o lapidado) + **jade: 5 de Ki por golpe em vez de 6** + 150 de durabilidade |
| Machado de Jade com 3/150 | 3 / 0 / 3 (quebra no 3º) | 2 / 10 / 3 (quebra no 2º; o desgaste para em 0) | — |

Na bolsa, com o Machado de Pedra na mão, o Machado de Jade comum mostra "economiza 14 de Ki" e "4 de desgaste a menos" no
reforçado. A prática de Lenhador e Minerador continua proporcional ao trabalho efetivo.

## As quatro regras que podem confundir

1. **Sem cura:** vestir uma peça com VIT +5 leva a Vida máxima de 10 a 20, mas a Vida atual não muda. Tirar e vestir de
   novo também não cura.
2. **Peça quebrada:** não dá bônus de atributo nem condução (T18b, 1 B). A bolsa diz "quebrada: sem bônus até o
   conserto", e a ficha lista a peça. Depois do conserto, ela volta a dar tudo na hora.
3. **Reserva:** quando a peça da mão quebra e uma reserva a substitui, o golpe em curso usa a peça que golpeou. A reserva
   conduz a partir do próximo golpe.
4. **Continuar:** pelo principal ou pela `.anterior`, nesta ordem: unidades, peças vestidas, bônus recalculados, e só
   então os vitais gravados.

## Situação de cada parte

- **Implementado e compilado:** tudo o que está acima.
- **Decisões pendentes:**
  - As receitas e o caminho dos materiais até o ferreiro ficam para a T15.
  - O Disparo Concentrado (`ki_charge`) não recebeu a condução, porque a decisão B fala do Disparo comum. Decida se ele
    entra.
  - A generalização do golpe econômico da T05b continua aguardando a sua opinião. Esta entrega manteve a regra atual.
- **Observação real no jogo:** nenhuma. Nada foi aberto, pela regra de testes.

## Quero mudar isto → arquivo → campo

| Quero mudar isto | Arquivo | Campo |
|---|---|---|
| Chance de cada grau | `assets/data/materiais/raridade.json` | `tiers[].chance` (somam 1) |
| Quantos atributos e quanto cada grau dá | idem | `tiers[].count`, `tiers[].value` |
| Cor do nome do grau | idem | `tiers[].color` |
| O teto por atributo | `assets/data/equipamento/_regras.json` | `bonus.attr_cap` |
| O teto da condução | idem | `bonus.conduction_cap` |
| Quanto o jade conduz | `assets/data/materiais/propriedades.json` | `jade_bruta.ki_conduction` |
| Para que atributos um material puxa o sorteio | idem | `<material>.attributes` |
| Texto do material na bolsa | idem | `name`, `property`, `effect` |
| Força, alcance e durabilidade do Machado de Jade | `assets/data/equipamento/ferramentas/machado_jade.json` | `tool.power`, `tool.reach`, `durability.max`, `durability.per_use_reinforced` |
| Dano e quebra da Lâmina de Obsidiana | `assets/data/equipamento/armas/lamina_obsidiana.json` | `weapon.damage`, `weapon.chain`, `durability.max` |
| Defesa e peso do Colete Casca-de-Ferro | `assets/data/equipamento/roupas/colete_casca_ferro.json` | `wear.defense`, `wear.weight`, `durability.max` |
| Conserto de cada peça | o arquivo da peça | `durability.repair` (`item`, `count`, `restores`) |
| Um bônus fixo numa peça, além do sorteio | o arquivo da peça | `bonus` (por exemplo `{"for": 1}`) |
| O desenho na mão | `src/Elements/Tools/MachadoJadeArt.cs`, `src/Elements/Armas/LaminaObsidianaArt.cs` | as cores e o `Length` |
| O desenho no corpo | `src/Elements/Roupas/ColeteCascaFerroArt.cs` | as linhas e a paleta |
| Os ícones da bolsa | `src/Elements/Itens/IconesPecasRarasArt.cs` | `Grades` |
| As peças da demonstração | `src/Plains/PlainsGame.Bonus.cs` | `SetupRareDemo` (lista de peça e grau) |

## Arquivos

- **Novos:**
  - `src/Items/EquipBonus.cs` e `src/Plains/PlainsGame.Bonus.cs`;
  - `assets/data/materiais/propriedades.json` e `raridade.json`;
  - `assets/data/equipamento/ferramentas/machado_jade.json`, `armas/lamina_obsidiana.json` e
    `roupas/colete_casca_ferro.json`;
  - `src/Elements/Tools/MachadoJadeArt.cs`, `src/Elements/Armas/LaminaObsidianaArt.cs`,
    `src/Elements/Roupas/ColeteCascaFerroArt.cs` e `src/Elements/Itens/IconesPecasRarasArt.cs`;
  - `tools/pranchas/prancha_t18c.py` e a prancha;
  - `design/gdd/materiais-raros.md`.
- **Alterados:**
  - `src/Items/ItemCatalog.cs` (`material`, `bonus`, `tool.art`), `Durability.cs` (`Rarity`, `Bonus`), `EquipRules.cs`,
    `ToolKi.cs`;
  - `src/Progression/PlayerStats.cs` (`Pieces`, `Total`, `WithoutPieces`);
  - `src/Player/Player.cs` (condução, `SetMaxHealth` com cura explícita);
  - `src/Plains/PlainsGame.cs`, `.Durability.cs`, `.Equipment.cs`, `.ToolKi.cs`, `.Dig.cs` e `.TestMap.cs`;
  - `src/Game/SheetPanel.cs`, `BookPanel.cs` e `ItemIcons.cs`;
  - `src/Elements/Armas/ArmaArt.cs`, `src/Elements/Roupas/RoupaArt.cs` e `src/Dev/Inspecao.cs`;
  - `assets/data/equipamento/_regras.json`;
  - documentação: `assets/data/equipamento/LEIA-ME.md`, `docs/elementos/INDICE.md`,
    `design/gdd/plains-progression.md`, `design/gdd/durabilidade.md` e as fichas em `user-docs/tasks/`.

## Roteiro para experimentar as peças aprovadas

1. Abra **PainelDeTestes.exe → Mapa de testes** e, no topo, **Cenário de teste ▾ → Peças raras + pinheiro**. A bolsa
   recebe o Machado de Jade (Comum, Raro e Celestial), a Lâmina de Obsidiana (Comum e Épica) e o Colete Casca-de-Ferro
   (Comum e Lendário). O Machado de Pedra vai para a mão, com um pinheiro à frente.
2. De frente para o pinheiro, abra a bolsa e selecione o Machado de Jade Comum. Ele deve mostrar normal 3/0/3 contra
   6/0/6, reforçado 2/10/4 contra 4/24/8, "economiza 14 de Ki" e "4 de desgaste a menos".
3. Equipe o Machado de Jade Celestial e abra a ficha (C). Todos os atributos devem mostrar "(+5)", com a origem no detalhe.
   A Vida máxima sobe e a Vida atual não.
4. Vista o Colete Lendário. Nenhum atributo passa de +5, e o detalhe mostra "(teto +5; +N nas peças)".
5. Tire as duas peças e vista-as de novo algumas vezes. A Vida atual nunca sobe.
6. Corte o pinheiro com o Machado de Jade reforçado (Shift + corte). Devem ser 2 golpes, 10 de Ki e 4 de desgaste.
7. Com o Machado de Jade na mão, o Livro mostra o Disparo por 26 e o Reforço por 64. Com a Lâmina, os custos voltam a 30 e
   75.
8. Use a Lâmina Épica até ela quebrar. Os bônus dela somem e a ficha diz que ela está quebrada. Conserte-a na fogueira
   para ver os bônus voltarem.
9. Medite vestindo as peças e escolha Continuar. Os graus, os bônus, o desgaste e a Vida devem voltar iguais.
10. Na **Inspeção**, as ferramentas e as roupas devem mostrar o Machado de Jade, a Lâmina de Obsidiana e o Colete.
