using AwesomeAssertions;
using Nop.Plugin.Widgets.PromoBanner;
using Nop.Services.Configuration;
using Nop.Tests.Nop.Services.Tests;
using NUnit.Framework;

namespace Nop.Tests.Nop.Plugin.Widgets.PromoBanner.Tests;

[TestFixture]
public class PromoBannerSettingsTests : ServiceTest
{
    private ISettingService _settingService;
    private PromoBannerSettings _original;
    private bool _existed;

    [SetUp]
    public async Task SetUp()
    {
        _settingService = GetService<ISettingService>();
        var loaded = await _settingService.LoadSettingAsync<PromoBannerSettings>();
        _original = new PromoBannerSettings
        {
            Enabled = loaded.Enabled,
            Message = loaded.Message,
            CtaText = loaded.CtaText,
            CtaUrl = loaded.CtaUrl,
            BackgroundColor = loaded.BackgroundColor,
            TextColor = loaded.TextColor
        };
        _existed = await _settingService.SettingExistsAsync(loaded, x => x.Enabled)
            || await _settingService.SettingExistsAsync(loaded, x => x.Message)
            || await _settingService.SettingExistsAsync(loaded, x => x.CtaText)
            || await _settingService.SettingExistsAsync(loaded, x => x.CtaUrl)
            || await _settingService.SettingExistsAsync(loaded, x => x.BackgroundColor)
            || await _settingService.SettingExistsAsync(loaded, x => x.TextColor);
    }

    [TearDown]
    public async Task TearDown()
    {
        await _settingService.DeleteSettingAsync<PromoBannerSettings>();
        if (_existed)
            await _settingService.SaveSettingAsync(_original);
    }

    [Test]
    public async Task CanRoundtripPromoBannerSettings()
    {
        var settings = new PromoBannerSettings
        {
            Enabled = true,
            Message = "Session sale",
            CtaText = "Shop",
            CtaUrl = "/computers",
            BackgroundColor = "#f54e00",
            TextColor = "#ffffff"
        };

        await _settingService.SaveSettingAsync(settings);

        var loaded = await _settingService.LoadSettingAsync<PromoBannerSettings>();
        loaded.Enabled.Should().BeTrue();
        loaded.Message.Should().Be("Session sale");
        loaded.CtaText.Should().Be("Shop");
        loaded.CtaUrl.Should().Be("/computers");
        loaded.BackgroundColor.Should().Be("#f54e00");
        loaded.TextColor.Should().Be("#ffffff");
    }
}
