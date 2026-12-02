# T20: ofícios com nível, barra e marcos

*2026-12-02 · ficha: [T20](../tasks/T20-proficiencias-longas.md) · GDD: [plains-progression.md §3.4](../../design/gdd/plains-progression.md) · prompt: `promptgpt/pos-t13/02-T20-proficiencias-longas.md`*

**Situação:** implementado e compilado (`dotnet build`: 0 erros, 4 avisos antigos). **Testes aguardam solicitação do
criador.** Pela regra de testes, não abri o jogo, não rodei o Painel, não fiz capturas nem vídeos.

## Suas decisões (2026-12-02)

| Pergunta | Escolha |
|---|---|
| Níveis e graus | **1–50**, Iniciante no **10**, Adepto no **25**, Mestre no **40**; prática do nível L ao L+1 = round(10 × 1,07^(L−1)) |
| Ofícios de hoje mais lentos? | **Todos na curva nova** |
| Jornadas antigas | **O grau vira o nível do marco, e as chaves antigas continuam valendo** |
| Alquimista antes das poções | **Não aparece** |
| XP do personagem pela prática | **Só nos marcos** |

## Quanto custa cada marco (os exemplos que você usou para escolher)

Hipóteses: recurso comum, qualquer ferramenta (a ferramenta não muda o total) e o bônus de variedade de +10 contado uma
vez. Cortar outras espécies e minerar outros minérios acelera.

| Marco | Prática | Pinheiros (6 de trabalho + 4 ao derrubar) | Rochas de ferro (7 + 4) | Veios grandes de ferro (11 + 4) | Peças fabricadas (~5 cada) | Carcaças esfoladas (10) |
|---|---|---|---|---|---|---|
| Nível 10 · Iniciante | 119 | 11 | 10 | 8 | 8 | 10 |
| Nível 25 · Adepto | 582 | 58 | 52 | 39 | 95 | 57 |
| Nível 40 · Mestre | 1855 | 185 | 168 | 123 | 349 | 184 |
| Nível 50 | 3787 | 378 | 344 | 252 | 736 | 377 |

## O que foi implementado

- **Curva e graus em dados** (`plains_progression.json → skill_curve`). O nível vai de 1 a 50, e os graus Bruto,
  Iniciante, Adepto e Mestre são marcos nos níveis 10, 25 e 40. O código continua lendo o grau 0–3, por isso todos os
  benefícios existentes funcionam como antes (pele, carne, ossos, erva, pegadas, pulso de Ki do raro, leitura da
  escavação).
- **Três ofícios novos:**
  - **Lenhador** (árvores e bambu) e **Minerador** (veios): cada golpe dá o trabalho que tirou de verdade, limitado ao
    que faltava. Um veio minerado pela metade guarda o trabalho feito, e ao voltar só conta o resto. Ao derrubar ou
    esgotar, +4. Na primeira árvore ou no primeiro veio de cada espécie, +10. Ferramenta melhor e Reforço de Ki terminam
    antes, com o mesmo total. Golpe sem trabalho (ferramenta errada, toco, pedra sem veio, ar) dá zero.
  - **Fabricação:** cada receita feita na bancada dá +1 por ingrediente e +2 por peça. A primeira peça de cada tipo dá
    +10 (a identidade é o campo `discovery` da receita; vazio = o item que sai). Equipar e usar os bolsos G e H não
    contam.
- **Ofícios antigos na mesma curva:** +10 por coisa nova. A chave registra a carcaça, a parte, a planta ou a trilha, e
  repetir não conta. O primeiro de cada animal ou planta dá mais +10. Assar carne dá +3 por peça ao Preparo de Caça.
- **Variedade por espécie:** campo `species` em 61 JSON de elementos (pinheiro, salgueiro, bambu e os 12 minérios). As
  variantes contam como a mesma espécie.
