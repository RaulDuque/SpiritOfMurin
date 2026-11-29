# Pedido 20 — T08c: Gafanhoto-Lâmina e Louva-a-Deus Jade

*Enviado em 2026-11-29. Texto integral do criador. Relatório: [2026-11-29-t08c-gafanhoto-louva-deus.md](../2026-11-29-t08c-gafanhoto-louva-deus.md).*

**Respostas às decisões (uma por vez):**
1. Prancha dos dois insetos: **aprovada como está**.
2. Aparo: **criar o aparo agora**.
3. Raro: **5% por indivíduo**.
4. Pata Serrilhada: **equipável agora** (prancha da arma aprovada).

```text
T08c do SpiritOfMurin — Gafanhoto-Lâmina e Louva-a-Deus Jade

1. Confira as duas pastas e prepare o trabalho

Minha pasta para editar e jogar é D:\Progr\SpiritOfMurin. Já rodei `git pull` e `git status --short --branch` nela. Estou fazendo alterações manuais e quero continuar usando essa pasta enquanto você trabalha.

Rode `git worktree list`, atualize as referências remotas com `git fetch origin` e confira a branch, o commit e as alterações locais de cada pasta. Explique em poucas linhas por que existe D:\Progr\SpiritOfMurin-t08, qual pasta estou usando para jogar e qual você usará para desenvolver.

Se D:\Progr\SpiritOfMurin-t08 for o worktree da entrega anterior, estiver limpo e o trabalho já estiver publicado, reutilize-o. Crie ali a branch da T08c a partir da `origin/main` atualizada e confirme que ela contém a T08b. Preserve minhas edições, meus arquivos de arte e minha jornada. Se encontrar trabalho local que uma operação possa sobrescrever, diga em qual pasta e em quais arquivos antes dessa operação.

2. Desenvolva e entregue a T08c

Leia GUIA.md, docs/elementos/PADRAO.md, user-docs/tasks/README.md, user-docs/tasks/T08-fauna-expandida-chefes.md e os relatórios da T08a e T08b. Execute apenas a T08c nesta rodada.

Objetivo jogável
Quero encontrar um tufo de capim aparentemente quieto, ver o Gafanhoto-Lâmina dobrar as patas, perceber quando ele decidiu onde pousar e sair desse ponto a tempo de contra-atacar. Ao encontrar o Louva-a-Deus Jade, quero distinguir pelo movimento das patas a pausa entre os dois golpes e a abertura que vem depois do segundo.

Decisões e prévia visual
Confira no código se o jogador já tem um comando de aparo utilizável em combate. Se existir, mostre como o encontro com o Louva-a-Deus pode ensiná-lo. Se faltar, apresente uma decisão: criar o aparo agora ou usar o encontro para treinar esquiva e contra-ataque. Explique como cada escolha afeta os controles e espere minha resposta antes de implementar essa parte.

Prepare uma prancha HTML em user-docs/relatorios/ com os dois insetos entre o capim da Planície, no tamanho real do jogo e ampliados. Mostre o gafanhoto em repouso, preparando o salto, no ar e pousando. Mostre o Louva-a-Deus em guarda alta, no primeiro golpe, na pausa e no segundo golpe. Quero reconhecê-los pela silhueta mesmo quando o verde do corpo se aproxima do verde da grama. Passe o caminho da prancha no Windows e apresente uma decisão por vez. Para o raro, confirme comigo a chance e se o sorteio ocorre por indivíduo ou por encontro. Os 5% da víbora e da tartaruga foram uma decisão específica da T08b.

Gafanhoto-Lâmina
Use a ficha como base: inseto territorial de capim alto, ativo no período quente do dia, com níveis sugeridos de 2 a 4. Ao perceber o jogador, ele dobra as patas, fixa o ponto onde o viu e salta até lá. A sombra deve permitir ler a trajetória. O contato e o dano acontecem na aterrissagem, uma vez por pouso. Se eu sair da linha, ele erra e fica vulnerável enquanto recupera o equilíbrio. Ao me afastar do território, quero vê-lo voltar ao tufo. Teste essa leitura com a assistência desligada, inclusive andando de lado e na diagonal atual do jogo.

Louva-a-Deus Jade
Dê ao raro uma postura defensiva própria. Entre o primeiro e o segundo golpe, a pata recolhida deve indicar que ele ainda vai atacar. Depois do segundo, a mudança de postura deve mostrar que posso entrar. Faça cada golpe ter seu próprio momento de contato. Aplique a decisão sobre aparo e confira também a esquiva. Deixe em dados editáveis o alcance de cada golpe, os tempos de preparação, a pausa e a recuperação.

Materiais, persistência e edição manual
Disponibilize Quitina Leve e Pata Serrilhada conforme a ficha. Use as proficiências que já existem e explique na bolsa como obter cada material. Registre a Pata Serrilhada como futura lâmina improvisada. Se quiser torná-la equipável já nesta entrega, apresente essa escolha antes.

Ao sair do bloco, voltar, meditar ou continuar uma jornada, preserve a identidade da criatura, o resultado do sorteio do raro e as partes já recolhidas. Quando uma carcaça estiver perto de uma erva ou pegada, use a seleção de interação da T06.

Organize desenho, comportamento e dados por espécie. Na Inspeção, quero visualizar as poses e ajustar os tempos pelo fluxo já usado para a fauna. Indique os arquivos em que posso editar as patas, as lâminas, a sombra do salto e a pausa do raro. Coloque os dois no Mapa de Testes para comparação direta e documente um percurso natural para encontrar o gafanhoto na campanha.

Testes e fechamento
Use saves isolados, as sementes 20261126 e 777 e a jornada antiga. Cubra o salto que acerta, o salto que erra depois de fixar o alvo, o contra-ataque na aterrissagem, o retorno ao tufo, os dois contatos do raro, a coleta única e a persistência. Confira que a clareira inicial e os encontros anteriores continuam acessíveis nas duas sementes.

Consulte no relatório da T08b as falhas do coelho, das técnicas seladas e da persistência do faisão. Quando um teste depender de acertar um animal específico, registre o alvo pretendido, o alvo atingido, a distância, a direção e possíveis interceptações. Isso permite distinguir uma falha de colisão de um tiro que realmente encontrou outro animal pelo caminho.

Depois das correções, rode a bateria completa pelo PainelDeTestes.exe, com janela no monitor 2, sobre a revisão candidata à publicação. Registre o hash testado, as verificações aprovadas e os códigos de saída. Identifique separadamente as repetições isoladas. Se o código mudar depois, informe qual revisão recebeu cada teste.

Entregue dois vídeos curtos, capturados só do viewport: o gafanhoto errando o salto seguido do meu contra-ataque e o Louva-a-Deus executando a sequência completa. Atualize o relatório, o guia de edição e o índice de tasks. Feche com /subir-git e me passe os links dos commits e das evidências.

Por último, diga o caminho exato do PainelDeTestes.exe que contém a versão publicada e se minha pasta principal já está nessa revisão. Inclua um roteiro curto pelo Painel → Jogar. Deixe a T08d, da raposa e sua interação com o coelho, indicada como próxima tarefa.
```
