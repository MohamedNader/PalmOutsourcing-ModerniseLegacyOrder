using ModerniseLegacyOrder.Handlers.Core;

namespace ModerniseLegacyOrder.Steps;

public class OrderValidator : IStep
{
    public int StepNumber => 1;

    public async Task ExecuteAsync(OrderProcessingContext context, CancellationToken ct)
    {
        if (context.Order.Items == null || context.Order.Items.Count == 0)
        {
            context.ValidationErrors.Add("Order must contain items.");
        }
    }
}
