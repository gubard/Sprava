using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Media;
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
                Classes = { "text-wrap" },
            },
            PropertyEmptyValidationError error => new()
            {
                Text = _stringFormater.Format(
                    _appResourceService.GetResource<string>("Lang.PropertyEmptyValidationError"),
                    _appResourceService.GetResource<string>($"Lang.{error.PropertyName}")
                ),
                Classes = { "text-wrap" },
            },
            NotFoundValidationError error => new()
            {
                Text = _stringFormater.Format(
                    _appResourceService.GetResource<string>("Lang.NotFound"),
                    error.Identity
                ),
                Classes = { "text-wrap" },
            },
            AlreadyExistsValidationError error => new()
            {
                Text = _stringFormater.Format(
                    _appResourceService.GetResource<string>("Lang.AlreadyExists"),
                    error.Identity
                ),
                Classes = { "text-wrap" },
            },
            InvalidPasswordValidationError => new()
            {
                Text = _appResourceService.GetResource<string>("Lang.InvalidPassword"),
                Classes = { "text-wrap" },
            },
            ExceptionsValidationError error => new()
            {
                Text = string.Join(
                    Environment.NewLine,
                    error
                        .Exceptions.Select(e => $"{e.Message}{Environment.NewLine}{e.StackTrace}")
                        .Distinct()
                ),
                Classes = { "text-wrap" },
            },
            PropertyInvalidValidationError error => new()
            {
                Text = _stringFormater.Format(
                    _appResourceService.GetResource<string>("Lang.InvalidValue"),
                    error.PropertyName
                ),
                Classes = { "text-wrap" },
            },
            PropertyMaxSizeValidationError error => new()
            {
                Text = _stringFormater.Format(
                    _appResourceService.GetResource<string>("Lang.MaxSizeReached"),
                    error
                ),
                Classes = { "text-wrap" },
            },
            PropertyMinSizeValidationError error => new()
            {
                Text = _stringFormater.Format(
                    _appResourceService.GetResource<string>("Lang.MinSizeNotReached"),
                    error
                ),
                Classes = { "text-wrap" },
            },
            PropertyEqualValidationError error => new()
            {
                Text = _stringFormater.Format(
                    _appResourceService.GetResource<string>("Lang.NotEqualError"),
                    error
                ),
                Classes = { "text-wrap" },
            },
            UnauthorizedValidationError => new()
            {
                Text = _appResourceService.GetResource<string>("Lang.Unauthorized"),
                Classes = { "text-wrap" },
            },
            ConnectionValidationError error => new()
            {
                Text = _stringFormater.Format(
                    _appResourceService.GetResource<string>("Lang.ConnectionValidationError"),
                    error.Resurce
                ),
                Classes = { "text-wrap" },
            },
            HttpStatusCodeValidationError error => new()
            {
                Text = _stringFormater.Format(
                    _appResourceService.GetResource<string>("Lang.HttpStatusCodeValidationError"),
                    error
                ),
                Classes = { "text-wrap" },
            },
            _ => new SelectableTextBlock()
            {
                Text = $"Not found \"{param.GetType()}\"",
                Classes = { "text-wrap" },
            },
        };
    }

    public bool Match(object? data)
    {
        return data is ValidationError;
    }
}
