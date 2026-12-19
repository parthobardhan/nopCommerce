using FluentMigrator;
using Nop.Data;
using Nop.Data.Migrations;
using Nop.Web.Framework.Extensions;

namespace Nop.Web.Framework.Migrations.UpgradeTo500;

[NopMigration("2026-12-19 21:00:00", "Add OnlyAdminCanEditAdmin locale", MigrationProcessType.Update)]
public class AdminEditAdminLocaleMigration : MigrationBase
{
    public override void Up()
    {
        if (!DataSettingsManager.IsDatabaseInstalled())
            return;

        this.AddOrUpdateLocaleResource(new Dictionary<string, string>
        {
            ["Admin.Customers.Customers.OnlyAdminCanEditAdmin"] = "You're not allowed to edit administrators. Only administrators can do it."
        });
    }

    public override void Down()
    {
    }
}
