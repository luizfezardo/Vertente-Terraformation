# Vertente • compilação interna 0.8

## Rede de superfície

Replay agrupa os traços Grade compatíveis antes de aplicar as alterações de cada coluna. Network calcula as máscaras no mesmo terreno original, combina a menor cota e a maior profundidade elegível e ordena as fontes sem usar o número do gesto. O encontro ganha largura nos cantos internos. A fila de prioridade distribui diferenças de altura na malha de quatro vizinhos, com custo zero entre colunas de lago e um quarto de bloco por passo nos canais. Uma segunda passagem limita saltos do fundo. O custo da margem avança com a inclinação escolhida e para na superfície preservada. PreviewNetwork recompõe o projeto pendente até Edição e compara as colunas com o mapa atual. A edição de relevo entre traçados permanece uma fronteira de reprodução. A complexidade de máscara cresce com o número de gestos e a área da grade.

## Coluna oceânica

Core.Ocean resolve estratos inclusivos em 384 posições. A ordem controla sobreposições. O editor não permite lacunas, água sem fundo ou falta de ar na superfície. Sem áreas procedurais, o oceano dispensa as etapas automáticas de relevo e drenagem. O motor aplica a coluna nas células planas e compõe edições, depósitos e tabuleiros. A saída conserva a publicação tardia de level.dat. Quando o spawn é molhado, um avanço Vanilla por jogador executa a função de embarque na primeira entrada. A função está em Minecraft/Ocean.cs.

## Compilar

Use .NET SDK 10 no Windows x64 e WiX 5 para MSI. Execute ./build.ps1 -Msi em uma extração limpa do código. Os testes usam uma pasta temporária. Para reproduzir a medição, use o parâmetro --water do projeto tests com uma pasta chamada rio08 e execute Vertente.exe --compare em uma pasta irmã de rio08 com um subdiretório por versão. Exemplo de saída relativa para a versão atual em comparacao08/08. Para medir a antiga, use o mesmo Compare.cs e a entrada --compare com o código 0.7.

## Histórico da 0.7

## Dados e fluxo

Core guarda Blank, a composição da base, Hydro.Grade e pesos por bioma junto às marcas. Engine.Replay recompõe a máscara de áreas procedurais e substitui as outras colunas pela base antes dos gestos. O custo do relevo inicial ainda é do mapa inteiro. O cache cobre a superfície anterior às edições. Flora e cobertura são recalculadas depois.

Fields deforma o domínio das cristas do Avançado. Watershed distingue a drenagem das permissões de fontes e lagos altos. A referência conceitual de estágios, amostradores e paletas continua documentada em Terra.md. Esta edição usa implementação própria.

Corridor calcula o perfil longitudinal e propaga a estação próxima em duas varreduras. A estrada combina envelopes de inclinação superior e inferior. O rio só desce ao longo da sequência de estações. O lago usa o mínimo da bacia amostrada. Uma interpolação cúbica relaciona a largura de transição ao desnível e ao gradiente escolhido. WaterPlan alimenta a prévia e a reaplicação determinística. Bridges indexa os pisos elevados e Block e ColumnTop incluem o tabuleiro. Os traços antigos conservam o interpretador anterior com fallback de conflito nos taludes.

NativeCrown e BranchingTree produzem voxels. A seleção mista usa pesos inteiros por bioma e chave por posição. Cover pode embutir a franja do rochedo no chão. Os filtros do Atlas permanecem locais.

Java1201 grava arquivos regionais, confere cobertura, prepara level.pending, move o diretório e renomeia o metadado para level.dat por último. Guard observa a visibilidade durante o progresso. Bench relê os setores, seções e mapas de altura. Release07 cobre base, traçados, confluência, rochas e ponte.

## Histórico técnico da 0.6

## Alterações do núcleo

O Avançado usava ruído de valores interpolado em duas direções, inclusive na primeira oitava de cada campo. A rotação posterior não removia o alinhamento inicial. Fields.Triangle calcula produtos escalares com gradientes semeados nos três vértices de uma malha triangular. Os pesos radiais têm suporte compacto. A deformação é mais ampla, o domínio é rotacionado antes da composição e a crista usa valor absoluto regularizado. A altitude contínua é avaliada a cada bloco antes do arredondamento. Os biomas continuam categóricos, com entrada climática contínua e regras de superfície. O Legado conserva a sua função de elevação.

