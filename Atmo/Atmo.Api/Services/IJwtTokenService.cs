using Atmo.Api.Data.Entities;

namespace Atmo.Api.Services;

public interface IJwtTokenService
{
    string CreateAccessToken(ApplicationUser user, IList<string> roles);
}