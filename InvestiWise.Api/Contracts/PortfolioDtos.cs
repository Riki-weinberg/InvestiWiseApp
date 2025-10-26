namespace InvestiWise.Api.Contracts;
using InvestiWise.Api.Contracts;
using System;
using System.Collections.Generic;

public class RecommendRequest
{
    public int? UserId {get; set;}
    public int? HorizonYears { get; set; }
    public RiskTolerance? RiskTolerance { get; set; }
    public LiquidityNeed? LiquidityNeed { get; set; } 
    public decimal? Amount { get; set; }

}

public class PortfolioResponse
{
    public int Id { get; set; }
    public string RiskLevel { get; set; } = "";
    public string? Commentary { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<AllocationItem> Allocations { get; set; } = new();

    public class AllocationItem
    {
        public string AssetClass { get; set; } = "";
        public decimal Percent { get; set; }
    }
}