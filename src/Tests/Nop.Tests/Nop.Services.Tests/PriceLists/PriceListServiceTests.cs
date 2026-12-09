using AwesomeAssertions;
using Nop.Core.Domain.Catalog;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.PriceLists;
using Nop.Core.Domain.Stores;
using Nop.Services.Catalog;
using Nop.Services.Customers;
using Nop.Services.PriceLists;
using NUnit.Framework;

namespace Nop.Tests.Nop.Services.Tests.PriceLists;

[TestFixture]
public class PriceListServiceTests : ServiceTest
{
    private IPriceListService _priceListService;
    private IPriceCalculationService _priceCalculationService;
    private IProductService _productService;
    private ICustomerService _customerService;

    [OneTimeSetUp]
    public void SetUp()
    {
        _priceListService = GetService<IPriceListService>();
        _priceCalculationService = GetService<IPriceCalculationService>();
        _productService = GetService<IProductService>();
        _customerService = GetService<ICustomerService>();
    }

    [Test]
    public void ApplyAdjustmentPriceShouldNotThrowWhenCalculationTypeIsUnknown()
    {
        var product = new Product { Price = 50m };
        var priceList = new PriceList
        {
            PriceCalculationTypeId = 9,
            PriceCalculationValue = 10
        };

        var action = () => _priceListService.ApplyAdjustmentPrice(product, priceList);

        action.Should().NotThrow();
        action().Should().Be(50m);
    }

    [Test]
    public void ApplyAdjustmentPriceShouldApplyPercentageDecrease()
    {
        var product = new Product { Price = 100m };
        var priceList = new PriceList
        {
            PriceCalculationTypeId = (int)PriceCalculationTypeEnum.PercentageDecrease,
            PriceCalculationValue = 10
        };

        _priceListService.ApplyAdjustmentPrice(product, priceList).Should().Be(90m);
    }

    [Test]
    public async Task GetFinalPriceShouldNotThrowWhenApplicableListHasUnknownCalculationType()
    {
        var product = await _productService.GetProductBySkuAsync("BP_20_WSP");
        var catalogPrice = product.Price;
        var customer = await _customerService.GetCustomerByEmailAsync(NopTestsDefaults.AdminEmail);
        var store = new Store();

        var priceList = new PriceList
        {
            Name = "Invalid calculation type",
            Active = true,
            PriceCalculationTypeId = 9,
            PriceCalculationValue = 10,
            Priority = 0
        };

        await _priceListService.InsertPriceListAsync(priceList);
        await _priceListService.InsertPriceListItemAsync(new PriceListItem
        {
            PriceListId = priceList.Id,
            ProductId = product.Id
        });

        try
        {
            var action = async () => await _priceCalculationService.GetFinalPriceAsync(product, customer, store, 0, false);
            await action.Should().NotThrowAsync();

            var (_, finalPrice, _, _) = await _priceCalculationService.GetFinalPriceAsync(product, customer, store, 0, false);
            finalPrice.Should().Be(catalogPrice);
        }
        finally
        {
            var items = await _priceListService.GetPriceListItemsByPriceListIdAsync(priceList.Id);
            foreach (var item in items)
                await _priceListService.DeletePriceListItemAsync(item);

            await _priceListService.DeletePriceListAsync(priceList);
        }
    }
}
