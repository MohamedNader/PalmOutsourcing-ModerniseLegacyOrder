using ModerniseLegacyOrder.Handlers.Core;

namespace ModerniseLegacyOrder.Steps;

public class InventoryCheck : IStep
{
    public int StepNumber => 4;
    public async Task ExecuteAsync(OrderProcessingContext context, CancellationToken ct)
    {
    }
}
