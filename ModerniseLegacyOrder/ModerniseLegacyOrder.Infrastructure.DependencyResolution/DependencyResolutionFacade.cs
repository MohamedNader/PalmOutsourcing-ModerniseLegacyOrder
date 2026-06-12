using Microsoft.Extensions.DependencyInjection;

namespace ModerniseLegacyOrder.Infrastructure.DependencyResolution;

public class DependencyResolutionFacade
{
    public DependencyResolutionFacade(IServiceCollection serviceCollection)
    {
        HandlersModule.Initialize(serviceCollection);
        ProcessesModule.Initialize(serviceCollection);
        ServicesModule.Initialize(serviceCollection);
    }
}
