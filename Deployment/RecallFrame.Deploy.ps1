<#
  RecallFrame - deployment engine (Windows PowerShell 5.1+).
  Called by ..\Setup.bat (-Mode Setup) and ..\Launch_RecallFrame.bat (-Mode Launch).

  Setup  : prerequisites -> LocalDB -> database (000_RunAll.sql) -> verify -> restore -> build -> validate exe
  Launch : prerequisites -> LocalDB -> database only if missing/incomplete -> verify -> connection test -> start app
           (builds automatically if the exe is missing and the .NET SDK is installed)

  Safety:
   - Database scripts are taken ONLY from Database\000_RunAll.sql (:r includes). 005_SeedDemoData.sql is never run.
   - Every script is scanned before execution; any DELETE / TRUNCATE / DROP statement aborts setup.
   - Row counts of all 8 tables are recorded before and after; any decrease aborts with an error.
   - Nothing is changed outside this folder except the LocalDB instance/database itself.
#>
[CmdletBinding()]
param(
    [ValidateSet('Setup', 'Launch')] [string] $Mode = 'Setup',
    [switch] $NoLaunch,
    [switch] $NonInteractive
)

$ErrorActionPreference = 'Stop'

# ---------------------------------------------------------------- paths (relative to this script)
$DeployDir    = $PSScriptRoot
$Root         = Split-Path -Parent $DeployDir
$Solution     = Join-Path $Root 'RecallFrame.sln'
$DbDir        = Join-Path $Root 'Database'
$RunAllSql    = Join-Path $DbDir '000_RunAll.sql'
$AppConfigSrc = Join-Path $Root 'RecallFrame.WinForms\App.config'
$OutDir       = Join-Path $Root 'RecallFrame.WinForms\bin\Release\net8.0-windows'
$ExePath      = Join-Path $OutDir 'RecallFrame.WinForms.exe'
$ExeConfig    = Join-Path $OutDir 'RecallFrame.WinForms.dll.config'
$DbName       = 'RecallFrameDb'
$Tables       = @('ScreenshotSources', 'Screenshots', 'ProcessingJobs', 'Tags',
                  'ScreenshotTags', 'Collections', 'CollectionScreenshots', 'ContactMessages')

$LogDir  = Join-Path $DeployDir 'Logs'
New-Item -ItemType Directory -Force -Path $LogDir | Out-Null
$LogFile = Join-Path $LogDir ("{0}_{1}.log" -f $Mode.ToLower(), (Get-Date -Format 'yyyyMMdd_HHmmss'))

function Log([string] $Msg, [string] $Level = 'INFO') {
    $line = "[{0}] [{1,-5}] {2}" -f (Get-Date -Format 'HH:mm:ss'), $Level, $Msg
    Add-Content -Path $LogFile -Value $line -Encoding UTF8
    $color = switch ($Level) { 'OK' { 'Green' } 'WARN' { 'Yellow' } 'ERROR' { 'Red' } 'STEP' { 'Cyan' } default { 'Gray' } }
    Write-Host $line -ForegroundColor $color
}
function Fail([string] $Msg, [string] $Fix = '') {
    Log $Msg 'ERROR'
    if ($Fix) { Log ("HOW TO FIX: " + $Fix) 'ERROR' }
    Log "Full log: $LogFile" 'ERROR'
    exit 1
}
function Step([string] $Msg) { Log ('==== ' + $Msg) 'STEP' }

# Any unexpected terminating error ends setup with a readable message instead of a raw stack trace.
trap { Fail ("Unexpected error: " + $_.Exception.Message) 'Send Deployment\Logs\<latest>.log to the RecallFrame team.' }

# Windows PowerShell 5.1 turns native-command stderr into terminating errors when ErrorActionPreference=Stop.
# Run native tools with 'Continue' and return their output as plain strings; callers check $LASTEXITCODE.
function Invoke-Native([scriptblock] $Block) {
    $old = $ErrorActionPreference; $ErrorActionPreference = 'Continue'
    try { & $Block 2>&1 | ForEach-Object { "$_" } } finally { $ErrorActionPreference = $old }
}

