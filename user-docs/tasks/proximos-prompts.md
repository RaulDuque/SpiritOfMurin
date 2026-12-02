# Próximos prompts (prontos para mandar)

*Escrito em 2026-11-30, no fim da T09; atualizado no fim da T08h, da T10, da T11 e da T12. A ordem vem de [README](README.md) → "Ordem das próximas entregas":*
1. ~~**T08h (patos)**~~: feita em 2026-11-30;
2. ~~**T10 (pá, escavação e prospecção)**~~: feita em 2026-11-30;
3. ~~**T11 (cavernas, Gruta do Eco)**~~: feita em 2026-12-01;
4. ~~**T12 (Masmorra do Eco)**~~: feita em 2026-12-02;
5. ~~**T13 (reinos de cultivo e trava do nível 10)**~~: feita em 2026-12-02;
6. **T06b → T20 → T19 → T18b → T05b → T18c**, e a **T12b** a qualquer momento: prompts no fim de cada ficha (lista abaixo).

*A T08j (inimigo humano, elite e chefe) continua presa à T14.*

**Regras comuns a todos** (o CLAUDE.md manda; repetidas aqui para o prompt ficar completo):
- **Ponto de partida e leitura:** comece pelo `origin/main` atualizado e leia GUIA.md, CLAUDE.md, user-docs/tasks/README.md, o
  arquivo da tarefa e docs/elementos/PADRAO.md.
- **Worktree:** trabalhe num worktree separado. Antes de publicar, veja se a main andou e integre, preservando a arte do
  criador. Remova só o seu worktree temporário, depois do push e limpo.
- **Testes:** não crie nem execute testes, não rode o Painel nem protocolos, não abra o jogo, não gere capturas nem
  vídeos. Faça uma única compilação final (`dotnet build`); se falhar, corrija e compile de novo. Registre o que conferir
  em user-docs/tasks/testes-pendentes.md.
- **Decisões:** valores reversíveis vão em dados. Uma decisão que mude combate, economia ou jornada vira pergunta objetiva,
  e as partes independentes continuam.
- **Fechamento:**
  - relatório em user-docs/relatorios/ + índice, com a tabela "quero mudar isto → arquivo → campo";
  - commits atômicos e push para a main;
  - na resposta: o link do commit, o do relatório e "Implementado e compilado. Testes aguardam solicitação do criador."
    (só se a compilação passou).

---

## T08h — Patos no lago ✓

*Executada em 2026-11-30 ([relatório](../relatorios/2026-11-30-t08h-patos.md)); o pedido usado está em
`user-docs/relatorios/prompts/27-t08h-patos.md`.*

---

## T10 — Pá, escavação e prospecção ✓

*Executada em 2026-11-30 ([relatório](../relatorios/2026-11-30-t10-escavacao.md), [GDD](../../design/gdd/escavacao.md)); o
pedido usado e as quatro decisões estão em `user-docs/relatorios/prompts/28-t10-pa-escavacao.md`.*

---

## T11 — Cavernas geradas e a Gruta do Eco ✓

*Executada em 2026-12-01 ([relatório](../relatorios/2026-12-01-t11-caverna.md), [GDD](../../design/gdd/cavernas.md)); o
pedido e as respostas estão em `user-docs/relatorios/prompts/29-t11-caverna.md`.*

---

## T12 — Masmorra do Eco ✓

*Executada em 2026-12-02 ([relatório](../relatorios/2026-12-02-t12-masmorra.md), [GDD](../../design/gdd/masmorras.md)); o
pedido e as cinco decisões estão em `user-docs/relatorios/prompts/30-t12-masmorra.md`.*

---

## T13 — Reinos de cultivo e trava do nível 10 ✓

*Feita em 2026-12-02 ([relatório](../relatorios/2026-12-02-t13-reinos.md)). O prompt fica como histórico.*

