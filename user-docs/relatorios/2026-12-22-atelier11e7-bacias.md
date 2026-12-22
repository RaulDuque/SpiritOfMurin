# Da relva ao mar · implementação 11E.7 e 08R.3

[Atlas das bacias](2026-12-22-atelier11e7-bacias.html) · [Percurso aprovado](2026-12-22-atelier11e7-08r3.html) · [Modelos originais](2026-12-22-atelier11e6-escamas.html)

## Estado da entrega

Direção ambiental B aprovada para as nove cenas. Cabeça +15% da Cascavel, Marinha A/B/C e tamanhos até 10× ratificados como referências. A produção recebeu apenas apresentação sobre os terrenos existentes e os quatro répteis da campanha. A aprovação visual da transcrição está pendente. A geografia não mudou. Não há criação automática de espécies, crescimento, migração de saves ou geração de litoral.

### Transposição e limites

- **Campo e bosque.** MeadowLight retoma wave6, a fase de 384 px do Jabuti e a combinação de senoides com grão mundial. ChunkGround.Relva mistura as duas rampas de cinco verdes com o campo F, preservando umidade, sombra, regiões especiais e calor da vila. A malha de 4 px continua sendo a base da Planície, com lâminas e flores de 1 px. ValeFlora reaproveita o atlas do sub-bosque sem semear o caminho ou a vila. ValeTerrain substitui o piso quadriculado do prólogo por manchas a cada 8 px. Não houve aumento de zoom.
- **Riacho e lagos.** O cálculo de distância usa a classe real dos vizinhos, descartando retângulos encobertos por outro mais próximo. O alcance visual de quatro ladrilhos cobre os 108 px necessários à rampa. A modulação usa ruído mundial, ondas de duas frequências e variação do fundo. A cor final incorpora 9% do leito anterior nos lagos e 42% no canal antes do tratamento local do Cais. Há barranco, vegetação aquática, traços horizontais e reflexo aproximado pela sombra, sem espelho geométrico. Mantêm-se as pedras semissubmersas, WaterFx, vento, luz e clima existentes. No Vale, a profundidade acompanha a faixa do Rio Nublado. O prólogo continua bloqueando a água onde já bloqueava.
- **Grama e Jade.** ViboraArt usa as matrizes frontais e paletas do 11E.6, 129 amostras de curva e 81 pontos reamostrados pelo arco. O traçado vai da cauda à cabeça, com espessura variável, escamas, abertura da boca e crista jade. As referências de 80 e 128 px incluem cabeça. O corpo usa arcos de 70 e 116 px, portanto a largura projetada varia. Viper acumula a distância efetivamente percorrida módulo 32 como fase local. Não se grava histórico de posições. O eixo é reconstruído a cada pose e não reproduz cada curva anterior do caminho. A frente de ataque continua determinada pelo cérebro. A animação de retorno e a transição entre poses ainda precisam ser vistas no jogo.
- **Riacho e Musgo-Antigo.** Calotas de 36 e 42 px de largura no ajuste padrão, pescoço extensível, placas deslocadas, quatro apoios, interstícios, ventre segmentado e erva com realce. O contorno usa PixelPainter. A Galeria e as carcaças chamam os mesmos desenhistas. A Inspeção teve ajustes de posição e ampliação. Manteve-se o meio ângulo de 70° e a redução de 0,9 do casco fechado. Não houve edição nos cérebros, recompensas ou arquivos de parâmetros.
- **Diversidade futura.** IndividualAnatomy separa a amostragem visual determinística do sorteio lógico. O mapeamento das três formas da Marinha está preparado sem instanciar a espécie. A [classificação universal](../../design/gdd/classificacao-universal-da-fauna.md) estabelece o contrato de identidade.

### Revisão e desempenho

Revisão estática direta dos arquivos alterados e dos pontos de integração, sem revisão independente. Permanecem os modelos de árvores, seis portes, onze silhuetas, transparência, Espadachim, rochas, mineração, mapa, laboratório, trilhas, regras de água e distribuição. A edição não toca o formato de gravação nem os geradores. O chão redesenhado usa as mesmas coordenadas em jornadas antigas. A equivalência funcional ainda depende do jogo.

