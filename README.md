# OrderHub Modernization - Order Processing Engine

This repository contains the modernized, production-grade implementation of the `OrderProcessor` component for **OrderHub**, migrated from a legacy 1,800-line monolith on .NET Framework 4.7 to a decoupled, testable architecture built on **.NET 8**.

---

## 🏗️ Architectural Overview & Layering

To resolve historical performance bottlenecks during August peak traffic while maintaining zero system downtime, the monolithic processing flow has been refactored using an explicit **Pipeline (Chain of Responsibility)** design pattern. 

The solution is split across independent, modular projects to enforce the **Dependency Inversion Principle** and eliminate circular references:

* **`ModerniseLegacyOrder.DTOs`** Contains immutable data transfer objects and records (`CreateOrderDTO`, `OrderItem`) that define the public API request contracts.
* **`ModerniseLegacyOrder.Services.Core`** **The Core Business Domain Layer.** This project houses pure business abstractions and contracts (such as `ISchoolPricingService`) entirely free from infrastructure details or processing orchestration frameworks. It has zero dependencies on any processing design patterns.
* **`ModerniseLegacyOrder.Handlers.Core`** Defines the pipeline processing abstractions (`IOrderProcessor`, `IStep`) and hosts the sequential execution state wrapper (`OrderProcessingContext`). 
* **`ModerniseLegacyOrder.Handlers`** Hosts the core pipeline orchestration engine (`OrderProcessor`). It depends strictly on abstractions to coordinate the execution flow without being coupled to concrete business implementations.
* **`ModerniseLegacyOrder.Service`** Contains the concrete pipeline step implementations under the `ModerniseLegacyOrder.Steps` namespace (e.g., `EmbroideryCalculator`), leveraging the core services to execute specific business checks.
* **`ModerniseLegacyOrder.Infrastructure.DependencyResolution`** Acts as the centralized **Composition Root**. It maintains exclusive awareness of all concrete classes to register and wire dependencies into the .NET 8 IoC container in their explicit operational sequences.

---

## ⚙️ Core Design Principles

### 1. Short-Circuiting Pipeline Execution
The orchestration engine iterates sequentially over an injected collection of pipeline steps. If any step registers a failure inside `ValidationErrors`, the pipeline short-circuits instantly to protect data state and prevent unnecessary subsequent actions (e.g., stopping payment collection if validation fails):

```csharp
public async Task<OrderProcessingContext> ProcessAsync(CreateOrderDTO createOrderDTO, CancellationToken ct)
{
    var context = new OrderProcessingContext(createOrderDTO);

    foreach (var step in _steps)
    {
        await step.ExecuteAsync(context, ct);

        if (context.ValidationErrors.Any())
        {
            context.IsValidated = false;
            break; // Short-circuit pipeline immediately
        }
    }

    return context;
}