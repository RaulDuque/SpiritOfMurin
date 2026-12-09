# 00 · Registro de IDs canônicos (Sprint 2)

> **Status:** proposta do Diretor Criativo, **provisória até o criador aprovar**. Nada aqui existe no jogo. Nenhum documento do pacote foi alterado por este registro.
> **Origem:** nomes e fatos vêm dos 6 documentos desta pasta. Os IDs em `snake_case` são novos: os documentos só tinham códigos curtos (T01–T08, M01–M06, B01–B12, F01–F08, E-T0x, F-T0x, `enc_e*`).

## Regras de ID

- `snake_case`, ASCII, sem acento. Prefixo por tipo: `serra_`, `pantano_`, `costa_`, `mina_`, `tumba_`, `cidade_`, `bau_`, `estela_`, `tec_`, `cap_`, `ctr_`, `quadro_`.
- **Depois de publicado no save, o ID nunca muda.** O nome de exibição pode mudar.
- Quando os documentos discordam do nome de exibição, o ID usa número ou o lugar, não o nome em disputa (ver seção 6).

## 1. Zonas

| ID | Nome de exibição | Pai | Estado |
|---|---|---|---|
| `planicie_verdejante` | Planície Verdejante | — | existe |
| `cais_da_lanterna` | Cais da Lanterna | — | existe |
| `serra_das_nuvens` | Serra das Nuvens | — | proposta |
| `serra_pe_da_serra` | Pé da Serra (faixa 1) | `serra_das_nuvens` | proposta |
| `serra_cinturao_de_neblina` | Cinturão de Neblina (faixa 2) | `serra_das_nuvens` | proposta |
| `serra_cume` | Cume (faixa 3) | `serra_das_nuvens` | proposta |
| `serra_mirante_do_falcao` | Mirante do Falcão | `serra_pe_da_serra` | proposta |
| `serra_cla_penhasco` | Clã da Lâmina do Penhasco | `serra_cinturao_de_neblina` | proposta |
| `serra_templo_dos_sinos` | Templo dos Sinos | `serra_cume` | proposta |
| `serra_cla_c1_base` / `c2_patio_externo` / `c3_discipulos` / `c4_patios_ancioes` / `c5_pico_do_mestre` | As 5 camadas verticais do Clã (vilas §1.1) | `serra_cla_penhasco` | proposta |
| `serra_desfiladeiro_tres_perguntas` | Desfiladeiro das Três Perguntas (E3) | `serra_das_nuvens` | proposta |
| `serra_ponte_de_cordas` | Ponte de cordas (prova de AGI do E3) | `serra_desfiladeiro_tres_perguntas` | **provisório** (elemento citado, sem nome de lugar nos docs) |
| `serra_escadaria_do_templo` | Escada de lajes soltas até o Templo dos Sinos | `serra_templo_dos_sinos` | **provisório** (idem) |
| `pantano_da_nevoa_negra` | Pântano da Névoa Negra | — | proposta |
| `pantano_passarela_dos_afogados` | Passarela dos Afogados | `pantano_da_nevoa_negra` | proposta |
| `pantano_aldeia_afundada` | Aldeia Afundada | `pantano_da_nevoa_negra` | proposta |
| `pantano_aldeia_afundada_telhados` | Telhados e passarelas quebradas da Aldeia Afundada | `pantano_aldeia_afundada` | **provisório** |
| `pantano_lago_do_lotus_negro` | Lago do Lótus Negro | `pantano_da_nevoa_negra` | proposta |
| `pantano_bambuzal_de_suyin` | Bambuzal de Suyin | `pantano_da_nevoa_negra` | proposta |
| `costa_do_mar_interior` | Costa do Mar Interior | — | proposta |
| `costa_farol_da_mare` | Farol da Maré | `costa_do_mar_interior` | proposta |
| `costa_seita_da_mare_oculta` | Seita da Maré Oculta | `costa_do_mar_interior` | proposta |
| `costa_praia_dos_naufragios` | Praia dos Naufrágios | `costa_do_mar_interior` | proposta |
| `costa_escada_da_mare_baixa` | Escada da Maré Baixa (E5, 18 degraus) | `costa_do_mar_interior` | **provisório** |
| `subterraneo` | Subterrâneo (bioma) | — | proposta |
| `mina_caverna` | Caverna de Mineração | `subterraneo` | proposta |
| `mina_n1` | Nível 1 | `mina_caverna` | proposta |
| `mina_n2` | Nível 2 | `mina_caverna` | proposta |
| `mina_n3` | Nível 3 | `mina_caverna` | proposta |
| `mina_entrada_fenda_do_vento` / `mina_entrada_poco_da_forja` / `mina_entrada_poco_dos_sinos` | Três entradas na Serra, uma por POI | `mina_caverna` | proposta (nível de destino em conflito, seção 6) |
| `tumba_mestre_antigo` | Tumba de Mestre Antigo | `subterraneo` | proposta |
| `tumba_anel_silencio` / `tumba_anel_peso` / `tumba_anel_eco` / `tumba_camara_central` | Anéis e câmara do sarcófago | `tumba_mestre_antigo` | proposta |
| `tumba_s1_vestibulo_estelas` / `s2_corredor_reflexos` / `s3_camara_tecnicas` / `s4_sala_guardiao` | As 4 salas jogáveis (vilas §4.1). **Sala 3 é backlog.** | anel correspondente | proposta |
| `tumba_entrada_boca_da_nevoa` | Boca da Névoa (porão da casa maior, Aldeia Afundada → Anel do Silêncio) | `tumba_mestre_antigo` | proposta |
| `tumba_entrada_olho_do_lago` | Olho do Lago (Lago do Lótus Negro → Anel do Eco) | `tumba_mestre_antigo` | proposta |
| `cidade_submersa` | Cidade Submersa | `subterraneo` | **reservado**: o Portão dos Três Ecos e a Câmara do Eco ficam para a próxima entrega (mundo §10.4). Decisão de entrar na Sprint 2: Producer e criador. |
| `cidade_salao_dos_ecos` | Salão dos Ecos | `cidade_submersa` | reservado |

