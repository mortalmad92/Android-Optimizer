$ErrorActionPreference="Stop"
Set-Location $PSScriptRoot
$fx="$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
& "$fx\csc.exe" /nologo /target:winexe /optimize+ /win32icon:app.ico /resource:style.xaml,style.xaml /out:AndroidOptimizer3.exe "/reference:$fx\WPF\PresentationFramework.dll" "/reference:$fx\WPF\PresentationCore.dll" "/reference:$fx\WPF\WindowsBase.dll" /reference:System.Xaml.dll /reference:System.IO.Compression.dll /reference:System.IO.Compression.FileSystem.dll Engine.cs Actions.cs UI.cs Tests.cs
if($LASTEXITCODE -ne 0){throw "Build failed"}
