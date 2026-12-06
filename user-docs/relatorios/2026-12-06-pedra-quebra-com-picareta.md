# Pedra comum quebra com a picareta e dá sílex (2026-12-06)

Retorno do criador: "tentei usar picareta na pedra grande comum e não consegui quebrar ela; ela deveria dropar sílex também".

## Causa

A pedra que o mundo da Planície gera (`assets/data/elements/rochas/pedra.json`) era só decoração: `toughness: 0`, sem ferramenta.
As rochas com veio, que a picareta quebrava, estão marcadas `so_teste` e por isso só aparecem na Galeria. No mundo
de verdade, nenhuma rocha quebrava. A picareta só respondia "Esta pedra não tem veio".

## O que mudou

- `pedra.json`: quebra com a **picareta em 5 golpes**, o mesmo número das rochas com veio. Ela racha a cada golpe, vira
  cascalho que não bloqueia e dá **2–3 Pedras Brutas e 1–2 Sílex**, mais 3 de XP. Faca, machado e pá recusam com uma frase.
  A pedra continua sem veio desenhado.
- `plains_items.json`: a descrição da Picareta de Pedra agora diz que ela quebra pedras comuns e dá sílex.
- `docs/elementos/INDICE.md`: a linha da pedra deixou de dizer "decorativa".

Para mudar os números, edite `pedra.json`: `toughness` (golpes), `drops` (quantidades) e `xp`.

## Ficou como estava

- As pedras **fixas da clareira onde você acorda** continuam inquebráveis, como cenário. A regra de 2026-11 mantém
  esse lugar sempre igual. Se você quiser que elas também quebrem, é só dizer.
- Uma pedra que você já golpeou numa jornada antiga começa do zero. Antes ela não guardava nenhum trabalho.

## Situação

Compilação: `dotnet build` com 0 erros.

Implementado. Testes aguardam solicitação do criador.

Aviso para quando você pedir testes: a verificação "a rock without vein: the pickaxe tells it has none" da
`RecursosCheck` (grupo "Recursos (Entrega 5)") esperava uma pedra inquebrável no mundo e precisa ser atualizada.