Watershed mantém o grafo de escoamento e o somatório por bacia. Acima do limiar relativo ao mar, o fluxo mínimo cresce com o quadrado do excesso ponderado de altitude, declive em quatro blocos e proeminência local. O raio cai para dois ou um. A lâmina de lagos altos é rebaixada por cota de extravasamento, com fundo limitado. As edições vêm depois dessas regras.

Banks calcula a distância euclidiana ao traço inteiro em duas passagens por eixo. A ponta quadrada usa distância de Chebyshev. Fora do canal, a faixa por coluna é o maior valor entre a margem mínima e 1,5 vezes o desnível dividido pela inclinação. Uma curva cúbica suaviza a entrada e a saída. A profundidade máxima depende também do raio. A primeira altura fica registrada para que uma nova passagem não some escavações. A faixa externa mantém o solo e pode receber vegetação. A máscara alimenta a prévia e a edição. Adapt ausente em um traço antigo preserva o cálculo de Sculpt.

Cover reserva por coluna uma categoria visual para plantas ou formações. A copa sem marca é florestal. Atlas aplica a visibilidade somente na paisagem. O arquivo local Auto.vertente.view guarda três bits e fica fora do projeto. O material enterrado do afloramento é consultado no topo do solo, com as partes acima apoiadas em cada coluna.

Java1201 procura a menor distância quadrática ao spawn pedido em toda a área útil. Confere piso seco, vizinhança 3 × 3 com variação de até um bloco e dois blocos livres no centro. O último bloco potencial de cada coluna permite emitir seções superiores de ar sem repetir todas as consultas. As paletas de bioma continuam por seção. Buffers por thread reaproveitam os índices e blocos. O cache de amostragem vertical inclui seed, campo, coordenadas e intervalo. Os lotes de 16 chunks usam até seis trabalhadores. Integrity verifica as posições regionais, intervalos e sobreposição de setores antes de tornar o diretório definitivo. A releitura integral é específica dos ensaios.

## Reproduzir

Em uma cópia limpa, use build.ps1. Execute o aplicativo com --survey e uma pasta vazia para gerar as imagens de terreno, água e CSV. Para o ensaio grande use dotnet run --project tests -c Release -- --bench C:\Temp\Vertente2048 2048 com destino inexistente. Troque o último número e o nome para 512 ou 1024. O argumento adicional legado seleciona o gerador anterior. Use --logs no executável dos testes para o censo de madeira e --spawn seguido de uma pasta nova para o teste de costa. Consulte o roteiro completo no README.

## Base arquitetural da compilação 0.5

## Comparação técnica

O Terra separa o cálculo de densidade da escolha de material. O gerador NoiseChunkGenerator3D consulta samplers em cache, detecta a superfície, considera a inclinação e resolve a paleta em função da profundidade. O pacote Overworld compõe campos nomeados de clima, terreno, continentes e rios e organiza a decoração por estágios. No Vertente, World.Stages declara dependências e a edição entra depois da superfície. Essa fronteira permite refazer uma pincelada sem simular novamente as bacias. A configuração é tipada em C# e persistida no projeto. Não há interpretador de pacotes Terra. [Gerador](https://github.com/PolyhedralDev/Terra/blob/master/common/addons/chunk-generator-noise-3d/src/main/java/com/dfsek/terra/addons/chunkgenerator/generation/NoiseChunkGenerator3D.java) · [Overworld](https://github.com/PolyhedralDev/TerraOverworldConfig/blob/master/pack.yml)

