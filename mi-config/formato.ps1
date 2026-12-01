# Guarda o aplica "mi formato" de PhoneBox en Windows: paginas, apariencia, modo noche y clima.
#   powershell -ExecutionPolicy Bypass -File mi-config\formato.ps1 exportar
#   powershell -ExecutionPolicy Bypass -File mi-config\formato.ps1 aplicar
# Hace lo mismo que formato.py, para equipos sin Python. Habla con el agente en http://127.0.0.1:8765.
param([Parameter(Mandatory = $true)][ValidateSet('exportar', 'aplicar')][string]$Accion)
$ErrorActionPreference = 'Stop'
$agente = 'http://127.0.0.1:8765/api/settings'
$archivo = Join-Path $PSScriptRoot 'formato.json'
$secciones = @('pages', 'night', 'homePage')
$displayFuera = @('pin', 'wallpaper')
$clima = @('city', 'lat', 'lon', 'unit', 'model', 'autoLocate')

$resp = Invoke-WebRequest -Uri $agente -UseBasicParsing
$cfg = [System.Text.Encoding]::UTF8.GetString($resp.RawContentStream.ToArray()) | ConvertFrom-Json
$version = $resp.Headers['X-Config-Version']

if ($Accion -eq 'exportar') {
    $f = [ordered]@{}
    foreach ($k in $secciones) { $f[$k] = $cfg.$k }
    $d = [ordered]@{}
    foreach ($p in $cfg.display.PSObject.Properties) { if ($displayFuera -notcontains $p.Name) { $d[$p.Name] = $p.Value } }
    $f['display'] = $d
    $w = [ordered]@{}
    foreach ($k in $clima) { $w[$k] = $cfg.weather.$k }
    $f['weather'] = $w
    $json = $f | ConvertTo-Json -Depth 100
    [System.IO.File]::WriteAllText($archivo, $json + "`n", (New-Object System.Text.UTF8Encoding $false))
    Write-Host "Guardado $archivo ($(@($f.pages).Count) paginas)"
}
else {
    $f = [System.IO.File]::ReadAllText($archivo, [System.Text.Encoding]::UTF8) | ConvertFrom-Json
    foreach ($k in $secciones) { if ($f.PSObject.Properties.Name -contains $k) { $cfg | Add-Member -Force -NotePropertyName $k -NotePropertyValue $f.$k } }
    foreach ($p in $f.display.PSObject.Properties) { $cfg.display | Add-Member -Force -NotePropertyName $p.Name -NotePropertyValue $p.Value }
    foreach ($p in $f.weather.PSObject.Properties) { $cfg.weather | Add-Member -Force -NotePropertyName $p.Name -NotePropertyValue $p.Value }
    $body = [System.Text.Encoding]::UTF8.GetBytes(($cfg | ConvertTo-Json -Depth 100 -Compress))
    $headers = @{}
    if ($version) { $headers['X-Config-Version'] = "$version" }
    Invoke-WebRequest -Uri $agente -Method Put -Body $body -ContentType 'application/json; charset=utf-8' -Headers $headers -UseBasicParsing | Out-Null
    Write-Host "Aplicado: $(@($f.pages).Count) paginas; el telefono se actualiza solo"
}
