using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;

namespace PomoBar.Wpf;

// Adds a brief visual transition to ProgressBar, without creating a countdown timer.
public sealed class RemainingProgressBar : ProgressBar
{
    public static readonly DependencyProperty ReadingProperty = DependencyProperty.Register(
        nameof(Reading), typeof(ProgressUpdate), typeof(RemainingProgressBar),
        new PropertyMetadata(new ProgressUpdate(0, false), OnReadingChanged));

    public ProgressUpdate Reading
    {
        get => (ProgressUpdate)GetValue(ReadingProperty);
        set => SetValue(ReadingProperty, value);
    }

    private static void OnReadingChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
    {
        var bar = (RemainingProgressBar)sender;
        var reading = (ProgressUpdate)e.NewValue;
        double target = double.IsFinite(reading.Fraction) ? Math.Clamp(reading.Fraction, 0, 1) : 0;
        double from = bar.Value;
        // Remove any old animation first. The underlying Value always holds the true target.
        bar.BeginAnimation(ValueProperty, null);
        bar.Value = target;
        if (!reading.Animate || !SystemParameters.ClientAreaAnimation || from <= target ||
            target is 0 or 0.5 or 1)
            return;

        var animation = new DoubleAnimation(from, target, TimeSpan.FromMilliseconds(200))
        {
            FillBehavior = FillBehavior.Stop
        };
        Timeline.SetDesiredFrameRate(animation, 30);
        bar.BeginAnimation(ValueProperty, animation, HandoffBehavior.SnapshotAndReplace);
    }
}
