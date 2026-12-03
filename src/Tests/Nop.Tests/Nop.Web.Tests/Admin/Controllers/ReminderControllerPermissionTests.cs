using System.Reflection;
using AwesomeAssertions;
using Nop.Core.Domain.Customers;
using Nop.Services.Security;
using Nop.Web.Areas.Admin.Controllers;
using Nop.Web.Framework.Mvc.Filters;
using NUnit.Framework;

namespace Nop.Tests.Nop.Web.Tests.Admin.Controllers;

[TestFixture]
public class ReminderControllerPermissionTests
{
    [Test]
    public void ReminderActions_RequireRemindersManagePermission()
    {
        var methods = typeof(ReminderController)
            .GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly)
            .Where(method => method.ReturnType == typeof(Task<Microsoft.AspNetCore.Mvc.IActionResult>))
            .ToList();

        methods.Should().NotBeEmpty();

        foreach (var method in methods)
        {
            var attribute = method.GetCustomAttribute<CheckPermissionAttribute>();
            attribute.Should().NotBeNull(
                $"{method.Name} must require REMINDERS_MANAGE. Without it, any admin-area user (including the default Vendors role) can change store-wide abandoned-cart, pending-order, and incomplete-registration emails.");
            attribute.PermissionSystemName.Should().Contain(StandardPermission.Promotions.REMINDERS_MANAGE);
        }
    }

    [Test]
    public void DefaultVendorsRole_CanAccessAdminPanel_ButCannotManageReminders()
    {
        var configs = new DefaultPermissionConfigManager().AllConfigs;

        var accessAdminPanel = configs.Single(config => config.SystemName == StandardPermission.Security.ACCESS_ADMIN_PANEL);
        accessAdminPanel.DefaultCustomerRoles.Should().Contain(NopCustomerDefaults.VendorsRoleName);

        var manageReminders = configs.Single(config => config.SystemName == StandardPermission.Promotions.REMINDERS_MANAGE);
        manageReminders.DefaultCustomerRoles.Should().Contain(NopCustomerDefaults.AdministratorsRoleName);
        manageReminders.DefaultCustomerRoles.Should().NotContain(NopCustomerDefaults.VendorsRoleName);
    }
}
