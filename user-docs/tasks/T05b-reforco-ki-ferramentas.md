# T05b — Reforço de Ki nas ferramentas

**Estado:** feita em 2026-12-02 (implementada e compilada; testes aguardam o criador; [relatório](../relatorios/2026-12-02-t05b-reforco-ki-ferramentas.md), [prancha](../relatorios/2026-12-02-t05b-prancha-reforco-ferramentas.html), [GDD](../../design/gdd/world-resources.md)) · **Frente:** mundo · **Continua:** [T05](T05-recursos-arvores-pedras-bambus.md) (machado, picareta, golpes por elemento) · **Depende de:** T18b (desgaste por unidade), T05 · **Combina com:** T20 (prática de Lenhador e Minerador) · **Origem:** pedido do criador de 2026-12-02 ("Reforço de Ki nas ferramentas") · **Tamanho estimado:** 1,5 sessão

## Objetivo do jogador

Diante de um pinheiro ou de um veio, decidir se vale gastar Ki para terminar mais rápido. Ver antes, com números do
jogo, "normal: 6 golpes · reforçado: 4", quanto Ki isso custa e quanto a ferramenta vai gastar. Golpe errado (no ar, no
toco, com a ferramenta errada) não custa nada.

## O que o jogo já faz (conferido no código em 2026-12-02)

- **Golpe na árvore ou na rocha:** `ResourceRules.Strike` (`src/Elements/ResourceRules.cs`) soma `power` ao trabalho até a
  `toughness` do elemento e devolve `Worked`, `Depleted`, `WrongTool`, `NotWorkable` ou `AlreadyDepleted`. Quem chama é
  `PlainsGame.StrikeElement` (`src/Plains/PlainsGame.cs`), a partir de `OnBlade`.
- **Golpes por elemento:** `BagRules.Strikes` (`src/Items/BagRules.cs`) = `teto(toughness / power)`. A bolsa já mostra a
  comparação em golpes (T06).
- **Números de hoje:** pinheiro `toughness` 6, salgueiro 5, bambu 3, rocha de ferro 7, veio de ferro pequeno 5 e grande
  11, veio de jade pequeno 6, médio 9 e grande 14 (`assets/data/elements/**`). Machado e picareta de pedra `power` 1,
  lapidados `power` 2 (`plains_items.json`).
- **Reforço de Ki de combate:** `combat_techniques.json → ki_reinforce` (75 de Ki de uma vez, 3 golpes reforçados, +10% de
  dano, chance de romper a guarda). Código em `src/Player/Player.cs` (`BeginReinforce`, `UpdateReinforce`,
  `SpendReinforce`, `StrikeScale`).
- **Problema encontrado:** `SpendReinforce` gasta uma carga em **qualquer** golpe corpo a corpo, inclusive com machado ou
  picareta na mão, e `StrikeElement` **não usa** o reforço. Hoje, reforçar e bater numa árvore gasta o Ki sem efeito.
- **Não existe** desgaste (vem da T18b) nem prática de Lenhador e Minerador (vem da T20).

## O que falta

1. **Trabalho reforçado:** com a ferramenta reforçada, cada golpe produtivo faz `power × ki_work_mult` de trabalho.
2. **Custo claro:** Ki por golpe produtivo e desgaste por golpe reforçado maior que o normal, em dados.
3. **Separar tentativa de contato produtivo:** só `Worked` e `Depleted` gastam Ki e desgaste. Golpe no ar,
   `WrongTool`, `NotWorkable` e `AlreadyDepleted` não gastam nada e dizem por quê.
4. **Comparação antes do trabalho**, calculada dos dados, na bolsa e ao focar o elemento (rodapé ou etiqueta):
   "Pinheiro · normal: 6 golpes, desgaste 6 · reforçado: 4 golpes, 24 Ki, desgaste 8". Se a árvore já estiver pela metade,
   a conta usa o que falta.
5. **Relação com o Reforço de combate:** um só gesto, sem cobrar duas vezes (decisão abaixo). Golpes de ferramenta nunca
   consomem as cargas de combate.
6. **Sinal visual:** o brilho azul do Reforço (já existe na lâmina) também na cabeça da ferramenta, e lascas maiores no
   golpe reforçado.

### A conta (proposta, tudo em dados)

