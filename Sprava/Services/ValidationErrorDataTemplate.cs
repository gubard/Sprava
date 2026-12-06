using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Gaia.Helpers;
using Gaia.Models;
using Gaia.Services;
using Inanna.Services;
using Manis.Contract.Errors;

namespace Sprava.Services;

public sealed class ValidationErrorDataTemplate : IDataTemplate
{
    private readonly IAppResourceService _appResourceService =
        DiHelper.ServiceProvider.GetService<IAppResourceService>();

    private readonly IStringFormater _stringFormater =
        DiHelper.ServiceProvider.GetService<IStringFormater>();

    public Control Build(object? param)
    {
        return new SelectableTextBlock() { Text = GetText(param), Classes = { "text-wrap" } };
    }

    public bool Match(object? data)
    {
        return data is ValidationError;
    }

    private string? GetText(object? param)
    {
        return param switch
        {
            null => null,
            ValidationErrors error => error
                .Errors.SelectAsMemory(GetText)
                .WhereNotNullAsMemory()
                .JoinString(Environment.NewLine),
            PropertyZeroValidationError error => _stringFormater.Format(
                _appResourceService.GetResource<string>("Lang.PropertyZeroValidationError"),
                _appResourceService.GetResource<string>($"Lang.{error.PropertyName}")
            ),
            PropertyEmptyValidationError error => _stringFormater.Format(
                _appResourceService.GetResource<string>("Lang.PropertyEmptyValidationError"),
                _appResourceService.GetResource<string>($"Lang.{error.PropertyName}")
            ),
            NotFoundValidationError error => _stringFormater.Format(
                _appResourceService.GetResource<string>("Lang.NotFound"),
                error.Identity
            ),
            AlreadyExistsValidationError error => _stringFormater.Format(
                _appResourceService.GetResource<string>("Lang.AlreadyExists"),
                error.Identity
            ),
            InvalidPasswordValidationError => _appResourceService.GetResource<string>(
                "Lang.InvalidPassword"
            ),
            ExceptionsValidationError error => string.Join(
                Environment.NewLine,
                error
                    .Exceptions.Select(e => $"{e.Message}{Environment.NewLine}{e.StackTrace}")
                    .Distinct()
            ),
            PropertyInvalidValidationError error => _stringFormater.Format(
                _appResourceService.GetResource<string>("Lang.InvalidValue"),
                error.PropertyName
            ),
            PropertyMaxSizeValidationError error => _stringFormater.Format(
                _appResourceService.GetResource<string>("Lang.MaxSizeReached"),
                error
            ),
            PropertyMinSizeValidationError error => _stringFormater.Format(
                _appResourceService.GetResource<string>("Lang.MinSizeNotReached"),
                error
            ),
            PropertyEqualValidationError error => _stringFormater.Format(
                _appResourceService.GetResource<string>("Lang.NotEqualError"),
                error
            ),
            UnauthorizedValidationError => _appResourceService.GetResource<string>(
                "Lang.Unauthorized"
            ),
            ConnectionValidationError error => _stringFormater.Format(
                _appResourceService.GetResource<string>("Lang.ConnectionValidationError"),
                error.Resurce
            ),
            HttpStatusCodeValidationError error => _stringFormater.Format(
                _appResourceService.GetResource<string>("Lang.HttpStatusCodeValidationError"),
                error
            ),
            _ => $"Not found \"{param.GetType()}\"",
        };
    }
}
