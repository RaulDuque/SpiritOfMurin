# 11A · Lobos da Encosta Cinzenta

## Encerramento · 16/12/2026

**Aprovação estética definitiva do criador.** Guardião da Alcateia B, perfil 9/4 para todos os adultos, e Alfa Carmesim em Alerta são as referências oficiais da [Art Bible](../../design/art/art-bible.md). As animações aprovadas permanecem como em 998ab9b.

| Commit | Escopo conferido |
|---|---|
| 061fd03 | Auditoria, decisões e prancha inicial |
| a704c0f | Malha, pelagens e leitura dos estados de Wolf |
| d6c64db | Galeria, Inspeção e mapa opcional |
| 998ab9b | Comparação em 1× e 3×, documentação e roteiro |

**Revisão estática direta, sem revisor independente.** A comparação com 767f8a7 não mostrou regressão comprovada que exigisse alterar código. Wolf lê a distância percorrida e os estados para desenhar, sem escrever na mira, nos parâmetros de colisão ou no cérebro. A apresentação mantém o último lado na zona morta, o pouso em 75% e a abertura baseada no tempo extra real. O buffer de índices tem margem para a vizinhança do contorno e reutiliza as linhas ocupadas. Galeria, Inspeção e mapa continuam usando LoboArt. As definições de IA, balanceamento, Atlas, Juca e saves ficaram intactas.