`golpes = teto(trabalho que falta / (power × multiplicador))` · `Ki do trabalho = golpes reforçados × ki_per_hit` ·
`desgaste do trabalho = golpes × gasto por golpe`. Com `ki_work_mult = 1,5`, `ki_per_hit = 6`, gasto normal 1 e
reforçado 2:

| Elemento (toughness) | Ferramenta (power) | Normal | Reforçado |
|---|---|---|---|
| Pinheiro (6) | Machado de Pedra (1) | 6 golpes, desgaste 6 | 4 golpes, 24 Ki, desgaste 8 |
| Salgueiro (5) | Machado de Pedra (1) | 5 golpes, desgaste 5 | 4 golpes, 24 Ki, desgaste 8 |
| Pinheiro (6) | Machado Lapidado (2) | 3 golpes, desgaste 3 | 2 golpes, 12 Ki, desgaste 4 |
| Rocha de ferro (7) | Picareta de Pedra (1) | 7 golpes, desgaste 7 | 5 golpes, 30 Ki, desgaste 10 |
| Veio de jade grande (14) | Picareta Lapidada (2) | 7 golpes, desgaste 7 | 5 golpes, 30 Ki, desgaste 10 |

O salgueiro mostra por que a comparação precisa vir dos dados: com ele, o reforço só poupa 1 golpe.

## Dependências

- **T18b (obrigatória):** desgaste por unidade; sem ela, a conta de desgaste não tem onde morar.
- **T05:** `ResourceRules`, `BagRules.Strikes`.
- **T20 (combina):** a prática de Lenhador e Minerador conta o trabalho feito, não o número de golpes, então o reforço
  não acelera nem atrasa a prática (decisão da T20).
- **T13:** o reino não muda esta conta, a menos que o criador decida.

## Decisões do criador (2026-12-02)

Custo **A** (×1,5, 6 Ki por golpe reforçado, desgaste 2). Último golpe econômico **ligado**; na implementação, ele virou "o
reforço só paga quando poupa golpe" (o ajuste está no relatório, para você confirmar). Peça quase quebrada: **o golpe
reforçado sai e a quebra**. Como ligar: **A**. Cargas de combate: **A**, ficam para a arma. **Pá e bambu** entram. Com a
faca, o gesto **decide pelo entorno**.

## Decisões abertas (do criador, antes da entrega)

1. **Como ligar o reforço na ferramenta?**
   - A) o mesmo gesto do Reforço de Ki (Shift + corte); com ferramenta na mão, ele vira "Reforço da ferramenta": não paga
     os 75 de uma vez, paga `ki_per_hit` a cada golpe produtivo, por um número de golpes ou até soltar;
   - B) segurar Shift enquanto golpeia: cada golpe produtivo com Shift é reforçado;
   - C) o Reforço de combate de hoje vale também nas ferramentas (75 de Ki, 3 golpes).
   Recomendação: **A**. Um gesto só para lembrar, e o custo acompanha o trabalho real. C cobra 75 de Ki por 2 golpes
   poupados e confunde as duas coisas.
2. **Uma carga de combate que sobrou quando troco para o machado:** A) fica guardada para a arma; B) some; C) vira
   reforço da ferramenta. Recomendação: **A**, e o golpe de ferramenta nunca a gasta.
3. **Multiplicador e custo:** `ki_work_mult` 1,5 e `ki_per_hit` 6 (proposta), ou mais forte e mais caro (2,0 e 10)?
   Recomendação: começar com **1,5 e 6** e ajustar jogando.
4. **O desgaste reforçado:** A) o dobro por golpe (proposta); B) igual ao normal (o reforço só custa Ki); C) o dobro só em
   ferramenta de pedra. Recomendação: **A**: o trabalho total fica um pouco mais caro para a ferramenta, que é a troca
   que você pediu.
5. **Bambu e pá:** o reforço vale para a faca no bambu e para a pá na terra? Recomendação: **sim para a pá, não para o
   bambu** (já cai em 3 golpes).

## Dados editáveis (proposta)

- `assets/data/combat_techniques.json → ki_reinforce`: um bloco novo `tool`:
  `{ "ki_per_hit": 6, "work_mult": 1.5, "hits": 6, "applies_to": ["machado", "picareta", "pa"] }`.
- Em cada ferramenta (`plains_items.json → tool.durability`, criado na T18b): `per_use: 1`, `per_use_reinforced: 2`.
- Texto da comparação em `assets/data/plains/plains_hud.json` (frases, para mudar sem código).

## Critérios de conclusão (jogáveis)

