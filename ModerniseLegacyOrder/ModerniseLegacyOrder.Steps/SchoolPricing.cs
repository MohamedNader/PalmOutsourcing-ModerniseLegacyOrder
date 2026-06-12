using ModerniseLegacyOrder.Handlers.Core;

namespace ModerniseLegacyOrder.Steps;

public class SchoolPricing : IStep
{
    public int StepNumber => 2;

    public async Task ExecuteAsync(OrderProcessingContext context, CancellationToken ct)
    {
    }
}
