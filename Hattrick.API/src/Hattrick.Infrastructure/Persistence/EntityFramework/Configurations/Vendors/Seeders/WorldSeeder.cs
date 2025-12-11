using Hattrick.Domain.Authentication;
using Hattrick.Domain.Club;
using Hattrick.Domain.Players;
using Hattrick.Domain.World;
using Microsoft.EntityFrameworkCore;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Vendors.Seeders;

public static class WorldSeeder
{
    private static readonly string[] ShirtColors =
    [
        "#1f77b4", "#ff7f0e", "#2ca02c", "#d62728", "#9467bd",
        "#8c564b", "#e377c2", "#7f7f7f", "#bcbd22", "#17becf",
        "#393b79", "#637939", "#8c6d31", "#843c39", "#7b4173",
        "#5254a3", "#9c9ede", "#8ca252", "#bd9e39", "#ad494a",
        "#a55194", "#6b6ecf", "#b5cf6b", "#e7ba52", "#d6616b",
        "#ce6dbd", "#9c9ede", "#cedb9c", "#e7969c", "#de9ed6",
        "#393b79", "#5254a3", "#6b6ecf", "#9c9ede", "#637939",
        "#8ca252", "#b5cf6b", "#cedb9c", "#8c6d31", "#bd9e39",
        "#e7ba52", "#a55194", "#ce6dbd", "#de9ed6", "#d6616b",
        "#ad494a", "#e7969c", "#f7b6d2", "#c7c7c7", "#dbdb8d",
        "#9edae5", "#393b79", "#5254a3", "#6b6ecf", "#9c9ede",
        "#637939", "#8ca252", "#b5cf6b", "#cedb9c", "#8c6d31",
        "#bd9e39", "#e7ba52", "#a55194", "#ce6dbd", "#de9ed6",
        "#d6616b", "#ad494a", "#e7969c", "#f7b6d2", "#c7c7c7",
        "#dbdb8d", "#9edae5", "#393b79", "#5254a3", "#6b6ecf", "#9c9ede",
        "#637939", "#8ca252", "#b5cf6b", "#cedb9c", "#8c6d31", "#bd9e39"
    ];
    
        private static readonly string[] EnglandClubNames =
    [
        "Ashford United",
        "Brampton Rovers",
        "Kingsmere City",
        "Northbridge Albion",
        "Westford Athletic",
        "Hampton Borough",
        "Easthaven Wanderers",
        "Ridgewell County",
        "Creswell Town",
        "Oldminster FC",
        "Stratford Vale",
        "Mapleton Rangers",
        "Fairhaven Harriers",
        "Bridgemore City",
        "Holloway United"
    ];

    private static readonly string[] SpainClubNames =
    [
        "Atlético Iberia",
        "Real Castellón",
        "Deportivo Costa Azul",
        "CF Monteluz",
        "UD Valdoria",
        "Sporting Sierra Blanca",
        "Racing Bahía Roja",
        "FC Almeríos",
        "Real Puerto del Sol",
        "CD Villaluz",
        "Atlético Nueva Granada",
        "Real Santagracia",
        "Unión Mediterránea",
        "Club Costa Dorada",
        "Fénix de Castilla"
    ];

    private static readonly string[] ItalyClubNames =
    [
        "Virtus Verona Sud",
        "Calcio Monteverde",
        "Azzurri del Piemonte",
        "Sportiva Fiorenza",
        "Torri Bianconeri",
        "Reggiana Adriatica",
        "Club Bergamo Est",
        "Unione Calcio Trinacria",
        "Lombardia Rossoneri",
        "Pro Valmontone",
        "Calcio Serranova",
        "Sportiva Ravenese",
        "Triestina Nuova",
        "Audace Civitella",
        "Real Ventimiglia"
    ];

