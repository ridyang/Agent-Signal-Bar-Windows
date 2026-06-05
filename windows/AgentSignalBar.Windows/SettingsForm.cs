using AgentSignalBar.Core;
using Microsoft.Win32;

namespace AgentSignalBar.Windows;

internal sealed class SettingsForm : Form
{
    private readonly SignalStateStore store;
    private readonly Action<bool> setFloatingSignalVisible;
    private readonly Label statusLabel = new();
    private readonly ListView sessionList = new();
    private readonly ComboBox backdropCombo = new();
    private SignalSnapshot snapshot;

    public SettingsForm(SignalStateStore store, SignalSnapshot snapshot, Action<bool> setFloatingSignalVisible)
    {
        this.store = store;
        this.snapshot = snapshot;
        this.setFloatingSignalVisible = setFloatingSignalVisible;
        Text = "Agent Signal Bar";
        MinimumSize = new Size(760, 560);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(246, 247, 249);
        ForeColor = Color.FromArgb(31, 41, 55);
        BuildUi();
        UpdateSnapshot(snapshot);
        ApplySavedBackdrop();
    }

    public void UpdateSnapshot(SignalSnapshot next)
    {
        snapshot = next;
        if (InvokeRequired)
        {
            BeginInvoke(() => UpdateSnapshot(next));
            return;
        }

        statusLabel.Text = $"当前状态: {AgentSignalParser.ToRawValue(snapshot.Aggregate)}    状态文件: {snapshot.StateFilePath}";
        sessionList.Items.Clear();
        foreach (var session in snapshot.Sessions)
        {
            sessionList.Items.Add(new ListViewItem([
                session.SessionId,
                session.Agent ?? "",
                AgentSignalParser.ToRawValue(session.Signal),
                session.LastEvent ?? "",
                session.UpdatedAt.LocalDateTime.ToString("yyyy-MM-dd HH:mm:ss")
            ]));
        }
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        ApplySavedBackdrop();
    }

    private void BuildUi()
    {
        var tabs = new TabControl
        {
            Dock = DockStyle.Fill,
            Padding = new Point(12, 6)
        };
        tabs.TabPages.Add(ActivityPage());
        tabs.TabPages.Add(GeneralPage());
        tabs.TabPages.Add(ConnectionsPage());
        tabs.TabPages.Add(AdvancedPage());
        tabs.TabPages.Add(AboutPage());
        Controls.Add(tabs);
    }

    private TabPage ActivityPage()
    {
        var page = new TabPage("活动");
        statusLabel.Dock = DockStyle.Top;
        statusLabel.Height = 44;
        statusLabel.Padding = new Padding(12);

        sessionList.Dock = DockStyle.Fill;
        sessionList.View = View.Details;
        sessionList.FullRowSelect = true;
        sessionList.Columns.Add("Session", 180);
        sessionList.Columns.Add("Agent", 120);
        sessionList.Columns.Add("Signal", 100);
        sessionList.Columns.Add("Event", 160);
        sessionList.Columns.Add("Updated", 150);

        page.Controls.Add(sessionList);
        page.Controls.Add(statusLabel);
        return page;
    }

    private TabPage GeneralPage()
    {
        var page = new TabPage("通用");
        var panel = StackPanel();
        var launchAtLogin = new CheckBox
        {
            Text = "开机启动",
            Checked = LaunchAtLoginManager.IsEnabled(),
            AutoSize = true
        };
        launchAtLogin.CheckedChanged += (_, _) => LaunchAtLoginManager.SetEnabled(launchAtLogin.Checked);
        panel.Controls.Add(launchAtLogin);
        var floatingSignal = new CheckBox
        {
            Text = "显示桌面悬浮灯",
            Checked = Properties.Settings.Default.ShowFloatingSignal,
            AutoSize = true,
            Margin = new Padding(0, 8, 0, 0)
        };
        floatingSignal.CheckedChanged += (_, _) => setFloatingSignalVisible(floatingSignal.Checked);
        panel.Controls.Add(floatingSignal);
        panel.Controls.Add(new Label { Text = "窗口效果", AutoSize = true, Margin = new Padding(0, 16, 0, 4) });
        backdropCombo.DropDownStyle = ComboBoxStyle.DropDownList;
        backdropCombo.Items.AddRange(["纯色", "Mica", "Acrylic"]);
        backdropCombo.SelectedIndexChanged += (_, _) =>
        {
            SaveBackdrop();
            ApplySavedBackdrop();
        };
        panel.Controls.Add(backdropCombo);
        page.Controls.Add(panel);
        return page;
    }

