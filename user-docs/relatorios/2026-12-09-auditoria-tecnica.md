# Auditoria técnica e conselho de estúdio — 2026-12-09

Branch `main`, base `c5e6fbf` (`origin/main` sincronizada antes desta entrega).

## Resultado da Etapa 1

- Classificação do repositório atualizada para `Production` em `project.yaml` e `production/stage.txt`, conforme o critério documentado do projeto. Isso indica produção ativa; o jogo continua um protótipo jogável em consolidação.
- Checkpoint reescrito em `production/session-state/active.md`; índices T14/T15 e lista de validação manual atualizados em `user-docs/tasks/`.
- Build executado: `dotnet build --no-restore -v:q` concluiu com **0 erros**. A compilação reportou 4 avisos em arquivos não alterados nesta entrega: `src/Dev/Inspecao.cs` (método oculta membro herdado), `tests/integration/InventarioCheck.cs` (propriedade oculta membro herdado), `src/Player/Player.cs` (referência possivelmente nula) e `tests/integration/TechCheck.cs` (variável não usada).
- Integridade sintática: **122 arquivos JSON** em `assets/data/` lidos com sucesso; nenhum inválido.
- Não foram executados testes automatizados nem playtest, seguindo `CLAUDE.md` (protocolo de testes). A lista manual está em [testes pendentes](../tasks/testes-pendentes.md).

### Auditoria estática e alterações

Não foi reproduzida falha concreta de colisão, transição, missão ou `NullReferenceException` no exame do código. A navegação do Cais e da Trilha, interiores e missão do curral estão implementados; confirmar a experiência real depende do checklist manual.

Foram reduzidos pedidos de redesenho por quadro para árvores/bambu, pegadas, fogueira, esteira de meditação, travessia, animais do curral e peças do Cais. Os elementos animados agora chamam `RedrawIfOnScreen`; a peça do Cais atualiza o cache do desenho apenas quando está visível, para não perder a atualização pendente. A coleta de fogueiras usada na atualização de luz passou a consultar o grupo `shadow_campfires` pelo cache da árvore, em vez de enumerar todos os filhos de `World.Objects` a cada quadro.

Essas alterações reduzem trabalho desnecessário fora da tela e uma enumeração repetida. Não houve medição de frame time nem comparação de FPS; portanto, o ganho precisa ser medido em uma sessão de jogo. `F8` está no editor de prévia do Cais (`tools/godot/editor-cais.gd`), não é uma câmera de gameplay.

### Revisão adicional de CTO e Dev Sênior

A revisão encontrou um efeito colateral importante da primeira otimização: fogueiras dentro de cavernas poderiam receber a iluminação de superfície e ficar apagadas durante o dia. A atualização agora identifica as fogueiras filhas de `Cave.Objects` e mantém a escuridão interna em 1; a atualização duplicada a cada meio segundo foi removida. Também foram ampliados os limites de redesenho da travessia e das peças do Cais, para que elementos grandes continuem atualizando quando a origem está fora da tela, mas a arte ainda aparece.

A revisão estática apontou outros custos por quadro em `BagPanel`, `SheetPanel`, `TargetMarker`, `WolfPackBrain` e na camada de água do Vale. A água só muda suas marcas em fases discretas de meio segundo; seu redesenho agora é limitado às mudanças de fase e ocorre quando a faixa de água cruza a tela. Uma tarefa separada está em andamento para tornar o redesenho dos painéis orientado a mudanças e remover alocações do desenho do marcador. As consultas do cérebro dos lobos precisam de medição e revisão própria antes de alterar comportamento.

### Pendências de QA

1. Fazer o percurso completo: clareira → Trilha/Juca → Cais → pista/serviço → retorno → salvar e continuar.
2. Percorrer portão, cercas/curral, horta, píer e todas as portas interiores nos dois sentidos, conferindo colisão e ponto de retorno.
3. Salvar e retomar a missão do curral em cada fase; verificar falas, serviços e rotinas de manhã, tarde e noite.
4. Repetir com sementes `20261126` e `777` e uma jornada antiga; conferir preservação da geração e dos saves.
5. Verificar leitura visual e fluidez em áreas densas. Para falar em ganho de desempenho, coletar frame time/FPS antes e depois, nas mesmas condições.
6. Conferir fogueira dentro da caverna durante o dia, travessia com parte da arte fora da tela e forja na borda da câmera.
7. Na missão “Marcas no curral”, usar save novo e salvar/retomar entre etapas; percorrer as duas entradas do curral, Casa de Chá, oficina e residências, além do píer/margens nas duas orientações da vila e das cercas junto a canteiros.

