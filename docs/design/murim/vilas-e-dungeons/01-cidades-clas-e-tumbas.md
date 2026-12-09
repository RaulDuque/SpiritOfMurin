# Spirit of Murin — Pacote Criativo 01: Cidades, Clãs e Tumbas

> **Autor:** Murim Sect & Dungeon Designer  
> **Data:** 2025  
> **Escopo:** 2 hubs (Serra das Nuvens / Costa do Mar Interior), 2 dungeons completas no Subterrâneo, integração com Cais da Lanterna e 4 biomas.  
> **Sistemas de referência:** Atributos (FOR, CON, AGI, INT, PER, VON, KI), Livro de Técnicas, Esfolamento, Mineração, Forja.  
> **Restrições:** Apenas leitura de código/dados/docs; sem edição de .cs, assets, build, testes ou commits.

---

## Sumário de Entregas

| Item | Tipo | Bioma | Arquivo de Referência |
|------|------|-------|----------------------|
| **Cidade do Penhasco** | Hub urbano + escola | Serra das Nuvens (Montanha) | `01-cidades-clas-e-tumbas.md#cidade-do-penhasco` |
| **Cidade da Maré** | Hub urbano + escola | Costa do Mar Interior (Litoral) | `01-cidades-clas-e-tumbas.md#cidade-da-mare` |
| **Caverna de Mineração** | Dungeon 3 níveis | Subterrâneo | `01-cidades-clas-e-tumbas.md#caverna-de-mineracao` |
| **Tumba de Mestre Antigo** | Dungeon narrativa | Subterrâneo | [Seção 4](#4-tumba-de-mestre-antigo) |
| **Cais da Lanterna** | Hub de transição | Planície | [Seção 5](#5-cais-da-lanterna) |

**Pontos de integração** (para outros designers/sistemas):
- **Martial Arts & Ki Designer:** Apenas **T01–T08** são técnicas secretas canônicas deste pacote (ver `docs/design/murim/tecnicas/01-artes-marciais-e-combos-secretos.md`). Técnicas de clã/seita/tumba extras = propostas de backlog.
- **Murim Lore & Narrative Writer:** Estelas, diários, NPCs-chave, rumores de boss.
- **Murim Character & Bestiary Designer:** Bestas de mineração, guardiões tumulares, mestres de clã.
- **Game Designer:** Progressão de dungeon, rotas de retorno, economia de recursos (minério, ervas, fragmentos).
- **Tech Artist:** Marcadores de pátio de treino, armadilhas visuais, salas de boss.
- **QA:** Checklists de progressão, armadilhas legíveis, rotas de fuga.

---

## 1. Cidade do Penhasco (Serra das Nuvens)

> **Clã Âncora:** Clã da Lâmina do Penhasco (Ortodoxa — Estilo Externo/Força)  
> **Bioma:** Montanha / Serra das Nuvens  
> **Nível de ameaça ao redor:** Médio-Alto (bestas de altitude, deslizamentos, cultos eremitas)  
> **População:** ~3.200 (800 clã, 2.400 civis/artesãos/comerciantes)  
> **Reputação regional:** "Onde o vento afia a lâmina" — respeitada por ortodoxos, temida por não-ortodoxos.

### 1.1 Estrutura Física (Layout em Camadas)

```
┌─────────────────────────────────────────────────────────────┐
│  CAMADA 5: PICO DO MESTRE (acesso só Mestre + Anciãos)      │
│  • Salão do Vento Cortante (meditação em KI alto)           │
│  • Altar dos Fundadores (estelas + ossos dos 3 fundadores)  │
├─────────────────────────────────────────────────────────────┤
│  CAMADA 4: PÁTIOS DOS ANCIÃOS (3 pátios, 1 por Ancião)      │
│  • Pátio da Rocha (FOR/CON) — testes de resistência física  │
│  • Pátio do Vento (AGI/PER) — esquiva em correntes ascendentes│
│  • Pátio da Nuvem (INT/VON/KI) — meditação em névoa densa   │
├─────────────────────────────────────────────────────────────┤
│  CAMADA 3: QUARTEIRÃO DOS DISCÍPULOS INTERNOS (200 células)  │
│  • Dojos individuais + sala de técnicas (Livro de Técnicas) │
│  • Forja de Pico (forja de altitude — ligas especiais)      │
├─────────────────────────────────────────────────────────────┤
│  CAMADA 2: PÁTIO EXTERNO / MERCADO DE ALTITUDE               │
│  • Comércio de minério refinado, ervas de altitude, peles   │
│  • Arena de Desafio (duelos públicos, apostas em KI)        │
│  • Posto de Guarda da Rota da Seda (conexão Cais da Lanterna)   │
├─────────────────────────────────────────────────────────────┤
│  CAMADA 1: BASE DA SERRA — VILA DE APOIO (civis, estalagem)  │
│  • Estalagem "Nuvem Branca", ferreiro civil, templo local   │
│  • Entrada da Caverna de Mineração (ver seção 3)            │
└─────────────────────────────────────────────────────────────┘
```

### 1.2 Hierarquia do Clã da Lâmina do Penhasco

| Cargo | Título | Requisitos | Função | KI Mínimo |
|-------|--------|------------|--------|-----------|
| Mestre Supremo | **Cortador de Nuvens** | FOR 18, CON 16, KI 200, técnica suprema dominada | Decisão final, guardião da técnica suprema | 200 |
| 3 Anciãos | **Rocha, Vento, Nuvem** | Atributo principal 16+, KI 150, 20+ anos clã | Ensino, julgamento, defesa setorial | 150 |
| Discípulos Internos | **Lâmina Oculta** | FOR/CON/AGI 12+, KI 80, 5+ anos | Treino, missões, manutenção da cidade | 80 |
| Discípulos Externos | **Aspirante da Serra** | Qualquer 10+, KI 30 | Serviços, aprendizado básico | 30 |
| Civis Aliados | **Filhos da Montanha** | — | Comércio, forja civil, logística | — |

**Sucessão:** Duelo cerimonial no Pátio da Rocha (FOR/CON) + meditação no Pátio da Nuvem (VON/KI). Vence quem mantiver consciência em ambos.

> **Mestres de escola no Clã:** **Hana da Bainha Fria** (M03) ensina **T03 · Fio Contra o Aparo** no pátio lateral. Condição: devolver espada de treino caída na trilha e demonstrar um aparo. Ver `docs/design/murim/personagens-e-mobs/01-mestres-npcs-e-mobs.md`.

### 1.3 Técnicas Signatura (Clã da Lâmina do Penhasco)

| Técnica | Tipo | Atributos | Descrição | Integração |
|---------|------|-----------|-----------|------------|
| **Corte do Vento Vertical** | Externa/Ofensiva | FOR, AGI, KI | Golpe descendente usa corrente ascendente; ignora 30% ARM | *Martial Arts: nova animação vertical + hitbox alongada* |
| **Postura da Rocha Inabalável** | Externa/Defensiva | FOR, CON, VON | Imune a knockdown/knockback por 3s; KI drena 5/s | *Ki Designer: buff "Raízes da Montanha"* |
| **Respiração de Altitude** | Interna/Utilidade | CON, KI, PER | Recupera 2% KI/s em altitude >1.500m; remove fadiga | *Game Designer: mecânica de acampamento em altitude* |
| **Olho da Tempestade** | Sensorial/Percepção | PER, INT, KI | Detecta vibrações no ar (inimigos invisíveis/stealth) raio 20m | *Bestiary: contador de bestas etéreas* |
| **Forja de Pico (Técnica de Craft)** | Craft/Forja | INT, FOR, KI | Forja ligas "Aço-Nuvem" (leve, alto corte) só em forja de altitude | *Sistema Forja: receita exclusiva, requer minério da Caverna* |

### 1.4 Pátios de Treino — Mecânicas de Progressão

| Pátio | Atributo Testado | Mecânica | Recompensa | Tempo de Recarga |
|-------|------------------|----------|------------|------------------|
| Rocha | FOR + CON | Segurar pilar sob peso crescente (minigame QTE) | +1 FOR base (máx 3x), título "Braço da Montanha" | 7 dias |
| Vento | AGI + PER | Esquiva de projéteis de vento (padrão procedural) | +1 AGI base, técnica "Passo do Vendaval" | 7 dias |
| Nuvem | INT + VON + KI | Meditação guiada em névoa (mini-ritmo + escolha diálogo) | +10 KI max, insight de técnica (dica Livro) | 7 dias |

> **Nota de integração:** Cada pátio desbloqueia uma *Entrada no Livro de Técnicas* (visualização de scroll) — coordenar com **Martial Arts & Ki Designer**.

### 1.5 Reputação & Relações

| Facção | Relação | Motivo | Efeito no Jogo |
|--------|---------|--------|----------------|
| Aliança Ortodoxa (central) | Aliada (+80) | Mesma filosofia, intercâmbio de discípulos | Desconto em itens ortodoxos, missões conjuntas |
| Seita da Maré Oculta | Neutra/Tensa (-10) | Rivalidade histórica (terra vs mar), disputa de recursos costeiros | Preços altos, duelos de honra frequentes |
| Clãs Eremitas (Pântano) | Hostil (-40) | Consideram clã "presunçoso por morar alto" | Emboscadas na rota para Cais da Lanterna |
| Cais da Lanterna | Comercial (+30) | Fornece minério, recebe armas/ervas | Rotas de caravana seguras, quests de escolta |
| Mercadores do Mar Interior | Neutro (+5) | Comércio de pérolas/corais por ligas de Aço-Nuvem | Mercado flutuante sazonal |

---

## 2. Cidade da Maré (Costa do Mar Interior)

> **Seita Âncora:** Seita da Maré Oculta (Não-Ortodoxa — Estilo Interno/Fluidez)  
> **Bioma:** Litoral / Costa do Mar Interior  
> **Nível de ameaça ao redor:** Médio (bestas aquáticas, marés vivas, piratas cultistas)  
> **População:** ~2.800 (600 seita, 2.200 civis/pescadores/mercadores)  
> **Reputação regional:** "Onde a onda esconde a lâmina" — misteriosa,情報商人, refúgio de fora-da-lei "honrados".

### 2.1 Estrutura Física (Layout Radial / Maré)

```
┌─────────────────────────────────────────────────────────────┐
│  NÚCLEO: SALÃO DA MARÉ PROFUNDA (submerso, acesso por túnel)│
│  • Câmara do Mestre da Maré (bolha de ar permanente)        │
│  • Estela do Primeiro Mestre (brilha com KI da maré)        │
│  • Atalho futuro para a Tumba de Mestre Antigo  │
├─────────────────────────────────────────────────────────────┤
│  ANEL 3: PÁTIOS DAS TRÊS MARÉS (acesso por pontes flutuantes)│
│  • Pátio da Maré Viva (AGI/KI) — treino em correntes reais  │
│  • Pátio da Maré Morta (INT/VON) — meditação em quietude    │
│  • Pátio da Maré Vermelha (FOR/PER) — combate subaquático   │
├─────────────────────────────────────────────────────────────┤
│  ANEL 2: DISTRITO DOS DISCÍPULOS (casas sobre palafitas)     │
│  • Pátios aquáticos (movimento 2D entre poças)               │
│  • Laboratório de Venenos/Ervas Marinhas (craft não-ortodoxo)│
│  • Arquivo de Segredos (rolos impermeáveis, acesso restrito) │
├─────────────────────────────────────────────────────────────┤
│  ANEL 1: MERCADO DAS MARÉS / PORTO OCULTO                    │
│  • Comércio noturno: venenos, antídotos, mapas, informação  │
│  • Estalagem "Concha Sussurrante" (quartos subaquáticos)    │
│  • Conexão: Barca para Cais da Lanterna (2h), rota submarina│
├─────────────────────────────────────────────────────────────┤
│  BASE: VILA DOS PESCADORES (civis, seca/maré baixa)          │
│  • Secagem de peixe, salga, construção de barcos            │
│  • Entrada costeira da Caverna de Mineração (nível 1)       │
└─────────────────────────────────────────────────────────────┘
```

### 2.2 Hierarquia da Seita da Maré Oculta

| Cargo | Título | Requisitos | Função | KI Mínimo |
|-------|--------|------------|--------|-----------|
| Mestre Supremo / Abade | **Ivo do Barro Morno** (M06) | AGI 18, INT 16, KI 200, técnica suprema dominada | Guia filosófico, guardião do "Coração do Oceano", oleiro/abade | 200 |
| 3 Anciãos | **Maré Viva, Morta, Vermelha** | Atributo principal 16+, KI 150, domínio veneno/antídoto | Ensino, espionagem, alquimia marinha | 150 |
| Discípulos Internos | **Fantasma de Espuma** | AGI/INT/PER 12+, KI 80, natação expert | Infiltração, coleta, missões "sujas" | 80 |
| Discípulos Externos | **Nadador da Noite** | Qualquer 10+, KI 30, sem medo de água | Vigilância, transporte, comércio | 30 |
| Civis Aliados | **Filhos da Espuma** | — | Pesca, construção naval, informação | — |

**Sucessão:** Prova das Três Marés (completar os 3 pátios em uma maré cheia) + duelo filosófico (debate + combate controlado) no Salão da Maré Profunda.

> **Alinhamento canônico:** O Mestre/Abade da Seita é **Ivo do Barro Morno** (M06), professor de **T07 · Círculo Pequeno do Céu** (Cultivo Interno de Ki), conforme `docs/design/murim/personagens-e-mobs/01-mestres-npcs-e-mobs.md`. Condição de discipulado: identificar a área de repouso e chegar pela escada seca na maré baixa. A estela E-T07 fica na parede interna da Seita e se torna visível na maré baixa.

### 2.3 Técnicas Signatura (Seita da Maré Oculta)

| Técnica | Tipo | Atributos | Descrição | Integração |
|---------|------|-----------|-----------|------------|
| **Passo da Espuma** | Interna/Movimento | AGI, KI, PER | Movimento silencioso sobre água/neblina; ignora terreno difícil | *Tech Artist: shader de passo sem splash + Ki Designer: custo KI baixo* |
| **Palma da Corrente Oculta** | Interna/Ofensiva | INT, KI, VON | Golpe à distância (5m) via pressão de água; aplica "Afogamento Seco" (DoT KI) | *Martial Arts: projétil invisível, rastro de bolhas* |
| **Manto da Maré Morta** | Interna/Defensiva | CON, VON, KI | Absorve 1 golpe letal/turno, converte dano em KI (50%) | *Ki Designer: reação "Última Respiração"* |
| **Veneno de Coral Negro** | Alquimia/Craft | INT, PER, KI | Craft: veneno aplicável em arma (DoT PER, reduz regeneração KI) | *Sistema Esfolamento/Alquimia: requer coral da Tumba* |
| **Respiração Abissal** | Interna/Utilidade | CON, KI, INT | Respira água por 10 min; visão noturna aquática; imune a pressão | *Game Designer: exploração subaquática sem timer* |

### 2.4 Pátios das Três Marés — Mecânicas

| Pátio | Maré | Atributo Testado | Mecânica | Recompensa |
|-------|------|------------------|----------|------------|
| Maré Viva | Cheia (corrente forte) | AGI + KI (+ PER/VON leitura) | Travessia 2D top-down em correnteza visível; ler setas de fluxo e ilhas de repouso (PER) ou manter calma na pressão (VON). Falha = empurrão para área segura, não morte. | +1 AGI, técnica "Dança da Corrente" |
| Maré Morta | Baixa (quietude total) | INT + VON | Meditação em câmara anecóica; resistir a alucinações de KI (VON) e decifrar padrões no silêncio (INT) | +1 INT, insight "Silêncio do Abismo" |
| Maré Vermelha | Meia-maré (caos) | FOR + PER | Sobreviver a onda de bestas marinhas (horda controlada); ler sinais de investida (PER) e segurar posição (FOR) | +1 PER, título "Sangue na Água" |

> **Integração:** Cada pátio concede um *Marcador de Maré* (proposta) para acessar o Salão da Maré Profunda. A entrada principal da Tumba fica no Pântano. As provas usam pistas ambientais e altares enquanto PER e VON estiverem em estudo.

### 2.5 Reputação & Relações

| Facção | Relação | Motivo | Efeito no Jogo |
|--------|---------|--------|----------------|
| Clã da Lâmina do Penhasco | Neutra/Tensa (-10) | Rivalidade terra/mar, disputa rota comercial | Duelos de honra, preços flutuantes |
| Aliança Ortodoxa | Desconfiada (-30) | Métodos não-ortodoxos (venenos, espionagem) | Bloqueio em cidades ortodoxas, missões de "purificação" |
| Clãs Eremitas (Pântano) | Aliada Secreta (+40) | Comércio de venenos/antídotos, filosofia da adaptação | Acesso a Pântano da Névoa Negra sem guia |
| Cais da Lanterna | Comercial (+50) | Porto principal, lavagem de "mercadorias sensíveis" | Rotas rápidas, quests de contrabando nobre |
| Piratas do Mar Interior | Neutro/Cliente (0) | Compram venenos/mapas, não atacam navios da seita | Escolta paga, informação de rotas |

---

## 3. Caverna de Mineração — Dungeon de 3 Níveis (Subterrâneo)

> **Localização:** Entrada principal na Base da Serra (Cidade do Penhasco), entrada secundária na Vila dos Pescadores (Cidade da Maré)  
> **Tema:** Mineração ancestral + labirinto vivo + ecossistema de bestas minerais  
> **Progressão:** Linear com ramificações → Chefão no Nível 3 → Rota de retorno rápida (elevador de minério)  
> **Recursos:** Minério de Aço-Nuvem, Cristais de KI, Ervas de Profundidade, Peles de Bestas Minerais

### 3.1 Visão Geral dos Níveis

| Nível | Tema | Profundidade | Inimigos Principais | Recursos-Chave | Tempo Médio |
|-------|------|--------------|---------------------|----------------|-------------|
| **N1: Galerias Superiores** | Minas ativas, madeira podre, ventilação | 0–150m | Mineiros Corrompidos, Ratos de Minério, Morcegos de Eco | Minério Comum, Carvão, Ervas de Entrada | 20–30 min |
| **N2: Veio Profundo** | Cristais, água subterrânea, estruturas antigas | 150–400m | Golems de Cristal, Serpentes de Mercúrio, Fantasmas de Mineiros | Minério de Aço-Nuvem, Cristais de KI, Peles Cristalinas | 35–50 min |
| **N3: Coração da Montanha** | Núcleo vulcânico adormecido, altar antigo | 400–600m | **Chefe: Vermicularo, o Verme do Núcleo** + lacaios | Núcleo de Aço-Nuvem, Fragmento de Estela, Essência de KI Puro | 20–40 min (boss) |

### 3.2 Layout & Progressão (Mermaid)

```mermaid
flowchart TD
    A[Entrada Principal - Base da Serra: Fenda do Vento / Poço da Forja / Poço dos Sinos] --> B[N1: Galerias Superiores]
    C[Entrada Secundária - Vila dos Pescadores: Gruta do Farol / Poço da Maré / Fenda da Maré] --> B
    B --> D[Elevador de Carga Quebrado - Reparar: Mineração 3+Forja 2]
    B --> E[Poço de Ventilação - Puzzle: Fluxo de Ar AGI/PER]
    D --> F[N2: Veio Profundo]
    E --> F
    F --> G[Sala dos Cristais Cantantes - Puzzle: Ressonância KI/INT]
    F --> H[Câmara de Água Pesada - Natação/Respiração Abissal]
    G --> I[N3: Coração da Montanha / Poço Sem Fim]
    H --> I
    I --> J[Sala do Chefe: Vermicularo]
    J --> K[Elevador Expresso - Retorno Rápido à Base da Serra]
    K --> A
    J --> L[Saída de Emergência - Túnel para Pântano da Névoa Negra]
    I -.-> M[Conexão Cidade Submersa - Atalho Secundário]
```

### 3.3 Puzzles & Mecânicas por Nível

#### N1: Galerias Superiores
| Puzzle/Obstáculo | Mecânica | Atributos | Falha | Sucesso |
|------------------|----------|-----------|-------|---------|
| **Elevador de Carga** | Mini-game de reparo (mineração + forja) | INT, FOR, Mineração 3, Forja 2 | Queda 20m (dano alto) | Acesso direto N2 |
| **Poço de Ventilação** | Controlar alavancas p/ criar corrente de ar | AGI, PER, KI | Gás tóxico (DoT CON) | Atalho seguro N2 |
| **Trilhos Instáveis** | Equilíbrio em vagonete (QTE rítmico) | AGI, CON | Descarrilha → combate emboscada | Viagem rápida N1 |

#### N2: Veio Profundo
| Puzzle/Obstáculo | Mecânica | Atributos | Falha | Sucesso |
|------------------|----------|-----------|-------|---------|
| **Cristais Cantantes** | Memória de sequências de tons (Simon diz KI) | INT, PER, KI | Explosão sônica (dano KI/PER) | Abre porta + buff "Ouvido Agudo" |
| **Água Pesada** | Natação com peso / gerenciar ar | CON, KI, Respiração Abissal | Afogamento / pressão (dano %HP) | Atalho + baú "Pele Cristalina" |
| **Espelhos de Mercúrio** | Refletir luz p/ abrir caminho (laser puzzle) | INT, PER | Ilusão → combate Golem | Rota para N3 |

#### N3: Coração da Montanha
| Elemento | Descrição |
|----------|-----------|
| **Arena do Chefe** | Circular, lava nas bordas (dano/s), pilares centrais (cobertura destrutível) |
| **Vermicularo** | Verme gigante mineral; fases: 1) Escavação (invulnerável, cria adds), 2) Emergência (corpo exposto, ataques de área), 3) Fúria do Núcleo (KI explosivo, perseguição) |
| **Mecânica-chave** | Atacar "Olhos de Cristal" nas laterais durante Fase 2 → expõe núcleo (FOR/CON para segurar, AGI para esquivar caudadas) |
| **Rota de Retorno** | Elevador Expresso (ativado ao derrotar chefe) → 30s até Base da Serra |
| **Saída de Emergência** | Túnel colapsado → requer Explosivo de Mineração (craft) → leva a Pântano da Névoa Negra (bioma adjacente) |

