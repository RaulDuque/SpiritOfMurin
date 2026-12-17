# Ateliê 11C · Rastro de cobre

## Encerramento definitivo · 17/12/2026

O criador aprovou a implementação artística e as 12 escolhas abaixo. Revisão estática direta dos 18 arquivos dos commits 78287fb, 1c4e6c6 e 7fe6814, seguida pelo quarto commit de fechamento. Sem revisor independente.

- Coelhos. A fase acumulada sobrevive a uma interrupção de movimento no mesmo estado. A transição para Dash mantém a carga até o primeiro deslocamento. A oclusão não soma respiração e o reaparecimento cancela qualquer resíduo de mergulho. Preservados os cinco tempos, as orelhas independentes e o fio de Ki na suspensão.
- Raposas. A pata de apoio agora recua em relação ao tronco. O movimento vertical de corrida perde amplitude quando o deslocamento cessa. A orientação visual acompanha desvios reais e o farejamento usa avanço efetivo. Mantidos os 12 gestos, o arco de frenagem, a inércia em três pontos e o contraste marfim da Prateada. A seção 14 acompanha a correção das patas.
- Referências. Captura e assistência compartilham busca por ID sem LINQ e ignoram instâncias inválidas ou em descarte. A linha de assistência deixa de seguir coelhos ocultos. O coelho verifica a validade da raposa antes de consultar a caça.
- Integração. Revisados paletas, contornos, escala em pixels, sombras, poeira, caminhos de Galeria, Inspeção, mapa opcional, campanha e carcaças. Nenhum novo cache persistente, ajuste de IA, balanceamento, save, Atlas, PNG ou população inicial do laboratório. As oportunidades de IA ficam em 11G.

