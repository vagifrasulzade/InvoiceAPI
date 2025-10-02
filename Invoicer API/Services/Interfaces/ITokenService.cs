using Invoicer_API.Models;

namespace Invoicer_API.Services.Interfaces;

public interface ITokenService
{
    string GenerateToken(User user);

}
