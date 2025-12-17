using Hattrick.Domain.World;

namespace Hattrick.UnitTests.Domain.World;

public class CountryTests
{
    [Fact]
    public void Create_ValidCountry_SetsProperties()
    {
        // Arrange
        var name = "Testland";
        var code = "TL";

        // Act
        var country = Country.Create(name, code);

        // Assert
        Assert.NotNull(country);
        Assert.Equal(name, country.Name);
        Assert.Equal(code, country.IsoCode);
    }
    [Fact]
    public void Create_EmptyName_Throws()
    {
        // Arrange
        var name = "";
        var code = "TL";

        // Act + Assert
        Assert.Throws<ArgumentException>(() =>
            Country.Create(name, code));
    }
    [Fact]
    public void Create_EmptyIsoCode_Throws()
    {
        // Arrange
        var name = "Testland";
        var code = "";

        // Act + Assert
        Assert.Throws<ArgumentException>(() =>
            Country.Create(name, code));
    }
    [Fact]
    public void Create_IsoCodeTooLong_Throws()
    {
        // Arrange
        var name = "Testland";
        var code = "TLLL";

        // Act + Assert
        Assert.Throws<ArgumentException>(() =>
            Country.Create(name, code));
    }
    [Fact]
    public void Create_IsoCodeTooShort_Throws()
    {
        // Arrange
        var name = "Testland";
        var code = "TLLL";

        // Act + Assert
        Assert.Throws<ArgumentException>(() =>
            Country.Create(name, code));
    }
    [Fact]
    public void Create_NullName_Throws()
    {
        // Arrange
        string name = null!;
        var code = "TL";

        // Act + Assert
        Assert.Throws<ArgumentException>(() =>
            Country.Create(name, code));
    }
}