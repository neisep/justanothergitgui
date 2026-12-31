param(
    [Parameter(Mandatory)][string]$Installer,
    [Parameter(Mandatory)][string]$Extracted
)
$ErrorActionPreference = 'Stop'
$directory = Join-Path $env:LOCALAPPDATA 'Programs\JustAnotherGitGui'
$client = Join-Path $directory 'JustAnotherGitGui.exe'
$uninstall = Join-Path $directory 'Uninstall.exe'
$key = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall\JustAnotherGitGui'
$link = Join-Path ([Environment]::GetFolderPath('Programs')) 'Just Another Git GUI.lnk'
foreach ($item in $directory, $key, $link) {
    if (Test-Path -LiteralPath $item) { throw 'Use an isolated Windows profile without an existing installation.' }
}

$setup = (Get-Item -LiteralPath $Installer).FullName
$source = (Get-Item -LiteralPath $Extracted).FullName
$marker = Join-Path $directory 'smoke-test.txt'
try {
    foreach ($step in 'Install', 'Update', 'Repair') {
        if ($step -eq 'Repair') {
            # Simulate a registered installation whose final copy was interrupted.
            Remove-Item -LiteralPath (Join-Path $directory 'JustAnotherGitGui.dll')
        }
        $process = Start-Process -FilePath $setup -ArgumentList '/S' -Wait -PassThru
        if ($process.ExitCode) { throw "$step failed with exit code $($process.ExitCode)." }
        $registration = Get-ItemProperty -LiteralPath $key
        if ($registration.InstallLocation -ne $directory -or
            $registration.UninstallString -ne ('"{0}"' -f $uninstall) -or
            $registration.QuietUninstallString -ne ('"{0}" /S' -f $uninstall)) {
            throw 'Invalid Windows uninstall registration.'
        }
        $shortcut = (New-Object -ComObject WScript.Shell).CreateShortcut($link)
        if (!(Test-Path -LiteralPath $link) -or $shortcut.TargetPath -ne $client) {
            throw 'Missing or incorrect Start menu shortcut.'
        }
        foreach ($file in Get-ChildItem -LiteralPath $source -Recurse -File) {
            $relative = $file.FullName.Substring($source.Length + 1)
            $installed = Join-Path $directory $relative
            if ((Get-FileHash -LiteralPath $file.FullName).Hash -ne (Get-FileHash -LiteralPath $installed).Hash) {
                throw "$step installed different content for $relative."
            }
        }
        if ($step -eq 'Install') { Set-Content -LiteralPath $marker -Value 'keep' }
        if ((Get-Content -LiteralPath $marker) -ne 'keep') { throw "$step changed an unrelated file." }
    }
    & "$PSScriptRoot\smoke-windows.ps1" $client
} finally {
    if (Test-Path -LiteralPath $uninstall) {
        $process = Start-Process -FilePath $uninstall -ArgumentList '/S' -Wait -PassThru
        if ($process.ExitCode) { throw "Uninstall failed with exit code $($process.ExitCode)." }
    }
}
foreach ($item in $key, $link, $client, $uninstall) {
    if (Test-Path -LiteralPath $item) { throw "Uninstall left $item behind." }
}
if ((Get-Content -LiteralPath $marker) -ne 'keep') { throw 'An unrelated file was changed.' }
Remove-Item -LiteralPath $marker
# Fail on leftover dependencies, including nested directories.
[IO.Directory]::Delete($directory)
Write-Output 'The installer preserved unrelated files and removed the application cleanly.'
