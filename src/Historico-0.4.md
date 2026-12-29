# Vertente Studio 0.4 • relatório de entrega

A versão deriva da 0.3 em uma pasta separada. Os originais foram preservados. O instalador MSI usa o mesmo UpgradeCode e atualiza a instalação anterior. Use a distribuição portátil se quiser manter as duas versões em paralelo.

## O que funciona

- Automático considera bioma, umidade, altitude relativa, calor e desnível. Vanilla oferece oito famílias com pesos. Procedural permite editar a geometria e combinar espécies da biblioteca. Presets de carvalho, pinheiro, abeto, bétula, salgueiro, arbusto e árvore morta.
- O editor configura tronco, inclinação, raízes superficiais, galhos, bifurcações, perfil e volume da copa, densidade, irregularidade, morte e queda. As quatro paletas usam listas ponderadas de blocos válidos.
- O pincel guarda a mistura por gesto. Densidade, intervalo de altura do chão, laço, espaçamento mínimo, agrupamento, clareiras, desnível, ajuste de umidade e lista de biomas participam da implantação. A ferramenta Inspecionar árvore no mapa usa as posições efetivamente inseridas no mundo.
- O modelo individual tem prévia isométrica e rotação. Regenerar percorre sementes de amostra equivalentes a outras posições. A escolha de uma amostra não fixa todas as árvores da floresta naquela forma.
- Road, River, BeforeWater e o nível de água são avaliados para cada bloco da árvore. Há rejeição de exemplares incompatíveis, recorte de ocupação e remoção de partes que perdem conexão. A validação de troncos caídos exige apoio em todas as posições. A máscara de vegetação determina as bases e a copa pode ultrapassar a borda da pincelada, respeitando o laço.
- Os estados de tronco e madeira têm axis=x, y ou z. As folhas usam persistent=true, distance=1 e waterlogged=false. O bloco do chão, a madeira e as folhas são resolvidos no modelo e gravados em seções do Anvil.

## Organização do código

Core/Species.cs define Species, ForestBrush e a validação de paletas. Engine/TreeGeometry.cs define ITreeGenerator e um gerador geométrico de ramificação explícita com passos por faces. Engine/SpeciesCatalog.cs contém os modelos editáveis e Vanilla. Engine/Forest.cs deriva a semente por posição, aplica espaçamento espacial, testa colisões e mantém um índice de blocos por exemplar. O campo opcional ForestData de Stroke contém JSON dentro do projeto comprimido. A biblioteca armazena JSON por espécie no perfil local. Desktop/Vegetation.cs e TreeView3D.cs implementam o editor, as paletas e a prévia. Minecraft/Nbt.cs transforma as orientações em propriedades de estado.

## Resultados medidos

- Solução .NET 10 Release compilada com zero erros e avisos. A suíte terminou com OK. TESTES.txt contém os resultados. Para repetir, execute dotnet run --project tests -c Release -- DESTINO_NOVO PASTA_GENERATED. O segundo argumento opcional habilita a validação contra os relatórios oficiais de blocos e biomas produzidos pelo gerador Vanilla 1.20.1. Esses arquivos do jogo não são distribuídos.
- Os sete presets e as oito famílias Vanilla foram testados quanto à variação, reprodução com a mesma semente e conectividade de madeira. O teste incluiu morte, queda e persistência de espécie por JSON.
- O Arboreto de 128 × 128, semente 134196, implantou 126 exemplares de cinco espécies. Foram verificados 39.943 blocos florestais, com piso Y 76 e topo Y 117. O teste conferiu todas as posições da inspeção individual contra World.Block e verificou que cada base possui apoio. A distância mínima configurada foi dez blocos. As máscaras de estrada, margem e água permaneceram desocupadas. Projeto reaberto e processado com paralelismo diferente resultou na mesma vegetação. A mudança de TreeSeed alterou a geometria ou a posição.
- A suíte verificou pesos Vanilla, filtro de bioma, laço e preservação de material pintado. Foram comparadas propriedades de 32 tipos de madeira e dez folhagens com os registros do Minecraft 1.20.1. Um tronco chegou a Y 319 e foi relido no Anvil. Com um bloco adicional o exemplar foi recusado.
- A contagem total foi de 744 chunks em 15 mundos, incluindo regressões de estradas, minérios, rios, lagos, inclinação e suavização. O leitor de paletas comparou os blocos, eixos e propriedades das folhas. fNbt também analisou os NBT.
- O executável publicado abriu o projeto anterior Serra-Demo e o novo Arboreto, exercitou os painéis e gerou as capturas Vanilla.png, Especies.png, 2D.png e 3D.png. O cenário de carga de 512 × 512 levou 2.412 ms e processou 137 eventos de temporizador. Não foi testada manualmente toda combinação de parâmetros nem cada diálogo de arquivo.

## Limites

- Abertura no Minecraft 1.20.1 não validada. O aceite da EULA permanece desabilitado conforme solicitado. O servidor não foi iniciado, e o cliente não foi testado. A análise de arquivos não verifica iluminação, carregamento e atualizações de blocos dentro do jogo.
- Vanilla usa geometrias próprias baseadas nas famílias do jogo. O gerador usa ramificação geométrica, sem interpretação de gramáticas de L-systems ou Space Colonization. A prévia usa cores simplificadas e não contém texturas do jogo. A vegetação antiga é recalculada pelo novo algoritmo. Use o projeto e o mundo Arboreto como referência desta versão.
- ITreeStructureReader é apenas um contrato para evolução futura. Importação .schem e .nbt não está disponível. A validação do solo usa contato dos blocos com a superfície, sem simulação botânica de raízes subterrâneas. Grandes copas e alta densidade aumentam memória e tempo de geração. Mapas de 2048 blocos não foram submetidos a ensaio de carga.
- O instalador não foi instalado nem desinstalado nesta máquina. Os pacotes não são assinados. As limitações de outras áreas permanecem em Historico-0.3.md e nos relatórios anteriores.
O pacote MSI foi compilado e extraído com WiX. O SHA-256 do executável extraído foi igual ao do executável portátil.
