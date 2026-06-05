<h1 align="center">Agent Signal Bar</h1>

<p align="center">
  <a href="README.md">English</a> | <a href="README.zh-CN.md">简体中文</a>
</p>

<p align="center">
  <strong>给本地 AI Agent 用的红 / 黄 / 绿状态信号灯，支持 macOS 和 Windows。</strong>
</p>

<p align="center">
  本地优先 · Codex Desktop 监控 · Claude Code Hook · Windows 托盘版 · 桌面开关 · 诊断自测
</p>

<p align="center">
  <a href="https://github.com/guan-ops/Agent-Signal-Bar/releases/latest"><img src="https://img.shields.io/github/v/release/guan-ops/Agent-Signal-Bar?label=release&color=111827" alt="最新版本"></a>
  <img src="https://img.shields.io/badge/macOS-14%2B-111827.svg" alt="macOS 14+">
  <img src="https://img.shields.io/badge/Windows-10%2F11-2563eb.svg" alt="Windows 10/11">
  <img src="https://img.shields.io/badge/Swift-6.0-F05138.svg" alt="Swift 6.0">
  <img src="https://img.shields.io/badge/.NET-8.0-512bd4.svg" alt=".NET 8">
  <a href="LICENSE"><img src="https://img.shields.io/badge/license-MIT-635bff.svg" alt="MIT 许可证"></a>
  <a href="https://agentsignalbar.app"><img src="https://img.shields.io/badge/site-agentsignalbar.app-14b8a6.svg" alt="官网：agentsignalbar.app"></a>
</p>

<p align="center">
  <a href="https://agentsignalbar.app">
    <img src="docs/assets/readme-hero-zh-CN.svg?v=20260603-2320" alt="Agent Signal Bar 官网横幅预览图" width="100%">
  </a>
</p>

## 这是什么

Agent Signal Bar 是一个本地优先的 macOS 状态栏 / Windows 托盘应用，用红、黄、绿三颗信号灯显示本机 AI Agent 的运行状态。你不用切回终端或编辑器，也能快速知道 Codex、Claude Code 或本地脚本现在是空闲、思考中、工作中、已完成、等待授权，还是已经阻塞。

它不需要云服务。状态写入本地 JSON 文件，接入方式来自本地 Hook、本地 Codex session 日志，或随项目提供的 CLI。

## 原作者与致谢

