using AuthenticationService.Models;
using AuthenticationService.Providers;
using helpers;
using helpers.Atttibutes;
using helpers.Exceptions;
using helpers.Models;
using Microsoft.Extensions.Logging;

namespace AuthenticationService.Features;

[Feature(Desc = "SignUp")]
public class SignUp(ILogger<SignUp> logger, IAuthProvider authProvider)
    : BaseServiceFeature
{
    [Entry]
    public async Task<ApiResponse> Entry([FromJsonBody] SignUpModel signUp)
    {
        var validationResult = Validate(signUp);
        
        if (!string.IsNullOrWhiteSpace(validationResult))
            throw new ApiRequestStatusException(400, validationResult);

        var result = await authProvider.SignUp(signUp);
        logger.LogInformation(result);
        
        if (!string.IsNullOrWhiteSpace(result))
            throw new ApiRequestStatusException(400, result);
        return new ApiResponse
        {
            Success = true,
            ResponseMessage = "User signed up successfully"
        };

    }

    public static string Validate(SignUpModel payload)
    {
        if (payload.Password != payload.ConfirmPassword)
        {
            return "Passwords do not match";
        }

        return "";
    }
}