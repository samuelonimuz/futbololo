using Hattrick.Application.Contracts.Data;

namespace Hattrick.Infrastructure.WebApi.Controllers.Responses;

public class TableEntriesResponse(List<TableEntryResponse> Entries);