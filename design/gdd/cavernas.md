# Cavernas geradas, a Gruta do Eco e a fauna das grutas (T11)

*Criado em 2026-12-01 (T11).*
- **Dados:** `assets/data/caverna/caverna.json` (bocas, tamanhos, luz, tocha, sons, fauna, selos, nomes, beco) e
  `assets/data/lugares/lugares.json` (a Gruta do Eco).
- **Código:**
  - `src/Plains/PlainsGenerator.Caves.cs` (bocas);
  - `src/Caves/` (planta, interior, boca, dados);
  - `src/Creatures/CaveBrain.cs` e `CaveCreature.cs`;
  - `src/Plains/PlainsGame.Cave.cs` (entrar, sair, memória, mapa, luz).
- **Desenho:**
  - `src/Elements/Rocks/BocaCavernaArt.cs`;
  - `src/Elements/Solo/CavernaArt.cs`;
  - `src/Elements/Fauna/{Texugo,Aranha,Urso,LoboCaverna,Morcego}Art.cs`.
- **Prancha:** `user-docs/relatorios/2026-12-01-t11-prancha-caverna.html`.
- **Base comum:** `design/gdd/escavacao.md` → "Lugares subterrâneos" (T10).
- **Fogueira lá dentro (T19):** pode-se montar a Fogueira de Pedras em caverna e masmorra (fora da rocha, da água, da
  soleira e dos pontos do lugar); a fumaça faz os morcegos se afastarem. Regras: `design/gdd/acampamento.md` §3.6.

## 1. Visão geral

As cavernas nascem da semente:
- **Gruta do Eco:** a primeira, garantida a 3–5 blocos da clareira.
- **As outras:** no máximo uma por célula de 8 blocos, com 55% de chance.
- **Tamanhos:** pequena, média ou grande.

Cada boca fica num afloramento de rocha com uma pedra alta e clara ao lado, para ser reconhecida de longe. Ao chegar
perto, a boca ganha o nome no mapa. Com E se entra.

O interior é gerado pela semente e pelo id da caverna. As câmaras têm função:
- **Entrada:** a luz de fora e a saída.
- **Bifurcação:** de um lado, lascas da cor do veio; do outro, gotas, poças, rosnado e morcegos.
- **Desvio de mineração:** uma jazida grande, com um beco que guarda uma recompensa.
- **Toca do habitante.**
- **Passagem funda:** selada, leva à dungeon da T12.

A fauna sai de uma tabela de dados, e a quantidade de espécies depende do tamanho da caverna.

## 2. Fantasia

Explorando a Planície, o jogador vê uma abertura escura na encosta e uma pedra alta e clara ao lado, e a reconhece na
volta. Lá dentro:
- ouve água antes de ver a primeira poça;
- escolhe um braço na bifurcação, pelas lascas ou pelo som;
- acha uma das jazidas grandes do pacote Minerais de Cultivo e a minera com a mesma picareta e o mesmo atalho;
- percebe pelo corpo do bicho a hora de desviar e a hora de entrar.

No fundo, uma passagem fechada deixa uma pista que dá vontade de voltar.

## 3. Regras

**3.1 Decisões do criador (2026-12-01)**
- **Cavernas geradas:**
  - pequena: 2–3 espécies e 6 câmaras;
  - média: 3–5 espécies e 8–10 câmaras;
  - grande: 5–8 espécies e 11–14 câmaras.
  - Mais espécies chegam depois (esqueletos, demônios, monstros). Por ora a tabela tem 5, então uma grande usa até 5.
- **Nomes:** Gruta do Eco para a primeira; as outras com nomes gerados (`name_heads` + `name_tails`).
- **Uma saída**, a própria boca.
- **Luz:** a luz própria do personagem basta. A **tocha** (receita: galho rijo + resina) aumenta a luz por
  `torch.seconds`, dentro da caverna e à noite.
- **Relógio:** o do mundo continua correndo.
- **Selo da passagem funda:** os três tipos, sorteados pela semente (porta com marca de Ki, desmoronamento, grade
  enferrujada). A Gruta do Eco usa a **marca de Ki**.
- **Desmaiar dentro:** acorda na esteira (regra de sempre). O que foi feito dentro fica na memória da jornada e é gravado
  na próxima meditação. Continuar uma jornada sempre começa na superfície.

**3.2 A boca (pura: semente + ladrilho)**
- **Pegada:** ocupa 7×6 ladrilhos — três fileiras de rocha acima do rebaixo, o rebaixo e duas fileiras de lajes à frente.
  Ali não nasce outro objeto, nem pista de escavação. A pá não mexe ali.
- **Nunca cai:**
  - no riacho ou num lago;
  - no bosque ou na encosta dos lobos (mais `gap` ladrilhos de folga);
  - em toca, covil, lugar fixo ou carimbado;
  - na clareira.
  - O chão da pegada precisa ser relva, mato ou lama.
- **Jornada antiga:** os blocos que ela explorou ou tocou ficam em `cave_blocked`, que inclui as escavações gravadas
  (`digs`). Nenhuma boca nasce ali.
  - A Gruta do Eco procura primeiro o anel de 3–5 blocos e depois um anel mais longe.
  - O ladrilho dela fica gravado em `cave_first`.
