# Classificação universal da fauna

## Diretriz permanente · indivíduo e espécie (11E.7)

Registrar separadamente espécie, anatomia individual, sexo quando aplicável, idade, porte, pelagem ou pigmentação, raridade, natureza espiritual, reino de cultivo e poder de combate. Uma alteração visual jamais recalcula dano, colisão, sexo ou chance de encontro.

O contrato IndividualAnatomy.Sample usa o ID persistente e um canal numérico estável. O canal 1 seleciona a forma marinha A/B/C dentro da mesma espécie. É uma API preparada, sem geração de indivíduos marinhos. Reservar canais distintos para comprimento e largura, proporção da cabeça, musculatura, pigmentação, placas, marcas, idade aparente e assimetrias leves. Manter limites por espécie. A idade aparente deve respeitar a fase de vida real.

Para lobos, cervos, javalis, tigres e cabras, validar silhueta, juntas, leitura de sexo e juventude em cada perfil antes de ativá-lo. Reusar o mesmo identificador ao carregar o indivíduo, desenhar a carcaça ou retornar ao bloco. Nunca usar índice do nó, hora ou ordem de geração. Congelar a versão da tabela por jornada se mudar o conjunto de formas. Na falta de ID durável, manter o modelo legado até existir migração explícita. Nenhuma espécie existente recebeu sorteio novo.

**Proposta pendente de aprovação · 11E. Sem efeito no jogo.**


## Auditoria · base 915f999

Não existe uma escala única de raridade. Em assets/data/plains, cada sufixo abaixo corresponde a plains_<sufixo>.json. chance nos dois primeiros e rare_chance nos demais. Percentuais condicionais a um lugar ou grupo elegível, sem equivalência direta com frequência por hora. A geração em PlainsGenerator precede o sorteio. O quadro registra as onze rotas de PlainsGame.Rare.RareKey.

| Configuração | Chave de percepção | Unidade, chance e materialização |
|---|---|---|
| coelho | coelho_lunar | 2% por toca elegível, LunarRabbitSettings.IsLunar → Lunar |
| javali | casca_de_ferro | 2% por lugar elegível, IronBoarSettings.IsIron → IronHide. Nos dois casos PlainsWorld exclui os garantidos iniciais |
| cervo | cervo_de_cristal | 1% por manada, DeerHerdBrain.IsRareHerd canal 31, RarePick seleciona RareIndex |
| lobo | alfa_carmesim | 1% por alcateia, WolfPackBrain canal 52, Crimson apenas no Alpha |
| falcao | asas_de_nuvem | 1% por território, HawkBrain canal 81 |
| raposa | raposa_prateada | 5% por ID, FoxBrain canal 2 |
| vibora | vibora_jade | 5% por ID do lugar, ViperBrain canal 2 |
| tartaruga | musgo_antigo | 5% por ID da margem, TurtleBrain canal 2 |
| gafanhoto | louva_jade | 5% por tufo, GrasshopperBrain canal 2 pode trocar a criatura por Mantis |
| faisao | cauda_de_fogo | 25% por bando, PheasantFlockBrain escolhe um índice ou −1 |
| pato | pato_de_jade | 3% por bando, DuckFlockBrain usa canais 3 e 4 para sucesso e membro |

Rare é resultado em muitos nós e carcaças. RareIndex é posição no grupo, não nível. ForceRare de expositores não é probabilidade. Preservar a ordem de membros, semente, versão e texto dos IDs de lugar, grupo e CreatureId. O nome sanitizado de Node não substitui o ID. Não recalcular ao atravessar um bloco nem ao trocar a posição de um pato migrante.

**Rastreamento e descoberta.** plains_fauna.json controla qi_sense. No grau 3 UpdateQiSense consulta criaturas em intervalos, filtra a lista de chaves (vazia aceita todas), escolhe a mais próxima dentro do raio e aplica erro angular. Os filtros não são uniformes. Jade e Musgo usam Rare sem CanBeHit, falcão exclui repouso e morte, pato exige CanBeHit. A chave de sono pato_jade difere de pato_de_jade. Não normalizar uma pela outra. Aviso de Ki não concede entrada. CheckLunarDiscovery exige proximidade e visibilidade e usa Book.Any pelo nome Coelho Lunar antes de criar BookEntry e XP. Um índice de bestiário futuro deve projetar o Livro e manter os nomes históricos como aliases, sem premiar retrospectivamente.

