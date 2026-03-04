using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApiClinica.Data;
using ApiClinica.DTOs;
using ApiClinica.Models;
using ApiClinica.Services;
using BCrypt.Net;
using Microsoft.AspNetCore.Authorization;

namespace ApiClinica.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly TokenService _tokenService;

    public AuthController(AppDbContext db, TokenService tokenService)
    {
        _db = db;
        _tokenService = tokenService;
    }

    [Authorize]
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        if (await _db.Users.AnyAsync(u => u.Nickname == dto.Nickname))
            return BadRequest(new { message = "El usuario ya existe." });

        var role = await _db.Roles.FindAsync(dto.Role);
        if (role == null)
            return BadRequest(new { message = "Rol no válido." });

        var user = new User
        {
            Nickname = dto.Nickname,
            Password = BCrypt.Net.BCrypt.HashPassword(dto.Password),   // ← Hasheo con BCrypt
            Firstname = dto.Firstname,
            Lastname = dto.Lastname,
            Role = dto.Role,
            UserCreate = 1 // Será reemplazado por el usuario autenticado cuando aplique
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        var token = _tokenService.GenerateToken(user.Id, user.Nickname, role.Name);

        return Ok(new AuthResponseDto(token, user.Nickname, user.Firstname, user.Lastname, role.Name));
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var user = await _db.Users
            .Include(u => u.RoleNav)
            .FirstOrDefaultAsync(u => u.Nickname == dto.Nickname && u.Active);

        if (user == null)
            return Unauthorized(new { message = "Credenciales inválidas." });

        if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.Password))
            return Unauthorized(new { message = "Credenciales inválidas." });

        var roleName = user.RoleNav?.Name ?? "user";
        var token = _tokenService.GenerateToken(user.Id, user.Nickname, roleName);

        return Ok(new AuthResponseDto(token, user.Nickname, user.Firstname, user.Lastname, roleName));
    }
}