- **Descoberta:** a 8 ladrilhos da boca aparecem o nome na tela e uma pista no caderno. A boca e o nome vão para o mapa.
- **Entrar e sair:**
  - E na soleira entra.
  - E na luz da entrada sai pela mesma boca: o personagem aparece 24 px abaixo da soleira, virado para a trilha (`exit`,
    `exit_distance` em `lugares.json`).
  - A tecla usada fica "gasta" até ser solta, para não reentrar na hora.

**3.3 O interior**
- **Onde fica:** na mesma cena da Planície, numa camada longe da superfície (`interior_at`). A superfície some e para
  enquanto o personagem está dentro.
- **O que continua igual:** bolsa, mãos, atalhos, Vida, Vigor, Ki, progresso, HUD e combate.
- **A cena** `res://src/Caves/Caverna.tscn` é o nó `CaveWorld`.
- **A planta** (`CaveLayout`) monta as câmaras em cadeia:
  - entrada → tronco (média e grande) → bifurcação;
  - braço A (lascas → mineração → beco);
  - braço B (poça com gotas → toca → passagem funda);
  - câmaras laterais (média e grande).
- **O chão:** é uma grade de 8 px (pedra, poça rasa). As paredes que tocam o chão colidem. As poças são rasas e deixam
  o passo mais lento.
- **Luz:**
  - a escuridão é `light.tint`, aplicada sobre tudo;
  - a luz do personagem vem de `light.player_*`;
  - a luz de fora na entrada vem de `light.entrance_*` e é mais forte de dia;
  - durante o aviso, os olhos do bicho acendem e uma luz curta mostra o corpo e a direção (`light.warn_glow_*`).
- **Som:**
  - as gotas se ouvem até `sound.drip_hear` px, mais fortes de perto (a água se ouve antes de se ver);
  - tudo ganha eco (`sound.echo`);
  - a toca rosna enquanto o dono vive (`sound.growl_every`);
  - os morcegos batem asas.
- **Câmaras descobertas** (`PlaceState.Seen`): a primeira vez, as que orientam dizem uma frase. A bifurcação diz para
  que lado estão as lascas e de que lado vem a água.
- **Mapa (M):**
  - mostra as câmaras descobertas e os túneis entre elas;
  - um túnel que leva a uma câmara ainda não vista aparece tracejado, com "?". Assim se vê na bifurcação qual braço falta.
  - mostra a saída, o veio ainda de pé e o selo depois de examinado.

**3.4 Memória (`PlaceState`, por caverna, em `SaveData.places`)**

| O quê | Onde | Exemplo |
|---|---|---|
| Golpes de picareta numa jazida | `Worked["veio#n"]` | 3 golpes → mesmas rachaduras ao voltar |
| A recompensa do beco | `Collected["beco"]` | sai uma vez |
| Bichos abatidos | `Dead["texugo#0"]` | não voltam; o que deram fica na bolsa |
| Câmaras, dica da saída, selo examinado | `Seen["c3"]`, `Seen["dica-saida"]`, `Seen["selo"]` | o mapa e as frases |

- A jazida é escolhida por `Underground.LargeVein(catalog, Caverna, roll(seed, id + veio#n))` entre as jazidas grandes
  de habitat `caverna`. Por isso é sempre a mesma.
- O trabalho usa `WorldElement` e `ResourceRules`, como na superfície: mesma picareta, mesmo atalho, materiais uma vez.

**3.5 Fauna** (`caverna.json → species`; comportamento comum em `CaveBrain`)

| Espécie | Ataque | Aviso (o corpo diz) | Abertura |
|---|---|---|---|
| Texugo de Pedra | arrancada reta | firma as quatro patas e abaixa o corpo | derrapa e fica de costas |
| Aranha de Caverna | bote curto | ergue as patas dianteiras | recua para a parede |
| Urso das Grutas | arrancada pesada | ergue-se nas patas de trás | cai de quatro, cabeça baixa, longa |
| Lobo das Sombras | salto | agacha com o pelo eriçado | vira a cabeça, curta |
| Morcego | revoada; mordida de 1 (2026-12-02) | — | — |

- **Comportamento comum:** repouso → percebe (a `perceive` px; metade com Shift) → aviso de `warn_seconds` (a direção
  fica travada no início) → ataque de `attack_distance` → abertura de `recover_seconds`, com `parried_extra` a mais se
  aparado → `cooldown`.
- **Fora do alcance:** além de `leash` px da casa, o bicho volta.
- **Golpe no muro:** se a arrancada bate na parede, ele perde o equilíbrio.
- **Integração:** os bichos entram no foco (nome, nível, temperamento), no dano, no aparo de frente, na assistência
  (faixa de ameaça durante o aviso; anel verde-jade na abertura) e na barra de Vida.
