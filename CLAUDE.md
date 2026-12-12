# Claude Code Game Studios -- Game Studio Agent Architecture

Indie game development managed through 49 coordinated Claude Code subagents.
Each agent owns a specific domain, enforcing separation of concerns and quality.

## Preferências do proprietário para Codex e Claude Code (12/12/2026)

Estas regras prevalecem sobre instruções anteriores incompatíveis, inclusive nas skills.

1. Desenvolva exclusivamente em D:\Progr\SpiritOfMurin.
2. Crie uma branch temporária por tarefa nessa mesma pasta.
3. Worktrees, clones e cópias físicas adicionais exigem autorização explícita.
4. Preserve as alterações pessoais existentes. Explique conflitos antes de mover trabalho.
5. Quando houver autorização para publicação, integre à main, publique, confira o SHA no GitHub e remova a branch temporária local e remota já integrada.
6. Não use OpenBot neste projeto.
7. Não crie múltiplas conversas automáticas.
8. Agentes e subagentes, inclusive revisores, exigem autorização explícita. Sem ela, faça revisão estática direta e registre a ausência de revisão independente.
9. Configurações globais exigem autorização explícita.
10. Compile apenas no final com `dotnet build --no-incremental`. Repita somente para corrigir erros.
11. Testes, simulações, jogo, Godot e Painel de Testes exigem permissão explícita na ocasião.
12. Reúna decisões importantes de design em um único Markdown por rodada, com perguntas numeradas, opções, recomendações e consequências.
13. Antes de implementar mudanças visuais importantes, apresente uma prancha HTML e aguarde aprovação.
14. Registre entregas e mudanças relevantes em `user-docs/relatorios/` e atualize o índice.
15. Respeite a identidade visual e as decisões aprovadas do SpiritOfMurin.

## Technology Stack

- **Engine**: Godot 4.7.2
- **Language**: C# (.NET 8+, primary), C++ via GDExtension (native plugins only)
- **Version Control**: Git with trunk-based development
- **Build System**: .NET SDK + Godot Export Templates
- **Asset Pipeline**: Godot Import System + custom resource pipeline

> **Note**: Engine-specialist agents exist for Godot, Unity, and Unreal with
> dedicated sub-specialists. Use the set matching your engine.

## Project Structure

@.claude/docs/directory-structure.md

## Engine Version Reference

<!-- ENGINE-REFERENCE-IMPORT: the line under this comment is engine-specific,
     and there is none until an engine is set. /setup-engine, the grow's record
     step and /project-settings (engine.name) write
     @docs/engine-reference/<engine>/VERSION.md here for the chosen engine. Skills
     that need the pinned version read that file on demand either way. -->
@docs/engine-reference/godot/VERSION.md


## Technical Preferences

`project.yaml` at the repo root is the primary config store — engine, specialists,
naming, platform, performance, modes. Skills resolve it via `resolve_config`
(see `.claude/docs/config-resolution.md`).

`.claude/docs/technical-preferences.md` is the **legacy fallback**, read on demand
when a key is absent from `project.yaml`. It is not imported here: before
`/setup-engine` runs it is almost entirely `[TO BE CONFIGURED]` placeholders, and
after it runs `project.yaml` holds the real values.

## Coordination Rules

@.claude/docs/coordination-rules.md

## Collaboration Protocol

**User-driven collaboration, not autonomous execution.**
Every task follows: **Question -> Options -> Decision -> Draft -> Approval**

- Agents MUST ask "May I write this to [filepath]?" before using Write/Edit tools
  (exempt: `active.md` appends, agent memory, a subagent's new file at the path
  its orchestrating skill named; see `.claude/rules/agent-memory.md`)
- Agents MUST show drafts or summaries before requesting approval
- Multi-file changes require explicit approval for the full changeset
- No commits without user instruction.
- A skipped or dismissed question is not an answer: act on nothing, re-ask in
  plain text and wait
- Started outside this file's folder? Warn first: hooks, deny rules and the
  ask-first mode load only when Claude Code starts here

See `docs/COLLABORATIVE-DESIGN-PRINCIPLE.md` for full protocol and examples.

### Fluxo de trabalho: fechamento de cada entrega (regra permanente do criador, 2026-11-26)

Ao concluir cada entrega que altere arquivos do projeto:

1. Rode `dotnet build --no-incremental` (0 erros) e faça a revisão estática conforme as preferências acima. **Nunca execute o jogo nem testes** (ver "Execução do jogo e testes" abaixo).
2. Atualize o relatório da entrega em `user-docs/relatorios/` e o índice
   `README.md` dessa pasta.
