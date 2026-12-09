Atue como o orquestrador de um estúdio completo de desenvolvimento de jogos indie no repositório `D:\Progr\SpiritOfMurin` (branch `main`), coordenando Claude e Codex.

Antes de iniciar as tarefas, crie e atribua responsabilidades claras para os seguintes agentes especializados:
1. **CTO (Arquiteto Técnico):** Responsável pela saúde do repositório, arquitetura C# / Godot 4.7.2, pipeline de build e eliminação de gargalos de performance/lag.
2. **Lead Dev (Godot / C#):** Responsável por investigar e corrigir bugs de gameplay, colisões, transições de mapa, física e lógica dos sistemas.
3. **QA Engineer:** Responsável por auditoria de fluxos, reprodução de falhas, verificação de edge cases, validação de build e sincronização dos documentos de estado (`project.yaml`, `production/session-state/`, `user-docs/tasks/`).
4. **Game Designer Sênior:** Responsável por avaliar diversão, ritmo, loop principal, progressão, economia/mineração e cortar sistemas que não fazem sentido.
5. **Tech Artist / Diretor de Arte & Áudio:** Responsável por direção visual, animação de personagens/NPCs/animais, atmosfera, *game feel* (feedback visual e sonoro), UI/UX e legibilidade da câmera (`F8`).
6. **CMO (Diretor de Marketing & Produto):** Responsável por posicionamento de mercado, apelo visual nos primeiros segundos, identidade única do jogo, potencial de divulgação (trailers, capturas, página de loja) e alinhamento entre o que o jogo entrega e o que atrai jogadores.

Execute o trabalho em **duas etapas obrigatórias**:

---

### ETAPA 1 — Execução Técnica no Projeto (Apenas CTO, Lead Dev e QA)

1. **Sincronização de Checkpoints e Documentação (QA + CTO):**
   - Atualize `project.yaml`, `production/session-state/` e os arquivos em `user-docs/tasks/` para refletirem o estado real atual da branch `main` (sistemas já jogáveis, Trilha do Riacho e Cais da Lanterna implementados), encerrando o status defasado de `Concept`.
   - Gere um checklist objetivo do que ainda precisa de validação manual dentro do jogo.

2. **Varredura e Correção de Bugs (Lead Dev + QA):**
   - Audite colisões, entradas/saídas e passagens entre a **Vila do Cais**, a **Trilha do Riacho**, casas, cercados, horta, píer e áreas de mineração.
   - Corrija travamentos de personagem/NPC, soft-locks de diálogo ou missão, possíveis `NullReferenceException` em C# e divergências entre dados JSON e cenas.

3. **Diagnóstico e Otimização de Lag (CTO + Lead Dev):**
   - Identifique e corrija gargalos de frame time e quedas de FPS no Godot 4.7.2 + C#:
     - Desenho procedural (`_Draw` / `DrawRect` / `DrawPolygon`) rodando sem cache ou redesenhando elementos estáticos todo frame.
     - Sobrecarga de renderização no zoom out (`F8`).
     - Alocações desnecessárias por frame no `_Process` / `_PhysicsProcess` (LINQ, strings, listas temporárias causando picos de GC).
     - Lógica/pathfinding de NPCs e animais rodando a cada frame sem timer.
   - Rode `dotnet build` para garantir compilação limpa com zero erros e crie um commit organizado apenas com as correções da Etapa 1.

---

### ETAPA 2 — Conselho de Estúdio e Prompts de Implementação (Todos os Agentes)

Sem alterar mecânicas novas nesta rodada, apresente o parecer estruturado de cada cargo:

1. **Parecer do Game Designer & CMO (Direção e Apelo do Jogo):**
   - **O que já funciona bem** e deve ser o coração do jogo.
   - **O que não faz sentido ou está sobrando** (bloqueios excessivos, mecânicas sem recompensa clara, atritos desnecessários).
   - **O que falta para o jogo prender o jogador** (loop principal, progressão, recompensas e gancho de identidade/marketing apontado pelo CMO).

2. **Parecer do Tech Artist & Lead Dev (Como Deixar o Jogo Mais Vivo):**
   - Plano prático para animar e dar personalidade ao mundo: ciclos de *idle* (respiração, piscar, olhar ao redor), antecipação de movimento, sombras de contato, rotinas por horário do dia, reações de NPCs/animais ao jogador e impacto visual/sonoro nas ações (minerar, cortar, pescar, usar Ki).
   - Ajustes de UI/UX (HUD de Vida/Vigor/Ki, minimapa, prompts de interação) e nitidez no zoom out (`F8`).

3. **Backlog de Prompts Prontos por Sprint (CTO + Game Designer + Lead Dev):**
   - Escreva **5 prompts técnicos completos e prontos para eu copiar e colar** aqui nas próximas rodadas, em ordem de prioridade:
     - **Sprint 1:** Vida no mundo (animações de *idle*, movimentação e rotinas de NPCs e animais).
     - **Sprint 2:** *Game feel* e combate/mineração (feedback visual, partículas, câmera e som).
     - **Sprint 3:** UI/UX, HUD, minimapa e legibilidade no modo zoom out (`F8`).
     - **Sprint 4:** Loop de progressão, economia da vila e ajustes de mapa/cercas.
     - **Sprint 5:** Polimento de apresentação (tela inicial, iluminação/atmosfera e cenas-chave para divulgação definidas com o CMO).
   - Cada prompt deve citar os arquivos reais do projeto e os critérios de aceite para o QA validar ao final.