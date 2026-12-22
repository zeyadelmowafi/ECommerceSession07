using ECommerce.Domain.Entities.Common;

namespace ECommerce.Domain.Entities;

public sealed class ProductBrand : BaseEntity<int>
{
    public string Name { get; set; } = string.Empty;
    public ICollection<Product> Products { get; set; } = new List<Product>();
}
