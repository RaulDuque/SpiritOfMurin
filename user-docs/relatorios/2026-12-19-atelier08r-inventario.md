# 08R · Inventário de recuperação

> **Atualização 08R** · As definições e pesos abaixo continuam intactos. Na campanha as dez silhuetas de teste entram por empréstimo apenas nos pinheiros e salgueiros comuns. A seleção usa o hash visual 1808 módulo 18, índices 0–4 em cada família. O índice 5 reserva Dois Cumes inteiro para pinheiro comum em BushGrass. A trilha e o entorno da vila ficam excluídos. As paletas são adaptadas em cópias compartilhadas. O atlas ValeFlora traz dez motivos e CaisGarden acrescenta a matriz ornamental de 23 linhas. [Relatório da implementação](2026-12-19-atelier08r-implementacao.md).

A prancha reúne matrizes do bosque, catálogo de PNGs com caminhos do repositório e estudos inéditos. Arquivos em user-docs/assets são referências. Os caminhos em src e assets/data determinam disponibilidade. As linhas abaixo separam origem de uso.

|Origem e marco|Material e arquivo|Campanha, Galeria e reaproveitamento|
|---|---|---|
|8e71ee4, ace82af|src/Elements/Flora, PinheiroArt e SalgueiroArt|Bases históricas. Conservar as ramificações especiais e evitar restaurar arquivos inteiros sobre arte recente.|
|82ffcbc, cfb1eee|user-docs/assets/protagonista/player/gpt/flora/Arvores-Murim e src/Elements/Flora/BosqueModelos.cs|Primeiro conjunto inicialmente em mapa dedicado e depois integrado. Preservar espaços negativos, fibras e raízes. Elegibilidade abaixo.|
|3a02a91, b679f0a|Dez-Arvores, ArvoreDoBosqueDezArt e partes de Dois Cumes|Segundo grupo consultável em Galeria. Usar matrizes como referências visuais, sem remover so_teste. Dois Cumes já possui versões alta e baixa.|
|9b7219b, 90ffcb5, 598d025|NaturezaRaster.cs e PNGs do catálogo|Comparação legítima na campanha e nas prévias que respeitam o seletor. Repetição de atlas pode ocultar variedade. Conservar como referência independente.|
|ae7d023, c3bb792, 64682d4|FloraCodigo.cs, NaturezaViva.cs, BosqueDesenho.cs|Padrão artístico C. Reutilizar volumes e visibilidade por camada. A comparação entre 64682d4 e main em src/Elements/Flora mostra só ajuste em NaturezaRaster.Rachaduras do 09, sem supressão em massa.|
|67b2ae7, 62fb04e|ChunkGround.Relva, Bordas, Bake e Riacho|Ruído contínuo e composição por blocos. Aproveitar coordenadas mundiais e separar movimento. Prévia de um elemento não reproduz essa combinação.|
|6353232, 08ac1f0, c90c527|Proteções de sombras, recuperação e auditoria pós-OpenBot|Reutilizar correções de validade. Não há evidência suficiente para atribuir o perfil false a um autor.|
|236c712, 8f62493|RochasCodigo, trilha e viajantes|Reutilizar oclusão local, desgaste e marcas de passagem. Não substituir os 36 desenhos minerais nem mexer nos 24 arquivos de distribuição.|

## Continuidade entre ateliês

O Espadachim B de 48 px do 07 é a régua. O 08 fornece a Natureza C. O 09 fixa a leitura das jazidas e o 10, o espaço de circulação. A prancha reaproveita estudos anteriores do herói, vegetação, afloramento, via, Juca, lobo e cervo. Para 11A e 11B preservar leitura das silhuetas em sombra. Para [11C](2026-12-17-atelier11c-coelhos-raposas.html) reservar clareiras junto às tocas. Para [11D](2026-12-17-atelier11d-aves.html) reservar água aberta e contraste de esteiras. Estudos de 11E permanecem na branch de répteis. Nenhuma proposta ornamental do herbário 08R passa a existir na campanha ou Galeria pela publicação deste catálogo.

## Material privado e rastreabilidade

76 anexos locais preservados em .git/recuperacao-anexos-08ac1f0. Triagem por assinatura e termos encontrou 49 PNGs e 14 arquivos iniciados por diff. Há alterações recuperáveis de ChunkGround.Bake e Bordas e duas versões de patches de ArbustoArt, PinheiroArt e RochasCodigo. Buscar detalhes isolados de volume e transição somente após comparar com ae7d023 e 236c712. Não reaplicar lotes sobre a main. A triagem não equivale à inspeção manual integral de cada anexo. Nenhuma mídia privada integra a entrega.

## Catálogo por definição

