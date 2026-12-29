# Vertente Studio 0.8.0 • Windows x64

Base preservada em 0.7.0. Os projetos continuam no formato anterior com campos opcionais. Guarde uma cópia ao reabrir e salvar, pois a geometria dos rios é recalculada.

## Causa e comparação

Na versão anterior o último traçado podia substituir o canal comum. As colunas calculavam taludes independentemente, deixando cortes no encontro de máscaras. A 0.8 compõe canais e lagos sobre a mesma base, ajusta o fundo, suaviza variações de nível e limita a escavação à faixa necessária para reencontrar o relevo.

Mapas sintéticos de 192 × 192, seed 934. Mesmos projetos lidos nos dois motores de edição. Cada caso foi repetido com os gestos invertidos. Divergência significa uma diferença em piso, água, material ou marca de rio por coluna. Salto mede o maior desnível ortogonal que toca uma coluna editada, inclusive na borda da intervenção.

| Cenário | Divergências 0.7 → 0.8 | Salto 0.7 → 0.8 | Colunas alteradas 0.7 → 0.8 |
|---|---:|---:|---:|
| T | 493 → 0 | 6 → 1 | 7.426 → 6.112 |
| Y | 449 → 0 | 6 → 1 | 8.108 → 6.547 |
| Serra | 4.630 → 0 | 31 → 1 | 16.676 → 12.871 |
| Lago | 486 → 0 | 6 → 1 | 4.668 → 3.840 |

Comparacoes.zip contém PNGs e CSV. São ensaios controlados inspirados na imagem de referência. O arquivo do projeto da imagem não estava disponível. Os números não são limites universais para qualquer terreno.

## Validação real no cliente Java 1.20.1

Foram abertos e salvos em Um jogador os mundos VT08b-T, VT08b-Y, VT08b-Serra, VT08b-Lago e VT08b-Oceano. As cinco capturas F2 estão em Evidencias.zip. Foram observados os encontros de água, a margem na montanha e o embarque no oceano. O primeiro ensaio sem barco mostrou que o jogador parado afundava. A revisão usa um pacote de dados Vanilla de primeiro acesso. No oceano 128 × 128, o arquivo indica Y 63 e o cliente registrou a entrada em Y 64. O barco manteve o jogador à superfície. Nenhuma ilha foi adicionada. As cópias VT08 e VT08b permaneceram nos saves locais e o jogo voltou ao menu.

## Verificações automatizadas

- Cinco exportações relidas, 640 chunks ao todo. Reabertura dos projetos, continuidade dos canais e comparação de blocos e biomas. Os arquivos regionais da rodada final coincidiram com os usados para o cliente ao excluir horários dos cabeçalhos.
- Oceano sem flora automática. Sobreposição de granito, intervalos inválidos, planos extremos −62 e 318, escavação submersa de Y 20 para 16 e geração em um laço. O teste de extremos e as últimas verificações de edição do fundo e do laço ocorreram no motor.
- Regressão de ferramentas, árvores, estradas, materiais, minérios, hidrografia, spawn e cancelamento concluída com OK. O teste de interface no executável publicado abriu a janela oceânica, gerou 512 × 512 em 2.799 ms e processou 136 eventos de temporizador.
- Na rodada de mapa grande da 0.8, seed 934 e tamanho 2048, foram relidos 16.384 de 16.384 chunks, 1.610.612.736 blocos e quatro mapas de altura. Spawn em (0, 66, 0) sobre grama. Nenhuma publicação precoce em 99 observações. Esse ensaio ocorreu antes do ajuste de embarque oceânico. Não houve nova abertura de 2048 no cliente nesta versão.
- O ZIP possui a raiz Vertente com executável, README e quatro avisos em Licencas. Os hashes do conteúdo do ZIP e dos seis arquivos extraídos do MSI conferem com os arquivos de publicação. O MSI não foi instalado no perfil pessoal.

## Limites

A ordem foi verificada para gestos de superfície do mesmo conjunto. Intercalar escultura do relevo, traços antigos ou canais subterrâneos pode iniciar outro cálculo. O leito é discretizado em blocos e não há simulação prolongada da física da água. A cobertura de testes não inclui todas as combinações de camadas, ferramentas, reentrada após morte ou multijogador. O barco é concedido na primeira entrada. O editor exige dois blocos de ar acima da água e pelo menos um bloco sólido de fundo. O intervalo de camadas abrange todos os 384 níveis. Os pincéis de relevo mantêm seus limites de segurança anteriores.

Arquivos técnicos e comparações estão separados dos pacotes destinados ao uso final. O histórico da versão anterior permanece em Historico-0.7.md.
