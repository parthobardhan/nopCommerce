---
name: write-e2e-tests
description: Write browser UI automation and end-to-end tests for the nopCommerce storefront and admin using Playwright for .NET with NUnit. Use when asked for UI tests, browser tests, end-to-end checkout tests, accessibility checks, or to convert an observed browser session into a test.
---

# Write end-to-end tests

Browser tests live in `src/Tests/Nop.E2E.Tests` and use `Microsoft.Playwright.NUnit`. They run against a live nopCommerce instance (the Docker stack from `docker-compose.yml`, default `http://localhost`). Override with the `NOP_BASE_URL` environment variable.

## Steps

1. Confirm the target is reachable: `curl -sf $NOP_BASE_URL`. If not, stop and say so; do not write tests against guessed markup.
2. Explore the flow in the browser first and read the real DOM. Derive selectors from what is on the page, not from memory.
3. Write the scenario as user-visible steps with an expected outcome at each step.
4. Implement one test per user journey in `src/Tests/Nop.E2E.Tests/<Area>/<Journey>Tests.cs`, deriving from `NopPageTest`.
5. Run it headed once to watch it, then headless.

## Selector order

1. `Page.GetByRole(...)` with an accessible name.
2. `Page.GetByLabel(...)` / `GetByPlaceholder(...)` for form fields.
3. Stable nopCommerce classes and ids (`.product-box`, `#add-to-cart-button-<id>`, `#checkout`).
4. Never positional XPath, never `nth-child`, never generated ids.

## Shape

```csharp
using Microsoft.Playwright;
using NUnit.Framework;

namespace Nop.E2E.Tests.Checkout;

[TestFixture]
public class GuestCheckoutTests : NopPageTest
{
    [Test]
    public async Task GuestCanAddProductToCart()
    {
        await Page.GotoAsync(BaseUrl);
        // act through visible UI, assert with Expect(...)
    }
}
```

## Rules

- Assert with `Expect(locator).ToBeVisibleAsync()` / `ToHaveTextAsync()`. Playwright auto-waits; never add `Task.Delay` or fixed sleeps.
- End-to-end checkout tests assert both the storefront confirmation **and** the resulting admin order record.
- Each test creates the data it needs (a guest session, a cart). Do not depend on another test having run.
- Flaky is a bug. If a test passes on retry, report it as flaky with the failing step; do not add retries to hide it.
