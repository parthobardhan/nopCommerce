using AwesomeAssertions;
using Nop.Core.Domain.Catalog;
using Nop.Core.Domain.Media;
using Nop.Core.Domain.Orders;
using Nop.Data;
using Nop.Services.Catalog;
using Nop.Services.Media;
using Nop.Services.Orders;
using NUnit.Framework;

namespace Nop.Tests.Nop.Services.Tests.Orders;

[TestFixture]
public class OrderServiceTests : ServiceTest
{
    private IOrderService _orderService;
    private IProductService _productService;
    private IDownloadService _downloadService;

    [OneTimeSetUp]
    public void SetUp()
    {
        _orderService = GetService<IOrderService>();
        _productService = GetService<IProductService>();
        _downloadService = GetService<IDownloadService>();
    }

    private async Task<Download> InsertDownloadAsync()
    {
        var download = new Download
        {
            DownloadGuid = Guid.NewGuid(),
            UseDownloadUrl = false,
            DownloadBinary = [1, 2, 3],
            ContentType = "application/octet-stream",
            Filename = "license",
            Extension = ".bin",
            IsNew = true
        };

        await _downloadService.InsertDownloadAsync(download);
        return download;
    }

    [Test]
    public async Task ItShouldReturnNullOrderWhenOrderIdIsZero()
    {
        var order = await _orderService.GetOrderByIdAsync(0);
        order.Should().BeNull();
    }

    [Test]
    public async Task ItShouldReturnEmptyOrdersWhenOrderIdsNull()
    {
        var orders = await _orderService.GetOrdersByIdsAsync(null);
        orders.Count.Should().Be(0);
    }

    [Test]
    public async Task ItShouldReturnEmptyOrdersWhenOrderIdsEmpty()
    {
        var orders = await _orderService.GetOrdersByIdsAsync(Array.Empty<int>());
        orders.Count.Should().Be(0);
    }

    [Test]
    public async Task ItShouldReturnOrdersByIds()
    {
        var orders = await _orderService.GetOrdersByIdsAsync([1, 2]);
        orders.Count.Should().Be(2);
    }

    [Test]
    public async Task ItShouldReturnNullWhenGuidIsEmpty()
    {
        var order = await _orderService.GetOrderByGuidAsync(Guid.Empty);
        order.Should().BeNull();
    }

    [Test]
    public async Task ItShouldGetOrderByGuidWhenGuidNotEmpty()
    {
        var order = await _orderService.GetOrderByIdAsync(1);

        var foundedOrder = await _orderService.GetOrderByGuidAsync(order.OrderGuid);
        foundedOrder.Id.Should().Be(order.Id);
    }

    [Test]
    public void ItShouldThrowExceptionIfOrderIsNullWhenDeleteOrder()
    {
        Assert.Throws(typeof(AggregateException), () => _orderService.DeleteOrderAsync(null).Wait());
    }

    [Test]
    public async Task ItShouldDeleteOrder()
    {
        var order = await _orderService.GetOrderByIdAsync(1);
        await _orderService.DeleteOrderAsync(order);

        order.Deleted.Should().BeTrue();
        order = await GetService<IRepository<Order>>().GetByIdAsync(1);
        order.Should().NotBeNull();
        order.Deleted = false;
        await _orderService.UpdateOrderAsync(order);
    }

    [Test]
    public void ItShouldThrowIfOrderIsNullWhenInsertOrder()
    {
        Assert.Throws<AggregateException>(() => _orderService.InsertOrderAsync(null).Wait());
    }

    [Test]
    public async Task ItShouldInsertOrder()
    {
        var order = new Order
        {
            CustomOrderNumber = string.Empty,
            CustomerId = 1,
            BillingAddressId = 1
        };

        await _orderService.InsertOrderAsync(order);
        order.Id.Should().BeGreaterThan(0);
        await GetService<IRepository<Order>>().DeleteAsync(order);
    }

    [Test]
    public void ItShouldThrowIfOrderIsNullWhenUpdateOrder()
    {
        Assert.Throws<AggregateException>(() => _orderService.UpdateOrderAsync(null).Wait());
    }

