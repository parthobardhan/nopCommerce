using FluentValidation.TestHelper;
using Nop.Services.Localization;
using Nop.Web.Areas.Admin.Models.Catalog;
using Nop.Web.Areas.Admin.Validators.Catalog;
using Nop.Web.Framework.Validators;
using NUnit.Framework;

namespace Nop.Tests.Nop.Web.Tests.Admin.Validators.Catalog;

[TestFixture]
public class ProductVideoValidatorTests : BaseNopTest
{
    private ProductVideoValidator _validator;

    [OneTimeSetUp]
    public void Setup()
    {
        _validator = new ProductVideoValidator(GetService<ILocalizationService>());
    }

    [Test]
    public void ShouldHaveErrorWhenVideoUrlIsEmpty()
    {
        var model = new ProductVideoModel { VideoUrl = string.Empty };
        _validator.TestValidate(model, options => options.IncludeRuleSets(NopValidationDefaults.ValidationRuleSet))
            .ShouldHaveValidationErrorFor(x => x.VideoUrl);
    }

    [Test]
    public void ShouldAcceptHttpEmbedUrl()
    {
        var model = new ProductVideoModel { VideoUrl = "https://www.youtube.com/embed/dQw4w9WgXcQ" };
        _validator.TestValidate(model, options => options.IncludeRuleSets(NopValidationDefaults.ValidationRuleSet))
            .ShouldNotHaveValidationErrorFor(x => x.VideoUrl);
    }

    [Test]
    public void ShouldAcceptLocalPath()
    {
        var model = new ProductVideoModel { VideoUrl = "/images/uploaded/sample.mp4" };
        _validator.TestValidate(model, options => options.IncludeRuleSets(NopValidationDefaults.ValidationRuleSet))
            .ShouldNotHaveValidationErrorFor(x => x.VideoUrl);
    }

    [TestCase("javascript:alert(1)")]
    [TestCase("data:text/html,<script>alert(1)</script>")]
    [TestCase("vbscript:alert(1)")]
    [TestCase("//evil.example/embed")]
    [TestCase("https://evil.example/'+alert(1)+'")]
    [TestCase("https://evil.example/\"></iframe><img src=x onerror=alert(1)>")]
    [TestCase("https://user:pass@evil.example/embed")]
    public void ShouldRejectDangerousVideoUrl(string videoUrl)
    {
        var model = new ProductVideoModel { VideoUrl = videoUrl };
        _validator.TestValidate(model, options => options.IncludeRuleSets(NopValidationDefaults.ValidationRuleSet))
            .ShouldHaveValidationErrorFor(x => x.VideoUrl);
        Assert.That(ProductVideoValidator.IsAllowedVideoUrl(videoUrl), Is.False);
    }
}
