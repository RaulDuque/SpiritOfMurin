# T18c — Materiais raros com propriedades

**Estado:** feita em 2026-12-05 ([relatório](../relatorios/2026-12-05-t18c-materiais-raros.md), [prancha](../relatorios/2026-12-04-t18c-prancha-materiais-raros.html), [GDD](../../design/gdd/materiais-raros.md)); implementada e compilada, testes aguardam o criador · **Frente:** personagem · **Continua:** [T18](T18-equipamento-visual.md) e [T18b](T18b-armas-durabilidade-reparo.md) · **Depende de:** T18 (equipar e camadas), T18b (unidades e desgaste) · **Combina com:** T05b (o jade conduz o Ki nas ferramentas), T15 (ferreiro) · **Origem:** pedido do criador de 2026-12-02 ("materiais raros com propriedades") · **Tamanho estimado:** 3 sessões (regra dos bônus; primeiras peças; bolsa e ficha)

## Objetivo do jogador

Olhar um minério ou um couro raro e saber o que ele vira: "jade conduz o Ki", "ferro resiste". Fazer uma ferramenta,
arma ou roupa com ele, ver na bolsa a diferença para o que está usando e sentir o bônus enquanto a peça está equipada.
Trocar de peça tira o bônus na hora, e continuar a jornada depois de meditar devolve exatamente o que estava vestido.

## O que o jogo já faz (conferido no código em 2026-12-02)

- **Materiais raros já existem, mas só como "mais adiante":** em `assets/data/plains/plains_items.json` há `jade_bruta`,
  `minerio_ferro`, `minerio_cobre`, `minerio_estanho`, `minerio_prata`, `minerio_ouro`, `obsidiana`, `minerio_mithril`,
  `minerio_carmesim`, `quartzo`, `cristal_opaco`, `couro_runico`, `couro_casca_ferro`, `presa_pesada`, `presa_espiritual`,
  `chifre_cristal`, `pelo_lunar`, `pluma_leve`, `quitina_jade`, `lamina_jade`, `penas_jade`. Vários minérios têm só a
  frase genérica "Material de cultivo extraído de …" e **nenhum ícone próprio** (caem no `default` de
  `src/Game/ItemIcons.cs`).
- **Onde nascem:** veios em `assets/data/elements/minerios/<família>/` (jade pequeno/médio/grande, ferro, cobre, estanho,
  carvão, carmesim, mithril…), com `habitats` de caverna, masmorra e bosque.
- **Atributos:** FOR, VIT, INT, CON, AGI, SOR, KI em `src/Progression/PlayerStats.cs` (`AttributeIds`). Os valores
  derivados (Vida máxima, Ki máximo, dano, defesa, crítico) são calculados de `Get(attr)` a cada leitura.
- **Equipamento já soma números:** defesa e peso das roupas (`EquipRules.Defense`, `EquipRules.Weight`), alcance e dano
  das armas (`EquipRules.Blade`). Não há bônus de atributo vindo de peça.
- **Ficha com prévia:** `src/Game/SheetPanel.cs`, `PlayerStats.Preview` e `PlainsGame.SheetExtras`.
- **Comparação na bolsa:** `EquipRules.CompareWeapons`, `BagRules.CompareTools`, `PlainsGame.EquipCompareLines`.

## O que falta

1. **Identidade de cada material:** uma tabela de propriedades em dados (o que cada material dá quando entra numa peça).
2. **Bônus de peça:** campo `bonus` em ferramentas, armas, roupas e capacetes: atributos (FOR, VIT, INT, CON, AGI, SOR,
   KI), Vida máxima, defesa e "condução de Ki" (gasta menos Ki nas técnicas e no reforço).
3. **Bônus calculado, nunca gravado:** o jogo soma os bônus do que está equipado sempre que lê um atributo. O save guarda
   só o que está equipado, então trocar, desmaiar e continuar nunca deixam um bônus "preso" nem duplicado.
4. **Ficha:** "FOR 3 (+1)" com a origem ao passar o mouse ("+1 do Machado de Ferro"); Vida e Ki máximos já com o bônus.
5. **Bolsa:** comparação com o equipado incluindo os bônus ("KI +0 → +1 · Condução 0% → 15%") e o material de origem.
6. **Primeiras peças** (proposta, a decidir): uma ferramenta, uma arma e uma roupa de materiais diferentes, com arte
   própria e prancha antes do código.
