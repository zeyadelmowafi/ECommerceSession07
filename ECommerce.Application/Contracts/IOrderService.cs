using ECommerce.Application.Common;
using ECommerce.Application.DTOs;

namespace ECommerce.Application.Contracts;

public interface IOrderService
{
    Task<Result<IReadOnlyList<OrderToReturnDto>>> GetAllOrdersForUserAsync(string email, CancellationToken cancellationToken = default);
    Task<Result<OrderToReturnDto>> GetOrderByIdAndEmailForUserAsync(Guid id, string email, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<DeliveryMethodDto>>> GetDeliveryMethodsAsync(CancellationToken cancellationToken = default);
}
