# T20 — Proficiências mais longas e legíveis

**Estado:** **feita em 2026-12-02** (implementada e compilada; testes aguardam o criador; [relatório](../relatorios/2026-12-02-t20-proficiencias.md)) · **Frente:** progressão · **Depende de:** T06 (ficha), T13 (nível do personagem separado da proficiência) · **Combina com:** T05b (o reforço não pode acelerar a prática), T19 (fabricar conta), T18b (fabricar e consertar contam) · **Origem:** pedido do criador de 2026-12-02 ("proficiências mais longas e legíveis"); `design/gdd/plains-progression.md` §3.4 · **Tamanho estimado:** 3 sessões (curva e conversão; ofícios novos; ficha)

## Objetivo do jogador

Abrir a ficha e ver, para cada ofício, o nível, a barra de prática ("37/49"), o nome do grau e o que o próximo marco vai
dar. Sentir, ao longo de horas, que cortar, minerar, esfolar e fabricar deixa a mão mais firme. Ser recompensado por
trabalho de verdade e por variar, nunca por bater num toco já cortado. E saber que a trava do reino (nível 10 até a
ruptura) não para a prática dos ofícios.

## O que o jogo já faz (conferido no código em 2026-12-02)

- **Quatro proficiências:** Esfolar, Preparo de Caça, Erboristeria, Rastreamento (`src/Progression/Proficiencies.cs`,
  `SkillIds`). Graus 0–3 com os nomes `Bruto`, `Iniciante`, `Adepto`, `Mestre`
  (`assets/data/plains/plains_progression.json → grade_names`).
- **Limiares curtos:** `skills.<id>.thresholds` = Esfolar `[1, 4, 9]`, Preparo `[1, 4, 9]`, Erboristeria `[2, 5, 10]`,
  Rastreamento `[1, 3, 6]`. Esfolar Iniciante sai com **uma** carcaça.
- **Cada prática conta uma vez por coisa:** `AddPractice(skill, key)` só soma se a chave for nova (a carcaça, a planta, a
  trilha). Reabrir uma carcaça ou reexaminar uma pegada não dá nada. Cada prática nova também dá XP
  (`xp.practice: 1`).
- **Benefício de cada grau** em texto fixo no código (`Proficiencies.Benefit`), mostrado na ficha. Os efeitos em si
  estão em `HarvestRules` (pele por grau, carne extra, erva melhor) e nos animais (Rastreamento).
- **Save:** `SaveData.Practice` (prática por ofício) e `SaveData.PracticeKeys` (chaves já contadas), em
  `src/Save/SaveGame.cs`.
- **Cortar e minerar não contam prática:** `PlainsGame.OnElementUsedUp` dá só XP (`e.Def.Xp`, por exemplo 3 no pinheiro).
  **Fabricar** dá XP só na primeira vez de cada receita (`xp.first_craft: 5`, lista `Crafted` no save).
- **Golpe sem trabalho já é reconhecível:** `ResourceRules.Strike` devolve `AlreadyDepleted`, `WrongTool` ou
  `NotWorkable` quando o golpe não faz nada.
- **T13 (decidida):** reinos Reunião de Ki → Refinamento de Ki → Fundação de Ki; teto do primeiro reino no nível 10; a
  XP recebida na trava fica guardada até o equivalente a um nível. A trava é do **nível do personagem**, não dos ofícios.

## O que falta

1. **Níveis de ofício** (proposta: 1 a 20) com barra de prática "atual/necessário" e os quatro graus como marcos
   (por exemplo Iniciante no 5, Adepto no 10, Mestre no 15; o 20 fica reservado a decidir).
2. **Ficha:** por ofício, uma linha com nível, grau, barra e "Próximo marco (nível 10): pele intacta". Ao passar o
   mouse, o que conta prática nesse ofício.
3. **Ofícios novos:** **Fabricação**, **Lenhador** e **Minerador**, ao lado dos quatro de hoje. **Alquimista** fica
   reservado para a fase das poções (aparece só como "ainda não descoberto", ou não aparece; decisão abaixo).
4. **Prática pelo trabalho feito:**
   - Lenhador e Minerador: a prática de cada golpe é o trabalho que ele de fato tirou da árvore ou do veio, mais um bônus
     ao terminar. Golpe no ar, no toco, no veio esgotado ou com a ferramenta errada dá zero. Ferramenta melhor ou reforço
     de Ki terminam mais rápido, mas a árvore inteira vale o mesmo.
   - Fabricação: pontos pelos ingredientes gastos, bônus na primeira vez de cada receita e menos pontos para a mesma
     receita repetida muitas vezes seguidas.
   - Esfolar, Preparo, Erboristeria e Rastreamento: continuam contando uma vez por coisa, agora com pontos maiores e
     bônus por espécie nova.
