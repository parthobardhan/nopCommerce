using AwesomeAssertions;
using Nop.Plugin.Widgets.PromoBanner;
using NUnit.Framework;

namespace Nop.Tests.Nop.Plugin.Widgets.PromoBanner.Tests;

[TestFixture]
public class PromoBannerDismissCookieTests
{
    [Test]
    public void CanDetectDismissedValue()
    {
        PromoBannerDismissCookie.IsDismissed("1").Should().BeTrue();
    }

    [Test]
    public void ShouldRejectNullCookieValue()
    {
        PromoBannerDismissCookie.IsDismissed(null).Should().BeFalse();
    }

    [Test]
    public void ShouldRejectEmptyCookieValue()
    {
        PromoBannerDismissCookie.IsDismissed(string.Empty).Should().BeFalse();
    }

    [TestCase("0")]
    [TestCase("true")]
    [TestCase("yes")]
    [TestCase("1 ")]
    [TestCase(" 1")]
    public void ShouldRejectOtherCookieValue(string cookieValue)
    {
        PromoBannerDismissCookie.IsDismissed(cookieValue).Should().BeFalse();
    }
}
