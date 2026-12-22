using ECommerce.Domain.Entities.Common;

namespace ECommerce.Domain.Entities;

public sealed class DeliveryMethod : BaseEntity<int>
{
    public string ShortName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string DeliveryTime { get; set; } = string.Empty;
    public decimal Cost { get; set; }
}
