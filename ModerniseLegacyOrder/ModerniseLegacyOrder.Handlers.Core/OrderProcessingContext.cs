using ModerniseLegacyOrder.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
namespace ModerniseLegacyOrder.Handlers.Core;

public record OrderProcessingContext(CreateOrderDTO Order)
{
    public decimal TotalAmount { get; set; }
    public bool IsValidated { get; set; } = true;
    public string? PaymentIntentId { get; set; }
    public List<string> ValidationErrors { get; } = new();
}
