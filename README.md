<h1 align="center">Agent Signal Bar</h1>

<p align="center">
  <a href="README.md">English</a> | <a href="README.zh-CN.md">简体中文</a>
</p>

<p align="center">
  <strong>Local red/yellow/green status lights for AI agents on macOS and Windows.</strong>
</p>

<p align="center">
  Local-first · Codex Desktop monitoring · Claude Code hooks · Windows tray port · Desktop switch · Diagnostics
</p>

<p align="center">
  <a href="https://github.com/guan-ops/Agent-Signal-Bar/releases/latest"><img src="https://img.shields.io/github/v/release/guan-ops/Agent-Signal-Bar?label=release&color=111827" alt="Latest release"></a>
  <img src="https://img.shields.io/badge/macOS-14%2B-111827.svg" alt="macOS 14+">
  <img src="https://img.shields.io/badge/Windows-10%2F11-2563eb.svg" alt="Windows 10/11">
  <img src="https://img.shields.io/badge/Swift-6.0-F05138.svg" alt="Swift 6.0">
  <img src="https://img.shields.io/badge/.NET-8.0-512bd4.svg" alt=".NET 8">
  <a href="LICENSE"><img src="https://img.shields.io/badge/license-MIT-635bff.svg" alt="License: MIT"></a>
  <a href="https://agentsignalbar.app"><img src="https://img.shields.io/badge/site-agentsignalbar.app-14b8a6.svg" alt="Website: agentsignalbar.app"></a>
</p>

<p align="center">
  <a href="https://agentsignalbar.app">
    <img src="docs/assets/readme-hero-en.svg?v=20260603-2320" alt="Agent Signal Bar website hero preview" width="100%">
  </a>
</p>

## What It Does

Agent Signal Bar is a local-first menu bar/tray app that shows what your local AI agents are doing with three familiar signal lights: red, yellow, and green. You can glance at the screen and know whether Codex, Claude Code, or a local script is idle, thinking, working, done, waiting for permission, or blocked.

It does not require a cloud service. Agent state is written to a local JSON file, and integrations run through local hooks, local Codex session logs, or the bundled CLI.

## Original Author And Credits

