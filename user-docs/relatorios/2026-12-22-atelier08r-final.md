# 08R · A Alma da Planície

22/12/2026 · Encerramento do 08R e 08R.2 com aprovação estética definitiva. [Art Bible](../../design/art/art-bible.md) · [13 decisões](2026-12-19-atelier08r-decisoes.md) · [prancha ambiental](2026-12-19-atelier08r.html) · [campanha e fauna](2026-12-19-atelier08r2.md) · [portes](2026-12-19-atelier08r2.html#porte).

## Histórico revisado

Base de integração 8184d4c. Seis commits da tarefa, seguidos do fechamento documental. Revisão estática direta, sem revisor independente. O conjunto anterior ao fechamento abrange 56 arquivos, incluindo 38 fontes em src e dois arquivos de verificações.

| Commit | Escopo |
|---|---|
| 1e4bff6 | Auditoria, inventário, referências e opções artísticas |
| 4ab84e6 | Padrão procedural, Vale do Riacho, vegetação, água e Cais |
| 8d94fc2 | Comparação em 18 ambientes e roteiro |
| 0eb0bbf | Ciclos da fauna, terreno, riacho e oficina |
| d76b3b3 | Aproximações consecutivas, apoios e transições de voo |
| 0416667 | Porte misto, oclusão, sombras e saída dos patos |

## Conclusões

- **Jornadas.** Nova jornada e Continuar iniciam em Natureza Viva C. PNG por Shift+F4 ou pausa dura na sessão. A preferência legada permanece no perfil. F4 é independente. Não houve migração do formato de save.
- **Paisagem.** Confirmados os caminhos de desenho das 11 silhuetas e seis portes. Escolha estável por semente e posição. A paleta F e os micro-habitats usam sombra e umidade. O recorte considera copas além do pé e a máscara controla a transparência. Jardins das fachadas e contraluz de Brasa complementam o Cais. Preservada a referência do lago. O canal recebe interpolação própria e a lama usa ruído mundial.
- **Fauna.** Revisados deslocamento e contatos dos lobos, afastamento local dos cervos, projeção e mergulho dos falcões, relógio e busca de pouso dos faisões, registro da migração dos patos e liberação após saída da câmera. A posição aérea dos faisões não é gravada após descarregamento total. O percurso dos patos fora da vista continua abstrato.
- **Memória.** O gerador comum da campanha limita as chaves a 152 combinações de espécie, porte, perfil, densidade e luz. As 380 camadas possíveis representam até cerca de 20,1 MiB de pixels RGBA no orçamento conservador, sem máscaras, objetos, acervo auxiliar e custos do motor. O vento reutiliza texturas. A primeira visita pode preparar novos modelos. Não houve medição de FPS ou memória.

Nenhuma regressão adicional comprovada. Fechamento exclusivamente documental. Mantido o resultado da compilação de 0416667 com zero erros e dois avisos anteriores, CS0108 em InventarioCheck.cs e CS0219 em TechCheck.cs. Nenhum teste, simulação, Godot, jogo ou Painel executado nesta revisão.

## Validação funcional

Compilado e revisado. Validação no jogo aguarda o criador (checklist abaixo).

1. Continuar uma jornada antiga, comparar PNG e Código e retornar ao menu.
2. Percorrer lago, vau, lama, mata e Cais à noite. Conferir máscaras, queda, entalhes, vento e custo ao atravessar blocos.
3. Acompanhar perseguição, manada, mergulho e três fugas sucessivas de faisões. Seguir os patos até saírem da tela e conferir o retorno pela manhã.

[Lista completa, preservada sem marcar itens como executados](../tasks/testes-pendentes.md).

## Propostas futuras sem implementação

Ancestral de 175% e Gigante de 200% permanecem estudos. Também ficam para decisão futura as árvores espirituais milenares, o crescimento temporal da vegetação, a ecologia avançada da fauna, a migração completa dos patos, a reformulação das cavernas e masmorras e a das estruturas de maestria. Os estudos de répteis do 11E.5 permanecem separados.
