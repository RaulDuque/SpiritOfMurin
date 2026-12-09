# Pacote Criativo 01, estabilização e preparação da Sprint 2

Relatório de trabalho iniciado em 9 de dezembro de 2026. A base da rodada original é `ef52430`. Este relatório reúne as entregas verificadas e as pendências da rodada.

## Publicação desta rodada

A rodada foi publicada em `origin/main` a pedido do criador. Os testes em andamento foram interrompidos antes da publicação, também a pedido dele. Entraram na publicação apenas os trabalhos já compilados e revisados, além da documentação.

| Commit | Conteúdo | Revisão | Build e testes |
|---|---|---|---|
| `ac4464e` | Estabilização crítica de UI e gameplay: Controles, ficha compacta, Esfolar, atalhos, tartaruga e coelho | dev - senior aprovou | 0 erros. 21/21 cenários e 327/327 verificações, sem janela, sementes 20261126 e 777 |
| `dce350c` | Ambientação, dia: duração do dia, isolamento do vento, água funda e limiar de Ki em `AmbientCheck.cs` | dev - senior aprovou | 0 erros. 20/20 em cada semente |
| `c7a09ba` | Painel de Testes: perfis com e sem janela, puladas sem aprovação automática, limite de 10 min e motivo de falha | dev - senior aprovou | 0 erros e 0 avisos em Release. Tela e mapa sem janela: 93/93 e veredito "aprovação incompleta" |
| `37f8c1c` | Recursos: `RecursosCheck.cs` alinhado à pedra comum de 5 golpes e ao quartzo pequeno da semente 777 | dev - senior aprovou | 0 erros no `dotnet build --no-incremental` da `main`. 33/33 por semente na cópia do autor. Reteste na `main` interrompido |
| Commit de documentação | Pacote Criativo 01 em `docs/design/murim/` e este relatório | Revisão cruzada do Producer | Não se aplica |

### Ficou fora da publicação

- **Equipamento T18, Planície, Jornada e clique da faca por `@uid`.** O Game Developer trabalha na branch local `estabilizacao/equipamento-planicie-jornada`, com 5 arquivos de teste alterados e sem commit. O teste com janela foi interrompido. Falta compilar, retestar, passar pela revisão do dev - senior e integrar.
- **Contador de FPS e medições.** Tarefa entregue ao Tech Artist na worktree `D:\Progr\SpiritOfMurin-wt\fps-overlay`, branch `perf/fps-overlay`. Foi interrompida antes da medição. A trava continua em `src/Dev/FrameStatsOverlay.cs` e `src/Plains/PlainsGame.cs`.
- **Reteste de Recursos na `main`.** Interrompido antes de começar. Esperado: work 33/33, resume 5/5, bush 6/6 e oldsave 3/3.
- **Backlog do dev - senior em Recursos.** Trocar `drops.First` por uma verificação com falha clara e revalidar a pedra antes de reutilizá-la, para evitar travamento até o limite de 10 min em outras sementes.
- **Faisões da semente 777 e habitat dos minérios.** Em investigação. O QA recomenda registrar o habitat efetivo de cada instância antes de alterar a geração.

## Situação dos pedidos

| Pedido | Situação | Evidência ou pendência |
|---|---|---|
| Pacote Criativo 01 | Documentado | Cinco propostas base e uma tabela complementar. [Índice criativo](../../docs/design/murim/README.md) |
| Consistência entre as propostas | Revisada | Biomas e facções usam os nomes do índice. T05 e Jori compartilham a Passarela dos Afogados. T02 e T04 usam as estelas da Tumba, e o Selo do Mestre fica com o jogador após F07. T08 aceita 40 de Vigor e é descoberta pela experimentação, com pistas de Ivo e Brasa. |
| Loot do bestiário | Documentado e revisado | A criação foi delegada ao Murim Character & Bestiary Designer. O Producer consolidou a versão local com a revisão do agente. A tabela cobre B01–B12 e liga os materiais a oito encomendas de Mestre Brasa e quatro receitas de alquimia. Ameaças citadas fora desse elenco têm ganchos registrados e drops ainda em aberto. |
| Pacote 1, estabilização | Parcial, 4 lotes publicados | `ac4464e`, `dce350c`, `c7a09ba` e `37f8c1c` estão na `main`. Equipamento, Planície e Jornada seguem em validação. |
| Pacote 2, FPS | Parcial | O CTO concluiu a triagem. O contador foi delegado ao Tech Artist e interrompido antes da medição. |
| Pacote 3, Sprint 2 | Parcial | Índice criativo consolidado. A curadoria visual é uma seleção de trabalho. A aprovação formal de peças para uso segue pendente. A busca de código encontrou F8 no editor e na prévia avulsa do Cais, sem ocorrência na campanha. Falta retirar esse atalho da prévia avulsa para atender à regra de uso exclusivo no editor. |

