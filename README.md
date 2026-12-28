# Vertente Studio

Editor de mundos procedurais para **Minecraft Java 1.20.1**, desenvolvido em C# para Windows x64. O programa cria a natureza; o jogador define a riqueza do mundo.

## Versão 0.3

- Editor visual de terrenos, camadas geológicas, vegetação e estradas.
- Ferramentas independentes de rios e lagos, com margens e profundidade configuráveis.
- Geração regional por seed e correções da suavização do relevo.
- Salvamento de projetos e exportação nativa Anvil/NBT, sem mods.


## Galeria

**Editor de terreno em 2D** — projeto de demonstração Nascentes, com a ferramenta de rios selecionada.

![Editor 2D da Vertente Studio 0.3](docs/imagens/editor-2d.png)

**Visualização isométrica 3D** — prévia do relevo e da hidrografia dentro do programa.

![Vista isométrica 3D](docs/imagens/editor-3d.png)

**Menu inicial** — escolha das dimensões, tipo de mundo e seed antes de entrar no editor.

![Menu inicial](docs/imagens/menu-inicial.png)

As capturas são da aplicação desktop 0.3, não imagens renderizadas no Minecraft.

### Downloads para Windows

- [Instalador MSI](downloads/Vertente-0.3-x64.msi)
- [Versão portátil ZIP](downloads/Vertente-0.3-win-x64.zip)
- [SHA-256 dos downloads](downloads/SHA256SUMS.txt)

### Documentação e desenvolvimento

- [Histórico de atualizações e imagens](CHANGELOG.md)

- [Manual](src/Manual.md)
- [STATUS.md: alterações, testes e limitações](src/STATUS.md)
- [Arquitetura e compilação](src/README.md)
- [Resultados dos testes](src/TESTES.txt)
- [Notas de engenharia Terra](src/Terra.md)
- [Licenças de dependências](src/Licencas/)

Para desenvolver, instale o SDK .NET 10 e abra `src/Vertente.sln`, ou execute `cd src; ./build.ps1` em PowerShell.

**Validação:** a versão 0.3 passou por leitura estrutural dos mundos exportados. A abertura no cliente Minecraft Java 1.20.1 ainda não foi validada; o ensaio com servidor foi interrompido pela exigência de aceite da EULA. Consulte o STATUS.md para os detalhes.

As referências externas foram estudadas como inspiração, sem incorporar o código ou os dados do Terra. Não há licença de reutilização do código próprio definida neste repositório.