1. Com o Machado de Pedra e o pinheiro inteiro, a bolsa e o foco mostram "normal: 6 golpes · reforçado: 4 golpes, 24 Ki"
   e o desgaste de cada jeito; trocando para o Lapidado, os números mudam para 3 e 2.
2. Reforço ligado: o pinheiro cai em 4 golpes, gasto 24 de Ki e a ferramenta perde 8.
3. Reforço ligado e golpe no ar, num toco ou numa rocha com o machado: nenhum Ki nem desgaste gasto, e a frase diz por
   quê.
4. Ligo o Reforço de combate com a espada, troco para o machado, derrubo uma árvore, volto para a espada: as cargas de
   combate continuam lá (se a decisão 2 for A).
5. Uma árvore já pela metade mostra a conta do que falta.
6. Sem Ki para o próximo golpe reforçado, o golpe sai normal e a frase avisa uma vez.

## Exemplos jogáveis

- **Pressa ao entardecer:** quero uma tocha antes da noite. O pinheiro mostra "6 · reforçado 4". Reforço, derrubo em 4
  golpes, pego a resina e vejo o Ki cair de 100 para 76.
- **O veio grande de jade:** na Masmorra do Eco, a Picareta Lapidada está em 9/140. A conta diz "reforçado: 5 golpes,
  desgaste 10": quebraria no meio. Escolho bater normal (7 golpes, desgaste 7) e ainda sobram 2.
- **Errar não custa:** com o reforço ligado, acerto o toco que já tinha derrubado. Aparece "Este toco já foi cortado" e o
  Ki fica igual.

## Prompt pronto para executar

```text
Tarefa T05b do SpiritOfMurin — Reforço de Ki nas ferramentas.

Quero aplicar Ki no machado e na picareta para precisar de menos golpes, pagando Ki e um pouco mais de desgaste. Quero
ver antes, com os números do jogo, algo como "normal: 6 golpes · reforçado: 4", quanto Ki custa e quanto a ferramenta
gasta no trabalho inteiro. Golpe no ar, no toco ou com a ferramenta errada não pode custar nada.

1. Base e regra de tempo
Parta da origin/main atualizada (com a T18b pronta: confira no README de tasks). Leia GUIA.md, CLAUDE.md,
docs/elementos/PADRAO.md, user-docs/tasks/T05b-reforco-ki-ferramentas.md, design/gdd/world-resources.md e o relatório
da T18b. Use uma worktree separada e preserve as minhas edições manuais. Não crie nem execute testes, não abra o jogo:
só a compilação final (dotnet build). Registre o que conferir em user-docs/tasks/testes-pendentes.md.

2. O que construir
- Trabalho reforçado por golpe produtivo (power × multiplicador), Ki por golpe produtivo e desgaste reforçado, tudo em
  dados (combat_techniques.json → ki_reinforce.tool e tool.durability de cada ferramenta).
- Só golpes que fazem trabalho de verdade gastam Ki e desgaste; os outros dizem por quê e não gastam nada.
- A comparação normal × reforçado calculada dos dados, na bolsa e ao focar o elemento, usando o trabalho que falta.
- Corrigir o Reforço de combate para que golpes de ferramenta nunca gastem as cargas da arma.
- O brilho azul do Reforço na cabeça da ferramenta.

3. Decisões que ainda preciso tomar (pergunte uma por vez, com recomendação; avance nas partes independentes)
1) Como ligar: A) o mesmo gesto, pagando por golpe produtivo; B) segurar Shift ao golpear; C) o Reforço de combate vale
   também nas ferramentas.
2) Cargas de combate que sobram ao trocar para o machado: A) ficam para a arma; B) somem; C) viram reforço da ferramenta.
3) Multiplicador e Ki por golpe: 1,5 e 6, ou outros.
4) Desgaste reforçado: A) o dobro; B) igual; C) o dobro só em ferramenta de pedra.
5) O reforço vale para a pá? E para o bambu?

4. Fechamento
Atualize design/gdd/world-resources.md, o GDD da durabilidade e as pendências. Relatório em user-docs/relatorios/ +
índice, com a tabela "quero mudar isto → arquivo → campo" e a tabela de golpes da ficha recalculada com os números
finais. Commits atômicos e push para a main. Envie o link do commit, o do relatório e "Implementado e compilado. Testes
aguardam solicitação do criador." (só se a compilação passou).
```
