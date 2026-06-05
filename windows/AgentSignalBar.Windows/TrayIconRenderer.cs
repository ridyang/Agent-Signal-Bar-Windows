using AgentSignalBar.Core;

namespace AgentSignalBar.Windows;

internal static class TrayIconRenderer
{
    public static Icon Render(AgentSignal signal, int tick)
    {
        using var bitmap = new Bitmap(64, 64);
        using var graphics = Graphics.FromImage(bitmap);
        graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        graphics.Clear(Color.Transparent);

        var colors = Intensities(signal, tick);
        DrawLamp(graphics, new Rectangle(8, 20, 14, 24), Color.FromArgb(255, 92, 86), colors.Red);
        DrawLamp(graphics, new Rectangle(25, 20, 14, 24), Color.FromArgb(255, 204, 64), colors.Yellow);
        DrawLamp(graphics, new Rectangle(42, 20, 14, 24), Color.FromArgb(48, 209, 88), colors.Green);

        var handle = bitmap.GetHicon();
        try
        {
            return Icon.FromHandle(handle).Clone() as Icon ?? SystemIcons.Application;
        }
        finally
        {
            NativeMethods.DestroyIcon(handle);
        }
    }

    private static void DrawLamp(Graphics graphics, Rectangle bounds, Color color, float intensity)
    {
        using var dimBrush = new SolidBrush(Color.FromArgb(70, 95, 95, 95));
        graphics.FillEllipse(dimBrush, bounds);
        if (intensity <= 0)
        {
            return;
        }

        using var glowBrush = new SolidBrush(Color.FromArgb((int)(110 * intensity), color));
        var glow = Rectangle.Inflate(bounds, 5, 5);
        graphics.FillEllipse(glowBrush, glow);
        using var brush = new SolidBrush(Color.FromArgb((int)(255 * intensity), color));
        graphics.FillEllipse(brush, bounds);
    }

    private static (float Red, float Yellow, float Green) Intensities(AgentSignal signal, int tick)
    {
        var phase = tick % 4 < 2 ? 1f : 0.25f;
        return signal.DisplayState() switch
        {
            DisplayState.Ready => (0f, 0f, 1f),
            DisplayState.Completed => (0f, 0f, 1f),
            DisplayState.Active => (0f, 0f, phase),
            DisplayState.NeedsReview => (0f, phase, 0f),
            DisplayState.Stale => (0f, 0.65f, 0f),
            DisplayState.Permission => (phase, 0f, 0f),
            DisplayState.Blocked => (tick % 2 == 0 ? 1f : 0.1f, 0f, 0f),
            DisplayState.Paused => (0.25f, 0.25f, 0.25f),
            _ => (0f, 0f, 1f)
        };
    }
}
