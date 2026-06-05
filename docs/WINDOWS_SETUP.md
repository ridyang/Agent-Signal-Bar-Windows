# Windows Setup

Agent Signal Bar for Windows is implemented as a native C# WinForms tray app.
It keeps the same local-first state schema and hook semantics as the macOS app.

## Build

Install .NET 8 SDK, then run:

```powershell
dotnet build windows\AgentSignalBar.WindowsPort.sln
```

From this checkout, the local SDK installed by Codex can also be used:

```powershell
.\.dotnet\dotnet.exe build windows\AgentSignalBar.WindowsPort.sln
```

## Run CLI

```powershell
.\scripts\agent-signal.cmd working --session demo --agent script --event Started --json
.\scripts\agent-signal.cmd status --json
```

Default state file:

```text
%LOCALAPPDATA%\AgentSignalBar\status.json
```

Overrides are compatible with macOS:

```powershell
$env:AGENT_SIGNAL_LIGHT_STATE_FILE = "C:\path\to\status.json"
$env:AGENT_SIGNAL_LIGHT_STATE_DIR = "C:\path\to\dir"
$env:SIGNAL_LIGHT_STATE_DIR = "C:\path\to\dir"
```

## Claude Code Hooks

The Windows CLI can merge hook blocks into:

```text
%USERPROFILE%\.claude\settings.json
```

The WinForms app exposes this from `连接 > 安装 Claude Code Hooks`.
The hook command calls `agent-signal.exe claude-hook` and reads Claude Code JSON
from stdin.

Preview and install from PowerShell:

```powershell
.\scripts\agent-signal.cmd install-hooks --target claude --dry-run
.\scripts\agent-signal.cmd install-hooks --target claude
```

## Codex Hooks

User-level Codex hooks are written to:

```text
%USERPROFILE%\.codex\hooks.json
```

Project-level Codex hooks are written to:

```text
<project>\.codex\hooks.json
```

Preview before writing:

```powershell
.\scripts\agent-signal.cmd install-hooks --target codex --codex-scope user --dry-run
.\scripts\agent-signal.cmd install-hooks --target codex --codex-scope project --project-root . --dry-run
```

Apply the user-level config:

```powershell
.\scripts\agent-signal.cmd install-hooks --target codex --codex-scope user
```

Each install creates a timestamped `.bak-YYYYMMddHHmmss` backup when the target
JSON file already exists.

## Visual Effects

The settings window supports:

- `纯色`
- `Mica`
- `Acrylic`

Windows 11 uses the native DWM backdrop when available. Unsupported systems
fall back to a solid window color.
