using Nop.Core.Domain.Cms;
using Nop.Plugin.Widgets.PromoBanner.Components;
using Nop.Services.Cms;
using Nop.Services.Configuration;
using Nop.Services.Localization;
using Nop.Services.Plugins;
using Nop.Web.Framework.Infrastructure;
using Nop.Web.Framework.Mvc.Routing;

namespace Nop.Plugin.Widgets.PromoBanner;

/// <summary>
/// Represents promo banner widget
/// </summary>
public class PromoBannerPlugin : BasePlugin, IWidgetPlugin
{
    #region Fields

    private readonly ILocalizationService _localizationService;
    private readonly INopUrlHelper _nopUrlHelper;
    private readonly ISettingService _settingService;
    private readonly WidgetSettings _widgetSettings;

    #endregion

    #region Ctor

    public PromoBannerPlugin(ILocalizationService localizationService,
        INopUrlHelper nopUrlHelper,
        ISettingService settingService,
        WidgetSettings widgetSettings)
    {
        _localizationService = localizationService;
        _nopUrlHelper = nopUrlHelper;
        _settingService = settingService;
        _widgetSettings = widgetSettings;
    }

    #endregion

    #region Methods

    /// <summary>
    /// Gets widget zones where this widget should be rendered
    /// </summary>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the widget zones
    /// </returns>
    public Task<IList<string>> GetWidgetZonesAsync()
    {
        return Task.FromResult<IList<string>>(new List<string> { PublicWidgetZones.HomepageTop });
    }

    /// <summary>
    /// Gets a configuration page URL
    /// </summary>
    public override string GetConfigurationPageUrl()
    {
        return _nopUrlHelper.RouteUrl(PromoBannerDefaults.ConfigurationRouteName);
    }

    /// <summary>
    /// Gets a name of a view component for displaying widget
    /// </summary>
    /// <param name="widgetZone">Name of the widget zone</param>
    /// <returns>View component name</returns>
    public Type GetWidgetViewComponent(string widgetZone)
    {
        return typeof(WidgetPromoBannerViewComponent);
    }

    /// <summary>
    /// Install plugin
    /// </summary>
    /// <returns>A task that represents the asynchronous operation</returns>
    public override async Task InstallAsync()
    {
        await _settingService.SaveSettingAsync(new PromoBannerSettings
        {
            Enabled = false,
            Message = "Free shipping on orders over $50!",
            CtaText = "Shop now",
            CtaUrl = "/",
            BackgroundColor = "#f54e00",
            TextColor = "#ffffff"
        });

        if (!_widgetSettings.ActiveWidgetSystemNames.Contains(PromoBannerDefaults.SystemName))
        {
            _widgetSettings.ActiveWidgetSystemNames.Add(PromoBannerDefaults.SystemName);
            await _settingService.SaveSettingAsync(_widgetSettings);
        }

        await _localizationService.AddOrUpdateLocaleResourceAsync(new Dictionary<string, string>
        {
            ["Plugins.Widgets.PromoBanner.Enabled"] = "Enabled",
            ["Plugins.Widgets.PromoBanner.Enabled.Hint"] = "Check to display the promo banner on the homepage.",
            ["Plugins.Widgets.PromoBanner.Message"] = "Message",
            ["Plugins.Widgets.PromoBanner.Message.Hint"] = "Enter the promo banner message text.",
            ["Plugins.Widgets.PromoBanner.Message.Required"] = "Message is required",
            ["Plugins.Widgets.PromoBanner.CtaText"] = "CTA text",
            ["Plugins.Widgets.PromoBanner.CtaText.Hint"] = "Enter call-to-action button text. Leave empty to hide the button.",
            ["Plugins.Widgets.PromoBanner.CtaUrl"] = "CTA URL",
            ["Plugins.Widgets.PromoBanner.CtaUrl.Hint"] = "Enter the URL for the call-to-action button.",
            ["Plugins.Widgets.PromoBanner.CtaUrl.Required"] = "CTA URL is required when CTA text is set",
            ["Plugins.Widgets.PromoBanner.BackgroundColor"] = "Background color",
            ["Plugins.Widgets.PromoBanner.BackgroundColor.Hint"] = "Enter banner background color as a hex value (e.g. #f54e00).",
            ["Plugins.Widgets.PromoBanner.BackgroundColor.Invalid"] = "Background color must be a valid hex color (e.g. #f54e00)",
            ["Plugins.Widgets.PromoBanner.TextColor"] = "Text color",
            ["Plugins.Widgets.PromoBanner.TextColor.Hint"] = "Enter banner text color as a hex value (e.g. #ffffff).",
            ["Plugins.Widgets.PromoBanner.TextColor.Invalid"] = "Text color must be a valid hex color (e.g. #ffffff)",
            ["Plugins.Widgets.PromoBanner.Dismiss"] = "Dismiss promo banner"
        });

        await base.InstallAsync();
    }

    /// <summary>
    /// Uninstall plugin
    /// </summary>
    /// <returns>A task that represents the asynchronous operation</returns>
    public override async Task UninstallAsync()
    {
        await _settingService.DeleteSettingAsync<PromoBannerSettings>();

        if (_widgetSettings.ActiveWidgetSystemNames.Contains(PromoBannerDefaults.SystemName))
        {
            _widgetSettings.ActiveWidgetSystemNames.Remove(PromoBannerDefaults.SystemName);
            await _settingService.SaveSettingAsync(_widgetSettings);
        }

        await _localizationService.DeleteLocaleResourcesAsync("Plugins.Widgets.PromoBanner");

        await base.UninstallAsync();
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets a value indicating whether to hide this plugin on the widget list page in the admin area
    /// </summary>
    public bool HideInWidgetList => false;

    #endregion
}