### 3.4 Tabelas de Recursos & Drop

| Recurso | Nível | Uso | Raridade |
|---------|-------|-----|----------|
| Minério Comum | N1 | Forja básica, reparos | Comum |
| Carvão de Qualidade | N1 | Forja, combustível | Comum |
| Erva de Entrada (Musgo Brilhante) | N1 | Alquimia, cura leve | Comum |
| **Minério de Aço-Nuvem** | N2 | **Forja de Pico (Clã Penhasco), armas T3** | Incomum |
| Cristal de KI Puro | N2 | Recarga KI, craft técnicas | Incomum |
| Pele Cristalina (Esfolamento) | N2 | Armadura leve + resistência KI | Raro |
| Núcleo de Aço-Nuvem | N3 (Chefe) | Arma Lendária "Cortanuvens" | Épico |
| Fragmento de Estela Antiga | N3 | Pista da Tumba e possível atalho entre a mina e a Tumba | Épico |
| Essência de KI Puro | N3 | Reset de atributo / técnica suprema | Lendário |

### 3.5 Integração com Sistemas

| Sistema | Ponto de Toque | Detalhe |
|---------|----------------|---------|
| **Mineração** | Nós de minério em N1/N2; skill check p/ elevador | Exp escalonado; ferramentas melhoradas = mais yield |
| **Forja** | Reparo elevador (N1); craft Aço-Nuvem (Cidade Penhasco) | Receita exclusiva Clã Penhasco; requer Forja de Pico |
| **Esfolamento** | Bestas minerais (Ratos, Serpentes, Golems) | Peles → armaduras resistentes a KI/físico |
| **Livro de Técnicas** | Estelas em N2/N3 dão "Páginas Rasgadas" (dicas de técnicas) | Completar 3 páginas = técnica "Corte Sísmico" (terra) |
| **KI** | Cristais de KI recarregam 50% KI instantâneo | Gestão de recurso em dungeon longa |
| **Atributos** | Checks de FOR (segurar), AGI (equilíbrio), INT (puzzles), PER (detecção), CON (gás/água), VON (medo), KI (puzzles) | Design "legível": cada puzzle sinaliza atributo testado |

