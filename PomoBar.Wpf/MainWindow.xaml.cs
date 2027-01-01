using System.ComponentModel;
using System.Windows;

namespace PomoBar.Wpf;

public partial class MainWindow : Window
{
    private readonly CancellationTokenSource shutdown = new();
    private readonly PomotroidMonitor monitor;
    private Task monitoring = Task.CompletedTask;
    private bool closing;
    private bool allowClose;
    private readonly bool dock;
    private AppBarService? appBar;
    public TimerViewModel Timer { get; } = new();

    public MainWindow(int port = 1314, bool dock = true)
    {
        InitializeComponent();
        DataContext = Timer;
        this.dock = dock;
        monitor = new PomotroidMonitor(port);
        Loaded += (_, _) => monitoring = MonitorAsync();
    }

    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);
        if (!dock) return;
        appBar = new AppBarService(this, error =>
        {
            MessageBox.Show(error.Message, "PomoBar — docking stopped", MessageBoxButton.OK, MessageBoxImage.Warning);
            Close();
        });
        appBar.Start();
    }

    private void Exit_Click(object sender, RoutedEventArgs e) => Close();

    private async Task MonitorAsync()
    {
        try
        {
            await monitor.RunAsync(
                state => Dispatcher.Invoke(() => { if (!closing) Timer.Apply(state); }),
                reason => Dispatcher.Invoke(() =>
                {
                    if (!closing) Timer.SetUnavailable($"{reason} Retrying in 3 seconds.");
                }), shutdown.Token);
        }
        catch (OperationCanceledException) when (shutdown.IsCancellationRequested) { }
        catch (Exception error)
        {
            Timer.SetUnavailable($"Monitoring stopped: {error.Message} Close and reopen PomoBar to retry.");
        }
    }

    protected override async void OnClosing(CancelEventArgs e)
    {
        base.OnClosing(e);
        if (allowClose) return;
        e.Cancel = true;
        if (closing) return;
        closing = true;
        appBar?.Dispose(); // Release desktop space before waiting for network cleanup.
        shutdown.Cancel();
        await monitoring; // Allow socket cleanup to finish without freezing the window.
        allowClose = true;
        // Queue the second Close: cleanup can complete synchronously inside OnClosing.
        _ = Dispatcher.BeginInvoke(new Action(Close));
    }

    protected override void OnClosed(EventArgs e)
    {
        shutdown.Dispose();
        appBar?.Dispose();
        base.OnClosed(e);
    }
}
