# Atelier 05: encontros isolados (cervo, lobo e falcão)

*Entrega de 2026-12-03, feita numa cópia separada da main (`D:/Progr/SpiritOfMurin-atelier05`, branch
`atelier/encontros-isolados`, a partir de `e09c821`). A pasta principal não foi tocada.
Prancha: [2026-12-03-atelier05-prancha.html](2026-12-03-atelier05-prancha.html), para abrir no navegador.*

Cada encontro agora responde a três perguntas:

- **O que o animal percebeu:** orelhas, cabeça e corpo apontam para você.
- **Que ataque está preparando:** o peso muda de lugar e a mira trava.
- **Quando você pode entrar:** a pose da abertura dura exatamente o tempo em que o código deixa o animal aberto.

## 1. Caminho de cada criatura, da campanha ao desenho

| Criatura | Criação na campanha | Nó vivo | Pose | Desenho |
|---|---|---|---|---|
| Lobo, Alfa, Alfa Carmesim, filhote | `PlainsWorld` cria `WolfPack` (Encosta Cinzenta) | `WolfPack` cria um `Wolf` por membro de `WolfPackBrain` | `Wolf.Pose()` → `Wolf.PoseOf` | `LoboArt.Draw` → `Pernas`, `Cauda`, `Corpo`, `Ombros` (Alfa), `Cabeca` |
| Fêmea, filhote, macho, Cervo de Cristal | `PlainsWorld` cria `DeerHerd` (Bosque do Orvalho) | `DeerHerd` cria um `Deer` por membro de `DeerHerdBrain` | `Deer.Pose()` → `Deer.PoseOf` | `CervoArt.Draw` → `Pernas`, `Corpo`, `Cauda`, `Cabeca`, `Galhada` |
| Falcão-de-Vento, Asas-de-Nuvem | `PlainsWorld` cria um `Hawk` por território | `Hawk`, cuja sombra é um nó filho na camada −4 | `Hawk.Pose()` → `Hawk.PoseOf` | `FalcaoArt.Ave` (a ave) e `FalcaoArt.Sombra` (a sombra) |
| Carcaças | `Carcass` | — | pose `Morto` fixa | as mesmas classes de arte |

O **laboratório** (Cenário de teste → Manada de cervos, Alcateia, Falcão) carimba a mesma *feature* do mundo. Por isso ele
cria esses mesmos nós e usa esse mesmo caminho. Também usam a arte da campanha: as linhas fixas da **Galeria**, os
encontros ao vivo da Galeria e a **Inspeção** (`InspecaoCervo`, `InspecaoLobo`, `InspecaoFalcao`).

**Só na Galeria:** os cinco lobos do Atlas, todos filhos de `LoboDoAtlas` e com desenho e poses próprios:
`LoboBrasaDoPoenteArt`, `LoboGuardiaoDaGeadaArt`, `LoboLuarBrancoArt`, `LoboMantoDaBrumaArt` e `LoboSombraDeEbanoArt`.
Nenhuma criatura viva os usa. Esta entrega não os alterou.

## 2. Poses alinhadas aos instantes do código

| Espécie | Guarda | Dano | Abertura | O que a pose mostra |
|---|---|---|---|---|
| Lobo | nenhuma (`Guarding = false`) | qualquer quadro do salto com você a menos de `bite_radius`, uma vez | todo o `Recover` (`recover_seconds` + aparo/golpe) | o peso desce aos jarretes até a mira travar (`tell_track_fraction`); o corpo se alonga no salto; a partir de 75 % do salto as dianteiras descem; na abertura o peito cai sobre as dianteiras e volta nos últimos 30 % |
| Cervo (macho) | `Warn` e `Charge` | qualquer quadro da investida a menos de `charge_hit_radius`, uma vez | todo o `Recover` (+ golpe/guarda quebrada) | antes da trava, o casco raspa e a galhada desce; depois da trava (`warn_track_fraction`), cascos firmes e galhada na direção real (para cima ou para baixo da tela, conforme `Mira`); na abertura, a boca aberta e o vapor somem nos últimos 25 % |
| Falcão | nenhuma | último quadro do mergulho, a até `hit_radius` do ponto travado | enquanto a altura ≤ `focus_max_height` (fim do mergulho, chão, começo da subida) | no aviso o corpo vira para a linha do mergulho e as asas ficam rígidas e se recolhem; no mergulho os pulsos ficam recolhidos e os pés abrem nos últimos 20 %; no chão os pés tocam primeiro e as asas abrem depois |

O progresso do salto e da investida vem da distância percorrida (`Travel`). O fim da abertura conta o tempo extra que um
aparo ou um golpe somam. Por isso a pose nunca "fecha" antes de o animal deixar de estar aberto. Nenhum número de combate
mudou. O `HawkBrain` só ganhou a propriedade `Progress`, usada apenas pelo desenho.

