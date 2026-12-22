using ECommerce.Domain.Entities;

namespace ECommerce.Domain.Specifications;

public sealed class OrderSpecifications : BaseSpecification<Order>
{
    public OrderSpecifications(string email) : base(order => order.BuyerEmail == email)
    {
        AddInclude(order => order.DeliveryMethod);
        AddInclude(order => order.Items);
        OrderByDescending = order => order.OrderDate;
    }

    public OrderSpecifications(Guid id, string email) : base(order => order.Id == id && order.BuyerEmail == email)
    {
        AddInclude(order => order.DeliveryMethod);
        AddInclude(order => order.Items);
    }
}
