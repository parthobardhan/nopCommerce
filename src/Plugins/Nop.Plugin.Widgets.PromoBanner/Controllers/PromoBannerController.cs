using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Plugin.Widgets.PromoBanner.Models;
using Nop.Services.Configuration;
using Nop.Services.Localization;
using Nop.Services.Messages;
using Nop.Services.Security;
using Nop.Web.Framework;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Mvc.Filters;

namespace Nop.Plugin.Widgets.PromoBanner.Controllers;

[Area(AreaNames.ADMIN)]
[AuthorizeAdmin]
[AutoValidateAntiforgeryToken]
public class PromoBannerController : BasePluginController
{
    #region Fields

    private readonly ILocalizationService _localizationService;
    private readonly INotificationService _notificationService;
    private readonly ISettingService _settingService;
    private readonly IStoreContext _storeContext;

    #endregion

    #region Ctor

    public PromoBannerController(ILocalizationService localizationService,
        INotificationService notificationService,
        ISettingService settingService,
        IStoreContext storeContext)
    {
        _localizationService = localizationService;
        _notificationService = notificationService;
        _settingService = settingService;
        _storeContext = storeContext;
    }

    #endregion

    #region Methods

    [CheckPermission(StandardPermission.Configuration.MANAGE_WIDGETS)]
    public async Task<IActionResult> Configure()
    {
        //load settings for a chosen store scope
        var storeScope = await _storeContext.GetActiveStoreScopeConfigurationAsync();
        var promoBannerSettings = await _settingService.LoadSettingAsync<PromoBannerSettings>(storeScope);

        var model = new ConfigurationModel
        {
            Enabled = promoBannerSettings.Enabled,
            Message = promoBannerSettings.Message,
            CtaText = promoBannerSettings.CtaText,
            CtaUrl = promoBannerSettings.CtaUrl,
            BackgroundColor = promoBannerSettings.BackgroundColor,
            TextColor = promoBannerSettings.TextColor,
            ActiveStoreScopeConfiguration = storeScope
        };

        if (storeScope > 0)
        {
            model.Enabled_OverrideForStore = await _settingService.SettingExistsAsync(promoBannerSettings, x => x.Enabled, storeScope);
            model.Message_OverrideForStore = await _settingService.SettingExistsAsync(promoBannerSettings, x => x.Message, storeScope);
            model.CtaText_OverrideForStore = await _settingService.SettingExistsAsync(promoBannerSettings, x => x.CtaText, storeScope);
            model.CtaUrl_OverrideForStore = await _settingService.SettingExistsAsync(promoBannerSettings, x => x.CtaUrl, storeScope);
            model.BackgroundColor_OverrideForStore = await _settingService.SettingExistsAsync(promoBannerSettings, x => x.BackgroundColor, storeScope);
            model.TextColor_OverrideForStore = await _settingService.SettingExistsAsync(promoBannerSettings, x => x.TextColor, storeScope);
        }

        return View("~/Plugins/Widgets.PromoBanner/Views/Configure.cshtml", model);
    }

    [HttpPost]
    [CheckPermission(StandardPermission.Configuration.MANAGE_WIDGETS)]
    public async Task<IActionResult> Configure(ConfigurationModel model)
    {
        if (!ModelState.IsValid)
            return await Configure();

        var storeScope = await _storeContext.GetActiveStoreScopeConfigurationAsync();
        var promoBannerSettings = await _settingService.LoadSettingAsync<PromoBannerSettings>(storeScope);

        promoBannerSettings.Enabled = model.Enabled;
        promoBannerSettings.Message = model.Message;
        promoBannerSettings.CtaText = model.CtaText;
        promoBannerSettings.CtaUrl = model.CtaUrl;
        promoBannerSettings.BackgroundColor = model.BackgroundColor;
        promoBannerSettings.TextColor = model.TextColor;

        await _settingService.SaveSettingOverridablePerStoreAsync(promoBannerSettings, x => x.Enabled, model.Enabled_OverrideForStore, storeScope, false);
        await _settingService.SaveSettingOverridablePerStoreAsync(promoBannerSettings, x => x.Message, model.Message_OverrideForStore, storeScope, false);
        await _settingService.SaveSettingOverridablePerStoreAsync(promoBannerSettings, x => x.CtaText, model.CtaText_OverrideForStore, storeScope, false);
        await _settingService.SaveSettingOverridablePerStoreAsync(promoBannerSettings, x => x.CtaUrl, model.CtaUrl_OverrideForStore, storeScope, false);
        await _settingService.SaveSettingOverridablePerStoreAsync(promoBannerSettings, x => x.BackgroundColor, model.BackgroundColor_OverrideForStore, storeScope, false);
        await _settingService.SaveSettingOverridablePerStoreAsync(promoBannerSettings, x => x.TextColor, model.TextColor_OverrideForStore, storeScope, false);
        await _settingService.ClearCacheAsync();

        _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Plugins.Saved"));

        return await Configure();
    }

    #endregion
}
