# Maestria pelo uso e travessias da Planície

*Atelier 04. Decisões do criador em 2026-12-03: Passo Lateral 100 e Passo longo 150 execuções corretas; a prática conta
desde o retorno das técnicas, mas o passo pleno só firma no Refinamento de Ki; o prêmio único da escarpa é um Fragmento de
Ki; o vão da escarpa tem 64 px.*

## 1. Overview

O Passo Lateral e o Passo longo voltam do selo enfraquecidos no nível 3, como antes. Agora eles também podem ser
recuperados pelo uso correto. Cada execução correta soma prática para aquela técnica. Ao completar a meta, a versão plena
volta, desde que o corpo já esteja no Refinamento de Ki. Duas travessias opcionais dão um lugar concreto a essa
recuperação. A **Vala dos Apoios Baixos** treina o passo fraco. A **Escarpa dos Degraus** só é vencida pelo passo pleno, e o
jogador pode vê-la desde o começo e voltar a ela depois de dominar o passo.

## 2. Player Fantasy

"Eu já passei por aqui e não alcancei o outro lado. Agora meu passo chega lá." O jogador reconhece sozinho a distância. As
marcas de pé da Mestra ficam separadas pela distância exata de um passo pleno, e o Livro mostra quanto o passo de agora
alcança.

## 3. Detailed Rules

**Distinção entre as técnicas**
- **Passo Lateral:** desloca o corpo em relação ao alvo travado (orbita). Treina-se em combate.
- **Passo longo:** é a travessia. Sem trava, na Planície se usa [sneak] + direção + [step]. Treina-se num vão de verdade.

**O que preservamos**
- O aprendizado no Vale continua igual.
- O selo no despertar continua igual.
- O retorno enfraquecido no nível 3 continua igual.
- A primeira ruptura do Ki continua devolvendo só o Disparo e o Concentrado.

**Quando a prática do Passo Lateral conta**
- A técnica precisa estar enfraquecida.
- O passo precisa começar com o alvo travado num animal de guarda ativa (`IGuarded.Guarding`: a investida anunciada do
  javali, a galhada baixa do cervo, as outras criaturas com guarda).
- Um golpe de lâmina ou de Ki precisa ferir esse mesmo animal em até `opening_window` (1,2 s).
- Conta uma vez por passo. Um passo novo cria uma oportunidade nova; um passo sem guarda ativa apaga a anterior.

**Quando a prática do Passo longo conta**
- A técnica precisa estar enfraquecida.
- O passo precisa terminar e levar o corpo sobre um vão de verdade, de uma margem à outra. O corpo sai inteiro de um lado,
  pousa inteiro do outro, e a linha precisa cruzar as duas bordas ao longo do vão, sem contornar a ponta.
- Conta uma vez por travessia.
- A margem rearma explicitamente: uma travessia só conta se pousar na margem oposta à da última travessia contada. Ir e
  voltar treina; atravessar duas vezes no mesmo sentido, dando a volta a pé, não treina.

**O que não gera prática**
- Apertar a tecla contra uma parede (o passo para e não cruza nada).
- Pausar com o corpo no ar (o passo só é julgado quando termina).
- Cair: um passo que termina com o centro do corpo dentro do vão devolve o corpo ao lugar de onde ele saiu, sem dano e sem
  prática. Se o corpo só encosta na borda, é empurrado para fora dela.

**Domínio**
- Com a prática completa e o reino exigido alcançado, a técnica vira Plena no conjunto e no Livro.
- Com a prática completa antes do reino, um aviso único diz que o domínio firma no Refinamento de Ki. A técnica firma
  sozinha na ruptura e também ao carregar uma jornada que já cumpre as duas condições.
- Nada volta a enfraquecer. Uma técnica plena de jornada antiga continua plena.

**Travessias**
- As duas são escolhidas uma vez por jornada e gravadas no save.
- Cada uma ocupa um retângulo de relva limpa com 2 ladrilhos de margem. O retângulo fica longe da clareira, da água, dos
  lagos, das grutas, do bosque, da encosta, dos lugares fixos e do que uma jornada antiga já tocou.
- Dentro do retângulo não nasce nenhum objeto aleatório.
- **Vala dos Apoios Baixos:** a 9–20 ladrilhos do despertar. Tem um vão de 32 px × 160 px, com apoios baixos dos dois
  lados.
- **Escarpa dos Degraus:** a 18–34 ladrilhos do despertar. Tem um vão de 64 px × 256 px.
  - Do lado de cá, degraus de pedra sobem até a borda, onde fica uma marca de pé da Mestra.
  - Do outro lado fica o alto, fechado por paredes de rocha. Nele estão a segunda marca e o prêmio.
  - Atrás do alto, um degrau de pedra só de descida leva de volta à planície: é a volta segura.

