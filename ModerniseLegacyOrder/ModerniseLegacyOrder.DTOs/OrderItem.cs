using System.ComponentModel.DataAnnotations;

namespace ModerniseLegacyOrder.DTOs;

public record OrderItem(
    [Required] string ProductId,
    [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")] int Quantity,
    [Range(0.0, double.MaxValue, ErrorMessage = "Base price cannot be negative")] decimal BasePrice,
    bool RequiresEmbroidery,
    string? EmbroideryText
);
