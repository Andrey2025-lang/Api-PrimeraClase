using LibraryService.Application.DTO;

namespace LibraryService.Application.Interfaces;

public interface ITokenGenerator
{
    string GenerateToken(User user);
}