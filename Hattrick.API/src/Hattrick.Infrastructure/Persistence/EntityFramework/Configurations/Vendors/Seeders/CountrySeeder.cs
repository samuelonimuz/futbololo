using Hattrick.Domain.World;
using Microsoft.EntityFrameworkCore;

public static class CountrySeeder
{
    public static readonly List<Country> _countries = [
        Country.Create("Belgium", "BE"),
            Country.Create("England", "GB"), 
            Country.Create("Spain",   "ES"),
            Country.Create("Italy",   "IT"),
            Country.Create("Germany", "DE"),
            Country.Create("France",  "FR"),
            Country.Create("Netherlands", "NL"),
            Country.Create("Portugal", "PT"),
            Country.Create("Sweden",  "SE"),
            Country.Create("Denmark", "DK"),
            Country.Create("Norway",  "NO"),
            Country.Create("Switzerland", "CH"),
            Country.Create("Austria", "AT"),
            Country.Create("Ireland", "IE"),
            Country.Create("Scotland", "GB"),
            Country.Create("Wales", "GB"),
            Country.Create("Croatia", "HR"),
            Country.Create("Czech Republic", "CZ"),
            Country.Create("Poland", "PL"),
            Country.Create("Hungary", "HU"),
            Country.Create("Greece", "GR"),
            Country.Create("Turkey", "TR"),
            Country.Create("Russia", "RU"),
            Country.Create("Ukraine", "UA"),
            Country.Create("Brazil", "BR"),
            Country.Create("Argentina", "AR"),
            Country.Create("Mexico", "MX"),
            Country.Create("United States", "US"),
            Country.Create("Canada", "CA"),
    ];
            
            


    
}