5. **Variedade:** a primeira árvore de cada espécie, o primeiro veio de cada minério, a primeira carcaça de cada animal
   dão um bônus (uma vez por jornada).
6. **Benefícios por marco em dados** (sai o texto fixo do código), e benefícios novos para Lenhador (mais toras, mais
   chance de resina), Minerador (mais pedra, mais chance de quartzo) e Fabricação (peças com mais durabilidade, com a
   T18b).
7. **Conversão de jornadas antigas** sem perder nada: quem é Adepto continua Adepto.
8. **A trava do reino não para os ofícios:** no nível 10 travado, cortar e fabricar continuam subindo os ofícios. A XP
   do personagem que vier da prática segue a regra da T13 (guardada até um nível).

### Curva proposta (em dados)

Prática para ir do nível L ao L+1 = `arredondar(10 × 1,22^(L−1))`. Total acumulado:

| Nível | Prática total | Lenhador (pinheiro = 6 de trabalho + 4 ao derrubar = 10) | Minerador (rocha de ferro = 7 + 4 = 11; jade grande = 14 + 4 = 18) | Fabricação (exemplo) |
|---|---|---|---|---|
| 5 (Iniciante) | 55 | ~5 pinheiros (menos com o bônus de espécie) | ~5 rochas de ferro | as 5 ou 6 primeiras receitas diferentes |
| 10 (Adepto) | 226 | ~20 árvores | ~20 veios | ~40 peças variadas |
| 15 (Mestre) | 690 | ~65 árvores | ~40 veios grandes | ~120 peças |
| 20 | 1942 | ~180 árvores (umas 2 horas só cortando) | ~110 veios grandes | ~350 peças |

Fabricação (proposta): pontos = soma das quantidades de ingredientes gastos; +10 na primeira vez de cada receita; a
partir da 6.ª vez seguida da mesma receita, metade. Tiras de amarração valem 1.

## Dependências

- **T06:** ficha (espaço para a barra e o marco).
- **T13:** separa nível do personagem, reino e proficiência; a trava não pode tocar nos ofícios.
- **T05 / T05b:** `ResourceRules.Strike` (trabalho por golpe); o reforço termina mais rápido sem dar prática a mais.
- **T19 / T18b:** fabricar fogueira, comida, roupas e consertar contam para Fabricação; o benefício de Fabricação em
  durabilidade precisa da T18b (até lá, fica descrito e desligado).

## Decisões abertas (do criador)

> **Respondidas em 2026-12-02:** níveis **1–50** com graus em **10 / 25 / 40** (crescimento 1,07); **todos** os ofícios na
> curva nova; conversão **grau → nível do marco + chaves antigas**; Alquimista **não aparece**; XP **só nos marcos**
> (10 / 25 / 50). As opções abaixo ficam como registro.

1. **Quantos níveis e onde ficam os graus?** A) 1–20, Iniciante 5, Adepto 10, Mestre 15, o 20 sem nome por enquanto;
   B) 1–10, um grau a cada 3 níveis; C) 1–30, para durar mais. Recomendação: **A**.
2. **Os ofícios de hoje ficam mais lentos?** Hoje Esfolar Iniciante sai com uma carcaça.
   - A) sim, todos na curva nova (mais horas, como você pediu);
   - B) o primeiro marco continua rápido (uma ou duas carcaças) e só os seguintes ficam longos;
   - C) só os ofícios novos usam a curva longa.
   Recomendação: **B**. O jogador sente o primeiro ganho logo e as horas aparecem depois.
3. **Conversão das jornadas antigas.** A) cada grau vira o nível do marco (Iniciante → 5, Adepto → 10, Mestre → 15) e a
   prática que sobrava vira barra parcial; B) a prática antiga é multiplicada para a escala nova; C) A, e as chaves antigas
   continuam valendo para não contar duas vezes. Recomendação: **C**.
4. **Alquimista na ficha antes das poções:** A) não aparece; B) aparece apagado, "ainda não descoberto"; C) aparece com
   uma pista de onde aprender. Recomendação: **A** (não promete o que ainda não existe).
5. **XP do personagem pela prática:** A) continua 1 por prática nova; B) só nos marcos (por exemplo 10 XP ao chegar a um
   grau); C) nenhuma. Recomendação: **B**, para cortar 180 árvores não virar o jeito mais rápido de subir de nível.

## Dados editáveis (proposta)

- `assets/data/plains/plains_progression.json`:
  - `skill_curve`: `{ "base": 10, "growth": 1.22, "max_level": 20, "grade_levels": [5, 10, 15] }`;
  - `skills.<id>`: `name`, `first_grade_fast` (decisão 2), `variety_bonus`, e os ofícios novos `fabricacao`,
    `lenhador`, `minerador` (com `alquimia` reservado e `hidden: true`);
  - `practice.lenhador`: `per_work: 1`, `finish_bonus: 4`; `practice.minerador`: idem;
    `practice.fabricacao`: `per_input: 1`, `first_recipe_bonus: 10`, `repeat_after: 5`, `repeat_mult: 0.5`;
  - `skill_benefits.<id>.<grau>`: texto e números de cada marco (sai o `switch` de `Proficiencies.Benefit`).
