using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Plugin.Widgets.PromoBanner.Models;
using Nop.Services.Configuration;
using Nop.Web.Framework.Components;

namespace Nop.Plugin.Widgets.PromoBanner.Components;

/// <summary>
/// Represents the view component to display the promo banner
/// </summary>
public class WidgetPromoBannerViewComponent : NopViewComponent
{
    #region Fields

    private readonly ISettingService _settingService;
    private readonly IStoreContext _storeContext;

    #endregion

    #region Ctor

    public WidgetPromoBannerViewComponent(ISettingService settingService,
        IStoreContext storeContext)
    {
        _settingService = settingService;
        _storeContext = storeContext;
    }

    #endregion

    #region Methods

    /// <summary>
    /// Invoke view component
    /// </summary>
    /// <param name="widgetZone">Widget zone name</param>
    /// <param name="additionalData">Additional data</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the view component result
    /// </returns>
    public async Task<IViewComponentResult> InvokeAsync(string widgetZone, object additionalData)
    {
        var store = await _storeContext.GetCurrentStoreAsync();
        var settings = await _settingService.LoadSettingAsync<PromoBannerSettings>(store.Id);

        if (!settings.Enabled || string.IsNullOrWhiteSpace(settings.Message))
            return Content(string.Empty);

        HttpContext.Request.Cookies.TryGetValue(PromoBannerDefaults.DismissCookieName, out var dismissedCookie);
        if (PromoBannerDismissCookie.IsDismissed(dismissedCookie))
            return Content(string.Empty);

        var model = new PublicInfoModel
        {
            Message = settings.Message,
            CtaText = settings.CtaText,
            CtaUrl = settings.CtaUrl,
            BackgroundColor = string.IsNullOrWhiteSpace(settings.BackgroundColor) ? "#f54e00" : settings.BackgroundColor,
            TextColor = string.IsNullOrWhiteSpace(settings.TextColor) ? "#ffffff" : settings.TextColor,
            DismissCookieName = PromoBannerDefaults.DismissCookieName,
            DismissCookieValue = PromoBannerDefaults.DismissedValue
        };

        return await ViewAsync("~/Plugins/Widgets.PromoBanner/Views/PublicInfo.cshtml", model);
    }

    #endregion
}
