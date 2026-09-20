using System.Windows.Input;
using Avalonia.Threading;
using Gaia.Helpers;
using Inanna.Helpers;
using Inanna.Services;
using Melnikov.Services;
using Melnikov.Ui;
using Sprava.Ui;
using IServiceProvider = Gaia.Services.IServiceProvider;

namespace Sprava.Services;

public sealed class SpravaCommands : Commands
{
    public SpravaCommands(IServiceProvider serviceProvider)
        : base(serviceProvider)
    {
        _logoutCommand = CreateLazyCommand(async ct =>
        {
            await ServiceProvider.GetService<IAuthenticationUiService>().LogoutAsync(ct);
            await ServiceProvider
                .GetService<INavigator>()
                .NavigateToAsync<SignInViewModel>(serviceProvider, ct);
        });
    }

    public ICommand LogoutCommand => _logoutCommand.Value;

    private readonly Lazy<ICommand> _logoutCommand;
}