## Pacote Criativo 01

- **Mundo.** Quatro biomas ligados ao Cais da Lanterna, com perigos, recursos e 12 pontos de interesse. A rota sugerida começa na Costa, segue para o Pântano e a Serra e se aprofunda no Subterrâneo. [Biomas e exploração](../../docs/design/murim/mundo/01-biomas-e-exploracao.md)
- **Cidades e dungeons.** Cidade do Penhasco, do Clã da Lâmina do Penhasco, e Cidade da Maré, da Seita da Maré Oculta. O Subterrâneo inclui a Caverna de Mineração de três níveis e a Tumba de Mestre Antigo. [Cidades, clãs e tumbas](../../docs/design/murim/vilas-e-dungeons/01-cidades-clas-e-tumbas.md)
- **Técnicas.** Oito propostas, T01 a T08, para Punho e Palma, Lâmina e Espada, Passos Leves e Cultivo Interno de Ki. O documento registra combinações no teclado e no controle, custos, descoberta e conflitos de comandos por resolver. [Artes marciais e combos](../../docs/design/murim/tecnicas/01-artes-marciais-e-combos-secretos.md)
- **Mestres, inimigos e recompensas.** Seis mestres, doze inimigos, oito propostas de forja com o Mestre Brasa e quatro de alquimia. A tabela preserva as três encomendas atuais da oficina. [Mestres e bestiário](../../docs/design/murim/personagens-e-mobs/01-mestres-npcs-e-mobs.md), [drops, forja e alquimia](../../docs/design/murim/personagens-e-mobs/02-tabelas-drops-e-forja.md)
- **Roteiro.** Arco da Clareira a Jianghu, seis encontros de estrada e pistas para descobrir as oito técnicas. [Arco principal e encontros](../../docs/design/murim/roteiros/01-arco-principal-e-encontros.md)

### Decisões de integração e balanceamento

- Jori e a pedra de quatro pegadas de T05 ficam na Passarela dos Afogados. As duas estelas da Tumba associadas a B11 são as de T02 e T04. O Selo do Mestre é uma chave permanente do sarcófago e também um requisito da encomenda F07.
- O estudo do controle e os atributos PER e VON são propostas de expansão. As rotas e pistas usam as alternativas descritas nos documentos enquanto essas mecânicas estiverem em estudo.
- O extrato A02 cura 6 de Vida em 5 segundos como proposta. O junco do Pântano permite o preparo local e a sílica da Serra rende uma dose adicional. F08 pede tendão em ambas as variantes de pele. F02 e F04 ficam no backlog até existirem as mecânicas de ruído e abrasão.
- O reagente A03 tem preparo de entrada. O sachê A04 é uma opção de proteção prolongada contra o miasma. A Raiz Amarga, a máscara e o altar também permitem atravessar a névoa. A progressão da alquimia ainda precisa de teste de integração.

### Conferência cruzada dos cinco documentos

- **Mundo, cidades e facções.** Os quatro biomas usam os mesmos nomes no mundo, no roteiro e no bestiário. O Clã da Lâmina do Penhasco permanece na Serra e a Seita da Maré Oculta na Costa. A Caverna de Mineração e a Tumba de Mestre Antigo pertencem ao Subterrâneo.
- **Mestres e técnicas.** Os seis mestres usam no roteiro os nomes do bestiário. Os títulos T01 a T08 no roteiro correspondem às oito técnicas. T05 liga Jori à Passarela dos Afogados. T08 usa o limite inclusivo de 40 de Vigor, com pistas narrativas de Ivo e Brasa e descoberta pela experimentação.
- **Criaturas da Tumba e recompensas.** O Vigia dos Entalhes (B11) reage na passagem das duas estelas de T02 e T04. A Estátua do Mestre é o Guardião da Última Vigília (B12). As duas vias concluem as provas e liberam o mesmo Selo do Mestre. A encomenda F07 consome o pino de B11 e exige apresentar o selo, que permanece no inventário.
- **Controle e atributos.** A revisão preservou inputs propostos e dependências de implementação. Os conflitos de comando e o uso futuro de PER e VON seguem registrados nos documentos.
## Agentes do estúdio

