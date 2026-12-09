namespace Nop.Plugin.Widgets.PromoBanner;

/// <summary>
/// Parses the promo banner dismiss session cookie
/// </summary>
public static class PromoBannerDismissCookie
{
    /// <summary>
    /// Returns true only when the cookie value is the exact dismissed sentinel
    /// </summary>
    /// <param name="cookieValue">Raw cookie value from the request, or null when the cookie is missing</param>
    /// <returns>True when the shopper dismissed the banner for this browser session</returns>
    public static bool IsDismissed(string cookieValue)
    {
        return cookieValue == PromoBannerDefaults.DismissedValue;
    }
}
