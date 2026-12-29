using System.Text.Encodings.Web;
using AwesomeAssertions;
using Nop.Core.Domain.Catalog;
using Nop.Services.Catalog;
using NUnit.Framework;

namespace Nop.Tests.Nop.Services.Tests.Catalog;

[TestFixture]
public class ProductAttributeExtensionTests
{
    [Test]
    public void CanHaveDefaultValue_AllowsTextControlsOnly()
    {
        new ProductAttributeMapping { AttributeControlType = AttributeControlType.TextBox }
            .CanHaveDefaultValue().Should().BeTrue();
        new ProductAttributeMapping { AttributeControlType = AttributeControlType.MultilineTextbox }
            .CanHaveDefaultValue().Should().BeTrue();
        new ProductAttributeMapping { AttributeControlType = AttributeControlType.FileUpload }
            .CanHaveDefaultValue().Should().BeFalse();
        new ProductAttributeMapping { AttributeControlType = AttributeControlType.Datepicker }
            .CanHaveDefaultValue().Should().BeFalse();
        new ProductAttributeMapping { AttributeControlType = AttributeControlType.DropdownList }
            .CanHaveDefaultValue().Should().BeFalse();
        ((ProductAttributeMapping)null).CanHaveDefaultValue().Should().BeFalse();
    }

    [Test]
    public void FilePondSourceEncodesQuoteBreakout()
    {
        const string filename = "'+alert(document.domain)+'";
        var encoded = JavaScriptEncoder.Default.Encode($"{filename}.png");

        encoded.Should().NotContain("'");
        encoded.Should().Be("\\u0027\\u002Balert(document.domain)\\u002B\\u0027.png");
    }
}
