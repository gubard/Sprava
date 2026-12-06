using Avalonia.Collections;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Gaia.Helpers;
using Inanna.Helpers;
using Inanna.Models;
using Inanna.Ui;

namespace Sprava.Ui;

public sealed partial class DeveloperViewModel : ViewModelBase
{
    public DeveloperViewModel(LogsViewModel logs, ViewModelServices services)
        : base(services)
    {
        Logs = logs;
    }

    public IEnumerable<string> Classes => _classes;
    public LogsViewModel Logs { get; }

    [ObservableProperty]
    private MaterialDesignSizeType _designSizeType;

    [ObservableProperty]
    private Type? _topLevelType;

    [ObservableProperty]
    private TopLevel? _topLevel;

    private readonly AvaloniaList<string> _classes = new();

    [RelayCommand]
    private void Refresh(Button button)
    {
        WrapCommand(() =>
            InvokeUiBackground(() =>
            {
                var topLevel = TopLevel.GetTopLevel(button).ThrowIfNull();
                TopLevelType = topLevel.GetType();
                _classes.UpdateOrder(topLevel.Classes.ToArray());
                DesignSizeType = TopLevelAssist.GetMaterialDesignSizeType(topLevel);
                TopLevel = topLevel;
            })
        );
    }
}
