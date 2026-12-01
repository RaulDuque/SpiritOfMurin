# Pedido do criador — T11 (2026-12-01)

*Texto integral do pedido, como enviado.*

Pode começar a T11 do SpiritOfMurin — Primeira caverna jogável. Execute a T11 nesta rodada. Quero encontrar uma abertura na encosta enquanto exploro a Planície e conseguir reconhecê-la na volta. Lá dentro, quero ouvir água antes de ver a primeira poça, escolher um caminho na bifurcação, encontrar uma das minhas jazidas grandes e perceber pelo movimento da criatura quando é hora de desviar. No fundo, quero descobrir uma pista que me dê vontade de voltar na T12.

1. Parta da T10 e respeite minha regra de tempo
Use a origin/main atualizada contendo d66b811. Leia GUIA.md, CLAUDE.md, docs/elementos/PADRAO.md, user-docs/tasks/T11-primeira-caverna.md, design/gdd/escavacao.md e o relatório da T10. Trabalhe em uma worktree separada e preserve minhas edições manuais em D:\Progr\SpiritOfMurin.

Eu decido quando testar. Nesta entrega, não crie nem execute testes, não rode o Painel ou protocolos, não abra o jogo, não gere capturas e não grave vídeos. Faça uma única compilação ao final com dotnet build. Se falhar, corrija e compile novamente. Registre o que merece conferência futura em user-docs/tasks/testes-pendentes.md.

2. A entrada precisa pertencer à Planície
Cadastre a primeira caverna em assets/data/lugares/lugares.json. Aproveite PlaceDef, ResolveMouths, IsMouth, Enter e Leave, em src/World/Underground.cs. Use a semente para encaixar a boca em uma encosta acessível. A ficha sugere uma distância de três a cinco blocos da clareira. Preserve o riacho, os lagos, os patos, as tocas, o bosque, o território dos lobos, as pistas de missão e as escavações já registradas.

Quero perceber a entrada no próprio cenário. Desenhe um rebaixo escuro na rocha, com chão caminhável até a soleira e uma referência que eu reconheça de longe. Quando eu descobrir a boca, registre seu nome no mapa. Use a ação de interação remapeável para entrar. Ao sair, coloque o personagem do lado de fora da mesma boca, virado para a trilha e com espaço para andar. A tecla usada para sair deve ser consumida, para evitar reentrada imediata.

3. Faça cada câmara ter uma função
Monte um interior pequeno, de quatro a seis câmaras, com uma bifurcação. Se o desenho do interior ainda estiver em aberto, minha preferência sugerida para você me apresentar é uma primeira caverna feita à mão, encaixada na superfície pela semente.
- Entrada: ainda se percebe a luz de fora. Daqui eu aprendo como encontrar a saída.
- Bifurcação: um dos caminhos dá uma pista mineral pelas lascas no chão. Do outro vêm gotas, ruído ou movimento do habitante. Quero ter motivo para escolher.
- Desvio de mineração: espaço para empunhar a picareta e enxergar as rachaduras da jazida. O beco pode guardar uma recompensa recolhível uma vez.
- Território do habitante: espaço para observar o aviso, sair do alcance e contra-atacar. A iluminação deve deixar visíveis o corpo e a direção do ataque.
- Passagem profunda: uma entrada fechada ligada à futura T12 por leads_to. Examinar revela uma pista curta no mundo ou no mapa. A dungeon será construída na próxima entrega.
Use pedra, poças rasas, gotejar e eco para orientar. Em M, mostre as câmaras descobertas e a saída conhecida. Quero poder voltar à bifurcação e perceber qual braço ainda deixei por explorar.

4. Habitante, combate e arte editável
Consulte as decisões já registradas antes de perguntar. Se a espécie estiver em aberto, apresente uma escolha por vez. Para esta primeira caverna, sugiro comparar um texugo de pedra, que firma as patas antes de uma arrancada curta, com uma aranha de caverna, que ergue as patas dianteiras antes do bote. Explique em poucas linhas como muda a luta. Morcegos podem reagir ao barulho se fizerem parte da opção aprovada.

