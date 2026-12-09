# Visão de estúdio e plano da Sprint 2 (2026-12-09)

Regra inviolável: nenhum agente abre o Godot nem roda testes. A validação dos agentes é a revisão estática do `dev - senior` e `dotnet build --no-incremental` com 0 erros. O criador testa à mão a partir de checklists curtos. A trava é de um agente por arquivo, com merge sequencial na `main` e `git push origin main` ao fim de cada pacote aprovado.

## Cinco pilares

1. **Salto visual.** Régua de qualidade: `exemple-visual/Gemini_Generated_Image_crst3ecrst3ecrst.jpeg`. Pacotes `JianghuImmortalPeaksLite`, `arvores`, `arbusto`, `rocha`, `cristais`, `fundo-agua`, `tesouros-praia` e `cenario-casa`, em 640×360, sem sombra embutida, com a luz de `PlainsShadows.cs`. Personagens animados e com retratos.
2. **Verticalidade.** Platôs, escadarias, pontes e telhados na Serra das Nuvens. Caverna de Mineração de 3 níveis e Tumbas de Mestres.
3. **Cidades Murim.** O Cais como porto vivo, a Cidade do Penhasco e a Cidade da Maré, com dojo, casa de chá, forja e alquimia, mercado, contratos e reputação.
4. **Exploração e técnicas secretas.** Baús, altares de Qi, estelas e manuais que liberam sequências de botões no Livro de Técnicas.
5. **Loop.** Inimigos por bioma e mini-chefes, forja e elixires, pesca, contratos, postos nas escolas e história em capítulos.

## Mapa das sprints

| Sprint | Foco | Entra jogável |
|---|---|---|
| 2 | Salto visual, FPS e NPCs vivos | Lotes pendentes, contador de FPS, natureza e Cais com os sprites curados, protagonista e aldeões animados com rotina |
| 3 | Verticalidade, cavernas e tesouros | Camadas superiores e inferiores, a primeira Caverna de Mineração, baús e armadilhas |
| 4 | Cidade, clãs e atividades | Cidade do Penhasco, reputação, duelos, pesca e receitas |
| 5 | Combos, inimigos e história | As 8 técnicas secretas, estelas, novos inimigos, capítulos 1 e 2 e a Tumba |

## Sprint 2: pacotes e travas

| Pacote | Dono e revisão | Arquivos travados | Estado |
|---|---|---|---|
| F0.1 Contador de FPS | Tech Artist + dev - senior | `src/Dev/FrameStatsOverlay.cs` e `src/Plains/PlainsGame.cs` (worktree `perf/fps-overlay`) | Em andamento |
| F0.2 Equipamento, Planície e Jornada | Game Developer + dev - senior | 5 arquivos em `tests/integration/` (branch `estabilizacao/equipamento-planicie-jornada`) | Em andamento |
| F0.3 F8 só no editor | Lead de Suporte + dev - senior | A definir após localizar; patch em cópia própria | Em andamento |
| 2D Arquitetura-base | CTO, com consulta ao Game Developer e ao Creative Director Murim | `docs/architecture/sprint2-expansao-murim.md` | Em andamento (só documento) |
| 2A Natureza, terreno e água; margem do aviso de interação em 2 px | Tech Artist + dev - senior | Arte de vegetação, rochas, cristais e água; `PlainsShadows.cs` preservado | Aguarda o fim da F0.1 |
| 2B Cais e arquitetura Murim | Tech Artist + dev - senior | Arte do vilarejo (`src/Elements/Vilarejo/*`) | Aguarda o 2A |
| 2C Personagens e NPCs vivos | Tech Artist (animação) + Lead Dev (rotinas) + dev - senior | A definir, sem sobrepor 2A e 2B | Aguarda o 2B e o desenho de travas |
