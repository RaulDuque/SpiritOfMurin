# Pedido 30 — vitais, lobos e T12 (Masmorra do Eco), 2026-12-02

## O pedido (resumo fiel)

1. **Vitais e lobos** (palavras do criador): "vida e ki podem se regenerar com tempo consumindo o vigor enquanto vida ou
   ki estiverem baixos; vigor regenera mais devagar; lobos caçam durante a noite se o jogador entra no território deles;
   eles não param de atacar até que ele mate os lobos ou saia do território; lobos também caçam outros animais que entram
   no território e os devoram (leva 1 min); eles se reúnem na presa e comem; se o jogador entrar no território eles param
   de comer para o atacar; alcateias com filhotes dão mais dano; se o jogador matar os lobos antes de devorarem a presa,
   pode pegar os recursos dela."
2. **T12 — Masmorra do Eco**:
   - voltar à laje da Gruta do Eco, reconhecer o desenho, abrir com uma ação de Ki;
   - um labirinto de 5–7 salas com bifurcação, rota opcional e atalho que abre por dentro;
   - armadilhas que ensinam pelo desenho (aviso, ativo, pausa; um disparo, um contato; Modo de Assistência com a mesma
     geometria);
   - a sentinela, o tesouro com Moedas e materiais, um fragmento de técnica que se descobre experimentando;
   - a memória no PlaceState, a organização pelo padrão de elementos, a masmorra acessível pelo Mapa de testes;
   - só a compilação final, sem testes; commits atômicos e push; o próximo prompt (T13) preparado.

## As decisões, uma por vez

| # | Pergunta | Resposta do criador |
|---|---|---|
| 1 | O que guia o Ki para abrir a laje | "para a primeira riscar + ki; futuramente dungeons diferentes, formas de entrar diferentes como a 2 e a 3; só acho que precisa deixar mais visual a forma de entrar: algo que o jogador olhe, pense e então entenda como abrir, com uma dica em enigma" |
| 2 | Sentinela | Estátua da Mestra |
| 3 | Fragmento | Movimento: salto leve |
| 4 | Armadilhas podem levar ao desmaio | Sim, dano normal |
| 5 | Tesouro e ouro | 60 Moedas; ouro como material (Pepita de Ouro) |

As opções 2 e 3 da primeira pergunta ficam para as próximas masmorras:
- **2:** um sulco inteiro que só conduz a partir da concavidade;
- **3:** o sulco com o Disparo de Ki, a partir do nível 3.