---

## 4. Tumba de Mestre Antigo

> **Localização:** Subterrâneo, com duas entradas pelo Pântano da Névoa Negra. A Boca da Névoa leva ao Anel do Silêncio e o Olho do Lago ao Anel do Eco.  
> **Tema:** Tumba de um Mestre Fundador (pré-Cisão Ortodoxa/Não-Ortodoxa) — armadilhas legíveis, estelas de lore, guardião final, sala de recuperação  
> **Filosofia:** "A verdade não se esconde — ela espera quem saiba ler"  
> **Dificuldade:** Alta (puzzles de percepção/lore, armadilhas letais mas avisadas, boss de técnica)

### 4.1 Estrutura da Tumba (3 Anéis, 5 Salas como Subdivisão)

> **Alinhamento canônico:** Conforme `docs/design/murim/mundo/01-biomas-e-exploracao.md`, a Tumba tem **três anéis** (Anel do Silêncio / Anel do Peso / Anel do Eco) com a **câmara central** (sarcófago). As 5 salas abaixo são a subdivisão jogável desses anéis. Entradas canônicas: **Boca da Névoa** (anel superior, via Pântano/Passarela/Aldeia) e **Olho do Lago** (anel inferior, via Pântano/Lago do Lótus Negro). Rotas costeira (Gruta do Farol/Poço da Maré/Fenda da Maré) e N3 (Poço dos Sinos) são **atalhos secundários propostos**, não portas principais.

