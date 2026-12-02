# T05b — Reforço de Ki nas ferramentas

*2026-12-02 · Ficha: [T05b](../tasks/T05b-reforco-ki-ferramentas.md) · Prancha: [2026-12-02-t05b-prancha-reforco-ferramentas.html](2026-12-02-t05b-prancha-reforco-ferramentas.html) (abrir no navegador) · GDD: [world-resources.md](../../design/gdd/world-resources.md) §3, item 9 · Base: `main` em `f7afb17` (contém a T18b, `c476b4a`)*

**Implementado e compilado. Testes aguardam solicitação do criador.** Não abri o jogo, não mexi em testes e não rodei o
Painel. O que conferir está em [testes-pendentes.md](../tasks/testes-pendentes.md) → T05b.

## O que você decidiu

| # | Pergunta | Escolha |
|---|---|---|
| 3 + 4 | Custo | **A:** trabalho × 1,5, 6 de Ki por golpe reforçado, desgaste 2 (o dobro do normal) |
| — | Último golpe econômico | **Ligado.** Veja a observação logo abaixo |
| — | Peça quase quebrada (1 de durabilidade, reforço gasta 2) | **O golpe reforçado sai e a quebra.** O desgaste para em 0 |
| 1 | Como ligar | **A:** o mesmo gesto do Reforço (modificador + corte). Não cobra Ki ao ligar; paga 6 por golpe produtivo, durante 6 golpes ou até a ferramenta sair da mão |
| 2 | Cargas de combate ao trocar para o machado | **A:** ficam para a arma. Golpe de ferramenta nunca as gasta |
| 5 | Pá e bambu | **Os dois.** A pá cava reforçada. O machado reforça no bambu, e a faca também |
| — | O gesto com a faca | **Decide pelo entorno:** com um bicho ameaçando perto, é o Reforço de combate. Sem bicho, é o Reforço da ferramenta, que vale só no bambu |

**Um ajuste meu na regra do golpe econômico, para você confirmar.** A pergunta descrevia o caso simples: o golpe normal já
termina o alvo. Ao recalcular a tabela com os números finais, apareceu um caso que essa regra não cobria. Na relva com a
Pá Velha (2 de trabalho, força 1), o primeiro golpe sairia reforçado, pagaria 6 de Ki e 2 de desgaste, e mesmo assim
seriam 2 golpes. Implementei o que a sua escolha prometia: **"o Ki só é gasto quando o reforço poupa golpe"**. O jogo acha
o menor número de golpes que o Ki da barra permite e chega nele com o **mínimo** de golpes reforçados, que vêm **primeiro**.
O resultado só muda em alvos que acabam "no meio" de um golpe. O salgueiro com o Machado de Pedra fica em 4 golpes, R R n n,
por 12 de Ki e 6 de desgaste, em vez de 18 de Ki e 7 de desgaste. Para voltar à regra literal: `economic_last_hit` = false
desliga o ajuste inteiro (todo golpe produtivo com o reforço ligado sai reforçado). A regra literal, isolada, exigiria mudar
o código.

## A tabela de golpes da ficha, com os números finais

Peça cheia, alvo inteiro, Ki 100. R = golpe reforçado, n = golpe normal.

| Alvo (resistência) | Ferramenta (força) | Normal | Reforçado | Sequência |
|---|---|---|---|---|
| Pinheiro (6) | Machado de Pedra (1) | 6 golpes, desgaste 6 | **4 golpes, 24 Ki, desgaste 8** | R R R R |
| Salgueiro (5) | Machado de Pedra (1) | 5 golpes, desgaste 5 | 4 golpes, 12 Ki, desgaste 6 | R R n n |
| Pinheiro (6) | Machado Lapidado (2) | 3 golpes, desgaste 3 | 2 golpes, 12 Ki, desgaste 4 | R R |
| Rocha de ferro (7) | Picareta de Pedra (1) | 7 golpes, desgaste 7 | 5 golpes, 24 Ki, desgaste 9 | R R R R n |
| Veio de jade grande (14) | Picareta Lapidada (2) | 7 golpes, desgaste 7 | 5 golpes, 24 Ki, desgaste 9 | R R R R n |
| Bambu (3) | Faca de Pedra (1) | 3 golpes, desgaste 3 | 2 golpes, 12 Ki, desgaste 4 | R R |
| Terra de encosta (3) | Pá Velha (1) | 3 golpes, desgaste 3 | 2 golpes, 12 Ki, desgaste 4 | R R |
| Relva (2) | Pá Velha (1) | 2 golpes, desgaste 2 | 2 golpes, **0 Ki**, desgaste 2 (reforçar não poupa) | n n |

Os três casos da prancha:

