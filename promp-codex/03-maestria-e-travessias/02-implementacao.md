# Prompt — Meio — implementação

Trabalhe em **Maestria, primeira execução e travessias** (Atelier 04) no SpiritOfMurin.

## Objetivo

Apresentar cedo uma oportunidade reconhecível para cada passo e explicar o primeiro uso válido no Livro.

## Referências e regras

Leia `AGENTS.md` e seus imports, `project.yaml`, `docs/contexto-para-assistentes.md` e `docs/elementos/PADRAO.md`. Preserve alterações de outras tarefas e mantenha valores de ajuste nos dados. Mostre o rascunho e peça aprovação para editar os caminhos propostos. Preserve decisões anteriores e use o padrão visual procedural do projeto.

- `design/gdd/maestria-travessias.md`
- `src/Plains/MasteryRules.cs`
- `src/Plains/PlainsGame.Mastery.cs`
- `assets/data/plains/plains_travessias.json`
- `assets/data/combat_techniques.json`

## Passos

1. Confira `git status --short`, as referências e `promp-codex/03-maestria-e-travessias/RELATORIO.md`. Use as decisões aprovadas da fase anterior quando existirem.
2. Reuse fauna e travessias existentes. Use o contador de prática como fonte para a primeira explicação no Livro e preserve as metas 100/150, o reino exigido e a recompensa da Escarpa. Evite mudar a geração se um encontro existente cumprir a função. Se precisar mexer na posição, proponha antes como preservar as jornadas antigas.
3. Comece pela decisão aprovada no diagnóstico. Se houver história formal, aplique a skill `dev-story`. Use `create` se o escopo aprovado incluir um elemento novo. Confira o diff e rode `dotnet build` se houver C#. Registre o que foi entregue e os riscos pendentes.

## Encerramento

Informe o resultado desta fase, o próximo passo e qualquer dependência que bloqueie o avanço. Quando autorizado, atualize `promp-codex/03-maestria-e-travessias/RELATORIO.md` com o que foi confirmado.