```
┌─────────────────────────────────────────────────────────────┐
│  ANEL SUPERIOR — ANEL DO SILÊNCIO (entrada: Boca da Névoa)  │
│  SALA 1: VESTÍBULO DAS ESTELAS SILENCIOSAS                  │
│  • 7 estelas bilíngues. E-T02 e E-T04 ensinam duas técnicas│
│  • Armadilha: Piso pressurizado → setas envenenadas (PER)   │
│  • Pista visual: Estelas têm runas brilhantes = safe path   │
├─────────────────────────────────────────────────────────────┤
│  SALA 2: CORREDOR DOS REFLEXOS (Espelhos d'Água)            │
│  • Espelhos mostram "verdadeiro eu" (status, KI, pecados)   │
│  • Armadilha: Ilusão → ataca reflexo = dano real (VON/KI)   │
│  • Pista: "Não lute contra si mesmo" — meditação passa      │
├─────────────────────────────────────────────────────────────┤
│  ANEL MÉDIO — ANEL DO PESO                                  │
│  SALA 3: CÂMARA DAS TÉCNICAS PERDIDAS (Biblioteca Selada)    │
│  • 12 pedestais com scrolls — 3 verdadeiros, 9 armadilhas   │
│  • Armadilha: Scroll falso = selo explosivo (INT/Forja)     │
│  • Pista: Scrolls verdadeiros ressoam com KI do jogador     │
│  • Recompensa: 3 Técnicas Ancestrais (ver abaixo — backlog) │
├─────────────────────────────────────────────────────────────┤
│  ANEL INFERIOR — ANEL DO ECO (entrada: Olho do Lago)        │
│  SALA 4: SALA DO GUARDIÃO — ESTÁTUA DO MESTRE (B12)         │
│  • Guardião da Última Vigília (conforme personagens-e-mobs) │
│  • Teste 1: FOR/CON — suportar peso (batida frontal)        │
│  • Teste 2: AGI/PER — desviar varredura lateral (sinal no piso)│
│  • Teste 3: INT/VON/KI — enigma da Cisão (ou recuo ritual)  │
│  • Falha = ajoelha e expõe núcleo; teleport entrada se ignition│
├─────────────────────────────────────────────────────────────┤
│  CÂMARA CENTRAL — SARCÓFAGO & SALA DE RECUPERAÇÃO           │
│  • Sarcófago flutuante — corpo intacto, KI preservado       │
│  • Sarcófago: Selo, Página do Mestre Antigo e relíquia       │
│  • Jardim: Água da Vida (cura total), Árvore de KI (recarga)│
│  • **Selo do Mestre** — abre porta para Cidade Submersa     │
│  • Saídas de volta ao Pântano e porta à Cidade Submersa    │
└─────────────────────────────────────────────────────────────┘
```