Estimativas de ordem de grandeza, sem medições de FPS. Em 16 × 16 ladrilhos de 32 px, uma grade de 4 px gera até 16.384 amostras de base por bloco totalmente coberto. A água consulta até 80 posições candidatas por ladrilho antes dos descartes, além das leituras de oclusão, contra 24 na janela de dois ladrilhos. Usa o halo já disponível de quatro. Uma textura RGBA8 de 592 × 592 com a borda existente de 40 px equivale a 1,34 MiB brutos sem cópias nem mipmaps. Não há textura nova por planta. Cada espinha usa aproximadamente 2,15 KiB de dados temporários na pilha (81 vetores, 129 vetores e 129 floats). PixelPainter reutiliza listas que podem crescer no primeiro desenho. Medir tempo de preparo, picos de alocação, descarte ao sair de blocos, custo com vários répteis e memória após ida e volta.

Compilação única com `dotnet build --no-incremental` em 28,86 s, zero erros e dois avisos em arquivos não modificados, CS0108 em InventarioCheck.cs e CS0219 em TechCheck.cs. Nenhum teste, simulação de jogo, Godot, jogo ou Painel executado.

No Chrome em localhost observei os cinco panoramas, régua comum, divisão das fórmulas na margem, deslocamento com D, cachoeira, marcos conceituais e os quatro perfis comparados. Ajustei a onda, realces e enquadramento. O HTML transcreve os cálculos sobre um relevo de estudo. Sombras, umidade, ruído, contornos e perfis são aproximações, sem renderização do Godot. O divisor de cor não compara dois saves. A aba Percurso preserva o estudo anterior.

## Proposta hidrográfica · aguarda autorização

| Referência | Largura nominal | Em alturas de 48 px | Em blocos de 512 px | Característica no estudo |
|---|---:|---:|---:|---|
| Existentes | 320–576 px de base | 6,67–12 | 0,63–1,13 | Lagoas mantidas, antes da irregularidade |
| 1× | 750 px | 15,63 | 1,46 | Espelho com margem contínua |
| 2× | 1.500 px | 31,25 | 2,93 | Braço lateral, ilhas e canal |
| 4× | 3.000 px | 62,5 | 5,86 | Ilha central e arquipélago |
| 8× | 6.000 px | 125 | 11,72 | Queda ao norte, recortes rochosos e brejo |
| 10× | 7.500 px | 156,25 | 14,65 | Duas massas insulares, enseadas e grande profundidade |

O panorama reenquadra cada bacia individualmente. Use **Comparar larguras** para uma régua comum e **M** para escolher o ponto da margem. A aba Bacias abre em 8×. Ideias futuras exibe rótulos conceituais, sem edifícios ou criaturas ativos. As larguras são anteriores às deformações da costa.

### Geração proposta

PlainsGenerator.Lakes.cs calcula LakeCellTiles pelo produto de CellChunks e ChunkTiles. Em plains_worldgen.json há 6 chunks por lado, chance 0,85, afastamento inicial de 3 chunks e raios base de 5 a 9 ladrilhos. A célula atual mede 96 ladrilhos ou 3.072 px. Mesmo 4× quase ocupa a célula antes de contabilizar banco, enseadas e folga. Evitar aumentar essa constante para todos os lagos.