**Sobre a sua proposta `mina_veio_profundo_n1`:** não use. "Veio Profundo" é o nome do nível 2 num documento e "Galeria do Fundo" no outro. IDs finais: `mina_n1`, `mina_n2`, `mina_n3`.

## 2. Baús e tesouros

Tipos: **comum** (sem chave; pista ou atributo), **selado** (chave, ritual ou condição de evento), **de_mestre** (guardado por fundador, mestre ou guardião; marco do bioma). Moedas e itens são os do documento de mundo e continuam propostas (o loot exato está em aberto, mundo §14).

| ID | Zona | Tipo | Conteúdo previsto |
|---|---|---|---|
| `bau_serra_mirante_falcao` | `serra_mirante_do_falcao` | comum | 40 Moedas, Pena de Falcão, Página do Vento (sinos na ordem 2-1-3) |
| `bau_serra_cla_relicario_fundador` | `serra_cla_penhasco` | de_mestre | 80 Moedas, Lâmina de Mithril, Mapa das Veias |
| `bau_serra_templo_relicario_sino` | `serra_templo_dos_sinos` | selado | 60 Moedas, Sino de Vento, Página do Vento II, Chave de Bronze |
| `bau_mina_n1_cache` | `mina_n1` | comum | 40 Moedas, Picareta de Ferro, Mapa das Veias (repetido, seção 6) |
| `bau_mina_n2_camara_alagada` | `mina_n2` | comum | 70 Moedas, Veio-Mãe de Mithril, Página do Veio |
| `bau_mina_n2_pele_cristalina` | `mina_n2` | comum | Pele Cristalina (atalho da Água Pesada, vilas §3.3) |
| `bau_mina_n3_camara_selada` | `mina_n3` | selado | 120 Moedas, Coração de Mithril, Página do Eco (exige Chave de Bronze) |
| `bau_pantano_passarela_bolsa` | `pantano_passarela_dos_afogados` | comum | 30 Moedas, Âmbar de Pântano, Mapa do Juncal |
| `bau_pantano_campanario` | `pantano_aldeia_afundada` | comum | 50 Moedas, Sino de Bronze, Página da Névoa (sala alagada, depende da chuva) |
| `bau_pantano_lago_cavidade` | `pantano_lago_do_lotus_negro` | selado | 70 Moedas, Lótus Negro x3, Anel de Junco, Página da Névoa II |
| `bau_tumba_falso_anel_silencio` | `tumba_anel_silencio` | selado (isca) | cofre falso que pune a pressa |
| `bau_tumba_sarcofago` | `tumba_camara_central` | de_mestre | 120 Moedas, Espada do Mestre, Página do Mestre Antigo, Selo do Mestre (J01) |
| `bau_costa_farol_armario` | `costa_farol_da_mare` | selado | 40 Moedas, Lente de Nácar, Página da Maré (chave sob a tábua da casa do faroleiro) |
| `bau_costa_seita_cofre` | `costa_seita_da_mare_oculta` | de_mestre | 90 Moedas, Lâmina de Nácar, Página da Maré II, Chave de Coral |
| `bau_costa_naufragios_cofre` | `costa_praia_dos_naufragios` | selado | 60 Moedas, Âmbar Marinho x2, Mapa das Correntes (fechadura de maré) |
| `bau_costa_escada_mare_baixa` | `costa_escada_da_mare_baixa` | comum (evento E5) | rolo de bambu selado (F-T07) e Moedas |
| `bau_cidade_torre_do_sino` | `cidade_submersa` | selado (reservado) | 150 Moedas, Sino dos Ecos, Mapa da Cidade, Página dos Ecos |
| `bau_planicie_esconderijo_pele_marcada` | `planicie_verdejante` | comum (evento E2) | Moedas, 1–2 materiais raros, fragmento F-T01 ou F-T02 |