### 4.2 Armadilhas Legíveis — Design "Justo"

| Armadilha | Sinal Visual/Auditivo | Atributo Testado | Consequência | Contramedida |
|-----------|----------------------|------------------|--------------|--------------|
| Setas Envenenadas (Sala 1) | Runas brilhantes no piso seguro; cheiro de alquimia | PER (detectar), AGI (esquivar) | Veneno forte (DoT CON/KI) | Seguir runas / Antídoto prévio |
| Ilusão de Reflexo (Sala 2) | Espelhos tremem levemente; som de respiração própria | VON (resistir), KI (ver através) | Dano %HP + KI drenado | Meditar por 3 s na área indicada |
| Scrolls Explosivos (Sala 3) | Scrolls falsos têm poeira; verdadeiros pulsam KI | INT (analisar), Forja (desarmar) | Explosão KI (área) + alerta guardião | KI Sense / Forja 4+ desarma |
| Chuva de Lâminas (Sala 4) | Estátua levanta braço; pó cai do teto | AGI (esquivar), PER (ver padrão) | Corte múltiplo (sangramento) | Observar a sequência e sair da faixa marcada |
| Enigma da Cisão (Sala 4) | Voz antiga ecoa; runas giram no chão | INT (lore), VON (convicção), KI (resonar) | Teleport saída + -50% KI max temporário | Saber lore (Livro/NPCs) / KI alto |

> **Princípio:** Toda armadilha tem **pista ambiental** (visual, auditiva, olfativa) + **atributo claro**. Jogador atento evita 100%.

### 4.3 Estelas & Lore (Entregável para Narrative Writer)

| Estela | Conteúdo Resumido | Pista de Jogo |
|--------|-------------------|---------------|
| 1. Origem | Mestre "Wu Liang" unificou 7 clãs antes da Cisão | — |
| 2. Filosofia | "KI não tem lado; a lâmina escolhe o corte" | Dica: técnicas mistas funcionam aqui |
| 3. A Cisão | Discípulos divididos: "Rocha" vs "Água" | Explica rivalidade Penhasco vs Maré |
| 4. A Raiz (E-T02) | O mestre descreve como a raiz racha a pedra | Estela de **T02 · Raiz que Racha a Pedra**, perto de Ruan das Fendas |
| 5. A Garça (E-T04) | O mestre descreve o giro em campo aberto | Estela de **T04 · Garça que Gira** |
| 6. O Guardião | Estátua testa "Coração, Mente, Corpo" — não força bruta | Puzzle > DPS |
| 7. A Herança | "Quem tocar meu sarcófago carrega o fardo da união" | Pista da Página do Mestre Antigo no sarcófago |

O Vigia dos Entalhes (B11) reage a quem cruza E-T02 e E-T04 sem parar. Os sinais no piso e a pausa entre as leituras permitem atravessar. Os textos das outras estelas são propostas de contexto e pistas ambientais.

### 4.4 Técnicas Ancestrais (Sala 3 — Propostas de Backlog)

> **Regra do pacote:** Apenas **T01 a T08** (conforme `docs/design/murim/tecnicas/01-artes-marciais-e-combos-secretos.md`) são as oito técnicas secretas canônicas deste pacote. As técnicas abaixo são **propostas de backlog** — não marcam implementação, não impõem lore/estelas ao roteiro, e seus requisitos duros (FOR 14+, PER 14+, etc.) estão fora do escopo atual.

| Técnica | Tipo | Atributos | Efeito | Restrição (backlog) |
|---------|------|-----------|--------|---------------------|
| **Corte do Vento e da Rocha** | Híbrida/Ofensiva | FOR, AGI, KI | Combo: golpe físico + onda de choque ar/terra (área cônica) | Requer FOR 14+ AGI 14+ |
| **Manto da Montanha e Maré** | Híbrida/Defensiva | CON, VON, KI | Escudo: absorve físico (Rocha) + KI (Maré); reflete 20% | Requer CON 14+ VON 14+ |
| **Olho que Vê Profundezas** | Sensorial/Utilidade | PER, INT, KI | Vê KI, vida, intenções, armadilhas através de paredes (raio 30m) | Requer PER 14+ INT 14+ |
| **Passo do Fundador** | Movimento/Utilidade | AGI, INT, KI | Teleporte curto (15m) deixa imagem residual que ataca | Requer AGI 14+ INT 14+ |
| **Respiração do Mundo** | Interna/Cura | CON, INT, KI | Cura %HP/KI baseado em atributos mais baixos (equilíbrio) | Requer CON 12+ INT 12+ |

> **Integração (backlog):** Se implementadas futuramente, entrariam no Livro de Técnicas como "Perdidas / Ancestrais" com desbloqueio visual especial. Coordenar com **Martial Arts & Ki Designer** quando priorizadas.

