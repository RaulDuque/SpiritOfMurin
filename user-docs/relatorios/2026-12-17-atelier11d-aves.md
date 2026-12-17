# Ateliê 11D · Asas da Planície

## Encerramento · 17/12/2026

Revisão estática direta dos 22 arquivos em 0ddd4d0, c5191cd e 0e9c434, sem revisão independente. Fechamento documental. Mantida a compilação anterior. Nenhuma regressão confirmada que exigisse mudar o código.

- O aviso usa Spot e TellSeconds. O mergulho segue o progresso real. HawkBrain resolve o contato uma vez no fim da trajetória e entra em Ground. A marca de abertura acompanha Ground. A possibilidade de acertar a ave depende também da altura, inclusive nas transições. A abertura das asas não controla o dano.
- O faisão mede a passada pelo deslocamento. A carga usa o relógio da corrida e a extensão das asas acompanha a altura. No pato, Submerged bloqueia CanBeHit e Submerso encerra o desenho antes da sombra e do reflexo. As bolhas pertencem ao bando. O foco pode voltar antes do fim da emergência visual. RareIndex mantém 3% por bando.
- Seis variantes e 21 estados revistos por leitura. Conferir em movimento a proporção junto ao herói de 48 px e à fauna anterior, a oclusão das asas, o apoio dos pés e a continuidade ao recriar blocos. O desenho reutiliza a área de trabalho por thread e não guarda nós de presas. O custo de limpar e pintar essa área por ave precisa de medição com vários bandos.
- Sem mudanças no Atlas, PNGs, preferências, IA, migração, recompensas ou persistência. A Galeria omite o pato invisível. O mapa opcional e a Inspeção exibem amostras. A campanha é a referência para contato, assistência e foco.

## Implementação · 17/12/2026

