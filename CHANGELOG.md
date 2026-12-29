# Changelog

## 0.5.0 - 28/12/2026

Compilação interna 0.6.0.

### Corrigido

- Rios e lagos manuais agora adaptam o leito e as margens à cota definida, mesmo em terrenos inclinados. A prévia distingue canal e transição; a área de adaptação pode ser extensa.
- Redução da drenagem automática em altitude elevada, margens mais contidas e relevo menos áspero.
- Busca de spawn em todo o mapa; exportação recusa mapas sem posição segura e verifica cobertura antes de concluir.
- Menos troncos caídos, rochas integradas ao piso e ajustes na geometria das árvores.
- Filtros de árvores, vegetação rasteira e decoração nas vistas 2D/3D, sem alterar os dados exportados.

| Antes | Depois |
|---|---|
| ![Rio em degrau, antes](docs/imagens/v05-rio-antes.png) | ![Rio em degrau, depois](docs/imagens/v05-rio-depois.png) |
| ![Relevo 512, antes](docs/imagens/v05-relevo-antes.png) | ![Relevo 512, depois](docs/imagens/v05-relevo-depois.png) |

![Vista 3D de Veredas](docs/imagens/v05-veredas-3d.png)

### Testes

- Mapa de 2048 × 2048: 16.384 chunks previstos e relidos, inclusive centro, bordas e cantos. O problema original de somente as bordas aparecerem não foi reproduzido nos arquivos ensaiados.
- Exportação local de 2048²: 202,424 s na compilação anterior e 26,542 s na nova, em medições únicas com terrenos diferentes. Não é garantia de desempenho em outras máquinas.
- Spawn corrigido no caso de teste com terra distante; uma amostra totalmente submersa foi recusada.
- Seis tentativas manuais que antes produziam zero células de água foram repetidas com sucesso em plano, rampa e degrau.
- Em amostra de 256², os troncos horizontais passaram de 105 para 5; zero ao desligar a geração natural.
- Suíte final: 20 destinos e 1.392 chunks, além dos benchmarks. MSI extraído e executável comparado por SHA-256.

### Pendências

- Abrir o mundo no cliente Minecraft Java 1.20.1, conferir spawn, iluminação, física da água, plantas e instalação/desinstalação real do MSI.
- Mapas além de 2048, vistas 3D de 2048 e projetos densamente editados não cobertos integralmente pelos ensaios.
- Mundo em Branco e interface básica/avançada estão no planejamento, não nesta compilação.

[Status técnico](src/STATUS.md) | [Testes](src/TESTES.txt) | [Comparações](downloads/Vertente-0.5-comparacoes.zip)

---

## 0.4.0 - 28/12/2026

Release pública com as alterações das compilações internas 0.4.0 e 0.5.0.

### Adicionado

- Motor Avançado, mantendo o Legado para projetos anteriores.
- Controles de terreno, clima, geologia, cobertura e cortes do mapa.
- Cota de água global e por gesto (padrão Y 63), reservatórios subterrâneos e materiais ponderados nos leitos, margens e estradas.
- Biblioteca de árvores, editor de espécies, galerias, sete presets procedurais e oito famílias Vanilla simplificadas.
- Troncos curvos, ramificações, copas variadas, plantas baixas e altas, flores, pedras e troncos caídos.

![Menu inicial](docs/imagens/v04-menu-inicial.png)

![Editor de espécies](docs/imagens/v04-editor-especies.png)

![Galeria de carvalhos](docs/imagens/v04-galeria-carvalho.png)

![Galeria de pinheiros](docs/imagens/v04-galeria-pinheiro.png)

### Corrigido

O problema dos riscos diagonais foi reproduzido em terreno continental, preset Planícies medievais, seed 78231, 512 × 512. Em cotas iguais, o Priority-Flood desempata pelo índice linear; isso favorecia a direção noroeste. A correção usa desempate espacial por seed, cotas contínuas, saídas terminais e escavação separada do fluxo.

| Variante | Partidas com 16+ passos retos | Maior reta |
|---|---:|---:|
| Antiga | 532 | 57 |
| Só desempate | 0 | 7 |
| Legado corrigido | 0 | 15 |
| Avançado | 0 | 13 |

| Antes | Depois (Legado) |
|---|---|
| ![Antes](docs/imagens/v04-drenagem-antes.png) | ![Depois](docs/imagens/v04-drenagem-depois-legado.png) |

![Avançado na mesma seed, com relevo diferente](docs/imagens/v04-drenagem-avancado.png)

![Projeto Várzea](docs/imagens/v04-varzea-2d.png)

### Testes

- 18 cenários finais, três seeds, três tipos de terreno e dois motores. Nenhum apresentou 16 passos consecutivos na mesma direção.
- 844 chunks relidos em 17 mundos, DataVersion 3465. Conferidos blocos, biomas e estados de vegetação.
- Geometria de árvores, limites Y, máscaras, paletas e reabertura de projetos testados.
- Mediana local para geração de 512 × 512: 495 ms no Legado e 882 ms no Avançado, sem exportação.
- MSI compilado e extraído; SHA-256 do EXE idêntico ao portátil.

