# T12 — SOLUÇÃO (spoiler)

*Abra só depois de jogar. O relatório sem spoiler é [2026-12-02-t12-masmorra.md](2026-12-02-t12-masmorra.md).*

## A laje da passagem funda (Gruta do Eco)

**O que o jogador vê:**
- Na parede da toca há uma marca inteira: um sulco que começa numa **concavidade** e termina num **anel**. De tempos em
  tempos, uma luz corre por ele da concavidade para o anel.
- A laje tem o mesmo sulco, mas com um **trecho partido** (pedrinhas no lugar do risco).
- O enigma da laje diz: *"O rio partido não chega ao mar. Feche a margem com o fio; depois deixe correr da nascente."*

**Solução, em duas ações já conhecidas:**
1. **Riscar a falha com a lâmina:** dê cortes (o botão de corte, com arma na mão) mirando o meio da laje, até a falha
   fechar. São `seal.carve_strikes` = 2 cortes, e o que já foi riscado fica gravado (`Worked["sulco"]`).
2. **Dar Ki pela nascente:** fique do **lado da concavidade** e aperte **[ki]** perto da laje. O rodapé mostra "[ki] dar
   Ki à laje". O lado da concavidade é sorteado pela semente; a marca da parede mostra qual é.

**Respostas da pedra (cada tentativa custa `seal.ki_cost` = 10 Ki):**
- [ki] do lado do anel: a luz entra pelo anel, corre um pouco e morre em faíscas.
- [ki] do lado certo, sem riscar: a luz corre até a falha e para ali, com faíscas e poeira.
- [ki] do lado certo, com a falha riscada: o anel acende e a laje afunda. Ela fica aberta para sempre
  (`Opened["passagem_funda"]`).

**O que pode ser ajustado:** `seal.side_margin` diz quantos px além do centro contam como "do lado".

**Por que funciona antes do nível 3:** o corte e a tecla [ki] de contexto (a mesma de "esfolar com Ki") sempre estão
disponíveis. O Disparo de Ki, que fica selado até o nível 3, não é usado. As duas ações seguem os controles remapeados.

## A técnica do fragmento

- **O que o Livro mostra antes:** a página "Fragmento do Eco" (estado Pista), com o texto *"Dois passos num só fôlego: o
  segundo não toca o chão. A pedra que espera o pé não sente quem passa por cima."*
- **O comando secreto:** aperte **[step] duas vezes seguidas**. O segundo toque deve vir até `window` = 0,32 s depois do
  primeiro, enquanto o primeiro passo ainda corre. O segundo passo vira o **Salto Leve**.
- **Números do salto:** o personagem percorre 70 px em 0,42 s, sobe 14 px e gasta 12 de Vigor. Todos ficam em
  `combat_techniques.json → salto_leve`.
- **A primeira execução:** cria a página da técnica (nome, sequência [step] [step] com as teclas remapeadas e números) e
  marca o fragmento como "Decifrado".
- **Uso na masmorra:** no ar, as placas não disparam, então o salto atravessa o corredor das placas e a placa pesada do
  desvio. Lâminas, dardos e a estátua continuam acertando.

## A estátua

- O aviso é a espada erguida, com poeira caindo dos ombros e os olhos acesos. A direção trava aos 60% do aviso.
- **Saídas:**
  - saia do arco pelo lado, ou apare de frente com o botão de aparo, durante o corte;
  - ou espere o corte passar.
- A abertura (pedra trincada) dura 1,5 s, ou 2,4 s se o corte for aparado. Golpeie nela.
