using LibraryService.Application.Interfaces;
using LibraryService.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace LibraryService.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddTransient<ILibrariesService, LibrariesService>();
        services.AddTransient<IBooksService, BooksService>();
        services.AddScoped<IAuthenticationService, AuthenticationService>();

        return services;
    }
}