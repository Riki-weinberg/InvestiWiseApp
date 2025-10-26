using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InvestiWise.Api.Contracts;
using InvestiWise.Api.Data;
using InvestiWise.Api.Models;
using InvestiWise.Api.Services;


namespace InvestiWise.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PortfileController : ControllerBase
{
    private readonly AppDbContext _db;

    public PortfileController(AppDbContext db)
    {
        _db = db;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] InvestorProfileDto dto, CancellationToken ct)
    {
        
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier) 
                        ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
        if (string.IsNullOrEmpty(userIdStr)) return Unauthorized();
        var userId = int.Parse(userIdStr);
    

    var profile = new InvestorProfile
    {
            UserId = userId,
            HorizonYears = dto.HorizonYears,
            RiskTolerance = dto.RiskTolerance,
            LiquidityNeed = dto.LiquidityNeed,
            Amount = dto.Amount,
            CreatedAt = DateTime.UtcNow
    };

      _db.InvestorProfiles.Add(profile);
        await _db.SaveChangesAsync(ct);

        // מחזיר 201 + מיקום של GET עתידי אם תוסיפי
        return CreatedAtAction(nameof(GetById), new { id = profile.Id }, profile.Id);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<InvestorProfile>> GetById([FromRoute] int id, CancellationToken ct)
    {
        var p = await _db.InvestorProfiles.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (p == null) return NotFound();
        return Ok(p);
    }
}
