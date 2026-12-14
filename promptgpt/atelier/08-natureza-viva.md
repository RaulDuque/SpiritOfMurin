# Ateliê 08 · Natureza viva na Planície

## Ordem de execução para Codex ou Claude Code

Atue como diretor de arte e programador de pixel art em Godot 4.7.2 e C#. Leia este arquivo inteiro. **Nesta primeira rodada entregue auditoria, prancha HTML interativa e decisões em lote. Pare para aprovação antes de editar o jogo.** As seções de implementação orientam a viabilidade dos desenhos e só entram em vigor depois da autorização do criador.

Quero reconhecer a margem do riacho pela curva dos salgueiros e pelo capim inclinado, encontrar uma passagem entre os pinheiros sem olhar o minimapa e continuar vendo os pés do Espadachim Negro quando ele cruza uma moita. O jogador deve reconhecer uma espécie, perceber o que pode colher e entender o que o vento está fazendo mesmo com os nomes desligados.

O Espadachim Negro B de 48 px do Ateliê 07 é a referência de escala. Use o traje de lapela em Y, aba alongada e fita escarlate. Meça da sola ao coque, sem contorno e sem chapéu. Fixe os pés na mesma coordenada ao alternar versões. Mantenha o desenho aprovado do protagonista.

## 1. Preparação e limites

- Trabalhe em `D:\Progr\SpiritOfMurin`. Leia `AGENTS.md`, `CLAUDE.md`, instruções dos diretórios aplicáveis, `design/art/art-bible.md` (incluindo 6.5 e 6.6), `promptgpt/auditoria-pos-openbot-decisoes.md`, o relatório final do Ateliê 07 e o índice de tarefas. Consulte a ficha de recursos T05 e os dados de clima e ambientes.
- Confira status, alterações preparadas e locais, arquivos pessoais, branch, worktrees e `git fetch origin`. Crie ou retome `atelier/natureza-viva` na mesma pasta a partir da main atualizada, preservando avanços da tarefa. Evite incluir edições pessoais na entrega. Se houver conflito explique quais arquivos antes de mover ou guardar trabalho. Não crie cópias, clones, worktrees, agentes, sessões ou chats adicionais. Sem OpenBot.
- Primeiro ciclo limitado a documentos e recursos próprios da prancha. Não altere C#, cenas, dados do jogo, importações, preferências, mapas, saves ou ferramentas de produção. Sem compilação, testes, simulações, jogo, editor Godot ou Painel. A abertura da prancha em navegador para conferência visual manual é permitida. Se indisponível, registre o limite da revisão estática.
- Escopo artístico de pinheiros, salgueiros, árvores do bosque, bambus, arbustos, capim e transições visuais do solo junto à vegetação. Rochas, minérios, jazidas, animais, construções, trilhas e personagens entram como referências de escala ou legibilidade. Preserve seus desenhos, regras e posicionamento. Não antecipe as correções de Juca, da Trilha do Riacho ou da distribuição mineral.
- Não invente serviços, itens, coleta, efeitos de combate, estações do ano ou novas espécies jogáveis. Separe propostas de variação estética das espécies e variantes realmente cadastradas. Não mude o estilo inicial da natureza nem vincule a troca de estilo à escolha do herói.

## 2. Auditoria que deve orientar a prancha

Identifique a revisão de partida. Siga cada família desde o JSON e registro de arte até a chamada que desenha no mundo. Procure os consumidores na campanha, prólogo, Galeria, Inspeção e cenários opcionais. Registre diferenças reais entre eles. Nomes de arquivo são pontos de partida. Confira a implementação atual e não conclua pelo comentário de cabeçalho.

