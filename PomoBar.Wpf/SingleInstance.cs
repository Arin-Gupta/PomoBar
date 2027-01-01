namespace PomoBar.Wpf;

// Keeping this named mutex alive prevents a second process from reserving another strip.
internal sealed class SingleInstance : IDisposable
{
    private readonly Mutex mutex;
    private SingleInstance(Mutex mutex) => this.mutex = mutex;

    internal static SingleInstance? TryAcquire(string name = @"Local\PomoBar.DesktopStrip.v1")
    {
        var mutex = new Mutex(true, name, out bool created);
        if (created) return new SingleInstance(mutex);
        mutex.Dispose();
        return null;
    }

    public void Dispose()
    {
        mutex.ReleaseMutex();
        mutex.Dispose();
    }
}
