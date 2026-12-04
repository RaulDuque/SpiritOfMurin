# Atelier 06: integridade da jornada

*2026-12-03. Pedido: `promptgpt/atelier/06-integridade-da-jornada.md`. Feito numa cópia separada
(`D:/Progr/SpiritOfMurin-atelier06`, branch `atelier/integridade-jornada`, a partir da `origin/main` 253da6b). Suas edições
locais na pasta principal não foram tocadas.*

**Situação:** implementado e compilado (`dotnet build`, 0 erros). Testes aguardam solicitação do criador. Não rodei o jogo,
os testes, as simulações de falha nem o Painel. O roteiro de falhas está em
[testes-pendentes.md](../tasks/testes-pendentes.md) → "Atelier 06".

## 1. O que cada ação lê, grava ou apaga (antes da mudança)

Conferido no código. `SavePath` vale `user://jornada_planicie.json`, a menos que seja trocado por `--save=<caminho>` na
linha de comando, pelo laboratório ou pela galeria (`user://teste_mapa.json`), ou por um teste.

| Ação | Lê | Grava | Apaga | Quem recebia a falha |
|---|---|---|---|---|
| Meditar na Planície (`PlainsGame.Meditate`) | — | `SavePath` | — | um aviso na tela, com uma frase genérica |
| Meditar no Vale (`ValeGame.Meditate`) | — | `SavePath` | — | um aviso na tela, com uma frase genérica |
| Fim do prólogo (`SeniorFinale` → `ValeGame.WritePhase`) | — | `SavePath` | — | ninguém: o resultado só ficava em `SeniorFinale.Saved` |
| Despertar na Planície (`PlainsGame.Begin`, depois do prólogo) | — | `SavePath` | — | ninguém: o resultado era ignorado |
| Desmaiar na Planície | — | nada (volta a `Spot`, o estado fica na memória) | — | — |
| Desmaiar no Vale (`RespawnPlayer`) | — | nada | — | — |
| Sair do jogo (`GamePanels`, `DisplayManager`) | — | só os controles e as preferências (`user://preferencias.json`), nunca a jornada | — | — |
| Continuar (`CampaignRoot._Ready`; `PlainsGame._Ready` quando roda sozinha) | `SavePath` | — | — | a frase "danificada" no título |
| Novo jogo confirmado (`"erase"` nos dois títulos) | — | — | **só o principal** | — |
| Laboratório, galeria, trocar ou limpar o cenário (`PlainsGame._Ready` com `TestMap`) | — | o próprio `teste_mapa.json`, quando você medita lá | `teste_mapa.json` a cada cena nova | — |
| Testes (`tests/integration/*Check.cs`) | cada um usa o próprio caminho (`teste_*.json`, `ExpectPath`, fixtures em `res://`) | o mesmo | o mesmo | o próprio teste |

O risco que havia: `SaveGame.Write` abria o principal com `ModeFlags.Write` e o truncava logo no início. Se o processo
caísse, faltasse espaço ou a escrita falhasse no meio, a jornada válida já tinha sido apagada. Na abertura seguinte, o
Continuar via um arquivo danificado e não havia cópia para recuperar.

## 2. A ordem das operações agora (`SaveGame.Save`)

1. O pedido recebe um **número de ordem** assim que é feito (um contador que só cresce).
2. Entra numa trava por processo. Se um pedido **mais novo** para o mesmo arquivo já foi gravado, este termina como
   `Superseded`. Nada é escrito e o progresso mais novo fica.
3. Remove os temporários **desta jornada** com mais de 10 minutos, que sobram quando uma gravação é interrompida.
4. Grava o candidato num **temporário exclusivo na mesma pasta**, `<arquivo>.tmp-<pid>-<ordem>-<aleatório>`. O arquivo é
   criado com `FileMode.CreateNew`, que falha se o nome já existir, e com `FileShare.None`. Depois disso,
   `Flush(flushToDisk: true)` e **fechamento**.
