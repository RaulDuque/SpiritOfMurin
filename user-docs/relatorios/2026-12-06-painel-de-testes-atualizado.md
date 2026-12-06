# Painel de Testes atualizado e Vitrine completa (2026-12-06)

Pedido do criador: chamar o botão só de "Vitrine", pôr nela os outros mobs, personagens e itens do jogo, e atualizar
todas as opções do Painel.

## O que mudou no Painel (`PainelDeTestes.exe`)

Os botões agora ficam em duas fileiras. Antes eram oito numa linha só, e os da direita saíam da janela.

**Abrir:**

| Botão | Antes | Agora |
|---|---|---|
| ▶ Jogar | igual | igual |
| Vitrine | "Vitrine (personagem e mobs)": protagonista, prólogo, javali e coelho | **"Vitrine"**: todos os personagens, bichos e itens, em 8 seções (abaixo) |
| Inspeção | "Inspeção (elementos e equipamento)", com o texto cortado | **"Inspeção"**. O texto de ajuda agora cita a fauna (F) |
| Galeria de elementos | não existia no Painel (só pela tela inicial) | **novo**: abre direto a Galeria, com tudo lado a lado e o nome |
| Laboratório de testes | chamava-se "Mapa de testes (todos os itens)", mas abria o laboratório **vazio** | **renomeado** para o que ele abre: a Planície vazia com o menu "Cenário de teste" |

**Testes:**
- "Rodar testes (com janela)", "Prólogo + recuperação (com janela)", "Rodar testes sem janela (rápido)" e "Parar".
- **Novo: a lista "Grupo".** "Todos os grupos" é o Protocolo Total. Um grupo da lista (T08c, Faisões, Equipamento…)
  roda só ele mais a unidade, que é o Protocolo Exclusivo, agora também pela janela e não só pela linha de comando.

**Outras opções:**
- A lista de monitores mostra os monitores ligados. Antes eram sempre três.
- Durante uma compilação ou uma rodada, Inspeção, Galeria, Laboratório e Grupo também ficam desligados. Antes só alguns
  botões ficavam.
- O modo ao vivo reabre a tela com a mesma opção. Por exemplo, a Galeria volta como Galeria.
- O texto de ajuda do Painel e o `tools/painel-testes/LEIA-ME.md` foram reescritos com todos os botões e comandos.

## A nova Vitrine (`src/Dev/Vitrine.cs`)

São 8 seções. **PgDn/PgUp** troca de seção, **Home** volta ao topo, a roda dá zoom, o botão direito arrasta a vista,
**R** volta o boneco e **Esc** sai. Uma faixa no pé da tela mostra a seção atual e os comandos.

1. **Protagonista**: as 8 direções, faca, mãos vazias, ajoelhado, deitado e o boneco que você controla. Igual à anterior.
2. **Prólogo**: discípulo, Sênior e estátua em todas as poses e caídos. Igual à anterior.
3. **Cais da Lanterna**: Tia Lumi (com e sem a balança), Pescador Tomé (sentado com a vara, em pé) e Mestre Brasa
   (martelando, na forja à noite).
4. **Guardiões das masmorras**: a Estátua da Mestra, o Vigia do Sol e o Vigia da Lua, cada um nas 7 fases (parado,
   despertando, aviso, golpe, abertura, apagado ou caído).
5. **Fauna da Planície**: coelho e javali com todas as variantes de desenho (as do Atlas também), o Coelho Lunar e o
   Javali Casca-de-Ferro, os lobos do Atlas, a raposa Ruiva e a Prateada, o pato comum e o Pato-de-Jade, o faisão e o
   Cauda-de-Fogo, a víbora e a Jade, a tartaruga e a Musgo-Antigo, o gafanhoto e o louva-a-deus, cada um em todas as
   fases.
6. **Cervos, lobos e falcões**: fêmea, filhote, macho e Cervo de Cristal; Lobo Negro, Cinzento, Alfa e Alfa
   Carmesim; Falcão-de-Vento e Asas-de-Nuvem.
7. **Cavernas**: texugo, aranha, urso, lobo da caverna e morcego, nas 5 fases.
8. **Itens**: o ícone e o nome de cada item do catálogo e do equipamento, por aba da bolsa.

As figuras usam as classes do próprio jogo. Um desenho novo de coelho ou javali (uma classe derivada), um bicho novo de
caverna registrado em `CaveFaunaArts` ou um item novo no catálogo aparecem na Vitrine sem precisar de lista.

## Arquivos

- `src/Dev/Vitrine.cs`: a Vitrine em seções.
- `src/Plains/PlainsGame.cs`: a chave `--galeria`, que abre a Galeria direto. É o que o botão novo usa.
- `src/Plains/PlainsGame.TestMap.cs`: o comentário explica as duas chaves.
- `tools/painel-testes/Program.cs`: os botões, a lista Grupo, os monitores e os textos.
- `tools/painel-testes/LEIA-ME.md`: o manual do Painel.
- `PainelDeTestes.exe`: o executável novo, gerado com `dotnet publish`.
- `user-docs/tasks/README.md`: "Painel → Mapa de testes" virou "Painel → Galeria de elementos" nos três caminhos que
  se referiam à galeria.

## Situação

Compilação: `dotnet build` do jogo e do Painel com 0 erros.

Implementado. Testes aguardam solicitação do criador.

Para conferir quando quiser: abra o Painel, clique em **Vitrine** e passe as seções com PgDn. Depois experimente
**Galeria de elementos**, **Laboratório de testes** e a lista **Grupo**.
