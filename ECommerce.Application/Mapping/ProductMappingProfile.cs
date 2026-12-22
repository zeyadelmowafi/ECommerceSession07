using AutoMapper;
using ECommerce.Application.DTOs;
using ECommerce.Domain.Entities;

namespace ECommerce.Application.Mapping;

public sealed class ProductMappingProfile : Profile
{
    public ProductMappingProfile()
    {
        CreateMap<Product, ProductDto>()
            .ForMember(destination => destination.PictureUrl, options => options.MapFrom<PictureUrlResolver>())
            .ForCtorParam(nameof(ProductDto.ProductBrand), options => options.MapFrom(source => source.ProductBrand.Name))
            .ForCtorParam(nameof(ProductDto.ProductType), options => options.MapFrom(source => source.ProductType.Name));
        CreateMap<ProductBrand, BrandDto>();
        CreateMap<ProductType, TypeDto>();
    }
}