## Parecer de estúdio — Etapa 2

### Game Designer — direção, ritmo e progressão

**Coração atual:** a combinação de exploração por sementes e lugares feitos à mão, pistas ambientais, caça/coleta, técnicas de Ki e descoberta de locais dá ao jogo uma identidade própria. Trilha do Riacho/Juca e Cais da Lanterna materializam esse encontro; a missão curta do curral pode conectar exploração e moradores.

**Atritos a observar:** a documentação lista muitos sistemas e tarefas, mas o primeiro trecho ainda precisa de percurso validado e de recompensa legível depois da chegada. Evitar acrescentar mais sistemas antes de fechar a cadeia “explorar → encontrar pista → resolver algo → receber recompensa → usar a recompensa”. Cada bloqueio de caminho deve ensinar ou pagar algo; caso contrário, encurta a exploração em vez de criar curiosidade.

**O que falta para prender:** uma meta curta e visível no primeiro ciclo, uma recompensa que altere uma escolha do jogador e uma razão narrativa para voltar ao Cais. A missão “Marcas no curral” é o melhor ponto existente para validar isso antes de construir uma economia maior. T14c e T16 devem esperar até o ciclo do Cais funcionar de ponta a ponta.

### CMO — produto e apresentação

**Hipótese de posicionamento:** “um RPG de exploração e cultivo de Ki em que trilhas mudam com a semente, mas os encontros importantes são feitos à mão”. É uma hipótese de comunicação baseada nos sistemas do repositório, ainda não validada com jogadores ou mercado.

**Primeiros segundos:** mostrar o protagonista seguindo marcas junto à água, avistando o Cais à distância e recebendo uma reação de um morador. Uma captura de gameplay deve deixar claro movimento, destino e ação disponível sem depender de texto longo. Para divulgação, selecionar uma sequência curta: trilha e pista, encontro com Juca, chegada iluminada ao Cais e recompensa da missão. Não prometer cidade, segundo bioma ou simulação social ampla enquanto forem planejamento.

### Tech Artist — mundo, game feel e UI

- Priorizar ciclos baratos e legíveis: respiração/piscar em pausa, antecipação curta antes de andar e reação de olhar/afastar-se quando o jogador chega. Reutilizar poses e paleta atuais; evitar sprites ou ciclos que prejudiquem o pixel art.
- NPCs e animais devem ter rotina por horário com atualização temporizada, não pathfinding contínuo por quadro. Primeiro garantir que a rotina não os deixa presos em cercas ou portas.
- Nas ações, dar confirmação breve e distinta: impacto/partícula na mineração, balanço e lasca ao cortar, ondulação ao pescar e brilho/áudio curto ao usar Ki. Efeitos devem respeitar modo de assistência e não encobrir o alvo.
- HUD de Vida/Vigor/Ki deve privilegiar estado atual, custo e recuperação; prompts de interação devem indicar botão e alvo selecionado. O minimapa precisa mostrar trilha e destinos já descobertos sem revelar pontos ainda secretos.
- Não há modo F8 de gameplay identificado. Antes de qualquer ajuste de câmera, confirmar se o pedido se refere ao editor de Cais ou a zoom da campanha. Avaliar nitidez em escalas inteiras e manter contraste de personagem contra água, grama e noite.

### CTO e Lead Dev — arquitetura e execução

Manter mundo e conteúdo orientados pelos componentes e dados já existentes. Medir antes de otimizações maiores; manter lógica de NPC/animal em timers e cachear consultas que hoje percorrem coleções grandes por quadro. Ao tocar nos fluxos do Cais, concentrar validação de limites de mapa, entrada/saída, dados de jornada e compatibilidade de saves antigos. Evitar expandir T14b/T16 antes de estabilizar o primeiro percurso.

## Backlog de prompts por sprint

Os prompts abaixo são propostas para próximas rodadas. Cada mudança deve preservar dados/saves existentes e atualizar relatório/checkpoint. Critério de QA inclui build; testes ou playtest só quando o criador solicitar.

### Sprint 1 — Vida no mundo

