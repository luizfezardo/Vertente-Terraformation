# Vertente Studio • compilação 0.7

## Primeiro uso da 0.7

- Abra Cruzamento.vertente para explorar uma ponte de pedra sobre o rio em X 0, Z 12. No corte vertical, procure água em Y 62 e pavimento em Y 63. O caminho percorre o eixo Z. Árvores foram pintadas com o modo Misto.
- Em Novo mundo escolha Mundo em branco. Guarde o piso, bioma e blocos da base. Defina lado, seed e cota no formulário principal. Em Mundo, alterne Configurações avançadas para ver todos os parâmetros. O mesmo projeto mantém os valores nas duas vistas.
- No mundo em branco, feche um polígono com Laço e clique em Gerar área do laço. O editor usa a seed e parâmetros atuais dentro da seleção, preserva o piso fora dela e reaplica os gestos manuais. As áreas podem se somar. Uma diferença grande de altura pode produzir uma borda abrupta. Use Suavizar ou ajuste a base.
- Em Bioma, abra Catálogo de biomas, pesquise uma categoria, nome ou ID e clique no cartão para escolher o pincel. As ilustrações são esquemáticas.
- Em Vegetação selecione Misto e abra o editor. Adicione espécies das duas listas e defina Pesos por bioma para cada espécie, por exemplo forest=5,plains=1,desert=0. Use os IDs do catálogo. Biomas omitidos usam o peso geral. Com soma zero o local fica sem árvore. Editar a geometria de uma família Vanilla a converte em procedural.
- Em novos projetos do menu, AcomodarRochedos ajusta a parte exposta à altura central e TentativasCaidosPct começa em 3. Os ajustes ficam em Geologia e mundo vivo.
- Para rios novos o plano global é o teto. Em piso Y 90 e plano 63 o topo molhado é o bloco Y 62. Em piso seco Y 45 ele fica em 45. O editor orienta o perfil da ponta mais alta para a mais baixa. Lagos usam uma cota comum limitada pelo entorno. Evite trajetórias que retornem sobre si, confira o alcance e ajuste a inclinação. Uma estrada em água ganha tabuleiro e pode usar apoio de madeira para cascalho e areia.
- Aguarde o término da exportação. Se uma cópia anterior foi aberta durante a gravação, exporte de novo para uma pasta livre e mantenha o original. Dentro dos limites do projeto o exportador escreve todos os chunks. Com exterior vazio ativado, além da borda o jogo pode mostrar vazio.

## O que experimentar

- Em Visualização, use Árvores, Rasteiras e Pedras e troncos caídos para limpar a paisagem 2D ou 3D. A preferência é local e não vai para o arquivo. Para excluir efetivamente vegetação, use a camada Vegetação. Árvores personalizadas caídas pertencem à espécie pintada. Os troncos gerados como decoração pertencem ao terceiro filtro.
- Em Mundo → Geologia e mundo vivo, use AcimaDoMar para indicar quantos blocos acima do mar iniciam a redução automática. AtenuacaoAltitude regula a redução de 0 a 100. PenalidadeDeclive reforça a seleção em encostas. ProfundidadeLagoAlto limita a lâmina em bacias altas. Use Gerar com semente fixa para comparar e preserve o original em outro arquivo.
- Nas formações, TentativasCaidosPct define a porcentagem de locais elegíveis para o segundo sorteio CaidosPorMil. DistanciaCaidos controla a separação das origens e MaxCaidos64 o limite por área de 64 × 64. Zere CaidosPorMil para desligar a decoração. Para exemplares pintados edite Caídas na espécie.
- Para rios e lagos de superfície desenhe em 2D e solte o botão. A janela mostra em azul as células molhadas e em laranja a faixa total de adaptação. Confira os máximos de corte e aterro. Voltar descarta o traçado, Aplicar registra a edição. Em terrenos altos com plano baixo a intervenção pode alcançar centenas de blocos. Aproxime o plano da altitude local para limitar o alcance. Se a máscara ou a faixa Y cortar a intervenção, aceite a ampliação para esta operação ou volte e ajuste a seleção. A água subterrânea segue o modo protegido anterior.
- Os projetos TaludeRio e TaludeLago do portátil mostram a transição entre patamares Y 78 e Y 120. O plano da água é 63 e o fundo central fica em 57. Use o corte vertical em Z zero. Os traços antigos de água preservam o algoritmo anterior. Repinte para usar a adaptação nova.
- SpawnX e SpawnZ indicam a posição desejada. Reserve chão seco 3 × 3 com dois blocos de ar no centro. A exportação busca outra posição se necessário. Se a busca falhar, ajuste o terreno. O destino só é efetivado após a conferência da cobertura regional.

## Projetos e motores

