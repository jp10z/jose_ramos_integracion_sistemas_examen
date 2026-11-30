param([string]$Hora = '23:00')

$dist = (Resolve-Path (Join-Path $PSScriptRoot '..\msmq\dist')).Path

foreach ($nombre in 'AdapterXml', 'AdapterWeb') {
    $exe = Join-Path $dist "$nombre.exe"
    $accion = New-ScheduledTaskAction -Execute $exe -WorkingDirectory $dist
    $disparador = New-ScheduledTaskTrigger -Daily -At $Hora
    Register-ScheduledTask -TaskName "AukanGym $nombre" -Action $accion -Trigger $disparador `
        -Description "Aukan Gym: $nombre diario a las $Hora" -Force | Out-Null
    Write-Host "Tarea 'AukanGym $nombre' programada a las $Hora -> $exe" -ForegroundColor Green
}
Get-ScheduledTask -TaskName 'AukanGym *' | Format-Table TaskName, State
