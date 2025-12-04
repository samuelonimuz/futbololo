using Domaincrafters.Domain;
using System;


namespace Hattrick.Domain.Authentication;
public interface IRefreshTokenRepository : IRepository<RefreshToken, RefreshTokenId>
{ 
}
