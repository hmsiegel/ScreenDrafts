<#
  Diagnose-DevSetup.ps1 - read-only. Run from src\screendrafts.api.
  Shows what each dev container actually holds and which Postgres
  answers on localhost:5432. Changes nothing.
#>
$ErrorActionPreference = 'Continue'

function Section($t) { Write-Host "`n==> $t" -ForegroundColor Cyan }

Section 'Containers by compose project'
docker ps -a --format 'table {{.Names}}\t{{.Label "com.docker.compose.project"}}\t{{.Label "com.docker.compose.service"}}\t{{.Status}}'

Section 'Volumes'
docker volume ls --format '{{.Name}}'

Section 'Containers on the screendrafts network'
docker network inspect screendrafts --format '{{range .Containers}}{{.Name}}  {{.IPv4Address}}{{println}}{{end}}'

Section 'Keycloak databases: realms, user counts, hsiegel present?'
$kcSql = "select r.name as realm, count(u.id) as users, coalesce(bool_or(u.username = 'hsiegel'), false) as has_hsiegel from realm r left join user_entity u on u.realm_id = r.id group by r.name order by r.name;"
$kcdbs = docker ps -a --filter 'label=com.docker.compose.service=keycloak-db' --format '{{.Names}}'
if (-not $kcdbs) { Write-Host 'No keycloak-db container found.' }
foreach ($c in $kcdbs) {
    Write-Host "-- $c" -ForegroundColor Yellow
    docker exec $c psql -U keycloak -d keycloak -c $kcSql 2>&1
}

Section 'Keycloak startup log (import / admin / database lines)'
docker logs screendrafts.identity 2>&1 |
    Select-String -Pattern 'import|admin user|jdbc|Database' |
    Select-Object -Last 20 |
    ForEach-Object { $_.Line }

Section 'Main DB containers: databases and schemas'
$dbs = docker ps -a --filter 'label=com.docker.compose.service=screendrafts.database' --format '{{.Names}}'
foreach ($c in $dbs) {
    Write-Host "-- $c" -ForegroundColor Yellow
    docker exec $c psql -U postgres -l 2>&1
    docker exec $c psql -U postgres -d screendrafts -c '\dn' 2>&1
}

Section 'Listeners on port 5432'
Get-NetTCPConnection -LocalPort 5432 -State Listen -ErrorAction SilentlyContinue |
    Select-Object LocalAddress, OwningProcess,
        @{ n = 'Process'; e = { (Get-Process -Id $_.OwningProcess -ErrorAction SilentlyContinue).ProcessName } } |
    Format-Table -AutoSize
Get-Service -Name 'postgresql*' -ErrorAction SilentlyContinue | Format-Table Name, Status -AutoSize

Section 'localhost resolves to'
[System.Net.Dns]::GetHostAddresses('localhost') | ForEach-Object { $_.ToString() }

Section 'Migrator connection strings (passwords masked)'
$settings = '.\tools\ScreenDrafts.Tools.DbMigrator\appsettings.Development.json'
if (Test-Path $settings) {
    Select-String -Path $settings -Pattern 'Host=' |
        ForEach-Object { $_.Line.Trim() -replace '(?i)(password=)[^;"]*', '$1***' }
} else {
    Write-Host "Missing $settings"
}
