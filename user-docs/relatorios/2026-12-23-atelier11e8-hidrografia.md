# 11E.8 · Javali D e Inspeção Hidrográfica

[Prancha A–D](2026-12-22-atelier11e8-peso-repouso-voo.html) · [Primeira rodada](2026-12-23-atelier11e8.md) · [Panorama v3](2026-12-22-hidrografia-v3.html) · [Validações](../tasks/testes-pendentes.md)

## Acesso aos ambientes

Abra **Painel → Inspeção (elementos)**, cena `src/Dev/Inspecao.tscn`. Pressione **H** ou clique em **HIDROGRAFIA**. Use a fileira superior de números ou clique na opção. H ou Esc fecha o catálogo. Cada escolha abre uma sessão independente com a semente 20261223.

| Tecla | Destino | Critério de seleção v3 |
|---|---|---|
| 1 | 01 · Pequena lagoa | lagoa |
| 2 | 02 · Lago 1× | referencia |
| 3 | 03 · Lago 2× | grande |
| 4 | 04 · Lago 4× | vasto |
| 5 | 05 · Lago 8× | colossal |
| 6 | 06 · Lago 10× | ancestral |
| 7 | 07 · Ilha central | grande com uma ilha, margem no lado da ilha |
| 8 | 08 · Arquipélago | colossal com pelo menos três ilhas |
| 9 | 09 · Enseadas | vasto com faixa rasa ampliada pelo gerador |
| 0 | 10 · Margens rochosas | grande em trecho marcado por RockyShore |

**WASD** desloca o personagem. Em água funda ele nada. Segure **Shift** para caminhar sobre a água consumindo Ki. Solte para voltar a nadar. **K** usa o disparo de Ki nas condições normais da campanha, fora da natação e sem interação prioritária. A técnica fica disponível apenas nessa sessão. Os comandos de jogo respeitam o mapeamento do jogador.

**Home** descarta a sessão e reabre o mesmo cenário na margem inicial. **F9** descarta a sessão e volta ao catálogo. **F6** alterna os dados e **F7** mostra a grade dos blocos carregados. A grade da superfície fica oculta em interiores.

O painel informa bacia de destino e bacia atual, classe, centro, quantidade de ilhas, centro da primeira ilha, coordenadas do jogador, profundidade por categoria, bloco, fila de carregamento, cache, FPS e memória disponível informada pelo sistema. As dimensões estimadas usam 360 amostras do contorno externo em ladrilhos de 32 px. O cache inclui células secas. A leitura ocorre duas vezes por segundo enquanto visível. A memória disponível pode incluir espaço de troca. Não é uma medição de consumo exclusivo do jogo.

## Isolamento e limites

InspecaoHidrografia abre Plains.tscn diretamente. PlainsGame ignora argumentos de campanha, continuação, Galeria e laboratório nessa sessão. Não lê a jornada ou sua cópia, ignora dados pré-carregados, não inicia o prólogo, bloqueia a escolha de apagar e interrompe a meditação antes da gravação. O retorno recria a cena e limpa o estado transitório. Não há arquivo de jornada temporário. As preferências visuais globais continuam compartilhadas. O laboratório vazio mantém seu caminho anterior.

PlainsGame.Hidrografia consulta LakeOfCell após as reservas da Planície, com os pesos, contornos, profundidades, vegetação e renderização normais. Cada destino procura até 1.024 células alinhadas à classe e considera até 96 pontos por formação compatível. Exige margem, água rasa vizinha e ausência de elementos próximos, sem remover obstáculos. A seleção não materializa o lago inteiro. Somente a vizinhança do personagem entra no fluxo de blocos. Se a busca falhar, o painel informa a falha e a posição permanece na clareira. Nenhum dos dez destinos foi executado. A busca e o tempo de carregamento precisam de confirmação.

## Javali D

