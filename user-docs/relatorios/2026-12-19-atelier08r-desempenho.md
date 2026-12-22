# 08R · Avaliação técnica preliminar

Sem medições de FPS, memória do processo ou chamadas reais. Os números seguintes são limites aritméticos ou hipóteses de planejamento para Godot C#.

## Custo que já existe

NaturezaViva.Desenhar mantém Modelos por família, densidade, hv % 6 e lado iluminado. No domínio normal são 2 × 3 × 6 × 2 = 72 chaves. Pinheiros de 76–95 px e salgueiros de 59–70 px pela fórmula de altura. VolumeKit.Pagar solicita 2 ou 3 unidades. Sem orçamento, Retomar agenda nova tentativa, reutiliza a luz oposta ou recorre a FloraCodigo. Isso permite troca transitória de forma, sem provar oscilação na sessão. Não multiplicar o cache por hora, posição, chuva ou matiz.

WorldElement agenda redesenhos animados em torno de 45 ms, cerca de 22 por segundo por elemento ativo. Com 100 elementos seria da ordem de 2.200 pedidos por segundo se todos animassem, sem equivalência direta a chamadas de GPU. Preservar desconexão de Mudou e validade dos nós em PlainsShadows. ChunkGround.Bake e a infraestrutura de streaming já permitem separar trabalho pesado do desenho móvel.

## Cenários de orçamento

|Hipótese explícita|Estimativa sem mipmaps|Decisão|
|---|---|---|
|72 modelos com 4 camadas RGBA8 de 96 × 96|10,125 MiB por cópia completa|Preferir recortes úteis e compartilhar atlas. Verificar também cópias CPU e margens.|
|Uma nova superfície RGBA8 de 512 × 512 por bloco|1 MiB por bloco, 49 MiB para 7 × 7|Evitar uma segunda superfície inteira. Compor chão estático na já existente.|
|Máscara R8 a cada 4 px em 512 × 512|16 KiB por bloco, 784 KiB para 49|Usar apenas onde a borda exigir, contabilizar halo à parte.|
|200 tufos por bloco em 25 blocos|5.000 comandos individuais se cada tufo emitir um desenho|Agrupar por atlas e ordem. Com duas famílias por bloco seriam 50 lotes ideais, antes de quebras por material e ordenação.|

Meta inicial proposta de até 16 MiB adicionais de texturas residentes para flora, sujeita a medição. Nenhum desses valores constitui garantia. O custo real inclui importação, geometria, materiais, cópias temporárias e filas.

## Ordem de implementação após aprovação

1. Resolver estilo uma vez na entrada. Reutilizar as matrizes e os limites atuais. Pré-aquecer apenas modelos demandados pelo entorno, sob o orçamento já existente.
2. Gerar decoração em coordenadas mundiais na fila de blocos. Consolidar solo, desgaste e resíduos imóveis no passe estático. Invalidar só a vizinhança afetada por corte ou escavação. Descartar resultados tardios pelo identificador de geração do bloco.
3. Aplicar culling pelo retângulo expandido pela maior copa e projeção. Separar por plano de profundidade e material. Considerar MultiMeshInstance2D para tufos repetidos sem ordenação individual. Manter árvores, oclusão do jogador e recursos interativos no fluxo ordenado.
4. Atualizar vento e luz por campos compartilhados. Shader simples de deslocamento apenas se o custo CPU justificar e a raiz continuar fixa no pixel. Evitar materiais por planta, LINQ, novos vetores de dados, listas ou texturas por quadro. Reutilizar buffers e limitar folhas e gotas.
5. No descarregamento, cancelar filas, soltar referências e sinais do bloco, preservar texturas ainda compartilhadas. Limitar caches novos por bytes e uso recente. Evitar liberar manualmente recursos compartilhados ainda desenhados.

Validação futura, com autorização separada, deve comparar tempo de quadro p50 e p95, memória após percursos repetidos, filas, objetos, chamadas e transparência em campo, Cais e bosque chuvoso, alternando PNG e Código. Nenhuma dessas verificações foi executada.

[Prancha](2026-12-19-atelier08r.html) · [Auditoria](2026-12-19-atelier08r-flora.md) · [Decisões](2026-12-19-atelier08r-decisoes.md)
