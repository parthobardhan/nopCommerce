using FluentValidation.TestHelper;
using Nop.Plugin.Widgets.PromoBanner.Models;
using Nop.Plugin.Widgets.PromoBanner.Validators;
using Nop.Services.Localization;
using NUnit.Framework;

namespace Nop.Tests.Nop.Plugin.Widgets.PromoBanner.Tests.Validators;

[TestFixture]
public class ConfigurationValidatorTests : BaseNopTest
{
    private ConfigurationValidator _validator;

    [OneTimeSetUp]
    public void Setup()
    {
        _validator = new ConfigurationValidator(GetService<ILocalizationService>());
    }

    [Test]
    public void ShouldHaveErrorWhenMessageIsNullOrEmptyAndEnabled()
    {
        var model = ValidModel();
        model.Enabled = true;
        model.Message = null;
        _validator.TestValidate(model).ShouldHaveValidationErrorFor(x => x.Message);
        model.Message = string.Empty;
        _validator.TestValidate(model).ShouldHaveValidationErrorFor(x => x.Message);
    }

    [Test]
    public void ShouldNotHaveErrorWhenMessageIsEmptyAndNotEnabled()
    {
        var model = ValidModel();
        model.Enabled = false;
        model.Message = null;
        _validator.TestValidate(model).ShouldNotHaveValidationErrorFor(x => x.Message);
        model.Message = string.Empty;
        _validator.TestValidate(model).ShouldNotHaveValidationErrorFor(x => x.Message);
    }

    [Test]
    public void ShouldHaveErrorWhenCtaUrlIsEmptyAndCtaTextIsSet()
    {
        var model = ValidModel();
        model.CtaText = "Shop now";
        model.CtaUrl = null;
        _validator.TestValidate(model).ShouldHaveValidationErrorFor(x => x.CtaUrl);
        model.CtaUrl = string.Empty;
        _validator.TestValidate(model).ShouldHaveValidationErrorFor(x => x.CtaUrl);
    }

    [Test]
    public void ShouldNotHaveErrorWhenCtaUrlIsEmptyAndCtaTextIsEmpty()
    {
        var model = ValidModel();
        model.CtaText = string.Empty;
        model.CtaUrl = null;
        _validator.TestValidate(model).ShouldNotHaveValidationErrorFor(x => x.CtaUrl);
        model.CtaUrl = string.Empty;
        _validator.TestValidate(model).ShouldNotHaveValidationErrorFor(x => x.CtaUrl);
    }

    [Test]
    public void ShouldHaveErrorWhenBackgroundColorIsInvalidHex()
    {
        var model = ValidModel();
        model.BackgroundColor = "red";
        _validator.TestValidate(model).ShouldHaveValidationErrorFor(x => x.BackgroundColor);
        model.BackgroundColor = "#fff";
        _validator.TestValidate(model).ShouldHaveValidationErrorFor(x => x.BackgroundColor);
        model.BackgroundColor = "#GGGGGG";
        _validator.TestValidate(model).ShouldHaveValidationErrorFor(x => x.BackgroundColor);
    }

    [Test]
    public void ShouldHaveErrorWhenTextColorIsInvalidHex()
    {
        var model = ValidModel();
        model.TextColor = "white";
        _validator.TestValidate(model).ShouldHaveValidationErrorFor(x => x.TextColor);
        model.TextColor = "#fff";
        _validator.TestValidate(model).ShouldHaveValidationErrorFor(x => x.TextColor);
        model.TextColor = "#GGGGGG";
        _validator.TestValidate(model).ShouldHaveValidationErrorFor(x => x.TextColor);
    }

    [Test]
    public void ShouldNotHaveErrorWhenColorsAreValidHex()
    {
        var model = ValidModel();
        model.BackgroundColor = "#f54e00";
        model.TextColor = "#ffffff";
        _validator.TestValidate(model).ShouldNotHaveValidationErrorFor(x => x.BackgroundColor);
        _validator.TestValidate(model).ShouldNotHaveValidationErrorFor(x => x.TextColor);
        model.BackgroundColor = "#ABCDEF";
        model.TextColor = "#000000";
        _validator.TestValidate(model).ShouldNotHaveValidationErrorFor(x => x.BackgroundColor);
        _validator.TestValidate(model).ShouldNotHaveValidationErrorFor(x => x.TextColor);
    }

    private static ConfigurationModel ValidModel()
    {
        return new ConfigurationModel
        {
            Enabled = true,
            Message = "Free shipping on orders over $50!",
            CtaText = string.Empty,
            CtaUrl = string.Empty,
            BackgroundColor = "#f54e00",
            TextColor = "#ffffff"
        };
    }
}