    private static readonly string[] GermanyClubNames =
    [
        "FC Nordlingen",
        "SV Rotthal",
        "TSV Bergstadt",
        "SC Adlerheim",
        "Borussia Lichtenwald",
        "Eintracht Falkenberg",
        "Fortuna Rheindorf",
        "Hansa Grünwald",
        "Lokomotive Ebersheim",
        "Preußen Mühlstadt",
        "Wolfsburger SV",
        "Rot-Weiss Höhenkirch",
        "Dynamo Rheinbach",
        "Kickers Blauheim",
        "Greuther Talburg"
    ];

    private static readonly string[] FranceClubNames =
    [
        "Olympique de Valmont",
        "Racing Club Marcellin",
        "US Côte d’Azur",
        "AS Montclair",
        "Red Star Artois",
        "Parisien Stade Nord",
        "Girondins du Rhône",
        "SC Antibes",
        "Stade Monflanquin",
        "Toulouse Métropole FC",
        "Lille Atlantique",
        "Olympique de Bréval",
        "Bretagne Sud FC",
        "AS Montreville",
        "Lyonnais Estuaire"
    ];

    private static readonly string[] BelgiumClubNames =
    [
        "Koninklijke SK Bruggen",
        "Antwerpen Rood-Zwart",
        "Union Oosthaven",
        "Sportkring Meeren",
        "KVC Houtland",
        "Racing Dendermeer",
        "Westerlo Noord FC",
        "Club Gentbrugge",
        "KAA Valkenbos",
        "Beerschot Blauwwit",
        "Oostende Zeehaven",
        "Leuven United",
        "Charleroi Zuidpark",
        "Waasland Rovers",
        "KV Meulegem"
    ];

    private static readonly string[] GenericClubNames =
    [
        "International FC",
        "United Sporting Club",
        "National Athletic",
        "Central Rovers",
        "Borderline Rangers",
        "Highland FC",
        "Riverplate Union",
        "Metropolitan SC",
        "Continental FC",
        "Royal Sporting",
        "Northern Stars",
        "Western Lions",
        "Harbor FC",
        "Republic Wanderers",
        "Cosmos United"
    ];
    
    public static async Task SeedAsync(DomainContextBase db)
    {
        // 1) Countries
        var countries = await SeedCountriesAsync(db);

        // 2) Leagues
        var leagues  = await SeedLeaguesAsync(db, countries);

        // 3) Clubs
        await SeedClubsAsync(db, countries, leagues);
    }