# ---------------------------------------------------------------- SQL helpers (System.Data.SqlClient, built into Windows)
Add-Type -AssemblyName System.Data
$Server = $null; $Instance = $null; $AppCs = $null   # set from App.config at startup

function New-Conn([string] $Database = 'master', [string] $ConnString = '') {
    if (-not $ConnString) {
        # Same server/credentials as the application, only the database differs (master for CREATE DATABASE).
        $b = New-Object System.Data.SqlClient.SqlConnectionStringBuilder $AppCs
        $b.InitialCatalog = $Database; $b.ConnectTimeout = 60
        $ConnString = $b.ConnectionString
    }
    $c = New-Object System.Data.SqlClient.SqlConnection $ConnString
    $handler = [System.Data.SqlClient.SqlInfoMessageEventHandler] { param($s, $e) Log ("  sql> " + $e.Message) }
    $c.add_InfoMessage($handler)
    $c.Open()
    return $c
}
function Invoke-Scalar($Conn, [string] $Sql) {
    $cmd = $Conn.CreateCommand(); $cmd.CommandText = $Sql; $cmd.CommandTimeout = 120
    return $cmd.ExecuteScalar()
}
function Invoke-Batch($Conn, [string] $Sql) {
    if (($Sql -replace '(?m)--.*$', '').Trim().Length -eq 0) { return }   # empty or comment-only batch
    $cmd = $Conn.CreateCommand(); $cmd.CommandText = $Sql; $cmd.CommandTimeout = 300
    [void] $cmd.ExecuteNonQuery()
}
function Split-GoBatches([string] $Text) {
    # Same rule as sqlcmd: a line containing only GO ends a batch.
    return [regex]::Split($Text, '(?im)^[ \t]*GO[ \t]*(?:--[^\r\n]*)?\r?$')
}
function Read-Utf8([string] $Path) { return [System.IO.File]::ReadAllText($Path, [System.Text.Encoding]::UTF8) }

function Assert-ScriptIsSafe([string] $Path) {
    $name = Split-Path -Leaf $Path
    if ($name -like '005_*') { Fail "Refusing to run optional demo-data script $name." }
    $lines = (Read-Utf8 $Path) -split "`r?`n" | ForEach-Object { ($_ -replace '--.*$', '') }
    foreach ($l in $lines) {
        if ($l -match '^\s*(DELETE|TRUNCATE|DROP)\b') {
            Fail "Safety check failed: $name contains a destructive statement: '$($l.Trim())'." 'Inspect the script; setup never runs destructive SQL.'
        }
    }
}

# Interprets Database\000_RunAll.sql exactly like sqlcmd would for the directives it uses
# (:on error exit, :setvar ScriptsDir, :r <file>), so sqlcmd is not required on the target machine.
function Invoke-RunAll($Conn) {
    $vars = @{}
    $buffer = New-Object System.Text.StringBuilder
    $flush = {
        foreach ($b in (Split-GoBatches $buffer.ToString())) { Invoke-Batch $Conn $b }
        [void] $buffer.Clear()
    }
    $plan = @()
    foreach ($line in ((Read-Utf8 $RunAllSql) -split "`r?`n")) {
        if ($line -match '^\s*:on\s+error\s+exit\s*$') { continue }                   # default behaviour here
        elseif ($line -match '^\s*:setvar\s+(\w+)\s+"?([^"]*)"?\s*$') { $vars[$Matches[1]] = $Matches[2] }
        elseif ($line -match '^\s*:r\s+(.+?)\s*$') {
            $ref = $Matches[1].Trim('"')
            foreach ($k in $vars.Keys) { $ref = $ref.Replace("`$($k)", $vars[$k]) }
            $file = if ([System.IO.Path]::IsPathRooted($ref)) { $ref } else { Join-Path $DbDir $ref }
            $file = [System.IO.Path]::GetFullPath($file)
            if (-not (Test-Path -LiteralPath $file)) { Fail "000_RunAll.sql references a missing script: $file" }
            $plan += $file
            & $flush
            Assert-ScriptIsSafe $file
            Log ("  running " + (Split-Path -Leaf $file))
            try {
                foreach ($b in (Split-GoBatches (Read-Utf8 $file))) { Invoke-Batch $Conn $b }
            } catch {
                Fail ("Database script failed: " + (Split-Path -Leaf $file) + " -> " + $_.Exception.Message) 'See the log; scripts are re-runnable once the cause is fixed.'
            }
        }
        elseif ($line -match '^\s*:') { Fail "Unsupported sqlcmd directive in 000_RunAll.sql: $line" }
        else { [void] $buffer.AppendLine($line) }
    }
    & $flush
    if ($plan.Count -eq 0) { Fail '000_RunAll.sql did not reference any scripts.' }
}

