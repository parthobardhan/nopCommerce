using System.Reflection;
using System.Text.RegularExpressions;
using AwesomeAssertions;
using Nop.Core.Domain.Customers;
using Nop.Services.Security;
using Nop.Web.Areas.Admin.Controllers;
using Nop.Web.Framework.Mvc.Filters;
using NUnit.Framework;

namespace Nop.Tests.Nop.Web.Tests.Admin.Controllers;

[TestFixture]
public class ProductVideoAddOwnershipTests
{
    [Test]
    public void ProductVideoAdd_RequiresProductCreateEditDeletePermission()
    {
        var method = typeof(ProductController).GetMethod(nameof(ProductController.ProductVideoAdd),
            BindingFlags.Instance | BindingFlags.Public);

        method.Should().NotBeNull();

        var attribute = method.GetCustomAttribute<CheckPermissionAttribute>();
        attribute.Should().NotBeNull();
        attribute.PermissionSystemName.Should().Contain(StandardPermission.Catalog.PRODUCTS_CREATE_EDIT_DELETE);
    }

    [Test]
    public void DefaultVendorsRole_CanCreateEditDeleteProducts()
    {
        var configs = new DefaultPermissionConfigManager().AllConfigs;

        var accessAdminPanel = configs.Single(config => config.SystemName == StandardPermission.Security.ACCESS_ADMIN_PANEL);
        accessAdminPanel.DefaultCustomerRoles.Should().Contain(NopCustomerDefaults.VendorsRoleName);

        var productEdit = configs.Single(config => config.SystemName == StandardPermission.Catalog.PRODUCTS_CREATE_EDIT_DELETE);
        productEdit.DefaultCustomerRoles.Should().Contain(NopCustomerDefaults.VendorsRoleName);
    }

    [Test]
    public void ProductVideoAdd_ChecksVendorOwnershipBeforePingingVideoUrl()
    {
        var sourcePath = FindProductControllerSource();
        sourcePath.Should().NotBeNull("ProductController.cs must be on disk so this test can lock the ownership-before-ping order.");

        var source = File.ReadAllText(sourcePath);
        var match = Regex.Match(source,
            @"public virtual async Task<IActionResult> ProductVideoAdd\(.*?\n    \}",
            RegexOptions.Singleline);

        match.Success.Should().BeTrue("ProductVideoAdd method body should be present in ProductController.cs");

        var methodBody = match.Value;
        var ownershipIndex = methodBody.IndexOf("GetCurrentVendorAsync", StringComparison.Ordinal);
        var pingIndex = methodBody.IndexOf("PingVideoUrlAsync", StringComparison.Ordinal);

        ownershipIndex.Should().BeGreaterThanOrEqualTo(0, "ProductVideoAdd must check vendor ownership");
        pingIndex.Should().BeGreaterThanOrEqualTo(0, "ProductVideoAdd must ping the video URL");
        ownershipIndex.Should().BeLessThan(pingIndex,
            "Vendor ownership must be checked before PingVideoUrlAsync. Otherwise a vendor can SSRF any URL using another product's id and read the exception as a status oracle.");
    }

    private static string FindProductControllerSource()
    {
        var relativePath = Path.Combine("src", "Presentation", "Nop.Web", "Areas", "Admin", "Controllers", "ProductController.cs");
        var directory = new DirectoryInfo(TestContext.CurrentContext.WorkDirectory);

        while (directory != null)
        {
            var candidate = Path.Combine(directory.FullName, relativePath);
            if (File.Exists(candidate))
                return candidate;

            directory = directory.Parent;
        }

        return null;
    }
}
