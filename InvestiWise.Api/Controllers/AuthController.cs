using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using InvestiWise.Api.Contracts;
using InvestiWise.Api.Data;
using InvestiWise.Api.Models;
using InvestiWise.Api.Services;


namespace InvestiWise.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _cfg;

    public AuthController(AppDbContext db, IConfiguration cfg)
    {
        _db = db;
        _cfg = cfg;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto, CancellationToken ct)
    {
        if (await _db.Users.AnyAsync(u => u.Email == dto.Email, ct))
            return BadRequest("Email already exists");
        if (await _db.Users.AnyAsync(u => u.NationalId == dto.NationalId, ct))
            return BadRequest("National ID already exists");

        var user = new User
        {
            FullName = dto.FullName,
            Email = dto.Email,
            NationalId = dto.NationalId,
            BirthDate = dto.BirthDate,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password) // שימי לב ל-namespace
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync(ct);

        var token = GenerateJwt(user);
        return Ok(new AuthResultDto(user.Id, user.FullName, user.Email, token));
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto, CancellationToken ct)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == dto.Email, ct);
        if (user is null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            return Unauthorized("Invalid credentials");

        var token = GenerateJwt(user);
        return Ok(new AuthResultDto(user.Id, user.FullName, user.Email, token));
    }

    private string GenerateJwt(User user)
    {
        var jwt = _cfg.GetSection("Jwt");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        // שימי לב: Claim (גדול), לא claims (שם טיפוס לא קיים)
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim("fullName", user.FullName),
        };

        var token = new JwtSecurityToken(
            issuer: jwt["Issuer"],
            audience: jwt["Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(12),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
