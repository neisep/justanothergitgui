param([Parameter(Mandatory)][string]$Executable)
$ErrorActionPreference = 'Stop'
$config = Join-Path $env:APPDATA 'justanothergitgui'
$sessionPath = Join-Path $config 'dotnet\session.json'
if ((Test-Path -LiteralPath $sessionPath) -or (Test-Path -LiteralPath (Join-Path $config 'session.json'))) {
    throw 'Use an isolated Windows profile for the startup check.'
}
$repo = Join-Path $env:TEMP ([guid]::NewGuid().ToString())
$client = $null
try {
    git init -q -b main $repo
    if ($LASTEXITCODE) { throw 'Could not initialize the test repository.' }
    $client = Start-Process -FilePath $Executable -ArgumentList ('"{0}"' -f $repo) -PassThru
    for ($i = 0; $i -lt 100; $i++) {
        Start-Sleep -Milliseconds 200
        $client.Refresh()
        if ($client.HasExited) { throw "Git client exited with code $($client.ExitCode)." }
        if ($client.MainWindowTitle -eq 'Just Another Git GUI' -and $client.Responding) {
            # A close request during the initial Git refresh cancels the operation.
            Start-Sleep -Seconds 1
            if (!$client.CloseMainWindow()) { throw 'Could not request window close.' }
            if (!$client.WaitForExit(3000) -and (!$client.CloseMainWindow() -or !$client.WaitForExit(7000))) {
                throw 'Could not close the client.'
            }
            if ($client.ExitCode) { throw "Git client exited with code $($client.ExitCode)." }
            $session = Get-Content -Raw -LiteralPath $sessionPath | ConvertFrom-Json
            if ($session.open_repos.Count -ne 1 -or (Split-Path -Leaf $session.active_repo) -ne (Split-Path -Leaf $repo)) {
                throw 'The client did not open the test repository.'
            }
            Remove-Item -LiteralPath $sessionPath
            Write-Output 'The extracted Windows client opened the repository and closed cleanly.'
            return
        }
    }
    throw 'No responsive Git client window appeared.'
} finally {
    if ($client -and !$client.HasExited) { $client.Kill() }
    if (Test-Path -LiteralPath $repo) { Remove-Item -Recurse -Force -LiteralPath $repo }
}
