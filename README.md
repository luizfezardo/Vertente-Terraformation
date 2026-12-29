# Vertente

Editor de mundos para Minecraft Java 1.20.1, escrito em C#/.NET 10 para Windows x64. Permite gerar terrenos por seed e editar o mapa antes de exportá-lo em NBT/Anvil.

![Projeto Veredas](docs/imagens/v04-veredas-3d.png)

## Download

Versão 0.4:

- [Instalador (.msi)](downloads/Vertente-0.4-x64.msi)
- [Portátil (.zip)](downloads/Vertente-0.4-win-x64.zip)
- [Código-fonte](downloads/Vertente-0.4-Fonte.zip)
- [Arquivos dos testes de geração](downloads/Vertente-0.4-comparacoes.zip)
- [SHA-256](downloads/SHA256SUMS.txt)

A versão pública 0.4 corresponde à compilação interna 0.5.0. O instalador e o executável mantêm o número da compilação original.

Versão anterior: [0.3 MSI](downloads/Vertente-0.3-x64.msi) / [0.3 ZIP](downloads/Vertente-0.3-win-x64.zip).

## Recursos

- Dois motores de geração: Legado e Avançado.
- Edição de relevo, rios, lagos, estradas, biomas e materiais.
- Editor de espécies e geração procedural de florestas.
- Vegetação rasteira, pedras e troncos caídos.
- Camadas geológicas, corte do terreno e pintura de jazidas.
- Projetos salvos, visualização 2D/3D e exportação Anvil.

### Drenagem

Planícies medievais, 512 × 512, seed 78231. A comparação abaixo usa o motor Legado com e sem a correção da drenagem.

| Antes | Depois |
|---|---|
| ![Antes](docs/imagens/v04-drenagem-antes.png) | ![Depois](docs/imagens/v04-drenagem-depois-legado.png) |

### Editor

![Editor de mundo](docs/imagens/v04-veredas-2d.png)

![Editor de espécies](docs/imagens/v04-editor-especies.png)

![Modelos de pinheiro](docs/imagens/v04-galeria-pinheiro.png)

Capturas do Vertente, não do Minecraft. Mais imagens no [changelog](CHANGELOG.md).

## Instalação

Execute o MSI ou extraia a versão portátil em uma pasta própria e abra `Vertente.exe`. Para manter duas versões instaladas separadamente, use o ZIP. Os pacotes não possuem assinatura digital.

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
- [Histórico de versões](CHANGELOG.md)
- [Instruções de desenvolvimento](src/README.md)
- [Status e limitações](src/STATUS.md)
- [Testes](src/TESTES.txt)
- [Referências ao Terra](src/Terra.md)
- [Licenças das dependências](src/Licencas/)

## Estado atual

A suíte releu 844 chunks em 17 mundos. A correção da drenagem passou por 18 cenários. A abertura no cliente Vanilla 1.20.1, o comportamento da água e iluminação em jogo e a instalação real do MSI ainda precisam ser testados.

O motor Avançado usa densidade 3D para cavernas sob uma superfície editável. A importação de pacotes Terra e de árvores .schem/.nbt não está implementada.

Não há licença de reutilização definida para o código próprio do Vertente.
