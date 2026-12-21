using System.Net;
using AwesomeAssertions;
using Nop.Services.Html;
using NUnit.Framework;

namespace Nop.Tests.Nop.Services.Tests.Html;

[TestFixture]
public class HtmlFormatterTests
{
    private HtmlFormatter _htmlFormatter;

    [SetUp]
    public void SetUp()
    {
        _htmlFormatter = new HtmlFormatter();
    }

    [Test]
    public void FormatTextShouldHtmlEncodeMarkupAndEventHandlers()
    {
        var formatted = _htmlFormatter.FormatText("<img src=x onerror=alert(1)>");

        formatted.Should().NotContain("<img");
        formatted.Should().Contain("&lt;img src=x onerror=alert(1)&gt;");
    }

    [Test]
    public void FormatTextShouldPreserveLineBreaksAfterEncoding()
    {
        var formatted = _htmlFormatter.FormatText("line 1\n<script>alert(1)</script>");

        formatted.Should().Contain("line 1<br />");
        formatted.Should().NotContain("<script>");
        formatted.Should().Contain("&lt;script&gt;");
    }

    [Test]
    public void ReservedWarningShouldHtmlEncodeEntityNames()
    {
        const string payload = "<img src=x onerror=alert(document.domain)>";
        var skuMessage = string.Format("The entered SKU is already reserved for the product '{0}'", WebUtility.HtmlEncode(payload));
        var couponMessage = string.Format("The entered coupon code is already reserved for the discount '{0}'", WebUtility.HtmlEncode(payload));

        skuMessage.Should().NotContain("<img");
        skuMessage.Should().Contain("&lt;img");
        couponMessage.Should().NotContain("<img");
        couponMessage.Should().Contain("&lt;img");
    }
}
