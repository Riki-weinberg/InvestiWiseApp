namespace InvestiWise.Api.Contracts;

public record InvestorProfileDto(
    int HorizonYears,
    decimal Amount,
    RiskTolerance RiskTolerance,
    LiquidityNeed LiquidityNeed
);


