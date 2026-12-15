# Ateliê 11A · Fauna Viva — Lobos da Encosta Cinzenta

## A cena que quero conseguir ler a 1×

Na beira da mata, um lobo negro baixa o focinho. O cinzento para e vira as orelhas. O Alfa levanta o peito para uivar. Quando a alcateia cerca o espadachim, um animal ensaia uma aproximação curta. Outro recolhe o peso sobre as patas traseiras, fixa a direção e salta. Na aterrissagem, as dianteiras absorvem o peso e o peito fica baixo durante a abertura. O jogador consegue apontar quem percebeu sua presença, quem vai saltar e quando a abertura termina.

Essa é uma referência de leitura visual. Confira quais sequências realmente existem antes de representá-las. Nada de forçar uma ordem nova de ações ou alterar o equilíbrio para encaixar a cena.

**Nesta rodada execute somente a etapa 1.** Leia a ficha inteira. Entregue auditoria, prancha HTML interativa, relatório e decisões em lote. Pare antes de editar o jogo. O foco é a alcateia da campanha, incluindo filhotes e Alfa Carmesim. Os outros animais entram apenas para comparação ou contexto.

## Preparação

- Trabalhe em `D:\Progr\SpiritOfMurin`. Leia `AGENTS.md`, `CLAUDE.md` e instruções locais. Confira status, arquivos preparados, alterações pessoais, worktrees e `git fetch origin`. Base histórica [8f62493](https://github.com/RaulDuque/SpiritOfMurin/commit/8f624937d57263aa58023ad7e0221728042b061f), encerramento do Ateliê 10. Crie ou retome `atelier/fauna-viva-lobos` na mesma pasta, usando a main atualizada e preservando qualquer trabalho anterior.
- Preserve, inclusive por hash, arquivos pessoais presentes como `PainelDeTestes.exe`, `docs/design/murim/README.md` e `docs/design/murim/tecnicas/01-artes-marciais-e-combos-secretos.md`. Se a troca de branch conflitar com edições, explique os arquivos envolvidos antes de mover ou guardar qualquer coisa.
- Sem worktrees, clones, OpenBot, chats adicionais, agentes, subagentes, alterações globais ou force push. Faça revisão estática direta. Não crie nem execute testes ou simulações. Não abra jogo, Godot ou Painel. Na etapa 1 não compile nem rode geradores que compilem código. Pode abrir a prancha no navegador para conferência visual manual.
- Consulte a Art Bible, a T08f, a auditoria pós-OpenBot, [o relatório do Ateliê 05](../../user-docs/relatorios/2026-12-03-atelier05-encontros-isolados.md), sua prancha e os relatórios finais dos Ateliês 07 a 10. O protagonista de referência é o Espadachim Negro B de 48 px da sola ao coque, com os pés na mesma linha de apoio. Conserve a Natureza Viva C, rochas C e Trilha do Riacho aprovadas.

## Etapa 1 · Descobrir o que o jogo já comunica

### 1. Siga uma alcateia real

| Fonte | O que conferir |
|---|---|
| [plains_lobo.json](../../assets/data/plains/plains_lobo.json) | Forma, portes, velocidades, horários, percepção, sinais, filhotes, caça, retirada e raridade. Separar valores ativos de valores padrão |
| [WolfPackBrain.cs](../../src/Creatures/WolfPackBrain.cs) | WolfSettings, membros, fases da matilha, escolha de quem avança, ameaça, território, alimentação e regras de retorno |
| [Wolf.cs](../../src/Creatures/Wolf.cs) | Criação e remoção de membros, WolfPack, Drive, Steer, Pose, PoseOf, direção real, posição, velocidade, colisão, abertura extra, carcaças e desenho de assistência |
| [LoboArt.cs](../../src/Elements/Fauna/LoboArt.cs) | LoboPapel, LoboPelagem, LoboFase, LoboPose, LoboForma, PesoDe, Corpo, Ombros, Pernas, Cauda, Orelhas, cabeça, repouso, morte, contorno e Flush |
| [PlainsGame.Trail.cs](../../src/Plains/PlainsGame.Trail.cs) | Juca reconhece lobo adulto atingível. Filhotes não acionam essa condição. Preservar o limite de seis ladrilhos |
| Localizar PlainsWorld, AmeacaArt, LoboDoAtlas, Inspeção, Galeria, mapa de testes e rastros | Qual representação aparece em cada lugar, origem da sombra, espelhamento, seleção de pose e visibilidade dos sinais |

Registre o caminho exato de cada exemplar, do dado até a tela. Localize também qualquer recurso PNG ou alternativa que ainda participe do desenho. Compare a campanha, Galeria, Inspeção e cenário opcional de teste. Os cinco lobos do Atlas eram exclusivos da Galeria no Ateliê 05. Confirme se isso continua válido. Exiba-os como referência independente, com identificação de origem. Não transforme estudos da Galeria em espécies da campanha.

Produza uma tabela de estados com condição de entrada, pose selecionada, progresso, direção de arte, direção lógica, sinal, dano ativo, abertura e condição de saída. Aponte o que está pronto, o que perdeu leitura e o que realmente precisa de correção. Inclua sinais visuais do Ateliê 05 que já funcionam.

### 2. Separar porte, anatomia e colisão

A base consultada traz corpo 16, focinho 4, orelha 4, cauda 9, perna 7, Alfa 1,25 e filhote 0,60. São parâmetros de forma. Meça também o envelope efetivamente ocupado, incluindo focinho e cauda, com e sem contorno. A referência de raios físicos é 9 px no comum, 12 no Alfa e 6 no filhote. Confira todos no código atual.

O aumento de 15–20% imaginado originalmente para os Alfas precisa ser avaliado à luz da escala de 1,25 já existente. **Não multiplique o Alfa por um segundo fator de tamanho.** Experimente primeiro redistribuir o volume para peito, cernelha e crista. Compare a posição dos pés, o espaço ocupado e a região efetiva do contato no jogo. Não estique a imagem pronta.

Mostre o original e duas propostas com a mesma câmera, apoio, pose, instante e paleta inicial.

- **A · Caçador da encosta.** Corpo atlético, ventre alto, separação clara das patas, juba contida, cauda pesada e focinho longo. A leitura depende do espaço entre as formas.
- **B · Guardião da alcateia.** Mesmo esqueleto de referência, tórax profundo, ombros fortes, pelo em camadas e perfil mais imponente. Preserve o espaço sob o ventre. Evite o aspecto de felino, urso ou cão de cauda enrolada.
- **C · Por papel.** Minha recomendação para a prancha é usar as linhas de A nos adultos comuns, o peso de B no Alfa, uma crista própria no Carmesim e proporções juvenis nos filhotes. Mostre uma fileira em preto antes de revelar os nomes.

### 3. Direção artística por região do corpo

- **Tórax e ventre.** Estude somar 2–3 px abaixo do peito e elevar o ventre 1–2 px antes da coxa, comparando com o que o código já aplica. Só acrescente o que faltar. Quebre o dorso reto com cernelha, lombar discreta e queda da garupa. A coluna acompanha a passada sem dobrar como borracha.
- **Cabeça.** Diferencie testa, ponte do focinho, nariz e mandíbula. Orelhas triangulares com inclinação distinta em repouso, atenção e esforço. Um olho legível a 1×. Dê profundidade à face distante sem duplicar o perfil em vistas laterais.
- **Juba.** Desenhe grupos de pelo seguindo nuca, escápula e peito. Pontas assimétricas com massas claras e escuras. Evite um pente uniforme, linhas de ruído ou coroa de espinhos em todos os papéis.
- **Patas.** Indique escápula, cotovelo, pulso e apoio nas dianteiras. Nas traseiras, mostre coxa, joelho avançado, jarrete recuado e apoio. Separe as patas distantes pelo valor. Na caminhada, mantenha um pé de apoio estável enquanto o corpo avança. Na corrida, alterne extensão e recolhimento. Não crie deslocamento físico adicional.
- **Cauda.** Base ligada à garupa, centro espesso e ponta afunilada. Descida suave em alerta e cerco. Na mudança de direção a ponta responde depois do quadril. Evite a linha rígida horizontal e a repetição idêntica em todos os membros.
- **Uivo.** Compare o desenho atual com inclinação de 45°–60° para cima, mandíbula separada por uma linha escura, garganta contínua e peito elevado. Não vire a cabeça em ângulo reto. O fim do gesto devolve o peso ao eixo das patas.
- **Pelo e luz.** Trabalhe na grade nativa, sem interpolação. Comece com sombra, tom local e planos de luz. Use acentos pequenos no alto do dorso e na face em fundo escuro. Preserve a sombra de contato na base e separe visualmente o lobo do chão durante o salto. Confira a projeção existente para evitar sombra duplicada.

### 4. Identidade por exemplar

| Exemplar | Direção de estudo | Critério a 1× |
|---|---|---|
| Negro | Grafite frio, nuca recortada, olho âmbar e luz curta no dorso | Reconhecer focinho, peito e cauda na lama às 19h30 |
| Cinzento | Manto sobre a coluna, garganta clara e massas de cinza com bordas irregulares | Preservar o volume em terreno claro sem perder as patas |
| Alfa | Crista larga nos ombros, peitoral fundo, cabeça firme e eventual cicatriz clara curta | Distinguir do adulto comum em preto sem depender da escala |
| Alfa Carmesim | Acentos carmim nas pontas da juba e da cauda, crista recortada, olhos e presas com acento discreto no aviso | Reconhecer com cor desligada e sem esconder o sinal de ameaça |
| Filhote | Focinho mais curto, orelhas e cabeça proporcionalmente maiores, membros curtos, trote leve | Reconhecer a idade sem confundir com um adulto distante |

Compare a marcação existente do Carmesim com uma alternativa de pelo em brasa. Uma opção de pontas cristalinas pode aparecer como estudo separado. Sem fumaça permanente, partículas em cada membro ou efeitos que pareçam dano real. Não crie um novo nível de raridade. Preserve as combinações realmente geradas de papel, pelagem e condição rara.

## 5. Movimento e intenção

Use o tempo real da fase para orientar os quadros da prancha. Não rode o cérebro da alcateia. Monte ilustrações com base na leitura do código e identifique qualquer aproximação. Confira os parâmetros novamente no momento da execução.

| Momento | O que deve aparecer |
|---|---|
| Descanso e despertar | Patas recolhidas, peso no chão, respiração baixa, primeiro movimento das orelhas. Diferenciar de carcaça |
| Patrulha e farejo | Focinho perto do chão, transferência entre apoios. Compare Sniff em movimento e parado |
| Alerta e uivo | Pausa perceptível, cabeça sobe, orelhas orientadas. Referências de 0,7 s e 1,2 s |
| Perseguição e cerco | Comparar correr em frente, orbitar olhando para o alvo e ficar parado. Não fazer a passada parecer marcha para trás acidental |
| Finta | Aproximação curta e recuo. Referências de 26 px e 0,6 s. Diferenciar pelo peso e pelos apoios sem disparar um falso aviso de bote |
| Aviso real | Mostrar início, último instante de acompanhamento, direção fixada e saída. Conservar a marca de ameaça e o corredor de assistência |
| Bote | Impulsão pelas traseiras, extensão em voo, dianteiras preparando contato e absorção do peso. Acompanhar a distância realmente percorrida |
| Recuperação | Cotovelos flexionados e peito baixo. Manter a leitura de vulnerabilidade até terminar a abertura real, inclusive quando prolongada |
| Recuo, cobertura e retorno | A direção da cabeça e o apoio deixam claro quando há retirada. Identificar o Alfa cobrindo a alcateia onde a regra permitir |
| Alimentação | Separar correr até o alimento de parar para comer. Conferir poses, sombra e carcaça sem recursos duplicados |
| Filhote e morte | Exibir só fases disponíveis. Preservar as diferenças entre repouso, afastamento, morte e registro persistido |

Na referência de 8f62493, Wolf.PoseOf leva Feint à mesma fase Cercando usada pelo cerco em movimento. Investigue se a prancha consegue distinguir os dois. Caso falte informação, proponha repassar um indicador de apresentação derivado do estado existente, sem criar uma segunda máquina de comportamento. Mostre também como distinguir Cover de alerta normal sem anunciar uma ação inexistente.

O aviso de 0,55 s acompanha o alvo por 70% do intervalo. A transição teórica acontece aos 0,385 s e restam 0,165 s com direção fixa. O bote nominal de 84 px a 230 px/s dura cerca de 0,365 s em espaço livre. Confira AterrissagemBote em 0,75 do progresso e a recuperação de 0,9 s com possível acréscimo de 0,6 s no aparo. Compare um bote livre e um interrompido. Não confunda início da pose de pouso com fim do dano. A fonte de verdade é a lógica ativa, inclusive tempo extra e deslocamento bloqueado.

A arte usa Lado e mantém orientação horizontal com uma zona morta em torno de X zero. Mostre o que acontece com deslocamento vertical, diagonal e espelhado, inclusive quando a mira está travada. Compare o perfil atual com um estudo de três quartos para cima e para baixo. Não anuncie oito desenhos exclusivos se houver apenas espelhamento. Não altere direção lógica, mira, diagonal do jogador ou movimento para acomodar a arte.

## 6. Alcateia, território e trilha

- Desenhe uma composição de cinco membros e outra de nove com o herói ao centro. Confira no gerador se os filhotes entram nessa contagem. Mostre separação visual dos corredores, qual membro foi escolhido e como o restante ocupa o espaço. A configuração atual de um atacante por vez e a preferência do Alfa a cada terceira seleção precisam ser explicadas com as condições efetivas de elegibilidade.
- Compare os sinais percebidos para quem está parado, andando furtivamente, caminhando e fazendo barulho. Leia os modificadores de repouso e noite. Não crie anéis de detecção visíveis na campanha. Use guias apenas na prancha técnica.
- Diferencie a janela de caça de 18h a 6h da regra noturna de 19h30 a 5h30. Explique o que varia dentro e fora do território e as condições de retirada. Mostre lado a lado o mesmo grupo às 18h40 e às 19h30. Não trate todo encontro noturno como confronto sem recuo.
- Mostre a relação com presas, alimentação, proteção do grupo, retorno e filhotes perto da toca. Verifique o efeito de HasPups em BiteDamage antes de interpretar pup_damage_mult. Não transforme esse multiplicador em nova ação de um filhote.
- Inclua Juca dos Covos na Trilha do Riacho. Represente um adulto elegível no limite dos seis ladrilhos e, separadamente, um filhote no mesmo ponto. Preserve a exceção do Ateliê 10, os rastros de sandália e as pegadas do lobo. Compare o recorte com e sem Rastreamento, conforme as regras reais.
- Audite riscos de sobreposição, oscilações junto a obstáculos, mudanças de direção, passagem entre blocos e reentrada após meditação. Classifique cada caso como observação estática, hipótese ou limitação já documentada. Proponha correções de IA em bloco separado se necessário. Esta ficha não autoriza mudança automática de regras.

## 7. Prancha HTML e relatório de aprovação

Entregue `user-docs/relatorios/AAAA-MM-DD-atelier11a-fauna-lobos.html` e o Markdown de mesmo nome-base com a data da rodada. Atualize o índice de relatórios. Abra localmente por duplo clique no Windows, sem servidor ou dependências externas. Reaproveite componentes das pranchas existentes e consulte o gerador de encontros do Ateliê 05 por leitura. Não compile o gerador nesta rodada.

**Primeira tela.** Na escala do jogo, o espadachim, o lobo negro e o Alfa em uma curva da trilha, com mata atrás e uma área de chão livre. Alterne atual, A, B e C sem mover os pés, a câmera, a luz ou o instante. Uma segunda vista coloca as alternativas lado a lado. Nomes desligáveis e legendas fora do cenário. Disponibilize uma escolha às cegas com revelação posterior.

Inclua oito recortes navegáveis:

1. **Quem está na trilha?** Catálogo das variantes da campanha, filhotes e referências do Atlas em uma seção própria. Compare a 1× e em preto.
2. **Anatomia.** Sobreposição opcional das linhas do dorso, peito, quadril, cotovelo, jarrete, mandíbula e apoios. Indique medidas do desenho atual e das propostas.
3. **Passada.** Repouso, farejo, marcha, corrida e recuo com uma linha de chão e seleção de quadro. Mostrar perfil espelhado e deslocamentos diagonais e verticais.
4. **Qual deles salta?** Finta e aviso verdadeiro em sincronia. Uma régua mostra a direção fixa, o deslocamento, o impacto e a abertura. Compare recuperação comum e estendida.
5. **Alfa e Carmesim.** Uivo, crista, perfil em preto, cor desligada, marca de ameaça ligada e desligada apenas na prancha. Incluir o estudo de cicatriz e o de pelo em brasa.
6. **A alcateia.** Cinco e nove membros, filhotes, toca, cerco e recuo. Mostrar a leitura com e sem guias técnicas.
7. **O ambiente.** Relva, lama, sombra de pinheiro, rochas, margem e luz de fogueira. Dia, 18h40, 19h30 e chuva. Preservar os avisos de jogo sobre o terreno.
8. **Continuidade.** Juca e os rastros, diferença entre adulto e filhote, descanso e carcaça, estado ao voltar para o bloco. Identificar o que de fato é salvo.

Controles de 1×, 2× e 3× com pixels inteiros, pausa, avançar e voltar um quadro, reiniciar no mesmo instante, direção, espécie ou papel, fase, silhueta, tons de cinza, esconder nomes, pivôs e área física. Use sequências desenhadas, com fase ilustrativa selecionável, sem executar simulação do jogo. Dimensione as células pelo maior desenho ou legenda. Identifique captura original, matriz, transcrição de C#, montagem e proposta nova. Se não for possível abrir o HTML, informe a limitação. Não confunda a prancha com a aparência em execução.

### Decisões em lote

Reúna no relatório as questões que ainda precisam da minha escolha. Para cada uma inclua letras estáveis, recomendação, consequência, custo aproximado e link para a comparação. Termine com um bloco de respostas copiável.

1. Perfil A, B ou C por papel e medidas finais de tórax e ventre.
2. Juba, cauda, cicatriz do Alfa e acabamento do Carmesim.
3. Proporção do filhote, pelagem do negro e do cinzento.
4. Perfil espelhado ou vistas adicionais de três quartos e escopo das direções.
5. Gestos que distinguem finta, cerco, cobertura e recuperação.
6. Contraste, sombra e intensidade dos acentos de luz.
7. Escopo de integração entre campanha, mostruários e Atlas, com custo visual e técnico.
8. Qualquer alteração comportamental comprovadamente necessária, em decisão independente com opção de manter as regras atuais.

**Fim da etapa 1.** Faça revisão estática direta dos arquivos preparados, links e procedência. Publique apenas a prancha, recursos necessários à apresentação, relatório e índice na branch da tarefa. Confira o SHA remoto. Entregue caminho local, URLs, decisões e limitações. Não altere C#, recursos de produção, dados ou saves. Não integre à main. Aguarde minha resposta.

## Etapa 2 · Somente depois da aprovação

- Implemente as escolhas liberadas. Reaproveite a cadeia WolfPackBrain → Wolf.PoseOf → LoboArt.Draw. Preserve o uso de LoboForma, LoboPose, progresso, lado e marca. Derive ajustes de pose dos estados ativos. Evite relógios concorrentes, espelhamento que desloque um pixel e alterações de posição física no desenho.
- Mantenha sensibilidade, velocidade, alcance, colisão, janelas de ação, dano, vida, raridade, quantidades, espólios, maestria, custos, horários, preferência de alvo e as regras de filhotes. Wolf.Guarding está falso na base consultada. Não conceda prática do Passo Lateral só por mudar uma pose. Não crie efeitos que anunciem uma guarda inexistente.
- Reavalie recomendações históricas de desempenho antes de aplicá-las. Confira o que já existe em Steer, a zona morta, a remoção de Died, a atualização dos membros, o descarte de carcaças e os buffers de LoboArt. Separe trabalho por quadro de busca eventual. Evite alocações recorrentes, buscas globais, listas por pata, texturas por instante e cache sem limite. Não afirme ganho de FPS sem medição.
- Preserve a Trilha do Riacho, Juca, herói, vegetação, rochas, minerais, saves, cenários opcionais e Laboratório vazio. Não altere outras famílias de fauna. Se a Galeria precisar de espaço, adapte somente as fileiras atingidas e mantenha os desenhos comparáveis.
- Faça commits por assunto. Atualize Art Bible, relatório, índice e prancha de comparação. Registre em `user-docs/tasks/testes-pendentes.md` o roteiro futuro de espelhamento, mira, abertura estendida, grupos, toque nas bordas de bloco, Juca, filhotes, saves e desempenho. Diferencie revisão estática de validação em execução.
- Faça somente a compilação final com `dotnet build --no-incremental`. Repita exclusivamente para corrigir erros. Sem testes, simulações, jogo, Godot ou Painel. Publique na branch e aguarde aprovação estética final. Informe avisos, commits e onde encontrar cada variante sem prometer que a rara aparecerá em uma jornada específica.

## Etapa 3 · Fechamento autorizado separadamente

Depois da minha autorização, integre à main, publique sem force push e confirme que todos os commits úteis constam em origin/main. Só então remova a branch temporária integrada local e remota. Preserve tags, upstream e edições pessoais. Termine na main sem iniciar o Ateliê 11B.
