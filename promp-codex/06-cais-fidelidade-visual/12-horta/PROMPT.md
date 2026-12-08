# Prompt 12 — Horta e canteiros

Você trabalha no Spirit of Murin, RPG 2D em C# no Godot. Recrie a pequena horta que aparece junto da peixaria na referência, com aspecto de terreno cultivado num pátio de terra, volumes diferenciados de planta e uma borda de grama legível.

## Recortes e leitura

Coordenadas `(x0,y0,x1,y1)` aproximadas do PNG **2688 × 1512**, com extremo direito/inferior exclusivo.

- Canteiro principal `(1998,883,2188,1033)`, com cerca de 180 px aparentes de largura conforme o recorte. Várias filas compactas, folhas baixas arredondadas, folhas altas afiadas, raízes visíveis e sulcos escuros. A terra é mais escura que o caminho de areia, e a grama entra nos cantos.
- Redes e margem ao redor `(1990,765,2325,1058)`. A rede e os postes fazem moldura sem tomar o canteiro. O espaço entre horta, clareira e caminho leste deixa a produção visível da rua.
- A cerca em `(1985,1035,2353,1078)` separa a horta da área dos porcos. Use essa divisão para alinhar solo e passagem antes de desenhar as plantas.

Amostras médias da referência `#4C5B2E` em `(2127,922,2147,940)` para folhagem e `#65452E` em `(2101,975,2119,996)` para uma região de solo e raiz. O verde deve ter contraste local suficiente para separar as folhas sem virar uma malha uniformemente brilhante.

## Execução

1. Capture o canteiro atual de perto e em F8. Compare seu perímetro do chão, altura das culturas e tamanho da passagem com a referência. Identifique colisões de canteiro, cerca, rede e acesso antes de redimensionar.
2. Monte a base com solo terroso, dois tons de umidade, sulcos, cantos arredondados e pequenas pedras. Posicione as plantas em quincôncio leve quando a leitura permitir. Prepare ao menos três silhuetas: roseta arredondada, folha alta e raiz exposta. Desenhe a linha do pé e uma sombra curta em cada planta. As marcas de irrigação devem ser discretas e legíveis ao se aproximar.
3. Se for produzir sprites, separe terra, culturas, irrigação e floreiras. Use atlas com quadros na escala dos outros props do Cais, transparência e pontos de apoio documentados. As variantes de cultura devem caber no mesmo ponto de colocação.
4. Integre a horta em `src/Elements/Vilarejo/DetalhesCaisArt.cs` (`HerbBeds`, `DetalheCais.Horta`) e confira localização e caixas de colisão em `src/Plains/PlainsGame.Village.LargerCais.cs`. A colocação da planta anterior fica em `src/Plains/PlainsGame.Village.PublicSpace.cs`. Se precisar ajustar o caminho de acesso, use `src/Plains/PlainsGame.Village.SquarePaths.cs`. Conserve as passagens medidas no projeto e as duas plantas antigas dos saves.
5. Entregue as três culturas, o kit de chão, uma folha de colisões e duas capturas com a mesma escala da linha de comparação. Descreva o estado atual como horta de cenário, a menos que exista mecânica de cultivo já autorizada e presente no código.

## Aceitação

Em F8, a horta precisa ler como um lote cultivado compacto e distinto da margem. Em câmera próxima, folhas, raízes, terra e água se distinguem. O personagem chega ao lote pelo caminho e atravessa as passagens previstas entre os canteiros, sem que os postes ou plantas escondam o vão da cerca.
