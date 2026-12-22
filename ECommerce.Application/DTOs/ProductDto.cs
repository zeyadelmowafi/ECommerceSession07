namespace ECommerce.Application.DTOs;

public sealed record ProductDto(int Id, string Name, string Description, string PictureUrl, decimal Price, string ProductBrand, string ProductType);
