# Vertente Studio 0.3 • hidrografia, suavização e relevo

A versão 0.2 permaneceu intacta. A solução atual deriva de seu código. Consulte Historico-0.2.md e Historico-0.1.md para o histórico. O MSI atualiza a instalação anterior e o ZIP permite executar separadamente.

## Diagnóstico dos desfiladeiros

Os prints mostram um sintoma compatível com o defeito reproduzido. Sem o projeto e o histórico do mapa fotografado não se pode atribuir cada desnível daquela imagem a uma operação específica.

Executei tests/Diagnosis.cs com o motor original, antes de editar Engine, e novamente ao final. Para repetir na compilação atual use dotnet run --project tests -c Release -- --diagnose. A malha é de 128 × 128, com 25 marcas de raio 8 afastadas quatro blocos no mesmo gesto.

| Operação | Dados de entrada | 0.2 | 0.3 |
|---|---|---|---|
| Lago com força antiga 80 | Plano Y 120 | mínimo −60, queda 180, soma dos deltas −183.268 | mínimo 116, queda 4, soma −3.120 |
| Suavizar com força 80 | Alternância Y 120/121 | variação de −1 a 0, soma −700 | variação zero, soma zero |

No Lago cada marca tomava como referência o centro rebaixado pela anterior e subtraía novamente a profundidade. A queda até o limite acontecia antes da exportação. Na 0.3 as marcas de um gesto formam uma máscara única, e a coluna registra a altura anterior à escavação. Nos testes com parâmetros antigos a profundidade efetiva ficou limitada pela combinação raio 8 e inclinação padrão 50%. O Suavizar antigo dividia inteiros e modificava vizinhos durante a leitura. O filtro atual calcula pesos pela distância e diferença de Y em uma janela 5 × 5. Aplica o resultado depois da leitura, arredonda ao final e limita o ajuste a quatro blocos por passada. Não há garantia de conservação matemática do volume.

## Alterações

- Rio e Lago têm painéis próprios. A largura, a profundidade, a faixa de margem e a inclinação controlam o perfil. O nível de lago pode ser automático ou explícito. O laço e os limites Y restringem a área. O leito e a margem recebem blocos configuráveis. Ruas e cursos naturais existentes são protegidos. Um limitador reduz mudanças bruscas no deslocamento vertical entre colunas adjacentes.
- A referência de altura do piso é Cell.H. O topo visível de solo ou água é Vertical.Surface. A faixa do formato é −64 a 319. A edição de superfície usa −60 a 295, com reserva para rocha de fundo e copas. O exportador mede o topo real dos blocos e grava os heightmaps como primeiro espaço acima do topo relativo a −64. A prévia isométrica usa o topo da água. Para o leito consulte a altitude do piso ou o corte horizontal.
- Perfil regional, samplers determinísticos, elevação com transição entre colinas e montanhas, clima, rocha por declividade e agrupamento de vegetação. Consulte Terra.md para fontes e licenças. Sem importação de código ou dados do Terra.
- O perfil regional inicia ativo em novos projetos do menu. Projetos v1 antigos conservam o gerador base. A correção é aplicada ao reproduzir marcas antigas de Lago e Suavizar, portanto o resultado dessas marcas pode mudar. Não há edição dos arquivos originais durante a abertura.

## Validação executada

A suíte tests/HydroTests.cs criou nove mundos de 64 × 64 com altura de entrada controlada. Sem árvores nesses casos, o leitor comparou WORLD_SURFACE e OCEAN_FLOOR a cada coluna do modelo usado na prévia. Também decodificou blocos e biomas em todas as seções. Não houve divergências. Os números abaixo são diferenças no piso, em blocos.

| Cenário | Rio | Lago | Suavizar no pico de teste |
|---|---|---|---|
| Planície | −4 a 0 | −4 a 0 | 115 → 111 |
| Montanha | −4 a 0 | −4 a +1 | 185 → 181 |
| Degrau de 55 blocos | −4 a 0 | −4 a 0 | 115 → 111 |

A suavização atuou sobre uma saliência artificial de cinco blocos. O patamar plano contínuo foi preservado em teste separado. Em todos os casos de água a diferença entre os deslocamentos de colunas vizinhas foi no máximo um bloco. Esse valor não inclui o declive original. As verificações incluem áreas externas, material de leito, borda, profundidade, repetição de lago 20 vezes, nível incompatível, estrada protegida, extremos de Y, reabertura do projeto e cache. O perfil regional apresentou igualdade entre execução serial e paralela e respondeu à variação do ganho de montanhas.

TESTES.txt registra 676 chunks em 13 mundos, incluindo Nascentes, regressões de minérios e 1.457 blocos de pedregulho da estrada de referência. Conferência com fNbt, leitor próprio e registros Vanilla 1.20.1. O executável abriu Serra-Demo e Nascentes, passou pelas verificações de visibilidade dos painéis e produziu as vistas 2D e 3D. O teste de 512 × 512 mediu 1.745 ms e 94 eventos de temporizador. WiX compilou o MSI. O SHA-256 do executável extraído coincide com o portátil. Instalação e desinstalação não executadas.

## Minecraft Java 1.20.1 e limitações

Tentei iniciar o servidor Vanilla em 127.0.0.1 com uma cópia de Nascentes, Java 17 e sem mods. Ele encerrou antes de carregar o mundo, exigindo aceite da EULA, conforme Servidor.txt. Nenhum aceite foi registrado pelo agente. O cliente gráfico 1.20.1 também não foi testado nesta versão. A abertura, a iluminação e as atualizações de fluidos em jogo continuam pendentes. O teste estrutural não comprova esses comportamentos.

O canal manual acompanha a altitude local, sem impor fluxo monotônico. Lagos podem ficar descontínuos em declives incompatíveis. A margem pode proteger parte de uma escarpa ou preencher um pequeno desnível. A seção molhada pode ficar menor que a largura pintada se a inclinação for baixa. A evolução regional não inclui estruturas gerais, erosão física completa ou importação de pacotes Terra. As demais limitações da versão anterior, inclusive a ausência de câmera livre e cache regional em disco, permanecem.
