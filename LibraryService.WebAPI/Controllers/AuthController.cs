using System.Threading.Tasks;
using LibraryService.Application.DTO;
using LibraryService.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryService.WebAPI.Controllers;

[ApiController]
public class AuthController : ControllerBase
{
    private readonly IAuthenticationService _authenticationService;
    private readonly ITokenGenerator _tokenGenerator;

    public AuthController(IAuthenticationService authenticationService, ITokenGenerator tokenGenerator)
    {
        _authenticationService = authenticationService;
        _tokenGenerator = tokenGenerator;
    }

    [HttpPost("/login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(User user)
    {
        var validUser = await _authenticationService.AuthenticateAsync(user.Email, user.Password);
        if (validUser is null)
            return Unauthorized();

        var token = _tokenGenerator.GenerateToken(validUser);
        return Ok(new TokenResponse(token));
    }
}