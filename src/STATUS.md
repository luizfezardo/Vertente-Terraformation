# Vertente Studio 0.5.0 • Windows x64

Versão local de avaliação. Fontes, portátil autônomo, MSI e comparações estão separados das versões anteriores. Nenhum projeto pessoal foi convertido ou publicado. Nenhuma alteração foi enviada ao GitHub. Ao abrir um arquivo antigo, o motor padrão é Legado. Os dois motores usam as correções de drenagem e flora. A aparência recalculada pode mudar. Mantenha o original e salve uma cópia pelo diálogo de arquivo. Gerar modifica a sessão, com histórico, sem sobrescrever o projeto em disco.

## Diagnóstico dos riscos

Em Planícies medievais, 512 × 512, seed 78231, continente, escala 180, relevo 19, deslocamento 15, deformação 32, calor 59, umidade 57, árvores 31, fluxo 350 e plano 63, reproduzimos o problema da imagem. A semente é de reprodução local. A dos prints não foi informada.

A quantização cria grandes áreas empatadas. A fila do Priority-Flood antiga ordenava as cotas iguais pelo índice linear. Quando não havia descida estrita em D8, a célula herdava esse predecessor, favorecendo noroeste. A acumulação reforçava o traçado e a escavação o alargava. A causa já aparece na máscara de canais anterior à renderização. Ao alterar somente o desempate, as imagens de elevação inicial, erodida e preenchida permaneceram idênticas por SHA-256 e os riscos caíram antes de alterar o raster.

| Variante | Centros totais | Direção NO | Partidas com ≥16 passos retos | Maior reta | Células fluviais |
|---|---:|---:|---:|---:|---:|
| Anterior | 7942 | 5560 | 532 | 57 | 52742 |
| Só desempate | 5047 | 1163 | 0 | 7 | 40427 |
| Legado corrigido | 7078 | 1245 | 0 | 15 | 26970 |
| Avançado | 5385 | 815 | 0 | 13 | 22270 |

O resultado final também usa cotas contínuas, desempate espacial por seed, queda ponderada, saídas terminais e escavação separada. Terreno inteiramente plano não inicia canais por acumulação arbitrária. A primeira tentativa falhou no teste de profundidade de diamante. A correção preserva as 4096 colunas em Y 86 e o teste original passou. Outra medição identificou retas na borda. Tornar as saídas terminais reduziu o máximo do Continente Legado de 59 para 15 na seed 2026.

O ensaio final de 18 cenários cobriu sementes 78231, 934 e 2026, Planícies medievais, Continente e Ilha, Legado e Avançado. Todas as variantes finais tiveram canais e nenhuma teve 16 passos consecutivos na mesma direção. Não é garantia para todas as seeds. O algoritmo ainda usa oito direções. No caso principal houve 659 e 500 cruzamentos de chunk, respectivamente. TESTES.txt exclui centros terminais na contagem de direções. Comparacoes.zip inclui tabelas, rasters de todas as etapas, cortes e capturas da floresta. Consulte Leia-me.md no arquivo para interpretar as métricas.

## Funcionalidades e testes

- Motor Avançado disponível na criação e em Mundo. Há controle de geologia, clima, vales, erosão, cavidades, cobertura e formações naturais. O corte vertical e o horizontal consultam os blocos gerados. Mais detalhes em Arquitetura.md.
- Plano global Y 63 corresponde ao bloco superior 62. Rio e Lago aceitam cota alternativa e modo subterrâneo. Várzea validou leitos em 58 e 59, água subterrânea no bloco 26 e teto em 27. Testes separados de rio, lago e suavização em plano, degrau e montanha conferiram limites, reaplicação e exportação. O plano de superfície é restrito a locais compatíveis com o relevo, até seis blocos de diferença e dentro da capacidade da margem. Um traçado pode ser interrompido numa encosta.
- Veredas teve 99 árvores, 1272 células fluviais e nenhuma máscara mineral inicial. O teste comparou a geração padrão com uma única thread. Em Várzea houve 592 pares de grama alta, 114 papoulas, 1148 blocos de minério de ferro comum e 1217 em ardósia. O teste exercitou paletas, estrada, troncos caídos, plantas, pedras e reabertura com cache. A concentração de diamante no teste Camadas passou de 2506 a 11895 blocos com a segunda passada. Esse teste sorteia a seed.
- Arboreto, seed 134196, produziu 99 árvores de cinco espécies, 42201 blocos e topo Y 119. Conferidos sete modelos procedurais e oito famílias Vanilla, variação por posição e seed, conectividade, filtros e máscaras, teto Y 319 e rejeição de exemplar acima dele. Galerias de seis exemplares usam a geometria do gerador. Os modelos Vanilla são aproximações próprias.
- A suíte terminou em OK. 844 chunks em 17 mundos com DataVersion 3465, 24 seções por chunk, Y −64 a 319. Releitura de blocos e biomas, eixos, folhas e plantas duplas, análise com fNbt e catálogo local de 1003 blocos e 64 biomas. O projeto reaberto preserva parâmetros e marcas. Os mundos do portátil acompanham as respectivas bases editáveis.
- No estudo 512 × 512, medianas de 495 ms no Legado e 882 ms no Avançado em nove cenários por motor, com duas imagens intermediárias e sem exportação. Medição local com outras tarefas em execução. O teste de interface do EXE levou 2902 ms para gerar e desenhar 512 × 512, com 147 eventos de temporizador. Exercitou troca de painéis, leitura de projetos e capturas. Cancelamento do cache testado separadamente. MSI extraído por WiX e SHA-256 do EXE conferido contra o portátil.

## Limites e pendências

- Cliente Minecraft Java 1.20.1 não testado. Não havia cliente Vanilla pronto para essa verificação. Servidor não iniciado nesta edição e EULA mantida sem aceite a pedido do usuário. Servidor.txt é histórico. Ficam pendentes iluminação, atualizações de água e plantas, spawn e carregamento real no jogo. Nenhum arquivo do jogo foi redistribuído.
- A densidade 3D trata cavernas sob uma superfície editável de uma altura por coluna. Não há equivalência integral com Terra, biomas verticais, importação de pacotes, simulação hidráulica completa ou importação de árvores .schem e .nbt. O sub-bosque usa filtros globais e regras por planta. Os intervalos geológicos são por conjunto. A prévia usa cores simplificadas.
- As capturas são do aplicativo. Não houve ensaio máximo de 2048², avaliação manual de todos os diálogos, instalação ou desinstalação do MSI. Os binários não são assinados. A instalação MSI é uma atualização da instalação anterior. Use o portátil extraído em pasta própria para manter ambas disponíveis. Ver Historico-0.4.md e históricos anteriores para limites herdados.