This project was originally created by **XiongYang Guan / Hemi Guan** ([guan-ops](https://github.com/guan-ops)). The original macOS app, Swift package structure, release workflow, visual assets, and MIT license attribution belong to the original author.

Recent work in this branch adds and documents the Windows C# WinForms tray port, Windows CLI support, hook diagnostics, status self-tests, and the desktop red-light switch. The original author remains explicitly credited in the [MIT License](LICENSE).

## Screenshots

<table width="100%">
  <tr>
    <td align="center" width="18%"><strong>Layout</strong></td>
    <td align="center" width="41%"><strong>Minimal Dots</strong></td>
    <td align="center" width="41%"><strong>Classic Lamp</strong></td>
  </tr>
  <tr>
    <td align="center"><strong>Horizontal</strong></td>
    <td align="center"><img src="docs/assets/status-bar-minimal-dots.gif" alt="Minimal Dots horizontal animated status bar preview" width="100%"></td>
    <td align="center"><img src="docs/assets/status-bar-classic-lamp.gif" alt="Classic Lamp horizontal animated status bar preview" width="100%"></td>
  </tr>
  <tr>
    <td align="center"><strong>Vertical</strong></td>
    <td align="center"><img src="docs/assets/status-bar-minimal-dots-vertical.gif" alt="Minimal Dots vertical animated status bar preview" width="100%"></td>
    <td align="center"><img src="docs/assets/status-bar-classic-lamp-vertical.gif" alt="Classic Lamp vertical animated status bar preview" width="100%"></td>
  </tr>
</table>

<table>
  <tr>
    <td align="center"><strong>Detailed Panel</strong></td>
    <td align="center"><strong>Simple Menu</strong></td>
  </tr>
  <tr>
    <td><img src="docs/assets/menu-bar-panel-detailed-en.png" alt="Detailed menu bar panel" width="390"></td>
    <td><img src="docs/assets/menu-bar-panel-simple-en.png" alt="Simple native menu bar panel" width="390"></td>
  </tr>
</table>

## Features

- macOS menu bar signal light and native Windows tray signal light.
- Codex Desktop monitoring from local session logs, with no manual hooks required for normal Codex Desktop use.
- Optional Codex hooks, Claude Code hooks, and generic JSON hook input.
- Multi-session aggregation so permission, failure, and blocked states are not overwritten by normal working states.
- Local CLI for scripts, automation, custom agents, hook installation, and status reads.
- Windows diagnostics page for hook health, state file readability, and Codex log visibility.
- Windows one-click status self-test covering idle, thinking, working, done, attention, permission, blocked, stale, and paused states.
- Windows desktop switch shortcut: double-click to start Agent Signal Bar if it is stopped, or close it if it is running.
- Customizable light effects, visual styles, themes, launch at login, and Windows Mica/Acrylic settings-window backdrop.
- Multilingual UI with English and Simplified Chinese README files.

## Download And Run

### macOS

For normal use, download the app from [GitHub Releases](https://github.com/guan-ops/Agent-Signal-Bar/releases/latest), not from the green `Code` button. The `Code > Download ZIP` file is source code and does not contain a ready-to-open app installer.

1. Open the [latest release](https://github.com/guan-ops/Agent-Signal-Bar/releases/latest).
2. Download `AgentSignalBar.dmg`.
3. Open the DMG and drag `AgentSignalLight.app` to `Applications`.
4. Open Agent Signal Bar from `Applications`.

If macOS blocks the first launch because the build is not notarized yet, right-click the app and choose `Open`, or use `System Settings > Privacy & Security > Open Anyway`.

Developers can also build and run from source:

```bash
./script/build_and_run.sh
```

### Windows

The Windows port is a native C# WinForms tray app. Build it with .NET 8:

```powershell
dotnet build windows\AgentSignalBar.WindowsPort.sln
```

Run the tray app:

```powershell
dotnet run --project windows\AgentSignalBar.Windows
```

Read the current state:

```powershell
dotnet run --project windows\AgentSignalBar.Cli -- status --json
```

Create the desktop red-light switch:

```powershell
dotnet run --project windows\AgentSignalBar.Cli -- install-desktop-switch
```

The switch creates `红绿灯开关.lnk` on the Windows desktop. Double-clicking it toggles the tray app on or off. See [Windows setup](docs/WINDOWS_SETUP.md) for details.

## Signal Language

| Agent state | Default effect | Meaning |
| --- | --- | --- |
| Idle `idle` | steady green | Nothing needs attention |
| Thinking `thinking` | fast green flash | The agent is reasoning about the task |
| Working `working` | slow green flash | The agent is editing files, running tools, or testing |
| Step done `tool_done` | slow green flash | One step finished and the workflow may continue |
| Done `done` | steady green | The task is complete and will return to idle shortly |
| Attention `attention` / `notification` | flashing yellow | Check when convenient |
| Permission `permission` / `permission_request` | flashing red | Approval is needed now |
| Blocked `blocked` / `failure` / `error` | fast flashing red | Immediate action is needed |
| Stale `stale` | gray/yellow warning | The state file is old, damaged, or untrusted |
| Off `off` / `pause` | all lights off or static gray | Monitoring is paused |

When multiple agents or sessions are active, the highest-priority state wins:

```text
paused > blocked > permission > needs_review > stale > active > completed > ready
```

Red states are never overwritten by normal work. Yellow attention states are also protected from newer working events. `done` is visible for a short time, then returns to idle.

## CLI

Install the macOS CLI wrapper:

```bash
./script/install_cli.sh
```

Update state:

```bash
./scripts/agent-signal idle
./scripts/agent-signal thinking --session codex-main --agent codex
./scripts/agent-signal working --session codex-main --agent codex --event PreToolUse
./scripts/agent-signal permission --session claude-main --agent claude-code --event PermissionRequest
./scripts/agent-signal blocked --session job-1 --agent script --event Failed
./scripts/agent-signal done --session codex-main --agent codex --event Stop
```

Read state:

```bash
./scripts/agent-signal status
./scripts/agent-signal status --json
```

Clear warnings and reset:

```bash
./scripts/agent-signal clear-warning
./scripts/agent-signal reset
```

Windows CLI examples:

```powershell
dotnet run --project windows\AgentSignalBar.Cli -- install-hooks --dry-run --json
dotnet run --project windows\AgentSignalBar.Cli -- install-desktop-switch
dotnet run --project windows\AgentSignalBar.Cli -- desktop-switch
```

## Agent Integration

Codex Desktop can work without manually installing hooks. Keep Codex monitoring enabled and Agent Signal Bar will read local Codex session logs to detect thinking, working, step-done, and done states. Hooks are still useful for Codex CLI/TUI, Codex IDE compatibility, project-scoped automation, Claude Code, and other local agents that report events directly.

Install hooks when you need CLI/IDE or Claude Code integration:

```bash
./script/install_hooks.py --target all --codex-scope project --dry-run
./script/install_hooks.py --target all --codex-scope project --install
```

Generic JSON input:

```bash
echo '{"event":"AgentStarted","agent":"local-script","session_id":"local-main"}' \
  | ./scripts/generic-agent-signal-hook

echo '{"event":"ApprovalRequired","agent":"local-script","session_id":"local-main"}' \
  | ./scripts/generic-agent-signal-hook
```

## State File

Default state paths:

```text
macOS/Linux: /tmp/agent-signal/status.json
Windows:     %LOCALAPPDATA%\AgentSignalBar\status.json
```

Example:

```json
{
  "schema_version": 1,
  "aggregate": "working",
  "updated_at": "2026-05-28T03:45:00Z",
  "sessions": {
    "codex-main": {
      "agent": "codex",
      "signal": "working",
      "last_event": "PreToolUse",
      "updated_at": "2026-05-28T03:45:00Z"
    }
  },
  "events": [
    {
      "id": "D4204E0A-5B5D-4DFB-A3BC-643E6C7C6F8F",
      "session_id": "codex-main",
      "agent": "codex",
      "signal": "working",
      "event": "PreToolUse",
      "updated_at": "2026-05-28T03:45:00Z"
    }
  ]
}
```

Environment variables:

```bash
export AGENT_SIGNAL_LIGHT_STATE_FILE=/path/to/status.json
export AGENT_SIGNAL_LIGHT_STATE_DIR=/tmp/agent-signal
export AGENT_SIGNAL_LIGHT_EVENT_LIMIT=50
export AGENT_SIGNAL_LIGHT_COMPLETED_TTL_SECONDS=90
export SIGNAL_LIGHT_SESSION_TTL_SECONDS=1800
```

## Development

Run macOS checks:

```bash
./script/build_and_run.sh --verify
./script/doctor.sh --full
```

Run Windows checks:

```powershell
.\.dotnet\dotnet.exe run --project windows\AgentSignalBar.Tests\AgentSignalBar.Tests.csproj
.\.dotnet\dotnet.exe build windows\AgentSignalBar.WindowsPort.sln --no-restore
```

Project layout:

```text
Sources/
  AgentSignalLight/        macOS app, menu bar, settings window
  AgentSignalLightCore/    state model, aggregation, hook mapping
  AgentSignalLightUI/      signal rendering and icon geometry
  AgentSignalCLI/          macOS agent-signal CLI
windows/                   C# WinForms tray app, Windows CLI, hook installer, tests
scripts/                   CLI wrappers and hook wrappers
script/                    build, install, diagnostics, packaging scripts
docs/                      integration docs, state schema, release checklist
Tests/                     Swift tests
```

## Documentation

- [Signal language](docs/LAMP_LANGUAGE.md)
- [State schema](docs/STATE_SCHEMA.md)
- [Codex setup](docs/CODEX_SETUP.md)
- [Claude Code setup](docs/CLAUDE_CODE_SETUP.md)
- [Local script setup](docs/LOCAL_SCRIPT_SETUP.md)
- [Windows setup](docs/WINDOWS_SETUP.md)
- [GitHub release management](docs/GITHUB_RELEASES.md)
- [Release checklist](docs/RELEASE_CHECKLIST.md)
- [Changelog](CHANGELOG.md)

## License

[MIT](LICENSE) © 2026 XiongYang Guan ([guan-ops](https://github.com/guan-ops)).