Em Novo mundo selecione o motor e fixe a semente para comparar. O Avançado inclui relevo regional, estratos e sub-bosque. Projetos sem seleção de motor abrem no Legado. Drenagem e árvores são recalculadas em ambos. Use Salvar com um nome novo para guardar a experiência sem substituir o arquivo anterior.

Em Geologia ou Mundo → Geologia e mundo vivo escolha um perfil, edite os campos, confirme com Enter e guarde os ajustes. Em um projeto aberto, clique em Gerar para aplicar. O plano Y é a superfície da água. Com plano 63, o último bloco de água é 62 e o fundo de um canal de profundidade 4 fica em 58. A cota global também desloca a base procedural. Para alterar apenas uma pincelada desmarque Usar plano global. Subterrânea mantém a cobertura onde há espaço. Confira no corte vertical ajustando Z ou no corte horizontal em Y.

Nas paletas, use identificadores separados por vírgula e pesos inteiros de 1 a 1000, como stone:3,andesite:1. Remova o texto de um item para excluí-lo. A escala controla o tamanho das manchas e faixas. Grãos sorteia por bloco. Voltar ao bloco único desativa a paleta. Os pesos aplicados ao ruído são intervalos de seleção e não garantem percentuais de área. Veios geológicos são de rocha. Depósitos minerais exigem pintura.

Abra Veredas para ver o motor Avançado ou Varzea para ver leito, margem, estrada, plantas e minério. No segundo exemplo confira a água subterrânea no corte em Z 30, perto de X −25 e Y 26. Os exemplos de floresta e geologia também estão exportados no portátil. Para testar em um perfil separado do Java 1.20.1, copie a pasta do mundo que contém level.dat para saves, usando um destino livre.


Extraia a distribuição portátil e abra Vertente.exe. Em Meus projetos selecione Arboreto.vertente. O projeto contém um bosque de cinco espécies, uma estrada e um lago. O ZIP oferece também o mundo exportado na pasta Arboreto. O MSI atualiza a instalação anterior e inclui o projeto editável. Salve seus projetos pessoais fora da pasta do aplicativo.

## Pintar uma floresta

1. Escolha Vegetação. Defina raio, densidade e intervalo Y do solo onde a árvore pode nascer. A camada Vegetação deve estar ativa.
2. Em Automático a seleção considera bioma, umidade, temperatura, altitude em relação ao mar e declive. Em Vanilla escolha Espécies Vanilla e pesos. Em Procedural abra Editor procedural e biblioteca. Abrir o editor a partir de Automático e aplicar a mistura ativa o modo Procedural.
3. Selecione um modelo na biblioteca e use Substituir selecionada para trocar o integrante atual, ou + Adicionar à mistura para manter os dois. Clique no integrante da mistura para editar. Pesos 3 e 1 significam chances de 75% e 25% antes das restrições de terreno. Para plantar apenas uma espécie mantenha um integrante.
4. Aplique ao pincel e arraste em 2D. A densidade regula a chance de implantação. Espaçamento define a distância mínima entre bases em blocos. Agrupamento aumenta o contraste de manchas. Clareiras suprime regiões. Desnível máx. mede a maior diferença vertical em relação aos oito vizinhos. Umidade regula a influência da umidade local. Em Biomas permitidos use identificadores separados por vírgulas, por exemplo forest,taiga. Vazio aceita todos.
5. Clique em Inspecionar árvore no mapa e depois perto de um tronco. O painel mostra o exemplar implantado mais próximo, inclusive cortes pela margem ou por outra copa. A visualização Paisagem mostra a cobertura em 2D e projeta os blocos em 3D. Use o botão Girar para outra orientação.
6. Salve com Ctrl+S. Cada pincelada conserva a mistura e os parâmetros utilizados. Reabrir o projeto recupera o último pincel florestal salvo. Mudar o modelo não altera as pinceladas antigas. Pinte novamente para modificar uma região. Em Mundo, use FixedSeed para preservar a semente ao gerar. TreeSeed permite fixar a variação das árvores enquanto o ambiente continuar compatível.

## Criar uma espécie

A coluna direita edita o integrante selecionado na lista Mistura do pincel. Confirme números com Enter. Clique em Regenerar para ver uma variação determinística. Girar 90° altera apenas o ângulo. A amostra usa o gerador comum em terreno livre. O exemplar pintado depende da posição, da semente, do espaço disponível e das restrições.

