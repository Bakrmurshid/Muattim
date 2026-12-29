param([string]$InnoCompiler)
$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
$compiler = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$source = (Get-ChildItem src\*.cs).FullName
$common = '/nologo','/target:winexe','/optimize+','/codepage:65001','/r:System.Management.dll','/r:System.Web.Extensions.dll'
New-Item -ItemType Directory -Force dist | Out-Null

& $compiler @common /define:PORTABLE /out:dist\Muattim-Portable.exe @source
if ($LASTEXITCODE) { throw 'Portable build failed' }
& $compiler @common /out:dist\Muattim.exe @source
if ($LASTEXITCODE) { throw 'Installed build failed' }

Compress-Archive -Path dist\Muattim-Portable.exe, LICENSE -DestinationPath dist\Muattim-Portable.zip -Force
if ($InnoCompiler) {
    & $InnoCompiler /Qp setup.iss
    if ($LASTEXITCODE) { throw 'Setup build failed' }
}