Tabela oficial dos 16 agentes ativos em 9 de dezembro de 2026. Nenhum agente edita um arquivo que esteja travado por outro. Todo código passa pela revisão do dev - senior e por `dotnet build --no-incremental` com 0 erros antes de entrar na `main`.

### Coordenação e revisão

| Agente | Responsável por | O que fez nesta rodada | Pode editar | Proibido |
|---|---|---|---|---|
| Producer SpiritOfMurin | Fila de trabalho, travas de arquivos, integração e publicação | Distribuiu as frentes e as travas, integrou `c7a09ba` e `37f8c1c` na `main`, criou o índice criativo, alinhou a T08, consolidou o loot, escreveu este relatório, parou os testes a pedido do criador e publicou a rodada | `user-docs/relatorios/`, `production/session-state/`, `user-docs/tasks/`, `project.yaml`; merge e push de lotes aprovados | Escrever código C# de gameplay; liberar o mesmo arquivo a dois agentes |
| dev - senior | Revisão técnica independente, bugs críticos e desempenho | Revisou e aprovou `ac4464e`, `dce350c`, o Painel de Testes e Recursos; reprovou o primeiro commit `2ce8dfc`; definiu os retestes mínimos | Por padrão, nada: revisa em leitura. Correção cirúrgica só com trava própria | Aplicar, compilar ou trocar de branch durante uma revisão |
| CTO SpiritOfMurin | Arquitetura Godot, build e frame time | Triagem do pacote de FPS: o que já foi otimizado, as lacunas (fauna fora da câmera, falcão, mapa aberto, sem contador) e o protocolo de medição | Nada nesta missão: auditoria em leitura | Editar arquivos, rodar testes ou abrir o jogo |
| QA SpiritOfMurin | Evidências, classificação de falhas e critérios de aceite | Reconciliou a bateria original de 178 execuções e fez a triagem de Elementos (minérios subterrâneos e habitat efetivo) | Arquivos simples liberados: checklists, `production/qa/`, validação de JSON em `assets/data/` | Código C#; rodar testes sem autorização específica |

### Desenvolvimento

| Agente | Responsável por | O que fez nesta rodada | Pode editar | Proibido |
|---|---|---|---|---|
| Lead Dev SpiritOfMurin | Gameplay, física, colisões, movimento, IA de fauna e NPCs, pathfinding | Primeiro lote de estabilização: `2ce8dfc` reprovado e substituído por `ac4464e`, aprovado com 21/21 cenários | Arquivos liberados em `src/` e `tests/` do lote dele; na fila do FPS, `src/Creatures/*` e `src/Game/MapView.cs` após medição | Renderização e UI do Tech Artist; arquivos travados de outros agentes |
| Lead de Suporte SpiritOfMurin | Correções independentes de C# e testes de integração | `dce350c` (Ambientação, 20/20 por semente) e o patch de Recursos, publicado como `37f8c1c` (33/33 por semente na cópia dele) | Só o arquivo liberado, em cópia isolada; a cópia principal só com liberação do Producer | Código de produção sem trava; abrir o Godot no checkout de outro agente |
| Game developer SpiritOfMurin | Arquitetura central, sistemas novos e integração | Lote de Equipamento T18, Planície, Jornada e faca por `@uid`: 5 arquivos de teste alterados, sem commit; interrompido no teste com janela | `tests/integration/DisplayCheck.cs`, `EquipCheck*.cs`, `JourneyCheck.cs`, `PlainsCheck.cs`, `PlainsRoute.cs` | `RecursosCheck.cs`, `src/Dev/FrameStatsOverlay.cs`, `src/Plains/PlainsGame.cs`, `docs/design/`, relatórios |
| Tech Artist SpiritOfMurin | Renderização (`_Draw`), luz, partículas, shaders, UI/HUD, câmera e `F8` | Painel de Testes `c7a09ba` (0 erros), teste do vento 3/3 por semente na cópia dele, início do contador de FPS (interrompido) | `src/Dev/FrameStatsOverlay.cs` e `src/Plains/PlainsGame.cs` na worktree `perf/fps-overlay`; depois da medição, `PlainsShadows.cs` e `BosqueDesenho.cs` | `src/Creatures/*`, `MapView.cs`, `tests/`, dados JSON, saves |

