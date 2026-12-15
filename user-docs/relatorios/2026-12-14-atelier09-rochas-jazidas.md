# Ateliê 09 · Pedra, veio e ofício

## 15/12/2026 · Encerramento e aprovação estética final

**Direção C oficial do SpiritOfMurin.** O criador aprovou as rochas, o encaixe das jazidas e a progressão visual da mineração. A campanha já seleciona Código em novas jornadas e respeita a preferência salva ao continuar. Shift+F4 mantém a comparação com PNG.

### Conferência final

- Base 6b0a034. Quatro commits revisados para incorporação linear à main. 79033b0 traz a auditoria e a prancha, 2955e06 implementa a arte, dc25402 corrige a pista de Brasa e 7e69767 documenta a implementação.
- As 36 matrizes Veio*Art.cs e os PNGs permanecem idênticos à base. Os 24 JSON identificados no histórico de f4ccf41 permanecem idênticos aos daquele commit. A revisão geológica continua em tarefa separada.
- Revisão estática direta, sem revisão independente. Não identifiquei regressão bloqueante. A cota de criação, o reaproveitamento por lado de luz e o limite de imagens estão descritos abaixo. O cache retém texturas entre blocos. O custo de atualizar pedras visíveis, o uso real de memória e os picos na troca de luz continuam sem medição.
- Fechamento documental, sem alteração de código ou nova compilação. Permanecem válidos os resultados de compilação da implementação abaixo. Os hashes SHA-256 das três edições pessoais foram conferidos. A aprovação visual não encerra as verificações funcionais.

## Implementação e acesso