    private TabPage ConnectionsPage()
    {
        var page = new TabPage("连接");
        var panel = StackPanel();
        panel.Controls.Add(Button("安装/检查 Claude Code Hooks", () =>
        {
            var preview = HookConfigInstaller.InstallClaude(WindowsUserPaths.HomeDirectory(), WindowsCliLocator.FindAgentSignalCli());
            MessageBox.Show($"Claude Code hooks 已写入:\n{preview.Path}", "Agent Signal Bar");
        }));
        panel.Controls.Add(Button("安装/检查 Codex Hooks", () =>
        {
            var path = Path.Combine(WindowsUserPaths.HomeDirectory(), ".codex", "hooks.json");
            var preview = HookConfigInstaller.InstallCodex(path, WindowsCliLocator.FindAgentSignalCli());
            MessageBox.Show($"Codex hooks 已写入:\n{preview.Path}", "Agent Signal Bar");
        }));
        panel.Controls.Add(Button("打开状态文件目录", () =>
        {
            var directory = Path.GetDirectoryName(store.StateFilePath) ?? ".";
            Directory.CreateDirectory(directory);
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = directory, UseShellExecute = true });
        }));
        page.Controls.Add(panel);
        return page;
    }

    private TabPage AdvancedPage()
    {
        var page = new TabPage("高级");
        var panel = StackPanel();
        panel.Controls.Add(Button("清除提醒", () => UpdateSnapshot(store.ClearWarnings())));
        panel.Controls.Add(Button("重置为空闲", () => UpdateSnapshot(store.ClearSessions())));
        foreach (var testCase in ManualSignalTestCase.All)
        {
            panel.Controls.Add(Button(testCase.ButtonText, () => UpdateSnapshot(ApplyManualTestSignal(testCase))));
        }
        page.Controls.Add(panel);
        return page;
    }

    private SignalSnapshot ApplyManualTestSignal(ManualSignalTestCase testCase)
    {
        return testCase.Signal.DisplayState() is DisplayState.Ready or DisplayState.Paused
            ? store.SetManualSignal(testCase.Signal)
            : store.ApplySessionSignal(
                testCase.Signal,
                ManualSignalTestCase.SessionId,
                ManualSignalTestCase.Agent,
                ManualSignalTestCase.Event);
    }

    private TabPage AboutPage()
    {
        var page = new TabPage("关于");
        var label = new Label
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(18),
            Text = "Agent Signal Bar for Windows\n本地 AI Agent 的 Windows 托盘信号灯。\n\n支持 Claude Code / Codex hooks，本地状态文件和 Windows Mica/Acrylic 窗口效果。"
        };
        page.Controls.Add(label);
        return page;
    }

    private static FlowLayoutPanel StackPanel()
    {
        return new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Padding = new Padding(18),
            AutoScroll = true
        };
    }

    private static Button Button(string text, Action action)
    {
        var button = new Button
        {
            Text = text,
            Width = 220,
            Height = 34,
            Margin = new Padding(0, 0, 0, 10)
        };
        button.Click += (_, _) => action();
        return button;
    }

    private void ApplySavedBackdrop()
    {
        var mode = SavedBackdropMode();
        backdropCombo.SelectedIndex = mode switch
        {
            WindowsBackdropMode.Mica => 1,
            WindowsBackdropMode.Acrylic => 2,
            _ => 0
        };

        var applied = WindowsBackdrop.Apply(this, mode, darkMode: false);
        if (!applied || mode == WindowsBackdropMode.Solid)
        {
            BackColor = Color.FromArgb(246, 247, 249);
        }
        else
        {
            BackColor = Color.FromArgb(235, 240, 246);
        }
    }

    private WindowsBackdropMode SavedBackdropMode()
    {
        return Properties.Settings.Default.BackdropMode switch
        {
            "Mica" => WindowsBackdropMode.Mica,
            "Acrylic" => WindowsBackdropMode.Acrylic,
            _ => WindowsBackdropMode.Solid
        };
    }

    private void SaveBackdrop()
    {
        Properties.Settings.Default.BackdropMode = backdropCombo.SelectedIndex switch
        {
            1 => "Mica",
            2 => "Acrylic",
            _ => "Solid"
        };
        Properties.Settings.Default.Save();
    }
}

internal static class LaunchAtLoginManager
{
    private const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string ValueName = "AgentSignalBar";

    public static bool IsEnabled()
    {
        using var key = Registry.CurrentUser.OpenSubKey(RunKeyPath, writable: false);
        return key?.GetValue(ValueName) is string value && value.Contains(Application.ExecutablePath, StringComparison.OrdinalIgnoreCase);
    }

    public static void SetEnabled(bool enabled)
    {
        using var key = Registry.CurrentUser.OpenSubKey(RunKeyPath, writable: true)
            ?? Registry.CurrentUser.CreateSubKey(RunKeyPath, writable: true);
        if (enabled)
        {
            key.SetValue(ValueName, $"\"{Application.ExecutablePath}\"");
        }
        else
        {
            key.DeleteValue(ValueName, throwOnMissingValue: false);
        }
    }
}
