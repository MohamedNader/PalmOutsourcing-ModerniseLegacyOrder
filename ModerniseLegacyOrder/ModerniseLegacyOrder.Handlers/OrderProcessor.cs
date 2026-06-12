using ModerniseLegacyOrder.Handlers.Core;
using ModerniseLegacyOrder.DTOs;

namespace ModerniseLegacyOrder.Handlers;

public class OrderProcessor : IOrderProcessor
{
    private readonly IReadOnlyList<IStep> _steps;

    public OrderProcessor(IEnumerable<IStep> steps)
    {
        _steps = steps.OrderBy(x => x.StepNumber).ToList();
    }

    public async Task<OrderProcessingContext> ProcessAsync(CreateOrderDTO createOrderDTO, CancellationToken ct)
    {
        var context = new OrderProcessingContext(createOrderDTO);

        foreach (var step in _steps)
        {
            await step.ExecuteAsync(context, ct);

            if (context.ValidationErrors.Any())
            {
                context.IsValidated = false;
                break;
            }
        }

        return context;
    }
}