function Get-TableState($Conn) {
    # Returns @{ Name = rowCount } for existing tables; missing tables are absent from the hashtable.
    $state = @{}
    $exists = Invoke-Scalar $Conn "SELECT CASE WHEN DB_ID(N'$DbName') IS NULL THEN 0 ELSE 1 END"
    if ($exists -eq 0) { return $null }
    foreach ($t in $Tables) {
        $n = Invoke-Scalar $Conn "IF OBJECT_ID(N'[$DbName].dbo.[$t]', N'U') IS NOT NULL SELECT COUNT_BIG(*) FROM [$DbName].dbo.[$t] ELSE SELECT CAST(-1 AS BIGINT)"
        if ($n -ge 0) { $state[$t] = [int64] $n }
    }
    return $state
}

function Get-AppConnectionString([string] $ConfigPath) {
    if (-not (Test-Path -LiteralPath $ConfigPath)) { return $null }
    [xml] $x = Read-Utf8 $ConfigPath
    $node = $x.configuration.connectionStrings.add | Where-Object { $_.name -eq 'RecallFrameDatabase' } | Select-Object -First 1
    if ($node) { return $node.connectionString } else { return $null }
}

function Find-SqlLocalDB {
    $cmd = Get-Command SqlLocalDB.exe -ErrorAction SilentlyContinue
    if ($cmd) { return $cmd.Source }
    $candidates = Get-ChildItem -Path "$env:ProgramFiles\Microsoft SQL Server\*\Tools\Binn\SqlLocalDB.exe" -ErrorAction SilentlyContinue |
                  Sort-Object FullName -Descending
    if ($candidates) { return $candidates[0].FullName }
    return $null
}

function Invoke-Build {
    # Only a copy running from THIS folder locks the build output (another RecallFrame elsewhere is fine).
    $running = Get-Process -Name 'RecallFrame.WinForms' -ErrorAction SilentlyContinue |
               Where-Object { $_.Path -and $_.Path.StartsWith($OutDir, [StringComparison]::OrdinalIgnoreCase) }
    if ($running) { Fail 'RecallFrame is currently running, so its files cannot be rebuilt.' 'Close RecallFrame, then run this again.' }
    Step 'Restoring NuGet packages'
    $out = Invoke-Native { dotnet restore "$Solution" }; $out | ForEach-Object { Add-Content -Path $LogFile -Value "  $_" -Encoding UTF8 }
    if ($LASTEXITCODE -ne 0) {
        Fail 'NuGet restore failed.' 'Check the internet connection (packages come from nuget.org), then run Setup.bat again. Details are in the log.'
    }
    Log 'NuGet packages restored.' 'OK'

    Step 'Building RecallFrame.sln (Release)'
    $out = Invoke-Native { dotnet build "$Solution" -c Release --no-restore -nologo }; $out | ForEach-Object { Add-Content -Path $LogFile -Value "  $_" -Encoding UTF8 }
    if ($LASTEXITCODE -ne 0) {
        $out | Select-String -Pattern ' error ' | Select-Object -First 10 | ForEach-Object { Log ("  " + $_.Line.Trim()) 'ERROR' }
        if ($out -match 'MSB3821') { Fail 'Build failed: files are blocked by Windows (Mark of the Web).' 'Close this window, unblock the ZIP (see README section 2), extract it again, then rerun Setup.bat.' }
        Fail 'Build failed.' 'See the errors above and the full log.'
    }
    Log 'Build succeeded.' 'OK'
}