- Altura mínima e máxima definem a extensão vertical do tronco em blocos. A copa e os ramos podem ultrapassá-lo. Espessura é a largura da seção quadrada. Inclinação é a proporção de desvio lateral. Raízes define quantas extensões superficiais partem da base.
- Quantidade e comprimento orientam os galhos principais. Secundários por galho controla as bifurcações. Escolha copa oval, cônica, colunar, pendente ou achatada. Diâmetro e altura definem o volume de referência. Densidade e irregularidade afetam o preenchimento.
- Mortas e Caídas são percentuais exclusivos, com soma máxima de 100. Mortas ficam sem folhas. Troncos caídos exigem apoio sob toda a extensão.
- Editar paletas e pesos separa tronco, galhos, raízes e folhas. Digite oak_log:3,birch_log:1 ou use + bloco e edite os pesos. O peso padrão é 1. Use apenas as opções listadas. Também são aceitos identificadores com prefixo minecraft:.
- Salvar espécie na biblioteca grava uma cópia JSON em %LOCALAPPDATA%\Vertente\Especies. O projeto guarda os parâmetros usados em cada gesto e não depende dessa pasta. Aplicar ao pincel confirma a mistura, mas só a pintura cria marcas no mundo.

## Limites e compatibilidade

O modo Vanilla usa modelos próprios de oito famílias com blocos Vanilla. Não reproduz os geradores internos do jogo. As raízes são superficiais. Um exemplar acima de Y 319 ou fora do projeto é descartado. O laço, o piso, a hidrografia, estradas e ocupação podem podar ou excluir exemplares. Modelos grandes e densos exigem mais memória. Projetos antigos são legíveis, mas a vegetação é recalculada pelo novo motor. Use Arboreto para comparar as espécies.
## Trabalhar com água

- Rio • Arraste o percurso com o botão esquerdo. Meia largura é o raio do canal em blocos. Margem define a faixa externa adicional. O plano da água é fixo por traço. Para terrenos elevados, escolha uma cota próxima ao piso.
- Lago • Clique para uma área circular ou arraste para formar uma área irregular. Para indicar Y absoluto desmarque Usar plano global. O editor calcula uma faixa de adaptação pela diferença de altitude e inclinação. A largura configurada é o mínimo da faixa, e define a área de material da margem.
- Em ambas as ferramentas o laço limita a região e a ponta quadrada altera o contorno. Os campos Y restringem as colunas editáveis. Os seletores Leito e Margem definem os blocos de superfície. Cruzamentos de superfície podem transformar estradas em pontes e recalcular água já existente.
- A profundidade de 1 a 16 é o máximo. A inclinação é expressa em blocos verticais por cem horizontais. Com raio 8 e inclinação de 50%, o centro pode atingir quatro blocos de profundidade. Aumente o raio ou a inclinação se o centro ficar raso. A margem externa permite a transição do nível do lago até a superfície. No rio ela define a faixa de material junto ao canal.
- Suavizar • Raio limita onde agir. Intensidade controla quanto da correção local aplicar. Preservar Y elevado reduz a influência de vizinhos com alturas muito diferentes. Comece com 70% de intensidade e 75% de preservação. O máximo é quatro blocos por passada. O painel inferior mostra o Y do piso e o da água.
- Para inspecionar, alterne entre Paisagem, Altitude e curvas, Drenagem e Corte horizontal. A vista isométrica representa o topo da água. O corte permite conferir o fundo.

## Geração regional

Abra Mundo e ajuste RegionalTerrain. Para comparar perfis, mantenha FixedSeed ativado e pressione Gerar. Novos mundos iniciam com geração regional. Projetos anteriores mantêm o modelo original de relevo até a ativação explícita. Salve como cópia antes de regenerar projetos antigos com lagos e suavizações, pois essas marcas são reaplicadas com a correção.

| Campo | Efeito |
|---|---|
| RegionScale | Escala continental de 24 a 4096 blocos |
| MountainGain | Peso das cordilheiras de 0 a 150 |
| Detail | Rugosidade fina de 0 a 100 |
| BiomeBlend | Variação climática local nas transições de 0 a 100 |
| CliffSlope | Inclinação para exposição rochosa de 1 a 50 |
| GroveScale | Escala dos agrupamentos florestais de 4 a 512 |
Escolha Novo mundo, nome, lado, tipo, predefinição e semente. Criar mundo usa o número exibido. Gerar sorteia outro número, exceto com Semente fixa. Para mudar depois use Mundo e FixedSeed. Para reproduzir um projeto da versão anterior, ative FixedSeed antes de gerar. Abrir, desfazer, pintar e exportar mantêm a semente. Um PNG ou mundo plano fixa o relevo por definição.

Meus projetos mostra arquivos recentes e exemplos. Salve uma cópia em Documentos antes de modificar um projeto antigo. Configurações guarda a preferência de semente fixa. As alterações em Mundo devem ser aplicadas com Gerar antes de trocar de ferramenta ou salvar. Para exportar, escolha pasta ou ZIP e um destino novo.