本项目最初由 **XiongYang Guan / Hemi Guan**（[guan-ops](https://github.com/guan-ops)）创建。原始 macOS 应用、Swift 包结构、发布流程、视觉资产以及 MIT 许可证署名均来自原作者。

当前分支在此基础上补充并整理了 Windows C# WinForms 托盘版、Windows CLI、Hook 诊断、状态自测和桌面红绿灯开关。原作者署名会继续保留在 [MIT 许可证](LICENSE) 中。

## 截图

<table width="100%">
  <tr>
    <td align="center" width="18%"><strong>布局</strong></td>
    <td align="center" width="41%"><strong>极简圆点</strong></td>
    <td align="center" width="41%"><strong>经典灯牌</strong></td>
  </tr>
  <tr>
    <td align="center"><strong>横向</strong></td>
    <td align="center"><img src="docs/assets/status-bar-minimal-dots.gif" alt="极简圆点横向动态状态栏预览" width="100%"></td>
    <td align="center"><img src="docs/assets/status-bar-classic-lamp.gif" alt="经典灯牌横向动态状态栏预览" width="100%"></td>
  </tr>
  <tr>
    <td align="center"><strong>竖向</strong></td>
    <td align="center"><img src="docs/assets/status-bar-minimal-dots-vertical.gif" alt="极简圆点竖向动态状态栏预览" width="100%"></td>
    <td align="center"><img src="docs/assets/status-bar-classic-lamp-vertical.gif" alt="经典灯牌竖向动态状态栏预览" width="100%"></td>
  </tr>
</table>

<table>
  <tr>
    <td align="center"><strong>详细面板</strong></td>
    <td align="center"><strong>简约菜单</strong></td>
  </tr>
  <tr>
    <td><img src="docs/assets/menu-bar-panel-detailed-zh-CN.png" alt="详细状态栏面板" width="390"></td>
    <td><img src="docs/assets/menu-bar-panel-simple-zh-CN.png" alt="简约原生风格菜单" width="390"></td>
  </tr>
</table>

## 主要功能

- macOS 状态栏信号灯和 Windows 原生托盘信号灯。
- 读取本地 Codex session 日志监控 Codex Desktop，普通 Codex Desktop 使用无需手动安装 Hook。
- 支持可选 Codex Hook、Claude Code Hook 和通用 JSON Hook 输入。
- 支持多 session 聚合，授权、失败和阻塞状态不会被普通工作状态覆盖。
- 提供本地 CLI，可用于脚本、自动化、自定义 Agent、Hook 安装和状态读取。
- Windows 诊断页可检查 Hook 健康状态、状态文件可读性和 Codex 日志可见性。
- Windows 一键状态自测覆盖空闲、思考、工作、完成、提醒、授权、阻塞、过期和暂停。
- Windows 桌面红绿灯开关：双击即可启动已关闭的托盘程序，或关闭正在运行的托盘程序。
- 支持灯效、外观、主题、开机自启动和 Windows Mica/Acrylic 设置窗口效果。
- README 提供英文和简体中文版本，并在顶部相互引用。

## 下载和运行

### macOS

普通用户请从 [GitHub Releases](https://github.com/guan-ops/Agent-Signal-Bar/releases/latest) 下载 App，不要点绿色的 `Code` 按钮。`Code > Download ZIP` 下载的是源码包，里面不会直接出现可双击打开的 App 安装包。

1. 打开 [最新 Release](https://github.com/guan-ops/Agent-Signal-Bar/releases/latest)。
2. 下载 `AgentSignalBar.dmg`。
3. 打开 DMG，把 `AgentSignalLight.app` 拖到 `Applications`。
4. 从 `Applications` 打开 Agent Signal Bar。

如果 macOS 首次打开时提示无法验证开发者，这是因为当前包还没有公证。可以右键 App 选择 `打开`，或到 `系统设置 > 隐私与安全性 > 仍要打开`。

开发者也可以从源码构建运行：

```bash
./script/build_and_run.sh
```

### Windows

Windows 版是原生 C# WinForms 托盘应用。需要 .NET 8：

```powershell
dotnet build windows\AgentSignalBar.WindowsPort.sln
```

运行托盘程序：

```powershell
dotnet run --project windows\AgentSignalBar.Windows
```

读取当前状态：

```powershell
dotnet run --project windows\AgentSignalBar.Cli -- status --json
```

创建桌面红绿灯开关：

```powershell
dotnet run --project windows\AgentSignalBar.Cli -- install-desktop-switch
```

该命令会在 Windows 桌面创建 `红绿灯开关.lnk`。双击它可以启动或关闭托盘程序。详见 [Windows 设置](docs/WINDOWS_SETUP.md)。

## 灯语

| Agent 状态 | 默认灯效 | 含义 |
| --- | --- | --- |
| 空闲 `idle` | 绿灯常亮 | 没事，不用处理 |
| 思考中 `thinking` | 绿灯快闪 | Agent 正在理解任务 |
| 工作中 `working` | 绿灯慢闪 | 正在读写文件、运行工具或测试 |
| 步骤完成 `tool_done` | 绿灯慢闪 | 一个步骤完成，工作流仍可能继续 |
| 已完成 `done` | 绿灯常亮 | 任务完成，稍后自动回到空闲 |
| 需要查看 `attention` / `notification` | 黄灯闪烁 | 有空看一下 |
| 等待授权 `permission` / `permission_request` | 红灯闪烁 | 需要立即批准 |
| 阻塞或失败 `blocked` / `failure` / `error` | 红灯快速闪烁 | 需要立即处理 |
| 状态不可信 `stale` | 灰黄提示 | 状态文件过期、损坏或无法确认 |
| 关闭 `off` / `pause` | 灯全灭或灰色静止 | 暂停监控 |

当多个 Agent 或多个 session 同时存在时，只显示当前最高优先级状态：

```text
paused > blocked > permission > needs_review > stale > active > completed > ready
```

红灯状态不会被普通工作状态覆盖；黄色提醒也不会被新的执行状态冲掉。`done` 会短暂停留，然后自动回到空闲。

## CLI 用法

安装 macOS CLI wrapper：

```bash
./script/install_cli.sh
```

写入状态：

```bash
./scripts/agent-signal idle
./scripts/agent-signal thinking --session codex-main --agent codex
./scripts/agent-signal working --session codex-main --agent codex --event PreToolUse
./scripts/agent-signal permission --session claude-main --agent claude-code --event PermissionRequest
./scripts/agent-signal blocked --session job-1 --agent script --event Failed
./scripts/agent-signal done --session codex-main --agent codex --event Stop
```

读取状态：

```bash
./scripts/agent-signal status
./scripts/agent-signal status --json
```

清除提醒和重置：

```bash
./scripts/agent-signal clear-warning
./scripts/agent-signal reset
```

Windows CLI 示例：

```powershell
dotnet run --project windows\AgentSignalBar.Cli -- install-hooks --dry-run --json
dotnet run --project windows\AgentSignalBar.Cli -- install-desktop-switch
dotnet run --project windows\AgentSignalBar.Cli -- desktop-switch
```

## 接入 Agent

Codex Desktop 不需要手动安装 Hook 也可以使用。保持 Codex 监控开启后，Agent Signal Bar 会读取本机 Codex session 日志，自动识别思考中、工作中、步骤完成和完成状态。Hook 仍适合 Codex CLI/TUI、Codex IDE 兼容、项目级自动化、Claude Code，以及其他会直接上报事件的本地 Agent。

需要 CLI/IDE 或 Claude Code 接入时，可以安装 Hook：

```bash
./script/install_hooks.py --target all --codex-scope project --dry-run
./script/install_hooks.py --target all --codex-scope project --install
```

通用 JSON 输入：

```bash
echo '{"event":"AgentStarted","agent":"local-script","session_id":"local-main"}' \
  | ./scripts/generic-agent-signal-hook

echo '{"event":"ApprovalRequired","agent":"local-script","session_id":"local-main"}' \
  | ./scripts/generic-agent-signal-hook
```

## 状态文件

默认状态文件路径：

```text
macOS/Linux: /tmp/agent-signal/status.json
Windows:     %LOCALAPPDATA%\AgentSignalBar\status.json
```

示例：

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

可用环境变量：

```bash
export AGENT_SIGNAL_LIGHT_STATE_FILE=/path/to/status.json
export AGENT_SIGNAL_LIGHT_STATE_DIR=/tmp/agent-signal
export AGENT_SIGNAL_LIGHT_EVENT_LIMIT=50
export AGENT_SIGNAL_LIGHT_COMPLETED_TTL_SECONDS=90
export SIGNAL_LIGHT_SESSION_TTL_SECONDS=1800
```

## 开发

运行 macOS 检查：

```bash
./script/build_and_run.sh --verify
./script/doctor.sh --full
```

运行 Windows 检查：

```powershell
.\.dotnet\dotnet.exe run --project windows\AgentSignalBar.Tests\AgentSignalBar.Tests.csproj
.\.dotnet\dotnet.exe build windows\AgentSignalBar.WindowsPort.sln --no-restore
```

项目结构：

```text
Sources/
  AgentSignalLight/        macOS App、状态栏、设置窗口
  AgentSignalLightCore/    状态模型、聚合逻辑、Hook 映射
  AgentSignalLightUI/      红绿灯渲染和图标几何
  AgentSignalCLI/          macOS agent-signal CLI
windows/                   C# WinForms 托盘 App、Windows CLI、Hook 安装器、测试
scripts/                   CLI wrapper 和 Hook wrapper
script/                    构建、安装、诊断、打包脚本
docs/                      接入文档、状态文件 schema、发布检查清单
Tests/                     Swift 测试
```

## 文档

- [灯语说明](docs/LAMP_LANGUAGE.md)
- [状态文件 schema](docs/STATE_SCHEMA.md)
- [Codex 接入](docs/CODEX_SETUP.md)
- [Claude Code 接入](docs/CLAUDE_CODE_SETUP.md)
- [本地脚本接入](docs/LOCAL_SCRIPT_SETUP.md)
- [Windows 设置](docs/WINDOWS_SETUP.md)
- [GitHub 发布管理](docs/GITHUB_RELEASES.md)
- [发布检查清单](docs/RELEASE_CHECKLIST.md)
- [更新日志](CHANGELOG.md)

## 许可证

[MIT](LICENSE) © 2026 XiongYang Guan（[guan-ops](https://github.com/guan-ops)）。
