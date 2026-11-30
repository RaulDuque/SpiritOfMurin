# Pedido do criador — T08h (2026-11-30)

*Texto integral do pedido, como enviado.*

Pode começar a T08h do SpiritOfMurin — Patos no lago. Execute apenas essa tarefa. Parta da origin/main atualizada que contém a T09, publicada em 2e08db3. Leia a seção T08h de user-docs/tasks/proximos-prompts.md, a ficha dos patos na T08, o design de clima e água e o padrão de elementos. Preserve minhas edições em D:\Progr\SpiritOfMurin e trabalhe em uma worktree separada.

1. O encontro que quero ver jogando

De dia, quero chegar à clareira de um lago e ver 3 a 6 patos na margem. De longe, consigo parar e observar: um procura alimento junto aos juncos, outro descansa e um terceiro ergue a cabeça quando me ouve. Andando com Shift, consigo chegar mais perto. Se eu avançar normalmente, quero perceber qual pato me viu primeiro.

Quando o sentinela der o alerta, os mais próximos reagem primeiro. O bando caminha gingando até uma entrada rasa e começa a nadar. A mudança precisa ser visível no corpo: em terra vejo as patas, no raso aparecem os primeiros respingos e, quando ganha profundidade, o peito baixa até a linha da água e deixa uma esteira curta. Se eu parar na margem, quero conseguir observá-los nadando. Se eu entrar atrás deles e insistir, mergulham onde houver profundidade e reaparecem mais longe. Deixe uma pista curta de bolhas para eu conseguir acompanhar a fuga.

2. Use o lago real da T09

Use Lake.BankTiles() para encontrar a margem, Lake.ShallowEntry() para escolher a entrada e Lake.CanDive() para o mergulho. Consulte DepthAtPixel ou PlainsGame.DepthUnder durante o deslocamento. Em uma enseada curva, o bando deve seguir pela água até a saída escolhida, inclusive quando o caminho cruza a borda de um bloco.

Reaproveite Ripples, UpdateWaders e o contato com os juncos. Cada passada deve produzir o efeito uma vez. Respeite a distinção entre um pato na superfície, que posso focar com Espaço, e um pato submerso. Ao mergulhar, ele libera o foco e deixa de receber golpes da superfície. Quando reaparece, volta a responder às regras normais de alcance e mira.

Vincule o bando à semente e ao ID do lago. Voltar à margem, meditar ou continuar a jornada deve preservar os indivíduos abatidos e os materiais recolhidos. Coloque também um bando no lago fixo a oeste do Mapa de Testes, junto à placa T09 — LAGO, para eu encontrá-lo depois sem procurar uma semente.

3. Arte e escolhas que ficam comigo

Faça uma prancha HTML diretamente das definições de arte. Quero ver o pato a 1× ao lado de um junco e de um faisão, e ampliado nas poses de repouso, alerta, caminhada, nado e mergulho. O detalhe mais importante é enxergar, no tamanho do jogo, o instante em que ele levanta a cabeça e percebe o jogador.

Separe o desenho em src/Elements/Fauna/PatoArt.cs, os parâmetros em assets/data/plains/plains_pato.json e o comportamento no padrão da fauna atual. Inclua as poses na Inspeção. Indique onde posso editar à mão o bico, as asas, a linha d’água, a distância de alerta e o tempo submerso.

A ficha deixa três decisões abertas. Pergunte uma por vez, com uma recomendação curta, enquanto avança nas partes independentes:
- Quais materiais entram além de Penas e Carne de Ave, se houver algum?
- Quero uma variante rara agora? Se sim, qual aparência, qual chance e se o sorteio acontece por bando ou por indivíduo?
- Quando decolam, os patos voltam ao mesmo lago ou podem migrar para outro?
4. Tempo e fechamento

Eu decido quando testar. Não crie nem execute testes, não rode o Painel ou protocolos, não abra o jogo e não grave vídeos. Faça uma única compilação final com dotnet build. Se falhar, corrija e compile novamente. Registre o que ficou para eu conferir em user-docs/tasks/testes-pendentes.md, mantendo separadas as pendências da T09.

Atualize o relatório, o guia de edição e o índice. Feche com commits atômicos e push para a main, preservando qualquer edição publicada durante a entrega. Me passe o commit, o relatório, a prancha e o caminho mais curto para ver os patos. Distinga no fechamento o que compilou do que foi observado em jogo.

Depois da T08h, deixe indicada a T10 — Pá, escavação e prospecção, aproveitando os 12 minérios já integrados. A T08j continua aguardando a T14.
