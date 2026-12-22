# 08R · Paisagismo do Cais da Lanterna

Na imagem 1 o desembarque separa água e terreno. Nas 2 e 3 as construções já distinguem as atividades, mas boa parte do chão mantém o mesmo tratamento. Em src/Plains/PlainsGenerator.Village.cs, StampVillage (245 em diante) respeita a implantação gravada, usa grama no interior e força características vazias na área. Isso suprime sorteios comuns. Em PlainsGame.Village.LargerCais.cs, BuildLargerCais já prevê Jardineira, Canicos e Lenha. Marcos 0b815db, c03d78e e 2b82fc1. Reutilizar esses pontos antes de acrescentar detalhes.

**Recomendação 08B.** Ancorar decoração em construções já posicionadas, sem repovoar o perímetro ao acaso. A versão mínima só trata rodapés. A versão densa arrisca confundir jardim, coleta e interação.

|Área|Intervenção proposta|Preservar livre|
|---|---|---|
|Portões|Pedra polida no eixo, capim curto na cerca e pinheiro lateral. Lanterna vermelha como primeiro foco luminoso.|Eixo da Trilha e saída de Juca.|
|Praça e poço|Pedras claras irregulares sob passos, musgo na face úmida, sombra lateral e pequena jardineira atrás do poço.|Anel de encontro e acesso frontal.|
|Casas|Alternar ameixeira, cerejeira e pessegueiro por quintal. Vasos de cerâmica, trepadeira parcial, flores baixas e detalhe de soleira.|Portas, varais, placas e rostos.|
|Mercado|Terra batida sob tendas, arbusto baixo atrás, vasos em uma ponta e folhas secas longe das bancas.|Mercadorias e fila de atendimento.|
|Ferreiro|Cascalho escuro, madeira já empilhada e parede mais fria na base. Vegetação só na lateral oposta à forja.|Brasa, bancada e área de trabalho.|
|Curral|Palha irregular, terra escura junto ao bebedouro e ervas fora da cerca.|Entrada, animais e circulação.|
|Plantações|Alternar folha larga, fileira estreita e terra recém-regada. Desgaste entre canteiros.|Colheita e limites existentes.|
|Píer|Caniços laterais, raiz de salgueiro e reflexo interrompido em estacas.|Pranchas, barco, pesca e amarração.|
|Santuário|Jardim de pedras, cipreste único e musgo escasso. Estudo complementar sem nova luz.|Altar e linha de aproximação.|

Aplicar máscara de exclusão pelas entradas reais, rotas, portões e pontos interativos antes de sortear. Onde faltar espaço, omitir o adorno. A prancha usa composições aproximadas com arte do acervo. Não posiciona novamente prédios, não altera navegação e não grava decoração em saves.

[Prancha](2026-12-19-atelier08r.html) · [Auditoria](2026-12-19-atelier08r-flora.md) · [Decisões](2026-12-19-atelier08r-decisoes.md)
