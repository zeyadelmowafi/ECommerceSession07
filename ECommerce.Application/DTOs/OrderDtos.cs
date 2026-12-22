namespace ECommerce.Application.DTOs;

public sealed record OrderItemDto(int ProductId, string ProductName, string PictureUrl, decimal Price, int Quantity);
public sealed record OrderAddressDto(string FirstName, string LastName, string Street, string City, string Country);
public sealed record OrderToReturnDto(Guid Id, string BuyerEmail, DateTimeOffset OrderDate, OrderAddressDto ShipToAddress,
    string DeliveryMethod, string Status, decimal Subtotal, decimal Total, decimal DeliveryMethodCost,
    IReadOnlyList<OrderItemDto> Items);
