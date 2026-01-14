using System.Diagnostics.CodeAnalysis;

namespace Hattrick.Domain.World;

public class Country
{
    public string Name { get; private set; }
    public string IsoCode { get; private set; }
    public string? FlagUrl { get; private set; }

    [ExcludeFromCodeCoverage]
    private Country()
    {
        Name = string.Empty;
        IsoCode = string.Empty;
        FlagUrl = null;
    }

    private Country(string name, string isoCode, string? flagUrl)
    {
        Name = name;
        IsoCode = isoCode;
        FlagUrl = flagUrl;
    }

    public static Country Create(string name, string isoCode)
    {
        string normalizedIso = isoCode.ToUpperInvariant();
        string flagPath = $"images/flags/{normalizedIso.ToLowerInvariant()}.svg";

        var newCountry = new Country(name, normalizedIso, flagPath);
        newCountry.ValidateState();
        return newCountry;
    }

    public void ValidateState()
    {
        if (string.IsNullOrWhiteSpace(Name))
            throw new ArgumentException("Country name is required.", nameof(Name));

        if (string.IsNullOrWhiteSpace(IsoCode))
            throw new ArgumentException("Country IsoCode is required.", nameof(IsoCode));

        if (IsoCode.Length > 3 || IsoCode.Length < 2)
            throw new ArgumentException("Country IsoCode must be 2 characters long.", nameof(IsoCode));
    }
}