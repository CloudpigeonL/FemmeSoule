param([string]$Tag="all",[string]$Ids="all",[int]$Step=160,[switch]$Full)
$ErrorActionPreference="Stop"
Set-Location -LiteralPath $PSScriptRoot
[void][IO.Directory]::CreateDirectory("$PSScriptRoot/qa")
if($Tag -notmatch '^\w+$'){throw 'Bad tag'}
$net="$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
$argList=@('/nologo','/langversion:5','/warnaserror+','/codepage:65001','/optimize+','/platform:x64','/target:exe',"/out:qa\Probe-$Tag.exe","/lib:$net\WPF",'/r:PresentationCore.dll,PresentationFramework.dll,WindowsBase.dll,System.Xaml.dll,System.Web.Extensions.dll,System.Windows.Forms.dll,System.Drawing.dll','/resource:layers\parts\parts.csv,parts.csv','/define:PET_AUDIT','/main:Probe','tools\Probe.cs')
$sdk=Get-ChildItem -LiteralPath "${env:ProgramFiles(x86)}\Windows Kits\10\UnionMetadata" -Directory | Where-Object Name -match '^10\.0\.\d+\.\d+$' | Sort-Object {[version]$_.Name} -Descending | Select-Object -First 1
if(!$sdk){throw "Windows 10 or 11 SDK required to build"}
$argList+=@('/resource:src\netease.png,netease.png','/resource:src\MusicCard.xaml,MusicCard.xaml','/r:System.Runtime.dll,System.Runtime.WindowsRuntime.dll,System.Runtime.InteropServices.WindowsRuntime.dll',"/r:$($sdk.FullName)\Windows.winmd")
foreach($layer in Get-ChildItem -LiteralPath 'layers/parts' -File -Filter '*.png'){$argList+="/resource:$($layer.FullName),$($layer.Name)"}
& "$net\csc.exe" @argList src\*.cs
if($LASTEXITCODE){throw 'Probe build failed'}
if($Full){$Step=20}
$from=0
do {
    $to=if($Full){$from+550}else{[int]::MaxValue}
    & ".\qa\Probe-$Tag.exe" $Tag $Ids $Step ([int]$Full.IsPresent) $from $to | ForEach-Object {if($from -eq 0 -or $_ -like 'EDGE*'){Write-Output $_}}
    if($LASTEXITCODE){throw "Probe failed at batch $from"}
    $from=$to
    $last=(Get-Content "qa/$Tag/clips.csv" -Tail 1).Split(',')
    $total=[int]$last[1]+[int]$last[2]
    if($Full){Write-Output "Exported $([Math]::Min($from,$total)) of $total"}
}while($from -lt $total)
if((Import-Csv "qa/$Tag/frames.csv").Count -ne $total){throw 'Incomplete render'}