- **Benefícios em dados:** saiu o texto fixo de `Proficiencies.Benefit`, e os textos ficam em
  `skills.<id>.benefits`. Lenhador e Minerador ganharam efeito real, também em dados:
  - **Iniciante:** +5% de chance de bônus;
  - **Adepto:** +1 do material principal (tora, vara de bambu, minério);
  - **Mestre:** +1 do material principal e +10% de chance de bônus.
  A Fabricação tem os textos dos graus marcados como reservados para a durabilidade da T18b.
- **XP só nos marcos:** Iniciante +10, Adepto +25, Mestre +50 (`xp.skill_milestone`). A XP passa pela XP normal, então,
  na trava do reino, vai para a reserva da T13. A prática e os níveis de ofício continuam subindo durante a trava. Saiu
  o `xp.practice` (1 XP por prática).
- **Jornadas antigas:** o grau que a jornada tinha vira o nível do marco, com a barra no começo (Iniciante → 10,
  Adepto → 25, Mestre → 40). Quem já era Mestre continua Mestre, com a extração espiritual e os bônus. As chaves antigas
  continuam valendo. A jornada passa a gravar `skill_practice` com casas decimais, mais `skill_variety` e `skill_last`.
- **Ficha (C), agora com 600 px de largura:**
  - abaixo dos atributos, uma linha por ofício: nome, grau, nível, barra desenhada e atual/necessário com vírgula
    ("3,5/10"; "máximo" no 50). As colunas são medidas com a fonte em uso (Silkscreen 8), para caber "Preparo de Caça"
    e "Rastreamento";
  - W/S ou o mouse selecionam a linha, e a caixa da direita mostra o benefício de agora, o próximo marco (nível, grau,
    quanto falta e o benefício) e o último ganho com o motivo (por exemplo "+1 de prática: golpe em Pinheiro (3/6 do
    trabalho)"). Antes do primeiro ganho, ela mostra como o ofício sobe;
  - E e Enter numa linha de ofício não gastam ponto;
  - o reino ficou sob a caixa da direita.
- **Avisos no jogo:** marco alcançado (com o benefício e a XP), nível de ofício novo e, nos ofícios antigos, cada ganho.
  Golpes de machado e picareta somam em silêncio, e a ficha mostra o motivo.

## Decisões pendentes (para quando você quiser)

1. **Benefícios novos de Lenhador e Minerador.** Os números (+5% / +1 / +1 e +10%) são proposta minha, em dados (`skills.lenhador` e `skills.minerador` → `extra_yield`, `bonus_chance`).
2. **Fabricação sem efeito por grau** até a T18b (durabilidade e qualidade). Os textos dizem "reservado".
3. **Assar carne vale 3 por peça.** É menos que uma carcaça, para o fogo não virar o caminho mais rápido. O valor fica em `skill_practice.cook_per_piece`.
4. **Alquimista** está em dados com `hidden: true`. Quando as poções existirem, é só trocar para `false` e escrever o `how`.

## Observação real em jogo

Nenhuma. Nada disto foi aberto nem visto rodando. A largura das colunas com a Silkscreen e a ficha de 600 px também só
foram calculadas.

## Roteiro curto para experimentar depois

1. Abra uma **jornada antiga** que já tinha Esfolar Mestre: na ficha (C), Esfolar deve estar no **nível 40 · Mestre**, com a
   barra no começo, e a Presa Espiritual do javali continua saindo com Ki.
2. Pegue o machado e corte **um pinheiro**: a cada golpe a barra do Lenhador anda um pouco. Ao cair, vem o aviso com
   "+4 ao terminar". Na primeira árvore aparece também "+10 pela primeira vez: pinheiro". Selecione a linha do Lenhador
   e leia o último ganho.
3. Minere **metade de uma rocha de ferro**, afaste-se, volte e termine: o total do Minerador deve ser 7 + 4 (+10 se for o
   primeiro ferro), sem contar duas vezes.
