param(
    [Parameter(Mandatory=$true)][string]$BackupPath,
    [Parameter(Mandatory=$true)][string]$MsiPath,
    [Parameter(Mandatory=$true)][ValidateRange(15,99)][int]$LocalDbMajor
)
$ErrorActionPreference = 'Stop'
$root = Join-Path $env:LOCALAPPDATA 'YuaYoPOS'
New-Item -ItemType Directory -Path $root -Force | Out-Null
$log = Join-Path $root 'DatabaseSetup.log'
function Log([string]$message) {
    Add-Content -LiteralPath $log -Value "$(Get-Date -Format s) $message"
}
function Get-LocalDbTool {
    # A 32-bit setup process can see Program Files (x86) in ProgramFiles.
    # ProgramW6432 explicitly points to the native 64-bit Program Files.
    $roots = @($env:ProgramW6432, $env:ProgramFiles, ${env:ProgramFiles(x86)}) |
        Where-Object { $_ } | Select-Object -Unique
    $candidates = @()
    foreach ($dir in $roots) {
        $base = Join-Path $dir 'Microsoft SQL Server'
        if (-not (Test-Path -LiteralPath $base -PathType Container)) { continue }
        foreach ($sub in @(Get-ChildItem -LiteralPath $base -Directory -ErrorAction SilentlyContinue | Sort-Object Name -Descending)) {
            foreach ($relative in @('Tools\Binn\SqlLocalDB.exe','LocalDB\Binn\SqlLocalDB.exe')) {
                $candidate = Join-Path $sub.FullName $relative
                if (Test-Path -LiteralPath $candidate -PathType Leaf) { $candidates += $candidate }
            }
        }
    }
    $command = Get-Command SqlLocalDB.exe -CommandType Application -ErrorAction SilentlyContinue | Select-Object -First 1
    if ($command) { $candidates += $command.Source }
    foreach ($candidate in @($candidates | Select-Object -Unique)) {
        try {
            $output = @(& $candidate versions 2>&1)
            $code = $LASTEXITCODE
            Log ("LocalDB tool: $candidate; versions (exit $code): " + ($output -join ' | '))
            if ($code -ne 0) { continue }
            $versions = @([regex]::Matches(($output -join "`n"), '(?<!\d)\d{1,2}\.\d+\.\d+(?:\.\d+)?') | ForEach-Object { [version]$_.Value } | Where-Object { $_.Major -ge $LocalDbMajor } | Sort-Object -Descending)
            if ($versions.Count -gt 0) {
                return [pscustomobject]@{ FullName = $candidate; EngineVersion = $versions[0] }
            }
        } catch { Log ("Unable to query $candidate : " + $_.Exception.Message) }
    }
    return $null
}
function Sql-Table($connection, [string]$sql) {
    $cmd = $connection.CreateCommand()
    $cmd.CommandText = $sql; $cmd.CommandTimeout = 300
    $adapter = New-Object System.Data.SqlClient.SqlDataAdapter $cmd
    $table = New-Object System.Data.DataTable
    try { [void]$adapter.Fill($table); return ,$table }
    finally { $adapter.Dispose(); $cmd.Dispose() }
}
function Sql-Execute($connection, [string]$sql) {
    $cmd = $connection.CreateCommand()
    $cmd.CommandText = $sql; $cmd.CommandTimeout = 300
    try { [void]$cmd.ExecuteNonQuery() } finally { $cmd.Dispose() }
}
function Sql-Literal([string]$value) { return "N'" + $value.Replace("'", "''") + "'" }
try {
    Log 'Starting database setup.'
    $tool = Get-LocalDbTool
    # Install the supplied runtime if no equal/newer utility is available.
    if (-not $tool) {
        Log "Installing SQL Server LocalDB $LocalDbMajor (administrator consent required)."
        $signature = Get-AuthenticodeSignature -LiteralPath $MsiPath
        if ($signature.Status -ne 'Valid' -or $signature.SignerCertificate.Subject -notmatch 'Microsoft Corporation') { throw 'The LocalDB MSI must have a valid Microsoft signature.' }
        $msiLog = Join-Path $root 'LocalDB-MSI.log'
        $args = '/i "' + $MsiPath + '" IACCEPTSQLLOCALDBLICENSETERMS=YES /qn /norestart /L*v "' + $msiLog + '"'
        $p = Start-Process -FilePath 'msiexec.exe' -ArgumentList $args -Verb RunAs -Wait -PassThru
        if ($p.ExitCode -eq 3010 -or $p.ExitCode -eq 1641) { throw 'LocalDB installation requires a Windows restart. Restart and run Setup again.' }
        Log "LocalDB MSI exit code: $($p.ExitCode). Detailed MSI log: $msiLog"
        if ($p.ExitCode -ne 0) { throw "LocalDB MSI failed: $($p.ExitCode). See $msiLog" }
        for ($attempt = 1; $attempt -le 5; $attempt++) {
            $tool = Get-LocalDbTool
            if ($tool) { break }
            Start-Sleep -Seconds 2
        }
        if (-not $tool) { throw "No LocalDB utility reporting engine $LocalDbMajor or later was found after installation. See $msiLog and verify the MSI version." }
    }
    $exe = $tool.FullName
    Log "Selected LocalDB utility: $exe; engine: $($tool.EngineVersion)"
    # Each Windows account owns its own named instance. Do not run the main installer elevated.
    $instances = & $exe info
    if ($LASTEXITCODE -ne 0) { throw 'Cannot list LocalDB instances.' }
    if (-not ($instances | Where-Object { $_.Trim() -eq 'YuaYoPOS' })) {
        # Select the verified engine explicitly, not the utility's default version.
        $engine = '{0}.{1}' -f $tool.EngineVersion.Major, $tool.EngineVersion.Minor
        $result = & $exe create YuaYoPOS $engine
        Log ($result -join ' ')
        if ($LASTEXITCODE -ne 0) { throw 'Cannot create YuaYoPOS LocalDB instance.' }
    }
    $result = & $exe start YuaYoPOS
    Log ($result -join ' ')
    if ($LASTEXITCODE -ne 0) { throw 'Cannot start YuaYoPOS LocalDB instance.' }
    $cs = 'Data Source=(localdb)\YuaYoPOS;Initial Catalog=master;Integrated Security=True;Encrypt=False;TrustServerCertificate=True;Connect Timeout=10;Pooling=False;'
    $conn = New-Object System.Data.SqlClient.SqlConnection $cs
    try {
        for ($attempt=1; $attempt -le 3; $attempt++) {
            try { $conn.Open(); break } catch { if ($attempt -eq 3) { throw }; Start-Sleep -Seconds 2 }
        }
        $state = Sql-Table $conn "SELECT DB_ID(N'Yongco') AS Id, CONVERT(int,SERVERPROPERTY('ProductMajorVersion')) AS Major;"
        if ($state.Rows[0].IsNull('Id')) {
            $disk = Sql-Literal $BackupPath
            $header = Sql-Table $conn "RESTORE HEADERONLY FROM DISK = $disk;"
            if ($header.Rows.Count -ne 1 -or [string]$header.Rows[0].DatabaseName -ne 'Yongco' -or [int]$header.Rows[0].BackupType -ne 1) {
                throw 'Expected one full Yongco database backup. Use the supplied backup script.'
            }
            if ([int]$header.Rows[0].SoftwareVersionMajor -gt [int]$state.Rows[0].Major) {
                throw 'Backup was made on a newer SQL Server version. Install matching or newer LocalDB.'
            }
            $files = Sql-Table $conn "RESTORE FILELISTONLY FROM DISK = $disk WITH FILE = 1;"
            $dataDir = Join-Path $root ('Database\' + [guid]::NewGuid().ToString('N'))
            New-Item -ItemType Directory -Path $dataDir -Force | Out-Null
            $moves = @(); $d=0; $l=0
            foreach ($row in $files.Rows) {
                switch ([string]$row.Type) {
                    'D' { $d++; $name = if ($d -eq 1) { 'Yongco.mdf' } else { "Yongco_$d.ndf" } }
                    'L' { $l++; $name = "Yongco_log_$l.ldf" }
                    default { throw "Unsupported database file type: $($row.Type)" }
                }
                $logical = Sql-Literal ([string]$row.LogicalName)
                $physical = Sql-Literal (Join-Path $dataDir $name)
                $moves += "MOVE $logical TO $physical"
            }
            if ($d -lt 1 -or $l -lt 1) { throw 'Backup has no data or log file.' }
            $options = $moves -join ', '
            Sql-Execute $conn "RESTORE DATABASE [Yongco] FROM DISK = $disk WITH FILE=1, $options, CHECKSUM, RECOVERY;"
            Log 'Yongco restored successfully.'
        } else { Log 'Existing Yongco found; restore skipped to preserve user data.' }
        $conn.ChangeDatabase('Yongco')
        $check = Sql-Table $conn "SELECT (SELECT COUNT(*) FROM dbo.Users) AS UsersCount, (SELECT COUNT(*) FROM dbo.Products) AS ProductsCount;"
        $metrics = Sql-Table $conn 'SELECT * FROM dbo.vw_DashboardMetrics;'
        if ($check.Rows.Count -ne 1 -or [int]$check.Rows[0].UsersCount -lt 1 -or $metrics.Rows.Count -ne 1) { throw 'Database validation failed.' }
        Log "Verified $($check.Rows[0].ProductsCount) products and $($check.Rows[0].UsersCount) users."
    } finally { $conn.Dispose() }
    Log 'Setup complete.'
    exit 0
} catch {
    Log ('ERROR: ' + $_.Exception.Message)
    Write-Error -Message $_.Exception.Message -ErrorAction Continue
    exit 1
}

