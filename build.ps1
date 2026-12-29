param([switch]$Check,[switch]$SelfTest,[switch]$GUI,[switch]$Preview)
$ErrorActionPreference='Stop'
Set-Location -LiteralPath $PSScriptRoot
if($Check){& "$PSScriptRoot\probe.ps1" -Tag all -Full;return}
[void][IO.Directory]::CreateDirectory("$PSScriptRoot/qa")
$net="$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
$compiler="$net\csc.exe"
$kind='winexe'
$file='FemmeSouleN.exe'
if($GUI){$file='qa\WindowCheck.exe'}
if($Preview){$file='qa\MusicPreview.exe';$kind='exe'}
if($SelfTest){$file='qa\Test.exe';$kind='exe'}
$argList=@('/nologo','/langversion:5','/warnaserror+','/codepage:65001','/optimize+','/platform:x64',"/target:$kind","/out:$file","/lib:$net\WPF",'/r:PresentationCore.dll,PresentationFramework.dll,WindowsBase.dll,System.Xaml.dll,System.Web.Extensions.dll,System.Windows.Forms.dll,System.Drawing.dll','/resource:layers\parts\parts.csv,parts.csv')
$sdk=Get-ChildItem -LiteralPath "${env:ProgramFiles(x86)}\Windows Kits\10\UnionMetadata" -Directory | Where-Object Name -match '^10\.0\.\d+\.\d+$' | Sort-Object {[version]$_.Name} -Descending | Select-Object -First 1
if(!$sdk){throw "Windows 10 or 11 SDK required to build"}
$argList+=@('/resource:src\netease.png,netease.png','/resource:src\MusicCard.xaml,MusicCard.xaml','/r:System.Runtime.dll,System.Runtime.WindowsRuntime.dll,System.Runtime.InteropServices.WindowsRuntime.dll',"/r:$($sdk.FullName)\Windows.winmd")
foreach($layer in Get-ChildItem -LiteralPath 'layers/parts' -File -Filter '*.png'){
    $argList+="/resource:$($layer.FullName),$($layer.Name)"
}
if(Test-Path 'src\pet.ico'){$argList+='/win32icon:src\pet.ico'}
if($GUI){$argList+='/define:TEST_WINDOW';$argList+='/main:PreviewWindow';$argList+='tools\PreviewWindow.cs';$argList+='tools\LockCheck.cs';$argList+='tools\Timing.cs'}
if($SelfTest){$argList+='/main:PetTests';$argList+='tools\PetTests.cs'}
if($Preview){$argList+='/define:TEST_WINDOW';$argList+='/main:MusicPreview';$argList+='tools\PreviewWindow.cs';$argList+='tools\LockCheck.cs';$argList+='tools\Timing.cs';$argList+='tools\MusicPreview.cs'}
& $compiler @argList src\*.cs
if($LASTEXITCODE){throw "Compile failure"}
if($Preview){& .\qa\MusicPreview.exe; if($LASTEXITCODE){throw 'Preview failed'}}
if($SelfTest){& .\qa\Test.exe; if($LASTEXITCODE){throw 'Runtime checks failed'}}
Get-Item -LiteralPath $file | Select-Object FullName,Length
