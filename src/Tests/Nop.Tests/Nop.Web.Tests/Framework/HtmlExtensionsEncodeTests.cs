using AwesomeAssertions;
using System.Text.Encodings.Web;
using Nop.Web.Framework.Extensions;
using NUnit.Framework;

namespace Nop.Tests.Nop.Web.Tests.Framework;

[TestFixture]
public class HtmlExtensionsEncodeTests
{
    [Test]
    public void EncodeJavaScriptString_EncodesApostropheBreakoutPayload()
    {
        const string payload = "x';alert(document.domain);//";

        var encoded = HtmlExtensions.EncodeJavaScriptString(payload);

        encoded.Should().NotContain("'");
        encoded.Should().NotBe(payload);
        $"el.textContent = '{encoded}';".Should().NotContain("';alert");
    }

    [Test]
    public void EncodeJavaScriptString_ReturnsEmptyForNull()
    {
        HtmlExtensions.EncodeJavaScriptString(null).Should().BeEmpty();
    }

    [Test]
    public void EncodeJavaScriptInnerHtml_HtmlEncodesBeforeJsEncode()
    {
        const string payload = "<img src=x onerror=alert(1)>";

        var encoded = HtmlExtensions.EncodeJavaScriptInnerHtml(payload);

        encoded.Should().Be(JavaScriptEncoder.Default.Encode(HtmlEncoder.Default.Encode(payload)));
        encoded.Should().NotContain("<img");
        HtmlEncoder.Default.Encode(payload).Should().Contain("&lt;img");
    }
}
