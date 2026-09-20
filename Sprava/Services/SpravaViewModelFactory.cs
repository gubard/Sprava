using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;
using Cromwell.Services;
using Diocles.Services;
using Gaia.Services;
using Inanna.Models;
using Inanna.Services;
using Inanna.Ui;
using Melnikov.Services;
using Sprava.Models;
using Sprava.Ui;
using IServiceProvider = Gaia.Services.IServiceProvider;

namespace Sprava.Services;

public interface ISpravaViewModelFactory
{
    AppSettingViewModel CreateAppSettingViewModel();
    NavigationBarViewModel CreateNavigationBar();
    PaneViewModel CreatePane();
    MainViewModel CreateMain();
    DeveloperViewModel CreateDeveloper();
}

public sealed class SpravaViewModelFactory : ISpravaViewModelFactory
{
    public SpravaViewModelFactory(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public AppSettingViewModel CreateAppSettingViewModel()
    {
        return new(
            _serviceProvider.GetService<Application>(),
            _serviceProvider.GetService<IObjectStorage>(),
            _serviceProvider.GetService<AppState>(),
            _serviceProvider.GetService<LangResource>(),
            _serviceProvider.GetService<IEnumerable<DownloadInstallItem>>(),
            _serviceProvider.GetService<InannaCommands>(),
            _serviceProvider.GetService<ViewModelServices>()
        );
    }

    public NavigationBarViewModel CreateNavigationBar()
    {
        return new(
            _serviceProvider.GetService<INavigator>(),
            _serviceProvider.GetService<ViewModelServices>(),
            _serviceProvider.GetService<InannaCommands>(),
            Dispatcher.UIThread.Invoke(() =>
                new TextBlock
                {
                    Text = _serviceProvider
                        .GetService<IAppResourceService>()
                        .GetResource<string>("Lang.AppName"),
                    Classes = { "h3", "align-left-center" },
                }
            )
        );
    }

    public PaneViewModel CreatePane()
    {
        return new(
            _serviceProvider.GetService<IDialogService>(),
            _serviceProvider.GetService<ISpravaViewModelFactory>(),
            _serviceProvider.GetService<IAppResourceService>(),
            _serviceProvider.GetService<IObjectStorage>(),
            _serviceProvider.GetService<IToDoUiCache>(),
            _serviceProvider.GetService<ICredentialUiCache>(),
            _serviceProvider.GetService<AppState>(),
            _serviceProvider.GetService<IAuthenticationUiService>(),
            _serviceProvider.GetService<IToDoUiService>(),
            _serviceProvider.GetService<InannaCommands>(),
            _serviceProvider.GetService<ViewModelServices>(),
            _serviceProvider.GetService<SpravaCommands>(),
            _serviceProvider.GetService<CromwellCommands>(),
            _serviceProvider.GetService<DioclesCommands>()
        );
    }

    public MainViewModel CreateMain()
    {
        return new(
            _serviceProvider.GetService<StackViewModel>(),
            _serviceProvider.GetService<StatusBarViewModel>(),
            _serviceProvider.GetService<PaneViewModel>(),
            _serviceProvider.GetService<NavigationBarViewModel>(),
            _serviceProvider.GetService<INavigator>(),
            _serviceProvider.GetService<IProgressService>(),
            _serviceProvider.GetService<ViewModelServices>(),
            _serviceProvider
        );
    }

    public DeveloperViewModel CreateDeveloper()
    {
        return new(
            _serviceProvider.GetService<LogsViewModel>(),
            _serviceProvider.GetService<ViewModelServices>()
        );
    }

    private readonly IServiceProvider _serviceProvider;
}
