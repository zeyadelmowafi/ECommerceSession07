using AutoMapper;
using ECommerce.Application.DTOs;
using ECommerce.Domain.Entities;

namespace ECommerce.Application.Mapping;

public sealed class OrderMappingProfile : Profile
{
    public OrderMappingProfile()
    {
        CreateMap<DeliveryMethod, DeliveryMethodDto>();
        CreateMap<OrderAddress, OrderAddressDto>();
        CreateMap<OrderItem, OrderItemDto>()
            .ForCtorParam(nameof(OrderItemDto.ProductId), options => options.MapFrom(x => x.ItemOrdered.ProductId))
            .ForCtorParam(nameof(OrderItemDto.ProductName), options => options.MapFrom(x => x.ItemOrdered.ProductName))
            .ForCtorParam(nameof(OrderItemDto.PictureUrl), options => options.MapFrom(x => x.ItemOrdered.PictureUrl));
        CreateMap<Order, OrderToReturnDto>()
            .ForCtorParam(nameof(OrderToReturnDto.DeliveryMethod), options => options.MapFrom(x => x.DeliveryMethod.ShortName))
            .ForCtorParam(nameof(OrderToReturnDto.Status), options => options.MapFrom(x => x.Status.ToString()))
            .ForCtorParam(nameof(OrderToReturnDto.Subtotal), options => options.MapFrom(x => x.Subtotal))
            .ForCtorParam(nameof(OrderToReturnDto.Total), options => options.MapFrom(x => x.Total))
            .ForCtorParam(nameof(OrderToReturnDto.DeliveryMethodCost), options => options.MapFrom(x => x.DeliveryMethod.Cost));
    }
}
