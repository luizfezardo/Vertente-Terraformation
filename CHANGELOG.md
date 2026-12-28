# Histórico de atualizações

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

[Detalhes técnicos e limitações](src/STATUS.md) · [Downloads atuais](downloads/)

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
