# Tabelas de drops, forja e alquimia

Pacote Criativo 01 · Proposta de design

A tabela cobre os 12 inimigos do [bestiário](01-mestres-npcs-e-mobs.md). Os IDs F01–F08 e A01–A04 identificam receitas de design. Os valores de obtenção, tempo e custo são pontos de partida para teste. O quadro de encomendas atuais usa os dados reais da oficina.

## Drops por inimigo

A raridade indica a frequência de encontro ou o requisito de extração. Para a primeira validação, a quantidade da tabela é garantida quando a condição é cumprida. Cada material é recolhido uma vez por carcaça, bolsa ou núcleo. Reabrir a interação ou recarregar o save preserva o que já foi retirado.

| ID e inimigo | Bioma | Material e quantidade | Obtenção e requisito proposto | Raridade | Destino |
|---|---|---|---|---|---|
| **B01 · Cabra-de-Quartzo** | Serra das Nuvens | 1 Chifre vítreo | Carcaça com lâmina, Preparo de Caça Iniciante | Incomum | F01 |
| B01 · Cabra-de-Quartzo | Serra das Nuvens | 1 Pele de quartzo | Carcaça, Esfolar Iniciante. O material exige pele aproveitável | Incomum | F08 |
| **B02 · Milhafre de Pedra** | Serra das Nuvens | 1 Pena de sílica | Recolher da carcaça com lâmina, Preparo de Caça Bruto | Incomum | A01 |
| **B03 · Discípulo da Areia Alta** | Serra das Nuvens | 1 Fivela de ferro laminado | Espólio ao concluir o encontro | Incomum | F02 |
| **B04 · Garça da Água Escura** | Pântano da Névoa Negra | 1 Pena encharcada | Recolher da carcaça com lâmina, Preparo de Caça Bruto | Comum no bioma | A02 |
| **B05 · Javali de Turfa** | Pântano da Névoa Negra | 1 Presa de turfa | Carcaça com lâmina, Preparo de Caça Iniciante | Incomum | F03 |
| B05 · Javali de Turfa | Pântano da Névoa Negra | 1 Tendão | Carcaça com lâmina, Preparo de Caça Iniciante | Comum no bioma | F08 |
| B05 · Javali de Turfa | Pântano da Névoa Negra | 1 Pele de turfa | Carcaça, Esfolar Iniciante. O material exige pele aproveitável | Incomum | F08 |
| **B06 · Salteador do Junco Baixo** | Pântano da Névoa Negra | 1 Cordão encerado | Recolher da bolsa deixada no encontro, inclusive se houver retirada | Comum no bioma | F02, F06, alternativa de A04 |
| **B07 · Caranguejo de Latão** | Costa do Mar Interior | 1 Placa salina | Extrair com lâmina na junta exposta da carcaça, Preparo de Caça Iniciante | Incomum | F04 |
| **B08 · Enguia de Espuma** | Costa do Mar Interior | 1 Glândula de sal vítreo | Extração proposta com lâmina, Preparo de Caça Iniciante | Rara | A03 |
| **B09 · Espadachim do Sino Partido** | Costa do Mar Interior | 1 Fragmento de sino | Recolher do espólio ao concluir o duelo | Incomum | F05 |
| **B10 · Lagarto de Ardósia** | Subterrâneo | 1 Escama de ardósia | Esfolar Iniciante, em carcaça fora de fenda ativa | Comum no bioma | F06 |
| **B11 · Vigia dos Entalhes** | Subterrâneo | 1 Pino de bronze antigo | Recolher do núcleo exposto após desativar o guardião | Raro | F07 |
| **B12 · Guardião da Última Vigília** | Subterrâneo | 1 Selo do Mestre | Retirar do sarcófago após as provas, tanto na via ritual quanto na via sem duelo | Única por jornada | J01, requisito de F07 |

**J01 · Selo do Mestre.** Chave de pedra morna que abre o acesso da Tumba de Mestre Antigo à Cidade Submersa. A conclusão das provas autoriza F07. A chave permanece com o jogador.

### Regras de recolha

- A pele é obtida pelo fluxo de Esfolar. Presas, penas, glândulas e tendões usam Preparo de Caça quando indicado. Aplicar um grau inferior ao necessário permite as saídas comuns do ofício, sem conceder a variante rara da tabela.
- Humanos e construtos têm espólios localizados. Uma retirada de inimigo só concede o objeto quando ele o deixa no cenário. O save guarda o que já saiu de cada bolsa, núcleo e carcaça pela identidade da instância. Reentrar na área ou repetir a interação com o mesmo encontro não regenera o espólio.
- Tiras, galhos, minério e ervas continuam vindo de suas fontes próprias. O metal dos veios mantém o valor de mineração. As receitas usam o loot como componente distintivo.

## Encomendas novas propostas para Mestre Brasa