O fechamento altera apenas documentação. A compilação da etapa 2 continua válida para o mesmo código. [Validação funcional pendente](../tasks/testes-pendentes.md#ateliê-11a), incluindo desempenho e continuidade. As hipóteses para 11G ficam registradas abaixo, sem mudança de comportamento.

## Etapa 2 · Guardião da Alcateia implementado

16/12/2026 · **1B · 2B · 3B · 4B · 5B · 6B · 7B · 8A**. O criador escolheu o perfil B para todos os adultos. A referência do Alfa Carmesim é B em Alerta. A escolha substitui a recomendação inicial de combinar A e B. O trabalho foi desenvolvido em `atelier/fauna-viva-lobos` para integração à main após a aprovação definitiva.

[Abrir a comparação em 1× e 3×](2026-12-16-atelier11a-fauna-lobos.html#5) · [Roteiro de validação](../tasks/testes-pendentes.md#ateliê-11a)

### Como comparar

A primeira faixa mantém o Alfa Carmesim de perfil em Alerta, na mesma linha de chão, com luz neutra e respiração a 40%. À esquerda fica a função B original da prancha 061fd03. À direita fica uma segunda implementação em JavaScript, transcrita de Quadro em [LoboArt.cs](../../src/Elements/Fauna/LoboArt.cs), com paletas e expressões geométricas extraídas do código. A rasterização reproduz o preenchimento em faixas, o arredondamento e a vizinhança de oito pixels para o contorno. A prancha usa fase escolhida e formas padrão. Ela não executa C#, não lê a cena nem demonstra equivalência pixel a pixel no Godot. Abertura local no navegador integrado bloqueada na etapa 1. Nesta entrega a revisão do HTML foi estática, incluindo sintaxe JavaScript.

Para julgar as diferenças em movimento, selecione uma fase, desative os nomes e alterne B e C# no mesmo quadro. A vista de anatomia mostra o envelope com e sem contorno. Na transcrição, a chuva e a noite ativam o recorte automaticamente. Os controles históricos de cicatriz e listras alteram apenas os estudos. As referências do Atlas permanecem separadas.

### Onde encontrar

| Variante | Campanha | Referência direta |
|---|---|---|
| Negro e Cinzento | Encosta Cinzenta, adultos comuns com pelagem determinada pela semente | Galeria, fileiras de lobos da Planície, ou Inspeção F → 8 |
| Alfa | Líder de alcateia comum | Mesmos mostruários, coluna Alerta e ciclo do uivo |
| Alfa Carmesim | Líder raro, 1% por alcateia. Uma jornada específica pode não ter o raro | Galeria → Alfa Carmesim → Alerta. Inspeção F → 8, quarta linha. Mapa opcional, encontro de alcateia com ForceRare |
| Filhotes | Perto da toca quando gerados, 35% por grupo | Galeria, nova fileira juvenil após os adultos, com descanso, trote e retorno |

### Mudanças e limites técnicos

- **a704c0f** traz a malha B e a conexão a Wolf.PoseOf. O desenho usa peito 9, ventre 4 e apenas um fator de porte. A cabeça juvenil usa 1,42 sobre a malha reduzida. A crista do Carmesim conserva as pontas assimétricas, o grafite avermelhado e o olho aceso. O uivo gira o focinho sobre a garganta. A carcaça usa o mesmo desenho em Morto, com olhos fechados e membros estendidos.
- O perfil é espelhado depois da rasterização. A componente vertical de Facing controla encurtamento, sobreposição da cabeça e altura de ombro e quadril. Mantém-se o último lado válido dentro da zona morta de 0,05. O despertar de até 0,22 s é apenas visual ao sair do repouso para estados compatíveis. O passo deriva da distância efetiva. A finta usa o tempo de Feint, a cobertura abre a base e o aviso é exclusivo de Tell. Travel e ExtraRecover continuam comandando o salto e a abertura.
- SceneLight fornece luz diurna e chuva para o recorte no dorso e na face. Sombra local com opacidade 0,35 no chão e 0,17 em voo. A projeção ambiental continua em PlainsShadows. Não há consulta de oclusão por árvore ou material específico de lama. O contraste nesses fundos precisa de avaliação em cena.
- **d6c64db** adapta a grade de [Inspeção](../../src/Dev/InspecaoLobo.cs), a [Galeria](../../src/Dev/Vitrine.cs) e o [mapa opcional](../../src/Plains/PlainsGame.TestMap.cs). A Inspeção mostra o ciclo a 1× para acomodar os novos envelopes. O Atlas e a seleção natural da campanha permanecem independentes.
- O desenho reutiliza um buffer de índices de 192×128, 24 KiB por thread que desenha, e doze cores. Limpa as linhas usadas e agrupa pixels contíguos. Os polígonos usam espaço temporário na pilha. Não há textura por quadro, cache por instante ou busca de criaturas nova. A malha custa mais operações geométricas. Não há medição de FPS ou memória nesta etapa.
- Revisão estática direta sem revisor independente. Steer e seu limite de sondagens, o tratamento de corpos inválidos, a remoção de Died, o consumo das carcaças, o vetor de passos e a busca de presas continuam na lógica anterior. Nenhuma alteração no cérebro, JSON, dano, progressão, assistência, colisões, rastreamento, Juca, saves ou desenhos das outras famílias.

### Validação e encaminhamento

Compilado e revisado. Validação no jogo aguarda o criador (checklist abaixo).

Uma execução de `dotnet build --no-incremental` concluiu com **0 erros e 2 avisos**. CS0108 em InventarioCheck.cs, linha 160, por ocultação de Control.Size. CS0219 em TechCheck.cs, linha 143, por variável went sem uso. Ambos em arquivos alheios à alteração. Nenhum teste, simulação, jogo, Godot ou Painel executado.

- [ ] Conferir B e Carmesim em Alerta, no escuro e em silhueta.
- [ ] Observar troca de rumo, finta, mira, pouso e duração da recuperação.
- [ ] Conferir grupo, filhotes, Juca, reentrada e custo conforme o roteiro vinculado.

**Ateliê 11G, apenas para avaliação futura.** Investigar retorno a Spot bloqueado, oscilação nos desvios, sobreposição no cerco, continuidade P3 após meditação e custo das buscas de presas. Registrar evidência antes de propor alterações. A decisão 8A mantém o comportamento atual.

---

## Histórico da etapa 1 · referências e diagnóstico anteriores à implementação

As descrições de código, limites da primeira entrega e recomendações seguintes referem-se à base 767f8a7. A escolha acima prevalece.

16/12/2026 · Etapa 1 · Direção em avaliação · [Abrir prancha](2026-12-16-atelier11a-fauna-lobos.html)

**Recomendo C por papel.** Em 1×, comece pela fileira embaralhada em preto. Procure a nuca curta e a cauda baixa do Negro, a linha mais alta da cauda do Cinzento, o peito de apoio do Alfa, as duas quebras longas na crista do Carmesim e a relação cabeça/patas do filhote. Revele os papéis só depois. Se o reconhecimento depender do olho ou da cor, o desenho ainda precisa de ajuste. Compare depois o aviso e a finta na aba 4. A avaliação visual permanece aberta.

## Procedência e limites

Base histórica 8f62493 → main 767f8a7 por avanço direto. A diferença é a [ficha 11A](../../promptgpt/atelier/11a-fauna-viva-lobos-e-alcateia.md). Trabalho em `atelier/fauna-viva-lobos`. Somente HTML autônomo, relatório e índice. Revisão estática direta, sem revisor independente. O navegador integrado bloqueou file://. A sintaxe JavaScript foi conferida sem executar a prancha. Não houve verificação visual no navegador, medição de FPS, compilação, teste, simulação nem execução do jogo, Godot ou Painel.

- **Atual¹** usa os 24 conjuntos de comandos de desenho dos quatro adultos do [Ateliê 05](2026-12-03-atelier05-prancha.html), dois instantes por fase de aviso, salto e recuperação. O [gerador](../../tools/pranchas/encontros/Program.cs) chama LoboArt.Draw. Apenas leitura. Para a comparação, sombra e sinal foram separados e reposicionados. O seletor avança entre amostras, sem inventar quadros originais intermediários.
- As demais poses atuais são reconstruções da [transcrição T08f](2026-11-30-t08f-prancha-lobos.html) com atualização do grafite, tórax, ombros, patas, cauda, proporções juvenis e postura de cerco pelo C# atual. Podem diferir por arredondamento, movimento, pose de morte e detalhes da cabeça. Nenhuma imagem é captura de execução. A abertura curta e a longa compartilham desenhos, com durações distintas.
- **Montagem** reaproveita da [prancha 10](2026-12-15-atelier10-caminhos-e-viajantes.html) o Espadachim Negro B de 48 px, Natureza Viva C, afloramentos C, trilha de 48 px, sandália, Juca e esboço de javali. Luz, chuva, sombra projetada nas guias, toca, presa abatida e distâncias entre figurantes são ilustrativas. O mesmo apoio é mantido na troca de modelo. Desligue as guias para julgar a leitura.
- **Novos estudos** A, B e C desenham as massas em pixels inteiros. Planos distantes escuros, coxa larga, joelho anterior, jarrete posterior, escápula à frente, pulsos, trufa, mandíbula e tufos em leque. Ciclo de marcha com apoio em 60% da passada, extensão e recolhimento na corrida, atraso progressivo na ponta da cauda e uivo de aproximadamente 54°. Respiração e despertar são estudos de transição. As oito setas ilustram deslocamentos com perfil, encurtamento e sobreposição. Não são oito matrizes finais. A régua da aba 4 tem relógio próprio. As outras fileiras usam fase normalizada comum para permitir comparação. Nenhuma rotina do cérebro é executada.
- Referências de decisão histórica — [Art Bible](../../design/art/art-bible.md), [GDD T08f](../../design/gdd/fauna-lobo.md), [auditoria D07 e D18](../../promptgpt/auditoria-pos-openbot-decisoes.md), [Ateliê 05](2026-12-03-atelier05-encontros-isolados.md), [Ateliê 07](2026-12-12-atelier07-heroi-murim.md), [Ateliê 08](2026-12-14-atelier08-natureza-viva.md), [Ateliê 09](2026-12-14-atelier09-rochas-jazidas.md), [Ateliê 10](2026-12-15-atelier10-caminhos-e-viajantes.md). As aprovações anteriores são parâmetros de comparação.

## Caminho até a tela

1. [plains_lobo.json](../../assets/data/plains/plains_lobo.json) → [WolfSettings, WolfShapeData e WolfPackBrain](../../src/Creatures/WolfPackBrain.cs). Valores abaixo são do JSON ativo. Os inicializadores de WolfSettings e LoboForma.Padrao são reservas. Current guarda a leitura e Reload atualiza a edição. Forma de referência coincide com os padrões. Um parâmetro de forma não mede o sprite inteiro.
2. [PlaceWolfDen](../../src/Plains/PlainsGame.Wolf.cs) reutiliza a posição salva. [PlainsGenerator.WolfDen](../../src/Plains/PlainsGenerator.WolfDen.cs) fornece WolfPack na âncora e sinais de entrada. [PlainsWorld](../../src/Plains/PlainsWorld.cs) verifica PackId, cria o grupo e registra quedas. [WolfPack._Ready](../../src/Creatures/Wolf.cs) deriva identificadores, consulta carcaças e cria corpos vivos. A semente e o lugar fixam 5–9 adultos incluindo o líder, mais 1–3 crias com probabilidade de 35% por grupo.
3. [Wolf.cs](../../src/Creatures/Wolf.cs) coleta posições, ruído, hora e presas. Brain.Update devolve passos. Drive resolve deslocamento e contato. Pose → PoseOf → [LoboArt.Draw](../../src/Elements/Fauna/LoboArt.cs) → Montar, PesoDe, pernas, cauda, corpo, ombros, cabeça ou desenho deitado/morto → Flush. Lista reutilizada por thread, contorno de 1 px por retângulo elegível, tinta e clarão. Assist desenha o corredor antes do corpo. [AmeacaArt](../../src/Elements/Fauna/AmeacaArt.cs) coloca o sinal acima da cabeça no aviso conforme [threat_mark](../../assets/data/plains/plains_fauna.json), ligado. Sem PNG no caminho de desenho identificado.

| Exemplar | Origem exata | Identidade a preservar |
|---|---|---|
| Negro | Índice adulto > 0, BlackShare 0,5, Comum + Negro | Grafite #414956 e âmbar |
| Cinzento | Alternativa do mesmo sorteio, Comum + Cinza | Garganta clara e manto cinza |
| Alfa | Índice 0, Coat Negro, Papel Alfa prevalece | Ombros, crista e pigmento de esforço |
| Carmesim | Alfa do grupo raro, 1% por grupo ou ForceRare na demonstração | Listras originais comparáveis à brasa, sem nova raridade |
| Filhote | Índices após adultos, Coat sorteado, Papel Filhote prevalece | Paleta juvenil única, cabeça em fator 1, corpo 0,60, focinho com 0,5 adicional, pernas com 0,85 adicional |

[Carcass](../../src/Creatures/Carcass.cs) reutiliza Morto com variante, raridade e lado direito. [Galeria](../../src/Dev/Vitrine.cs) monta quatro aparências adultas em sete poses com StillWolf. [Inspeção](../../src/Dev/InspecaoLobo.cs) combina PoseOf animada e poses diretas em quatro linhas, inclusive demonstrações fora da seleção natural. [Mapa opcional](../../src/Plains/PlainsGame.TestMap.cs) calcula Caixa, usa StillWolf e inclui uma alcateia real com ForceRare. Os cinco [lobos do Atlas](../../src/Elements/Fauna/LoboDoAtlas.cs) são descobertos por reflexão tanto na Galeria quanto nesse mapa. A antiga anotação de exclusividade da Galeria está desatualizada. As matrizes Tintas, Patas, Corpo e Cabeca dos arquivos LoboSombraDeEbanoArt, LoboMantoDaBrumaArt, LoboLuarBrancoArt, LoboGuardiaoDaGeadaArt e LoboBrasaDoPoenteArt foram transcritas separadamente. Nenhum desses cinco substitui Wolf.

## Medidas e luz

Corpo 16, focinho 4, orelha 4, cauda 9 e perna 7. Alfa já recebe 1,25. Corpo central em duas alturas, peito comum já alcança dois pixels além da faixa nominal de cinco, babador do Alfa chega a top + 8. Evitar empilhar mais 20%. No estudo, em coordenadas anteriores à escala, A fecha o peito a 7 px da cernelha e o ventre a 3 px do dorso. B usa 9 e 4. C distribui esses perfis. O espaço negativo entre cotovelo e coxa importa mais que espessar toda a barriga.

Envelopes em px obtidos pelos extremos dos comandos originais do Ateliê 05. Cada par mostra tinta / com contorno, sem sombra e exclamação. A [aba Anatomia](2026-12-16-atelier11a-fauna-lobos.html#2) mede a área opaca de cada desenho da prancha em cada instante, inclusive crias e propostas. Os números de uma reconstrução não substituem LoboArt.Caixa.

| Corpo | Aviso 25% | Voo 40% | Recuperação 30% | Raio BodyRadius / CollisionShape2D |
|---|---|---|---|---|
| Negro e Cinzento | 33×12 / 35×14 | 38×8 / 40×10 | 30×13 / 32×15 | 9 / 4 |
| Alfa e Carmesim | 41×18 / 43×20 | 46×13 / 48×15 | 38×17 / 40×19 | 12 / 5 |
| Filhote | indisponível | indisponível | indisponível | 6 / 3 |

O círculo de movimento e o raio usado pelo sistema de alvos são independentes da mordida. [PlainsShadows](../../src/Plains/PlainsShadows.cs) já projeta CharacterBody2D de creatures com Cast(10,4) orientado por [SceneLight](../../src/Plains/SceneLight.cs). LoboArt mantém contato L+6 por 3. Conservar uma única projeção, aliviar contato em voo e evitar halo sobre a ameaça.

## Estados, intenção e leitura

A direção lógica abaixo é Facing. A arte atual conserva o último sinal de X com |X| > 0,05 e espelha o perfil. Movimento visual considera velocidade² > 4. Salvo indicação, T é o relógio visual, não porcentagem de progresso. O traço em contato indica ausência de dano de mordida e de abertura especial.

| Entrada / estado | Pose atual e progressão | Direção lógica → leitura artística | Contato / abertura | Saída |
|---|---|---|---|---|
| Calma, Rest | Deitado, 4–10 s em ciclos adultos | Última → peito em repouso, orelha acorda primeiro | — | NextCalm ou alarme |
| Meta de borda, Patrol | Andando a 34 px/s | Meta → apoio alternado | — | <3 px ou após 8 s |
| Pausa, Sniff | Farejando parado, Andando em movimento, 1,6 s no ciclo | Último rumo → focinho desce | — | NextCalm ou alarme |
| Percepção, Alert | Alerta, relógio coletivo 0,7 s | Jogador → orelhas altas | — | StartHunt ou retirada |
| Líder vivo em StartHunt, Howl | Uivando, 1,2 s | Perfil retido → garganta elevada | — | Chase, bônus de grupo por 8 s após uivo |
| Aproximação, Chase | Correndo, 118 px/s | Vaga no anel → extensão | — | Aproximação da vaga leva a Circle |
| Órbita, Circle | Cercando a 92 px/s ou Alerta parado | Alvo, passo lateral → cabeça para dentro | — | Seleção, finta ou mudança de fase |
| Comum elegível, Feint | Cercando, 0,30 s ida + 0,30 volta | Olha alvo nos dois sentidos → apoio curto reversível | — | Circle |
| Seleção, Tell | Agachado, StateTime / 0,55 | Rastreia antes de 0,385 s, depois fixa → jarretes e ! | Sem mordida, golpe interrompe | Lunge ou Recover |
| Saída, Lunge | Bote, Travel / 84, pouso em 0,75 | Rumo fixo → peito avança e dianteiras baixam | Uma vez durante o salto | Distância, colisão ou aparo |
| Fim ou interrupção, Recover | Recuperando, tempo / (0,9 + extra) | Último → peso nas dianteiras, elevação nos 30% finais | Abertura por toda a fase | Chase e recarga |
| Grupo vencido, Retreat | Recuando em movimento, Alerta parado | Fuga, depois jogador → cauda recolhida | — | Reagrupa após 10 s sem Cover |
| Líder com companhia, Cover | Alerta | Jogador enquanto ocupa posição entre os lados → base ampla | — | 2,2 s ou comuns além de 216 px |
| Volta, Return | Andando a 54,4 px/s nos adultos | Spot → marcha | — | <5 px, Alfa repousa e comuns farejam |
| Presa morta, Feed | Correndo até a vaga, Comendo parado | Vaga e depois alimento → mandíbula baixa | — | Consumo, perda ou intrusão |
| Filhote, PupStep | Rest 1,5–5 s, Patrol correndo, Return andando a 40 px/s | Meta local ou Spot → trote e recolhimento | — | Patrulha <3 px ou >3 s, refúgio ≤5 px em Alarm, Hunt e Retreat |
| Vida esgotada, Dead | Morto, carcaça | Perfil direito na carcaça → patas soltas | Sem ação | Última parte recolhida |

**Sinais já úteis do Ateliê 05.** Cerco baixo, transferência aos jarretes durante a mira, peito alongado em voo, cotovelos na abertura e pigmento do Alfa migrando com o esforço. Feint e Circle móvel convergem para Cercando. Cover, Alert e recuo parado convergem para Alerta. Para distinguir intenções, propor somente indicadores de apresentação derivados do estado e tempo existentes. Sem segundo cérebro, sem novo aviso de ataque.

**Janela real.** Restam 0,165 s de direção fixa. 84/230 ≈ 0,365 s livres. Travel soma velocidade × delta, não mede uma trajetória física após colisão. A distância é verificada antes do avanço físico, estritamente <11 px para jogador elegível ou <15 px para presa sem galhada. O pouso gráfico aos 63 px não extingue dano. Drive usa Parried quando encontra obstáculo. Aparo acrescenta 0,6 s e empurra 14 px. Golpe durante Tell abre recuperação com 0,2 extra, durante Recover soma 0,2. O lobo não concede prática de contorno de guarda. Preservar todas as janelas.

## IA e balanceamento atuais

- Percepção em px para parado, furtivo, marcha e ruído — 60/100/200/260. Repouso ×0,6, noite ×1,25, cumulativos. A propagação entre adultos a menos de 225 px acrescenta 0,25 s. Às 18h40 a caça distante está disponível. Das 19h30 até antes das 5h30 a entrada em raio de 320 px da toca também pode iniciar perseguição direta, mesmo abaixo da percepção. As guias não pertencem à campanha.
- Um atacante em Tell ou Lunge. PickBiter prefere Alfa vivo, em Circle e pronto quando o contador de botes completos está em 2 módulo 3. Senão escolhe o comum elegível mais próximo, preservando o primeiro no empate. Sem candidato, espera. Interrupções antes da conclusão podem adiar a contagem. Anel base 72, líder ×1,3, rotação 22°/s. Finta perto da vaga, comum com recarga >0,4, sem outra finta, sorteio por faixa temporal contra 0,35 × 0,25. Não equivale a 35% por quadro.
- Recarga base 2,4 s ×0,6 sob uivo, ×0,7 à noite, ×0,8 no Carmesim. Dano base contra jogador 1,5 ou 3 no Alfa. Raro ×1,3 no dano e ×1,4 na vida do líder. HasPups significa ao menos uma cria viva e aplica ×1,3 à mordida dos adultos antes do adicional por nível. A cria não ataca. Vida de referência 5/10/2, sujeita à progressão dos adultos.
- Beaten considera perda do Alfa, pelo menos teto de 40% dos adultos perdidos ou vida agregada ≤45%. NoRetreatNow requer simultaneamente noite, configuração e jogador dentro do território. A refeição também provoca defesa a até 160 px, sem por si só proibir recuo. Perseguição territorial termina ao sair das áreas protegidas. Fora dela há limite de 560 px com centro do grupo além de 60% desse limite.
- Coelho, javali, raposa, faisão e cervo são presas configuradas. Na calma, presa territorial sem galhada pode iniciar caça a qualquer hora, respeitado o descanso. Cervo distante até 1.800 px entre 18h e 6h. GatherPrey expande raio local a 560 durante HuntDeer. Anéis configurados de 56 e 96 px. Desistência após 40 s. BitePrey usa 1,5 e fator 1,5 do Alfa, sem XP de caça do jogador. Alimentação soma 60 s com algum adulto a até 24 px. Descanso de caça de 120 s. UpdateMeal procura a carcaça diferida por até 2 s e Consume marca cada parte retirada. Não gerar outro objeto de alimento.

## Continuidade, custo e riscos

| Classificação | Constatação e ação recomendada |
|---|---|
| Observação estática | PlainsWorld transfere IRoamingGroup ao bloco carregado do centro quando possível e verifica PackId. _ExitTree desliga eventos e libera objetos próprios. A recriação usa semente, toca salva, CarcassAt e IsPartTaken. Sem restauração por esse caminho de fase, órbita, alvo, recarga, posição momentânea ou tempo da refeição. Não prometer retomada no mesmo quadro. |
| Observação estática | [DangerAt](../../src/Plains/PlainsGame.Trail.cs) aceita adulto atingível válido no mundo a ≤6×32 px, exclui cria. ShowPrints exige grau >0. [FreshTracks](../../src/Creatures/FreshTracks.cs) usa 18 px ou 22 no Alfa. [PegadaArt](../../src/Elements/Fauna/PegadaArt.cs) desenha pegadas sem exigir grau. ExamineWolf acrescenta distância no grau 1 e informações progressivas até leitura de cerco no 3. |
| Observação estática | O passo físico cria um vetor Step por grupo e percorre criaturas em cache para localizar presas. UpdateMeal procura filhos enquanto aguarda a refeição. A arte já reutiliza a lista de retângulos. Não adicionar consultas globais por lobo, textura por pose a cada quadro ou cache indexado por tempo contínuo. Avaliar reutilização do vetor somente com perfil autorizado. |
| Hipótese de bloqueio | Steer sonda 12 px e tenta ambos os lados em 30°, 60°, 90° e 120°, priorizando paridade. Sem saída retorna zero. ReturnStep não tem o limite temporal de Patrol. Um Spot inacessível pode sustentar Return. Verificar antes de propor desvio local separado. |
| Hipótese de leitura | Corpos próximos podem sobrepor caudas e a troca de sinal além da zona morta pode inverter o desenho em desvios curtos. Checar nove adultos, uma única exclamação, pés e crista no limite de bloco. Não ampliar colisões para compensar volume visual. |
| Limitação documentada D18 | Coesão após afastamento, meditação, descarregamento e reentrada exige observação autorizada. Preservar P3. Sem alegação de duplicação ou perda comprovada. |

## Oito decisões apresentadas na etapa 1

Custos relativos de implementação futura. Baixo indica ajuste localizado, médio exige redesenhar um conjunto de fases, alto envolve várias vistas ou consumidores. As medidas são alvos na malha base, antes da escala. Nenhuma opção já foi aplicada ao jogo.

| Decisão | A | B | C | Recomendo e por quê |
|---|---|---|---|---|
| [1 · Perfil](2026-12-16-atelier11a-fauna-lobos.html#2) | Caçador 7/3 em todos, médio | Guardião 9/4 em todos, médio | 7/3 comuns, 9/4 líderes, juvenil próprio, alto | **C** mantém vãos nas patas e distingue hierarquia |
| [2 · Juba e cauda](2026-12-16-atelier11a-fauna-lobos.html#5) | Listras e crista atual, baixo | Juba larga, cauda pesada, brasa recortada sem cicatriz, médio | B com cicatriz curta, médio | **B** mantém o rosto livre para o olho e a ameaça |
| [3 · Idade e pelagem](2026-12-16-atelier11a-fauna-lobos.html#1) | Proporções e paletas atuais, baixo | Cabeça juvenil 1,42× na malha reduzida, focinho curto, nuca grafite e manto claro nos adultos, médio | B com duas pelagens juvenis, alto | **B** preserva uma leitura de idade e a paleta juvenil única |
| [4 · Rumo](2026-12-16-atelier11a-fauna-lobos.html#3) | Perfil espelhado, baixo | Perfil e três quartos para cima e baixo, médio | Oito desenhos dedicados, alto | **B** melhora diagonais sem multiplicar todas as poses |
| [5 · Intenção](2026-12-16-atelier11a-fauna-lobos.html#4) | Poses compartilhadas, baixo | Diferenciar finta, passo lateral, base de cobertura e abertura proporcional, médio | B com transições próprias para todos os pares, alto | **B** deriva o gesto do estado, mantém o sinal exclusivo |
| [6 · Luz](2026-12-16-atelier11a-fauna-lobos.html#7) | Contato e projeção atuais, baixo | Contato mais leve no ar e recorte curto só em fundo escuro, médio | Recorte permanente, baixo | **B** protege o Negro na lama e evita brilho constante |
| [7 · Integração](2026-12-16-atelier11a-fauna-lobos.html#1) | Campanha isolada, médio, risco de divergência | Arte comum à campanha, carcaça, Galeria, Inspeção e mapa, Atlas intacto, alto | B e revisão das cinco matrizes, alto e escopo adicional | **B** mantém mostruários coerentes e preserva originais |
| [8 · IA independente](2026-12-16-atelier11a-fauna-lobos.html#6) | Manter regras e balanceamento, custo zero | Investigar retorno bloqueado em rodada futura autorizada, médio | Estudar separação local após evidência, alto | **A** não há falha funcional reproduzida que justifique mudança agora |

### Escolha do criador em substituição à sugestão inicial

```text
1B · 2B · 3B · 4B · 5B · 6B · 7B · 8A
```