**Materiais.** PlainsWorld monta partes disponíveis por tipo e variante. PlainsGame.Interaction resolve ações, ferramentas e rendimentos. plains_items e plains_progression separam itens, peles e evolução. Pelo Lunar, Couro Casca-de-Ferro, Presa Pesada, penas, glândula e erva não devem migrar para uma tabela genérica por classe. A erva em vida e a da carcaça dividem a parte herb. Nenhum preço, XP ou atributo pode ser inferido de natureza.

## Oito eixos ortogonais

1. Encontro por população e bioma — comum, incomum, raro, muito raro, excepcional, único. Sem converter porcentagem em classe universal. Único exigiria escopo de identidade explícito.
2. Natureza — natural, espiritual, mística, ancestral, lendária, sagrada, divina.
3. Porte — minúsculo, pequeno, médio, grande, enorme, gigante, colossal, titânico. Registrar medida anatômica separada.
4. Estágio — filhote, jovem, adulto, maduro, ancião.
5. Poder opcional — referência a assets/data/reinos/reinos.json, reuniao_ki, refinamento_ki ou fundacao_ki. Ausente é desconhecido ou inaplicável. Não usar cap como nível animal. Sem progressão automática.
6. Temperamentos combináveis — pacífico, medroso, territorial, defensivo, predador, agressivo, inteligente, guardião.
7. Papéis combináveis — fauna ambiental, presa, predador, líder de grupo, protetor, criatura de missão, chefe regional, chefe mundial, entidade sagrada.
8. Habitats — terrestre, aquático, semiaquático, aéreo, subterrâneo, espiritual. Bioma e janela de atividade ficam em tabela de população.

## Contrato ilustrativo, sem arquivo de produção

```json
{
  "version": 1,
  "species": "tigre",
  "variant": "branco_natural",
  "nature": "natural",
  "size": "grande",
  "stage": "adulto",
  "realm": null,
  "behavior": ["territorial","predador"],
  "roles": ["predador"],
  "habitats": ["terrestre"],
  "encounter": {"biome":"montanhas","tier":"excepcional","unit":"individuo"}
}
```

```csharp
public sealed record Encounter(string Biome, string Tier, string Unit);
public sealed record Profile(int Version, string Species, string Variant,
    string Nature, string Size, string Stage, string? Realm,
    string[] Behavior, string[] Roles, string[] Habitats, Encounter Encounter);
public sealed record Instance(string CreatureId, string? GroupId,
    int? MemberIndex, string VariantId, int GeneratorVersion);
```

Contrato de leitura com nomes JSON em camelCase. Resolver perfil por versão do catálogo, depois sobrepor estágio individual e contexto do encontro. Validar vocabulários ao carregar catálogos, mantendo chaves desconhecidas na leitura de saves. Uma sucuri gigante pode ser natural e perigosa. Um espírito de lago pode ser minúsculo e pacífico. Baihu tem ID próprio.

## Migração proposta

Em src/Save/SaveGame.cs preservar Dead, PartsTaken, Book, DucksAway e partes desconhecidas. Sem versão nova, ler o algoritmo histórico com os valores da versão de origem, incluindo exceções e índices. Não reclassificar por probabilidade nova. Se origem incerta, manter registro e exibir categoria desconhecida. Não escrever ao carregar. Na próxima gravação explícita, guardar apenas diferenças e IDs estáveis com versão e manter a cópia anterior. Resolver aliases sem perder BookEntry, XP ou materiais. A futura validação deve comparar antes e depois de recarregar um grupo raro, herb retirada, morte parcial, pato ausente, página traduzida, chave desconhecida e retorno à cópia anterior.
