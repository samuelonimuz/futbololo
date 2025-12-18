using Hattrick.Application.Contracts.Data;
using Hattrick.Application.Contracts.Ports;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Contexts;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Queries;

// public class FindStandingsByLeagueIdQuery(DomainContextBase context): IFindStandingsByLeagueIdQuery
// {
//     // public async Task<TableEntriesData?> Fetch(string leagueId)
//     // {
//     //     // return await context.Seasons
//     //     //     .Where(s => s.LeagueId == leagueId) 
//     //     //     .OrderByDescending(s => s.StartYear) // Usually you want the most recent season
//     //     //     .Select(s => new TableEntriesData
//     //     //     {
//     //     //         // EF Core uses the conversion defined in SeasonConfiguration here
//     //     //         Entries = s.TableEntries 
//     //     //     })
//     //     //     .FirstOrDefaultAsync();
//     // }
// }