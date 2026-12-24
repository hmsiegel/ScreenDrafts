#requires -Version 5.1
<#
  prepare-commit-msg hook body.
  Drafts a Conventional Commit message from the staged diff using Claude Code
  (`claude -p`) and writes it above git's comment block. The editor then opens
  so you can edit it. On any failure the hook says why, exits 0 and leaves the message alone.

  Env vars:
    SKIP_AI_COMMIT=1      skip the hook for one commit
    AI_COMMIT_MODEL       model alias passed to `claude --model` (default: haiku)
    AI_COMMIT_TIMEOUT     seconds to wait for Claude (default: 60)
#>
param(
    [Parameter(Mandatory)][string]$MessageFile,
    [string]$Source = '',
    [string]$Sha = ''
)

$ErrorActionPreference = 'Stop'

function Skip-Draft([string]$Reason) {
    [Console]::Error.WriteLine("AI commit message skipped: $Reason")
    exit 0
}

if ($env:SKIP_AI_COMMIT -eq '1') { Skip-Draft 'SKIP_AI_COMMIT is 1.' }
# -m/-F, merges, squashes, amends: leave alone.
if ($Source -in @('message', 'merge', 'squash', 'commit')) { Skip-Draft "git supplied the message (source: $Source)." }
if (-not (Get-Command claude -ErrorAction SilentlyContinue)) { Skip-Draft 'claude is not on PATH.' }

try {
    $maxChars = 60000
    $diffArgs = @(
        'diff', '--cached', '--no-color', '--stat', '-p', '--',
        '.', ':(exclude)*.lock', ':(exclude)package-lock.json', ':(exclude)pnpm-lock.yaml'
    )
    $diff = (& git @diffArgs) -join "`n"
    if ([string]::IsNullOrWhiteSpace($diff)) { Skip-Draft 'nothing to describe in the staged diff.' }
    if ($diff.Length -gt $maxChars) {
        $diff = $diff.Substring(0, $maxChars) + "`n[diff truncated]"
    }

    $recent = (& git log -n 10 --pretty=format:%s 2>$null) -join "`n"
    $branch = (& git rev-parse --abbrev-ref HEAD 2>$null)

    $prompt = @"
Write a git commit message for the staged diff below. Output only the message text.

Rules:
- Conventional Commits 1.0: type(scope): subject
- Types: feat, fix, docs, style, refactor, perf, test, build, ci, chore, revert
- Scope: the module or area changed, lowercase. Modules in this repo: drafts, guestdrafts, movies, users, administration, audit, communications, integrations, reporting, realtimeupdates, web, infra. Omit the scope when changes span several areas.
- Subject: imperative mood, lowercase, no trailing period, 72 characters or fewer.
- Body: only when the why is not obvious. Wrap at 72 characters. Explain why, not what.
- Mark breaking changes with ! after the scope and a BREAKING CHANGE: footer.
- No code fences, no preamble, no commentary.

Branch: $branch

Recent commit subjects (match their scope style):
$recent

Staged diff:
$diff
"@

    $model = if ($env:AI_COMMIT_MODEL) { $env:AI_COMMIT_MODEL } else { 'haiku' }
    $timeout = if ($env:AI_COMMIT_TIMEOUT) { [int]$env:AI_COMMIT_TIMEOUT } else { 60 }

    $job = Start-Job -ScriptBlock {
        param($p, $m)
        $all = $p | & claude -p --model $m 2>&1
        [pscustomobject]@{
            Code = $LASTEXITCODE
            Out  = @($all | Where-Object { $_ -isnot [System.Management.Automation.ErrorRecord] }) -join "`n"
            Err  = @($all | Where-Object { $_ -is [System.Management.Automation.ErrorRecord] } | ForEach-Object { "$_" }) -join "`n"
        }
    } -ArgumentList $prompt, $model

    if (-not (Wait-Job $job -Timeout $timeout)) {
        Stop-Job $job
        Remove-Job $job -Force
        Skip-Draft "claude took longer than $timeout seconds."
    }
    $result = Receive-Job $job
    Remove-Job $job -Force
    if ($result.Code -ne 0 -or -not $result.Out) {
        Skip-Draft "claude exited with code $($result.Code). $($result.Err) $($result.Out)"
    }
    $out = $result.Out

    $msg = $out.Trim()
    $msg = $msg -replace '(?s)^```[a-z]*\s*\n', '' -replace '\n```\s*$', ''
    $msg = $msg.Trim()

    # Reject anything that is not a valid Conventional Commit header.
    $header = '^(feat|fix|docs|style|refactor|perf|test|build|ci|chore|revert)(\([\w\-\./]+\))?!?: \S.*'
    if ($msg -notmatch $header) { Skip-Draft "reply was not a Conventional Commit: $msg" }

    $existing = [IO.File]::ReadAllText($MessageFile)
    $utf8 = New-Object System.Text.UTF8Encoding($false)
    [IO.File]::WriteAllText($MessageFile, $msg + "`n`n" + $existing, $utf8)
}
catch {
    Skip-Draft "$_"
}
exit 0