4. Bata com a picareta num **toco** ou com o machado numa rocha: nada muda na barra.
5. Na bancada, fabrique **uma Tocha** (2 ingredientes, 1 peça): Fabricação +4, mais +10 na primeira.
6. Com o personagem na **trava do nível 10**, corte árvores até um marco: o ofício sobe, e a XP do marco vai para a reserva.

## Quero mudar isto → arquivo → campo

| Quero mudar | Arquivo | Campo |
|---|---|---|
| O ritmo (prática por nível) | `assets/data/plains/plains_progression.json` | `skill_curve.base`, `skill_curve.growth` |
| O nível máximo | idem | `skill_curve.max_level` |
| Onde ficam Iniciante, Adepto e Mestre | idem | `skill_curve.grade_levels` |
| Prática por golpe e ao terminar | idem | `skill_practice.per_work`, `skill_practice.finish_bonus` |
| Bônus da primeira espécie, animal, planta ou peça | idem | `skill_practice.variety_bonus` |
| Prática dos ofícios antigos por coisa nova | idem | `skill_practice.per_key` |
| Prática por carne assada | idem | `skill_practice.cook_per_piece` |
| Prática da Fabricação | idem | `skill_practice.craft_per_input`, `skill_practice.craft_per_piece` |
| Qual família treina qual ofício | idem | `skill_practice.by_family` |
| Texto do benefício de cada grau | idem | `skills.<id>.benefits` |
| +material e +chance de Lenhador e Minerador | idem | `skills.<id>.extra_yield`, `skills.<id>.bonus_chance` |
| Mostrar o Alquimista | idem | `skills.alquimia.hidden` |
| Frase "como sobe" na ficha | idem | `skills.<id>.how` |
| XP ao chegar a cada grau | idem | `xp.skill_milestone` |
| Espécie de uma árvore ou minério (o bônus de variedade) | `assets/data/elements/<família>/<id>.json` | `species` |
| Identidade de descoberta de uma receita | `assets/data/plains/plains_items.json` | `recipes[].discovery` |
| Colunas e altura das linhas na ficha | `src/Game/SheetPanel.cs` | `DrawSkills`, `SkillH`, `LeftW`, `PreviewH` |

## Arquivos

- Código:
  - `src/Progression/Proficiencies.cs` (reescrito);
  - `src/Progression/ProgressionData.cs` (`SkillCurve`, `SkillPractice`, `SkillDef`);
  - `src/Plains/PlainsGame.cs` (`Train`, `TrainWork`, rendimento por grau, fabricação, ficha);
  - `src/Game/SheetPanel.cs` (linhas dos ofícios);
  - `src/Plains/PlainsHud.cs` (largura da ficha);
  - `src/Elements/ElementDef.cs` (`Species`), `src/Elements/ResourceRules.cs` (chance somada), `src/Items/ItemCatalog.cs` (`Discovery`);
  - `src/Save/SaveGame.cs` (campos novos);
  - a variedade em `PlainsGame.Deer/Hawk/Wolf/Dig/Riacho.cs`.
- Dados: `plains_progression.json` e 61 JSON de elementos (`species`).
- Testes existentes ajustados **só para compilar** com a API nova (sem testes novos, sem rodar):
  - `FaunaCheck.cs`, que usa `RestoreLegacy`;
  - `InsetosCheck.Game.cs`, porque a prática agora é número com casas;
  - `JourneyCheck.cs`, porque a primeira trilha não chega mais a Iniciante;
  - `ProgressionTests.cs`, onde `NextThreshold` virou `NextGradeLevel`. As afirmações desse teste ainda descrevem os graus antigos (ver [testes-pendentes.md](../tasks/testes-pendentes.md) → T20).
- Documentos:
  - GDD §3.4, Formulas e Tuning Knobs;
  - ficha da T20;
  - testes pendentes;
  - índice das tarefas.
