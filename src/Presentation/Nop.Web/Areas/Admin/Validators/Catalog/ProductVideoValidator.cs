using FluentValidation;
using Nop.Core.Domain.Media;
using Nop.Services.Localization;
using Nop.Web.Areas.Admin.Models.Catalog;
using Nop.Web.Framework.Validators;

namespace Nop.Web.Areas.Admin.Validators.Catalog;

public partial class ProductVideoValidator : BaseNopValidator<ProductVideoModel>
{
    public ProductVideoValidator(ILocalizationService localizationService)
    {
        RuleSet(NopValidationDefaults.ValidationRuleSet, () =>
        {
            RuleFor(x => x.VideoUrl)
                .NotEmpty()
                .WithMessageAwait(localizationService.GetResourceAsync("Admin.Catalog.Products.Multimedia.Videos.Alert.VideoAdd.EmptyUrl"));

            RuleFor(x => x.VideoUrl)
                .Must(IsAllowedVideoUrl)
                .When(x => !string.IsNullOrEmpty(x.VideoUrl))
                .WithMessageAwait(localizationService.GetResourceAsync("Admin.Catalog.Products.Multimedia.Videos.Alert.VideoUrl.Invalid"));

            SetDatabaseValidationRules<Video>();
        });
    }

    /// <summary>
    /// Only http(s) URLs and local paths are allowed so embed preview cannot execute script.
    /// </summary>
    public static bool IsAllowedVideoUrl(string videoUrl)
    {
        if (string.IsNullOrWhiteSpace(videoUrl))
            return false;

        videoUrl = videoUrl.Trim().TrimStart('~');

        if (videoUrl.StartsWith("//", StringComparison.Ordinal))
            return false;

        if (videoUrl.IndexOfAny(['\'', '"', '<', '>', '`']) >= 0)
            return false;

        if (videoUrl.StartsWith('/'))
            return !videoUrl.Contains("..", StringComparison.Ordinal);

        if (!Uri.TryCreate(videoUrl, UriKind.Absolute, out var uri))
            return false;

        if (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)
            return false;

        return string.IsNullOrEmpty(uri.UserInfo);
    }
}