Em assets/data/elements/arvores, arquivo sem extensão .json. Commit indica a última alteração na base auditada. Galeria inclui todas as definições por Elements.All, sujeitas às escolhas de desenho. Pesos não são probabilidades finais. Preservar as elegíveis e estudar empréstimo apenas visual das restritas.

|Arquivo|Nome|Desenho|Campanha|Pesos por habitat|Commit|
|---|---|---|---|---|---|
|pinheiro|Pinheiro|pinheiro|Elegível|encosta 1.0, grass 1.0, bushes 0.6, bank 0.5|82e1b57|
|pinheiro_agulha_azul|Pinheiro da Agulha Azul|pinheiro_bosque|Elegível|grass 0.2, bushes 0.12, bank 0.1|82e1b57|
|pinheiro_agulha_de_aco|Agulha de Aço|pinheiro_agulha_de_aco|Restrita|grass 1.0, bushes 0.6, bank 0.5|82e1b57|
|pinheiro_cume_alto|Pinheiro do Cume Alto|pinheiro_bosque|Elegível|encosta 0.18, orvalho 0.15, grass 0.12, bushes 0.072, bank 0.06|82e1b57|
|pinheiro_cume_baixo|Pinheiro do Cume Baixo|pinheiro_bosque|Elegível|encosta 0.18, orvalho 0.15, grass 0.12, bushes 0.072, bank 0.06|82e1b57|
|pinheiro_dois_cumes|Pinheiro dos Dois Cumes|pinheiro_bosque|Restrita|encosta 0.3, orvalho 0.25, grass 0.2, bushes 0.12, bank 0.1|82e1b57|
|pinheiro_escada_da_serra|Escada da Serra|pinheiro_escada_da_serra|Restrita|grass 1.0, bushes 0.6, bank 0.5|82e1b57|
|pinheiro_irmaos_da_geada|Irmãos da Geada|pinheiro_irmaos_da_geada|Restrita|grass 1.0, bushes 0.6, bank 0.5|82e1b57|
|pinheiro_leque_do_penhasco|Leque do Penhasco|pinheiro_leque_do_penhasco|Restrita|grass 1.0, bushes 0.6, bank 0.5|82e1b57|
|pinheiro_primeira_neve|Pinheiro da Primeira Neve|pinheiro_bosque|Elegível||f4ccf41|
|pinheiro_serra_alta|Pinheiro da Serra Alta|pinheiro_bosque|Elegível|encosta 0.5, grass 0.2, bushes 0.12, bank 0.1|82e1b57|
|pinheiro_touca_de_neve|Touca de Neve|pinheiro_touca_de_neve|Restrita|grass 1.0, bushes 0.6, bank 0.5|82e1b57|
|pinheiro_vento_leste|Pinheiro do Vento Leste|pinheiro_bosque|Elegível|orvalho 0.3, grass 0.2, bushes 0.12, bank 0.1|82e1b57|
|salgueiro|Salgueiro de margem|salgueiro|Elegível|bank 1.5, grass 0.15|82e1b57|
|salgueiro_anciaos|Salgueiro dos Anciãos|salgueiro_bosque|Elegível|bank 0.3, grass 0.03|82e1b57|
|salgueiro_arco_verde|Salgueiro do Arco Verde|salgueiro_bosque|Elegível|orvalho 1.0, bank 0.3, grass 0.03|82e1b57|
|salgueiro_broto_da_fonte|Broto da Fonte|salgueiro_broto_da_fonte|Restrita|bank 1.5, grass 0.15|82e1b57|
|salgueiro_guardiao_oco|Guardião Oco|salgueiro_guardiao_oco|Restrita|bank 1.5, grass 0.15|82e1b57|
|salgueiro_lanterna_de_primavera|Lanterna de Primavera|salgueiro_lanterna_de_primavera|Restrita|bank 1.5, grass 0.15|82e1b57|
|salgueiro_lua_rosa|Salgueiro da Lua Rosa|salgueiro_bosque|Elegível||f4ccf41|
|salgueiro_nascente|Salgueiro da Nascente|salgueiro_bosque|Elegível|orvalho 0.8, bank 0.3, grass 0.03|82e1b57|
|salgueiro_ponte_do_rio|Ponte do Rio|salgueiro_ponte_do_rio|Restrita|bank 1.5, grass 0.15|82e1b57|
|salgueiro_remanso|Salgueiro do Remanso|salgueiro_bosque|Elegível|orvalho 0.8, bank 0.3, grass 0.03|82e1b57|
|salgueiro_veu_de_jade|Véu de Jade|salgueiro_veu_de_jade|Restrita|bank 1.5, grass 0.15|82e1b57|

[Prancha](2026-12-19-atelier08r.html) · [Auditoria](2026-12-19-atelier08r-flora.md) · [Decisões](2026-12-19-atelier08r-decisoes.md)
