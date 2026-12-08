# Cais da Lanterna — fidelidade à referência

**Alvo:** aproximar o Cais jogável da composição, dos volumes, do detalhamento material e da vida representados no PNG de 2688 × 1512 fornecido pelo criador. O jogo do [commit de referência](https://github.com/RaulDuque/SpiritOfMurin/commit/2ec25099553b0caeb8328c545edfc1e5ecc45e3e) é a base desta comparação.

- [Medição dos recortes e da composição](MEDICAO.md)
- [Pesquisa de ferramentas, imagem para assets, 3D e Godot/C#](FERRAMENTAS.md)
- [Relatório da entrega](../../user-docs/relatorios/2026-12-08-fidelidade-visual-cais.md)

## Como usar

Anexe a imagem inteira do criador, o recorte indicado e uma captura atual do mesmo elemento. Copie o `PROMPT.md` da área que vai produzir. A referência integral mostra a posição de cada coisa. O recorte mostra contorno, material e acabamento. Use coordenadas de tela como metas de composição, e pixels nativos do jogo para pivô, colisão e importação.

As fichas seguem a direção de [arte do projeto](../../design/art/art-bible.md), o [GDD do vilarejo](../../design/gdd/vilarejo.md), o [padrão dos elementos](../../docs/elementos/PADRAO.md) e o [registro de aparência aprovada](../../docs/elementos/APARENCIA-APROVADA.md). Regras de volume e leitura valem no panorama e à escala do personagem. Use a referência para a alternativa visual do Cais e guarde o visual aprovado como opção de comparação. Quando um prompt mexer em solo, água ou personagem, confira também o que aquela alteração afeta fora da vila.

## Prompts individuais

1. [Composição, proporção e câmera](01-composicao-camera/PROMPT.md)
2. [Portão e paliçadas](02-portao-palicadas/PROMPT.md)
3. [Casas e telhados](03-casas-telhados/PROMPT.md)
4. [Forja e oficina](04-forja-oficina/PROMPT.md)
5. [Casa de chá](05-casa-de-cha/PROMPT.md)
6. [Santuário e terraço](06-santuario-terraco/PROMPT.md)
7. [Poço e praça](07-poco-praca/PROMPT.md)
8. [Rio e margens](08-rio-margens/PROMPT.md)
9. [Píer, barco e armazém](09-pier-barco-armazem/PROMPT.md)
10. [Estradas e calçamento](10-estradas-calcamento/PROMPT.md)
11. [Vegetação e terreno](11-vegetacao-terreno/PROMPT.md)
12. [Horta](12-horta/PROMPT.md)
13. [Curral e fauna](13-curral-fauna/PROMPT.md)
14. [Barracas e mercado](14-barracas-mercado/PROMPT.md)
15. [Mobiliário e objetos](15-mobiliario-objetos/PROMPT.md)
16. [NPCs e rotinas](16-npcs-rotinas/PROMPT.md)
17. [Protagonista](17-protagonista/PROMPT.md)
18. [Luz, sombra e oclusão](18-luz-oclusao/PROMPT.md)
19. [Integração em Godot/C#](19-integracao-csharp/PROMPT.md)

## Ordem para chegar a uma cena comparável

1. **01** confirma as proporções, os marcos e a câmera. O zoom uniforme da câmera atual não altera a proporção aparente da cerca.
2. **19**, junto de **02**, **03** e **07**, faz o primeiro trecho jogável e compara 2D em camadas e render ortográfico antes de repetir o processo em toda a vila.
3. **04–06**, **08–15** preenchem as peças restantes da praça, margem, cultivo e residências. **16–18** fecham a leitura dos personagens, as atividades e a iluminação.
4. Compare dia, noite, vista geral e câmera do jogador. Use pixel e recorte para textura, escala e contorno. Use percurso e colisão no motor para os aspectos jogáveis. Registre as diferenças visuais que permanecem em cada grupo.

A [primeira prova jogável](PROVA-JOGAVEL.md) inclui casa, portão, poço, oficina, casa de chá e as duas bancas na prévia. As demais artes e a nova composição serão produzidas ao executar os prompts.
