using FluentValidation;
using Nop.Plugin.Widgets.PromoBanner.Models;
using Nop.Services.Localization;
using Nop.Web.Framework.Validators;

namespace Nop.Plugin.Widgets.PromoBanner.Validators;

/// <summary>
/// Represents configuration model validator
/// </summary>
public class ConfigurationValidator : BaseNopValidator<ConfigurationModel>
{
    #region Fields

    private const string HexColorPattern = @"^#[0-9a-fA-F]{6}$";

    #endregion

    #region Ctor

    public ConfigurationValidator(ILocalizationService localizationService)
    {
        RuleFor(model => model.Message)
            .NotEmpty()
            .When(model => model.Enabled)
            .WithMessageAwait(localizationService.GetResourceAsync("Plugins.Widgets.PromoBanner.Message.Required"));

        RuleFor(model => model.CtaUrl)
            .NotEmpty()
            .When(model => !string.IsNullOrWhiteSpace(model.CtaText))
            .WithMessageAwait(localizationService.GetResourceAsync("Plugins.Widgets.PromoBanner.CtaUrl.Required"));

        RuleFor(model => model.BackgroundColor)
            .Matches(HexColorPattern)
            .When(model => !string.IsNullOrWhiteSpace(model.BackgroundColor))
            .WithMessageAwait(localizationService.GetResourceAsync("Plugins.Widgets.PromoBanner.BackgroundColor.Invalid"));

        RuleFor(model => model.TextColor)
            .Matches(HexColorPattern)
            .When(model => !string.IsNullOrWhiteSpace(model.TextColor))
            .WithMessageAwait(localizationService.GetResourceAsync("Plugins.Widgets.PromoBanner.TextColor.Invalid"));
    }

    #endregion
}
