# Ateliê 08R · A Alma da Planície

> **Atualização 08R** · O diagnóstico abaixo retrata a base 8184d4c. A etapa seguinte implementou as 13 decisões. A revisão em jogo ainda está pendente. [Relatório da implementação](2026-12-19-atelier08r-implementacao.md).

19 de dezembro de 2026 · Diagnóstico e proposta para aprovação · base main 8184d4c · répteis preservados separadamente em e2f6c98.

**O acervo sobreviveu. A campanha mostra uma seleção dele.** O perfil antigo pode esconder a Natureza Viva C e parte do acabamento das rochas. Mesmo em Código há modelos excluídos, espaços deliberadamente limpos, sinais de coleta muito contrastados e transições de terreno que pedem tratamento próprio.

[Preferências e evidência PNG](2026-12-19-atelier08r-preferencias.md) · [Acervo](2026-12-19-atelier08r-inventario.md) · [Imagens e vídeos](2026-12-19-atelier08r-cromatica.md) · [Harmonização](2026-12-19-atelier08r-harmonizacao.md) · [Cais](2026-12-19-atelier08r-cais.md) · [Desempenho](2026-12-19-atelier08r-desempenho.md)

## Da semente ao pixel

1. Em src/Plains/PlainsGenerator.cs, RawFeaturesAt (493 em diante) dá precedência a posições forçadas. Grove, habitat e sorteio de cobertura entram depois. A clareira de início e os elementos garantidos (352–357) limitam a diversidade local. O histórico f4ccf41 e 6cc8600 preserva clareira e margens. Comparar o início com um bosque fechado superestima a perda.
2. Em PlainsWorld.cs, StreamAround e PumpStreaming distribuem a criação dos blocos. ChunkGround compõe terreno. Na escolha do elemento há casos forçados e especiais, inclusive rocha e árvore antiga. Elements.Pick usa família, habitat e RollAt(tile,50), com alternativas de grama e família. ElementDef.cs, Family, InGame e Pick (130–141) filtram SoTeste. Das 24 definições, 13 são elegíveis, sem garantia de ocorrência em uma semente. Galeria via PlainsGame.TestMap.cs, SetupTestMap (536–553), percorre Elements.All. Isso independe do laboratório inicialmente vazio.
3. MakeWorldElement (423–454) recupera WorkOf(id), escolhe densidade 0–2, protege trilha, entorno da vila, banco e lama de adensamento e fornece a referência para a copa. WorldElement.cs conecta e desconecta Mudou e agenda redesenho conforme atividade e iluminação.
4. Em src/Elements/Flora, PinheiroArt.Draw e SalgueiroArt.Draw separam apresentação e contexto. Em Código o comum usa NaturezaViva.Desenhar. Prévia sem definição pode usar PinheiroVolume ou FloraCodigo. Os especiais ArvoreDoBosqueArt e ArvoreDoBosqueDezArt delegam às matrizes Bosque e BosqueDez em Código. Em PNG NaturezaRaster reutiliza imagens, inclusive Christmas1 e Christmas2. Uma espécie diferente pode ter a mesma silhueta. ArbustoArt dispõe de ArbustoVolume e BambuArt de Flexivel conforme o ramo. ValeTerrain.cs perto de 290 usa desenhos de pinheiro e bambu no prólogo. Não comprova igual variedade em Planícies.
5. Em src/Elements/Rocks, RochaArt seleciona RochasCodigo ou raster como 4_3 e 4_4. RochaTalhadaArt e JazidaArt também distinguem apresentação. Preservar as matrizes minerais, a progressão de dano e a distribuição do 09 (236c712). A trilha e os ramais do 10 (8f62493) orientam áreas livres, sem regravar rota ou alterar Juca.

## Diagnóstico localizado