### Criação (Murim)

| Agente | Responsável por | O que fez nesta rodada | Pode editar | Proibido |
|---|---|---|---|---|
| Creative Director Murim | Coordenar a equipe criativa e revisar `docs/design/murim/` | Criado nesta rodada. Confirmou que a pasta está estável; a auditoria de coerência está em andamento | `docs/design/murim/` | `src/`, `tests/`, `tools/`, `assets/data/`, `user-docs/`, `production/` |
| Murim World Architect | Mapa, biomas, perigos, travessias e recursos | Quatro biomas e 12 pontos de interesse | `docs/design/murim/mundo/` | Qualquer pasta fora da sua |
| Murim Sect & Dungeon Designer | Cidades, clãs, reputação, minas, tumbas e desafios | Cidade do Penhasco, Cidade da Maré, Caverna de Mineração e Tumba de Mestre Antigo | `docs/design/murim/vilas-e-dungeons/` | Qualquer pasta fora da sua |
| Martial Arts & Ki Designer | Artes marciais, combos, custos de Ki e descoberta | Técnicas T01 a T08 no teclado e no controle | `docs/design/murim/tecnicas/` | Qualquer pasta fora da sua |
| Murim Character & Bestiary Designer | Mestres, NPCs, inimigos, drops, forja e alquimia | Seis mestres e doze inimigos; loot ligado a 8 receitas de forja e 4 de alquimia | `docs/design/murim/personagens-e-mobs/` | Qualquer pasta fora da sua |
| Murim Lore & Narrative Writer | Arco principal, encontros, diálogos e pistas | Arco da Clareira a Jianghu, seis encontros e pistas das oito técnicas | `docs/design/murim/roteiros/` | Qualquer pasta fora da sua |

### Consultoria

| Agente | Responsável por | O que fez nesta rodada | Pode editar | Proibido |
|---|---|---|---|---|
| Game Designer SpiritOfMurin | Loop, progressão, economia e critérios de diversão | Sem tarefa nesta rodada | Nada: parecer em texto | Código e dados |
| CMO SpiritOfMurin | Produto, apresentação e apelo inicial | Sem tarefa nesta rodada | Nada: parecer em texto | Código e dados |

## QA original

O Painel de Testes terminou a rodada de 9 de dezembro, iniciada às 10h03, em 1h33min48s. O relatório local está em `production/qa/execucoes/2026-12-09_10-03-52/relatorio.html`, acompanhado do Markdown e dos registros por execução.

- **178 execuções.** 129 passaram, 46 receberam veredito de falha e 3 foram puladas porque exigiam janela.
- **1.913 verificações.** 1.738 passaram e 175 falharam. Um cenário pode falhar mesmo com todas as verificações impressas aprovadas, por exemplo se atingir o limite de tempo.
- **6 execuções chegaram a 600 s.** Retrato, conjunto, sabre e catálogo de Equipamento T18, além das duas fases de nova jornada. A cobertura gráfica de vento também ficou pendente nas duas sementes.
- **2 execuções de habitat da semente 777 aparecem com falha e 8/8.** O relatório lista todas as verificações aprovadas. A classificação do processo precisa ser verificada separadamente.
- **3 exceções nos registros.** Referências a objetos já descartados em T08i e T08b e ausência de elemento no mapa T18.

### Triagem técnica

