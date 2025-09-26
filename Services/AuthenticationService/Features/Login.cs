using AuthenticationService.Models;
using AuthenticationService.Providers;
using helpers;
using helpers.Atttibutes;
using helpers.Models;
using helpers.Session;
using Microsoft.Extensions.Logging;

namespace AuthenticationService.Features;

[Feature(Desc = "Login")]
public class Login(
    ISessionManager sessionManager,
    ILogger<Login> logger,
    IAuthProvider authProvider) : BaseServiceFeature
{
    [Entry]
    public async Task<ApiResponse> Entry([FromJsonBody] LoginModel login)
    {
        var result = await authProvider.Login(login);

        if (result == null)
        {
            logger.LogWarning("Login failed for user {Username}", login.Email);
            return BadRequest(new ApiResponse { Success = false, ResponseMessage = "Invalid credentials wai" });
        }

        AuthorizedUser authorizedUser = new AuthorizedUser
        {
            Role = [result.Role],
            UserId = result.Id.ToString(),
            Username = result.Email,
            TokenExpiry = DateTime.Now.AddDays(1)
        };

        var session = await sessionManager.SetAuthorizedUser(authorizedUser);

        return new ApiResponse
        {
            Success = true, ResponseMessage = "Login successful",
            Data = new { Token = session.SessionKey, Expiry = authorizedUser.TokenExpiry, User = authorizedUser }
        };
    }
}