```text
No repositório D:\Progr\SpiritOfMurin, branch main, implemente uma passada pequena de vida para NPCs e animais, sem criar sistemas de missão novos. Primeiro leia CLAUDE.md, GUIA.md, user-docs/tasks/README.md, design/art/art-bible.md e examine src/Plains/JucaViajante.cs, src/Plains/PlainsGame.Village*.cs, src/Plains/Village.cs e src/Plains/PlainsGame.Village.Pens.cs. Reuse poses e rotinas existentes. Acrescente animação simples e legível de idle/movimento e reações de proximidade onde os dados permitirem; atualize rotinas por timer, sem pathfinding por quadro. Preserve colisões, cercas, portas, saves e arte pixelada. Não altere tarefas fora do escopo. Critérios de aceite: dotnet build sem avisos/erros; NPC e animal mantêm posição válida e não atravessam obstáculos; idle/movimento são distinguíveis em 1x; rotina não recalcula caminho a cada frame; documente arquivos alterados e checklist manual pendente. Não rode testes/playtest sem pedido expresso.
```

### Sprint 2 — Game feel, combate e mineração

```text
No repositório D:\Progr\SpiritOfMurin, leia CLAUDE.md, GUIA.md, design/art/art-bible.md e examine src/Plains/PlainsGame.cs, src/Plains/PlainsGame.Combat*.cs, src/Plains/PlainsGame.Tools*.cs, src/World/Obstacle.cs e os componentes de mineração/árvores. Melhore feedback de golpes, mineração, corte e Ki usando sinais visuais/sonoros já disponíveis ou recursos leves compatíveis com o projeto. Antes de editar, identifique ponto único de integração por ação. Não mude dano, custo, alcance ou progressão. Respeite modo de assistência e legibilidade. Critérios de aceite: dotnet build sem avisos/erros; efeitos não persistem após a ação nem acumulam nós; cada ação tem feedback próprio; valores de gameplay permanecem iguais; descreva roteiro manual sem executá-lo. Não rode testes/playtest sem pedido expresso.
```

### Sprint 3 — UI/UX e câmera

```text
No repositório D:\Progr\SpiritOfMurin, leia CLAUDE.md, GUIA.md, design/gdd/game-concept.md e examine os arquivos HUD/mapa em src/UI/ e src/Plains/. Localize primeiro o significado atual de F8: tools/godot/editor-cais.gd é editor de prévia, não presuma que seja câmera de campanha. Ajuste Vida/Vigor/Ki, prompts de interação e minimapa para mostrar estado, alvo e destinos descobertos sem revelar segredos. Preserve controles, acessibilidade e estilo pixel art. Não invente zoom de gameplay. Critérios de aceite: dotnet build sem avisos/erros; entradas continuam funcionando; HUD não cobre jogador/alvo; mapa respeita descoberta; documente escalas e resolução verificadas e o checklist manual. Não rode testes/playtest sem pedido expresso.
```

### Sprint 4 — Progressão, economia e mapa

```text
No repositório D:\Progr\SpiritOfMurin, leia CLAUDE.md, GUIA.md, user-docs/tasks/T14-npcs-biomas-assentamentos.md, user-docs/tasks/T15-primeiro-vilarejo.md, design/gdd/vilarejo.md e examine Wallet, missão do curral, cercas e dados em assets/data/plains/. Proponha e implemente só uma melhoria pequena que conecte “Marcas no curral” a uma recompensa útil e compreensível. Não inicie T14c/T16 nem crie moeda paralela. Confira cercas e passagens nos layouts e preserve saves antigos. Critérios de aceite: dotnet build sem avisos/erros; economia usa Wallet.Receive/Spend com falha sem efeito parcial; recompensa é persistida; acesso não cria soft-lock; atualize checklist/relatório. Não rode testes/playtest sem pedido expresso.
```

### Sprint 5 — Apresentação

```text
No repositório D:\Progr\SpiritOfMurin, leia CLAUDE.md, GUIA.md, design/art/art-bible.md, design/gdd/game-concept.md e examine a tela inicial, iluminação e cenas de Trilha/Cais em src/ e assets/. Prepare uma melhoria de apresentação para os primeiros 30 segundos: título legível, entrada no jogo clara, iluminação coerente e uma cena curta de trilha até o Cais. Use apenas assets e técnicas compatíveis com o art bible; não prometa conteúdo futuro. Antes de editar código, registre uma proposta visual e os arquivos envolvidos no relatório. Critérios de aceite: dotnet build sem avisos/erros; título e ação principal legíveis; cena mostra identidade e gameplay real; contraste preserva leitura em dia/noite; atualize relatório e checklist. Não rode testes/playtest sem pedido expresso.
```

## Nota de coordenação

Os pareceres de design e produto são hipóteses internas baseadas no código e documentos atuais, não pesquisa de mercado. A revisão adicional do agente Dev Sênior sobre as alterações de performance está pendente; seus achados serão incorporados antes do fechamento final.
