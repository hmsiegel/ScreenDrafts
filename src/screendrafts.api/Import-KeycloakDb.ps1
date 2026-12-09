<#
  Import-KeycloakDb.ps1 - run on the NEW laptop, from src\screendrafts.api.
  Replaces the DEV Keycloak database with a dump from Export-KeycloakDb.ps1.

  .\Import-KeycloakDb.ps1 -DumpFile E:\keycloak.dump
#>
param(
    [Parameter(Mandatory)][string]$DumpFile,
    [string]$KeycloakUrl = 'http://localhost:18080',
    [int]$StartTimeoutSeconds = 180
)
$ErrorActionPreference = 'Stop'

function Invoke-Native([string]$What, [scriptblock]$Cmd) {
    & $Cmd
    if ($LASTEXITCODE -ne 0) { throw "$What failed (exit code $LASTEXITCODE)." }
}

if (-not (Test-Path $DumpFile)) { throw "Dump file not found: $DumpFile" }

$countSql = "select r.name as realm, count(u.id) as users from realm r left join user_entity u on u.realm_id = r.id group by r.name order by r.name;"
$identity = 'screendrafts.identity'

$found = @(docker ps --filter 'label=com.docker.compose.service=keycloak-db' --format '{{.Names}}')
if ($found.Count -ne 1) { throw "Expected one running keycloak-db container, found $($found.Count): $($found -join ', ')" }
$db = $found[0]

Write-Host "==> Current users in $db" -ForegroundColor Cyan
docker exec $db psql -U keycloak -d keycloak -c $countSql

Write-Host "==> Stopping $identity" -ForegroundColor Cyan
Invoke-Native 'docker stop' { docker stop $identity }

Write-Host "==> Replacing the keycloak database" -ForegroundColor Cyan
Invoke-Native 'docker cp' { docker cp $DumpFile "${db}:/tmp/keycloak.dump" }
Invoke-Native 'dropdb'    { docker exec $db dropdb -U keycloak --if-exists --force keycloak }
Invoke-Native 'createdb'  { docker exec $db createdb -U keycloak -O keycloak keycloak }
Invoke-Native 'pg_restore' {
    docker exec $db pg_restore -U keycloak -d keycloak --no-owner --single-transaction --exit-on-error /tmp/keycloak.dump
}
docker exec $db rm -f /tmp/keycloak.dump | Out-Null

Write-Host "==> Users after restore" -ForegroundColor Cyan
Invoke-Native 'User count' { docker exec $db psql -U keycloak -d keycloak -c $countSql }

Write-Host "==> Starting $identity" -ForegroundColor Cyan
Invoke-Native 'docker start' { docker start $identity }

$deadline = (Get-Date).AddSeconds($StartTimeoutSeconds)
do {
    Start-Sleep -Seconds 3
    try { $ok = (Invoke-WebRequest "$KeycloakUrl/realms/master" -UseBasicParsing -TimeoutSec 5).StatusCode -eq 200 }
    catch { $ok = $false }
} until ($ok -or (Get-Date) -gt $deadline)

if (-not $ok) { throw "Keycloak didn't answer at $KeycloakUrl within $StartTimeoutSeconds s. Check: docker logs $identity" }
Write-Host "Keycloak is up with the restored database." -ForegroundColor Green
