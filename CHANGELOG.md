# Histórico de atualizações

## 0.4.0 — Paisagens e mundo vivo

**28/12/2026** · Próxima versão pública após 0.3; consolida as compilações internas 0.4.0 (árvores e florestas) e 0.5.0 (paisagens e mundo vivo). Binários originais identificados internamente como 0.5.0.

### Motor de geração e geologia

- Motor Avançado com densidade 3D de cavernas sob uma superfície editável; motor Legado preservado.
- Controles de geologia, clima, vales, erosão, cavidades, cobertura, formações naturais e cortes verticais/horizontais.
- Projetos antigos continuam legíveis; regeneração pode alterar a hidrografia e a vegetação.

![Menu inicial e escolha do motor](docs/imagens/v04-menu-inicial.png)

![Motor avançado: projeto Veredas](docs/imagens/v04-veredas-3d.png)

### Correção dos riscos diagonais

A investigação reproduziu o problema em Planícies medievais, 512 × 512, seed de teste 78231. O desempate por índice linear em cotas iguais do Priority-Flood favorecia trajetos para noroeste. A correção mudou o desempate e o cálculo de drenagem, manteve saídas terminais e separou a escavação do cálculo de fluxo.

| Variante | Partidas com pelo menos 16 passos retos | Maior reta (passos) |
|---|---:|---:|
| Anterior | 532 | 57 |
| Só desempate | 0 | 7 |
| Legado corrigido | 0 | 15 |
| Avançado | 0 | 13 |

| Antes | Depois no Legado |
|---|---|
| ![Antes da correção](docs/imagens/v04-drenagem-antes.png) | ![Depois da correção](docs/imagens/v04-drenagem-depois-legado.png) |

![Motor Avançado na mesma seed: outro relevo](docs/imagens/v04-drenagem-avancado.png)

O motor Avançado muda o relevo, portanto sua imagem não isola apenas a drenagem. As métricas completas e os rasters estão no [pacote de comparações](downloads/Vertente-0.4-comparacoes.zip).

### Rio, lago e superfícies

- Nível global de água padrão Y 63 (topo do bloco Y 62), cota alternativa por gesto e modo subterrâneo.
- Misturas ponderadas de blocos independentes para leitos, margens e estradas.
- A cota manual precisa ser compatível com o relevo e a capacidade da margem; o traçado ainda pode ser interrompido em encostas.

![Várzea: água, materiais, estradas e vegetação](docs/imagens/v04-varzea-2d.png)

### Árvores, florestas e mundo vivo

- Modos Automático, Vanilla e Procedural, biblioteca, presets editáveis e misturas ponderadas.
- Troncos curvos e afilados, raízes, ramificações, folhagem, formatos de copa e variações da geometria.
- Paletas de materiais, galerias de exemplares por espécie, filtros de solo, altitude, densidade, espaçamento e agrupamento.
- Grama baixa e alta, flores, arbustos, rochedos e madeira caída.
- Estados de troncos/orientação e folhas, plantas duplas e heightmaps exportados.

| Editor de espécies — desenvolvimento interno 0.4 | Editor aprimorado — build atual |
|---|---|
| ![Editor inicial de espécies](docs/imagens/v04-especies-inicial.png) | ![Editor da build atual](docs/imagens/v04-editor-especies.png) |

![Galeria de carvalhos](docs/imagens/v04-galeria-carvalho.png)

![Galeria de pinheiros](docs/imagens/v04-galeria-pinheiro.png)

### Testes realizados e limitações

- 18 cenários finais de drenagem (três sementes, três tipos de terreno, dois motores); nenhum apresentou 16 passos consecutivos na mesma direção.
- 844 chunks em 17 mundos relidos, com 24 seções por chunk, DataVersion 3465 e conferência de blocos/biomas. Na compilação interna anterior: 744 chunks em 15 mundos.
- Sete modelos procedurais e oito famílias Vanilla simplificadas, geometria e filtros testados; validação de teto Y 319, reabertura de projetos, paralelismo e paletas.
- Medianas locais de 495 ms (Legado) e 882 ms (Avançado) em mapas 512 × 512 no estudo; sem exportação. Não é um benchmark universal.
- O executável abriu os exemplos e produziu capturas reais; MSI compilado e extraído; hash do EXE idêntico ao portátil.
- **Carregamento no cliente Minecraft 1.20.1 não validado.** Servidor não iniciado na edição atual. Iluminação, atualizações de água e plantas e instalação real continuam pendentes. Não há equivalência integral com Terra, erosão física completa, biomas verticais ou importação .schem/.nbt.

[Relatório técnico atual](src/STATUS.md) · [Arquitetura](src/Arquitetura.md) · [Relatório da compilação interna 0.4](src/Historico-0.4.md) · [Resultados detalhados](src/TESTES.txt) · [Downloads](downloads/)

---

Notas das versões desktop do Vertente Studio. As imagens abaixo foram obtidas dos próprios executáveis de demonstração. Não são capturas do Minecraft. Cada versão tem documentação técnica detalhada vinculada.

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

### Verificações e observações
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

### Verificações e observações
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

### Verificações e observações
- Compilação Release e suíte de integração executadas.
- 260 chunks relidos; comparação dos blocos com o modelo, incluindo coordenadas negativas.
- Limites iniciais de memória, geração e interface; carregamento no Minecraft ainda não validado.
- Instalador compilado e executável verificado, sem teste real de instalação/desinstalação.

![Vertente 0.1: primeira visualização desktop](docs/imagens/v01-editor-3d.png)

[Relatório da versão 0.1](src/Historico-0.1.md)

