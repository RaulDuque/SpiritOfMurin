# Prompt 18 — Luz, sombras e oclusão

Reproduza o volume, a separação de planos e a leitura do dia e da noite da referência do Cais da Lanterna em Godot 4 com C#. A imagem é uma referência diurna e contém pontos localizados de luz quente. Use a luz-chave do alto à esquerda conforme `design/art/art-bible.md`. Preserve superfícies aprovadas documentadas em `docs/elementos/APARENCIA-APROVADA.md` e o ritmo do ciclo de dia e noite configurado no projeto.

| Recorte aproximado XYXY em 2688 × 1512 px | Referência para a iluminação |
| --- | --- |
| (667, 165, 964, 357) — portão e lanternas | Brilho contido no papel, madeira e pedra ainda com valores distintos, sombra sob o beiral |
| (276, 267, 563, 514) — telhado e fornalha | Três planos de telha, escuro sob o abrigo, arco de pedra no entorno do fogo e luz quente local |
| (1588, 186, 1885, 448) — casa e escada | Luz diferenciada por faces, sombra nítida sob o beiral, contato nos degraus |
| (1084, 687, 1573, 964) — bancos e poço | Sombras de contato que prendem os objetos ao chão e volumes livres para ordenar |
| (1920, 543, 2671, 743) — ponte e água | Pilares e sombra na água, reflexo fragmentado, diferença entre água e plano de madeira |

A amostra (368, 431) produz `#FBB724` na região da fornalha. A amostra (1880, 625) produz `#969384` na região de calçamento e (2559, 618) dá `#447989` junto à água. Use como pontos locais para comparar valor e temperatura.

**Início.** Na prévia, capture a mesma composição ao meio-dia, fim de tarde e noite. Separe sombra de contato, sombra projetada, cor difusa dos materiais, luz emissiva e ordenação espacial. Marque num overlay as posições dos pés, pilares, peitoris, altura de tetos e altura de bordas. Defina uma matriz de ordem de desenho para chão, marcas no chão, atores, fachadas, telhas e efeitos de água. Verifique cheias, pontes e relógio antes de trocar arte.

**Meio.** Deixe a cor e volume desenhados na textura. Use máscaras ou camadas separadas para sombra de contato sob barcos, pés, rodas, telhados, móveis e degraus. Use uma direção dominante consistente no exterior e intensidades locais para lanternas, janelas e fornalha. Faça o reflexo do píer separado do tablado e limitado à água. Mantenha a leitura das sombras mais frias e evite clarear a vila toda com luzes locais. Se experimentar textura normal, use uma amostra com e sem `CanvasTexture` no mesmo enquadramento antes de incluir dependência nova. Para sprites com mais de um plano, separe base, fachada e oclusão superior com ativos e pivôs identificáveis. A oclusão pode usar ordenação por Y dos pontos de contato para objetos de tamanho moderado, com intervenção discreta apenas em corredores de passagem onde a fachada cobre o jogador.

Integre `DayNight` e `SoftLight` em `src/Plains/Ambient.cs`, e consulte `SceneLight.cs` e `assets/data/plains/plains_ambient.json`. Fontes locais são montadas em `PlainsGame.Village.Layout.cs` e acionadas por `UpdateVillageLook` em `PlainsGame.Village.Routine.cs`, com números em `assets/data/plains/plains_vilarejo.json`. A água dinâmica usa `src/Plains/WaterFx.cs`. O nó agrupador de peças já usa Y-sort em `PlainsGame.Village.Layout.cs`. Preserve as colisões e horários. Garanta que a entrada em casa faça a troca correta de câmera e que piso, ruas e cercas da vila fiquem ocultos no interior, com restauração ao sair. Esse fluxo é separado em `PlainsGame.VillageMap.cs` e `HideSurface` em `PlainsGame.Cave.cs`.

**Fim.** Entregue prancha antes e depois em tamanho de jogo, acompanhada de recortes com sombras desligadas, luz local e máscara de ordenação. Demonstre o jogador atrás e à frente de três tipos de objeto, ao atravessar o píer e nas transições por porta com a câmera comum e o panorama F8. Registre estado de luz, dia, zoom, sementes, pontos de contato, arquivos alterados e impacto de desempenho observado. Confirme que luzes e sombras não alteram interações, navegação ou legibilidade dos elementos aprovados.
