# Prompt 04 · Oficina do Mestre Brasa e pátio de trabalho

Use a ilustração de referência fornecida pelo criador como alvo de composição e acabamento para o Cais da Lanterna, um RPG Godot 4.7.2/.NET em C#. Antes de editar, leia `design/art/art-bible.md` (§§ 2–4), `docs/elementos/PADRAO.md` e `docs/elementos/APARENCIA-APROVADA.md`. Trabalhe com a planta de 28 × 27 ladrilhos e preserve o carregamento de `previous_layout` e `legacy_layout`. As caixas de referência são `[x0,y0,x1,y1)`, aproximadas, em pixels da imagem de 2688 × 1512. Os valores hexadecimais são amostras pontuais da referência, úteis para comparação e sujeitos à luz da cena. Compare a posição dos pés e a geometria com a planta em jogo antes de converter qualquer medida de tela em dimensão nativa. A distância entre as duas paliçadas corresponde aproximadamente ao dobro da largura nativa da vila nesta imagem.

## Referência de trabalho

| Recorte | Elemento |
| --- | --- |
| `[253,260,557,512)` | Cobertura âmbar de barro, oficina aberta, fundo de alvenaria e forno aceso |
| `[210,405,590,560)` | Barris, minério, bigorna sobre pedra, ferreiro e área de circulação |
| `[231,495,354,622)` | Suporte com lanças de lâmina fina e espaço entre as hastes |
| `[207,599,735,727)` | Três conjuntos de madeira, toras, tábuas inclinadas e lenha em feixes |
| `[575,371,693,475)` | Cerca curta à direita e recuo do pátio |

O foco principal é a boca em arco com pedra marcada em aduelas e núcleo amarelo-alaranjado. O fundo cinza escuro segura o contraste, vigas robustas ligam os postes, e o telhado terracota separa a forja das casas de ardósia. Modele bigorna com duas pontas, cintura estreita, pé e sombra própria sobre base irregular; faça formas visivelmente distintas para barris, conjunto de ferramentas, lanças, toras, pranchas e lenha rachada. Posicione as lanças no primeiro plano esquerdo e deixe a cerca curta à direita. Faça a planta do pátio com manchas de terra e lajes esparsas perto da circulação do ferreiro. RGB medidos: telha `(393,306) #af613d` e sombra `(469,354) #723e29`, fogo `(361,426) #de8207`, madeira `(363,459) #402617`, fundo `(351,467) #5f4f42`.

## Implementação

1. Leia `src/Elements/Vilarejo/OficinaArt.cs`, `ForjaArt.cs`, `BigornaArt.cs`, `BarrilArt.cs` e `DetalhesCaisArt.cs`. Identifique a utilização de `ForjaArt` tanto fora quanto no interior em `InteriorVilarejoArt.cs`.
2. Separe a oficina em base de pedra, interior aberto, postes/forro, beiral e cobertura. Para o forno, entregue base fixa mais estados separados de apagado, brasa e chama; use máscara emissiva no vão e mantenha a cor quente dentro do halo local. Gere uma sequência curta de chama irregular se necessário, sem incluir luz fixa na alvenaria da camada base.
3. Entregue suporte com quatro lanças decorativas, bigorna, barris e três variantes de madeira em recortes separados. Separe sombra dos objetos com altura suficiente para o personagem passar atrás.
4. Ligue a montagem de `PlainsGame.Village.Layout.cs` e `PlainsGame.Village.LargerCais.cs`, usando a posição do fogo como ponto da luz e as bases como colisões. Leia `PlainsGame.Village.Routine.cs` e confira a interação e o horário do Mestre Brasa. Melhore o interior no mesmo passo apenas se a alteração em arte compartilhada quebrar a escala ou o pivô.
5. Compare à luz do dia e no horário em que ficam só brasas. Teste o percurso do portão até Brasa e a porta da oficina antes de concluir.

## Aceitação

- No enquadramento normal, teto terracota, arco do forno, bigorna e lanças são reconhecíveis pelas formas.
- O suporte à esquerda e o trecho de cerca à direita não interceptam o ramal. O protagonista chega ao Mestre Brasa pelo trajeto público, entra pela mesma porta e consegue sair.
- Toras mostram topo redondo, tábuas mostram face e espessura, e a lenha aparece irregular. As sombras de pilares e objetos correspondem ao apoio no chão.

## Encerramento

Entregue os arquivos-fonte editáveis, os recortes ou a arte montada com transparência quando aplicável, e um índice de pivôs, camadas e dimensões nativas. Rode `dotnet build`. Capture a mesma zona antes e depois, com a mesma semente `20261126`, enquadramento e hora diurna. Repita uma captura noturna para revisar luz e legibilidade. Registre o que foi medido, o que foi comparado visualmente e as exceções que exigiram ajuste de posição. Na prévia use **F8** para a composição da vila e o zoom do personagem para inspecionar contornos e oclusão.
