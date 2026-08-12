using LibraryService.Application.DTO;
using LibraryService.Application.Interfaces;

namespace LibraryService.Application.Services;

public class AuthenticationService : IAuthenticationService
{
    public async Task<User> AuthenticateAsync(string email, string password)
    {
        if (email == "admin" && password == "1234")
        {
            return new User { Id = 1, Email = email, Password = password, Role = "admin" };
        }

        return null;
    }
}