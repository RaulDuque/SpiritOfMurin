# Ateliê 10 · Caminhos e Viajantes

## A caminhada que queremos recuperar

O jogador desperta sem uma seta apontando para a vila. Descobre o riacho por conta própria. No primeiro vau, a areia pisada, o poste e as marcas de sandália sugerem que alguém passou por ali. De manhã, ele ouve um assobio antes de ver Juca vindo do sul. Se esperar, pode vê-lo erguer o covo. Se seguir rio abaixo, consegue identificar a direção do Cais mesmo numa bifurcação em que o caminho principal cruza a água. Ao anoitecer, o primeiro sinal luminoso da vila ainda é a lanterna vermelha.

**Agora execute somente a etapa 1.** Entregue diagnóstico, proposta de recuperação das jornadas antigas, prancha HTML e decisões pendentes em lote. Pare antes de alterar o jogo. As etapas 2 e 3 dependem de autorizações separadas. A tarefa retoma a T14a existente. Juca é o único viajante desta rodada.

### Preparação

- Trabalhe em `D:\Progr\SpiritOfMurin`. Leia `AGENTS.md`, `CLAUDE.md` e instruções aplicáveis. Confira status, arquivos preparados, modificados, não rastreados, worktrees e `git fetch origin`. Use a main atualizada. Base histórica de referência [236c712](https://github.com/RaulDuque/SpiritOfMurin/commit/236c7124da257b8239a19be07536a5bc07db78e7). Crie ou retome `atelier/caminhos-e-viajantes` na mesma pasta sem perder progresso.
- Preserve as edições pessoais, inclusive, se presentes, `PainelDeTestes.exe`, `docs/design/murim/README.md` e `docs/design/murim/tecnicas/01-artes-marciais-e-combos-secretos.md`. Confira integridade antes e depois. Não inclua conteúdo pessoal nos commits. Explique conflitos concretos antes de mover ou guardar trabalho.
- Sem clones, worktrees adicionais, OpenBot, novos chats, agentes, subagentes, mudanças globais ou force push. Faça revisão estática direta. Não crie nem execute testes ou simulações, não abra o jogo, Godot ou Painel. Na primeira etapa também não compile. A prancha pode ser aberta manualmente em navegador. Use cenas ilustrativas e quadros desenhados para a análise.
- Leia [as decisões T14a](../T14a-decisoes-pendentes.md), [a auditoria D01–D09 e D18](../auditoria-pos-openbot-decisoes.md), a [prancha histórica](../../user-docs/relatorios/2026-12-06-t14a-prancha-trilha-do-riacho.html), `design/art/art-bible.md`, `design/gdd/maestria-travessias.md`, `docs/elementos/APARENCIA-APROVADA.md`, os relatórios do Cais da Lanterna, Sulco e Ateliês 04, 06, 07, 08 e 09. Use os registros aprovados como referência. Identifique decisões posteriores que substituíram as originais. Compare o histórico de `2b82fc1` e as alterações posteriores sem atribuir toda diferença ao OpenBot.

## Etapa 1 · Auditoria com evidências

Siga os dados do início ao fim e cite arquivo, símbolo e revisão. Para cada D01–D09 registre comportamento aprovado, comportamento atual, causa, solução mínima, consequências e o que será conferido depois. Os pontos abaixo foram observados na base do Ateliê 09. Reconfira na versão de trabalho.

| Decisão | Pontos de investigação | Resultado a demonstrar |
|---|---|---|
| D01 · Rota integral | `src/Plains/PlainsGenerator.Trail.cs` em FindCreekTrail e SetCreekTrail, `PlainsGame.cs` em TakeLast, `WorldState.cs`, `PlainsGame.Journey.cs` e carregador | Uma única sequência ordenada do vau ao acesso do portão. O corte ocorre na geração e na leitura. Procurar também limites indiretos e cópias da lista |
| D02 · Horário | `src/Plains/PlainsGame.Trail.cs` em BuildCreekTrail, UpdateCreekTrail e rotina da vila, `assets/data/plains/plains_trilha.json` | A direção de marcha de manhã é oposta à ordem de armazenamento. A tarde usa a ordem direta |
| D03 · Covo e caderno | UpdateJucaPresence, TalkToJuca, `src/Plains/JucaViajante.cs`, `src/Elements/Vilarejo/JucaArt.cs` e dados das falas | Localizar a chamada com working: false, os dois gestos e as chaves de diálogo existentes |
| D04 · Bifurcações | AddCreekTrailBranches, IsTrailBranch e IsTrailCairn | Mostrar por que a rota limitada a 20 nunca satisfaz o mínimo de 24 e como escolher até três ramais válidos |
| D05 · Desgaste | `src/Elements/Vilarejo/TrilhaArt.cs`, `ChunkGround.cs` e parciais de solo, bordas, relva, riacho e cache | Comparar larguras e continuidade visual sem alargar terreno caminhável |
| D06 · Vau e Galeria | SetupTestCreekTrail, UseCreekTrailSign, CreekTrailPost e `PlainsGame.TestMap.cs` | Placa da Trilha no primeiro vau real. Placa do Cais no portão. Poste em solo firme |
| D07 · Perigos | UpdateCreekTrail, FindTrailDetour, grupos de criaturas e estados ativos | Hoje a checagem local considera javali ameaçador e distância estritamente menor. Verificar lobo, víbora e limite inclusivo |
| D08 · Ação e custo | `PlainsGame.Combat.cs`, `PlainsGame.Interaction.cs`, `src/Player/Player.cs` e consumidores de alvo | Quem recebe a intenção, quando existe alvo explícito e qual recurso já foi cobrado em cada caminho |
| D09 · Margens | FindCreekTrail, IsTrailGround, NextFordEnd, `PlainsGenerator.Crossings.cs` e geração do Cais | Continuação pela margem oeste com travessias válidas e sem criar acesso indevido à escarpa |

Em arquivos sem caminho completo da tabela, comece por `src/Plains/`. Localize implementações atuais por símbolo. Investigue o vínculo entre IsCreekTrail e geração de objetos, seleção de vegetação, visibilidade e coleta. Uma rota maior pode alterar uma área já conhecida mesmo sem gravar nenhum tile. Documente todos esses efeitos antes de recomendar restauração.

## 1. A rota que a jornada precisa guardar

Diferencie o percurso completo, a consulta de pertencimento por ladrilho, os ramais e o acabamento dos últimos 20 ladrilhos. Desenhe esses quatro elementos em cores separadas na vista técnica. O jogador verá somente os sinais naturais.

- A rota ordenada começa no primeiro vau acessível no sentido do Cais e termina no ponto caminhável junto ao portão norte já gravado. Confira o deslocamento de um ladrilho usado para chegar ao portão. Evite inverter o array para resolver o horário de Juca. O primeiro índice também orienta o poste e a Galeria.
- Use toda a rota para deslocamento, descoberta, ramais, persistência e consulta. Se os 20 ladrilhos ainda forem úteis, restrinja o recorte ao acabamento visual da chegada. Não reduza o mínimo de ramais para disfarçar o truncamento.
- Respeite a posição, a distância mínima de 7.560 px da vila e os lugares já gravados. A trilha começa no vau, sem extensão pintada desde a clareira. Preserve o caminho de descoberta e a lanterna como primeiro sinal luminoso. Não mova o Cais para encurtar o percurso.
- A busca deve ter limites explícitos de espaço e de trabalho, ordem de desempate estável e tratamento de falha. Reaproveite a busca do gerador. Identifique o que é custo preferencial e o que é proibição absoluta. Não coloque um laço ilimitado procurando vau. Não crie geometria para compensar falta de conexão.
- Prefira margem oeste e vista do riacho onde a topografia permitir. Se houver bloqueio, compare desvio em terra e travessia por vau. Antes de aceitar a ida para leste, verifique a continuação até um retorno viável a oeste e até o portão. Se a primeira volta estiver bloqueada, considere a próxima dentro do limite. Não entre por água funda, não pinte falsas pontes nem ligue pontos distantes por reta.
- Respeite lagos, grutas, entradas do Eco e do Sulco, tocas, acampamentos, escavações, barreiras do bosque e da alcateia, rochas, árvores, estado real do solo e ocupação pelo corpo. Preserve os dois lados dos vãos de maestria. Não crie um contorno que dê o Fragmento de Ki sem o Passo Longo pleno. Mostre na prancha o limite da escarpa sem expor soluções secretas.

### Como recuperar percursos sem perder o mundo

Antes de editar o carregador, identifique quais fatos o save realmente permite distinguir. **Uma lista de 20 pontos, sozinha, não prova truncamento.** Compare extremos, continuidade, portão persistido, versão quando disponível, dados de exploração e regras históricas. Trate os exemplos abaixo como casos documentais. Não abra saves pessoais.

| Situação | Conduta proposta |
|---|---|
| Jornada nova | Escolher o primeiro vau com continuação segura e gravar a rota integral no próximo ponto normal de gravação |
| Rota válida e completa, longa ou curta | Preservar exatamente a ordem, os extremos, as curvas e o vau. Evitar nova busca |
| Trecho final reconhecido | Conservar o sufixo e ligar o primeiro vau à primeira célula desse trecho. Remover apenas a repetição do ponto de junção e impedir laços |
| Sem rota ou jornada anterior à T14a | Reaproveitar o Cais já fixado e buscar sobre o terreno permitido. Não recarimbar áreas alteradas |
| Escavação recente sobre rota válida | Distinguir obstáculo temporário para Juca de corrupção do traçado. Preferir desvio local sem reescrever a trilha inteira |
| Coordenadas inválidas, registro ambíguo ou ligação impossível | Não apagar dados úteis, não inventar teleporte, não sobrescrever o arquivo ao carregar. Explicar o caminho de recuperação mais conservador |
| Leitura pela cópia anterior | Usar posição da vila, rota, hora e trabalho dessa mesma cópia. Não misturar com dados da principal |

A segunda carga de uma rota recuperada e meditada deve produzir a mesma lista e os mesmos marcos, sem novo prefixo, ramais duplicados ou revelação automática do mapa. Avalie se os ramais podem ser derivados com estabilidade dos dados disponíveis. Se precisarem de persistência adicional, apresente custo, compatibilidade e alternativa antes de escolher. Não use o estado de rastros de animais como armazenamento da trilha. Não altere a política de meditação ou de cópia anterior do Ateliê 06.

## 2. Ler o caminho pela paisagem

**Proposta A · Picada de pescador.** Um traço arejado, capim tombado nas bordas, areia exposta e poucas mechas no centro. A margem continua dominante. O poste gasto pelo uso e a corda curta explicam a função do vau.

**Proposta B · Caminho de carga.** Terra mais batida e larga junto ao portão, pegadas de diferentes épocas, madeira com veio quebrado nas partes úmidas e bordas irregulares. Evite ladrilhos repetidos, estrada pavimentada ou faixa uniforme.

**Proposta C · Desgaste gradual.** Minha recomendação para a prancha. Do vau até o Cais, a picada ganha corpo ao se aproximar das áreas usadas por mais pessoas. Mostre a textura atual, A, B e C no mesmo desenho de rota, com as mesmas plantas e pedras e o mesmo instante. Compare 32, 48 e 64 px a 1× e 3× em trechos retos, curvas, junções e chegada. As medidas são candidatas. Mostre a faixa central e a transição lateral separadas da colisão.

- Distribua o desgaste pela distância percorrida, com transições contínuas entre ladrilhos. Organize a pintura por coordenadas globais. Trate quinas internas e externas sem buracos. Se uma faixa atravessar a borda de um bloco, desenhe a continuidade sem pintar sobre o rio ou cobrir uma pista.
- Seque a terra do trecho alto, escureça a lama e use toras rachadas apenas onde a passagem já for válida. Preserve o vau raso, a borda de areia, o poste em terra e a água entre as pedras. Uma tábua desenhada nunca autoriza a cruzar água funda.
- Mostre até três ramais curtos em vaus elegíveis. Menos ramais são aceitáveis quando faltam destinos seguros. Nenhum pode acabar dentro de um bloqueio ou prometer um acesso inexistente. Empilhe seixos sobre a saída principal, inclusive quando o traço principal atravessar o riacho. Deixe livre o centro de passagem. Não use seta, faixa vermelha, luz ou marcador de missão.
- Compare pilha de seixos, pedra minerável, pedra com 3/5 e cascalho do Ateliê 09 em silhueta e com cores. A pilha deve ter encaixe intencional, base assentada e topo menor. Preserve os desenhos e a interação das rochas. Não dê ao marco a aparência de coleta.
- Pegadas de fauna ficam legíveis sobre o solo. A marca de sandália respeita o grau de Rastreamento. Preserve sinais de escavação, recursos no chão e avisos. O mapa e o minimapa exibem apenas o percurso descoberto segundo a regra vigente. Mostrar o caminho completo em modo técnico não autoriza revelar o mundo ao jogador.

## 3. Juca dos Covos · Um dia de trabalho

Juca é aprendiz de Tomé. Preserve a identidade aprovada, o porte e o equipamento de pescador. A posição das mãos e dos ombros deve permitir reconhecer o ofício a 1×. Use a escala do protagonista B de 48 px, a vegetação C e as rochas C. Não redesenhe os outros personagens.

| Hora do mundo | Lugar e intenção | Leitura visual |
|---|---|---|
| Antes das 7h | Fora da ronda | Sem pegadas novas ou assobio vindo de um viajante ausente |
| 7h | Parte do Cais pelo acesso norte | Corpo orientado para subir o riacho, carga acomodada |
| Entre 7h e 10h | Segue ao primeiro vau, rio acima | Passo regular, oscilação curta do cesto, cede espaço ao jogador |
| Por volta das 10h até 12h | Trabalha no vau quando chegou e está seguro | Abaixa, verifica a amarração, ergue o covo, observa e assenta novamente |
| A partir das 12h | Retorna ao Cais | Reorienta os pés e o peso antes de caminhar rio abaixo |
| Antes das 17h com percurso livre | Encerra no Cais | Chegada pelo portão, sem atravessar vedação nem desaparecer no meio da tela |

Respeite os horários de `plains_trilha.json`. Documente a diferença entre os horários pretendidos e o que é possível quando a rota é longa ou o caminho está impedido. Apresente uma conta de distância, tempo do relógio do jogo e velocidade em px/s para uma rota comum e outra de uma vila afastada. Não invente medição. A rotina local de passear entre paradas da vila não deve capturar o intervalo de trabalho no vau.

### Continuidade do movimento

- Explique como o horário determina o destino e como o movimento físico chega até ele. Para a ordem vau → Cais, o alvo do percurso matinal vai do último ponto ao primeiro. A volta faz o inverso. Use a distância longitudinal quando o espaçamento dos pontos variar. Não reinicie a viagem ao sair de um bloco.
- Separe chegar pela primeira vez, simular visualmente uma pose na prancha e retomar uma partida real. Proponha como reconstruir Juca ao aparecer fora de vista, ao meditar, ao carregar às 9h30, 11h e 15h, depois de um desvio e ao mudar de dia. Não gere pegadas retroativas, salto visível, cópia do NPC ou assobio repetido ao trocar de bloco.
- Se estiver atrasado, não trabalhe no meio da trilha nem atravesse o perigo para cumprir a agenda. Mostre o caso em que chega o meio-dia antes do vau e o caso em que chega o fim do expediente durante um bloqueio. Recomende um retorno coerente, sem teleporte diante do jogador. Decisões de persistência inédita ou custo de atualização distante dependem de aprovação.
- Na animação de trabalho, conserve os dois gestos identificados na T14a e os intervalos de repouso. Pés em solo firme, joelho flexiona, braço alcança a corda, cotovelo recebe o peso e o cesto sobe com atraso. Mostre o ponto de apoio e o alcance da mão em ampliação. Use ranhuras pequenas e pixels de água apenas como acentos. Ao retomar a caminhada, devolver o objeto à posição correta.
- A fala depende do lugar e da atividade. Releia o primeiro encontro, as falas seguintes, a pista e a nota da T14a. Corrija a mensagem de que vai para o Cais de manhã. Dê três exemplos curtos para subida, trabalho e volta, identificando texto novo como proposta. Uma fala possível na subida é “Sigo rio acima. Os covos ficam no primeiro vau.” Preserve as chaves do caderno e as teclas remapeadas. Uma nota antiga não pode se duplicar.
- Conserve o assobio de oito ladrilhos e sua indicação textual. Verifique o gatilho de entrada no raio, reentrada e conversa, sem emissão contínua no limite. Não vaze assobio ou rastro para cavernas, masmorras e outras cenas. Preserve as condições de exibição de rastros.

## 4. Perigo, passagem e intenção

Juca é imune e não deve se tornar alvo da fauna. A presença dele não concede proteção ao jogador.

1. Documente como identificar em cada espécie o javali, o lobo e a víbora vivos e relevantes para perigo. Inclua variantes reais. Exclua cadáveres, mostruários, nós removidos e outras cenas. Não acrescente novos predadores. Diferencie proximidade de estado agressivo e exponha divergências das fichas.
2. Use o raio de perigo definido nos dados, inclusive a borda. A 32 px por ladrilho, seis ladrilhos são 192 px. Mostre em desenho 191, 192 e 193 px, sem fixar esses números no código. Esperar em ponto seguro prevalece sobre movimento, desvio e pose de trabalho. Permita retomar sem alternar bruscamente entre parar e andar.
3. Para buraco ou obstáculo permanente, mostrar o desvio de até três ladrilhos conforme a T14a, retorno ao segmento correto e recuo quando não há passagem. Explique como o limite é medido. Não reescreva a rota do mundo por causa de uma obstrução temporária. Não retorne automaticamente ao extremo errado depois de inverter o sentido matinal.
4. Preserve o jogador livre para passar. Não empurre Juca para água, área de perigo ou abismo. Se não houver espaço para ceder, proponha espera segura. Fora da tela, respeite a política existente de blocos e criaturas. D18 continua uma investigação separada. Não ative o mundo inteiro para resolver este NPC.
5. Para D08 desenhe a sequência de seleção de alvo, início da ação, consumo de recursos, impacto e mensagem. Use as regras efetivas e mostre os três casos abaixo. Se uma ação não tiver alvo explícito, documente isso. Não deduza intenção apenas pela proximidade ou pela direção do cursor.

| Caso | Tratamento proposto para aprovação |
|---|---|
| Ação explicitamente dirigida a Juca | Recusar antes dos custos aplicáveis e sem prática, dano ou desgaste indevido |
| Ação livre com Juca por perto | Conservar a regra normal da ação livre. A imunidade dele não cria uso gratuito |
| Animal legítimo ao lado de Juca | Preservar a seleção, o custo único e o efeito normal referentes ao animal. Juca continua imune |

Não mude o gasto global, interações comuns nem regras de alvo antes de o criador avaliar D08. Identifique separadamente qualquer caso ambíguo, como área, ação sem trava ou efeito lançado antes de Juca entrar na frente.

## 5. Prancha de aprovação

Entregue `user-docs/relatorios/AAAA-MM-DD-atelier10-caminhos-e-viajantes.html` e Markdown com o mesmo nome-base, usando a data real. Atualize o índice dos relatórios. Reaproveite arte do projeto e componentes úteis das pranchas anteriores. Página em português, autônoma, aberta por duplo clique no Windows. Sem servidor, dependências externas ou leitura de saves. Não copie anexos privados. Mantenha os rótulos fora do cenário.

**Primeira tela.** Herói parado no primeiro vau, poste em terra, rastros e Juca trabalhando. Visão 1×. Comparação atual e proposta no mesmo enquadramento. Se o Juca atual não estiver naquele local, mostre a ausência e explique onde estaria. A prancha é um estudo HTML e não demonstra que o jogo já executa o comportamento. Para cada cena identifique captura existente, recorte original, transcrição de código ou reconstrução ilustrativa.

**Controles.** Escala 1×/2×/3× com pixels inteiros, alternância entre atual, A, B e C, pausa e avanço dos quadros ilustrados, manhã, meio-dia, 18h40 e chuva, mostrar nomes, cinza, grade, limites de bloco, colisão e trajeto técnico. Preserve câmera e instante ao comparar versões. Inclua restaurar vista inicial. Não exija que o observador leia a solução antes de olhar a cena.

### Oito comparações obrigatórias

1. **De onde vem a trilha?** Visão geral com recorte de 20, rota completa, primeiro vau, margens, acesso do Cais e ramais. Mostre a diferença entre mapa parcialmente descoberto e mapa de diagnóstico.
2. **Por onde eu sigo?** Duas bifurcações sem legenda, uma seguindo a margem e outra cruzando por causa de um lago. Botão para revelar a direção e destacar os seixos. Mostre o retorno bloqueado no primeiro vau adiante e uma alternativa válida mais abaixo.
3. **Quanta terra aparece?** Mesma curva nas larguras de 32, 48 e 64 px, comparadas com a atual a 1× e 3×. Inclua um item baixo, pegadas e uma borda de bloco. Exiba margem seca, lama com toras e areia do vau.
4. **Quem anda aqui?** Juca andando nos dois sentidos, cedendo passagem, em repouso, verificando e erguendo o covo, esperando e recuando. Mostre o assobio de oito ladrilhos e a diferença entre ver rastros com e sem o domínio necessário.
5. **Qual é a rotina?** Seletor de horário com os marcos 7h, 9h30, 10h, 11h, 12h, 15h e 17h. Compare antigo e pretendido na mesma escala. Informe o que acontece se houver atraso. Use quadros ilustrativos previamente definidos, sem rodar simulação do jogo.
6. **O que acontece se o caminho fechar?** Perigo no limiar, ameaça removida, desvio possível e bloqueio sem retorno pelo trecho à frente. Ao lado, os três casos de D08 com alvo e custos em uma tabela.
7. **O que fica da jornada?** Rota integral preservada, rota curta legítima, sufixo recuperável, escavação do jogador e situação ambígua. Destaque o trecho mantido e o acrescentado. Inclua escarpa, caverna e entrada do Sulco fora do caminho.
8. **Como chego à vila?** Mesmo trecho ao sol e às 18h40. Mostre a passagem da picada ao caminho, a primeira luz da lanterna, portão e cais. Identifique os dois destinos da Galeria e o Laboratório vazio em um pequeno esquema.

### Decisões em lote

Reúna as perguntas novas no próprio relatório. Não reabra os 18 itens da T14a nem as decisões já aprovadas na auditoria. Marque como restrição, recomendação ou escolha pendente. Dê alternativas reais, recomendação, efeito visível, custo e link à cena. Termine com um bloco curto copiável. Cubra somente escolhas ainda abertas entre:

- Larguras finais, transição do desgaste e tratamento das bordas.
- Aparência de postes, seixos e sinais de passagem.
- Gestos e falas novas de Juca.
- Retorno ao anoitecer depois de um atraso e retomada em jornada salva.
- D08 quando a intenção não é explícita.
- Tratamento conservador de rotas ambíguas ou sem ligação e eventual necessidade de novos dados.

**Pare aqui.** Nesta etapa prepare apenas a prancha, relatório, índice e recursos de apresentação necessários. Não altere jogo, geradores, cenas, dados, saves, instruções permanentes ou testes. Revise diretamente o diff e os links. Publique na branch da tarefa, confirme SHA remoto e envie links, caminho local e decisões em lote. Registre se conseguiu visualizar a página. Aguarde a autorização antes de implementar. Não faça merge na main nesta rodada.

## Etapa 2 · Somente depois de aprovada a prancha

1. Comece por D01 e D09. Reutilize o gerador e o carregador. Isole a recuperação de trechos de qualquer gravação imediata. Preserve a ordem determinística, os locais protegidos e o custo limitado da busca. Confira também quem consome a rota como máscara de geração.
2. Faça D04 e D06 sobre a rota completa. Antes da arte, confira as condições de entrada, ramais, destino de ambas as placas e isolamento de cena. Não povoe o Laboratório inicial. Preserve a Galeria e os demais destinos.
3. Aplique D05 conforme a largura aprovada. Reutilize a pintura de solo dos blocos. Evite redesenhar o mapa inteiro no movimento de Juca. Não aumente a frequência de criação de texturas nem a cota compartilhada de plantas e rochas. Use listas ordenadas para o percurso e consultas diretas para os ladrilhos quando disponíveis.
4. Restaure D02, D03 e D07 com o relógio atual. Preserve o que houver de útil no código de passeio da vila sem manter duas rotinas concorrentes. Não faça busca global por criatura a cada quadro, não materialize listas por atualização e não percorra a rota inteira para avançar um passo. Descarregue referências com o ciclo de vida da cena. Não crie um sistema genérico de multidões. Deixe pontos de extensão simples para T14b e T16 somente onde houver necessidade real.
5. Faça D08 em commit isolado apenas se aprovado. Preserve D18, Marcas no Curral, economia, NPCs do Cais, combate, maestria e geração mineral. Não introduza outros viajantes, bandidos, missões ou comércio ambulante.
6. Atualize prancha, Art Bible, GDD relevante, auditoria, índices e relatório final conforme o que entrou. Separe trechos ilustrativos do que foi observado no jogo. Em `user-docs/tasks/testes-pendentes.md` escreva apenas o roteiro para futura autorização, com resultados esperados para rotas antigas e novas, segunda carga, cópia anterior, bloqueios, perigos no limite, manhã e volta, caderno, mapa, limpeza do Laboratório, Galeria, larguras e desempenho nos blocos.
7. Faça somente a compilação final com `dotnet build --no-incremental`. Repita exclusivamente para corrigir erros. Não execute testes, simulações, jogo, Godot ou Painel. Publique os commits por assunto na branch e informe o SHA, a compilação, os avisos, onde experimentar e as limitações. Aguarde minha aprovação final.

## Etapa 3 · Fechamento separado

Somente quando eu autorizar, integre à main, publique sem force push e confirme que os commits úteis chegaram a origin/main. Remova apenas a branch temporária já integrada, local e remota. Termine na main com as edições pessoais intactas. Preserve tags e o remoto upstream. Não inicie o Ateliê 11.
