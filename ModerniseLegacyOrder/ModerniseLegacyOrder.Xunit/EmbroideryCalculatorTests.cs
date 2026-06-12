using ModerniseLegacyOrder.DTOs;
using ModerniseLegacyOrder.Handlers.Core;
using ModerniseLegacyOrder.Services.Core;
using ModerniseLegacyOrder.Steps;
using Moq;

namespace ModerniseLegacyOrder.Xunit
{
    public class EmbroideryCalculatorTests
    {
        private readonly Mock<ISchoolPricingService> _mockPricingService;
        private readonly EmbroideryCalculator _step;

        public EmbroideryCalculatorTests()
        {
            _mockPricingService = new Mock<ISchoolPricingService>();
            _step = new EmbroideryCalculator(_mockPricingService.Object);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldApplySchoolTierDiscount()
        {
            // Arrange
            var item = new OrderItem(
                ProductId: "BLAZER-XYZ",
                Quantity: 1,
                BasePrice: 100m,
                RequiresEmbroidery: false,
                EmbroideryText: null);

            var request = CreateRequest(item);

            _mockPricingService
                .Setup(x => x.GetTierDiscountAsync(
                    request.SchoolId,
                    item.ProductId,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(0.90m);

            var context = new OrderProcessingContext(request);

            // Act
            await _step.ExecuteAsync(context, CancellationToken.None);

            // Assert
            Assert.Equal(90m, context.TotalAmount);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldAddEmbroideryFee()
        {
            // Arrange
            var item = new OrderItem(
                ProductId: "BLAZER-XYZ",
                Quantity: 1,
                BasePrice: 100m,
                RequiresEmbroidery: true,
                EmbroideryText: "M. Nader");

            var request = CreateRequest(item);

            _mockPricingService
                .Setup(x => x.GetTierDiscountAsync(
                    request.SchoolId,
                    item.ProductId,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(1m); // no discount

            var context = new OrderProcessingContext(request);

            // Act
            await _step.ExecuteAsync(context, CancellationToken.None);

            // Assert
            Assert.Equal(105.50m, context.TotalAmount);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldMultiplyByQuantity()
        {
            // Arrange
            var item = new OrderItem(
                ProductId: "BLAZER-XYZ",
                Quantity: 2,
                BasePrice: 100m,
                RequiresEmbroidery: false,
                EmbroideryText: null);

            var request = CreateRequest(item);

            _mockPricingService
                .Setup(x => x.GetTierDiscountAsync(
                    request.SchoolId,
                    item.ProductId,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(1m);

            var context = new OrderProcessingContext(request);

            // Act
            await _step.ExecuteAsync(context, CancellationToken.None);

            // Assert
            Assert.Equal(200m, context.TotalAmount);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldQueryPricingService()
        {
            // Arrange
            var item = new OrderItem(
                ProductId: "BLAZER-XYZ",
                Quantity: 1,
                BasePrice: 100m,
                RequiresEmbroidery: false,
                EmbroideryText: null);

            var request = CreateRequest(item);

            _mockPricingService
                .Setup(x => x.GetTierDiscountAsync(
                    request.SchoolId,
                    item.ProductId,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(1m);

            var context = new OrderProcessingContext(request);

            // Act
            await _step.ExecuteAsync(context, CancellationToken.None);

            // Assert
            _mockPricingService.Verify(
                x => x.GetTierDiscountAsync(
                    request.SchoolId,
                    item.ProductId,
                    It.IsAny<CancellationToken>()),
                Times.Once);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldApplySchoolTierDiscountAndEmbroideryFeesCorrectly()
        {
            // Arrange
            var schoolId = "BRINDLEFORD-ACADEMY";
            var basePrice = 100.00m;
            var discountMultiplier = 0.90m; // Represents a 10% discount tier

            var orderItem = new OrderItem(
                ProductId: "BLAZER-XYZ",
                Quantity: 2,
                BasePrice: basePrice,
                RequiresEmbroidery: true, // Triggers the +$5.50 flat fee
                EmbroideryText: "M. Nader"
            );

            var request = new CreateOrderDTO(
                OrderId: "ORD-2026",
                ParentId: "PARENT-001",
                SchoolId: schoolId,
                Items: new List<OrderItem> { orderItem },
                PaymentMethodId: "pm_card_visa"
            );

            var context = new OrderProcessingContext(request);
            var cancellationToken = CancellationToken.None;

            // Set up mock behavioral criteria
            _mockPricingService
                .Setup(s => s.GetTierDiscountAsync(schoolId, "BLAZER-XYZ", cancellationToken))
                .ReturnsAsync(discountMultiplier);

            // Expected Business Math:
            // Individual discounted base item: ($100.00 * 0.90) = $90.00
            // Individual item with embroidery: $90.00 + $5.50 = $95.50
            // Total price for a quantity of 2 units: $95.50 * 2 = $191.00
            decimal expectedTotal = 191.00m;

            // Act
            await _step.ExecuteAsync(context, cancellationToken);

            // Assert
            Assert.Empty(context.ValidationErrors);
            Assert.True(context.IsValidated);
            Assert.Equal(expectedTotal, context.TotalAmount);

            // Ensure the calculator actually hits external service dependencies correctly
            _mockPricingService.Verify(s => s.GetTierDiscountAsync(schoolId, "BLAZER-XYZ", cancellationToken), Times.Once);
        }

        private static CreateOrderDTO CreateRequest(
            OrderItem item,
            string schoolId = "BRINDLEFORD-ACADEMY")
        {
            return new CreateOrderDTO(
                OrderId: "ORD-2026",
                ParentId: "PARENT-001",
                SchoolId: schoolId,
                Items: new List<OrderItem> { item },
                PaymentMethodId: "pm_card_visa"
            );
        }
    }
}