Para o habitante escolhido, prepare uma prancha HTML a partir das definições de arte. Mostre repouso, percepção, aviso, ataque e recuperação a 1× e ampliado, com o chão da caverna ao fundo. Quero avaliar especialmente se dá para distinguir “vai atacar” de “agora posso entrar” na pouca luz.

Integre foco, dano, aparo quando aplicável, assistência e barra de Vida pelos sistemas do jogo. Separe desenho, comportamento e parâmetros seguindo o padrão de elementos. Deixe fácil editar à mão a silhueta, as cores, o alcance, o tempo de aviso e a recuperação.

5. Jazidas grandes e memória do lugar
Use Underground.LargeVein(...) com habitat caverna para escolher entre as jazidas grandes já cadastradas. Quero reconhecer a arte do pacote Minerais de Cultivo e usar a mesma picareta, o mesmo atalho e as mesmas regras de mineração da superfície.

O ponto mais importante é poder deixar trabalho pela metade. Se eu der três golpes, sair para a Planície, meditar e voltar, a mesma jazida deve estar lá, com o mesmo minério e as rachaduras correspondentes. Depois de esgotá-la, o material já recolhido continua na bolsa e o veio permanece esgotado. Use IDs estáveis dentro da caverna e PlaceState.Worked, Collected, Dead e Seen para guardar trabalho, recompensas, criaturas e descoberta das câmaras.

Preserve inventário, equipamento, atalhos, Vida, Vigor, Ki e progresso entre as duas cenas. Trate separadamente sair andando, desmaiar e continuar uma jornada salva. Consulte primeiro as regras existentes. Se alguma dessas decisões ainda for minha, explique o efeito para o jogador antes de implementá-la. O comportamento de uma jornada antiga que nunca visitou a caverna deve continuar coerente com a superfície que ela já conhece.

6. Decisões e fechamento
Além da espécie, confira se já foram decididos o nome, a luz disponível, a passagem do tempo no subterrâneo, a quantidade de saídas e o que sela a passagem da T12. Para reduzir as idas e vindas, minha sugestão de conjunto para apresentar é Gruta do Eco, uma saída, luz do personagem suficiente e relógio do mundo correndo. Trate isso como proposta até eu confirmar. Enquanto aguarda uma decisão de arte ou combate, avance nas partes independentes.

Disponibilize a mesma caverna pelo Mapa de Testes, usando a cena da campanha e o save isolado que já existe. Atualize o design, o guia de edição, o relatório e os índices. No relatório, indique onde eu edito a boca, a planta das câmaras, a iluminação, o habitante, a escolha da jazida e a pista da passagem fechada.

Feche com commits atômicos e push conforme o CLAUDE.md. Me entregue o commit publicado, o relatório, a prancha e dois caminhos curtos para eu experimentar depois: pela campanha e pelo Mapa de Testes. Informe o resultado real da compilação e deixe as observações de jogabilidade para quando eu pedir a rodada de testes. Atualize o prompt da T12 com o ID real da passagem e a pista que o jogador encontrou na T11.

## Respostas do criador às decisões (uma por vez)

1. **Habitante:** "as cavernas seria geradas de foram aelatoria sendo grande medias ou pequenas e dentro delas poderia ter dungeos em cavernas pode ter aranhas morcegos ursos lobos texugos ou outros animais separados de formas aleatorias, as dugeosn seria gerandas como labirintos cheios de armadilhas tesouros e sentinelas."
2. **Alcance:** "gerador + bichos dependedo do tamnho da carverna pequenas 2 a 3 especis media 3 a 5 grande 5 a 8 seram adinionada mais especias de crituras futuramente como esqueletos, demonios e montros"
3. **Conjunto:** "nuemro 1 com 3 o perosnagem tem a propria luz e relogio correndo nomes gerados soq ue tocha aumenta a luz do persoangem" — Gruta do Eco e nomes gerados, uma saída, luz própria, relógio correndo; uma tocha aumenta a luz.
4. **Selo:** "todas as 3 opçoes para primeira pode ser porta com marca de ki".
5. **Desmaio:** "Acorda na esteira (Recomendado)".
