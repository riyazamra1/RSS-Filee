// RSS Project logo displayed in the Setup welcome, progress and uninstall screens.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;

namespace Filee.Setup.Controls;

public sealed class DonutLogo : Control
{
    public static readonly StyledProperty<bool> AnimateProperty =
        AvaloniaProperty.Register<DonutLogo, bool>(nameof(Animate), true);

    private static readonly Bitmap Logo = new(AssetLoader.Open(new Uri("avares://Filee/Assets/Icons/rss-project.png")));
    private static readonly TimeSpan Duration = TimeSpan.FromMilliseconds(900);

    private readonly FrameLoop _loop;
    private double _progress;

    static DonutLogo()
    {
        AffectsRender<DonutLogo>(AnimateProperty);
    }

    public DonutLogo()
    {
        FlowDirection = FlowDirection.LeftToRight;
        _progress = SetupMotion.Enabled ? 0 : 1;
        _loop = new FrameLoop(this, elapsed =>
        {
            _progress = Math.Min(1, elapsed.TotalMilliseconds / Duration.TotalMilliseconds);
            InvalidateVisual();
            return _progress < 1;
        });
    }

    public bool Animate { get => GetValue(AnimateProperty); set => SetValue(AnimateProperty, value); }

    public void Replay()
    {
        if (!SetupMotion.Enabled || !Animate)
            return;
        _progress = 0;
        _loop.Restart();
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        var side = Math.Min(double.IsInfinity(availableSize.Width) ? 96 : availableSize.Width,
            double.IsInfinity(availableSize.Height) ? 96 : availableSize.Height);
        return new Size(side, side);
    }

    public override void Render(DrawingContext context)
    {
        var progress = Animate && SetupMotion.Enabled ? _progress : 1;
        var side = Math.Min(Bounds.Width, Bounds.Height);
        if (side <= 0)
            return;

        var eased = BackOut(progress);
        var imageSide = side * (0.86 + 0.14 * eased);
        var destination = new Rect((Bounds.Width - imageSide) / 2, (Bounds.Height - imageSide) / 2, imageSide, imageSide);
        var source = new Rect(0, 0, Logo.PixelSize.Width, Logo.PixelSize.Height);

        using (context.PushOpacity(EaseOut(progress)))
            context.DrawImage(Logo, source, destination);
    }

    internal static double EaseOut(double t) => 1 - Math.Pow(1 - t, 3);

    internal static double BackOut(double t)
    {
        const double c1 = 1.70158;
        const double c3 = c1 + 1;
        return 1 + c3 * Math.Pow(t - 1, 3) + c1 * Math.Pow(t - 1, 2);
    }
}