|Observação|Causa e histórico|Efeito e encaminhamento|
|---|---|---|
|Copa cobre o herói na imagem 4|Em BosqueDesenho.Desenhar, a partir de 89, a referência de WorldElement alimenta a visibilidade mesmo sem argumento. SobreHeroi e Encobre distinguem fios e copa, com aproximação gradual a 0,43 a 3/s e tronco sólido. NaturezaRaster.Arvore desenha uma imagem única. Diferença confirmada desde a coexistência PNG/Código, atribuição da captura provável.|Usar Código por padrão. Para comparação PNG, máscara da copa ou manter o original documentado. Não tornar troncos transparentes por inteiro.|
|Poucas formas no bosque|3a02a91 adiciona dez definições de teste. b679f0a separa Dois Cumes. Seleção e reutilização PNG confirmadas.|Recuperar silhuetas como variações gráficas estáveis em vez de liberar novos recursos. Ver inventário.|
|Sombras triangulares na lama da imagem 6|PlainsShadows._Draw projeta desde o pé com SceneLight.Shadow(foot) × 38 e polígono de seis pontos. NaturezaRaster recorta pixels úteis e usa by=-3. O estreitamento é compatível com a cunha. Afastamento real do nó não demonstrado. 6353232 protege referências.|Unir raiz e contato, separar penumbra e copa. Alternativa de baixo custo é suavizar apenas a ponta.|
|Solo nu e margens geométricas|ChunkGround.DrawTile encerra o ramo de lama cedo. Ambient.GrassSway restringe altura nas vias e vila. ChunkGround.Riacho.DrawWaterTile mistura vau sobretudo no eixo norte–sul. Histórico 67b2ae7 e 62fb04e.|Adicionar bordas contínuas e vegetação úmida decorativa. Manter a leitura do piso e a travessia.|
|Vila quase sem estrato médio|StampVillage limpa características aleatórias no perímetro. A construção manual já inclui alguns detalhes. Histórico 0b815db e c03d78e.|Preferir jardins ancorados a sorteio irrestrito. Ver plano do Cais.|

## Os pequenos sinais junto das pedras

A touceira de pontas vermelhas é compatível com **Grama de Sangue**. Em PlainsGenerator.cs perto de 577 o ramo Boulder consulta herb_near_boulder de assets/data/plains/plains_worldgen.json (0,75), Roll 13 e deslocamento (15,3). É uma chance condicional, sem promessa de 75% de todas as pedras visíveis. PlainsWorld.ItemOf associa Herb a grama_sangue e Branch a galho_rijo. Em src/Plains/Pickup.cs, _Draw faz as cinco nervuras vermelhas e distingue sílex com brilho, galho e exibição de IconItem em vitrine. Repetição junto a rochas é prevista pela geração. Não há evidência de vazamento geral de ícones da interface.

Separar o galho bifurcado com contato marrom, o sílex de aresta fria, a erva com base vegetal e ponta rubra, o minério ligado à matriz e as lascas transitórias das rachaduras do 09. Manter itens largados reconhecíveis e indicação de interação na seleção. Sem identificação de alvo, um ponto isolado pode ser cascalho, espólio ou detalhe do chão. Não atribuir inventário a cada pixel. Alternativa conservadora mantém o desenho e acrescenta só contato. Recomendação 10B preserva posição, quantidade, alcance e coleta.

## Limites da entrega

Revisão estática direta, sem revisor independente. Inspeção de histórico dirigida pelos caminhos, commits e termos relevantes, sem reexecução de versões antigas. Conferência visual no navegador das 18 composições e controles variados, incluindo camadas, horas e escalas. Favorito e exportação exercitados com gravação e download interceptados. Importação privada, persistência real entre sessões, gestos em todos os dispositivos e fidelidade em Godot continuam sem validação integral. Sem compilação, jogo, simulação ou testes de produção. Nada foi aprovado para implementação.

[Prancha](2026-12-19-atelier08r.html) · [Auditoria](2026-12-19-atelier08r-flora.md) · [Decisões](2026-12-19-atelier08r-decisoes.md)