function Test-BuildOutput {
    if (-not (Test-Path -LiteralPath $ExePath)) { return $false }
    foreach ($lang in 'eng', 'ara') {
        if (-not (Test-Path -LiteralPath (Join-Path $OutDir "tessdata\$lang.traineddata"))) {
            Fail "OCR language file missing from build output: tessdata\$lang.traineddata" 'Rerun Setup.bat; the files are copied from RecallFrame.WinForms\tessdata during build.'
        }
    }
    $native = Get-ChildItem -LiteralPath $OutDir -Recurse -Filter '*tesseract*.dll' -ErrorAction SilentlyContinue
    if (-not $native) { Log 'Tesseract native libraries were not found in the build output; OCR may fail.' 'WARN' }
    return $true
}

# ================================================================ start
Log "RecallFrame deployment - mode: $Mode"
Log "Folder : $Root"
Log "User   : $env:USERNAME   PowerShell: $($PSVersionTable.PSVersion)   OS: $([Environment]::OSVersion.VersionString)"
Log "Log    : $LogFile"

if ($env:OS -ne 'Windows_NT') { Fail 'RecallFrame requires Windows 10/11.' }
if (-not [Environment]::Is64BitOperatingSystem) { Log '32-bit Windows detected; RecallFrame is tested on 64-bit Windows only.' 'WARN' }
foreach ($p in @($Solution, $RunAllSql, $AppConfigSrc)) {
    if (-not (Test-Path -LiteralPath $p)) { Fail "Required file missing: $p" 'Extract the complete ZIP again; do not run the scripts from inside the ZIP viewer.' }
}

# ---------------------------------------------------------------- single source of truth: RecallFrame.WinForms\App.config
$AppCs = Get-AppConnectionString $AppConfigSrc
if (-not $AppCs) { Fail "Connection string 'RecallFrameDatabase' not found in $AppConfigSrc" }
$csb = New-Object System.Data.SqlClient.SqlConnectionStringBuilder $AppCs
$Server = $csb.DataSource
if ($csb.InitialCatalog -ne $DbName) { Fail "App.config database is '$($csb.InitialCatalog)', but the scripts create '$DbName'." "Set Database=$DbName in App.config." }
if ($Server -match '^\(localdb\)\\(.+)$') { $Instance = $Matches[1] }
Log "Database: $DbName on $Server (from App.config)"

# ---------------------------------------------------------------- Mark of the Web
Step 'Checking for blocked (downloaded) files'
$blocked = @(Get-ChildItem -LiteralPath $Root -Recurse -File -ErrorAction SilentlyContinue |
             Where-Object { $_.FullName -notmatch '\\(bin|obj)\\' } |
             Where-Object { Get-Item -LiteralPath $_.FullName -Stream 'Zone.Identifier' -ErrorAction SilentlyContinue })
if ($blocked.Count -gt 0) {
    Log ("{0} file(s) carry the 'downloaded from the internet' mark (e.g. {1})." -f $blocked.Count, $blocked[0].Name) 'WARN'
    Log 'Visual Studio and the build refuse some blocked files (.resx). Only files inside this folder can be unblocked.' 'WARN'
    $answer = 'n'
    if (-not $NonInteractive) { $answer = Read-Host 'Unblock the files inside this RecallFrame folder only? (Y/N)' }
    if ($answer -match '^[Yy]') {
        $blocked | Unblock-File
        Log ("Unblocked {0} file(s) inside {1}." -f $blocked.Count, $Root) 'OK'
    } else {
        Fail 'Files are blocked by Windows.' 'Right-click the downloaded ZIP > Properties > tick "Unblock" > OK, extract again, then rerun Setup.bat (README section 2).'
    }
} else { Log 'No blocked files.' 'OK' }

