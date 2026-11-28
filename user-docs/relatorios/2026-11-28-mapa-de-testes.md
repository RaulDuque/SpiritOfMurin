# Mapa de testes com tudo lado a lado e as árvores do pacote Arvores-Murim — 2026-11-28

*Pedido: [prompts/17-mapa-de-testes-arvores.md](prompts/17-mapa-de-testes-arvores.md). Vem logo depois da [T18](2026-11-28-t18-equipamento.md).*

## O que você consegue fazer agora

- **Na tela inicial do jogo** (Painel → Jogar), escolha **"Mapa de testes (tudo lado a lado)"**. Também abre pelo
  Painel → "Mapa de testes".
- O mapa recomeça do zero a cada vez e usa um arquivo próprio (`user://teste_mapa.json`). A sua jornada não muda.
- Você começa numa **área de capim limpo a oeste da clareira**, com tudo em seções e o nome embaixo de cada coisa:
  1. **Itens:** todos, no chão, em fileiras por aba da bolsa (E pega). Também estão todos na bolsa.
  2. **Elementos:** todos os arquivos de `assets/data/elements/`, cada um **inteiro, meio trabalhado e esgotado**. Isso
     inclui as suas **10 árvores novas** (5 salgueiros e 5 pinheiros do pacote), com o nome em amarelo e "só teste".
  3. **Artes sem dados:** todo desenho `<Nome>Art` que ainda não tem JSON aparece aqui, sem números (hoje não há nenhum).
  4. **Animais:** o coelho e o javali, parados.
  5. **Personagem:** o padrão e o conjunto da T18, de frente, costas e perfil.

## As árvores do pacote (sem mexer nas atuais)

O salgueiro e o pinheiro de hoje **não mudaram**, nem no Vale nem nas sementes antigas. As 10 árvores entraram como
variantes novas:

| Arquivo | O que é |
|---|---|
| `src/Elements/Flora/ArvoreDoBosqueArt.cs`, `BosqueModelos.cs` | os do seu pacote, copiados como estavam (desenhos, paletas, raios, alturas) |
| `src/Elements/Flora/SalgueiroBosqueArt.cs`, `PinheiroBosqueArt.cs` | duas classes curtas, no lugar do `SalgueiroArt`/`PinheiroArt` do pacote, para não substituir os atuais |
| `assets/data/elements/arvores/salgueiro_nascente.json` … `pinheiro_dois_cumes.json` | um por modelo, com `"so_teste": true` e `look.variante` de 1 a 5 |

**Para editar à mão:** mexa em `BosqueModelos.cs` ou em `ArvoreDoBosqueArt.cs` e abra o mapa de testes de novo (pelo
Painel, que recompila). A cópia que ficou no pacote, em `user-docs/...`, não é a usada pelo jogo.

**Quando quiser pôr uma árvore no mundo de verdade:** no JSON dela, apague `"so_teste": true` e preencha `habitats`
(copie do `salgueiro.json`, por exemplo `{ "bank": 1.5 }`).

## Regras novas para criar elementos

- **Registro automático:** toda classe `<Nome>Art` nova em `src/Elements/` entra sozinha. O id é o nome em snake_case:
  `SalgueiroBosqueArt` → `salgueiro_bosque`. Não precisa mais editar o `ElementArt.cs`.
- **`"so_teste": true`:** o elemento aparece no mapa de testes e na Inspeção, mas o mundo nunca o gera. O teste de
  elementos aceita esse caso sem `habitats`.
- O `/create`, o `PADRAO.md`, o `INDICE.md` e o `LEIA-ME.md` dos elementos foram atualizados com isso.

## Testes

Rodei só o que essa mudança toca, porque ela mexe na tela inicial, no catálogo que o gerador do mundo lê e no registro dos
desenhos. A bateria completa **não** rodou desta vez.

| Teste | Resultado |
|---|---|
| Unidade | 64/64 |
| `ElementosCheck catalogo` (agora com as 10 árvores) | 99/99 |
| `ElementosCheck mundo`, sementes 20261126 e 777 (as árvores novas não aparecem no mundo) | 14/14 e 14/14 |
| `ValeCheck prologue` (a tela inicial com a opção nova) | 32/32 |
| `EquipCheck retrato` (o protagonista padrão continua idêntico) | 17/17 |
| `EquipCheck mapa` (tudo no chão, os elementos em 3 estados, as árvores novas, animais, personagem) | 11/11 |
| `EquipCheck titulo` (a tela inicial abre o mapa pelo teclado) | 2/2 |

## Evidências

Em `production/qa/evidence/2026-11-28_mapa-de-testes/`:
- `08-mapa-itens.png`: os itens;
- `09-mapa-salgueiros-novos.png` e `10-mapa-pinheiros-novos.png`: as árvores do pacote;
- `11-mapa-elementos-do-jogo.png`: os elementos do jogo;
- `12-mapa-animais-e-personagem.png`: os animais e o personagem;
- `13-titulo-mapa-de-testes.png`: o mapa aberto pela tela inicial.

## Fora do commit

As suas mudanças locais em `user-docs/assets/protagonista/player/gpt/` ficaram de fora do commit e continuam na sua máquina
como estavam: arquivos apagados em `v1`–`v3` e as pastas novas `flora/` e `personagembase/`.
