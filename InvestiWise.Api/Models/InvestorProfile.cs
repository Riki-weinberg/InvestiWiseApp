using System.ComponentModel.DataAnnotations.Schema;
using InvestiWise.Api.Contracts;

namespace InvestiWise.Api.Models;

public class InvestorProfile
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int HorizonYears { get; set; }
    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }
    public RiskTolerance RiskTolerance { get; set; }
    public LiquidityNeed LiquidityNeed { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = default!;
}