D substitui A no desenho procedural, nas oito poses, nas carcaças, nos raros e nas representações que compartilham JavaliArt. A escala de ferro continua em 1,15×. A comparação em **F → B** começa com A e D. ↑ ou ↓ percorre as alternativas, ← ou → muda a pose, R troca a variante. **F → 0** mostra os raros. O Atlas preserva as referências originais.

A sombra acompanha a largura do tronco. A poeira de preparação sai mais atrás. A centelha usa as coordenadas da presa, incluindo espelhamento e recuo. O aviso subiu para liberar a cernelha. A mancha de sangue da carcaça aumentou. O impacto lógico, a origem do dano, as colisões, a guarda e a velocidade permanecem nos pontos originais.

### 1. Como tratar a diferença entre presa e dano?

Na investida horizontal sem recuo, o ombro fica a 11,5 px do pivô. O focinho chega a aproximadamente 25,5 px e a ponta da presa a 26,5 px no comum. No ferro, a ponta chega a cerca de 29,3 px após escala. BoarBrain compara a distância entre pivôs com o raio de 15 px de BoarTuning.tres. A diferença longitudinal é de cerca de 11,5 e 14,3 px, antes do arredondamento e sem descontar a largura visual do protagonista. Parte dessa diferença já existia. D acrescenta 3,5 px no comum e cerca de 4 px no raro. A faixa de assistência continua ligada às medidas de combate.

- **A · Manter D e o raio atual.** Recomendação aplicada até avaliação em jogo. Preserva a dificuldade e pode produzir contato aparente sem dano.
- **B · Rever o deslocamento visual na investida.** Aproxima as presas da área ativa, mas exige conferir deslizamento dos cascos e transições.
- **C · Redesenhar a área ofensiva para acompanhar a frente.** Exige autorização específica, ajuste da assistência e revisão do balanceamento. Não implementado.

## Revisão estática

- **Répteis.** Inspeção → F → 2 usa Viper.PoseOf e ViboraArt para Grama e Jade. A página recebe o relógio de repouso e variação de curva. F → 3 usa Turtle.PoseOf e TartarugaArt para Riacho e Musgo-Antigo. Reposicionados o texto das tartarugas e a navegação da fauna para reduzir sobreposições.
- **Cais e trilha.** LakeFits reserva o corredor do riacho. BasinClear rejeita sobreposição com a área da vila e travessias. O posicionamento do Cais evita lagos e bocas de cavernas. ResolveTrail considera o portão e o vau. O traçado rejeita água profunda, buracos, obstáculos e travessias reservadas. Registros antigos ambíguos ainda podem exigir avaliação individual.
- **Cavernas.** A seleção de bocas evita a envoltória das bacias e exige afastamento da margem. Reservas locais não demonstram conectividade global do caminho até cada entrada.
- **Ilhas.** Shore subtrai terreno da água e IslandLanding protege eixos de passagem contra a distribuição comum de elementos. Desembarques, diagonais e ilhas pequenas ainda precisam de verificação em ambos os sentidos.
- **Jornadas antigas.** A campanha conserva a escolha da versão pelo registro da Planície ou do Vale. PlaceLakes conserva células antigas e blocos protegidos. Não foram editadas fórmulas, pesos ou dados de jornada. Nenhuma integração oceânica.

## Evidência

Revisão estática direta, sem revisor independente. Uma compilação com `dotnet build --no-incremental` teve 0 erros e 2 avisos preexistentes, CS0108 em InventarioCheck e CS0219 em TechCheck. Sem execução de testes, simulações, jogo, Godot ou Painel.

Compilado e revisado. Validação no jogo aguarda o criador (checklist abaixo).

- [ ] Percorrer os dez destinos, nadar e caminhar com Ki. Conferir Home, F9, grade, contadores e integridade dos saves.
- [ ] Avaliar D em repouso, investida, impacto e carcaça nas duas variantes.
- [ ] Conferir os quatro répteis, desembarques, cavernas e ligação entre vau e Cais em jornadas antigas e novas.