| Ponto de leitura | O que descobrir antes de redesenhar |
|---|---|
| `src/Elements/Flora/PinheiroArt.cs` | Como PinheiroVolume e o sprite se alternam, onde ficam Notches, Stump, pé, queda e a cota compartilhada de VolumeKit |
| `SalgueiroArt.cs`, `FloraCodigo.cs` na mesma pasta | Qual caminho usa a copa procedural, qual usa o sprite e quais campos de look ainda influenciam cada um |
| `ArvoreDoBosqueArt.cs` e `ArvoreDoBosqueDezArt.cs` | Como as famílias, variantes, escalas e tocos são escolhidos. Verificar também quais só aparecem em mostruários |
| `BambuArt.cs` | Stalk, Falling, Stub, look.stalks, sinal do corte, dados de 2 a 4 colmos e caminho do Vale sem definição |
| `ArbustoArt.cs` | ArbustoVolume, reação ao corpo, frutos ausentes após coleta e diferenças entre flor, fruto e folhagem |
| `src/Plains/PlainsGame.cs`, `src/Plains/SceneLight.cs` | Relógio de vento, mudança de clima, luz, fogueiras, blocos carregados e restauração do trabalho já realizado |
| Localize `WorldElement`, `ElementPose`, `NaturezaRaster`, `PlainsShadows`, `Wind` e o desenho do solo | Separar posição física, âncora visual, oscilação, inclinação, projeção, sombra de contato, cache e descarte |
| `assets/data/elements/` e `assets/art/natureza/` | Conferir IDs, pivôs, variantes, texturas sem sombra pintada, recursos efetivamente usados e origem das artes |