# ---------------------------------------------------------------- .NET
Step 'Checking .NET'
$dotnet = Get-Command dotnet -ErrorAction SilentlyContinue
$sdkOk = $false; $desktopOk = $false
if ($dotnet) {
    $sdks = @(Invoke-Native { dotnet --list-sdks })
    $rts  = @(Invoke-Native { dotnet --list-runtimes })
    $sdkOk     = [bool] ($sdks | Where-Object { $_ -match '^(\d+)\.' -and [int]$Matches[1] -ge 8 })
    $desktopOk = [bool] ($rts  | Where-Object { $_ -match '^Microsoft\.WindowsDesktop\.App (\d+)\.' -and [int]$Matches[1] -ge 8 })
    Log ("SDKs: " + (($sdks | ForEach-Object { ($_ -split ' ')[0] }) -join ', '))
}
$needSdk = ($Mode -eq 'Setup') -or -not (Test-Path -LiteralPath $ExePath)
if ($needSdk -and -not $sdkOk) {
    Fail '.NET 8 SDK (or newer) was not found.' 'Install the .NET 8 SDK x64 from https://dotnet.microsoft.com/download/dotnet/8.0 (or Visual Studio 2022 with ".NET desktop development"), then rerun.'
}
if (-not $desktopOk) {
    Fail '.NET Windows Desktop Runtime 8 (or newer) was not found.' 'Install ".NET Desktop Runtime 8.0 x64" from https://dotnet.microsoft.com/download/dotnet/8.0, then rerun.'
}
Log '.NET SDK / Windows Desktop Runtime OK.' 'OK'

# ---------------------------------------------------------------- VC++ runtime (needed by Tesseract native OCR libraries)
$vc = Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\VisualStudio\14.0\VC\Runtimes\x64', 'HKLM:\SOFTWARE\WOW6432Node\Microsoft\VisualStudio\14.0\VC\Runtimes\x64' -ErrorAction SilentlyContinue |
      Where-Object { $_.Installed -eq 1 } | Select-Object -First 1
if ($vc) { Log 'Visual C++ x64 runtime OK.' 'OK' }
else { Log 'Visual C++ 2015-2022 x64 runtime not detected. The app runs, but OCR jobs will fail. Install https://aka.ms/vs/17/release/vc_redist.x64.exe' 'WARN' }

# ---------------------------------------------------------------- LocalDB
if ($Instance) {
Step "Checking SQL Server LocalDB ($Server)"
$localdb = Find-SqlLocalDB
if (-not $localdb) {
    Fail 'SQL Server Express LocalDB is not installed.' 'Install it from the Visual Studio Installer (Individual components > "SQL Server Express LocalDB") or from https://learn.microsoft.com/sql/database-engine/configure-windows/sql-server-express-localdb , then rerun.'
}
Log "SqlLocalDB: $localdb"
$instances = @(Invoke-Native { & $localdb info } | ForEach-Object { $_.Trim() })
if ($instances -notcontains $Instance) {
    Log "Instance '$Instance' does not exist - creating it."
    Invoke-Native { & $localdb create $Instance } | ForEach-Object { Log "  $_" }
    if ($LASTEXITCODE -ne 0) { Fail "Could not create LocalDB instance '$Instance'." 'Run "SqlLocalDB create MSSQLLocalDB" in a terminal to see the error.' }
}
Invoke-Native { & $localdb start $Instance } | ForEach-Object { Add-Content -Path $LogFile -Value "  $_" -Encoding UTF8 }
if ($LASTEXITCODE -ne 0) { Fail "Could not start LocalDB instance '$Instance'." "Run 'SqlLocalDB stop $Instance' then 'SqlLocalDB start $Instance' in a terminal; if it still fails, run 'SqlLocalDB delete $Instance' ONLY if it holds no data you need." }
Log "LocalDB instance '$Instance' is running." 'OK'
} else {
    Log "App.config targets $Server (not LocalDB) - LocalDB steps skipped." 'WARN'
}

if (Get-Command sqlcmd -ErrorAction SilentlyContinue) { Log 'sqlcmd found (not required; setup uses its own runner for 000_RunAll.sql).' }
else { Log 'sqlcmd not found (not required; setup runs 000_RunAll.sql itself).' }

