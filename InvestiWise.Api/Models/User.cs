namespace InvestiWise.Api.Models;

public class User
{
    public int Id { get; set; }
    public string Email { get; set; } = default!;
    public string FullName { get; set; } = default!;
    public string NationalId { get; set; } = default!; // ת"ז
    public DateTime BirthDate { get; set; }
    public string PasswordHash { get; set; } = default!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<InvestorProfile> Profiles { get; set; } = new List<InvestorProfile>();

}
