using System.Reflection;
using AwesomeAssertions;
using Nop.Core.Domain.Customers;
using Nop.Services.Security;
using Nop.Web.Areas.Admin.Controllers;
using Nop.Web.Framework.Mvc.Filters;
using NUnit.Framework;

namespace Nop.Tests.Nop.Web.Tests.Admin.Controllers;

[TestFixture]
public class PluginControllerPermissionTests
{
    [Test]
    public void ApplyChanges_RequiresManagePluginsPermission()
    {
        var method = typeof(PluginController).GetMethod(nameof(PluginController.ApplyChanges),
            BindingFlags.Instance | BindingFlags.Public);

        method.Should().NotBeNull();

        var attribute = method.GetCustomAttribute<CheckPermissionAttribute>();
        attribute.Should().NotBeNull(
            "ApplyChanges must require MANAGE_PLUGINS. Without it, any admin-area user (including the default Vendors role) can POST plugin-apply-changes and uninstall/delete queued plugins.");
        attribute.PermissionSystemName.Should().Contain(StandardPermission.Configuration.MANAGE_PLUGINS);
    }

    [Test]
    public void DefaultVendorsRole_CanAccessAdminPanel_ButCannotManagePlugins()
    {
        var configs = new DefaultPermissionConfigManager().AllConfigs;

        var accessAdminPanel = configs.Single(config => config.SystemName == StandardPermission.Security.ACCESS_ADMIN_PANEL);
        accessAdminPanel.DefaultCustomerRoles.Should().Contain(NopCustomerDefaults.VendorsRoleName);

        var managePlugins = configs.Single(config => config.SystemName == StandardPermission.Configuration.MANAGE_PLUGINS);
        managePlugins.DefaultCustomerRoles.Should().Contain(NopCustomerDefaults.AdministratorsRoleName);
        managePlugins.DefaultCustomerRoles.Should().NotContain(NopCustomerDefaults.VendorsRoleName);
    }
}
