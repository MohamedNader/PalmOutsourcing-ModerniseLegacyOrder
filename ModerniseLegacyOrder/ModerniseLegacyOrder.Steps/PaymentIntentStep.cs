using ModerniseLegacyOrder.Handlers.Core;

namespace ModerniseLegacyOrder.Steps;

public class PaymentIntentStep : IStep
{
    public int StepNumber => 5;

    public async Task ExecuteAsync(OrderProcessingContext context, CancellationToken ct)
    {
    }
}
