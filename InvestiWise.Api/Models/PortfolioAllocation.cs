namespace InvestiWise.Api.Models;

public class PortfolioAllocation
{
    public int Id { get; set; }
    public int PortfolioId { get; set; }
    public string AssetClass { get; set; } = "";     // Equity/Bond/Cash/Gold
    public decimal Percent { get; set; }

    public Portfolio Portfolio { get; set; } = default!;
}