### 4.5 Guardião — Guardião da Última Vigília (B12, Estátua do Mestre em Combate Ritual)

> **Alinhamento canônico:** Conforme `docs/design/murim/personagens-e-mobs/01-mestres-npcs-e-mobs.md`, **B12 · Guardião da Última Vigília** é o guardião da sala final da Tumba. Defende com batida frontal e varredura lateral; cada postura ergue um ombro diferente e acende o desenho correspondente no piso. Após duas ações, ajoelha no centro e deixa o núcleo exposto. Concluir as provas abre o sarcófago. Lá o jogador encontra uma única vez o **Selo do Mestre**, chave de pedra morna que permanece no inventário, abre a porta para a Cidade Submersa e habilita a encomenda F07.

| Fase | Mecânica (leitura de sinal) | Atributos | Falha | Sucesso |
|------|----------------------------|-----------|-------|---------|
| 1. Batida Frontal | Ergue ombro direito → desenho no piso acende faixa de impacto | FOR, CON (suportar/empurrar) | Empurrão forte + sangramento | Pilar vira ponte p/ fase 2 |
| 2. Varredura Lateral | Ergue ombro esquerdo → desenho no piso acende arco de varredura | AGI, PER (ler + desviar) | Corte profundo (sangramento forte) | Estátua ajoelha, expõe núcleo |
| 3. Núcleo Exposto / Enigma | Ajoelhado no centro; opção: golpear núcleo OU recuar e responder enigma da Cisão (INT/VON/KI) | INT, VON, KI (ou FOR/CON/AGI para golpe) | Se enigma: teleport saída, -50% KI max 30 min; Se golpe errado: contra-ataque final | Acesso à câmara do sarcófago |

> **Nota:** A via sem duelo usa as pistas das estelas e a leitura dos sinais. A via de combate permite golpear o núcleo exposto na fase 3. A passagem funciona com os atributos atuais. Construtos menores e fantasmas ficam no backlog.

### 4.6 Sala de Recuperação & Recompensas

| Recompensa | Tipo | Detalhe |
|------------|------|---------|
| **Selo do Mestre** | Chave permanente | Abre a porta para a Cidade Submersa e habilita F07 |
| **Página do Mestre Antigo e Espada do Mestre** | Pista e relíquia proposta | Encontradas no sarcófago após as provas |
| **Herança de KI do Fundador** | Proposta futura | Bônus permanente de Ki a avaliar |
| **Técnica Suprema (Escolha 1)** | Proposta futura | "Unificação: Rocha e Maré" (Ofensiva) OU "Equilíbrio Perfeito" (Defensiva) OU "Verdade do Fundador" (Sensorial) |
| **Água da Vida** | Consumível (1) | Cura total HP/KI/Status; renasce em 7 dias no jardim |
| **Fragmento da Estela Mestra** | Key Item | Desbloqueia entrada alternativa na Caverna N3; lore extra |
| **Título: "Herdeiro do Fundador"** | Social | NPCs reagem diferente; acesso a diálogos ocultos em Penhasco e Maré |

### 4.7 Integração com Sistemas

| Sistema | Ponto de Toque |
|---------|----------------|
| **Livro de Técnicas** | T02 e T04 são as descobertas da Tumba. O capítulo de técnicas ancestrais fica no backlog |
| **KI** | Jardim como ponto de recuperação. A herança permanente fica no backlog |
| **Atributos** | Provas com sinais visuais e caminhos pelos atributos atuais |
| **Lore/Narrativa** | Estelas contam história da Cisão; dialogos NPCs mudam pós-tumba |
| **Reputação** | Título afeta Penhasco (+20) e Maré (+20) — primeira ponte real entre rivais |
| **Craft/Forja** | F07 usa o Pino de bronze antigo de B11 e exige a conclusão das provas. A oficina confere o Selo do Mestre, que permanece com o jogador |

---

## 5. Cais da Lanterna

> **Função:** Ponto de conexão logística e narrativa entre 4 biomas: Serra (Montanha), Costa (Litoral), Pântano da Névoa Negra, Subterrâneo (via Caverna)  
> **População:** ~1.500 (majoritariamente civis, mercadores, guias)  
> **Governança:** Conselho de 5 Mestres de Guilda (Comércio, Navegação, Mineração, Ervas, Informação)  
> **Neutralidade:** Território neutro — clãs/seitas não impõem lei, apenas influência

### 5.1 Layout & Pontos de Interesse

```
┌─────────────────────────────────────────────────────────────┐
│  DISTRITO DO PORTO (Norte)                                  │
│  • Cais Principal: Navios Costa ↔ Vila / Barcas Subterrâneo │
│  • Alfândega Neutra: Taxa fixa 5% (sem suborno de clãs)     │
│  • Armazém Compartilhado: Guarda itens (inclui dungeon loot)│
├─────────────────────────────────────────────────────────────┤
│  PRAÇA CENTRAL — MERCADO DAS QUATRO ESTAÇÕES                │
│  • Barracas sazonais: Ervas Pântano (Primavera), Minério    │
│    Serra (Verão), Pérolas Costa (Outono), Peles Subterrâneo │
│    (Inverno)                                                │
│  • Quadro de Avisos: Quests de escolta, caça, entrega       │
│  • Estátua do "Primeiro Guia" — marco de distância          │
├─────────────────────────────────────────────────────────────┤
│  DISTRITO DOS GUIAS (Sul)                                   │
│  • Guilda dos Caminhantes: Contrata guias p/ biomas         │
│    - Serra: Guia de Altitude (resistência fadiga)           │
│    - Costa: Barqueiro Noturno (rota secreta Maré)           │
│    - Pântano: Andarilho da Névoa (imune miasma)             │
│    - Subterrâneo: Mineiro Veterano (conhece atalhos)        │
│  • Estalagem "Encontro das Águas" — quartos, rumores, craft │
├─────────────────────────────────────────────────────────────┤
│  ENTRADAS DE BIOMA (Pontes/Portais)                         │
│  • LESTE → Trilha da Serra (2h a Cidade do Penhasco)        │
│  • OESTE → Barca Costa (1.5h a Cidade da Maré)              │
│  • SUL → Passarela do Pântano (3h a Pântano Névoa Negra)    │
│  • NORTE (Subsolo) → Elevador Caverna (30min a N1)          │
└─────────────────────────────────────────────────────────────┘
```

### 5.2 Serviços de Integração (Para Sistemas de Jogo)

