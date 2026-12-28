# Vertente Studio 0.2 • resultado real

Continuação da solução 0.1. O estado anterior está em Historico-0.1.md. A cópia em v02 não substituiu os arquivos originais. O MSI usa o mesmo UpgradeCode e atualiza a instalação anterior. Guarde projetos de trabalho fora da pasta do aplicativo.

## Minecraft Java 1.20.1 • validação parcial

O mundo ainda não foi aberto no jogo. Foi localizado o cliente 1.20.1 no CurseForge. O launcher ativo mostrava apenas um perfil 1.20.1 com Fabric e uma sessão 26.4.1 já estava em jogo. Não encerrei a partida nem iniciei uma segunda instância. Também encontrei o JAR local do servidor 1.20.1 (SHA-1 84194A2F286EF7C14ED7CE0090DBA59902951553). O teste de servidor dedicado depende de confirmação do aceite da EULA. Não alterei eula.txt. A inspeção visual no cliente, a iluminação recalculada, o spawn, o comportamento dos fluidos, a transição para chunks novos, a gravação e reabertura pelo jogo continuam sem comprovação.

Executei a classe net.minecraft.data.Main do JAR com Java 17 e opções --server --reports. O gerador de dados Vanilla forneceu 1.003 identificadores de bloco e 64 biomas. A suíte verificou os identificadores nas paletas exportadas. Não executou o servidor de jogo. O leitor próprio verificou cada bloco e amostra de bioma contra o modelo, e fNbt analisou os documentos NBT. Não há validação integral dos estados no motor do jogo.

## Testes realizados

- TESTES.txt registra 4 + 16 + 256 chunks relidos, inclusive coordenadas negativas. O leitor aceita o caminho da pasta generated do gerador de dados como segundo argumento após o destino. Sem ele, a comparação com os registros oficiais fica desativada.
- O mundo Test02-Camadas tem 64 × 64 blocos. Na mesma semente, 35% gerou 2.152 diamantes no modelo. Com 185% foram 9.996, também relidos no Anvil. Os números variam com a semente aleatória da suíte. A profundidade testada foi de 15 a 55 blocos. Leitura confirmou 113 tábuas de carvalho, 49 tijolos de lama e vegetação. O exemplo Serra-Demo tem 1.457 blocos de estrada e 9.454 minérios de ferro.
- Verificações de semente fixa e sorteada, relevo diferente entre sementes, igualdade serial/paralela, cache, cancelamento do motor, máscaras, histórico, persistência de projeto com marcas e configurações. O executável abriu o projeto Serra-Demo da 0.1.
- Teste --smoke no executável publicado, tela inicial, troca dos painéis de estrada, vegetação e minério, capturas 2D/3D e geração fixa de 512 × 512 em 1.796 ms com 109 eventos de temporizador na interface. Não é um benchmark universal. Não reproduzi um travamento específico do usuário com passos conhecidos. Identifiquei renderização síncrona e excesso de callbacks. A rasterização e o salvamento automático passaram para tarefas de fundo. A exportação agora limita notificações por percentual. A interface informa a etapa de geração. Não há garantia de latência em mapas grandes, importação PNG e gravação manual.
- A solução e o portátil foram compilados. Instalação e desinstalação reais não exercitadas. Pacotes sem assinatura digital.

## Mudanças e pendências

- Desktop usa a paleta e as colunas do HTML 0.6, com painel contextual, tabela em Ajuda, tela inicial, recentes, configurações, predefinições e camadas ativas. A correspondência visual é parcial. Faltam ícones, controles deslizantes, navegação e composição exatas, edição regional completa, importação de JSON do protótipo e dimensões retangulares. A grade de propriedades ainda usa nomes técnicos em inglês.
- Projetos usam o formato SQLite v1 com propriedades opcionais adicionais. A geração padrão sorteia 64 bits e a edição reaplica as marcas sem sortear. Desfazer e refazer persistem somente na sessão. Sem migração avançada ou Zstandard.
- Depósitos separados por tipo com intensidade cumulativa, intervalo relativo, Y e suavização. A última marca do mesmo tipo redefine os limites locais. Faltam pincel separado para deslocar centro vertical, redução por botão direito, apagamento seletivo, estimativas, pureza e orientação. A prévia mostra a máscara mais recente.
- Vegetação conta com seleção de troncos e copas Vanilla simplificados e modelo personalizado com ramificações fixas. Não há L-systems, colonização espacial ou editor de arquitetura de árvore. Materiais adicionais e exclusão de vegetação nas estradas funcionam. Faltam rotas automáticas, pontes, splines, mistura de blocos e limite de inclinação.
- As demais limitações de Historico-0.1.md continuam, incluindo erosão hidráulica completa, controles de cavernas, clima avançado, estruturas, tiles LRU, plug-ins dinâmicos, seleções booleanas, camadas com prioridades e opacidade, câmera livre e aceleração 3D. A versão é incremental e não cobre toda a especificação original.
A extração do MSI 0.2 confirmou SHA-256 idêntico entre o executável instalado no pacote e o portátil.
