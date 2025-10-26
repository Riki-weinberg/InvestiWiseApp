using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using InvestiWise.Api.Data;
using InvestiWise.Api.Models;
using InvestiWise.Api.Services;
using InvestiWise.Api.Contracts;

namespace InvestiWise.Api.Controllers;
[ApiController]
[Route("api/[controller]")]
public class PortfolioController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IAllocatorService _allocator;

    public PortfolioController(AppDbContext db, IAllocatorService allocator)
    {
        _db = db;
        _allocator = allocator;
    }



    [Authorize]
    [HttpPost("recommend")]
    public async Task<ActionResult<PortfolioResponse>> Recommend([FromBody] RecommendRequest req, CancellationToken ct)
    {
        if(req.HorizonYears is null ||
            req.RiskTolerance is null ||
            req.LiquidityNeed is null)
            {
                return BadRequest("Missing profile fields");
            }

            var profile = new InvestorProfile
            {
                UserId = req.UserId ?? 0,
                HorizonYears = req.HorizonYears.Value,
                RiskTolerance = req.RiskTolerance!.Value,
                LiquidityNeed = req.LiquidityNeed!.Value,
                Amount = req.Amount ?? 0,
                CreatedAt = DateTime.UtcNow
            };

            // נשמור גם את הפרופיל אם הגיע חדש
            _db.InvestorProfiles.Add(profile);
        

        var portfolio = await _allocator.RecommendAsync(profile, profile.UserId, ct);
        _db.Portfolios.Add(portfolio);
        await _db.SaveChangesAsync(ct);

        var resp = new PortfolioResponse
        {
            Id = portfolio.Id,
            RiskLevel = portfolio.RiskLevel,
            Commentary = portfolio.Commentary,
            CreatedAt = portfolio.CreatedAt,
            Allocations = portfolio.Allocations.ConvertAll(a => new PortfolioResponse.AllocationItem
            {
                AssetClass = a.AssetClass,
                Percent = a.Percent
            })
        };

        return Ok(resp);
    }


    [HttpGet("{id:int}")]
    public async Task<ActionResult<PortfolioResponse>> GetById([FromRoute] int id, CancellationToken ct)
    {
        var p = await _db.Portfolios
            .Include(x => x.Allocations)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (p == null) return NotFound();

        var resp = new PortfolioResponse
        {
            Id = p.Id,
            RiskLevel = p.RiskLevel,
            Commentary = p.Commentary,
            CreatedAt = p.CreatedAt,
            Allocations = p.Allocations.ConvertAll(a => new PortfolioResponse.AllocationItem
            {
                AssetClass = a.AssetClass,
                Percent = a.Percent
            })
        };

        return Ok(resp);
    }
}
