using System.Net;
using AwesomeAssertions;
using Nop.Core.Domain.Catalog;
using Nop.Core.Domain.Orders;
using Nop.Services.Catalog;
using Nop.Services.Customers;
using Nop.Services.Orders;
using NUnit.Framework;

namespace Nop.Tests.Nop.Services.Tests.Orders;

[TestFixture]
public class ShoppingCartServiceTests : ServiceTest
{
    private ICustomerService _customerService;
    private IProductAttributeService _productAttributeService;
    private IProductService _productService;
    private IShoppingCartService _shoppingCartService;

    [OneTimeSetUp]
    public void SetUp()
    {
        _customerService = GetService<ICustomerService>();
        _productAttributeService = GetService<IProductAttributeService>();
        _productService = GetService<IProductService>();
        _shoppingCartService = GetService<IShoppingCartService>();
    }

    [Test]
    public async Task RequiredAttributeWarningEncodesTextPromptHtml()
    {
        var customer = await _customerService.GetCustomerByEmailAsync(NopTestsDefaults.AdminEmail);
        var product = new Product
        {
            Name = "XSS cart warning product",
            Price = 10,
            Published = true,
            VisibleIndividually = true,
            OrderMinimumQuantity = 1,
            OrderMaximumQuantity = 10000,
            StockQuantity = 100
        };
        await _productService.InsertProductAsync(product);

        var productAttribute = new ProductAttribute
        {
            Name = "<img src=x onerror=alert(1)>"
        };
        await _productAttributeService.InsertProductAttributeAsync(productAttribute);

        var mapping = new ProductAttributeMapping
        {
            ProductId = product.Id,
            ProductAttributeId = productAttribute.Id,
            TextPrompt = "<script>alert(document.domain)</script>",
            IsRequired = true,
            AttributeControlType = AttributeControlType.DropdownList,
            DisplayOrder = 1
        };
        await _productAttributeService.InsertProductAttributeMappingAsync(mapping);

        try
        {
            var warnings = await _shoppingCartService.GetShoppingCartItemAttributeWarningsAsync(
                customer, ShoppingCartType.ShoppingCart, product);

            warnings.Should().NotBeEmpty();
            warnings.Should().Contain(warning => warning.Contains(WebUtility.HtmlEncode(mapping.TextPrompt)));
            warnings.Should().NotContain(warning => warning.Contains("<script>"));
            warnings.Should().NotContain(warning => warning.Contains("<img src=x"));
        }
        finally
        {
            await _productAttributeService.DeleteProductAttributeMappingAsync(mapping);
            await _productAttributeService.DeleteProductAttributeAsync(productAttribute);
            await _productService.DeleteProductAsync(product);
        }
    }

    [Test]
    public async Task RequiredAttributeWarningEncodesAttributeNameWhenTextPromptIsEmpty()
    {
        var customer = await _customerService.GetCustomerByEmailAsync(NopTestsDefaults.AdminEmail);
        var product = new Product
        {
            Name = "XSS cart warning product name fallback",
            Price = 10,
            Published = true,
            VisibleIndividually = true,
            OrderMinimumQuantity = 1,
            OrderMaximumQuantity = 10000,
            StockQuantity = 100
        };
        await _productService.InsertProductAsync(product);

        var productAttribute = new ProductAttribute
        {
            Name = "<img src=x onerror=alert(1)>"
        };
        await _productAttributeService.InsertProductAttributeAsync(productAttribute);

        var mapping = new ProductAttributeMapping
        {
            ProductId = product.Id,
            ProductAttributeId = productAttribute.Id,
            TextPrompt = string.Empty,
            IsRequired = true,
            AttributeControlType = AttributeControlType.DropdownList,
            DisplayOrder = 1
        };
        await _productAttributeService.InsertProductAttributeMappingAsync(mapping);

        try
        {
            var warnings = await _shoppingCartService.GetShoppingCartItemAttributeWarningsAsync(
                customer, ShoppingCartType.ShoppingCart, product);

            warnings.Should().NotBeEmpty();
            warnings.Should().Contain(warning => warning.Contains(WebUtility.HtmlEncode(productAttribute.Name)));
            warnings.Should().NotContain(warning => warning.Contains("<img src=x"));
        }
        finally
        {
            await _productAttributeService.DeleteProductAttributeMappingAsync(mapping);
            await _productAttributeService.DeleteProductAttributeAsync(productAttribute);
            await _productService.DeleteProductAsync(product);
        }
    }
}
