# Vertente Studio • compilação interna 0.6.0

Sucessora local da base 0.5 associada à versão pública 0.4. A numeração interna identifica os binários. Nenhum push, release ou tag pública. A pasta anterior e os projetos originais foram mantidos. O MSI atualiza a instalação pelo mesmo UpgradeCode. Para uso lado a lado, extraia o portátil em outra pasta. Projetos antigos continuam legíveis. O motor, a hidrografia automática e a vegetação são recalculados e podem alterar a aparência da mesma seed entre compilações. Salve uma cópia antes de substituir um projeto anterior.

## Mapas grandes e spawn

O sintoma de apenas as bordas aparecerem não se reproduziu nos modelos, rasters 2D e arquivos ensaiados, inclusive na base antiga. Não há evidência para atribuir uma falha de abertura no jogo a esses arquivos. Os ensaios usaram Avançado, Continente, seed 934, escala 190, relevo 58, deslocamento 3, calor 55, umidade 50, árvores 44, plano 63. As contagens conferem centro, interior, bordas e cantos, inclusive coordenadas negativas. As duas versões foram executadas localmente, com outras tarefas concorrentes. Medições únicas com cronômetro, sem garantia de tempo em outras máquinas.

| Lado | Chunks previstos / lidos | Gerar | Exportar | Reler | Pico do processo | Exportação 0.5 | Pico 0.5 |
|---|---|---|---|---|---|---|---|
| 512 | 1024 / 1024 | 2,062 s | 2,352 s | 10,094 s | 148 MiB | 13,379 s | 149 MiB |
| 1024 | 4096 / 4096 | 4,906 s | 7,251 s | 42,692 s | 347 MiB | 51,889 s | 332 MiB |
| 2048 | 16384 / 16384 | 17,064 s | 26,542 s | 163,435 s | 702 MiB | 202,424 s | 1150 MiB |

Em 2048 foram 15876 chunks interiores, 504 laterais e quatro cantos. O leitor comparou 1.610.612.736 posições com World.Block. Spawn lido de level.dat em (0,66,0), piso de grama e dois blocos de ar. A medição grande foi feita no núcleo antes do ajuste final de margens manuais, sem traços, em processos separados do editor. O pico de memória cobre o processo de teste com a releitura. O mapa novo tem distribuição de relevo diferente. A redução de tempo não isola a contribuição de cada otimização.

O erro de spawn foi reproduzido num mapa 96 × 96 com terra apenas em X menor que −36. A busca antiga limitada a meio lado caiu no ponto inicial sobre água em (42,63,0). A nova gravou (−38,81,0) sobre grama. Um mapa totalmente submerso foi recusado sem destino final. O cancelamento prévio da exportação também não produziu mundo final. A gravação verifica cobertura antes de comunicar 100%. A interface recebeu três filtros independentes da geração. Consulte Arquitetura.md para algoritmos e comandos.

## Terreno e água

- Comparação de cinco mapas em 256, 512, 1024 e 2048, seeds 78231, 934 e 2026. Zero pixels transparentes no raster principal em todas as amostras. Em 2048, diferenças de pelo menos quatro blocos entre vizinhos no eixo X passaram de 9784 para 1435. A faixa de altura foi de 18–168 para 25–153. É uma medida da rugosidade, não uma avaliação completa da naturalidade.
- Para isolar a drenagem em altitude, o mesmo novo relevo de 512 com seed 934 foi gerado alternando apenas a atenuação. Houve 488 células de rio com água em Y ≥ 98 sem filtro e 3 com filtro. Na regressão de Planícies Medievais 78231 a maior reta foi de 15 passos no Legado e 12 no Avançado. A drenagem permanece discreta em oito direções.
- A versão anterior rejeitava o primeiro ponto por cota e descartava células com diferença superior ao menor valor entre seis e a capacidade da margem. Plano Y 96, rampa e degrau de 78 para 120 produziram zero células molhadas nas seis tentativas de superfície. A nova versão formou 1609 células de rio e 1005 de lago em cada terreno, plano Y 63, água superior 62 e leito central 57. O maior salto transversal Z foi um bloco. Também foi testado aterro com água superior 114 sobre piso 80. O teste comparou as colunas externas com a base, a máscara com o resultado, a repetição do traço, a persistência e os dois mundos Talude exportados. A prévia distingue canal e transição e permite voltar. A adaptação pode consumir grande parte do mapa. Laço, vias, outra água e faixa Y podem restringir a intervenção.
- Árvores com inflexão intermediária nos ramos e variação lateral da copa. Em 256 × 256 sem árvores e seed 934, a contagem de troncos horizontais caiu de 105 para 5 e chegou a zero com a opção desligada. Conferidos apoio e material em 2375 colunas de rocha. O Arboreto teve 102 árvores e 45082 blocos florestais. Os controles de caídos naturais não substituem a probabilidade explícita de uma espécie personalizada.
- A suíte final em TESTES.txt passou em 20 destinos e 1392 chunks, além dos benchmarks. O leitor verifica level.dat, seções, paletas, estados, biomas e blocos em relação ao modelo. Os testes de filtros compararam cinco rasters distintos por vista, 2D e 3D, sem mudança da flora. O EXE publicado processou 138 eventos de temporizador em 2576 ms no cenário de carga 512. A persistência das preferências foi implementada, sem ensaio de reinício em perfil de usuário.

## Pendências

Cliente Minecraft Java 1.20.1 não executado. Não havia cliente Vanilla configurado para a prova. Servidor não iniciado e EULA mantida sem aceite conforme solicitado. Permanecem sem validação no jogo o carregamento do interior, iluminação, física de água, spawn efetivo e comportamento das plantas. Servidor.txt é histórico. A análise NBT não substitui esse teste. As capturas foram produzidas pelo Vertente.

O cache evita duplicação da base em mapas grandes sem marcas. Projetos densamente editados ainda podem exigir mais RAM. O ensaio máximo não cobriu todas as combinações, vistas 3D de 2048 ou cancelamento a meio da compactação. Não há suporte a mapas além de 2048, importação de estruturas ou terreno volumétrico externo completo. Consulte Historico-0.5.md para pendências herdadas. Os pacotes não são assinados. Não foi feita instalação ou desinstalação na máquina.

O MSI foi extraído com WiX. O SHA-256 do executável extraído coincidiu com o portátil.
