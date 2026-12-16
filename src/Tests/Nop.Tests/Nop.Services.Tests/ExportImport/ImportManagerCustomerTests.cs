using AwesomeAssertions;
using ClosedXML.Excel;
using Nop.Core;
using Nop.Core.Domain.Customers;
using Nop.Services.Customers;
using Nop.Services.ExportImport;
using NUnit.Framework;

namespace Nop.Tests.Nop.Services.Tests.ExportImport;

[TestFixture]
public class ImportManagerCustomerTests : ServiceTest
{
    private ICustomerService _customerService;
    private IExportManager _exportManager;
    private IImportManager _importManager;
    private IWorkContext _workContext;

    [OneTimeSetUp]
    public void SetUp()
    {
        _customerService = GetService<ICustomerService>();
        _exportManager = GetService<IExportManager>();
        _importManager = GetService<IImportManager>();
        _workContext = GetService<IWorkContext>();
    }

    [Test]
    public async Task NonAdminImportMustNotChangeExistingAdministrator()
    {
        var admin = await _customerService.GetCustomerByEmailAsync(NopTestsDefaults.AdminEmail);
        var staff = await CreateRegisteredCustomerAsync();
        var originalEmail = admin.Email;

        await _workContext.SetCurrentCustomerAsync(staff);

        try
        {
            var excelData = await _exportManager.ExportCustomersToXlsxAsync([admin]);
            await using var stream = MutateWorksheet(excelData, worksheet =>
            {
                SetCell(worksheet, "Email", "taken-over-admin@example.com");
                SetCell(worksheet, "Active", false);
            });

            await _importManager.ImportCustomersFromXlsxAsync(stream);

            var reloaded = await _customerService.GetCustomerByIdAsync(admin.Id);
            reloaded.Email.Should().Be(originalEmail);
            reloaded.Active.Should().BeTrue();
        }
        finally
        {
            await _workContext.SetCurrentCustomerAsync(admin);
            await DeleteCustomerAsync(staff);
        }
    }

    [Test]
    public async Task NonAdminImportMustNotAssignAdministratorsRole()
    {
        var admin = await _customerService.GetCustomerByEmailAsync(NopTestsDefaults.AdminEmail);
        var staff = await CreateRegisteredCustomerAsync();
        var target = await CreateRegisteredCustomerAsync();

        await _workContext.SetCurrentCustomerAsync(staff);

        try
        {
            var excelData = await _exportManager.ExportCustomersToXlsxAsync([target]);
            await using var stream = MutateWorksheet(excelData, worksheet =>
            {
                SetCell(worksheet, "CustomerRoles", NopCustomerDefaults.AdministratorsRoleName);
            });

            await _importManager.ImportCustomersFromXlsxAsync(stream);

            var reloaded = await _customerService.GetCustomerByIdAsync(target.Id);
            (await _customerService.IsAdminAsync(reloaded)).Should().BeFalse();
        }
        finally
        {
            await _workContext.SetCurrentCustomerAsync(admin);
            await DeleteCustomerAsync(staff);
            await DeleteCustomerAsync(target);
        }
    }

    [Test]
    public async Task AdminImportCanAssignAdministratorsRole()
    {
        var admin = await _customerService.GetCustomerByEmailAsync(NopTestsDefaults.AdminEmail);
        var target = await CreateRegisteredCustomerAsync();

        await _workContext.SetCurrentCustomerAsync(admin);

        try
        {
            var excelData = await _exportManager.ExportCustomersToXlsxAsync([target]);
            await using var stream = MutateWorksheet(excelData, worksheet =>
            {
                SetCell(worksheet, "CustomerRoles",
                    $"{NopCustomerDefaults.RegisteredRoleName}, {NopCustomerDefaults.AdministratorsRoleName}");
            });

            await _importManager.ImportCustomersFromXlsxAsync(stream);

            var reloaded = await _customerService.GetCustomerByIdAsync(target.Id);
            (await _customerService.IsAdminAsync(reloaded)).Should().BeTrue();
        }
        finally
        {
            var administratorsRole = await _customerService.GetCustomerRoleBySystemNameAsync(NopCustomerDefaults.AdministratorsRoleName);
            await _customerService.RemoveCustomerRoleMappingAsync(target, administratorsRole);
            await DeleteCustomerAsync(target);
            await _workContext.SetCurrentCustomerAsync(admin);
        }
    }

    private async Task<Customer> CreateRegisteredCustomerAsync()
    {
        var suffix = Guid.NewGuid().ToString("N")[..12];
        var customer = new Customer
        {
            CustomerGuid = Guid.NewGuid(),
            Username = $"staff-{suffix}@example.com",
            Email = $"staff-{suffix}@example.com",
            Active = true,
            CreatedOnUtc = DateTime.UtcNow
        };

        await _customerService.InsertCustomerAsync(customer);

        var registeredRole = await _customerService.GetCustomerRoleBySystemNameAsync(NopCustomerDefaults.RegisteredRoleName);
        await _customerService.AddCustomerRoleMappingAsync(new CustomerCustomerRoleMapping
        {
            CustomerId = customer.Id,
            CustomerRoleId = registeredRole.Id
        });

        return customer;
    }

    private async Task DeleteCustomerAsync(Customer customer)
    {
        customer.Username = customer.Email = string.Empty;
        customer.Active = false;
        await _customerService.UpdateCustomerAsync(customer);
        await _customerService.DeleteCustomerAsync(customer);
    }

    private static MemoryStream MutateWorksheet(byte[] excelData, Action<IXLWorksheet> mutate)
    {
        using var input = new MemoryStream(excelData);
        using var workbook = new XLWorkbook(input);
        var worksheet = workbook.Worksheets.First();
        mutate(worksheet);

        var output = new MemoryStream();
        workbook.SaveAs(output);
        output.Position = 0;
        return output;
    }

    private static void SetCell(IXLWorksheet worksheet, string columnName, object value)
    {
        var header = worksheet.Row(1);
        for (var i = 1; i <= header.CellsUsed().Count(); i++)
        {
            if (!string.Equals(header.Cell(i).GetString(), columnName, StringComparison.InvariantCultureIgnoreCase))
                continue;

            worksheet.Cell(2, i).Value = value switch
            {
                bool flag => flag,
                string text => text,
                _ => value?.ToString()
            };
            return;
        }

        Assert.Fail($"Column {columnName} was not found in the exported workbook");
    }
}
