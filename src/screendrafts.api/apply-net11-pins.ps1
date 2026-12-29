# Run from src\screendrafts.api. Copies every version in Directory.Packages.net11.props
# into the matching PackageVersion line of Directory.Packages.props.
$ErrorActionPreference = 'Stop'
$base = (Resolve-Path 'Directory.Packages.props').Path
$pins = (Resolve-Path 'Directory.Packages.net11.props').Path
$text = [System.IO.File]::ReadAllText($base)
$matches2 = [regex]::Matches(
  [System.IO.File]::ReadAllText($pins),
  '<PackageVersion\s+Update="([^"]+)"\s+Version="([^"]+)"')

foreach ($m in $matches2) {
  $id  = $m.Groups[1].Value
  $ver = $m.Groups[2].Value
  $pattern = '(<PackageVersion\s+Include="' + [regex]::Escape($id) + '"\s+Version=")[^"]+(")'
  if ([regex]::IsMatch($text, $pattern)) {
    $text = [regex]::Replace($text, $pattern, { param($x) $x.Groups[1].Value + $ver + $x.Groups[2].Value })
    Write-Host "updated $id -> $ver"
  } else {
    Write-Warning "not found in Directory.Packages.props: $id"
  }
}

[System.IO.File]::WriteAllText($base, $text, (New-Object System.Text.UTF8Encoding($false)))
Write-Host "Done. Review with: git diff Directory.Packages.props"