**O que atravessa cada acesso** (vale para a vala e para a escarpa)
- **Andar:** para na borda. O corpo colide com a camada `LedgeLayer` (64).
- **Salto Leve:** para na borda, porque se move por `MoveAndSlide`. Com 70 px ele não venceria a escarpa de qualquer modo.
- **Passo Lateral e Passo longo:** deslizam por cima (`Glide` ignora `GapLayer` e `LedgeLayer`).
- **Nado e andar sobre a água:** não há água nos dois lugares, e a margem de relva os mantém longe dela.
- **Animais:** o vão também fica na camada da água (16), que os animais já evitam.
- **Diagonal:** o passo longo anda a mesma distância na diagonal. A conta de margem a margem usa a largura real cruzada.

**Prêmio**
- O Fragmento de Ki dá Ki máximo +10 para sempre.
- É tomado uma vez por jornada: o id fica entre os coletados, e o bônus é recalculado a cada carga.
- O Livro ganha a página "Fragmento de Ki".

## 4. Formulas

| Símbolo | Valor | Fonte |
|---|---|---|
| r (raio do pé) | 7 px | `Player.tscn`, Feet |
| D_fraco / D_pleno | 60 / 112 px | `combat_techniques.json` → `dash` |
| L_vala / L_escarpa | 32 / 64 px | `plains_travessias.json` → `gap` |

- **Travessia válida:** o corpo sai de `x₀ ≤ borda_perto − r + 1` e chega a `x₁ ≥ borda_longe + r − 1`. Os pontos em que a
  linha corta as duas bordas precisam ficar dentro da extensão do vão.
- **Maior vão vencível em linha reta:** `D − 2r`. Com o passo fraco são 46 px; com o pleno, 98 px. A escarpa (64) fica
  entre os dois, e a vala (32) fica abaixo de 46.
- **Na diagonal de ângulo θ em relação à travessia:** é preciso `(L + 2r) / cos θ ≤ D`. A 45°, a escarpa pede 110 px, e o
  pleno (112) ainda passa.
- **Marcas da Mestra:** ficam a 84 px e a 196 px do canto. A distância entre elas é 112 px, um passo pleno.
- **Domínio:** a técnica fica plena quando `prática ≥ goal` e `índice do reino ≥ índice(realm)`.

## 5. Edge Cases

- **Passo que termina dentro do vão:** o corpo volta ao lugar de onde saiu. Os avisos têm intervalo mínimo de 1,5 s.
- **Passo cancelado no meio por outra ação:** é julgado quando o deslize para. Se ele estiver no vão, o corpo cai e volta.
- **Corpo no alto sem o passo pleno** (por exemplo, por um Passo Lateral pleno em volta de um bicho): o degrau de descida
  devolve o corpo à planície.
- **Jornada antiga:** os lugares são escolhidos na próxima carga, longe do que ela tocou. A prática começa em 0. As técnicas
  plenas continuam plenas.
- **Jornada sem lugar que caiba:** a travessia fica de fora. Nenhuma progressão depende dela.
- **Técnica selada ou desconhecida:** não pratica. Na técnica selada, o Livro diz que a prática começa quando ela voltar.
  As técnicas secretas continuam sem página até serem descobertas.
- **Prêmio:** o id fica gravado nos coletados, então uma segunda tomada não dá nada.

## 6. Dependencies

- Técnicas do prólogo: `TechniqueData`, `combat_techniques.json` e `campaign-prologue.md`.
- Reinos: `reinos-cultivo.md`, `reinos.json`.
- Gerador da Planície: `PlainsGenerator.Crossings.cs`.
- Save: `SaveData.Crossings`, `TechPractice`, `CrossingBanks`.
- Livro: `PlainsGame.BookRows`.
- Laboratório: Mapa de testes → "Cenário de teste" → "Travessias dos passos".

## 7. Tuning Knobs

- `combat_techniques.json` → `side_step.mastery` e `dash.mastery`: `goal`, `realm`, `opening_window`, `practice` e
  `changes`.
- `plains_travessias.json`:
  - por travessia: `size`, `distance_min/max`, `angle`, `gap`, `walls`, `plateau`, `descent`, `descent_to`, `prints`,
    `supports`, `hint`, `hint_examine` e `clue`;
  - geral: `clear_margin`, `hint_radius`, `fall_text`, `short_text` e `fragment.max_ki`.

## 8. Acceptance Criteria

1. Com o passo fraco, a vala conta 1 por travessia, alternando as margens. Atravessar duas vezes no mesmo sentido conta só
   uma.
2. Na escarpa, o passo fraco cai e volta sem prática; o pleno pousa no alto.
3. Na meta, sem o Refinamento, a técnica não muda e aparece um aviso único. Depois da ruptura, ela fica Plena.
4. O Passo Lateral conta só com a guarda ativa e um golpe no mesmo animal dentro da janela.
5. O Fragmento sobe o Ki máximo em 10, uma vez, e o bônus continua depois de gravar e carregar.
6. Uma jornada antiga carrega com as travessias fora do que tocou e as técnicas plenas intactas.
7. O laboratório vazio continua vazio. A demonstração só aparece pelo menu.
