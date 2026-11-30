# Jazidas de Murim

## Começar por ferro e quartzo

Extraia o ZIP. Na raiz do repositório, aplique Ferro-e-Quartzo.patch com Git. No PowerShell, ajustando o caminho da pasta extraída:

```powershell
git apply --check "D:\Downloads\Jazidas-Murim\Ferro-e-Quartzo.patch"
git apply "D:\Downloads\Jazidas-Murim\Ferro-e-Quartzo.patch"
```

O patch contém os arquivos completos. Ele move as duas definições antigas de rochas para minerios, mantém os IDs rocha_ferro e rocha_quartzo nas médias e adiciona os quatro IDs de porte pequeno e grande. A pasta 01-Ferro-e-Quartzo contém os mesmos fontes para consultar ou integrar manualmente. Na instalação manual, mova os dois JSONs antigos para a nova pasta antes de usar as definições atualizadas, pois o catálogo lê todas as subpastas.

Os tamanhos repartem o peso anterior de cada habitat em 50%, 35% e 15%. A média mantém dureza, XP e saque anteriores. A pequena leva menos golpes e rende menos. A grande exige mais trabalho e pode render mais. O ferro permanece nos drops garantidos. O quartzo continua no bônus de sorte. Chances-base por porte: 8%, 12% e 22%; quantidades quando o bônus sai: 1, 1 e 2.

## Adicionar os outros dez tipos

Com a primeira etapa instalada, use os mesmos dois comandos com Dez-Novos.patch. Ele adiciona 30 jazidas e registra os dez materiais no inventário. A integração manual usa os arquivos de 02-Dez-Novos e o trecho itens.patch que está nessa pasta. Receitas e equipamentos podem depois consumir os IDs minerio_cobre, minerio_estanho, minerio_prata, minerio_ouro, minerio_chumbo, minerio_zinco, minerio_carvao, minerio_jade, minerio_ametista e minerio_cinabrio.

## Onde editar

Cada desenho mora em src/Elements/Minerios/<material>/ e cada definição em assets/data/elements/minerios/<material>/. Cada classe tem sua própria malha de pixels e paleta. JazidaArt.cs desenha essas linhas, anima os brilhos e controla rachaduras, impacto e desmoronamento. A família permanece rocha para a picareta e para o gerador existente. As pranchas são referências visuais.
