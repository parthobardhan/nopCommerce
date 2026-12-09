---
name: write-integration-tests
description: Write NUnit integration tests that exercise real nopCommerce services through dependency injection against the seeded in-memory SQLite database. Use when asked for integration tests, service tests, ServiceTest, WebTest, order totals, discounts, tax, shipping, gift cards, or regression tests, and after the write-unit-tests skill finishes.
---

# Write integration tests

An integration test resolves real services with `GetService<T>()` and runs them against the in-memory SQLite database that `BaseNopTest` installs once per process, with nopCommerce sample data. It derives from `ServiceTest` (services) or `WebTest` (web and admin). The database is shared by every fixture in the run.

This skill runs after `write-unit-tests`. Read it when that skill hands off, or when the class under test needs a repository, `IWorkContext`, or `GetService<T>()`.

Reference fixture: `src/Tests/Nop.Tests/Nop.Services.Tests/Orders/OrderTotalCalculationServiceTests.cs`.

## Steps

1. Read the service and name the interaction (for example: discount applied before a gift card on an order total). If a fixture already exists for that service, extend it.
2. Write the plan first: scenario, seeded rows used, settings changed, entities created, expected exact amounts. Do this before any code.
3. Put the file at `src/Tests/Nop.Tests/Nop.Services.Tests/<Area>/<Service>Tests.cs` (web and admin under `Nop.Web.Tests/`, deriving from `WebTest`). Namespace is file-scoped and mirrors the folder: `Nop.Tests.Nop.Services.Tests.Orders`.
4. In `[SetUp]`, resolve services and change only the settings the scenario needs. In `[TearDown]`, restore every setting and delete every entity the test created.
5. Run the fixture, then the area it lives in, and report pass/fail per test.

## Shape

```csharp
using AwesomeAssertions;
using Nop.Services.Orders;
using NUnit.Framework;

namespace Nop.Tests.Nop.Services.Tests.Orders;

[TestFixture]
public class GiftCardWithDiscountTests : ServiceTest
{
    private IOrderTotalCalculationService _orderTotalCalcService;

    [SetUp]
    public async Task SetUp()
    {
        _orderTotalCalcService = GetService<IOrderTotalCalculationService>();
    }

    [TearDown]
    public async Task TearDown()
    {
        // restore every setting and delete every entity created above
    }

    [Test]
    public async Task ShouldApplyDiscountBeforeGiftCardWhenBothPresent()
    {
        // arrange from seeded SKUs, act through the real service, assert exact decimals
    }
}
```

## What the base classes already do

Do not re-bootstrap the host, the database, or the DI container.

- `BaseNopTest` builds one static `ServiceProvider`, points `DataProviderType.Unknown` at the SQLite connection string, and calls `IInstallationService.InstallAsync` with `InstallSampleData = true`. `GetService<T>()` is `GetRequiredService<T>()` on that provider.
- `ServiceTest` registers the test plugins in its constructor: `FixedTaxRateTest`, `FixedRateTestShippingRateComputationMethod`, `Payments.TestMethod`, `TestDiscountRequirementRule`, `CurrencyExchange.TestProvider`, `PickupPoint.TestProvider`. It also sets the active tax provider to `FixedTaxRateTest`.
- `WebTest` registers `TestWidgetPlugin` only. Use it for factories, validators, and admin code that needs the web service graph.
- `TestAuthenticationService.GetAuthenticatedCustomerAsync` returns the seeded admin. Email and password are `NopTestsDefaults.AdminEmail` (`test@nopCommerce.com`) and `NopTestsDefaults.AdminPassword` (`test_password`).

## Seeded data

Reuse sample data. Do not insert a second copy of a product the installer already created.

- Products by SKU: `FR_451_RB`, `FIRST_PRP`. Load them with `IProductService.GetProductBySkuAsync`.
- The admin customer: `GetService<ICustomerService>().GetCustomerByEmailAsync(NopTestsDefaults.AdminEmail)`.
- Checkout attribute id `1` is the seeded attribute `OrderTotalCalculationServiceTests` reads.

Insert a product, discount, or gift card only when the scenario needs a value the sample set does not have. Give it a name you can find again (`"Product name 1"`, `"Discount 1"`) and delete every row with that name in `[TearDown]`, including rows left by a failed assertion.

## Settings and cleanup

Settings objects from `GetService<TSettings>()` are the live instances. Mutating a property does nothing durable until `ISettingService.SaveSettingAsync`. Save in `[SetUp]`, and in `[TearDown]` put the property back and save again.

Copy the restore list from `OrderTotalCalculationServiceTests.TearDown`: clear shipping methods added for the test, reset tax flags, set `AdditionalShippingCharge` and `IsFreeShipping` back on `FR_451_RB` and `FIRST_PRP`, and delete discounts and products the test inserted.

Prefer `[SetUp]` / `[TearDown]` when a test edits seeded rows or settings. `[OneTimeSetUp]` / `[OneTimeTearDown]` is only for entities the whole fixture shares and no test leaves dirty (see `GiftCardServiceTests`). A failed test still has to leave the database as it found it.

## CRUD fixtures

When the behavior under test is insert, update, get, delete on one entity, derive from `ServiceTest<TEntity>` and override `CrudData`. `ServiceTest<TEntity>.TestCrudAsync` already asserts the round trip, including `ISoftDeletedEntity.Deleted`. See `TaxCategoryServiceTests`. Do not add a second test that repeats that round trip.

## Rules

- Never open SQL Server, MySQL, PostgreSQL, or the Docker database. `SetDataProviderType` can point at them; integration tests stay on the SQLite default.
- Money is `decimal` with an `M` literal. Assert the exact amount.
- One behavior per test. Name it `Can<Behavior>` or `Should<Outcome>When<Condition>`, matching the file you are editing.
- Every test asserts on observable behavior. Do not assert that a service returned an object you just inserted unless the assertion is about a calculated field.
- When a test fails, report whether the service or the expectation is wrong. Do not edit the expected value to match the output.
- Browser journeys belong to `.cursor/skills/write-e2e-tests/SKILL.md`. Do not start Playwright from this skill.

## Regression tests

A regression test pins a bug. It is only a regression test if it fails on the code before the fix.

- Name it after the defect (`ShouldNotReissueGiftCardsWhenOrderIsEdited`). Put the ticket key in the name or a one-line comment.
- If the fix is already in the tree, check out the parent commit, run the test, and confirm it fails. Report that result. If you cannot show the failure, say the test is a characterization test, not a regression test.

## Running

`dotnet` lives at `~/.dotnet/dotnet` and may not be on `PATH`.

```bash
~/.dotnet/dotnet test src/Tests/Nop.Tests --filter "FullyQualifiedName~<ClassName>"
~/.dotnet/dotnet test src/Tests/Nop.Tests --filter "FullyQualifiedName~Nop.Tests.Nop.Services.Tests.<Area>"
```

The second command is required. It is how leaked settings and seeded-row edits show up. Add `--collect:"XPlat Code Coverage"` when coverage was requested.