**1C · 2B · 3C · 4B · 5C · 6B · 7B · 8B · 9B · 10B · 11B · 12B · 13B · 14B** · [Seção 17](2026-12-17-atelier11d-aves.html#17) · aprovação estética definitiva. Validação funcional pendente.

AveArt compartilha articulações, projeção, coberturas e leques de sete primárias e sete secundárias por asa. A composição usa FaunaPixel de 112 × 80 por thread, deslocamento interno de 24 px e altura aplicada na pintura. A tabela fixa de comprimentos é construída uma vez. A sombra do falcão usa dois retângulos na pilha. Sem textura ou lista nova por pena. As escolhas de ritmo abaixo são parâmetros visuais, sem novos estados da IA.

- Hawk guarda o último rumo e suaviza a inclinação pela curva. O desenho usa Aviso, Progresso e NaFase. Contato de 0,18 s e abertura de 0,27 s preservados. Marca acima da caixa do corpo. Um traço orientado substitui os três traços de vento. A assistência conserva o destino lógico.
- Pheasant usa distância para a passada, carga no último trecho de Run e impulso proporcional à altura. Batida de 26 rad/s. A paleta laranja permanece opcional, sem novo sorteio.
- Duck suaviza profundidade a 28 px/s, recorta nos primeiros 0,25 s, omite o corpo submerso e revela a figura em cerca de 0,17 s ao voltar a nadar. O foco segue a lógica original. Batida de 17 rad/s. A camada de bolhas e a esteira existentes continuam responsáveis pelos efeitos. As matrizes antigas foram mantidas como acervo.
- Carcass agora encaminha pato e faisão à própria anatomia com a paleta da variante. Falcão conserva Morto. Redimensionados quadros e miniaturas existentes. Sem mudança nas regras de coleta, migração, combate, raridade, save, geração, laboratório, PNGs, Atlas ou minerais.

### Onde observar

Campos das Tocas perto do início têm referências garantidas de bando de faisões e território de falcão. Preferir 6h–19h. Patos dependem de lagos elegíveis. No mapa opcional procurar as fileiras de faisões e FALCÕES, incluindo o Asas-de-Nuvem vivo. Galeria e Inspeção de fauna oferecem as variantes sem depender dos sorteios. O Jade mantém 3% por bando.

### Evidência e limites

Revisão estática direta sem revisor independente. Uma compilação com dotnet build --no-incremental em 26,62 s, zero erros e dois avisos anteriores em InventarioCheck.cs (CS0108) e TechCheck.cs (CS0219). Três hashes SHA-256 pessoais inalterados. Sem testes, simulação do jogo, Godot, jogo ou Painel.

A seção 17 usa o seletor Série. O navegador mostrou os cartões após correção de uma variável do HTML, a relação dos 21 estados e quadros de ciclos completos. Conferência parcial via localhost encerrado. As colunas comparam a base reconstruída ou matricial, a proposta e a transcrição das fórmulas em JavaScript. O HTML usa fase normalizada e cenário ilustrativo. Arredondamento, luz, projeção de sombra, marca, retorno da água e tempos podem diferir do motor. Não houve medição de custo ou verificação funcional de oclusão, viradas e recarga. Fases cosméticas podem reiniciar ao recriar o indivíduo.

Compilado e revisado. Validação no jogo aguarda o criador (checklist abaixo).

- Nos Campos das Tocas, de dia, observar bico e marca de perigo, esquiva, contato, abertura e subida. Comparar assistência ligada e desligada e sombra sobre lama.
- Aproximar-se do bando de faisões. Observar pescoço da sentinela, pés, carga, decolagem, cauda e viradas. Conferir o raro na Galeria.
- Na margem de lago com juncos, acompanhar raso, nado, mergulho em água profunda, bolhas e reaparecimento. Conferir o sono ao anoitecer e o Jade na Inspeção.
- Conferir carcaças e coleta, Galeria, Inspeção, mapa opcional, laboratório vazio, recarga de jornada antiga, blocos e FPS com bandos.

## Registro histórico · auditoria anterior à implementação

17/12/2026 · Fase documental · base a26ce36 · atelier/fauna-viva-aves

[Prancha](2026-12-17-atelier11d-aves.html) · [Decisões](2026-12-17-atelier11d-aves-decisoes.md) · [Inventário](2026-12-17-atelier11d-aves-inventario.md) · [Estudos para 11G](2026-12-17-atelier11d-aves-11g.md)

## Parecer

Recomendo C nas três anatomias e B nos três acabamentos raros. Na grade de 1×, procure a curva do punho e a cunha da cauda do falcão, o pescoço alto e o rastro comprido do faisão, o peito baixo e o bico chato do pato. Em preto essas diferenças precisam sobreviver. A cor rara entra depois.

Prioridades de integração após aprovação. Primeiro manter aviso, trajetória e abertura do falcão. Em seguida fixar a linha da água e a autoria de cada efeito. Só então ajustar penas e reflexos. O estudo conserva a escala de 32 px por ladrilho e o Espadachim Negro B de 48 px. A envergadura visual pode passar de um ladrilho sem ampliar o alvo.

## Origem e confiabilidade

A leitura dos documentos e fontes foi feita por extração local e revisão estática dirigida. O inventário registra os documentos processados e os métodos relevantes. O histórico preserva o faisão de 5bc845b, as matrizes de pato de 0fe1de6 e o sono em 78dd31f. Para o falcão, acompanhar b5a0ec5, 422fe44, 45246bb e aff0b2c. A última revisão já trouxe rigidez no aviso, pulsos recolhidos e pouso em dois tempos. Reaproveitar esses dados.

Do Ateliê 07 vem a régua do herói, do 08 a Natureza C, do 09 as rochas e do 10 o desgaste da trilha. As pranchas 11A e 11B fornecem referências de escala e articulação, a 11C fornece o suporte de composição e a lição de medir avanço depois do movimento. A auditoria pós-OpenBot permanece como histórico de decisões. Nenhuma decisão de trilha, mineração, raridade, diagonal ou progressão é reaberta aqui.

A busca nominal no Atlas e nos PNGs rastreados encontrou evidências de jogo, sem uma família alternativa de sprites de produção com os nomes pesquisados. Matrizes, preferências e arquivos originais permanecem intactos. No acervo privado de 76 anexos, 49 têm assinatura PNG. A triagem textual de patches e notas encontrou referências a blocos, localização e testes. Não houve classificação visual individual de todas as imagens nem publicação desses anexos. Ausência de uma segunda fonte confirmada não exclui desenhos sem nome identificável.

## Falcão · território e ataque

HawkBrain.Update fornece estado, Facing, Altitude, StateTime e Progress. Hawk.PoseOf os traduz para FalcaoPose. FalcaoArt.Frame escolhe eixo e lado, Ave desenha o corpo e o nó Shadow chama Sombra no chão com Z absoluto −4. Draw completo em mostruários exige cuidado para não somar outra sombra. O formato atual usa corpo 8, asa 11, asa de mergulho 4, cauda 5, bico e garra 2 e sombra 14. Preservar os controles existentes ao ampliar a construção por penas.

| Fase | Vínculo real | Tratamento recomendado |
|---|---|---|
| Planando | Soar, círculo de raio 110 a 38°/s e altitude 72 | Corrigir a curva com a cauda, encurtar a asa interna, conservar o olhar estável. |
| Guinchando | Spot por 0,7 s, aviso e alvo ainda móvel | Separar as duas metades do bico. Tensionar primárias e preservar a marca acima da silhueta. |
| Mergulho | Dive fixa o destino ao terminar Spot. Duração máxima entre 0,45 s e distância/240. Altura inicial × (1−k) × (1−0,3k) | Recolher punhos com k e só projetar as garras no terço final. Nunca deslocar o centro de contato. |
| Pousado | Ground, contato 0,18 s, abrir em 0,27 s. Janela de 1,2 s com mais 3 s ao capturar coelho. Golpe no chão pode prolongá-la | Flexão de pernas, leque para equilibrar e arco da assistência visível. A animação segue o relógio real. |
| Subindo | Climb, 1,1 s, altura 72 × k² | Primeira batida forte, fechar dedos, dissipar a tensão antes do planeio. |
| Morto | Carcass usa Ave com Morto e raridade | Asa aberta assimétrica e olhos fechados, sem aviso ou brilho ofensivo. |

Atividade padrão das 6h às 19h. Fora de atividade a ave pode ficar invisível. Geração com parâmetro 0,004, espaçamento 18 e distância inicial 10 ladrilhos, além do território garantido. Raio de território 280 px. Alcances de coelho, filhote de cervo e jogador 210, 230 e 150 px. Presas têm prioridade e há proteção das tocas iniciais. Jogador em aberto depende de raio de árvore 44. Captura 10, golpe 13, dano base 2, vida 4, corpo 8, teto de foco 12. Intervalos configurados de 6 e 9 s. O Asas-de-Nuvem usa sorteio de 1% por território, sal 81. A paleta fria e Rastro já existem. Incorporar Ki no mesmo passe em vez de criar outro emissor.

Hawk._Draw reserva a linha de assistência e o círculo do alvo a Spot/Dive e o arco de oportunidade a Ground. Preservar ThreatMark e Assist.Areas. A marca de solo HawkMark segue o rastreamento de 120 s. A sombra original reduz escala a 0,7 e intensidade relativa a 0,75 no alto, com borda clara. A prancha simplifica essa projeção. A linha pontilhada de estudo mostra direção, sem predizer dano.

## Faisão · bando e esforço

PheasantFlockBrain decide Feeding, Alert, Run, Flight e Gone. O indivíduo converte fase, sentinela, altura e caminhada em seis gestos. Faixa diurna 6–19h, grupos de 3–5 com dispersão 42, parâmetro de geração 0,012. Alerta por ruído em 22/38/92/130 px. Startle pode antecipar a corrida. Vida 2, raio 7, foco até 4 px. O Cauda-de-Fogo ocorre em 25% dos bandos elegíveis, com um índice sorteado. O campo FogoLaranja seleciona cobre em FaisaoArt, mas não encontrei atribuição no caminho ativo. O padrão raro usa #b03a5a, #7a2e48 e barras #f0c890. Manter esse fundo ao graduar as bordas.

| Fase | Leitura de hoje e proposta |
|---|---|
| Bicando | O pescoço baixa e o bico oscila por limiar. Fazer uma descida rápida seguida de pausa curta, sem mover o centro. |
| Andando | Oscilação por tempo. Alternar dedos pelo deslocamento e compensar o balanço da cabeça. |
| Sentinela | O observador estica o pescoço por 0,7 s. Destacar colar e olho acima do capim. Os outros podem continuar bicando. |
| Correndo | 62 px/s durante 0,45 s. Inclinar o peito e comprimir as coxas no fim dessa mesma fase. |
| Decolando | HeightAt cresce linearmente até 40 em 0,35 s. A pose muda a 60% da altura, cerca de 0,21 s. Mostrar pernas lançando o corpo antes de recolher. |
| Voando | 95 px/s, Flight total de 2,4 s. Batida curta e frequente, cauda afilada com atraso. Gone encerra a representação. |

FaisaoArt usa PixelPainter, Cabeca, Asas e Sombra. A cauda em barras e a asa simplificada perdem profundidade na diagonal. Carcass desenha a ave por retângulos próprios e penas soltas. Essa duplicação pode divergir da aparência viva. Uma pose específica de carcaça pode compartilhar paleta sem alterar o enum de comportamento.

## Pato · água, sono e deslocamento

O nome oficial **Pato-de-Jade** coincide entre DuckSettings, Inspeção, Livro e coleta. RareIndex seleciona um indivíduo em 3% dos bandos, com sementes separadas para ocorrência e índice. São 3–6 patos, dispersão 40 e parâmetro de bando 0,8. A descoberta usa 110 px e 12 XP uma vez por jornada. Preservar verde #2f9a82, luz #8ae6cc e espelho da asa #5fe0c4. Os desenhos de minérios não participam da renderização.

DuckFlockBrain coordena o alarme. Duck.PoseNow resolve o gesto individual. Audição 30/55/120/170 px e alarme 18/36/80/125. Sinal 0,6 s, diferença de reação 0,22 s. Distância de calma 220 por 12 s. Insistência na água a 80 px por 5 s pode disparar a partida. Bando usa lago, pontos de margem e preferência por juncos. O sistema já procura outro lago em até 320 ladrilhos. A origem pode ficar vazia até a manhã seguinte. Preservar registros de deslocamento, mortes e partes retiradas. As montagens no riacho e no Cais não indicam novos pontos de geração.

| Fase | Vínculo real e direção proposta |
|---|---|
| Repouso | Baixar o peito e recolher parcialmente o pescoço. Manter apoio baixo na margem. |
| Comendo | Forrageador em terra. Diferenciar o trabalho de bico da entrada na água. |
| Alerta | Vigia ou espera. Elevar a cabeça antes da reação do grupo. |
| Andando | 24 px/s, inclusive em raso quando avança. Dois mapas atuais. Alternar os pés palmados e a carga lateral. |
| Nadando | 22 px/s ou 40 em fuga. Afunda de 3 no raso e 6 no fundo. Esteira somente em movimento no fundo. |
| Mergulho | Diving, primeiros 0,25 s. Bico primeiro, elevar cauda, recortar na linha da água. |
| Submerso | Após 0,25 s até 2,4 s do início. Sem corpo nem foco, velocidade 46. Bolhas a cada 0,14 s com vida 1,1 s. Voltar a Floating, espera de 2,5 s. |
| Voando | Duas matrizes atuais. Altura 34 em 0,5 s, velocidade 95, voo 2,6 s. Alternar batida regular e encurtar pescoço. |
| Dormindo | Após repouso noturno e transição de SonoArt. Cabeça acomodada sobre o dorso e respiração lenta. |

Vida 2, corpo 6, limite de foco 4. PatoArt.FormaDe escolhe dez PixelForma. O corpo submerso é omitido. DuckFlock possui camada de bolhas Z −3. Não emitir bolhas no desenho da ave. Usar uma única superfície para recorte, linha e reflexo curto. **Divergência de carcaça** — Duck restaura Kind duck e a coleta distingue a variante, mas Carcass.cs não possui ramo duck. O fluxo cai no desenho genérico. Proponho corrigir somente a aparência após aprovação.

## Integrações e limites

- PlainsWorld.PartsOf e PlainsGame.Interaction mantêm carne de ave, penas de faisão para pato comum e faisão, penas de Jade ou Cauda-de-Fogo para raros. Falcão fornece penas de voo (2 mais grau de Esfolar), garras, carne e Pluma Leve se raro. O acabamento nunca determina a recompensa.
- TrackKind distingue HawkMark. Não encontrei classes equivalentes de pegada específica de pato ou faisão nesse seletor. Evitar transformar esteira ou penas cosméticas em pistas funcionais.
- Vitrine reaproveita StillPheasant e StillHawk e omite Submerso na grade do pato. InspecaoFauna, InspecaoFalcao e InspecaoPato permitem comparação controlada. TestMap tem fileiras de faisão e falcão e encontro vivo de Asas-de-Nuvem. Não identifiquei exposição dedicada de patos nesse arquivo. A Galeria e a Inspeção cobrem essa lacuna. Laboratório permanece vazio.
- As poses de exposição usam alturas e relógios próprios. A campanha deve fornecer os valores reais. Separar a ave acima do capim da sombra no chão, sem duplicar Sombra. Preservar desenhos de pegadas, colisões, avisos e foco em qualquer preferência visual.

## Arquitetura proposta para uma próxima etapa

1. Adaptar os três tipos de pose, preservando parâmetros de JSON e valores de prévia. Receber direção vetorial quando disponível. Guardar último lado em zona morta vertical. Calcular passo por distância real e fase de voo por relógio próprio da espécie. Nunca deduzir impacto pelo desenho.
2. Compartilhar apenas pontos, linhas, elipses, interpolação e leques de penas. Ombro ancora no peito, cotovelo abre a secundária e punho orienta primárias. Desenhar asa distante, pernas, abdômen, dorso, coberturas, asa próxima e cabeça segundo a profundidade. Preservar raio lógico. Arredondar no desenho final. O perfil de cada família controla peito, cauda, bico e amplitude.
3. Avaliar FaunaPixel do 11B/11C para planos contíguos. Conferir limites do espaço de desenho com asas estendidas antes do porte. Não incluir a altitude no buffer local. FalcaoArt já reutiliza lista por thread, mas Sombra cria List de retângulos por chamada. Preferir três faixas diretas ou memória local limitada. Sem nós por pena, texturas novas por quadro, varreduras globais ou cache por ID ilimitado.
4. Fase inicial por ID e índice estáveis. Preservar Phase0 quando houver. Recriar só o estado cosmético na carga, sem serializar pose. Descartar referências ao descarregar e manter um único responsável por bolhas e marcas. Medir futuramente tempo, memória e tremulação com bandos grandes.

## Evidência desta rodada

Revisão direta sem agente independente. A prancha é HTML autônomo. As matrizes e paletas dos patos foram extraídas de PatoArt. As bases de falcão e faisão são reconstruções reduzidas. A/B/C, perspectiva, efeitos, escalas de tempo e encontros são ilustrações. A conferência parcial no navegador local revelou sobreposição na régua e pés escondidos. Corrigidos no documento. Não houve compilação, teste, simulação do jogo ou execução do Godot, jogo ou Painel. Aparência no motor, desempenho, saves, blocos e sincronização funcional permanecem sem validação. Nenhuma implementação autorizada nesta fase.
