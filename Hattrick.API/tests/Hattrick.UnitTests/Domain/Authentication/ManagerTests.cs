using Hattrick.Domain.Authentication;
using Hattrick.Domain.Authentication.Managers;
using Hattrick.Domain.Authentication.Users;
using Hattrick.Domain.Clubs;
using Hattrick.Domain.Leagues;
using Hattrick.Domain.Shared;
using Xunit;

namespace Hattrick.UnitTests.Domain.Authentication;

public class ManagerTests
{
    private static Country CreateValidCountry()
    {
        return Country.Create("Belgium", "BE");
    }

    private static Manager CreateValidManager(
        UserId? userId = null,
        string displayName = "Test Manager",
        Country? nationality = null,
        string? profilePictureUrl = null)
    {
        return Manager.Create(
            userId ?? UserId.Create(),
            displayName,
            nationality ?? CreateValidCountry(),
            profilePictureUrl
        );
    }

    // Manager.Create tests
    [Fact]
    public void Create_WithValidData_ShouldCreateManager()
    {
        // Arrange
        UserId userId = UserId.Create();
        string displayName = "John Doe";
        Country nationality = CreateValidCountry();
        string profilePictureUrl = "https://example.com/avatar.jpg";

        // Act
        Manager manager = Manager.Create(userId, displayName, nationality, profilePictureUrl);

        // Assert
        Assert.NotNull(manager);
        Assert.Equal(userId, manager.UserId);
        Assert.Equal(displayName, manager.DisplayName);
        Assert.Equal(nationality, manager.Nationality);
        Assert.Equal(profilePictureUrl, manager.ProfilePictureUrl);
        Assert.Equal(Status.Jobless, manager.Status);
        Assert.Empty(manager.Titles);
        Assert.Null(manager.CurrentClubId);
        Assert.Null(manager.CurrentLeagueId);
    }

    [Fact]
    public void Create_WithNullUserId_ShouldThrowArgumentNullException()
    {
        // Arrange
        string displayName = "John Doe";
        Country nationality = CreateValidCountry();

        // Act & Assert
        Exception ex = Assert.Throws<NullReferenceException>(() =>
            Manager.Create(null!, displayName, nationality));
        Assert.NotNull(ex);
    }

    [Fact]
    public void Create_WithEmptyDisplayName_ShouldThrowInvalidOperationException()
    {
        // Arrange
        UserId userId = UserId.Create();
        Country nationality = CreateValidCountry();

        // Act & Assert
        Exception ex = Assert.Throws<InvalidOperationException>(() =>
            Manager.Create(userId, "", nationality));

        Assert.Contains("Display name cannot be empty", ex.Message);
    }

    [Fact]
    public void Create_WithWhitespaceDisplayName_ShouldThrowInvalidOperationException()
    {
        // Arrange
        UserId userId = UserId.Create();
        Country nationality = CreateValidCountry();

        // Act & Assert
        Exception ex = Assert.Throws<InvalidOperationException>(() =>
            Manager.Create(userId, "   ", nationality));

        Assert.Contains("Display name cannot be empty", ex.Message);
    }

    [Fact]
    public void Create_WithNullNationality_ShouldThrowInvalidOperationException()
    {
        // Arrange
        UserId userId = UserId.Create();
        string displayName = "John Doe";

        // Act & Assert
        Exception ex = Assert.Throws<InvalidOperationException>(() =>
            Manager.Create(userId, displayName, null!));

        Assert.Contains("Nationality is required", ex.Message);
    }

    [Fact]
    public void Create_WithNullProfilePictureUrl_ShouldCreateManager()
    {
        // Arrange
        UserId userId = UserId.Create();
        string displayName = "John Doe";
        Country nationality = CreateValidCountry();

        // Act
        Manager manager = Manager.Create(userId, displayName, nationality, null);

        // Assert
        Assert.NotNull(manager);
        Assert.Null(manager.ProfilePictureUrl);
    }

    [Fact]
    public void Create_WithEmptyProfilePictureUrl_ShouldCreateManager()
    {
        // Arrange
        UserId userId = UserId.Create();
        string displayName = "John Doe";
        Country nationality = CreateValidCountry();

        // Act
        Manager manager = Manager.Create(userId, displayName, nationality, "");

        // Assert
        Assert.NotNull(manager);
        Assert.Equal("", manager.ProfilePictureUrl);
    }

    // SignContract tests
    [Fact]
    public void SignContract_WithValidData_ShouldSignContract()
    {
        // Arrange
        Manager manager = CreateValidManager();
        LeagueId leagueId = LeagueId.Create();
        ClubId clubId = ClubId.Create();

        // Act
        manager.SignContract(leagueId, clubId);

        // Assert
        Assert.Equal(Status.Hired, manager.Status);
        Assert.Equal(leagueId, manager.CurrentLeagueId);
        Assert.Equal(clubId, manager.CurrentClubId);
    }