5. **Relê** o temporário e compara com o texto gerado. Em seguida o carrega por `SaveGame.FromJson`, o mesmo carregador do
   Continuar, que aplica `KiMigration` e as migrações de formato. Se o texto diferir ou não carregar, o temporário é
   apagado e o resultado é `VerifyFailed`.
6. **Substitui o principal:**
   - Se o principal existe e é válido: `File.Replace(tmp, principal, principal + ".anterior")`. O principal antigo vira a
     **cópia anterior**. No Windows isso usa `ReplaceFile`; no Linux, o .NET faz um link do principal como cópia anterior
     e depois renomeia o temporário.
   - Se o principal não existe (primeira gravação) ou está danificado: `File.Move(tmp, principal, overwrite: true)`, uma
     renomeação no mesmo volume. A cópia anterior **fica como estava**: um arquivo danificado nunca vira a cópia anterior.
   - Uma recusa (antivírus ou indexador segurando o arquivo) é tentada de novo até 3 vezes, com 60 e 120 ms de espera.
     Depois disso o resultado é `ReplaceFailed`.
7. Anota o número de ordem como o último gravado neste arquivo e retorna `Ok`.

Qualquer falha apaga o temporário e devolve uma mensagem curta. O principal e a cópia anterior ficam intactos.

| Resultado | Mensagem curta (vai para o aviso) |
|---|---|
| `NoSpace` (Windows 39/112, Linux ENOSPC 28) | "sem espaço no disco" |
| `WriteFailed` | "não foi possível escrever o arquivo" |
| `VerifyFailed` | "o arquivo gravado não conferiu" |
| `ReplaceFailed` | "não foi possível substituir a jornada anterior" |

**Quem recebe a falha agora:**
- **Meditação (Planície e Vale):** "A meditação não foi gravada: <motivo>. A jornada anterior continua salva."
- **Despertar:** "O despertar não foi gravado: <motivo>. Medite numa esteira para gravar."
- **Fim do prólogo:** "O fim do prólogo não foi gravado: <motivo>."

"Meditação gravada" só aparece depois do passo 7.

`SaveGame.Write(path, d)` continua existindo e devolve `bool`, verdadeiro quando o resultado é `Ok` ou `Superseded`.
Assim os testes e quem chamava antes não mudam.

### Política da cópia anterior

Existe **uma por jornada** (`jornada_planicie.json.anterior`). Ela é sempre **o último principal válido que uma gravação
bem-sucedida substituiu**, isto é, a meditação anterior à mais recente. Um principal danificado nunca entra nela. Ler não a
altera. Ela só some quando você confirma um Novo jogo.

## 3. Continuar (`SaveGame.Load`)

