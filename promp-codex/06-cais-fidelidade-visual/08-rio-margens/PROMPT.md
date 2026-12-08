# Prompt 08 — Rio, margens e barranco

Você trabalha no Spirit of Murin, RPG 2D em C# no Godot. Recrie a leitura visual do rio na referência fornecida para a Vila do Cais. A cena precisa parecer a mesma no panorama e manter a margem e a profundidade legíveis quando o personagem chega perto. Trabalhe com os dados de água já existentes e com a aparência aprovada como opção de retorno.

## Recortes e estrutura

Coordenadas `(x0,y0,x1,y1)` em pixels da referência de **2688 × 1512**. As caixas são estimativas visuais e contêm contexto. O extremo direito/inferior é exclusivo.

| Região | Caixa aproximada | O que reproduzir |
| --- | --- | --- |
| Entrada norte e curva superior | `(1045,0,2630,335)` | A faixa azul entra em diagonal e curva para a direita. Barras e brilhos seguem o escoamento. A areia tem recortes e línguas suaves. |
| Canal a leste | `(2250,205,2688,1040)` | Água mais escura no centro, água mais clara perto da areia, juncos enraizados, margem com pedras de várias alturas. |
| Barranco rochoso | `(2405,93,2648,383)` | Conjunto com faces de topo e laterais distintas. Pequenas superfícies submersas interrompem as linhas brancas. |
| Enseada próxima ao barco | `(2240,708,2688,1018)` | Areia mais úmida junto à água, borda aberta pelo casco e vegetação pontual. |

Amostras médias da imagem, obtidas sobre as caixas indicadas, dão uma âncora cromática. Azul-esverdeado `#4F8284` em `(2428,531,2450,551)`, água mais escura `#437784` em `(2591,834,2625,857)` e areia seca `#BA9760` em `(2357,799,2375,815)`. Elas já incluem iluminação e textura; use como alvo de leitura no quadro final.

## Execução

1. Capture o rio do jogo pela vista geral do Cais e pelo ponto de vista ao nível do personagem, com semente, hora e zoom anotados. Escolha marcadores de correspondência no píer, na curva e no extremo do barranco. Preserve a captura original.
2. Desenhe a seção transversal em camadas: canal profundo, transparência rasa, linha de espuma animada, areia molhada, faixa seca e transição gramada. Produza máscaras de referência nas bordas e compare a espessura aparente das zonas ao longo da curva. Faça bancos de areia crescer a partir de contornos já válidos.
3. Use faixas reutilizáveis e ornamentação local, com juncos agrupados em alturas diferentes, pedras musgosas de pé sobre solo sólido e pequenos reflexos em paleta fria. O brilho deve variar por direção e profundidade. Interrompa a faixa contínua de espuma nas pedras, nas raízes e no píer.
4. Integre a renderização em `src/Plains/ChunkGround.Riacho.cs`, `src/Plains/ChunkGround.Bordas.cs` ou `src/Plains/WaterFx.cs`. Consulte `CreekX` e `CreekReachAt` em `src/Plains/PlainsGenerator.cs` e `VillageCreekBend` em `src/Plains/PlainsGenerator.Village.cs`. Leia as classes atuais de terreno, água e colisão antes de ajustar a posição visual da margem. Mantenha o estado de nado, vau, profundidade e arrasto em `src/Plains/PlainsGame.Water.cs`. Respeite `docs/elementos/APARENCIA-APROVADA.md` e conserve as variantes atuais enquanto o acabamento local é comparado.
5. Entregue a prancha de camadas, as máscaras ou a lista de texturas, os caminhos de integração e duas capturas comparáveis. Se usar texturas, indique área de repetição, densidade e filtro. Se usar render 3D para rochas, exporte imagens transparentes em ortográfica e marque os pés e o nível da água.

## Aceitação

No F8, a curva superior, o barranco e a enseada devem ser reconhecíveis pela silhueta. Em câmera próxima, a linha raso/profundo precisa concordar com o comportamento do personagem, os juncos não podem flutuar e o píer não deve parecer desenhado sobre terra firme onde há água. Compare duas sementes e verifique as plantas antigas carregadas, com relatórios distintos para fidelidade e regressão.