### Divergência encontrada

**Estado lógico:** o Passo Lateral conta prática quando o alvo está `IGuarded { Guarding: true }`. Isso acontece com o
javali fora da abertura, com o macho de cervo no aviso e na investida e com os lutadores do Vale em guarda. Lobo, falcão e
criaturas da gruta têm `Guarding = false`.

**Onde a apresentação errava:** o relatório do Atelier 04 dizia que o Passo Lateral praticava contra "javali, cervo,
falcão, lobo, criaturas da gruta". A frase foi corrigida e marcada como correção. A regra de maestria não mudou: o GDD
e o texto da técnica já estavam certos. As poses seguem o estado lógico: o aviso do lobo e o do falcão pedem que você
**saia**, enquanto a galhada baixa do cervo é uma guarda que você **contorna**.

## 3. O que mudou em cada espécie

### Cervo: `src/Elements/Fauna/CervoArt.cs`, `src/Creatures/Deer.cs`

- **Pastar:** o pescoço desce na diagonal e o focinho alcança a linha do chão, à frente das patas, com dois fios de
  capim (`Capim`). As dianteiras ficam um pouco à frente para sustentar o peso.
- **Alerta:** a cabeça sobe 2 px e as duas orelhas ficam em pé, com a ponta para a frente.
- **Antes da investida** (`Pernas`, `Cabeca`, `Travado`): enquanto mira, o casco raspa e a galhada fica a meio caminho.
  Quando a mira trava, os cascos ficam firmes e abertos e a galhada aponta reto, inclinada pela `Mira` real (para cima
  ou para baixo da tela).
- **Fuga e investida:** cada salto tem três passadas (`PassadaEm`, `SaltosPorSegundo`). Na **recolhida**, as quatro patas
  ficam sob o corpo. No **impulso**, o peso passa da anca aos cascos traseiros. **No ar**, as patas se esticam na diagonal
  e o chão aparece sob a barriga.
- **Abertura:** cabeça alta, boca aberta e vapor. Nos últimos 25 % a boca fecha, sinal de que a abertura está acabando.
- **Filhote:** mantém o porte (`shape.filhote`) e usa as mesmas passadas.
- **Cervo de Cristal** (`Galhada`, `CristalDesde`, `CristalSolido`): a galhada é de osso na base e o cristal **nasce dela**
  a partir de 45 % do galho. O cristal é opaco e tem contorno, então o desenho da galhada continua legível ao entardecer.
  O Ki por dentro fica mais forte com o brilho.

### Lobo: `src/Elements/Fauna/LoboArt.cs`, `src/Creatures/Wolf.cs`

- **Peso por fase** (`PesoDe`, `Peso`): a metade da anca e a metade do peito ficam em alturas próprias.
- **Cerco:** passada baixa e lateral, com os pares cruzando. O peito fica 1 px abaixo da anca e a cabeça na altura do peito.
- **Aviso do bote:** o peso recua sobre os jarretes (as traseiras dobram e o pé fica deitado) até a mira travar. As
  dianteiras ficam retas e plantadas, as orelhas para trás e a cauda reta.
- **Salto:** o corpo se alonga 6 px, as dianteiras vão à frente e as traseiras atrás. A partir de 75 % do salto
  (`AterrissagemBote`), as dianteiras descem.
- **Aterrissagem:** as dianteiras recebem o peso (peito 2 px abaixo, quadril acima), a cabeça fica baixa e a boca ofegante.
  Isso revela a abertura.
- **Fileiras de pixels:** cada retângulo arredonda as bordas, não o tamanho (`Encaixe`). Virado para a esquerda ou para a
  direita, e em qualquer fase do balanço, a mesma fileira tem os mesmos pixels. Cervo e falcão usam o mesmo encaixe.
- **Alfa sem depender da cor** (`Ombros`): a crista da juba quebra o contorno acima do pescoço e o peito fundo pende abaixo
  da barriga, então ele se reconhece pela silhueta. O vermelho do esforço (ferrugem no Alfa, carmesim no Carmesim) aparece
  nos jarretes no aviso, no peito no salto e nas dianteiras na aterrissagem.

### Falcão: `src/Elements/Fauna/FalcaoArt.cs`, `src/Creatures/Hawk.cs`, `src/Creatures/HawkBrain.cs`

- **Voo circular:** envergadura inteira (antes eram 75 %), com uma borda clara na frente de cada asa para ler sobre chão
  escuro.