Compare também os commits [4019162](https://github.com/RaulDuque/SpiritOfMurin/commit/4019162), [598d025](https://github.com/RaulDuque/SpiritOfMurin/commit/598d025) e [ae7d023](https://github.com/RaulDuque/SpiritOfMurin/commit/ae7d023). Reaproveite os melhores contornos, massas, cores e soluções técnicas. Evite restaurar commits inteiros ou tomar a versão mais recente como vencedora automática. Consulte anexos recuperados de natureza somente se estiverem disponíveis e forem pertinentes. Preserve os originais e não publique material privado ou sem origem confirmada.

Para cada família produza uma linha com ID, onde aparece, caminho de desenho ativo, recurso, símbolo C#, luz, estados, dimensões visíveis em repouso, ponto dos pés, colisão, o que preservar e o problema observado. Classifique a evidência em leitura do código, arte original, reconstrução ou proposta. Se uma medida não puder ser aferida, registre isso. Mostre pelo menos um caso em que o caminho atual já resolve bem um problema.

## 3. Linguagem visual

A Planície precisa parecer habitada e percorrível. Use os princípios da Art Bible de natureza vertical em camadas, margens que enquadram a vista e centros de circulação abertos. Busque o ritmo das pinturas de montanha e água na alternância entre massas de copa e espaços vazios. O vermelho da fita e o da lanterna do Cais têm função de orientação. Restrinja outros acentos saturados a sinais de jogo que já existem.

1. Comece por silhuetas pretas em escala real. Um pinheiro deve se distinguir de um salgueiro pelo perfil, e uma moita de um bloco de pedra pelo recorte da base e dos ramos. Compare vizinhos da mesma família em sequência para detectar cópias perceptíveis.
2. Construa a copa com três massas principais de valor, do fundo frio e recolhido até os pequenos planos que recebem luz. Mostre aberturas com galhos visíveis. Use poucos grupos de pixels na borda iluminada. Evite ruído de um pixel distribuído uniformemente.
3. Trate o tronco como volume. Faça o afunilamento mudar nas bifurcações, sobreponha um ramo ao outro e encaixe as raízes no terreno. Use musgo onde a umidade faz sentido. Troncos e raízes decorativas não devem prometer um obstáculo que o corpo atravessa.
4. Mostre a passagem do herói pela frente e por trás da mesma árvore, com a ordenação baseada nos pés. A raiz se prende ao solo. Teste visualmente na prancha se a copa esconde pistas, avisos, objetos baixos ou o próprio herói. Se necessária, proponha atenuação localizada da copa, com alternativa sem atenuação e indicação do custo. Aguarde decisão para mudar o comportamento.
5. Desenhe na grade nativa, com amostragem nearest e ampliação inteira. Sem filtro borrado, gradiente fotográfico, contorno preto em cada folha ou deformação elástica de uma árvore inteira. A leitura a 1× decide o que fica.
6. Trabalhe com duas propostas realmente distintas para os mesmos exemplares. **A · Bosque aberto** prioriza recortes amplos, menos ruído e visão do chão. **B · Bosque antigo** traz troncos mais expressivos, assimetria e planos de copa mais profundos. Mantenha a mesma posição dos objetos, luz, câmera e densidade para o primeiro confronto. Recomende uma ou uma combinação por habitat, indicando quais partes escolheria de cada uma.

## 4. Desenhos obrigatórios

### Pinheiros

Desmonte a aparência de triângulos empilhados. Diferencie a flecha superior dos galhos baixos que cedem sob o próprio peso. Varie as distâncias entre andares, quebre a simetria e mostre o tronco em duas ou três frestas. Concentre agulhas em leques nos extremos. Compare jovem esguio, adulto com galhos baixos e veterano inclinado pelo vento como estudos do mesmo tipo. Preserve as identidades existentes, inclusive as variantes do bosque. Mostre inteiro, parcialmente cortado, em queda e toco na mesma base. A copa não atravessa o chão ao girar. O entalhe precisa ser legível tanto do lado claro quanto do escuro.

### Salgueiros

Desenhe a distribuição do peso antes das folhas. Tronco curvo, bifurcação deslocada e raízes junto à margem. Separe ramos pendentes em grupos com comprimentos e lacunas diferentes. Mostre a luz atravessando as aberturas e as pontas reagindo após a copa. Distribua exemplos de margem, ancião, arco, nascente e remanso conforme os nomes e IDs existentes. Inclua um estudo florido discreto identificado como ornamental se ainda não existir. Não cubra o vau nem sugira frutos coletáveis.

### Bosque e árvores antigas

Preserve o perfil da árvore que marca a entrada do Bosque do Orvalho. Distinga árvores de orientação das árvores de fundo por grandes formas. Mostre raiz saliente, ramo perdido ou cavidade rasa onde plausível. Uma cavidade não deve se confundir com toca, gruta ou entrada de masmorra. Compare uma árvore isolada e três copas sobrepostas, mantendo visível onde o cervo e o herói pisam.

### Bambus

Varie altura, espaçamento dos nós, direção e leques de folhas. Faça a curvatura crescer da base para a ponta. Mostre uma touceira com o sinal de corte visível e o mesmo conjunto após perder um colmo. Preserve o lado da queda, os tocos inclinados e a contagem real. Compare com o Vale do prólogo para evitar regressões no caminho sem dados.

### Arbustos e plantas baixas

Quebre a meia-esfera uniforme com dois volumes desiguais, pontas de galhos, pequenas sombras internas e uma base com aberturas. Compare liso, com flores, com bagas, parcialmente colhido e esgotado quando esses estados existirem. Mostre um animal pequeno e o espadachim abrindo a folhagem. Use o sentido real de Bend, com deslocamento, retorno e repouso. Os frutos acompanham o galho. Flor decorativa e recurso de coleta precisam ter formas distintas mesmo em cinza.

### Capim, margem e chão

Compare uma janela de terreno com duas bordas de bloco visíveis na grade de diagnóstico, depois desligue a grade. Quebre os quadrados perceptíveis com manchas agrupadas em coordenadas do mundo, mechas de capim com alturas diferentes e bordas descontínuas. Preserve as marcas de passagem, a diferença entre lama, terra e grama, as pegadas, o cascalho e as pistas. Deixe clareiras de solo quieto. Mostre a transição de seco para úmido sem pintar água em terreno caminhável. Não abra atalhos nem redesenhe a rota de pessoas ou o mapa de colisão.

## 5. Movimento, luz e profundidade

Use o relógio e a direção de vento do mundo como referência comum. O trecho abaixo é pseudocódigo de composição para os estudos. Confira no código as unidades, a frequência e os sinais antes de adaptá-lo. Não crie outro relógio de clima.

```text
faseLocal = faseDoMundo + atrasoEspacial(posiçãoMundial) + desvioEstávelDoRamo
peso = limitar(alturaAcimaDaBase / alturaDoRamo, 0, 1)
desvio = direção * intensidade * flexibilidade * peso² * onda(faseLocal)
pontoVisível = ajustarÀGrade(pontoDeRepouso + desvio + reaçãoAoContato)
```

- Separe o que fica imóvel, o que oscila lentamente e o que responde depois. Pinheiro firme, salgueiro com pontas atrasadas, bambu flexível, arbusto reagindo ao corpo e capim respondendo em pequenas manchas. Em calmaria, evite vibração constante. A rajada deve atravessar várias plantas em sequência. Limite a soma de vento e contato para a raiz não deslizar.
- Mantenha variação por instância estável com a semente existente e coordenadas globais. Não consuma números do gerador de mundo para detalhes visuais. Evite depender do quadro, ordem de carregamento ou hashes de texto instáveis. Na borda do bloco a fase e o padrão continuam.
- Separe oclusão interna da copa, contato curto junto ao pé e projeção pelo sistema da cena. Confira o que já faz PlainsShadows. Não duplique a projeção no PNG, na textura gerada e no terreno. A orientação da face clara precisa ser coerente com a luz dominante disponível. Compare sol baixo de lados opostos, chuva e fogueira. Preserve a legibilidade das marcas de trabalho e do caminho.
- Na prancha, mostre uma árvore ao lado da fogueira com a projeção ligada e desligada. Identifique a aproximação usada se a luz vier de uma reconstrução HTML. Não prometa iluminação dinâmica por folha. Não inclua hora exata, posição da câmera ou vento contínuo na chave de textura.

## 6. Prancha para escolher sem adivinhar

Entregue `user-docs/relatorios/AAAA-MM-DD-atelier08-natureza-viva.html` e o Markdown de mesmo nome, usando a data real da rodada. Atualize o índice de relatórios. O HTML deve abrir localmente no Windows por duplo clique, em português, sem servidor ou dependência externa. Prefira Canvas com pixels inteiros, controles de teclado e rótulos claros. Reaproveite o que for útil da prancha do Ateliê 07 sem carregar imagens irrelevantes.

**Primeira tela** — ofereça uma comparação instantânea no mesmo enquadramento entre o estado atual em Código, o estado atual em sprites, A e B. Abra com o herói de 48 px na margem, um salgueiro, um pinheiro ao fundo e uma moita à frente. Inclua o botão “Voltar ao mesmo instante” e a vista lado a lado. Não reordene plantas nem sorteie outra cena ao trocar de estilo. Se um caminho não existir para uma família, indique o caminho compartilhado.

**Controles** — 1×, 2×, 3×, animação e pausa, avançar quadro, vento calmo ou rajada, dia, 18h40, noite, chuva, luz próxima, silhueta, tons de cinza, ocultar nomes, mostrar pivôs, área física e limite de bloco. Mantenha escala de desenho e zoom de visualização separados. Permita alternar a arte sem perder a pose ou o horário. Os controles devem afetar as vistas pertinentes, com legenda para os que não se aplicam.

**Cenas de leitura** — use uma seleção fixa e identifique claramente cada montagem.

| Cena | Decisão que o criador precisa conseguir tomar |
|---|---|
| Clareira do despertar | O herói se destaca sem halo artificial? O capim esconde a trouxa ou uma pista? |
| Margem e vau | A água e o acesso continuam visíveis por trás das cortinas de folhas? |
| Bosque do Orvalho | Há profundidade entre as copas sem perder o cervo ou seus sinais de alerta? |
| Bambu no Vale e na Planície | Qual colmo continua de pé? Qual já foi cortado? |
| Chegada ao Cais | Ao anoitecer a lanterna continua sendo o primeiro sinal da vila? |
| Entorno da Gruta do Eco | Há vegetação suficiente para integrar as pedras sem cobrir a soleira ou a referência ocre? |
| Dois blocos vizinhos | O chão revela uma costura? A vegetação muda de aparência quando a câmera cruza a borda? |

**Folha técnica** — inclua a sequência de corte e tocos, reação do arbusto, passagem atrás do tronco e uma comparação em preto sem legendas, com nomes reveláveis. Mostre os extremos de balanço e o recorte do contorno a 3×. Inclua ao menos três exemplares de cada família principal e informe quais são variações do mesmo ID. Na escala nativa, deixe o observador comparar sem precisar ler texto sobre os objetos.

**Procedência** — use a arte original do herói e dos objetos quando já houver material exportado adequado. Quando o desenho só existir em C# e não houver exportação, identifique a reconstrução e cite seu arquivo e método. Não execute o jogo ou um gerador compilado para obtê-la nesta etapa. Diferencie captura, recorte de sprite, desenho reproduzido pela prancha e estudo novo. Registre o que não pôde ser visto em execução.

## 7. Pare para a decisão do criador

No fim do relatório, reúna as escolhas em uma tabela numerada com opção, recomendação, diferença visível, custo e link interno para o recorte. Inclua um bloco curto de respostas copiáveis. Não reabra decisões do Ateliê 07.

1. A, B ou combinação por habitat e por família.
2. Porte de copas e espaço negativo em relação ao herói, com medidas reais e propostas em pixels.
3. Intensidade de vento e atraso dos ramos em calmaria e rajada.
4. Leitura do herói atrás das copas e eventual atenuação localizada.
5. Densidade visual de capim, transição da margem e contraste no anoitecer.
6. Variações ornamentais que merecem entrar, incluindo a opção de manter apenas as já existentes.
7. Qual caminho visual aprimorar primeiro e como preservar a comparação com o outro estilo.

Se uma escolha já estiver determinada pelo código ou pelo criador, registre a condição em vez de criar uma dúvida artificial. Recomende a menor mudança que resolva cada problema. Não marque recomendações como aprovadas.

Faça revisão estática direta do diff, links, nomes, referências, unidades, origem dos desenhos e arquivos preparados. Registre a ausência de revisão independente. Publique **somente a prancha, o relatório, o índice e recursos necessários à apresentação** em `atelier/natureza-viva`. Confirme o SHA remoto. Entregue caminho local para abrir o HTML, URLs, resumo das decisões e limitações. Não integre à main nem apague a branch nessa etapa. Aguarde aprovação visual explícita.

---

## 8. Implementação posterior à aprovação

Esta parte é o plano para a rodada seguinte. A aprovação de uma espécie não libera automaticamente todas as demais.

- Copie para o relatório as escolhas aprovadas, inclua uma referência visual por família e registre as medidas finais. Faça commits pequenos por assunto. Reutilize os caminhos existentes de desenho, dados, caches e ordenação. Evite duplicar os sistemas de vegetação. Respeite a preferência salva e os controles de estilo, inclusive Shift+F4 quando aplicável.
- Separe a forma estável da pose transitória. Reaproveite a textura da massa principal e anime só os elementos necessários. Evite gerar pixel a pixel por quadro, criar imagens durante o desenho contínuo, percorrer toda a árvore de nós ou instanciar um nó por folha. Prefira grupos de ramos, pequenas variações discretas e descarte seguro ao descarregar blocos.
- Confira a cota atual de VolumeKit, a retomada de trabalho adiado e o que compartilha esse orçamento, inclusive rochas. Preserve o limite existente salvo evidência e autorização para alterá-lo. Evite quadros com plantas invisíveis durante a geração. Defina uma apresentação provisória compatível com o pivô enquanto o desenho final fica pronto. Não invalide toda a vegetação por mudança de luz.
- Dimensione as texturas pelo maior deslocamento visível em cada pose, incluindo contorno. Estime memória de pixels RGBA8 por largura × altura × 4 × variantes residentes, separando CPU e GPU quando conhecido. Distingua estimativa de medição. Preserve o descarte das imagens temporárias, a leitura de texturas comprimidas e a segurança de referências removidas.
- Preserve sementes, escolhas gravadas, colisão, navegação, alcance de interação, mineração, progresso de corte, saque, uso de ferramentas, gasto de Ki, maestria, travessias, localização da vila, entradas de caverna e recuperação do save anterior. Não altere loot, IDs ou geração para fazer a arte caber. O Laboratório continua vazio. Galeria e campanha devem compartilhar o desenho aplicável.
- Para a conferência futura, acrescente um roteiro em `user-docs/tasks/testes-pendentes.md` com situações, ações e resultados esperados. Inclua retorno após meditar com árvore parcialmente cortada, bambu incompleto, arbusto colhido, saída e retorno ao bloco, troca de estilos, chuva, fogueira, avisos de animais, travessias e carga de uma área densa. Deixe explícito que o roteiro aguarda autorização.
- Atualize a Art Bible e os índices pertinentes com o que realmente entrou. Informe onde mudar paleta, porte, vento e recorte por espécie. Se houver implementação autorizada, faça apenas a compilação final com `dotnet build --no-incremental`, repetindo exclusivamente para corrigir erros. Não execute testes, simulações, jogo, Godot ou Painel sem pedido explícito.
- Quando o criador autorizar o fechamento, integre o trabalho aprovado à main, publique sem force push e confirme que o histórico útil chegou a origin/main. Só então remova a branch temporária integrada local e remota. Termine na main com as edições pessoais preservadas. Informe os commits, os avisos, os pontos pendentes e o que foi ou não observado no jogo.
