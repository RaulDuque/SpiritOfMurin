# Prompt — Meio — implementação

Trabalhe em **Combate, do javali ao primeiro inimigo humano** (T08j / T14) no SpiritOfMurin.

## Objetivo

Ensinar o jogador a sair da linha de um ataque e reconhecer a recuperação em um encontro novo.

## Referências e regras

Leia `AGENTS.md` e seus imports, `project.yaml`, `docs/contexto-para-assistentes.md` e `docs/elementos/PADRAO.md`. Preserve alterações de outras tarefas e mantenha valores de ajuste nos dados. Mostre o rascunho e peça aprovação para editar os caminhos propostos. Preserve decisões anteriores e use o padrão visual procedural do projeto.

- `design/gdd/combat-tracking-fauna.md`
- `user-docs/tasks/T08-fauna-expandida-chefes.md`
- `user-docs/tasks/T14-npcs-biomas-assentamentos.md`
- `src/Vale/ValeFighter.cs`

## Passos

1. Confira `git status --short`, as referências e `promp-codex/05-combate-entre-encontros/RELATORIO.md`. Use as decisões aprovadas da fase anterior quando existirem.
2. Quando a base de NPC estiver disponível e o desenho aprovado, integre um encontro inicial reutilizando estados, colisão, avisos e regras de dano do projeto. Padronize dados e desenho pela família. Preserve o javali e o discípulo e confira os sinais com assistência ligada e desligada. Elite e chefe ficam em entregas próprias.
3. Comece pela decisão aprovada no diagnóstico. Se houver história formal, aplique a skill `dev-story`. Use `create` se o escopo aprovado incluir um elemento novo. Confira o diff e rode `dotnet build` se houver C#. Registre o que foi entregue e os riscos pendentes.

## Encerramento

Informe o resultado desta fase, o próximo passo e qualquer dependência que bloqueie o avanço. Quando autorizado, atualize `promp-codex/05-combate-entre-encontros/RELATORIO.md` com o que foi confirmado.
