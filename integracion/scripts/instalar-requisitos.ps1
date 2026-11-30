#Requires -RunAsAdministrator

Enable-WindowsOptionalFeature -Online -FeatureName MSMQ-Server, MSMQ-Triggers -All -NoRestart

$usuario = "$env:USERDOMAIN\$env:USERNAME"
netsh http delete urlacl url=http://+:5001/ 2>$null | Out-Null
netsh http add urlacl url=http://+:5001/ user="$usuario"

New-Item -ItemType Directory -Force -Path 'C:\AukanGym\PagosXML', 'C:\AukanGym\logs' | Out-Null
icacls 'C:\AukanGym' /grant '*S-1-5-20:(OI)(CI)M' | Out-Null

Get-WindowsOptionalFeature -Online | Where-Object FeatureName -like 'MSMQ*' | Format-Table FeatureName, State
Get-Service MSMQ, MSMQTriggers -ErrorAction SilentlyContinue | Format-Table Name, Status, StartType
Write-Host 'Si alguna característica quedó "EnablePending", reinicia Windows.'
