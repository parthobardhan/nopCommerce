using Nop.Core.Http;

namespace Nop.Plugin.Widgets.PromoBanner;

/// <summary>
/// Represents plugin constants
/// </summary>
public class PromoBannerDefaults
{
    /// <summary>
    /// Gets the plugin system name
    /// </summary>
    public static string SystemName => "Widgets.PromoBanner";

    /// <summary>
    /// Gets the configuration route name
    /// </summary>
    public static string ConfigurationRouteName => "Plugin.Widgets.PromoBanner.Configure";

    /// <summary>
    /// Gets the session cookie name used to hide the banner for the rest of the browser session
    /// </summary>
    public static string DismissCookieName => $"{NopCookieDefaults.Prefix}.PromoBanner.Dismissed";

    /// <summary>
    /// Gets the cookie value that means the shopper dismissed the banner
    /// </summary>
    public static string DismissedValue => "1";
}