| Caso | Normal | Reforçado | Leitura |
|---|---|---|---|
| Pinheiro inteiro, Machado de Pedra 60/60 | 6 golpes, desgaste 6 | 4 golpes, 24 Ki, desgaste 8 | Poupa 2 golpes por 24 Ki (12 por golpe poupado) |
| Veio de estanho médio já rachado (2 de 6 feitos), Picareta de Pedra 38/50 | 4 golpes, desgaste 4 | 3 golpes, 12 Ki, desgaste 5 | Poupa 1 golpe por 12 Ki |
| Jazida grande de jade inteira, Picareta Lapidada 9/140 | 7 golpes, desgaste 7; sobram 2 | 5 golpes, 24 Ki, desgaste 9; a picareta **termina quebrada** | Vale só se a pressa importar mais que a peça. A previsão avisa "a peça termina quebrada" |

**Quando vale gastar Ki:** em alvo inteiro e grande, cada golpe poupado custa uns 12 de Ki. O Ki volta 0,5 por segundo,
então 24 de Ki levam uns 48 s. Num alvo quase no fim, o reforço poupa 1 golpe ou nenhum, e nesse caso não cobra nada.

## Comportamento implementado

- **Ligar:** com machado, picareta ou pá na mão, segure o modificador e o corte. O personagem junta Ki na lâmina (o mesmo
  gesto e o mesmo tempo do Reforço) e liga o **Reforço da ferramenta**, sem gastar Ki. Valem até 6 golpes reforçados.
  Sem Ki para um golpe, ou com a peça quebrada, o gesto recusa e diz por quê. Com a faca, o gesto vira este reforço quando
  nenhum bicho ameaça por perto, e ele vale só no bambu.
- **Um golpe, uma decisão:** antes de tocar no alvo, o jogo confere se o golpe vai tirar trabalho de verdade. Se não vai,
  não gasta Ki nem desgaste:
  - no ar: "Golpe no ar: o reforço não gastou nada.";
  - no toco: "Este toco já foi cortado…";
  - num veio esgotado: "Este veio já se esgotou…";
  - com a ferramenta errada, numa pedra sem veio ou numa terra que a pá recusa, a frase de sempre ganha "O reforço não
    gastou nada.".

  Se o golpe vai tirar trabalho, ele sai reforçado ou normal, e isso define juntos o trabalho (força × 1,5), o Ki (6) e o
  desgaste (2 no lugar de 1).
- **Uma vez por golpe:** um golpe que alcança dois alvos decide e paga uma vez. Duas formas visuais do mesmo alvo contam
  uma vez, porque o golpe guarda o `PlaceId`. O desgaste sai uma vez, da unidade que golpeou. Se o golpe pegou um lobo
  (desgaste 1) e depois uma árvore reforçada, cobra só a diferença até 2.
- **Troca para a reserva:** se a ferramenta quebra no meio do golpe e a outra igual vai para a mão (regra do atalho da
  T18b), a reserva só trabalha a partir do próximo golpe.
- **Sem Ki no meio do trabalho:** o golpe sai normal e avisa uma vez por gesto. O reforço continua ligado e volta a pagar
  quando o Ki voltar.
- **Desliga:** quando os golpes reforçados acabam ("Reforço da ferramenta: acabou.") ou quando outro item vai para a mão.
  Trocar para outra unidade do mesmo item não desliga.
- **Cargas de combate:** golpes de machado, picareta e pá não gastam as cargas. A espada não brilha enquanto a ferramenta
  está na mão, e na volta para a espada as cargas estão lá.
- **Prática (T20):** Lenhador e Minerador continuam contando o trabalho **realmente descontado** do alvo
  (`TrainWork(e, trabalho depois − trabalho antes)`). O reforço termina o alvo antes, sem prática a mais nem a menos. Os
  bônus de grau aprovados na T18b não mudaram. O conserto continua com a prática própria de Fabricação.
- **Previsão:**
  - etiqueta de frente para o alvo: "cortar pinheiro (6 golpes · reforçado 4)";
  - rodapé: "Pinheiro · normal: 6 golpes, desgaste 6 · reforçado: 4 golpes, 24 Ki, desgaste 8", ou "Pinheiro (2/6 feito) · …"
    quando já está pela metade;
  - a previsão avisa "a peça termina quebrada", "não termina: a peça quebra no Nº golpe" e "o Ki de agora dá para N
    reforçado(s)";
  - a pá mostra o mesmo, de frente para a terra.

  Na bolsa, cada unidade de ferramenta mostra a conta do alvo inteiro para cada resistência que ela trabalha, com a
  durabilidade daquela unidade, até 6 linhas. O caminho normal sempre aparece com golpes e desgaste.
- **Sinais:** a cabeça da ferramenta brilha em azul enquanto o reforço está ligado, e a linha do Ki mostra "ferramenta N"
  (golpes reforçados que restam).

## Quero mudar isto → arquivo → campo