A função de terreno do Terra pode representar massas sólidas sobre vazios. A amostragem em duas dimensões é mais barata para grandezas de superfície. A terceira dimensão permite trabalhar com cavidades. Samplers com sementes derivadas separam os padrões e o provedor de biomas permite variar o ambiente espacialmente. Aqui os pincéis, o laço e as estradas têm uma superfície editável por coluna. A função de densidade combina H + 0,5 − Y com dois campos 3D de cavernas abaixo da faixa de proteção. Isso limita saliências externas e ilhas suspensas. O clima é amostrado em XZ com correções de altitude, escoamento, continentalidade e declive. A exportação escolhe um bioma por célula 4 × 4 × 4, constante na vertical. [Terreno](https://terra.polydev.org/config/development/pack-from-scratch/terrain.html) · [NoiseSampler](https://terra.polydev.org/config/documentation/objects/NoiseSampler.html) · [BiomeProvider](https://terra.polydev.org/config/documentation/objects/BiomeProvider.html)

| Referência complementar | Escolha no Vertente |
|---|---|
| [Tectonic](https://github.com/Apollounknowndev/tectonic) e [TerraForged](https://github.com/TerraForged/TerraForged) | Separar províncias e cristas dos detalhes locais. A erosão é relaxação de encostas e não uma simulação de sedimentos. |
| [Terralith](https://modrinth.com/datapack/terralith) | Diversidade de cor, vegetação e rocha com blocos Vanilla. Apenas descrição pública e referência estética. |
| [Dynamic Trees](https://github.com/DynamicTreesTeam/DynamicTrees) | Traduzir vigor, idade, ramificação e competição em geometria estática. Sem crescimento em tempo de jogo. |
| [FastNoiseLite](https://github.com/Auburn/FastNoiseLite) e [WorldPainter](https://www.worldpainter.net/) | Separar frequência, deformação e oitavas. Conservar pincéis e máscaras sobre a base. |

Implementação original. Nenhum código, configuração, modelo, textura ou asset dessas referências integra a distribuição. O Terra distingue API e addons centrais MIT de implementações GPLv3. O Overworld tem licença CC BY 4.0. Ver [licenças do Terra](https://github.com/PolyhedralDev/Terra#licensing) e [licença Overworld](https://github.com/PolyhedralDev/TerraOverworldConfig/blob/master/LICENSE). Consultar a revisão e licença de cada arquivo antes de qualquer uso futuro. As bibliotecas efetivamente distribuídas têm avisos em Licencas. Ver também Terra.md e README.md.

## Ordem e invariantes

1. World.Terrain escolhe o relevo Legado ou Fields.Relief. O Avançado deforma as coordenadas, roda as oitavas, combina continentalidade, planície, colina, crista e vale. Um PNG tem precedência. Relax lê a iteração anterior. A altitude contínua só é arredondada para materializar blocos.
2. Watershed.RouteWater expande das bordas por menor cota de extravasamento. A prioridade secundária depende da posição e da seed. Cada célula aponta para um predecessor já descoberto ou para uma cota estritamente inferior. As saídas são terminais. A travessia inversa acumula contribuições. Uma segunda passagem calcula os fundos e níveis sem alterar as alturas vizinhas. A última aplica a máscara. Drainage.cs serve ao diagnóstico da regressão antiga.
3. Clima e Biomas antecedem Geologia e Superfície. Strata usa coordenadas globais, dobra o estrato, escolhe litologia por camada e aplica ruído 3D para bolsões e veios de rocha. Um contato irregular delimita a fundação. Os intervalos são por conjunto de rocha e solo. A mistura superficial atua no solo gramado elegível. Minérios dependem das máscaras pintadas.
4. Edição reproduz marcas em ordem. Sculpt conserva o piso anterior, limita gradientes e verifica compatibilidade de cota. A água subterrânea reserva intervalo, fundo, teto e proteção contra cavernas. As misturas são armazenadas por marca. Projeto v1 continua SQLite com JSON comprimido. Não há migração durante a leitura.
5. Flora compete por espaço com espaçamento variável. A altura sorteada normalizada representa idade relativa. O tronco afina e curva, os ramos geram bifurcações e lóbulos nas pontas. A união de blocos conectados substitui a simulação iterativa de crescimento por pontos de atração. Cobertura reserva pedras e troncos antes de distribuir arbustos e plantas por manchas. A mesma consulta World.Block alimenta os cortes, a projeção e o adaptador Java.
6. O cache mantém uma base por configuração. Mudanças de pincel reutilizam a superfície e recompõem a parte editável. Os estágios locais usam tiles de 64 × 64 com até oito trabalhadores por padrão. A drenagem opera no domínio inteiro para enxergar bacias que atravessam tiles. A RAM cresce com a área, cópias da superfície e blocos de flora. O exportador avalia seções de 16³ sob demanda, com paralelismo limitado. Não aloca uma matriz N × N × 384. As operações pesadas usam tarefas com cancelamento cooperativo.

## Verificação

Execute a suíte descrita em README.md. O segundo argumento opcional é a pasta de relatórios Vanilla gerados localmente. Use Vertente.exe --study seguido de uma pasta vazia para gravar CSV e rasters. Use --smoke com uma pasta de teste contendo os projetos distribuídos para gerar capturas. Ambas as opções escrevem arquivos com nomes fixos. O leitor independente confere paletas, propriedades, biomas, seções e posições contra o mundo em memória. Esse teste detecta divergência entre geração e serialização. Ele não simula a física do jogo.



