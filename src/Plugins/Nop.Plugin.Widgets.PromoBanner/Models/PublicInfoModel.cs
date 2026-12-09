using Nop.Web.Framework.Models;

namespace Nop.Plugin.Widgets.PromoBanner.Models;

/// <summary>
/// Represents a public info model
/// </summary>
public record PublicInfoModel : BaseNopModel
{
    public string Message { get; set; }

    public string CtaText { get; set; }

    public string CtaUrl { get; set; }

    public string BackgroundColor { get; set; }

    public string TextColor { get; set; }

    public string DismissCookieName { get; set; }

    public string DismissCookieValue { get; set; }
}
