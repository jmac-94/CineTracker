using CineTrack.Application;
using CineTrack.Application.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace CineTrack.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IConfiguration _config;
    private readonly ITokenService _tokens;
    public AuthController(IConfiguration config, ITokenService tokens)
    {
        _config = config;
        _tokens = tokens;
    }

    [HttpPost("login")]
    public IActionResult Login(LoginDto dto)
    {
        var user = _config["DemoUser:Username"];
        var pass = _config["DemoUser:Password"];

        if (dto.Username != user || dto.Password != pass)
            return Unauthorized("Credenciales inválidas.");

        var (token, expiresAt) = _tokens.CreateToken(dto.Username);
        return Ok(new TokenDto(token, expiresAt));
    }
}
