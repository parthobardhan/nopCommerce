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
    public void FormatHyperlinkShouldRenderSafeHttpLink()
    {
        var html = CommonHelper.FormatHyperlink("https://example.com/path?q=1&x=2");

        html.Should().StartWith("<a href=\"");
        html.Should().Contain("https://example.com/path?q=1&amp;x=2");
        html.Should().Contain("rel=\"noopener noreferrer\"");
        html.Should().NotContain("href='");
    }

    [Test]
    public void FormatHyperlinkShouldNotExecuteJavascriptOrHtml()
    {
        CommonHelper.FormatHyperlink("javascript:alert(1)")
            .Should().Be("javascript:alert(1)");

        CommonHelper.FormatHyperlink("<img src=x onerror=alert(1)>")
            .Should().Be("&lt;img src=x onerror=alert(1)&gt;");

        CommonHelper.FormatHyperlink("' onclick='alert(1)")
            .Should().Be("&#39; onclick=&#39;alert(1)");

        CommonHelper.FormatHyperlink("data:text/html,<script>alert(1)</script>")
            .Should().NotContain("<script>");
        CommonHelper.FormatHyperlink("data:text/html,<script>alert(1)</script>")
            .Should().NotContain("<a ");
    }
}