- **Preparo do mergulho** (`Voo`, `Envergadura`): o corpo fica ao longo da linha do mergulho. Visto de cima, ele segue a
  direção mais próxima entre direita, esquerda, cima e baixo (`Rumo`, `Eixo`). As asas ficam **rígidas e retas** e se
  recolhem até 60 % ao longo do aviso. A cauda fecha.
- **Mergulho** (`Mergulho`): os pulsos ficam recolhidos e aparecem como o nó da asa dobrada. Nos últimos 20 %
  (`GarrasDesde`) os pés vão à frente com as garras abertas.
- **Pouso** (`Pousado`): nos primeiros 0,18 s (`PousoContato`) só os pés tocam, abertos, com as asas ainda dobradas. Em
  0,27 s (`PousoAbrir`) as asas abrem niveladas para equilibrar e depois sobem.
- **Sombra × altura** (`Sombra`): a distância entre ave e sombra é a altura. No alto, a sombra tem 70 % do tamanho
  (`SombraMinima`) e 75 % da força (`SombraFraca`). Perto do chão, fica inteira e escura. A forma acompanha as asas:
  aberta no voo, flecha no mergulho. Uma borda clara fraca (`SombraBorda`) mantém a sombra visível na lama e no chão escuro.

## 4. Laboratório e Galeria

**Laboratório:** foi conferido no código e não precisou de mudança.

- O primeiro acesso e "Limpar laboratório" abrem um gerador vazio, sem nenhuma *feature*.
- "Manada de cervos", "Alcateia" e "Falcão" carimbam só a *feature* escolhida.
- Trocar ou limpar o cenário **recria a cena inteira** (`ChangeSceneToNode`) e apaga o save de teste antes de começar.
  Com isso, alvo travado (`Focused`, `TargetMarker`), rastros (`FreshTracks`, as marcas do mergulho em `World.Objects`),
  carcaças, bandos e ataques em andamento (o estado de cada cérebro) somem junto com a cena antiga.
- Os únicos estados estáticos (`GroupCache` e as fogueiras de `SceneLight`) se renovam a cada passo, conforme a árvore de
  cenas.

**Galeria:**

- Cervos, lobos e falcões usam uma grade (`PoseGrid`). Cada coluna tem a largura do desenho mais largo, medida pela
  `Caixa` da própria arte, ou a do nome, medida na fonte da etiqueta, a que for maior. Assim nada se sobrepõe, mesmo se
  você mudar a forma no JSON. Como a grade garante o espaço, não foi preciso mostrar o nome por proximidade.
- Colunas novas mostram cada instante:
  - **cervo:** foge (impulso e no ar), aviso (mira e travado), abertura e fim;
  - **lobo:** ! mira, ! travado, bote no ar, bote pousa, abertura e fim;
  - **falcão:** asas rígidas, garras abertas, pouso (contato e asas abrem).
- Duas linhas novas servem para conferir orientação: um **Alfa espelhado** e um **falcão com rumo para baixo**.

## 5. A prancha

[2026-12-03-atelier05-prancha.html](2026-12-03-atelier05-prancha.html) tem 122 quadros.

**O que ela mostra:**

- Para cada espécie, o aviso → ataque → recuperação nas variantes e nas duas orientações.
- Cada quadro ampliado (2× a 6×) sobre relva, lama ou chão escuro, de dia, ao entardecer ou à noite.
- Uma faixa **a 1×** sobre relva, chão escuro, ao entardecer e à noite na lama.
- Uma barra de tempo por espécie, com o instante em que a pose muda.

**Como é gerada:** ela não copia os desenhos. O programa `tools/pranchas/encontros` compila os próprios
`LoboArt.cs`, `CervoArt.cs`, `FalcaoArt.cs` e `AmeacaArt.cs` com um substituto mínimo do Godot que grava cada retângulo.
Os tempos e as formas vêm dos JSON. O chão vem do `ChunkGround.cs` e o tom da hora vem do `plains_ambient.json`.

**Para atualizar** depois de editar um desenho ou um número: `dotnet run --project tools/pranchas/encontros`.

## 6. Onde editar cada animal

