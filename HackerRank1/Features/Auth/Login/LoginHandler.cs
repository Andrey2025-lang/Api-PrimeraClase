using LibraryService.WebAPI.Domain.Entities;
using LibraryService.WebAPI.Infrastructure.Security;
using MediatR;

namespace LibraryService.WebAPI.Features.Auth.Login;

public class LoginHandler : IRequestHandler<LoginQuery, LoginResponse>
{
    private readonly JwtSettings _jwtSettings;

    public LoginHandler(JwtSettings jwtSettings)
    {
        _jwtSettings = jwtSettings;
    }

    public Task<LoginResponse> Handle(LoginQuery request, CancellationToken cancellationToken)
    {
        if (request.Email != "admin" || request.Password != "1234")
        {
            throw new UnauthorizedAccessException("Invalid credentials.");
        }

        var user = new User
        {
            Id = 1,
            Email = request.Email,
            Password = request.Password,
            Role = "admin"
        };

        var token = TokenGenerator.GenerateToken(user, _jwtSettings);

        return Task.FromResult(new LoginResponse(token));
    }
}