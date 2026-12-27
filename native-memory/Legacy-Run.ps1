param([switch]$Check)
$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
try {
    Add-Type -Path (Join-Path $root "NativeDir.cs")
    Write-Host "SteamWeb NativeMemory test1.1 / November 2024 Steam"
    Write-Host ("PowerShell bitness: " + ([IntPtr]::Size * 8))
    if ($Check) { Write-Host "Read-only check. No process memory writes." }
    else {
        Write-Host "Steam renderer processes only. No disk changes, debug ports, or code-page writes."
        Write-Host "Ctrl+C to stop; exit Steam to discard all in-memory changes."
        if ((Read-Host "Type YES to enable the experimental in-memory flag") -cne "YES") { exit 0 }
    }
    $last = @{}
    $previousCount = -1
    do {
        $renderers = @(Get-WmiObject Win32_Process -Filter "Name='steamwebhelper.exe'" | Where-Object {
            $_.CommandLine -match '(?:^|\s)--type=renderer(?:\s|$)'
        })
        if ($previousCount -ne $renderers.Count) {
            Write-Host ("Renderer count: " + $renderers.Count)
            $previousCount = $renderers.Count
        }
        $next = @{}
        foreach ($renderer in $renderers) {
            $id = [int]$renderer.ProcessId
            $result = [NativeDir]::ProcessRenderer($id,(-not $Check))
            $key = [string]$id
            if ($Check -or $result -like "APPLIED:*" -or $last[$key] -ne $result) {
                Write-Host ("PID " + $id + " " + $result)
            }
            $next[$key] = $result
        }
        $last = $next
        if (-not $Check) { Start-Sleep -Seconds 2 }
    } while (-not $Check)
} catch {
    Write-Host ("ERROR: " + $_.Exception.Message) -ForegroundColor Red
    exit 1
}
