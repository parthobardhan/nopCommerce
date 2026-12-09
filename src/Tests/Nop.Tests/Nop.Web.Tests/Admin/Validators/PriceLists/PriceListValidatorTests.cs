using FluentValidation.TestHelper;
using Nop.Core.Domain.PriceLists;
using Nop.Services.Localization;
using Nop.Web.Areas.Admin.Models.PriceLists;
using Nop.Web.Areas.Admin.Validators.PriceLists;
using NUnit.Framework;

namespace Nop.Tests.Nop.Web.Tests.Admin.Validators.PriceLists;

[TestFixture]
public class PriceListValidatorTests : BaseNopTest
{
    private PriceListValidator _validator;

    [OneTimeSetUp]
    public void Setup()
    {
        _validator = new PriceListValidator(GetService<ILocalizationService>());
    }

    [Test]
    public void ShouldHaveErrorWhenPriceCalculationTypeIsUnknown()
    {
        var model = new PriceListModel
        {
            Name = "Contract",
            PriceCalculationTypeId = 9
        };

        _validator.TestValidate(model).ShouldHaveValidationErrorFor(x => x.PriceCalculationTypeId);
    }

    [Test]
    public void ShouldNotHaveErrorWhenPriceCalculationTypeIsDefined()
    {
        var model = new PriceListModel
        {
            Name = "Contract",
            PriceCalculationTypeId = (int)PriceCalculationTypeEnum.PercentageDecrease
        };

        _validator.TestValidate(model).ShouldNotHaveValidationErrorFor(x => x.PriceCalculationTypeId);
    }
}
