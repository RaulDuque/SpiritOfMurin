# Elementos do mundo — um arquivo por elemento

Cada `.json` desta pasta (e das subpastas) é um elemento: uma árvore, uma rocha, um bambu ou um arbusto. O jogo lê todos ao começar a jornada (`src/Elements/ElementDef.cs`, `ElementCatalog.Load`). O padrão completo está em `docs/elementos/PADRAO.md`.

| Chave | O que é |
|---|---|
| `id` | nome estável (igual ao nome do arquivo). Nunca renomeie um id já publicado |
| `name` | nome mostrado ao jogador |
| `so_teste` | `true` = só no **mapa de testes** (e na Inspeção): o gerador do mundo nunca o põe. Bom para experimentar um desenho novo antes de liberá-lo; para liberar, apague a chave e dê `habitats` |
| `family` | `arvore`, `rocha`, `bambu` ou `arbusto` (decide o comportamento compartilhado) |
| `art` | qual desenho usar (`pinheiro`, `rocha`, `bambu`, `arbusto`…: classe `<Nome>Art` em `src/Elements/`) |
| `habitats` | onde o gerador põe este elemento e com que peso dentro da família: `grass` (relva), `bank` (margem), `bushes` (arbustos), `mud` (lamaçal), `orvalho` (as árvores e arbustos do Bosque do Orvalho, T08e), `encosta` (os pinheiros e as pedras da Encosta Cinzenta, T08f); **reservados para mais adiante:** `caverna`, `dungeon`, `tumulo` (túmulos de cultivadores, T10–T12): nenhum lugar do mundo usa ainda, então um elemento só com eles não aparece na Planície (as jazidas grandes) |
| `base_half_width`, `base_height` | a base que colide enquanto está em pé (px); 0 = não colide |
| `depleted_half_width`, `depleted_height` | a base depois de esgotado (toco); 0 = não colide |
| `toughness` | quantos golpes de força 1 ele aguenta; 0 = decorativo |
| `tools` | ferramentas que trabalham nele: `machado`, `picareta`, `faca` |
| `refusal` | o que o jogo diz quando a ferramenta na mão não serve |
| `leaves` | o que fica: `toco`, `cascalho`, `talos`, `nada` |
| `drops` | materiais ao esgotar: `item`, `min`, `max` (sorteio fixo pela semente e pelo lugar) |
| `bonus` | material bônus: `item`, `chance`, `per_sor` (soma por ponto de SOR), `cap` (teto), `count` |
| `xp` | XP ao esgotar |
| `contact_radius` | arbustos: distância (px) em que um corpo passando dobra as folhas |
| `veined` | rochas: `true` mostra o veio e pode ser minerada |
| `look` | números e cores livres que a arte lê (cada arte documenta os seus) |

## Minérios (jazidas em 3 tamanhos, 2026-11-30)

A pasta `minerios/` traz o pacote "Minerais de Cultivo" do criador: 12 materiais (ferro, quartzo, cobre, estanho, carvão,
prata, ouro, jade, obsidiana, mithril, carmesim, pedra espiritual), cada um em **pequena** (`_pequena`), **média** (o
ferro e o quartzo mantêm os ids antigos `rocha_ferro` e `rocha_quartzo`) e **grande** (`_grande`).
- **Na Planície:** pequenas (mais comuns) e médias. A raridade é o peso em `habitats`: os raros (mithril, carmesim, pedra
  espiritual) têm pesos baixos e ficam na encosta ou no bosque.
- **As grandes:** só em `caverna`, `dungeon` e `tumulo`, que ainda não existem. Por isso hoje elas só aparecem no Mapa de
  testes e na Inspeção.
- **Desenho:** `src/Elements/Minerios/<material>/Veio<Material><Tamanho>Art.cs`, cada um com a malha de pixels e a paleta.
  O desenho comum (linhas, brilho, rachaduras, impacto e desmoronamento) fica em `src/Elements/Minerios/JazidaArt.cs`.
- **Materiais no inventário:** `assets/data/plains/plains_items.json` (`minerio_*`, `carvao`, `jade_bruta`, `obsidiana`,
  `pedra_espiritual`, `fragmento_espiritual`).
