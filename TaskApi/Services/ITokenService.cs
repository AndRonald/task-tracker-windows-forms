using TaskApi.Models;

namespace TaskApi.Services
{
    public interface ITokenService
    {
        AccessToken GenerateToken(User user);
    }
}
