using ModerniseLegacyOrder.Services.Core;

namespace ModerniseLegacyOrder.Services
{
    public class SchoolPricingService : ISchoolPricingService
    {
        public Task<decimal> GetTierDiscountAsync(string schoolId, string productId, CancellationToken ct)
        {
            return Task.FromResult(schoolId == "BRINDLEFORD-ACADEMY" ? 0.90m : 1.00m);
        }
    }
}
