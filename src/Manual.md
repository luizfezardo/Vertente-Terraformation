# Vertente Studio 0.2 • início rápido

Escolha Novo mundo, nome, lado, tipo, predefinição e semente. Criar mundo usa o número exibido. Gerar sorteia outro número, exceto com Semente fixa. Para mudar depois use Mundo e FixedSeed. Para reproduzir um projeto da versão anterior, ative FixedSeed antes de gerar. Abrir, desfazer, pintar e exportar mantêm a semente. Um PNG ou mundo plano fixa o relevo por definição.

Meus projetos mostra arquivos recentes e exemplos. Salve uma cópia em Documentos antes de modificar um projeto antigo. Configurações guarda a preferência de semente fixa. As alterações em Mundo devem ser aplicadas com Gerar antes de trocar de ferramenta ou salvar. Para exportar, escolha pasta ou ZIP e um destino novo.

| Ferramenta | Efeito |
|---|---|
| Elevar, baixar, nivelar e suavizar | Modificam o terreno dentro do intervalo Y |
| Lago | Escava e preenche |
| Material e bioma | Alteram o piso e os biomas dos chunks |
| Vegetação | Define espécie e densidade em piso seco. Personalizada produz carvalho alto com galhos |
| Minério | Soma a concentração por passada até 200% por tipo. Limita por Y absoluto, profundidade relativa, rocha e laço. Em disputa de bloco, o tipo pintado por último tem preferência |
| Apagar veio | Limpa todos os tipos na área |
| Estrada | Define pavimento, nivela o caminho e exclui árvores |
| Laço | Limita as próximas marcas até Limpar laço |

As camadas ativas alteram a exportação. A cor da máscara indica intensidade do último minério. Para ver blocos use Corte horizontal. O exemplo Test02-Camadas ilustra árvores personalizadas, piso de tijolos de lama, madeira e diamantes. O ZIP inclui os mundos exportados. No MSI, abra Serra-Demo.vertente em Meus projetos.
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
- Seed é a semente global inteira de 64 bits. TreeSeed fixa a vegetação. Scale controla a escala horizontal, Relief a amplitude, Warp a deformação, Sea o nível do mar, Land o deslocamento vertical e Island a queda nas bordas.
- Heat, Wet e Trees controlam calor, umidade e densidade de árvores. Use 0 a 100. Flow é a área mínima de contribuição para abrir canais. Valores maiores reduzem a quantidade de rios. Zero desativa os canais. Erosion suaviza o relevo e Caves escava túneis.
- Mode usa 0 sobrevivência, 1 criativo, 2 aventura ou 3 espectador. Difficulty usa 0 pacífico a 3 difícil. SpawnX e SpawnZ devem ficar dentro do mapa. O programa procura um local seco próximo. Evite mapas totalmente alagados.
- Border ativa a borda. Void controla a expansão do mundo principal. True usa plano vazio fora da área e desativa estruturas na geração. False permite terreno Vanilla e minérios além dos limites, com possíveis descontinuidades. A borda sozinha não impede a criação de chunks externos.
- O arquivo de exemplo foi exportado em criativo com comandos, borda e exterior vazio. O cliente deverá recalcular a iluminação. Um save novo não inclui session.lock, criado pelo jogo ao abrir.