### Pendências

- Abertura no Minecraft 1.20.1, iluminação, água, atualização de plantas e instalação/desinstalação real ainda não verificadas.
- Um traçado manual de água pode ser interrompido em desníveis incompatíveis.
- Sem biomas verticais, erosão física completa ou importação de árvores .schem/.nbt.

[Status técnico](src/Historico-0.5.md) | [Arquitetura](src/Arquitetura.md) | [Relatório interno anterior](src/Historico-0.4.md) | [Testes da compilação](downloads/Vertente-0.4-comparacoes.zip) | [Comparações](downloads/Vertente-0.4-comparacoes.zip)

---

## 0.3.0 — Hidrografia e relevo

**28/12/2026**

### Novidades
- Ferramentas de rio e lago independentes, com largura, profundidade, margem, inclinação e materiais configuráveis.
- Perfil regional de geração: campos de elevação, transições climáticas, rocha exposta em encostas e agrupamento da vegetação.
- Representação do nível da água na prévia isométrica.

### Correções
- Corrigido o rebaixamento cumulativo causado por múltiplas marcas de lago no mesmo gesto.
- Suavização local com leitura estável, pesos por distância e diferença de altura, arredondamento final e limite de quatro blocos por passada.
- Preservação das estradas e dos cursos naturais durante a edição da água.
- Referência vertical consistente entre o modelo e os heightmaps exportados.

### Testes e limitações
- Em teste controlado sobre plano Y 120, a queda máxima causada pelo gesto de lago passou de 180 para 4 blocos (mesmo cenário de diagnóstico; não é um limite para todos os parâmetros).
- 676 chunks relidos em 13 mundos; sem divergência nos heightmaps de nove casos controlados de hidrografia e suavização.
- O executável renderizou as vistas e passou pelos testes de painéis; MSI e portátil compilados.
- Validação em cliente Minecraft 1.20.1 continua pendente. O teste de servidor foi interrompido por exigência do aceite da EULA.
- A geração regional é implementação própria inspirada em conceitos do Terra. Não há erosão física completa ou importação de pacotes Terra.

![Vertente 0.3: edição de rios](docs/imagens/editor-2d.png)

![Vertente 0.3: visualização isométrica de Nascentes](docs/imagens/editor-3d.png)

[Detalhes técnicos e limitações](src/Historico-0.3.md) · [Downloads 0.3](downloads/Vertente-0.3-win-x64.zip)

---

## 0.2.0 — Studio, ferramenta contextual e camadas

**28/12/2026**

### Novidades
- Interface desktop reorganizada com base no protótipo HTML 0.6; menu inicial, projetos recentes, predefinições e configurações.
- Painéis contextuais para as ferramentas.
- Seeds aleatórias por padrão e opção de seed fixa.
- Pintura de depósitos por minério com intensidade cumulativa e intervalos de altitude/profundidade.
- Vegetação com modelos Vanilla simplificados e opção personalizada; materiais adicionais e exclusão de árvores nas estradas.

### Correções
- Rasterização e salvamento automático em segundo plano, com indicação das etapas de geração e progresso de exportação.

### Testes e limitações
- 276 chunks relidos; testes de concentração mineral, materiais, persistência de projetos, seeds e exclusão de vegetação das estradas.
- Teste de interface com mapa de 512 × 512 e verificação de troca de painéis.
- Exportação compatível estruturalmente com registros Vanilla 1.20.1; carregamento no jogo não confirmado.
- Ainda faltavam refinamentos de hidrografia, controles de árvores e equivalência completa com o HTML.

![Vertente 0.2: painel contextual de minério](docs/imagens/v02-editor-2d.png)

![Vertente 0.2: prévia isométrica](docs/imagens/v02-editor-3d.png)

[Relatório da versão 0.2](src/Historico-0.2.md)

---

## 0.1.0 — Primeira versão desktop

**28/12/2026**

### Novidades
- Solução modular C#/.NET 10, geração procedural por seed, relevo, clima, biomas, hidrografia e cavernas simplificadas.
- Editor de pincéis, laço, altura, materiais, minérios, vegetação e estradas.
- Salvamento de projetos, prévias 2D e isométrica e exportação nativa NBT/Anvil para Java Edition 1.20.1.
- Distribuição inicial Windows x64 com instalador MSI e versão portátil.

### Testes e limitações
- Compilação Release e suíte de integração executadas.
- 260 chunks relidos; comparação dos blocos com o modelo, incluindo coordenadas negativas.
- Limites iniciais de memória, geração e interface; carregamento no Minecraft ainda não validado.
- Instalador compilado e executável verificado, sem teste real de instalação/desinstalação.

![Vertente 0.1: primeira visualização desktop](docs/imagens/v01-editor-3d.png)

[Relatório da versão 0.1](src/Historico-0.1.md)