```text
Tarefa T13 do SpiritOfMurin — Reinos de cultivo e a trava do nível 10.

Quero chegar ao nível 10 e sentir que o corpo atingiu o limite do reino: continuar andando, lutando, caçando e coletando,
mas entender que o nível 11 só vem depois de uma missão de avanço. Na ficha quero ver em que reino estou, que o limite foi
alcançado e onde procurar a pista da missão, sem marcador que aponte o caminho. Ao romper, quero ganhar algo nas mãos, não
só números.

1. Base e regra de tempo
Parta da origin/main atualizada (com a T12). Leia GUIA.md, CLAUDE.md, docs/elementos/PADRAO.md,
user-docs/tasks/T13-reinos-cultivo-nivel10.md, design/gdd/plains-progression.md (inclui a recuperação paga com Vigor de
2026-12-02), design/gdd/game-concept.md (Pilar 1, Core Mechanics 5) e design/gdd/masmorras.md. Use uma worktree separada e
preserve as minhas edições manuais. Não crie nem execute testes, não abra o jogo: só a compilação final (dotnet build).
Registre o que conferir em user-docs/tasks/testes-pendentes.md.

2. O que construir
- Separar no modelo, no save e na ficha: nível do personagem, reino de cultivo, proficiência e nível de criatura.
- Teto do reino em dados (primeiro reino: 10). No nível 10, um aviso único, a barra de XP travada e o jogo normal.
- Na ficha: o reino, "Limite: nível 10" e onde procurar a pista.
- A missão de avanço registrada uma única vez; ao concluir, libera o nível 11 e aplica o prêmio nas mãos.
- Preservar o retorno enfraquecido das técnicas no nível 3, o Livro (inclusive o Fragmento do Eco e o Salto Leve) e as
  jornadas antigas (uma jornada acima do teto migra sem perder nada).
- Nomes, tetos, textos e números em dados, conforme o padrão de elementos.

3. Decisões que ainda preciso tomar (pergunte uma por vez, com recomendação; avance nas partes independentes)
1) Nomes dos primeiros reinos: A) clássicos (Refinamento do Corpo → Condensação de Ki → Fundação); B) do Dao da Espada
   (Lâmina Bruta → Lâmina Desperta → Lâmina Silenciosa); C) da natureza (Raiz → Caule → Flor).
2) A missão de ruptura do primeiro reino: A) meditação de compreensão (juntar três compreensões no mundo e meditar na
   esteira); B) prova de combate (por exemplo, o Alfa da alcateia ou a Estátua da Mestra com uma técnica); C) busca de um
   ingrediente raro e uma luta interna.
3) A XP recebida durante a trava: A) acumula até um limite e entra depois da ruptura; B) é descartada; C) vira outra coisa.
4) O prêmio nas mãos: A) uma técnica volta da forma enfraquecida para a plena; B) um novo cancelamento ou passo; C) um
   elemento de Ki. Diga como ele se distingue do Salto Leve e do Reforço de Ki.
5) Onde fica a pista: A) uma inscrição perto da esteira; B) um eremita na primeira vila (T15); C) uma marca numa masmorra
   (a Masmorra do Eco já existe).
6) A recuperação de Vida e Ki paga com Vigor (2026-12-02) muda com o reino? A) não; B) o reino melhora os números; C) um
   reino novo libera a recuperação acima da metade.
7) A segunda masmorra: qual forma de entrar (a laje só pelo lado certo, o sulco com o Disparo de Ki, ou outra) e se entra
   nesta tarefa ou numa T12b.

4. Fechamento
Atualize o design, o guia, o índice e as pendências. Feche com commits atômicos e push para a main. Envie o commit, o
relatório (soluções em *-SOLUCAO.md, se houver segredo), o resultado real da compilação e o próximo prompt.
```

---

## Próximas fichas depois da T13 (prompts prontos nas próprias fichas)

*Escritas em 2026-12-02. Cada ficha traz o que o jogo já faz, as decisões com opções e recomendação, os dados
editáveis e o prompt pronto no fim. Ordem proposta (dependências no [README](README.md)):*

1. **T06b — Bolsa, ícones e tipografia:** [ficha e prompt](T06b-bolsa-icones-tipografia.md#prompt-pronto-para-executar)
2. **T20 — Proficiências mais longas e legíveis** (depois da T13): [ficha e prompt](T20-proficiencias-longas.md#prompt-pronto-para-executar)
3. **T19 — Fogueiras, comida e roupas de pele:** [ficha e prompt](T19-fogueiras-comida-roupas-de-pele.md#prompt-pronto-para-executar)
4. **T18b — Novas armas, durabilidade e reparo:** [ficha e prompt](T18b-armas-durabilidade-reparo.md#prompt-pronto-para-executar)
5. **T05b — Reforço de Ki nas ferramentas** (depois da T18b): [ficha e prompt](T05b-reforco-ki-ferramentas.md#prompt-pronto-para-executar)
6. **T18c — Materiais raros com propriedades** (depois da T18b): [ficha e prompt](T18c-materiais-raros-propriedades.md#prompt-pronto-para-executar)
7. **T12b — Segunda masmorra** (a qualquer momento depois da T13; sem solução na ficha): [ficha e prompt](T12b-segunda-masmorra.md#prompt-pronto-para-executar)

*As regras comuns acima valem para todos. Cada prompt pergunta as suas decisões, uma por vez, antes de implementar.*

**Sobras da rodada da T13 para uma rodada curta** (sem ficha própria): pose de sono do cervo com vigia; peixes por lago
proporcionais ao tamanho; prévia das poses de sono na Inspeção; conferir no navegador a ordem dos reinos posteriores na
referência (o site recusou leitura automática).

---

## Dúvidas antigas registradas para o criador

- **Falcão, "mostrar isso em mapas de deploy":** quer o **território do falcão** marcado no mapa (M) e no minimapa (um
  círculo ou um ícone de asas quando você já viu o falcão), ou outra coisa? Fica parado até você responder.
- **A "segunda coisa" nunca descrita:** num pedido antigo você escreveu "2 coisa" e descreveu só a primeira (testar só a
  lista de pendentes). Qual era a segunda?
