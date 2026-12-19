#requires -Version 5.1
<#
  prepare-commit-msg hook body.
  Drafts a Conventional Commit message from the staged diff using Claude Code
  (`claude -p`) and writes it above git's comment block. The editor then opens
  so you can edit it. On any failure the hook exits 0 and leaves the message alone.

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

if ($env:SKIP_AI_COMMIT -eq '1') { exit 0 }
# -m/-F, merges, squashes, amends: leave alone.
if ($Source -in @('message', 'merge', 'squash', 'commit')) { exit 0 }
if (-not (Get-Command claude -ErrorAction SilentlyContinue)) { exit 0 }

try {
    $maxChars = 60000
    $diffArgs = @(
        'diff', '--cached', '--no-color', '--stat', '-p', '--',
        '.', ':(exclude)*.lock', ':(exclude)package-lock.json', ':(exclude)pnpm-lock.yaml'
    )
    $diff = (& git @diffArgs) -join "`n"
    if ([string]::IsNullOrWhiteSpace($diff)) { exit 0 }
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
        $p | & claude -p --model $m 2>$null
    } -ArgumentList $prompt, $model

    if (-not (Wait-Job $job -Timeout $timeout)) {
        Stop-Job $job
        Remove-Job $job -Force
        exit 0
    }
    $out = Receive-Job $job
    Remove-Job $job -Force
    if (-not $out) { exit 0 }

    $msg = ($out -join "`n").Trim()
    $msg = $msg -replace '(?s)^```[a-z]*\s*\n', '' -replace '\n```\s*$', ''
    $msg = $msg.Trim()

    # Reject anything that is not a valid Conventional Commit header.
    $header = '^(feat|fix|docs|style|refactor|perf|test|build|ci|chore|revert)(\([\w\-\./]+\))?!?: \S.*'
    if ($msg -notmatch $header) { exit 0 }

    $existing = [IO.File]::ReadAllText($MessageFile)
    $utf8 = New-Object System.Text.UTF8Encoding($false)
    [IO.File]::WriteAllText($MessageFile, $msg + "`n`n" + $existing, $utf8)
}
catch {
    exit 0
}
exit 0
