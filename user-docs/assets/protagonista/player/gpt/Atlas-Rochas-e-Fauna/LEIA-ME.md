# Rochas e fauna de Spirit of Murin

Copie src, assets e scenes para a raiz do projeto Godot C#. Recompile. Os únicos arquivos já existentes que recebem alterações são src/Elements/Fauna/JavaliArt.cs e CoelhoArt.cs. Se tiver mudanças locais neles, use os trechos de integracao-fauna.patch para mesclar. O restante é aditivo.

## Rochas

O catálogo do projeto lê os JSONs em assets/data/elements/rochas. ElementArts.Discover encontra a arte pelo nome da classe. Cada id do catálogo escolhe uma pedra específica. Mantive as regras e os materiais das definições pedra, rocha_ferro e rocha_quartzo. As pedras decorativas têm dureza zero. As mineráveis usam picareta, veios, rachaduras, quebra e cascalho.

- Seixos do Remanso — rocha_seixos_do_remanso — decorativa
- Dente da Serra — rocha_dente_da_serra — quartzo
- Geodo da Lua — rocha_geodo_da_lua — quartzo
- Porta do Vento — rocha_porta_do_vento — decorativa
- Colmeia de Basalto — rocha_colmeia_de_basalto — ferro
- Laje das Marés — rocha_laje_das_mares — decorativa
- Coração de Ferrugem — rocha_coracao_de_ferrugem — ferro
- Altar de Musgo — rocha_altar_de_musgo — decorativa
- Espiral do Tempo — rocha_espiral_do_tempo — decorativa
- Gêmeas do Trovão — rocha_gemeas_do_trovao — quartzo

## Animais

Abra scenes/atlas/Amostras.tscn e pressione F6 para comparar os modelos. Para ver a arte em uma cena com câmera, arraste a cena desejada para o mapa de testes. Os novos javalis e coelhos herdam Boar e Rabbit. Ao criá-los por código no gerador, substitua o tipo concreto do construtor pelo tipo desejado, mantendo o inicializador existente com Target, Tuning, posição e HomeAt ou BurrowAt. O pacote não troca automaticamente as criaturas da campanha. Dentro da fase dos coelhos, o agachamento e a corrida alteram as proporções do corpo e das orelhas juntas.

Os lobos são nós visuais Node2D, com script próprio para cada modelo. Na cena que usa o lobo, defina Pose no Inspetor ou por código (Repouso, Andando, Correndo, Alerta, Uivando) e OlhaParaEsquerda para o sentido. O movimento no mundo, a IA, a colisão e o combate de lobo ficam com o controlador da sua fase. A cena de amostras demonstra os 22 desenhos na escala nativa, com dois grupos de rochas e uma linha por família de animais.
