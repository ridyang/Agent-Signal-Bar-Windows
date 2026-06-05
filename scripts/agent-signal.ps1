param(
    [Parameter(ValueFromRemainingArguments = $true)]
    [string[]] $AgentSignalArgs
)

$ErrorActionPreference = 'Stop'
$RootDir = Resolve-Path (Join-Path $PSScriptRoot '..')
$ReleaseBin = Join-Path $RootDir 'dist/bin/agent-signal.exe'
$DebugBin = Join-Path $RootDir 'windows/AgentSignalBar.Cli/bin/Debug/net8.0/agent-signal.exe'
$DebugBinLegacy = Join-Path $RootDir 'windows/AgentSignalBar.Cli/bin/Debug/net8.0/AgentSignalBar.Cli.exe'
$LocalDotnet = Join-Path $RootDir '.dotnet/dotnet.exe'
$CliProject = Join-Path $RootDir 'windows/AgentSignalBar.Cli/AgentSignalBar.Cli.csproj'

if ($env:AGENT_SIGNAL_BIN -and (Test-Path -LiteralPath $env:AGENT_SIGNAL_BIN)) {
    & $env:AGENT_SIGNAL_BIN @AgentSignalArgs
    exit $LASTEXITCODE
}

if (Test-Path -LiteralPath $ReleaseBin) {
    & $ReleaseBin @AgentSignalArgs
    exit $LASTEXITCODE
}

if (Test-Path -LiteralPath $DebugBin) {
    & $DebugBin @AgentSignalArgs
    exit $LASTEXITCODE
}

if (Test-Path -LiteralPath $DebugBinLegacy) {
    & $DebugBinLegacy @AgentSignalArgs
    exit $LASTEXITCODE
}

if (Test-Path -LiteralPath $LocalDotnet) {
    & $LocalDotnet run --project $CliProject -- @AgentSignalArgs
    exit $LASTEXITCODE
}

& dotnet run --project $CliProject -- @AgentSignalArgs
exit $LASTEXITCODE
