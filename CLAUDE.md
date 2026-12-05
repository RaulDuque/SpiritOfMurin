# Claude Code Game Studios -- Game Studio Agent Architecture

Indie game development managed through 49 coordinated Claude Code subagents.
Each agent owns a specific domain, enforcing separation of concerns and quality.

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
- No commits without user instruction — except the per-delivery commit and push
  the creator authorized permanently in "Fluxo de trabalho: fechamento de cada
  entrega" below
- A skipped or dismissed question is not an answer: act on nothing, re-ask in
  plain text and wait
- Started outside this file's folder? Warn first: hooks, deny rules and the
  ask-first mode load only when Claude Code starts here

See `docs/COLLABORATIVE-DESIGN-PRINCIPLE.md` for full protocol and examples.

### Fluxo de trabalho: fechamento de cada entrega (regra permanente do criador, 2026-11-26)

Ao concluir cada entrega que altere arquivos do projeto:

1. Rode a compilação (`dotnet build`, 0 erros). **Testes só quando o criador
   pedir** (ver "Protocolos de teste" abaixo).
2. Atualize o relatório da entrega em `user-docs/relatorios/` e o índice
   `README.md` dessa pasta.
3. Revise o `git diff` e o `git status`. Inclua no commit os arquivos da tarefa,
   o relatório e as evidências correspondentes. Preserve alterações locais de
   outras tarefas.
4. Faça um commit com uma mensagem que descreva o que foi entregue e faça push
   para o repositório `RaulDuque/SpiritOfMurin`. **Esta instrução autoriza o
   commit e o push de cada entrega, sem pedir confirmação novamente.**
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

## Protocolos de teste (regra do criador, 2026-11-29; revista em 2026-11-30)

O objetivo é gastar tokens criando, não retestando o que já foi feito e testado.

**Quem decide quando testar é o criador (2026-11-30).** Numa entrega, não crie nem
execute testes, fases de QA, baterias, repetições, percursos automáticos, vídeos
de validação, nem abra o jogo para conferir: só compile (`dotnet build`), faça os
commits e o push. No relatório escreva: "Implementado. Testes aguardam solicitação
do criador." Os testes e os botões que já existem ficam como estão. Os dois
protocolos abaixo valem **só quando o criador pedir expressamente**.

- **Protocolo Exclusivo:** teste só o que a entrega
  mexeu ou criou. `dotnet build`, os testes de unidade e as fases de integração
  dos sistemas tocados (as novas e as dos arquivos alterados), com janela no
  monitor 2: `PainelDeTestes.exe --auto --so=<grupo>[,<grupo>]` (o grupo é o nome
  da linha no Painel, por exemplo `T08c`, `Faisões`). Se a entrega mexe num
  sistema compartilhado (Player, PlainsGame, gerador do mundo, save), inclua os
  grupos que dependem dele. Repita isoladamente só o que falhar.
- **Protocolo Total:** a bateria do jogo inteiro (`PainelDeTestes.exe --auto`).

O relatório diz qual protocolo rodou, a revisão testada e o que ficou de fora.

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
