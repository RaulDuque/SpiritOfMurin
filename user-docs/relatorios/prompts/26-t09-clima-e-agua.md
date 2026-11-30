# Pedido do criador — T09 (2026-11-30)

*Texto integral do pedido, como enviado.*

SpiritOfMurin — T09, da margem do riacho à primeira trovoada
Pode começar a T09 do SpiritOfMurin. Quero sair da fogueira, seguir o riacho e encontrar um lago que eu reconheça quando voltar. Quero distinguir pela margem onde consigo pisar, ver o capim abrir quando um animal passa e perceber uma tempestade chegando enquanto ainda tenho tempo de decidir se continuo caçando.

Organize a T09 em três entregas pequenas: água e vegetação, lagos e peixes, clima. Implemente as três nesta rodada. Atualize o índice conforme avançar. Ao terminar, deixe a T08h — Patos com um prompt pronto, apontando para o código de água e o habitat que ela poderá usar.
1. Comece pela versão certa e preserve o que editei
- Parta da origin/main atualizada. Leia GUIA.md, CLAUDE.md, user-docs/tasks/README.md, user-docs/tasks/T09-clima-e-agua.md, docs/elementos/PADRAO.md, o resumo de 30/11 e os relatórios das mudanças que você for tocar. Use o código atual para resolver divergências com fichas antigas. Um exemplo importante é a água funda: o protagonista já pode nadar ou andar sobre ela consumindo Ki.
- Estou editando manualmente em D:\Progr\SpiritOfMurin. Trabalhe em uma worktree separada. Antes de publicar, confira se a main avançou e integre as mudanças recentes preservando a minha arte. Remova apenas a worktree temporária criada por você, depois do push e com ela limpa.
- Eu decido quando testar. Nesta rodada, não crie nem execute testes, não rode o Painel nem protocolos, não abra o jogo, não gere capturas e não grave vídeos. Faça uma compilação final com dotnet build. Se falhar, corrija e compile novamente. Não compile cada commit separadamente. Registre os pontos que merecem conferência futura em user-docs/tasks/testes-pendentes.md.
- A fauna T08a–g e T08i já passou pela rodada de aprovação. O resumo registra 164 verificações automáticas e 31 itens manuais aprovados. Aproveite o que já existe em água, vento, Y-Sort, rastros, combate e HUD. Evite criar uma segunda implementação do mesmo comportamento.
- Para escolhas que já têm resposta nos documentos mais recentes, siga a decisão registrada. Para ajustes reversíveis de cor, intensidade e frequência, coloque valores em dados e siga trabalhando. Se aparecer uma decisão que muda combate, economia ou jornada, apresente uma pergunta objetiva e continue as partes independentes.
2. Entrega A — Água, folhagem e profundidade
Na margem do riacho, quero conseguir prever o que vai acontecer antes de dar o próximo passo.
- Use uma consulta comum de terreno e profundidade para distinguir terra, margem, raso e fundo. Ela deve servir ao movimento, aos efeitos, ao mapa e, futuramente, aos patos. Confira como o vau já aplica lentidão para que o mesmo passo não receba a penalidade duas vezes.
- No raso, mostre pequenas ondas e gotas nos pés ou patas de quem realmente se deslocou. Um cervo atravessando a margem deixa uma sequência de marcas na água. Um personagem parado deixa as ondas anteriores se dissiparem. O falcão voando sobre o riacho projeta sombra e só provoca respingo se tocar a superfície.
- Preserve o nado, o andar sobre a água com Ki, a esquiva e o funcionamento da ponte do Vale. Sobre as tábuas, os pés estão sobre madeira. Em água funda, cada espécie terrestre continua respeitando seus limites.
- Dê ao riacho dois ou três momentos visuais de correnteza ou brilho suave. Use coordenadas do mundo para a animação continuar de um bloco para o outro. Na lagoa, a superfície deve parecer mais calma.
- Faça capim alto, juncos, arbustos e flores do Bosque do Orvalho responderem à passagem do protagonista, dos animais e do Disparo de Ki. Quero ver a direção do contato e a planta retornando ao repouso. O vento move uma área inteira. Um coelho abre só o trecho por onde passou.
- Quando a espada ou a faca acertar vegetação cortável, solte algumas folhas na direção do corte. Use o alcance real da lâmina. Preserve as regras de coleta das plantas e de corte das árvores e bambus.
- Revise as transições que ainda exibem quadrados evidentes, sobretudo margens diagonais e encontros entre lama, areia e grama. Aproveite o sistema de bordas que já existe. Confira no código os pés, troncos, bases das rochas, sombra das aves e camadas da ponte. Corrija os casos concretos de sobreposição que encontrar.
- Deixe editáveis a lentidão do raso, o intervalo e a cor dos respingos, a intensidade da correnteza, a inclinação da vegetação e o tempo de retorno. Mantenha os efeitos próximos da área visível e limite a quantidade simultânea durante a passagem de uma manada.
3. Entrega B — Lagos e peixes da Planície
Quero que encontrar um lago seja um acontecimento de exploração. A margem deve ter uma forma que eu consiga lembrar e reconhecer pelo mapa.
- Gere lagos pela semente, com contorno orgânico, margem, faixa rasa e centro fundo. A mesma coordenada deve produzir a mesma margem, qualquer que seja a direção de chegada. Respeite a clareira inicial, o riacho, o Bosque do Orvalho, a Encosta Cinzenta e o que uma jornada antiga já registrou.
- Siga as decisões atuais sobre densidade e distância. Se ainda estiverem abertas, use como ajuste inicial a proposta da ficha: aproximadamente um lago por região de 6 × 6 blocos, a pelo menos três blocos da clareira. Deixe os dois valores editáveis.
- Dê identidade à margem com pequenas entradas rasas, trechos de junco e clareiras de onde se vê o fundo. Represente a forma do lago no mapa M e no minimapa, respeitando a exploração da jornada.
- Coloque peixes visíveis sob a superfície. Quero ver as sombras mudarem de direção quando eu entrar na água e voltarem à margem quando a perturbação passar. Deixe a pesca como tarefa futura.
- Prepare para os patos uma forma simples de localizar margem caminhável, entrada no raso, água para nadar e profundidade de mergulho. Registre os arquivos e métodos reais que a T08h deverá usar. A dependência dos patos pode ser liberada assim que essa base e os lagos estiverem implementados, mesmo que ainda falte acabamento de clima.
4. Entrega C — Vento forte, chuva e trovoada
Quero sentir o tempo virar aos poucos. Antes da primeira gota, as copas respondem à rajada. Depois a água muda de textura, os pássaros se recolhem e dá para ouvir o trovão à distância.
- Implemente calmaria, vento forte, chuva leve, chuva forte e trovoada, com raios durante a trovoada. Integre com o ciclo de oito minutos e a iluminação do horário que já existem.
- Faça as transições graduais. Deixe duração, frequência e intensidade em dados. Use semente e tempo da jornada para que meditar, fechar e continuar preserve o clima e o tempo restante.
- Combine sinais do chão, da água e do som. A chuva leve pontilha o lago. A forte forma poças e aumenta os respingos. O clarão precede o trovão, com atraso coerente com a distância. Deixe o brilho ajustável.
- Dê respostas concretas à fauna. Na chuva forte, o coelho ouve passos a uma distância menor e permanece mais tempo na toca. Os pássaros de ambientação se recolhem antes da trovoada. O javali continua territorial. No lamaçal, rastros novos podem ficar mais marcados e os antigos se perder com a chuva.
- Preserve a leitura próxima do combate à noite: faixa da investida, !, corpo do animal, barra de vida e pulso de Rastreamento Mestre. O jogador precisa continuar enxergando o momento de desviar ou aparar.
- Se a ficha ainda deixar as decisões abertas, use raio visual e sonoro e fogueira acesa como referência segura nesta primeira versão. Dano de raio, incêndio, destruição de árvores e perda da fogueira exigem decisão minha antes de entrar. Para o clima, pode partir da proporção sugerida de 70% calmaria/vento, 25% chuva e 5% trovoada, com os pesos editáveis.
5. Minérios e aparências que editei
O pacote de autoria está em user-docs/assets/mundo/minerios/. Antes de mexer em terreno, rochas ou distribuição, compare essa pasta com as definições usadas pelo jogo. Se encontrar uma aparência minha mais recente, identifique qual material, qual tamanho, qual arquivo e qual a diferença. Preserve as duas versões enquanto houver dúvida sobre qual desenho publiquei por último.