    private static async Task<List<Country>> SeedCountriesAsync(DomainContextBase db)
    {
        if (await db.Countries.AnyAsync())
            return await db.Countries.ToListAsync();

        var countries = new List<Country>
        {
            Country.Create("Belgium", "BE"),
            Country.Create("England", "GB"),
            Country.Create("Scotland", "GB"),
            Country.Create("Wales", "GB"),
            Country.Create("Northern Ireland", "GB"),
            Country.Create("Spain", "ES"),
            Country.Create("Italy", "IT"),
            Country.Create("Germany", "DE"),
            Country.Create("France", "FR"),
            Country.Create("Netherlands", "NL"),
            Country.Create("Portugal", "PT"),
            Country.Create("Sweden", "SE"),
            Country.Create("Denmark", "DK"),
            Country.Create("Norway", "NO"),
            Country.Create("Switzerland", "CH"),
            Country.Create("Austria", "AT"),
            Country.Create("Ireland", "IE"),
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
            Country.Create("Afghanistan", "AF"),
            Country.Create("�land Islands", "AX"),
            Country.Create("Albania", "AL"),
            Country.Create("Algeria", "DZ"),
            Country.Create("American Samoa", "AS"),
            Country.Create("Andorra", "AD"),
            Country.Create("Angola", "AO"),
            Country.Create("Anguilla", "AI"),
            Country.Create("Antarctica", "AQ"),
            Country.Create("Antigua and Barbuda", "AG"),
            Country.Create("Armenia", "AM"),
            Country.Create("Aruba", "AW"),
            Country.Create("Australia", "AU"),
            Country.Create("Azerbaijan", "AZ"),
            Country.Create("Bahamas", "BS"),
            Country.Create("Bahrain", "BH"),
            Country.Create("Bangladesh", "BD"),
            Country.Create("Barbados", "BB"),
            Country.Create("Belarus", "BY"),
            Country.Create("Belize", "BZ"),
            Country.Create("Benin", "BJ"),
            Country.Create("Bermuda", "BM"),
            Country.Create("Bhutan", "BT"),
            Country.Create("Bolivia", "BO"),
            Country.Create("Bonaire, Sint Eustatius and Saba", "BQ"),
            Country.Create("Bosnia and Herzegovina", "BA"),
            Country.Create("Botswana", "BW"),
            Country.Create("Bouvet Island", "BV"),
            Country.Create("British Indian Ocean Territory", "IO"),
            Country.Create("Brunei Darussalam", "BN"),
            Country.Create("Bulgaria", "BG"),
            Country.Create("Burkina Faso", "BF"),
            Country.Create("Burundi", "BI"),
            Country.Create("Cambodia", "KH"),
            Country.Create("Cameroon", "CM"),
            Country.Create("Cape Verde", "CV"),
            Country.Create("Cayman Islands", "KY"),
            Country.Create("Central African Republic", "CF"),
            Country.Create("Chad", "TD"),
            Country.Create("Chile", "CL"),
            Country.Create("China", "CN"),
            Country.Create("Christmas Island", "CX"),
            Country.Create("Cocos (Keeling) Islands", "CC"),
            Country.Create("Colombia", "CO"),
            Country.Create("Comoros", "KM"),
            Country.Create("Congo", "CG"),
            Country.Create("Congo (Democratic Republic)", "CD"),
            Country.Create("Cook Islands", "CK"),
            Country.Create("Costa Rica", "CR"),
            Country.Create("C�te d'Ivoire", "CI"),
            Country.Create("Cuba", "CU"),
            Country.Create("Cura�ao", "CW"),
            Country.Create("Cyprus", "CY"),
            Country.Create("Djibouti", "DJ"),
            Country.Create("Dominica", "DM"),
            Country.Create("Dominican Republic", "DO"),
            Country.Create("Ecuador", "EC"),
            Country.Create("Egypt", "EG"),
            Country.Create("El Salvador", "SV"),
            Country.Create("Equatorial Guinea", "GQ"),
            Country.Create("Eritrea", "ER"),
            Country.Create("Estonia", "EE"),
            Country.Create("Eswatini", "SZ"),
            Country.Create("Ethiopia", "ET"),
            Country.Create("Falkland Islands", "FK"),
            Country.Create("Faroe Islands", "FO"),
            Country.Create("Fiji", "FJ"),
            Country.Create("Finland", "FI"),
            Country.Create("French Guiana", "GF"),
            Country.Create("French Polynesia", "PF"),
            Country.Create("French Southern Territories", "TF"),
            Country.Create("Gabon", "GA"),
            Country.Create("Gambia", "GM"),
            Country.Create("Georgia", "GE"),
            Country.Create("Ghana", "GH"),
            Country.Create("Gibraltar", "GI"),
            Country.Create("Greenland", "GL"),
            Country.Create("Grenada", "GD"),
            Country.Create("Guadeloupe", "GP"),
            Country.Create("Guam", "GU"),
            Country.Create("Guatemala", "GT"),
            Country.Create("Guernsey", "GG"),
            Country.Create("Guinea", "GN"),
            Country.Create("Guinea-Bissau", "GW"),
            Country.Create("Guyana", "GY"),
            Country.Create("Haiti", "HT"),
            Country.Create("Heard Island and McDonald Islands", "HM"),
            Country.Create("Honduras", "HN"),
            Country.Create("Hong Kong", "HK"),
            Country.Create("Iceland", "IS"),
            Country.Create("India", "IN"),
            Country.Create("Indonesia", "ID"),
            Country.Create("Iran", "IR"),
            Country.Create("Iraq", "IQ"),
            Country.Create("Isle of Man", "IM"),
            Country.Create("Israel", "IL"),
            Country.Create("Jamaica", "JM"),
            Country.Create("Japan", "JP"),
            Country.Create("Jersey", "JE"),
            Country.Create("Jordan", "JO"),
            Country.Create("Kazakhstan", "KZ"),
            Country.Create("Kenya", "KE"),
            Country.Create("Kiribati", "KI"),
            Country.Create("Kuwait", "KW"),
            Country.Create("Kyrgyzstan", "KG"),
            Country.Create("Lao People's Democratic Republic", "LA"),
            Country.Create("Latvia", "LV"),
            Country.Create("Lebanon", "LB"),
            Country.Create("Lesotho", "LS"),
            Country.Create("Liberia", "LR"),
            Country.Create("Libya", "LY"),
            Country.Create("Liechtenstein", "LI"),
            Country.Create("Lithuania", "LT"),
            Country.Create("Luxembourg", "LU"),
            Country.Create("Macao", "MO"),
            Country.Create("Madagascar", "MG"),
            Country.Create("Malawi", "MW"),
            Country.Create("Malaysia", "MY"),
            Country.Create("Maldives", "MV"),
            Country.Create("Mali", "ML"),
            Country.Create("Malta", "MT"),
            Country.Create("Marshall Islands", "MH"),
            Country.Create("Martinique", "MQ"),
            Country.Create("Mauritania", "MR"),
            Country.Create("Mauritius", "MU"),
            Country.Create("Mayotte", "YT"),
            Country.Create("Micronesia", "FM"),
            Country.Create("Moldova", "MD"),
            Country.Create("Monaco", "MC"),
            Country.Create("Mongolia", "MN"),
            Country.Create("Montenegro", "ME"),
            Country.Create("Montserrat", "MS"),
            Country.Create("Morocco", "MA"),
            Country.Create("Mozambique", "MZ"),
            Country.Create("Myanmar", "MM"),
            Country.Create("Namibia", "NA"),
            Country.Create("Nauru", "NR"),
            Country.Create("Nepal", "NP"),
            Country.Create("New Caledonia", "NC"),
            Country.Create("New Zealand", "NZ"),
            Country.Create("Nicaragua", "NI"),
            Country.Create("Niger", "NE"),
            Country.Create("Nigeria", "NG"),
            Country.Create("Niue", "NU"),
            Country.Create("Norfolk Island", "NF"),
            Country.Create("North Korea", "KP"),
            Country.Create("North Macedonia", "MK"),
            Country.Create("Oman", "OM"),
            Country.Create("Pakistan", "PK"),
            Country.Create("Palau", "PW"),
            Country.Create("Palestine", "PS"),
            Country.Create("Panama", "PA"),
            Country.Create("Papua New Guinea", "PG"),
            Country.Create("Paraguay", "PY"),
            Country.Create("Peru", "PE"),
            Country.Create("Philippines", "PH"),
            Country.Create("Pitcairn", "PN"),
            Country.Create("Puerto Rico", "PR"),
            Country.Create("Qatar", "QA"),
            Country.Create("R�union", "RE"),
            Country.Create("Romania", "RO"),
            Country.Create("Rwanda", "RW"),
            Country.Create("Saint Barth�lemy", "BL"),
            Country.Create("Saint Helena", "SH"),
            Country.Create("Saint Kitts and Nevis", "KN"),
            Country.Create("Saint Lucia", "LC"),
            Country.Create("Saint Martin", "MF"),
            Country.Create("Saint Pierre and Miquelon", "PM"),
            Country.Create("Saint Vincent and the Grenadines", "VC"),
            Country.Create("Samoa", "WS"),
            Country.Create("San Marino", "SM"),
            Country.Create("Sao Tome and Principe", "ST"),
            Country.Create("Saudi Arabia", "SA"),
            Country.Create("Senegal", "SN"),
            Country.Create("Serbia", "RS"),
            Country.Create("Seychelles", "SC"),
            Country.Create("Sierra Leone", "SL"),
            Country.Create("Singapore", "SG"),
            Country.Create("Sint Maarten", "SX"),
            Country.Create("Slovakia", "SK"),
            Country.Create("Slovenia", "SI"),
            Country.Create("Solomon Islands", "SB"),
            Country.Create("Somalia", "SO"),
            Country.Create("South Africa", "ZA"),
            Country.Create("South Georgia", "GS"),
            Country.Create("South Korea", "KR"),
            Country.Create("South Sudan", "SS"),
            Country.Create("Sri Lanka", "LK"),
            Country.Create("Sudan", "SD"),
            Country.Create("Suriname", "SR"),
            Country.Create("Svalbard and Jan Mayen", "SJ"),
            Country.Create("Taiwan", "TW"),
            Country.Create("Tajikistan", "TJ"),
            Country.Create("Tanzania", "TZ"),
            Country.Create("Thailand", "TH"),
            Country.Create("Timor-Leste", "TL"),
            Country.Create("Togo", "TG"),
            Country.Create("Tokelau", "TK"),
            Country.Create("Tonga", "TO"),
            Country.Create("Trinidad and Tobago", "TT"),
            Country.Create("Tunisia", "TN"),
            Country.Create("Turkmenistan", "TM"),
            Country.Create("Turks and Caicos Islands", "TC"),
            Country.Create("Tuvalu", "TV"),
            Country.Create("Uganda", "UG"),
            Country.Create("United Arab Emirates", "AE"),
            Country.Create("United Kingdom", "GB"), // main UK entry
            Country.Create("United States Minor Outlying Islands", "UM"),
            Country.Create("Uruguay", "UY"),
            Country.Create("Uzbekistan", "UZ"),
            Country.Create("Vanuatu", "VU"),
            Country.Create("Vatican City", "VA"),
            Country.Create("Venezuela", "VE"),
            Country.Create("Vietnam", "VN"),
            Country.Create("Virgin Islands (British)", "VG"),
            Country.Create("Virgin Islands (U.S.)", "VI"),
            Country.Create("Wallis and Futuna", "WF"),
            Country.Create("Western Sahara", "EH"),
            Country.Create("Yemen", "YE"),
            Country.Create("Zambia", "ZM"),
            Country.Create("Zimbabwe", "ZW")

        };
        
        db.Countries.AddRange(countries);
        await db.SaveChangesAsync();

        return countries;
    }
    
