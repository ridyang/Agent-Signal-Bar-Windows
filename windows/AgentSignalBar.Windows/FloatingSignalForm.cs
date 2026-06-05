using System.Drawing.Drawing2D;
using System.Drawing.Text;
using AgentSignalBar.Core;

namespace AgentSignalBar.Windows;

internal sealed class FloatingSignalForm : Form
{
    private const int WindowWidth = FloatingSignalWindowPlacement.DefaultWidth;
    private const int WindowHeight = FloatingSignalWindowPlacement.DefaultHeight;
    private readonly Action showSettings;
    private readonly Action hideFloatingSignal;
    private AgentSignal signal;
    private AgentIdentity identity;
    private FloatingSignalText signalText;
    private int tick;
    private bool dragging;
    private Point dragStartMouse;
    private Point dragStartLocation;

    public FloatingSignalForm(SignalSnapshot snapshot, Action showSettings, Action hideFloatingSignal)
    {
        this.showSettings = showSettings;
        this.hideFloatingSignal = hideFloatingSignal;
        signal = snapshot.Aggregate;
        identity = AgentIdentityBadge.Resolve(snapshot);
        signalText = FloatingSignalText.Resolve(snapshot);

        Text = "Agent Signal Bar Floating Signal";
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        TopMost = true;
        StartPosition = FormStartPosition.Manual;
        Size = new Size(WindowWidth, WindowHeight);
        BackColor = Color.Magenta;
        TransparencyKey = Color.Magenta;
        DoubleBuffered = true;

        Location = InitialLocation();
        ContextMenuStrip = BuildMenu();
        Cursor = Cursors.SizeAll;
    }

    protected override bool ShowWithoutActivation => true;

    public void UpdateSnapshot(SignalSnapshot snapshot, int nextTick)
    {
        signal = snapshot.Aggregate;
        identity = AgentIdentityBadge.Resolve(snapshot);
        signalText = FloatingSignalText.Resolve(snapshot);
        tick = nextTick;
        Invalidate();
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        ApplyRoundedRegion();
    }

    protected override void OnSizeChanged(EventArgs e)
    {
        base.OnSizeChanged(e);
        ApplyRoundedRegion();
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button != MouseButtons.Left)
        {
            return;
        }

        dragging = true;
        dragStartMouse = Cursor.Position;
        dragStartLocation = Location;
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (!dragging)
        {
            return;
        }

        var delta = new Size(Cursor.Position.X - dragStartMouse.X, Cursor.Position.Y - dragStartMouse.Y);
        Location = dragStartLocation + delta;
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (!dragging)
        {
            return;
        }