- **Interface.** O botão de gastar ponto da ficha e a volta do menu de controles saem da área clicável em painéis estreitos. Os testes de bolsa, atalhos e equipamento também comparam IDs de catálogo com IDs de unidades que incluem sufixo `@uid`.
- **Progressão, prólogo e jornada.** Constituição deve conferir a recuperação vigente de Vigor, 8,4/s → 9,2/s. Ofícios usam os marcos 10, 25 e 40 do T20. O teste do menu precisa refletir a presença da Galeria e a condição de exibir Continuar. Falhas na preparação e na gravação podem deixar a retomada sem dados.
- **Fauna.** T08i e T08b precisam de reprodução e validação de remoção, aproximação e direção. As verificações de faisões, coelho, alcateia e territórios incluem causas distintas e precisam de resultados por semente.
- **Equipamento, ambiente e geração.** O teste do mapa T18 exige a Galeria mas inicia o laboratório. O teste de dia ainda espera 480 s, ante 960 s nos dados. A fixture de água, a métrica do vento e a amostragem de recursos precisam de verificação antes de mudar regras de produção.
- **Captura gráfica.** A rodada registrou janelas minimizadas de 64×64. Para medir pixels, mira e cliques, os cenários correspondentes precisam de uma janela renderizada com dimensões verificadas. Os três cenários pulados são Recuperação do protótipo / layout e Tela e mapa / measure e click.

### Cenários com falha no relatório original

| Grupo | Cenário | Verificações aprovadas | Duração |
|---|---|---:|---:|
| Unidade | Testes de unidade | 80/82 | 2 s |
| Prólogo (Vale) | prologue | 31/32 | 39 s |
| Recuperação do protótipo | controls | 11/14 | 3 s |
| Novidades (pedido 13) | bag | 9/11 | 6 s |
| Atributos e Ki (pedido 14) | plains | 15/16 | 8 s |
| Bolsa, ficha e HUD (T06) | bolsa | 9/14 | 10 s |
| Bolsa, ficha e HUD (T06) | atalhos | 4/8 | 6 s |
| Bolsa, ficha e HUD (T06) | atalhos2 | 1/3 | 4 s |
| Bolsa, ficha e HUD (T06) | ficha | 3/10 | 5 s |
| Bolsa, ficha e HUD (T06) | percurso, semente 20261126 | 8/9 | 9 s |
| Bolsa, ficha e HUD (T06) | percurso, semente 777 | 8/9 | 11 s |
| Combate e fauna (T07) | coelho, semente 20261126 | 3/4 | 20 s |
| Combate e fauna (T07) | vento, semente 20261126 | 0/1 | 6 s |
| Combate e fauna (T07) | vento, semente 777 | 0/1 | 6 s |
| Faisões (T08a) | persiste, semente 777 | 2/4 | 13 s |
| Faisões (T08a) | persiste2, semente 777 | 1/2 | 4 s |
| Víbora e tartaruga (T08b) | habitat, semente 777 | 8/8 | 13 s |
| Víbora e tartaruga (T08b) | tartaruga, semente 777 | 2/5 | 24 s |
| Gafanhoto e louva-a-deus (T08c) | habitat, semente 777 | 8/8 | 8 s |
| T08f | t08f, semente 20261126 | 15/16 | 5 s |
| T08i | t08i, semente 20261126 | 11/12 | 30 s |
| T08g | t08g, semente 777 | 10/11 | 5 s |
| Equipamento (T18) | retrato | 0/0 | 600 s |
| Equipamento (T18) | conjunto | 0/0 | 600 s |
| Equipamento (T18) | sabre | 0/0 | 600 s |
| Equipamento (T18) | catalogo | 1/1 | 600 s |
| Equipamento (T18) | bolsa, semente 20261126 | 7/18 | 12 s |
| Equipamento (T18) | combate, semente 20261126 | 8/9 | 10 s |
| Equipamento (T18) | continuar, semente 20261126 | 1/2 | 4 s |
| Equipamento (T18) | bolsa, semente 777 | 7/18 | 10 s |
| Equipamento (T18) | combate, semente 777 | 8/9 | 8 s |
| Equipamento (T18) | continuar, semente 777 | 1/2 | 4 s |
| Equipamento (T18) | mapa | 5/13 | 2 s |
| Equipamento (T18) | oldsave | 3/4 | 4 s |
| Recursos (Entrega 5) | work, semente 20261126 | 28/29 | 39 s |
| Recursos (Entrega 5) | work, semente 777 | 25/28 | 38 s |
| Elementos (padrão) | no mundo, semente 20261126 | 65/90 | 64 s |
| Elementos (padrão) | no mundo, semente 777 | 62/89 | 75 s |
| Planície | semente 20261126 | 36/43 | 110 s |
| Jornada | nova, semente 20261126 | 12/20 | 600 s |
| Jornada | retomada, semente 20261126 | 0/2 | 4 s |
| Ambientação | dia, semente 20261126 | 16/19 | 13 s |
| Planície | semente 777 | 35/43 | 110 s |
| Jornada | nova, semente 777 | 12/20 | 600 s |
| Jornada | retomada, semente 777 | 0/2 | 4 s |
| Ambientação | dia, semente 777 | 14/19 | 15 s |