1. Se o principal é válido, o Continuar o usa, sem mensagem.
2. Se o principal está ausente ou danificado e a cópia anterior é válida, o Continuar retoma a cópia anterior.
   - O título mostra uma linha curta: "A jornada salva estava danificada. Continuar retoma a cópia anterior." (ou "não foi
     encontrada").
   - A linha do Continuar ganha "· cópia anterior".
3. Se nenhuma das duas pode ser lida, o título diz "A jornada salva e a cópia anterior não puderam ser lidas. Começar outra
   jornada é escolha sua." Nada é apagado. O Novo jogo pede confirmação também nesse caso.
4. Se não há arquivo nenhum, aparece o título normal.

**A cópia recuperável é preservada durante a restauração.** Ler não move nem apaga nada. Na primeira meditação depois de
retomar a cópia anterior, o principal danificado ou ausente é trocado por renomeação (passo 6), e a cópia anterior
continua lá. Só a meditação seguinte, já com um principal válido, a substitui.

`SaveGame.Read` continua lendo **só o principal**, como antes, porque os testes dependem disso. O Continuar dos dois
títulos passou a usar `Load`.

## 4. Campanha e laboratório

- O laboratório e a galeria usam o próprio arquivo, `user://teste_mapa.json`. Cada cena de teste começa com
  `SaveGame.Erase(TestMapSave)`, que agora apaga o principal, a cópia anterior e os temporários **desse** arquivo. A busca
  pelos temporários usa o nome do arquivo como prefixo, então `jornada_planicie.json` nunca entra. Trocar ou limpar o
  cenário cria uma cena `TestMap` nova e passa pelo mesmo `Erase`.
- Novo jogo confirmado: `SaveGame.Erase(SavePath)` apaga o principal, a `.anterior` e os `.tmp-*` da jornada. Um
  personagem apagado de propósito não volta pela cópia anterior. A confirmação diz "A jornada salva e a cópia anterior
  serão apagadas."
- Sair continua sem gravar a jornada. O que vale é a última meditação, como antes.

## 5. Compatibilidade: os quatro exemplos

O formato não mudou: `SaveData.CurrentFormat = 3`, os mesmos campos e o mesmo JSON. Os migradores também ficaram iguais: o
formato 1 passa a 3 com a região "planicie", o formato 2 passa a 3, e Qi passa a Ki por `KiMigration`. O candidato é
validado por esse mesmo caminho. A cópia anterior é um JSON do mesmo formato e é lida pelo mesmo `FromJson`.

| Exemplo | Onde está no save | Quem grava / restaura |
|---|---|---|
| Passo Longo em 149/150 | `TechPractice["dash"] = 149` | `PlainsGame.Mastery.SnapshotMastery` / restauração em `Begin` |
| Fragmento de Ki recolhido | o id do Fragmento em `Collected` | `World.State.Snapshot` / `IsCollected` → `Stats.BonusMaxKi` |
| Ferramenta meio gasta | `Units` (`ItemUnit`: `Dur`, `Max`, `Orig`, `Repairs`), `HandUnit`, `UnitSeq` | `PlainsGame.Snapshot` / `RestoreUnits` |
| Jazida minerada pela metade | `Worked[<id do lugar>]` | `World.State.WorkSnapshot` / `RestoreWork` |

Tudo isso só vai para o disco **quando você medita** (ou no despertar). Entre duas meditações, o progresso fica na memória.
Suponha a meditação A com Passo Longo em 140, sem o Fragmento, a ferramenta em 30/40 e a jazida em 0, e depois a meditação
B com 149/150, o Fragmento recolhido, a ferramenta em 18/40 e a jazida pela metade. Se a gravação de B for interrompida:

| Momento da interrupção | Principal | Cópia anterior | O que o Continuar retoma |
|---|---|---|---|
| Antes da substituição (passos 4–5: escrevendo, relendo, validando) | A, intacto | a meditação antes de A | **A**: 140, sem Fragmento, 30/40, jazida inteira. B se perde e o jogador repete a partir de A. |
| Durante a substituição (Linux: entre o link e a renomeação) | A | A | **A** |
| Depois da substituição | B | A | **B**: 149/150, Fragmento recolhido (Ki máximo com o bônus), 18/40, jazida pela metade |
| Depois, com o principal B danificado mais tarde | B danificado | A | **A**, pela cópia anterior, com a mensagem curta |

Nenhum dos quatro fica com um valor misturado (parte de A e parte de B). A jornada inteira é um arquivo só, e a troca é
atômica.

## 6. Sequências esperadas

- **Primeira gravação:** não há principal. O temporário é escrito, conferido e renomeado para o principal. Não há cópia
  anterior até a segunda meditação.
- **Sem espaço:** a criação ou a escrita do temporário falha com ENOSPC (Linux) ou 112/39 (Windows). O temporário parcial
  é apagado, o principal e a cópia anterior ficam intactos, e aparece o aviso "…sem espaço no disco. A jornada anterior
  continua salva." Se o espaço acabar na substituição, o resultado é o mesmo.
- **Processo encerrado durante a gravação:** sobra um `.tmp-*`, o principal continua A e o Continuar retoma A. O
  temporário é removido na próxima gravação depois de 10 minutos, ou num Novo jogo confirmado.
- **Versão antiga já existente:** o principal válido vira a `.anterior` (a antiga `.anterior` é substituída) e o novo
  ocupa o lugar. Se o principal estiver danificado, ele é sobrescrito e a `.anterior` boa continua.
- **Falha na substituição:** três tentativas e depois "não foi possível substituir a jornada anterior". O temporário é
  apagado e o principal e a cópia anterior ficam intactos.
- **Dois pedidos próximos:** a trava os executa um de cada vez. Se o pedido 1 for feito antes do pedido 2 mas chegar à
  trava depois de o 2 já ter sido gravado, o 1 termina como `Superseded` e não escreve nada. Uma gravação mais antiga que
  termina por último não sobrescreve progresso mais recente. Hoje o jogo grava na thread principal, então isso protege
  chamadas futuras em segundo plano. Duas instâncias do jogo no mesmo arquivo continuam sem proteção (fica para conferir).

## 7. O que ainda precisa ser conferido em Windows e Linux

- **Windows:**
  - `File.Replace` com o arquivo aberto por antivírus ou indexador: as três tentativas bastam?
  - Pasta `user://` com OneDrive ou acesso controlado a pastas.
  - Os códigos 112 e 39 aparecem num pen drive cheio?
- **Linux:**
  - `File.Replace` faz link e rename. Em sistemas sem hard link (FAT/exFAT montado, alguns FUSE), o .NET copia o principal
    para a cópia anterior em vez de criar o link. Conferir que isso funciona no `user://`
    (`~/.local/share/godot/app_userdata/...`) e num pen drive.
  - ENOSPC (28) sobe como `IOException` com `HResult & 0xFFFF == 28`?
  - O `fsync` da pasta depois do rename não é feito. Numa queda de energia (não um encerramento do processo), o rename pode
    não ter chegado ao disco. Nesse caso a jornada volta para A, que ainda é consistente.
- **Os dois:**
  - Duas instâncias do jogo abertas ao mesmo tempo.
  - Temporários antigos sumindo depois de 10 minutos.
  - O laboratório nunca tocar em `jornada_planicie.json*`.

## 8. Arquivos alterados

| Arquivo | Mudança |
|---|---|
| `src/Save/SaveGame.cs` | `Save` atômico (temporário exclusivo, releitura e validação, substituição com cópia anterior), `SaveOutcome`/`SaveResult`, `Load` com recuperação, `LoadResult`, `Erase` do conjunto, `BackupPath`; `Write`/`Read`/`ToJson`/`FromJson` compatíveis |
| `src/Campaign/CampaignRoot.cs` | o título usa `Load`, mostra a recuperação e pede confirmação também com a jornada danificada |
| `src/Plains/PlainsGame.cs` | `Load` no título independente; aviso com o motivo na meditação e no despertar; confirmação com a jornada danificada |
| `src/Vale/ValeGame.cs` | aviso com o motivo na meditação e no fim do prólogo |

## 9. Lista para você conferir

- [ ] Meditar, fechar e Continuar: volta à esteira, e aparecem `jornada_planicie.json` e, depois da segunda meditação,
      `jornada_planicie.json.anterior` em `%APPDATA%/Godot/app_userdata/SpiritOfMurin/`.
- [ ] Numa jornada descartável, danificar o principal: o título oferece a cópia anterior com a mensagem curta.
- [ ] Danificar os dois arquivos: o título explica, nada é apagado, e o Novo jogo pede confirmação.
- [ ] Novo jogo confirmado: somem o principal, a `.anterior` e os `.tmp-*`, e o Continuar não aparece mais.
- [ ] Laboratório: abrir, meditar, trocar e limpar o cenário. Só `teste_mapa.json*` muda.
- [ ] Os quatro exemplos voltam como estavam na última meditação.
