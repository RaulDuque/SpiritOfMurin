# Ateliê 11B · Fauna Viva — Cervos e Javalis

## A decisão que o jogador toma a 1×

No Bosque do Orvalho, uma fêmea interrompe a pastagem. As orelhas se voltam primeiro. Um filhote que ficou atrás trota para alcançá-la. Entre os adultos, um macho firma os cascos e abre a galhada na direção de uma possível investida. Ao entardecer, o observador imóvel percebe fios de Ki num dos adultos. No lamaçal, um javali afasta terra com o focinho. Quando ele se prepara para avançar, o peso muda, as cerdas se levantam e o chão recebe a marca do casco. Ao fim da corrida, o jogador precisa perceber se as placas da frente ainda protegem o animal.

Esse é um estudo de leitura. Confira as situações possíveis no código. Use os gestos para revelar o comportamento já existente. A prioridade é conseguir reconhecer espécie, idade, intenção, direção e proteção sem depender de legenda, mantendo os sinais de assistência.

**Execute agora apenas a etapa 1.** Leia a ficha inteira. Entregue auditoria, uma prancha HTML interativa para as duas famílias e decisões em lote. Aguarde autorização antes de editar o jogo. A implementação e o fechamento têm aprovações separadas.

## Preparação e escopo

- Trabalhe em `D:\Progr\SpiritOfMurin`. Leia `AGENTS.md`, `CLAUDE.md` e instruções aplicáveis. Confira status, diff preparado e local, arquivos não rastreados, worktrees e `git fetch origin`. Crie ou retome `atelier/fauna-viva-cervos-javalis` na mesma pasta a partir da main atualizada. Preserve avanços anteriores. Referência histórica [f99796c](https://github.com/RaulDuque/SpiritOfMurin/commit/f99796c19a4a2063523056ad11969fca32cbd9f5), fechamento do Ateliê 11A.
- Preserve as edições pessoais, inclusive, quando presentes, `PainelDeTestes.exe`, `docs/design/murim/README.md` e `docs/design/murim/tecnicas/01-artes-marciais-e-combos-secretos.md`. Confira integridade por hash sem publicar conteúdo pessoal. Se houver conflito, explique antes de mover ou guardar qualquer arquivo.
- Sem clones, novas worktrees, OpenBot, conversas adicionais, agentes, subagentes, alterações globais e force push. Faça revisão estática direta. Não crie nem execute testes ou simulações. Não abra jogo, Godot ou Painel. Na primeira etapa, sem compilação ou execução de geradores que compilem código. Pode abrir manualmente o HTML no navegador para conferência visual.
- Consulte [Art Bible](../../design/art/art-bible.md), T08e, T08i, [Ateliê 05](../../user-docs/relatorios/2026-12-03-atelier05-encontros-isolados.md), [Ateliê 11A](../../user-docs/relatorios/2026-12-16-atelier11a-fauna-lobos.md), as duas pranchas e os relatórios dos Ateliês 04 e 07–10. Leia os trechos relevantes do GDD, da auditoria pós-OpenBot e do índice de tarefas. Identifique decisões substituídas por aprovações posteriores.
- Preserve o Espadachim Negro B de 48 px da sola ao coque, a Natureza Viva C, as rochas C, as jazidas, a Trilha do Riacho, Juca e a alcateia aprovada. O Guardião B e o Alfa Carmesim em Alerta são referências de acabamento, contraste e coerência entre poses. Construa anatomia própria de cada espécie.
- Não invente novas espécies, filhotes de javali, classes de raridade ou poderes. Separe desenho ornamental, variante ativa e peça de exposição. A fauna restante será tratada em outras rodadas.

## Etapa 1 · Auditoria de arte e comportamento

### 1. Do dado ao pixel

Localize os consumidores reais e cite arquivos, métodos e valores efetivos. Registre divergências entre comentário, configuração e código. Leia também quem instancia os animais e aplica substituições de dados por cena.

| Ponto de partida | O que seguir |
|---|---|
| [plains_cervo.json](../../assets/data/plains/plains_cervo.json) e [DeerHerdBrain.cs](../../src/Creatures/DeerHerdBrain.cs) | Composição, adulto raro, mãe e filhote, fases coletivas, guardas, estados, percepção e direção |
| [Deer.cs](../../src/Creatures/Deer.cs) | Criação da manada, PoseOf, direção, postura, KiGlow, descoberta, carcaça, sinal e assistência |
| [CervoArt.cs](../../src/Elements/Fauna/CervoArt.cs) | Corpo, Pernas, ManchasNoDorso, Cauda, Cabeca, Galhada, FiosDeKi, Deitado, Morto, contorno e composição |
| [BoarTuning.tres](../../assets/data/plains/BoarTuning.tres), [plains_javali.json](../../assets/data/plains/plains_javali.json), plains_fauna.json e [RareVariants.cs](../../src/Creatures/RareVariants.cs) | Dados comuns e raros, sorteio, substituições, escala visual e arco frontal |
| [BoarBrain.cs](../../src/Creatures/BoarBrain.cs) e [Boar.cs](../../src/Creatures/Boar.cs) | Estado, direção fixada, deslocamento, Vulnerable, Guarding, resposta direcional a impacto, alerta e marca de assistência |
| [JavaliArt.cs](../../src/Elements/Fauna/JavaliArt.cs) | Draw, Body, Dormindo, Placas, Dust, Glance e Strip. Conferir onde se aplica e se restaura a transformação de escala |
| PlainsWorld, Galeria, Inspeção, cenários opcionais, carcaças, Atlas e rastros | Rastrear qual desenho chega a cada lugar. Distinguir o Javali da Mata e o Casca-de-Ferro dos estudos do Atlas. Confirmar também quais versões de cervos são ativas |

Para cada família produza uma tabela concisa de estado lógico, pose atual, pose proposta, direção real, apoio no solo, começo e fim do sinal, guarda, dano ativo e recuperação. Identifique estados que compartilham o mesmo desenho mesmo tendo intenções diferentes. Mostre o que o Ateliê 05 já resolveu e onde vale reaproveitar diretamente seu código.

**Mapa de variantes.** Mostre fêmea, filhote, macho defensor, macho de cristal e fêmea de cristal, além do Javali da Mata e do Casca-de-Ferro. Faça uma linha separada para cada variante de mostruário encontrada. Informe onde observar cada uma sem prometer sorteio raro. Não altere o acervo para fazê-lo coincidir com a campanha.

### 2. Medidas e proporções

As referências abaixo orientam a leitura e devem ser confirmadas na revisão de trabalho. Não transfira os números da proposta para o balanceamento.

- Cervo na base consultada: corpo 16, perna 9, pescoço 7, cabeça 5, galhada 9, três pontas e fator juvenil 0,62. Raios físicos de 10 px para fêmea, 7 para filhote e 11 para macho. Meça o desenho completo em repouso, pastagem e investida. Diferencie altura da cernelha e altura até a ponta da galhada.
- Javali comum: raio físico de 10 px e raio de contato da investida de 15 px. O Casca-de-Ferro já possui escala visual 1,15. Não reaplique esse fator à anatomia, ao corredor de assistência ou à colisão. Meça o contorno da placa, a altura do ombro e o alcance visual das presas.
- Mostre o herói e os dois animais na mesma linha de chão com escala de pixel idêntica. Identifique largura do tronco, espaço livre sob o ventre, comprimento do pescoço, posição dos cascos e caixa ocupada com e sem contorno. Separe medidas obtidas em código das medidas de um estudo HTML.
- Prepare a composição em silhueta preta, cinza e cor. Cubra as legendas e verifique se as duas famílias continuam reconhecíveis à distância. Na opção de inspeção, sobreponha a origem, o raio físico, a direção e o caminho de avanço sem alterar o desenho.

## 3. Cervos · Elegância e tensão

### Três direções para comparar

**A · Corça do Orvalho.** Recorte leve, focinho estreito, pescoço longo, ventre elevado, pernas separadas, pelagem em massas simples. O menor número de detalhes favorece a leitura entre folhas.

**B · Guardião do Bosque.** Cernelha alta, peito profundo, base do pescoço robusta, galhada expressiva com espaços entre os ramos. O peso se concentra na frente. Preserve o corpo esguio e a elasticidade da passada.

**C · Por papel na manada.** Use a mobilidade de A na fêmea, o porte de B no macho, proporções próprias no filhote e sinais de cristal coerentes com o adulto sorteado. Minha preferência inicial para comparação. Cada alternativa precisa mostrar os mesmos indivíduos, no mesmo instante.

### Anatomia e pelagem

1. Ligue o peito à base do pescoço em diagonal. Eleve discretamente a garupa e deixe a linha abdominal subir antes da coxa. Quebre o antigo bloco retangular com mudança de plano na escápula e no quadril. Preserve o vão sob o ventre.
2. Modele a cabeça em cunha, com testa, ponte do focinho, nariz e mandíbula. Ao pastar, o movimento começa na base do pescoço. O focinho alcança o capim sem atravessar os cascos. Ao perceber algo, as orelhas mudam antes da cabeça se erguer por completo, dentro do tempo disponível.
3. Dê à dianteira um apoio estreito e à traseira um jarrete visível. Diferencie os membros distantes por valor e deslocamento. O casco plantado mantém contato enquanto o tronco passa por cima. Mostre a transição entre recolhimento e extensão na fuga sem deslizar o corpo na tela.
4. Conserve a região clara sob a garganta, a cauda curta e marcas juvenis estáveis. Na fêmea, destaque a atenção pelas orelhas e a base do pescoço. No filhote, focinho curto, cabeça relativamente maior, manchas acompanhando o dorso e passadas mais frequentes. Evite reduzir o mesmo desenho adulto por interpolação.
5. Construa a galhada a partir do crânio. Distinga os ramos dianteiros e traseiros com luz e intervalos negativos. Ao baixar a cabeça, mantenha raiz, pescoço e ponta coerentes entre si. Confira a direção da galhada para cima, para baixo e nas diagonais, inclusive espelhada. Preserve a indicação de mira do Ateliê 05.

### Cervo de Cristal · pose de referência

Compare o **macho firme no instante anterior à investida** e a **fêmea erguendo a cabeça ao entardecer**. Escolha uma pose de identidade para cada adulto. Preserve diferenças anatômicas. RarePick seleciona entre adultos. Confira a origem das marcas na fêmea no desenho atual antes de propor qualquer ramificação nova. Não crie um filhote raro nem transforme a fêmea em defensora.

Use planos de cristal integrados ao corpo, reflexos curtos, duas ou três massas legíveis e fios de Ki discretos. O observador deve reconhecer a raridade sem confundir a silhueta com uma jazida, uma chama, a exclamação de ameaça ou um item coletável. Preserve a paleta existente como primeira referência. Compare o acabamento atual e as propostas com brilho mínimo e máximo.

Na referência, a chance é de 1% por manada elegível. O entardecer começa às 17h e termina às 20h30. A condição de observação usa distância inferior a 420 px e imobilidade, com crescimento do alvo de brilho ao longo de 1,5 s. O valor exibido ainda é suavizado. Separe a iluminação do raio de descoberta de 90 px e da recompensa. Não apresente 1,5 s como garantia de brilho pleno, XP ou captura. Mostre a mesma cena às 16h59, 18h40 e 20h30, seguida do repouso noturno. Não altere horários, sorteio, descoberta, persistência ou recompensas.

### Comportamento da manada

Mostre dois grupos ilustrativos de 7 e 13 indivíduos, conferindo os limites e os 2–3 defensores no gerador. Preserve o alerta transmitido entre membros, a defasagem do filhote ao alcançar a mãe e a escolha de um defensor por vez quando ativa. Use os parâmetros de 90 px e 0,18 s como referências do repasse de alerta, sem sincronizar todos no mesmo quadro. Compare pastar, olhar, caminhar, trotar, repousar, alertar, reunir, fugir, proteger, avisar, investir, recuperar, retirar e retornar. Atribua apenas estados possíveis a cada papel.

Inclua uma composição com o lobo do Ateliê 11A na borda do bosque. Ilustre o que o controlador realmente seleciona durante a caça. Não introduza uma nova perseguição, caminho, predador ou regra de proteção. A apresentação do cervo deve continuar legível sem redesenhar o lobo.

## 4. Javalis · Tração e peso

### Três direções para comparar

**A · Javali do Lamaçal.** Animal compacto de mata. Focinho comprido com disco nasal, corpo em cunha, cerdas escalonadas e pernas curtas visíveis. Manchas de lama ficam perto dos apoios. A cor não deve dissolver o perfil no terreno.

**B · Bastião da Mata.** Ombro alto, pescoço encaixado, cabeça pesada, presas curvas e crista mais pronunciada. A testa conduz a linha das placas. Mantenha o quadril mais estreito e os cascos separados mesmo durante o aviso.

**C · Por variante.** Javali comum com a mobilidade de A e parte da massa frontal de B. Casca-de-Ferro com proteção reconhecível pela testa, bochecha e ombro, mantendo o flanco legível. Compare ambas as variantes nas três propostas sem trocar o tamanho da câmera.

### Forma e expressão

- Ombro mais alto que a garupa. Construa uma massa frontal dominante, uma costela arredondada por planos e uma transição curta para o quadril. Mostre o espaço entre focinho e peito. Evite uma barra horizontal sobre quatro pernas verticais.
- Separe focinho, abertura da boca, presas que partem da mandíbula, testa inclinada e orelhas. O olho fica protegido sob a testa e precisa sobreviver a 1×. Mantenha uma pequena área de fundo entre a ponta da presa e o contorno do rosto, quando a vista permitir.
- Modele a crista seguindo a coluna com grupos de cerdas de comprimentos distintos. Na lateral, deixe uma face iluminada e uma sombra sob a barriga. A cauda tem base fina e ponta curta. Não aplique a juba ou a cauda do lobo ao javali.
- Mostre as patas distantes com contraste suficiente para ler o apoio. Na arrancada as traseiras empurram o chão e o focinho se estabiliza na direção fixada. Na parada o peso chega às dianteiras, o tronco avança e depois assenta. Mantenha o corpo em contato com o solo quando o estado não prevê salto.
- Em Rooting, apresente duas ações com a cabeça baixa lado a lado. O gesto de fuçar tem pequenas varreduras de focinho e apoios relaxados. O aviso de investida firma os ombros, raspa o casco e orienta a cabeça. Preserve o instante do sinal. O gesto ornamental não escava o mapa, revela mineral, dá item ou remove vegetação.
- Separe retorno, procura de abrigo, sono e carcaça. Mostre a respiração durante o sono sem tornar a carcaça semelhante a um animal adormecido. Poeira e lama devem responder à superfície quando houver essa informação disponível, sem criar marcas permanentes.

### Casca-de-Ferro · pose de referência

Escolha como candidata principal **três quartos com o focinho baixo no instante em que a direção trava**. Apresente também o perfil em repouso e o fim da investida. Faça as placas acompanharem a testa, a bochecha e o ombro com sobreposições, bordas gastas e dois planos de luz. Compare uma proteção com aspecto de casca mineral e uma com aspecto de couro enrijecido. Preserve a identidade do material usado pelo Colete Casca-de-Ferro. Sem armadura humana, parafusos decorativos ou cobertura integral que faça o animal parecer protegido por todos os lados.

O arco frontal da referência é de 110° no total, 55° de cada lado da direção real. É independente da proteção normal de Warn e Charge. Em Recover, o comum expõe a frente, enquanto a placa do raro continua protegendo a região frontal nas condições previstas. Em Warn e Charge, estar fora do arco especial não garante por si só que a guarda comum deixou de valer. Leia o fluxo completo em Boar.cs e BoarBrain.TakeHit, inclusive o caso sem origem direcional e a exceção de LaminaThrough. Não altere essa lógica. Mostre uma tabela frente, lateral e costas para comum e raro, com aviso, investida e recuperação, distinguindo guarda, deflexão e abertura. O desenho precisa explicar essa diferença sem pintar um arco permanente no cenário.

Na referência a chance é 2% por surgimento elegível. O javali garantido no lamaçal da Pá Velha é comum. Confira isso no gerador, mostre a exceção no relatório e não transforme o primeiro encontro em encontro raro. Preserve a obtenção da pá, a cadeia de jade, a receita e o couro de Brasa.

## 5. Ritmo, direção e sinais de jogo

Use estas contas como referências teóricas em campo livre. Confira dados carregados, substituições locais e eventos de interrupção. Não anuncie tempos medidos em execução.

| Fase | Macho defensor | Javali comum | Casca-de-Ferro |
|---|---|---|---|
| Aviso | 0,90 s | 0,80 s | Conferir herança do comum |
| Fim do acompanhamento | 0,90 × 0,60 = 0,54 s | 0,80 × 0,55 = 0,44 s | Conferir o mesmo limite |
| Direção fixa antes da saída | 0,36 s | 0,36 s | Confirmar no ajuste raro |
| Avanço nominal livre | 120 px a 200 px/s, 0,60 s | 170 px a 240 px/s, cerca de 0,708 s | Se aplicado 1,10×, 170 px a 264 px/s, cerca de 0,644 s |
| Recuperação base | 1,40 s | 1,00 s | Conferir duração e placas ativas |

Compare o último quadro de acompanhamento, o primeiro fixo, a saída, a metade do avanço, a parada e o primeiro instante realmente livre. Use progresso de distância quando o código o fornecer. Mostre como a animação responde ao encurtamento por obstáculo e à abertura prolongada por eventos reais. Não aplique automaticamente os modificadores de uma espécie à outra. Preserve as condições do Passo Lateral. Uma pose imponente não autoriza contar prática onde a lógica não reconhece guarda.

Apresente perfil e espelho, três quartos para cima e para baixo e direção vertical no aviso. Identifique quais vistas são reais e quais são estudos. Preserve a leitura da galhada, presas e nariz em relação ao vetor lógico. Não altere o rumo físico para corrigir o desenho. Compare a posição da exclamação e do corredor de assistência antes e depois de aplicar a escala do Casca-de-Ferro. Mantenha o sinal acima da maior ponta visível e respeite as preferências do jogador.

## 6. Prancha de aprovação · Na mata e no lamaçal

Entregue `user-docs/relatorios/AAAA-MM-DD-atelier11b-fauna-cervos-javalis.html` e Markdown de mesmo nome-base, com a data real da rodada. Atualize o índice dos relatórios. A página deve funcionar por duplo clique no Windows, em português, sem servidor ou dependência externa. Use pixels inteiros e ampliação nearest. Reaproveite componentes úteis da prancha do Ateliê 11A, sem arrastar anexos desnecessários.

**Primeira tela.** Duas cenas em escala real. À esquerda, manada com o raro no entardecer. À direita, o Casca-de-Ferro em três quartos no lamaçal. Inclua o espadachim em ambas para comparar tamanho. Cada família deve ter seletor independente de Atual, A, B e C. Ao trocar a proposta, mantenha instante, linha dos pés, indivíduo, direção, sombra, câmera e terreno. Permita ampliar cada cena separadamente.

**Controles.** Escalas 1×, 2× e 3×, pausa, avançar e recuar um quadro, reiniciar, vista, fase, ambiente, hora, ocultar nomes, revelar papéis, preto, cinza, cor, brilho, guias de apoio, áreas físicas e assistência. Não faça o tempo avançar quando o observador estiver comparando poses fixas. Use quadros ilustrativos e sequências desenhadas para a prancha. Não execute IA, partida ou simulação de combate.

### Dez recortes para escolher

1. **Quem está ali?** Silhuetas anônimas das duas famílias, originais e propostas. Revelar nomes e procedência sob demanda.
2. **Estrutura.** Ombro, coluna, garupa, joelho, jarrete, cascos, pescoço e cabeça. Compare as proporções dos dois animais no mesmo chão com o herói.
3. **O filhote e a mãe.** Pastagem, atenção, atraso, trote para alcançar, fuga, repouso e carcaça. Diferencie gesto individual e alerta transmitido.
4. **O defensor.** Firme, aviso, direção travada, corrida, contato e recuperação. Mostre como a galhada se projeta para cima e para baixo.
5. **O brilho do bosque.** Macho e fêmea de cristal ao sol, no entardecer e à noite. Mostre uma aproximação do crescimento do brilho com o observador imóvel e a indicação separada de descoberta.
6. **O peso do javali.** Fuçar, raspar o solo, arrancar, frear, retornar e dormir. Compare os apoios e a trajetória do focinho de perfil e em três quartos.
7. **A placa ainda protege?** Comum e raro durante a recuperação com a mesma luz. Botão para revelar o arco real e a tabela de respostas. Não revele a resposta através da legenda antes da escolha.
8. **Duas investidas.** Régua temporal comparando o defensor e os dois javalis. Controle de tempo em segundos e progresso proporcional. Mostre a diferença entre direção livre e travada.
9. **O ambiente.** Bosque com 7 e 13 indivíduos, lobo na margem, lama, relva, rocha, chuva, sombra e Juca perto de um javali. Preserve a reação real de Juca ao javali. Cervos não devem passar a acionar perigo por causa da prancha.
10. **Continuidade.** Campanha, Galeria, Inspeção, cenário opcional, carcaças e Atlas. Mostre como encontrar as variantes raras pelos caminhos de demonstração realmente existentes. Preserve o Laboratório inicialmente vazio.

Para cada recorte marque a procedência como captura existente, desenho original, transcrição de C#, reconstrução ou proposta. Não declare que um desenho HTML é uma captura do Godot. Se o navegador não abrir, registre o limite da revisão estática. A comparação deve caber sem nomes sobrepostos, rolagem horizontal acidental ou pontas cortadas.

## 7. Decisões em lote e parada obrigatória

Entregue um único Markdown com resumo curto, constatações por arquivo, escolhas com letras fixas e um bloco copiável. Dê recomendação, consequência, custo relativo e link à comparação para cada decisão. Permita aprovar cervos e javalis separadamente.

1. Anatomia dos cervos e distribuição entre os papéis.
2. Porte juvenil, manchas, passada e ligação visual com a mãe.
3. Galhada, cristal, efeito na fêmea e poses de referência.
4. Anatomia do javali, presas, cerdas e gesto de fuçar.
5. Casca-de-Ferro, material das placas e pose de referência.
6. Vistas adicionais, diagonais e continuidade do espelhamento.
7. Gestos de antecipação, abertura e permanência da proteção frontal.
8. Luz, sombra, poeira e contraste em cada terreno.
9. Integração com carcaças e pontos de exposição, mantendo originais do Atlas.
10. Eventuais problemas de IA ou balanceamento em seção independente, com opção de preservar as regras atuais e registrar evidências para 11G.

**Pare aqui.** Confira o diff preparado, os links e a procedência. Publique na branch somente prancha, relatório, índice e recursos necessários à apresentação. Confirme SHA remoto, caminho local e links. Informe o que ficou sem validação. Não altere C#, dados de produção, imagens originais, cenas, salvamentos ou testes. Não integre à main. Aguarde decisão do criador.

## Etapa 2 · Somente mediante aprovação

- Implemente exclusivamente escolhas autorizadas. Separe os commits por família e assunto. Preserve a cadeia DeerHerdBrain → Deer.PoseOf → CervoArt. No javali, mantenha a responsabilidade do BoarBrain e os dados do BoarTuning. Se extrair uma pose de apresentação, passe os dados necessários sem duplicar a máquina de estados. Não transforme os dois animais em versões do mesmo esqueleto.
- Preserve a duração das ações, os vetores, os raios, a guarda, a maestria, a assistência, o comportamento de Juca e dos lobos, a chance de raridade, as recompensas, o sono, o deslocamento e a persistência. Não mude os demais animais ou o acervo do Atlas. Sem correções comportamentais não autorizadas.
- Reaproveite estruturas de desenho e âncoras existentes. Evite novas listas por casco ou galhada, busca global por indivíduo a cada quadro, texturas regeneradas por instante e caches sem limite. Confira restauração da transformação do javali antes das marcas de assistência. Considere a manada máxima ao avaliar custo. Não anuncie ganho de desempenho sem medição.
- Atualize a Art Bible, relatório, índice, prancha comparativa e `user-docs/tasks/testes-pendentes.md`. Mostre a proposta aprovada ao lado da implementação transcrita a 1× e 3× nas poses de referência de cada família. Registre o roteiro futuro para os dois raros, cascos, direção, guarda, contato, recuperação, reconhecimento, manadas, sono, carcaças, limites de bloco, retomada e desempenho. Preserve pendências anteriores.
- Faça apenas a compilação final com `dotnet build --no-incremental`. Repita exclusivamente para corrigir erros. Não execute testes, simulações, jogo, Godot ou Painel. Publique na branch e informe SHA, avisos, alterações preservadas, como visualizar e limitações. Aguarde a aprovação estética final.

## Etapa 3 · Fechamento separado

Somente quando eu autorizar, integre à main, publique, confirme que os commits úteis estão em origin/main e então apague apenas a branch temporária integrada local e remota. Preserve tags, upstream e alterações pessoais. Termine na main sem iniciar o Ateliê 11C. Registre aprovação artística e validação em execução separadamente.
