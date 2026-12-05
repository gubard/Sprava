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

    public Control? Build(object? param)
    {
        return param switch
        {
            null => null,
            PropertyZeroValidationError error => new()
            {
                Text = _stringFormater.Format(
                    _appResourceService.GetResource<string>("Lang.PropertyZeroValidationError"),
                    _appResourceService.GetResource<string>($"Lang.{error.PropertyName}")
                ),
                Classes = { "plain-text" },
            },
            PropertyEmptyValidationError error => new()
            {
                Text = _stringFormater.Format(
                    _appResourceService.GetResource<string>("Lang.PropertyEmptyValidationError"),
                    _appResourceService.GetResource<string>($"Lang.{error.PropertyName}")
                ),
                Classes = { "plain-text" },
            },
            NotFoundValidationError error => new()
            {
                Text = _stringFormater.Format(
                    _appResourceService.GetResource<string>("Lang.NotFound"),
                    error.Identity
                ),
                Classes = { "plain-text" },
            },
            AlreadyExistsValidationError error => new()
            {
                Text = _stringFormater.Format(
                    _appResourceService.GetResource<string>("Lang.AlreadyExists"),
                    error.Identity
                ),
                Classes = { "plain-text" },
            },
            InvalidPasswordValidationError => new()
            {
                Text = _appResourceService.GetResource<string>("Lang.InvalidPassword"),
                Classes = { "plain-text" },
            },
            ExceptionsValidationError error => new()
            {
                Text = string.Join(
                    Environment.NewLine,
                    error
                        .Exceptions.Select(e => $"{e.Message}{Environment.NewLine}{e.StackTrace}")
                        .Distinct()
                ),
                Classes = { "plain-text" },
            },
            PropertyInvalidValidationError error => new()
            {
                Text = _stringFormater.Format(
                    _appResourceService.GetResource<string>("Lang.InvalidValue"),
                    error.PropertyName
                ),
                Classes = { "plain-text" },
            },
            PropertyMaxSizeValidationError error => new()
            {
                Text = _stringFormater.Format(
                    _appResourceService.GetResource<string>("Lang.MaxSizeReached"),
                    error
                ),
                Classes = { "plain-text" },
            },
            PropertyMinSizeValidationError error => new()
            {
                Text = _stringFormater.Format(
                    _appResourceService.GetResource<string>("Lang.MinSizeNotReached"),
                    error
                ),
                Classes = { "plain-text" },
            },
            PropertyEqualValidationError error => new()
            {
                Text = _stringFormater.Format(
                    _appResourceService.GetResource<string>("Lang.NotEqualError"),
                    error
                ),
                Classes = { "plain-text" },
            },
            UnauthorizedValidationError => new()
            {
                Text = _appResourceService.GetResource<string>("Lang.Unauthorized"),
                Classes = { "plain-text" },
            },
            ConnectionValidationError error => new()
            {
                Text = _stringFormater.Format(
                    _appResourceService.GetResource<string>("Lang.ConnectionValidationError"),
                    error.Resurce
                ),
                Classes = { "plain-text" },
            },
            HttpStatusCodeValidationError error => new()
            {
                Text = _stringFormater.Format(
                    _appResourceService.GetResource<string>("Lang.HttpStatusCodeValidationError"),
                    error
                ),
                Classes = { "plain-text" },
            },
            _ => new SelectableTextBlock()
            {
                Text = $"Not found \"{param.GetType()}\"",
                Classes = { "plain-text" },
            },
        };
    }

    public bool Match(object? data)
    {
        return data is ValidationError;
    }
}
