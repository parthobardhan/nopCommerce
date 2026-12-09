using System.Text.RegularExpressions;
using Microsoft.Playwright;
using NUnit.Framework;

namespace Nop.E2E.Tests.Checkout;

[TestFixture]
public class GuestCheckoutSmokeTests : NopPageTest
{
    private const string ProductName = "Fahrenheit 451 by Ray Bradbury";

    [Test]
    public async Task GuestCanFindProductAndAddItToCart()
    {
        await Page.GotoAsync(BaseUrl);

        await Page.GetByPlaceholder("Search store").FillAsync("Fahrenheit");
        await Page.GetByRole(AriaRole.Button, new() { Name = "Search" }).ClickAsync();

        var productLink = Page.GetByRole(AriaRole.Link, new() { Name = ProductName, Exact = true });
        await Expect(productLink).ToBeVisibleAsync();
        await productLink.ClickAsync();

        await Page.Locator("[id^='add-to-cart-button-']").ClickAsync();
        await Expect(Page.Locator(".bar-notification.success")).ToBeVisibleAsync();

        await Page.GotoAsync($"{BaseUrl}/cart");
        await Expect(Page.Locator(".cart .product-name")).ToHaveTextAsync(new Regex(ProductName));
    }
}