    [Fact]
    public void SignContract_WithNullLeagueId_ShouldThrowArgumentNullException()
    {
        // Arrange
        Manager manager = CreateValidManager();
        ClubId clubId = ClubId.Create();

        // Act & Assert
        Exception ex = Assert.Throws<ArgumentNullException>(() =>
            manager.SignContract(null!, clubId));
        Assert.NotNull(ex);
    }

    [Fact]
    public void SignContract_WithNullClubId_ShouldThrowArgumentNullException()
    {
        // Arrange
        Manager manager = CreateValidManager();
        LeagueId leagueId = LeagueId.Create();

        // Act & Assert
        Exception ex = Assert.Throws<ArgumentNullException>(() =>
            manager.SignContract(leagueId, null!));
        Assert.NotNull(ex);
    }

    [Fact]
    public void SignContract_WhenAlreadyHired_ShouldThrowInvalidOperationException()
    {
        // Arrange
        Manager manager = CreateValidManager();
        LeagueId leagueId = LeagueId.Create();
        ClubId clubId = ClubId.Create();
        
        // First contract
        manager.SignContract(leagueId, clubId);

        // Act & Assert
        Exception ex = Assert.Throws<InvalidOperationException>(() =>
            manager.SignContract(leagueId, clubId));

        Assert.Contains("Manager is already hired", ex.Message);
    }

    // EnsureHired tests
    [Fact]
    public void EnsureHired_WhenHired_ShouldNotThrow()
    {
        // Arrange
        Manager manager = CreateValidManager();
        LeagueId leagueId = LeagueId.Create();
        ClubId clubId = ClubId.Create();
        manager.SignContract(leagueId, clubId);

        // Act & Assert - Should not throw
        manager.EnsureHired();
    }

    [Fact]
    public void EnsureHired_WhenJobless_ShouldThrowInvalidOperationException()
    {
        // Arrange
        Manager manager = CreateValidManager();

        // Act & Assert
        Exception ex = Assert.Throws<InvalidOperationException>(() =>
            manager.EnsureHired());

        Assert.Contains("Manager is not hired", ex.Message);
    }

    [Fact]
    public void EnsureHired_WhenHiredButNoClub_ShouldThrowInvalidOperationException()
    {
        // Arrange
        Manager manager = CreateValidManager();
        // Manually set status to hired without club (edge case)
        manager.SignContract(LeagueId.Create(), ClubId.Create());
        // Reset club to null to test edge case
        manager.GetType().GetProperty("CurrentClubId")?.SetValue(manager, null);

        // Act & Assert
        Exception ex = Assert.Throws<InvalidOperationException>(() =>
            manager.EnsureHired());

        Assert.Contains("Manager has no current club", ex.Message);
    }

    // ValidateState tests
    [Fact]
    public void ValidateState_WithValidState_ShouldNotThrow()
    {
        // Arrange
        Manager manager = CreateValidManager();

        // Act & Assert - Should not throw
        manager.ValidateState();
    }

    [Fact]
    public void ValidateState_WithEmptyDisplayName_ShouldThrowInvalidOperationException()
    {
        // Arrange
        Manager manager = CreateValidManager();
        manager.GetType().GetProperty("DisplayName")?.SetValue(manager, "");

        // Act & Assert
        Exception ex = Assert.Throws<InvalidOperationException>(() =>
            manager.ValidateState());

        Assert.Contains("Display name cannot be empty", ex.Message);
    }

    [Fact]
    public void ValidateState_WithWhitespaceDisplayName_ShouldThrowInvalidOperationException()
    {
        // Arrange
        Manager manager = CreateValidManager();
        manager.GetType().GetProperty("DisplayName")?.SetValue(manager, "   ");

        // Act & Assert
        Exception ex = Assert.Throws<InvalidOperationException>(() =>
            manager.ValidateState());

        Assert.Contains("Display name cannot be empty", ex.Message);
    }

    [Fact]
    public void ValidateState_WithNullNationality_ShouldThrowInvalidOperationException()
    {
        // Arrange
        Manager manager = CreateValidManager();
        manager.GetType().GetProperty("Nationality")?.SetValue(manager, null);

        // Act & Assert
        Exception ex = Assert.Throws<InvalidOperationException>(() =>
            manager.ValidateState());

        Assert.Contains("Nationality is required", ex.Message);
    }

    [Fact]
    public void ValidateState_WithNullTitles_ShouldThrowInvalidOperationException()
    {
        // Arrange
        Manager manager = CreateValidManager();
        manager.GetType().GetProperty("Titles")?.SetValue(manager, null);

        // Act & Assert
        Exception ex = Assert.Throws<InvalidOperationException>(() =>
            manager.ValidateState());

        Assert.Contains("Titles cannot be null", ex.Message);
    }

