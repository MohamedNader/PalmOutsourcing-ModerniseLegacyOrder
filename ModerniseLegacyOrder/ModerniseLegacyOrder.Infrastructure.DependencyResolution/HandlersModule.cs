using Microsoft.Extensions.DependencyInjection;
using ModerniseLegacyOrder.Handlers.Core;
using ModerniseLegacyOrder.Steps;

namespace ModerniseLegacyOrder.Infrastructure.DependencyResolution;

internal class HandlersModule
{
    internal static void Initialize(IServiceCollection services)
    {
        services.AddScoped<IStep, ConfirmationStep>();
        services.AddScoped<IStep, EmbroideryCalculator>();
        services.AddScoped<IStep, InventoryCheck>();
        services.AddScoped<IStep, OrderValidator>();
        services.AddScoped<IStep, PaymentIntentStep>();
        services.AddScoped<IStep, SchoolPricing>();
    }
}
