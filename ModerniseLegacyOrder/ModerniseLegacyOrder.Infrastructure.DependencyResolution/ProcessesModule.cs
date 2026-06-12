using Microsoft.Extensions.DependencyInjection;
using ModerniseLegacyOrder.Handlers;
using ModerniseLegacyOrder.Handlers.Core;

namespace ModerniseLegacyOrder.Infrastructure.DependencyResolution;

internal class ProcessesModule
{
    internal static void Initialize(IServiceCollection services)
    {
        services.AddScoped<IOrderProcessor, OrderProcessor>();
    }
}
