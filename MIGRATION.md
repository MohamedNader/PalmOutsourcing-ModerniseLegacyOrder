# OrderHub Migration Strategy

## Goal
Modernize OrderHub's legacy 1,800-line `OrderProcessor` to a decoupled .NET 8 service with zero downtime, maintaining seamless backward compatibility with existing WebForms pages and ASMX services.

## Strategy: Strangler Fig & Branch by Abstraction
To eliminate the risk of a "big bang" failure, we will implement the **Strangler Fig pattern** enforced via **Branch by Abstraction**. 

Instead of rewriting every legacy caller across the application simultaneously, we will extract a unified `IOrderProcessor` contract into the .NET Framework 4.7 application. We will then supply two targeted implementations:
1. **`LegacyOrderProcessor`:** Wraps the existing monolith logic.
2. **`OrderProcessorProxy`:** A lightweight adapter that forwards payloads to the new distributed .NET 8 service via HTTP/gRPC.

A centralized feature flag or application configuration toggle will control the active runtime implementation at the abstraction boundary.

## Migration Phases
1. **Interface Extraction:** Introduce `IOrderProcessor` on the legacy side and refactor WebForms/ASMX entry points to depend on it.
2. **Sidecar Deployment:** Build, containerize, and deploy the new .NET 8 Order Processing engine with no active production traffic.
3. **Shadow Execution (Parity Testing):** Route a copy of production payloads to the .NET 8 proxy concurrently. Run the new engine in "Read-Only/Shadow" mode to compare pricing calculations and validation outputs against legacy database results without mutating live state.
4. **Canary Routing:** Transition active execution flags for a small slice of live traffic (e.g., 1%, 5%, 25%).
5. **Gradual Rollout & Monitoring:** Incrementally shift traffic over a 6-month window while continuously tracking:
   * Core order and payment gateway success rates.
   * Concurrent inventory reservation conflict rates.
   * End-to-end processing latency spikes.
6. **Decommission:** Route 100% of live traffic to the modern service and safely deprecate the legacy code block.

## Why This Fits
This strategy ensures zero system downtime, leaves legacy consumers completely untouched, and guarantees an instantaneous rollback vector via feature-flag modification if anomalies emerge during peak August traffic.

## Key Risk: Latent Functional Disparities (Undocumented Rules)
The primary risk is undocumented edge cases or hidden business behavior buried inside the 1,800 legacy lines (e.g., historical school tier combinations). 
* **Mitigation:** Beyond standard unit test suites, the **Shadow Execution phase** is our core defense—allowing us to continuously stress-test code parity using real live production payloads before making the .NET 8 service a true system of record.