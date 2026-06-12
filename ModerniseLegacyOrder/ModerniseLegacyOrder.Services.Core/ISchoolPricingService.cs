namespace ModerniseLegacyOrder.Services.Core
{
    public interface ISchoolPricingService
    {
        Task<decimal> GetTierDiscountAsync(string schoolId, string productId, CancellationToken ct);
    }
}
