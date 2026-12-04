# Atelier 04: maestria pelo uso e travessias

*Entrega de 2026-12-03, feita numa cópia separada da main (branch `atelier/maestria-travessias`). Sem spoiler: onde ficam
os lugares, o que há no alto e o caminho completo estão na [solução](2026-12-03-atelier04-maestria-travessias-SOLUCAO.md).
Regras completas: [design/gdd/maestria-travessias.md](../../design/gdd/maestria-travessias.md).*

## Alcance real antes da entrega

O tile tem 32 px e o raio do pé é 7 px. Nas linhas de travessia, "o mais largo" é o maior vão que o passo vence pousando
inteiro do outro lado.

| Técnica | No prólogo (Plena) | Na Planície, depois do retorno (Enfraquecida, nível 3) |
|---|---|---|
| Passo longo: distância | 112 px (3,5 tiles), 0,18 s | 60 px (1,9 tile), 0,16 s |
| Passo longo: custo | nenhum | 10 Ki e 14 vigor |
| Passo longo: o mais largo em linha reta | 98 px | 46 px |
| Passo longo: o mais largo a 45° | 65 px | 28 px |
| Passo Lateral: contorno | 95°, raio de 46 a 92 px, corda de 68 a 136 px | 55°, raio de 40 a 70 px, corda de 37 a 65 px |
| Passo Lateral: invulnerável | 0,14 s | 0,08 s |
| Passo Lateral: custo | nenhum | 15 Ki e 12 vigor |

O abismo do prólogo tem 64 px. A primeira ruptura devolvia só o Disparo e o Concentrado. Os dois passos ficavam fracos
para sempre, e a Planície não tinha nenhum vão.

## Suas escolhas

- **Prática:** o Passo Lateral precisa de 100 execuções corretas e o Passo longo, de 150.
- **Reino:** a prática conta desde o retorno, mas o passo pleno só firma no **Refinamento de Ki**.
- **Recompensa:** um **Fragmento de Ki**, recebido uma vez.
- **Segundo vão:** 64 px, a mesma largura do abismo do prólogo.

## O que mudou no jogo

- **Uso correto do Passo Lateral:**
  - Trave o alvo e contorne a guarda ativa de um animal, como a investida anunciada ou a galhada baixa.
  - Depois acerte esse animal em até 1,2 s, com a lâmina ou com o Ki.
  - Conta uma vez por passo.
- **Uso correto do Passo longo:**
  - Transponha um vão de verdade, saindo inteiro de uma margem e pousando inteiro na outra.
  - Conta uma vez por travessia.
  - A margem rearma quando você volta a ela pelo passo, então ir e voltar treina.
  - Apertar contra uma parede, pausar no ar ou cair não conta.
  - Um passo que termina dentro do vão devolve o corpo à margem de onde saiu, sem dano.
- **Duas travessias opcionais:**
  - Uma vala estreita entre apoios baixos treina o passo fraco e fica mais perto do despertar.
  - Uma escarpa com degraus de pedra pede o passo pleno. Do lado de cá dá para ver o destino e ler uma pista. Um degrau de
    descida garante a volta segura.
- **Livro:**
  - Nas páginas dos dois passos aparecem a execução correta, com as teclas que você remapeou, o progresso (por exemplo
    "Domínio: 12/150 · firma no Refinamento de Ki") e o efeito ao dominar.
  - Depois do domínio, a página mostra "Dominado pelo uso".
  - As técnicas secretas continuam sem página até serem descobertas.
- **Preservado:**
  - O aprendizado no Vale, o selo e o retorno no nível 3.
  - A primeira ruptura, que continua devolvendo só o Disparo e o Concentrado. Se a prática já estiver completa, o passo
    firma junto com a ruptura.
  - O atalho da masmorra.
  - Os saves antigos: os lugares são escolhidos longe do que a jornada tocou, e cada técnica plena continua plena.
- **Laboratório:** continua vazio. No menu "Cenário de teste" entrou a opção **Travessias dos passos**, uma demonstração
  independente da campanha.
- **Dados por técnica:** `assets/data/combat_techniques.json` (`mastery`) e `assets/data/plains/plains_travessias.json`.

## Arquivos

| Função | Arquivos |
|---|---|
| Código novo | `src/Plains/PlainsGame.Mastery.cs`, `MasteryRules.cs`, `Crossing.cs`, `CrossingSettings.cs`, `PlainsGenerator.Crossings.cs` e `src/Elements/Rocks/TravessiaArt.cs` |
| Código alterado | `Player.cs` (camada `LedgeLayer` e estado de deslize), `TechniqueData.cs`, `PlayerStats.cs` (Ki máximo extra), `SaveGame.cs` (3 campos que aceitam vazio), `PlainsGame.cs`, `PlainsGame.Realm.cs`, `PlainsGame.TestMap.cs` e `PlainsGenerator.Dig.cs` |
| Dados | `combat_techniques.json` e `plains_travessias.json` (novo) |
| Documentos | o GDD novo, `docs/elementos/INDICE.md`, este relatório, a solução, `testes-pendentes.md` e o README das tarefas |

## Testes

Implementado. Testes aguardam solicitação do criador. Os itens a conferir estão em
[testes-pendentes.md](../tasks/testes-pendentes.md), seção "Atelier 04". Nenhum protocolo foi rodado, e o jogo e o
Painel não foram abertos.

Compilação final: `dotnet build` com 0 erros e 0 avisos, na primeira tentativa.

## Pontos para você observar

- O Passo Lateral só pratica contra quem está **em guarda naquele instante**: o javali fora da abertura, o macho de cervo
  no aviso e na investida, e os lutadores do Vale com guarda. Lobo, falcão, criaturas da gruta, coelhos e faisões não
  têm guarda e não contam. *(Corrigido no Atelier 05: a versão anterior desta frase listava também falcão, lobo e
  criaturas da gruta, o que o código nunca fez.)*
- Um passo longo que pousa com o corpo meio na borda é empurrado para a terra firme, mas não conta. Só o pouso inteiro
  conta.
- O Salto Leve para na borda dos vãos. Assim ele não substitui o passo longo no treino.
