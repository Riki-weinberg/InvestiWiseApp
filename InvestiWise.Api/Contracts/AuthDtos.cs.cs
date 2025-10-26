namespace InvestiWise.Api.Contracts;

public record RegisterDto(
    string FullName,
    string Email,
    string NationalId,
    DateTime BirthDate,
    string Password
);

public record LoginDto(
    string Email,
    string Password
);

public record AuthResultDto(
    int UserId,
    string FullName,
    string Email,
    string Token
);