O resumo registra 12 materiais em três tamanhos: ferro, quartzo, cobre, estanho, carvão, prata, ouro, jade, obsidiana, mithril, carmesim e pedra espiritual. Os dados ficam em assets/data/elements/minerios/<material>/ e o desenho em src/Elements/Minerios/. Use os caminhos reais da revisão atual no relatório.
- Preserve rocha_ferro e rocha_quartzo como IDs das versões médias já usadas pelas jornadas.
- Mantenha as jazidas grandes reservadas para caverna, dungeon e túmulo. A geração dos lagos deve respeitar as jazidas de superfície e o estado das que o jogador já minerou.
- As rochas decorativas do Atlas que estão só no Mapa de Testes continuam com essa distribuição até eu escolher quais entram na campanha.
- Ametista, chumbo, cinábrio e zinco pertenciam ao pacote anterior. Registre-os como decisão futura. Se a pasta trouxer arquivos posteriores ao resumo, cite-os individualmente.
- Os minérios e a reorganização do Atlas foram compilados e ainda aguardam conferência em jogo. Mantenha essa pendência separada da aprovação da fauna.
6. Relatório, publicação e próximos passos
Atualize o design, o guia de edição, user-docs/tasks/README.md, a ficha T09 e user-docs/tasks/testes-pendentes.md. Em user-docs/relatorios/, deixe um relatório com uma tabela curta de “quero mudar isto → abro este arquivo → altero este campo”. Inclua pelo menos água, peixes, geração do lago, folhagem, chuva, raio e aparência dos minérios. Atualize o índice dos relatórios.

Feche conforme a regra de commits do projeto e faça push para a main. Na resposta final, me entregue:
1. Commit publicado e relatório, com links. Use a frase “Implementado e compilado. Testes aguardam solicitação do criador.” somente se a compilação realmente concluir com sucesso.
2. Um roteiro curto pelo Painel → Jogar para eu experimentar quando quiser. Se indicar semente ou coordenada de lago, diga se a localização veio do gerador ou de uma partida observada.
3. O status separado de água/folhagem, lagos/peixes e clima, inclusive o que ficou parcial e por quê.
4. O próximo prompt pronto para a T08h — Patos, já com os nomes reais das consultas de profundidade, dos dados do lago e das entradas de margem. Quero ver um pequeno grupo na margem, perceber quando me notam e acompanhar a passagem de caminhada para nado e mergulho.
5. A sequência posterior no índice: T10 para escavação, pá e prospecção; T11 para a primeira caverna com fauna e jazidas grandes; T12 para a dungeon com tesouro, materiais, técnicas e armadilhas. A T08j continua vinculada à T14. Registre também as duas dúvidas antigas — marcador do território do falcão no mapa/minimapa e a “segunda coisa” que ficou sem descrição — para eu decidir depois.
Execute a T09 nesta rodada. Deixe os próximos prompts escritos na pasta de tarefas para eu escolher quando começar cada um.


 ao final sobe para o git