| Serviço | Sistema | Detalhe |
|---------|---------|---------|
| **Armazenamento Compartilhado** | Inventário/Stash | 200 slots, acessível em todos hubs (sync via servidor) |
| **Guia de Bioma** | World Map/Travel | Reduz tempo viagem 30%; evita encontros aleatórios; custa ouro/reputação |
| **Quadro de Quest Cruzadas** | Quest System | Quests que exigem múltiplos biomas (ex: "Minério da Serra + Coral da Costa") |
| **Ferreiro Itinerante** | Forja/Craft | Forja itens básicos; encaminha para Penhasco (Aço-Nuvem) ou Maré (Venenos) |
| **Alquimista de Encruzilhada** | Alquimia/Esfolamento | Compra peles/minérios/ervas de todos biomas; vende kits universais |
| **Correio de Pombos/KI** | Comunicação | Envia itens/cartas entre hubs (tempo real: 10-30 min) |

### 5.3 Relações de Poder (Dinâmicas)

| Facção | Influência em Cais da Lanterna | Mecânica de Jogo |
|--------|---------------------------|------------------|
| Clã da Lâmina do Penhasco | **Alta** (fornece minério, protege rota Leste) | Desconto em equipamentos Penhasco; quests de escolta minério |
| Seita da Maré Oculta | **Alta** (controla rota Oeste, comércio noturno) | Acesso a venenos/antídotos; quests de infiltração |
| Clãs Eremitas (Pântano) | **Média** (fornecem ervas raras, guias) | Acesso a Pântano sem guia = reputação alta necessária |
| Mercadores Livres | **Média-Alta** (economia local) | Preços base; leilões semanais de itens dungeon |
| Aliança Ortodoxa | **Baixa** (embaixada pequena, monitora) | Quests de "purificação" = reputação ortodoxa, hostilidade Maré |

---

## 6. Conexões entre Biomas & Hubs (Mapa Lógico)

```mermaid
flowchart LR
    subgraph Montanha[Serra das Nuvens]
        CP[Cidade do Penhasco]
        CM1[Caverna N1 - Entrada Principal]
    end
    
    subgraph Litoral[Costa do Mar Interior]
        CM[Cidade da Maré]
        CM2[Caverna N1 - Entrada Secundária]
    end
    
    subgraph Transicao[Cais da Lanterna]
        VC[Cais da Lanterna]
    end
    
    subgraph Pantano[Pântano Névoa Negra]
        PN[Acampamento Eremita]
        BN[Boca da Névoa]
        OL[Olho do Lago]
    end
    
    subgraph Subterraneo[Subterrâneo]
        CM3[Caverna N2/N3]
        TM[Tumba de Mestre Antigo]
        CS[Cidade Submersa]
        Boss[Vermicularo]
        Emerg[Saída Emergência]
    end
    
    CP -->|Trilha 2h| VC
    CM -->|Barca 1.5h| VC
    PN -->|Passarela 3h| VC
    CM1 -->|Elevador/Trilha| CM3
    CM2 -->|Túnel Costeiro| CM3
    CM3 -->|Progressão| Boss
    Boss -->|Elevador Expresso| CP
    Boss -->|Túnel Colapsado| Emerg
    Emerg -->|Explosivo| PN
    PN <--> BN
    PN <--> OL
    BN <--> TM
    OL <--> TM
    TM -->|Selo do Mestre| CS
    CM -.->|Atalho futuro| TM
    CM3 -.->|Atalho futuro| TM
    VC -->|Armazenamento/Guildas| CP & CM & PN & CM3
```

### 6.1 Fluxos de Recursos & Progressão

| Fluxo | Origem → Destino | Recurso | Frequência | Uso Final |
|-------|------------------|---------|------------|-----------|
| Minério | Caverna N2 → Penhasco (Forja) | Aço-Nuvem | Diário (caravana) | Armas/Armadura T3 Clã |
| Ervas/Venenos | Pântano → Maré (Alquimia) | Coral Negro, Musgo | Semanal (barca noturna) | Veneno Coral Negro, Poções KI |
| Pérolas/Corais | Costa → Penhasco (Comércio) | Pérola KI, Coral Vivo | Sazonal (maré alta) | Craft joias KI, upgrades arma |
| Peles Minerais | Caverna N1/N2 → Cais da Lanterna (Mercado) | Pele Cristalina, Couro Rocha | Contínuo (aventureiros) | Armadura resistência KI/físico |
| Informação | Maré (Espiões) ↔ Penhasco (Batedores) | Rumores, Mapas, Segredos | Constante | Questlines cruzadas, lore |
| Fragmentos Estela | Tumba / Caverna N3 → Ambos Hubs | Lore, Chaves | Único (por personagem) | Desbloqueia técnica suprema |

---

## 7. Checklist de Integração (Para Outros Designers)

### 7.1 Martial Arts & Ki Designer
- [ ] Implementar **T01–T08** (8 técnicas secretas canônicas) conforme `docs/design/murim/tecnicas/01-artes-marciais-e-combos-secretos.md`
- [ ] Mapear descobertas: M01–M06 (mestres), estelas, treino, experimentação
- [ ] Técnicas de clã/seita/tumba extras (Corte Vertical, Passo Espuma, Palma Corrente, Manto Maré Morta, Respiração Abissal, 5 Ancestrais, 3 Supremas) = **propostas de backlog** — não marcam implementação
- [ ] Conferir Boca da Névoa e Olho do Lago como entradas principais da Tumba, acessíveis pelo Pântano

### 7.2 Murim Lore & Narrative Writer
- [ ] Escrever 7 Estelas da Tumba (texto completo + pistas) — alinhadas aos 3 anéis (Silêncio/Peso/Eco)
- [ ] Diários de mineiros (Caverna N1/N2) + fantasmas (N2)
- [ ] Rumores NPCs Cais da Lanterna (4 biomas)
- [ ] Diálogos Mestres/Anciãos: **Hana da Bainha Fria (M03)**, **Ivo do Barro Morno (M06)**, **Nami do Junco (M01)**, **Ruan das Fendas (M02)**, **Jori das Palafitas (M04)**, **Suyin do Sal Silencioso (M05)**
- [ ] Texto das Técnicas Ancestrais = **backlog** (não impõe ao roteiro)

### 7.3 Murim Character & Bestiary Designer
- [ ] Bestas Caverna (alinhadas a biomas): **Serra** B01 Cabra-de-Quartzo, B02 Milhafre de Pedra, B03 Discípulo da Areia Alta; **Pântano** B04 Garça da Água Escura, B05 Javali de Turfa, B06 Salteador do Junco Baixo; **Costa** B07 Caranguejo de Latão, B08 Enguia de Espuma, B09 Espadachim do Sino Partido; **Subterrâneo** B10 Lagarto de Ardósia, B11 Vigia dos Entalhes, **B12 Guardião da Última Vigília** (Tumba)
- [ ] Chefão Caverna: Vermicularo (3 fases, mecânicas visuais claras)
- [ ] Guardião Tumba: **B12 Guardião da Última Vigília** (batida frontal + varredura lateral, sinal no piso, ajoelha e expõe núcleo)
- [ ] NPCs-chave: **Mestres M01–M06** (ver personagens-e-mobs), 3 Anciãos Penhasco, 3 Anciãos Maré, 5 Mestres Guilda Cais da Lanterna
- [ ] Civis com personalidade: Ferreiro de Pico, Alquimista Maré, Guia Pântano
- [ ] Inimigos adicionais (construtos menores, fantasmas, cultistas) = **ideias futuras**

