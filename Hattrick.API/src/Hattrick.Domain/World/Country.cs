using Domaincrafters.Domain;

namespace Hattrick.Domain.World;

public sealed class CountryId(string? id = "") : UuidEntityId(id)
{
    public static CountryId create() => new CountryId(Guid.NewGuid().ToString());
}

public class Country : Entity<CountryId>
{
    public string Name { get; private set; } = default!;
    public string IsoCode { get; private set; } = default!;  // ISO 3166-1 alpha-2 code (e.g., "ES", "EN")
    public string FlagUrl { get; private set; } = default!;

    private Country(CountryId id) : base(id) { }

    public Country(CountryId id, string name, string isoCode, string flagUrl) : base(id)
    {
        Name = name;
        IsoCode = isoCode;
        FlagUrl = flagUrl;
    }

    public static Country Create(string name, string isoCode)
    {
        string normalizedIso = isoCode.ToUpperInvariant();
        string flagPath = $"flags/{normalizedIso.ToLowerInvariant()}.svg";

        Country newCountry = new(
            CountryId.create(),
            name,
            normalizedIso,
            flagPath
        );

        newCountry.ValidateState();
        return newCountry;
    }

    public override void ValidateState()
    {
        if (string.IsNullOrWhiteSpace(Name))
            throw new ArgumentException("Country name is required.", nameof(Name));
        if (string.IsNullOrWhiteSpace(IsoCode))
            throw new ArgumentException("Country IsoCode is required.", nameof(IsoCode));
        if (string.IsNullOrWhiteSpace(FlagUrl))
            throw new ArgumentException("Flag URL is required.", nameof(FlagUrl));
    }
}