    [Test]
    public async Task VendorCanAttachUnusedDownloadAsLicense()
    {
        var download = await InsertDownloadAsync();
        var orderItem = await _orderService.GetOrderItemByIdAsync(1);

        (await _orderService.CanVendorAttachLicenseDownloadAsync(download.Id, 1, orderItem)).Should().BeTrue();

        await _downloadService.DeleteDownloadAsync(download);
    }

    [Test]
    public async Task VendorCannotAttachAnotherVendorsProductDownloadAsLicense()
    {
        var download = await InsertDownloadAsync();
        var product = new Product
        {
            Name = "Other vendor paid file",
            VendorId = 2,
            DownloadId = download.Id,
            Published = true
        };
        await _productService.InsertProductAsync(product);

        var orderItem = await _orderService.GetOrderItemByIdAsync(1);
        (await _orderService.CanVendorAttachLicenseDownloadAsync(download.Id, 1, orderItem)).Should().BeFalse();

        await GetService<IRepository<Product>>().DeleteAsync(product);
        await _downloadService.DeleteDownloadAsync(download);
    }

    [Test]
    public async Task VendorCannotAttachAnotherVendorsSampleDownloadAsLicense()
    {
        var download = await InsertDownloadAsync();
        var product = new Product
        {
            Name = "Other vendor sample file",
            VendorId = 2,
            SampleDownloadId = download.Id,
            Published = true
        };
        await _productService.InsertProductAsync(product);

        var orderItem = await _orderService.GetOrderItemByIdAsync(1);
        (await _orderService.CanVendorAttachLicenseDownloadAsync(download.Id, 1, orderItem)).Should().BeFalse();

        await GetService<IRepository<Product>>().DeleteAsync(product);
        await _downloadService.DeleteDownloadAsync(download);
    }

    [Test]
    public async Task VendorCanAttachOwnProductDownloadAsLicense()
    {
        var download = await InsertDownloadAsync();
        var product = new Product
        {
            Name = "Own vendor paid file",
            VendorId = 1,
            DownloadId = download.Id,
            Published = true
        };
        await _productService.InsertProductAsync(product);

        var orderItem = await _orderService.GetOrderItemByIdAsync(1);
        (await _orderService.CanVendorAttachLicenseDownloadAsync(download.Id, 1, orderItem)).Should().BeTrue();

        await GetService<IRepository<Product>>().DeleteAsync(product);
        await _downloadService.DeleteDownloadAsync(download);
    }

    [Test]
    public async Task VendorCanResaveExistingLicense()
    {
        var download = await InsertDownloadAsync();
        var victimProduct = new Product
        {
            Name = "Victim paid file",
            VendorId = 2,
            DownloadId = download.Id,
            Published = true
        };
        await _productService.InsertProductAsync(victimProduct);

        var orderItem = await _orderService.GetOrderItemByIdAsync(1);
        var originalLicenseDownloadId = orderItem.LicenseDownloadId;
        orderItem.LicenseDownloadId = download.Id;

        (await _orderService.CanVendorAttachLicenseDownloadAsync(download.Id, 1, orderItem)).Should().BeTrue();

        orderItem.LicenseDownloadId = originalLicenseDownloadId;
        await GetService<IRepository<Product>>().DeleteAsync(victimProduct);
        await _downloadService.DeleteDownloadAsync(download);
    }

    [Test]
    public async Task VendorCannotAttachAnotherVendorsOrderLicense()
    {
        var download = await InsertDownloadAsync();
        var otherProduct = new Product
        {
            Name = "Other vendor SKU",
            VendorId = 2,
            Published = true
        };
        await _productService.InsertProductAsync(otherProduct);

        var otherItem = new OrderItem
        {
            OrderItemGuid = Guid.NewGuid(),
            OrderId = 1,
            ProductId = otherProduct.Id,
            Quantity = 1,
            LicenseDownloadId = download.Id
        };
        await _orderService.InsertOrderItemAsync(otherItem);

        var orderItem = await _orderService.GetOrderItemByIdAsync(1);
        (await _orderService.CanVendorAttachLicenseDownloadAsync(download.Id, 1, orderItem)).Should().BeFalse();

        await _orderService.DeleteOrderItemAsync(otherItem);
        await GetService<IRepository<Product>>().DeleteAsync(otherProduct);
        await _downloadService.DeleteDownloadAsync(download);
    }
}