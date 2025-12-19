namespace Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Data;

public class TableEntryRawDto
{
    public ClubIdDto ClubId { get; set; }
    public int Position { get; set; }
    public int Won { get; set; }
    public int Drawn { get; set; }
    public int Lost { get; set; }
    public int GoalsFor { get; set; }
    public int GoalsAgainst { get; set; }
    public int Points { get; set; }
}

public class ClubIdDto
{
    public string Value { get; set; }
}
