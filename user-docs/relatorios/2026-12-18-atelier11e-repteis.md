# 11E · Entre pedra e água

18/12/2026 · Fase documental sobre 8184d4c · revisão estática direta, sem revisão independente.

[Prancha](2026-12-18-atelier11e-repteis.html) · [Escolhas](2026-12-18-atelier11e-repteis-decisoes.md) · [Inventário](2026-12-18-atelier11e-repteis-inventario.md) · [Questões para 11G](2026-12-18-atelier11e-repteis-11g.md)

## Origem e fidelidade

O histórico dos dois desenhos remonta a c02d7db. Nos controladores, 407cd68 restringiu redesenhos fora da tela. Não encontrei revisão intermediária dos dois desenhistas para restaurar. O relatório de recuperação de 12/12 situa os 76 anexos fora da árvore pública. Dentro do escopo autorizado não confirmei originais adicionais específicos dessas espécies. O material mais útil é a [prancha T08b](2026-11-28-t08b-prancha-vibora-tartaruga.html). As cinco faixas PNG estão incorporadas no HTML para comparar poses correspondentes. A coluna histórica de retorno serve só de referência para o rastejo.

O herói B, a árvore C e o afloramento vêm das rotinas de prancha preservadas em 11D. O pato é uma miniatura ilustrativa. Capim, margem, caminho e Cais são estudos compostos. Preservar a hierarquia de luz do 08, terreno do 09, sinais do 10, silhuetas de 11A/B, apoio por distância de 11C e camadas de 11D. D07 da auditoria mantém a espera de Juca diante da víbora. Nenhuma alteração de percepção ou geração. A montagem não mede FPS, colisão, persistência nem altura de sprites no motor.

## Víbora · do ninho à recuperação

PlainsGenerator garante uma pedra em BankTile(−12) − 1, linha −12. Há candidatos em margem ou campo até 2,5 ladrilhos do riacho, sujeitos à distância inicial e ao sorteio 62. A escavação protege ViperStone. PlainsWorld cria ViperNest, que posiciona a víbora em (+2, −2), acompanha os nós associados e libera os válidos na saída. Stirring consulta validade antes da fase. Manter a pedra independente da visibilidade da serpente e o capim em primeiro plano. A proposta combina topo baixo, talude gasto, fenda e terra visível. Vazia e oculta têm a mesma leitura. Morta só tem corpo enquanto existir carcaça.

Exposição das 07h às 18h exclusive. De 11h até antes das 14h, multiplicador 1,3 sobre 18/30/64/84 px para parado, furtivo, andando e ruidoso. Fora do período, Hidden suprime a figura. Sorteio de 5% por indivíduo. A pista de Jade fica no olho e em grupos de escamas turquesa, sem luz independente no ninho.

| Fase | Leitura atual e evolução proposta |
|---|---|
| Aquecendo | Onda fixa. Acomodar o ventre e deixar apenas respiração e língua. |
| Rastejando | A enumeração e a onda existem, mas PoseOf não seleciona esta fase na campanha. Estudo de trajetória apenas. |
| Alerta | Mistura fixa de 45% com S. Elevar o pescoço durante Stir e deslocar o capim. |
| Enrolada | Preservar a curva comprimida e orientar a cabeça por Facing completo. Travar o olhar junto com a mira. |
| Bote | Trocar o alvo visual horizontal pela ponta calculada, levando a mandíbula ao segmento ativo. |
| Voltando | Ondulação hoje depende de T mesmo ao chegar. Reduzir com a distância e baixar a cabeça sem encurtar a abertura. |
| Morta | Preservar a curva baixa e os padrões da variante. Remover tensão e língua. |

### Geometria do ataque

Stir dura 0,35 s. Coiled segue o alvo nos primeiros 0,42 dos 0,60 s e mantém 0,18 s finais fixos. Se ao fim estiver além de 36 px mas ainda em alerta, a IA pode reorientar Facing e reiniciar em 0,42 s. Fora do alerta há calm_seconds de 1,6 s. A prancha 6 apresenta um ciclo elegível sem essa repetição.