Compilação única do fechamento com dotnet build --no-incremental em 9,68 s, 0 erros e os dois avisos anteriores. Compilado e revisado. Validação no jogo aguarda o criador (checklist abaixo). Sem testes, simulações, Godot, jogo ou Painel. A aprovação estética não confirma contato exato das patas, ausência de tremulação, fluidez entre blocos ou desempenho. [Verificações pendentes](../tasks/testes-pendentes.md#ateliê-11c).

## Etapa 2 · implementação em 17/12/2026

**1C · 2B · 3B · 4B · 5C · 6B · 7B · 8B · 9B · 10B · 11B · 12B**. [Comparação em 1× e 3×](2026-12-17-atelier11c-coelhos-raposas.html#14). Direção oficial do projeto.

Rabbit e Fox medem o caminho após MoveAndSlide. O coelho usa ciclos de 34 px na fuga e 16 px nos saltos curtos. A fase do coelho reinicia na troca de estado. CoelhoArt articula coxa, jarrete, apoio, orelhas e focinho. O Lunar recebe reflexo, olho modulado pelo brilho e fio curto durante a suspensão. Hidden recorta a figura durante RabbitDiveSeconds (0,35 s). A até 4 px, aproxima o desenho da toca. Fora desse raio, oculta na posição atual para evitar deslocamento falso pelo limite de tempo.

RaposaArt usa as 12 fases de RaposaFase. EarTurn orienta a escuta. TailFlick conduz a base e dois filtros limitados atrasam meio e ponta. O arco da cauda e o apoio dianteiro usam StateTime durante Brake (0,5 s). Sniff em trânsito conserva caminhada. Feed articula mandíbula. Sem decisão de captura no desenho. Poeira restrita por FaunaAmbiente.Dry a Grass e BushGrass sem chuva relevante. Pegadas e profundidade usam os sistemas existentes.

FaunaPixel reutiliza o plano de 112 × 80 por thread com quatro paletas adicionais. Sem texturas por fase ou histórico de posições. Assistência percorre o grupo existente sem consulta LINQ por desenho e verifica a validade da presa. A Inspeção reutiliza o vetor das 12 fases. Galeria ganhou altura na grade das raposas. Carcaças reaproveitam a anatomia. Atlas mantém matrizes e caminho próprio. Sem edições em cérebros, dados de geração, saves, colisões, PNGs ou recompensas. Fases cosméticas locais podem reiniciar após recriação do nó.

Revisão estática direta, sem revisor independente. Conferência visual parcial da seção 14 no navegador por localhost já encerrado. A coluna final transpõe fórmulas com medidas padrão. Rasterização, luz, sinais de curva, tempos e encontros são ilustrativos. Nenhuma captura do motor. SHA-256 das três edições pessoais idênticos antes e após a compilação.

Antes da revisão de encerramento, uma compilação com dotnet build --no-incremental em 13,07 s. Zero erros. Avisos CS0108 em InventarioCheck.cs:160 e CS0219 em TechCheck.cs:143. Sem testes, simulações, Godot, jogo ou Painel.

Compilado e revisado. Validação no jogo aguarda o criador (checklist abaixo).

- Galeria, seção 5 e Inspeção F → 6 e 10. Conferir quatro exemplares do Atlas, coelhos, 12 poses de ambas as raposas, espelhamento e brilho dia/noite.
- Mapa opcional, ANIMAIS e RAROS. Observar apoio dianteiro, orelhas, ponta atrasada na curva, saída da frenagem e carcaças. Conferir que o laboratório começa vazio.
- Campanha, perto das tocas. Observar fuga próxima e distante, captura, sono, obstáculos, marcas e ausência de poeira sob chuva. Conferir capim, oclusão, colisão e assistência.
- Jornada antiga. Atravessar blocos, voltar e conferir reaparições, preferências, consumo de memória e FPS com vários animais.

## Auditoria histórica anterior à implementação

17/12/2026 · Diagnóstico e direção artística · main ac91e42 · [Prancha](2026-12-17-atelier11c-coelhos-raposas.html) · [Decisões em lote](2026-12-17-atelier11c-coelhos-raposas-decisoes.md)

**Recomendação.** Coelho C, Lunar B e raposa C. O coelho anuncia a fuga com as orelhas e o apoio traseiro. A raposa aproxima o peito do chão e mantém a ponta clara da cauda em equilíbrio. Na freada, o peso muda de lado. Essas pistas precisam funcionar mesmo com o texto oculto.

## Como avaliar

1. Em [Antes e depois](2026-12-17-atelier11c-coelhos-raposas.html#1), escolha a mesma pose para os quatro cartões. Comece a 1×, ative silhueta e só depois passe a 3× ou 4×. Para escolher separadamente, desmarque “Lado a lado” e use os dois seletores de espécie.
2. Na [perseguição](2026-12-17-atelier11c-coelhos-raposas.html#8), desligue Legendas, escolha o desfecho e use Continuar ou as setas. Na [entrada da toca](2026-12-17-atelier11c-coelhos-raposas.html#9), os cinco últimos momentos ocupam o cursor inteiro. A captura tem outro desfecho. A opção distante mostra o caso sem freada.
3. Volte à [régua](2026-12-17-atelier11c-coelhos-raposas.html#12) e confira o porte junto ao Espadachim Negro B de 48 px, Guardião B, cervo e javali. Na [mata](2026-12-17-atelier11c-coelhos-raposas.html#10), alterne entre noite, fogueira, chuva e capim. A borda do Cais é uma montagem de proximidade. Nenhum ponto de geração foi adicionado.

## Procedência

| Fonte | Uso e limite |
|---|---|
| AGENTS.md, CLAUDE.md, design/art/art-bible.md e promptgpt/auditoria-pos-openbot-decisoes.md | Identidade da Planície, papéis das classes de arte, preservação dos sistemas e da área vazia do Laboratório. A etapa é documental. |
| design/gdd/combat-tracking-fauna.md e série fauna-*.md | Raposa, raros e sono são as referências diretas. Cervo, lobo, falcão e faisão contextualizam predadores, alarme e competição. Pato, gafanhoto/louva e víbora/tartaruga delimitam os demais sistemas. |
| [T08d](2026-11-30-t08d-raposa.md) e [T08i](2026-11-30-t08i-raros.md) | A base visual adapta as rotinas JS históricas de [T08d](2026-11-30-t08d-prancha-raposa.html), com paletas atuais e ajustes de morte. Sono, mergulho, carcaça e efeitos do Lunar na base são reconstruções simplificadas. A base não é captura nem reprodução pixel a pixel do C# atual. |
| Relatórios 07, 08, 09, 10, 11A e 11B | A prancha incorpora rotinas e transcrições procedentes da [11B](2026-12-16-atelier11b-fauna-cervos-javalis.html). Herói, árvores, pedras, trilha, lobo, cervo e javali são réguas. Luz, marcas e entrada da toca são ilustrativas. |
| Git anterior à recuperação | 036ebbd introduz a Planície, c32cef6 organiza os elementos, d56b8a3 importa o Atlas, 3ac53ca desenha as raposas, 1059786 liga a caça, d64ada7 introduz o Lunar e 78dd31f integra o sono. Preservar estes caminhos de produção. |
| [Recuperação](2026-12-12-recuperacao-pos-openbot.md) | Nos 76 arquivos locais, a busca pelos identificadores CoelhoArt, RaposaArt, RabbitBrain e FoxBrain não encontrou fonte adicional. O patch tech-artist-fauna-visual trata de FaunaCheck.cs. Essa busca textual não identifica imagens sem metadados. Nenhum anexo privado foi publicado. |
| user-docs/assets/protagonista/player/gpt/Atlas-Rochas-e-Fauna e src/Elements/Fauna/Coelho*Art.cs | A seção 13 lê as matrizes e paletas das quatro classes do Atlas incorporadas ao projeto. Camadas de corpo e orelhas em composição neutra. Nenhum PNG, arquivo de origem ou preferência foi regravado. |

## Coelho · do dado ao desenho

**Fluxo.** PlainsWorld.cs cria Rabbit com BurrowAt e a variação da semente. CreatureLevels.Rabbit aplica progressão e LunarRabbitSettings.Apply ajusta a cópia rara. Rabbit._PhysicsProcess fornece ameaça, clima e relógio a RabbitBrain.Update. Rabbit._Draw delega a CoelhoArt.Draw. A montagem alternativa IModeloDaFauna pinta as matrizes. A toca do mundo vem de ChunkGround.cs e ChunkGround.Marcas.cs → DrawBurrow.

Em assets/data/plains/RabbitTuning.tres, os valores base são vida 1, raio corporal 6 px, pastagem até 44 px, velocidade nominal 22 e disparada 165 px/s. Graze usa 3 × GrazeSpeed durante a parte móvel, com direção determinada pela semente. O temporizador varia de 1,1 a 2 s e a parte móvel termina em 0,8 s restantes. Não supor que todo pulinho dura 0,3 s. A audição do jogador parado, furtivo, andando e ruidoso é 14/26/95/130 px antes dos modificadores. Rabbit.cs compara distância dividida por alcance. A raposa espreitando conta até 24 px e em perseguição até 120 px. O limiar de reação no cérebro é estrito. Chuva e tempo de abrigo continuam em FaunaWeather.

| Estado real | Leitura atual | Refinamento proposto |
|---|---|---|
| Graze | Tronco de 10 × 7 com orelhas baixas e deslocamento vertical quando anda | Cabeça arredondada, paleta em grupos, pequenas mordidas, nariz e respiração. Recolher joelho antes de mover o pé. |
| Alert | 0,35 s de imobilidade, orelhas altas, corpo 2 px mais baixo e 1 px mais largo | A orelha distante reage primeiro. Direcionar olhar, recolher o corpo e plantar a traseira dentro do tempo disponível. |
| Dash1 | Corpo alonga 3 px. Rumo ao meio do percurso | Separar impulso e suspensão. Acaba a menos de 4 px do meio ou após 1,5 s. Se a toca estiver a menos de 24 px, o cérebro pula esta fase e a pausa. |
| Pause | 0,18 s, orelhas em pé, corpo normal | Apoio das dianteiras seguido da recolha traseira. Hesitação e virada só onde já houver pausa ou alteração do vetor. |
| Dash2 | Mesma forma da primeira corrida | Aproximação final. Menos de 4 px ou mais de 2,5 s levam a Hidden. O tempo limite pode ocorrer longe da boca. |
| Hidden | Brain.Visible fica falso. Dive usa 0,35 s para encolher o desenho sobre a toca. Esconderijo de 4,5 s × HideFactor | Recolher orelhas e ocultar em profundidade pela borda. Não deslocar um coelho distante para fingir chegada. Sem novo alvo durante o efeito. |
| ToShelter | Deslocamento comum até a toca, ainda reage a ruído | Saltos pequenos com cabeça baixa. |
| Sleep | Dormindo e SonoArt, corpo recolhido e olhos fechados após acomodação | Orelhas repousadas e peito discreto, sem confusão com Hidden. |
| Dead | A carcaça toma o lugar do corpo vivo | Repouso lateral, sem ciclo respiratório ou Ki ativo. |

[Salto em cinco tempos](2026-12-17-atelier11c-coelhos-raposas.html#3). A futura fase visual deve acumular deslocamento após a resolução de colisões. Separar pelve, joelho, jarrete, ponta e pulso. Durante apoio, compensar o avanço do tronco até o limite anatômico. Alongar o eixo entre quadril e peito só durante o impulso. Reduzir a sombra no ar e pousar com as dianteiras antes de trazer os pés traseiros. Parar o ciclo se a posição efetiva não mudar. A régua HTML ilustra o gesto, sem calibrar deslocamento em execução.

### Lunar e sono

plains_coelho.json e RareVariants.cs definem 2% entre indivíduos elegíveis, por semente e ID, sal 91. A geração forçada fica fora. Audição ×1,5, alerta ×0,6, disparada ×1,3 e fator noturno adicional ×1,15 entre 17h inclusive e 6h exclusive. Brilho de 0,12 ou 0,45. PlainsGame.Rare.cs verifica o Lunar visível a até 80 px para descoberta de 12 XP. Nada disso depende da escolha de acabamento.

plains_fauna.json → sono marca o comum como diurno, 20h30 a 5h30 com variação de 0,6 h, abrigo 9 px mais a tolerância de 1, despertar 6/14/40/80 por ruído e 70 por predador, respiração de 2,2 s. O Lunar permanece ativo. Sem Hour no cenário opcional, o sono do comum pode não ocorrer. [Comparar intensidades](2026-12-17-atelier11c-coelhos-raposas.html#4) com o mesmo gesto e o mesmo fundo. A mantém a pelagem, B destaca o olho e o fio de luz, C acentua o recorte e o rastro curto.

## Raposas · anatomia e comportamento

PlainsWorld.MakeFox → Fox._PhysicsProcess → GatherPrey, FoxBrain.Update, Steer e MoveAndSlide → Fox.PoseOf → RaposaArt.Draw. A seleção começa em FoxBrain.Pick. O corpo de referência em plains_raposa.json usa tronco 14, focinho 4, orelha 4, cauda 11, grossura 4 e perna 5. Vida base 3, raio corporal 8. plains_worldgen.json registra chance de geração 0,015, espaçamento e afastamento inicial de 10 ladrilhos. A Prateada possui sorteio próprio de 5%, sal 2. Não confundir chance de posição com raridade da pelagem.

A Ruiva fica ativa de 5h até antes de 8h30 e de 17h até antes de 20h30. A Prateada também cobre a noite. Hora negativa indica atividade no mostruário. Distâncias de atenção ao jogador 60/90/150/200 px, ×1,3 na Prateada. Fuga se o jogador chega a 85 px, faz barulho no alcance ou avança mais de 14 px desde a observação. Na dormida, metade do alcance. Watch pode durar além de 2,5 s se a distância não superar 70% do alcance. Fuga a 150 px/s, 2,6 s de referência, zigue-zague a cada 0,35 s e 35°, busca de arbusto em 160 px.

### Doze leituras de RaposaFase

| Fase | Origem e limitação atual | Proposta de gesto |
|---|---|---|
| Sentada | Rest, variante conforme EarTurn. A cauda já envolve as patas | Barriga recolhida, peito estreito e respiração alta |
| Escutando | Listen ou Rest com módulo de EarTurn acima de 0,5. Em Listen PoseOf fornece 1 fixo | Uma orelha avança e a oposta acompanha com atraso |
| Deitada | Sleep fora de horário, desenho enrolado | Face no pelo e arco da cauda seguindo o flanco |
| EmPe | Orient e Watch compartilham postura | Focinho alto e peso distribuído, separar atenção de marcha |
| Andando | Return ou Sniff quando se move, passada curta | Apoios alternados, cauda relaxada |
| Espreitando | Stalk, dorso baixo e passada discreta | Peito junto ao chão e focinho no eixo da presa, ponta em equilíbrio |
| Correndo | Chase, corpo comprido e pernas oscilantes | Ciclo de coluna, suspensão curta e impulso traseiro |
| Freando | Brake, patas projetadas e poeira fixa | Dianteiras firmes, garupa alta, arco da cauda e poeira só em seco |
| Farejando | Sniff parado, cabeça baixa compartilhada com alimentação | Nariz em varredura, patas apoiadas fora da toca |
| Fugindo | Flee compartilha o ciclo de corrida | Orelhas para trás e cauda baixa seguindo a mudança de lado |
| Comendo | Feed usa o mesmo eixo de cabeça de Farejando | Mandíbula em pulsos e focinho fixo na presa |
| Morta | Dead e Carcass._Draw, flanco baixo | Patas recolhidas e cauda estendida sem oscilação |

[Cauda](2026-12-17-atelier11c-coelhos-raposas.html#6). RaposaArt.Cauda já usa segmentos, com ângulo de postura e seno na corrida. FoxBrain.TailFlick retorna a zero com taxa 2/s e o nó acompanha a 6/s. Reaproveitar esses sinais. A proposta C mantém a base na coluna e distribui a defasagem pelos pontos intermediários. Na pose sentada, desenhar a ponta visível à frente das patas. Na fuga, armar a curva atrás do quadril. Para o futuro C#, limitar o ângulo e a posição final, eliminar balanço residual e usar poucos pontos de controle fixos. Conferir a silhueta ao espelhar. Evitar qualquer volume de juba ou tórax semelhante ao Guardião.

### Perseguição em doze momentos

1. O coelho pasta fora do abrigo. Fox.Spared protege as tocas forçadas quando spare_start_rabbits está ativo, exceto FoxBurrowTile, a toca reservada à caça em PlainsGenerator.cs.
2. A presa visível deve estar em até 170 px e dentro do território de 220 px. Escuta por 0,9 s.
3. Orientação por 0,6 s e aproximação a 26 px/s.
4. A resposta do coelho depende da ameaça de maior intensidade relativa. Orelhas levantadas também podem indicar o jogador.
5. Compressão dentro do alerta existente. O sinal Running entregue à raposa inclui Alert e Pause.
6. A perseguição começa se a distância for ≤ 54 px ou se a presa já reagiu. Velocidade 150 px/s.
7. A virada ilustrada representa o ajuste ao meio do caminho e a pausa, sem regra nova de esquiva. A perseguição desiste com 3,5 s ou distância ≥ 190 px.
8. Aproximação da toca. O ponto de entrada deve continuar associado a BurrowAt.
9. Presa invisível em Chase. A entrada de 0,35 s é acabamento e não prolonga a vulnerabilidade.
10. Brake dura 0,5 s se a distância à toca for estritamente menor que 48 px. Com 48 ou mais, ou na perda de visão em Stalk, segue para Sniff.
11. Em Sniff, desloca-se a 40 px/s se faltar mais de 6 px e o temporizador estiver abaixo de duas vezes SniffSeconds. A aproximação usa o mesmo relógio de 2,5 s do farejamento.
12. Retorna ao território com descanso de 6 s antes da próxima seleção. A sequência da prancha dedica tempo de observação a cada gesto e não prediz o resultado de uma jornada.

**Captura alternativa confirmada no código.** Em Chase, com presa ainda visível e distância ≤ 8 px, o cérebro sinaliza captura e entra em Feed por 8 s. Fox procura a presa pelo ID, Rabbit.CatchByFox marca CaughtByFox e aplica o golpe. PlainsGame.Combat.cs evita crédito de abate ao jogador e informa a captura nas proximidades. A morte segue PlainsWorld.OnDied, MarkDead e PartsOf. Não representar novo saque ou consumir partes em nome da raposa.

## Superfícies, terreno e persistência

| Local | Evidência e diferença |
|---|---|
| Campanha | PlainsWorld.cs instancia as espécies base e aplica Lunar ou Prateada por dados. Coelho comum e Lunar deixam pele e carne. Raposa deixa pele, carne, dentes e cauda. PlainsGame.Interaction.cs distingue rabbit_lunar e fox_silver ao esfolar. Carcass.cs usa RaposaArt para a raposa e retângulos próprios para o coelho. |
| Galeria | src/Dev/Vitrine.cs reúne subclasses de Rabbit por reflexão, Lunar e ambas as raposas nas 12 fases. Preservar o desenho dos quatro exemplares exclusivos. |
| Inspeção | src/Dev/InspecaoFauna.cs, F → 6, inclui ciclo e faixa com dez poses. Andando e Morta não estão na faixa fixa. InspecaoRaros.cs, F → 10, permite comparar comum e Lunar. Ausência da faixa não significa estado removido. |
| Mapa opcional | PlainsGame.TestMap.cs reúne ANIMAIS congelados, encontro especial de caça com AlwaysActive e RAROS com Lunar garantido. Essa exposição não demonstra chance de geração nem rotina integral. Preservar Laboratório vazio. |
| Atlas | CoelhoMeiaLuaArt, CoelhoOrelhaDeChaArt, CoelhoPataDeMelArt e CoelhoPingoDeNeveArt. Meia Lua não é o Lunar. Não identifiquei classe de raposa exclusiva do Atlas. |
| Marcas e abrigo | FreshTracks._PhysicsProcess e TrackStepper usam 14 px para coelho e 16 para raposa. Landmarks.TrackPrint diferencia FoxPaw. Preservar exame de pegadas, Sentido Selvagem de grau 3 e vínculos da toca. A prancha simplifica as marcas. |

### Arquitetura para uma eventual implementação

Manter as entradas CoelhoArt e RaposaArt, delegando só o desenho. Preservar PixelPainter e avaliar as linhas contíguas de FaunaPixel do 11B. Calcular âncoras em ponto flutuante e arredondar no fim. Espelhar pelos limites das faixas para evitar deslocamento de um pixel. Manter um lado visual estável em movimento vertical sem mudar Facing. Recorte curto, sombra de contato única e nenhuma nova fonte de luz. A chuva deve reduzir poeira. Ocultar patas com capim em primeiro plano, sem duplicar arbustos ou mudar colisões.

Usar campos numéricos por indivíduo, sem listas por pata, busca de vizinhos no desenho ou textura por quadro. Reiniciar fase local na carga de bloco e descartar apenas recursos próprios na saída. Não salvar fases cosméticas. Nenhuma estimativa de ganho sem medição. A prancha usa canvas e não é referência de custo do C#.

## 11G · oportunidades sem implementação

- **Toca distante.** Comparar Hidden por proximidade e por limite de 2,5 s quando há obstáculo. Registrar distância restante e posição do efeito antes de considerar mudanças de navegação.
- **Farejamento curto.** Registrar tempo em trânsito e tempo com nariz no chão. O relógio compartilhado pode consumir o tempo de farejar. Alterá-lo mudaria a duração da rotina.
- **Captura concorrente.** O cérebro entra em Feed antes da confirmação de CatchByFox. Avaliar a retirada da presa por lobo, falcão ou descarregamento no mesmo intervalo. Conferir ID, evento e carcaça antes de sugerir reserva de presa.
- **Escuta.** A pose agora lê EarTurn. Conferir a direção percebida quando a presa vier por trás antes de cogitar mudança sensorial.
- **Custo.** Medir GatherPrey e a varredura de predadores de Rabbit por bloco. Medir o custo residual da procura por ID após a remoção do LINQ em Fox. Só propor índice espacial se houver gargalo medido.

## Limites da primeira etapa

Revisão estática direta sem revisor independente. Conferência visual parcial via HTTP local de resposta única, com visualização de cartões, poses, toca, captura sem legendas e régua. Servidor encerrado. Sem execução de testes, simulações, compilação, jogo, Godot ou Painel. A prancha continua como proposta. Atualização de C#, verificação funcional, desempenho, colisões e continuidade entre blocos aguardam etapas autorizadas.
