using AwesomeAssertions;
using Nop.Core.Domain.Seo;
using Nop.Web.Framework.UI;
using NUnit.Framework;

namespace Nop.Tests.Nop.Web.Tests.Public.Ui;

[TestFixture]
public class NopHtmlHelperTests : WebTest
{
    [Test]
    public void AddJsonLdParts_ShouldEscapeScriptBreakoutInProductName()
    {
        var seoSettings = GetService<SeoSettings>();
        var original = seoSettings.MicrodataEnabled;
        seoSettings.MicrodataEnabled = true;

        try
        {
            var helper = GetService<INopHtmlHelper>();
            helper.AddJsonLdParts("{\"name\":\"</script><script>alert(1)</script>\"}");

            var html = helper.GenerateHeadCustom().ToString();

            html.Should().Contain("application/ld+json");
            html.Should().NotContain("</script><script>");
            html.Should().Contain("\\u003c/script\\u003e\\u003cscript\\u003e");
        }
        finally
        {
            seoSettings.MicrodataEnabled = original;
        }
    }
}
