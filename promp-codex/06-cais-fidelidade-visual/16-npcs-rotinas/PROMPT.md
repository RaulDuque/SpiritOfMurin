# Prompt 16 — NPCs, animações e rotinas

Produza uma rodada de arte e leitura de comportamento para os NPCs do Cais da Lanterna de Spirit of Murin. Analise a imagem fornecida, use o motor Godot em C# e consulte a bíblia de arte `design/art/art-bible.md`. Leia o fluxo atual e mantenha seu comportamento ao integrar. Recortes XYXY estimados na referência de 2688 × 1512 px, com origem no alto à esquerda. Os recortes de cena têm mobília para leitura de escala.

| Cena | Caixa XYXY aproximada | O que observar |
| --- | --- | --- |
| Ferreiro e ajudante | (426, 426, 523, 553) | Ferreiro de avental, apoio dos braços e ocupação do posto de trabalho |
| Casa de chá | (925, 440, 1287, 589) | Gente sentada em níveis diferentes, braços junto à mesa, roupas neutras e pausas |
| Moradores da praça | (1066, 685, 1553, 957) | Pessoa sentada, adultos conversando, alguém passando e criança na borda |
| Pedestres e comerciante | (1495, 503, 1579, 588) e (1784, 471, 1942, 898) | Alturas diferentes, penteados e profissão legível por postura e adereço |
| Pescador | (2558, 549, 2688, 683) | Aba de palha, braços inclinados, linha da vara saindo do píer na direção da água |

**Início.** Monte uma prancha com Brasa, Lumi, Mei e Tomé, mais arquétipos de pedestre, cliente, morador sentado e jovem em movimento. Diferencie profissões e idades por silhueta e postura. Faça a primeira passada em tons de cinza, depois aplique tecido, pele e adereços. Compare escala com o protagonista para manter pés na mesma linha de chão. A amostra em (1503, 754) dá `#415D72` na região do morador sentado da praça. (1470, 550) dá `#EFEACC` na túnica clara de outra figura da referência. Use os NPCs azuis, ameixa, terrosos e cobre com valores que mantenham o personagem jogável reconhecível.

**Meio.** Para pedestres, produza repouso e ciclo de caminhada nas direções usadas pelo motor, incluindo pernas que trocam o apoio, mangas com pequeno balanço e fases de pausa entre trechos. Submeta dois materiais de roupa e duas famílias de silhueta por profissão de fundo. Para os fixos, produza animações cíclicas curtas de atendimento, inspeção de mercadoria, trabalho leve perto da bigorna e repouso com vara, e poses alternativas sentadas ou esperando. Separe o adereço da mão quando precisar atravessar um tampo. Posicione o ponto de ancoragem no contato com o chão ou na posição de contato com o banco. O corpo pode passar por trás das bancas por ordenação e máscaras.

Use `src/Elements/Vilarejo/PedestreCaisArt.cs` para a arte de pedestres, `VilarejoPessoasArt.cs` e os arquivos `BrasaArt.cs`, `LumiArt.cs`, `MeiArt.cs` e `TomeArt.cs` para ofícios. As rotas e pausas ficam no `VillageWalker` de `src/Plains/VillagePublicProp.cs`, com posições da planta maior em `PlainsGame.Village.LargerCais.cs`. Horários e estados `Present` e `AtHome` usam `PlainsGame.Village.Routine.cs`, `Village.cs` e `PlainsGame.VillageMap.cs`. Teste a mesma pessoa em casa à noite, o comerciante fora do posto quando fechado e o pescador no píer. Preserve nomes e papéis, alcance de interação, diálogos, horários e acesso a lojas. Personagens de ambientação novos precisam de trajetos curtos sem bloquear acesso ou colidir com terreno, moradores e objetos.

**Fim.** Entregue folhas RGBA e uma amostra animada no enquadramento de jogo. Na praça, verifique que banco e balcão ocultam a parte correta do corpo e que os pés não deslizam. No píer, verifique o ponto da linha de pesca, tomando a água atual como limite. No mapa, caminhe pelos trajetos no turno diurno e confira a recolha à noite. Compare os quatro comerciantes com os NPCs de fundo para evitar repetição de roupa e altura. Registre estados, quadros, âncoras, máscaras, arquivos de integração e preservação de saves.
