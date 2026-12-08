# Prompt — Meio — implementação

Trabalhe em **Primeira ruptura, pistas antes do nível 10** (T13) no SpiritOfMurin.

## Objetivo

Dar uma pista antes do teto e mostrar na ficha qual descoberta falta ao chegar ao limite.

## Referências e regras

Leia `AGENTS.md` e seus imports, `project.yaml`, `docs/contexto-para-assistentes.md` e `docs/elementos/PADRAO.md`. Preserve alterações de outras tarefas e mantenha valores de ajuste nos dados. Mostre o rascunho e peça aprovação para editar os caminhos propostos. Preserve decisões anteriores e use o padrão visual procedural do projeto.

- `design/gdd/reinos-cultivo.md`
- `src/Plains/PlainsGame.Realm.cs`
- `src/Progression/Realms.cs`
- `assets/data/reinos/reinos.json`

## Passos

1. Confira `git status --short`, as referências e `promp-codex/02-primeira-ruptura/RELATORIO.md`. Use as decisões aprovadas da fase anterior quando existirem.
2. Reaproveite AddClue, os indicadores do reino e os textos do sistema. Faça a pista antecipada aparecer uma vez no gatilho aprovado e mostre a próxima compreensão pendente a partir do progresso real. Preserve teto, XP guardada e perdida e as descobertas que já contam para personagens antigos.
3. Comece pela decisão aprovada no diagnóstico. Se houver história formal, aplique a skill `dev-story`. Use `create` se o escopo aprovado incluir um elemento novo. Confira o diff e rode `dotnet build` se houver C#. Registre o que foi entregue e os riscos pendentes.

## Encerramento

Informe o resultado desta fase, o próximo passo e qualquer dependência que bloqueie o avanço. Quando autorizado, atualize `promp-codex/02-primeira-ruptura/RELATORIO.md` com o que foi confirmado.
