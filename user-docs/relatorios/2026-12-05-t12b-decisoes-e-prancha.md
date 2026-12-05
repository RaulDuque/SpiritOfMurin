# T12b: segunda masmorra. Etapa 1: decisões e prancha

*2026-12-05 · branch `t12b/segunda-masmorra` · pedido: `promptgpt/pos-t13/07-T12b-segunda-masmorra.md` · ficha:
`user-docs/tasks/T12b-segunda-masmorra.md`*

> **Sem spoiler.** Este relatório diz como cada portão responde, nunca o que o abre. A solução dos enigmas vai para um
> arquivo `*-SOLUCAO.md` separado, que será criado junto com o código.

## Situação

| Parte | Estado |
|---|---|
| As cinco decisões do criador | **Tomadas** (abaixo) |
| Prancha HTML (entrada, portões, armadilhas, guardiões, prêmio) | **Feita e corrigida**: planta enquadrada pelas 11 salas e verso da seda reescrito, a pedido do criador |
| Código do jogo, dados, `masmorra_do_sulco.json`, GDD, `*-SOLUCAO.md` | **Ainda não começou**. Aguarda o "pode implementar" do criador sobre a prancha corrigida |
| Compilação | `dotnet build` feito no fechamento (nenhum `.cs` mudou nesta etapa) |
| Testes | Implementado só o documento. Testes aguardam solicitação do criador |

## Decisões do criador (2026-12-05)

1. **Forma de entrar:** a masmorra fica **maior** (11 salas em três alas), e as **três formas de entrar viram três portões
   em sequência**: **laje direcional** (porta de fora) → **relógio de sombra** (meio, num poço de luz) → **sulco de Ki**
   (fim, antes dos vigias). O sulco usa o Disparo real: o comum (105 px) acende o sulco só até perto de 60% e mostra o
   quanto faltou; o pleno (210 px, depois da ruptura da T13) percorre o sulco inteiro (172 px). O Machado de Jade muda só o
   custo, como na T18c. Desconto no Disparo Concentrado fica fora desta tarefa.
2. **Onde fica:** atrás do selo de **uma caverna gerada**. A semente escolhe a de grade, média ou grande, mais perto da
   clareira; as outras cavernas continuam como estão.
3. **Guardião:** **dois vigias que se revezam** (Vigia do Sol e Vigia da Lua). Só um fica aceso por vez, e o apagado é a
   abertura.
4. **Armadilha:** **as três**: jatos de vapor, piso que desaba e correnteza no canal, feitas como peças reutilizáveis em
   outras masmorras. O vapor fica na primeira sala, com um patamar seguro para observar um ciclo.
5. **Prêmio:** **um uso novo do Ki** (a técnica *Sentido da Pedra*) e **uma pista do segundo reino** (a página "As
   Catorze Estrelas"). A pista faz sentido para quem já está no Refinamento de Ki; antes da ruptura, só o começo se deixa
   ler. A próxima ruptura continua em mistério.

## A prancha

**[2026-12-05-t12b-prancha-segunda-masmorra.html](2026-12-05-t12b-prancha-segunda-masmorra.html)**: abrir no navegador.
Anima a 1× (pixel do jogo) e a 3× (monitor 1080p), com uma caixa para o Modo de Assistência e outra para câmera lenta.

| Seção | O que mostra |
|---|---|
| 1. Planta | As 11 salas, enquadradas pelas bordas reais: antessala, corredor que desaba, fosso (com a subida de volta ao corredor), poço de luz, canal, cisterna, galeria do vapor, sala do sulco, vestíbulo, câmara dos vigias, tesouro; os três portões; o atalho do tesouro até a antessala |
| 2. Laje direcional | Fechada, uma tentativa que não abre (a luz contorna a borda e morre do outro lado), aberta (afunda e vira degraus) |
| 3. Relógio de sombra | Um dia passando sobre as cinco marcas; a resposta "a marca não concorda" e a resposta "quase" |
| 4. Sulco de Ki | O Ki que para no meio, o que chega ao fim e o que entra fora da boca |
| 5. Armadilhas | Vapor (do patamar seguro), piso que desaba e correnteza, cada uma com a barra aviso / ativo / pausa e a área real no Modo de Assistência |
| 6. Vigias | O revezamento completo (aceso, aviso da troca pelo friso, apagado recarregando) e o vigia que sobra sozinho |
| 7. Prêmio | O pulso do Sentido da Pedra e o verso da seda nas duas versões (antes e depois da ruptura) |

### Números propostos (vão para `assets/data/masmorra/masmorra_do_sulco.json`)

| Peça | Aviso | Ativo | Pausa | Área e efeito |
|---|---|---|---|---|
| Vapor | 1,1 s | 0,7 s | 1,6 s | círculo de 20 px, dano 2 |
| Piso que desaba | 0,6 s | 0,3 s | 2,4 s (buraco aberto) | laje de 32 px, cai no fosso sem dano; o Salto Leve passa por cima |
| Correnteza | 1,2 s | 1,4 s | 2,6 s | faixa de 44 px, empurra a 130 px/s, dano 1 |
| Vigia aceso | 0,9 s | 0,2 s | abertura 1,1 s | arco de 120° e 52 px; dois golpes por turno; troca avisada em 1,2 s |
| Sentido da Pedra | n/a | n/a | n/a | agachado + `[ki]`, 20 Ki, pulso de 220 px por 8 s |

## Ocorrência nesta etapa

A prancha foi alterada sem querer no editor (trechos colados por cima de outros em quatro lugares). Os quatro trechos
foram restaurados ao conteúdo aprovado. A checagem de sintaxe do JavaScript passou, e os 15 quadros animados estão
presentes.

## Próximos passos (quando o criador aprovar a prancha corrigida)

1. Dados: `lugares.json` (`masmorra_do_sulco`) e `masmorra/masmorra_do_sulco.json`.
2. Planta de 11 salas no gerador da T12, com as três armadilhas novas reutilizáveis.
3. Os três portões, os dois vigias, o tesouro, o atalho e a memória da jornada.
4. *Sentido da Pedra* e a página "As Catorze Estrelas".
5. GDD `design/gdd/masmorras.md`, índice dos elementos, `testes-pendentes.md`, a solução em `*-SOLUCAO.md` e o relatório
   final com a tabela "quero mudar isto → arquivo → campo" e o roteiro curto para experimentar.
