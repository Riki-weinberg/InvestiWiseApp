namespace InvestiWise.Api.Models;

public class Portfolio
{
    public int Id { get; set; }
    public int UserId { get; set; }                  // אופציונלי
    public string RiskLevel { get; set; } = "Med";   // Low/Med/High
    public string? Commentary { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<PortfolioAllocation> Allocations { get; set; } = new();
}