## 3. Técnicas (IDs para o Livro de Técnicas)

Prefixo `tec_` para não colidir com as tarefas de produção T01–T20 nem com os IDs de `combat_techniques.json`. Nomes, escolas e sequências: [documento de técnicas](tecnicas/01-artes-marciais-e-combos-secretos.md) §4 e §7.

| Código | ID | Nome |
|---|---|---|
| T01 | `tec_t01_palma_do_rio_parado` | Palma do Rio Parado |
| T02 | `tec_t02_raiz_que_racha_a_pedra` | Raiz que Racha a Pedra |
| T03 | `tec_t03_fio_contra_o_aparo` | Fio Contra o Aparo |
| T04 | `tec_t04_garca_que_gira` | Garça que Gira |
| T05 | `tec_t05_tres_pegadas_no_junco` | Três Pegadas no Junco |
| T06 | `tec_t06_vento_sem_rastro` | Vento Sem Rastro |
| T07 | `tec_t07_circulo_pequeno_do_ceu` | Círculo Pequeno do Céu |
| T08 | `tec_t08_brasa_do_dantian` | Brasa do Dantian |

## 4. Estelas e pistas

Uma estela raspada pela Ordem do Pó é **estado** da mesma estela (`raspada`), não outro ID. Nunca se aplica a T03, T05 e T08 (roteiro §5.7).

| ID | Código | Zona | Libera |
|---|---|---|---|
| `estela_t01_palma_bambuzal` | E-T01 | `tumba_entrada_boca_da_nevoa` (bambuzal da Boca da Névoa) ⚑ local a confirmar | `tec_t01_palma_do_rio_parado` |
| `estela_t02_raiz` | E-T02 (estela 4 da tumba) | `tumba_s1_vestibulo_estelas` | `tec_t02_raiz_que_racha_a_pedra` |
| `estela_t04_garca` | E-T04 (estela 5 da tumba) | `tumba_s1_vestibulo_estelas` | `tec_t04_garca_que_gira` |
| `estela_t06_vento_suyin` | E-T06 | `pantano_bambuzal_de_suyin` | `tec_t06_vento_sem_rastro` |
| `estela_t07_cultivo_seita` | E-T07 | `costa_seita_da_mare_oculta` (parede; só na maré baixa) | `tec_t07_circulo_pequeno_do_ceu` |
| `pedra_t05_quatro_pegadas` | pedra (não é estela) | `pantano_passarela_dos_afogados` | `tec_t05_tres_pegadas_no_junco` |
| `estela_tumba_01_origem`, `_02_filosofia`, `_03_cisao`, `_06_guardiao`, `_07_heranca` | estelas 1, 2, 3, 6, 7 | `tumba_s1_vestibulo_estelas` | só lore, sem técnica |
| `estela_mae_portao_jianghu` | estela-mãe | Portão de Jianghu (Ato IV) | final do arco |

Sem estela por desenho: **T03** (treino de 5 aparos, mestre M03) e **T08** (só experimentação). **T04** não tem mestre.

## 5. Capítulos e contratos

### Capítulos (roteiro §2.3 e §2.4)

| ID | Nome | Estado |
|---|---|---|
| `arco_marcas_que_ninguem_apagou` | As Marcas que Ninguém Apagou (arco) | proposta |
| `cap_00_prologo_vale` | Prólogo · Vale de Bambus | existe |
| `cap_01_clareira` | Ato I · A Clareira | existe |
| `cap_02_cais_da_lanterna` | Ato II · O Cais da Lanterna | existe + novo |
| `cap_03a_serra` | Ato III-A · Serra das Nuvens e o Clã da Lâmina do Penhasco | proposta |
| `cap_03b_pantano` | Ato III-B · Pântano da Névoa Negra | proposta |
| `cap_03c_costa` | Ato III-C · Costa do Mar Interior e a Seita da Maré Oculta | proposta |
| `cap_03d_subterraneo` | Ato III-D · O Subterrâneo | proposta |
| `cap_04_portao_de_jianghu` | Ato IV · O Portão de Jianghu | proposta |

