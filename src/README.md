# Vertente • 0.7 para Windows x64

Leia Manual.md para usar e STATUS.md para escopo e validação. A pasta Portatil é irmã desta pasta. Requer Windows moderno com winsqlite3.dll. Para desenvolvimento instale SDK .NET 10. Abra Vertente.sln no Visual Studio com suporte a .NET 10, projeto inicial Desktop, ou execute no PowerShell em uma cópia limpa.

```powershell
./build.ps1
# Opcional, com o compilador WiX
dotnet tool install --global wix --version 5.0.2
./build.ps1 -Msi
```

O script executa restore, build, testes de integração, publicação autônoma e cópia do exemplo. A suíte é um executável com falha por exceção e saída diferente de zero. Execute com dotnet run --project tests -c Release -- C:\Temp\NovoTeste e use um destino ainda inexistente. O teste cria o mundo plano e o sufixo -Demo identifica o segundo mundo e o projeto. O comando dotnet test isolado não executa a suíte.

## Arquitetura e extensões

Veja [Arquitetura.md](Arquitetura.md) para os motores, referências e comandos de diagnóstico.

- Core define Project, Cell, Stroke, IWorld e IExporter. X/Z representam blocos absolutos, origem no centro, extremos superiores exclusivos. A superfície usa índice linear com X contíguo. Water igual a −65 representa ausência de água.
- Engine usa World.Stages e ordenação por dependências. Acrescente um Stage com identificador único, pré-requisitos e Action<World>. Chame Generate com until igual ao novo identificador ou atualize as dependências da fase consumidora. Há detecção de ciclos. Não mantenha estado aleatório compartilhado. Para introduzir um parâmetro de superfície, inclua-o também na chave de SurfaceCache. O cache otimizado do editor assume Edição, Flora e Cobertura como fases finais fixas. Extensões nesta parte exigem atualizar Cache.cs.
- World.cs calcula relevo e clima por tiles paralelos. Watershed.cs usa fila de prioridade, vizinhança D8, saída por predecessor em áreas planas e acumulação reversa. Editing.cs reaplica marcas, nivela estradas, constrói flora esparsa e resolve o bloco sob demanda. Os valores climáticos e intermediários usam RAM. O custo de superfície cresce com N².
- Store.cs grava um banco SQLite v1 com uma linha em project. O campo body contém JSON UTF-8 comprimido por Brotli. A gravação substitui o arquivo após fechar o banco temporário. A pilha de desfazer mantém cópias em memória. Trate projetos como dados locais confiáveis.
- Minecraft contém o adaptador Java1201 e o escritor Nbt. Uma nova versão deve implementar IExporter, definir seus registros e passar por nova leitura e validação. O adaptador atual agrupa chunks por região, processa lotes paralelos de até 16, grava paletas locais sem cruzar palavras de 64 bits e efetiva o destino por renomeação. Usa GZip em level.dat e zlib nos chunks.
- Desktop coordena tarefas, visualização e ferramentas. A biblioteca gráfica usa WinForms e System.Drawing. Para reproduzir as capturas, execute Vertente.exe --smoke seguido do diretório que contém Serra-Demo.vertente. Esse comando substitui 2D.png e 3D.png na pasta indicada.
- tests contém um leitor separado com BinaryReader e uma segunda verificação de análise NBT via fNbt. TESTES.txt registra a execução.

## Referências e licenças

Interação inspirada nos [controles do WorldPainter](https://www.worldpainter.net/trac/wiki/Controls). Referências de formatos e renderização incluem [Amulet-Anvil](https://github.com/Amulet-Team/Amulet-Anvil), [Chunky](https://github.com/chunky-dev/chunky) e [PrismarineJS](https://github.com/PrismarineJS/minecraft-data/blob/master/data/pc/1.20.1/version.json). Para ruído e drenagem foram consultados [FastNoiseLite](https://github.com/Auburn/FastNoiseLite), [Priority-Flood](https://arxiv.org/abs/1511.04463) e [D8](https://pro.arcgis.com/en/pro-app/2.8/help/analysis/raster-functions/flow-direction-raster-function.htm). Referências para evolução da flora incluem [Bridson](https://www.cs.ubc.ca/~rbridson/docs/bridson-siggraph07-poissondisk.pdf) e [Algorithmic Botany](https://www.algorithmicbotany.org/papers/longay.th2014.pdf). Os algoritmos desta edição são implementações próprias simplificadas.

Distribuição com .NET 10, Microsoft.Data.Sqlite.Core 10.0.0 (MIT) e SQLitePCLRaw 2.1.11 (Apache-2.0). Consulte Licencas. SQLite usa a biblioteca do Windows. fNbt 1.0.0 (BSD-3-Clause) é exclusivo de testes. WiX 5.0.2 é ferramenta de compilação. Não há arquivos do jogo, texturas ou dependência de mods.