### 7.4 Game Designer (Loop & Progressão)
- [ ] Curva de XP/Recursos Caverna (N1→N2→N3→Boss) — entradas canônicas: Fenda do Vento/Poço da Forja/Poço dos Sinos (Serra) e Gruta do Farol/Poço da Maré/Fenda da Maré (Costa)
- [ ] Tempo de clear alvo: Caverna 1.5-2h, Tumba 45-60min
- [ ] Rotas de retorno: Elevador Expresso (Caverna); Boca da Névoa e Olho do Lago (Tumba)
- [ ] Economia: Preços Aço-Nuvem, Veneno Coral, Pérolas KI
- [ ] Reputação: Tabelas Penhasco/Maré/Vila/Pântano/Ortodoxa
- [ ] Questlines cruzadas: "Minério + Coral", "Guia Pântano + Estela", "Escolta Caravana"
- [ ] **Progressão canônica:** Costa → Pântano → Serra → Subterrâneo (rota do pescador) ou alternativas; chaves: Chave de Coral (Costa), Selo do Mestre (Pântano/Tumba), Chave de Bronze (Serra)

### 7.5 Tech Artist
- [ ] Marcadores visuais pátios: Rocha (pedra brilhante), Vento (partículas ar), Nuvem (névoa shader)
- [ ] Marcadores Maré: Viva (corrente azul 2D top-down, setas de fluxo, ilhas de repouso), Morta (água espelhada), Vermelha (partículas sangue)
- [ ] Armadilhas legíveis: Runas brilhantes, espelhos tremendo, scrolls pulsando, **sinais no piso do Guardião (B12)**
- [ ] Boss Vermicularo: Fases visuais claras, olhos de cristal alvo, lava bordas
- [ ] **B12 Guardião da Última Vigília**: Animações ombro direito/esquerdo + desenho no piso, ajoelhar + núcleo exposto
- [ ] Jardim Recuperação: Água da Vida shader, Árvore KI partículas
- [ ] **Selo do Mestre** visual + porta para Cidade Submersa

### 7.6 QA
- [ ] Checklist Caverna: Todos puzzles solucionáveis sem guia, elevador expresso funciona, saída emergência acessível, **entradas canônicas (3 Serra + 3 Costa) funcionam**
- [ ] Checklist Tumba: Armadilhas têm pistas, **B12 testes passáveis com leitura de sinal (não só build)**, Selo do Mestre abre Cidade Submersa, suprema = backlog
- [ ] Checklist Hubs: NPCs essenciais acessíveis (M01–M06 localizáveis), armazenamento sync, guias funcionam, reputação muda diálogos
- [ ] Checklist Integração: **T01–T08 aparecem no Livro**, craft receitas funcionam, drops bestas corretos (B01–B12)

---

## 8. Arquivos Gerados / Caminhos

| Conteúdo | Caminho Sugerido |
|----------|------------------|
| Este documento (mestre) | `docs/design/murim/vilas-e-dungeons/01-cidades-clas-e-tumbas.md` |
| Fichas Clã/Seita (detalhadas) | `docs/design/murim/vilas-e-dungeons/clas/penhasco.md`, `mare.md` |
| Layouts hubs (referência arte) | `docs/design/murim/vilas-e-dungeons/layouts/penhasco.png`, `mare.png`, `vila-cais.png` |
| Dungeon Caverna (dados) | `docs/design/murim/vilas-e-dungeons/dungeons/caverna-mineracao.json` |
| Dungeon Tumba (dados) | `docs/design/murim/vilas-e-dungeons/dungeons/tumba-mestre-antigo.json` |
| Tabelas reputação/recursos | `docs/design/murim/vilas-e-dungeons/tabelas/reputacao.csv`, `recursos.csv` |
| Estelas/Lore (texto puro) | `docs/design/murim/vilas-e-dungeons/lore/estelas-tumba.txt`, `diarios-caverna.txt` |

> **Nota:** Arquivos `.json`, `.csv`, `.png`, `.txt` são sugestões de estrutura para dados consumíveis pelo engine. Este `.md` é a fonte da verdade narrativa/design.

---

## 9. Resumo Executivo (Para Producer/CTO)

**Entregue:** Design completo de 2 hubs rivais (Penhasco/Maré), 2 dungeons Subterrâneo (Caverna 3 níveis + Tumba narrativa), hub de transição (Cais da Lanterna), integração 4 biomas.

**Pontos de Integração Críticos:**
1. **Técnicas Híbridas** (Penhasco + Maré + Ancestrais) → Requer Martial Arts + Ki + Livro Técnicas
2. **Recursos Cruzados** (Aço-Nuvem, Veneno Coral, Pérolas KI) → Requer Forja, Alquimia, Esfolamento, Mineração
3. **Progressão da Tumba** (Pântano → Tumba → Cidade Submersa com o Selo do Mestre)
4. **Reputação Dinâmica** (Penhasco vs Maré, Cais da Lanterna neutra) → Requer Quest System, Dialogue System
5. **Armadilhas Legíveis** (Tumba) → Padrão para futuras dungeons; QA validar "justo"

**Riscos Identificados:**
- Complexidade de builds híbridas (FOR+AGI, CON+INT, VON+PER) → Balanceamento fino necessário
- Duas entradas Caverna (Penhasco + Maré) → Level design deve garantir convergência justa
- Verificar ambas as entradas da Tumba pelo Pântano. Os atalhos da Costa e da mina ficam no backlog
- Economia de recursos cruzados → Playtest de inflação/deflação necessário

**Próximos Passos Recomendados:**
1. **Martial Arts & Ki Designer** prototipar 3 técnicas signatura por facção
2. **Game Designer** definir curvas XP/recursos Caverna N1-N3
3. **Tech Artist** bloquear layouts hubs + marcadores pátio/armadilha
4. **Narrative Writer** redigir estelas Tumba + diálogos rivais
5. **QA** escrever casos de teste "armadilha legível" + "build híbrida viável"

---

*Fim do documento — Spirit of Murin, Pacote Criativo 01*  
*Salvo em: `D:\Progr\SpiritOfMurin\docs\design\murim\vilas-e-dungeons\01-cidades-clas-e-tumbas.md`*