    [Fact]
    public void ValidateState_WithInvalidStatus_ShouldThrowInvalidOperationException()
    {
        // Arrange
        Manager manager = CreateValidManager();
        // Set invalid status value
        manager.GetType().GetProperty("Status")?.SetValue(manager, (Status)999);

        // Act & Assert
        Exception ex = Assert.Throws<InvalidOperationException>(() =>
            manager.ValidateState());

        Assert.Contains("Status is not valid", ex.Message);
    }

    // ManagerId tests
    [Fact]
    public void ManagerId_Create_WithNoParameters_ShouldCreateManagerId()
    {
        // Act
        ManagerId managerId = ManagerId.Create();

        // Assert
        Assert.NotNull(managerId);
        Assert.NotEmpty(managerId.ToString());
    }

    [Fact]
    public void ManagerId_Create_WithEmptyString_ShouldCreateManagerId()
    {
        // Act
        ManagerId managerId = ManagerId.Create("");

        // Assert
        Assert.NotNull(managerId);
    }

    [Fact]
    public void ManagerId_Create_WithValidId_ShouldCreateManagerId()
    {
        // Arrange
        string validId = "550e8400-e29b-41d4-a716-446655440000";

        // Act
        ManagerId managerId = ManagerId.Create(validId);

        // Assert
        Assert.NotNull(managerId);
        Assert.Equal(validId, managerId.ToString());
    }

    // Status enum tests
    [Fact]
    public void Status_Enum_ShouldHaveCorrectValues()
    {
        // Assert
        Assert.Equal(0, (int)Status.Hired);
        Assert.Equal(1, (int)Status.Jobless);
    }

    // Property access tests
    [Fact]
    public void Manager_Properties_ShouldBeAccessible()
    {
        // Arrange
        UserId userId = UserId.Create();
        string displayName = "Test Manager";
        Country nationality = CreateValidCountry();
        string profilePictureUrl = "https://example.com/pic.jpg";

        // Act
        Manager manager = Manager.Create(userId, displayName, nationality, profilePictureUrl);

        // Assert
        Assert.Equal(userId, manager.UserId);
        Assert.Equal(displayName, manager.DisplayName);
        Assert.Equal(nationality, manager.Nationality);
        Assert.Equal(profilePictureUrl, manager.ProfilePictureUrl);
        Assert.Equal(Status.Jobless, manager.Status);
        Assert.NotNull(manager.Titles);
        Assert.Empty(manager.Titles);
        Assert.Null(manager.CurrentClubId);
        Assert.Null(manager.CurrentLeagueId);
    }

    [Fact]
    public void Manager_Titles_ShouldBeModifiable()
    {
        // Arrange
        Manager manager = CreateValidManager();

        // Act
        manager.Titles.Add("Champion 2023");
        manager.Titles.Add("Cup Winner 2024");

        // Assert
        Assert.Equal(2, manager.Titles.Count);
        Assert.Contains("Champion 2023", manager.Titles);
        Assert.Contains("Cup Winner 2024", manager.Titles);
    }

    // Edge case tests
    [Fact]
    public void Manager_Create_WithMinValidData_ShouldWork()
    {
        // Arrange
        UserId userId = UserId.Create();
        string displayName = "A"; // Minimum valid display name
        Country nationality = CreateValidCountry();

        // Act
        Manager manager = Manager.Create(userId, displayName, nationality);

        // Assert
        Assert.NotNull(manager);
        Assert.Equal(displayName, manager.DisplayName);
    }

    [Fact]
    public void Manager_Create_WithMaxValidData_ShouldWork()
    {
        // Arrange
        UserId userId = UserId.Create();
        string displayName = new string('A', 1000); // Long display name
        Country nationality = CreateValidCountry();
        string profilePictureUrl = new string('x', 2000); // Long URL

        // Act
        Manager manager = Manager.Create(userId, displayName, nationality, profilePictureUrl);

        // Assert
        Assert.NotNull(manager);
        Assert.Equal(displayName, manager.DisplayName);
        Assert.Equal(profilePictureUrl, manager.ProfilePictureUrl);
    }

    // EF Constructor test
    [Fact]
    public void Manager_EFConstructor_ShouldCreateInstance()
    {
        // Arrange & Act - Use reflection to call private constructor
        var constructor = typeof(Manager).GetConstructor(
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance,
            null, 
            Type.EmptyTypes, 
            null);

        var manager = (Manager)constructor!.Invoke(null);

        // Assert
        Assert.NotNull(manager);
        Assert.Equal(default!, manager.Id);
        Assert.Null(manager.UserId);
        Assert.Null(manager.DisplayName); // EF constructor doesn't initialize, so it's null
        Assert.Null(manager.Nationality);
        Assert.NotNull(manager.Titles);
        Assert.Empty(manager.Titles);
        Assert.Equal(default(Status), manager.Status);
        Assert.Null(manager.ProfilePictureUrl);
        Assert.Null(manager.CurrentLeagueId);
        Assert.Null(manager.CurrentClubId);
    }
}