| O quê | Onde |
|---|---|
| Lobo: peso por fase (cerco, aviso, salto, aterrissagem) | `LoboArt.PesoDe`; o pouso do salto em `AterrissagemBote` |
| Lobo: pernas de cada fase, cauda, cabeça | `LoboArt.Pernas`, `Cauda`, `Cabeca` |
| Alfa: juba, peito fundo, vermelho do esforço | `LoboArt.Ombros`, `PigmentoAlfa`, `Esforco` |
| Lobo: tamanhos | `plains_lobo.json` → `shape` |
| Cervo: passadas da fuga e da investida | `CervoArt.PassadaEm`, `SaltosPorSegundo`, o caso `Correndo` em `Pernas` |
| Cervo: pastar, alerta, aviso antes e depois da trava | `CervoArt.Cabeca`, `Pernas`, `Travado`; a cor do capim em `Capim` |
| Cervo: galhada e inclinação pela direção | `CervoArt.Galhada` |
| Cervo de Cristal: onde nasce o cristal, cores | `CristalDesde`, `CristalSolido`, `CristalBorda`, `Ki`, `KiNucleo` |
| Cervo: tamanhos | `plains_cervo.json` → `shape` |
| Falcão: voo e aviso (asa rígida) | `FalcaoArt.Voo`, `Envergadura` |
| Falcão: mergulho e garras | `FalcaoArt.Mergulho`, `GarrasDesde` |
| Falcão: pouso | `FalcaoArt.Pousado`, `PousoContato`, `PousoAbrir` |
| Falcão: sombra | `FalcaoArt.Sombra`, `SombraCor`, `SombraBorda`, `SombraMinima`, `SombraFraca` |
| Falcão: tamanhos | `plains_falcao.json` → `shape` |
| Tempos de cada fase (aviso, salto, abertura) | `plains_lobo.json`, `plains_cervo.json`, `plains_falcao.json` (não mudaram) |

## 7. Como encontrar e o que conferir

| Espécie | Na campanha | Na Galeria / laboratório | A 1× | À noite | Espelhado |
|---|---|---|---|---|---|
| Cervo | Bosque do Orvalho; o Cristal aparece ao entardecer se você ficar parado | Galeria → CERVOS; Cenário de teste → Manada de cervos | focinho no capim, chão sob a barriga no salto, galhada travada | o osso e o cristal da galhada com contorno | cascos e galhada iguais dos dois lados |
| Lobo | Encosta Cinzenta, ao entardecer e à noite | Galeria → LOBOS (linha "Alfa espelhado"); Cenário de teste → Alcateia | anca baixa no aviso, corpo longo no salto, peito baixo na aterrissagem | Alfa pela crista e pelo peito, sem cor | fileiras de pixels idênticas virado para os dois lados |
| Falcão | territórios de caça de dia, em campo aberto | Galeria → FALCÕES (linha "rumo para baixo"); Cenário de teste → Falcão | envergadura no voo, asas rígidas no aviso, pés no pouso | — (ele dorme) | corpo ao longo do rumo para cima e para baixo |

## 8. O que ainda precisa ser visto ao vivo

- **Lobo:**
  - a passagem cerco → aviso enquanto ele ainda gira para você e depois trava;
  - o salto completo até as dianteiras descerem;
  - a abertura que se alonga depois de um aparo;
  - a troca de lado no meio do cerco (a pose usa a última direção horizontal).
- **Cervo:**
  - a fuga da manada em movimento (as três passadas a 2,2 saltos por segundo);
  - o aviso do macho quando você está acima ou abaixo dele (a galhada inclinada);
  - a investida até o fim e a boca fechando no fim da abertura;
  - o Cervo de Cristal ao entardecer na escala da Planície.
- **Falcão:**
  - o corpo virando para a linha do mergulho durante o guincho;
  - a troca de eixo do corpo durante o voo circular (direita, baixo, esquerda, cima);
  - as garras no fim do mergulho;
  - o toque dos pés e a abertura das asas no tempo real;
  - a sombra encolhendo na subida sobre relva, lama e chão escuro.
- **Galeria:** a grade com a fonte real do jogo (larguras medidas na `ThemeDB.FallbackFont`) e a altura total da área de
  testes com as linhas novas.

## Testes

Implementado. Testes aguardam solicitação do criador. Nenhum protocolo foi rodado, e o jogo e o Painel não foram abertos.

**Compilação do jogo (`dotnet build`):**

- A primeira tentativa da compilação final acusou 16 erros, todos de uma única causa: uma quebra de linha literal dentro
  de `Split('\n')` em `PlainsGame.TestMap.cs`. Corrigi e a segunda tentativa deu **0 erros**.
- Ao revisar a prancha, ajustei quatro desenhos: o pescoço do cervo ao pastar, o tamanho e a força da sombra do falcão no
  alto, a abertura das asas no pouso e o recuo do lobo sobre os jarretes. Depois compilei mais uma vez, com **0 erros**.
- Os 4 avisos estão em arquivos que esta entrega não toca (`Inspecao.cs`, `InventarioCheck.cs`, `Player.cs`,
  `TechCheck.cs`).

**Gerador da prancha:** compilou depois de duas correções (um `--` dentro de um comentário XML e um argumento que faltava).

Os itens para conferir estão em [testes-pendentes.md](../tasks/testes-pendentes.md), seção "Atelier 05".
