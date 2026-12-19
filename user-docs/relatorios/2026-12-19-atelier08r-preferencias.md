# 08R · Qual natureza aparece ao jogar?

> **Atualização 08R** · Registro histórico anterior à implementação. A decisão 01B já substituiu a restauração de PNG por Código em Nova jornada e Continuar. Shift+F4 e pausa atuam só na sessão. A chave no disco é mantida. [Relatório da implementação](2026-12-19-atelier08r-implementacao.md).

**Diagnóstico de alta confiança para PNG nas capturas com os pinheiros identificáveis.** Em 19/12/2026, a leitura do perfil padrão em user://preferencias.json (modificado às 09h58) mostrou `nature_style_code=false` e `char_style_code=true`. O protagonista em Código pode conviver com árvores e rochas em PNG. Não há registro da sequência de teclas, parâmetros de inicialização ou modo de entrada usado em cada vídeo.

|Entrada|Fonte e fluxo|Efeito|
|---|---|---|
|Instalação ou chave ausente|src/Save/Prefs.cs, Load, linhas 54–58 e inicializadores|Ambos começam em true. Falha de leitura usa padrões. O perfil pode mudar com --prefs.|
|Nova jornada|src/Campaign/CampaignRoot.cs, NewGame, 118–122 e src/Player/Visual/EstiloPersonagens.cs, EstiloNatureza.IniciarJornada|Inicia Código em memória. O false antigo continua no disco.|
|Continuar, inclusive save antigo|CampaignRoot.cs, trecho a partir de 128, nova false|Relê a escolha global. Pode voltar a PNG mesmo após iniciar em Código.|
|F4 e Shift+F4|EstiloTeclas e src/Game/GamePanels.cs, 61–62 e 128–129|F4 troca personagens. Shift+F4 ou opção de natureza na pausa alterna o ambiente, grava e notifica Mudou.|
|Streaming|src/Plains/PlainsWorld.cs, MakeWorldElement e src/Elements/WorldElement.cs, _EnterTree e _ExitTree|Trabalho do recurso vem do mundo. Desenho consulta o estilo e reage a Mudou por QueueRedraw. Nenhuma regravação da preferência encontrada.|

Histórico relevante em 9b7219b, 598d025, f6104fe e 64682d4. A distinção entre início e continuação é real. Um cache de textura existente não explica a escolha de ramo pelo desenhista. Em Código a falta temporária de orçamento pode mostrar outra forma procedural durante a geração.

## Contraprova visual e limites

Na captura 6 recortei os limites úteis de Christmas1 (63 × 74) e Christmas2 (48 × 54), ampliei por vizinho mais próximo a 2× e comparei pixels opacos (alfa > 240) por correlação de Pearson da média RGB, buscando o melhor alinhamento local em ±6 px. Obtive 0,831 em (676,285) com sobreposição inferior e 0,978 em (504,263). A semelhança geométrica reforça a pista do perfil. Correlação não é probabilidade. A imagem 4 também mostra copa opaca. Não há como atestar o modo de cada objeto isolado sem registro da sessão.

Localmente SpiritOfMurin.dll em .godot/mono/temp/bin/Debug é de 17/12 às 16h02min13s, anterior ao horário do commit c5191cd às 16h06min57s. O identificador RSDS aparece no PDB e os 455 hashes SHA-256 dos fontes C# de src foram encontrados nos símbolos. A versão local de Godot indica 4.7.2 stable mono. Não encontrei exportação *Murin*.exe no projeto. Isso reduz a suspeita de fontes desatualizados nessa DLL, sem identificar qual binário foi aberto.

## Proposta 01B · Padrão definitivo por jornada

Resolver Código ao entrar por Nova ou Continuar, independentemente do booleano antigo e da idade do save. O menu deve indicar “Natureza Viva · Código” ou “PNG · nesta sessão”. Shift+F4 e pausa devem mudar só a escolha de execução e emitir Mudou uma vez. Manter a escolha até sair da jornada, inclusive em troca de blocos, interiores e recarga interna. Na volta pelo menu iniciar em Código. Preservar a chave antiga, inclusive quando outra opção salvar o perfil. Nenhuma migração de saves, nenhuma mudança de F4.

A mantém o fluxo vigente com a divergência observada. C permite lembrar PNG mediante nova escolha explícita e versionada, com custo de interface e persistência. Um false legado sozinho não informa intenção atual. **Nenhuma preferência foi alterada.**

[Prancha](2026-12-19-atelier08r.html) · [Auditoria](2026-12-19-atelier08r-flora.md) · [Decisões](2026-12-19-atelier08r-decisoes.md)