    private static async Task<List<League>> SeedLeaguesAsync(
        DomainContextBase db,
        List<Country> countries)
    {
        if (await db.Leagues.AnyAsync())
            return await db.Leagues.ToListAsync();

        var countryByName = countries.ToDictionary(c => c.Name);
        
        var leagues = new List<League>
        {
            League.Create(
                "English League",
                "ENG1",
                countryByName["England"].Id,   // CountryId from the saved entity
                DifficultyLevel.Hard,
                LeagueType.League,
                12, 2, 2
            ),
            League.Create(
                "Spanish League",
                "ESP1",
                countryByName["Spain"].Id,
                DifficultyLevel.Hard,
                LeagueType.League,
                12, 2, 2
            ),
            League.Create(
                "Italian League",
                "ITA1",
                countryByName["Italy"].Id,
                DifficultyLevel.Medium,
                LeagueType.League,
                10, 1, 2
            ),
            League.Create(
                "French League",
                "FRA1",
                countryByName["France"].Id,
                DifficultyLevel.Medium,
                LeagueType.League,
                10, 1, 2
            ),
            League.Create(
                "German League",
                "GER1",
                countryByName["Germany"].Id,
                DifficultyLevel.Medium,
                LeagueType.League,
                10, 1, 2
            ),
            League.Create(
                "Belgian League",
                "BEL1",
                countryByName["Belgium"].Id,
                DifficultyLevel.Easy,
                LeagueType.League,
                8, 1, 2
            )
        };

        db.Leagues.AddRange(leagues);
        await db.SaveChangesAsync();
        
        return leagues;
    }
    