7. **Ícones próprios** para os minérios que entram nas receitas (junto com a T06b, se ela vier antes).
8. **Limites:** um teto de bônus por atributo vindo de peças, em dados, para o equipamento não substituir o nível.

### Proposta de identidade (exemplo para discutir)

| Material | Propriedade | Em ferramenta | Em arma | Em roupa |
|---|---|---|---|---|
| Jade (`jade_bruta`) | conduz o Ki | reforço mais barato (−Ki por golpe) | Disparo e Reforço custam menos | +KI |
| Ferro (`minerio_ferro`) | resiste | durabilidade maior | durabilidade maior, dano +1 | defesa maior, mais peso |
| Cobre (`minerio_cobre`) | conduz um pouco, gasta rápido | condução menor que o jade | idem | — |
| Obsidiana (`obsidiana`) | corta fundo, quebra fácil | — | dano alto, durabilidade baixa | — |
| Couro Casca-de-Ferro | couraça | — | — | defesa alta, +CON |
| Couro Rúnico | guarda Ki | — | — | +KI e Ki máximo |
| Pelo Lunar | sorte da lua | — | — | +SOR |
| Pluma Leve | o ar segue | — | — | +AGI, peso negativo |
| Presa Pesada | força bruta | — | +FOR, mais lenta | — |

## Dependências

- **T18:** equipar, camadas, comparação.
- **T18b:** unidades e desgaste (a resistência do ferro mexe na durabilidade).
- **T05b:** a condução do jade baixa o Ki por golpe reforçado.
- **T13:** os reinos não mexem nos bônus, salvo decisão do criador. A trava do nível 10 continua valendo: o bônus de peça
  não é nível.
- **T15 (depois):** o ferreiro pode fundir ferro e montar peças melhores; esta tarefa decide o que se faz antes dele.

## Decisões abertas (do criador)

1. **Onde se fazem as peças de material raro antes do ferreiro?**
   - A) na Fabricação de sempre, só com o que dá para lapidar à mão (jade lapidado, ponta de obsidiana, couro costurado);
     o ferro fica para o ferreiro;
   - B) uma forja de pedra que o jogador monta (como a fogueira da T19), que funde ferro e cobre;
   - C) nada antes do ferreiro (T15).
   Recomendação: **A**. Dá peças jogáveis já, e o ferro vira o motivo para chegar ao ferreiro.
2. **Quais atributos uma peça pode dar?** A) todos os sete, com teto; B) só KI, CON, AGI e SOR (FOR e VIT ficam só para
   o nível); C) nenhum atributo, só números da peça (defesa, Vida, condução). Recomendação: **A com teto de +2 por
   atributo vindo de peças**, em dados.
3. **Primeiro conjunto:** A) Machado de Jade + Lâmina de Obsidiana + Colete Casca-de-Ferro; B) Picareta de Jade + Adagas
   de Presa + Capa de Pluma (pede o espaço "costas"); C) você escolhe depois de ver a prancha. Recomendação: **A** (usa os
   espaços que existem e um material de cada família).
4. **A condução de Ki vale para quê?** A) só o Reforço (combate e ferramenta); B) Reforço e Disparo de Ki; C) todas as
   técnicas que gastam Ki, inclusive andar sobre a água. Recomendação: **B**. Andar sobre a água fica de fora para não
   mudar a travessia do riacho.

## Dados editáveis (proposta)

- `assets/data/materiais/propriedades.json` (novo): por material, a propriedade e os números que ele empresta à peça
  (`conducao_ki`, `durabilidade_mult`, `defense`, `weight`, `attr`).
- Em cada peça (`plains_items.json` ou `assets/data/equipamento/**`): `"material": "jade_bruta"` e
  `"bonus": { "ki": 1, "conducao_ki": 0.15, "vida": 0, "defense": 0 }`.
- `assets/data/equipamento/_regras.json`: `attr_bonus_cap: 2`, `conducao_cap: 0.4`.
- Receitas novas em `plains_items.json → recipes`.

## Critérios de conclusão (jogáveis)

1. Selecionar o Machado de Jade na bolsa mostra a diferença para o machado na mão, incluindo condução, KI e
   durabilidade.
