
using ModerniseLegacyOrder.Handlers.Core;
using ModerniseLegacyOrder.Services.Core;

namespace ModerniseLegacyOrder.Steps;

public class EmbroideryCalculator : IStep
{
    private readonly ISchoolPricingService _pricingService;
    private const decimal EmbroideryFlatFee = 5.50m;  // just for test should be fetched from database or service in real world

    public int StepNumber => 3;

    public EmbroideryCalculator(ISchoolPricingService pricingService)
    {
        _pricingService = pricingService;
    }

    public async Task ExecuteAsync(OrderProcessingContext context, CancellationToken ct)
    {
        decimal runningTotal = 0;

        foreach (var item in context.Order.Items)
        {
            decimal tierDiscount = await _pricingService.GetTierDiscountAsync(
                context.Order.SchoolId,
                item.ProductId,
                ct
            );

            decimal finalItemPrice = item.BasePrice * tierDiscount;

            // 2. Add embroidery flat upcharge if selected
            if (item.RequiresEmbroidery)
            {
                finalItemPrice += EmbroideryFlatFee;
            }

            runningTotal += finalItemPrice * item.Quantity;
        }

        // Save computed state directly back to the execution context
        context.TotalAmount = runningTotal;
    }
}
