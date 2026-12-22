namespace ECommerce.Application.DTOs;

public sealed record DeliveryMethodDto(int Id, string ShortName, string Description, string DeliveryTime, decimal Cost);
