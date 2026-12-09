using Nop.Web.Framework.Models;
using Nop.Web.Framework.Mvc.ModelBinding;

namespace Nop.Plugin.Widgets.PromoBanner.Models;

/// <summary>
/// Represents a configuration model
/// </summary>
public record ConfigurationModel : BaseNopModel
{
    public int ActiveStoreScopeConfiguration { get; set; }

    [NopResourceDisplayName("Plugins.Widgets.PromoBanner.Enabled")]
    public bool Enabled { get; set; }
    public bool Enabled_OverrideForStore { get; set; }

    [NopResourceDisplayName("Plugins.Widgets.PromoBanner.Message")]
    public string Message { get; set; }
    public bool Message_OverrideForStore { get; set; }

    [NopResourceDisplayName("Plugins.Widgets.PromoBanner.CtaText")]
    public string CtaText { get; set; }
    public bool CtaText_OverrideForStore { get; set; }

    [NopResourceDisplayName("Plugins.Widgets.PromoBanner.CtaUrl")]
    public string CtaUrl { get; set; }
    public bool CtaUrl_OverrideForStore { get; set; }

    [NopResourceDisplayName("Plugins.Widgets.PromoBanner.BackgroundColor")]
    public string BackgroundColor { get; set; }
    public bool BackgroundColor_OverrideForStore { get; set; }

    [NopResourceDisplayName("Plugins.Widgets.PromoBanner.TextColor")]
    public string TextColor { get; set; }
    public bool TextColor_OverrideForStore { get; set; }
}