1. **Índices independentes.** Manter células locais de 6 blocos. Estudar regiões de 12 blocos para 1× e 2×, macrorregiões de 24 para 4× e bacias de 48 para 8× e 10×. São escalas de consulta, não texturas. Uma bacia pode atravessar fronteiras. Usar divisão pelo piso inclusive em coordenadas negativas.
2. **Candidatos sem ordem de visita.** Derivar centro, rotação, perfil, ilhas e prioridade de semente, versão, camada e coordenada do proprietário. Calcular caixa conservadora com raio deformado, enseadas, banco e afastamento. Consultar todas as células cujo alcance possa interceptar o bloco. Rejeitar o candidato de menor prioridade em conflito com outro elegível de prioridade maior, desempate pelo ID. Não depender da ordem de carregamento. Testar inicialmente separação de oito ladrilhos secos entre bancos e ampliar nos corredores. Não fixar taxas antes de medir área navegável.
3. **Território protegido.** Antes de aceitar água nova, reservar início, portão norte do Cais, riacho, vaus, trilha e ramais, acessos de maestria e entradas de cavernas com zona de aproximação. Validar caminhos terrestres por grafo de portais de região e refinar gargalos em ladrilhos. Rejeitar a bacia quando cortar o único acesso ou impor Ki a uma rota antes livre. Conservar saídas alternativas em ambas as margens. Evitar dependência circular entre escolha das estruturas e dos lagos com reservas anteriores à classificação final.
4. **Perfis distintos.** A bacia 8× recebe um afluente alto, leque de espuma, penínsulas de pedra e baixada pantanosa. A 10× abre estreitos entre ilhas e floresta ribeirinha a oeste. Variar bancos de juncos, vegetação flutuante, praias de seixos e fossas de acordo com declive e abrigo. Considerar vila de pescadores, santuário da queda, seita insular, ruínas submersas, caverna aquática e tartaruga ancestral. Imugi e feras gigantes continuam possibilidades mitológicas.
5. **Navegação e persistência.** Dar a cada bacia um ID estável e a cada setor pontos de entrada, pesca e repouso. Patos escolhem setores de água doce acessíveis por distância e capacidade, sem percorrer a costa toda ou duplicar bandos. O minimapa deve resumir apenas a topografia descoberta, com ilhas reais. Manter navegação aquática separada da conectividade terrestre. Fixar a versão original para toda jornada antiga, inclusive regiões ainda não visitadas. Preservar descobertas, escavações, cópia anterior e ID de lago. Nunca regenerar durante a leitura.
6. **Orçamento.** Cache limitado por bytes para descritores de bacias e blocos visíveis. Usar halo de borda para distância, chave de semente, versão e revisão local. Invalidar a vizinhança após mudança de terreno. Uma imagem RGBA8 hipotética de 7.500 × 3.750 consumiria cerca de 107 MiB antes das cópias. Evitar essa imagem. Fora da câmera manter apenas regiões compactas e portais. Fazer descarte incremental com prioridade de distância.
7. **Oceano independente.** Campo de distância à costa por região, setores de terra, transição ou alto-mar. Gerar só a faixa visível de praia seca, areia úmida, espuma e recifes. Variar água costeira, intermediária, profunda e abissal pela plataforma continental. Frente de onda segundo a normal local, corrente tangencial, rajadas e tempestades graduais. Tratar foz como transição de salinidade. Manter embarcações, pesca marítima, ilhas, criaturas espirituais e retorno à costa em planejamento. Nunca cadastrar todo o mar como destino de patos.

### Decisões numeradas

1. **Quando ativar?** A manter tudo em estudo, B habilitar geração versionada apenas em novas jornadas, C migrar setores antigos. Recomendo B após validação. C arrisca cortar rotas e fronteiras já conhecidas.
2. **Qual distribuição?** A mesma frequência por porte, B lagoas dominantes com 8× e 10× raros, C reservar colossais a regiões especiais. Recomendo B. A aumenta desvios e C reduz diversidade espontânea. Definir pesos após medir conectividade.
3. **Qual proteção?** A rejeitar bacias conflitantes, B deslocar marcos ou redesenhar a trilha. Recomendo A para proteger acessos e maestria, aceitando menor densidade.
4. **Qual ordem para o oceano?** A manter como referência, B prototipar litoral isolado antes de integrá-lo, C introduzir junto dos lagos. Recomendo B para separar custo, navegação e regras de pesca.

## Avaliação pelo criador

Compilado e revisado. Validação no jogo aguarda o criador (checklist abaixo).

- Compare o Vale e uma jornada antiga com a Planície a 1×. Volte pelo mesmo caminho e observe bordas, clareiras e iluminação do Cais.
- Percorra a margem até o vau, entre em água profunda, nade e use Ki. Confira se a cor antecipa as transições sem ocultar pedras.
- Na Inspeção e na Galeria observe os quatro modelos. Na campanha confira bote, linha de assistência, veneno, defesa frontal, abertura, erva, sombras e carcaças.
- Repare no tempo de entrada em blocos com lago e no FPS após retornar. [Lista de verificações](../tasks/testes-pendentes.md).
