# Ateliê 11B · Orvalho & Ferro

16/12/2026 · Encerramento · Aprovação estética definitiva · Base bf5c934 · [Prancha interativa](2026-12-16-atelier11b-fauna-cervos-javalis.html) · [Ficha](../../promptgpt/atelier/11b-fauna-viva-cervos-e-javalis.md)

**C para cervos e C para javalis, com 2B, 3B, 5B, 6B, 7B, 8B, 9B e 10A.** A fêmea conduz a leitura da fuga pelo pescoço e pelas orelhas. O defensor precisa de peito para sustentar a galhada abaixada. No lamaçal, a diferença mais importante aparece depois da freada. O javali comum oferece a frente. O raro ainda protege a cabeça.

## Encerramento oficial

O criador aprovou a direção artística e a implementação em 16/12/2026. Decisões definitivas **1C · 2B · 3B · 4C · 5B · 6B · 7B · 8B · 9B · 10A**. As alternativas e medidas históricas abaixo permanecem para consulta.

| Commit revisado | Escopo e resultado |
|---|---|
| 7762907 | Auditoria, índice e estudos. O recorte 11 distingue o estudo e a transcrição da implementação. |
| 2bb73ce | Pose dos cervos, formas, luz, inspeção e vínculo da ferramenta histórica. Superfície reutilizável, sem referências a nós armazenadas no desenhista. |
| f49ebf2 | Movimento dos javalis, leitura do terreno, carcaças e exposição da recuperação. Guarda, dano e colisões permanecem no código anterior. |
| a06bb38 | Galeria, mapa opcional, Art Bible, índices, roteiro e comparação. Os modelos do Atlas permanecem independentes. |

### Correções de encerramento

A passada usava o relógio geral e podia começar com patas suspensas. A apresentação agora deriva a fase da distância e velocidade da investida. A amplitude cresce nos primeiros 80 ms e diminui nos últimos 12,5% do trajeto livre. A raspagem perde amplitude antes da trava. O relógio contínuo do Ki permanece separado. O desenho da carcaça rara restaura a transformação mesmo se houver interrupção. A aba 11 incorpora a correção de passada.

A revisão direta cobriu os 20 arquivos dos quatro commits. A referência de 48 px e o Guardião B seguem como régua de escala, apoio e separação de planos. A análise estática preserva 0,62 e 1,15, contorno espelhado, sombra de contato única, assistência em escala física e separação entre postura e impacto lógico. Não foram editados parâmetros, IA decisória, maestria, Trilha, Juca, Laboratório, desenhos do Atlas ou persistência. Não houve revisão independente. As hipóteses do 11G continuam sem implementação.

## Entrega de implementação

