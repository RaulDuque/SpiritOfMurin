# Ateliê 11E.3 — Estudos de Alta Fidelidade

[Prancha interativa](2026-12-18-atelier11e-repteis-alta-fidelidade.html) · [Atlas anterior](2026-12-18-atelier11e-repteis-atlas.html) · [Estudo original](2026-12-18-atelier11e-repteis.html)

Rodada artística em avaliação. Os doze estudos são propostas. Nenhuma alteração de produção. Comece em 1× com legenda ocultada, alterne silhueta e cor e depois confira articulações em 3× e 6×. O ambiente recompõe elementos das pranchas anteriores. Não é uma captura da campanha.

## O que mudou no desenho

Do Espadachim de HeroiCamadas vem a medida de 48 px e a separação entre planos de roupa aplicada às mandíbulas. NaturezaViva e RochasCodigo orientam os agrupamentos de luz de vegetação e mineral. De LoboArt vem a leitura do pescoço contra o tronco. CervoArt e JavaliArt informam a diferença entre extremidades leves e apoios pesados. CoelhoArt e RaposaArt sugerem defasar os apêndices em relação ao gesto principal. AveArt e FaunaPixel oferecem o paralelo entre abertura de asa e de capuz, com faces distintas e planos próximos e distantes.

No Atlas, serpent() repetia a construção do corpo e a cabeça dependia demais da cor. A nova pele segue distância ao longo do eixo e posição entre dorso e ventre. A espessura varia até a ponta. A cabeça recebe desenho local por espécie. As voltas da píton exigem sombra onde uma massa cobre outra. shell() e dims() favoreciam variações da mesma oval. Agora o perfil do casco, a disposição dos escudos e os apoios separam as famílias. limb() serve para calcular juntas, mas uma nadadeira precisa de superfície contínua e o jabuti de dedos de carga. emblem() perde informação ao resumir uma criatura inteira a um sinal. braid() precisa distinguir quem passa por cima a cada cruzamento. render() deve coordenar composição e luz sem decidir anatomia pelo tamanho do quadro.

## Comparações diretas

A coluna anterior usa os códigos do Atlas em c4746fa. A Jararaca não tinha desenho próprio ali. V04 é apenas uma comparação de família. Os quatro cascos e o comprimento do Imugi são medidas propostas por mim. Comprimento curvo nominal não equivale à largura ocupada na tela.

