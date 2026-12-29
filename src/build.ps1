param([switch]$Msi,[switch]$SkipTests)
$ErrorActionPreference='Stop'
Push-Location $PSScriptRoot
try {
    function Assert-SdkSuccess { if($LASTEXITCODE){throw "Falha no SDK"} }
    if(!$SkipTests){
        $testDir=Join-Path ([IO.Path]::GetTempPath()) ('Vertente-'+[guid]::NewGuid())
        dotnet run --project tests -c Release -- --water "$testDir/rio08"; Assert-SdkSuccess
        dotnet run --project tests -c Release -- "$testDir/regression"; Assert-SdkSuccess
    }
    if(Test-Path ../Portatil){throw 'Use uma pasta de saída livre. A pasta Portatil já existe.'}
    dotnet publish Desktop -c Release -r win-x64 --self-contained true -p:NuGetAudit=false -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:DebugType=None -o ../Portatil; Assert-SdkSuccess
    Copy-Item README.md ../Portatil
    Copy-Item Licencas ../Portatil -Recurse
    if((Get-ChildItem ../Portatil -File -Recurse).Count -ne 6){throw 'Conteúdo inesperado'}
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    $file=Join-Path (Resolve-Path ..).Path 'Vertente-0.8-win-x64.zip'
    $zip=[IO.Compression.ZipFile]::Open($file,'Create')
    try{
        $base=(Resolve-Path ../Portatil).Path
        foreach($entry in Get-ChildItem ../Portatil -File -Recurse){
            $path='Vertente/'+$entry.FullName.Substring($base.Length+1).Replace('\','/')
            [IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip,$entry.FullName,$path,'Fastest')|Out-Null
        }
    }finally{$zip.Dispose()}
    if($Msi){
        $env:DOTNET_ROLL_FORWARD='Major'
        wix build -arch x64 Vertente.wxs -o ../Vertente-0.8-x64.msi -pdbtype none
        if($LASTEXITCODE){throw 'WiX'}
    }
}finally{Pop-Location}