[Comparar proposta e transcrição do C# em 1× e 3×](2026-12-16-atelier11b-fauna-cervos-javalis.html#11) · [Roteiro funcional](../tasks/testes-pendentes.md#ateliê-11b) · [Art Bible](../../design/art/art-bible.md)

A aba 11 apresenta as poses de referência e uma comparação livre. A esquerda conserva o estudo. A direita usa as mesmas fórmulas de construção da pelagem, com ajustes de escala, apoio e tempo para aproximar as rotinas do jogo. Não são capturas do Godot. A composição do canvas, o arredondamento, o Ki, as pistas de combate e o vínculo com a mãe não reproduzem integralmente o motor. Os recortes 1–10 e as medidas da auditoria abaixo documentam a base pré-11B. “Atual” nesses recortes identifica essa base.

| Onde observar | Leitura esperada na implementação |
|---|---|
| Galeria → 6 → Fêmea e Filhote | Pescoço inclinado, quatro apoios separados, ventre alto. O estudo desenhava a cria a 0,72. A rotina usa shape.filhote de 0,62, manchas agrupadas e cabeça relativamente grande. Na manada a orelha recua se a mãe viva está atrás. |
| Galeria → 6 → Macho → defesa e aviso | Ombro sustentando pescoço mais largo, galhada girando em torno da testa. O casco firma quando trava. Na campanha os 0,90 s continuam sob controle do cérebro. |
| Galeria → 6 → Cervo de Cristal → defesa | Hastes longas com facetas claras, feixe distante mais escuro e fios de Ki. |
| Galeria → 6 → Fêmea de Cristal → alerta | Brotos curtos, elevação do focinho ao entardecer em ciclo de exposição. A demonstração não concede descoberta. Na campanha observar entre 17h e 20h30. |
| Galeria → 5 → Javali da Mata e Casca-de-Ferro | Focinho móvel e cerdas. Para ver a fixação em três quartos, Inspeção → F → 10 ou dupla do mapa opcional, em diagonal. A placa continua na recuperação. |
| Inspeção → F → 7 e mapa opcional → CERVOS | Comparar o ciclo dos papéis e o macho raro. O mostruário do mapa inclui os dois sexos. Na manada viva o raro depende da semente quanto ao sexo. |

### Revisão estática direta

- Deer.PoseOf continua convertendo a fase real. Deer._Draw acrescenta horário relativo do alerta por meio da pose, lado visual, luz e posição da mãe por índice. CervoArt.Montar determina as mesmas caixas para desenho e exposição. A morte não emite Ki.
- BoarBrain expõe uma razão somente de leitura, com a extensão da recuperação. Boar e JavaliArt mantêm a direção da assistência separada do espelhamento visual. A faixa vem antes da escala única 1,15 e a transformação volta à identidade antes do sinal de ameaça. Carcass usa pose lateral sem olho aceso. O caminho IModeloDaFauna continua com as matrizes originais.
- FaunaPixel usa uma superfície de índices de 112 × 80, 8.960 bytes de pixels por thread, reutilizada entre animais. Polígonos usam espaço temporário na pilha. Cada sequência horizontal de cor vira um retângulo. Não há cache por criatura, textura gerada a cada quadro nem emissor de partículas. A ferramenta de pranchas do 05 recebe o vínculo da nova fonte, sem execução.
- FaunaAmbiente lê SceneLight. A poeira exige chão de grama ou grama arbustiva e ausência de chuva significativa. Sem informação de terreno o desenho omite poeira. A sombra de contato permanece única. A luz projetada continua sob responsabilidade do ambiente.
- Nenhuma alteração de parâmetros, salvamento, decisão da IA, colisão, raridade ou recompensa. O 11G fica limitado às hipóteses abaixo. Sem revisão independente. Sem medição de FPS, memória ou alocações em execução.

### Como ler os recortes históricos

Abra o HTML localmente. Comece a 1× sem legendas, passe para silhueta e só então amplie. Compare o espaço entre as patas e o ventre, o ponto de apoio da galhada e o degrau das placas. Na aba 7 escolha antes de revelar a resposta. Os recortes ilustram situações, sem executar a IA.

## Decisões aprovadas em 16/12/2026

Estimativas relativas da rodada de decisão. Baixo reaproveita a pose, médio requer articulações ou camadas, alto multiplica vistas ou combinações a revisar. A coluna em negrito indica a escolha recomendada em cada linha.

| Decisão e recorte | A | B | C |
|---|---|---|---|
| [1 · Cervos](2026-12-16-atelier11b-fauna-cervos-javalis.html#1) | Corça do Orvalho · médio, leve na fuga, defensor menos distinto | Guardião do Bosque · médio, peito forte em toda a manada | **Por papel · alto, graça nas mães e maior sustentação nos defensores** |
| [2 · Filhote](2026-12-16-atelier11b-fauna-cervos-javalis.html#3) | Juvenil atual · baixo, vínculo depende da posição | **Manchas agrupadas, passada curta mais frequente e orelha voltada à mãe · médio, conserva 0,62 e separa aproximação de fuga** | Mais contraste nas pintas · médio, pode cintilar de longe |
| [3 · Cristal](2026-12-16-atelier11b-fauna-cervos-javalis.html#5) | Manter refração atual · baixo, pontas pequenas se perdem | **Facetas nas pontas e Ki contido · médio, macho firme e fêmea levantando a cabeça ao entardecer com brotos curtos** | Reflexo contínuo · alto, compete com o aviso |
| [4 · Javalis](2026-12-16-atelier11b-fauna-cervos-javalis.html#6) | Javali do Lamaçal · médio, focinho móvel e cerdas soltas, menos massa | Bastião da Mata · médio, presas curvas e ombro alto nos dois | **Por variante · alto, comum com gesto solto e peito sustentado, raro com a massa de B** |
| [5 · Casca-de-Ferro](2026-12-16-atelier11b-fauna-cervos-javalis.html#7) | Couro endurecido · baixo, pouco relevo frontal | **Casca mineral sobreposta com borda gasta · médio, três quartos com focinho baixo ao fixar, quina ainda legível ao parar** | Placas muito polidas · alto, risco de parecer armadura equipada |
| [6 · Rumos](2026-12-16-atelier11b-fauna-cervos-javalis.html#4) | Perfil espelhado · baixo, avanço vertical ambíguo | **Perfil e três quartos acima e abaixo · médio, manter lado anterior na vertical e mira lógica independente** | Oito desenhos distintos · alto, mais transições |
| [7 · Sinais](2026-12-16-atelier11b-fauna-cervos-javalis.html#8) | Sinais atuais · baixo, abertura ambígua | **Peso atrás no aviso, apoio frontal na freada e placa persistente · médio, conserva janelas** | Realce gráfico adicional · médio, pode disputar atenção com assistência |
| [8 · Luz](2026-12-16-atelier11b-fauna-cervos-javalis.html#9) | Só luz ambiente · baixo, perde dorso à noite | **Recorte discreto, sombra de apoio e poeira curta em chão seco · médio, mantém o casco visível na lama** | Partículas persistentes · alto, encobrem grupos |
| [9 · Exposição](2026-12-16-atelier11b-fauna-cervos-javalis.html#10) | Só campanha · baixo, mostruário divergente | **Núcleo comum, morte própria, Galeria, Inspeção e mapa opcional alinhados, Atlas separado · médio** | Versões por ambiente · alto, manutenção duplicada |
| [10 · IA](2026-12-16-atelier11b-fauna-cervos-javalis.html#9) | **Preservar regras e registrar evidências para 11G · baixo, sem impacto no equilíbrio** | Solicitar investigação específica antes da arte · médio, adia integração | Solicitar revisão ampla no 11G · alto, exigiria nova aprovação |

```text
Cervos     1C · 2B · 3B
Javalis    4C · 5B
Arte comum 6B · 7B · 8B · 9B
IA         10A
```

## Procedência e dimensões da base anterior

A referência “Atual” combina comandos preservados do Ateliê 05, estudos T08e e T08i adaptados e aproximações para estados sem amostra. Não é uma captura da campanha. Há 46 amostras de comandos de cervos. A prancha separa as três matrizes do Atlas. Os estudos A/B/C são novos e usam como régua o Espadachim Negro B de 48 px, a Natureza Viva C, as rochas 09, os caminhos 10 e o Guardião B da prancha 11A. A aprovação dos lobos orienta a articulação e o peso, sem transplantar sua anatomia.

| Fonte na árvore do projeto | O que determina |
|---|---|
| assets/data/plains/plains_cervo.json e src/Elements/Fauna/CervoArt.cs | Tronco 16, pernas 9, pescoço 7, cabeça 5, galhada 9 com três pontas. Macho ×1,12, juvenil ×0,62. Cernelha nominal em pé 15/10/17 px para mãe, cria e macho, deitada 7/5/8. A galhada cresce acima da cabeça. |
| src/Creatures/Deer.cs e DeerHerdBrain.cs | Raio corporal 10/7/11, círculo de deslocamento 5/3/5, vida base 4/2/6. PoseOf escolhe o desenho. Perfil pelo sinal de X, mira vertical muda a galhada em torno de ±0,4. |
| src/Elements/Fauna/JavaliArt.cs e src/Creatures/Boar.cs | Corpo de 24 colunas de −12 a 11, ombro até 18 antes do contorno, presa até x≈19–20 e mais longa no raro. Quatro placas começam em −10, −5, 0 e 5, larguras 4/5/5/4, bordas com dois pixels adicionais e altura 4. Escala rara 1,15 uma vez, após a faixa de assistência. Raio corporal 10, deslocamento 7. |
| src/Dev/Vitrine.cs, InspecaoCervo.cs e InspecaoRaros.cs | Galeria e inspeções F→7 e F→10 cobrem papéis comuns, macho cristalino e par de javalis. A fêmea rara também merece conferência. A inspeção usa BoarTuning novo. |
| src/Creatures/Carcass.cs | Preservar pose morta e coleta. No cervo a parte crystal condiciona os cristais remanescentes. Sem brilho vivo. |

Caixas em pixels dos comandos opacos recuperados, sem sombra, em um quadro por gesto. A primeira caixa exclui contorno e a segunda inclui. Na [mesa anatômica](2026-12-16-atelier11b-fauna-cervos-javalis.html#2) as medidas de repouso e demais fases dependem do quadro HTML e são estimativas do estudo. Nem a ponta da presa nem a da galhada define contato.

| Gesto | Interior | Total |
|---|---|---|
| Fêmea pastando | 24×15 | 25×17 |
| Filhote pastando | 17×10 | 18×12 |
| Macho pastando | 26×17 | 27×19 |
| Macho em aviso | 31×23 | 33×25 |
| Impulso de investida | 34×17 | 36×19 |
| Abertura com cabeça erguida | 27×37 | 28×39 |

A exclamação atual tem deslocamento horizontal de 12 e vertical de −30 no cervo, 10 e −24 no javali. Conferir folga sobre as pontas antes de adotar a âncora proposta. Manter faixa, origem, alvo e contato em coordenadas físicas.

## Auditoria da base · cervos da clareira à defesa

PlainsGenerator.Grove.cs cria DeerHerd. PlainsWorld identifica a manada por HerdId e DeerHerd._Ready usa DeerHerdBrain. A semente fixa 7–13 animais com 2–3 defensores. Do restante, 35% arredondados, entre um e metade, são filhotes. Exemplos de mães/crias/machos são 3/2/2 e 6/4/3. A chance de cristal é 1% por manada e a seleção recai em um adulto.

| Papel ativo | Leitura hoje e refinamento |
|---|---|
| Fêmea | Perfil sem galhada comum. Abrir espaço sob o ventre, girar as orelhas antes do pescoço. |
| Filhote | Escala reduzida. Separar manchas da luz dorsal, cascos pequenos, cabeça proporcionalmente grande. |
| Defensor | Conservar a raiz comum da galhada do 05 ao baixar a cabeça. Escápula avança antes do casco. |
| Macho cristalino | Cristal começa em 45% das hastes. Reservar facetas claras às pontas e fios de Ki ao gesto firme. |
| Fêmea cristalina | Já existe haste curta de altura 4 com uma ponta e cristal desde 25%. Preservar o tom opaco #bfe9ee e evitar galhada de macho. |

Em ambas as tabelas, “livre” indica ausência de guarda comum e dano de investida. As fases seguem o relógio da lógica. A proposta só redistribui o gesto dentro da fase.

| Estado → pose atual | Direção e apoio propostos | Início, fim e efeito |
|---|---|---|
| Graze → Pastando | Peso à frente, baixar em dois segmentos, boca perto da relva | 2,5–6 s, livre |
| Look → Olhando | Cabeça sobe, quatro apoios | 1–2,6 s, livre |
| Step / Return → Andando | Passo local ou rumo ao lar, cascos alternados | Passo 1,4 s, retorno após calma, livre |
| CatchUp → Trotando | Em direção à mãe, apoios diagonais | Separação acima de 30 px por 3 s, aproxima até 12 px, livre |
| Rest → Deitado | Pernas dobradas, costelas respiram | Repouso noturno 21h–5h, livre |
| Alert / Gather → Alerta | Orelha para ameaça, depois corpo voltado ao grupo | Alerta de 0,8 s e reunião, livre |
| Flee / Withdraw → Correndo ou Alerta parado | Fuga ou recuo, extensão e suspensão | Até reagrupar ou parar, livre |
| Hold → Firme ou Trotando | Entre ameaça e grupo, peito alto e apoio aberto | Até avançar ou ceder, livre |
| Warn → Aviso | Rastreia até 0,54 s, trava rumo, baixa galhada | 0–0,90 s, guarda direcional, sem dano |
| Charge → Investida | Rumo fixo, impulsão traseira | 120 px a 200 px/s, até 0,60 s, guarda e um contato a menos de 13 px, dano base 2 |
| Recover → Recuperando | Freada sobre dianteiras, expõe garganta | Fim ou bloqueio, 1,4 s mais 0,25 s por acerto e extensão por quebra, livre, volta a Hold |
| Dead → Morto | Flanco no chão, sem respiração | Terminal, sem ataque |

Percepção por ruído em px 70/110/190/250, reduzida a 55% pastando. O alerta se propaga até 90 px com atraso 0,18 × (0,5 + distância/90 + (sal módulo 97)/97). A fuga é de 120 px/s, 112 na cria. Recuo 300, reunião 60, segurança 280, espera 1,2 s e calma 8 s. Um investidor por vez, intervalo 1,6 s. Pode atacar a até 92 px do defensor ou do grupo, neste último caso limitado a 147,2 px do defensor. Em aviso e avanço, sem passagem, desvia com vetor quase nulo ou produto escalar acima de 0,2. Reaproveitar do 05 o eixo da mira, a sequência seguir/fixar e a distinção entre impulso e abertura.

## Auditoria da base · javalis da lama à placa

Plains.tscn → PlainsGame.cs → World.BoarTuning usa assets/data/plains/BoarTuning.tres ou valores padrão. PlainsGenerator.cs garante o comum na lama da pá antiga. PlainsWorld.Creature exclui o forçado da seleção rara de 2% por identidade elegível, sal 92. CreatureLevels.cs aplica plains_progression.json antes de RareVariants.cs aplicar plains_javali.json. Não acumular novamente porte ou velocidade.

| Estado → pose atual | Direção e apoio propostos | Início, fim e efeito |
|---|---|---|
| Rooting → relaxado | Focinho varre o solo, ombro acompanha, traseiras firmes | Até detectar a 110 px ou mudar de rotina, livre |
| Return → deslocamento | Volta ao lar, passada pesada | Longe do lar acima de 156 px, retorno a 50 px/s até menos de 8 px, livre |
| ToShelter / Sleep → repouso | Lar, patas recolhidas, respiração de 3,6 s | Até 7 px do abrigo, sono nominal 21h–5h30 com dispersão de 0,75 h, livre |
| Despertar → aviso ou Rooting | Cabeça primeiro, depois apoios | Jogador nos raios 8/20/55/100 por ruído ou predador a 90, segue estado de destino |
| Warn → cabeça baixa e casco raspa | Segue até 0,44 s, fixa 0,36 s, comprime dianteiras | 0–0,8 s, guarda geral, sem dano |
| Charge → corrida | Rumo fixo, extensão pesada com cerdas atrasadas | Até 170 px ou bloqueio, guarda e um contato a menos de 15 px |
| Recover → abertura | Freia de frente, presas sobem, placa continua | 1 s mais 0,15 s por acerto e extensão por quebra, livre salvo placa, intervalo de 0,35 s |
| Morte → carcaça | Massa lateral imóvel | Terminal, sem guarda nem ataque |

Níveis 3/4/5 do comum dão 240/254,4/268,8 px/s, vida 5/6/7 e dano 2/2/3. Raro dá 264/279,84/295,68 px/s na investida, vida ×1,6 arredondada para cima e dano +1. No nível 3 o percurso livre leva cerca de 0,708 e 0,644 s. Conservar a faixa física e a raspagem do 05. Separar reação visual ao golpe da extensão de recuperação.

### Golpe comum com origem conhecida

G significa guarda que desvia. P significa placa que desvia até ±55° inclusive. Na sobreposição a placa é avaliada primeiro. Aberto permite dano.

| Animal e fase | Frente | Lateral | Costas |
|---|---|---|---|
| Mata · aviso | G | G | G |
| Mata · avanço | G | G | G |
| Mata · recuperação | Aberto | Aberto | Aberto |
| Ferro · aviso | P + G | G | G |
| Ferro · avanço | P + G | G | G |
| Ferro · recuperação | P | Aberto | Aberto |

Boar.Hit exige origem diferente de Vector2.Zero e distância ao quadrado acima de 0,01 para a placa, inclusive fora do ataque enquanto vivo. ReceiveHit e a via de passagem usam a posição do alvo quando disponível para o raro. Sem origem válida sobra a guarda de BoarBrain.TakeHit. Passagem ignora guarda e só atravessa a placa se LaminaThrough permitir. PlainsGame.Mastery.cs exige IGuarded.Guarding, mesma identidade e janela para Passo Lateral. Placa sozinha não concede treino.

## Exposição e preservação

- Na Galeria procurar cervos e javalis. Em Inspeção usar F → 7 para cervos e F → 10 para raros. Presa de Marfim, Dorso de Cinza e Cerdas de Cobre são modelos IModeloDaFauna do Atlas via reflexão, sem sorteio na campanha.
- PlainsGame.TestMap.cs oferece manada com raro forçado, sexo dependente da semente e dia permanente ao meio-dia. Não comprova o brilho do entardecer. A dupla de javalis é nível 4 sem relógio de sono. Laboratório vazio preservado.
- PlainsGame.Trail.cs considera javali atingível a até 192 px, inclusive, para Juca. Cervo não é perigo. FreshTracks distingue 18/12/20 para cervo/cria/javali. Conservar rastros, coleta e colete do Brasa em plains_vilarejo.json com um couro Casca-de-Ferro, duas tiras, uma agulha de osso, taxa 30 e uma alvorada.
- Para uma futura implementação, compartilhar geometria entre poses, manter paletas imutáveis, evitar listas por animal por quadro e limitar detalhes subpixel em grupos de 13. Custo real de desenho e alocações não medido.

## 11G · hipóteses comportamentais independentes

1. Deer.cs seleciona o adulto atingível de alcateia em Hunt, HuntDeer ou Feed a menos de 400 px do centro e mais próximo que o jogador. Ele substitui a ameaça com ruído alto e pode receber a investida. UpdateRareGlow também recebe essa posição e ruído. Investigar se o lobo deve interromper a contemplação de um jogador imóvel. Registrar distâncias e alvo antes de decidir.
2. O temporizador de imobilidade abaixo de 420 px pode acumular antes das 17h. Entre 17h e 20h30 o alvo de brilho é 0,35 + 0,65 × fração de 1,5 s, fora dessa faixa é 0,2, com aproximação de 0,8/s. PlainsGame.Wolf.cs registra descoberta única do raro vivo a até 90 px por 15 XP independentemente da hora ou imobilidade. Separar evidência de descoberta, brilho e texto da placa do mapa.
3. Comparar no futuro o despertar por jogador e por predador em BoarBrain.cs e o efeito da origem ausente na recuperação do raro. Registrar hora, ruído, rumo, origem e fase. Alterar qualquer regra afetaria risco ou maestria e exige outra aprovação.

## Validação funcional pendente

A aprovação estética está encerrada. [Roteiro de validação pelo criador](../tasks/testes-pendentes.md#ateliê-11b). Nenhum teste, simulação, jogo, Godot ou Painel foi executado. A comparação HTML é uma transcrição, sem verificação visual em execução. A ferramenta separada de pranchas não foi compilada.

**Compilação final.** Compilado e revisado. Validação no jogo aguarda o criador. Uma execução de `dotnet build --no-incremental` em 14,11 s, 0 erros e 2 avisos anteriores. CS0108 em InventarioCheck.cs linha 160 e CS0219 em TechCheck.cs linha 143. Os arquivos apontados não foram alterados.
