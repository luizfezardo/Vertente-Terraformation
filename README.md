# Vertente

Editor de mundos para Minecraft Java 1.20.1, escrito em C#/.NET 10 para Windows x64. Permite gerar terrenos por seed e editar o mapa antes de exportá-lo em NBT/Anvil.

![Projeto Veredas](docs/imagens/v06-veredas-3d.png)

## Download

Versão 0.6:

- [Instalador (.msi)](downloads/Vertente-0.6-x64.msi)
- [Portátil (.zip)](downloads/Vertente-0.6-win-x64.zip)
- [Código-fonte](downloads/Vertente-0.6-Fonte.zip)
- [Arquivos dos testes de geração](downloads/Vertente-0.6-comparacoes.zip)
- [SHA-256](downloads/SHA256SUMS.txt)

A versão pública 0.6 corresponde à compilação interna 0.7.0. Os binários mantêm a identificação original.

[Releases](https://github.com/luizfezardo/Vertente-Terraformation/releases) · [Histórico de versões e downloads antigos](docs/versoes/README.md) · [Changelog](CHANGELOG.md) · [Roadmap](ROADMAP.md)

## Recursos

- Dois motores de geração: Legado e Avançado.
- Edição de relevo, rios, lagos, estradas, biomas e materiais; terraformação adaptativa.
- Mundo em Branco e geração procedural em área selecionada.
- Biblioteca de espécies Vanilla, Procedural e Misto, vegetação rasteira, pedras e troncos caídos.
- Camadas geológicas, corte do terreno e pintura de jazidas.
- Projetos salvos, visualização 2D/3D com filtros de vegetação e exportação Anvil.
- Configurações básicas e avançadas e catálogo pesquisável de biomas.

### Editor

![Editor de mundo](docs/imagens/v06-veredas-2d.png)

![Catálogo de biomas](docs/imagens/v06-catalogo.png)

### No Minecraft

![Mundo de teste de 1056 blocos aberto no Minecraft Java 1.20.1](docs/imagens/v06-cliente-1056.png)

Mais imagens, comparações e resultados nas [notas da 0.6](docs/versoes/0.6.md).

## Instalação

Execute o MSI ou extraia a versão portátil em uma pasta própria e abra `Vertente.exe`. Para usar versões separadas, use o ZIP. Os pacotes não possuem assinatura digital.

Ao abrir um projeto antigo, salve uma cópia antes de regenerar o terreno. Mundos abertos antes da conclusão de exportações antigas devem ser exportados novamente.

## Compilação

Requer SDK .NET 10. Abra `src/Vertente.sln` no Visual Studio ou execute:

```powershell
cd src
./build.ps1
```

## Documentação

- [Manual](src/Manual.md)
- [Arquitetura](src/Arquitetura.md)
- [Instruções de desenvolvimento](src/README.md)
- [Status e limitações](src/STATUS.md)
- [Testes](src/TESTES.txt)
- [Referências ao Terra](src/Terra.md)
- [Licenças das dependências](src/Licencas/)

## Estado atual

O exportador agora publica `level.dat` somente após concluir as regiões. Foram conferidos 40.472 chunks em seis tamanhos. Quatro mundos foram abertos no Minecraft Java 1.20.1 (512, 1024, 1056 e 2048) com spawn seguro. A verificação de todos os chunks foi estrutural, não por exploração manual.

A física da água em traçados complexos, o exemplo Cruzamento em jogo, a alteração final de metadados DragonFight e a instalação real do MSI ainda precisam ser testados.

O motor Avançado usa densidade 3D para cavernas sob uma superfície editável. A importação de pacotes Terra e de árvores .schem/.nbt não está implementada.

Não há licença de reutilização definida para o código próprio do Vertente.

