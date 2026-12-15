# Ateliê 09 · Rochas, jazidas e mineração

## Missão do Codex local

Quero que o jogador veja uma encosta e consiga escolher onde parar. De longe reconhece a massa de pedra e a trilha livre. De perto distingue pedra comum, jazida exposta, pista de escavação e cascalho. A cada impacto válido percebe quanto trabalho já fez. Ao voltar de uma expedição, entende por que vale a pena levar o material a Mestre Brasa.

**Execute agora somente a etapa 1.** Leia a ficha inteira e entregue auditoria, prancha HTML interativa e perguntas de aprovação em lote. Não implemente nada no jogo até eu responder. Arte, pistas e distribuição têm aprovações independentes. Não confunda a autorização para preparar uma proposta com autorização para alterar os dados.

## 1. Preparação

Trabalhe exclusivamente em `D:\Progr\SpiritOfMurin`. Leia `AGENTS.md`, `CLAUDE.md`, as instruções aplicáveis e o índice de relatórios. Confira branch, status, diff preparado e local, arquivos não rastreados, worktrees e `git fetch origin`. A referência histórica é [64682d4](https://github.com/RaulDuque/SpiritOfMurin/commit/64682d49c208036877f339ef8180f48f4af402d8), encerramento do Ateliê 08. Trabalhe sobre a main atualizada em `atelier/rochas-jazidas-mineracao`, criada ou retomada na mesma pasta. Preserve o trabalho da branch se ela já existir.

Respeite todas as alterações pessoais, inclusive se ainda existirem em `PainelDeTestes.exe`, `docs/design/murim/README.md` e `docs/design/murim/tecnicas/01-artes-marciais-e-combos-secretos.md`. Registre hashes antes e depois sem publicar conteúdo pessoal. Se houver conflito, explique antes de mover ou guardar trabalho. Nada de clones, worktrees adicionais, OpenBot, agentes, subagentes, novos chats, configurações globais ou force push.

Leia nesta ordem:

- `design/art/art-bible.md` com as decisões dos Ateliês 02, 07 e 08, e o relatório final `user-docs/relatorios/2026-12-14-atelier08-natureza-viva.md`.
- `promptgpt/auditoria-pos-openbot-decisoes.md`, D10–D14, incluindo a tabela consolidada. Localize o histórico de P4 e preserve a curadoria da clareira, margem, trouxa e vegetação.
- `design/gdd/world-resources.md`, `design/gdd/materiais-raros.md`, `assets/data/elements/LEIA-ME.md`, decisões da T15 e relatórios sobre a pedra comum, T18b, T18c e o Cais. Verifique o estado atual antes de adotar números antigos.

A estética de referência é a Planície Verdejante com Natureza Viva C e o Espadachim Negro B, 48 px da sola ao coque sem contorno. Mantenha o desenho do herói. A troca de natureza por Shift+F4, a preferência salva e o padrão de novas jornadas do Ateliê 08 devem sobreviver. A auditoria anterior descreve um padrão PNG mais antigo. Siga os caminhos ativos de inicialização e de Continuar antes de concluir o que aparece hoje.

## 2. Auditoria de ponta a ponta

Siga um exemplar desde o arquivo de dados até o inventário, a peça fabricada e o retorno pela jornada. Cite arquivo e símbolo de cada etapa decisiva. Classifique as conclusões em código confirmado, referência histórica, inferência e proposta.

| Pergunta | Onde começar |
|---|---|
| O que o mundo escolhe para o ladrilho? | `src/Plains/PlainsWorld.cs`, `src/Elements/ElementDef.cs`, filtros de superfície, habitats e regras de exclusão |
| O que a pá revela e o que existe no subsolo? | `src/Plains/DigRules.cs`, `assets/data/plains/plains_escavacao.json`, geradores de cavernas, masmorras e túmulos |
| Quem desenha a pedra, a rocha especial e a jazida? | `src/Elements/Rocks/RochaArt.cs`, `RochaTalhadaArt.cs`, `RochasCodigo.cs`, `src/Elements/Minerios/JazidaArt.cs` e classes registradas por material e porte |
| Onde estão a malha, paleta e aparência original? | Seguir forma, cores, largura e trechos de `RochasCodigo.Jazida` até cada fonte. Conferir PNGs em `assets/art/natureza/` e acervo de cultivo disponível no projeto |
| Como muda a aparência ao trabalhar? | `WorldElement`, `ElementPose`, `RochasCodigo.Rocha`, `Talhada`, `Jazida`, `Rachaduras`, `Lascas`, alternativas de desenho e estado esgotado |
| Quem define luz e custo? | `src/Plains/SceneLight.cs`, `PlainsShadows`, `VolumeKit` em `src/Elements/Flora/PinheiroArt.cs`, cache, cota de geração e retomada |
| O que persiste? | Rastrear trabalho parcial, esgotamento e inventário até a meditação e a leitura principal/anterior. Conferir recuperação de jornadas antigas pelo Ateliê 06 |
| Como o jogador aprende a encontrar jade? | `assets/data/plains/plains_vilarejo.json`, pista, receita, taxa e prazo de Brasa. Conferir diálogos e eventuais traduções |

Apresente uma tabela curta de diferenças por modo e local. Separe objetos da campanha, exemplares exclusivos da Galeria, cena opcional do Laboratório e pedras fixas da clareira. Uma peça disponível em mostruário não comprova obtenção em campanha. Não transfira o comportamento de uma família para outra sem seguir o código.

Preserve os desenhos do criador. Registre hashes das fontes dedicadas e inventarie símbolos quando a arte dividir arquivo com o renderizador. Consulte anexos recuperados apenas quando pertinentes e acessíveis. Nunca publique anexos privados ou artes de origem desconhecida. Se faltar um original, identifique a lacuna. Não complete uma matriz com desenho inventado apresentado como original.

## 3. Rocha com volume e contexto

Prepare duas leituras do mesmo conjunto de pedras, na mesma posição, luz, semente e escala. **A · Pedra de margem** usa formas baixas, planos largos, bordas gastas, pequenas lascas e base úmida. **B · Afloramento da encosta** usa fraturas inclinadas, blocos sobrepostos, estratos assimétricos, reentrâncias e sombra em cunha. **C · Por habitat** combina os melhores resultados. Mostre a transição em terreno intermediário. Use a informação de habitat disponível sem mudar a geração.

Desenhe dez estudos nomeados para a pedra comum. São perfis visuais, sem novos recursos ou IDs. Reaproveite variações equivalentes que já existirem.

| Perfil | Assinatura visível a 1× |
|---|---|
| Laje de vau | Topo baixo irregular e uma aresta molhada junto ao chão |
| Seixo partido | Faces gastas interrompidas por uma quebra angular limpa |
| Dente da encosta | Pico deslocado e uma face profunda virada para o declive |
| Duas irmãs | Dois volumes desiguais com contato escuro e base única, sem falso corredor |
| Costela antiga | Estratos diagonais cortados por uma fratura transversal |
| Pedra enterrada | Terra avançando em degraus sobre uma das quinas |
| Testemunha do bosque | Musgo descontínuo em frestas úmidas sem imitar jade |
| Cunha de granito | Face lateral estreita e grande plano superior quebrado |
| Rocha do barranco | Base inclinada, lascas assentadas e terra aderida |
| Pedra de ombro largo | Massa central com saliência curta e recorte negativo junto à base |

Mostre os perfis como estudos. Evite repetição por espelhamento, círculos com um risco em L, semicírculos uniformes, retângulos lavrados ao ar livre e ruído pontilhado em toda superfície. Use contorno externo legível, face superior, face de luz, face em sombra, contato curto e poucos acentos. Uma fissura natural precisa se distinguir da rachadura causada pelo jogador. Blocos lavrados continuam associados à masmorra. Preserve os apoios da vala, a escarpa, os sinais da Mestra, a Gruta do Eco e a entrada do Sulco.

A dimensão visual deve respeitar a base de interação já existente. Mostre pivô, limites do corpo e ponto de alcance sobre a proposta. Se uma nova silhueta sugerir uma parede onde o herói passa, corrija a silhueta. Não aumente a colisão para acomodar arte.

## 4. D12 · Os 36 desenhos do criador

Faça um catálogo interativo dos 12 materiais × 3 portes. Obtenha os nomes, IDs e correspondências reais do projeto. Investigue qualquer diferença de contagem. Para cada exemplar mostre lado a lado:

1. Malha e paleta originais do criador, sem retoque.
2. Caminho Código atual, com a base e o pivô usados no jogo.
3. Caminho PNG atual.
4. Proposta em que a pedra recebe o veio respeitando a identidade original. Mostre separadamente qualquer adaptação sugerida ao PNG.

Use o suporte de rocha, o encaixe em uma fratura, a sombra de contato na junção e pequenas lascas para melhorar a integração. Preserve as proporções, a silhueta, as cores próprias e as variações de tamanho do mineral. Não transforme todos em um cristal recolorido. Não substitua PNGs nem altere matrizes, paletas, ícones, nomes ou IDs nesta etapa. Uma adaptação posterior exige aprovação específica. Mostre a matéria no chão e o item obtido na bolsa quando já houver ícone correspondente.

Priorize as duplas carvão/obsidiana e prata/quartzo e a diferença entre jade e musgo. Mostre-as sem nomes em fundo de grama, lama e rocha, de dia e à noite, em cores, cinza e silhueta. Inclua “Revelar nomes”. Um brilho deve reforçar uma identidade que já funciona com o brilho desligado. Verifique se materiais raros continuam reconhecíveis sem revelar um veio que ainda está enterrado.

## 5. O golpe precisa aparecer na pedra certa

Mostre na prancha uma sequência manual quadro a quadro da pedra comum em `assets/data/elements/rochas/pedra.json`. Na referência, resistência 5, picareta, cascalho, 2–3 Pedras Brutas, 1–2 Sílex e 3 XP. A base inteira tem meias-larguras e alturas definidas nos dados e o estado esgotado tem base zero. Confirme a unidade desses campos no código. Preserve o que já está definido.

Use exemplos de trabalho efetivo de 1 unidade, identificando ferramenta e condição reais quando confirmadas. A barra deve mostrar unidades de trabalho. Não pressupor cinco apertos de tecla para qualquer ferramenta ou reforço.

| Trabalho de referência | Leitura proposta |
|---|---|
| 0/5 | Forma íntegra com fissuras geológicas discretas |
| 1/5 | Lascado curto em uma quina |
| 2/5 | A mesma marca avança até a mudança de plano |
| 3/5 | Uma ramificação passa pela face lateral |
| 4/5 | Fenda profunda e pequeno fragmento destacado, ainda bloqueia se a regra assim determinar |
| 5/5 | Cascalho assentado, sem núcleo intacto ou falsa barreira |

As rachaduras devem crescer da mesma origem. Use a variação estável e o progresso já persistido. Se o trabalho avançar várias unidades, mostre o estado alcançado. Se o golpe for recusado, não desenhe dano permanente. Não deixe a luz esconder a informação de trabalho. Compare estado comum, veio mineral de cada porte e rocha especial com resistências próprias. Respeite as diferenças de esgotamento. Evite animar a concessão de itens ao revisitar um objeto já esgotado.

Inclua como exemplo documental uma meditação com 3/5 e uma gravação anterior com 1/5. Cada leitura deve desenhar o estado daquela jornada. Não abra, altere ou corrompa saves reais. Preserve desgaste por unidade, conserto, reserva no próximo golpe, reforço de Ki e prática pelo trabalho efetivo. Nenhuma mudança de fórmula nesta entrega.

## 6. D10 e D11 · A expedição ao ferreiro

Comece pela pergunta prática. Quem acaba de chegar ao Cais consegue seguir a pista de Brasa e voltar com duas unidades de jade bruta para encomendar o machado? Diferencie possibilidade, frequência esperada e disponibilidade garantida. Não prometa sucesso em toda semente.

### A pista

Na base consultada, Brasa fala em veios verdes no Bosque do Orvalho e nas margens. Confira `assets/data/elements/minerios/jade/minerio_jade_pequena.json` e a definição média. Um mapa de habitats vazio não exclui escavação ou geração por outro sistema. Siga separadamente os filtros de veio exposto, descoberta pela pá e jazida subterrânea até o drop. Registre item, ferramenta de descoberta, ferramenta de extração e condições de acesso. Confira se alguma fonte depende do próprio equipamento pretendido.

Compare três soluções sem aplicar nenhuma agora:

- **A · Pista imediata.** Manter a geração e ajustar a fala apenas para fontes alcançáveis já confirmadas. Se a margem for válida, uma candidata é “Na margem, cave com a pá. Se achar jade, use a picareta.”
- **B · Rastro no bosque.** Propor jade pequena rara exposta no Bosque do Orvalho, preservar alternativas enterradas e alinhar a indicação de Brasa. Mostrar o peso proposto, justificativa e efeitos nas demais escolhas. Só mencionar a nova origem quando ela estiver ativa.
- **C · Distribuição seletiva.** Corrigir a pista e ampliar a diversidade por habitat com as restrições abaixo. Separar a decisão do jade das mudanças dos demais minérios.

Mostre o que levar ao ferreiro e o que falta depois de conseguir a primeira jade. Referência da receita no fechamento do 08: 2 jade_bruta, 1 tora, 1 tira_amarracao, 24 Moedas e 1 amanhecer. Preserve a receita, os preços e o prazo. Não barateie o item para mascarar uma pista contraditória.

### Distribuição

Compare o pai do commit [90ffcb5](https://github.com/RaulDuque/SpiritOfMurin/commit/90ffcb5), o próprio commit e a base atual. Confira os 24 arquivos citados na auditoria e identifique mudanças posteriores. Apresente uma tabela filtrável por material, porte e habitat com peso anterior, peso atual, proposta, elegibilidade, via de obtenção, motivo e impacto. Distinga a lista de arquivos alterados do catálogo inteiro de 36 desenhos.

Para cada habitat descreva os filtros e a ordem do sorteio. Se houver uma escolha proporcional simples, a participação condicional do elemento é o peso dele dividido pela soma dos pesos de todos os candidatos elegíveis na mesma etapa. Inclua candidatos não minerais quando competirem ali. Considere as etapas anteriores, rejeições e limites antes de estimar probabilidade por ladrilho. Se os dados não bastarem, mostre o que falta. Não confunda peso 0,35 com 35% de chance no mundo. Não execute simulações.

Mostre uma conta com números reais de um habitat antes e depois, incluindo um recurso vizinho cujo peso ficou igual mas cuja participação pode mudar. Compare acesso a pedra comum e sílex, primeira picareta, jade, quartzo, estanho e obsidiana. Preserve o papel da encosta e o valor de explorar o subsolo. Mantenha a clareira transitável e a margem legível conforme D13 e D14. Não recoloque indiscriminadamente todos os pesos antigos.

Antes de recomendar a alteração de qualquer tabela, descreva se o sorteio compartilhado poderia deslocar árvores ou pedras em jornadas existentes. Verifique se as chaves de trabalho parcial dependem de posição, ordem, tipo ou ID. Proponha proteção para áreas já vistas e modificadas e uma opção limitada a novas jornadas se a estabilidade não puder ser demonstrada. Não migre saves nem altere o gerador nesta fase.

## 7. Prancha HTML de aprovação

Entregue em `user-docs/relatorios/` os arquivos `AAAA-MM-DD-atelier09-rochas-jazidas.html` e `AAAA-MM-DD-atelier09-rochas-jazidas.md` usando a data da rodada. Atualize o índice dos relatórios. A página deve abrir por duplo clique no Windows, sem servidor, dependências externas ou acesso ao jogo. Reaproveite os controles úteis do Ateliê 08. Abra na visão 1× e deixe legendas fora do terreno.

- **Primeira tela.** O mesmo enquadramento em Código atual, PNG atual e C proposta. Herói de 48 px, pinheiro, margem, pedra comum, cascalho e jazida. Fixe semente, pivôs, câmera e instante. Dê opções de alternância rápida e lado a lado.
- **Perfis e catálogo.** Dez estudos, matriz de 36 exemplares, comparação por material e porte, vista sem nomes, cinza, silhueta e ampliação inteira 1×, 2× e 3× com nearest. Carregue detalhes sob demanda para não poluir a tela.
- **Trabalho.** Seletor de progresso, voltar uma etapa, próximo quadro e restaurar. Mostre sobreposição opcional de pivô, área física, alcance e limites da textura. Explique em legenda o que é valor do jogo, cálculo ou estudo.
- **Ambientes.** Clareira com pedras fixas, margem úmida, Bosque do Orvalho, encosta dos lobos, trecho subterrâneo e proximidade da Gruta do Eco. Compare manhã, entardecer, chuva, noite e fogueira. Mantenha a mesma rocha ao trocar o lado da luz. Mostre sombra projetada e contato separadamente. Preserve a legibilidade de pegadas e avisos de animais. Não revele soluções das masmorras.
- **Economia.** Pista atual e alternativas, cadeia da jade até Brasa, tabela de habitats e diferenças entre obter material jogando e selecioná-lo na Galeria.

Quando não houver uma captura ou exportação existente, faça uma reprodução documentada a partir dos dados disponíveis. Rotule origem por recorte, incluindo o que é transcrição de C#, PNG, estudo original ou montagem. Não afirme que a prancha comprova o comportamento do jogo. Pode abrir o HTML em navegador para inspeção visual manual. Se não conseguir, relate a limitação.

## 8. Sete decisões em uma única rodada

No Markdown inclua links para os recortes correspondentes, alternativas, recomendação, consequências e um bloco de respostas copiável. Diferencie sugestões de decisões já aprovadas.

1. Quais perfis de rocha ficam em cada habitat? Recomendo C com seleção por ambiente.
2. Quais estudos precisam de ajuste de porte, contraste ou base para caber na interação existente?
3. Como preservar os originais de cultivo nos modos Código e PNG? Recomendo preservar as matrizes e validar primeiro o encaixe sobre a pedra.
4. Qual leitura de progresso escolher para fissuras, lascas e cascalho? Mostre a comparação a 1×.
5. Qual solução da pista de Brasa aprovar? Recomendo B se a obtenção for compatível com a raridade e a segurança da jornada. Caso contrário, A.
6. Quais linhas da distribuição aprovar, adiar ou manter? Dê opção de autorizar só a pista e a arte.
7. Como aplicar mudanças de distribuição sem deslocar recursos existentes? Seja explícito sobre o que acontecerá ao continuar uma jornada antiga.

**Fim da etapa 1.** Revise o diff e publique somente prancha, relatório, índice e eventuais recursos indispensáveis da apresentação na branch da tarefa. Confira o SHA no remoto. Informe caminho local, links, limites da inspeção e decisões. Sem revisão independente. Não altere C#, cenas, arte de produção, dados do jogo ou preferências. Não compile, crie ou rode testes, simulações, Godot, jogo ou Painel. Não integre à main. Aguarde minha aprovação explícita em lote.

## 9. Etapa 2 · Somente após aprovação

Implemente apenas os itens liberados. Em caso de aprovação parcial, mantenha intocadas as áreas pendentes. Separe commits de arte, pista, distribuição e documentação. Não substitua o sistema compartilhado de luz ou de elementos e não mude o restante da vegetação.

- Ancore a geometria no pé. Reutilize faces e fissuras estáveis por variante. Preserve o contorno no lado escuro, mantendo luz e sombra coerentes com a cena. Uma sombra de contato curta e uma única projeção. Não grave uma segunda projeção na textura.
- Aproveite o cache e a cota compartilhada do Ateliê 08. Evite chaves por instante, posição contínua de luz, progresso fracionário ilimitado ou coordenadas sem limite. Separe a forma estática dos poucos efeitos móveis. Dimensione textura pelo contorno extremo e mostre a estimativa RGBA8 por variante. Preserve a exibição enquanto a geração aguarda cota e descarte as imagens em segurança. Não anuncie ganho de FPS sem medição.
- Preserve os caminhos ativos de campanha, Galeria e Inspeção, com Laboratório vazio. Não altere a rota de Juca, prólogo, técnicas, receita, desgaste, recompensas ou valores de mineração sem autorização específica. Uma eventual correção da pista deve refletir as fontes habilitadas na jornada efetiva.
- Atualize a Art Bible, relatório, prancha comparativa e índices. Registre em `user-docs/tasks/testes-pendentes.md` o roteiro futuro de validação de corte visual, ferramentas recusadas, mineração parcial, queda de desempenho em encosta densa, troca de estilo, reentrada em blocos, saves antigos, cópia anterior e encomenda de Brasa. Identifique a expectativa histórica de pedra comum inquebrável sem alterar nem executar testes agora.
- Faça somente a compilação final `dotnet build --no-incremental`. Repita apenas para corrigir erros. Publique na branch, informe SHA, avisos, alterações pessoais preservadas, caminhos para visualizar e pendências. Aguarde minha aprovação final no jogo.

## 10. Fechamento autorizado separadamente

Depois que eu autorizar, integre à main e publique sem force push. Confirme a inclusão dos commits em origin/main antes de remover a branch temporária local e remota. Preserve tags e trabalho exclusivo. Termine na main, sem iniciar o Ateliê 10. Nunca confunda compilação bem-sucedida, revisão estática, aprovação artística e validação funcional.
