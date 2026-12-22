# Águas do Murim · hidrografia v3

[Abrir o panorama navegável e a costa independente](2026-12-22-hidrografia-v3.html) · [Referências e transcrição artística anteriores](2026-12-22-atelier11e7-bacias.html)

Decisões 1B, 2B, 3A e 4B recebidas. Implementação na branch atelier/fauna-viva-repteis. A avaliação visual e funcional permanece aberta.

## O que muda para o jogador

A campanha nova usa bacias hierárquicas. Água, vau raso, banco e terra continuam sendo classes do terreno. Uma ilha é chão navegável com margem própria. O contorno pode concentrar enseadas, pontas de terra, vegetação ribeirinha e trechos pedregosos. A profundidade visual continua a cargo da paleta do Imugi e do terreno Da Relva ao Mar. Não se alteraram câmera, travessia com Ki, árvores, répteis, recompensas ou geração de minérios.

**Jornadas antigas.** A escolha acontece pelo marcador LakeGeneration, inclusive no prólogo e no despertar. Uma jornada criada agora recebe 3. Um salvamento do Vale sem marcador conserva 0 até o despertar. A Planície utiliza o fluxo anterior T09/T13 para registros diferentes de 3, mantendo LakeLegacyCells e LakeBlocked, inclusive o tratamento histórico de gravações anteriores aos lagos. Ao salvar esse fluxo, o marcador permanece na família 2. A escolha também vale em terreno inexplorado. Não se promove uma jornada antiga em função do número de blocos vistos. Galeria, mapa de testes e laboratório ficam fora da v3. Nenhum save foi aberto ou regravado nesta entrega.

**Compatibilidade futura.** Os parâmetros da v3 não são copiados para cada save. Congelar os valores publicados quando houver jornadas definitivas. Mudanças que afetem a forma, os pesos, as reservas ou a sequência de sorteio devem ganhar nova versão preservando os parâmetros da v3. Uma versão anterior do executável não sabe gerar bacias v3. Evitar abrir uma jornada v3 com ela.

## Distribuição e geometria

Fonte de dados em assets/data/plains/plains_worldgen.json, seção lakes.hydrography. As classes antigas continuam em size_classes. Cada bloco tem 16 × 16 ladrilhos de 32 px. A célula base permanece com 6 × 6 blocos. Um proprietário é o canto de uma região alinhada da hierarquia, inclusive em coordenadas negativas. Os IDs usam as coordenadas desse proprietário. Um pai selecionado impede o sorteio dos descendentes. Uma formação rejeitada mantém a reserva seca, sem substituição silenciosa por outra classe.

| Porte | Peso por candidato | Diâmetro base em px | Região em blocos | Ilhas propostas por descritor | Fração de área circular estimada |
|---|---:|---:|---:|---:|---:|
| Lagoa | 45% | 256–640 | 6 × 6 | 0 | 0,41% |
| 1× | 28% | 640–1.088 | 6 × 6 | 0 | 0,69% |
| 2× | 17% | 1.280–1.728 | 6 × 6 | 1 | 1,65% |
| 4× | 7% | 2.850–3.150 | 12 × 12 | 3 | 2,69% |
| 8× | 2,5% | 5.700–6.300 | 24 × 24 | 6 | 3,84% |
| 10× | 0,5% | 7.125–7.875 | 24 × 24 | 8 | 1,20% |

O perfil 1× usa o cubo de um valor uniforme para concentrar o raio perto do limite baixo e manter o antigo intervalo até 17 ladrilhos. A média do diâmetro é 752 px. O 2× conserva o teto anterior de 27 ladrilhos e tem média de 1.504 px. Os três maiores têm médias de 3.000, 6.000 e 7.500 px. Os diâmetros são anteriores à ondulação. Recortes e bancos podem unir ou separar pequenas ilhas.

**Cálculo.** Para pesos w em pontos percentuais e lados s em células locais, a soma de w × s² é 166. A massa de seleção por região é 0,85 × w × s², condicionada à massa ainda livre dos níveis maiores. Assim a expectativa antes dos vetos é de 85/166 formações por célula base, ou uma a cada 1,95 células de área. Isso equivale a um espaçamento quadrático de referência de 134 ladrilhos, não a uma distância garantida entre centros.

Para raio a + b × U^p, o raio quadrático médio no sentido de E[R²] é a² + 2ab/(p+1) + b²/(2p+1). Somando π × E[R²] × 0,85 × w / (166 × 96²) resulta **10,48%** de área circular. Os dois maiores portes juntos respondem por cerca de 5,04 pontos percentuais. A soma dos quadrados das amplitudes harmônicas dividida por dois limita o acréscimo relativo de área do contorno contínuo a aproximadamente 1,27%. Ilhas e rejeições reduzem a água. Bancos, riacho e arredondamento da malha ficam fora desta conta. A superfície real, a frequência aceita e a conectividade por semente não foram medidas. Mantive os pesos iniciais para avaliação.