2. Equipar a peça muda a ficha na hora ("KI 2 (+1)", Ki máximo maior); tirar a peça volta ao número anterior.
3. Trocar de roupa, desmaiar, meditar, fechar e continuar: o bônus aparece só se a peça estiver equipada, nunca duas vezes.
4. Com o jade na mão, o Reforço custa menos, e o número novo aparece no Livro e na comparação da T05b.
5. Nenhum atributo passa o teto de bônus das peças, mesmo com todas equipadas.
6. Jornada antiga carrega sem bônus e sem mudar os atributos.

## Exemplos jogáveis

- **O jade da masmorra:** tiro Jade da Carpa Celeste do veio grande da Masmorra do Eco, faço o Machado de Jade e vejo na
  bolsa "Reforço da ferramenta: 6 → 5 Ki por golpe". O pinheiro reforçado agora custa 20 de Ki em vez de 24.
- **O colete do javali de ferro:** com o Couro Casca-de-Ferro, o colete dá "Defesa 10% → 16% · CON +1 · Vigor por corte
  +12%". Fica pesado, e eu escolho usá-lo só para ir à Encosta Cinzenta.
- **Troca no meio da luta:** tiro a Lâmina de Obsidiana para pôr o sabre. O dano na ficha volta na hora e a obsidiana
  continua com o desgaste que tinha.

## Prompt pronto para executar

```text
Tarefa T18c do SpiritOfMurin — Materiais raros com propriedades.

Quero que cada material raro tenha identidade (por exemplo, o jade conduz o Ki e o ferro resiste) e vire ferramentas,
armas e roupas que conduzem Ki melhor ou dão defesa, Vida ou bônus nos atributos (FOR, VIT, INT, CON, AGI, SOR, KI).
Quero ver a comparação na bolsa, ganhar o bônus ao equipar e perdê-lo ao trocar, inclusive depois de continuar a
jornada.

1. Base e regra de tempo
Parta da origin/main atualizada (com a T18b pronta: confira no README de tasks). Leia GUIA.md, CLAUDE.md,
docs/elementos/PADRAO.md, user-docs/tasks/T18c-materiais-raros-propriedades.md, assets/data/equipamento/LEIA-ME.md,
design/gdd/plains-progression.md §3.2 e os relatórios da T18b e da T05b (se pronta). Use a branch `t18c/materiais-raros` na pasta `D:\Progr\SpiritOfMurin` e preserve
as minhas edições manuais e a arte do protagonista. Não crie nem execute testes, não abra o jogo: só a compilação final
(dotnet build). Registre o que conferir em user-docs/tasks/testes-pendentes.md.

2. O que construir
- A tabela de propriedades dos materiais em assets/data/materiais/propriedades.json.
- O campo bonus nas peças, somado ao ler cada atributo e nunca gravado no save (o save guarda só o que está equipado).
- A ficha com "FOR 3 (+1)" e a origem do bônus; a bolsa comparando os bônus e o material.
- O primeiro conjunto de peças que eu escolher, com prancha HTML antes do código, arte própria, ícones e prévia na
  Inspeção.
- Teto de bônus por atributo vindo de peças, em dados.

3. Decisões que ainda preciso tomar (pergunte uma por vez, com recomendação; avance nas partes independentes)
1) Onde se fazem as peças antes do ferreiro: A) Fabricação, só o que se lapida à mão; B) uma forja de pedra; C) nada
   antes do ferreiro.
2) Quais atributos uma peça pode dar: A) todos, com teto; B) só KI, CON, AGI e SOR; C) nenhum, só números da peça.
3) O primeiro conjunto: A) Machado de Jade + Lâmina de Obsidiana + Colete Casca-de-Ferro; B) outro; C) depois da prancha.
4) A condução de Ki vale para: A) só o Reforço; B) Reforço e Disparo; C) todas as técnicas com Ki.

4. Fechamento
Atualize design/gdd/plains-progression.md (ou um GDD novo de materiais), assets/data/equipamento/LEIA-ME.md, o índice
dos elementos e as pendências. Relatório em user-docs/relatorios/ + índice, com a tabela "quero mudar isto → arquivo →
campo". Commits atômicos e push para a main. Envie o link do commit, o do relatório e "Implementado e compilado. Testes
aguardam solicitação do criador." (só se a compilação passou).
```
