param([switch]$Msi)
$ErrorActionPreference = 'Stop'
Push-Location $PSScriptRoot
try {
    dotnet restore Vertente.sln
    if ($LASTEXITCODE) { throw "Restore" }
    dotnet build Vertente.sln -c Release --no-restore
    if ($LASTEXITCODE) { throw "Build" }
    $demo = Join-Path ([System.IO.Path]::GetTempPath()) ("Vertente-" + [guid]::NewGuid().ToString() + "/Serra")
    dotnet run --project tests -c Release --no-build -- $demo
    if ($LASTEXITCODE) { throw "Testes" }
    dotnet publish Desktop -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:DebugType=None -o ../Portatil
    if ($LASTEXITCODE) { throw "Publicação" }
    Copy-Item Manual.md ../Portatil
    Copy-Item Licencas ../Portatil -Recurse -Force
    foreach($suffix in '-Demo','-Demo.vertente'){
        $item=$demo+$suffix
        $target=Join-Path '../Portatil' (Split-Path $item -Leaf)
        if (!(Test-Path $target)) { Copy-Item -LiteralPath $item -Destination ../Portatil -Recurse }
    }
    if (!(Test-Path ../Portatil/Nascentes.vertente)) {Copy-Item -LiteralPath ($demo+"-Nascentes.vertente") -Destination ../Portatil/Nascentes.vertente}
    if (!(Test-Path ../Portatil/Arboreto.vertente)) {Copy-Item -LiteralPath ($demo+"-Arboreto.vertente") -Destination ../Portatil/Arboreto.vertente}
    foreach($name in 'Veredas','Varzea','TaludeRio','TaludeLago','Cruzamento'){
        $target="../Portatil/$name.vertente"
        if (!(Test-Path $target)) {Copy-Item -LiteralPath ($demo+"-$name.vertente") -Destination $target}
    }
    if ($Msi) {
        $env:DOTNET_ROLL_FORWARD='Major'
        wix build -arch x64 Vertente.wxs -o ../Vertente-x64.msi -pdbtype none
        if ($LASTEXITCODE) { throw "WiX" }
    }
} finally { Pop-Location }