Para k limitado a [0,1] em 0,20 s, StrikeOut = sen(πk). Position avança 10 × min(1,2k) na direção fixa e fica avançada. Tip = Position + Facing × 16 × StrikeOut. O jogador vivo e vulnerável só pode ser mordido uma vez se StrikeOut > 0,5 e DistanceToSegment até Position–Tip ≤ 7 px. Janela contínua aproximada de 33,3 a 166,7 ms, amostrada pela física. No pico, 26 px de ponta e 33 px de borda axial desde a origem. O gatilho de 36 px não garante dano. O corredor de Assistência de 26 px parte da posição corrente. A cápsula colorida da prancha é uma camada analítica separada. Retorno a 22 px/s, mínimo 1,4 s, descanso 0,8 s.

**Divergência concreta.** PoseOf reduz Facing ao sinal de X. Espinha usa 16 pontos arredondados. No pico a coordenada local do último ponto é −0,36×22 + 0,62×22 + 16 = 21,72 px, arredondada para 22, contra 16 da ponta lógica, ainda antes do focinho. Em rumo vertical o problema é também de eixo. A futura arte deve ancorar a presa em Tip, desenhar a mandíbula para trás e conservar a posição de colisão.

### Solução de locomoção

Uma senoide pura custa pouco, mas muda o corpo inteiro ao virar. Uma cadeia com restrições iterativas dificulta garantir a ponta no bote. Bézier serve a poses dirigidas, mas não guarda o caminho. Catmull–Rom suaviza amostras sem controles extras, com risco de ultrapassar curvas fechadas. Recomendo uma polilinha circular limitada de 32 amostras locais de deslocamento, com 16 a 24 pontos de desenho reamostrados por distância acumulada. Percorrer os dois conjuntos uma vez, O(n+m). Não empilhar os quatro métodos.

Guardar deslocamento subpixel, mover fase apenas pelo caminho real e limitar a deflexão entre tangentes sucessivas. Cauda usa pontos anteriores. Aplicar onda fraca pela normal, atenuando nas pontas e em repouso. Na preparação usar a curva S existente. Na extensão fixar a ponta e redistribuir o arco restante. Pintar faixas contíguas da cauda à cabeça com ventre, flanco e topo, arredondando só na rasterização. Reinicializar pelo rumo ao recriar o nó ou saltar uma distância impossível. Sem histórico global por ID. A seção 4 ilustra a trajetória por função paramétrica, não implementa o buffer proposto.

## Veneno, rastreamento e recursos

TakeDamage aceito dispara Bit. Dano base 1. Infusão protetora pode impedir o veneno sem impedir a mordida. Poison soma 8 s por dose até 20, sem multiplicar a taxa. Por segundo drena 0,12 Vida até o piso 1 e 0,6 Ki, bloqueando recuperação natural e com Vigor. Raiz Amarga e consumíveis Antidote tratam mesmo com Vida cheia. O despertar após derrota limpa o efeito. SnapshotCreek e RestoreCreek persistem segundos. PlainsHud altera a barra de Vida e o texto. A seção 9 ilustra uma dose dupla e exige decisão própria para mudar HUD. Não vincular a leitura apenas à cor.

RareKey reconhece vibora_jade e musgo_antigo. UpdateQiSense filtra grau, lista e raio configurados, escolhe o mais próximo e aplica imprecisão. Não antecipar descoberta por brilho. Víbora fornece pele e glândula, tartaruga carne e casco, rara também herb se restante. Preservar exigências de ferramentas e prática.

## Tartaruga · rigidez e oportunidade

Geração garantida em BankTile(9), linha 9, e sorteio 63 em margem. Presente de 06h até antes de 19h. Raridade 5% por indivíduo. Raio corporal 9 px, passeio 30 px a 6 px/s. Ameaça a 12/18/56/80 px. A direção é a última caminhada aceita. Moving só é verdadeiro quando o passo é permitido.

| Fase | Revisão e proposta |
|---|---|
| Andando | Quatro apoios alternados por diagonal, fase pela distância e domo rígido. Soltar só o par em recuperação. |
| Parada | Congelar passada, animar pescoço e respiração. |
| Recolhida | Retrair cauda, patas e pescoço. Baixar o casco e marcar o lábio frontal, inclusive na vertical. |
| Espiando | Usar Neck de 0 a 1 em 1,2 s. Mostrar exposição desde a entrada, sem proteção residual. |
| Morta | Virada retorna antes de Musgo. Mostrar plastrão, borda com líquen e parte restante sem confundir com animal fechado. |

