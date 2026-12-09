using Microsoft.Playwright;
using NUnit.Framework;

namespace Nop.E2E.Tests.Widgets;

[TestFixture]
public class PromoBannerDismissTests : NopPageTest
{
    [Test]
    public async Task ShopperCanDismissPromoBannerForTheBrowserSession()
    {
        await Page.GotoAsync(BaseUrl);

        var banner = Page.Locator(".promo-banner");
        if (await banner.CountAsync() == 0)
            Assert.Ignore("Homepage promo banner is missing. Install Widgets.PromoBanner and enable it with a message on this store.");

        await Expect(banner).ToBeVisibleAsync();

        await Page.GetByRole(AriaRole.Button, new() { Name = "Dismiss promo banner" }).ClickAsync();
        await Expect(banner).ToHaveCountAsync(0);

        await Page.ReloadAsync();
        await Expect(Page.Locator(".promo-banner")).ToHaveCountAsync(0);

        await using var visitorContext = await Browser.NewContextAsync();
        var visitorPage = await visitorContext.NewPageAsync();
        await visitorPage.GotoAsync(BaseUrl);
        await Expect(visitorPage.Locator(".promo-banner")).ToBeVisibleAsync();
    }
}
