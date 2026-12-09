# Prompt — Fim — validação e entrega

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
2. Observe o mesmo jogador nos dois encontros sem explicar a janela do humano. Confira esquiva, abertura, dano, retorno à rotina após perder o alvo e leitura por postura e som. Registre se o jogador transferiu a leitura e em qual animação ela falhou.
3. Execute a rodada de jogo somente se o criador solicitar. Use o painel ou as cenas existentes, saves de teste e capturas do viewport quando aplicável. Registre semente, passos, evidências e resultados como PASSOU, FALHOU ou NÃO RODOU. Atualize o relatório e seu índice oficial quando autorizado. Aplique a skill `subir-git` conforme o protocolo e a autorização de commit e envio.

## Encerramento

Informe o resultado desta fase, o próximo passo e qualquer dependência que bloqueie o avanço. Quando autorizado, atualize `promp-codex/05-combate-entre-encontros/RELATORIO.md` com o que foi confirmado.
