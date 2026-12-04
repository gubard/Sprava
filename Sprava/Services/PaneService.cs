using Avalonia.Threading;
using Inanna.Services;
using Sprava.Ui;

namespace Sprava.Services;

public sealed class PaneService : IPaneService
{
    public PaneService(MainViewModel main)
    {
        _main = main;
    }

    public void ShowPane()
    {
        Dispatcher.UIThread.Post(() => _main.IsShowPane = true, DispatcherPriority.Background);
    }

    public void HidePane()
    {
        Dispatcher.UIThread.Post(() => _main.IsShowPane = false, DispatcherPriority.Background);
    }

    private readonly MainViewModel _main;
}