Oficina do Cais da Lanterna. As oito encomendas usam o fluxo existente de prévia, cobrança ao aceitar e retirada no amanhecer seguinte. Os preços abaixo são hipóteses de balanceamento em Moedas. A qualidade e a durabilidade de uma peça seguem as regras da unidade ao recebê-la.

| ID | Receita | Ingredientes consumidos | Requisito de oficina | Preço / tempo | Resultado |
|---|---|---|---|---|---|
| **F01** | Pedra de polir vítrea | 1 Chifre vítreo + 1 Pedra Bruta + 1 Tira de Amarração | Oficina aberta | 8 / 1 amanhecer | 1 pedra de uso único para dar acabamento polido a uma lâmina. A prévia mostra o acabamento antes da aplicação |
| **F02** | Bainha de fecho laminado | 1 Fivela de ferro laminado + 1 Cordão encerado + 1 Tira de Amarração | Oficina aberta | 12 / 1 amanhecer | 1 bainha. A redução de ruído ao sacar depende do sistema de percepção sonora |
| **F03** | Cabo de turfa | 1 Presa de turfa + 1 Galho Rijo + 1 Tira de Amarração | Oficina aberta | 10 / 1 amanhecer | 1 cabo de ferramenta com melhor aderência em lama |
| **F04** | Jogo de rebites salinos | 1 Placa salina + 1 Minério de Ferro | Oficina aberta | 12 / 1 amanhecer | 1 jogo de rebites. O reforço contra abrasão costeira depende de uma regra de desgaste por sal |
| **F05** | Guarda-mão ressonante | 1 Fragmento de sino + 1 Minério de Ferro + 1 Tira de Amarração | Oficina aberta | 16 / 1 amanhecer | 1 guarda-mão com retorno sonoro mais claro ao aparar |
| **F06** | Empunhadura de ardósia | 1 Escama de ardósia + 1 Cordão encerado + 1 Galho Rijo | Oficina aberta | 12 / 1 amanhecer | 1 revestimento de ferramenta para trabalho em piso molhado |
| **F07** | Ferragem de restauração | 1 Pino de bronze antigo + 1 Minério de Ferro | Concluir as provas da Tumba e apresentar o Selo do Mestre (J01) | 18 / 1 amanhecer | 1 ferragem para restaurar um mecanismo antigo na Cidade Submersa |
| **F08** | Braçadeira de caça | (1 Pele de quartzo **ou** 1 Pele de turfa) + 1 Tendão + 1 Tira de Amarração | Oficina aberta | 14 / 1 amanhecer | 1 braçadeira de proteção leve |

Em F08, o jogador seleciona uma das peles antes de pagar. As duas opções pedem Tendão e Tira de Amarração. O Tendão também pode vir da caça atual, de acordo com as regras de material secundário. F02 e F04 ficam no backlog até suas dependências. Os acabamentos e componentes novos precisam de avaliação de encaixe no equipamento. Nenhuma dessas encomendas concede a identidade ou as técnicas de uma arma existente.

## Receitas propostas de alquimia

A bancada de preparo e os efeitos abaixo são futuros. Os graus Bruto, Iniciante, Adepto e Mestre seguem a nomenclatura do jogo. Cada linha indica o grau mínimo proposto e o tempo de preparo em segundos de jogo. O custo desta primeira versão está nos ingredientes e no tempo.

| ID | Receita / estação | Ingredientes consumidos | Grau / tempo | Resultado |
|---|---|---|---|---|
| **A01** | Pó secante de sílica · pilão | 1 Pena de sílica | Bruto / 20 s | 1 Pó secante de sílica, insumo de A02 |
| **A02** | Extrato filtrado de ervas · bancada | 1 Pena encharcada + 1 Grama Sangue-de-Coelho comum + (1 Junco de fibra **ou** 1 Pó secante de sílica) | Iniciante / 40 s | 1 extrato com junco ou 2 com sílica. Cada dose recupera 6 Vida ao longo de 5 s |
| **A03** | Sal vítreo estabilizado · bancada | 1 Glândula de sal vítreo + 1 Raiz Amarga | Bruto / 60 s | 1 Sal vítreo estabilizado, insumo de A04 |
| **A04** | Sachê de névoa · bancada | 1 Sal vítreo estabilizado + (1 Tira de Amarração **ou** 1 Cordão encerado) | Iniciante / 60 s | 1 sachê que suspende os efeitos do miasma por 120 s |

A02 usa a cura da Grama Sangue-de-Coelho de seiva viva como teto de referência. O Junco de fibra já está previsto nas margens e passarelas do Pântano. A sílica da Serra aumenta o rendimento da receita. As curas graduais iguais não se acumulam.

A03 pode ser preparada na ida à Costa. A04 é uma proteção opcional de uso mais longo para o miasma proposto no [documento de mundo](../mundo/01-biomas-e-exploracao.md). A Raiz Amarga, a máscara e o altar continuam como opções de 60 s. As durações de proteção não se somam. Os graus medem proficiência, e Iniciante corresponde ao nível 10 do ofício no T20. Antes de habilitar receitas de grau Iniciante, validar como o jogador alcança esse grau com preparos de entrada.

