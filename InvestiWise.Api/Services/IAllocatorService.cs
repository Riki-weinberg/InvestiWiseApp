// InvestiWise.Api/Services/IAllocatorService.cs
namespace InvestiWise.Api.Services;

using System.Threading;
using System.Threading.Tasks;
using InvestiWise.Api.Models;

public interface IAllocatorService
{
    Task<Portfolio> RecommendAsync(
        InvestorProfile profile,
        int? userId = null,
        CancellationToken ct = default);
}