| Quero mudar isto | Arquivo | Campo |
|---|---|---|
| Quanto o golpe reforçado rende | `assets/data/combat_techniques.json` | `ki_reinforce.tool.work_mult` (1,5) |
| Ki por golpe reforçado | idem | `ki_reinforce.tool.ki_per_hit` (6) |
| Quantos golpes um gesto cobre | idem | `ki_reinforce.tool.hits` (6) |
| Quais ferramentas recebem o reforço | idem | `ki_reinforce.tool.applies_to` |
| Onde a faca pode reforçar | idem | `ki_reinforce.tool.only_on.faca` (`["bambu"]`) |
| Pagar só quando poupa golpe (ou reforçar sempre) | idem | `ki_reinforce.tool.economic_last_hit` (true) |
| O golpe reforçado pode quebrar a peça (ou recusar e sair normal) | idem | `ki_reinforce.tool.break_on_reinforced` (true) |
| Desgaste do golpe reforçado de cada ferramenta | `assets/data/plains/plains_items.json` (machados, picaretas, pás); `assets/data/equipamento/armas/faca_pedra.json` | `durability.per_use_reinforced` (2) |
| Desgaste reforçado padrão (ferramenta sem o campo acima) | `combat_techniques.json` | `ki_reinforce.tool.reinforced_wear_mult` (2 × `per_use`) |
| As frases da previsão e dos motivos | `assets/data/plains/plains_hud.json` | `tool_ki.*` |
| O nome que aparece | `combat_techniques.json` | `ki_reinforce.tool.name` |

## Arquivos

- `src/Items/ToolKi.cs` (novo): as regras puras. `ToolKiRules.Decide` decide um golpe e é a mesma função usada na
  previsão (`ToolKiRules.Plan`). Também estão aqui `FewestStrikes` e `Saves` (o golpe econômico) e `ToolKiSettings`.
- `src/Plains/PlainsGame.ToolKi.cs` (novo): o gesto, uma decisão por golpe, o pagamento, os motivos, a previsão na
  etiqueta, no rodapé e na bolsa, e a conta da pá.
- `src/Plains/PlainsGame.cs`: o golpe no elemento (sondagem pura, depois decisão, trabalho, prática, Ki e desgaste), as
  recusas e a previsão.
- `src/Plains/PlainsGame.Dig.cs`: a pá reforçada e a previsão da terra.
- `src/Plains/PlainsGame.Durability.cs`: o desgaste uma vez por golpe com complemento até o reforçado, a reserva só no
  próximo golpe e as linhas da bolsa.
- `src/Player/Player.cs`: o gesto com ferramenta, as cargas guardadas e o brilho na cabeça da ferramenta.
- `src/Combat/TechniqueData.cs` (`KiReinforce.Tool`), `src/Items/Durability.cs` (`PerUseReinforced`),
  `src/Game/HudSettings.cs` (`ToolKiTexts`) e `src/Plains/PlainsHud.cs` ("ferramenta N" na linha do Ki).
- Dados: `combat_techniques.json`, `plains_items.json`, `faca_pedra.json`, `plains_hud.json`.
- Documentos:
  - `design/gdd/world-resources.md`: as regras, as fórmulas, os casos de borda, os ajustes e os critérios;
  - `design/gdd/durabilidade.md`: o desgaste reforçado;
  - `assets/data/equipamento/LEIA-ME.md`;
  - a ficha da T05b, o README de tarefas e os testes pendentes.

## Implementado, pendente e observado

- **Implementado e compilado:** tudo o que está acima.
- **Observado em jogo:** nada. Não abri o jogo, conforme o pedido.
- **Não feito:** as "lascas maiores no golpe reforçado" da ficha. O jogo ainda não tem lascas de golpe; ficou só o brilho
  azul que você pediu no prompt.
- **Decisões pendentes, independentes desta entrega:**
  1. **Túnica verde:** ela recusa o conserto que a desfaria (decisão minha na T18b). Falta você confirmar.
  2. **Preparos da fogueira (T19):** a qual ofício cada preparo dá prática (a rota de XP e ofício). Continua esperando
     aprovação.
  3. **O golpe econômico generalizado** (acima): confirmar ou voltar à regra literal.
- **Fica para depois:** Bastão e Pesada, na entrega de armas. O desconto de Ki do jade é da T18c.
- **Testes:** os testes antigos que conferem o formato 2 do save e o "×N" da bolsa continuam na lista da T18b e não foram
  mexidos nesta rodada.

## Roteiro curto para experimentar depois

1. Fabrique um Machado de Pedra e pare de frente para um pinheiro inteiro. Leia a etiqueta ("6 golpes · reforçado 4") e o
   rodapé. Abra a bolsa e veja a conta na casa do machado.
2. Segure o modificador e o corte. A cabeça do machado brilha e a linha do Ki mostra "ferramenta 6". Derrube o pinheiro:
   são 4 golpes, o Ki cai 24 e o machado vai de 60 para 52.
3. Com o reforço ainda ligado, golpeie o ar e depois o toco. Leia as frases e confira que o Ki e o machado ficaram iguais.
4. Ligue o Reforço de combate na espada, troque para o machado, corte um pouco e volte: as cargas continuam na linha do Ki.
5. Corte um salgueiro reforçado. Os dois primeiros golpes brilham e os dois últimos saem normais ("reforçar não pouparia
   golpe").
6. Na caverna, com uma Picareta Lapidada bem gasta, olhe a previsão diante da jazida grande de jade. Ela avisa quando a
   peça termina quebrada.
