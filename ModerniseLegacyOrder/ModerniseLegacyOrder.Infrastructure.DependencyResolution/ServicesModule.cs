using Microsoft.Extensions.DependencyInjection;
using ModerniseLegacyOrder.Handlers;
using ModerniseLegacyOrder.Handlers.Core;
using ModerniseLegacyOrder.Services;
using ModerniseLegacyOrder.Services.Core;

namespace ModerniseLegacyOrder.Infrastructure.DependencyResolution;

internal class ServicesModule
{
    internal static void Initialize(IServiceCollection services)
    {
        services.AddScoped<ISchoolPricingService, SchoolPricingService>();
    }
}
