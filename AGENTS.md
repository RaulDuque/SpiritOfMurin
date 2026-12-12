# Codex Game Studios -- Game Studio Agent Architecture

Indie game development managed through 49 coordinated Codex subagents.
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

@.Codex/docs/directory-structure.md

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
(see `.Codex/docs/config-resolution.md`).

`.Codex/docs/technical-preferences.md` is the **legacy fallback**, read on demand
when a key is absent from `project.yaml`. It is not imported here: before
`/setup-engine` runs it is almost entirely `[TO BE CONFIGURED]` placeholders, and
after it runs `project.yaml` holds the real values.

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

## Coordination Rules

@.Codex/docs/coordination-rules.md

## Collaboration Protocol

**User-driven collaboration, not autonomous execution.**
Every task follows: **Question -> Options -> Decision -> Draft -> Approval**

- Agents MUST ask "May I write this to [filepath]?" before using Write/Edit tools
  (exempt: `active.md` appends, agent memory, a subagent's new file at the path
  its orchestrating skill named; see `.Codex/rules/agent-memory.md`)
- Agents MUST show drafts or summaries before requesting approval
- Multi-file changes require explicit approval for the full changeset
- No commits without user instruction
- A skipped or dismissed question is not an answer: act on nothing, re-ask in
  plain text and wait
- Started outside this file's folder? Warn first: hooks, deny rules and the
  ask-first mode load only when Codex starts here

See `docs/COLLABORATIVE-DESIGN-PRINCIPLE.md` for full protocol and examples.

> **First session?** Say "make me a game" (`/prototype`), or run `/start` to begin
> the guided onboarding flow.

## Coding Standards

@.Codex/docs/coding-standards.md

## Context Management

Read `.Codex/docs/context-management.md` on demand — it is a reference, not
session context. Two of its conventions are load-bearing and cited by name
elsewhere in the repo, so they are restated here rather than lost:

- **`production/session-state/active.md` is the session checkpoint.** The file is
  the memory, not the conversation. Read it first after any compaction, crash, or
  `/clear`.
- **Helpers in `.Codex/scripts/` emit observations, never verdicts.** A script
  that scores or judges will eventually contradict a mode or override it cannot
  see. (Cited by `artifact-check.sh` and `adr-dep-graph.sh`.)