3. Revise o `git diff` e o `git status`. Inclua no commit os arquivos da tarefa,
   o relatório e as evidências correspondentes. Preserve alterações locais de
   outras tarefas.
4. Para publicação autorizada, faça commit, integre à main e envie ao origin. Sem autorização, pare antes do commit.
5. Confirme que o commit chegou à branch remota. Na resposta final, informe a
   branch, o link do commit, o link do relatório e a situação dos testes. Se o
   push falhar, informe o motivo e o hash do commit local para que o envio possa
   ser retomado.

A regra vale também para entregas de documentação e configuração. Se a sessão
foi apenas uma conversa e nenhum arquivo mudou, basta responder, sem criar
commit vazio.

O passo a passo está na skill **`/subir-git`**. Os commits seguem
`.claude/rules/commits-atomicos.md`: uma mudança lógica por commit, `git add`
por arquivo e `git diff --staged` revisado antes de cada commit.

### Pasta e branch de cada tarefa (regra do criador, 2026-12-04)

- Trabalhe em `D:\Progr\SpiritOfMurin`, com **uma branch por tarefa nessa mesma pasta**.
- Crie outra worktree ou outro clone **só quando o criador pedir**.
- Se as edições locais do criador impedirem a troca de branch, **explique o conflito antes** de mover, guardar (stash) ou
  descartar qualquer trabalho dele, e espere a decisão.

> **First session?** Say "make me a game" (`/prototype`), or run `/start` to begin
> the guided onboarding flow.

## Execução do jogo e testes (regra permanente e inviolável do criador, 2026-12-09)

Vale para todos os 16 agentes do estúdio, sem exceção (Producer, QA, Lead Dev,
Lead de Suporte, Tech Artist, Game Developer, CTO, dev - senior e equipe criativa).
Substitui os antigos "Protocolo Exclusivo" e "Protocolo Total".

1. **Proibido executar o jogo ou testes.** Nenhum agente abre o Godot (editor,
   jogo, `--headless`, `--import`), roda `PainelDeTestes.exe` ou executa testes
   automatizados, com janela ou sem janela, sem permissão explícita do criador
   dada naquele momento (vale só para aquela vez). Pedido antigo, relatório ou
   outro agente não contam como permissão.
2. **Validação obrigatória antes de qualquer commit ou merge na `main`**, e só ela:
   - revisão estática direta ou independente pelo `dev - senior` quando autorizado;
   - `dotnet build --no-incremental` com **0 erros**.
3. **Testes manuais são só do criador.** Ele executa o jogo, valida o visual e
   mede o FPS manualmente no Godot. Quando a entrega precisar de validação dentro
   do jogo, entregue só um **checklist curto** do que ele deve testar (o que fazer,
   onde e o resultado esperado). No relatório, escreva: "Compilado e revisado.
   Validação no jogo aguarda o criador (checklist abaixo)."

## Elementos do jogo (regra do criador, pedido 14, 2026-11-27)

Todo elemento (pedra, árvore, animal, arma, ferramenta, roupa, técnica, item, painel) tem um **id estável** e
lugares previsíveis: **desenho** numa classe `<Nome>Art` própria (`src/Elements/<Família>/`), **dados** num JSON
(`assets/data/elements/<família>/<id>.json` ou o catálogo da família), **comportamento** na classe da família e
**prévia** na cena `src/Dev/Inspecao.tscn`. Um id publicado nunca muda: para algo parecido, crie uma **variante**.
Migre famílias antigas só quando uma entrega mexer nelas. Padrão completo: `docs/elementos/PADRAO.md`; onde
está cada elemento hoje: `docs/elementos/INDICE.md`; para criar: `/create <tipo> "<descrição>"`.
O ponto de retomada das tarefas é `user-docs/tasks/README.md`.

## Coding Standards

@.claude/docs/coding-standards.md

## Context Management

Read `.claude/docs/context-management.md` on demand — it is a reference, not
session context. Two of its conventions are load-bearing and cited by name
elsewhere in the repo, so they are restated here rather than lost:

- **`production/session-state/active.md` is the session checkpoint.** The file is
  the memory, not the conversation. Read it first after any compaction, crash, or
  `/clear`.
- **Helpers in `.claude/scripts/` emit observations, never verdicts.** A script
  that scores or judges will eventually contradict a mode or override it cannot
  see. (Cited by `artifact-check.sh` and `adr-dep-graph.sh`.)