- Os quatro capítulos 03 são **paralelos**: o jogador escolhe a ordem, e o roteiro prende por conhecimento, nunca por item-chave. `cap_03d_subterraneo` fica melhor depois de ver raspaduras em duas outras regiões.
- `cap_04` abre com pelo menos uma combinação própria nomeada e a leitura de três regiões.
- Fatos de encontro (propostos no roteiro §4): `enc_e1_ajudou`, `enc_e1_poeira_vista`, `enc_e1_ignorado`, `enc_e2_vendido`, `enc_e3_aceito`, `enc_e3_tolerado`, `enc_e4_seguiu`, `enc_e4_ouviu`, `enc_e4_apagou`, `enc_e5_resgatou`, `enc_e5_quase`, `enc_e5_tarde`, `enc_e6_resgatou`, `enc_e6_deixou`.

### Quadros e contratos

**Ainda não há contratos escritos nem com ID nos documentos.** Só existem a ideia do Quadro de Avisos (escolta, caça, entrega) e do Quadro de Quests Cruzadas no Cais (vilas §5.1 e §5.2). As encomendas F01–F08 do Mestre Brasa são da oficina de forja, **não** do quadro. Os IDs abaixo são **provisórios**, tirados só do que os documentos já citam; texto, recompensa e requisito exato ainda não foram escritos.

| ID | Quadro | Origem no documento | Capítulo mínimo |
|---|---|---|---|
| `quadro_cais_avisos` | Quadro de Avisos do Cais | vilas §5.1 | `cap_02_cais_da_lanterna` |
| `quadro_cais_cruzadas` | Quadro de Quests Cruzadas | vilas §5.2 | `cap_02_cais_da_lanterna` |
| `ctr_cais_minerio_serra_coral_costa` | `quadro_cais_cruzadas` | exemplo literal "Minério da Serra + Coral da Costa" | `cap_02_cais_da_lanterna` (exige visitar Serra e Costa) |
| `ctr_cais_escolta_minerio_penhasco` | `quadro_cais_avisos` | quests de escolta de minério do Clã (vilas §5.3) | `cap_02_cais_da_lanterna` |
| `ctr_cais_infiltracao_mare_oculta` | `quadro_cais_avisos` | quests de infiltração da Seita (vilas §5.3) | `cap_03c_costa` |

## 6. Conflitos abertos entre os documentos

Nenhum foi corrigido nos documentos. Precisam de decisão do criador ou da rodada seguinte.

| # | Conflito | Onde | Efeito nos IDs |
|---|---|---|---|
| 1 | Nomes dos níveis da mina: Galeria Superior / Galeria do Fundo / Poço Sem Fim (mundo) contra Galerias Superiores / Veio Profundo / Coração da Montanha (vilas) | mundo §10.3, vilas §3.1 | IDs numéricos (`mina_n1..3`) evitam o problema. Falta o nome de exibição. |
| 2 | Nível de destino das entradas da Serra: mundo diz Fenda do Vento → N1, Poço da Forja → N2, Poço dos Sinos → N3. Vilas manda todas para o N1 e põe a entrada principal na Base da Serra | mundo §7.3, vilas §3.2 | Ligações entre `mina_entrada_*` e `mina_n*` ficam provisórias. |
| 3 | **Mapa das Veias** é tesouro do relicário do Clã e também do cache do N1 | mundo §7.3 e §10.3 | Dois baús dão o mesmo item. Decidir qual fica. |
| 4 | **PER e VON** aparecem em puzzles, baús e provas, mas não existem no projeto | mundo §7.3 e §8.3, vilas §3.3 e §4 | `bau_pantano_lago_cavidade` e puzzles da tumba dependem dessa decisão. |
| 5 | Local de E-T01: "bambuzal da Boca da Névoa" (roteiro) contra a Boca da Névoa no porão da Aldeia Afundada (mundo) | roteiro §5.6, mundo §8.3 | Zona de `estela_t01_palma_bambuzal` provisória. |
| 6 | Cais: vilas descreve cidade de ~1.500 pessoas com Conselho de 5 Mestres. O jogo e o roteiro têm vila de pescadores (Tomé, Lumi, Brasa) | vilas §5 | `cais_da_lanterna` segue o que existe. Quadros do Cais só valem se o criador aprovar a versão ampliada. |
| 7 | Sala 3 da Tumba (12 pedestais, 3 técnicas ancestrais) é backlog; só T01–T08 são técnicas canônicas | vilas §4.4 | `tumba_s3_camara_tecnicas` reservado, sem técnicas com ID. |
