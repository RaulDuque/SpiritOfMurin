# SpiritOfMurin · Auditoria de conformidade das decisões

**15/12/2026 · Ateliê 10 aprovado e consolidado. Verificações funcionais pendentes.** D01/D09 recuperam o eixo salvo com validação conservadora. D04–D06 tratam ramais, desgaste e acesso. D02/D03/D07 recuperam horário, covo, caderno e espera. D08 separa intenção explícita de ação livre sem transformar seleção de conversa em mira. A revisão final inclui a busca histórica sem escavações, ramais estáveis e retomada após bloqueio. D18 segue separada. [Evidências, limites e pendências](../user-docs/relatorios/2026-12-15-atelier10-caminhos-e-viajantes.md). O diagnóstico abaixo retrata a base anterior.

12/12/2026 · [main examinada em ecf2331](https://github.com/RaulDuque/SpiritOfMurin/tree/ecf2331c66b8199d31502f42fa5dd351434b2d4e) · Diagnóstico para decisão do criador

**Juca faz o percurso inverso.** A mudança entrou em [2b82fc1](https://github.com/RaulDuque/SpiritOfMurin/commit/2b82fc1), em 08/12, antes da primeira coautoria identificada do OpenBot. O mesmo commit limitou o caminho aos últimos 20 ladrilhos e introduziu “Marcas no curral”. O problema principal é que Juca já não dispõe do percurso completo para chegar ao vau. Inverter apenas as horas ou as falas deixaria o erro geográfico.

**Minha recomendação** é recuperar o percurso completo e preservar o acabamento atual da chegada. Resolver primeiro a rota, depois Juca e a sinalização. Em paralelo, decidir a fonte de jade antes de alterar o texto do ferreiro. Manter os dois estilos gráficos enquanto o criador avalia a aparência.

## Como decidir em uma rodada

M = manter o estado atual. R = restaurar a decisão anterior. A = ajustar combinando versões. A coluna de recomendação indica minha recomendação. Os números D01–D18 identificam esta auditoria. Os números de T14a e T15 são os das decisões originais.

| Decisão | Tema | Recomendação | Motivo |
|---|---|---|---|
| D01 | Extensão da trilha e jornadas | **A** | Preservar rota longa e arte de chegada |
| D02 | Sentido e agenda de Juca | **R** | Cumprir T14a nº 8 |
| D03 | Covos e falas | **R** | Devolver função ao encontro |
| D04 | Ramais e seixos | **R** | Hoje o mínimo excede o máximo |
| D05 | Largura e desgaste | **A** | Recuperar leitura sem perder a terra aprovada |
| D06 | Galeria e poste | **R** | Usar o vau verdadeiro |
| D07 | Perigo e passagem | **R** | Cobrir as três ameaças |
| D08 | Proteção antes do gasto | **A** | Distinguir o viajante de um alvo ao lado |
| D09 | Margem e travessias | **A** | Tornar explícita a preferência pelo primeiro vau |
| D10 | Jade e pista do Brasa | **A** | Reconciliar pista e fonte |
| D11 | Distribuição mineral | **A** | Preservar raridade e diversidade |
| D12 | Desenhos dos minerais | **A** | Dar prioridade aos originais de cultivo |
| D13 | Clareira e recursos | **A** | Preservar campos e acesso inicial |
| D14 | Árvores e margem | **M** | Respeitar o pedido posterior de curadoria |
| D15 | Protagonista e despertar | **A** | Manter estilos e a pose fixa aprovada |
| D16 | Cores e evolução visual | **A** | Distinguir arte preparada de progressão ativa |
| D17 | Cais ampliado e missão | **M** | Preservar conteúdo entregue e delimitar a T14b |
| D18 | Fauna distante | **A** | Preservar desempenho e continuidade |

## Atualização de 14/12/2026 · D15 e D16

O criador escolheu o 01 B com lapela em Y, aba +3 e 48 px. A [implementação na branch do Ateliê](../user-docs/relatorios/2026-12-12-atelier07-heroi-murim.md) preserva a postura da esteira, aplica o figurino inicial apenas no despertar, mantém as marcas separadas da raridade e conserva três reinos. Validação visual pendente. Cor individual permanece estudo. O restante da fila continua separado.

## Direção adotada em 12/12/2026

O criador adotou as 18 recomendações do [Ateliê 07 em 0236348](atelier/07-heroi-murim-arte-procedural-csharp.md). O diagnóstico abaixo conserva as alternativas históricas. Esta tabela passa a reger as próximas tarefas. A adoção da direção não aprova desenhos nem executa mudanças no jogo.

**P0** cobre a [prancha do herói](../user-docs/relatorios/2026-12-12-atelier07-heroi-murim.html) e as [decisões visuais pendentes](../user-docs/relatorios/2026-12-12-atelier07-heroi-murim.md). Após a rodada do herói, tratar **P1** como pré-requisitos de mundo, persistência e validação. **P2** corrige os comportamentos dependentes. **P3** exige pranchas próprias. Cada linha é uma tarefa com o ID da auditoria. Revalidar a base e as jornadas antes de cada rodada.

| Decisão adotada | Prioridade | Depende de | Escopo e critério de entrega |
|---|---|---|---|
| D01 · A | P1 | inventário de rotas salvas | Persistir a rota integral entre primeiro vau e portão gravado. Usar os 20 ladrilhos apenas como recorte de acabamento. Preservar rotas longas. Recompor somente o trecho ausente das reduzidas, com busca finita e sem apagar terreno alterado. Conferir que uma segunda carga preserva o mesmo traçado. |
| D02 · R | P1 | D01, D09 | Após D01, Juca sai do Cais às 7h, alcança o primeiro vau por volta das 10h, trabalha até 12h e retorna antes das 17h quando a passagem está livre. Conferir a posição após meditar e continuar. |
| D03 · R | P2 | D02 | Reativar os dois gestos de verificar e erguer o covo, falas contextuais e pista de subida pela manhã. Conservar a chave de caderno e evitar duplicatas nos saves antigos. |
| D04 · R | P2 | D01, D09 | Calcular ramais pela rota completa. Hoje o recorte de 20 nunca atinge o mínimo de 24. Até três ramais válidos nos vaus, com seixos indicando a via principal mesmo quando atravessa o riacho. |
| D05 · A | P3 | D04 e aprovação de largura | Prancha própria com a textura atual e faixas de 32, 48 e 64 px a 1× e 3×. Comparar pegadas, coleta e transição na chegada de dia e às 18h40. Medidas finais dependem dessa aprovação. |
| D06 · R | P2 | D01, D09 | Placa da Trilha na Galeria leva ao primeiro vau real. A placa do Cais continua levando ao portão. Conferir poste em terreno firme e água rasa entre os seixos. |
| D07 · R | P2 | D02, D18 | Juca espera em solo seguro diante de javali, lobo ou víbora a até seis ladrilhos inclusive. Retoma após a passagem, respeita o desvio de até três ladrilhos e regressa se bloqueado. |
| D08 · A | P2 | D02 e definição de alvo | Antes de alterar o gasto, esclarecer como a ação distingue alvo explícito, direção livre e animal ao lado de Juca. Demonstrar as três situações. Recusar ação dirigida a Juca antes do custo e preservar a ação legítima contra o animal. |
| D09 · A | P1 | D01, regras de maestria | Preferir o primeiro vau acessível com continuação segura para voltar à margem oeste. Considerar um vau bloqueado mais adiante e impedir que a rota libere a recompensa de maestria por outro acesso. |
| D10 · A | P2 | D11, cadeia de fabricação | Verificar a cadeia de obtenção da jade no jogo. Propor jade pequena rara de volta ao Bosque do Orvalho e alinhar a pista de Brasa às fontes ativas. Preservar preço e receita. |
| D11 · A | P1 | levantamento dos habitats | Revisar os 24 arquivos de distribuição por habitat, distinguindo peso relativo de chance por ladrilho. Comparar disponibilidade inicial e raridade antes de ajustar densidade. |
| D12 · A | P3 | inventário dos originais e aprovação própria | Prancha específica dos 36 desenhos minerais nos dois estilos, com os originais do criador como referência de silhueta e paleta. Aguardar aprovação antes de trocar o padrão. |
| D13 · A | P2 | D11, D14 | Manter a clareira aberta e demonstrar acesso aos primeiros recursos, ferramentas e encontros. Preservar áreas visitadas e modificadas. |
| D14 · M | Vigente | curadoria P4 vigente | Respeitar a curadoria P4 da margem, vegetação e trouxa. Conservar o acervo artístico retirado do sorteio. |
| D15 · A | P0 | aprovação visual do 01 | Propor o figurino fixo do despertar e a aparência equipada na jornada, conforme os três momentos acima. |
| D16 · A | P0 | D15 e aprovação da separação de cores | Avaliar cor individual na prancha. Manter os três índices ativos e apresentar estágios posteriores como estudos. |
| D17 · M | Vigente | escopo T14b independente | Preservar Cais ampliado, interiores, moradores, rotinas, Casa de Chá e missão do curral. T14b continua com escopo próprio. |
| D18 · A | P1 | permissão para observar P3 | Preservar P3. Registrar para validação autorizada perseguição, retorno ao abrigo e coesão ao atravessar limites de blocos antes de rever as exceções. |

D01 recupera o registro da rota sem escolher outro vau nas jornadas íntegras. D09 orienta a seleção nos trechos a recompor. Em D18, a primeira etapa é observar as exceções. A autorização de execução continua separada. D14 e D17 são limites permanentes das demais tarefas.

## Base documental e atribuição

- Prioridade para respostas expressas do criador, depois fichas, GDD e pranchas. Relatórios e checklists indicam o que se entregou ou pretendia validar. Uma implementação posterior, por si só, não prova nova aprovação.
- [T14a, respostas 1–18](T14a-decisoes-pendentes.md) e [prancha de 06/12](../user-docs/relatorios/2026-12-06-t14a-prancha-trilha-do-riacho.html). O [relatório de implementação](../promp-codex/01-trilha-do-riacho/RELATORIO.md) registra a aprovação do traçado em 07/12 e, ao final, a revisão da chegada. A revisão descreve o recorte e a inversão. Não localizei aprovação expressa que substitua a agenda nº 8. O [checklist posterior](../user-docs/tasks/testes-pendentes.md) passou a pedir o percurso inverso.
- [T15, respostas do criador](T15-decisoes-pendentes.md), [prancha do Cais](../user-docs/relatorios/2026-12-05-t15-prancha-cais-da-lanterna.html), [GDD da vila](../design/gdd/vilarejo.md), [ficha atualizada](../user-docs/tasks/T15-primeiro-vilarejo.md) e [aparência aprovada](../docs/elementos/APARENCIA-APROVADA.md). A aprovação da terra e das pedras do vau não determina o comprimento da rota.
- [e49c186](https://github.com/RaulDuque/SpiritOfMurin/commit/e49c186) tinha o sentido Cais → vau pela manhã. [c5e6fbf](https://github.com/RaulDuque/SpiritOfMurin/commit/c5e6fbf) já contém a revisão de 2b82fc1. É a base anterior a 6108887. O período considerado termina na consolidação de 12/12. A busca por coautoria explícita encontrou 77 commits em todas as referências, 76 alcançáveis na main auditada. A variante d1e13cb foi preservada separadamente e incorporada funcionalmente pelo herói 01.
- Comparação de [base e main](https://github.com/RaulDuque/SpiritOfMurin/compare/c5e6fbf...ecf2331), com separação da recuperação posterior. O inventário cobre funções demonstráveis no histórico e nos arquivos locais. Autoria de edições sem registro e aprovação de conversas privadas não foram inferidas. Análise estática, sem compilação, testes ou execução.

## Trilha do Riacho e Juca

### D01 · T14a 1–5 e 13–15 · Rota cortada e persistência

**Original.** A trilha começa no primeiro vau ao sul do despertar, termina na entrada norte gravada e fica na jornada. Os 7.560 px são a distância mínima até a entrada da vila, não o comprimento mínimo da trilha.

**Atual e impacto.** A busca encontra o caminho até o portão, mas devolve só o final. A leitura de uma rota antiga também usa `TakeLast(20)`. A próxima gravação serializa a lista em memória. Assim, o prefixo pode desaparecer ao salvar novamente. Com ladrilhos de 32 px, são até 640 px de área longitudinal em linha reta. O mapa filtra os blocos explorados corretamente, mas só dispõe dessa lista.

**Arquivos.** [Geração](../src/Plains/PlainsGenerator.Trail.cs#L91), [leitura](../src/Plains/PlainsGame.cs#L386), [gravação](../src/Plains/PlainsGame.Journey.cs), [estado](../src/Plains/WorldState.cs).

**M** manter apenas o acesso local. **R** reativar o traçado integral anterior. **A, recomendada** guardar a rota integral e reservar o acabamento estreito para a aproximação. Preservar rotas longas antigas. Para as já reduzidas, respeitar trechos existentes, escavações, acessos e travessias antes de recompor o trecho faltante.

### D02 · T14a 6 e 8 · Sentido da jornada diária

**Original.** Sair do Cais às 7h, subir o rio, alcançar o primeiro vau perto das 10h, verificar covos até 12h e regressar ao Cais antes das 17h em dia livre.

**Atual e impacto.** A rota está ordenada em direção à vila. Das 7h às 10h o índice cresce de zero até o fim. Juca percorre ruas, inverte a patrulha ao meio-dia e sai pelo acesso norte. Às 17h fica invisível, sem garantia de chegada. A nota está coerente com essa implementação. O jogador perde o encontro de trabalho rio acima.

**Arquivos.** [Agenda e textos](../assets/data/plains/plains_trilha.json), [índices, ruas e retorno](../src/Plains/PlainsGame.Trail.cs#L95), [decisão 8](T14a-decisoes-pendentes.md#L189), [prancha](../user-docs/relatorios/2026-12-06-t14a-prancha-trilha-do-riacho.html#L166).

**M** oficializar a visita matinal ao Cais. **R, recomendada** após D01, sair do último índice, permanecer no vau e regressar com margem antes das 17h. **A** preservar uma caminhada curta na vila depois da volta, sem deslocar o horário dos covos.

### D03 · T14a 6–7 · Trabalho, diálogo e pista

**Original.** Abaixar-se para levantar o covo, dar passagem ao conversar, contextualizar a fala por hora, clima, carga e perigo. Registrar uma única pista sobre a subida pela manhã.

**Atual e impacto.** A arte recebe `working: false` em todas as atualizações. A conversa escolhe apenas primeira ou próxima fala. A primeira frase, a pista única, o assobio a oito ladrilhos e as pegadas com Rastreamento sobrevivem. O texto seguinte anuncia a volta pelo Cais e o jogador não vê o ofício. Uma correção textual isolada não reativaria a pose.

**Arquivos.** [Conversa e presença](../src/Plains/PlainsGame.Trail.cs#L84), [estado do viajante](../src/Plains/JucaViajante.cs#L66), [arte](../src/Elements/Vilarejo/JucaArt.cs), [falas](../assets/data/plains/plains_trilha.json), [tabela aprovada](T14a-decisoes-pendentes.md#L164).

**M** assumir o papel de visitante. **R, recomendada** restaurar pose no vau, falas da tabela e nota original, mantendo a chave da pista. **A** manter a fala da vila só no retorno e distinguir a conversa no trabalho.

### D04 · T14a 1–5 · Ramais impossíveis

**Original.** Até três ramais. A prancha especifica 6–10 ladrilhos nos vaus e três seixos indicando o caminho principal.

**Atual e impacto.** O limite da rota é 20. A criação de ramais termina imediatamente se houver menos de 24. Mesmo sem esse bloqueio, o laço tenta só três passos à esquerda e ignora junções no próprio vau. A sinalização de bifurcação fica inalcançável no fluxo normal. O desenho do seixo ainda existe.

**Arquivos.** [Limites e ramais](../src/Plains/PlainsGenerator.Trail.cs#L15), [chamada](../src/Plains/PlainsGame.cs#L396), [desenho](../src/Plains/ChunkGround.cs#L119), [prancha](../user-docs/relatorios/2026-12-06-t14a-prancha-trilha-do-riacho.html#L162).

**M** retirar ramais do escopo. **R, recomendada** recuperar D01 e ramais vinculados aos vaus conforme prancha, sem forçar três quando não couberem. **A** marcar apenas bifurcações que levem a desvios caminháveis.

### D05 · T14a 10–12 · Três graus de desgaste

**Original.** Picada de 1 ladrilho, trilha de 1,5 e caminho de 2 nos três blocos finais. O alargamento anuncia a vila.

**Atual e impacto.** A largura passada ao desenho é `max(8, tileSize/2)`, hoje 16 px, com metade para o ramal. Não há progressão 32/48/64 px nesse cálculo. A terra batida, as tábuas na lama e as pedras de vau continuam presentes. A pista de distância pela largura se perde.

**Arquivos.** [Largura](../src/Plains/ChunkGround.cs#L119), [traço](../src/Elements/Vilarejo/TrilhaArt.cs#L39), [prancha](../user-docs/relatorios/2026-12-06-t14a-prancha-trilha-do-riacho.html#L432), [aprovação visual](../docs/elementos/APARENCIA-APROVADA.md).

**M** assumir a trilha estreita. **R** voltar às três larguras originais. **A, recomendada** comparar as três faixas em prancha 1× e 3× com a textura aprovada, antes de escolher as medidas.

### D06 · T14a 11 e 16 · Poste e destino da Galeria

**Original.** Poste na aproximação do vau e placa da Galeria levando ao primeiro vau. Laboratório vazio.

**Atual e impacto.** Poste e teleporte usam o primeiro elemento da lista recortada. Isso aponta ao início do trecho final, que pode não ser um vau. A placa continua chamando o destino de início da trilha. O laboratório mantém a separação de cenário.

**Arquivos.** [Construção e teleporte](../src/Plains/PlainsGame.Trail.cs#L45), [rota](../src/Plains/PlainsGenerator.Trail.cs#L125), [laboratório](../src/Plains/PlainsGame.TestMap.cs).

**M** renomear o destino como acesso ao Cais. **R, recomendada** voltar ao primeiro vau após D01 e conferir o terreno do poste. **A** separar o ponto geográfico do recorte de desenho.

### D07 · T14a 9 e 14 · Perigo e passagem

**Original.** Juca espera de lado diante de javali, lobo ou víbora a até seis ladrilhos. Retoma quando a passagem fica livre e desvia de escavações.

**Atual e impacto.** A espera consulta somente javalis ameaçadores, com distância estritamente menor que o raio. Mantém o índice, sem afastamento lateral explícito. O desvio por buraco continua com raio Manhattan de três ladrilhos e retorno se não houver caminho. Esse raio não limita o número total de passos.

**Arquivos.** [Ameaças](../src/Plains/PlainsGame.Trail.cs#L126), [desvio](../src/Plains/PlainsGenerator.Trail.cs#L65), [decisão 9](T14a-decisoes-pendentes.md#L201).

**M** manter o javali como única ameaça. **R, recomendada** restaurar a lista, o limite inclusivo e a espera lateral em solo seguro. **A** considerar o estado de ameaça de cada espécie, após decidir o comportamento de animais calmos.

### D08 · T14a 9 · Imunidade e custo de uma tentativa

**Original.** Recusar ação dirigida a Juca antes do gasto e permitir atingir um javali ao lado.

**Atual e impacto.** Juca implementa interação e não aparece como alvo comum de dano. O bloqueio territorial do Cais existe. Não localizei proteção específica antes do custo para uma ação apontada ao viajante fora da cerca. Imunidade não demonstra recusa sem gasto. **Lacuna de evidência**, sem afirmar que houve perda de recursos em jogo.

**Arquivos.** [Viajante](../src/Plains/JucaViajante.cs), [combate](../src/Plains/PlainsGame.Combat.cs), [jogador](../src/Player/Player.cs), [interação](../src/Plains/PlainsGame.Interaction.cs).

**M** aceitar apenas imunidade. **R** restaurar a recusa expressa. **A, recomendada** preservar a exceção do javali e exigir comprovação da distinção entre alvo e direção antes de autorizar correção.

### D09 · T14a 2 e 13 · Retorno à margem oeste

**Original.** Voltar pelo primeiro vau acessível após um bloqueio, sem abrir atalhos para recompensas de maestria.

**Atual e impacto.** A busca penaliza a margem leste e a distância do rio, exclui travessias e obstáculos e pode aceitar a plataforma rasa. Custo mínimo não garante o primeiro vau acessível. O corte em D01 ainda pode ocultar a travessia escolhida. Risco de orientação, sem evidência de exploração indevida.

**Arquivos.** [Custo e elegibilidade](../src/Plains/PlainsGenerator.Trail.cs#L130), [travessias](../src/Plains/PlainsGenerator.Crossings.cs), [GDD](../design/gdd/maestria-travessias.md).

**M** aceitar preferência estatística. **R** impor a primeira travessia possível. **A, recomendada** priorizar o primeiro vau com continuação segura e manter a busca alternativa se ele estiver bloqueado.

## Mundo, mineração e direção artística

### D10 · T18c e T15 nº 16 · Brasa recomenda uma fonte de jade desativada

**Original.** Veios pequenos no bosque, além de fontes subterrâneas. Brasa deve indicar fontes jogáveis. A receita do Machado de Jade exige duas unidades.

**Atual e impacto.** Os habitats da jade pequena e média estão vazios. Antes, a pequena tinha pesos 0,35 em orvalho, 0,25 na margem e 0,20 em arbustos. Brasa ainda manda procurar veios verdes no bosque e margens. O sorteio normal da superfície não os seleciona ali. A [tabela de escavação](../assets/data/plains/plains_escavacao.json#L161) ainda inclui jade pequena e média na margem, com pesos 0,25 e 0,10. [DigRules](../src/Plains/DigRules.cs) usa essa tabela própria. Procurar veios expostos com a picareta e descobrir um veio enterrado com a pá são ações distintas. A jade grande conserva habitats subterrâneos. Não concluo que a fabricação seja impossível.

**Arquivos.** [Fonte original](../design/gdd/materiais-raros.md#L36), [ordens e pistas](../assets/data/plains/plains_vilarejo.json#L135), [pequena](../assets/data/elements/minerios/jade/minerio_jade_pequena.json), [média](../assets/data/elements/minerios/jade/minerio_jade_media.json), [escavação](../assets/data/plains/plains_escavacao.json), [sorteio](../src/Elements/ElementDef.cs#L139).

**M** aceitar a distribuição e substituir a pista por uma fonte disponível. **R** restaurar os pesos anteriores. **A, recomendada** recuperar jade pequena rara no bosque e fazer a dica mencionar somente locais efetivos. Não alterar receita ou preço para compensar uma indicação errada.

### D11 · T05, T10, T18c · Concentração de minérios

**Original.** Pequenos e médios em múltiplos habitats. Grandes reservados a áreas específicas. Desenhos próprios por material e tamanho.

**Atual e impacto.** A curadoria alterou 24 arquivos de jazidas. Dos 24, 21 conservam somente encosta e três ficam sem habitat de superfície, as duas jades e o estanho pequeno. Quartzo pequeno perdeu grama, margem, arbustos e lama. Seu peso na encosta passou de 0,15 a 0,006508. Obsidiana média passou de 0,20 a 0,008677. São pesos relativos entre opções elegíveis, não porcentagens por ladrilho. A concentração favorece a encosta dos lobos e pode elevar o custo de exploração.

**Arquivos.** [Catálogo original](../assets/data/elements/LEIA-ME.md#L26), [24 alterações](https://github.com/RaulDuque/SpiritOfMurin/commit/90ffcb5), [minérios](../assets/data/elements/minerios/), [seleção no mundo](../src/Plains/PlainsWorld.cs#L402), [recursos](../design/gdd/world-resources.md).

**M** manter a encosta como núcleo mineral. **R** recuperar a tabela anterior. **A, recomendada** devolver diversidade seletiva por habitat, distinguindo materiais iniciais de cultivo raro, sem desfazer a redução de excesso visual. Tratar D10 primeiro.

### D12 · T15 nº 16 · Identidade dos minerais de cultivo

**Original.** Preservar os desenhos do criador. Doze materiais, três tamanhos, paletas e malhas próprias.

**Atual e impacto.** O código de desenho original continua disponível. Sem preferência salva, o estilo PNG usa pedra com cristal e uma tabela de cores. Carvão e obsidiana compartilham preto, prata e quartzo compartilham branco. O estilo Código usa os trechos e as cores próprios. Há diferença entre preservar a fonte e exibi-la por padrão. A distinção real a 1× precisa de avaliação visual.

**Arquivos.** [Decisão](T15-decisoes-pendentes.md#L45), [seleção e paletas](../src/Elements/Minerios/JazidaArt.cs#L18), [procedural](../src/Elements/Rocks/RochasCodigo.cs), [preferências](../src/Save/Prefs.cs), [estilos](../src/Player/Visual/EstiloPersonagens.cs).

**M** manter PNG inicial e Shift+F4. **R** voltar ao original para toda jazida. **A, recomendada** preservar a silhueta e paleta de cada mineral nos dois estilos, submetendo uma prancha com os 36 desenhos comparados antes de alterar o padrão.

### D13 · T05, T07 e T08 · Espaço inicial e disponibilidade

**Original.** A base anterior tinha clareira de 3,5 ladrilhos e distância de âncoras de 12 a 16. O jogador encontra sílex e galhos para produzir as primeiras ferramentas. A lista posterior pede uma Planície verde e aberta.

**Atual e impacto.** A clareira técnica permanece, mas há pradaria inicial de raio 12 e âncoras de 21 a 27. Na grama, sílex passa de 0,005 a 0,0025, galho de 0,012 a 0,006, rocha de 0,024 a 0,012 e arbusto de 0,055 a 0,0275. Os recursos fixos da margem continuam. Os primeiros encontros podem ficar mais afastados. Uma mesma semente não implica o mesmo cenário nas duas versões.

**Arquivos.** [Ficha T05](../user-docs/tasks/T05-recursos-arvores-pedras-bambus.md), [mundo](../assets/data/plains/plains_worldgen.json), [garantias](../src/Plains/PlainsGenerator.cs#L352), [pedidos posteriores](../user-docs/tasks/lista-de-pedidos-do-usuario.md).

**M** manter o campo aberto. **R** restaurar as distâncias antigas. **A, recomendada** manter o campo e preservar o acesso garantido a ferramentas e encontros, sem aplicar retroativamente uma nova redistribuição a áreas visitadas.

### D14 · T09, T18 e P4 · Árvores, margem e trouxa

**Original.** A versão anterior sorteava pinheiros na margem e incluía Primeira Neve e Lua Rosa. A referência posterior pede árvores verdes e areia sem árvores. P4 consta como aprovado pelo criador.

**Atual e impacto.** Peso de pinheiro na margem zerado, com reserva de 0,06 no sorteio. Bambu de margem cai de 0,11 para 0,03. As duas variantes têm habitats vazios. A dupla pinheiro/trouxa busca grama segura preservando os IDs antigos. Sem lugar para a dupla, o código prevê a trouxa sozinha. O identificador de um sprite não basta para concluir que a aparência rejeitada voltou.

**Arquivos.** [Pedido e aprovação](../user-docs/tasks/lista-de-pedidos-do-usuario.md), [gerador](../src/Plains/PlainsGenerator.cs#L391), [habitats](../assets/data/elements/arvores/), [variantes](../src/Elements/Flora/ArvoreDoBosqueDezArt.cs), [mundo](../assets/data/plains/plains_worldgen.json).

**M, recomendada** respeitar P4 e preservar as artes retiradas do sorteio. **R** voltar à distribuição antiga, contrariando o pedido posterior. **A** revisar somente as variantes que o criador identificar como incompatíveis na prancha.

### D15 · T18 · Protagonista e poses do despertar

**Original.** O GDD exige preservar o visual aprovado no sistema em camadas. A ficha especifica desenho fixo, sem roupa trocada ou chapéu, nas poses deitado e ajoelhado.

**Atual e impacto.** O estilo Atual continua disponível e é inicial sem preferência gravada. F4 alterna para Código, com herói 01, fita, vistas em três quartos e equipamento. Nesse estilo as poses consultam a aparência corrente, inclusive colete e, deitado, chapéu. A diferença só se manifesta se houver peças aplicáveis. O laboratório possui dez modelos locais e não define o herói da campanha.

**Arquivos.** [Ficha](../user-docs/tasks/T18-equipamento-visual.md#L42), [GDD](../design/gdd/equipment.md#L12), [prancha T18](../user-docs/relatorios/2026-11-28-t18-prancha-equipamento.html), [poses](../src/Player/Player.Codigo.cs#L185), [seletor](../src/Plains/PlainsGame.TestMap.cs), [prancha recuperada](../user-docs/relatorios/recuperacao-arte/prancha-10-modelos-protagonista.png).

**M** aprovar a exceção no estilo Código. **R** usar o desenho fixo anterior nas duas poses. **A, recomendada** preservar a identidade do modelo 01 em Código, com figurino inicial fixo no despertar e equipamento normal após levantar. Não mudar o padrão sem aprovação visual.

**Diretriz posterior incorporada à análise.** O [Ateliê 07](atelier/07-heroi-murim-arte-procedural-csharp.md) chegou em 4fe40d3 durante a auditoria, sem alteração de código. Confirma o Espadachim Negro 01 na campanha, o estilo anterior e a escolha persistente. Pede continuidade de identidade ao ajoelhar, leitura dos pés e da mão nas diagonais, coque e casaco negro com bronze. D15 distingue o despertar fixo da meditação equipada. A prancha futura deve comparar ambos. As proporções sugeridas ainda dependem de aprovação. D16 não autoriza por si só novos itens ou reinos.

### D16 · C2 e T13 · Cor de roupa e estágios visuais

**Original.** T18 exige aparência ligada à peça. T13 fixa nível 10 no primeiro reino. A lista posterior registra a cor própria da roupa e E3/E4 como acabamento pendente, sem aprovação de novos reinos.

**Atual e impacto.** A integração passa raridade e material. O desenho aceita OutfitColor e HatColor, mas não encontrei atribuições desses valores no fluxo de equipamento. A apresentação usa no máximo índice 2 e há três reinos nos dados. A prancha de cinco estágios não comprova cinco reinos jogáveis. Trata-se de cobertura parcial do acabamento posterior.

**Arquivos.** [Lista](../user-docs/tasks/lista-de-pedidos-do-usuario.md), [equipamento](../src/Plains/PlainsGame.Equipment.cs), [aparência](../src/Player/Visual/DollLook.cs), [limite visual](../src/Plains/PlainsGame.Realm.cs#L62), [reinos](../assets/data/reinos/reinos.json), [prancha](../user-docs/relatorios/recuperacao-arte/prancha1b-heroi-reinos-E0-E4.png).

**M** manter a indicação de raridade atual. **R** restringir a aparência às camadas T18 originais. **A, recomendada** tratar cor individual como decisão visual futura e manter E3/E4 como estudo, sem mudar progressão.

## Cais e fauna

### D17 · T15 e limite da T14a · Cais ampliado, moradores e missão

**Original.** O primeiro GDD descreve quatro casas, Lumi, Tomé e Brasa como núcleo. T14a reserva missões e memória de encontros para T14b. A ficha T15 e os relatórios posteriores incorporam a vila ampliada.

**Atual e impacto.** Há interiores, Casa de Chá, Mei, Nilo, Hana, curral e a missão local **Marcas no curral**. Nilo pede investigação → marcas no portão → Mei → Brasa → Tomé → Nilo. A rede arrastada explica as marcas. O código registra seis etapas, notas e conclusão, sem prêmio material explícito nesse fluxo. É conteúdo do Cais anterior ao OpenBot, não uma missão nova do Juca. A T14a não implementa por isso a T14b.

**Arquivos.** [GDD](../design/gdd/vilarejo.md), [escopo T14a](T14a-decisoes-pendentes.md#L50), [entrega](../user-docs/relatorios/2026-12-08-cais-jogavel.md), [missão](../src/Plains/PlainsGame.Village.CurralQuest.cs), [rotinas](../src/Plains/PlainsGame.Village.Routine.cs), [planta](../src/Plains/PlainsGame.Village.LargerCais.cs).

**M, recomendada** reconhecer a ampliação T15 e a missão local, mantendo T14b separada. **R** limitar o Cais ao primeiro GDD, perdendo interações. **A** revisar futuramente o GDD para separar o núcleo original, a expansão entregue e as propostas narrativas.

### D18 · T08 e P3 · Simulação distante

**Original.** A fauna carregada continuava processando movimento e comportamento. O GDD associa descanso a hora, espécie e perigo.

**Atual e impacto.** A otimização verifica a vista ampliada em 512 px a cada seis passos e em mudanças de bloco. Pode suspender a física de indivíduos e grupos pela posição do centro. Isso é diferente do sono noturno. Uma perseguição ou deslocamento distante pode pausar. Não há demonstração de criatura presa ou mudança de atributos nesta revisão.

**Arquivos.** [Sono](../design/gdd/fauna-sono.md), [matilha](../design/gdd/fauna-lobo.md), [prancha](../user-docs/relatorios/2026-11-30-t08f-prancha-lobos.html), [suspensão](../src/Creatures/FaunaSleep.cs), [chamada](../src/Plains/PlainsGame.cs#L526).

**M** aceitar a pausa distante. **R** voltar à física contínua com maior custo. **A, recomendada** manter P3 e exigir validação de retomada de perseguição, regresso ao abrigo e coesão ao cruzar blocos antes de mudar as exceções.

## Controles de conformidade e inventário funcional

### Sistemas que não precisam de reversão com a evidência disponível

| Área | Referência e situação na main |
|---|---|
| Movimento e câmera | [ccd7ae5](https://github.com/RaulDuque/SpiritOfMurin/commit/ccd7ae5) já definiu 0,8 por eixo. [Tuning](../assets/data/PlayerTuning.tres) e [Player](../src/Player/Player.cs) mantêm velocidade base de 105 px/s. Em diagonal plena são 84 por eixo, cerca de 118,8 px/s resultantes antes de outros fatores. Os 13,1% extras são deliberados. Normalizar para 0,707 alteraria a decisão. As vistas C2 usam 22,5° e 67,5° com tolerância de 5°, afetando pose e mão. Não identifiquei nova lei de velocidade ou câmera no pacote. |
| Técnicas, cultivo e progressão | [T13](../design/gdd/reinos-cultivo.md), [maestria](../design/gdd/maestria-travessias.md), [regras](../src/Plains/MasteryRules.cs) e [travessias](../assets/data/plains/plains_travessias.json). Permanecem o teto 10 do primeiro reino, Passo Longo e Passo Lateral. Sem diferenças de dados em combat_techniques.json, reinos, travessias ou plains_progression.json. O desenho de Sentido da Pedra no Sulco mudou. Não se demonstrou mudança do requisito de domínio. |
| Combate e criaturas | [T07](../user-docs/tasks/T07-combate-rastreamento-fauna.md), [fauna](../design/gdd/combat-tracking-fauna.md) e [lobos](../src/Creatures/WolfPackBrain.cs). Permanecem ataques, guarda, rastreamento, javalis, cervos, falcões, matilhas e variantes raras. Otimizações em procura de alvos, veados, raposas, falcões e lobos. Sem novos chefes, espécies ou tabelas de dano identificados. D18 cobre o risco de ritmo. |
| Ferramentas e fabricação | [T05b](../user-docs/tasks/T05b-reforco-ki-ferramentas.md), [desgaste](../design/gdd/durabilidade.md), [materiais](../design/gdd/materiais-raros.md). Em plains_items.json os três itens lapidados recebem tool.art. Não mudaram suas receitas ou potência. As duas pedras fixas da margem e dos Campos das Tocas agora aceitam picareta, deixam cascalho, 2–3 pedras brutas e 1–2 sílex conforme [pedra.json](../assets/data/elements/rochas/pedra.json). Mantê-las quebráveis atende ao pedido posterior. D10–D11 tratam da oferta, que pode mudar o equilíbrio mesmo com receitas iguais. |
| Cais e serviços | [T15](T15-decisoes-pendentes.md), [dados](../assets/data/plains/plains_vilarejo.json), [localização](../src/Plains/PlainsGenerator.Village.cs). Distância mínima configurada de 7.560 px, lanterna 18h30–6h, Lumi 6h–19h, Brasa 6h–21h, bolsa a 30 e reposição em três amanheceres. Consertos 3/6 moedas. Machado de Jade, Lâmina de Obsidiana e Colete Casca-de-Ferro continuam com taxas 24/18/30 e prazo de um amanhecer. O preço não resolve a pista D10. |
| Luz, clima e sombra | [Ambientação original](../user-docs/relatorios/2026-11-27-ambientacao.md), [clima e água](../design/gdd/clima-e-agua.md), [sombras](../src/Plains/PlainsShadows.cs), [ambiente](../src/Plains/PlainsGame.cs). Hora, chuva e fogueiras alimentam a luz. Há sombra projetada e contato estático em componentes de Código. PNGs preparados sem sombra de chão. Não há prova estática de sombra duplicada, fidelidade de contorno, cor ao anoitecer ou ausência de cintilação. Preservar o modelo até avaliação visual. |
| Prólogo, grutas e jornada | [Prólogo](../design/gdd/campaign-prologue.md), [cavernas](../design/gdd/cavernas.md), [masmorras](../design/gdd/masmorras.md), [persistência](../src/Save/SaveGame.cs). Permanecem Vale, Gruta do Eco, Eco e Sulco, migração de Ki e formatos 1–3, gravação principal e anterior. D01 é uma perda potencial específica de extensão da rota, mesmo quando o arquivo é válido. |

### O que entrou no período de coautoria identificada

| Entrega | Adições e modificações observadas |
|---|---|
| Estabilização inicial | Desenho condicionado à visibilidade na Planície e água do Vale, limites de luz de fogueira, painéis e marcador atualizados por mudança, redução de alocações de matilha, marcas nas barras de trabalho e carga de Ki. Vida ao carregar passa a usar a diferença para o valor salvo, evitando aplicar duas vezes o ajuste. |
| Ferramentas de desenvolvimento | [Contador F3](../src/Dev/FrameStatsOverlay.cs) de FPS e tempo por quadro, desligado inicialmente. F8 da prévia limitado ao editor F7. Perfis do Painel com e sem janela, limites e indicação de itens pulados. Revisões de verificações de ambiente, fauna, recursos, equipamento T18, jornada, rota e clique da faca. Mudança em verificação não demonstra aprovação de design. |
| Natureza 2A e curadoria A1 | 115 PNGs de natureza, recorte, pivô, máscara alfa, clarão, árvores, arbustos, rochas e jazidas. Aviso de interação reposicionado a 2 px da base. Rocha cinza, cristal sobre pedra, vegetação verde, redução de agrupamentos, pradarias por ruído, ajuste de tamanhos, habitats e âncoras. D10–D14. |
| Cais 2B | 44 PNGs da vila, bordas limpas, leitura de textura e redução para escala 1:1 em 640×360, tratamento de alfa, adaptações de prédios, objetos, portão, barco, barracas e prévia. O Cais ampliado já existia. |
| Pessoas 2C | Estados de repouso, conversa, trabalho, patrulha e chá. Respiração, direção de passo, antecipação da marreta, faíscas e indicadores. Nilo patrulha 17h–20h com rotas por ruas e retorno ao início. Hana tem estado de servir chá 16h–20h. Descanso configurado 20h–6h. Estado visual não prova novo serviço comercial. [Rotinas](../src/Plains/PlainsGame.Village.Routine.cs) e [caminhos](../src/Plains/VillageNpcPathfinding.cs). |
| P1–P4 | [Chão pré-renderizado](../src/Plains/ChunkGround.Bake.cs), leitura de volta para textura e proteção contra chão preto. Capim redesenhado por mudança, elementos distantes suspensos, grupos em cache e desenho a 20 Hz em rotinas específicas. [Carregamento por fila](../src/Plains/PlainsWorld.cs), anel imediato, prioridade visível, descarte progressivo, continuidade nas bordas, reconstrução do chão, fauna distante e lista de interações reutilizada. Faixa de areia protegida. Não foram medidos tempos nesta auditoria. |
| C2, herói e NPCs | [Menu de pausa](../src/Game/GamePanels.cs), F4 para personagens e Shift+F4 para natureza, preferências persistentes, corpo em camadas, roupas, chapéus, arma, ferramentas lapidadas, brilho de raridade, NPCs e alternativas gráficas quando falta uma camada. Cache de corpo e silhueta, espelhamento e registro de camadas. Vistas diagonais e herói 01 foram produzidos em branches e consolidados na recuperação. |
| C2, poderes | [Efeitos](../src/Player/Visual/Poderes/) de aura e marcas, orbe e crescente, gesto, salto leve, recuperação, condução do jade, Sentido da Pedra e limite de fagulhas. Arte com estágios preparados além dos reinos ligados. Sem evidência de técnica nova desbloqueável nesse conjunto. |
| C2, cenário | Retorno opcional do desenho procedural de árvores, arbustos, rochas e jazidas. Volume de pinheiro, arbusto e pedra, sombras de contato, orçamento de geração de imagens, amostragem compartilhada de movimento para folhas, atualização de pedra após interação e rochas fixas mineráveis. |
| Planejamento e processo | [Pacote criativo](../docs/design/murim/README.md), roteiros, biomas, cidades, mestres, criaturas, drops, forja, combos e IDs provisórios. [Base de arquitetura](../docs/architecture/sprint2-expansao-murim.md), [plano](../user-docs/tasks/sprint-2-plano.md), mudança de fase documental, regras de execução e listas de pedidos. Não contei cidades, clãs, biomas, combos ou missões só propostas como conteúdo jogável. |

### Atribuições que evitam uma reversão indevida

- **Antes do OpenBot** vieram a velocidade diagonal, o núcleo de T15, a ampliação e interiores, a Casa de Chá, a barraca de Mei, a trilha inicial e a revisão de 08/12. “Marcas no curral” é a missão local identificada nesse recorte. A pista de Tomé e o registro único de Juca são pistas. Não encontrei uma segunda missão jogável nova no intervalo de coautoria. A atualização posterior dos relatórios não data a implementação.
- **Na recuperação** entraram na main o herói 01 com diagonais, os dez modelos recuperados do laboratório com estilo temporário e retorno ao 01, preservação do estudo T2 fora do jogo, validação de nós em sombras e combate, descarte de imagens, ajustes de cache e interação, proteção de leitura de jornadas e registro de regras. Ver [relatório](../user-docs/relatorios/2026-12-12-recuperacao-pos-openbot.md). Não atribuir automaticamente ao OpenBot as correções de fechamento.
- **Substituições e desativações** incluem o trecho longo e a pose do covo antes do período, variantes sem habitat, pesos antigos, decoração fixa convertida em pedra útil, troca de algumas rotinas de copa, tronco e desenho de árvores, atualização contínua substituída por cache e cortes por distância. A comparação não mostrou exclusão integral de arquivos de jogo em src, assets ou scenes no intervalo da base à main. Isso não prova paridade visual ou comportamental.

## Rastreabilidade por commit

A lista abaixo cobre todas as coautorias explícitas encontradas, inclusive merges. Os títulos são os do histórico. Uma indicação de revisão no título não equivale a aprovação do criador. A variante local d1e13cb fica identificada sem link remoto.

- [6108887](https://github.com/RaulDuque/SpiritOfMurin/commit/61088873aa1f10de48296a16a1aab5c9b42c7b0b) · perf(plains): skip offscreen redraw work
- [a54c339](https://github.com/RaulDuque/SpiritOfMurin/commit/a54c33985c64e11e4a12bccffd5eb9027915e3e3) · docs(project): refresh audit and studio roadmap
- [aae7dad](https://github.com/RaulDuque/SpiritOfMurin/commit/aae7dad09edd8f0e5a2c5545a97cf58f23e5b73a) · docs(report): clarify build warnings
- [5c90266](https://github.com/RaulDuque/SpiritOfMurin/commit/5c902665f90e0d60aba263456a8f81ed244d666e) · fix(plains): preserve fire light and culling bounds
- [5c64aba](https://github.com/RaulDuque/SpiritOfMurin/commit/5c64aba27931c073c35c3a1a3f0f35de587968d4) · perf(vale): redraw water only on visible phase changes
- [3afde05](https://github.com/RaulDuque/SpiritOfMurin/commit/3afde05bdb2b84b3ab74131bd149574bba71b51b) · docs(cais): mark implemented quest and tea house
- [e35b506](https://github.com/RaulDuque/SpiritOfMurin/commit/e35b5066b08ac3d5053a16fe7bbd602d7eb8b831) · perf(ui): redraw panels only when state changes
- [62c367e](https://github.com/RaulDuque/SpiritOfMurin/commit/62c367e223ba325ce9343fb593215ff21d5f2723) · docs(sprint1): checklist manual da T14a e cronologia do Cais
- [b4f2130](https://github.com/RaulDuque/SpiritOfMurin/commit/b4f213000a43d97cbe7226da9a7f90d897c08723) · perf(creatures): remove LINQ allocations from the wolf pack brain
- [ef52430](https://github.com/RaulDuque/SpiritOfMurin/commit/ef524304e54203b0733b8710dfb52580ce47c269) · feat(ui): marcas de leitura na barra de trabalho e na carga de Ki
- [ac4464e](https://github.com/RaulDuque/SpiritOfMurin/commit/ac4464e836c5cf4a3dd54d9e7f8aef2e283ee512) · Stabilize critical UI and gameplay checks
- [dce350c](https://github.com/RaulDuque/SpiritOfMurin/commit/dce350c2c2d57fcc251e8f2a15be78dcd8bc2a06) · test(plains): estabiliza AmbientCheck dia nas sementes 20261126 e 777
- [c7a09ba](https://github.com/RaulDuque/SpiritOfMurin/commit/c7a09ba2391f775104152c02ecc550860536d75f) · test(painel): perfis sem janela x com janela, puladas e limite explícitos
- [37f8c1c](https://github.com/RaulDuque/SpiritOfMurin/commit/37f8c1cfe992898196367c7bcb27ecdd5f559866) · test(recursos): alinha RecursosCheck as regras atuais de pedra e quartzo
- [7dd7284](https://github.com/RaulDuque/SpiritOfMurin/commit/7dd72844b1170f860408647b8eaac4788a38bff8) · docs: Pacote Criativo 01 (Murim) e relatorio da rodada de estabilizacao
- [9cb39eb](https://github.com/RaulDuque/SpiritOfMurin/commit/9cb39ebf55d978256bbf44f576c7421534f83b4f) · docs(regras): proibe agentes de executar o jogo ou testes
- [3ee2bc8](https://github.com/RaulDuque/SpiritOfMurin/commit/3ee2bc8e32962661206b940dd810efea353d8507) · test(plains): estabiliza Equipamento T18, Planície, Jornada e o clique da faca
- [f0c4083](https://github.com/RaulDuque/SpiritOfMurin/commit/f0c4083eefb4769aa77ed597ce8dc6765d5a282e) · feat(dev): contador de FPS e frame time (F3), desligado por padrão
- [3568f72](https://github.com/RaulDuque/SpiritOfMurin/commit/3568f727986ec737fb423bd5aac0f3d8f986dbac) · Merge estabilizacao/equipamento-planicie-jornada: Equipamento T18, Planicie e Jornada (3ee2bc8, aprovado pelo dev - senior)
- [2a641a7](https://github.com/RaulDuque/SpiritOfMurin/commit/2a641a79c5d99a67086676def2aad658ed6ebfc7) · Merge perf/fps-overlay: contador de FPS F3 (f0c4083, aprovado pelo dev - senior)
- [e176b36](https://github.com/RaulDuque/SpiritOfMurin/commit/e176b361369e87b14123214e1a0d21c8a7ea4e75) · fix(plains): Vida nao dobra ao carregar o save
- [ec5adbf](https://github.com/RaulDuque/SpiritOfMurin/commit/ec5adbf176bac464dc1390bb14e8df9601c1373c) · docs(tasks): plano do Sprint 2 (pilares, mapa de sprints e travas)
- [d919936](https://github.com/RaulDuque/SpiritOfMurin/commit/d9199363d261060d65123f44cdcc9c3a2b2381f7) · fix(cais): F8 so funciona dentro do editor da vila
- [885409e](https://github.com/RaulDuque/SpiritOfMurin/commit/885409e20076c3abffb2784117e84441da0bf413) · docs(arquitetura): Pacote 2D - base da expansao Murim e registro de ids
- [9b7219b](https://github.com/RaulDuque/SpiritOfMurin/commit/9b7219b8f0e9e092a0c2ac7b3ca172c4ef4d6616) · feat(natureza): sprites PNG sem sombra e carregador NaturezaRaster (2A)
- [4019162](https://github.com/RaulDuque/SpiritOfMurin/commit/401916287ca4e6f7c6b264b012bc300583b7d536) · feat(natureza): arvores e arbustos da Planicie em sprite, sem sombra pintada (2A)
- [ad77f4c](https://github.com/RaulDuque/SpiritOfMurin/commit/ad77f4c05079cc7b99408be2bfa7248a7bd9ff9e) · feat(natureza): rochas e jazidas (cristais) em sprite, sem sombra pintada (2A)
- [58eda42](https://github.com/RaulDuque/SpiritOfMurin/commit/58eda4297b16594b3560aa2dc050f77d8fa431e7) · fix(hud): prompt de interacao a 2 px da borda inferior (2A)
- [18f89f1](https://github.com/RaulDuque/SpiritOfMurin/commit/18f89f1bdba9261876b67cebe9ccd4ad5bb3ea18) · Merge sprint2/2a-natureza: Pacote 2A, natureza em sprite e aviso a 2 px (aprovado pelo dev - senior)
- [b2b3800](https://github.com/RaulDuque/SpiritOfMurin/commit/b2b380019c2618ecfcba4a69cf6913baea9a1a56) · feat(vilarejo): PNG do Cais com a borda limpa em assets/art/vilarejo (2B)
- [2928168](https://github.com/RaulDuque/SpiritOfMurin/commit/2928168e81fb022c2f97914601fdae336a115036) · feat(vilarejo): loader com reducao 1:1 a 640x360 e sem sombra pintada no chao (2B)
- [7f47c57](https://github.com/RaulDuque/SpiritOfMurin/commit/7f47c5735bcf1985720ceb1f610957a5d7109dce) · fix(vilarejo): ajustes da revisao estatica do 2B
- [76d9d53](https://github.com/RaulDuque/SpiritOfMurin/commit/76d9d537468810e99182fe3138777804d1c88fb8) · Merge sprint2/2b-vilarejo: Pacote 2B, vilarejo com sprites limpos e sem serrilha (aprovado pelo dev - senior)
- [a4e5df7](https://github.com/RaulDuque/SpiritOfMurin/commit/a4e5df7a7a12ba17c5ca6d66d7a24ba56a3b437f) · feat(vilarejo): enum GenteAtividade para o contrato 2C
- [191e34b](https://github.com/RaulDuque/SpiritOfMurin/commit/191e34b45e5381a5024cad66600266314e34ed4d) · feat(vilarejo): pessoas vivas, idle com respiracao, passo direcional, antecipacao da marreta e indicadores (2C)
- [c8e8841](https://github.com/RaulDuque/SpiritOfMurin/commit/c8e884130e7f387fd02753d9b7cf94686ee7250c) · fix(vilarejo): ajustes da revisao estatica do 2C (respiracao sem tempo, faiscas, passo, cores estaticas)
- [a8c9ede](https://github.com/RaulDuque/SpiritOfMurin/commit/a8c9ede9962ac9a4691f4163385f51a9af9fff01) · feat(vilarejo): rotinas e estados de NPCs (2C)
- [91233c6](https://github.com/RaulDuque/SpiritOfMurin/commit/91233c6c4ab8096b2d124b9d76b9822d157ac11b) · fix(vilarejo): manter patrulha do Nilo em rotas seguras
- [4135b17](https://github.com/RaulDuque/SpiritOfMurin/commit/4135b172a1a9b833ddc6076c32ad8239d0956a39) · Merge sprint2/2c-npcs: Pacote 2C, NPCs vivos com rotinas e patrulha por ruas (aprovado pelo dev - senior)
- [c1152e4](https://github.com/RaulDuque/SpiritOfMurin/commit/c1152e4b2b9b90eb106768a0df37e8d1d61f462d) · docs(regras): abrir o jogo so com permissao explicita do criador
- [62fb04e](https://github.com/RaulDuque/SpiritOfMurin/commit/62fb04e1148199c70075368fb614636fffe63da6) · perf(P1): chão do chunk baked numa SubViewport e capim só redesenha quando muda
- [6035c24](https://github.com/RaulDuque/SpiritOfMurin/commit/6035c24dca6e368d8a5c8bcc8917496b1d78e12d) · fix(P1): chão preto — bake lido de volta para ImageTexture antes de trocar
- [36a4c58](https://github.com/RaulDuque/SpiritOfMurin/commit/36a4c58f8b5c20c87ada8ce96391dea25ebb5d34) · Merge perf/p1-chao-baked: P1, chão do chunk baked e capim só redesenha quando muda (aprovado com ressalvas pelo dev - senior)
- [90ffcb5](https://github.com/RaulDuque/SpiritOfMurin/commit/90ffcb54242e09ac18ed88505ffef6742dba6f01) · feat(A1): curadoria visual da planície, só árvores verdes, pedra cinza única, minério como pedra com cristal
- [f4ccf41](https://github.com/RaulDuque/SpiritOfMurin/commit/f4ccf410ff6238a0ac13c7e12b9576851ca1728e) · feat(plains): open the starting meadow
- [eb72d27](https://github.com/RaulDuque/SpiritOfMurin/commit/eb72d272d8097b306f43a280347717d292b89bf7) · fix(A1): reservas do dev - senior, teste de alcance com âncoras novas, Conifera sem pinheiro jovem, arbusto de flor no tamanho certo
- [c5bcee5](https://github.com/RaulDuque/SpiritOfMurin/commit/c5bcee500abff3456f3f6d3a41f075833a1cda21) · Merge sprint3/a-curadoria: Pacote A, planicie verde com campos abertos, pedra cinza unica e minerio raro (aprovado pelo dev - senior)
- [4e3da6c](https://github.com/RaulDuque/SpiritOfMurin/commit/4e3da6cae67e83162db8189f7fab869bf901deb6) · perf(p2): elementos que dormem longe, desenho a 20 Hz, sombras e grupos sem varrer o motor
- [e26216d](https://github.com/RaulDuque/SpiritOfMurin/commit/e26216daa304d6a89854a6a55fd4e4f032ba6a9f) · fix(p2): GroupCache descarta nos liberados a cada passo de fisica (B1 do dev - senior)
- [8be382e](https://github.com/RaulDuque/SpiritOfMurin/commit/8be382ec3b72d8a2ee0001707d621bd4f8b1ff12) · Merge perf/p2-elementos: P2, elementos sem redesenho a cada quadro, sombras e grupos sem varrer o mapa (aprovado pelo dev - senior)
- [67b2ae7](https://github.com/RaulDuque/SpiritOfMurin/commit/67b2ae74c5b609bdf232e6b2432c15f94fc8489e) · perf(P3): streaming de chunks em fila com orçamento por frame, bake fatiado e chão contínuo nas bordas
- [5f1f8fa](https://github.com/RaulDuque/SpiritOfMurin/commit/5f1f8fa7a7659d0c0a5396c18236fe850c06579c) · perf(P3): física mais leve: fauna fora da tela dorme, Interactables memorizado, menos LINQ/alocação por frame
- [c5e7bc7](https://github.com/RaulDuque/SpiritOfMurin/commit/c5e7bc745b8ea19418af7a4e9873d945ddf5f088) · perf(P3): ressalvas do dev - senior: chão visível pela tela, bake prioriza o que está na tela, WakeAll ao descer/carregar, Rebake relê os tiles
- [f19342d](https://github.com/RaulDuque/SpiritOfMurin/commit/f19342dfc678f103adf0cc164847cd71b02a9468) · Merge perf/p3-streaming: P3, chunks em fila sem engasgo, fisica mais leve, chao continuo nas bordas (aprovado pelo dev - senior)
- [6cc8600](https://github.com/RaulDuque/SpiritOfMurin/commit/6cc860032f99b4e8356b836a357f82024e7d2cf2) · fix(plains): keep trees off river banks
- [c034088](https://github.com/RaulDuque/SpiritOfMurin/commit/c034088ad78a0e70717ad87a75376f14c10f2fb6) · Merge worldgen/p4-margem-sem-arvore: P4, nenhuma arvore na faixa de areia do rio (aprovado pelo dev - senior)
- [39db2b2](https://github.com/RaulDuque/SpiritOfMurin/commit/39db2b240f69aafa2a0b7ff7b2e5a4d50bd70125) · docs: lista de pedidos do usuario
- [be139b7](https://github.com/RaulDuque/SpiritOfMurin/commit/be139b7af7df3e13ddf49a4059403fea83154de6) · Estilo "Código": protagonista em camadas (boneco de papel) + chave de estilo
- [c13fb82](https://github.com/RaulDuque/SpiritOfMurin/commit/c13fb822d3bdf574c9599d8a9fbce08594542c0a) · Estilo "Codigo": NPCs do Cais + interfaces de camadas (roupa, arma, poder) com fallbacks
- [598d025](https://github.com/RaulDuque/SpiritOfMurin/commit/598d025b014bcec7cd0f047ed3244f2f16d0d387) · Natureza Código: restaura o desenho procedural de árvores, arbusto, rochas e jazidas (Shift+F4)
- [207e5ac](https://github.com/RaulDuque/SpiritOfMurin/commit/207e5ac8eb3caf692e743b403a54ef97de638b62) · Roupas Código: camadas de roupa e chapéu do herói (ICamadaRoupa)
- [ed40407](https://github.com/RaulDuque/SpiritOfMurin/commit/ed404070446cbc707933101ab4953e21bacd1248) · Armas Código: camadas de arma e ferramenta (ICamadaArma), lado da cabeça e brilho de raridade
- [2248760](https://github.com/RaulDuque/SpiritOfMurin/commit/2248760423a0f413b9e0c7ff752ce25b8387dc80) · Poderes Código: estágios do reino E0-E4, gesto de Ki, salto leve, recuperação, condução do jade
- [989058d](https://github.com/RaulDuque/SpiritOfMurin/commit/989058dd5e6112d930c35fe62eb1b750f96d5112) · Itens: ferramentas lapidadas apontam para o desenho lapidado (tool.art)
- [dadc78e](https://github.com/RaulDuque/SpiritOfMurin/commit/dadc78ef4e77710579c3f78bdf2614d5aa0fe13f) · Sentido da Pedra Código: StoneSensePulse desenha pelo SentidoPedraArt
- [d60b564](https://github.com/RaulDuque/SpiritOfMurin/commit/d60b5642e57a4bb5e1241c61ea5cdd96e5850745) · Revisão C2 (dev - senior): cache do boneco, NPCs, registro por reflexão, natureza ao trocar de estilo
- [c77d841](https://github.com/RaulDuque/SpiritOfMurin/commit/c77d841f3c60e6c10724d63dc1cbb5defc27b26f) · Revisão C2: estilo Atual idêntico nas ferramentas (cabeça sem inverter, lapidadas com o desenho de sempre)
- [c30faab](https://github.com/RaulDuque/SpiritOfMurin/commit/c30faab06e4b7dc0457c2026fd9377f7104ba8f4) · Revisão C2: cores das ferramentas Código como campos estáticos (sem criar Color a cada quadro)
- [96c717c](https://github.com/RaulDuque/SpiritOfMurin/commit/96c717c5954c60d12d5d8f02f8e45d87c690d726) · Revisão C2 (Poderes): estilo Atual idêntico no KiWave e estado de poder por figura
- [bcb891b](https://github.com/RaulDuque/SpiritOfMurin/commit/bcb891b3bc1cb912acd341bcc4be6239e5429b97) · Revisão C2: PixelBuffer.FlipX sem Debug.Assert (um assert falho encerraria o processo em build Debug)
- [f6104fe](https://github.com/RaulDuque/SpiritOfMurin/commit/f6104fe46867929dbbe5807ff47c497c3f902a95) · Merge arte/c2-personagens-codigo: personagens, NPCs, roupas, armas, poderes e natureza em codigo (F4 / Shift+F4)
- [83ded9e](https://github.com/RaulDuque/SpiritOfMurin/commit/83ded9eb2e5253c8d6e29f65a807f381b0ad1adb) · docs: atualiza lista de pedidos (C2 na main)
- [ae7d023](https://github.com/RaulDuque/SpiritOfMurin/commit/ae7d023a18df381781ef8d8167ee0c568c3e33e1) · arte(c2): pinheiro, arbusto e rocha com volume (Codigo), com cota de bake por quadro e sombra de contato estatica
- [a331d15](https://github.com/RaulDuque/SpiritOfMurin/commit/a331d1539ae443d07f15fa03f3eb37a6280e1879) · arte(c2): modelo de heroi 01 em codigo
- `d1e13cb` · arte(c2): diagonais do heroi em codigo
- [0fc7f62](https://github.com/RaulDuque/SpiritOfMurin/commit/0fc7f621aebfdafef1842ecc4c7ad9b11fcfee2c) · fix(elementos): redesenho de pedra/elemento e margem do bend (patch de gameplay do worktree som_pedras)
- [c3bb792](https://github.com/RaulDuque/SpiritOfMurin/commit/c3bb7924ed2d02f22407c1f40d34a6c26444d965) · Merge arte/c2-natureza-volume: pinheiro, arbusto e rocha com volume (Codigo)
