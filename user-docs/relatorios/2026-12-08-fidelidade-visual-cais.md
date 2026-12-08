# Cais da Lanterna — progresso publicado e plano de fidelidade visual

## Estado jogável

A branch `codex` recebeu a correção de câmera ao entrar nas casas em [52a3bd6](https://github.com/RaulDuque/SpiritOfMurin/commit/52a3bd6) e os retoques no pátio, oficina, portão, telhados e calçamento em [2ec2509](https://github.com/RaulDuque/SpiritOfMurin/commit/2ec2509). O remoto foi confirmado antes de preparar o pacote. A pasta `exemple-visual/` segue ignorada e as imagens locais da comparação ficam fora do repositório.

`dotnet build` passou com zero avisos e zero erros nesta publicação. Não houve nova rodada automatizada ou percurso. Foi feita uma captura controlada em janela do Godot, semente 20261126, cerca de 13h, F8 sem HUD, para servir de base visual.

## Resultado da análise

A referência tem 4.064.256 pixels. A captura nativa do jogo tem 331.776. A cerca ocupa uma forma de razão aproximada 1,58 na referência e 1,04 na captura atual. Além de proporção, a ilustração concentra os elementos de trabalho em torno da praça e estende horta, depósito e cercados à margem. Essas relações de posição explicam parte do que resta mesmo com objetos individuais mais detalhados.

Foram medidos dez recortes por material, anotados marcos aproximados no chão e criado um script local que reproduz as amostras. Foram escritos 19 prompts com especificação, etapas, arquivos e aceite. A abordagem prioriza arte 2D em camadas, mantendo o C# para composição, interação, navegação, física e saves. Render 3D ortográfico entra como alternativa por peça para formas que precisam de múltiplas vistas coerentes.

A pesquisa de ferramentas foi documental. A prova de conversão externa e os novos assets estão descritos nos prompts. O alvo é a comparação visual ao mesmo enquadramento, seguida da integração jogável.

- [Índice dos prompts](../../promp-codex/06-cais-fidelidade-visual/README.md)
- [Medições e método](../../promp-codex/06-cais-fidelidade-visual/MEDICAO.md)
- [Ferramentas pesquisadas](../../promp-codex/06-cais-fidelidade-visual/FERRAMENTAS.md)
