# Limpeza das cópias locais

*2026-12-04. Pedido do criador: remover as quatro cópias locais depois de preservar o que tivessem de útil, e registrar a
regra de pasta e branch para as próximas tarefas.*

| Pasta | Tipo | Branch | Commits fora da origin/main | Alterações / não rastreados | Ignorados | Destino |
|---|---|---|---|---|---|---|
| `SpiritOfMurin-atelier02` | worktree | `atelier/objetos-paisagem` (e09c821) | nenhum | nenhum | `.godot/`, um `.pyc` | removida com `git worktree remove` |
| `SpiritOfMurin-atelier05` | worktree | `atelier/encontros-isolados` (253da6b) | nenhum | nenhum | `.godot/`, saídas de compilação | removida com `git worktree remove` |
| `SpiritOfMurin-atelier06` | worktree | `atelier/integridade-jornada` (25bb1f7) | nenhum | nenhum | `.godot/` | removida com `git worktree remove` |
| `SpiritOfMurin-maestria` | worktree | `atelier/maestria-travessias` (1ba9c13) | nenhum | nenhum | `.godot/` | removida com `git worktree remove` |

- **Resgate:** não foi preciso. As quatro pontas já estão na `origin/main`. As branches locais foram mantidas, e três delas
  também existem no remoto. Não havia stash.
- **Pasta principal:** `D:\Progr\SpiritOfMurin` na `main` em 25bb1f7, igual à `origin/main` e sem alterações locais; não
  precisou de pull.
- **Regra nova no CLAUDE.md:** uma branch por tarefa na pasta principal. Outra worktree ou outro clone só quando o criador
  pedir. Se as edições locais impedirem a troca de branch, o conflito é explicado antes de mexer no trabalho do criador.

Nada foi compilado nem executado.
