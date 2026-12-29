<picture>
  <source media="(max-width: 660px)" srcset="docs/visual/capa-mobile.svg">
  <img src="docs/visual/capa.svg" width="1000" alt="Vertente — Editor de mundos para Minecraft Java. Crie o relevo, desenhe rios e leve seu mundo para o jogo.">
</picture>

<p align="center">
  <strong>Versão 0.6</strong> &nbsp; · &nbsp; Windows x64 &nbsp; · &nbsp; Minecraft Java 1.20.1
</p>

<p align="center">
  <a href="https://github.com/luizfezardo/Vertente-Terraformation/raw/refs/heads/main/downloads/Vertente-0.6-x64.msi"><img src="docs/visual/instalador.svg" width="230" alt="Baixar instalador MSI"></a>&nbsp;
  <a href="https://github.com/luizfezardo/Vertente-Terraformation/raw/refs/heads/main/downloads/Vertente-0.6-win-x64.zip"><img src="docs/visual/portatil.svg" width="230" alt="Baixar versão portátil ZIP"></a>
</p>

<p align="center">
  <a href="#instalação">Instalação</a> &nbsp; · &nbsp;
  <a href="src/Manual.md">Manual</a> &nbsp; · &nbsp;
  <a href="docs/versoes/0.6.md">Novidades da 0.6</a> &nbsp; · &nbsp;
  <a href="ROADMAP.md">Roadmap</a>
</p>

## Recursos

Com o **Vertente**, você pode partir de uma seed ou começar com um mapa em branco. Desenhe o curso de um rio, ajuste as margens e escolha a vegetação. Alterne entre 2D e 3D para conferir o relevo antes de exportar o mundo em NBT/Anvil.

![Projeto Veredas no editor 2D e na visualização 3D](docs/visual/veredas.svg)

- **Terreno** — Gere o mapa inteiro ou apenas uma seleção com os motores Legado e Avançado. Ajuste o relevo, os lagos, as estradas e os materiais com a terraformação adaptativa.
- **Biomas e vegetação** — Pesquise biomas no catálogo, combine espécies nos modos Vanilla, Procedural e Misto e distribua vegetação rasteira, pedras e troncos caídos.
- **Subsolo** — Faça cortes no terreno para ver as camadas geológicas e pinte as jazidas onde quiser.
- **Projetos** — Salve o trabalho, ajuste as configurações básicas ou avançadas e use os filtros de vegetação para inspecionar o mapa.

### Editor

[Editor 2D](docs/imagens/v06-veredas-2d.png) · [Visualização 3D](docs/imagens/v06-veredas-3d.png) · [Catálogo de biomas](docs/imagens/v06-catalogo.png)

### No Minecraft

[![Um mundo de 2048 blocos exportado pelo Vertente e aberto no Minecraft Java sem mods](docs/visual/minecraft.svg)](docs/imagens/v06-cliente-2048.png)

[Ver outro mundo de teste, com 1056 blocos](docs/imagens/v06-cliente-1056.png) · [Comparações e resultados da versão 0.6](docs/versoes/0.6.md)

## Instalação

Execute o MSI ou extraia a versão portátil em uma pasta própria e abra `Vertente.exe`. Para usar versões separadas, use o ZIP. Os pacotes não possuem assinatura digital.

Ao abrir um projeto antigo, salve uma cópia antes de regenerar o terreno. Mundos abertos antes da conclusão de exportações antigas devem ser exportados novamente.

## Download

Versão 0.6:

- [Instalador (.msi)](downloads/Vertente-0.6-x64.msi)
- [Portátil (.zip)](downloads/Vertente-0.6-win-x64.zip)
- [Código-fonte](downloads/Vertente-0.6-Fonte.zip)
- [Arquivos dos testes de geração](downloads/Vertente-0.6-comparacoes.zip)
- [SHA-256](downloads/SHA256SUMS.txt)

A versão pública 0.6 corresponde à compilação interna 0.7.0. Os binários mantêm a identificação original.

[Releases](https://github.com/luizfezardo/Vertente-Terraformation/releases) · [Histórico de versões e downloads antigos](docs/versoes/README.md) · [Changelog](CHANGELOG.md) · [Roadmap](ROADMAP.md)

## Compilação

O Vertente é escrito em C# e requer o SDK .NET 10. Abra `src/Vertente.sln` no Visual Studio ou execute:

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

