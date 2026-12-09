using Nop.Core.Configuration;

namespace Nop.Plugin.Widgets.PromoBanner;

/// <summary>
/// Represents plugin settings
/// </summary>
public class PromoBannerSettings : ISettings
{
    #region Properties

    /// <summary>
    /// Gets or sets a value indicating whether the promo banner is enabled
    /// </summary>
    public bool Enabled { get; set; }

    /// <summary>
    /// Gets or sets the banner message text
    /// </summary>
    public string Message { get; set; }

    /// <summary>
    /// Gets or sets the optional call-to-action button text
    /// </summary>
    public string CtaText { get; set; }

    /// <summary>
    /// Gets or sets the optional call-to-action URL
    /// </summary>
    public string CtaUrl { get; set; }

    /// <summary>
    /// Gets or sets the banner background color (hex)
    /// </summary>
    public string BackgroundColor { get; set; }

    /// <summary>
    /// Gets or sets the banner text color (hex)
    /// </summary>
    public string TextColor { get; set; }

    #endregion
}
