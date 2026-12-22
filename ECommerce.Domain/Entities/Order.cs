using ECommerce.Domain.Entities.Common;

namespace ECommerce.Domain.Entities;

public enum OrderStatus { Pending, PaymentReceived, PaymentFailed }

public sealed class Order : BaseEntity<Guid>
{
    public string BuyerEmail { get; set; } = string.Empty;
    public DateTimeOffset OrderDate { get; set; } = DateTimeOffset.UtcNow;
    public OrderAddress ShipToAddress { get; set; } = new();
    public int DeliveryMethodId { get; set; }
    public DeliveryMethod DeliveryMethod { get; set; } = null!;
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    public decimal Subtotal => Items.Sum(item => item.Price * item.Quantity);
    public decimal DeliveryMethodCost => DeliveryMethod?.Cost ?? 0m;
    public decimal Total => Subtotal + DeliveryMethodCost;
}

public sealed class OrderAddress
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Street { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
}

public sealed class OrderItem : BaseEntity<int>
{
    public ProductItemOrdered ItemOrdered { get; set; } = new();
    public decimal Price { get; set; }
    public int Quantity { get; set; }
}

public sealed class ProductItemOrdered
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string PictureUrl { get; set; } = string.Empty;
}
