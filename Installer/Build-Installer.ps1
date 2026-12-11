param([ValidateRange(15,99)][int]$LocalDbMajor = 16)
$ErrorActionPreference = 'Stop'
$installer = $PSScriptRoot
$root = Split-Path $installer -Parent
$release = Join-Path $root 'YuaYoPOS\bin\Release'
$payload = Join-Path $installer 'Payload'
foreach ($f in @('Yongco.bak','SqlLocalDB.msi')) {
    if (-not (Test-Path (Join-Path $payload $f) -PathType Leaf)) { throw "Missing Installer\Payload\$f. See INSTALLER_GUIDE.md." }
}
if (-not (Test-Path (Join-Path $release 'YuaYoPOS.exe')) -or -not (Test-Path (Join-Path $release 'YuaYoPOS.exe.config'))) { throw 'Build the solution in Visual Studio using Release first.' }
$stage = Join-Path $installer 'Staging'
if (Test-Path $stage) { Remove-Item -LiteralPath $stage -Recurse -Force }
New-Item -ItemType Directory -Path $stage | Out-Null
Copy-Item -Path (Join-Path $release '*') -Destination $stage -Recurse -Exclude '*.pdb'
$config = Join-Path $stage 'YuaYoPOS.exe.config'
[xml]$xml = Get-Content -LiteralPath $config -Raw
$entry = $xml.configuration.connectionStrings.add | Where-Object { $_.name -eq 'Yongco' }
if (-not $entry) { throw 'Yongco connection string missing from Release configuration.' }
$entry.SetAttribute('connectionString','Data Source=(localdb)\YuaYoPOS;Initial Catalog=Yongco;Integrated Security=True;Encrypt=False;TrustServerCertificate=True;Connect Timeout=15;')
$xml.Save($config)
$compiler = @("${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe", "$env:ProgramFiles\Inno Setup 6\ISCC.exe") | Where-Object { Test-Path $_ } | Select-Object -First 1
if (-not $compiler) { $cmd = Get-Command ISCC.exe -ErrorAction SilentlyContinue; if ($cmd) { $compiler = $cmd.Source } }
if (-not $compiler) { throw 'Install Inno Setup 6.3+ or put ISCC.exe on PATH.' }
& $compiler "/DLocalDbMajor=$LocalDbMajor" (Join-Path $installer 'YuaYoPOS.iss')
if ($LASTEXITCODE -ne 0) { throw "Inno Setup compilation failed: $LASTEXITCODE" }
$out = Join-Path $installer 'Output\YuaYoPOS_Setup.exe'
if (-not (Test-Path $out)) { throw 'Installer output not found.' }
Write-Host "Created $out"