    private static async Task SeedClubsAsync(
        DomainContextBase db,
        List<Country> countries,
        List<League> leagues)
    {
        if (await db.Set<Club>().AnyAsync())
            return;

        var leaguesByShort = leagues.ToDictionary(l => l.ShortName);
        var countriesById  = countries.ToDictionary(c => c.Id);

        var clubs = new List<Club>();
        
        var england = leaguesByShort["ENG1"];
        var spain   = leaguesByShort["ESP1"];
        var italy   = leaguesByShort["ITA1"];
        var germany = leaguesByShort["GER1"];
        var france  = leaguesByShort["FRA1"];
        var belgium = leaguesByShort["BEL1"];
        
        clubs.AddRange(CreateClubsForLeague(
            england,
            countriesById[england.CountryId],
            playableCount: 12,
            EnglandClubNames));

        clubs.AddRange(CreateClubsForLeague(
            spain,
            countriesById[spain.CountryId],
            playableCount: 12,
            SpainClubNames));

        clubs.AddRange(CreateClubsForLeague(
            italy,
            countriesById[italy.CountryId],
            playableCount: 10,
            ItalyClubNames));

        clubs.AddRange(CreateClubsForLeague(
            germany,
            countriesById[germany.CountryId],
            playableCount: 10,
            GermanyClubNames));

        clubs.AddRange(CreateClubsForLeague(
            france,
            countriesById[france.CountryId],
            playableCount: 10,
            FranceClubNames));

        clubs.AddRange(CreateClubsForLeague(
            belgium,
            countriesById[belgium.CountryId],
            playableCount: 8,
            BelgiumClubNames));

        await db.Set<Club>().AddRangeAsync(clubs);
        await db.SaveChangesAsync();
    }
        
