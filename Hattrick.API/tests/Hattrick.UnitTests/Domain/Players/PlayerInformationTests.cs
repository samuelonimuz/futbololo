using Hattrick.Domain.Players;
using Hattrick.Domain.Shared;

namespace Hattrick.UnitTests.Domain.Players;

public class PlayerInformationTests
{
    [Fact]
    public void Create_ValidPlayerInformation_SetsProperties()
    {
        var nationality = Country.Create("Belgium", "BE");
        
        var playerInformation = PlayerInformation.Create(
            fullName: "John Doe",
            faceUrl: "https://example.com/face.png",
            dateOfBirth: new DateOnly(2002, 3, 10),
            nationality: nationality,
            heightCm: 180,
            weightKg: 75,
            preferredFoot: PreferredFoot.Right,
            naturalPosition: PlayerPosition.CM,
            secondaryPosition: PlayerPosition.CAM
        );

        Assert.Equal("John Doe", playerInformation.FullName);
        Assert.Equal("https://example.com/face.png", playerInformation.FaceUrl);
        Assert.Equal(new DateOnly(2002, 3, 10), playerInformation.DateOfBirth);
        Assert.Equal(nationality, playerInformation.Nationality);
        Assert.Equal(180, playerInformation.HeightCm);
        Assert.Equal(75, playerInformation.WeightKg);
        Assert.Equal(PreferredFoot.Right, playerInformation.PreferredFoot);
        Assert.Equal(PlayerPosition.CM, playerInformation.NaturalPosition);
        Assert.Equal(PlayerPosition.CAM, playerInformation.SecondaryPosition);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Create_EmptyFullName_Throws(string fullName)
    {
        var nationality = Country.Create("Belgium", "BE");

        Assert.Throws<ArgumentException>(() =>
            PlayerInformation.Create(
                fullName: fullName,
                faceUrl: "https://example.com/face.png",
                dateOfBirth: new DateOnly(2002, 3, 10),
                nationality: nationality,
                heightCm: 180,
                weightKg: 75,
                preferredFoot: PreferredFoot.Right,
                naturalPosition: PlayerPosition.CM,
                secondaryPosition: PlayerPosition.CAM
            )
        );
    }

    [Fact]
    public void Create_NullNationality_Throws()
    {
        Assert.Throws<ArgumentNullException>(() =>
            PlayerInformation.Create(
                fullName: "John Doe",
                faceUrl: "https://example.com/face.png",
                dateOfBirth: new DateOnly(2002, 3, 10),
                nationality: null,
                heightCm: 180,
                weightKg: 75,
                preferredFoot: PreferredFoot.Right,
                naturalPosition: PlayerPosition.CM,
                secondaryPosition: PlayerPosition.CAM
            )
        );
    }

    [Fact]
    public void Create_NullHeightAndWeight_Valid()
    {
        var nationality = Country.Create("Belgium", "BE");
        
        var playerInformation = PlayerInformation.Create(
            fullName: "John Doe",
            faceUrl: "https://example.com/face.png",
            dateOfBirth: new DateOnly(2002, 3, 10),
            nationality: nationality,
            heightCm: null,
            weightKg: null,
            preferredFoot: PreferredFoot.Right,
            naturalPosition: PlayerPosition.CM,
            secondaryPosition: null
        );

        Assert.Null(playerInformation.HeightCm);
        Assert.Null(playerInformation.WeightKg);
        Assert.Null(playerInformation.SecondaryPosition);
    }

    [Theory]
    [InlineData(PreferredFoot.Right)]
    [InlineData(PreferredFoot.Left)]
    [InlineData(PreferredFoot.Both)]
    public void Create_ValidPreferredFoot_SetsProperty(PreferredFoot preferredFoot)
    {
        var nationality = Country.Create("Belgium", "BE");
        
        var playerInformation = PlayerInformation.Create(
            fullName: "John Doe",
            faceUrl: "https://example.com/face.png",
            dateOfBirth: new DateOnly(2002, 3, 10),
            nationality: nationality,
            heightCm: 180,
            weightKg: 75,
            preferredFoot: preferredFoot,
            naturalPosition: PlayerPosition.CM,
            secondaryPosition: null
        );

        Assert.Equal(preferredFoot, playerInformation.PreferredFoot);
    }

    [Theory]
    [InlineData(PlayerPosition.GK)]
    [InlineData(PlayerPosition.CB)]
    [InlineData(PlayerPosition.LB)]
    [InlineData(PlayerPosition.RB)]
    [InlineData(PlayerPosition.CDM)]
    [InlineData(PlayerPosition.CM)]
    [InlineData(PlayerPosition.CAM)]
    [InlineData(PlayerPosition.LM)]
    [InlineData(PlayerPosition.RM)]
    [InlineData(PlayerPosition.LW)]
    [InlineData(PlayerPosition.RW)]
    [InlineData(PlayerPosition.ST)]
    public void Create_AllPositions_SetsProperty(PlayerPosition position)
    {
        var nationality = Country.Create("Belgium", "BE");
        
        var playerInformation = PlayerInformation.Create(
            fullName: "John Doe",
            faceUrl: "https://example.com/face.png",
            dateOfBirth: new DateOnly(2002, 3, 10),
            nationality: nationality,
            heightCm: 180,
            weightKg: 75,
            preferredFoot: PreferredFoot.Right,
            naturalPosition: position,
            secondaryPosition: null
        );

        Assert.Equal(position, playerInformation.NaturalPosition);
    }

    [Fact]
    public void Constructor_Default_SetsDefaultValues()
    {
        var playerInformation = new PlayerInformation();

        Assert.Null(playerInformation.FullName);
        Assert.Null(playerInformation.FaceUrl);
        Assert.Equal(default(DateOnly), playerInformation.DateOfBirth);
        Assert.Null(playerInformation.Nationality);
        Assert.Null(playerInformation.HeightCm);
        Assert.Null(playerInformation.WeightKg);
        Assert.Equal(default(PreferredFoot), playerInformation.PreferredFoot);
        Assert.Equal(default(PlayerPosition), playerInformation.NaturalPosition);
        Assert.Null(playerInformation.SecondaryPosition);
    }
}