|Ficha|Anterior|Estudo em px|Leitura e ponto crítico|
|---|---|---:|---|
|[V02 Víbora da Grama](2026-12-18-atelier11e-repteis-alta-fidelidade.html#V02)|V01|80|S compacto e face larga. Em preto, comparar com a Jararaca.|
|[V03 Jararaca](2026-12-18-atelier11e-repteis-alta-fidelidade.html#V03)|V04 Guardiã da Pedra|96|Cunha longa e triângulos. A faixa temporal depende da cor.|
|[V04 Cascavel](2026-12-18-atelier11e-repteis-alta-fidelidade.html#V04)|V06|112|Guizo elevado separa a ponta do dorso. Conferir a articulação em pausa.|
|[V22 Naja Real](2026-12-18-atelier11e-repteis-alta-fidelidade.html#V22)|V22|160|Base do capuz ligada ao pescoço. Comparar garganta e verso.|
|[V26 Píton Reticulada](2026-12-18-atelier11e-repteis-alta-fidelidade.html#V26)|V26|256|Rede sobre a espiral. Observar o peso da segunda volta.|
|[V30 Sucuri](2026-12-18-atelier11e-repteis-alta-fidelidade.html#V30)|V30|384|Corpo espesso e ocelos. A água interrompe o ventre.|
|[V10 Serpente de Jade](2026-12-18-atelier11e-repteis-alta-fidelidade.html#V10)|V02|128|Cristas e focinho estreito. Conferir o recorte sem brilho.|
|[T11 Jabuti adulto](2026-12-18-atelier11e-repteis-alta-fidelidade.html#T11)|T11|48|Domo alto, apoio vertical e patas distantes deslocadas.|
|[T16 Cágado do Riacho](2026-12-18-atelier11e-repteis-alta-fidelidade.html#T16)|T16|36|Quilha baixa e pescoço longo. Dedos discretos em 1×.|
|[T22 Tartaruga Marinha](2026-12-18-atelier11e-repteis-alta-fidelidade.html#T22)|T22|64|Nadadeiras largas em planos opostos. Conferir remada.|
|[T09 Musgo-Antigo](2026-12-18-atelier11e-repteis-alta-fidelidade.html#T09)|T02|42|Coroa vegetal deixa o rosto livre. Comparar com Estudo · tartaruga.|
|[V34 Imugi](2026-12-18-atelier11e-repteis-alta-fidelidade.html#V34)|V34|1.024|Crista, chifres e barbilhões. Sombra restrita à região baixa.|

## Escala e decisões antes de qualquer implementação

Preferência registrada por adultos de 64 px ou mais. Faixas iniciais em px de arco — comuns 64–96, víboras 80–128, najas 96–192, pítons e jiboias 160–320, sucuris 256–512, gigantes 512–1.024, ancestrais 1.024–2.048 e entidades mitológicas a partir de 2.048. Manter os menores no arquivo para possíveis filhotes.

1. **Aprovar o acabamento por ficha ou em conjunto?** Recomendo por ficha. Permite refinar a semelhança das duas primeiras silhuetas sem retrabalhar os cascos. Aprovação conjunta acelera o catálogo mas replica eventuais problemas.
2. **Ancorar o golpe na cabeça ou redimensionar o combate?** Recomendo preservar o ponto lógico e enrolar o corpo atrás dele. A víbora atual tem raio 8, disparo a 36, avanço 10 e ponta a 16 com raio 7 na fase StrikeOut > 0,5. Esticar o alcance junto com a arte mudaria a dificuldade. Um corpo longo poderia parecer atingível longe da cabeça. Exigir revisão de leitura, obstáculos e recorte entre blocos antes da integração.
3. **Ampliar a proteção do casco?** Recomendo manter raio 9, setor frontal de 140° e redução de 90% apenas fechado. A coleta a 28 pode parecer deslocada da erva no casco maior. Reposicionar a erva visualmente custa menos que alterar distância ou guarda.
4. **Gigantes inteiros ou por regiões?** Recomendo desenho por regiões visíveis com continuidade do padrão e sombra nos cruzamentos. Aumenta o custo de composição, mas evita reservar quadros completos por fase. Em casco de 384 px acrescentar suturas secundárias, bordas e colônias de líquen em vez de ampliar os escudos menores.

## Arquivo de identidades

Restituição por nome fornecido pelo criador. Cada linha mostra dois animais independentes que ocupavam o mesmo número. P- reserva o desenho provisório, sem reivindicar recuperação de arquivos de arte ausentes. Favoritos continuam no Atlas antigo com a chave som11efav. A nova prancha consulta uma exportação JSON apenas em memória e mostra a origem c4746fa. Nenhuma troca automática por semelhança de nome.

|Código|Original|Reserva|Protótipo preservado|
|---|---|---|---|
|V01|Serpente da Campina|P-V01|Víbora da Grama|
|V02|Víbora da Grama|P-V02|Víbora Jade|
|V03|Jararaca|P-V03|Campina|
|V04|Cascavel|P-V04|Guardiã da Pedra|
|V05|Serpente Negra|P-V05|Emboscada|
|V06|Serpente Coral|P-V06|Cascavel da Serra|
|V07|Víbora do Bambu|P-V07|Cascavel do Brejo|
|V08|Víbora da Emboscada|P-V08|Coral do Sul|
|V09|Naja|P-V09|Cobra das Pedras|
|V10|Serpente de Jade|P-V10|Víbora do Orvalho|
|V11|Serpente Ancestral|P-V11|Cascavel de Cobre|
|V12|Serpente Espiritual do Murim|P-V12|Serpente da Névoa|
|T01|Tartaruga da Margem|P-T01|Tartaruga de Riacho|
|T02|Tartaruga do Riacho|P-T02|Musgo-Antigo|
|T03|Tartaruga da Mata|P-T03|Tartaruga da Margem|
|T04|Tartaruga de Casco Dourado|P-T04|Guardiã do Riacho|
|T05|Tartaruga Anciã|P-T05|Peregrina das Águas|
|T06|Tartaruga de Pedra|P-T06|Casco Verde|
|T07|Tartaruga de Casco Negro|P-T07|Jardim Ancestral|
|T08|Tartaruga de Jade|P-T08|Guardiã Milenar|
|T09|Tartaruga Musgo-Antigo|P-T09|Casco de Pedra|
|T10|Tartaruga Jardim Ancestral|P-T10|Tartaruga do Orvalho|

## Próximos estudos bloqueados até aprovação

Para a mordedora, bico em gancho, nuca extensível e borda serrilhada. Senhora do Eclipse pede escamas negras em camadas, fendas douradas e olho anular sob maxilar pesado. Tartaruga-Dragão requer pescoço blindado, chifres, barbilhões e garras sob casco monumental. Xuanwu precisa de dois ritmos independentes e oclusão alternada sobre a carapaça negra. Kappa exige postura humanoide, mãos e pés palmados, rosto expressivo e água na depressão craniana. Qinglong precisa de crânio, juba, chifres, bigodes e garras próprios. Zhuque pode partir das articulações de asa do 11D. Baihu pede escápulas móveis, focinho curto e patas felinas. Nenhum desses desenhos foi antecipado.

## Limite da revisão

Revisão direta, sem revisor independente. Inspeção visual dos doze desenhos rasterizados fora do navegador, incluindo silhuetas e poses estáticas. Refinados o encontro do capuz, a sombra do Imugi e a separação dos membros distantes. A ferramenta de navegador falhou na inicialização. Composição final, transparências, controles, leitura de JSON e continuidade temporal ainda precisam de conferência no navegador. Sem compilação ou execução do jogo.