Após 0,3 s de ameaça, Withdrawn fecha o casco. Proximidade reinicia a espera de 2,5 s. O golpe recebido aberto é calculado antes da retração imediata. IDirectionalHit encaminha origem a ReceiveHitFrom. IsFront compara o ângulo absoluto entre Facing e origem menos posição com 70° inclusive. Origem praticamente coincidente conta como frontal. Sem origem explícita ReceiveHit assume frente. DamageFrom multiplica por 0,1 somente com ShellClosed e IsFront. A 70° fechado, dano 1 vira 0,1. A 71°, de lado, atrás, andando ou espiando, permanece 1. O arco visual de Assistência tem centro deslocado 4 px para cima. Preservar o cálculo no chão.

HerbInReach exige rara não colhida, atingível e até 28 px. HerbReady exige Walk ou Peek e parte disponível. A interação normal sem Ki chega a PickHerb. Shift facilita o intervalo acima de 18 até 28 px, sem ser uma condição direta de HerbReady. MarkPartTaken por CreatureId e herb impede duplicação. MakeTurtle recompõe HerbPicked e a carcaça usa partes restantes. Não regenerar. A folha fechada pode permanecer física, sem sinal de coleta. A marca após colheita é proposta. Para carcaças, consultar Parts em vez de deduzir pela raridade.

## Integração e limites

Campanha usa relógio e posição. Galeria usa StillCreek com cinco poses da víbora e quatro da tartaruga, direção lateral e parâmetros fixos. Mapa opcional usa o mesmo expositor. Inspeção chama PoseOf com tempos próprios. O Laboratório deve continuar vazio. Carcass preserva Jade, mas o retorno precoce de Virada impede distinguir o estado da erva. Reutilizar as mesmas poses nos ambientes sem criar uma segunda IA.

Preservar curve (22, 2, 1,5 onda, altura S 5, elevação 6, alcance 16, grossura 3) e shell (14 × 8, três placas). Reusar FaunaPixel sequencialmente, sem guardar referência ao buffer entre desenhos. Não limpar uma superfície grande por segmento. Comparar custo de uma composição por animal com o PixelPainter atual antes de migrar. Manter redesenho visível, sombra de contato única e recorte discreto sem emissor permanente. Não duplicar efeitos de Assistência. Não há medição nesta fase.

Para a futura validação autorizada reservar viradas verticais, borda de 70°, bloqueio de passo, troca de bloco, esconderijo à noite, coleta antes e depois de recarregar, carcaça após coleta em vida e custo com várias criaturas. Nenhum teste executado.

## Complemento · 11E.2A a 11E.2F

[Atlas ampliado](2026-12-18-atelier11e-repteis-atlas.html) · [29 decisões em lote](2026-12-18-atelier11e-repteis-decisoes.md)

- 2A–C · [Catálogo e riscos de gigantes](../../design/gdd/bestiario-criaturas-naturais.md). V13–36 e T11–30 seguem o complemento. Não foram localizadas as listas anteriores V01–12 e T01–10 nem a identificação da tartaruga preferida. As posições provisórias não substituem a fonte. Conciliar nomes e desenhos antes de oficializar.
- 2D · [Espirituais e tigres](../../design/gdd/bestiario-criaturas-espirituais.md), [mitologia e fontes](../../design/gdd/bestiario-criaturas-mitologicas.md), [Imugi](../../design/gdd/evolucao-espiritual-das-criaturas.md) e [guardiões](../../design/gdd/quatro-guardioes-sagrados.md).
- 2E · [Classificação e compatibilidade](../../design/gdd/classificacao-universal-da-fauna.md) e [15 biomas](../../design/gdd/fauna-futuros-biomas.md).
- 2F · A–E cascos, F–J serpentes, K criaturas espirituais e tigres, L–Q mitologia, R panorama, S provador e T seleção. Os 18 estudos originais permanecem na prancha anterior. Manter ambas na mesma pasta para navegar sem rede.

A medida das serpentes é a polilinha reescalada mais a cabeça nominal. A espessura exclui capuz e ornamentos. Caixa projetada e diâmetro enrolado são estimativas, não máscaras ou alcance. Filtros são hipóteses editoriais. Os estudos usam anatomias compartilhadas por família. Cenas, iluminação, movimento e rotação são ilustrações. Ainda faltam seleção estética, conciliação dos 22 códigos iniciais e revisão individual de cada combinação. Conferência visual parcial pelo navegador incluiu najas, marinhas, guardiões, provador e seleção de Xuanwu entre abas. Exportação não exercitada. Sem compilação, teste do jogo ou revisão independente.
