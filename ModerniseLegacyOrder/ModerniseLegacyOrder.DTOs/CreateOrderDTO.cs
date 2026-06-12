using System.ComponentModel.DataAnnotations;

namespace ModerniseLegacyOrder.DTOs;

public record CreateOrderDTO(
       [Required] string OrderId,
       [Required] string ParentId,
       [Required] string SchoolId,
       [Required] List<OrderItem> Items,
       [Required] string PaymentMethodId
   );