        dragging = false;
        SaveLocation();
    }

    protected override void OnDoubleClick(EventArgs e)
    {
        base.OnDoubleClick(e);
        showSettings();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var graphics = e.Graphics;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
        graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        graphics.Clear(Color.Magenta);

        DrawBody(graphics);
        DrawBadge(graphics);
        DrawLamp(graphics, new Point(48, 104), Color.FromArgb(255, 92, 86), Intensities().Red);
        DrawLamp(graphics, new Point(48, 174), Color.FromArgb(255, 204, 64), Intensities().Yellow);
        DrawLamp(graphics, new Point(48, 244), Color.FromArgb(48, 209, 88), Intensities().Green);
        DrawStatusText(graphics);
    }

    private ContextMenuStrip BuildMenu()
    {
        var menu = new ContextMenuStrip();
        var settingsItem = new ToolStripMenuItem("打开设置");
        settingsItem.Click += (_, _) => showSettings();
        var hideItem = new ToolStripMenuItem("隐藏悬浮灯");
        hideItem.Click += (_, _) => hideFloatingSignal();
        menu.Items.Add(settingsItem);
        menu.Items.Add(hideItem);
        return menu;
    }

    private Point InitialLocation()
    {
        var screen = Screen.PrimaryScreen?.WorkingArea ?? new Rectangle(0, 0, 1280, 720);
        var workArea = new SignalRectangle(screen.X, screen.Y, screen.Width, screen.Height);
        var saved = Properties.Settings.Default.FloatingSignalX >= 0 && Properties.Settings.Default.FloatingSignalY >= 0
            ? new SignalRectangle(Properties.Settings.Default.FloatingSignalX, Properties.Settings.Default.FloatingSignalY, WindowWidth, WindowHeight)
            : FloatingSignalWindowPlacement.DefaultPlacement(workArea);
        var placement = FloatingSignalWindowPlacement.Clamp(saved, workArea);
        return new Point(placement.X, placement.Y);
    }

    private void SaveLocation()
    {
        var screen = Screen.FromPoint(Location).WorkingArea;
        var placement = FloatingSignalWindowPlacement.Clamp(
            new SignalRectangle(Location.X, Location.Y, Width, Height),
            new SignalRectangle(screen.X, screen.Y, screen.Width, screen.Height));

        Location = new Point(placement.X, placement.Y);
        Properties.Settings.Default.FloatingSignalX = placement.X;
        Properties.Settings.Default.FloatingSignalY = placement.Y;
        Properties.Settings.Default.Save();
    }

    private void ApplyRoundedRegion()
    {
        using var path = RoundedRectanglePath(ClientRectangle, 28);
        Region?.Dispose();
        Region = new Region(path);
    }

    private void DrawBody(Graphics graphics)
    {
        var outer = new Rectangle(2, 2, Width - 4, Height - 4);
        using var shadow = new SolidBrush(Color.FromArgb(150, 0, 0, 0));
        graphics.FillPath(shadow, RoundedRectanglePath(new Rectangle(5, 6, Width - 10, Height - 10), 26));

        using var bodyPath = RoundedRectanglePath(outer, 28);
        using var bodyBrush = new LinearGradientBrush(outer, Color.FromArgb(230, 49, 55, 58), Color.FromArgb(235, 18, 21, 23), 90f);
        graphics.FillPath(bodyBrush, bodyPath);

        using var borderPen = new Pen(Color.FromArgb(125, 110, 118, 122), 1.4f);
        graphics.DrawPath(borderPen, bodyPath);
        using var innerPen = new Pen(Color.FromArgb(55, 255, 255, 255), 1f);
        graphics.DrawPath(innerPen, RoundedRectanglePath(new Rectangle(10, 10, Width - 20, Height - 20), 22));

        using var sideBrush = new SolidBrush(Color.FromArgb(55, 255, 255, 255));
        graphics.FillPath(sideBrush, RoundedRectanglePath(new Rectangle(13, 24, 8, 190), 7));

        using var dividerPen = new Pen(Color.FromArgb(42, 255, 255, 255), 1f);
        graphics.DrawLine(dividerPen, 94, 30, 94, Height - 30);
    }

    private void DrawBadge(Graphics graphics)
    {
        var badge = new Rectangle(24, 14, 48, 48);
        using var halo = new SolidBrush(Color.FromArgb(70, 225, 217, 142));
        graphics.FillPath(halo, RoundedRectanglePath(Rectangle.Inflate(badge, 6, 6), 16));
        using var white = new SolidBrush(Color.FromArgb(245, 255, 255, 252));
        graphics.FillPath(white, RoundedRectanglePath(badge, 14));

        switch (identity)
        {
            case AgentIdentity.Codex:
                DrawCodexBadgeIcon(graphics, badge);
                break;
            case AgentIdentity.ClaudeCode:
                DrawClaudeBadgeIcon(graphics, badge);
                break;
            default:
                DrawDefaultBadgeIcon(graphics);
                break;
        }
    }

    private static void DrawDefaultBadgeIcon(Graphics graphics)
    {
        using var cloudBrush = new LinearGradientBrush(new Rectangle(31, 22, 34, 28), Color.FromArgb(162, 148, 255), Color.FromArgb(48, 84, 245), 90f);
        using var cloud = CloudPath(new Rectangle(31, 22, 34, 28));
        graphics.FillPath(cloudBrush, cloud);
        using var glyphPen = new Pen(Color.White, 4f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
        graphics.DrawLines(glyphPen, new[] { new Point(41, 32), new Point(47, 38), new Point(41, 44) });
        graphics.DrawLine(glyphPen, new Point(52, 43), new Point(61, 43));
    }

    private static void DrawCodexBadgeIcon(Graphics graphics, Rectangle badge)
    {
        var center = new Point(badge.X + badge.Width / 2, badge.Y + badge.Height / 2);
        using var knotPen = new Pen(Color.FromArgb(17, 18, 20), 4.2f)
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round,
            LineJoin = LineJoin.Round
        };
        using var lightPen = new Pen(Color.FromArgb(90, 255, 255, 255), 1.2f)
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round
        };

        var radius = 13;
        for (var index = 0; index < 6; index++)
        {
            var angle = Math.PI / 3 * index - Math.PI / 6;
            var nextAngle = angle + Math.PI / 3;
            var start = new Point(
                center.X + (int)(Math.Cos(angle) * radius),
                center.Y + (int)(Math.Sin(angle) * radius));
            var control = new Point(
                center.X + (int)(Math.Cos(angle + Math.PI / 6) * 19),
                center.Y + (int)(Math.Sin(angle + Math.PI / 6) * 19));
            var end = new Point(
                center.X + (int)(Math.Cos(nextAngle) * radius),
                center.Y + (int)(Math.Sin(nextAngle) * radius));
            graphics.DrawBezier(knotPen, start, control, control, end);
        }

        graphics.DrawEllipse(lightPen, center.X - 15, center.Y - 15, 30, 30);
    }

    private static void DrawClaudeBadgeIcon(Graphics graphics, Rectangle badge)
    {
        var iconBounds = new Rectangle(badge.X + 9, badge.Y + 8, badge.Width - 18, badge.Height - 16);
        using var brush = new SolidBrush(Color.FromArgb(217, 119, 87));
        using var pen = new Pen(Color.FromArgb(150, 120, 64, 45), 1.2f);
        using var star = ClaudeStarPath(iconBounds);
        graphics.FillPath(brush, star);
        graphics.DrawPath(pen, star);
    }

    private void DrawLamp(Graphics graphics, Point center, Color color, float intensity)
    {
        var bay = new Rectangle(16, center.Y - 27, 64, 54);
        using var bayBrush = new LinearGradientBrush(bay, Color.FromArgb(210, 30, 33, 34), Color.FromArgb(230, 10, 12, 13), 90f);
        graphics.FillPath(bayBrush, RoundedRectanglePath(bay, 14));
        using var bayPen = new Pen(Color.FromArgb(48, 255, 255, 255), 1f);
        graphics.DrawPath(bayPen, RoundedRectanglePath(bay, 14));

        if (intensity > 0.05f)
        {
            using var glowBrush = new SolidBrush(Color.FromArgb((int)(90 * intensity), color));
            graphics.FillEllipse(glowBrush, new Rectangle(center.X - 35, center.Y - 35, 70, 70));
        }

        using var rimBrush = new LinearGradientBrush(new Rectangle(center.X - 30, center.Y - 30, 60, 60), Color.FromArgb(95, 255, 255, 255), Color.FromArgb(220, 10, 10, 10), 90f);
        graphics.FillEllipse(rimBrush, new Rectangle(center.X - 30, center.Y - 30, 60, 60));
        using var darkGlass = new SolidBrush(Color.FromArgb(210, 14, 17, 16));
        graphics.FillEllipse(darkGlass, new Rectangle(center.X - 23, center.Y - 23, 46, 46));

        if (intensity > 0)
        {
            using var lit = new SolidBrush(Color.FromArgb((int)(230 * intensity), color));
            graphics.FillEllipse(lit, new Rectangle(center.X - 22, center.Y - 22, 44, 44));
            using var highlight = new SolidBrush(Color.FromArgb((int)(115 * intensity), Color.White));
            graphics.FillEllipse(highlight, new Rectangle(center.X - 14, center.Y - 16, 15, 8));
        }

        using var glassPen = new Pen(Color.FromArgb(90, 255, 255, 255), 1.1f);
        graphics.DrawEllipse(glassPen, new Rectangle(center.X - 22, center.Y - 22, 44, 44));
    }

    private void DrawStatusText(Graphics graphics)
    {
        var bounds = new Rectangle(112, 34, Width - 130, Height - 68);
        using var agentFont = new Font("Microsoft YaHei UI", 10.5f, FontStyle.Bold, GraphicsUnit.Point);
        using var statusFont = new Font("Microsoft YaHei UI", 19f, FontStyle.Bold, GraphicsUnit.Point);
        using var detailFont = new Font("Microsoft YaHei UI", 9.4f, FontStyle.Regular, GraphicsUnit.Point);
        using var emoticonFont = new Font("Microsoft YaHei UI", 16.5f, FontStyle.Regular, GraphicsUnit.Point);
        using var dimBrush = new SolidBrush(Color.FromArgb(178, 226, 231, 232));
        using var detailBrush = new SolidBrush(Color.FromArgb(148, 226, 231, 232));
        using var accentBrush = new SolidBrush(StatusAccentColor(signal.DisplayState()));
        using var emoticonBrush = new SolidBrush(Color.FromArgb(115, 255, 255, 255));
        using var format = new StringFormat
        {
            Alignment = StringAlignment.Near,
            LineAlignment = StringAlignment.Near,
            Trimming = StringTrimming.EllipsisCharacter
        };

        graphics.DrawString(signalText.AgentName, agentFont, dimBrush, new Rectangle(bounds.X, bounds.Y, bounds.Width, 26), format);
        graphics.DrawString(signalText.StatusText, statusFont, accentBrush, new Rectangle(bounds.X, bounds.Y + 36, bounds.Width, 42), format);
        graphics.DrawString(signalText.DetailText, detailFont, detailBrush, new Rectangle(bounds.X, bounds.Y + 88, bounds.Width, 56), format);
        graphics.DrawString(signalText.Emoticon, emoticonFont, emoticonBrush, new Rectangle(bounds.X, bounds.Bottom - 36, bounds.Width, 34), format);
    }

    private (float Red, float Yellow, float Green) Intensities()
    {
        var phase = tick % 4 < 2 ? 1f : 0.28f;
        return signal.DisplayState() switch
        {
            DisplayState.Ready => (0f, 0f, 1f),
            DisplayState.Completed => (0f, 0f, 1f),
            DisplayState.Active => (0f, 0f, phase),
            DisplayState.NeedsReview => (0f, phase, 0f),
            DisplayState.Stale => (0f, 0.7f, 0f),
            DisplayState.Permission => (phase, 0f, 0f),
            DisplayState.Blocked => (tick % 2 == 0 ? 1f : 0.12f, 0f, 0f),
            DisplayState.Paused => (0.16f, 0.16f, 0.16f),
            _ => (0f, 0f, 1f)
        };
    }

    private static Color StatusAccentColor(DisplayState displayState)
    {
        return displayState switch
        {
            DisplayState.Ready or DisplayState.Active or DisplayState.Completed => Color.FromArgb(78, 230, 132),
            DisplayState.NeedsReview or DisplayState.Stale => Color.FromArgb(255, 215, 94),
            DisplayState.Permission or DisplayState.Blocked => Color.FromArgb(255, 118, 112),
            DisplayState.Paused => Color.FromArgb(170, 178, 184),
            _ => Color.FromArgb(78, 230, 132)
        };
    }

    private static GraphicsPath RoundedRectanglePath(Rectangle bounds, int radius)
    {
        var path = new GraphicsPath();
        var diameter = radius * 2;
        path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }

    private static GraphicsPath CloudPath(Rectangle bounds)
    {
        var path = new GraphicsPath();
        path.AddEllipse(bounds.X + 1, bounds.Y + 8, 18, 18);
        path.AddEllipse(bounds.X + 8, bounds.Y, 21, 22);
        path.AddEllipse(bounds.X + 18, bounds.Y + 8, 17, 18);
        path.AddEllipse(bounds.X + 8, bounds.Y + 13, 22, 17);
        path.CloseFigure();
        return path;
    }

    private static GraphicsPath ClaudeStarPath(Rectangle bounds)
    {
        var center = new PointF(bounds.X + bounds.Width / 2f, bounds.Y + bounds.Height / 2f);
        var points = new List<PointF>();
        for (var index = 0; index < 18; index++)
        {
            var radius = index % 2 == 0 ? bounds.Width * 0.52f : bounds.Width * 0.22f;
            var angle = -Math.PI / 2 + index * Math.PI * 2 / 18;
            points.Add(new PointF(
                center.X + (float)Math.Cos(angle) * radius,
                center.Y + (float)Math.Sin(angle) * radius));
        }

        var path = new GraphicsPath();
        path.AddPolygon(points.ToArray());
        path.CloseFigure();
        return path;
    }
}
