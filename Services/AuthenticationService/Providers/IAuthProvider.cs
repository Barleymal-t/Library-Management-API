using AuthenticationService.Models;
using SharedLibs.Models;

namespace AuthenticationService.Providers;

public interface IAuthProvider
{
    Task<User?> Login(LoginModel loginModel);
    Task<string?> SignUp(SignUpModel user);
}