    private static IEnumerable<Club> CreateClubsForLeague(
        League league,
        Country country,
        int playableCount,
        string[] namePool)
    {
        const int totalClubs = 15;

        var tierPattern = new List<Tier>
        {
            Tier.SS, Tier.SS,
            Tier.S, Tier.S, Tier.S,
            Tier.A, Tier.A, Tier.A, Tier.A,
            Tier.B, Tier.B, Tier.B,
            Tier.C, Tier.C,
            Tier.D
        };

        var clubs = new List<Club>();

        for (int i = 0; i < totalClubs; i++)
        {
            bool isBackground = i >= playableCount;
            Tier tier = tierPattern[i];

            string clubName = namePool.Length >= totalClubs
                ? namePool[i]
                : namePool[i % namePool.Length];

            // deterministic color based on league + index
            int colorIndex = Math.Abs(HashCode.Combine(league.ShortName, i)) % ShirtColors.Length;
            string tShirtColor = ShirtColors[colorIndex];

            string shieldUrl   = $"shields/{league.ShortName.ToLowerInvariant()}_{i + 1}.svg";
            string stadiumName = $"{clubName} Stadium";
            string category    = isBackground ? "Background" : "Playable";

            var managerId = new ManagerId(); // Empty ManagerId for now

            var club = Club.Create(
                name: clubName,
                shieldUrl: shieldUrl,
                managerId: managerId,
                countryId: country.Id,
                leagueId: league.Id,
                tier: tier,
                catergory: category,
                tShirtColor: tShirtColor,
                stadiumName: stadiumName,
                isBackgroundClub: isBackground,
                trainingSessionsLeft: 0
            );

            clubs.Add(club);
        }

        return clubs;
    }
}


    
