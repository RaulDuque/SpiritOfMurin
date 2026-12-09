# Relatório — Trilha do Riacho, Juca e retorno ao Cais

**Estado** Traçado, arte procedural, Juca e entrada pela Galeria implementados e compilados. Validação de jogo pendente.

## Objetivo

Chegar ao Cais por sinais da paisagem, encontrar Juca no horário previsto e ter um motivo para voltar. A pista de Tomé sobre a víbora é um desvio opcional.

## Decisões

- 2026-12-07 — prancha atual e etapa de traçado aprovadas. Inclusão de src/Save/SaveGame.cs aprovada para persistência da rota.

## Implementação

- Traçado em src/Plains/PlainsGenerator.Trail.cs. A rota usa a margem oeste como preferência, só cruza água transitável, evita escavações existentes e lugares protegidos e não altera o terreno. src/Plains/PlainsGame.cs e src/Plains/WorldState.cs integram o resultado à jornada. src/Save/SaveGame.cs guarda os ladrilhos junto com o restante do save.
- dotnet build --nologo — compilou com 0 erros e 4 avisos em outros arquivos.
- A integração dos elementos visíveis está descrita na seção abaixo.
- Pendente — verificar a regra do primeiro vau acessível em todos os desvios. O traçado atual privilegia a margem oeste por custo de percurso.

## Roteiro de aceitação

Em rodada autorizada, comece no despertar em três sementes (20261126, 777 e uma aleatória registrada). Observe se a pessoa encontra o Cais, interpreta a pista e escolhe o próximo destino. Confira Juca pela manhã e fora do horário, passagem no vau, meditar e continuar e rota após obstáculo. Use uma jornada de teste por semente e registre o ponto de desorientação.

## Evidência e fechamento

- NÃO RODOU — aguarda solicitação do criador.
- Ao fechar, registrar semente, resultado, evidência, pendências e link do relatório oficial.

## Integração visual e Juca

- Chão da rota contínuo entre blocos, água do vau preservada, poste e camada da trilha no mapa e minimapa nos blocos descobertos.
- Juca reaproveita a ação de interação e o caderno e tem rotina guiada pelo relógio. A arte é procedural, com passos e pose do covo. O assobio tem som posicional e aviso em texto. Rastreamento revela as marcas recentes de sandália.
- A Galeria oferece uma placa para o primeiro vau. O Laboratório fica vazio.
- Ramais curtos com pilha de três seixos junto à rota principal. Juca procura um desvio de até três ladrilhos quando encontra uma escavação e volta se não houver passagem. Esses casos aguardam verificação em jogo.
- NÃO RODOU — jogo e testes. Compilação final passou com 0 erros e 4 avisos fora dos arquivos editados. A leitura a 1× e 3×, as três sementes e o retorno pelo primeiro vau acessível aguardam validação.


## Revisão da chegada ao Cais

A trilha visível usa até 20 ladrilhos contíguos da aproximação final ao portão. Jornadas antigas mantêm o trecho final da rota gravada. O caminho está mais estreito, com terra batida desenhada no código e pedras nos trechos de vau que ainda fizerem parte da rota.

Juca segue para o Cais de manhã, cruza o portão norte, percorre as ruas e retorna pelo mesmo acesso quando termina o horário na vila.
