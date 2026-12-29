# Vertente Studio

**Versão pública 0.4 · Windows x64 · Minecraft Java 1.20.1**

Editor e gerador procedural de mundos em C# para modificar paisagens, rios, lagos, geologia, florestas e recursos minerais, com exportação nativa NBT/Anvil.

> O programa cria a natureza; o jogador define a riqueza do mundo.

![Vertente Studio: projeto Veredas em 3D](docs/imagens/v04-veredas-3d.png)

## Downloads

| Arquivo | Finalidade |
|---|---|
| [Instalador MSI](downloads/Vertente-0.4-x64.msi) | Instala ou atualiza o programa no Windows x64 |
| [Portable ZIP](downloads/Vertente-0.4-win-x64.zip) | Executar a partir de uma pasta própria, com projetos e mundos de demonstração |
| [Código-fonte ZIP](downloads/Vertente-0.4-Fonte.zip) | Fonte C# e documentação da compilação |
| [Comparações e medições](downloads/Vertente-0.4-comparacoes.zip) | Rasters intermediários, tabelas por seed e capturas do aplicativo |
| [SHA-256](downloads/SHA256SUMS.txt) | Verificação de integridade dos downloads |

A numeração pública segue 0.3 → 0.4. Esta distribuição consolida as duas compilações internas 0.4.0 e 0.5.0; o executável, o MSI e os relatórios técnicos preservam sua identificação original 0.5.0. Os arquivos de distribuição foram renomeados, mas não recompilados ou modificados.

**Versão anterior:** [MSI 0.3](downloads/Vertente-0.3-x64.msi) · [ZIP 0.3](downloads/Vertente-0.3-win-x64.zip). O MSI atualiza instalações anteriores; use o portátil para manter versões lado a lado. Os binários não são assinados.

## O que há de novo na 0.4

- Motor Legado e Avançado, com controles de relevo, clima, vales, geologia e cobertura natural.
- Correção do viés da drenagem responsável pelas faixas diagonais de água nos casos reproduzidos.
- Nível-base da água configurável (padrão plano Y 63, bloco superior Y 62), cota alternativa, reservatórios subterrâneos e paletas independentes.
- Editor de espécies, biblioteca, árvores procedurais variadas, misturas ponderadas, galerias e filtros de implantação.
- Grama alta, flores, arbustos, pedras e troncos caídos, integrados à superfície.
- Cortes geológicos e pinceladas minerais independentes; projetos anteriores continuam legíveis, mas o recálculo pode mudar a aparência.

### Correção da drenagem

Planícies medievais, continente, 512 × 512, seed de teste **78231**. A comparação usa a mesma configuração no motor Legado; o caso local reproduz o sintoma, não a seed desconhecida do print original.

| Antes: algoritmo antigo | Depois: Legado corrigido |
|---|---|
| ![Antes: faixas diagonais](docs/imagens/v04-drenagem-antes.png) | ![Depois: drenagem corrigida](docs/imagens/v04-drenagem-depois-legado.png) |

### Editor e geração avançada

![Mapa de Veredas, editor 2D](docs/imagens/v04-veredas-2d.png)

![Editor de espécies](docs/imagens/v04-editor-especies.png)

![Galeria de exemplares de pinheiro](docs/imagens/v04-galeria-pinheiro.png)

[Mais imagens e resultados da versão](CHANGELOG.md#040--paisagens-e-mundo-vivo).

Todas as imagens são da aplicação, não capturas do Minecraft.

## Instalação e uso

1. Baixe o MSI ou extraia o ZIP portátil para uma pasta própria.
2. Abra Vertente, crie um mundo, selecione tamanho, seed, motor e parâmetros, ou reabra um projeto.
3. Use as ferramentas de edição de relevo, água, materiais, vegetação, minérios e estradas.
4. Exporte para Minecraft Java 1.20.1. Guarde uma cópia dos projetos originais antes de regenerar.

## Documentação

- [Manual de uso](src/Manual.md)
- [Arquitetura técnica](src/Arquitetura.md)
- [Compilação e desenvolvimento](src/README.md)
- [Histórico público de versões](CHANGELOG.md)
- [STATUS: resultados e limitações da build atual](src/STATUS.md)
- [Resultados da suíte](src/TESTES.txt)
- [Referências ao Terra](src/Terra.md)
- [Licenças de dependências](src/Licencas/)

Para desenvolver, instale o SDK .NET 10 e abra `src/Vertente.sln`, ou execute `cd src; ./build.ps1` em PowerShell.

## Validação e limitações

A build interna 0.5.0 registrou **844 chunks relidos em 17 mundos** e 18 cenários de drenagem. Nenhum dos cenários finais apresentou 16 passos consecutivos na mesma direção; isso não garante o resultado para todas as sementes. A leitura estrutural NBT/Anvil não substitui o teste no jogo: **o cliente Minecraft Java 1.20.1 ainda não foi validado**. O servidor não foi iniciado nesta edição. Iluminação, água e plantas em jogo, e instalação/desinstalação real do MSI continuam pendentes.

O modo Avançado utiliza uma superfície editável e densidade 3D para cavernas sob ela; não implementa todo o Terra, biomas verticais, importação de pacotes Terra ou árvores .schem/.nbt. Consulte STATUS.md para a lista completa.

O código é uma implementação própria; as dependências têm seus avisos em src/Licencas. Não há licença de reutilização do código próprio definida neste repositório.