| Ferramenta | Efeito |
|---|---|
| Elevar, baixar, nivelar e suavizar | Modificam o terreno dentro do intervalo Y |
| Rio e Lago | Criam leitos, água e margens |
| Material e bioma | Alteram o piso e os biomas dos chunks |
| Vegetação | Escolhe espécies, pesos e distribuição em solo seco |
| Minério | Soma a concentração por passada até 200% por tipo. Limita por Y absoluto, profundidade relativa, rocha e laço. Em disputa de bloco, o tipo pintado por último tem preferência |
| Apagar veio | Limpa todos os tipos na área |
| Estrada | Define pavimento, nivela o caminho e exclui árvores |
| Laço | Limita as próximas marcas até Limpar laço |

As camadas ativas alteram a exportação. A cor da máscara indica intensidade do último minério. Para ver blocos use Corte horizontal. O exemplo Test02-Camadas ilustra árvores personalizadas, piso de tijolos de lama, madeira e diamantes. O ZIP inclui os mundos exportados. No MSI, abra Nascentes.vertente ou Serra-Demo.vertente em Meus projetos.
## Primeiro mapa

1. Abra Serra-Demo.vertente ou comece com Novo. O mapa é centrado em X/Z zero, com norte em cima. Use a roda para zoom, arraste com o botão direito para mover e clique em Ajustar para recentralizar.
2. Role a coluna direita até Mundo. Escolha um preset e ajuste as propriedades. Clique em Gerar antes de salvar, pintar ou exportar. Essas ações usam o último mundo gerado. As marcas são reaplicadas na ordem de criação.
3. Em 2D, arraste com o botão esquerdo. Elevar e Baixar usam aproximadamente força ÷ 10 por marca. Nivelar usa a força como altitude alvo. Lago escava e enche de água. Laço restringe as próximas marcas ao contorno. Use Limpar laço para voltar ao mapa inteiro.
4. Para reproduzir o depósito do exemplo, use Minério com iron_ore, raio 25, força 58, Y de −25 a 36, profundidade mínima 6, escala 5 e rocha * (qualquer). Clique em X 18, Z 32. A cor marrom indica a área permitida. Use Corte horizontal em Y 10 para examinar os blocos do veio em laranja. Apagar veio apaga a máscara. Passadas se acumulam por tipo. Não há minério automático.
5. Para uma estrada use cobblestone em Material / estrada, raio 3 e Y de −64 a 319. Arraste sobre uma floresta. O traçado inibe árvores próximas e nivela o piso. Evite declives extremos. Para materiais ou biomas, escolha a ferramenta e o respectivo seletor.
6. Use 2D / 3D para inspecionar a superfície, Girar para mudar a orientação e volte a 2D para pintar. Ctrl+Z e Ctrl+Y navegam pelo histórico em memória. Ctrl+S salva o projeto. Há recuperação periódica a cada 30 segundos após alterações em %LOCALAPPDATA%\Vertente\Auto.vertente. A substituição de um projeto gera .bak.
7. Em Exportar, indique um nome novo na pasta desejada. Selecione pasta ou ZIP. Esc cancela o processamento em andamento antes da compactação final. Para Java 1.20.1, a pasta que contém level.dat deve ficar diretamente em %APPDATA%\.minecraft\saves. Extraia ZIPs antes de jogar. No servidor Vanilla parado, use o nome da pasta em level-name e ajuste server.properties. Trabalhe em uma cópia. A abertura no cliente e no servidor ainda precisa ser verificada.

## Configuração

- N define o lado em blocos, múltiplo de 32 entre 32 e 2048. Comece com 256. Alterar N descarta a base PNG. A importação usa o canal vermelho redimensionado para o mapa em 8 bits.
- Seed é a semente global inteira de 64 bits. TreeSeed fixa a vegetação. Scale controla a escala horizontal, Relief a amplitude, Warp a deformação, Plano a cota da água, Land o deslocamento vertical e Island a queda nas bordas.
- Heat, Wet e Trees controlam calor, umidade e densidade de árvores. Use 0 a 100. Flow é a área mínima de contribuição para abrir canais. Valores maiores reduzem a quantidade de rios. Zero desativa os canais. Erosion suaviza o relevo e Caves escava túneis.
- Mode usa 0 sobrevivência, 1 criativo, 2 aventura ou 3 espectador. Difficulty usa 0 pacífico a 3 difícil. SpawnX e SpawnZ devem ficar dentro do mapa. O programa procura um local seco próximo. Evite mapas totalmente alagados.
- Border ativa a borda. Void controla a expansão do mundo principal. True usa plano vazio fora da área e desativa estruturas na geração. False permite terreno Vanilla e minérios além dos limites, com possíveis descontinuidades. A borda sozinha não impede a criação de chunks externos.
- O arquivo de exemplo foi exportado em criativo com comandos, borda e exterior vazio. O cliente deverá recalcular a iluminação. Um save novo não inclui session.lock, criado pelo jogo ao abrir.






