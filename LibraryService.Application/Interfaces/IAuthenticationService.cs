using LibraryService.Application.DTO;

namespace LibraryService.Application.Interfaces;

public interface IAuthenticationService
{
    Task<User> AuthenticateAsync(string email, string password);
}