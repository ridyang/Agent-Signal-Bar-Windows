namespace AgentSignalBar.Core;

public sealed record FloatingSignalText(
    string AgentName,
    string StatusText,
    string DetailText,
    string Emoticon)
{
    public static FloatingSignalText Resolve(SignalSnapshot snapshot)
    {
        var identity = AgentIdentityBadge.Resolve(snapshot);
        var agentName = identity switch
        {
            AgentIdentity.Codex => "Codex",
            AgentIdentity.ClaudeCode => "Claude Code",
            _ => "Agent"
        };

        var displayState = snapshot.Aggregate.DisplayState();
        var (status, detail, emoticon) = displayState switch
        {
            DisplayState.Ready => ("空闲", "没有需要处理的事", "(^-^)"),
            DisplayState.Active => ("工作中", "正在读写、运行工具或测试", "(^_^)"),
            DisplayState.Completed => ("已完成", "任务完成，稍后回到空闲", "(￣▽￣)"),
            DisplayState.NeedsReview => ("需要查看", "有提醒，方便时看一下", "(・_・)"),
            DisplayState.Permission => ("等待授权", "需要你现在处理", "(・_・;)"),
            DisplayState.Blocked => ("已阻塞", "遇到错误或无法继续", "(>_<)"),
            DisplayState.Stale => ("状态不可信", "状态文件过期或损坏", "(?_?)"),
            DisplayState.Paused => ("已暂停", "监控暂时关闭", "(-_-)"),
            _ => ("空闲", "没有需要处理的事", "(^-^)")
        };

        return new FloatingSignalText(agentName, status, detail, emoticon);
    }
}