## Primeira entrega da estabilização

O Lead Dev registrou compilação com 0 erros e 4 avisos no primeiro commit local, `2ce8dfc`. O Producer encontrou o Godot no caminho de `project.yaml` e executou 21 cenários por CLI em modo sem janela. Foram **16 aprovados e 5 com falha, com 312/325 verificações aprovadas**. Os registros ficam em `production/qa/execucoes/2026-12-09_11-55-52_foco_2ce8dfc/`.

| Cenário com falha | Resultado | Conclusão da revisão |
|---|---:|---|
| Unidade | 81/82 | CON passou. Esfolar ainda precisa conferir a promoção de grau devolvida por `AddPractice` |
| Recovery, Controles | 10/14 | A segunda fileira de botões sobrepõe a lista e captura o clique de Voltar |
| Recovery, persistência dos controles | 2/4 | Reexecutar em sequência com os argumentos oficiais depois da correção de Voltar |
| Atalhos de inventário | 7/8 | Equipamento e ordem passaram. A asserção da HUD precisa incluir G de comida, que já faz parte da barra |
| T08b, tartaruga, seed 777 | 2/7 | Detecção da aproximação, casco frontal e referência descartada seguem em investigação |

Prólogo ficou em 32/32. Bolsa, ficha, fabricação e atributos passaram nas fases focadas. Os percursos de inventário, T08f, T08g e T08i passaram nas duas sementes. A tartaruga da semente 20261126 passou em 10/10.

O dev - senior reprovou o commit inicial. O Lead Dev recebeu a revisão com os arquivos liberados exclusivamente para o lote corretivo. As outras frentes técnicas permanecem na fila.

### Segunda revisão

O `dev - senior` aprovou o diff de `ac4464e`, que substituiu o primeiro commit local. As fileiras dos botões de Controles agora reservam espaço próprio. A ficha compacta volta a exibir a prévia. O teste de Esfolar confere a promoção de grau na carcaça correta, e o de atalhos inclui o slot G. O teste de tartaruga exige recolhimento pela aproximação e verifica a validade da instância após os golpes. O teste do coelho isola predadores pelo tipo.

O build independente de `ac4464e` teve 0 erros e 4 avisos preexistentes. O reteste sem janela aprovou **21/21 cenários e 327/327 verificações**, com código de saída 0 em cada cenário. Passaram Unidade 82/82, Prólogo 32/32, Atalhos 8/8 e Ficha 10/10. T08i passou 14/14 e a tartaruga passou 10/10 nas sementes 20261126 e 777, sem `ObjectDisposedException`. Os registros estão em `production/qa/execucoes/2026-12-09_12-21-34_foco_ac4464e/`. A fase Controles registrou 13/13 e a de persistência 4/4 com as preferências oficiais de teste. O 14º registro da primeira rodada era um diagnóstico de falha lançado apenas quando a linha Voltar não tinha posição na tela. A segunda execução fechou os dois menus por clique e confirmou a tecla U e o salvamento das preferências.

A revisão registrou a abreviação de nomes e a exibição reduzida das proficiências na ficha compacta, a contagem de territórios esperada por semente em T08g e o ajuste de Vida usado para isolar o texto da ficha no teste. Os logs ainda registram avisos de objetos remanescentes na saída em alguns cenários, também presentes na bateria original.

### Entregas posteriores à segunda revisão

