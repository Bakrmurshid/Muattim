Set-Location $PSScriptRoot
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /optimize+ /codepage:65001 /r:System.Management.dll /out:Muattim.exe Muattim.cs Meter.cs

