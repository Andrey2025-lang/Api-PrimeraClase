using MediatR;

namespace LibraryService.WebAPI.Features.Auth.Login;

public record LoginQuery(string Email, string Password) : IRequest<LoginResponse>;