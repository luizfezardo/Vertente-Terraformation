# Vertente 0.1 • estado da entrega

Versão funcional inicial. O objetivo de confirmar o carregamento no Minecraft permanece aberto. Não há instalação de Java Edition 1.20.1 na pasta padrão examinada. Nenhuma afirmação de compatibilidade em jogo decorre da leitura estrutural.

| Área | Implementado | Limites |
|---|---|---|
| Solução | Cinco projetos C# .NET 10, interfaces e grafo, cancelamento e progresso | WinForms no lugar de Avalonia. Sem MVVM completo, plugins binários ou gerenciador de módulos |
| Sementes | Hash espacial de 64 bits, domínios separados e semente de flora fixável | Não há painel individual de sementes para todas as etapas |
| Relevo | Ruído de valores interpolado, oitavas fractais, cristas, deformação, máscara de ilha e base PNG | Sem Perlin, Simplex, celular, GeoTIFF ou precisão de 16 bits |
| Erosão e hidrologia | Suavização, Priority-Flood com D8, lagos, canais de largura variável e escavação | Sem transporte de sedimentos, simulação hidráulica ou térmica completa, deltas dedicados ou controle físico da água após atualizações no jogo |
| Clima e biomas | Calor, umidade, altitude, contribuição do escoamento e pintura | Sem ventos, insolação ou sombra de chuva. Bioma de superfície repetido nas alturas |
| Geologia e cavernas | Estratos deformados, solos, rochas, túneis por interseção de campos 3D, inundação profunda opcional via módulo de cavernas | Sem editor volumétrico ou tipos avançados de cavernas |
| Recursos | Oito minérios, variantes profundas, máscara X/Z, intensidade, ruído 3D, escala, rocha, profundidade mínima e Y | Uma máscara ativa por coluna, sem pureza, orientação, profundidade máxima ou estimador interativo |
| Flora | Carvalho, bétula, pinheiro e selva simplificados, copa persistente, afastamento e exclusão viária | Sem L-systems, colonização espacial, sub-bosque ou catálogo completo |
| Editor | Pincéis redondos e quadrados, laço, reaplicação das marcas, desfazer/refazer, lago e 12 presets parametrizados | Sem gerenciador completo de camadas ou regiões nomeadas, régua, conta-gotas e seleções booleanas. Presets vulcânico e cânion são aproximações por parâmetros |
| Estradas | Desenho interpolado, largura, média local do traçado, material e exclusão de árvores | Sem rotas automáticas, pontes, acostamentos, inclinação máxima, splines ou estruturas |
| Visualização | Mapas temáticos, grade, zoom, corte horizontal, vista isométrica em software e rotação em 90 graus | Sem OpenGL, câmera livre, corte vertical, LOD ou edição em 3D |
| Desempenho | Cache da superfície, geração paralela e exportação em lotes por região | Superfície inteira em RAM, sem tiles LRU ou invalidação regional. Máximo configurado 2048, testes até 256. Geração de blocos em mundos maiores pode demorar |
| Projetos | SQLite v1 com Brotli, backup, recuperação e pinceladas | Sem migração, Zstd ou persistência da pilha de desfazer. Apenas configurações aplicadas são salvas |
| Exportação | Adaptador 1.20.1 DataVersion 3465, NBT, Anvil, quatro heightmaps, sinal de recálculo de luz, borda, spawn, pasta e ZIP | Sem teste no cliente ou servidor, sem outras versões. Testes de leitura cobrem pasta com exterior vazio. ZIP da interface e exterior Vanilla não exercitados |
| Distribuição | EXE autônomo Windows x64, ZIP e MSI WiX por usuário | Sem assinatura, instalação ou desinstalação real. MSI inclui projeto, manual e programa. O mundo exportado acompanha o ZIP |

## Verificação

- SDK 10.0.405. Compilação Release da solução com zero erros e avisos. Publicação self-contained e teste de renderização com projeto de demonstração em 2D e 3D. Sem teste manual completo de todos os controles.
- Suíte de integração executada com sucesso. Comparação sequencial/paralela, semente de árvores, cache, presença de rios, ausência inicial de máscaras, limites de veios, exclusão de árvores no piso, projeto, histórico e recusa de sobrescrita. O teste de continuidade é indireto via comparação global dos chunks. Não há tiles separados.
- Mundo plano 32 × 32 e Serra-Demo 256 × 256 com 4 e 256 chunks. Leitura de level.dat e dos NBT dos chunks por fNbt e por leitor próprio. Reconstrução de paletas e comparação de cada bloco e amostra de bioma ao modelo, incluindo coordenadas negativas. Isso não valida a semântica de todos os campos pelo jogo. Veja TESTES.txt.
- Demonstração com 3.020 células marcadas como canal, 818.439 blocos de água, 1.457 de pedregulho e 9.454 de minério de ferro, dos quais 3.723 em ardósia. Os resultados são específicos desta semente e das marcas do projeto.
- WiX 5.0.2 compilou o MSI. O executável extraído do MSI tem o mesmo SHA-256 que o portátil, E6050D29CA2E0E4774EA42F44DBB4F59E76CD086F3235F083A888FE594D20354.
