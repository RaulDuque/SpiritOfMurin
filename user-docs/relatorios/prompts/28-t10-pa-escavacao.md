# Pedido do criador — T10 (2026-11-30)

*Texto integral do pedido, como enviado.*

Pode começar a T10 do SpiritOfMurin — Pá, escavação e prospecção. Quero caminhar pela Planície, perceber algo diferente no chão e decidir se vale a pena cavar. Se a pá raspar numa pedra com um veio de cobre, quero reconhecer o cobre pelo desenho que fiz, trocar para a picareta pelo atalho da bolsa e terminar o trabalho. Quando eu voltar àquele ponto, quero encontrar a terra aberta e a jazida no estado em que a deixei.

1. Base de trabalho e regra de tempo
Parta da origin/main atualizada, com a T08h integrada no commit b533fc0 ou posterior. Leia GUIA.md, CLAUDE.md, docs/elementos/PADRAO.md, a ficha da T10 e a seção T10 de user-docs/tasks/proximos-prompts.md. Consulte as implementações da picareta na T05, dos atalhos e da escolha de interação na T06, da profundidade na T09 e da ocupação dos lagos na T08h.

Trabalhe em uma worktree separada e preserve minhas edições em D:\Progr\SpiritOfMurin. Eu decido quando testar. Não crie nem execute testes, não rode o Painel ou protocolos, não abra o jogo e não grave vídeos. Faça uma compilação final com dotnet build. Se falhar, corrija e compile novamente. A T08h compilou com quatro avisos antigos e aguarda conferência em jogo.

2. A pá precisa funcionar como ferramenta da campanha
Integre a pá ao mesmo fluxo do machado e da picareta: desenho na mão, ícone na bolsa, equipamento, atalhos remapeáveis e ação contextual. Se a obtenção escolhida for fabricação, mostre a receita com tenho/necessário e use materiais que o jogador já consegue obter antes de ter a pá.

O golpe deve atingir um ponto dentro do alcance da ferramenta. Na terra apropriada, a primeira pá abre uma marca visível. Na rocha exposta, mostre uma dica curta como “O veio está exposto. Use a picareta.” Se houver uma erva ou pegada perto do ponto de escavação, preserve a escolha de alvo da T06.

Use a profundidade real da T09 para distinguir margem seca, raso e fundo. Proteja a clareira inicial, os pontos de missão, as entradas, os lugares feitos à mão e as margens ocupadas pelos bandos de patos. A proteção do lago de origem continua valendo durante a migração do bando, para que os patos encontrem a margem quando voltarem de manhã.

3. Prospecção que eu possa aprender olhando
Quero pelo menos duas pistas reconhecíveis no tamanho normal do jogo. Por exemplo, terra fofa com uma raiz aparecendo e pedrinhas coloridas na borda de uma falha. Deixe diferença suficiente entre uma escavação mineral, o chão que o javali remexeu e uma pegada que posso examinar.

Aproveite Rastreamento e Erboristeria. Um iniciante já consegue perceber a diferença no terreno. Quem praticou mais pode examinar a pista e distinguir um indício vegetal de um mineral. Preserve o significado do pulso de Ki do Rastreamento Mestre, que já aponta animais raros.

Coloque os achados e os pesos por habitat em dados editáveis. Use a semente e a identidade do ponto para definir o resultado. SOR pode influenciar o bônus conforme a regra da T05. Reabrir a bolsa, trocar de ferramenta, meditar ou voltar ao bloco deve manter o mesmo achado.

4. Use os minérios e desenhos que já existem
A coleção aprovada tem 12 materiais em três tamanhos, com as fontes em user-docs/assets/mundo/minerios/, os dados em assets/data/elements/minerios/ e a arte em src/Elements/Minerios/. Reuse os elementos publicados, inclusive os IDs rocha_ferro e rocha_quartzo para as jazidas médias.

Na superfície, a pá pode revelar jazidas pequenas e médias, conforme o habitat. O veio revelado passa a usar o desenho, as rachaduras, a resistência e os materiais da mineração existente. A pá também pode desenterrar achados soltos, como sílex ou raiz. Deixe claro pela aparência quando há algo para recolher e quando ainda existe rocha para minerar.

As grandes continuam reservadas a caverna, dungeon e túmulo. Ametista, chumbo, cinábrio e zinco continuam como decisão futura.

5. O mundo lembra o trabalho pela metade
Separe os estados solo intacto, escavação iniciada, achado revelado e ponto esgotado. Para uma jazida, preserve também os golpes já dados com a picareta. Quero poder revelar um veio, sair sem minerá-lo, meditar e encontrá-lo exposto quando continuar. Se eu tirar só parte da rocha, quero voltar e ver as rachaduras. Cada achado ou recompensa deve ser entregue uma única vez.

Mantenha as jornadas antigas compatíveis. Novos pontos devem respeitar recursos já recolhidos, terreno trabalhado, tocas, esteiras e lugares que a jornada já registrou.

6. Prepare a passagem para a T11
Implemente a base comum de um lugar subterrâneo: ID estável, tipo de lugar, vínculo com a entrada da superfície, cena de destino, posição e direção de retorno e estado salvo por lugar. A futura caverna precisa poder usar as jazidas grandes já cadastradas. Deixe documentado como montar uma entrada e fazer o jogador voltar pela mesma boca.

O conteúdo jogável desta rodada é a escavação na Planície. Reserve a primeira caverna com fauna e veios grandes para a T11, e as salas de tesouro e armadilhas para a T12.

7. Decisões e fechamento
Confira se alguma destas decisões já foi registrada. Para as que continuarem abertas, pergunte uma por vez e avance nas partes independentes:
- Obtenção da pá: fabricada na clareira ou encontrada durante a exploração?
- Vigor: cada golpe de pá consome quanto, considerando o custo das ferramentas atuais?
- Mapa: depois de examinar uma pista, aparece o ponto suspeito, somente o veio confirmado ou nenhum marcador?
- Buracos: permanecem visíveis para sempre ou alguns fecham com o tempo? Mesmo que fechem visualmente, o achado já recolhido continua esgotado.
No fechamento, atualize a ficha, o índice, o guia de edição e user-docs/tasks/testes-pendentes.md. No relatório, mostre onde eu edito o desenho da pá, o solo, a pista, os pesos por habitat e a aparência do buraco. Inclua um roteiro curto da campanha, da obtenção da pá à primeira mineração. Se indicar coordenadas, diga como foram obtidas.

Faça os commits e o push conforme a regra do projeto. Envie o link do commit publicado, o relatório e o resultado real da compilação. Deixe o próximo prompt da T11 atualizado com os nomes dos arquivos e das classes que ela poderá usar.

## Decisões tomadas nesta rodada (uma por vez)

1. **Obtenção da pá:** "Os dois" — uma Pá Velha achada perto do lamaçal do javali; a receita (Pá Lapidada) só aparece depois de achá-la.
2. **Vigor:** "3, igual (Recomendado)" — o mesmo custo do machado e da picareta.
3. **Mapa:** "Só o veio confirmado (Recomendado)".
4. **Buracos:** "Os vazios fecham" — um buraco esgotado sem veio vira terra assentada depois de alguns dias de jogo; veio exposto, pela metade ou minerado nunca fecha.