## Encomendas que já existem no Cais

Mestre Brasa já oferece conserto e três encomendas. A oficina cobra e reserva os ingredientes ao confirmar a compra e libera uma unidade no amanhecer seguinte. As combinações e os valores abaixo vêm dos dados atuais do vilarejo.

| ID no jogo | Encomenda | Ingredientes | Moedas / retirada |
|---|---|---|---|
| `machado_jade` | Machado de Jade | 2 Jade da Carpa Celeste + 1 Tora de Pinho + 1 Tira de Amarração | 24 / amanhecer seguinte |
| `lamina_obsidiana` | Lâmina de Obsidiana | 2 Obsidiana + 1 Galho Rijo + 1 Tira de Amarração | 18 / amanhecer seguinte |
| `colete_casca_ferro` | Colete Casca-de-Ferro | 1 Couro Casca-de-Ferro + 2 Tiras de Amarração + 1 Agulha de Osso consumida | 30 / amanhecer seguinte |

O Couro Casca-de-Ferro vem do Javali Casca-de-Ferro atual, com Esfolar Adepto ou Iniciante guiando Ki. O Javali de Turfa usa outro conjunto de drops. Jade, Obsidiana e Minério de Ferro vêm dos veios. A proficiência Alquimista existe nos dados com visibilidade desativada e está reservada a poções futuras.

Fontes: [GDD do vilarejo](../../../../design/gdd/vilarejo.md), [encomendas e horários](../../../../assets/data/plains/plains_vilarejo.json), [itens e obtenção](../../../../assets/data/plains/plains_items.json), [proficiências](../../../../assets/data/plains/plains_progression.json).

## Ameaças citadas em outras propostas

As entradas abaixo preservam ganchos do [documento de cidades e dungeons](../vilas-e-dungeons/01-cidades-clas-e-tumbas.md), do [mundo](../mundo/01-biomas-e-exploracao.md) e do [roteiro](../roteiros/01-arco-principal-e-encontros.md). São candidatas a uma rodada futura. As receitas F01–F08 e A01–A04 usam apenas o elenco B01–B12.

| Referência | Local | Material ou destino documentado | Estado |
|---|---|---|---|
| Mineiros Corrompidos | Caverna de Mineração, nível 1 | A origem do espólio ainda precisa de definição | Proposta futura |
| Ratos de Minério | Caverna de Mineração, nível 1 | A origem do espólio ainda precisa de definição | Proposta futura |
| Morcegos de Eco | Caverna de Mineração, nível 1 | A origem do espólio ainda precisa de definição | Proposta futura |
| Golems de Cristal | Caverna de Mineração, nível 2 | O nível cita cristais e minério. A fonte proposta de mineração continua nos veios | Proposta futura |
| Serpentes de Mercúrio | Caverna de Mineração, nível 2 | O nível cita Pele Cristalina. A espécie que a entrega segue a definir | Proposta futura |
| Fantasmas de Mineiros | Caverna de Mineração, nível 2 | O encontro pode entregar pistas dos diários da mina | Proposta futura |
| Vermicularo, o Verme do Núcleo | Caverna de Mineração, nível 3 | Núcleo de Aço-Nuvem, associado à arma conceitual Cortanuvens. Ingredientes e oficina seguem a definir | Chefe futuro |
| Guardião de pedra da Torre do Sino | Cidade Submersa | O cofre da torre cita o Sino dos Ecos, o Mapa da Cidade e a Página dos Ecos. Um quebra-cabeça de som é outra opção | Encontro futuro |
| Fogos-fátuos | Passarela dos Afogados | Luzes que imitam a rota. A recompensa vem de exploração, sem carcaça | Perigo ambiental |
| Discípulo errante, bandido de estrada e caçador furtivo | Estradas, encontro E3 | Saques e regras dependem da entrega T08j | Dependência de roteiro |
| Caçadores de marca da Ordem do Pó | Estradas da expansão | Associação com B03, B06 e B09 depende de aprovação narrativa. Os drops desses três já estão na tabela | Gancho de facção |

## Critérios para validar depois da implementação

- As doze origens têm pelo menos um destino. Todos os ingredientes podem ser obtidos no caminho proposto ou nos sistemas de coleta já existentes.
- Voltar à carcaça, bolsa, núcleo ou sarcófago mantém as retiradas feitas. A chave J01 é entregue uma única vez e permanece na bolsa depois de aceitar F07.
- A oficina exibe quantidades faltantes, cobra uma vez e entrega uma unidade no amanhecer indicado. A alternativa de F08 gasta exatamente uma pele.
- A bancada consome ingredientes uma vez e preserva o grau de ofício. Medir cura, rendimento do extrato e tempo de proteção contra miasma antes de fixar os números. Verificar se o extrato pode ser produzido no Pântano antes da viagem à Serra e se o sachê é uma opção de travessia, com as alternativas locais acessíveis.
