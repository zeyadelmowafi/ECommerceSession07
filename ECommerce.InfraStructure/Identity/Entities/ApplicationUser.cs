using Microsoft.AspNetCore.Identity;

namespace ECommerce.InfraStructure.Identity.Entities;

public sealed class ApplicationUser : IdentityUser
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public Address? UserAddress { get; set; }
}
