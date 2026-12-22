using AutoMapper;
using ECommerce.Application.Common;
using ECommerce.Application.Contracts;
using ECommerce.Application.DTOs;
using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Specifications;

namespace ECommerce.Application.Services;

internal sealed class OrderService(IUnitOfWork unitOfWork, IMapper mapper) : IOrderService
{
    public async Task<Result<IReadOnlyList<OrderToReturnDto>>> GetAllOrdersForUserAsync(string email, CancellationToken cancellationToken = default)
    {
        var orders = await unitOfWork.GetRepository<Order, Guid>().GetAllAsync(new OrderSpecifications(email), cancellationToken);
        if (orders.Count == 0)
            return Result<IReadOnlyList<OrderToReturnDto>>.Fail(Error.NotFound("Order.NoneFound", "No orders were found for this user."));
        return Result<IReadOnlyList<OrderToReturnDto>>.Ok(mapper.Map<IReadOnlyList<OrderToReturnDto>>(orders));
    }

    public async Task<Result<OrderToReturnDto>> GetOrderByIdAndEmailForUserAsync(Guid id, string email, CancellationToken cancellationToken = default)
    {
        var order = await unitOfWork.GetRepository<Order, Guid>().GetBySpecificationAsync(new OrderSpecifications(id, email), cancellationToken);
        return order is null
            ? Result<OrderToReturnDto>.Fail(Error.NotFound("Order.NotFound", "The order was not found for this user."))
            : Result<OrderToReturnDto>.Ok(mapper.Map<OrderToReturnDto>(order));
    }

    public async Task<Result<IReadOnlyList<DeliveryMethodDto>>> GetDeliveryMethodsAsync(CancellationToken cancellationToken = default)
    {
        var methods = await unitOfWork.GetRepository<DeliveryMethod, int>().GetAllAsync(cancellationToken);
        return methods.Count == 0
            ? Result<IReadOnlyList<DeliveryMethodDto>>.Fail(Error.NotFound("DeliveryMethod.NoneFound", "No delivery methods are configured."))
            : Result<IReadOnlyList<DeliveryMethodDto>>.Ok(mapper.Map<IReadOnlyList<DeliveryMethodDto>>(methods));
    }
}
