using Hattrick.Domain.Shared;

namespace Hattrick.Domain.Players;

public class PlayerInformation
{
    public string FullName { get; private set; } = default!;
    public string FaceUrl { get; private set; } = default!;
    public DateOnly DateOfBirth { get; private set; }
    public Country Nationality { get; private set; }
    public int? HeightCm { get; private set; }
    public int? WeightKg { get; private set; }
    public PreferredFoot PreferredFoot { get; private set; }
    public PlayerPosition NaturalPosition { get; private set; }
    public PlayerPosition? SecondaryPosition { get; private set; }

    public PlayerInformation()
    {
    }

    public PlayerInformation(
        string fullName,
        string faceUrl,
        DateOnly dateOfBirth,
        Country nationality,
        int? heightCm,
        int? weightKg,
        PreferredFoot preferredFoot,
        PlayerPosition naturalPosition,
        PlayerPosition? secondaryPosition)
    {
        FullName = fullName;
        FaceUrl = faceUrl;
        DateOfBirth = dateOfBirth;
        Nationality = nationality;
        HeightCm = heightCm;
        WeightKg = weightKg;
        PreferredFoot = preferredFoot;
        NaturalPosition = naturalPosition;
        SecondaryPosition = secondaryPosition;
    }

    public static PlayerInformation Create(
        string fullName,
        string faceUrl,
        DateOnly dateOfBirth,
        Country nationality,
        int? heightCm,
        int? weightKg,
        PreferredFoot preferredFoot,
        PlayerPosition naturalPosition,
        PlayerPosition? secondaryPosition)
    {
        var info = new PlayerInformation(
            fullName,
            faceUrl,
            dateOfBirth,
            nationality,
            heightCm,
            weightKg,
            preferredFoot,
            naturalPosition,
            secondaryPosition);

        info.ValidateState();
        return info;
    }

    public void ValidateState()
    {
        if (string.IsNullOrWhiteSpace(FullName))
            throw new ArgumentException("Full name cannot be empty.", nameof(FullName));

        if (Nationality == null) 
            throw new ArgumentNullException(nameof(Nationality), "Nationality cannot be null.");
    }
}