- **Ambientação, dia.** O commit `dce350c` ajusta as expectativas de duração do dia, o isolamento do vento, a entrada em água funda e o limiar de Ki. O Lead de Suporte reportou build com 0 erros e aprovação de 20/20 em cada semente (20261126 e 777). O dev - senior aprovou a revisão estática. Evidência local em `production/qa/execucoes/2026-12-09_12-26-00_ambientacao_dia/resultado.txt`.
- **Painel de Testes.** O commit `c7a09ba`, integrado na `main`, mantém 178 cenários, marca nove como dependentes de janela e exibe aprovação incompleta, falhas do processo e limite de 10 minutos. O dev - senior aprovou a revisão estática. O Tech Artist reportou build de Release com 0 erros e publicação local do executável de teste. No reteste sem janela de Tela e mapa, 93/93 verificações passaram, duas fases foram puladas e o veredito foi “aprovação incompleta”. Com janela no monitor 2, todas as fases rodaram. A medição passou 5/5 e o teste de clique falhou 5/6 ao procurar a linha da faca pelo ID antigo. O lote de Equipamento, Planície e Jornada também cobre esse ajuste. Relatórios locais em `production/qa/execucoes/2026-12-09_15-14-06/` e `production/qa/execucoes/2026-12-09_15-15-19/`. A automação continua dependendo do veredito do relatório, pois o próprio painel em `--auto` termina com código zero.
- **Recursos.** Patch preparado e aprovado em cópia temporária na fase de trabalho, com 33/33 por semente. Retomada, arbustos e save antigo passaram em retestes. Uma falha no encerramento do Godot após a fase de arbustos passou sem reincidência em duas novas execuções. O dev - senior aprovou o patch, e ele entrou na `main` como `37f8c1c`, com 0 erros. O reteste na `main` foi interrompido.
- **Vento, Equipamento T18, Planície, Jornada e percurso.** Patches separados preparados. Vento teve 3/3 em cada semente com janela na cópia temporária. Os demais precisam de compilação e retestes após a integração.
- **Faisões e catálogo de elementos.** A falha de persistência dos faisões na semente 777 segue em investigação. A triagem de elementos separou minérios subterrâneos da amostra de superfície. O cruzamento entre habitat base e habitat efetivo ainda precisa ser confirmado com evidência da instância antes de alterar regras de geração.

## Pacote 2 · Desempenho e FPS

O CTO concluiu a triagem estática. Os commits abaixo já existiam antes desta rodada. Ainda não há uma medição comparável nem um indicador de FPS e tempo por quadro no HUD de depuração.

| Frente | Evidência no código | Trabalho restante |
|---|---|---|
| Desenho procedural | `407cd68` evita redesenhos fora da câmera em `WorldElement.cs`. `205b0e7` reutiliza texturas das árvores em `BosqueDesenho.cs`. `PlainsShadows.cs` limita o redesenho a 20 Hz. | Medir o custo da atualização de luz e dos percursos pelas listas em `PlainsShadows.cs`. `CaisArt.cs` e `RochaArt.cs` não têm laço por quadro próprio. |
| Interface e alocações | `e35b506` limita o redesenho de painéis e reaproveita rótulos. O marcador animado mantém seu redesenho a cada quadro. | Medir se a quebra de texto e o redesenho do mapa aberto em `MapView.cs` têm custo relevante. |
| Fauna, NPCs e efeitos | `b4f2130` reduz alocações e consultas na alcateia. Lobos, coelhos, tartarugas e outras espécies já evitam parte do desenho fora da câmera. Água e aves ambientais têm limites de atualização. | A simulação da fauna continua ativa fora da câmera. O falcão ainda redesenha sem teste de visibilidade. Medir fauna, partículas e NPCs antes de mudar a frequência ou a ordem de atualização. |
| Indicador de desempenho | A busca no código da campanha não encontrou o contador solicitado. | Instrumentar FPS e tempo por quadro em modo de depuração, medir e revisar o resultado. |

A sequência técnica preserva as travas. Primeiro, o responsável pelo indicador prepara a medição com um componente de depuração isolado. Depois, o Tech Artist trata custos de desenho confirmados e o Lead Dev trata custos de simulação confirmados. As comparações usam a mesma máquina, resolução de 1280×720, renderizador, limite de quadros, semente, câmera, hora, clima, população e percurso. Registrar tempos típicos e piores por quadro, alocações e pausas de coleta de memória, com várias repetições. Qualquer mudança de frequência da IA exige conferir estados, posições, dano e compatibilidade de salvamentos.