- **Morcegos:** revoam quando há barulho (correr sem Shift, golpear, minerar) ou com o personagem bem perto.
- **Mordida do morcego (2026-12-02):** 5 de Vida máxima. Revoando, um morcego que passa encostado morde (1 de dano), no
  máximo uma vez a cada `bite_cooldown` s. A Vida dele é lida **antes** do contato e só conta a mordida que causou dano
  (aparo, esquiva e invulnerabilidade impedem tudo): ferido, recupera exatamente `heal_on_bite` (1), até 5; de 4/5 vai a
  5/5 e só cura; já em 5/5, faz **sangrar**. Atingido, o morcego revoa em volta do personagem (não do poleiro) enquanto ele
  estiver dentro da coleira. Dados: `caverna.json` → `species.morcego`.
- **Sangramento:** só tira Vida, em pulsos (`bleed.tick_damage` a cada `tick_every` s, por `seconds`), nunca abaixo de
  `health_floor`. `reapply` decide o que faz uma nova aplicação (renova, soma até `max_seconds`, ignora). No HUD, rótulo
  "Sangrando N s" e barra vermelhos, e gotas sobre a Vida; o veneno continua verde-amarelado. Com `blocks_life_recovery`
  a recuperação de Vida paga com Vigor espera enquanto sangra (o Ki segue igual). A Raiz Amarga continua curando só o
  veneno; acordar na esteira estanca. O tempo restante vai no save (`bleed`).
- **Ao cair:** os `drops` vão direto para a bolsa, uma vez, junto com o XP.

## 4. Fórmulas

- **Gruta do Eco:**
  - direção inicial = `Rand01(0, 0, 90) × 2π`;
  - distância de `first_min` a `first_max` blocos, em passos de 0,5;
  - 24 direções; vale a primeira que cabe.
- **Célula:** `chance` → até 14 tentativas de ponto, mantendo 24 ladrilhos da Gruta do Eco.
  - Tamanho e selo saem por peso: `Hash(seed, tx, ty, 93/94)`.
- **Espécies:**
  - a primeira caverna usa `first_species`;
  - as outras sorteiam, sem repetir, entre `species_min` e `species_max` (no máximo o que a tabela tem);
  - a primeira que não é morcego mora na toca.
- **Vida do bicho:** `health + health_per_level × (nível − level_min)`.
  - O nível é fixo por `Hash(seed, caverna + id)`.
- **Luz do personagem dentro:** energia `player_energy` (+ `torch.energy`), raio `player_radius` (+ `torch.radius`).
- **Gota:** volume = `clamp(1 − d / drip_hear, 0,08, 1) × 0,8`.

## 5. Casos de borda

- **Jornada antiga:** carrega sem caverna visitada. Nenhuma boca aparece onde ela já andou.
- **Desmaiar dentro:** sai da caverna e acorda na esteira, sem duplicar nada (`Dead`/`Collected`/`Worked` já
  registrados).
- **Pá dentro da caverna:** não cava ("o chão da caverna é pedra").
- **Mapa de Testes:** tem uma boca própria que leva à **mesma** Gruta do Eco, com a mesma memória. A saída volta para a
  boca por onde se entrou.

## 6. Dependências

- **T05:** mineração.
- **T06:** bolsa, atalhos, escolha de alvo.
- **T07:** linguagem do aviso.
- **T08:** aparo, assistência, foco.
- **T09:** lagos, riacho e clima (que continua correndo).
- **T10:** `Underground`, `PlaceState`, proteção da boca.

## 7. Botões de ajuste

- **Em `caverna.json`:**
  - `placement.*`
  - `sizes.*`
  - `first_*`
  - `species.<id>.*`
  - `seals`, `seal_clues`
  - `name_heads`, `name_tails`
  - `dead_end_reward`
  - `light.*`, `torch.*`, `sound.*`
  - `chamber_*`, `tunnel_*`, `pool_chance`, `interior_at`
- **Em `lugares.json`:** `gruta_do_eco` (`exit`, `exit_distance`, `leads_to`).
- **Em `plains_items.json`:** a tocha (receita) e os materiais novos.

## 8. Critérios de aceite

1. Nas sementes 20261126 e 777, a Gruta do Eco fica a 3–5 blocos, fora de riacho, lagos, bosque, encosta, tocas e
   lugares fixos. O nome dela vai para o mapa ao chegar perto.
2. E na soleira entra. E na luz sai fora da mesma boca, virado para baixo, sem reentrar.
3. Na bifurcação, um braço tem lascas e o outro, gotas. A água se ouve antes da poça.
4. Três golpes numa jazida, sair, meditar e voltar: mesma jazida, mesmas rachaduras. Esgotada, continua esgotada.
5. Bicho abatido e beco recolhido não voltam.
6. O mapa mostra as câmaras descobertas, os braços com "?" e a saída.
7. O aviso de cada bicho se lê na pouca luz, e a abertura também.
8. Examinar o selo deixa a pista no caderno e no mapa. A passagem não abre (T12).

> **T12 (2026-12-02):** a laje da Gruta do Eco passou a responder ao sulco e leva à Masmorra do Eco; a toca ganhou a marca
> inteira na parede. Os selos das cavernas geradas continuam como acima. Regras: [masmorras.md](masmorras.md).
