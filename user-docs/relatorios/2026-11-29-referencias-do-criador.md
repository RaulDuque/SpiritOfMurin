# Referências do criador organizadas em `user-docs/assets` — 2026-11-29

Pedido: "pode comitar e subir tudo para o git".

## O que foi enviado

Tudo fica em `user-docs/assets/protagonista/player/`, que é **material de referência**: o `SpiritOfMurin.csproj`
não compila `user-docs/**` e a pasta tem `.gdignore`, então nada disso entra no jogo.

1. **Personagem base reorganizado** — as três versões do ChatGPT (`gpt/v1`, `gpt/v2`, `gpt/v3`) foram para
   `gpt/personagembase/v1..v3`, com o mesmo conteúdo. As versões do Gemini (`gemmine/`) e do Grok (`grok/`)
   foram removidas pelo criador.
2. **Pacote `gpt/Atlas-Rochas-e-Fauna/`** — 10 rochas (JSON + `…Art.cs`), variantes de coelho, javali e lobo,
   cena de amostras, as pranchas `Rochas.png` e `Fauna.png`, o `LEIA-ME.md` e o `integracao-fauna.patch`.
   **Ainda não integrado ao jogo.**
3. **Pacote `gpt/flora/Arvores-Murim/`** — o pacote de árvores (salgueiros e pinheiros, `Dez-Arvores/` com as
   10 árvores, pranchas PNG e `LEIA-ME`). As 10 árvores já entraram no mapa de testes no commit `82ffcbc`;
   aqui fica a cópia original do pacote.

## Verificação

- `dotnet build` do projeto: 0 erros, 4 avisos já existentes (os arquivos `.cs` dos pacotes não são compilados).
- Nenhum teste de jogo roda sobre `user-docs`; a bateria não foi repetida porque nenhum código do jogo mudou.

## Próximo passo possível

Integrar o pacote de rochas e fauna ao jogo (copiar `src`, `assets` e `scenes` e mesclar o patch de
`JavaliArt.cs` e `CoelhoArt.cs`), quando o criador pedir.