- `xp.practice` / `xp.skill_milestone` (decisão 5).

## Critérios de conclusão (jogáveis)

1. A ficha mostra, para cada ofício, nível, grau, barra "atual/necessário" e o benefício do próximo marco.
2. Derrubar um pinheiro com o Machado de Pedra soma 10 de prática de Lenhador; com o Lapidado, também 10; com reforço,
   também 10.
3. Bater no toco, no veio esgotado, no ar ou com a ferramenta errada não muda a barra.
4. A primeira árvore de uma espécie nova dá o bônus de variedade, uma vez.
5. Fabricar a mesma receita muitas vezes seguidas passa a dar menos, e a ficha explica por quê ao passar o mouse.
6. No nível 10 travado (T13), cortar e fabricar continuam subindo os ofícios.
7. Uma jornada antiga com Esfolar Adepto abre com Esfolar no nível do marco de Adepto e os mesmos benefícios.

## Exemplos jogáveis

- **A primeira manhã do lenhador:** derrubo três pinheiros (10 cada) e um salgueiro (5 + 4 = 9): 39 de prática, sem
  contar o bônus de espécie. A ficha mostra "Lenhador 4 · Bruto · 2/18" e "Próximo marco (nível 5): +1 tora por
  árvore".
- **O toco teimoso:** bato cinco vezes num toco por engano. Aparece "Este toco já foi cortado" e a barra não se move.
- **Jornada antiga:** continuo uma jornada de antes da T20 em que era Esfolar Mestre. A ficha mostra "Esfolar 15 ·
  Mestre" e a extração espiritual da presa continua funcionando.

## Prompt pronto para executar

```text
Tarefa T20 do SpiritOfMurin — Proficiências mais longas e legíveis.

Quero abrir a ficha e ver, em cada ofício, o nível, a barra de prática atual/necessário, o nome do grau e o que o
próximo marco dá. Quero que a prática repetida pareça evolução ao longo de horas, que trabalho de verdade e variedade
sejam recompensados e que bater num toco esgotado não dê nada.

1. Base e regra de tempo
Parta da origin/main atualizada (com a T13: confira no README de tasks). Leia GUIA.md, CLAUDE.md,
docs/elementos/PADRAO.md, user-docs/tasks/T20-proficiencias-longas.md, design/gdd/plains-progression.md (§3.1, §3.4 e
§3.7) e o GDD dos reinos da T13. Use uma worktree separada e preserve as minhas edições manuais. Não crie nem execute
testes, não abra o jogo: só a compilação final (dotnet build). Registre o que conferir em
user-docs/tasks/testes-pendentes.md.

2. O que construir
- Níveis de ofício com barra atual/necessário e os graus Bruto, Iniciante, Adepto e Mestre como marcos, curva em dados.
- Fabricação, Lenhador e Minerador ao lado de Esfolar, Erboristeria, Rastreamento e Preparo de Caça. Alquimista fica
  reservado para as poções.
- Prática pelo trabalho feito: o trabalho que cada golpe tirou, bônus ao terminar, bônus por espécie nova; golpe sem
  trabalho dá zero; ferramenta melhor e reforço de Ki não mudam o total por árvore ou veio.
- Benefícios de cada marco em dados (sai o texto fixo de Proficiencies.Benefit).
- Conversão das jornadas antigas preservando os benefícios já ganhos e as chaves de prática.
- A trava do reino (nível 10 até a ruptura) não para os ofícios.

3. Decisões que ainda preciso tomar (pergunte uma por vez, com recomendação; avance nas partes independentes)
1) Quantos níveis e onde ficam os graus: A) 1–20, graus em 5, 10 e 15; B) 1–10; C) 1–30.
2) Os ofícios de hoje ficam mais lentos? A) todos; B) o primeiro marco continua rápido; C) só os novos.
3) Conversão: A) grau vira o nível do marco; B) prática multiplicada; C) A e as chaves antigas continuam valendo.
4) Alquimista na ficha antes das poções: A) não aparece; B) apagado; C) com pista.
5) XP do personagem pela prática: A) 1 por prática nova; B) só nos marcos; C) nenhuma.

4. Fechamento
Atualize design/gdd/plains-progression.md §3.4 (curva, ofícios, exemplos de quantas árvores, veios e peças levam a cada
marco), o guia e as pendências. Relatório em user-docs/relatorios/ + índice, com a tabela "quero mudar isto → arquivo →
campo". Commits atômicos e push para a main. Envie o link do commit, o do relatório e "Implementado e compilado. Testes
aguardam solicitação do criador." (só se a compilação passou).
```