## Curadoria visual da Sprint 2

O inventário de exemplares encontrou 30 pastas de pacotes e uma imagem avulsa, totalizando 5.611 arquivos. A seleção é uma referência de trabalho. As peças candidatas precisam ser avaliadas na grade do jogo, em escala real, com contorno e paleta coerentes. A seleção favorece variantes sem sombra projetada embutida, para manter a projeção com o sistema da cena. A liberação de uso depende da licença aplicável ao pacote.

### Seleção e sequência propostas para a Sprint 2

- **Candidatos a adaptação:** `arbusto`, `arvores`, `rocha`, `cristais` e `JianghuImmortalPeaksLite` para vegetação e terreno. `fundo-agua` e `tesouros-praia` para margem e Cais. `cenario-casa` para peças isoladas de mobiliário. A arte de animais precisa de redução de detalhe.
- **Referências de desenho:** `livro-magia` para ícones, `arvores-misticas` para silhuetas, `ruinas`, `objetos-caverna` e `dungeon*` para volumes e composição. A imagem de layout serve de referência para posicionamento.
- **Aceite técnico de uma peça:** conferir a leitura em 640×360, escala, contorno, paleta, licença e ausência de sombra embutida. A sombra projetada continua com `PlainsShadows.cs`.

| Ordem | Entrega proposta | Responsáveis e trava de escrita |
|---|---|---|
| 2A | Prancha de referência e ajuste da margem do aviso | Tech Artist. Arquivos de prévia, interação e peças selecionadas |
| 2B | Natureza e margem no trajeto Clareira–Trilha–Cais | Tech Artist. Arte de vegetação, rochas e sombras |
| 2C | Cais, portão e interiores | Tech Artist. Arte do vilarejo e composição do mapa |
| 2D | Ícones do Livro de Técnicas e interface | Tech Artist. Painel do livro e arte de ícones |
| 2E | Percurso e recompensas do Pacote E | Lead Dev. Progressão e dados do lote aprovado. Game Designer e CMO consultivos |
| 2F | Validação final e documentação | QA e dev - senior. Evidências, checklist e checkpoint da sessão |

O plano visual continua como proposta. Cada lote requer trava exclusiva, compilação e revisão independente antes de abrir o seguinte.
## Sequência das entregas técnicas

As três frentes com Claude preparam correções em paralelo em cópias temporárias de seus arquivos. A cópia principal fica reservada para a entrega em validação. Cada correção entra na `main` após reteste e revisão do `dev - senior`. O Lead de Suporte recebeu `AmbientCheck.cs` para a próxima integração, com reteste da fase dia nas duas sementes. Equipamento T18, Planície e Jornada têm três diffs preparados e pendentes de compilação e reteste. O Tech Artist relatou 3/3 no teste de vento em cada semente, em cópia temporária com janela real. Nessa cópia, 4.062 e 4.289 pixels mudaram entre as capturas, com ruído zero. O teste de vento precisa ser repetido após a integração, junto às fases gráficas pendentes de T18, Controles e Tela e mapa.

1. **Estabilização crítica.** Ficha, Controles, Constituição, Esfolar, Prólogo e regressões de fauna da primeira entrega. Cada entrega segue para revisão D com os arquivos identificados e os resultados da compilação e das cenas afetadas.
2. **Regressões do restante da bateria.** Equipamento, jornada, inventário e Planície compartilham verificações de IDs, estado e salvamento. Ambientação, recursos, amostragem e diagnóstico do executor ficam em entregas separadas quando a causa exigir arquivos distintos.
3. **Renderização e desempenho.** Usar as mesmas cenas, sementes e dimensões para medir FPS e tempo de quadro antes e depois. Revisar redesenhos, alocações e custos fora da câmera. A simulação de fauna e NPCs requer validação de comportamento para qualquer mudança de frequência. Medir as cenas que exigem renderização em janela real.
4. **Preparação da Sprint 2.** Registrar a curadoria de referências visuais e o índice criativo. Conferir F8 no editor e manter a sombra projetada sob o sistema de cena.
