# Árvores de Spirit of Murin

Coloque ArvoreDoBosqueArt.cs e BosqueModelos.cs junto dos arquivos SalgueiroArt.cs e PinheiroArt.cs. Substitua os dois arquivos originais pelas versões do pacote no mesmo projeto. Os dois tipos públicos continuam com os mesmos nomes e o mesmo namespace.

Em look, use o campo numérico "variante" de 1 a 5 para escolher o desenho. Sem esse campo, ou com valor 0, a escolha depende da variação do elemento. Exemplo de trecho: "look": { "variante": 3 }. Acrescente a chave aos campos já existentes.

1. Salgueiro da Nascente / Pinheiro da Primeira Neve
2. Salgueiro do Remanso / Pinheiro da Agulha Azul
3. Salgueiro da Lua Rosa / Pinheiro do Vento Leste
4. Salgueiro do Arco Verde / Pinheiro da Serra Alta
5. Salgueiro dos Anciãos / Pinheiro dos Dois Cumes

A prancha usa as paletas do código, em repouso e sem deslocamento do vento. As cores crown, crown_light e crown_dark do JSON prevalecem sobre os verdes próprios dos salgueiros. strand_length regula a extensão da parte pendente. Cada modelo tem seus próprios grupos de ramos desenhados, por isso strands não altera a quantidade nesta versão. Nos pinheiros, lean e trunk_extra ajustam a inclinação e a altura. O pinheiro duplo é a variante 5.

Todos são desenhados por faixas horizontais de pixels com Fill no CanvasItem. O PNG serve apenas para comparar os modelos. Os limites de colisão e a configuração de interação continuam a cargo da cena. Teste o encaixe das árvores maiores nas margens e passagens do seu mapa.
