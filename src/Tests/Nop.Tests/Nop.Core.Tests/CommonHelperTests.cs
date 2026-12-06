using AwesomeAssertions;
using Nop.Core;
using NUnit.Framework;

namespace Nop.Tests.Nop.Core.Tests;

[TestFixture]
public class CommonHelperTests
{
    [Test]
    public void CanGetTypedValue()
    {
        CommonHelper.To<int>("1000").Should().BeOfType(typeof(int));
        CommonHelper.To<int>("1000").Should().Be(1000);
    }

    [Test]
    public void EnsureOnlyAllowedHtmlStripsScriptTags()
    {
        var sanitized = CommonHelper.EnsureOnlyAllowedHtml("<p>Safe</p><script>alert(1)</script>");

        sanitized.Should().Contain("<p>Safe</p>");
        sanitized.Should().NotContain("<script");
        sanitized.Should().NotContain("</script>");
    }

    [Test]
    public void EnsureOnlyAllowedHtmlStripsEventHandlerAttributes()
    {
        var sanitized = CommonHelper.EnsureOnlyAllowedHtml("<img src=x onerror=alert(1)><p onmouseover=alert(1)>Hi</p>");
        var lowered = sanitized.ToLowerInvariant();

        lowered.Should().NotContain("onerror");
        lowered.Should().NotContain("onmouseover");
        lowered.Should().NotContain("alert(1)");
    }

    [Test]
    public void EnsureOnlyAllowedHtmlStripsJavascriptUrls()
    {
        var sanitized = CommonHelper.EnsureOnlyAllowedHtml("<a href=\"javascript:alert(1)\">Click</a>");
        var lowered = sanitized.ToLowerInvariant();

        lowered.Should().NotContain("javascript:");
        lowered.Should().NotContain("alert(1)");
    }

    [Test]
    public void EnsureOnlyAllowedHtmlReturnsEmptyForNullOrEmpty()
    {
        CommonHelper.EnsureOnlyAllowedHtml(null).Should().BeEmpty();
        CommonHelper.EnsureOnlyAllowedHtml(string.Empty).Should().BeEmpty();
    }
}