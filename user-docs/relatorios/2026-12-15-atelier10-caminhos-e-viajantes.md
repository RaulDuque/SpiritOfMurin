# Ateliê 10 · Trilha do Riacho e Juca dos Covos

## Encerramento · 15/12/2026

**Direção artística e funcionalidades aprovadas pelo criador.** Revisão estática direta dos sete commits sobre ae9c19d, sem revisão independente. 38fb770 documentou a base, 4323997 e 1e9de41 introduziram rota e pintura, eb7b8c0 integrou a jornada, 5149999 isolou D08, 2d44083 ajustou a apresentação e 043b3d7 registrou a etapa. As correções finais estão em [1ba49a6](https://github.com/RaulDuque/SpiritOfMurin/commit/1ba49a6).

### Revisão final

- **Jornadas.** ResolveTrail mantém rotas completas reconhecidas, inclusive curtas. Um sufixo compatível com o corte histórico precisa coincidir ponto por ponto até o acesso gravado. Primeiro reproduz a busca histórica com as escavações atuais. Se faltar a confirmação, tenta também o terreno anterior às escavações, sem modificar o solo. Ambas as tentativas usam o primeiro vau histórico e dividem o limite de 65.536 retiradas. A busca nova mantém até 32 candidatos. Sem prova, o registro e os dados de turno continuam preservados e a ligação fica suspensa. Não há tentativa de misturar arquivos ou gravar ao carregar.
- **Ramais.** O traço lateral agora depende da rota e do terreno de base. Escavar não desloca automaticamente a bifurcação no próximo carregamento. Uma jornada da versão intermediária pode perceber mudança única se os buracos já tinham influenciado a escolha. Os ramais não eram serializados individualmente. A passagem física de Juca consulta os obstáculos atuais e só planeja desvios locais.
- **Rotina.** Corrigidos o recuo repetitivo diante de obstrução permanente, o retorno ao ponto anterior após contorno adiantado e a espera indefinida diante do jogador parado. Ceder dura até 1,2 s por aproximação. Ao perder o destino de um desvio, tenta outro ponto próximo ou a âncora segura. Ao inverter o sentido, relê os obstáculos. Não corta o caminho em linha reta. Se completamente fechado, espera e reavalia. Um turno bloqueado do dia anterior pode terminar fora de vista entre o amanhecer e a próxima saída.
- **Continuidade.** A fase, o sentido, os limites do progresso e o ponto de retorno são validados. Um retorno ainda em andamento pode atravessar o amanhecer. Se o apoio estiver ocupado ao carregar, há busca curta para trás e novas tentativas, sem posicionar Juca sobre o obstáculo. Mantém uma instância independente dos blocos. A meditação mantém a âncora do percurso, não o quadro da animação ou cada passo lateral.
- **Memória e cena.** A lista de ameaças registra filhos adiados ao entrar na árvore e remove referências na saída. Reaproveita a leitura do achado de escavação e a classificação do acostamento. Os desvios continuam limitados a três ladrilhos Manhattan, com alocação de fila e mapa nas buscas locais. O desenho usa a mesma coordenada global nas bordas de bloco e a mesma cota de texturas. Nenhuma medição de memória ou FPS.
- **Integridade.** Snapshot mantém o registro suspenso e SaveGame preserva a sequência de validação, substituição da principal válida e leitura da cópia anterior. Não foram abertos saves pessoais. O fechamento não alterou economia, distribuição mineral, matrizes, sprites, arte do herói, maestria, masmorras, Cais ou Laboratório.

**Compilado e revisado. Validação no jogo aguarda o criador (checklist abaixo).** A única compilação do fechamento, `dotnet build --no-incremental`, teve zero erros e os dois avisos anteriores CS0108 e CS0219. Nenhum teste, simulação, jogo, Godot ou Painel foi executado.

- [ ] Comparar rota e ramais após escavação, meditação, segunda carga e cópia anterior.
- [ ] Acompanhar interrupção do desvio, retorno atrasado, passagem de dia e reaparecimento.
- [ ] Medir desempenho e conferir emendas. [Roteiro funcional separado](../tasks/testes-pendentes.md#ateliê-10).

---

## Histórico das etapas anteriores

## Etapa 2 · 15/12/2026 · Implementação para avaliação

Direção aprovada em lote **1C, 2A, 3B, 4B, 5A, 6A**. Aprovação final registrada no encerramento. [Comparar antes e depois](2026-12-15-atelier10-caminhos-e-viajantes.html) · [Validação funcional](../tasks/testes-pendentes.md#ateliê-10).

### Onde encontrar Juca

Na campanha, siga o riacho ao sul da clareira. Procure o poste em terra junto ao primeiro vau. Os seixos marcam a saída principal. Na Galeria de elementos, a placa da Trilha leva ao começo da rota e a do Cais ao portão. Laboratório vazio. Para ver o dia inteiro, comece pelo acesso norte do Cais às 7h, acompanhe Juca rio acima e observe o trabalho entre 10h e 12h. Ao meio-dia ele volta. O assobio alcança oito ladrilhos. A sandália exige Rastreamento acima de zero. Use a ação de interação configurada. Observe também de longe para não fazê-lo ceder passagem.

### Entregas e limites

- **4323997 e 1e9de41 · D01, D04, D05, D06 e D09.** [ResolveTrail e SearchTrail](../../src/Plains/PlainsGenerator.Trail.cs) preservam a ordem vau–portão. Saíram GetRange e TakeLast. Busca limitada a 32 vaus e 65.536 retiradas de fila. O custo favorece oeste e retorno cedo, sem garantia matemática de usar o primeiro retorno em toda topografia. Só aceita percursos conectados à meta.
- Pares válidos com trajeto cardinal simples, acesso ao portão e origem compatível com o vau são preservados. Recuperar exige coincidência exata do sufixo de 20 com a busca histórica. Alterações no terreno podem impedir essa prova. A rota incerta permanece separada da lista ativa, sem poste nem viajante. O próximo snapshot reaproveita o registro suspenso. Sem escrita ao carregar ou mudança de leitor principal e .anterior.
- Ramais de 2–3 passos secos em linhas de vau, até três, conforme espaço. São derivados ao carregar, considerando escavações atuais. Um novo buraco pode mudar a escolha de um ramal na carga seguinte. O caminho principal permanece registrado. [TrilhaArt](../../src/Elements/Vilarejo/TrilhaArt.cs) usa vizinhança de 3 × 3, até 36 meios segmentos em pilha, passos de 2 px e ruído mundial. Centro nominal de 60%, 32–48–64 px por distância e 24 px no ramal. Sem novas texturas ou alargamento de colisão.
- **eb7b8c0 e 2d44083 · D02, D03 e D07.** [Rotina](../../src/Plains/PlainsGame.Trail.cs), [arte](../../src/Elements/Vilarejo/JucaArt.cs) e [falas](../../assets/data/plains/plains_trilha.json). A sequência é cardinal, portanto progresso em índices equivale a distância dividida pelo lado do ladrilho. A meta de regresso é 16h45. Limite físico de 36 a 88 px/s para alcançar a meta móvel. Reaproveita o acesso da vila e aguarda sair do enquadramento para encerrar. O ciclo de trabalho de 5,6 s inclui pausa, antecipação e defasagem do cesto. A fila de 12 marcas mantém alternância. Redesenho limitado a 24 atualizações por segundo perto da câmera.
- [TrailShift](../../src/Save/SaveGame.cs) opcional, associado à assinatura da rota e ao contador de amanheceres. Registra fase, sentido, progresso, início do retorno e estado do assobio. Sem registro compatível usa o relógio. Durante desvio salva a âncora principal, não a posição exata entre pontos laterais. A fila é refeita se necessário ao retomar.
- A lista de ameaças acompanha o nascimento e saída de animais. Verifica javali, lobo adulto e víbora atingíveis no mundo ativo, sem exigir ataque iniciado. Raio inclusivo de seis ladrilhos e espera adicional de 0,55 s. Busca local para fogo e escavação até três passos Manhattan do bloqueio, com recuo ou espera. Sem alteração de P3. Bloqueios permanentes podem impedir chegada.
- **5149999 · D08 isolada.** [RequestDirectedOffense](../../src/Plains/PlainsGame.Combat.cs) recusa referência ofensiva explícita a Juca antes do início. O pedido de disparo usa o foco de combate. A interface atual não permite travar Juca como alvo ofensivo. A roda de interação escolhe conversa e o corte livre continua baseado em arco. Apontar na direção dele não produz recusa gratuita. Sem mudança global em Player.
- Revisão direta sem revisor independente. Sem edição de matrizes, pesos minerais, arte do protagonista, árvores, travessias, masmorras ou economia. Três arquivos pessoais fora dos commits.

**Compilado e revisado. Validação no jogo aguarda o criador (checklist abaixo).** Uma execução de `dotnet build --no-incremental`, 0 erros e 2 avisos em arquivos intocados, CS0108 em InventarioCheck.cs:160 e CS0219 em TechCheck.cs:143. Sem testes, simulações, Godot, jogo ou Painel. Prancha ilustrativa sem inspeção visual. Sem medições de desempenho.

- [ ] Conferir segunda carga, inclusive pela cópia anterior.
- [ ] Observar trabalho, conversas, perigos e volta ao portão.
- [ ] Conferir emendas, larguras, revelação e desempenho.

---

## Histórico da etapa 1 · diagnóstico anterior à implementação

15/12/2026 · [Prancha interativa](2026-12-15-atelier10-caminhos-e-viajantes.html) · [Decisões em lote](#lote) · Etapa 1, somente diagnóstico e desenhos. Abra o HTML local por duplo clique. No GitHub, baixe o arquivo para ver os controles.

**O caminho ainda é calculado até o portão. A perda acontece ao devolver o resultado e novamente ao continuar a jornada.** Recomendo recuperar primeiro a sequência ordenada, testar conceitualmente sua ligação com o relevo e só então usar a distância percorrida para distribuir desgaste e horário. Um registro com vinte pontos pode estar completo. É o encontro dos extremos com o mundo que permite decidir.

## Fontes e limites

Revisão estática direta sem revisão independente em [ae9c19d](https://github.com/RaulDuque/SpiritOfMurin/commit/ae9c19d). Apenas o prompt mudou desde [236c712](https://github.com/RaulDuque/SpiritOfMurin/commit/236c712). Comparei [e49c186](https://github.com/RaulDuque/SpiritOfMurin/commit/e49c186) e o [diff de 2b82fc1](https://github.com/RaulDuque/SpiritOfMurin/commit/2b82fc1). Este introduz o limite no gerador e troca o alvo matinal decrescente pelo crescente, além de retirar a condição de trabalho. Já havia limitações de desvio, sinalização e perigo. A origem de cada comportamento requer o histórico do símbolo, sem atribuição geral ao OpenBot.

As [18 respostas A da T14a](../../promptgpt/T14a-decisoes-pendentes.md) prevalecem sobre o questionário. A [auditoria consolidada](../../promptgpt/auditoria-pos-openbot-decisoes.md) orienta a recuperação. Usei a [prancha de 06/12](2026-12-06-t14a-prancha-trilha-do-riacho.html) para os gestos, a paleta, os rastros e os dois cruzamentos. A [Art Bible](../../design/art/art-bible.md), a [aparência aprovada](../../docs/elementos/APARENCIA-APROVADA.md) e os [Ateliês 07](2026-12-12-atelier07-heroi-murim.md), [08](2026-12-14-atelier08-natureza-viva.md) e [09](2026-12-14-atelier09-rochas-jazidas.md) substituem os modelos de referência antigos. O estudo incorpora as rotinas desenhadas das pranchas para o Espadachim B de 48 px, árvores C e rocha C. A bifurcação histórica conserva seus desenhos de época. Juca é estudo da T14a, não reprodução pixel a pixel de JucaArt. O terreno atual é reconstrução da medida e da ausência de trilha no primeiro vau em uma rota longa truncada. O esquema territorial é ilustrativo, sem semente real.

- **1–5.** Primeiro vau ao sul, oeste com retorno viável, no máximo três ramais, três seixos na saída que conduz ao Cais e nome Trilha do Riacho. Encontrei o título na placa e aviso da Galeria. Não localizei aviso equivalente de primeira entrada natural nem nome sobre a linha no mapa. Vincular a descoberta real, sem antecipar o Cais.
- **6–9.** Só Juca, aprendiz de Tomé, cesta de bambu e vara. Assobio, sandálias, interação remapeável e pista única. Cumprir o expediente e proteger o viajante sem conceder proteção ao jogador.
- **10–12.** Picada de um ladrilho, trilha de um e meio e chegada de dois nos três blocos finais como referência. Manter areia, lama, capim tombado, claros de água, leitura das pegadas, coleta e luz vermelha.
- **13–15.** Uma sequência por jornada, contorno local de buracos e descoberta por bloco. Conservar geração, lugares, alterações do jogador e progresso.
- **16–18.** Galeria com destinos distintos e Laboratório vazio. Reservar a ligação terrestre do portão para T16 e a consulta de trajeto, desgaste e vaus para T08j. Nenhuma nova missão, memória geral, multidão ou comércio. Manter Marcas no Curral, demais NPCs, economia e progressão.

## Evidências e intervenção mínima

Referências de código na base acima. A última coluna é para validação posterior autorizada.

| Decisão e restrição | Hoje e causa | Intervenção e consequência | Conferir depois |
|---|---|---|---|
| D01 · A · percurso integral | [FindCreekTrail](../../src/Plains/PlainsGenerator.Trail.cs#L95) reconstrói, mas GetRange guarda o fim. [PlainsGame](../../src/Plains/PlainsGame.cs#L388) usa TakeLast mesmo com uma boa rota antiga. | Eliminar ambos os cortes. Conservar 20 só para o acabamento final. Uma lista maior amplia memória e área visual. | Ordem, curvas e igualdade depois de meditar duas vezes. |
| D02 · R · sair do Cais às 7h | [BuildCreekTrail e UpdateCreekTrail](../../src/Plains/PlainsGame.Trail.cs) criam um Juca e iniciam o índice em zero. A vila captura a chegada pelo último índice. [Layout](../../src/Plains/PlainsGame.Village.Layout.cs#L178) fornece o passeio. | Inverter a meta temporal mantendo o array. Separar partida, trabalho e chegada do passeio de 42 px/s. Evita andar pela praça às 11h. | 7h, 9h30, 11h, 15h, atrasos e mudança de dia. |
| D03 · R · verificar covos e registrar pista | UpdateJucaPresence passa working: false. [Place](../../src/Plains/JucaViajante.cs) e [Draw](../../src/Elements/Vilarejo/JucaArt.cs) ainda têm inclinação, mão baixa e alta e gotas. [JSON](../../assets/data/plains/plains_trilha.json) manda Juca à vila de manhã. | Ligar gesto a chegada segura e atividade. TalkToJuca deve respeitar first_line, next_line, note e chave juca-dos-covos. Texto contextual sem repetir descoberta. | Conversa remapeada, nota antiga, primeiro encontro em cada fase e água na mão. |
| D04 · R · bifurcações | AddCreekTrailBranches exige 24, recebe no máximo 20. Busca em quartos da lista, até oito candidatos por janela, sempre à esquerda, 2–3 passos. Marca a junção. | Selecionar vaus distintos por distância, verificar destino útil e separação, admitir zero a três. Marcar o ombro da saída principal após a escolha, inclusive rumo ao leste. | Sem becos falsos, centro livre, pilha distinta de cascalho. |
| D05 · A · desgaste | [ChunkGround](../../src/Plains/ChunkGround.cs#L119) passa 16 px e 8 no ramal. [DrawGround](../../src/Elements/Vilarejo/TrilhaArt.cs) usa segmentos vizinhos, ruído global e passo de 2 px. | Manter as cores da chegada e variar raio por distância. Pintar células vizinhas apenas no solo permitido. | 1× e 3×, curvas, emenda, chuva, item baixo e trilhas de fauna. |
| D06 · R · placa e poste no vau | SetupTestCreekTrail depende de Gallery. UseCreekTrailSign usa índice 0, hoje o início do sufixo. CreekTrailPost recebe deslocamento fixo de −10, −5. | Validar margem firme para o poste. [UseVillageSign](../../src/Plains/PlainsGame.Village.Layout.cs#L422) conserva GatePixel menos 40 px verticais. [TestMap](../../src/Plains/PlainsGame.TestMap.cs#L497) mantém placa separada. | Atualização de blocos, câmera e Laboratório sem objetos. |
| D07 · R · parar a até seis ladrilhos | UpdateCreekTrail filtra Boar.Threatening e usa distância estritamente menor. Passeio ignora espera e o índice pode avançar várias células por atualização. | Priorizar segurança em todas as fases. Consultar apenas vizinhança ativa e verificar cada segmento antes de avançar. | 191/192/193 px, fila de desvio, ameaça removida e jogador de passagem. |
| D08 · A · recusa antes do gasto | [Interação](../../src/Plains/PlainsGame.Interaction.cs#L190) seleciona um uso. [OnBlade](../../src/Plains/PlainsGame.Combat.cs#L227) resolve um arco depois do início. Não há alvo Juca implícito nesse arco. | Só recusar uma referência ofensiva inequívoca antes dos débitos. Preservar área e animal. Requer decisão separada. | Custos, prática e mensagem por intenção. |
| D09 · A · oeste e primeiro retorno praticável | FindCreekTrail chama NextFordEnd uma vez e procura chão a oeste dentro de um bloco. Penalizar leste não garante o primeiro retorno. | Procurar continuação até o portão antes de escolher o vau. Rejeitar travessia sem saída. | Lago, primeira volta fechada, próxima viável e nenhuma ligação artificial. |

## Rota e recuperação

[SaveGame.Load](../../src/Save/SaveGame.cs) lê principal ou .anterior. SaveData reúne VillageAt, Hour e CreekTrail como pares inteiros. A versão geral do formato não identifica por si a origem de um sufixo. [PlainsGame](../../src/Plains/PlainsGame.cs#L380) posiciona bosque, alcateia, cavernas, escavações, travessias e vila antes da trilha. A condição atual só confere lista não vazia e pares de tamanho dois. Se falha, tenta gerar. [WorldState.SetCreekTrail](../../src/Plains/WorldState.cs#L19) retém a sequência. Gen.SetCreekTrail copia para um conjunto sem ordem. IsCreekTrail inclui ramais, IsTrailBranch e IsTrailCairn consultam conjuntos próprios. [Journey](../../src/Plains/PlainsGame.Journey.cs#L90) serializa a sequência disponível inteira se não vazia. Não encontrei outro teto explícito no fluxo. O risco é consolidar a perda na próxima meditação.

**Busca proposta.** Manter [Village](../../src/Plains/PlainsGenerator.Village.cs), VillageAt e o mínimo de 7.560 px de [plains_vilarejo](../../assets/data/plains/plains_vilarejo.json) em relação às entradas. Meta = TileOfPixel(GatePixel) + Vector2I.Up. O deslocamento do acesso é de um ladrilho. Não confundir com a placa. Nada de trilha pintada da clareira ao vau.

1. Enumerar fins de vau entre a linha após o despertar e a meta, avançando sempre a linha. Corredor atual de um bloco de 16 ladrilhos ao redor do rio ou da coluna do portão. Proponho teto conjunto de 32 candidatos e 65.536 retiradas da fila, inclusive repetições, por planejamento. São orçamentos iniciais sem benchmark. Impedir estouro de coordenadas e rejeitar extremos absurdos antes de alocar.
2. Reutilizar PriorityQueue, passos cardinais, Manhattan e desempate por ordem de inserção. O custo atual soma 1, distância ao curso e penalidade de um bloco a leste. Preferir oeste em terra. Para cada travessia permitida ordenar primeiro pela possibilidade de concluir e pela primeira volta a oeste que leva à meta, depois por custo e ordem. Pré-calcular conectividade reversa da meta no corredor para evitar buscas completas repetidas. Nunca unir por reta.
3. IsTrailGround exclui escavações na busca nova, vila, solo não caminhável, parte funda fora do raso, travessias ampliadas, bosque, alcateia e objetos de BaseFeaturesAt. Revalidar margem, lago, saída de vau, volume do corpo, árvores, bambu, rocha, tocas, acampamento, portais e ocupação dinâmica. Não basta o centro do ladrilho. Preservar [travessias](../../src/Plains/PlainsGenerator.Crossings.cs), [GDD](../../design/gdd/maestria-travessias.md), [Ateliê 04](2026-12-03-atelier04-maestria-travessias.md), Eco e [Sulco](2026-12-05-t12b-segunda-masmorra.md). Não conectar componentes separados da escarpa nem liberar o Fragmento de Ki sem Passo Longo pleno. Falha de busca não cria ponte nem muda a vila.

| Diagnóstico documental | Conduta antes da próxima gravação normal |
|---|---|
| Nova | Primeiro vau seguro com continuação integral. Guardar do vau à meta. |
| Completa, inclusive 20 ou menos | Conferir extremos, vizinhança cardinal, ordem, ausência de laços e âncoras históricas. Conservar mesmo se outro caminho parecer melhor. |
| Sufixo comprovado | Confirmar meta e comparar sequência final com reconstrução histórica compatível. Faltam o vau e o prefixo. Proibir reutilizar o sufixo na busca exceto na junção. Concatenar sem repetir a junção. |
| Ausente ou pré-T14a | Fixar primeiro o Cais conhecido. Planejar fora das intervenções, sem recarimbar lugares. |
| Buraco recente | Manter o traçado. Usar desvio local do viajante. Não classificar a rota como corrupta. |
| Pares inválidos, evidência conflitante ou ligação impossível | Não desenhar ligação insegura. Conservar registro original separado da vista utilizável, suspender a ronda se necessário e avisar antes de substituir qualquer dado. Não persistir automaticamente uma lista vazia. |
| Cópia anterior | Usar todos os fatos daquela cópia, incluindo dia, hora, trabalho, pista, exploração e vila. Nunca completar campos com a principal. |

Exploração ajuda a proteger o conhecido, não prova a origem do caminho. Evitar escrita ao carregar conforme [Ateliê 06](2026-12-03-atelier06-integridade-jornada.md). Após meditar, validar primeiro a sequência já completa, sem novo prefixo. Derivar ramais por semente, rota, terreno de base e desempate estável. Escavações posteriores interrompem o uso, não trocam a escolha. Se a versão do gerador mudar, até nove pares de coordenadas e três índices de junção custariam até 84 bytes de inteiros brutos mais estrutura, versão e JSON. Sem essa extensão, congelar a regra de derivação por versão. Nunca usar rastros de animais como dados da trilha.

## O que muda mesmo sem gravar terreno

- [PlainsWorld.MakeWorldElement](../../src/Plains/PlainsWorld.cs#L439) restringe o tratamento de densidade arbórea na trilha. [Afloramento.Escolher](../../src/Elements/Rocks/Afloramento.cs#L39) encurta o Dente perto dela. [Relva](../../src/Plains/ChunkGround.Relva.cs) reduz detalhes e [Ambient](../../src/Plains/Ambient.cs#L230) encurta tufos. VillageShoulder também evita a máscara ao posicionar o poste da lanterna. Proteger a chegada já conhecida e não reescolher o Cais.
- Não encontrei IsCreekTrail como filtro direto da seleção de recursos em RawFeaturesAt. A dependência inversa é importante, pois IsTrailGround lê objetos de base. Não suprimir spawns, trocar IDs, reabrir cascalho nem recalcular coletas para limpar passagem. Uma faixa mais larga pode encobrir itens sem alterar sua existência. Reservar sinais de escavação e ler fauna sobre o solo. Preservar os 36 minerais e a economia.
- [Mapa](../../src/Plains/PlainsGame.Map.cs#L136) chama DrawCreekTrailMap. O desenho consulta Explored por bloco, percorre só a sequência e não inclui os conjuntos de ramais. [HUD](../../src/Plains/PlainsHud.cs) usa MapView compacto. Manter a mesma filtragem das duas vistas, incluindo eventuais ramais visíveis, sem marcar exploração na recuperação.
- Proposta C usa distância acumulada e mistura contínua de 32 a 48 px, alcançando 64 ao longo dos últimos três blocos de 512 px. Sobre rotas curtas comprimir a transição proporcionalmente. Reservar os últimos 20 para pigmento e desgaste de chegada. Medir a menor distância aos segmentos adjacentes em coordenadas mundiais, unir curvas por mínimo e recortar por água, borda e solo. Toras somente na lama válida, poste fora do centro. Manter a ordem de pintura de [ChunkGround](../../src/Plains/ChunkGround.cs) e do [cache](../../src/Plains/ChunkGround.Bake.cs). BakePad de 40 px comporta raio nominal de 32 com 8 de folga, desde que não haja dupla pintura ou recorte de ornamentos. Um bloco RGBA8 de 592² custaria 1.401.856 bytes sem mipmaps. Reutilizar o existente, sem textura por pose, largura ou horário. Invalidar apenas blocos afetados e vizinhos da emenda antes da exibição.
- Indexar segmentos por bloco. Lista de N pares inteiros e N distâncias float consome cerca de 12N bytes brutos, fora conjuntos, JSON e objetos. Consultas médias constantes por célula, cursor incremental e busca binária só ao retomar. Nenhuma medição de FPS ou memória foi realizada.

## Relógio, trabalho e reencontro

[plains_ambient](../../assets/data/plains/plains_ambient.json) dá 960 s por dia, isto é, 40 s por hora sem pausas. [plains_worldgen](../../assets/data/plains/plains_worldgen.json) usa 32 px e 16 ladrilhos por bloco. Para distância L, a posição longitudinal desejada medida a partir do vau é L × (10 − hora)/3 entre 7 e 10, zero no trabalho e L × (hora − 12)/5 na volta. Limitar ao intervalo e ler os quatro marcos dos dados. A meta não desloca diretamente um corpo visível.

| Exemplo aritmético, sem medição | Distância | 7–10, 120 s | 12–17, 200 s | Chegar às 16h45, 190 s |
|---|---:|---:|---:|---:|
| 240 segmentos | 7.680 px | 64 px/s | 38,4 px/s | 40,42 px/s |
| 400 segmentos | 12.800 px | 106,67 px/s | 64 px/s | 67,37 px/s |

São exemplos de comprimento da trilha, não a distância mínima em linha reta desde o despertar. O limite atual max(1,6, último índice / 16) é em índices/s. Para 240 segmentos admite até 480 px/s na recuperação de atraso. Evitar disparadas. Recomendo planejar a volta para 16h45, com margem, e limitar recuperações ao passo visualmente plausível. A 80 px/s como exemplo de limite, o segundo caso levaria 160 s para subir e chegaria às 11h. Priorizar segurança sobre pontualidade. Nunca correr em linha reta sobre células puladas.

- Antes das 7h, sem presença ou vestígios novos. Às 7h partir do último ponto. Às 9h30, em dia livre, falta 1/6 da rota. Às 11h verificar somente se chegou ao apoio seguro. Às 12h guardar a carga, orientar os pés e retornar mesmo se ainda não alcançou o vau. Às 15h a referência linear atual da volta pretendida é 60%, ou 63,2% com a margem proposta. Às 17h não ocultar em pleno bloqueio. Concluir fisicamente a chegada, retirar de vista no destino e só então liberar a ronda seguinte.
- Uma instância por cena. Em primeira materialização distante, reconstruir pela hora e distância, validar bloqueios conhecidos antes de posicionar. Durante a mesma jornada manter cursor e sentido fora do bloco sem ativar fauna distante. Em meditação ou carga aplicar a mesma cópia e hora, sem emitir passos passados. Ao mudar de dia limpar fila, trava de áudio e marcas quando fora da ronda, sem duplicar quem ainda retorna. Um atraso real não pode ser deduzido só de Hour. Ver escolha 4.
- Manter os dois desenhos de JucaArt. Pés fixos fora da água, flexão de joelho, mão busca a corda, cotovelo recebe peso, cesto sobe um quadro depois. Pausa para observar, gotas breves, baixar e descansar. Ao interromper, recolher o objeto antes de caminhar. Preservar cesto, vara, faixa e corpo de aprendiz. Frases novas para aprovação na [linha do tempo](2026-12-15-atelier10-caminhos-e-viajantes.html#dia). A primeira saudação sobre não perder a água de vista ainda serve. Proponho nota “Juca, aprendiz de Tomé, verifica os covos no primeiro vau e volta ao Cais rio abaixo.” Não duplicar nota antiga. Manter Bindings.F("[use]") e não fixar a tecla.
- Hoje o assobio ocorre na entrada em até 8 ladrilhos com !InCave e mudança de _jucaHeardWhistle, junto do aviso textual. A conversa não o rearma. Exigir superfície ativa, excluir interiores e masmorras, rearmar somente após saída clara do raio, sem repetição por bloco. Place enfileira a cada 14 px, até 12 marcas, e ShowPrints exige Grade("rastreamento") > 0. Após saturar a fila, Count fica par e deixa de alternar o pé. Usar um bit de alternância independente. Não formar uma linha de marcas sobre reposicionamento nem expor pegadas históricas em outra cena.

## Perigo e passagem

A regra aprovada de D07 é proximidade inclusiva de ameaça válida. O estado agressivo determina urgência e sinal visual. Hoje a regra local mais estreita só reconhece javali em Warn, Charge ou Recover. Usar DangerTiles × TileSize e distância ao quadrado inclusiva. 191 e 192 px pedem espera, 193 fica fora para quem se aproxima. Retomar após uma breve estabilidade fora do raio. Não avançar a fila de desvio, trabalhar ou passear enquanto espera.

| Fonte em creatures | Elegibilidade e leitura |
|---|---|
| [Boar](../../src/Creatures/Boar.cs) | Mata e Casca-de-Ferro, CanBeHit exclui Dead. Threatening corresponde aos três estados acima. |
| [Wolf](../../src/Creatures/Wolf.cs) | Cinzento, Negro, Alfa e Alfa Carmesim. Member.Alive, Tell, Lunge e Recover para ameaça ativa. Filhote isolado não é predador adicional. Considerar os adultos da matilha. |
| [Viper](../../src/Creatures/Viper.cs) e [ViperBrain](../../src/Creatures/ViperBrain.cs) | Víbora exposta, excluir Hidden e Dead. Distinguir Basking e Return do alerta Stir, Coiled e bote Strike. A pedra do ninho não é outra víbora. |

Restringir a criaturas da superfície ativa, válidas, na árvore, fora de remoção e mostruário. Não tornar Juca alvo de IA. Não ampliar para cervo, falcão ou criaturas de caverna. Preservar P3 e D18, incluindo investigação futura de perseguição, abrigo e matilha. Trocar a varredura LINQ por consulta local dos blocos ativos, com referências descartadas na saída. Não ativar o mundo todo.

FindTrailDetour usa distância Manhattan ao ladrilho obstruído ≤ 3, não comprimento total de três passos. Hoje a chamada parte de DigOf e materializa um conjunto de escavações. Reutilizar uma consulta local, validar corpo e trecho seguinte também para obstáculos permanentes. Ao liberar, reencontrar o índice após o obstáculo no sentido atual. Na inversão ao meio-dia descartar destino de desvio incompatível e reavaliar do ponto seguro. Sem saída, recuar pelo trecho já percorrido. Substituir a suposição de extremo de _jucaTurnedBack pelo sentido e último apoio seguro. Dar um passo lateral apenas em terra segura livre, sem colisão forçada com o jogador. Sem espaço, esperar.

## D08 · onde a intenção existe

[Player.Offense e Start](../../src/Player/Player.cs#L459) já protegem a vila via OffenseBlocked em [Layout](../../src/Plains/PlainsGame.Village.Layout.cs#L26). O bloqueio é espacial. ChosenTarget serve à interação, enquanto o uso com Ki consulta NearestInteractable. Juca implementa IPlaceUse, não IHittable. Não encontrei uma trava ofensiva em Juca no fluxo de corte. Não reutilizar a seleção de conversa, o cursor ou proximidade como se fossem uma ordem de atacar.

| Seleção → início | Débito → impacto atual | Conduta proposta |
|---|---|---|
| Referência ofensiva explícita a Juca, se o consumidor a tiver | Uma recusa só em OnBlade seria tardia. Start usa SpendVigor, técnicas debitam vigor e Ki e a carga já investe ambos durante a preparação. | Recusar antes de iniciar, inclusive reforço, carga, recarga e prática. Revalidar intenção enfileirada. Uma mensagem, sem custo. |
| Livre, área ou projétil já emitido | O pedido passa pelas regras normais. OnKiShot e UpdateWaves resolvem depois. A entrada posterior de Juca na frente não desfaz gasto. | Manter imunidade e custo normal. Sem cancelamento por proximidade. |
| Animal legítimo ao lado | OnBlade verifica IHittable, CanBeHit e arco. _hitThisSwing evita repetição. WearHandOnce exige contato, PracticeWeapon usa o golpe. StrikeElement trata trabalho e desgaste da ferramenta separadamente. | Manter efeito e cobrança normais uma vez. Não interceptar o animal nem dar imunidade ao jogador. |

## Sequência futura, sem execução

D01/D09 e compatibilidade → D04/D06 → D05 → D02/D03/D07. D08 em commit separado apenas se aprovado. A prancha usa quadros desenhados e esquemas. Revisão de sintaxe e links por leitura estática, sem validação visual em navegador. Não abri saves pessoais, não executei o jogo, testes, simulações, Godot, Painel ou compilação. Nenhuma mudança de produção nesta rodada.

<a id="lote"></a>
## Decisões da etapa 1 · aprovadas na etapa 2

As 18 decisões originais continuam aprovadas. As letras abaixo tratam somente da execução ainda aberta.

1. [Desgaste](2026-12-15-atelier10-caminhos-e-viajantes.html#terra) · A mantém mais capim dentro da faixa, B concentra terra de carga, **C recomendada** mistura 32, 48 e 64 px com centro de 60% e bordas irregulares. C exige consultar segmentos vizinhos, evita degraus. A e B na prancha são extremos de comparação.
2. [Sinais](2026-12-15-atelier10-caminhos-e-viajantes.html#rumo) · **A recomendada** usa poste gasto com corda curta e três seixos claros deslocados para o ombro. B usa pedra local menos clara e amarração discreta. Mesmo custo de desenho, menor contraste no crepúsculo em B.
3. [Juca](2026-12-15-atelier10-caminhos-e-viajantes.html#gestos) · A mantém só as duas poses e corrige texto genérico. **B recomendada** inclui repouso, antecipação e as três falas contextuais da prancha. Mais quadros e condições de diálogo, melhor leitura da rotina.
4. [Atraso e retomada](2026-12-15-atelier10-caminhos-e-viajantes.html#dia) · A reconstrói só pela hora, sem campos, podendo perder atrasos. **B recomendada** mantém retorno seguro após 17h, meta livre de 16h45 e registro opcional de dia, fase, progresso e sentido associado à rota. Maior custo de compatibilidade. Sem dados antigos, usar hora e apoio seguro.
5. [Intenção](2026-12-15-atelier10-caminhos-e-viajantes.html#perigo) · **A recomendada** conserva ação livre quando não há alvo ofensivo explícito e restringe a recusa aos consumidores com referência inequívoca. B adia a alteração de D08 até haver seleção ofensiva formal. Evita risco agora, mantém lacuna futura. Nenhuma opção autoriza alterar gasto global.
6. [Ambiguidade](2026-12-15-atelier10-caminhos-e-viajantes.html#memoria) · **A recomendada** preserva o registro e suspende ligação incerta, deriva ramais com regra estável. B registra também versão e ramais opcionais e oferece recuperação assistida posterior. B reduz variações futuras, exige migração adicional. Ambas proíbem sobrescrever ao carregar.

```text
Ateliê 10 · 1C 2A 3B 4B 5A 6A
Etapa 2 e consolidação autorizadas.
```
