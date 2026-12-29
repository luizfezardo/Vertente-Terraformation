# Vertente Studio 0.7.0 • Windows x64

Versão local baseada na 0.6.0. Portátil independente e MSI por usuário. O MSI usa a mesma identidade de atualização. Prefira extrair o portátil em pasta nova para usar as duas versões lado a lado. Projetos pessoais não foram substituídos. O relevo e a flora são recalculados ao abrir. Guarde uma cópia para preservar a aparência anterior.

## Vale do Reno

O log do Java 1.20.1 registra 731 erros de acesso na pasta temporária da seed 6394415773392934339 com lado 1056. Há também 4.286 falhas na de lado 1216. A 0.6 criava level.dat antes das regiões. O jogo podia listar o mundo enquanto o escritor mantinha arquivos Anvil abertos com acesso exclusivo. Isso explica leituras falhas e é compatível com o interior vazio e o nascimento sobre o vazio. Não foi possível determinar o primeiro bloco em que o jogador caiu na sessão original.

Reprodução controlada com as duas seeds e dimensões na 0.6. O observador encontrou um save visível e arquivo bloqueado durante a exportação. Na 0.7, nenhuma das 99 verificações por tamanho encontrou um mundo publicado antes da hora. As regiões são fechadas e conferidas antes da publicação de level.dat. A correção previne novas aberturas parciais. Não repara arquivos já modificados pelo jogo.

SafeSpawn busca o piso seco elegível mais próximo, com entorno 3 × 3, variação de até um bloco e dois espaços de ar. Se não houver ponto seguro a exportação falha sem publicar o save. A suíte cobre centro inundado, mapa sem piso e cancelamento.

## Verificação do conteúdo

Motor Avançado, continente, escala 190, relevo 58, deslocamento 3, calor 55, umidade 50, árvores 44 e plano 63. A seed e o tamanho do Vale foram confirmados. Os demais parâmetros são de teste, pois não foi identificado o projeto original completo. O pacote Vale-1056 reproduz esse ensaio.

| Lado | Seed | Chunks lidos / esperados | Interior | Borda sem cantos | Cantos | Spawn gravado X Y Z |
|---|---|---|---|---|---|---|
|512|934|1024 / 1024|900|120|4|0 66 0|
|1024|934|4096 / 4096|3844|248|4|0 66 0|
|1056|6394415773392934339|4356 / 4356|4096|256|4|−17 75 20|
|1216|−2981397769285566650|5776 / 5776|5476|296|4|1 65 1|
|1504|−2432261198476705973|8836 / 8836|8464|368|4|−4 66 2|
|2048|934|16384 / 16384|15876|504|4|0 66 0|

40.472 chunks conferidos, incluindo coordenadas negativas, setores, blocos, quatro heightmaps e level.dat. 2048 é o limite atual. Os logs estão em Comparacoes.zip. A inspeção integral foi por leitura de arquivo.

## Cliente real

Quatro cópias isoladas foram abertas, renderizadas no entorno do spawn, fotografadas com F2 e salvas no cliente Java 1.20.1. Em 512, 1024 e 2048 a posição efetiva foi (0,5 | 66 | 0,5). Em 1056 foi (−16,5 | 75 | 20,5). Todos os pontos conferem com o centro do bloco previsto, sobre grass_block. As imagens estão em Cliente dentro de Comparacoes.zip. Não houve travessia manual de cada chunk, nem abertura de 1216 e 1504.

O log dessas entradas indicou ausência do campo DragonFight. O exportador passou a incluí-lo depois das quatro entradas. Todas as 16 regiões do Vale regenerado coincidiram por SHA-256 com o conteúdo pré-jogo, desconsiderando a tabela de horários. A nova abertura de Cruzamento foi interrompida com Esc antes de entrar. A ponte e essa alteração de metadados não foram confirmadas no cliente. As cinco cópias VT07 ficaram em saves. Servidor dedicado não iniciado e EULA mantida sem aceite.

## Comparação do Avançado

Contagem de colunas com água acima do piso pelo Y do bloco superior. As mesmas cinco combinações foram executadas com o código de cada versão e o mesmo medidor. Os parâmetros de decoração da comparação são os do projeto de referência. Novos projetos do menu usam 3% de tentativas de troncos caídos em vez de 12% e acomodação de rochedos ativada.

| Lado e seed | Água Y ≥ 87 na 0.6 | Água Y ≥ 87 na 0.7 | Altura mínima e máxima 0.7 |
|---|---|---|---|
|256 / 78231|131|0|40 a 127|
|512 / 934|1291|0|25 a 146|
|512 / 2026|755|0|28 a 143|
|1024 / 934|5378|0|25 a 150|
|2048 / 934|24840|0|25 a 153|

As métricas em amostras.csv incluem também Y até 62, 63 a 86 e saltos horizontais ≥ 4. Em 2048 os saltos passaram de 1435 para 1574. A deformação não reduz todos os desníveis. A máscara padrão restringe água alta. NascentesAltas e LagosAltos permitem reativação seletiva. As imagens não apresentaram pixels transparentes. Não há prova de ausência de padrões direcionais para todas as seeds.

## Regressão e limites

- TESTES.txt termina em OK. Inclui leitura Vanilla de estados, projetos, árvores, materiais, geologia, minérios, água, estradas, suavização, geração e exportação. Release07 verifica piso 45 com água em 45 e fundo 41, piso 90 com água em 62 e fundo 58, rampa, degrau, montanha, encontro com lago, máscara, laço, mistura, afloramentos, ponte nas duas ordens e releitura de Cruzamento.
- O teste do executável validou busca por cerejeiras, telas, filtros independentes em 2D e 3D e geração de 512 em 2930 ms com 144 eventos de temporizador. Medição única. O executável extraído do MSI coincidiu por SHA-256 com o portátil. Não houve inspeção manual de cada interação nem instalação do MSI no perfil pessoal.
- O catálogo ilustra 19 biomas. As famílias Vanilla usam modelos próprios e não reproduzem exatamente os algoritmos do jogo. A mistura por bioma usa IDs. Bordas do laço podem ser abruptas e o mundo em branco ainda calcula a base procedural antes de mascará-la.
- Os perfis são discretos. Curvas muito fechadas, traçados sobrepostos e atualizações de fluido no jogo podem exigir ajustes. A prévia mede a área e os cortes, sem simular os ticks de água ou todas as interações entre pontes. Testes no cliente dessas situações seguem pendentes.

Veja Manual.md, Arquitetura.md, CHANGELOG.md e Historico-0.6.md.

