# PreToolUse hook: stops Claude from changing existing test files under Tests/.
# Existing = tracked by git. New, untracked test files can still be written,
# so Claude can add tests without rewriting the ones that check its work.
# Exit code 2 blocks the tool call and sends stderr back to Claude.

$BlockExitCode = 2
$AllowExitCode = 0
$TestsFolderName = 'Tests'
$FileTools = @('Edit', 'Write', 'MultiEdit', 'NotebookEdit')
$ShellTools = @('Bash', 'PowerShell')
$FileBlockedMessage = 'Blocked: existing test files under Tests/ are protected and must not be changed. Add new tests in a new file instead.'
$ShellBlockedMessage = 'Blocked: shell commands that change files under Tests/ are not allowed. Use the Write tool to add a new test file instead.'

$TestsPathPattern = '(?i)(^|[\s"''=/\\])Tests[/\\]'
$ShellWritePatterns = @(
    '(?i)(^|[\s;|&(])(rm|rmdir|del|erase|rd|mv|move|cp|copy|ren|tee|truncate|touch|mkdir)(\s|$)',
    '(?i)\b(Remove-Item|Move-Item|Copy-Item|Rename-Item|New-Item|Set-Content|Add-Content|Out-File|Clear-Content)\b',
    '(?i)\bsed\s+(-\w*\s+)*-i',
    '(?i)\bgit\s+(checkout|restore|rm|mv|reset|clean|stash|apply)\b',
    '(?i)>{1,2}\s*["'']?[^\s"'';|&]*Tests[/\\]'
)

function Get-ProjectDirectory {
    if ($env:CLAUDE_PROJECT_DIR) { return $env:CLAUDE_PROJECT_DIR }
    return (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path
}

function Get-FullPath([string]$path, [string]$projectDirectory) {
    if ([System.IO.Path]::IsPathRooted($path)) { return [System.IO.Path]::GetFullPath($path) }
    return [System.IO.Path]::GetFullPath((Join-Path $projectDirectory $path))
}

function Test-IsUnderTests([string]$fullPath, [string]$projectDirectory) {
    $testsDirectory = [System.IO.Path]::GetFullPath((Join-Path $projectDirectory $TestsFolderName)).TrimEnd('\') + '\'
    return $fullPath.StartsWith($testsDirectory, [System.StringComparison]::OrdinalIgnoreCase)
}

function Test-IsTrackedByGit([string]$fullPath, [string]$projectDirectory) {
    # Windows paths are case-insensitive but git is not, so match with the icase pathspec.
    $projectRoot = [System.IO.Path]::GetFullPath($projectDirectory).TrimEnd('\') + '\'
    $relativePath = $fullPath.Substring($projectRoot.Length).Replace('\', '/')
    $trackedFiles = git -C $projectDirectory ls-files -- ":(icase,literal)$relativePath" 2>$null
    return [bool]$trackedFiles
}

function Test-IsShellWriteToTests([string]$command) {
    if ($command -notmatch $TestsPathPattern) { return $false }
    foreach ($pattern in $ShellWritePatterns) {
        if ($command -match $pattern) { return $true }
    }
    return $false
}

function Stop-ToolCall([string]$message) {
    [Console]::Error.WriteLine($message)
    exit $BlockExitCode
}

[Console]::InputEncoding = [System.Text.Encoding]::UTF8
try {
    $hookInput = [Console]::In.ReadToEnd() | ConvertFrom-Json
}
catch [System.ArgumentException] {
    # Unreadable input: let the tool call through rather than break every tool.
    exit $AllowExitCode
}

$toolName = $hookInput.tool_name
$toolInput = $hookInput.tool_input
$projectDirectory = Get-ProjectDirectory

if ($FileTools -contains $toolName) {
    $path = if ($toolInput.file_path) { $toolInput.file_path } else { $toolInput.notebook_path }
    if (-not $path) { exit $AllowExitCode }

    $fullPath = Get-FullPath $path $projectDirectory
    if (-not (Test-IsUnderTests $fullPath $projectDirectory)) { exit $AllowExitCode }
    if (Test-IsTrackedByGit $fullPath $projectDirectory) { Stop-ToolCall $FileBlockedMessage }
    exit $AllowExitCode
}

if ($ShellTools -contains $toolName) {
    if (Test-IsShellWriteToTests $toolInput.command) { Stop-ToolCall $ShellBlockedMessage }
}

exit $AllowExitCode
