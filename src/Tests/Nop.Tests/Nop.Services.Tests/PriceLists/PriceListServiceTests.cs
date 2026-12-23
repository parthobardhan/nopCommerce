using AwesomeAssertions;
using Nop.Core.Domain.Catalog;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.PriceLists;
using Nop.Core.Domain.Stores;
using Nop.Services.Catalog;
using Nop.Services.PriceLists;
using NUnit.Framework;

namespace Nop.Tests.Nop.Services.Tests.PriceLists;

[TestFixture]
public class PriceListServiceTests : ServiceTest
{
    private IPriceListService _priceListService;
    private IProductService _productService;
    private IPriceCalculationService _priceCalculationService;

    [OneTimeSetUp]
    public void SetUp()
    {
        _priceListService = GetService<IPriceListService>();
        _productService = GetService<IProductService>();
        _priceCalculationService = GetService<IPriceCalculationService>();
    }

    [Test]
    public async Task VendorHasAccessToEmptyPriceList()
    {
        var priceList = await InsertPriceListAsync("Vendor access empty");

        try
        {
            (await _priceListService.HasVendorAccessToPriceListAsync(priceList, 1)).Should().BeTrue();
        }
        finally
        {
            await _priceListService.DeletePriceListAsync(priceList);
        }
    }

    [Test]
    public async Task VendorDoesNotHaveAccessToPriceListWithStoreProduct()
    {
        var product = await _productService.GetProductBySkuAsync("BP_20_WSP");
        product.Should().NotBeNull();
        product.VendorId.Should().Be(0);

        var priceList = await InsertPriceListAsync("Vendor access store product");
        await _priceListService.InsertPriceListItemAsync(new PriceListItem
        {
            PriceListId = priceList.Id,
            ProductId = product.Id,
            ManualPrice = 0
        });

        try
        {
            (await _priceListService.HasVendorAccessToPriceListAsync(priceList, 1)).Should().BeFalse();
        }
        finally
        {
            await _priceListService.DeletePriceListAsync(priceList);
        }
    }

    [Test]
    public async Task VendorHasAccessToPriceListWithOwnProduct()
    {
        var product = await _productService.GetProductBySkuAsync("BP_20_WSP");
        product.Should().NotBeNull();
        var originalVendorId = product.VendorId;
        product.VendorId = 42;
        await _productService.UpdateProductAsync(product);

        var priceList = await InsertPriceListAsync("Vendor access own product");
        await _priceListService.InsertPriceListItemAsync(new PriceListItem
        {
            PriceListId = priceList.Id,
            ProductId = product.Id
        });

        try
        {
            (await _priceListService.HasVendorAccessToPriceListAsync(priceList, 42)).Should().BeTrue();
            (await _priceListService.HasVendorAccessToPriceListAsync(priceList, 1)).Should().BeFalse();
        }
        finally
        {
            await _priceListService.DeletePriceListAsync(priceList);
            product.VendorId = originalVendorId;
            await _productService.UpdateProductAsync(product);
        }
    }

    [Test]
    public async Task ManualPriceZeroIsUsedAsFinalPrice()
    {
        var product = await _productService.GetProductBySkuAsync("BP_20_WSP");
        product.Should().NotBeNull();
        product.Price.Should().BeGreaterThan(0);

        var priceList = await InsertPriceListAsync("Zero manual price");
        await _priceListService.InsertPriceListItemAsync(new PriceListItem
        {
            PriceListId = priceList.Id,
            ProductId = product.Id,
            ManualPrice = 0
        });

        try
        {
            var (_, finalPrice, _, _) = await _priceCalculationService.GetFinalPriceAsync(
                product, new Customer(), new Store(), 0, false);

            finalPrice.Should().Be(0);
        }
        finally
        {
            await _priceListService.DeletePriceListAsync(priceList);
        }
    }

    private async Task<PriceList> InsertPriceListAsync(string name)
    {
        var priceList = new PriceList
        {
            Name = name,
            Active = true,
            PriceCalculationType = PriceCalculationTypeEnum.FixedPrice,
            PriceCalculationValue = 0,
            Priority = 0
        };

        await _priceListService.InsertPriceListAsync(priceList);
        return priceList;
    }
}
