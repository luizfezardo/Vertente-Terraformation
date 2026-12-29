# Vertente

Editor de mundos para Minecraft Java 1.20.1, escrito em C#/.NET 10 para Windows x64. Permite gerar terrenos por seed e editar o mapa antes de exportá-lo em NBT/Anvil.

![Projeto Veredas](docs/imagens/v05-veredas-3d.png)

## Download

Versão 0.5:

- [Instalador (.msi)](downloads/Vertente-0.5-x64.msi)
- [Portátil (.zip)](downloads/Vertente-0.5-win-x64.zip)
- [Código-fonte](downloads/Vertente-0.5-Fonte.zip)
- [Arquivos dos testes de geração](downloads/Vertente-0.5-comparacoes.zip)
- [SHA-256](downloads/SHA256SUMS.txt)

A versão pública 0.5 corresponde à compilação interna 0.6.0. Os binários mantêm a identificação original.

[Releases](https://github.com/luizfezardo/Vertente-Terraformation/releases) · [Histórico de versões e downloads antigos](docs/versoes/README.md) · [Changelog](CHANGELOG.md) · [Roadmap](ROADMAP.md)

## Recursos

- Dois motores de geração: Legado e Avançado.
- Edição de relevo, rios, lagos, estradas, biomas e materiais.
- Ajuste de leitos e margens ao nível de água escolhido.
- Editor de espécies, florestas procedurais, vegetação rasteira, pedras e troncos caídos.
- Camadas geológicas, corte do terreno e pintura de jazidas.
- Projetos salvos, visualização 2D/3D com filtros de vegetação e exportação Anvil.

### Editor

![Editor de mundo](docs/imagens/v05-veredas-2d.png)

![Editor de espécies](docs/imagens/v05-especies.png)

### Água manual

| Antes | Depois |
|---|---|
| ![Antes](docs/imagens/v05-rio-antes.png) | ![Depois](docs/imagens/v05-rio-depois.png) |

Capturas do Vertente, não do Minecraft. Mais imagens e resultados nas [notas da 0.5](docs/versoes/0.5.md).

## Instalação

Execute o MSI ou extraia a versão portátil em uma pasta própria e abra `Vertente.exe`. Para manter duas versões separadas, use o ZIP. Os pacotes não possuem assinatura digital.

Ao abrir um projeto antigo, salve uma cópia antes de regenerar o terreno.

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

A suíte final releu 1.392 chunks em 20 destinos. O benchmark de 2048² releu os 16.384 chunks previstos. A abertura no cliente Vanilla 1.20.1, a física da água, a iluminação em jogo e a instalação real do MSI continuam pendentes.

O motor Avançado usa densidade 3D para cavernas sob uma superfície editável. A importação de pacotes Terra e de árvores .schem/.nbt não está implementada.

Não há licença de reutilização definida para o código próprio do Vertente.