[Antes e depois](2026-12-14-atelier09-rochas-jazidas.html) · [Validação manual](../tasks/testes-pendentes.md#ateliê-09) · [Geologia futura](../tasks/atelier09-geologia-futura.md)

**Direção aprovada em lote** · 1C, 2B, 3B, 4B, 5A, 6A e 7A. Branch de origem atelier/rochas-jazidas-mineracao.

### Onde olhar

Na tela inicial, abra **Galeria de elementos** e procure as rochas e jazidas. Use **Shift+F4** para comparar Código e PNG. Para ver a escolha por habitat, visite as margens, lama, vegetação densa e Encosta Cinzenta na campanha. A Galeria e a Inspeção permitem conferir peças isoladas. Fora do mapa, sem perfil atribuído, o desenho depende da variação. A prancha é uma reprodução HTML independente, com luz e danos ilustrativos. Se já estava aberta, recarregue.

### Revisão estática direta

- [PlainsWorld](../../src/Plains/PlainsWorld.cs) atribui o perfil após a seleção da pedra. [Afloramento](../../src/Elements/Rocks/Afloramento.cs) dá precedência ao bosque e à encosta, usa uma amostra vizinha na grama para transição e encurta o Dente junto à trilha, travessia ou vau. Mantém o pé, aproxima as bases das Irmãs e limita Ombro e Barranco a ±12 px antes do contorno e detritos. Sem mudar colisão ou alcance.
- [JazidaArt](../../src/Elements/Minerios/JazidaArt.cs) assenta os trechos originais em abas de pedra com oclusão e lascas. Mantém cores de dados e evita pintar sobre os pigmentos do veio. Ruptura e cascalho reaproveitam o desenho anterior. Os 36 arquivos de matrizes e seus PNGs ficaram intactos.
- [WorldElement](../../src/Elements/WorldElement.cs) usa o clarão de trabalho aceito para emitir cinco lascas. Em Código, a pedra comum progride de íntegra para marca, avanço, ramos, fenda com fragmento e ruptura em 0–5 unidades. Jazidas seguem a fração real de resistência. Em PNG, as marcas receberam posições independentes da contagem. Trabalho, chave do local, gravação e remoção seguem as regras anteriores. Persistência em execução ainda precisa de confirmação.
- Projeção única pelo sistema existente. A textura leva contato curto. A pedra em repouso verifica mudanças de lado, calor e chuva em intervalos de 0,24 s quando visível e ativa. A cena continua responsável pelo anoitecer. Sem alteração do protagonista, vegetação, ferramentas, durabilidade, recompensas ou geração.
- **Memória RGBA8 estimada** · 48 × 40 × 4 = 7.680 bytes por pedra. Dez perfis e o Dente baixo × seis variantes × dois lados = 132 imagens, 1.013.760 bytes. As 36 jazidas têm duas faces de luz cada, (largura + 18) × (altura + 8) × 4 por imagem, 564.384 bytes totais. Novos caches somam até 1.578.144 bytes, sem custos do motor, buffers transitórios ou caches anteriores. Imagens compartilhadas permanecem pelo ciclo do registro, sem referências a nós de cena ou descarte ao sair do bloco. Os buffers de pixels temporários ficam disponíveis para coleta após a conversão. VolumeKit limita as criações e reagenda desenho com luz oposta ou desenho anterior enquanto falta cota. Progresso, hora e posição não criam chaves.
- Brasa agora orienta procurar indícios minerais, cavar com pá e extrair com picareta se houver jade. Fontes e probabilidades abaixo. Só a fala foi alterada no JSON do vilarejo. Nenhum dos 24 arquivos de distribuição mudou. A futura redistribuição será exclusiva de novas jornadas inicialmente.

**Compilado e revisado. Validação no jogo aguarda o criador (checklist abaixo).** Uma execução de `dotnet build --no-incremental`, zero erros e dois avisos em arquivos intocados, CS0108 em InventarioCheck.cs:160 e CS0219 em TechCheck.cs:143. Sintaxe do script HTML conferida estaticamente. Sem revisão independente, testes, simulações, Godot, jogo, Painel ou medição de FPS.

- [ ] Conferir silhuetas, luz e leitura em escala real na Galeria e em campanha.
- [ ] Conferir trabalho parcial, reentrada, saves e encomenda conforme o roteiro vinculado.
- [x] Acabamento aprovado pelo criador em 15/12/2026.

---

## Arquivo histórico · diagnóstico anterior à implementação

14/12/2026 · Etapa 1 · [Prancha interativa](2026-12-14-atelier09-rochas-jazidas.html) · [Sete decisões](#decisoes) · Base 6b0a034, com o mesmo jogo do fechamento 64682d4.

**É possível encomendar o Machado de Jade sem possuir o machado.** O jogador que procurar somente cristais verdes na superfície seguindo Brasa pode voltar sem nada. A jade pequena e a média saíram da escolha de rocha exposta. A pá ainda pode revelar ambas no bosque e na margem. Há também jade pequena enterrada nos arbustos e jade grande no subsolo. Nenhuma dessas rotas garante duas unidades em toda semente.

**Recomendação imediata** · Aprovar o encaixe C em Código e corrigir a pista. Reservar as mudanças de oferta para novas jornadas com tabelas versionadas. O estilo PNG e a distribuição precisam de decisões próprias. Nada foi aplicado ao jogo.

Abra a prancha local por duplo clique. Comece em 1×, escolha uma pedra, alterne A, B e C e ligue Medidas. No catálogo, selecione uma das 36 peças para comparar as cinco leituras e o item. Em Picareta, use os botões ou escolha um quadro. No fim, filtre os 24 arquivos históricos ou apenas as linhas propostas. O GitHub mostra o código-fonte do HTML.

## D10 · Da primeira ferramenta até Brasa

**Código confirmado** · [Itens e receitas](../../assets/data/plains/plains_items.json), [escavação](../../assets/data/plains/plains_escavacao.json), [ordens de Brasa](../../assets/data/plains/plains_vilarejo.json) e [Machado de Jade](../../assets/data/equipamento/ferramentas/machado_jade.json).

1. Recolher 3 sílex soltos e 1 galho rijo para picareta_pedra. A receita evita precisar minerar a própria ferramenta. Não contar com o sílex dentro das pedras fixas para dar o primeiro golpe. A Lapidada requer 1 vara de bambu, 2 pedras brutas e 1 tira. A Pá Velha vem do lamaçal do javali, com posição procurada por [OldShovelTile](../../src/Plains/PlainsGenerator.Dig.cs).
2. Procurar indício mineral em terreno permitido. O sinal surge em espaço livre por SignAt e DigRules.SignFor. Rolagens 70 e 71 separam presença e tipo. Excluem-se áreas iniciais protegidas, fixas, bloqueadas, travessias, água, vau, bocas de caverna e partes de lagos com juncos, vista ou patos. DigRefusal também protege tocas e outros pontos ocupados. A leitura depende das habilidades. Um sinal não promete minério.
3. A Pá Velha tem potência 1, alcance 20 e vigor configurado 3. Trabalho de solo 2 na margem e no bosque, 3 nos arbustos. [DigAt e Reveal](../../src/Plains/PlainsGame.Dig.cs) usam [DigRules.FindFor](../../src/Plains/DigRules.cs). A tabela mineral disputa 6 de peso de veio com 9,5 de itens. Livre e vegetal têm peso de veio zero. A segunda escolha ordena IDs positivos e trabalháveis do habitat. O resultado fica no registro. PlainsWorld.NewVein cria a rocha revelada. A pá não a extrai.
4. Usar picareta. A Escama de Jade exige 6 de trabalho e rende 1 jade. O Leque da Carpa pede 9 e rende 1–2. A Cauda da Ascensão pede 14 e rende 2–4, com bônus possível de 1, base 15%, +3 pontos por sorte, teto configurado de 50% antes de ajustes de ofício. Todas rendem também pedra. Uma Escama deixa faltando 1 jade. Duas Escamas bastam. Um Leque pode exigir outra viagem.
5. Para a tora, o machado de pedra usa 2 sílex e 2 galhos. Uma pele rasgada rende 2 tiras e um couro rasgado rende 3. Há também tira à venda por 3 moedas, custo separado. Levar **2 jade_bruta, 1 tora, 1 tira_amarracao e 24 moedas**. [SmithRows, PlaceOrder, OrderIsReady e PickUpOrder](../../src/Plains/PlainsGame.Village.Smith.cs) exibem a pista, conferem expediente das 6h até antes das 21h, materiais e saldo, recusam duplicata, descontam taxa e ingredientes e registram VillageDawns. Depois de 1 amanhecer, retirar no expediente. Sem espaço na bolsa a peça permanece com Brasa. AddItem cria a unidade, potência 2 e durabilidade 150. Jade para reparar é uma necessidade posterior.

### Frequência condicional calculada

| Habitat | Sinal em local elegível × fração mineral | Pequena + média entre veios enterrados | Jade dado indício mineral |
|---|---|---|---|
| bank | 2% × 60% | (0,25 + 0,10) / 3,27 | 6 / 15,5 × 0,35 / 3,27 ≈ 4,14% |
| bushes | 1% × 30% | 0,20 / 0,74 | ≈ 10,46% |
| orvalho | 1,5% × 50% | (0,35 + 0,15) / 0,85 | ≈ 22,77% |
| grass, mud, encosta | 1,2% × 50%, 2,5% × 40%, 4% × 85% | 0 | 0 |

**Inferência** · Entre indícios minerais já encontrados, a tabela favorece o bosque. Esses quocientes descrevem intervalos nominais de seleção. Número de locais livres, semente, exclusões, acesso, achados já retirados e correlação espacial impedem prometer uma taxa de sucesso por expedição. Um mesmo ponto usa semente e ID estáveis.

[EnterCave](../../src/Plains/PlainsGame.Cave.cs) exige acesso à boca. [CaveLayout](../../src/Caves/CaveLayout.cs) reserva pelo menos um ponto por layout pela quantidade configurada. [CaveWorld.CaveRoll](../../src/Caves/CaveWorld.cs) combina semente, lugar e veio#n. [EnterDungeon](../../src/Plains/PlainsGame.Dungeon.cs) depende de caverna e passagem liberada. [DungeonLayout](../../src/Dungeons/DungeonLayout.cs) e [Sulco](../../src/Dungeons/DungeonLayout.Sulco.cs) reservam veio#0. [DungeonWorld](../../src/Dungeons/DungeonWorld.cs) e CaveWorld chamam [Underground.LargeVein](../../src/World/Underground.cs), filtrando rocha com Veined. A grande tem peso 0,25 de 2,72 em cada uma dessas tabelas, cerca de 9,19% por escolha válida. A tabela tumulo também existe, mas não encontrei chamada equivalente que comprove essa rota em campanha. Não há exigência do Machado de Jade para a descoberta nem para a picareta. O [LEIA-ME](../../assets/data/elements/LEIA-ME.md) ainda descreve o subsolo como futuro.

**Pista proposta A** · “No Bosque do Orvalho ou na margem, procure indícios minerais. Cave com a pá. Se aparecer jade, quebre com a picareta.” Preserva a economia. Conferir também o campo onde da ferramenta, que menciona túmulos. A frase atual vem de smith.orders[].hint, exibida por SmithRows. Não localizei outra tradução literal ativa. **B** acrescentaria “Às vezes há uma escama exposta no anel do bosque” somente com a tabela nova. **C** acrescenta as duas linhas opcionais de diversidade abaixo. [Recorte de Brasa](2026-12-14-atelier09-rochas-jazidas.html#brasa).

## D11, D13 e D14 · O que mudou no terreno

**Histórico** · [36a4c58](https://github.com/RaulDuque/SpiritOfMurin/commit/36a4c58) → [90ffcb5](https://github.com/RaulDuque/SpiritOfMurin/commit/90ffcb5) altera a apresentação em JazidaArt e mantém os 36 JSON minerais. A mudança efetiva dos 24 é [f4ccf41](https://github.com/RaulDuque/SpiritOfMurin/commit/f4ccf41). Os 12 grandes não mudaram. Dos 24 pequenos e médios, 21 ficaram só na encosta e três sem habitat direto, jade pequena, média e estanho pequeno. As médias de ferro e quartzo chamam-se rocha_ferro e rocha_quartzo. A classe artística identifica o porte. A [tabela filtrável](2026-12-14-atelier09-rochas-jazidas.html#pesos) cobre os 36 IDs e a pedra concorrente, com o peso da pá em coluna separada.

**Código confirmado** · [RawFeaturesAt](../../src/Plains/PlainsGenerator.cs) decide primeiro a categoria. [PlainsWorld.MakeElement](../../src/Plains/PlainsWorld.cs) resolve a família. [ElementCatalog.Family e Pick](../../src/Elements/ElementDef.cs) excluem SoTeste, ordenam por ID ordinal e dividem a massa entre pesos positivos da mesma família, com RollAt(tile,50). Se orvalho ou encosta não tiver opções usa grass com o mesmo valor. Depois há a primeira definição disponível da família. [Parâmetros da Planície](../../assets/data/plains/plains_worldgen.json).

| Local | Etapa anterior à escolha da definição | Soma de pesos de rocha antes → hoje |
|---|---|---|
| grass | Campo aberto fora da clareira, intervalo Boulder 0,012 | 4,555 → 2 |
| bank | 0,045, exceto áreas protegidas. Pinheiro suprimido | 6,19 → 2 |
| bushes | 0,03, disputa inicial com fauna e vegetação | 2,88 → 2 |
| mud | 0,015, lama acessível | 4,62 → 2 |
| [orvalho](../../src/Plains/PlainsGenerator.Grove.cs) | GroveFeatures reserva Anciãos, manada e árvores espaçadas. Anel fora do pasto e a mais de 1,5 da entrada, arbusto antes da pedra de intervalo 0,03 | 1,10 → 0 direto, recorre a grass de soma 2 |
| [encosta](../../src/Plains/PlainsGenerator.WolfDen.cs) | DenFeatures reserva matilha e entrada rochosa, verifica árvores e usa RockChance 0,16 além de 2,2 do centro | 5,61 → 1,200002 |
| Subsolo | Posições próprias, sem pedra comum | 2,72 → 2,72 por tabela |

Nos quatro terrenos comuns o rolo 10 percorre sílex, galho, pinheiro, pedra, arbusto, toca, raiz e javali, subtraindo intervalos. Antes vêm objetos fixos, áreas especiais, solo caminhável, restrições do prado e lago. Espaçamento de animais e NearBank podem deixar o espaço vazio. Trilha, travessias e ocupações também restringem a oferta. Não somar árvores ao denominador do segundo sorteio. O campo de pesos não equivale a chance no mapa.

**Conta de controle** · Na encosta a pedra comum permaneceu com peso 1, mas passou de 1/5,61 ≈ 17,83% a 1/1,200002 ≈ 83,33% das rochas. Quartzo pequeno passou de 0,15/5,61 ≈ 2,67% a 0,006508/1,200002 ≈ 0,54%. Obsidiana média de 0,20/5,61 ≈ 3,57% a 0,008677/1,200002 ≈ 0,72%. A pedra aumenta as oportunidades de sílex depois da primeira ferramenta. Veios não substituem a coleta inicial. Quartzo pequeno e médio têm bônus de quartzo com base 8% e 12%. Não tratar o nome do veio como drop garantido.

**Proposta de pesos, sem aplicação** · B cria pedra 2 e jade pequena 0,04 em orvalho. A segunda fica em 1,96% das escolhas de rocha, cerca de 1 em 51. Só inserir jade desativaria a reserva de grass e daria 100% das rochas do anel a ela. C acrescenta quartzo pequeno 0,025 em bank e estanho pequeno 0,02 em mud, 1,23% e 0,99% das respectivas escolhas. São frações pequenas dos antigos 0,60 e 0,40. Pedra cairia de 100% para 98,77% e 99,01%. Manter encosta, obsidiana, grandes e escavação. Os demais retornos ficam adiados. Não há evidência suficiente para chamar esses números de balanceamento definitivo.

**Segurança da jornada** · Mudar só os pesos de rocha preserva a escolha prévia de árvore e as coordenadas do Boulder. Pode, porém, trocar a espécie e a base física da rocha no mesmo boulder@tx,ty. A chave não contém o ID da definição. Trabalho 5 esgotado poderia virar 5/6. Alterar intervalos da primeira etapa também deslocaria categorias. Recomendo congelar a versão atual para jornadas sem versão e usar um conjunto separado somente nas novas. A alternativa de salvar ID por ponto visitado exige inventário completo das áreas antigas e não protege pontos nunca gravados. Não inferir visita só por trabalho positivo.

[P4 c034088](https://github.com/RaulDuque/SpiritOfMurin/commit/c034088) e [D13–D14](../../promptgpt/auditoria-pos-openbot-decisoes.md) preservam areia sem árvores, trouxa, vegetação e prado inicial. As duas pedras fixas junto à erva e nos Campos das Tocas usam ForcedBoulderElement = pedra e não participam do sorteio. Não ocupar apoios da vala, escarpa, sinais da Mestra, Gruta do Eco, Sulco, pegadas ou avisos de animais.

## D12 · Procedência, arte e interação

**Confirmado** · [ElementArts.Get](../../src/Elements/ElementArt.cs) liga a arte à classe. [Prefs](../../src/Save/Prefs.cs), [CampaignRoot.NewGame e Continue](../../src/Campaign/CampaignRoot.cs) e [EstiloNatureza.IniciarJornada](../../src/Player/Visual/EstiloPersonagens.cs) prevalecem sobre o diagnóstico antigo de PNG inicial. Nova jornada usa Código em memória. Continuar retoma a preferência, inclusive PNG. Shift+F4 alterna e grava. Referências aprovadas do [Ateliê 08](2026-12-14-atelier08-natureza-viva.md) e [Art Bible §6.6](../../design/art/art-bible.md) preservadas.

| Objeto e local | Código | PNG ou outra rota |
|---|---|---|
| Pedra comum, inclusive as duas fixas | [RochaArt.Draw](../../src/Elements/Rocks/RochaArt.cs) → [RochasCodigo.Rocha](../../src/Elements/Rocks/RochasCodigo.cs) usa perfis Exposta, Enterrada e Fraturada | Família 4, tamanhos 3 ou 4. Ferrugem usa 2. Quebra com Entulho |
| Jazida da campanha, pá ou subsolo | [JazidaArt.Draw](../../src/Elements/Minerios/JazidaArt.cs) → RochasCodigo.Jazida. As 36 classes Veio…Art passam linhas e cores, convertidas em trechos, com x menos meia largura inteira e y menos altura. Os pigmentos f e g podem receber rust e vein | Cristal atrás de rock4_4, _3 ou _2 em P, M e G. Pé da pedra em −2, cristal mais 16, 18 ou 29 px acima, tamanhos 4, 3 e 3. Mesmo preto para carvão e obsidiana, mesmo branco para prata e quartzo |
| Dez especiais SoTeste | [RochaTalhadaArt](../../src/Elements/Rocks/RochaTalhadaArt.cs) e Talhada usam PixelForma e paleta próprias. Colmeia de Basalto tem resistência 7 e picareta. Cinco possuem resistência zero | Família por classe e tamanho por largura. Colmeia usa rock8_2. Manter desenhos especiais separados dos dez estudos comuns |
| [Galeria e Laboratório](../../src/Plains/PlainsGame.TestMap.cs) | Galeria enumera All.Values, inclusive SoTeste. Laboratório começa vazio, cena opcional serve para inspeção | Selecionar ou colocar um exemplar não o torna obtenível na campanha |
| Vale e travessias | [ValeTall](../../src/Vale/ValeTerrain.cs) tem rocha própria. [Obstacle](../../src/World/Obstacle.cs) pode desenhar decoração sem definição | Não atribuir trabalho, saque ou esgotamento a cenário decorativo |

**Acervo** · As 36 classes dedicadas não mudaram entre 36a4c58 e a base atual. No diretório de fontes minerais mudou JazidaArt. A [prancha](2026-12-14-atelier09-rochas-jazidas.html#catalogo) extrai malhas e paletas literalmente, com SHA-256 de cada arquivo. Em Código usa o caminho ativo apesar do comentário antigo de JazidaArt. PNGs incorporados dos diretórios rochas e cristais, recorte alfa no navegador. Ícones de [ItemIcons](../../src/Game/ItemIcons.cs) por item obtido, incluindo IronOre, quartzo por retângulos e fragmento espiritual. A Colmeia usa malha sem todos os efeitos de ferrugem. As cenas são montagens. A silhueta e o cinza são filtros de análise. Nenhum anexo privado foi incluído.

Referências do [acervo de cultivo](../assets/mundo/minerios/Minerais-de-Cultivo/) e [Jazidas Murim](../assets/mundo/minerios/Jazidas-Murim/) são pranchas compostas. A coluna original representa as fontes individuais registradas em C#, sem alegar equivalência pixel a pixel com recortes externos. A [recuperação](2026-12-12-recuperacao-pos-openbot.md) preservou a linha de trabalho som_pedras e o desenho de volume. A versão atual de RochasCodigo difere da tag recuperacao-08ac1f0-som_pedras. Priorizei o caminho atual, o orçamento compartilhado e a leitura do pé. A referência histórica de pedra comum inquebrável foi superada pela [correção de 06/12](2026-12-06-pedra-quebra-com-picareta.md).

### Golpe, recompensa e retorno

- [pedra.json](../../assets/data/elements/rochas/pedra.json) e [WorldElement.UpdateShape, Strike e _Draw](../../src/Elements/WorldElement.cs). Pé local (0,0), meia largura 12 px, altura 13 px, corpo 24 × 13 e base esgotada zero. [PlainsGame.Combat](../../src/Plains/PlainsGame.Combat.cs) usa Player.InBladeArc sobre o pé deslocado 4 px para cima com raio máximo entre 6 e BaseHalfWidth. Alcance de ferramenta 20 px. O arco e a origem importam. Um desenho mais largo não pode criar um bloqueio aparente.
- [StrikeElement, TrainWork, OnElementUsedUp](../../src/Plains/PlainsGame.Interaction.cs) consultam [ResourceRules.Strike, Progress e Yield](../../src/Elements/ResourceRules.cs). A picareta básica sem reforço trabalha 1, com 50 de durabilidade e desgaste 1. Reforço usa [ToolKiForStrike](../../src/Plains/PlainsGame.ToolKi.cs) e desgaste configurado 2. A prática segue a diferença real de trabalho. Não contar recusa como dano. WearHandOnce evita consumo repetido e SwappedThisSwing impede reaproveitar a reserva no mesmo golpe. Conserto da básica usa 1 sílex para restaurar 20 de referência. Preservar limites, desgaste, assistência do ferreiro e troca por unidade.
- Ao completar 5, a pedra comum concede 2–3 pedras brutas, 1–2 sílex e 3 XP. Inventory.Add recebe os itens. WorldElement separa Standing, Falling e Depleted, quebra de rocha em 0,45 s. Rocha conserva fissuras na primeira fase e passa a entulho. Talhada comprime a matriz e deixa seis lascas. Jazida baixa os trechos e deixa fragmentos da paleta. PNG usa lascas de pedra e cristal nas jazidas. Não emitir saque no redesenho.
- [SaveWork](../../src/Plains/PlainsGame.Cave.cs) distingue trabalho de superfície por PlaceId, veio@x,y da escavação e PlaceState.Worked pelo sufixo do veio embaixo. [Meditate e Snapshot](../../src/Plains/PlainsGame.Journey.cs) levam inventário, WorkSnapshot, escavações, lugares e SnapshotVillage à gravação. [SaveGame.Save e Load](../../src/Save/SaveGame.cs) e [Ateliê 06](2026-12-03-atelier06-integridade-jornada.md) separam principal, temporário e cópia anterior. [PlainsGame](../../src/Plains/PlainsGame.cs) chama RestoreWork e Inventory.Restore. Renderizar o valor lido, inclusive quando a recuperação voltar de 3/5 para 1/5. Os quadros são exemplos documentais. Nenhum save foi aberto.

### Custo e legibilidade

[VolumeKit](../../src/Elements/Flora/PinheiroArt.cs) compartilha cota 8, atendendo integralmente o primeiro elemento. Em falta, Substituir procura alternativa já pronta, RochaProvisoria mantém o pé visível e Retomar agenda novo desenho com verificação de instância. [SceneLight](../../src/Plains/SceneLight.cs) informa o lado e o calor. [PlainsShadows](../../src/Plains/PlainsShadows.cs) projeta a partir da base. Não duplicar essa sombra na textura. [NaturezaRaster](../../src/Elements/Flora/NaturezaRaster.cs) guarda recortes, tenta descompressão e original, descarta imagens intermediárias. A malha mineral em Código percorre trechos e pode brilhar. Não atribuir o cache da pedra comum a todos os minérios.

**Estimativa** · AssarPedra usa 64 × 44 × 4 = 11 KiB RGBA8 e entulho 64 × 24 × 4 = 6 KiB por imagem. Há ainda buffer CPU quando keep é verdadeiro e uma possível textura branca de impacto. Marcas, variação, lado, calor em quatro passos, tamanho e fissura multiplicam as entradas residentes. O estágio de rachadura atual usa teto de progresso × 6, diferente das cinco unidades da pedra. Dez perfis com duas luzes em 64 × 44 custariam 220 KiB só para uma camada da GPU. Não multiplicar novamente por todos os estágios sem necessidade. Proponho corpo estável, sobreposição de danos e lascas independentes, sem chaves de posição, tempo ou progresso contínuo. Conferir contorno extremo e fragmentos fora do pivô antes de fixar dimensões. Sem medição de FPS ou memória.

**Histórico consultado** · [Recursos](../../design/gdd/world-resources.md), [materiais raros](../../design/gdd/materiais-raros.md), [T15](../../promptgpt/T15-decisoes-pendentes.md), [Cais](2026-12-05-t15-cais-da-lanterna.md), [Cais em campanha](2026-12-08-cais-jogavel.md), [T18b](2026-12-02-t18b-durabilidade-armas.md) e [T18c](2026-12-05-t18c-materiais-raros.md). A indicação de jade pequena exposta no bosque é histórica. A fala e o catálogo de hoje precisam ser reconciliados.

<a id="decisoes"></a>
## Sete decisões para aprovação

| Nº e recorte | Opções | Recomendação e consequência |
|---|---|---|
| 1 · [Perfis](2026-12-14-atelier09-rochas-jazidas.html#perfis) | A margem, B encosta, C por habitat | **C**. Laje e Seixo no vau, Enterrada e Barranco na lama, Testemunha e Ombro no bosque, Dente, Irmãs, Costela e Cunha na encosta. Transição de altura e desgaste no campo. Reutilizar Exposta, Enterrada e Fraturada sem novos IDs. |
| 2 · [Porte](2026-12-14-atelier09-rochas-jazidas.html#campo) | A manter estudos, B ajustar, C retirar perfis | **B**. Aproximar as bases das Irmãs, conter o Ombro e o Barranco nos 24 px sólidos junto ao pé e reduzir a ponta do Dente perto de passagens. Manter as colisões. Musgo oliva em manchas, jade fria e recortada. |
| 3 · [Originais](2026-12-14-atelier09-rochas-jazidas.html#catalogo) | A manter ambos, B encaixe Código, C também adaptar PNG | **B**. Aprovar primeiro o suporte com a matriz intacta. C reduziria ambiguidades entre pares no PNG, mas muda a comparação histórica e requer autorização própria. |
| 4 · [Progresso](2026-12-14-atelier09-rochas-jazidas.html#golpe) | A atual, B dano de origem fixa, C somente barra | **B**. Quina, extensão até a face, ramo, fenda com lasca, cascalho. Ajustar por progresso efetivo e máscara da espécie. Sem dano na recusa. Lascas transitórias só no impacto. |
| 5 · [Brasa](2026-12-14-atelier09-rochas-jazidas.html#brasa) | A pista, B pista e jade rara, C ampliação seletiva | **A agora**. A pá já funciona como via prevista no código. B é a segunda escolha se 6 e 7 autorizarem geração segura. Preservar a receita. |
| 6 · [Oferta](2026-12-14-atelier09-rochas-jazidas.html#pesos) | A manter pesos, B só par pedra e jade, C incluir quartzo e/ou estanho | **A nesta rodada**. Permite aprovar arte e pista sem afetar oferta. Se B, exigir o par 2 + 0,04. Se C, indicar quais das linhas adicionais entram. |
| 7 · [Continuidade](2026-12-14-atelier09-rochas-jazidas.html#pesos) | A novas jornadas, B congelar pontos registrados, C nenhuma mudança | **A se houver redistribuição**. Jornadas anteriores continuam com o catálogo anterior. B depende de registros completos e pode trocar rochas vistas sem trabalho. C elimina custo de versionamento e adia diversidade. |

Resposta sugerida, ainda sem aprovação

```text
1 C
2 B
3 B · manter PNG
4 B
5 A · corrigir somente a pista
6 A · manter pesos
7 A · somente novas jornadas se houver mudança futura
```

## Limites e integridade

Revisão estática direta, sem revisão independente. A política do navegador integrado bloqueou file://. Sintaxe do JavaScript conferida sem executar a página. Aparência, teclado, controles, correspondência em execução e desempenho não foram observados. Sem compilação, testes, simulações, jogo, Godot ou Painel. Sem alteração em C#, dados, artes, preferências ou jornadas. Abaixo, SHA-256 das fontes locais e das três edições pessoais para conferência, sem anexar os conteúdos pessoais.

<details><summary>Edições pessoais · antes e depois idênticos</summary>

```text
7010dbf770aa6efd1d294f6108f5e05d2c5232bc056db1b19bd626af852f74ad  PainelDeTestes.exe
5c63e6ba2d86bca9b087ec9fa866ab32db2dcbe6b996a0abafefa8bf23452e1f  docs/design/murim/README.md
15bec7b18269cb6a3f6adadcc10a188e7b4773f03631126e67133859ebab0886  docs/design/murim/tecnicas/01-artes-marciais-e-combos-secretos.md
```

</details>

<details><summary>Fontes, símbolos e integridade das 36 jazidas</summary>

| Fonte C# e símbolo | ID de dados | Tamanho da malha | SHA-256 |
|---|---|---|---|
| [VeioCarmesimGrandeArt](../../src/Elements/Minerios/carmesim/VeioCarmesimGrandeArt.cs) | [minerio_carmesim_grande](../../assets/data/elements/minerios/carmesim/minerio_carmesim_grande.json) | 45 × 34 | `4dfeeeef89d0c24f4a313831423665a0ea084083d1e711301bfd0e2c7bcb9797` |
| [VeioCarmesimMediaArt](../../src/Elements/Minerios/carmesim/VeioCarmesimMediaArt.cs) | [minerio_carmesim_media](../../assets/data/elements/minerios/carmesim/minerio_carmesim_media.json) | 27 × 24 | `a15854584a5d374905d3e67a23a8c5867e2a8b8f59ceee156f3ef52e7c711ac8` |
| [VeioCarmesimPequenaArt](../../src/Elements/Minerios/carmesim/VeioCarmesimPequenaArt.cs) | [minerio_carmesim_pequena](../../assets/data/elements/minerios/carmesim/minerio_carmesim_pequena.json) | 11 × 14 | `19042e81a16c8b44a8fd474ae92996e16ce3b86b342280d944ea1bb6553e488a` |
| [VeioCarvaoGrandeArt](../../src/Elements/Minerios/carvao/VeioCarvaoGrandeArt.cs) | [minerio_carvao_grande](../../assets/data/elements/minerios/carvao/minerio_carvao_grande.json) | 59 × 35 | `fc0a9d96fd10704fd7e58501aabac2b9e5ce651486fafd39d5fde79cdab19f06` |
| [VeioCarvaoMediaArt](../../src/Elements/Minerios/carvao/VeioCarvaoMediaArt.cs) | [minerio_carvao_media](../../assets/data/elements/minerios/carvao/minerio_carvao_media.json) | 37 × 17 | `75530417f65fcae789d1a4b8b1710e7301723ba6cb9fdd59cd3d13f323550b1e` |
| [VeioCarvaoPequenaArt](../../src/Elements/Minerios/carvao/VeioCarvaoPequenaArt.cs) | [minerio_carvao_pequena](../../assets/data/elements/minerios/carvao/minerio_carvao_pequena.json) | 20 × 10 | `840b34e12535d379b0ff119c95c24b9e3b8a42e54a40b0dcc4a75263bfb235fa` |
| [VeioCobreGrandeArt](../../src/Elements/Minerios/cobre/VeioCobreGrandeArt.cs) | [minerio_cobre_grande](../../assets/data/elements/minerios/cobre/minerio_cobre_grande.json) | 52 × 52 | `bd4f70236d14c2950477d680e011185ac959aecd3a8b2e146f7f80fcc176934c` |
| [VeioCobreMediaArt](../../src/Elements/Minerios/cobre/VeioCobreMediaArt.cs) | [minerio_cobre_media](../../assets/data/elements/minerios/cobre/minerio_cobre_media.json) | 35 × 37 | `7eb28ca7fcd84668f62934070d047f0f8c7ef8ef9e25e9a65afa931e54381f7e` |
| [VeioCobrePequenaArt](../../src/Elements/Minerios/cobre/VeioCobrePequenaArt.cs) | [minerio_cobre_pequena](../../assets/data/elements/minerios/cobre/minerio_cobre_pequena.json) | 20 × 21 | `2060b1e6f51dd123aed3d752d31ecb9d5522e112e7c94f96dcbab8595cf8da6b` |
| [VeioEstanhoGrandeArt](../../src/Elements/Minerios/estanho/VeioEstanhoGrandeArt.cs) | [minerio_estanho_grande](../../assets/data/elements/minerios/estanho/minerio_estanho_grande.json) | 46 × 43 | `c84485e547d7ec4b09658c926821b8aebda5cbd524ea9f410f62c41b66839b2b` |
| [VeioEstanhoMediaArt](../../src/Elements/Minerios/estanho/VeioEstanhoMediaArt.cs) | [minerio_estanho_media](../../assets/data/elements/minerios/estanho/minerio_estanho_media.json) | 25 × 26 | `56c498de7a8db36cf8c0d476ab586c99797fcdc4ccf728c9c4dc9263af2e8929` |
| [VeioEstanhoPequenaArt](../../src/Elements/Minerios/estanho/VeioEstanhoPequenaArt.cs) | [minerio_estanho_pequena](../../assets/data/elements/minerios/estanho/minerio_estanho_pequena.json) | 9 × 14 | `51deed2d42f5b9c9d06aff97ade012b5d02b89882595b6caa3b1e1a9524f5e5b` |
| [VeioFerroGrandeArt](../../src/Elements/Minerios/ferro/VeioFerroGrandeArt.cs) | [minerio_ferro_grande](../../assets/data/elements/minerios/ferro/minerio_ferro_grande.json) | 65 × 53 | `7987903e37c7e0e46fc3ba66098751304d380171a228a9fe3cf0c955971430ad` |
| [VeioFerroPequenaArt](../../src/Elements/Minerios/ferro/VeioFerroPequenaArt.cs) | [minerio_ferro_pequena](../../assets/data/elements/minerios/ferro/minerio_ferro_pequena.json) | 17 × 16 | `388eb3cce5d86c317d1eabd0bd12b5aa4ec1cf4d1105f32953afeafcf5dd7787` |
| [VeioFerroMediaArt](../../src/Elements/Minerios/ferro/VeioFerroMediaArt.cs) | [rocha_ferro](../../assets/data/elements/minerios/ferro/rocha_ferro.json) | 29 × 34 | `af8534132c0cfb240be45bc8ec8b0c1653741844a6f6015728834b05344cb63e` |
| [VeioJadeGrandeArt](../../src/Elements/Minerios/jade/VeioJadeGrandeArt.cs) | [minerio_jade_grande](../../assets/data/elements/minerios/jade/minerio_jade_grande.json) | 49 × 32 | `b6afdd837247996a89e8bc9fe06f99bfd2371fbdb6774e1f3b7857f4ef1479e3` |
| [VeioJadeMediaArt](../../src/Elements/Minerios/jade/VeioJadeMediaArt.cs) | [minerio_jade_media](../../assets/data/elements/minerios/jade/minerio_jade_media.json) | 31 × 21 | `124ff60ba54b10f454660e9a182113836c09597ae45c745e60ebb294b977f406` |
| [VeioJadePequenaArt](../../src/Elements/Minerios/jade/VeioJadePequenaArt.cs) | [minerio_jade_pequena](../../assets/data/elements/minerios/jade/minerio_jade_pequena.json) | 9 × 12 | `f674cc3a5f2a85167e4bcb8bbb23b3bd596b9de0c770d731154b0f78bb954332` |
| [VeioMithrilGrandeArt](../../src/Elements/Minerios/mithril/VeioMithrilGrandeArt.cs) | [minerio_mithril_grande](../../assets/data/elements/minerios/mithril/minerio_mithril_grande.json) | 40 × 37 | `ca25a00afd2e0338b761115caa6f1c4dd063a496b9221718a29c4f16786da43f` |
| [VeioMithrilMediaArt](../../src/Elements/Minerios/mithril/VeioMithrilMediaArt.cs) | [minerio_mithril_media](../../assets/data/elements/minerios/mithril/minerio_mithril_media.json) | 26 × 24 | `7fa23884d3e4c210eb9f3d294445a77eeae719b7ac3e56f902229ab278f1de9d` |
| [VeioMithrilPequenaArt](../../src/Elements/Minerios/mithril/VeioMithrilPequenaArt.cs) | [minerio_mithril_pequena](../../assets/data/elements/minerios/mithril/minerio_mithril_pequena.json) | 16 × 14 | `37cf816e1115fc3ecb4b57e2d1d91bc475f8b364646efeb219c02662fe952005` |
| [VeioObsidianaGrandeArt](../../src/Elements/Minerios/obsidiana/VeioObsidianaGrandeArt.cs) | [minerio_obsidiana_grande](../../assets/data/elements/minerios/obsidiana/minerio_obsidiana_grande.json) | 52 × 52 | `88c1f0b3445e554412382468d688a725662523fd7a03343b23236cb70c128e59` |
| [VeioObsidianaMediaArt](../../src/Elements/Minerios/obsidiana/VeioObsidianaMediaArt.cs) | [minerio_obsidiana_media](../../assets/data/elements/minerios/obsidiana/minerio_obsidiana_media.json) | 34 × 29 | `666ee7949dc491130eb15a44602da9e04a4c5dc583199f60fe121d93932b8269` |
| [VeioObsidianaPequenaArt](../../src/Elements/Minerios/obsidiana/VeioObsidianaPequenaArt.cs) | [minerio_obsidiana_pequena](../../assets/data/elements/minerios/obsidiana/minerio_obsidiana_pequena.json) | 11 × 18 | `71e7d9237bed48424c72bfb2e5fddc997bdda83d6a2de2dcace8eb61b26ccc78` |
| [VeioOuroGrandeArt](../../src/Elements/Minerios/ouro/VeioOuroGrandeArt.cs) | [minerio_ouro_grande](../../assets/data/elements/minerios/ouro/minerio_ouro_grande.json) | 55 × 27 | `d020b9c176ec2bd8882576e3fbb3277a145b4f2dab25437f6e1c3b9374254371` |
| [VeioOuroMediaArt](../../src/Elements/Minerios/ouro/VeioOuroMediaArt.cs) | [minerio_ouro_media](../../assets/data/elements/minerios/ouro/minerio_ouro_media.json) | 32 × 17 | `4548c2d2474c43e18a7874b0ce58b7e470529ab610c7fd07ea23e942409abd2d` |
| [VeioOuroPequenaArt](../../src/Elements/Minerios/ouro/VeioOuroPequenaArt.cs) | [minerio_ouro_pequena](../../assets/data/elements/minerios/ouro/minerio_ouro_pequena.json) | 12 × 7 | `6e6f5a665d4351093c1b21e6f3f13507a40f72e24076131e0c39aaa932094652` |
| [VeioPedraEspiritualGrandeArt](../../src/Elements/Minerios/pedra_espiritual/VeioPedraEspiritualGrandeArt.cs) | [minerio_pedra_espiritual_grande](../../assets/data/elements/minerios/pedra_espiritual/minerio_pedra_espiritual_grande.json) | 44 × 46 | `85f0ef0a068332485b46b33468ad9ee81c545d0d218a5c33f7ceec0a66efe665` |
| [VeioPedraEspiritualMediaArt](../../src/Elements/Minerios/pedra_espiritual/VeioPedraEspiritualMediaArt.cs) | [minerio_pedra_espiritual_media](../../assets/data/elements/minerios/pedra_espiritual/minerio_pedra_espiritual_media.json) | 27 × 28 | `c5eb527ae7e7625d81b5068fe354b3c809707fadf986c02a7f20aedfb65ca4c0` |
| [VeioPedraEspiritualPequenaArt](../../src/Elements/Minerios/pedra_espiritual/VeioPedraEspiritualPequenaArt.cs) | [minerio_pedra_espiritual_pequena](../../assets/data/elements/minerios/pedra_espiritual/minerio_pedra_espiritual_pequena.json) | 15 × 11 | `0854eaeaab2cf0d3e4eee15fe22240643b482c86a499a6975ea2ac5e19f26d3e` |
| [VeioPrataGrandeArt](../../src/Elements/Minerios/prata/VeioPrataGrandeArt.cs) | [minerio_prata_grande](../../assets/data/elements/minerios/prata/minerio_prata_grande.json) | 47 × 43 | `761d2efe023697d5e0304fa674f33ec6d6c31a5a41d91fc959442f2c2631b710` |
| [VeioPrataMediaArt](../../src/Elements/Minerios/prata/VeioPrataMediaArt.cs) | [minerio_prata_media](../../assets/data/elements/minerios/prata/minerio_prata_media.json) | 27 × 26 | `c1382ed4bd375774e1ae35c98342413ecb9e02927924d74212103bd5f074506d` |
| [VeioPrataPequenaArt](../../src/Elements/Minerios/prata/VeioPrataPequenaArt.cs) | [minerio_prata_pequena](../../assets/data/elements/minerios/prata/minerio_prata_pequena.json) | 11 × 14 | `f80a81e4d838c52f9f045f82e9899cda92dd014d650b297bbbf2089621077ad7` |
| [VeioQuartzoGrandeArt](../../src/Elements/Minerios/quartzo/VeioQuartzoGrandeArt.cs) | [minerio_quartzo_grande](../../assets/data/elements/minerios/quartzo/minerio_quartzo_grande.json) | 67 × 51 | `588b170c3305a0b5d80feb5a71ba3dce89fd1bbde6a08a320113ae4216c0762f` |
| [VeioQuartzoPequenaArt](../../src/Elements/Minerios/quartzo/VeioQuartzoPequenaArt.cs) | [minerio_quartzo_pequena](../../assets/data/elements/minerios/quartzo/minerio_quartzo_pequena.json) | 15 × 16 | `4d0c6ab61ad02cc0507bfeaebe5315c40271b68f8e17c5dae1007b006a8abab3` |
| [VeioQuartzoMediaArt](../../src/Elements/Minerios/quartzo/VeioQuartzoMediaArt.cs) | [rocha_quartzo](../../assets/data/elements/minerios/quartzo/rocha_quartzo.json) | 37 × 31 | `d691e7a3c0537ae59b4648bf09b715d7086d823e808132204a40deba79dc65f5` |

</details>

<details><summary>Fontes compartilhadas e acervo visual consultado</summary>

JazidaArt.Cores, construtor e Draw, RochasCodigo.Rocha, AssarPedra, Talhada, Jazida, Rachaduras e Lascas, ItemIcons e seus mapas de letras. Hashes dos arquivos em disco, incluindo finais de linha.

```text
87f8b1cac3c64871c7f523e87dd868ac29dec24990c55462f21ae7ac87092c83  src/Elements/Minerios/JazidaArt.cs
459ba289c552b73046b1c67b0d321c0335e8e1ea0bea2dbb5e67aac1f6a80cad  src/Elements/Rocks/RochasCodigo.cs
56f7244982351c77ace2c1c16141c99cb1b0c6a1e4e15c183175649847f2e5ae  src/Game/ItemIcons.cs
d16d399ec6f1c4b3ad3c962f765e19c6dda5d4be2b9b5aa68b17afb62a763ad7  src/Elements/Rocks/RochaColmeiaDeBasaltoArt.cs
7b27c5a184c1f4872ee9ab6c56840c7b6e94c20475e81f5d4e47829353cdca11  user-docs/assets/mundo/minerios/Jazidas-Murim/Ferro-e-Quartzo.png
b26cc07d6053af21a6590d38921d1cc60d83219aa46255ecade1170901c01923  user-docs/assets/mundo/minerios/Jazidas-Murim/Outros-Minerios.png
4acff7a5f5f7ab1c1580b5267236e9d2d61a266b2aa712d321d2c99d8166958b  user-docs/assets/mundo/minerios/Minerais-de-Cultivo/Minerais-de-Cultivo-I.png
ffc4db51a1d32ef83a8b084decc770dc0ff18219f793e6d95b345ca3e4eae7a7  user-docs/assets/mundo/minerios/Minerais-de-Cultivo/Minerais-de-Cultivo-II.png
66687703e5e10371da9b58d1768e14f0491d978c7d17b91b54295ce3f2cc1e53  assets/art/natureza/arvores/christmas_tree1.png
3399d223d8c25334e3ebdfcf5aa9d2bcbfa52b708ad6b2995cf675a13c1eb4ab  assets/art/natureza/cristais/black_crystal3.png
9c72219f1321bc47f69a233d8b15cd75b28759f7ebf6a6c226d4bf0fc2644854  assets/art/natureza/cristais/black_crystal4.png
242a388cb33041a2b495a62841d22ec6651e97617ba2e1fdb36f974e3b71bfb1  assets/art/natureza/cristais/blue_crystal3.png
ee76101ee650982d08d64cb59515e1e3ad3bb6b909981a47de141e2758ff25eb  assets/art/natureza/cristais/blue_crystal4.png
edca9b8d95b5e27a40df14adea5a54b90355e22df0593a19925a305698695e98  assets/art/natureza/cristais/dark_red_crystal3.png
48c4901b9cd08be71af81864983b54b06a7941e0291f0066ea8b0dad46e7f900  assets/art/natureza/cristais/dark_red_crystal4.png
e6efd9df557fa4fcacbdb474ded7987322ca3deb66769e2e63ff643f49ed35ca  assets/art/natureza/cristais/green_crystal3.png
786cba586c53c65a03a1d56cd0c71566950ad9577449efb64c8c3da5176ce13b  assets/art/natureza/cristais/green_crystal4.png
b226e0dc7d983851e296ce4c426ee41cec9f09d4b9d210fb2d7ae18e84d2ae29  assets/art/natureza/cristais/pink_crystal3.png
1e0974441fb3e7d595d22c30b00d845c57dc5c3c69c7283d64b9a3b6e408ddfb  assets/art/natureza/cristais/pink_crystal4.png
71d11409873de383fa20d91ca69cfce72e1f307f9f9d8339ce9f883a21a47ee9  assets/art/natureza/cristais/red_crystal3.png
1bafecb9b989062b14038f1c13e1bcaed82e4c406032c07ebb0baf3b875666a1  assets/art/natureza/cristais/red_crystal4.png
f099ecbc4d74be2997781454ed78505820ba319af8752ee4e4bff8da9fa70c79  assets/art/natureza/cristais/violet_crystal3.png
a76d6b47f7ac8da6d90f540812ff71e6c2d8d95d7d015ece74f67d39df33f3b1  assets/art/natureza/cristais/violet_crystal4.png
98689987be9a53b6a43efd84d51b2419e91e6a4c73c06eb2d92431c222cb67cf  assets/art/natureza/cristais/white_crystal3.png
4db993fa15d7c4b378cbec37f89abb331057ed3a5b655febaa314cf696c9f99b  assets/art/natureza/cristais/white_crystal4.png
f6591a50bf353c12bc621402f901e4fbe7fa38590c68f419a83e4b6b49a0d08c  assets/art/natureza/cristais/yellow_crystal3.png
819780ff68d80f3e476342d2d3940050cf43f8d926ae5f171b650811207a3ae0  assets/art/natureza/cristais/yellow_crystal4.png
4d4b2959c5babc009fbb3532b3819eff97aef7e55d31175d84ea3e098f7c194f  assets/art/natureza/cristais/yellow_green_crystal3.png
bda013ac31547ad1a35bd77664ef5e43305415412ae8575222e24d9dd3f4b006  assets/art/natureza/cristais/yellow_green_crystal4.png
c316a2e4f7ce10946eac17d6c3e9b70a5def343051b7f2838915cf1a572171ba  assets/art/natureza/rochas/rock4_2.png
a1c7005b760e6f598959d57fa0536add8e4edc23cbaf7ecfa3feae3b6013d6ad  assets/art/natureza/rochas/rock4_3.png
e78e7557f710f3a375cccf10360007eeafdca8923c1278b8dfbf6734cd5decd2  assets/art/natureza/rochas/rock4_4.png
cfe8e5392f719ce73b2ef56777eb6ceea9de8769ad421a41682433d60cf0d5ae  assets/art/natureza/rochas/rock4_5.png
4bc5fdb83ec30545cb9e9fb03bc4d027a2e4dd7dc6c9609d58cb0f2e5a5e0362  assets/art/natureza/rochas/rock8_2.png
```

</details>
