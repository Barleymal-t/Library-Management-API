using SharedLibs.Models;

namespace AuthenticationService.Models;

public class LoginModel
{
    public string Email { get; set; }
    public string Password { get; set; }
}

public class SignUpModel:AddUserRequest
{
    
    public string Password { get; set; }
    public string ConfirmPassword { get; set; }
}