# ---------------------------------------------------------------- database
Step "Checking database $DbName"
$conn = $null
for ($i = 1; $i -le 3 -and -not $conn; $i++) {
    try { $conn = New-Conn 'master' }
    catch { Log ("Connection attempt $i failed: " + $_.Exception.Message) 'WARN'; Start-Sleep -Seconds 5 }
}
if (-not $conn) { Fail "Cannot connect to $Server." 'Restart Windows or run "SqlLocalDB start MSSQLLocalDB", then rerun.' }

$before = Get-TableState $conn
$complete = ($null -ne $before) -and ($before.Count -eq $Tables.Count)
if ($null -eq $before) { Log "$DbName does not exist - it will be created." }
else { Log ("$DbName exists. Rows: " + (($Tables | Where-Object { $before.ContainsKey($_) } | ForEach-Object { "$_=$($before[$_])" }) -join ', ')) }

if ($Mode -eq 'Setup' -or -not $complete) {
    Log 'Applying Database\000_RunAll.sql (idempotent; creates only missing objects; no demo data).'
    Invoke-RunAll $conn
    Log 'Database scripts completed.' 'OK'
} else {
    Log 'Database already initialized - scripts skipped.' 'OK'
}

$after = Get-TableState $conn
$missing = @($Tables | Where-Object { -not $after.ContainsKey($_) })
if ($missing.Count -gt 0) { Fail ("Missing tables after setup: " + ($missing -join ', ')) 'See the log for the failing script.' }
if ($null -ne $before) {
    foreach ($t in $before.Keys) {
        if ($after[$t] -lt $before[$t]) { Fail "DATA PRESERVATION CHECK FAILED: $t had $($before[$t]) rows, now $($after[$t])." }
    }
    Log 'Existing records preserved (row counts unchanged or higher).' 'OK'
}
Log ("All 8 tables verified: " + ($Tables -join ', ')) 'OK'
$conn.Close()

# ---------------------------------------------------------------- build
if ($Mode -eq 'Setup') {
    Invoke-Build
} elseif (-not (Test-Path -LiteralPath $ExePath) -or (Get-AppConnectionString $ExeConfig) -ne $AppCs) {
    Log 'RecallFrame is not built, or its build is older than App.config - building now.' 'WARN'
    if (-not $sdkOk) { Fail 'The app is not built and the .NET 8 SDK is missing.' 'Install the .NET 8 SDK, then run Setup.bat.' }
    Invoke-Build
}
if (-not (Test-BuildOutput)) { Fail "Executable not found: $ExePath" 'Run Setup.bat and check the build errors in its log.' }
Log "Executable OK: $ExePath" 'OK'

# ---------------------------------------------------------------- validate the app's own connection string
Step 'Validating the application connection string'
$exeCs = Get-AppConnectionString $ExeConfig
if ($exeCs -ne $AppCs) { Fail "The built app uses a different connection string than App.config: $exeCs" 'Rerun Setup.bat to rebuild.' }
try {
    $c2 = New-Conn -ConnString $exeCs
    $n = Invoke-Scalar $c2 'SELECT COUNT_BIG(*) FROM dbo.Screenshots'
    $where = Invoke-Scalar $c2 "SELECT @@SERVERNAME + N' / ' + DB_NAME()"
    $c2.Close()
    Log "Application connection OK: $where ($n screenshot record(s)). Launcher and app use the identical connection string." 'OK'
} catch {
    Fail ("The application cannot connect with its configured connection string: " + $_.Exception.Message) 'Rerun Setup.bat.'
}

# ---------------------------------------------------------------- launch
if ($Mode -eq 'Launch' -and -not $NoLaunch) {
    Step 'Starting RecallFrame'
    Start-Process -FilePath $ExePath -WorkingDirectory $OutDir
    Log 'RecallFrame started.' 'OK'
} elseif ($Mode -eq 'Setup') {
    Log 'SETUP COMPLETED SUCCESSFULLY. Start the app with Launch_RecallFrame.bat.' 'OK'
}
exit 0
