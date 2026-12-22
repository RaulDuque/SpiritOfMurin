# 08R · Harmonização ambiental proposta

**F, Vale do Riacho**, com Natureza Viva C na estrutura. Um caminho iluminado entre massas de copa fria, pedra com musgo na face úmida e água azul que ecoa as sombras. Cores específicas por material, sem filtro de tela. Os controles da prancha são estudos de intensidade. A composição não reproduz a semente nem os shaders da sessão.

## Do habitat ao detalhe

1. Usar a semente do mundo e coordenadas globais com canal visual independente. Ler tipo de solo, distância à água, cobertura de copa e rocha, luz e gradiente de margem. Sem relevo confiável, não inventar declives navegáveis.
2. Em manchas de 6–15 ladrilhos escolher famílias de plantas, em grupos de 1–3 distribuir alturas e no detalhe quebrar contornos. Misturar umidade e sombra por faixas. Candidatos esparsos com distância mínima tipo Poisson, prioridade estável por hash e comparação com vizinhos no halo do bloco. Empates por coordenada. Um dono por ponto. Evitar competição com coleta, combate, construções, saídas e circulação antes de emitir o desenho.
3. Primeiro chão e desgaste, depois raízes e folhas, touceiras, arbustos e troncos, por fim copa e acentos. Reservar manchas silenciosas. Em vez de aumentar tudo, reforçar uma margem e abrir a outra. A densidade visual não deve gerar novos objetos físicos.

|Cena|Composição e leitura|
|---|---|
|01, 17 · Campo e início|Capim baixo, seco ou tombado no eixo, trevo e brotos em pequenos grupos, flor branca ou amarela na borda. Um pinheiro jovem inclinado como marco. Deixar o espaço de despertar livre.|
|02 · Lama|Terra compactada → terra úmida → lama escura, poças rasas de reflexo quebrado, pegadas, seixos, folhas enterradas e raiz exposta. Manter passagem e sinais de recursos.|
|03, 16 · Bosques|Manchas de samambaia, folha larga, líquen e cogumelo na face fria. Alternar jovem estreito, adulto assimétrico e antigo bifurcado com casca gasta. Quebra de galho e secura parcial na encosta. Luz entre camadas de agulhas, massa escura atrás e vazios perto do jogador. Bordo ou ginkgo isolado. Árvore espiritual ancestral apenas como estudo sem recompensa implícita.|
|04–06 · Rio, vau e lago|Salgueiros com raiz aparente, ramos inclinados, areia escurecida, seixos em grupos e pedra submersa. Juncos e caniços alternados, lírios e lótus na água calma, espuma curta só a jusante de obstáculos. Preservar leitura do vau e esteiras de patos.|
|07 · Trilha|Preservar larguras e desgaste do 10. Folhas e gravetos parcialmente enterrados fora do centro, marcas de sandália e toras legíveis. Nenhum marco luminoso antes do portão.|
|08–15 · Cais|Ver [paisagismo](2026-12-19-atelier08r-cais.md). Reservar flores vermelhas para jardins contidos, violetas e azuis longe de indicadores espirituais.|
|18 · Vale|Bambus em famílias espaçadas, hastes dianteiras de espessura variável e folhas no lado de maior luz. Cipreste e pinheiro montanhoso como estudos de encosta.|

## Faixas na água e solo duro

ChunkGround.Relva.DrawGrassTile usa amostras de 4 px e ruído em oitavas. Em DrawTile a lama usa ruído 36/940 e retorna cedo. Em Ambient.cs perto de 225–230 a vegetação baixa fica em 3 px na trilha e vila. Isso explica a diferença de cobertura. Recuperar variação por micro-habitat em vez de espalhar capim de campo na lama.

Em ChunkGround.Riacho.DrawWaterTile, wx e wy são mundiais. Há distância de margem, oscilação e tratamento de poça, mas Ford classifica o ladrilho e fordBlend consulta vizinhos a um e dois passos no eixo vertical. A máscara pode deixar bordas laterais retas. A quantização em 4 px pode reforçar bandas. Não encontrei prova de textura repetida ou de reinício de ruído local. Luz baixa pode tornar o degrau mais visível. A coincidência com fronteiras de 512 px não foi confirmada.

Comparar na prancha grade de 32 px e blocos de 16 ladrilhos. Para futura correção, calcular distância bidimensional à borda do vau e à margem com halo de dois ladrilhos, interpolar amostras compartilhadas e perturbar apenas a largura da transição. Separar profundidade visual da lógica. Alternativa barata de misturar só leste e oeste ainda deixa quinas. Preservar exigências de maestria, água profunda e obstáculos.

## Luz e movimento

Manter um único contato junto à raiz e uma única projeção solar. Em NaturezaViva.Desenhar já há contato duplo curto compondo a base. Não somar uma terceira mancha. Na projeção usar tronco estreito e copa vazada, penumbra de pixels agrupados, comprimento maior em luz rasante. Oclusão estática moderada sob folhagem e pedras, recorte frio junto à água e luz indireta quente sobre casca. Chuva reduz contraste distante e reflexos especulares, sem apagar interação. À noite conservar chão legível sem iluminar o bosque como o Cais.

Partir de Ambient.GrassSway e camadas de BosqueDesenho. Uma frente de rajada em coordenadas mundiais, atraso por posição e rigidez por haste. Tronco fixo, galho lento, extremidade atrasada, bambu flexível no topo, capim em ondas curtas e flores menores. Pausas longas, queda rara de folhas com limite local. Chuva inclina as pontas e desenha arcos de água apenas onde visíveis. Superfície com fase própria. Evitar oscilação simultânea e conservar fase ao recarregar blocos.

[Prancha](2026-12-19-atelier08r.html) · [Auditoria](2026-12-19-atelier08r-flora.md) · [Decisões](2026-12-19-atelier08r-decisoes.md)