## Continuidade, protegidos e riscos

- A envoltória limita o raio ondulado a 1,31 R. A reserva inclui a margem, folga e metade de um corredor de 12 ladrilhos em cada lado. Envoltórias de regiões vizinhas não se sobrepõem. Isso deixa caminhos secos ao redor das formações, sem garantir que cada ladrilho do corredor esteja livre de árvores ou obstáculos.
- O gerador reserva 144 ladrilhos ao redor da origem e ao menos 22 além da margem do riacho. Conserva as verificações da clareira, bosque, encosta, recursos forçados, lugares fixos, carimbos e bloqueios. As travessias e as cavernas consultam a envoltória, inclusive para não escolher ilhas por engano. O Cais verifica o disco das bacias. Quando uma estrutura é procurada depois dos lagos, a busca também pode recusar a posição da estrutura. O Vale tem mapa próprio.
- Essa proteção é geométrica. Não existe nesta entrega prova por busca de caminho de todas as missões, acessos secundários, portões, rotas alternativas ou recursos essenciais para todas as sementes. Conferir casos extremos de posicionamento e retorno antes de integrar. Não há recálculo de masmorras internas.
- Os eixos de desembarque das ilhas excluem rolagens comuns de objetos e animais. Água rasa na borda da ilha, mergulho e distância de peixes consideram a mesma função de distância. A quantidade de tartarugas continua dependente da chance por banco elegível. Mais margem pode alterar o total local sem mudança da chance.
- Mapa e minimapa da v3 usam os blocos descobertos, sem revelar a bacia inteira. O nome é preso ao primeiro ponto de água registrado no mapa. O comportamento anterior permanece nas jornadas legadas. A posição de rótulos pode variar com a ordem de descoberta.
- Os patos usam até 96 sondagens angulares da borda externa e uma janela máxima de 33 × 33 ladrilhos ao redor do pouso. O ID do lago continua estável na migração. A escolha de destino continua por proximidade entre centros. Não há migração entre setores de um mesmo lago. A presença de peixe é ambiental, sem nova mecânica de pesca.
- Cache limitado a 512 entradas de célula por padrão, incluindo resultados vazios. O descarte em lote pode produzir picos ao refazer consultas. O contorno precisa de até 8 verificações adicionais de ilha por ponto. Os oito vetores de ilha ocupam 96 bytes brutos por formação ancestral, fora arrays, índices e objetos. Nenhuma matriz de 7.500 × 7.500 px é criada. Uma única imagem RGBA8 desse tamanho consumiria cerca de 214,6 MiB. Medir picos de geração, descarte, busca de margem, mapa e memória em longas viagens.
- O comparativo HTML tem sua própria projeção JavaScript do hash, pesos, hierarquia e formas. A janela conta centros em 48 × 24 células locais. Não lê saves, não executa a campanha e não reproduz todos os vetos de estruturas ou o desvio do Cais. A flora e a posição do riacho são ilustrativas. A aba costa implementa outro campo procedural apenas no navegador, com praia seca e úmida, falésias, recifes, ilhas, ondas, tempestade e abismo. Nenhuma navegação marítima, criatura ou regra oceânica foi introduzida no jogo.

## Evidência e avaliação

Revisão estática direta, sem revisor independente. Uma compilação final com `dotnet build --no-incremental` em 23,21 s, zero erros e dois avisos preexistentes em InventarioCheck.cs e TechCheck.cs. No Chrome local observei os seis portes no panorama da semente 259081, a margem ancestral e as vistas costeiras, inclusive a ilha. A janela HTML indicou 641 centros. Essa contagem não é uma medição do gerador da campanha. Ajustei no protótipo a transição da falésia e os limites de influência das ilhas. Não executei testes, simulações do jogo, Godot, jogo ou Painel.

Compilado e revisado. Validação no jogo aguarda o criador (checklist abaixo).

1. Em uma jornada antiga, comparar pontos conhecidos e uma região inédita com a mesma versão anterior. Conferir a retomada do prólogo antigo e as gravações principal e anterior.
2. Em uma nova jornada, atravessar bordas e ilhas, afastar-se, voltar e recarregar. Conferir mapa, água rasa, Ki, peixes, patos e tartarugas.
3. Seguir os vaus e a Trilha até o Cais, entrar nas cavernas, validar missões, recursos, masmorra do Sulco e travessias. Observar FPS e memória em viagem longa.

[Lista de verificações preservada](../tasks/testes-pendentes.md)
