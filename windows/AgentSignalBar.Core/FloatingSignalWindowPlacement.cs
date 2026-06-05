namespace AgentSignalBar.Core;

public readonly record struct SignalRectangle(int X, int Y, int Width, int Height);

public static class FloatingSignalWindowPlacement
{
    public const int DefaultWidth = 276;
    public const int DefaultHeight = 280;
    public const int DefaultMargin = 24;

    public static SignalRectangle DefaultPlacement(SignalRectangle workArea)
    {
        return Clamp(
            new SignalRectangle(
                workArea.X + workArea.Width - DefaultWidth - DefaultMargin,
                workArea.Y + (workArea.Height - DefaultHeight) / 2,
                DefaultWidth,
                DefaultHeight),
            workArea);
    }

    public static SignalRectangle Clamp(SignalRectangle placement, SignalRectangle workArea)
    {
        var width = placement.Width <= 0 ? DefaultWidth : placement.Width;
        var height = placement.Height <= 0 ? DefaultHeight : placement.Height;
        var minX = workArea.X;
        var minY = workArea.Y;
        var maxX = workArea.X + Math.Max(0, workArea.Width - width);
        var maxY = workArea.Y + Math.Max(0, workArea.Height - height);

        return new SignalRectangle(
            Math.Clamp(placement.X, minX, maxX),
            Math.Clamp(placement.Y, minY, maxY),
            width,
            height);
    }
}
