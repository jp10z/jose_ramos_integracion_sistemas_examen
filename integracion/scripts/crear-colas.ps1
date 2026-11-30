param([switch]$Purgar)

if ($PSVersionTable.PSEdition -ne 'Desktop') {
    Write-Error 'Ejecuta este script con Windows PowerShell 5.1 (powershell.exe), no con PowerShell 7 (pwsh).'
    return
}

Add-Type -AssemblyName System.Messaging

$prefijo = 'jra_'
$colas = 'suc_pagos', 'web_pagos', 'pagos', 'estado_cuenta', 'invalidos'

$todos  = (New-Object System.Security.Principal.SecurityIdentifier 'S-1-1-0').Translate([System.Security.Principal.NTAccount]).Value
$netsvc = (New-Object System.Security.Principal.SecurityIdentifier 'S-1-5-20').Translate([System.Security.Principal.NTAccount]).Value
$total  = [System.Messaging.MessageQueueAccessRights]::FullControl

foreach ($c in $colas) {
    $nombre = "$prefijo$c"
    $ruta = ".\private$\$nombre"
    if ([System.Messaging.MessageQueue]::Exists($ruta)) {
        $q = New-Object System.Messaging.MessageQueue $ruta
        Write-Host "Ya existe   $ruta (transaccional: $($q.Transactional))"
    } else {
        $q = [System.Messaging.MessageQueue]::Create($ruta, $true)
        $q.Label = $nombre
        Write-Host "Creada      $ruta (transaccional)" -ForegroundColor Green
    }
    $q.SetPermissions($todos, $total)
    $q.SetPermissions($netsvc, $total)
    if ($Purgar) {
        $q.Purge()
        Write-Host "Purgada     $ruta" -ForegroundColor Yellow
    }
    $q.Dispose()
}
