# Prompt — Meio — implementação

Trabalhe em **Trilha do Riacho, Juca e retorno ao Cais** (T14a) no SpiritOfMurin.

## Objetivo

Chegar ao Cais por sinais da paisagem, encontrar Juca no horário previsto e ter um motivo para voltar. A pista de Tomé sobre a víbora é um desvio opcional.

## Referências e regras

Leia `AGENTS.md` e seus imports, `project.yaml`, `docs/contexto-para-assistentes.md` e `docs/elementos/PADRAO.md`. Preserve alterações de outras tarefas e mantenha valores de ajuste nos dados. Mostre o rascunho e peça aprovação para editar os caminhos propostos. Preserve decisões anteriores e use o padrão visual procedural do projeto.

- `promptgpt/T14a-decisoes-pendentes.md`
- `user-docs/tasks/T14-npcs-biomas-assentamentos.md`
- `design/gdd/vilarejo.md`
- `user-docs/relatorios/2026-12-06-t14a-prancha-trilha-do-riacho.html`

## Passos

1. Confira `git status --short`, as referências e `promp-codex/01-trilha-do-riacho/RELATORIO.md`. Use as decisões aprovadas da fase anterior quando existirem.
2. Implemente apenas as partes aprovadas da T14a que ainda faltarem. Reuse geração por semente, relógio, interações e caderno existentes. Preserve assentamento, travessias, rota desobstruída e compatibilidade com jornadas antigas; confira os desvios e o retorno de Juca previstos na T14a. Aproveite a pista de Tomé e a compra já previstas, sem duplicar o diálogo nem criar missão obrigatória.
3. Comece pela decisão aprovada no diagnóstico. Se houver história formal, aplique a skill `dev-story`. Use `create` se o escopo aprovado incluir um elemento novo. Confira o diff e rode `dotnet build` se houver C#. Registre o que foi entregue e os riscos pendentes.

## Encerramento

Informe o resultado desta fase, o próximo passo e qualquer dependência que bloqueie o avanço. Quando autorizado, atualize `promp-codex/01-trilha-do-riacho/RELATORIO.md` com o que foi confirmado.
