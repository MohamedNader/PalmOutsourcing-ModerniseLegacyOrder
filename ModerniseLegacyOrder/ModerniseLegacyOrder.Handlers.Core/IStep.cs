namespace ModerniseLegacyOrder.Handlers.Core;

public interface IStep
{
    int StepNumber { get; }

    Task ExecuteAsync(OrderProcessingContext context, CancellationToken ct);
}
