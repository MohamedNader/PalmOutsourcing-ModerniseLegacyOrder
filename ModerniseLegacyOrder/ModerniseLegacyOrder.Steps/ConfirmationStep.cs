
using ModerniseLegacyOrder.Handlers.Core;

namespace ModerniseLegacyOrder.Steps;

public class ConfirmationStep : IStep
{
    public int StepNumber => 6;
    public async Task ExecuteAsync(OrderProcessingContext context, CancellationToken ct)
    {
        // Implementation for confirmation step
    }
}
