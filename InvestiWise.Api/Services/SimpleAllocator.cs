using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using InvestiWise.Api.Models;
using InvestiWise.Api.Contracts; // לוודא שה-enums מוגדרים שם

namespace InvestiWise.Api.Services
{
    public class SimpleAllocator : IAllocatorService
    {
        private record BaseMix(decimal Equity, decimal Bond, decimal Cash, decimal Gold);

        private static BaseMix GetBaseMix(RiskTolerance risk) => risk switch
        {
            RiskTolerance.Low  => new(20, 60, 15, 5),
            RiskTolerance.High => new(75, 15, 5, 5),
            _                  => new(50, 35, 10, 5) // Med
        };

        public Task<Portfolio> RecommendAsync(InvestorProfile profile, int? userId = null, CancellationToken ct = default)
        {
            var baseMix = GetBaseMix(profile.RiskTolerance);
            decimal equity = baseMix.Equity;
            decimal bond   = baseMix.Bond;
            decimal cash   = baseMix.Cash;
            decimal gold   = baseMix.Gold;

            if (profile.HorizonYears <= 2)
            {
                var reduce = 10m;
                equity = Math.Max(0, equity - reduce);
                bond   += reduce * (2m/3m);
                cash   += reduce * (1m/3m);
            }

            var commentary = BuildCommentary(profile, equity, bond, cash, gold);

            var p = new Portfolio
            {
                UserId = userId ?? 0,
                RiskLevel = profile.RiskTolerance.ToString(), // אם RiskLevel הוא string בטבלה
                Commentary = commentary,
                CreatedAt = DateTime.UtcNow,
                Allocations = new List<PortfolioAllocation>
                {
                    new() { AssetClass = "Equity", Percent = equity },
                    new() { AssetClass = "Bond",   Percent = bond   },
                    new() { AssetClass = "Cash",   Percent = cash   },
                    new() { AssetClass = "Gold",   Percent = gold   }
                }
            };

            return Task.FromResult(p);
        }

        private static string BuildCommentary(InvestorProfile p, decimal eq, decimal bd, decimal cs, decimal gd)
        {
            var note = p.HorizonYears <= 2 ? " (הותאם לאופק קצר)" : "";
            return $"תיק מומלץ לרמת סיכון {p.RiskTolerance}{note}. " +
                   $"מניות {eq}%, אג\"ח {bd}%, מזומן {cs}%, זהב {gd}%.";
        }
    }
}
