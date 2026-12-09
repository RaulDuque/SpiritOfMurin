# Prompt — Meio — implementação

Trabalhe em **Encomenda do Brasa e Machado de Jade** (T15 / T18c) no SpiritOfMurin.

## Objetivo

Mostrar o efeito do Machado de Jade no trabalho usando golpes e Ki como comparação.

## Referências e regras

Leia `AGENTS.md` e seus imports, `project.yaml`, `docs/contexto-para-assistentes.md` e `docs/elementos/PADRAO.md`. Preserve alterações de outras tarefas e mantenha valores de ajuste nos dados. Mostre o rascunho e peça aprovação para editar os caminhos propostos. Preserve decisões anteriores e use o padrão visual procedural do projeto.

- `design/gdd/vilarejo.md`
- `design/gdd/materiais-raros.md`
- `src/Plains/PlainsGame.Village.cs`
- `src/Plains/PlainsGame.ToolKi.cs`
- `assets/data/equipamento/ferramentas/machado_jade.json`

## Passos

1. Confira `git status --short`, as referências e `promp-codex/04-encomenda-machado-de-jade/RELATORIO.md`. Use as decisões aprovadas da fase anterior quando existirem.
2. Use as regras atuais de ferramenta e condução para gerar a previsão. Mostre no Brasa o cenário de referência identificado e, na bolsa, use o alvo real quando disponível. Preserve preço, ingredientes, prazos, raridade, regra do Reforço e estado da encomenda no save.
3. Comece pela decisão aprovada no diagnóstico. Se houver história formal, aplique a skill `dev-story`. Use `create` se o escopo aprovado incluir um elemento novo. Confira o diff e rode `dotnet build` se houver C#. Registre o que foi entregue e os riscos pendentes.

## Encerramento

Informe o resultado desta fase, o próximo passo e qualquer dependência que bloqueie o avanço. Quando autorizado, atualize `promp-codex/04-encomenda-machado-de-jade/RELATORIO.md` com o que foi confirmado.
