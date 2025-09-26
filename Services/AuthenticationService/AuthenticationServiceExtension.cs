using AuthenticationService.Features;
using AuthenticationService.Providers;
using helpers;
using Microsoft.Extensions.DependencyInjection;

namespace AuthenticationService;

public static class AuthenticationServiceExtension
{
    public static IServiceCollection AddAuthenticationService(this IServiceCollection services)
    {
        services.AddSingleton<IAuthProvider, AuthProvider>()
            .AddSingleton<BaseServiceFeature, Login>()
            .AddSingleton<BaseServiceFeature, SignUp>()
            ;
        return services;
    }
}